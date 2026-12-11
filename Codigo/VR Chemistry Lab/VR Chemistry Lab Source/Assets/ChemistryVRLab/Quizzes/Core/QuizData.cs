using System;

namespace ChemistryVRLab.Quizzes
{
    public enum QuizKind { Reaction, PeriodicTable, Formula, ElectronShells }
    public enum TableScope { All, Categories, Symbols, RandomSubset }

    // Public fields keep these transport records compatible with Unity JsonUtility.
    [Serializable]
    public sealed class QuizOptions
    {
        public int SchemaVersion = 1;
        public string AssignmentId = "local";
        public QuizKind Kind;
        public TableScope TableScope = TableScope.All;
        public string[] Categories = Array.Empty<string>();
        public string[] Symbols = Array.Empty<string>();
        public string[] ActivityIds = Array.Empty<string>();
        public FormulaAssignment[] FormulaAssignments = Array.Empty<FormulaAssignment>();
        public int QuestionCount = 0; // Zero means every eligible question.
        public int Seed = 1;
        public bool Shuffle = true;
    }

    [Serializable]
    public sealed class FormulaAssignment
    {
        public string Id;
        public string Formula;
        public ElementCount[] Atoms = Array.Empty<ElementCount>();
    }

    [Serializable]
    public sealed class ElementCount
    {
        public string Symbol;
        public int Count;
    }

    public sealed class ElementSpec
    {
        public string Symbol;
        public string Name;
        public string Category;
        public int AtomicNumber;
        public int TableRow;
        public int TableColumn;
    }

    [Serializable]
    public sealed class QuizQuestion
    {
        public string Id;
        public QuizKind Kind;
        public string Prompt;
        public string[] Slots;
        public string[] AllowedTokens;
        public int TableRow;
        public int TableColumn;
        public int PlacementCapacity = 40;

        internal QuizQuestion Copy()
        {
            return new QuizQuestion { Id = Id, Kind = Kind, Prompt = Prompt,
                Slots = (string[])Slots.Clone(), AllowedTokens = (string[])AllowedTokens.Clone(),
                TableRow = TableRow, TableColumn = TableColumn, PlacementCapacity = PlacementCapacity };
        }
    }

    [Serializable]
    public sealed class TokenPlacement
    {
        public string InstanceId;
        public string TokenId;
        public string SlotId;
    }

    [Serializable]
    public sealed class QuizAnswer
    {
        public string QuestionId;
        public TokenPlacement[] Placements = Array.Empty<TokenPlacement>();
    }

    [Serializable]
    public sealed class QuestionScore
    {
        public string QuestionId;
        public bool Answered;
        public int Earned;
        public int Possible = 1;
    }

    [Serializable]
    public sealed class QuizResult
    {
        public int SchemaVersion = 1;
        public string ContentVersion;
        public string AttemptId;
        public string AssignmentId;
        public QuizKind Kind;
        public int Seed;
        public string StartedUtc;
        public string FinishedUtc;
        public int Earned;
        public int Possible;
        public double Percent;
        public QuestionScore[] Questions;
        public QuizAnswer[] Answers;
    }

    // Expected counts live in the grading plan, never in player-facing questions.
    internal sealed class Requirement
    {
        internal string Slot;
        internal string Token;
        internal int Count;
        internal Requirement(string slot, string token, int count = 1)
        { Slot = slot; Token = token; Count = count; }
    }

    internal sealed class Round
    {
        internal QuizQuestion Question;
        internal Requirement[] Expected;
    }
}
