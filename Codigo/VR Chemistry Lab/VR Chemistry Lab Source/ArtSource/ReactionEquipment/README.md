# Reaction equipment model set

Created in Blender 5.2 for the Chemistry VR Lab reaction station.

- `ReactionEquipment.blend`: editable meshes and a studio presentation scene.
- `ReactionEquipment-preview.png`: Blender studio render; Unity uses the lab's existing lighting.
- `ReactionEquipment-inUnity.png`: verified in-game reaction station with the new models.
- `build_reaction_equipment.py`: reproducible geometry, materials, FBX exports and studio render.
- `mesh-stats.json`: triangle counts and material sections.

Unity loads the four FBX files from `Assets/ChemistryVRLab/Quizzes/Resources/ReactionModels`.
The runtime retains the previous procedural shapes as a fallback if an export is missing.
No Blender installation is required to load these FBX assets in Unity or on Quest.

| Asset | Triangles | Sections | Purpose |
| --- | ---: | ---: | --- |
| ReagentCanister | 4,280 | 4 | Beveled sealed bottle, gripped cap, recessed front/back labels |
| ReactionVessel | 3,528 | 5 | Hollow glass wall, rolled rim, metal shoe and side handles |
| ContainmentFrame | 4,104 | 5 | Open frame, reinforced corners, service modules and inset trims |
| ReagentDock | 1,284 | 4 | Socket collar, guide jaws and status strip |

The game exports use metres and local origins matching the existing stations. In the
Blender presentation scene the canister is enlarged 3x and props are separated for
inspection. The exports are produced **before** those presentation transforms and
contain no camera, lights, floor or reactions. The vessel's origin is at the existing
reaction-effect origin, not its base. The canister origin matches the grab point.

Unity's narrowly scoped `ReactionModelImporter` configures material subassets for the
built-in renderer: opaque ceramic/metal, translucent glass and flat coloured accents.
There is no emissive HDR lighting. The material subassets are shared across instances.
Labels remain dynamic Unity text so every reagent keeps its correct name. Grabbing
uses a simple capsule collider; the frame uses six box colliders, not mesh collision.
The vessel and docking collars are decorative and do not obstruct the snap targets.

## Rebuilding generated assets

Run from the project root:

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.2/blender.exe' --background --python-exit-code 1 --python ArtSource/ReactionEquipment/build_reaction_equipment.py
```

This regenerates the FBX files and studio `.blend` from the Python source. Save manual
Blender edits to a separate file before regenerating, or incorporate them into the
generator. When exporting a manually edited prop, undo its studio position/scale and
retain the native dimensions/origin. Preserve material names (`Lab_Ceramic`, `Lab_Steel`,
`Lab_Graphite`, `Lab_Teal`, `Lab_Amber`, `Lab_Glass`) for the Unity importer.

Pre-change script backup: `Backups/BeforeReactionModels-20261026`.
