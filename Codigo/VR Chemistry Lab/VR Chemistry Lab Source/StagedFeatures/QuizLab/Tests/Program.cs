using System;
using System.Linq;
using System.Text.Json;
using ChemistryVRLab.Quizzes;

internal static class Program
{
    private static int checks;
    private static readonly ElementSpec[] Catalog = ExistingElementCatalog.Read();

    private static void Main()
    {
        Check(Catalog.Length == 118, "Existing catalog supplies all 118 elements");
        TableTests();
        FormulaTests();
        WebsiteAssignmentTests();
        AtomTests();
        ReactionTests();
        PouringTests();
        LifecycleTests();
        ValidationTests();
        Console.WriteLine("PASS: " + checks + " checks. No Unity scene or asset was modified.");
    }

    private static void TableTests()
    {
        var all = QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable, Shuffle = false }, Catalog);
        Check(all.Questions.Count == 118, "Full table has 118 target cells");
        foreach (var q in all.Questions)
        {
            var e = Catalog.Single(x => x.TableRow == q.TableRow && x.TableColumn == q.TableColumn);
            all.Submit(Answer(q, "cell", e.Symbol));
        }
        Check(all.Finish().Earned == 118, "All cells including detached f-block grade correctly");
        var noble = QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable,
            TableScope = TableScope.Categories, Categories = new[] { "NobleGas" } }, Catalog);
        Check(noble.Questions.Count > 0 && noble.Questions.All(q =>
            Catalog.Single(e => e.TableRow == q.TableRow && e.TableColumn == q.TableColumn).Category == "NobleGas"),
            "Category filtering uses project classification");
        var selected = QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable,
            TableScope = TableScope.Symbols, Symbols = new[] { "H", "He" } }, Catalog);
        var hydrogen = selected.Questions.Single(q => q.TableColumn == 1);
        var helium = selected.Questions.Single(q => q.TableColumn == 18);
        selected.Submit(Answer(hydrogen, "cell", "He"));
        selected.Submit(Answer(helium, "cell", "He"));
        Check(selected.Finish().Percent == 50, "Wrong table placement earns no credit");
        var randomOptions = new QuizOptions { Kind = QuizKind.PeriodicTable,
            TableScope = TableScope.RandomSubset, QuestionCount = 10, Seed = 42, Shuffle = false };
        var a = QuizFactory.Create(randomOptions, Catalog);
        var b = QuizFactory.Create(randomOptions, Catalog);
        Check(a.Questions.Count == 10 && a.Questions.Select(q => q.Id).Distinct().Count() == 10,
            "Random subset contains ten unique cells");
        Check(a.Questions.Select(q => q.Id).SequenceEqual(b.Questions.Select(q => q.Id)), "Seed repeats selection");
        Check(a.Questions.All(q => q.AllowedTokens.Length == 10), "Tray matches selected subset");
    }

    private static void FormulaTests()
    {
        var quiz = Formula("H2O");
        var q = quiz.Questions[0];
        Check(q.Prompt == "H2O", "Formula prompt displays formula, not common name");
        quiz.Submit(Answer(q, "atoms", "H", "H", "O"));
        Check(quiz.Finish().Earned == 1, "H2O counts two H and one O");
        quiz = Formula("H2O");
        quiz.Submit(Answer(quiz.Questions[0], "atoms", "H", "H", "O", "O"));
        Check(quiz.Finish().Earned == 0, "Extra atoms fail");
        quiz = Formula("H2O");
        quiz.Submit(Answer(quiz.Questions[0], "atoms", "H", "O"));
        Check(quiz.Finish().Earned == 0, "Missing atoms fail");
        quiz = Formula("O2");
        quiz.Submit(Answer(quiz.Questions[0], "atoms", "O", "O"));
        Check(quiz.Finish().Earned == 1, "O2 has two oxygen atom tokens");
        foreach (var id in ActivityCatalog.FormulaIds())
        {
            quiz = Formula(id);
            var placements = ActivityCatalog.Formulas[id].SelectMany(r => Enumerable.Repeat(r.Token, r.Count)).ToArray();
            quiz.Submit(Answer(quiz.Questions[0], "atoms", placements));
            Check(quiz.Finish().Earned == 1, "Catalog formula " + id + " is reachable");
        }
    }

    private static void WebsiteAssignmentTests()
    {
        foreach (var element in Catalog)
        {
            var table = QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable,
                TableScope = TableScope.Symbols, Symbols = new[] { element.Symbol } }, Catalog);
            table.Submit(Answer(table.Questions.Single(), "cell", element.Symbol));
            Check(table.Finish().Earned == 1, "Website can assign element " + element.Symbol);
        }
        FormulaAssignment Assignment(string id, string label, params ElementCount[] atoms) =>
            new FormulaAssignment { Id = id, Formula = label, Atoms = atoms };
        ElementCount Count(string symbol, int count) => new ElementCount { Symbol = symbol, Count = count };
        var options = new QuizOptions { Kind = QuizKind.Formula, AssignmentId = "professor-assignment", Shuffle = false,
            FormulaAssignments = new[] {
                Assignment("sucrose", "C12H22O11", Count("C", 12), Count("H", 22), Count("O", 11)),
                Assignment("hydrate", "CuSO4·5H2O", Count("Cu", 1), Count("S", 1), Count("O", 9), Count("H", 10)),
                Assignment("grouped", "Ca(OH)2", Count("Ca", 1), Count("O", 2), Count("H", 2)) } };
        var quiz = QuizFactory.Create(options, Catalog);
        Check(quiz.Questions.Count == 3 && quiz.Questions[0].PlacementCapacity >= 45, "Custom formulas support more than forty atoms");
        Check(quiz.Questions.All(q => q.AllowedTokens.Length == 118), "All elements available for every professor formula");
        foreach (var assignment in options.FormulaAssignments)
        {
            var q = quiz.Questions.Single(x => x.Id == "formula-" + assignment.Id);
            Check(q.Prompt == assignment.Formula, "Professor formula notation preserved: " + assignment.Id);
            quiz.Submit(Answer(q, "atoms", assignment.Atoms.SelectMany(a => Enumerable.Repeat(a.Symbol, a.Count)).ToArray()));
        }
        Check(quiz.Finish().Earned == 3, "Professor atom counts grade grouped formulas and hydrates");
        var jsonOptions = new JsonSerializerOptions { IncludeFields = true };
        var roundTrip = JsonSerializer.Deserialize<QuizOptions>(JsonSerializer.Serialize(options, jsonOptions), jsonOptions);
        Check(QuizFactory.Create(roundTrip, Catalog).Questions.Count == 3, "Website assignment DTO survives JSON round trip");
        var isolated = QuizFactory.Create(options, Catalog);
        options.FormulaAssignments[0].Atoms[0].Count = 1;
        isolated.Submit(Answer(isolated.Questions[0], "atoms", Enumerable.Repeat("C", 12).Concat(Enumerable.Repeat("H", 22)).Concat(Enumerable.Repeat("O", 11)).ToArray()));
        Check(isolated.Finish().Questions[0].Earned == 1, "Caller mutation cannot change a running formula assignment");
        foreach (var bad in new[] {
            Assignment("bad", "X", Count("Xx", 1)), Assignment("bad", "H0", Count("H", 0)),
            Assignment("bad", "H", Count("H", -1)), Assignment("bad", "H", Count("H", 1), Count("H", 1)),
            Assignment("bad", "H1001", Count("H", 1001)), Assignment("bad", "H600O600", Count("H", 600), Count("O", 600)),
            Assignment("bad", "", Count("H", 1)), Assignment("bad", "H", new ElementCount[] { null }) })
            Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = QuizKind.Formula,
                FormulaAssignments = new[] { bad } }, Catalog), "Malformed professor formula rejected");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = QuizKind.Formula,
            ActivityIds = new[] { "H2O" }, FormulaAssignments = options.FormulaAssignments }, Catalog), "Mixed preset and custom selection rejected");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable,
            FormulaAssignments = options.FormulaAssignments }, Catalog), "Formula payload on table quiz rejected");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = QuizKind.Formula,
            FormulaAssignments = new[] { options.FormulaAssignments[0], options.FormulaAssignments[0] } }, Catalog), "Duplicate professor formula IDs rejected");
    }

    private static void AtomTests()
    {
        // Independent expectations for the complete initial H-Ca curriculum.
        var shells = new[] { "1", "2", "2,1", "2,2", "2,3", "2,4", "2,5", "2,6", "2,7", "2,8",
            "2,8,1", "2,8,2", "2,8,3", "2,8,4", "2,8,5", "2,8,6", "2,8,7", "2,8,8", "2,8,8,1", "2,8,8,2" };
        foreach (var e in Catalog.Where(e => e.AtomicNumber <= 20))
        {
            var quiz = Atom(e.Symbol);
            var counts = shells[e.AtomicNumber - 1].Split(',').Select(int.Parse).ToArray();
            quiz.Submit(Electrons(quiz.Questions[0], counts));
            Check(quiz.Finish().Earned == 1, "Neutral " + e.Symbol + " shell population");
        }
        var oxygen = Atom("O");
        oxygen.Submit(Electrons(oxygen.Questions[0], 1, 7));
        Check(oxygen.Finish().Earned == 0, "Correct electron total in wrong shells fails");
        oxygen = Atom("O");
        oxygen.Submit(Electrons(oxygen.Questions[0], 2, 6, 1));
        Check(oxygen.Finish().Earned == 0, "Extra outer-shell electron fails");
        Check(Atom("Ca").Questions[0].Slots.Length == 4, "Four shell targets supported");
    }

    private static void ReactionTests()
    {
        Check(ActivityCatalog.Reactions.Count == 6, "Six reaction activities");
        Check(ActivityCatalog.Reactions.Any(r => r.Id == "virtual-explosion" && r.EffectCue == "contained-virtual-burst"),
            "Explosion is a deferred effect cue");
        foreach (var activity in ActivityCatalog.Reactions)
        {
            var quiz = Reaction(activity.Id);
            var q = quiz.Questions[0];
            var answer = Answer(q, "ingredients", activity.Ingredients);
            Check(q.Slots.SequenceEqual(new[] { "ingredients" }), "Only reagent slots: " + activity.Id);
            Check(q.AllowedTokens.All(id => id.StartsWith("reagent:")), "Only reagent choices: " + activity.Id);
            quiz.Submit(answer);
            Check(quiz.Finish().Earned == 1, "Reaction ingredients alone: " + activity.Id);
        }
        var copper = Reaction("copper-displacement");
        var copperQuestion = copper.Questions.Single();
        copper.Submit(Answer(copperQuestion, "ingredients", "reagent:iron", "reagent:copper-sulfate"));
        Check(copper.Finish().Earned == 1, "Iron and copper sulfate complete displacement");
        copper = Reaction("copper-displacement");
        copper.Submit(Answer(copper.Questions.Single(), "ingredients", "reagent:copper-sulfate"));
        Check(copper.Finish().Earned == 0, "Displacement requires iron");
        copper = Reaction("copper-displacement");
        copper.Submit(Answer(copper.Questions.Single(), "ingredients", "reagent:iron", "reagent:copper-sulfate", "reagent:vinegar"));
        Check(copper.Finish().Earned == 0, "Displacement rejects an extra reagent");
        var completeSet = QuizFactory.Create(new QuizOptions { Kind = QuizKind.Reaction }, Catalog);
        Check(completeSet.Questions.Count == 6 && completeSet.Questions.Any(q => q.Id == "reaction-copper-displacement"),
            "Complete reaction set includes displacement");
        var incorrect = Reaction("gas-bubbles");
        incorrect.Submit(Answer(incorrect.Questions[0], "ingredients", "reagent:baking-soda"));
        Check(incorrect.Finish().Earned == 0, "Missing reagent fails");
        foreach (string extra in new[] { "reagent:soap", "reagent:vinegar" })
        {
            incorrect = Reaction("gas-bubbles");
            incorrect.Submit(Answer(incorrect.Questions[0], "ingredients", "reagent:baking-soda", "reagent:vinegar", extra));
            Check(incorrect.Finish().Earned == 0, "Extra or duplicate reagent fails: " + extra);
        }
        incorrect = Reaction("gas-bubbles");
        Throws<ArgumentException>(() => incorrect.Submit(Answer(incorrect.Questions[0], "prediction", "outcome:carbon-dioxide")), "Removed prediction slot rejected");
        Throws<ArgumentException>(() => incorrect.Submit(Answer(incorrect.Questions[0], "ingredients", "outcome:carbon-dioxide")), "Outcome is not a reagent");
    }

    private static void PouringTests()
    {
        var quiz = Reaction("copper-displacement");
        var question = quiz.Questions.Single();
        var state = new ReactionPourState(question.AllowedTokens);
        Check(state.Remaining("reagent:iron") == 1 && state.Answer(question.Id).Placements.Length == 0, "Fresh tanks and empty beaker");
        state.Pour("reagent:iron", .25f, false);
        Check(state.Remaining("reagent:iron") == .75f && state.TotalReceived == 0, "Spill drains tank without recording an ingredient");
        state.Pour("reagent:iron", .25f, true);
        state.Pour("reagent:iron", .25f, true);
        Check(state.Received("reagent:iron") == .5f && state.Answer(question.Id).Placements.Length == 1, "Repeated pouring accumulates without duplicate ingredients");
        state.Pour("reagent:iron", 2, true);
        Check(state.Remaining("reagent:iron") == 0 && state.Received("reagent:iron") == .75f, "Cannot pour more than the tank contains");
        Check(state.Pour("reagent:iron", 1, true) == 0, "Empty tank cannot transfer");
        state.Pour("reagent:copper-sulfate", .3f, true);
        quiz.Submit(state.Answer(question.Id));
        Check(!quiz.IsFinished, "Pouring does not finish or reveal the score");
        Check(quiz.Finish().Earned == 1, "Poured ingredients use the existing grading flow");
        var other = new ReactionPourState(question.AllowedTokens);
        Check(other.TotalReceived == 0 && other.Remaining("reagent:iron") == 1, "New question or cleared beaker has independent full tanks");
        foreach (var id in question.AllowedTokens) other.Pour(id, 1, true);
        Check(other.TotalReceived == ReactionPourState.Capacity, "Beaker cannot exceed capacity");
        Check(other.Answer(question.Id).Placements.Length == (int)ReactionPourState.Capacity, "Overflow does not record ingredients outside the beaker");
        Throws<ArgumentOutOfRangeException>(() => state.Pour("reagent:iron", -1, true), "Negative pour rejected");
        Throws<ArgumentOutOfRangeException>(() => state.Pour("reagent:iron", float.NaN, true), "Invalid pour rejected");
        Throws<ArgumentOutOfRangeException>(() => state.Pour("reagent:iron", float.PositiveInfinity, true), "Infinite pour rejected");
        var contamination = new ReactionPourState(question.AllowedTokens);
        contamination.Pour("reagent:iron", .2f, true);
        contamination.Pour("reagent:copper-sulfate", .2f, true);
        contamination.Pour("reagent:vinegar", .01f, true);
        var wrong = Reaction("copper-displacement");
        wrong.Submit(contamination.Answer(wrong.Questions.Single().Id));
        Check(wrong.Finish().Earned == 0, "A wrong reagent remains in the mixture until cleared");
        var snapshot = contamination.Answer(question.Id);
        snapshot.Placements[0].TokenId = "changed";
        Check(contamination.Answer(question.Id).Placements.All(p => p.TokenId != "changed"), "Pour snapshots cannot mutate tank state");
    }

    private static void LifecycleTests()
    {
        var quiz = Formula("H2O");
        var q = quiz.Questions[0];
        Check(!quiz.IsFinished && quiz.AnsweredCount == 0, "Attempt starts empty");
        Check(typeof(QuizSession).GetMethod("Submit").ReturnType == typeof(void), "Submission returns no grading feedback");
        quiz.Submit(Answer(q, "atoms", "H"));
        quiz.Submit(Answer(q, "atoms", "O", "H", "H"));
        Check(quiz.AnsweredCount == 1, "Replacing answer does not double-count progress");
        quiz.ClearAnswer(q.Id);
        Check(quiz.AnsweredCount == 0, "Clear resets the answer");
        var answer = Answer(q, "atoms", "H", "H", "O");
        quiz.Submit(answer);
        answer.Placements[0].TokenId = "He";
        quiz.GetAnswer(q.Id).Placements[0].TokenId = "He";
        quiz.Questions[0].AllowedTokens[0] = "bad";
        var result = quiz.Finish();
        Check(result.Percent == 100, "External mutation cannot alter stored answer or questions");
        var timestamp = result.FinishedUtc;
        result.Questions[0].Earned = 0;
        result.Answers[0].Placements[0].TokenId = "bad";
        Check(quiz.Finish().Earned == 1 && quiz.Finish().FinishedUtc == timestamp, "Finish is idempotent with isolated result snapshots");
        Throws<InvalidOperationException>(() => quiz.Submit(Answer(q, "atoms", "H")), "Finished attempts reject edits");
        Throws<InvalidOperationException>(() => quiz.ClearAnswer(q.Id), "Finished attempts reject resets");
        var empty = Formula("H2O");
        Check(empty.Finish().Earned == 0 && !empty.Finish().Questions[0].Answered, "Unanswered questions score zero");
        Check(empty.AttemptId != quiz.AttemptId, "Retry uses independent attempt ID");
        var jsonOptions = new JsonSerializerOptions { IncludeFields = true };
        var json = JsonSerializer.Serialize(quiz.Finish(), jsonOptions);
        var roundTrip = JsonSerializer.Deserialize<QuizResult>(json, jsonOptions);
        Check(roundTrip.Earned == 1 && roundTrip.Answers[0].Placements.Length == 3, "Result DTO JSON round trip");
        var options = new QuizOptions { Kind = QuizKind.Formula, ActivityIds = new[] { "H2O" }, AssignmentId = "course-42" };
        var restored = JsonSerializer.Deserialize<QuizOptions>(JsonSerializer.Serialize(options, jsonOptions), jsonOptions);
        var restoredQuiz = QuizFactory.Create(restored, Catalog);
        restored.AssignmentId = "changed";
        Check(restoredQuiz.Finish().AssignmentId == "course-42", "Options round trip and assignment snapshot");
    }

    private static void ValidationTests()
    {
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { SchemaVersion = 2 }, Catalog), "Unknown schema");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = (QuizKind)99 }, Catalog), "Unknown mode");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { QuestionCount = -1 }, Catalog), "Negative count");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { QuestionCount = 500 }, Catalog), "Excess count");
        Throws<ArgumentException>(() => Formula("2O"), "Unsupported coefficient is not silently converted to O2");
        Throws<ArgumentException>(() => Atom("U"), "Unsupported atom shell exercise");
        Throws<ArgumentException>(() => Atom("Xx"), "Unknown element");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable,
            TableScope = TableScope.Symbols, Symbols = new[] { "H", "H" } }, Catalog), "Duplicate filter");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable,
            TableScope = TableScope.Categories }, Catalog), "Empty group scope");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable,
            TableScope = TableScope.RandomSubset }, Catalog), "Random scope requires count");
        Throws<ArgumentException>(() => QuizFactory.Create(new QuizOptions { Kind = QuizKind.PeriodicTable,
            Symbols = new[] { "H" } }, Catalog), "No silently ignored table filters");
        var quiz = Formula("H2O");
        var q = quiz.Questions[0];
        var duplicate = Answer(q, "atoms", "H", "H", "O");
        duplicate.Placements[1].InstanceId = duplicate.Placements[0].InstanceId;
        Throws<ArgumentException>(() => quiz.Submit(duplicate), "Repeated collider event cannot count object twice");
        Throws<ArgumentException>(() => quiz.Submit(Answer(q, "missing", "H")), "Unknown slot");
        Throws<ArgumentException>(() => quiz.Submit(Answer(q, "atoms", "unknown")), "Unknown token");
        Throws<ArgumentException>(() => quiz.Submit(new QuizAnswer { QuestionId = "missing" }), "Unknown question");
        Throws<ArgumentException>(() => quiz.Submit(new QuizAnswer { QuestionId = q.Id, Placements = null }), "Null payload");
    }

    private static QuizSession Formula(string id) => QuizFactory.Create(new QuizOptions {
        Kind = QuizKind.Formula, ActivityIds = new[] { id } }, Catalog);
    private static QuizSession Atom(string symbol) => QuizFactory.Create(new QuizOptions {
        Kind = QuizKind.ElectronShells, Symbols = new[] { symbol } }, Catalog);
    private static QuizSession Reaction(string id) => QuizFactory.Create(new QuizOptions {
        Kind = QuizKind.Reaction, ActivityIds = new[] { id } }, Catalog);
    private static QuizAnswer Answer(QuizQuestion q, string slot, params string[] tokens) => new QuizAnswer {
        QuestionId = q.Id, Placements = tokens.Select((t, i) => new TokenPlacement {
            InstanceId = "object-" + i, TokenId = t, SlotId = slot }).ToArray() };
    private static QuizAnswer Electrons(QuizQuestion q, params int[] shells)
    {
        int id = 0;
        return new QuizAnswer { QuestionId = q.Id, Placements = shells.SelectMany((count, shell) =>
            Enumerable.Range(0, count).Select(_ => new TokenPlacement { InstanceId = "electron-" + id++,
                TokenId = "electron", SlotId = "shell-" + (shell + 1) })).ToArray() };
    }
    private static void Check(bool condition, string name)
    { if (!condition) throw new Exception("FAIL: " + name); checks++; }
    private static void Throws<T>(Action action, string name) where T : Exception
    {
        try { action(); } catch (T) { checks++; return; }
        throw new Exception("FAIL: " + name + " should reject invalid input");
    }
}
