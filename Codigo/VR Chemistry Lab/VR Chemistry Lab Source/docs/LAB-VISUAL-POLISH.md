# Whole-lab visual pass

The presentation pass activates automatically when ChemistryVRLab_Expanded loads. It is additive at runtime; the saved room layout, scientific models, quiz logic and scientific interactions are unchanged. The existing LAB ARCHIVE screen is repositioned beside the assessment doorway, including its existing controls and colliders.

- Structural materials share a restrained alloy/steel/graphite finish. Existing texture maps are retained.
- Existing exhibit/gallery/assessment fill lights are tuned without adding real-time shadow lights.
- Exhibit, gallery and doorway signs gain consistent backplates and subtitles.
- Main and assessment rooms receive directories; instrument benches receive station labels.
- Amber floor markings guide the existing route through the assessment doorway; teal marks the exhibit.

## Preview

In Unity, exit Play Mode, then choose Chemistry VR Lab > Preview Whole-Lab Polish (Ctrl+Shift+F8). The command opens the expanded scene, selects desktop preview for this run, enters Play Mode and writes five 1600x900 captures plus results.txt to Verification/WholeLabPolish. It restores the previous control-mode preference after capture. It does not save or rebuild the scene. Unsaved edits are handled by Unity's normal scene-save prompt.

The check confirms the pass matched materials and lights, the quiz menu exists, the archive faces into the main lab beside the door, and the added decorative objects have no active colliders. Inspect the screenshots for appearance and placement. Headset readability and performance still need separate testing.

The runtime and editor preview sources compiled successfully against the installed Unity libraries. The Unity Play Mode preview passed: 564 structural renderers updated, four existing lights tuned, no active colliders added by the decorative pass, and archive position/orientation confirmed. Captures were reviewed; the redundant gallery plaque was removed and the archive screen/controls are unobstructed beside the doorway. No headset test has been performed.
