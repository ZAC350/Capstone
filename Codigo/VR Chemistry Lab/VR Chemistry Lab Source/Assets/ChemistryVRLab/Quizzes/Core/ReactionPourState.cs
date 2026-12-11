using System;
using System.Collections.Generic;
using System.Linq;

namespace ChemistryVRLab.Quizzes
{
    // One tank per reagent per question. Volume is presentation state; grading tests ingredient identity.
    public sealed class ReactionPourState
    {
        public const float Capacity = 8;
        readonly Dictionary<string, float> remaining;
        readonly Dictionary<string, float> received;
        public float TotalReceived => received.Values.Sum();

        public ReactionPourState(IEnumerable<string> reagentIds)
        {
            remaining = reagentIds.Distinct().ToDictionary(id => id, id => 1f, StringComparer.Ordinal);
            received = remaining.Keys.ToDictionary(id => id, id => 0f, StringComparer.Ordinal);
        }

        public float Remaining(string id) => remaining[id];
        public float Received(string id) => received[id];

        public float Pour(string id, float amount, bool intoBeaker)
        {
            if (float.IsNaN(amount) || float.IsInfinity(amount) || amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));
            float drained = Math.Min(remaining[id], amount);
            remaining[id] = Math.Max(0, remaining[id] - drained);
            float accepted = intoBeaker ? Math.Min(drained, Math.Max(0, Capacity - TotalReceived)) : 0;
            received[id] += accepted;
            return accepted;
        }

        public QuizAnswer Answer(string questionId) => new QuizAnswer
        {
            QuestionId = questionId,
            Placements = received.Where(pair => pair.Value > 0).OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => new TokenPlacement { InstanceId = questionId + "/" + pair.Key,
                    TokenId = pair.Key, SlotId = "ingredients" }).ToArray()
        };
    }
}
