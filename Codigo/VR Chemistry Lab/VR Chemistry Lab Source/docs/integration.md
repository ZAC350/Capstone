# Website, lab, and database integration

## Current boundary

Unity and the website will be separate clients of the backend. The backend connects to the database. No network connection is currently implemented in the lab.

The existing Unity entry point is `Assets/ChemistryVRLab/Quizzes/Runtime/QuizRoomController.cs`:

- Call `Begin(QuizOptions)` to start an assignment.
- Subscribe to `Completed` to receive a `QuizResult`; unsubscribe when the adapter is disabled.
- `LastResultJson` serializes the most recent result with Unity `JsonUtility`.
- The authoritative field definitions are in `Assets/ChemistryVRLab/Quizzes/Core/QuizData.cs`.

JSON uses the exact PascalCase field names in those classes. Enums serialize as integers: `QuizKind` is Reaction=0, PeriodicTable=1, Formula=2, ElectronShells=3. `TableScope` is All=0, Categories=1, Symbols=2, RandomSubset=3. Both options and results currently use `SchemaVersion` 1.

## Professor-selected assignments

The website will own the professor's selection interface. Unity accepts the resulting
assignment through `QuizRoomController.Begin(QuizOptions)`; no professor-selection UI
or network transport has been added to the lab.

**Periodic table:** all 118 element symbols (H through Og) are supported. Use
`Kind = 1` and `TableScope = 0` for the entire table, or `TableScope = 2` with a
`Symbols` array for any professor-selected subset. Leave `QuestionCount = 0` to
include the entire supplied selection. `Shuffle = false` preserves atomic-number order.

**Formulas:** send `Kind = 2` and `FormulaAssignments`, rather than selecting from
the demo presets in `ActivityIds`. Each entry supplies a stable `Id`, a display
`Formula`, and exact `Atoms` counts using the same 118 element symbols. For example:

```json
{
  "SchemaVersion": 1,
  "AssignmentId": "class-12-formulas",
  "Kind": 2,
  "TableScope": 0,
  "Categories": [],
  "Symbols": [],
  "ActivityIds": [],
  "FormulaAssignments": [
    {
      "Id": "calcium-hydroxide",
      "Formula": "Ca(OH)2",
      "Atoms": [
        { "Symbol": "Ca", "Count": 1 },
        { "Symbol": "O", "Count": 2 },
        { "Symbol": "H", "Count": 2 }
      ]
    }
  ],
  "QuestionCount": 0,
  "Seed": 1,
  "Shuffle": false
}
```

The display label is not parsed as chemistry. This permits grouped, condensed,
hydrate, or charged notation without requiring a universal notation parser in the
VR client. The website/backend must validate that the supplied composition matches
the displayed formula. For example, `CuSO4·5H2O` needs Cu=1, S=1, O=9, H=10.
This activity grades elemental composition, not bonds, structure, isotope identity,
charge, or whether a compound is chemically feasible. Variable compositions must
be resolved to concrete integer atom counts before assignment.

Current interactive limits: 1–1000 atoms per formula, positive integer counts,
each symbol listed once, and unique IDs. IDs and display labels are limited to
128 characters each. Large
formulas use pages of 40 physical sockets so every required atom can be placed.
All 118 element types remain available as choices. Existing `ActivityIds` presets
still work when `FormulaAssignments` is empty; combining both is rejected.
`QuestionCount`, `Seed`, and `Shuffle` also apply to custom formula assignments.
Completed results identify questions as `formula-<Id>`; keep the assignment's
formula labels and atom counts in the backend so results can be interpreted later.

## Proposed API to agree before implementation

| Route | Purpose |
| --- | --- |
| `GET /api/v1/assignments/{id}` | Return authorized `QuizOptions` for an assignment |
| `POST /api/v1/attempts` | Accept a completed `QuizResult` |
| `GET /api/v1/assignments/{id}/results` | Return results the signed-in user is authorized to view |

These routes are a proposal, not working endpoints. Choose the backend framework, database engine, deployment URLs, and login flow together before implementing them.

The server must derive the learner identity from authentication, check assignment access, validate schema and content versions, and independently validate answers and scores. Treat `AttemptId` as an idempotency key scoped to the authenticated learner so retries cannot duplicate a submission. Preserve UTC timestamps, `AssignmentId`, `ContentVersion`, `Seed`, and the individual answers for review.

Configure the API URL per environment. Keep database credentials on the server, use HTTPS outside local development, and configure website CORS for the deployed website origin. Do not place permanent service secrets in Unity builds or browser code.

## Connection checklist

1. Upload the partner's source into `website/`, `backend/`, and `database/` and document local startup commands.
2. Agree authentication and the versioned request/response contract above.
3. Implement and test backend storage, authorization, validation, and duplicate-submission handling.
4. Add a Unity adapter that loads assignments and submits `Completed` results, with visible failure/retry behavior.
5. Test one complete assignment from website setup through headset completion to the website results view, including offline failure and a repeated submission.
