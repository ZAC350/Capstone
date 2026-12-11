using System;
using System.Collections.Generic;
using System.Linq;
using ChemistryVRLab;
using ChemistryVRLab.Quizzes;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public static class LabExpansionBuilder
{
    public const string ScenePath = "Assets/ChemistryVRLab/Scenes/ChemistryVRLab_Expanded.unity";
    const string Baseline = "Assets/ChemistryVRLab/Scenes/ChemistryVRLab.unity";
    const string Models = "Assets/sci_fi_lab/";
    static readonly Color Pearl = new Color(.69f, .73f, .74f);
    static readonly Color Steel = new Color(.29f, .34f, .36f);
    static readonly Color Floor = new Color(.20f, .24f, .26f);
    static readonly Color Dark = new Color(.06f, .08f, .095f);
    public static void Build()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null && !Application.isBatchMode &&
            !EditorUtility.DisplayDialog("Rebuild expanded lab", "This regenerates the expanded scene from the preserved exhibit scene. Save a copy of any hand edits first.", "Rebuild", "Cancel")) return;
        var scene = EditorSceneManager.OpenScene(Baseline, OpenSceneMode.Single);
        var original = scene.GetRootGameObjects().First(go => go.GetComponentInChildren<ChemistryLabDisplayManager>(true) != null);
        original.name = "Chemistry Lab / Expanded Campus";
        var shell = original.transform.Find("Clean Sci-Fi Lab Shell");
        if (shell != null) UnityEngine.Object.DestroyImmediate(shell.gameObject);
        var structure = QuizVisuals.Root(original.transform, "00 Architecture").transform;
        var furniture = QuizVisuals.Root(original.transform, "02 Equipment Bays").transform;
        CreateMainRoom(structure);
        CreateEquipment(furniture);
        CreateQuizWing(original.transform, structure);
        if (UnityEngine.Object.FindFirstObjectByType<XRInteractionManager>() == null)
            QuizVisuals.Root(original.transform, "Interaction Manager").AddComponent<XRInteractionManager>();
        var camera = UnityEngine.Object.FindFirstObjectByType<DesktopPreviewCamera>();
        if (camera == null) throw new InvalidOperationException("Baseline has no desktop preview camera.");
        camera.EnableWalkCollision();
        camera.GetComponent<Camera>().farClipPlane = 110;
        camera.gameObject.AddComponent<QuizDesktopInput>();
        LabXRSetup.AddRig(original.transform, camera.GetComponent<Camera>());
        LabSciFiArtPass.Decorate(original.transform);
        EditorSceneManager.SaveScene(scene, ScenePath);
        // The integrated scene is the entry scene. Keep every other scene and its enabled state.
        var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("EXPANDED_LAB_BUILD_OK " + ScenePath);
    }

    static GameObject Solid(Transform parent, string name, Vector3 position, Vector3 size, Color color)
        => QuizVisuals.Shape(parent, name, position, size, color, collider: true, unlit: false);
    static GameObject Trim(Transform parent, string name, Vector3 position, Vector3 size, Color color)
        => QuizVisuals.Shape(parent, name, position, size, color);

    static void CreateMainRoom(Transform parent)
    {
        Solid(parent, "Main floor 30 x 26 metres", new Vector3(0, -.12f, 0), new Vector3(30, .24f, 26), Floor);
        Solid(parent, "North wall", new Vector3(0, 3.65f, 13), new Vector3(30, 7.3f, .22f), Pearl);
        Solid(parent, "South wall", new Vector3(0, 3.65f, -13), new Vector3(30, 7.3f, .22f), Pearl);
        Solid(parent, "West wall", new Vector3(-15, 3.65f, 0), new Vector3(.22f, 7.3f, 26), Pearl);
        Solid(parent, "East wall north", new Vector3(15, 1.65f, 7.45f), new Vector3(.22f, 3.3f, 11.1f), Pearl);
        Solid(parent, "East wall south", new Vector3(15, 1.65f, -7.45f), new Vector3(.22f, 3.3f, 11.1f), Pearl);
        Solid(parent, "East wall upper", new Vector3(15, 5.3f, 0), new Vector3(.22f, 4, 26), Pearl);
        Solid(parent, "Main ceiling", new Vector3(0, 7.35f, 0), new Vector3(30, .2f, 26), Steel);
        Solid(parent, "Exhibit backdrop", new Vector3(0, 3.3f, 6.95f), new Vector3(11.7f, 6.6f, .25f), Steel);
        Solid(parent, "Exhibit base", new Vector3(0, .04f, 5.6f), new Vector3(11.7f, .08f, 2.6f), Dark);
        Solid(parent, "Pedestal gallery base", new Vector3(0, .015f, -3.5f), new Vector3(12, .03f, 4.1f), Floor * 1.2f);
        var exhibitSign = QuizVisuals.Text(parent, "Exhibit sign", "01  /  ELEMENT EXHIBIT", new Vector3(0, 6.0f, 6.75f), new Vector2(10, .55f), 3.8f);
        var gallery = QuizVisuals.Text(parent, "Gallery sign", "02  /  ELEMENT GALLERY", new Vector3(0, 5.8f, -7.8f), new Vector2(10, .6f), 3.8f);
        gallery.transform.localRotation = Quaternion.Euler(0, 180, 0);
        Solid(parent, "Gallery service wall", new Vector3(0, 2.3f, -8), new Vector3(12, 4.6f, .2f), Steel);
        for (int x = -12; x <= 12; x += 3)
            Trim(parent, "Floor seam", new Vector3(x, .005f, 0), new Vector3(.025f, .01f, 25.5f), Dark);
        for (int z = -12; z <= 12; z += 3)
            Trim(parent, "Floor seam", new Vector3(0, .006f, z), new Vector3(29.5f, .01f, .025f), Dark);
        foreach (float side in new[] { -1f, 1f })
        {
            for (int bay = -2; bay <= 2; bay++)
            {
                if (side > 0 && bay == 0) continue;
                Solid(parent, "Service wall lower panel", new Vector3(side * 14.83f, .7f, bay * 5), new Vector3(.10f, 1.35f, 4.4f), Steel);
                Trim(parent, "Service panel reveal", new Vector3(side * 14.76f, 1.4f, bay * 5), new Vector3(.03f, .025f, 4.4f), QuizVisuals.White * .6f);
            }
            Trim(parent, "Central aisle edge", new Vector3(side * 6.4f, .018f, 0), new Vector3(.05f, .02f, 21), QuizVisuals.Teal * .65f);
            for (int z = -10; z <= 10; z += 5)
            {
                if (side > 0 && z == 0) continue;
                Solid(parent, "Wall structural rib", new Vector3(side * 14.7f, 3.6f, z), new Vector3(.45f, 7.2f, .4f), Steel);
                Trim(parent, "Rib light", new Vector3(side * 14.43f, 3.5f, z), new Vector3(.045f, 4.5f, .10f), QuizVisuals.Teal * .8f);
            }
            Solid(parent, "Suspended cable trunk", new Vector3(side * 7.8f, 6.8f, 0), new Vector3(.38f, .3f, 25), Dark);
            Trim(parent, "Continuous ceiling strip", new Vector3(side * 7.8f, 6.63f, 0), new Vector3(.12f, .025f, 24), QuizVisuals.White * .8f);
        }
        for (int z = -9; z <= 9; z += 6)
        {
            Solid(parent, "Ceiling cross beam", new Vector3(0, 7, z), new Vector3(29.4f, .35f, .25f), Dark);
            Trim(parent, "Ceiling task strip", new Vector3(0, 6.8f, z), new Vector3(12, .04f, .16f), QuizVisuals.White * .8f);
        }
        // A continuous amber route marks the uncluttered side entrance.
        Trim(parent, "Route to assessment wing", new Vector3(10.6f, .02f, -1.45f), new Vector3(8.6f, .025f, .07f), QuizVisuals.Amber * .8f);
        Fill(parent, "Main west fill", new Vector3(-8, 5.8f, 0), .65f, 18);
        Fill(parent, "Main east fill", new Vector3(8, 5.8f, 0), .65f, 18);
        Fill(parent, "Gallery fill", new Vector3(0, 5.8f, -7), .58f, 14);
    }

    static void CreateEquipment(Transform parent)
    {
        const string bio = "Assets/HaniJahanDesign/SciFiBioPack/Prefabs/";
        foreach (float side in new[] { -1f, 1f })
        {
            Import(parent, bio + "HJD_SFB_Capsule_01.prefab", new Vector3(side * 9.2f, 0, 9.5f), 3.8f, side < 0 ? 15 : -15);
            Import(parent, bio + "HJD_SFB_ControlPanel_01.prefab", new Vector3(side * 12.8f, 0, 4.9f), 1.8f, side < 0 ? 70 : -70);
        }
        // Grounded assets in paired service bays, leaving the exhibit and exit paths clear.
        string[] files = { "019_reactor_core.blend", "026_containment_pod.blend", "005_biotank.blend", "006_cryo_tube.blend" };
        Vector3[] positions = { new Vector3(-12, 0, 8), new Vector3(12, 0, 8), new Vector3(-12, 0, 2.5f), new Vector3(-12, 0, -3.5f) };
        for (int i = 0; i < files.Length; i++)
        {
            var p = positions[i];
            Solid(parent, "Equipment plinth", p + new Vector3(0, .12f, 0), new Vector3(2.5f, .24f, 2.5f), Dark);
            Trim(parent, "Equipment plinth light", p + new Vector3(0, .25f, -1.22f), new Vector3(2.1f, .035f, .04f), QuizVisuals.Teal);
            Import(parent, Models + files[i], p + Vector3.up * .24f, 2.4f, 0);
        }
        foreach (float side in new[] { -1f, 1f })
        {
            var p = new Vector3(side * 10.5f, 0, -9.6f);
            Solid(parent, "Analysis worktop", p + new Vector3(0, 1, 0), new Vector3(5, .14f, 1.6f), Pearl);
            foreach (float leg in new[] { -1.9f, 1.9f })
                Solid(parent, "Bench cabinet", p + new Vector3(leg, .48f, 0), new Vector3(.7f, .96f, 1.4f), Steel);
            Import(parent, Models + "013_robot_arm.blend", p + new Vector3(side * 1.4f, 1.08f, 0), 1.3f, side * 30);
            Import(parent, Models + "003_microscope.blend", p + new Vector3(-side * .6f, 1.08f, 0), .65f, 0);
            Import(parent, Models + "002_test_tube_rack.blend", p + new Vector3(-side * 1.6f, 1.08f, 0), .5f, 0);
            Import(parent, Models + "010_hazard_cabinet.blend", new Vector3(side * 13.1f, 0, -6.4f), 2.2f, 0);
        }
        for (int i = 0; i < 4; i++)
        {
            string asset = "Assets/Creepy_Cat/3D Scifi Kit Starter Kit_HD/Prefabs/Walls/Wall_Pipes_01_Large.prefab";
            var wall = Import(parent, asset, new Vector3(-14.65f, .2f, -8 + i * 5), 3.6f, 90);
            if (wall != null) wall.name = "Mounted service panel " + i;
        }
    }

    static void CreateQuizWing(Transform root, Transform architecture)
    {
        Solid(architecture, "Quiz wing floor", new Vector3(26, -.12f, 0), new Vector3(22, .24f, 20), Floor);
        Solid(architecture, "Quiz east wall", new Vector3(37, 3.65f, 0), new Vector3(.2f, 7.3f, 20), Pearl);
        Solid(architecture, "Quiz north wall", new Vector3(26, 3.65f, 10), new Vector3(22, 7.3f, .2f), Pearl);
        Solid(architecture, "Quiz south wall", new Vector3(26, 3.65f, -10), new Vector3(22, 7.3f, .2f), Pearl);
        Solid(architecture, "Quiz ceiling", new Vector3(26, 7.35f, 0), new Vector3(22, .2f, 20), Steel);
        var doorRoot = QuizVisuals.Root(root, "03 Assessment Wing Door", new Vector3(15, 0, 0));
        var door = doorRoot.AddComponent<LabSlidingDoor>();
        door.LeftLeaf = Solid(doorRoot.transform, "Door north leaf", new Vector3(0, 1.65f, -.88f), new Vector3(.18f, 3.25f, 1.76f), Steel).transform;
        door.RightLeaf = Solid(doorRoot.transform, "Door south leaf", new Vector3(0, 1.65f, .88f), new Vector3(.18f, 3.25f, 1.76f), Steel).transform;
        foreach (float z in new[] { -1.95f, 1.95f })
        {
            Solid(doorRoot.transform, "Door jamb", new Vector3(0, 1.7f, z), new Vector3(.5f, 3.4f, .25f), Dark);
            Trim(doorRoot.transform, "Door status rail", new Vector3(-.27f, 1.7f, z), new Vector3(.035f, 2.7f, .06f), QuizVisuals.Amber);
        }
        Solid(doorRoot.transform, "Door header", new Vector3(0, 3.5f, 0), new Vector3(.5f, .25f, 4.2f), Dark);
        var sign = QuizVisuals.Text(doorRoot.transform, "Quiz entrance sign", "03  /  QUIZ LAB", new Vector3(-.3f, 4.05f, 0), new Vector2(5, .6f), 3.5f);
        sign.transform.localRotation = Quaternion.Euler(0, 90, 0);
        var returnSign = QuizVisuals.Text(doorRoot.transform, "Return sign", "ELEMENT EXHIBIT", new Vector3(.3f, 4.05f, 0), new Vector2(5, .6f), 3.5f);
        returnSign.transform.localRotation = Quaternion.Euler(0, -90, 0);
        var room = QuizVisuals.Root(root, "04 Quiz Room", new Vector3(26, 0, 0));
        room.AddComponent<QuizRoomController>();
        Solid(room.transform, "Assessment wall", new Vector3(0, 3.5f, 6.3f), new Vector3(19.5f, 6.6f, .2f), Dark);
        foreach (float x in new[] { -9.8f, 9.8f })
        {
            Solid(room.transform, "Screen structural pylon", new Vector3(x, 3.3f, 6.2f), new Vector3(.28f, 6.6f, .5f), Steel);
            Trim(room.transform, "Screen rail", new Vector3(x, 3.5f, 5.92f), new Vector3(.045f, 5.7f, .035f), QuizVisuals.Teal);
        }
        Solid(room.transform, "Assessment wall foot", new Vector3(0, .08f, 6.2f), new Vector3(20, .16f, 1), Steel);
        for (int x = -8; x <= 8; x += 4)
        {
            Solid(room.transform, "Quiz ceiling beam", new Vector3(x, 7, 0), new Vector3(.2f, .3f, 19.5f), Dark);
            Trim(room.transform, "Quiz ceiling strip", new Vector3(x, 6.82f, 0), new Vector3(.1f, .04f, 15), QuizVisuals.White * .8f);
        }
        Trim(room.transform, "Assessment floor perimeter", new Vector3(0, .02f, -2.5f), new Vector3(17, .025f, .06f), QuizVisuals.Teal * .65f);
        Import(room.transform, Models + "022_data_terminal.blend", new Vector3(8.5f, 0, -6.5f), 1.8f, 0);
        Import(room.transform, Models + "009_sample_crate.blend", new Vector3(-7, 0, -7.5f), 1.1f, 0);
        Fill(room.transform, "Quiz soft task fill", new Vector3(0, 5.8f, 1.5f), .7f, 16);
    }

    static void Fill(Transform parent, string name, Vector3 position, float intensity, float range)
    {
        var light = QuizVisuals.Root(parent, name, position).AddComponent<Light>();
        light.type = LightType.Point; light.intensity = intensity; light.range = range;
        light.color = new Color(.85f, .93f, .96f); light.shadows = LightShadows.None;
    }

    static GameObject Import(Transform parent, string path, Vector3 position, float maxSize, float yaw)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null) { Debug.LogWarning("Optional dressing unavailable: " + path); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
        PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        go.transform.localPosition = position; go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        var renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return go;
        var bounds = renderers[0].bounds;
        foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
        float extent = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        if (extent > .001f) go.transform.localScale *= maxSize / extent;
        bounds = renderers[0].bounds;
        foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
        var target = parent.TransformPoint(position);
        go.transform.position += new Vector3(target.x - bounds.center.x, target.y - bounds.min.y, target.z - bounds.center.z);
        foreach (var behaviour in go.GetComponentsInChildren<MonoBehaviour>(true)) if (behaviour != null) behaviour.enabled = false;
        foreach (var light in go.GetComponentsInChildren<Light>(true)) light.enabled = false;
        foreach (var camera in go.GetComponentsInChildren<Camera>(true)) camera.enabled = false;
        foreach (var renderer in renderers)
        {
            var materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                var source = materials[i];
                var color = source != null && source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") :
                    source != null && source.HasProperty("_Color") ? source.color : Steel;
                float largest = Mathf.Max(color.r, color.g, color.b);
                if (largest > .74f) color *= .74f / largest;
                color.a = 1;
                var material = QuizVisuals.Material(color, false);
                if (source != null && source.HasProperty("_MainTex")) material.mainTexture = source.GetTexture("_MainTex");
                materials[i] = material;
            }
            renderer.sharedMaterials = materials;
        }
        return go;
    }
}
