using System.Collections.Generic;
using UnityEngine;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif


namespace ChemistryVRLab
{
    public sealed class ChemistryLabDisplayManager : MonoBehaviour
    {
        [SerializeField] ElementPedestal[] pedestals;
        [SerializeField] TextMeshPro overheadLabel;
        [SerializeField] Transform elementButtonRoot;
        [SerializeField] LabSelectionButton[] categoryButtons;
        [SerializeField] LabSelectionButton[] elementButtons;
        [SerializeField] ElementModelAssets[] modelAssets;
        [SerializeField] PeriodicTableGroupGlow tableGroupGlow;

        readonly Dictionary<string, ChemistryElementRecord> elementsBySymbol = new Dictionary<string, ChemistryElementRecord>();
        readonly Dictionary<string, ElementModelAssets> modelsBySymbol = new Dictionary<string, ElementModelAssets>();
        ElementCategory activeCategory;
        bool hasActiveCategory;
        ChemistryElementRecord activeElement;

        public void Configure(ElementPedestal[] displayPedestals, TextMeshPro label, Transform buttonRoot, LabSelectionButton[] categorySelectors, LabSelectionButton[] elementSelectors)
        {
            pedestals = displayPedestals;
            overheadLabel = label;
            elementButtonRoot = buttonRoot;
            categoryButtons = categorySelectors;
            elementButtons = elementSelectors;
        }

        public void SetModelAssets(ElementModelAssets[] assets)
        {
            modelAssets = assets;
            RebuildModelLookup();
        }

        public void SetTableGroupGlow(PeriodicTableGroupGlow groupGlow)
        {
            tableGroupGlow = groupGlow;
        }

        void Awake()
        {
            elementsBySymbol.Clear();
            foreach (var record in ChemistryElementLibrary.All)
                elementsBySymbol[record.Symbol] = record;

            RebuildModelLookup();
        }

        void Start()
        {
            FaceSceneTextTowardPlayer();
            ClearSelectionState();
        }

        public void SelectCategory(ElementCategory category)
        {
            activeCategory = category;
            hasActiveCategory = true;
            activeElement = null;
            UpdateCategoryButtons();
            tableGroupGlow?.SetActiveCategory(activeCategory);
            UpdateElementButtons();
            ClearDisplay();
        }

        public void SelectElement(string symbol)
        {
            if (!elementsBySymbol.TryGetValue(symbol, out var record))
                return;

            activeElement = record;
            activeCategory = record.Category;
            hasActiveCategory = true;
            UpdateCategoryButtons();
            tableGroupGlow?.SetActiveCategory(activeCategory);
            UpdateElementButtons();
            UpdateDisplay();
        }

        void UpdateCategoryButtons()
        {
            if (categoryButtons == null)
                return;

            foreach (var button in categoryButtons)
            {
                if (button != null)
                    button.SetHighlighted(hasActiveCategory && button.Category == activeCategory);
            }
        }

        void UpdateElementButtons()
        {
            if (elementButtons == null)
                return;

            foreach (var button in elementButtons)
            {
                if (button != null)
                    button.SetHighlighted(activeElement != null && button.ElementSymbol == activeElement.Symbol);
            }
        }

        void ClearSelectionState()
        {
            hasActiveCategory = false;
            activeElement = null;
            tableGroupGlow?.Clear();
            UpdateCategoryButtons();
            UpdateElementButtons();
            ClearDisplay();
        }

        void ClearDisplay()
        {
            if (overheadLabel != null)
            {
                overheadLabel.text = "Select\nElement";
                overheadLabel.color = Color.cyan;
            }

            if (pedestals == null)
                return;

            var titles = new[] { "Info", "Real World", "Pure Form", "Atom" };
            for (var i = 0; i < pedestals.Length; i++)
            {
                if (pedestals[i] == null)
                    continue;

                pedestals[i].SetTitle(i < titles.Length ? titles[i] : $"Pedestal {i + 1}");
                pedestals[i].SetContent(null);
                pedestals[i].SetRaised(false);
            }
        }

        void UpdateDisplay()
        {
            if (activeElement == null || pedestals == null || pedestals.Length < 4)
                return;

            if (overheadLabel != null)
            {
                overheadLabel.text = $"{activeElement.AtomicNumber}\n<size=145%><b>{activeElement.Symbol}</b></size>\n{activeElement.Name}\n{activeElement.AtomicMass}";
                overheadLabel.color = activeElement.AccentColor;
            }

            pedestals[0].SetTitle("Info");
            pedestals[0].SetContent(CreateInfoPanel(activeElement));
            pedestals[1].SetTitle("Real World");
            pedestals[1].SetContent(CreateRealWorldItem(activeElement));
            pedestals[2].SetTitle("Pure Form");
            pedestals[2].SetContent(CreatePureForm(activeElement));
            pedestals[3].SetTitle("Atom");
            pedestals[3].SetContent(CreateAtom(activeElement));

            foreach (var pedestal in pedestals)
                pedestal.SetRaised(true);
        }

        void FaceSceneTextTowardPlayer()
        {
            foreach (var label in GetComponentsInChildren<TextMeshPro>(true))
            {
                if (IsPeriodicTableFacingLabel(label))
                    LabText.FacePeriodicTableSide(label.transform);
                else
                    LabText.FacePedestalSide(label.transform);
            }

            if (pedestals == null)
                return;

            foreach (var pedestal in pedestals)
            {
                if (pedestal != null)
                    pedestal.FaceTextTowardPlayer();
            }
        }

        static bool IsPeriodicTableFacingLabel(TextMeshPro label)
        {
            return label != null && (label.name.Contains("Button Label") || label.name == "Legend Header");
        }

        GameObject CreateAtom(ChemistryElementRecord record)
        {
            if (TryCreateConfiguredModel(record, PedestalContentKind.Atom, out var configuredAtom))
            {
                AddRotator(configuredAtom, 18f);
                AddGrabSetup(configuredAtom, true);
                return configuredAtom;
            }

            var root = new GameObject($"{record.Symbol}_Atom");
            AddRotator(root, 25f);

            var nucleus = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            nucleus.name = "Nucleus";
            nucleus.transform.SetParent(root.transform, false);
            nucleus.transform.localScale = Vector3.one * 0.32f;
            ApplyMaterial(nucleus, record.AccentColor);
            AddGrabSetup(root, true);

            var electronCount = Mathf.Clamp(record.AtomicNumber, 2, 12);
            for (var i = 0; i < electronCount; i++)
            {
                var angle = i * Mathf.PI * 2f / electronCount;
                var electron = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                electron.name = "Electron";
                electron.transform.SetParent(root.transform, false);
                electron.transform.localPosition = new Vector3(Mathf.Cos(angle) * 0.62f, Mathf.Sin(angle * 2f) * 0.18f, Mathf.Sin(angle) * 0.62f);
                electron.transform.localScale = Vector3.one * 0.07f;
                ApplyMaterial(electron, Color.cyan);
            }

            var atomLabel = LabText.Create(root.transform, "AtomLabel", record.Symbol, new Vector3(0f, 0.64f, 0f), 0.24f, new Vector2(1.0f, 0.3f));
            atomLabel.fontStyle = FontStyles.Bold;
            return root;
        }

        GameObject CreatePureForm(ChemistryElementRecord record)
        {
            if (TryCreateConfiguredModel(record, PedestalContentKind.PureForm, out var configuredPureForm))
            {
                if (configuredPureForm.name.EndsWith("_Exhibit"))
                    AddItemNameLabel(configuredPureForm, record.AtomicNumber >= 95 || record.Symbol == "At" || record.Symbol == "Fr"
                        ? record.Name + " / representation" : record.PureFormLabel, record.AccentColor);
                AddGrabSetup(configuredPureForm, true);
                return configuredPureForm;
            }

            var root = CreateLabeledPlaceholder($"{record.Symbol}_PureForm", record.PureFormLabel, record.AccentColor, PrimitiveType.Cylinder);
            AddGrabSetup(root, true);
            return root;
        }

        GameObject CreateRealWorldItem(ChemistryElementRecord record)
        {
            if (TryCreateConfiguredModel(record, PedestalContentKind.RealWorldItem, out var configuredItem))
            {
                AddItemNameLabel(configuredItem, record.RealWorldItemLabel, record.AccentColor);
                AddGrabSetup(configuredItem, true);
                return configuredItem;
            }

            var primitive = record.Category == ElementCategory.NobleGas ? PrimitiveType.Capsule : PrimitiveType.Cube;
            var root = CreateLabeledPlaceholder($"{record.Symbol}_RealWorldItem", record.RealWorldItemLabel, Color.Lerp(record.AccentColor, Color.white, 0.25f), primitive);
            AddGrabSetup(root, true);
            return root;
        }

        GameObject CreateInfoPanel(ChemistryElementRecord record)
        {
            var root = new GameObject($"{record.Symbol}_InfoPanel");
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "Panel";
            panel.transform.SetParent(root.transform, false);
            panel.transform.localPosition = new Vector3(0f, 0.56f, 0.16f);
            panel.transform.localScale = new Vector3(2.15f, 1.34f, 0.08f);
            ApplyMaterial(panel, new Color(0.04f, 0.08f, 0.12f));

            var header = GameObject.CreatePrimitive(PrimitiveType.Cube);
            header.name = "Info Header";
            header.transform.SetParent(root.transform, false);
            header.transform.localPosition = new Vector3(0f, 1.25f, 0.205f);
            header.transform.localScale = new Vector3(2.15f, 0.09f, 0.045f);
            ApplyMaterial(header, record.AccentColor);

            var text =
                $"<b>{record.Name} ({record.Symbol})</b>\n" +
                $"Atomic #: {record.AtomicNumber}    Mass: {record.AtomicMass}\n" +
                $"Group {record.Group}    Period {record.Period}\n" +
                $"Category: {ChemistryElementLibrary.GetCategoryLabel(record.Category)}\n" +
                $"Neutral electrons: {record.AtomicNumber}\n" +
                $"{WrapText(record.ElectronConfiguration, 30)}\n" +
                $"{WrapText(record.Summary, 34)}";
            var mesh = LabText.Create(root.transform, "InfoText", text, new Vector3(0f, 0.6f, 0.225f), 0.22f, new Vector2(1.94f, 1.08f));
            mesh.color = Color.white;
            return root;
        }

        bool TryCreateConfiguredModel(ChemistryElementRecord record, PedestalContentKind kind, out GameObject instance)
        {
            instance = null;
            // Resource FBX assets are available in both the editor and Android player.
            if (kind == PedestalContentKind.PureForm || kind == PedestalContentKind.RealWorldItem)
            {
                var family = kind == PedestalContentKind.PureForm ? "Pure" : "Everyday";
                var exhibit = Resources.Load<GameObject>("ElementExhibits/" + family + "/" + record.Symbol);
                if (exhibit != null)
                {
                    instance = new GameObject(record.Symbol + "_" + kind + "_Exhibit");
                    var geometry = Instantiate(exhibit, instance.transform, false);
                    NormalizeModelForPedestal(geometry, .96f);
                    // A tight collider follows the visible prop; shared imported materials are retained.
                    if (TryGetRendererBounds(instance, out var exhibitBounds))
                    {
                        var collider = instance.AddComponent<BoxCollider>();
                        collider.center = instance.transform.InverseTransformPoint(exhibitBounds.center);
                        collider.size = exhibitBounds.size;
                    }
                    return true;
                }
            }
            modelsBySymbol.TryGetValue(record.Symbol, out var assets);

            GameObject prefab = null;
            if (assets != null)
            {
                prefab = kind switch
                {
                    PedestalContentKind.Atom => assets.AtomModel,
                    PedestalContentKind.PureForm => assets.PureFormModel,
                    PedestalContentKind.RealWorldItem => assets.RealWorldItemModel,
                    _ => null
                };
            }

#if UNITY_EDITOR
            if (kind == PedestalContentKind.RealWorldItem && TryLoadUpdatedEverydayItemModel(record, out var updatedEverydayItem))
                prefab = updatedEverydayItem;
#endif

            if (prefab == null)
                return false;

            instance = Instantiate(prefab);
            instance.name = $"{record.Symbol}_{kind}_Model";
            SanitizeImportedModel(instance);
            NormalizeModelForPedestal(instance, kind == PedestalContentKind.RealWorldItem ? 0.84f : 0.96f);
            return true;
        }

#if UNITY_EDITOR
        static bool TryLoadUpdatedEverydayItemModel(ChemistryElementRecord record, out GameObject prefab)
        {
            var fileStem = $"{record.AtomicNumber:000}_{record.Symbol}_{record.Name}";
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/everyday_items/{fileStem}_everyday_item.blend");
            return prefab != null;
        }
#endif

        void RebuildModelLookup()
        {
            modelsBySymbol.Clear();
            if (modelAssets == null)
                return;

            foreach (var assets in modelAssets)
            {
                if (assets == null || string.IsNullOrWhiteSpace(assets.Symbol))
                    continue;

                modelsBySymbol[assets.Symbol] = assets;
            }
        }

        GameObject CreateLabeledPlaceholder(string name, string label, Color color, PrimitiveType primitiveType)
        {
            var root = new GameObject(name);
            var shape = GameObject.CreatePrimitive(primitiveType);
            shape.name = "PlaceholderShape";
            shape.transform.SetParent(root.transform, false);
            shape.transform.localScale = new Vector3(0.42f, 0.42f, 0.42f);
            ApplyMaterial(shape, color);
            var itemLabel = LabText.Create(root.transform, "ItemLabel", label, new Vector3(0f, 0.58f, 0f), 0.13f, new Vector2(1.24f, 0.38f));
            itemLabel.fontStyle = FontStyles.Bold;
            return root;
        }

        void AddItemNameLabel(GameObject root, string itemName, Color accentColor)
        {
            if (root == null || string.IsNullOrWhiteSpace(itemName))
                return;

            var labelHeight = 1.08f;
            if (TryGetRendererBounds(root, out var bounds))
                labelHeight = Mathf.Clamp(bounds.size.y + 0.16f, 0.72f, 1.42f);

            var label = LabText.Create(
                root.transform,
                "ItemNameLabel",
                WrapText(itemName, 18),
                new Vector3(0f, labelHeight, 0f),
                0.16f,
                new Vector2(1.36f, 0.42f));

            LabText.FacePedestalSide(label.transform);
            label.fontStyle = FontStyles.Bold;
            label.color = Color.Lerp(accentColor, Color.white, 0.32f);
        }

        static void ApplyMaterial(GameObject target, Color color)
        {
            var renderer = target.GetComponent<Renderer>();
            if (renderer == null)
                return;

            var material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            material.color = color;
            renderer.sharedMaterial = material;
        }

        static void NormalizeModelForPedestal(GameObject root, float targetMaxSize)
        {
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one;

            if (!TryGetRendererBounds(root, out var bounds))
                return;

            var maxDimension = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            if (maxDimension > 0.001f)
                root.transform.localScale *= targetMaxSize / maxDimension;

            if (TryGetRendererBounds(root, out bounds))
            {
                root.transform.position -= bounds.center;
                root.transform.position += Vector3.up * (bounds.size.y * 0.5f);
            }
        }

        static bool TryGetRendererBounds(GameObject root, out Bounds bounds)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            bounds = new Bounds(root.transform.position, Vector3.zero);
            if (renderers.Length == 0)
                return false;

            bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            return true;
        }

        static string WrapText(string text, int maxLineLength)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length <= maxLineLength)
                return text;

            var words = text.Split(' ');
            var lines = new List<string>();
            var current = string.Empty;

            foreach (var word in words)
            {
                if (string.IsNullOrEmpty(current))
                {
                    current = word;
                    continue;
                }

                if (current.Length + 1 + word.Length > maxLineLength)
                {
                    lines.Add(current);
                    current = word;
                }
                else
                {
                    current += " " + word;
                }
            }

            if (!string.IsNullOrEmpty(current))
                lines.Add(current);

            return string.Join("\n", lines);
        }

        static void SanitizeImportedModel(GameObject root)
        {
            foreach (var light in root.GetComponentsInChildren<Light>(true))
                light.enabled = false;

            foreach (var camera in root.GetComponentsInChildren<Camera>(true))
                camera.enabled = false;

            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                var materials = renderer.materials;
                for (var i = 0; i < materials.Length; i++)
                    SanitizeMaterial(materials[i]);
            }
        }

        static void SanitizeMaterial(Material material)
        {
            if (material == null)
                return;

            if (material.HasProperty("_EmissionColor"))
            {
                material.DisableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", Color.black);
            }

            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", TameBrightColor(material.GetColor("_BaseColor")));

            if (material.HasProperty("_Color"))
                material.SetColor("_Color", TameBrightColor(material.GetColor("_Color")));
        }

        static Color TameBrightColor(Color color)
        {
            var maxChannel = Mathf.Max(color.r, color.g, color.b);
            if (maxChannel <= 0.82f)
                return color;

            var scale = 0.82f / maxChannel;
            return new Color(color.r * scale, color.g * scale, color.b * scale, color.a);
        }

        static void AddGrabSetup(GameObject root, bool grabbable)
        {
            if (!grabbable)
                return;

            var body = root.GetComponent<Rigidbody>();
            if (body == null)
                body = root.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.isKinematic = true;

            if (root.GetComponent<Collider>() == null)
            {
                var collider = root.AddComponent<SphereCollider>();
                collider.radius = 0.75f;
            }

            var grab = root.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (grab == null)
                grab = root.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            grab.movementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Kinematic;
            grab.throwOnDetach = false;
        }

        static void AddRotator(GameObject root, float degreesPerSecond)
        {
            var rotator = root.AddComponent<SimpleSpin>();
            rotator.DegreesPerSecond = degreesPerSecond;
        }
    }
}
