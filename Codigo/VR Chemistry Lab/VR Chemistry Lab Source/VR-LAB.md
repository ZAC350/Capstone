# Expanded Chemistry VR Lab

## Scene and backups

- Entry scene: `Assets/ChemistryVRLab/Scenes/ChemistryVRLab_Expanded.unity`.
- The original `ChemistryVRLab.unity` and Save 1 are preserved.
- Before-integration backup: `Backups/BeforeQuizIntegration-20261020-225228`.
- Before-XR backup: `Backups/BeforeXRControls-20261020-231104`.
- Main room is 30 x 26 metres, with a separate 22 x 20 metre quiz wing to the right.
- Player starts facing the existing periodic table. The original pedestal gallery is behind them.
- `Chemistry VR Lab > Build Expanded Lab and Quiz Wing` regenerates only the expanded scene
  from the original. Make a copy before rebuilding if you have hand-edited the expanded scene.

## Controls

The expanded scene uses Unity's XRI 3.5.1 Hands Interaction Demo rig, including
controller/hand modality switching, tracked poses, near/far selection and grabs.
The desktop camera is disabled while XR is active. Brightness protection remains active.

Choose the mode before Play under `Chemistry VR Lab > Controls`:

- **Automatic - Headset or PC XR Simulator**: headset when detected, otherwise simulated XR.
- **PC XR Simulator**: test the real XR rig with simulated devices.
- **Connected Headset**: use headset tracking, with no mouse-driven camera or simulator.
- **PC Mouse and Keyboard Preview**: retain the old PC preview for layout checks.

Android always uses headset mode. Controller profiles cover Quest 2, Quest Pro and
Quest 3; OpenXR hand tracking and Meta hand aim are enabled. Actual device testing
is still required before shipping. A PC headset test requires a working OpenXR runtime.

Default controller rig: left stick moves, right stick snap-turns 30 degrees, grips
select/grab interactables. The rig also provides teleport rays and both room floors
are teleport surfaces. Keep the physical play area clear; room-scale motion remains tracked.
Hands use the imported rig's near grab/poke and far pinch interactions. Hardware tracking,
gesture reliability and locomotion comfort must be checked on the target headset.

PC XR simulator bindings (from the imported sample):

- Tab cycles FPS/device manipulation; brackets select left/right devices.
- Press a bracket twice to switch controller/hand simulation.
- WASD translates the manipulated device; right mouse toggles mouse-look.
- G simulates controller grip; T simulates trigger.
- I/J/K/L simulate the thumbstick in controller mode.
- In hand mode, M is pinch, K grab, N poke, O open.
- X opens the simulator action menu; Y opens input selection.

Mouse controls belong to the simulator when XR is active, and do not also click the old
exhibit buttons. Quiz XR callbacks defer rebuilding until after interaction events.

## Quizzes

Walk through the proximity-operated door on the right side of the exhibit room.
Choose an activity and assignment. No correctness or score is shown until Finish.

1. Reactions: choose the required reagent tokens. Six activities include
   a contained virtual hydrogen/oxygen burst. Visual demonstrations unlock after finishing.
   These are simulations, not real-world preparation or ignition instructions.
2. Periodic table: all 118 cells, first 20, an element category, or a random ten-cell subset.
   Grab a symbol and release at a target. Moving/removing a placed tile updates the answer.
3. Formula builder: prompts such as H2O require exact atom counts; extras are incorrect.
   This assesses composition, not molecular bonding. `2O` and `O2` are not interchangeable.
4. Electron shells: neutral atoms H through Ca, graded by total and shell distribution.

The available-token tray is paginated. Tokens can be ray-grabbed or selected and placed
using a target. Invalid physical drops return to the tray. Finish and Exit ask for confirmation.
Unanswered questions score zero. Retry creates a new attempt.

## Future website integration

Live code: `Assets/ChemistryVRLab/Quizzes/Core`, `UnityBridge`, and `Runtime`.
An adapter can call `QuizRoomController.Begin(QuizOptions)` and subscribe to `Completed`.
`LastResultJson` exposes a completed result locally. No authentication, networking,
database, uploads, or learner identifiers have been added. Server-side grading should
independently validate submitted answers when that integration is designed.

## Sci-Fi Art Pass

The expanded scene's `07 Sci-Fi Art Pass` hierarchy adds the imported white wall
modules, textured console banks, vents, deck plates, ceiling cassettes, service cabinets,
and the assessment doorway surround. Imported HDRP/base textures and normal maps are
converted to separate built-in materials without modifying the asset packs. Imported
lights are disabled and the new light lenses are bounded unlit surfaces, with no bloom.
Both rooms share the same architecture palette. The exhibit's 133 checked button and
pedestal transforms are preserved.

`Chemistry VR Lab > Art > Apply Sci-Fi Style to Expanded Scene` updates this dedicated
visual hierarchy in place and backs up the scene first. It never targets the original
scene or Save 1. The expanded scene builder also includes the art pass on future rebuilds.
Asset inspection output: `Verification/SciFiArtPass/module-inspection.png`.

## Physical Quiz Stations and Sprint

Periodic-table and formula activities now build freestanding 3D stations at runtime.
The blank table uses thick, two-sided symbol blocks and neutral recessed slots. The
formula bench uses grab-enabled atom spheres and 40 independent placement sockets.
Occupied sockets reject additional pieces without revealing correctness; invalid drops
return pieces to their last valid position. Remove and confirmed Clear answer restore
pieces to the supply. Formula sockets are presentation only, not molecular bonds.
Reaction activities use an open beaker and grab-enabled reagent tanks. Hold a tank,
position its spout over the beaker, and tilt beyond about 63 degrees to transfer.
Straightening or releasing the tank stops the flow. Liquids stream, solids tip out
as granules, and gas markers visualize transfer without representing liquid gas.
Tank contents stay level while tilted. Releasing a tank returns it to the supply.

Only material that reaches the beaker enters the answer. Spills still drain the tank.
Repeated pours of one reagent count as one ingredient, since this activity grades
ingredient identity rather than volume or stoichiometric ratios. Wrong ingredients
remain until Clear beaker empties the mixture and refills all tanks. Question and
supply-page changes preserve each question's tank levels and beaker contents.

PC mouse preview: hold the left mouse button on a tank, move it over the beaker,
and scroll up/down to tilt/straighten it. Release to return it to its supply position.
Headset and XR simulator controls use the tank's tracked grab position and rotation.

Results use content version `quiz-5-professor-formulas`. Assessment shows transferred ingredients,
not reaction effects or correctness. All six reaction replays unlock after Finish.
The pouring and gas markers are bounded visual simulations, not fluid dynamics.

The reagent-only revision passed 149 Unity scene/quiz checks, including all five correct
ingredient sets, missing/wrong/extra/duplicate ingredients, and rejection of obsolete
prediction submissions. Backup: `Backups/BeforeReagentOnlyReactions-20261021-002141`.

Electron activities use a freestanding holographic shell model with a volumetric nucleus,
three wire meridians per shell, spatial snap points, and grabbable electron spheres.
Electrons can be moved between shells, removed, and restored across question changes.
The rings are a shell-population teaching model, not literal electron trajectories;
the nucleus is schematic rather than isotope-specific.
All shells offer the same number of placement points to avoid giving away the answer.
Quiz selection, confirmation, and final scores remain on screens; the four activities
themselves now use physical objects in the room.

VR sprint: hold the left thumbstick click while moving. Speed ramps from the existing
walking speed to twice that speed, then returns when released. PC preview retains
Shift sprint; the XR simulator also accepts left Shift. Teleportation is unchanged.
Hand-only locomotion is unchanged; sprint currently needs a controller or simulator.
Switching away from the XR rig restores its original movement speeds.

Backup before this pass: `Backups/BeforePhysicalQuizzes-20261020-234542`.
Backup before the reaction/electron pass: `Backups/BeforeAllPhysicalQuizzes-20261020-235757`.
The existing exhibit, original scene, and Save 1 are not rebuilt by these changes.

## Verification Commands

### Study archive and reaction polish (2026-10-26)

The expanded lab now creates a freestanding LAB ARCHIVE in the main exhibition at
world `(10, 0, -5)`. Its four topic buttons browse 19 pages covering station controls,
periodic-table organisation, formula notation, neutral shells for H through Ca, and
the reagent roles behind all six reactions. It persists across quiz changes and has
XR-selectable navigation. Element information panels explicitly show the neutral
electron count alongside their existing shell populations.

Reaction replays use a graduated transparent vessel, rising gas bubbles, growing foam,
an indicator transition, suspended/settling precipitate, and a contained energy burst
followed by schematic droplets. Pause / Resume and Restart affect the visual replay
only. Effects use a fixed pool of at most 48 particles, no new lights, no bloom and
no HDR emission. Assessment still uses sealed dockable reagent bottles and reveals
scores/demonstrations only after Finish. These are schematic effects, not fluid simulations.

Teacher materials, outside Assets and not included in the player UI:
- `Teaching/Reaction-Quiz-Answer-Key.md`: exact accepted bottle sets, equations,
  reagent roles, source links and marking rules.
- `Teaching/Study-Coverage.md`: where students can learn each assessed concept.

Backup: `Backups/BeforeStudyAndReactionPolish-20261026-174149`.
The original scene and Save 1 remain unchanged; no scene rebuild is required.

Verification for this revision: 213 scene/quiz checks and 35 XR simulator checks
passed on 2026-10-26. Coverage includes all 19 archive pages fitting their panels,
topic/page navigation through XRI events, the five reagent answers, replay pause/reset,
precipitate visibility, element-info text fitting, and rendered glare checks. Saved
screenshots were visually inspected. Quest hardware and hand tracking remain untested.
Windows Application Control reports a blocked AR Foundation simulation plugin during
editor startup; the XRI device simulator checks nevertheless pass. No security settings
were changed.

### Blender reaction equipment (2026-10-26)

The reaction station loads four custom Blender exports from
`Assets/ChemistryVRLab/Quizzes/Resources/ReactionModels`: ReagentCanister,
ReactionVessel, ContainmentFrame and ReagentDock. They replace the visual primitives
while keeping dynamic reagent names, quiz scoring, snap positions and reaction effects.
The chamber retains six simple box colliders; bottles use capsule grab volumes. Glass
does not cast shadows, and no model material enables HDR emission. Material subassets
are shared across repeated model instances. Procedural geometry remains as a fallback.

Editable source, studio render, export generator and model statistics are in
`ArtSource/ReactionEquipment`. The `.blend` stays outside Assets so Unity consumes the
FBX exports directly. The studio scene enlarges the bottle for presentation; exported
geometry has the correct metre scale. See its README before manually re-exporting.

Backup before integration: `Backups/BeforeReactionModels-20261026`.

Verified in Unity on 2026-10-26: 226 scene/quiz checks and 35 XR simulator checks pass.
The added checks confirm all four imported meshes are used, upright and correctly
scaled, with non-emissive materials and frame collisions. Screenshots confirm readable
reagent labels and visible reaction effects. The XR suite exercises bottle grab/release
and docking. Real Quest performance and hand tracking still need hardware testing.
Studio and in-game previews are saved in `ArtSource/ReactionEquipment`.

### Running the checks

- `Chemistry VR Lab > Verify Expanded Lab in Play Mode`: scene, doorway, four quiz types,
  scoring, moving/removing tokens, text bounds, and rendering/white-glare checks.
- `Chemistry VR Lab > Verify XR Controls in Play Mode`: simulated HMD/controllers,
  camera exclusivity, hand references, teleport surfaces, XRI select/grab/release events,
  invalid drops and rendered XR camera checks.
- Reports/screenshots are under `Verification/QuizIntegration` and `Verification/XRIntegration`.
- Both checks exit Play Mode and restore the previous control-mode preference.
- These checks do not replace Quest hardware performance, comfort, or hand-tracking testing.

The first physical-station pass passed 104 scene/quiz checks and 24 XR simulator checks.
The reaction/electron extension passed 135 scene/quiz checks and 33 XR simulator checks.
It adds scoring coverage for all five reactions, spatial
shell geometry, moving electrons between shells, and XRI bottle/electron grab-release.
Sprint speed ramp/release is exercised programmatically; the physical Quest thumbstick
and hand tracking still require headset testing. One simulator run failed the initial
standing-height check; a repeat passed without a runtime camera change. Keep headset
spawn-height checks in the hardware test plan.

## Copper displacement

The sixth reaction uses iron and copper(II) sulfate. Its completed-attempt replay shows copper depositing on iron as the solution changes from blue to pale green: `Fe + CuSO4 -> FeSO4 + Cu`. It uses the existing reagent station and replay controls. The lab archive includes the corresponding study page.

## Website-assigned elements and formulas

The website can assign any of the 118 elements to the periodic-table quiz through
`QuizOptions.Symbols` with `TableScope.Symbols`, or use `TableScope.All` for all 118.
Professor-defined formulas use `QuizOptions.FormulaAssignments`, with a display
formula and exact per-element atom counts. They are not limited to the local demo
presets. Large assignments paginate the assembly sockets in groups of 40, up to
1000 atom pieces per formula. The activity assesses composition, not bonding or
structure. The professor-selection interface belongs to the future website.
See `docs/integration.md` for the payload and validation requirements.