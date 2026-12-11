# Element exhibit models

Editable Blender sources and mesh-only Unity exports for all 118 pure-form exhibits and 118 application props. Original models remain as fallbacks.

Build from the project root with Blender 5.2:

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.2\blender.exe' --background --python ArtSource/ElementExhibits/build_elements.py
```

The generator imports the existing element/item list and uses the old recipes only for remaining application shapes, with updated geometry helpers. It omits the old display plinths, cameras and lights. Specialized models replace ambiguous shapes, including glasses, banana, graphite pencil, bulb, batteries, cookware, circuit boards, instrument cases and RTG. Metal and crystal samples use restrained specimen trays; gas and liquid samples use sealed vessels. Research-only representations are explicitly marked.

- Editable files: Blender/Pure and Blender/Everyday.
- Player assets: Assets/ChemistryVRLab/Resources/ElementExhibits.
- Mesh/material counts: mesh-stats.json.
- Materials are merged into batches; EX names encode RGBA, metallic and roughness. ElementExhibitImporter reconstructs shared Standard materials, including transparent glass.
- Runtime loads the same FBX resources in the editor and Android, normalizes geometry to the pedestal envelope, and uses a fitted box grab collider. Atom models are unchanged.
- Unity menu: Chemistry VR Lab > Preview Element Models (Ctrl+Shift+F9), outside Play Mode. Outputs all-element catalogs, selected close-ups and a validation report under Verification/ElementExhibits. This verifies asset availability, budgets and grab setup, not physical headset input or frame rate.

Scientific presentation notes: ordinary gas samples do not show colored atom clouds or spontaneous glow. Bromine and mercury are represented as liquids; see [NIST periodic table](https://www.nist.gov/system/files/documents/2019/07/10/nist_periodictable_june_2019-nocrop.pdf). Oganesson and the other highly limited research samples use a labelled conceptual cartridge instead of an invented macroscopic specimen; [RSC oganesson](https://periodic-table.rsc.org/element/118/Oganesson) describes production of only a few atoms. The application prop illustrates an element's use and is not a claim that the whole object consists of the pure element.

## Asset audit

All 236 FBX files and their 236 editable Blender sources are present. The largest mesh contains 9,016 triangles; no model exceeds five material sections. The generator enforces a 10,000-triangle / five-section ceiling. Unity runtime verification results are generated separately by the preview command.

## Unity verification

The final Play Mode pass validated all 236 resource models and all 118 element selections, Standard material imports, triangle budgets, fitted colliders, rigidbodies and XR grab components. All eight catalog sheets were visually reviewed; the faucet curvature and review-caption spacing were corrected. The final pass succeeded again, and the copper pair was checked in the actual gallery lighting. Device frame rate and physical controller interaction have not been tested. Results and captures are in Verification/ElementExhibits.
