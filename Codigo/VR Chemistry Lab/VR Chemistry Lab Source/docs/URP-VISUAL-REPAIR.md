# URP visual repair (2026-11-16)

Baseline: partner commit 221518bc (Ya se ve en las gafas), pulled as a fast-forward from 82d74c62.

The partner update enables Universal Render Pipeline. Existing runtime visual factories and custom model importers still requested Built-in Standard/Unlit shaders, and the architecture finish skipped newly converted URP materials. Four converted sci-fi materials also lost their original base-texture references.

## Repair scope

- Use URP Lit/Unlit materials for runtime scenery, element exhibits and reaction props.
- Set URP transparency/blending/depth state for glass, gases and reaction media.
- Include opaque and transparent material templates under Resources for player shader variants.
- Convert legacy embedded model materials on import while retaining color, texture, UV transforms, metallic/smoothness, normal maps and emission.
- Upgrade legacy material assets referenced by enabled build scenes. Preserve custom XR depth-only shaders.
- Convert 639 embedded Material records in the expanded scene and 711 in the original scene; all non-Material records match the pulled commit exactly.
- Set all 236 exhibit FBX import modes to MaterialDescription so their URP material callbacks run on import.
- Keep the existing structural palette/finish working with URP Lit.
- Restore four original base-texture links (Anim_01_8x2, Anim_02_8x8, Anim_03_8x8, Pluton).

No changes were made to authentication, networking, quizzes, scoring, interactions, scene layout, XR settings, render-pipeline assets or package versions.

## Reproducible verification

Unity 6000.5.9f1. From the Editor, Chemistry VR Lab > Repair URP Visual Materials updates only visual materials and writes Verification/VisualRepair/material-audit.txt.

Batch entry points: LabMaterialPreview.Login, LabMaterialPreview.Lab and ElementExhibitPreview.Run. Run with -batchmode -executeMethod and without -quit (each preview exits after its checks). These capture screenshots under the ignored Verification directory and never save scenes.

The previous complete project is preserved locally in Backups/before-partner-visual-fix-2026-11-16, with a file-hash manifest and verified Git history bundle.

Verification completed: Unity scripts compile; dependency material audit reports zero remaining legacy/missing shaders; login checks pass for 8 runtime materials and expanded-lab checks pass for 569. All 236 models and all 118 selections pass the exhibit checks (URP Lit, under 10,000 triangles each, grab components and colliders present). All eight catalogs were visually reviewed. Normal Editor Game view was checked with SRP batching enabled.

Automated RenderCamera captures temporarily disable SRP batching in batch mode to avoid stale per-material buffers, restoring it in finally. No pipeline asset is saved or changed.

VisualRepair/index.html contains the screenshot gallery, including login, populated gallery, doorway/archive, assessment menu, four activity views, eight element catalogs and model close-ups. Local formula and electron placements succeed; no Finish call is made and no grades are submitted. Full authentication, backend, scoring and physical headset appearance/performance were not tested by this visual repair.
