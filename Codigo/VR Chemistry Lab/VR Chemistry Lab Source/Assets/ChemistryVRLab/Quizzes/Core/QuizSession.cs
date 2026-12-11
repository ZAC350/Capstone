using System;
using System.Collections.Generic;
using System.Linq;

namespace ChemistryVRLab.Quizzes
{
    public sealed class QuizSession
    {
        private readonly Round[] rounds;
        private readonly Dictionary<string, QuizAnswer> answers = new Dictionary<string, QuizAnswer>(StringComparer.Ordinal);
        private readonly string assignmentId;
        private readonly QuizKind kind;
        private readonly int seed;
        private readonly string startedUtc = DateTime.UtcNow.ToString("O");
        private string finishedUtc;

        public string AttemptId { get; } = Guid.NewGuid().ToString("N");
        public bool IsFinished => finishedUtc != null;
        public int AnsweredCount => answers.Values.Count(a => a.Placements.Length > 0);
        public IReadOnlyList<QuizQuestion> Questions => Array.AsReadOnly(rounds.Select(r => r.Question.Copy()).ToArray());

        internal QuizSession(QuizOptions options, Round[] rounds)
        {
            this.rounds = rounds;
            assignmentId = options.AssignmentId; kind = options.Kind; seed = options.Seed;
        }

        // Placement events replace a complete answer snapshot. No correctness is returned.
        public void Submit(QuizAnswer answer)
        {
            EnsureOpen();
            if (answer == null || answer.QuestionId == null || answer.Placements == null || answer.Placements.Length > 1000)
                throw new ArgumentException("Malformed answer.");
            var round = rounds.FirstOrDefault(r => r.Question.Id == answer.QuestionId);
            if (round == null) throw new ArgumentException("Question does not belong to this attempt.");
            var instanceIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var placement in answer.Placements)
            {
                if (placement == null || string.IsNullOrWhiteSpace(placement.InstanceId) ||
                    !instanceIds.Add(placement.InstanceId) || !round.Question.Slots.Contains(placement.SlotId) ||
                    !round.Question.AllowedTokens.Contains(placement.TokenId))
                    throw new ArgumentException("Invalid placement or duplicate object instance.");
            }
            answers[answer.QuestionId] = Copy(answer);
        }

        public QuizAnswer GetAnswer(string questionId)
        {
            if (!rounds.Any(r => r.Question.Id == questionId)) throw new ArgumentException("Unknown question.");
            return answers.TryGetValue(questionId, out var answer) ? Copy(answer) :
                new QuizAnswer { QuestionId = questionId };
        }

        public void ClearAnswer(string questionId)
        {
            EnsureOpen();
            if (!rounds.Any(r => r.Question.Id == questionId)) throw new ArgumentException("Unknown question.");
            answers.Remove(questionId);
        }

        public QuizResult Finish()
        {
            if (!IsFinished) finishedUtc = DateTime.UtcNow.ToString("O");
            var scores = rounds.Select(round =>
            {
                var answer = GetAnswer(round.Question.Id);
                bool correct = answer.Placements.Length == round.Expected.Sum(r => r.Count) &&
                    round.Expected.All(r => answer.Placements.Count(p => p.SlotId == r.Slot && p.TokenId == r.Token) == r.Count);
                return new QuestionScore { QuestionId = round.Question.Id, Answered = answer.Placements.Length > 0,
                    Earned = correct ? 1 : 0 };
            }).ToArray();
            int earned = scores.Sum(s => s.Earned);
            return new QuizResult { ContentVersion = ActivityCatalog.ContentVersion, AttemptId = AttemptId,
                AssignmentId = assignmentId, Kind = kind, Seed = seed, StartedUtc = startedUtc, FinishedUtc = finishedUtc,
                Earned = earned, Possible = rounds.Length, Percent = 100.0 * earned / rounds.Length, Questions = scores,
                Answers = rounds.Select(r => GetAnswer(r.Question.Id)).ToArray() };
        }

        private void EnsureOpen()
        { if (IsFinished) throw new InvalidOperationException("This attempt is finished. Create a new attempt to retry."); }
        private static QuizAnswer Copy(QuizAnswer answer)
        {
            return new QuizAnswer { QuestionId = answer.QuestionId, Placements = answer.Placements.Select(p =>
                new TokenPlacement { InstanceId = p.InstanceId, SlotId = p.SlotId, TokenId = p.TokenId }).ToArray() };
        }
    }
}
