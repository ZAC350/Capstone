# Partner handoff: login, lab presentation and element exhibits

## Included changes

- Login uses a world-space panel, virtual keyboard and a 3D arrival room; Android uses the existing XR rig. The server address is configurable and saved per device. Login, quiz configuration and grade submission share that address. Requests have a 15-second timeout.
- The expanded lab receives consistent structural finishes, signage and floor directions. The LAB ARCHIVE screen sits beside the assessment doorway, facing into the main lab.
- Both element display sets now use 236 Blender-authored FBX models covering all 118 elements. The same Resources assets load in the editor and Android. New props use shared materials and fitted grab colliders. Original assets remain as fallbacks.
- Editable sources and the repeatable Blender generator are in ArtSource/ElementExhibits.

## After pulling

1. Open the project with Unity 6000.5.9f1 and allow the first import to finish. Adding the model importer can trigger a lengthy reimport of older Blender assets. The project still contains original .blend assets; keep Blender installed for those imports. The new exhibit exports are already included as FBX and do not need regeneration.
2. Outside Play Mode, run Chemistry VR Lab > Preview Whole-Lab Polish (Ctrl+Shift+F8) or Preview Element Models (Ctrl+Shift+F9). Each enters desktop Play Mode and writes captures/reports under the ignored Verification folder. Exit Play Mode between commands.
3. Build a fresh Android APK with Login first and ChemistryVRLab_Expanded included. Reinstall it on the Meta headset.
4. Run the backend and enter its reachable computer/network address in the login screen. Do not use localhost on the standalone headset. No backend implementation is supplied by this change. See HEADSET-LOGIN.md for setup and the integration checklist.
5. On the headset, verify login and scene transition, tracking, keyboard/pointers, element selection/grabbing, quiz configuration and grade submission. Check frame rate and text readability. If startup still hangs, capture Android logcat; the original headset black screen was not reproduced locally.

## Verified locally

- Unity import and script compilation completed.
- Whole-lab preview passed: 564 structural renderers updated, four existing lights tuned, quiz menu present and no active colliders added by decorative objects. Archive placement and screenshots were checked.
- Element preview passed for all 118 selections and all 236 model assets: Standard materials, fewer than 10,000 triangles per model, and fitted colliders/rigidbodies/XR grab components. All eight catalog pages and the copper pair under actual gallery lighting were reviewed.
- Largest authored model: 9,016 triangles; maximum five material sections per model.

## Remaining validation

A successful Unity preview does not establish standalone-headset startup, device performance, physical controller behavior or backend round trips. HTTP is enabled for the existing local development backend; use HTTPS outside that development network. Nothing in this handoff claims those integration tests have passed.
