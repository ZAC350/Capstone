# Chemistry VR Lab

Unity chemistry exhibits and four assessment activities: reactions, periodic table, formulas, and electron shells.

## Open the lab

Clone with GitHub Desktop or Git with Git LFS installed so the model files download correctly. For an existing command-line clone, run `git lfs install` followed by `git lfs pull` from the repository root. Do not copy only the small LFS pointer files into Unity.

1. Install Unity **6000.5.9f1** through Unity Hub, with Android Build Support for Quest builds.
2. Add this repository root as a Unity project. Let Unity restore packages and import assets.
3. Open `Assets/ChemistryVRLab/Scenes/ChemistryVRLab_Expanded.unity` and press Play.
4. Select the input mode under **Chemistry VR Lab > Controls**. Use a connected headset or the PC XR simulator.

The scenes are already saved; no scene-generation command is needed. Blender must be available for Unity to import the `.blend` models. See [lab controls and activities](VR-LAB.md).

## Repository layout

| Folder | Contents |
| --- | --- |
| `Assets/`, `Packages/`, `ProjectSettings/` | Unity project; keep asset `.meta` files committed |
| `website/` | Partner's website source |
| `backend/` | Partner's server and API source |
| `database/` | Database schema, migrations, and non-sensitive seed data |
| `docs/` | Integration agreement and setup notes |
| `StagedFeatures/QuizLab/Tests/` | Quiz regression checks against the live Unity core |
| `ArtSource/` | Editable art sources |

Unity stays at the repository root so existing asset paths remain valid. Upload the website's source into `website/` without its own `.git` folder or installed dependencies. Keep actual database files, credentials, and production data out of Git.

## Integration

See [the integration guide](docs/integration.md). The lab currently runs locally; website login, API transport, and database persistence are not implemented. The reserved folders do not make a live connection by themselves.

The website can assign any of the 118 periodic-table elements and supply custom formula labels with exact atom counts through `QuizOptions.FormulaAssignments`. Formula assignments are not limited to the demo presets; up to 1,000 atom pieces are supported with paged assembly slots. The professor's selection interface will be implemented on the website later.

## Checks

With .NET 8 installed:

```sh
dotnet run --project StagedFeatures/QuizLab/Tests/QuizLab.Tests.csproj
```

Also open the expanded scene in Unity, check the Console, and test all four activities and target-headset controls before release. Standalone quiz checks do not validate scene rendering or XR hardware.

Commit source files, package manifests and lockfiles, project settings, and asset metadata. Do not commit Unity caches, local backups, build output, or secrets. Preserve third-party asset notices and confirm redistribution rights before making the repository public.
