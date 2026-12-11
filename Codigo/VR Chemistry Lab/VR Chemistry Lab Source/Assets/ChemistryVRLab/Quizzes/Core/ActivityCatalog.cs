using System;
using System.Collections.Generic;
using System.Linq;

namespace ChemistryVRLab.Quizzes
{
    public sealed class ReactionActivity
    {
        public string Id { get; }
        public string Title { get; }
        public string EffectCue { get; }
        public string Equation { get; }
        public string SourceUrl { get; }
        internal string[] Ingredients { get; }
        internal string Outcome { get; }

        internal ReactionActivity(string id, string title, string cue, string equation,
            string source, string outcome, params string[] ingredients)
        {
            Id = id; Title = title; EffectCue = cue; Equation = equation;
            SourceUrl = source; Outcome = outcome; Ingredients = ingredients;
        }
    }

    public static class ActivityCatalog
    {
        public const string ContentVersion = "quiz-5-professor-formulas";

        // Effect cues select the experiment replay animation.
        public static IReadOnlyList<ReactionActivity> Reactions { get; } = Array.AsReadOnly(new[]
        {
            new ReactionActivity("gas-bubbles", "Carbon dioxide bubbles", "co2-bubbles",
                "NaHCO3 + CH3COOH -> CH3COONa + H2O + CO2",
                "https://www.acs.org/middleschoolchemistry/lessonplans/chapter6/lesson2.html",
                "outcome:carbon-dioxide", "reagent:baking-soda", "reagent:vinegar"),
            new ReactionActivity("oxygen-foam", "Oxygen foam", "oxygen-foam",
                "2H2O2 -> 2H2O + O2",
                "https://www.acs.org/middleschoolchemistry/lessonplans/chapter6/lesson5.html",
                "outcome:oxygen", "reagent:hydrogen-peroxide", "reagent:yeast-catalyst", "reagent:soap"),
            new ReactionActivity("neutralisation", "Acid-base colour change", "indicator-neutral",
                "HCl + NaOH -> NaCl + H2O",
                "https://edu.rsc.org/experiments/neutralisation-circles/702.article",
                "outcome:neutralisation", "reagent:hydrochloric-acid", "reagent:sodium-hydroxide", "reagent:indicator"),
            new ReactionActivity("precipitate", "Cloudy precipitate", "white-precipitate",
                "CaCl2 + 2NaHCO3 -> CaCO3 + 2NaCl + H2O + CO2",
                "https://www.acs.org/middleschoolchemistry/lessonplans/chapter6/lesson3.html",
                "outcome:calcium-carbonate", "reagent:calcium-chloride", "reagent:baking-soda"),
            new ReactionActivity("virtual-explosion", "Hydrogen-oxygen virtual explosion", "contained-virtual-burst",
                "2H2 + O2 -> 2H2O",
                "https://edu.rsc.org/experiments/exploding-bubbles-of-hydrogen-and-oxygen/752.article",
                "outcome:water-and-energy", "reagent:hydrogen", "reagent:oxygen"),
            new ReactionActivity("copper-displacement", "Copper displacement", "copper-deposit",
                "Fe + CuSO4 -> FeSO4 + Cu",
                "https://vlab.amrita.edu/repo/CHE/INC/Type_Of_Reaction_iron_nail_with_copper_new/manual.php",
                "outcome:copper", "reagent:iron", "reagent:copper-sulfate")
        });

        public static IReadOnlyDictionary<string, string> TokenLabels { get; } =
            new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(new Dictionary<string, string>
            {
                ["reagent:baking-soda"] = "Baking soda", ["reagent:vinegar"] = "Vinegar",
                ["reagent:hydrogen-peroxide"] = "Hydrogen peroxide", ["reagent:yeast-catalyst"] = "Yeast catalyst",
                ["reagent:soap"] = "Soap", ["reagent:hydrochloric-acid"] = "Hydrochloric acid",
                ["reagent:sodium-hydroxide"] = "Sodium hydroxide", ["reagent:indicator"] = "Indicator",
                ["reagent:calcium-chloride"] = "Calcium chloride", ["reagent:hydrogen"] = "Hydrogen",
                ["reagent:oxygen"] = "Oxygen", ["outcome:carbon-dioxide"] = "Carbon dioxide gas",
                ["outcome:oxygen"] = "Oxygen gas", ["outcome:neutralisation"] = "Acid-base neutralisation",
                ["outcome:calcium-carbonate"] = "Calcium carbonate solid",
                ["outcome:water-and-energy"] = "Water and released energy",
                ["reagent:iron"] = "Iron", ["reagent:copper-sulfate"] = "Copper(II) sulfate",
                ["outcome:copper"] = "Copper metal"
            });

        // Explicit compositions avoid interpreting display text as an arbitrary formula language.
        internal static readonly Dictionary<string, Requirement[]> Formulas = new Dictionary<string, Requirement[]>
        {
            ["H2O"] = Atoms("H", 2, "O", 1), ["CO2"] = Atoms("C", 1, "O", 2),
            ["NaCl"] = Atoms("Na", 1, "Cl", 1), ["O2"] = Atoms("O", 2),
            ["NH3"] = Atoms("N", 1, "H", 3), ["CH4"] = Atoms("C", 1, "H", 4),
            ["H2O2"] = Atoms("H", 2, "O", 2),
            ["CaCO3"] = new[] { new Requirement("atoms", "Ca"), new Requirement("atoms", "C"), new Requirement("atoms", "O", 3) }
        };

        // Neutral ground-state shell populations, H through Ca only.
        internal static readonly int[][] Shells =
        {
            new[] { 1 }, new[] { 2 }, new[] { 2, 1 }, new[] { 2, 2 }, new[] { 2, 3 },
            new[] { 2, 4 }, new[] { 2, 5 }, new[] { 2, 6 }, new[] { 2, 7 }, new[] { 2, 8 },
            new[] { 2, 8, 1 }, new[] { 2, 8, 2 }, new[] { 2, 8, 3 }, new[] { 2, 8, 4 },
            new[] { 2, 8, 5 }, new[] { 2, 8, 6 }, new[] { 2, 8, 7 }, new[] { 2, 8, 8 },
            new[] { 2, 8, 8, 1 }, new[] { 2, 8, 8, 2 }
        };

        private static Requirement[] Atoms(string first, int count, string second = null, int secondCount = 0)
        {
            return second == null ? new[] { new Requirement("atoms", first, count) } :
                new[] { new Requirement("atoms", first, count), new Requirement("atoms", second, secondCount) };
        }

        public static string[] FormulaIds() => Formulas.Keys.OrderBy(x => x, StringComparer.Ordinal).ToArray();
    }
}
