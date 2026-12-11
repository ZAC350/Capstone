using System;
using System.Collections.Generic;
using System.Linq;

namespace ChemistryVRLab.Quizzes
{
    public static class QuizFactory
    {
        public static QuizSession Create(QuizOptions options, IEnumerable<ElementSpec> elements)
        {
            if (options == null || elements == null) throw new ArgumentNullException();
            if (options.SchemaVersion != 1) throw new ArgumentException("Unsupported quiz schema.");
            if (!Enum.IsDefined(typeof(QuizKind), options.Kind) || !Enum.IsDefined(typeof(TableScope), options.TableScope))
                throw new ArgumentException("Unknown quiz kind or table scope.");
            if (string.IsNullOrWhiteSpace(options.AssignmentId) || options.QuestionCount < 0)
                throw new ArgumentException("Assignment ID and non-negative question count are required.");
            var catalog = elements.ToArray();
            ValidateElements(catalog);
            var symbols = Filter(options.Symbols, "symbols");
            var categories = Filter(options.Categories, "categories");
            var activityIds = Filter(options.ActivityIds, "activities");
            if (options.FormulaAssignments == null ||
                (options.Kind != QuizKind.Formula && options.FormulaAssignments.Length != 0))
                throw new ArgumentException("Formula assignments are only valid for formula quizzes.");
            RequireKnown(symbols, catalog.Select(e => e.Symbol));
            RequireKnown(categories, catalog.Select(e => e.Category));

            List<Round> rounds;
            switch (options.Kind)
            {
                case QuizKind.PeriodicTable:
                    if (activityIds.Length != 0) throw new ArgumentException("Table quizzes do not use activity IDs.");
                    if (options.TableScope != TableScope.Symbols && symbols.Length != 0 ||
                        options.TableScope != TableScope.Categories && categories.Length != 0)
                        throw new ArgumentException("Table filters must match their scope.");
                    IEnumerable<ElementSpec> chosen = catalog;
                    if (options.TableScope == TableScope.Categories)
                    {
                        RequireNonempty(categories);
                        chosen = chosen.Where(e => categories.Contains(e.Category));
                    }
                    if (options.TableScope == TableScope.Symbols)
                    {
                        RequireNonempty(symbols);
                        chosen = chosen.Where(e => symbols.Contains(e.Symbol));
                    }
                    if (options.TableScope == TableScope.RandomSubset && options.QuestionCount == 0)
                        throw new ArgumentException("A random subset needs a question count.");
                    var selected = chosen.OrderBy(e => e.AtomicNumber).ToArray();
                    var choices = selected.Select(e => e.Symbol).ToArray();
                    rounds = selected.Select(e => Make("cell-" + e.TableRow + "-" + e.TableColumn,
                        options.Kind, "Place the element", new[] { "cell" }, choices,
                        new[] { new Requirement("cell", e.Symbol) }, e.TableRow, e.TableColumn)).ToList();
                    break;
                case QuizKind.Formula:
                    RejectElementFilters(symbols, categories);
                    if (options.FormulaAssignments.Length != 0)
                    {
                        if (activityIds.Length != 0) throw new ArgumentException("Use formula assignments or preset activity IDs, not both.");
                        rounds = CreateFormulaAssignments(options.FormulaAssignments, catalog);
                        break;
                    }
                    RequireKnown(activityIds, ActivityCatalog.FormulaIds());
                    rounds = ActivityCatalog.FormulaIds().Where(id => activityIds.Length == 0 || activityIds.Contains(id))
                        .Select(id => Make("formula-" + id, options.Kind, id, new[] { "atoms" },
                            catalog.Select(e => e.Symbol).ToArray(), ActivityCatalog.Formulas[id])).ToList();
                    break;
                case QuizKind.ElectronShells:
                    if (categories.Length != 0 || activityIds.Length != 0)
                        throw new ArgumentException("Atom quizzes use Symbols only.");
                    var atoms = catalog.Where(e => e.AtomicNumber <= 20).OrderBy(e => e.AtomicNumber).ToArray();
                    RequireKnown(symbols, atoms.Select(e => e.Symbol));
                    rounds = atoms.Where(e => symbols.Length == 0 || symbols.Contains(e.Symbol)).Select(e =>
                        Make("atom-" + e.Symbol, options.Kind, e.Name,
                            new[] { "shell-1", "shell-2", "shell-3", "shell-4" }, new[] { "electron" },
                            ActivityCatalog.Shells[e.AtomicNumber - 1].Select((count, i) =>
                                new Requirement("shell-" + (i + 1), "electron", count)).ToArray())).ToList();
                    break;
                case QuizKind.Reaction:
                    RejectElementFilters(symbols, categories);
                    RequireKnown(activityIds, ActivityCatalog.Reactions.Select(r => r.Id));
                    rounds = ActivityCatalog.Reactions.Where(r => activityIds.Length == 0 || activityIds.Contains(r.Id))
                        .Select(r => Make("reaction-" + r.Id, options.Kind, r.Title,
                            new[] { "ingredients" }, ActivityCatalog.TokenLabels.Keys.Where(id => id.StartsWith("reagent:", StringComparison.Ordinal)).ToArray(),
                            r.Ingredients.Select(i => new Requirement("ingredients", i)).ToArray())).ToList();
                    break;
                default: throw new ArgumentException("Unknown quiz kind.");
            }

            if (rounds.Count == 0 || options.QuestionCount > rounds.Count)
                throw new ArgumentException("Requested question count exceeds available content, or the selection is empty.");
            if (options.Shuffle || options.Kind == QuizKind.PeriodicTable && options.TableScope == TableScope.RandomSubset)
            {
                var random = new Random(options.Seed);
                for (int i = rounds.Count - 1; i > 0; i--)
                {
                    int j = random.Next(i + 1);
                    var swap = rounds[i]; rounds[i] = rounds[j]; rounds[j] = swap;
                }
            }
            if (options.QuestionCount > 0) rounds = rounds.Take(options.QuestionCount).ToList();
            if (options.Kind == QuizKind.PeriodicTable)
            {
                // The draggable tray contains only the symbols needed for this particular board.
                var tray = rounds.Select(r => r.Expected[0].Token).OrderBy(s => s, StringComparer.Ordinal).ToArray();
                foreach (var round in rounds) round.Question.AllowedTokens = (string[])tray.Clone();
            }
            foreach (var round in rounds)
                if (round.Expected.Any(r => !round.Question.AllowedTokens.Contains(r.Token)))
                    throw new ArgumentException("The element catalog is missing content required by this activity.");
            return new QuizSession(options, rounds.ToArray());
        }

        private static List<Round> CreateFormulaAssignments(FormulaAssignment[] assignments, ElementSpec[] catalog)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var symbols = new HashSet<string>(catalog.Select(e => e.Symbol), StringComparer.Ordinal);
            var result = new List<Round>();
            foreach (var assignment in assignments)
            {
                if (assignment == null || string.IsNullOrWhiteSpace(assignment.Id) || assignment.Id.Length > 128 ||
                    !ids.Add(assignment.Id) || string.IsNullOrWhiteSpace(assignment.Formula) || assignment.Formula.Length > 128 ||
                    assignment.Atoms == null || assignment.Atoms.Length == 0 || assignment.Atoms.Length > 118)
                    throw new ArgumentException("Each formula needs a unique ID, a label, and element counts.");
                var seen = new HashSet<string>(StringComparer.Ordinal);
                int total = 0;
                foreach (var atom in assignment.Atoms)
                {
                    if (atom == null || !symbols.Contains(atom.Symbol) || !seen.Add(atom.Symbol) || atom.Count < 1 || atom.Count > 1000)
                        throw new ArgumentException("Formula atom counts must use unique known symbols and positive counts up to 1000.");
                    total += atom.Count;
                }
                if (total > 1000) throw new ArgumentException("A formula assignment supports at most 1000 atom pieces.");
                var round = Make("formula-" + assignment.Id, QuizKind.Formula, assignment.Formula, new[] { "atoms" },
                    catalog.Select(e => e.Symbol).ToArray(), assignment.Atoms.Select(a => new Requirement("atoms", a.Symbol, a.Count)).ToArray());
                round.Question.PlacementCapacity = Math.Min(1000, (total / 40 + 1) * 40);
                result.Add(round);
            }
            return result;
        }

        private static Round Make(string id, QuizKind kind, string prompt, string[] slots, string[] tokens,
            Requirement[] expected, int row = 0, int column = 0)
        {
            return new Round { Question = new QuizQuestion { Id = id, Kind = kind, Prompt = prompt,
                Slots = slots, AllowedTokens = tokens, TableRow = row, TableColumn = column }, Expected = expected };
        }

        private static void ValidateElements(ElementSpec[] elements)
        {
            if (elements.Length == 0 || elements.Any(e => e == null || string.IsNullOrWhiteSpace(e.Symbol) ||
                string.IsNullOrWhiteSpace(e.Name) || string.IsNullOrWhiteSpace(e.Category) || e.AtomicNumber < 1 ||
                e.AtomicNumber > 118 || e.TableRow < 1 || e.TableRow > 9 || e.TableColumn < 1 || e.TableColumn > 18))
                throw new ArgumentException("Invalid element catalog.");
            if (elements.Select(e => e.Symbol).Distinct().Count() != elements.Length ||
                elements.Select(e => e.AtomicNumber).Distinct().Count() != elements.Length ||
                elements.Select(e => e.TableRow + ":" + e.TableColumn).Distinct().Count() != elements.Length)
                throw new ArgumentException("Element symbols, atomic numbers and table cells must be unique.");
        }

        private static string[] Filter(string[] values, string name)
        {
            if (values == null || values.Any(string.IsNullOrWhiteSpace) || values.Distinct().Count() != values.Length)
                throw new ArgumentException("Invalid or duplicate " + name + ".");
            return (string[])values.Clone();
        }
        private static void RequireKnown(IEnumerable<string> selected, IEnumerable<string> available)
        {
            var known = new HashSet<string>(available, StringComparer.Ordinal);
            if (selected.Any(s => !known.Contains(s))) throw new ArgumentException("Unknown content identifier.");
        }
        private static void RequireNonempty(string[] values)
        { if (values.Length == 0) throw new ArgumentException("This scope requires a non-empty filter."); }
        private static void RejectElementFilters(string[] symbols, string[] categories)
        {
            if (symbols.Length != 0 || categories.Length != 0)
                throw new ArgumentException("This quiz uses ActivityIds, not element filters.");
        }
    }
}
