# Quiz lab: original staged foundation

Integration update (2026-10-20): the live implementation is now under
`Assets/ChemistryVRLab/Quizzes`. The expanded scene, doorway, local quiz menus,
visual effects, and XR setup are implemented there. See `VR-LAB.md` at the project root.
The tests in this directory now compile the live Core and UnityBridge files.
The remaining staged source files and notes below are historical design references,
not a second source of truth. Website/database integration remains deferred.

## Agreed behaviour

- The eventual quiz lab is entered through a door from the existing exhibit.
- Players select a quiz. Its options can later come from a website/database assignment.
- Placement can be revised before finishing. No live correctness, hints, or score.
- Finish locks the attempt and returns the final score. Unanswered questions score zero.
- Formula prompts show formulas such as `H2O`, not common names such as Water.
- Electron tasks use neutral atoms H through Ca and check both total and shell placement.
- Door, room geometry, sound, effects, XR controls, and website connection are deferred.

## Prepared scripts

`Core/QuizData.cs`: serializable options, player-facing questions, placement answers,
and completed results. Public-field DTOs can be serialized by Unity JsonUtility later.

`Core/ActivityCatalog.cs`: five proposed reaction activities, labelled reagent/outcome
tokens, eight formula exercises, and first-20-element shell distributions.

`Core/QuizFactory.cs`: validates a configuration and creates an attempt. Supports all
elements, category lists, explicit symbol lists, and seeded random table subsets.

`Core/QuizSession.cs`: keeps answer snapshots, supports replacement/removal, rejects
duplicate object instances in an answer, and grades only on Finish. Returns detached
copies so UI changes cannot accidentally mutate stored answers. Finish is idempotent;
new attempts get new IDs.

`UnityBridge/ExistingElementCatalog.cs`: reads the existing 118-element library. Uses
visual table coordinates for f-block rows, not the repeated chemical group number.
Nothing runs automatically; the eventual quiz room must call the adapter explicitly.

## Proposed reactions

All five are virtual teaching activities. For this draft, the player selects reagent
tokens and predicts the outcome. One token represents choosing a reagent, not a measured
quantity. Catalysts, soap, and indicators are supporting choices, not stoichiometric
reactants. Each activity has a deferred visual-effect ID; no effects run in this code.

| Activity ID | Activity | Intended virtual appearance | Learning target |
| --- | --- | --- | --- |
| `gas-bubbles` | Baking soda and vinegar | Gas bubbles | Carbon dioxide production |
| `oxygen-foam` | Catalysed peroxide decomposition, with soap | Rising foam | Oxygen production; catalyst role |
| `neutralisation` | Acid-base reaction with an indicator | Indicator colour change | Neutralisation |
| `precipitate` | Calcium chloride and bicarbonate | Cloudy white solid and gas bubbles | Calcium carbonate precipitation |
| `virtual-explosion` | Hydrogen-oxygen reaction | Contained virtual burst | Water formation and energy release |

These are proposals, easily replaceable before scene integration. The catalog includes
balanced equations and source links, but no real-world quantities, preparation steps,
or ignition instructions. A future renderer can preview the fixed activity or play it
after submission; it must not reveal whether the player's answer is right before Finish.
The UI should not expose the catalog's answer equations during a scored attempt.

Sources for the content:

- [ACS: baking soda and vinegar](https://www.acs.org/middleschoolchemistry/lessonplans/chapter6/lesson2.html)
- [ACS: catalytic decomposition](https://www.acs.org/middleschoolchemistry/lessonplans/chapter6/lesson5.html)
- [RSC: indicator and neutralisation](https://edu.rsc.org/experiments/neutralisation-circles/702.article)
- [ACS: forming a precipitate](https://www.acs.org/middleschoolchemistry/lessonplans/chapter6/lesson3.html)
- [RSC: hydrogen-oxygen reaction](https://edu.rsc.org/experiments/exploding-bubbles-of-hydrogen-and-oxygen/752.article)

## Draft grading rules

Each periodic-table target cell is one question worth one point. Its coordinate is
public; the correct symbol is private to the grading plan. The full table has 118 points;
a ten-cell subset has ten. When rendering a subset, the room can display the rest of
the table filled or inactive. The available tray contains exactly the target symbols.

Each formula, atom, or reaction task is one point. A formula needs the exact atom counts;
missing, wrong, or extra atoms earn zero. Atom tasks need every electron in the correct
shell, including zero electrons in unused shells. Reactions require the selected
ingredients plus one correct outcome prediction. No time bonus or attempt penalty.
Questions can be answered in any order. No partial credit within these three task types.

Formula placement initially checks composition, not molecular geometry or bonding.
The bank contains `H2O`, `CO2`, `NaCl`, `O2`, `NH3`, `CH4`, `H2O2`, and `CaCO3`.
NaCl and CaCO3 represent formula-unit composition, not individual covalent molecules.
`2O` means two separate oxygen atoms; `O2` denotes an oxygen molecule. They are not
interchangeable prompt strings. Arbitrary formula parsing is intentionally absent:
new exercises require an explicit, reviewed formula and atom-count entry.

## Future integration sequence

1. When authorized to integrate, import only `Core` and `UnityBridge` under
   `Assets/ChemistryVRLab/Quizzes`. Keep tests, project files, and build output outside Assets.
2. The room/menu obtains a `QuizOptions` instance locally or from a later API adapter.
3. Call `QuizFactory.Create(options, ExistingElementCatalog.Read())`.
4. Render `session.Questions`. Spawn a blank board, collection area, or shell targets
   according to the question kind. Use the existing exhibit's data without moving it.
5. On grab/release, snap, undo, or removal, send the complete current answer through
   `session.Submit`. Give each physical token a stable unique InstanceId. One token must
   occupy only one target at a time; moving it between table cells updates both answers.
6. Use `GetAnswer` to restore placements when changing questions. `ClearAnswer` empties
   a question. Treat Submit exceptions as malformed integration input, not a wrong-answer
   hint. Valid but incorrect placements are accepted silently.
7. Finish calls `session.Finish()` and displays Earned/Possible and Percent. Do not display
   per-question feedback until this point. Disable further placement changes afterward.
8. A retry calls the factory again. Exiting without finishing discards the session;
   draft persistence can be added when website requirements are known.
9. Send the completed result to the future API only when that integration is defined.
   No network calls, credentials, database schema, or uploads exist in this draft.

Example local configuration and lifecycle:

```csharp
var options = new QuizOptions {
    Kind = QuizKind.PeriodicTable,
    TableScope = TableScope.Categories,
    Categories = new[] { "NobleGas", "AlkaliMetal" },
    AssignmentId = "local-group-quiz",
    Seed = 42
};
var session = QuizFactory.Create(options, ExistingElementCatalog.Read());
// Present questions and submit placement snapshots here.
QuizResult finalResult = session.Finish();
```

## Website/database handoff, later

SchemaVersion is currently 1. AssignmentId is an opaque external reference; ContentVersion
identifies the draft bank. Results include AttemptId, timestamps, seed, question IDs,
answer snapshots, and final grading. The server should verify answers itself for recorded
assessments; the local score is not an authoritative server grade. Keep real authentication
and learner identity in the future API layer. No final backend contract is imposed yet.

Configuration fields:

| Field | Meaning |
| --- | --- |
| Kind | Reaction=0, PeriodicTable=1, Formula=2, ElectronShells=3 |
| TableScope | All=0, Categories=1, Symbols=2, RandomSubset=3 |
| Categories | Exact existing enum names, e.g. NobleGas, AlkaliMetal |
| Symbols | Explicit table targets, or H-Ca atom tasks |
| ActivityIds | Reaction IDs above, or formula strings |
| QuestionCount | 0 for all eligible tasks, otherwise a positive count |
| Seed / Shuffle | Repeatable selection/order on the same runtime |

Filters are validated: unknown/duplicate IDs, empty required selections, unsupported
versions, and impossible question counts are rejected rather than silently substituted.
RandomSubset requires QuestionCount greater than zero and samples even if Shuffle is false.
The table inherits the current library's category assignments, including Unknown for
some superheavy elements. Category filtering follows that project convention.
Enum values above are numeric in default Unity JsonUtility output; changing them later
requires a schema version change. The exact selected question IDs are in the result;
do not rely on a seed alone for cross-runtime replay.

## Verification

The standalone tests compile the real element library/record and bridge. A test-only
Unity Color stand-in lets the data tests run without opening Unity; it does not test rendering.
The separate UnityCompileCheck project compiles against the actual Unity CoreModule assembly
using .NET Standard 2.1, without the stand-in. No third-party packages are required.

Run in PowerShell from the project root:

```powershell
$dotnet = 'C:/Program Files/Unity/Hub/Editor/6000.5.9f1/Editor/Data/DotNetSdk/dotnet.exe'
& $dotnet run --project StagedFeatures/QuizLab/Tests/QuizLab.Tests.csproj --configuration Release
& $dotnet build StagedFeatures/QuizLab/Tests/UnityCompileCheck.csproj --configuration Release
```

Current tests cover table coordinates and category/explicit/random selection, atom totals
and shell placements, formula counts, all five reaction definitions, final-only scoring,
duplicate object IDs, mutation isolation, repeat Finish, retries, and DTO JSON round trips.
JSON checks use System.Text.Json with public fields; Unity JsonUtility round-trip, VR input,
Quest build, effects, and visual layout remain to be tested during integration.
