using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryVRLab;
using ChemistryVRLab.Quizzes;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class LabSciFiArtPass
{
    const string Kit = "Assets/Creepy_Cat/3D Scifi Kit Starter Kit_HD/Prefabs/";
    const string Bio = "Assets/HaniJahanDesign/SciFiBioPack/Prefabs/";
    const string Modular = "Assets/Sci Fi Modular Pack/Prefabs/";
    const string Output = "Verification/SciFiArtPass";
    const string Materials = "Assets/ChemistryVRLab/Materials/SciFiArtPass";
    static readonly string[] Samples = {
        Kit + "Walls/Wall_Simple_03_Long.prefab", Kit + "Walls/Wall_Inclined_02_Long.prefab",
        Kit + "Walls/Wall_Console_01_Large.prefab", Kit + "Stuff/Air_Grid_01.prefab",
        Modular + "DoorFrame.prefab", Bio + "HJD_SFB_ControlPanel_03.prefab",
        Kit + "Walls/Wall_Gear_02_Half.prefab", Kit + "Roofs/Roof_Squared_02_6x6.prefab",
        Bio + "HJD_SFB_Monitor_02.prefab"
    };
    static readonly Dictionary<Material, Material> converted = new Dictionary<Material, Material>();
    static bool persist;
    static Material pearl, graphite, steel, cyan, softWhite, amber;
    public static void Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before applying the art pass.");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != LabExpansionBuilder.ScenePath) throw new InvalidOperationException("Open the expanded scene first. The baseline and Save 1 are not art-pass targets.");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string backup = "Backups/BeforeSciFiApply-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        Directory.CreateDirectory(backup); File.Copy(scene.path, backup + "/ChemistryVRLab_Expanded.unity");
        var root = scene.GetRootGameObjects().Single(g => g.GetComponentInChildren<ChemistryLabDisplayManager>(true) != null);
        var protectedObjects = root.GetComponentsInChildren<LabSelectionButton>(true).Select(b => b.transform)
            .Concat(root.GetComponentsInChildren<ElementPedestal>(true).Select(p => p.transform)).ToArray();
        var transforms = protectedObjects.Select(t => t.localToWorldMatrix).ToArray();
        Decorate(root.transform);
        for (int i = 0; i < protectedObjects.Length; i++)
            if (protectedObjects[i].localToWorldMatrix != transforms[i]) throw new Exception("Protected exhibit transform changed.");
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("SCI_FI_ART_PASS_OK - " + protectedObjects.Length + " exhibit transforms preserved; backup " + backup);
    }

    public static void Decorate(Transform parent)
    {
        Directory.CreateDirectory(Materials); AssetDatabase.Refresh(); converted.Clear(); persist = true;
        pearl = Surface("Pearl alloy", new Color(.82f, .85f, .85f));
        graphite = Surface("Graphite structure", new Color(.10f, .13f, .145f));
        steel = Surface("Brushed steel", new Color(.39f, .46f, .48f));
        cyan = Surface("Cyan lens", new Color(.10f, .66f, .72f), true);
        softWhite = Surface("White lens", new Color(.69f, .78f, .79f), true);
        amber = Surface("Amber safety marking", new Color(.77f, .49f, .15f), true);
        var old = parent.Find("07 Sci-Fi Art Pass");
        if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var root = QuizVisuals.Root(parent, "07 Sci-Fi Art Pass").transform;
        var main = QuizVisuals.Root(root, "Exhibit architecture").transform;
        var quiz = QuizVisuals.Root(root, "Assessment architecture", new Vector3(26, 0, 0)).transform;
        DressRoom(main, 15, 13, true);
        DressRoom(quiz, 11, 10, false);
        ExhibitFrame(main);
        Entrance(root);
        AssessmentFrame(quiz);
        foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.SetStaticEditorFlags(transform.gameObject, StaticEditorFlags.BatchingStatic);
        converted.Clear();
    }

    static Material Surface(string name, Color color, bool unlit = false)
    {
        string path = Materials + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null) { mat = new Material(ChemistryVRLab.LabMaterials.ShaderFor(unlit)); AssetDatabase.CreateAsset(mat, path); }
        mat.color = color;
        if (!unlit) { ChemistryVRLab.LabMaterials.SetSmoothness(mat, .28f); mat.SetFloat("_Metallic", .15f); }
        EditorUtility.SetDirty(mat); return mat;
    }

    static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, float zRotation = 0)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name;
        go.transform.SetParent(parent, false); go.transform.localPosition = pos;
        go.transform.localScale = scale; go.transform.localRotation = Quaternion.Euler(0, 0, zRotation);
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<Renderer>().sharedMaterial = mat; return go;
    }

    static GameObject Module(Transform parent, string path, string name, Vector3 groundCenter, Vector3 nativeSize, float yaw)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null) throw new Exception("Missing sci-fi module: " + path);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
        PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        go.name = name; go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity;
        Sanitize(go);
        var b = Bounds(go);
        go.transform.localScale = Vector3.Scale(go.transform.localScale, new Vector3(
            b.size.x > .001f ? nativeSize.x / b.size.x : 1,
            b.size.y > .001f ? nativeSize.y / b.size.y : 1,
            b.size.z > .001f ? nativeSize.z / b.size.z : 1));
        go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        b = Bounds(go); var target = parent.TransformPoint(groundCenter);
        go.transform.position += new Vector3(target.x - b.center.x, target.y - b.min.y, target.z - b.center.z);
        // Architecture is dressing on existing solid walls/floors, never a second teleport surface.
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(c);
        return go;
    }

    static void DressRoom(Transform root, float halfWidth, float halfDepth, bool main)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            int count = main ? 5 : 4;
            for (int i = 0; i < count; i++)
            {
                float z = (i - (count - 1) * .5f) * 5;
                // Keep the shared entrance clear on both sides of the partition.
                if ((main && side > 0 || !main && side < 0) && Mathf.Abs(z) < 4) continue;
                Module(root, Samples[0], "White service wall " + side + " " + i,
                    new Vector3(side * (halfWidth - .48f), .15f, z), new Vector3(.62f, 5.55f, 4.75f), side < 0 ? 0 : 180);
                Box(root, "Wall crown", new Vector3(side * (halfWidth - .6f), 6.2f, z), new Vector3(.55f, .75f, 4.75f), pearl);
                Box(root, "Recessed crown light", new Vector3(side * (halfWidth - .9f), 5.78f, z), new Vector3(.045f, .07f, 4.15f), cyan);
                var vent = Module(root, Samples[3], "Vent grille", new Vector3(side * (halfWidth - .94f), 6.02f, z),
                    new Vector3(.08f, .45f, 2.3f), side < 0 ? 0 : 180);
            }
            // Angular haunches join the side walls to the ceiling, not unsupported floating beams.
            foreach (float z in new[] { -halfDepth + 1.2f, 0, halfDepth - 1.2f })
            {
                Box(root, "Ceiling haunch", new Vector3(side * (halfWidth - 1.3f), 6.35f, z),
                    new Vector3(2.7f, .38f, .5f), pearl, side * 32);
                Box(root, "Ceiling support foot", new Vector3(side * (halfWidth - .2f), 5.8f, z), new Vector3(.4f, 1.25f, .65f), steel);
            }
        }
        // Rear service wall uses the same kit and trim rhythm in both rooms.
        for (float x = -halfWidth + 3; x < halfWidth - 2; x += 5)
        {
            Module(root, Samples[0], "Rear white module", new Vector3(x, .15f, -halfDepth + .48f),
                new Vector3(.62f, 5.55f, 4.75f), -90);
            Box(root, "Rear crown", new Vector3(x, 6.2f, -halfDepth + .4f), new Vector3(4.75f, .75f, .55f), pearl);
        }
        for (float x = -halfWidth + 3; x < halfWidth - 2; x += 5)
        {
            Box(root, "Ceiling inset surround", new Vector3(x, 7.13f, 0), new Vector3(4.65f, .12f, halfDepth * 1.65f), graphite);
            for (float z = -halfDepth + 3; z < halfDepth - 2; z += 5)
            {
                Box(root, "Ceiling cassette", new Vector3(x, 7.04f, z), new Vector3(4.3f, .12f, 4.15f), steel);
                Box(root, "Cassette recessed center", new Vector3(x, 6.96f, z), new Vector3(3.7f, .05f, 3.55f), graphite);
                foreach (float d in new[] { -1.45f, 1.45f })
                    Box(root, "Cassette task lens", new Vector3(x + d, 6.92f, z), new Vector3(.11f, .025f, 2.7f), softWhite);
            }
        }
        foreach (float side in new[] { -1f, 1f })
        {
            // Detailed deck plates sit on the existing walkable floor in the equipment aisles.
            for (float z = -halfDepth + 4; z < halfDepth - 3; z += 3)
                Module(root, Kit + "Floors/Room_Floor_3x3.prefab", "Equipment aisle deck plate",
                    new Vector3(side * (halfWidth - 5), .012f, z), new Vector3(2.8f, .015f, 2.8f), 0);
        }
    }

    static void ExhibitFrame(Transform root)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            Module(root, Samples[6], "Exhibit service cabinet", new Vector3(side * 7.5f, 0, 6.55f),
                new Vector3(.75f, 4.8f, 2.1f), 90);
            Box(root, "Exhibit frame upright", new Vector3(side * 6.13f, 3.3f, 6.75f), new Vector3(.36f, 6.6f, .42f), pearl);
            Box(root, "Exhibit frame inset", new Vector3(side * 6.13f, 3.1f, 6.51f), new Vector3(.06f, 4.7f, .035f), cyan);
            Box(root, "Equipment cabinet base", new Vector3(side * 7.5f, .12f, 6.4f), new Vector3(2.5f, .24f, 1.4f), graphite);
            // A proper wall console, with its original screen textures, at the perimeter.
            Module(root, Samples[2], "Analysis console bank", new Vector3(side * 13.7f, .5f, -8),
                new Vector3(.8f, 2.6f, 3.7f), side < 0 ? 0 : 180);
            Box(root, "Console floor support", new Vector3(side * 13.7f, .25f, -8), new Vector3(.8f, .5f, 3.7f), graphite);
        }
        Box(root, "Exhibit header armor", new Vector3(0, 6.58f, 6.75f), new Vector3(12.6f, .3f, .55f), pearl);
        Box(root, "Exhibit canopy lens", new Vector3(0, 6.38f, 6.43f), new Vector3(10.8f, .06f, .04f), softWhite);
        // The gallery is still approached from the original side; no text or pedestal is rotated.
        foreach (float x in new[] { -5.7f, 5.7f })
            Box(root, "Gallery rear upright", new Vector3(x, 2.3f, -7.83f), new Vector3(.25f, 4.6f, .18f), pearl);
        Box(root, "Gallery service lintel", new Vector3(0, 4.64f, -7.83f), new Vector3(11.7f, .22f, .28f), pearl);
    }

    static void Entrance(Transform root)
    {
        Module(root, Samples[4], "Machined assessment door surround", new Vector3(15, .01f, 0), new Vector3(4.55f, 3.9f, .65f), 90);
        foreach (float side in new[] { -1f, 1f })
        {
            Box(root, "Door armor pilaster", new Vector3(15, 2.15f, side * 2.5f), new Vector3(1.05f, 4.3f, .65f), pearl);
            Box(root, "Door plinth", new Vector3(15, .3f, side * 2.5f), new Vector3(1.2f, .6f, .85f), graphite);
            foreach (float face in new[] { -1f, 1f })
            {
                Box(root, "Door status lens", new Vector3(15 + face * .54f, 2.1f, side * 2.5f), new Vector3(.025f, 2.65f, .07f), cyan);
                Box(root, "Door control housing", new Vector3(15 + face * .61f, 1.3f, side * 2.5f), new Vector3(.16f, .5f, .31f), graphite);
                Box(root, "Door control indicator", new Vector3(15 + face * .7f, 1.34f, side * 2.5f), new Vector3(.015f, .19f, .19f), amber);
            }
        }
        Box(root, "Door transom", new Vector3(15, 4.6f, 0), new Vector3(1.1f, .5f, 5.65f), pearl);
        for (int i = -3; i <= 3; i++)
        {
            Box(root, "Door mechanism vent", new Vector3(14.43f, 4.6f, i * .3f), new Vector3(.04f, .22f, .13f), graphite);
            Box(root, "Door mechanism vent", new Vector3(15.57f, 4.6f, i * .3f), new Vector3(.04f, .22f, .13f), graphite);
        }
        foreach (float z in new[] { -1.7f, 1.7f })
            Box(root, "Threshold guide", new Vector3(15, .024f, z), new Vector3(2.4f, .02f, .06f), amber);
    }

    static void AssessmentFrame(Transform root)
    {
        Box(root, "Assessment header armor", new Vector3(0, 6.83f, 6.18f), new Vector3(20.5f, .25f, .6f), pearl);
        foreach (float side in new[] { -1f, 1f })
        {
            Box(root, "Assessment edge armor", new Vector3(side * 10, 3.35f, 6.3f), new Vector3(.35f, 6.7f, .55f), pearl);
            Module(root, Samples[2], "Assessment service console", new Vector3(side * 8.5f, .5f, -7.8f), new Vector3(.75f, 2.4f, 3.2f), -90);
            Box(root, "Service console support", new Vector3(side * 8.5f, .25f, -7.8f), new Vector3(3.2f, .5f, .75f), graphite);
        }
    }
    public static void Inspect()
    {
        Directory.CreateDirectory(Output); converted.Clear(); persist = false;
        var sheet = new Texture2D(1200, 900, TextureFormat.RGB24, false);
        var report = new List<string>();
        try
        {
            for (int i = 0; i < Samples.Length; i++)
            {
                var preview = new PreviewRenderUtility();
                try
                {
                    var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Samples[i]);
                    if (asset == null) throw new Exception("Missing module: " + Samples[i]);
                    var go = UnityEngine.Object.Instantiate(asset);
                    Sanitize(go); preview.AddSingleGO(go);
                    var b = Bounds(go);
                    report.Add(i + " " + Samples[i] + " bounds=" + b.size + " center=" + b.center);
                    preview.camera.fieldOfView = 35;
                    preview.camera.nearClipPlane = .01f;
                    preview.camera.farClipPlane = 200;
                    preview.camera.clearFlags = CameraClearFlags.SolidColor;
                    preview.camera.backgroundColor = new Color(.15f, .18f, .20f);
                    preview.camera.transform.position = b.center + new Vector3(.5f, .3f, -1).normalized * b.size.magnitude * 1.8f;
                    preview.camera.transform.LookAt(b.center);
                    preview.lights[0].intensity = 1.2f;
                    preview.lights[0].transform.rotation = Quaternion.Euler(40, 30, 0);
                    preview.lights[1].intensity = .8f;
                    preview.ambientColor = Color.gray;
                    preview.BeginStaticPreview(new Rect(0, 0, 400, 300));
                    preview.camera.Render();
                    var image = preview.EndStaticPreview();
                    sheet.SetPixels(i % 3 * 400, (2 - i / 3) * 300, 400, 300, image.GetPixels());
                    UnityEngine.Object.DestroyImmediate(image);
                }
                finally { preview.Cleanup(); }
            }
            sheet.Apply(); File.WriteAllBytes(Output + "/module-inspection.png", sheet.EncodeToPNG());
            File.WriteAllLines(Output + "/module-inspection.txt", report);
            Debug.Log("SCI_FI_MODULE_INSPECTION_OK");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(sheet);
            foreach (var mat in converted.Values) UnityEngine.Object.DestroyImmediate(mat);
            converted.Clear();
        }
    }

    static Bounds Bounds(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<Renderer>().Where(r => r is MeshRenderer || r is SkinnedMeshRenderer).ToArray();
        if (renderers.Length == 0) throw new Exception("No mesh in " + go.name);
        var b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        return b;
    }

    static void Sanitize(GameObject go)
    {
        foreach (var behaviour in go.GetComponentsInChildren<MonoBehaviour>(true))
            if (behaviour != null) behaviour.enabled = false;
        foreach (var l in go.GetComponentsInChildren<Light>(true)) l.enabled = false;
        foreach (var c in go.GetComponentsInChildren<Camera>(true)) c.enabled = false;
        foreach (var p in go.GetComponentsInChildren<ParticleSystem>(true)) p.gameObject.SetActive(false);
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            r.sharedMaterials = r.sharedMaterials.Select(ConvertMaterial).ToArray();
    }

    static Texture Texture(Material source, params string[] properties)
    {
        foreach (var property in properties)
            if (source.HasProperty(property) && source.GetTexture(property) != null) return source.GetTexture(property);
        return null;
    }

    static Material ConvertMaterial(Material source)
    {
        if (source == null) return new Material(ChemistryVRLab.LabMaterials.ShaderFor());
        if (converted.TryGetValue(source, out var cached)) return cached;
        var mat = new Material(ChemistryVRLab.LabMaterials.ShaderFor());
        mat.name = "Lab " + source.name;
        var texture = Texture(source, "_BaseColorMap", "_BaseMap", "_MainTex");
        Color color = source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") : source.HasProperty("_Color") ? source.color : Color.white;
        mat.color = texture != null ? new Color(.88f, .88f, .88f) : Color.Lerp(color, Color.gray, .16f);
        mat.mainTexture = texture;
        ChemistryVRLab.LabMaterials.SetSmoothness(mat, .32f);
        mat.SetFloat("_Metallic", .25f);
        var normal = Texture(source, "_NormalMap", "_BumpMap");
        if (normal != null) { mat.SetTexture("_BumpMap", normal); mat.EnableKeyword("_NORMALMAP"); }
        var ao = Texture(source, "_OcclusionMap");
        if (ao != null) mat.SetTexture("_OcclusionMap", ao);
        mat.DisableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", Color.black);
        if (persist)
        {
            string id = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source));
            var path = Materials + "/Imported-" + id + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) { EditorUtility.CopySerialized(mat, existing); UnityEngine.Object.DestroyImmediate(mat); mat = existing; }
            else AssetDatabase.CreateAsset(mat, path);
        }
        converted[source] = mat; return mat;
    }
}
