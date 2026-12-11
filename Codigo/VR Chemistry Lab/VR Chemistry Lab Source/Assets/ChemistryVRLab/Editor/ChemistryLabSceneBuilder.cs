using System.Collections.Generic;
using ChemistryVRLab;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;

public static class ChemistryLabSceneBuilder
{
    const string ScenePath = "Assets/ChemistryVRLab/Scenes/ChemistryVRLab.unity";
    const string PeriodicTableModelPath = "Assets/The3DPeriodicTable.obj";
    const string AtomModelFolder = "Assets/models/variants";
    const string PureFormModelFolder = "Assets/pure_forms_fixed";
    const string EverydayItemModelFolder = "Assets/everyday_items";
    const string LegacyEverydayItemModelFolder = "Assets/models/everyday_items";
    const string HaniSciFiPrefabFolder = "Assets/HaniJahanDesign/SciFiBioPack/Prefabs";
    const string LabApparatusPrefabFolder = "Assets/3D Laboratory Environment with Appratus/Prefabs";
    const string SciFiModularPrefabFolder = "Assets/Sci Fi Modular Pack/Prefabs";
    const string SciFiLabModelFolder = "Assets/sci_fi_lab";
    const string CreepyCatSciFiPrefabFolder = "Assets/Creepy_Cat/3D Scifi Kit Starter Kit_HD/Prefabs";

    // Measurements taken from Assets/The3DPeriodicTable.obj, so hitboxes line up with the provided model.
    const float ObjTileWidth = 0.205f;
    const float ObjTileHeight = 0.245f;
    const float ObjTilePitchX = 0.2375f;
    const float ObjTilePitchY = 0.277f;
    const float ObjStartX = -2.045f;
    const float ObjStartY = 0.945f;
    const float ObjFBlockStartX = -1.805f;
    const float ObjLanthanideY = -1.165f;
    const float ObjActinideY = -1.445f;
    const float ObjHitboxZ = -0.28f;
    static readonly Vector3 ElementHitboxRootOffset = new Vector3(0.065f, 0f, 0.153f);

    static readonly Color LabWall = new Color(0.17f, 0.2f, 0.22f);
    static readonly Color LabPanel = new Color(0.24f, 0.28f, 0.31f);
    static readonly Color LabFloor = new Color(0.09f, 0.105f, 0.115f);
    static readonly Color LabWhite = new Color(0.74f, 0.78f, 0.79f);
    static readonly Color LabDark = new Color(0.025f, 0.032f, 0.038f);
    static readonly Color Cyan = new Color(0.0f, 0.72f, 0.84f);
    static readonly Color Amber = new Color(0.95f, 0.62f, 0.18f);
    static readonly Color Violet = new Color(0.55f, 0.22f, 1.0f);
    public static void BuildPlaceholderLabScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var root = new GameObject("Chemistry VR Lab - Clean Baseline");
        root.AddComponent<SceneBrightnessGuard>();

        ConfigureRenderSettings();
        CreateLighting(root.transform);
        CreateEnvironment(root.transform);
        CreateDesktopPreviewCamera(root.transform);
        CreateLabExperience(root.transform);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings(ScenePath);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Chemistry VR Lab", "Clean baseline lab scene generated.\n\nOpen Assets/ChemistryVRLab/Scenes/ChemistryVRLab.unity and press Play.", "Done");
    }

    static void ConfigureRenderSettings()
    {
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.19f, 0.205f, 0.215f);
        RenderSettings.reflectionIntensity = 0.24f;
    }

    static void CreateLighting(Transform parent)
    {
        var directional = new GameObject("Soft Lab Directional Light");
        directional.transform.SetParent(parent);
        directional.transform.rotation = Quaternion.Euler(45f, -25f, 0f);
        var sun = directional.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 0.62f;
        sun.color = new Color(0.82f, 0.9f, 0.96f);

        CreatePointLight(parent, "Pedestal Cyan Fill", new Vector3(-4.2f, 2.45f, -3.1f), Cyan, 0.48f, 7.2f);
        CreatePointLight(parent, "Pedestal Amber Fill", new Vector3(4.2f, 2.45f, -3.1f), Amber, 0.42f, 7.2f);
        CreatePointLight(parent, "Table Soft Fill", new Vector3(0f, 3.65f, 3.0f), new Color(0.62f, 0.78f, 0.9f), 0.54f, 8.8f);
        CreatePointLight(parent, "Left Floor Cyan Accent Light", new Vector3(-6.2f, 0.55f, -3.6f), Cyan, 0.34f, 5.2f);
        CreatePointLight(parent, "Right Floor Amber Accent Light", new Vector3(6.2f, 0.55f, -3.6f), Amber, 0.32f, 5.2f);
        CreatePointLight(parent, "Periodic Table Violet Rim Light", new Vector3(0f, 3.2f, 5.9f), Violet, 0.36f, 5.8f);
        CreatePointLight(parent, "Back Wall Cyan Glow", new Vector3(0f, 3.7f, 8.0f), Cyan, 0.32f, 7.4f);
        CreatePointLight(parent, "Front Area Soft White Fill", new Vector3(0f, 3.35f, -5.7f), new Color(0.74f, 0.86f, 0.92f), 0.4f, 9.4f);
    }

    static void CreatePointLight(Transform parent, string name, Vector3 position, Color color, float intensity, float range)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = position;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
    }

    static void CreateDesktopPreviewCamera(Transform parent)
    {
        var cameraObject = new GameObject("Desktop Preview Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(parent);
        cameraObject.transform.position = new Vector3(0f, 1.65f, 0.65f);
        cameraObject.transform.LookAt(new Vector3(0f, 2.55f, 6.35f), Vector3.up);

        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 68f;
        camera.nearClipPlane = 0.03f;
        camera.farClipPlane = 70f;
        camera.depth = 100f;
        camera.allowHDR = false;
        camera.allowMSAA = false;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.045f, 0.055f, 0.065f);

        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<DesktopPreviewCamera>();
        cameraObject.AddComponent<DesktopClickSelector>();
    }

    static void CreateEnvironment(Transform parent)
    {
        var shell = new GameObject("Clean Sci-Fi Lab Shell");
        shell.transform.SetParent(parent);

        CreateCube(shell.transform, "Floor", new Vector3(0f, -0.05f, 0f), new Vector3(22f, 0.1f, 19f), LabFloor);
        CreateCube(shell.transform, "Back Wall", new Vector3(0f, 3.4f, 8.5f), new Vector3(22f, 6.8f, 0.12f), LabWall);
        CreateCube(shell.transform, "Front Wall", new Vector3(0f, 3.4f, -8.5f), new Vector3(22f, 6.8f, 0.12f), new Color(0.12f, 0.145f, 0.16f));
        CreateCube(shell.transform, "Left Wall", new Vector3(-11f, 3.4f, 0f), new Vector3(0.12f, 6.8f, 17f), LabWall);
        CreateCube(shell.transform, "Right Wall", new Vector3(11f, 3.4f, 0f), new Vector3(0.12f, 6.8f, 17f), LabWall);
        CreateCube(shell.transform, "Ceiling", new Vector3(0f, 6.8f, 0f), new Vector3(22f, 0.12f, 17f), new Color(0.13f, 0.16f, 0.18f));
        CreateCube(shell.transform, "Central Walkway Plate", new Vector3(0f, 0.02f, 0.15f), new Vector3(8.2f, 0.045f, 11.8f), new Color(0.16f, 0.18f, 0.19f));
        CreateCube(shell.transform, "Periodic Table Stage", new Vector3(0f, 0.06f, 5.2f), new Vector3(9.4f, 0.08f, 4.3f), new Color(0.18f, 0.205f, 0.215f));
        CreateCube(shell.transform, "Pedestal Stage", new Vector3(0f, 0.06f, -3.8f), new Vector3(11f, 0.08f, 4.4f), new Color(0.17f, 0.19f, 0.2f));

        CreateFloorPanelGrid(shell.transform);
        CreateWallRibs(shell.transform);
        CreateCeilingFeature(shell.transform);
        CreateArchitecturalPolish(shell.transform);
        CreateWallTechPanels(shell.transform);
        CreateCohesiveSciFiKitShell(shell.transform);

        CreateWallConsole(shell.transform, "Left Wall Console", new Vector3(-9.15f, 1.55f, 0.9f), 20f, Cyan);
        CreateWallConsole(shell.transform, "Right Wall Console", new Vector3(9.15f, 1.55f, 0.9f), -20f, Amber);
        CreatePrimitiveLabBench(shell.transform, "Left Lab Bench", new Vector3(-7.9f, 0.62f, -3.55f), 14f);
        CreatePrimitiveLabBench(shell.transform, "Right Lab Bench", new Vector3(7.9f, 0.62f, -3.55f), -14f);
        CreatePrimitiveLabBench(shell.transform, "Rear Analysis Bench", new Vector3(0f, 0.62f, -7.55f), 0f);
        CreateCleanContainmentColumn(shell.transform, "Left Containment Column", new Vector3(-8.55f, 0.45f, 4.9f), Cyan);
        CreateCleanContainmentColumn(shell.transform, "Right Containment Column", new Vector3(8.55f, 0.45f, 4.9f), Amber);
        CreateSciFiAccentLightBars(shell.transform);
        CreateImportedSciFiSetDressing(shell.transform);
        CreateGroundedSciFiLabMachines(shell.transform);
    }

    static void CreateArchitecturalPolish(Transform parent)
    {
        CreateCornerColumn(parent, "Front Left Structural Column", new Vector3(-10.55f, 0f, -8.05f), Cyan);
        CreateCornerColumn(parent, "Front Right Structural Column", new Vector3(10.55f, 0f, -8.05f), Amber);
        CreateCornerColumn(parent, "Back Left Structural Column", new Vector3(-10.55f, 0f, 8.05f), Violet);
        CreateCornerColumn(parent, "Back Right Structural Column", new Vector3(10.55f, 0f, 8.05f), Cyan);

        CreateCube(parent, "Left Upper Cable Tray", new Vector3(-7.8f, 5.95f, 0f), new Vector3(0.18f, 0.16f, 15.4f), LabDark);
        CreateCube(parent, "Right Upper Cable Tray", new Vector3(7.8f, 5.95f, 0f), new Vector3(0.18f, 0.16f, 15.4f), LabDark);
        CreateEmissiveCube(parent, "Left Cable Tray Pulse", new Vector3(-7.64f, 5.96f, 0f), new Vector3(0.035f, 0.045f, 13.7f), Cyan, 0.33f);
        CreateEmissiveCube(parent, "Right Cable Tray Pulse", new Vector3(7.64f, 5.96f, 0f), new Vector3(0.035f, 0.045f, 13.7f), Amber, 0.3f);

        CreateCube(parent, "Central Floor Inset Dark", new Vector3(0f, 0.112f, 0.65f), new Vector3(2.1f, 0.018f, 2.7f), LabDark);
        CreateEmissiveCube(parent, "Central Floor Cyan Ring Front", new Vector3(0f, 0.126f, -0.74f), new Vector3(2.15f, 0.018f, 0.035f), Cyan, 0.42f);
        CreateEmissiveCube(parent, "Central Floor Cyan Ring Back", new Vector3(0f, 0.126f, 2.04f), new Vector3(2.15f, 0.018f, 0.035f), Cyan, 0.42f);
        CreateEmissiveCube(parent, "Central Floor Cyan Ring Left", new Vector3(-1.08f, 0.126f, 0.65f), new Vector3(0.035f, 0.018f, 2.75f), Cyan, 0.42f);
        CreateEmissiveCube(parent, "Central Floor Cyan Ring Right", new Vector3(1.08f, 0.126f, 0.65f), new Vector3(0.035f, 0.018f, 2.75f), Cyan, 0.42f);
    }

    static void CreateCornerColumn(Transform parent, string name, Vector3 position, Color accent)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent);
        root.transform.position = position;

        CreateCube(root.transform, "Column Core", new Vector3(0f, 3.15f, 0f), new Vector3(0.62f, 6.25f, 0.62f), new Color(0.07f, 0.085f, 0.095f));
        CreateCube(root.transform, "Column White Face", new Vector3(0f, 3.15f, -0.33f), new Vector3(0.42f, 5.25f, 0.035f), Color.Lerp(LabWhite, accent, 0.08f));
        CreateCube(root.transform, "Column Base Collar", new Vector3(0f, 0.34f, 0f), new Vector3(0.92f, 0.28f, 0.92f), LabPanel);
        CreateCube(root.transform, "Column Top Collar", new Vector3(0f, 6.05f, 0f), new Vector3(0.92f, 0.28f, 0.92f), LabPanel);
        CreateEmissiveCube(root.transform, "Column Vertical Glow", new Vector3(0f, 3.15f, -0.36f), new Vector3(0.07f, 4.7f, 0.035f), accent, 0.48f);
    }

    static void CreateWallTechPanels(Transform parent)
    {
        CreateWallTechPanel(parent, "Left Table Diagnostics Panel", new Vector3(-10.88f, 3.15f, 5.85f), 90f, Cyan);
        CreateWallTechPanel(parent, "Right Table Diagnostics Panel", new Vector3(10.88f, 3.15f, 5.85f), -90f, Amber);
        CreateWallTechPanel(parent, "Left Pedestal Diagnostics Panel", new Vector3(-10.88f, 2.95f, -4.85f), 90f, Violet);
        CreateWallTechPanel(parent, "Right Pedestal Diagnostics Panel", new Vector3(10.88f, 2.95f, -4.85f), -90f, Cyan);
    }

    static void CreateWallTechPanel(Transform parent, string name, Vector3 position, float yaw, Color accent)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        CreateCube(root.transform, "Panel Back", Vector3.zero, new Vector3(1.65f, 1.15f, 0.07f), LabDark);
        CreateCube(root.transform, "Panel Bright Insert", new Vector3(0f, 0.03f, -0.045f), new Vector3(1.35f, 0.86f, 0.025f), Color.Lerp(LabWhite, LabPanel, 0.32f));
        CreateEmissiveCube(root.transform, "Panel Header Light", new Vector3(0f, 0.54f, -0.07f), new Vector3(1.22f, 0.035f, 0.024f), accent, 0.62f);
        CreateEmissiveCube(root.transform, "Panel Data Line 1", new Vector3(-0.22f, 0.18f, -0.078f), new Vector3(0.68f, 0.025f, 0.018f), accent, 0.36f);
        CreateEmissiveCube(root.transform, "Panel Data Line 2", new Vector3(0.17f, -0.02f, -0.078f), new Vector3(0.8f, 0.022f, 0.018f), Color.Lerp(accent, Color.white, 0.35f), 0.3f);
        CreateEmissiveCube(root.transform, "Panel Data Line 3", new Vector3(-0.05f, -0.24f, -0.078f), new Vector3(0.92f, 0.02f, 0.018f), accent, 0.24f);
    }

    static void CreateCohesiveSciFiKitShell(Transform parent)
    {
        var wallPanelPath = $"{CreepyCatSciFiPrefabFolder}/Walls/Wall_Pipes_01_Large.prefab";
        var wallConsolePath = $"{CreepyCatSciFiPrefabFolder}/Walls/Wall_Console_01_Large.prefab";
        var wallColumnPath = $"{CreepyCatSciFiPrefabFolder}/Walls/Column_01_Big.prefab";
        var ceilingLightPath = $"{CreepyCatSciFiPrefabFolder}/Lights/Light_Corridor_01.prefab";
        var beamPath = $"{CreepyCatSciFiPrefabFolder}/Stuff/Beam_02.prefab";
        var doorPath = $"{CreepyCatSciFiPrefabFolder}/Doors/DoorWay_01_Large.prefab";

        PlaceDecorAsset(parent, wallColumnPath, "Kit Left Rear Structural Column", new Vector3(-10.55f, 0.02f, 6.95f), Quaternion.Euler(0f, 90f, 0f), 3.1f, true);
        PlaceDecorAsset(parent, wallColumnPath, "Kit Right Rear Structural Column", new Vector3(10.55f, 0.02f, 6.95f), Quaternion.Euler(0f, -90f, 0f), 3.1f, true);
        PlaceDecorAsset(parent, wallColumnPath, "Kit Left Front Structural Column", new Vector3(-10.55f, 0.02f, -6.85f), Quaternion.Euler(0f, 90f, 0f), 3.1f, true);
        PlaceDecorAsset(parent, wallColumnPath, "Kit Right Front Structural Column", new Vector3(10.55f, 0.02f, -6.85f), Quaternion.Euler(0f, -90f, 0f), 3.1f, true);

        PlaceDecorAsset(parent, wallPanelPath, "Kit Left Wall Pipes Front", new Vector3(-10.84f, 3.25f, -3.85f), Quaternion.Euler(0f, 90f, 0f), 2.45f, false);
        PlaceDecorAsset(parent, wallPanelPath, "Kit Right Wall Pipes Front", new Vector3(10.84f, 3.25f, -3.85f), Quaternion.Euler(0f, -90f, 0f), 2.45f, false);
        PlaceDecorAsset(parent, wallConsolePath, "Kit Left Wall Console Rear", new Vector3(-10.84f, 3.05f, 3.8f), Quaternion.Euler(0f, 90f, 0f), 2.3f, false);
        PlaceDecorAsset(parent, wallConsolePath, "Kit Right Wall Console Rear", new Vector3(10.84f, 3.05f, 3.8f), Quaternion.Euler(0f, -90f, 0f), 2.3f, false);

        PlaceDecorAsset(parent, doorPath, "Kit Rear Door Frame", new Vector3(0f, 0.02f, 8.18f), Quaternion.Euler(0f, 180f, 0f), 3.35f, true);
        PlaceDecorAsset(parent, doorPath, "Kit Front Door Frame", new Vector3(0f, 0.02f, -8.18f), Quaternion.identity, 3.1f, true);

        for (var i = 0; i < 5; i++)
        {
            var z = -6.15f + i * 3.05f;
            PlaceDecorAsset(parent, beamPath, $"Kit Ceiling Cross Beam {i + 1}", new Vector3(0f, 6.48f, z), Quaternion.Euler(0f, 90f, 0f), 2.9f, false);
            PlaceDecorAsset(parent, ceilingLightPath, $"Kit Ceiling Light Fixture {i + 1}", new Vector3(0f, 6.38f, z + 1.35f), Quaternion.Euler(90f, 0f, 0f), 1.55f, false);
        }

        CreateReferenceStyleLightStrips(parent);
    }

    static void CreateReferenceStyleLightStrips(Transform parent)
    {
        CreateEmissiveCube(parent, "Left Wall Long White Strip Upper", new Vector3(-10.9f, 4.9f, 0f), new Vector3(0.035f, 0.055f, 14.8f), new Color(0.82f, 0.94f, 1f), 0.46f);
        CreateEmissiveCube(parent, "Right Wall Long White Strip Upper", new Vector3(10.9f, 4.9f, 0f), new Vector3(0.035f, 0.055f, 14.8f), new Color(0.82f, 0.94f, 1f), 0.46f);
        CreateEmissiveCube(parent, "Left Wall Low Cyan Strip", new Vector3(-10.9f, 1.05f, 0f), new Vector3(0.035f, 0.05f, 13.6f), Cyan, 0.38f);
        CreateEmissiveCube(parent, "Right Wall Low Cyan Strip", new Vector3(10.9f, 1.05f, 0f), new Vector3(0.035f, 0.05f, 13.6f), Cyan, 0.38f);
        CreateEmissiveCube(parent, "Ceiling Center White Lab Strip", new Vector3(0f, 6.59f, -0.3f), new Vector3(1.2f, 0.035f, 12.6f), new Color(0.82f, 0.94f, 1f), 0.42f);
        CreateEmissiveCube(parent, "Floor Left Long Guide Strip", new Vector3(-8.85f, 0.12f, -0.2f), new Vector3(0.045f, 0.022f, 13.8f), new Color(0.82f, 0.94f, 1f), 0.34f);
        CreateEmissiveCube(parent, "Floor Right Long Guide Strip", new Vector3(8.85f, 0.12f, -0.2f), new Vector3(0.045f, 0.022f, 13.8f), new Color(0.82f, 0.94f, 1f), 0.34f);
    }

    static void CreateFloorPanelGrid(Transform parent)
    {
        for (var row = 0; row < 5; row++)
        {
            var z = -5.9f + row * 2.65f;
            CreateCube(parent, $"Floor Cross Seam {row + 1}", new Vector3(0f, 0.09f, z), new Vector3(14.5f, 0.018f, 0.035f), new Color(0.015f, 0.025f, 0.03f));
        }

        for (var column = 0; column < 7; column++)
        {
            var x = -6.9f + column * 2.3f;
            CreateCube(parent, $"Floor Long Seam {column + 1}", new Vector3(x, 0.092f, -0.4f), new Vector3(0.035f, 0.018f, 12.2f), new Color(0.015f, 0.025f, 0.03f));
            CreateEmissiveCube(parent, $"Floor Thin Cyan Guide {column + 1}", new Vector3(x + 0.55f, 0.105f, -1.1f), new Vector3(0.62f, 0.018f, 0.035f), Cyan, 0.28f);
        }
    }

    static void CreateWallRibs(Transform parent)
    {
        for (var i = 0; i < 17; i++)
        {
            var x = -8f + i;
            CreateCube(parent, $"Back Wall Vertical Rib {i + 1}", new Vector3(x, 3.35f, 8.42f), new Vector3(0.055f, 4.6f, 0.05f), LabPanel);
        }

        for (var i = 0; i < 8; i++)
        {
            var z = -6.7f + i * 1.9f;
            CreateCube(parent, $"Left Wall Tech Rib {i + 1}", new Vector3(-10.92f, 3.2f, z), new Vector3(0.05f, 4.5f, 0.06f), LabPanel);
            CreateCube(parent, $"Right Wall Tech Rib {i + 1}", new Vector3(10.92f, 3.2f, z), new Vector3(0.05f, 4.5f, 0.06f), LabPanel);
        }

        CreateCube(parent, "Back Wall Lower Dark Band", new Vector3(0f, 1.12f, 8.4f), new Vector3(16.2f, 0.22f, 0.055f), LabDark);
        CreateCube(parent, "Back Wall Upper White Band", new Vector3(0f, 5.45f, 8.39f), new Vector3(17.8f, 0.2f, 0.055f), LabWhite);
        CreateCube(parent, "Front Wall Upper White Band", new Vector3(0f, 5.45f, -8.39f), new Vector3(17.8f, 0.2f, 0.055f), LabWhite);
    }

    static void CreateCeilingFeature(Transform parent)
    {
        CreateCube(parent, "Ceiling Central Spine", new Vector3(0f, 6.69f, 0f), new Vector3(3.2f, 0.08f, 15.2f), LabPanel);
        CreateCube(parent, "Ceiling Left Service Track", new Vector3(-4.9f, 6.67f, 0f), new Vector3(0.28f, 0.08f, 14.2f), LabDark);
        CreateCube(parent, "Ceiling Right Service Track", new Vector3(4.9f, 6.67f, 0f), new Vector3(0.28f, 0.08f, 14.2f), LabDark);

        for (var i = 0; i < 6; i++)
        {
            var z = -6f + i * 2.4f;
            CreateEmissiveCube(parent, $"Ceiling Soft Panel {i + 1}", new Vector3(0f, 6.61f, z), new Vector3(2.1f, 0.04f, 0.38f), new Color(0.55f, 0.74f, 0.84f), 0.45f);
        }
    }

    static void CreateSciFiAccentLightBars(Transform parent)
    {
        CreateEmissiveCube(parent, "Back Wall Cyan Light Bar", new Vector3(0f, 4.92f, 8.36f), new Vector3(7.8f, 0.05f, 0.04f), Cyan, 0.78f);
        CreateEmissiveCube(parent, "Back Wall Violet Light Bar", new Vector3(0f, 1.48f, 8.36f), new Vector3(7.8f, 0.04f, 0.04f), Violet, 0.58f);
        CreateEmissiveCube(parent, "Front Wall Amber Light Bar", new Vector3(0f, 1.58f, -8.36f), new Vector3(9.2f, 0.04f, 0.04f), Amber, 0.48f);
        CreateEmissiveCube(parent, "Left Floor Edge Light", new Vector3(-6.35f, 0.105f, -3.7f), new Vector3(3.6f, 0.028f, 0.045f), Cyan, 0.6f);
        CreateEmissiveCube(parent, "Right Floor Edge Light", new Vector3(6.35f, 0.105f, -3.7f), new Vector3(3.6f, 0.028f, 0.045f), Amber, 0.52f);
        CreateEmissiveCube(parent, "Left Table Floor Edge Light", new Vector3(-5.3f, 0.105f, 4.4f), new Vector3(3.8f, 0.028f, 0.045f), Cyan, 0.52f);
        CreateEmissiveCube(parent, "Right Table Floor Edge Light", new Vector3(5.3f, 0.105f, 4.4f), new Vector3(3.8f, 0.028f, 0.045f), Violet, 0.48f);
        CreateEmissiveCube(parent, "Left Wall Vertical Light", new Vector3(-10.91f, 2.95f, 1.4f), new Vector3(0.035f, 2.8f, 0.05f), Cyan, 0.58f);
        CreateEmissiveCube(parent, "Right Wall Vertical Light", new Vector3(10.91f, 2.95f, 1.4f), new Vector3(0.035f, 2.8f, 0.05f), Violet, 0.52f);
        CreateEmissiveCube(parent, "Table Underglow Cyan Rail", new Vector3(0f, 1.18f, 5.92f), new Vector3(7.2f, 0.04f, 0.04f), Cyan, 0.7f);
        CreateEmissiveCube(parent, "Pedestal Front Amber Rail", new Vector3(0f, 0.13f, -2.0f), new Vector3(9.6f, 0.035f, 0.05f), Amber, 0.5f);
        CreateEmissiveCube(parent, "Pedestal Rear Cyan Rail", new Vector3(0f, 0.13f, -5.55f), new Vector3(9.6f, 0.035f, 0.05f), Cyan, 0.44f);
    }

    static void CreateImportedSciFiSetDressing(Transform parent)
    {
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_ControlPanel_01.prefab", "Grounded Left Control Panel", new Vector3(-8.25f, 0.04f, -1.35f), Quaternion.Euler(0f, 18f, 0f), 1.25f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_ControlPanel_02.prefab", "Grounded Right Control Panel", new Vector3(8.25f, 0.04f, -1.35f), Quaternion.Euler(0f, -18f, 0f), 1.25f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_ControlPanel_03.prefab", "Grounded Rear Analysis Console", new Vector3(0f, 0.04f, -7.15f), Quaternion.Euler(0f, 0f, 0f), 1.18f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_ControlPanel_Corner.prefab", "Grounded Left Corner Console", new Vector3(-9.35f, 0.04f, -6.7f), Quaternion.Euler(0f, 42f, 0f), 1.0f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_ControlPanel_Corner.prefab", "Grounded Right Corner Console", new Vector3(9.35f, 0.04f, -6.7f), Quaternion.Euler(0f, -42f, 0f), 1.0f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Monitor_01.prefab", "Imported Left Wall Monitor", new Vector3(-6.15f, 2.85f, 8.24f), Quaternion.Euler(0f, 180f, 0f), 1.0f, false);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Monitor_02.prefab", "Imported Right Wall Monitor", new Vector3(6.15f, 2.85f, 8.24f), Quaternion.Euler(0f, 180f, 0f), 1.0f, false);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Monitor_03.prefab", "Imported Pedestal Wall Monitor", new Vector3(0f, 2.75f, -8.24f), Quaternion.Euler(0f, 0f, 0f), 1.0f, false);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Cable_01.prefab", "Grounded Left Floor Cable", new Vector3(-5.15f, 0.025f, -5.95f), Quaternion.Euler(0f, 8f, 0f), 1.55f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Cable_02.prefab", "Grounded Right Floor Cable", new Vector3(5.15f, 0.025f, -5.95f), Quaternion.Euler(0f, -8f, 0f), 1.55f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Cable_03.prefab", "Grounded Center Service Cable", new Vector3(0f, 0.025f, -6.55f), Quaternion.Euler(0f, 0f, 0f), 1.35f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Crate_01.prefab", "Grounded Lab Storage Crate", new Vector3(-9.15f, 0.04f, 6.25f), Quaternion.Euler(0f, 22f, 0f), 0.95f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Chest_01.prefab", "Grounded Sample Chest", new Vector3(9.05f, 0.04f, 6.1f), Quaternion.Euler(0f, -18f, 0f), 0.85f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Capsule_01.prefab", "Grounded Left Sample Capsule", new Vector3(-8.4f, 0.04f, 3.85f), Quaternion.Euler(0f, 16f, 0f), 1.2f, true);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Capsule_02.prefab", "Grounded Right Sample Capsule", new Vector3(8.4f, 0.04f, 3.85f), Quaternion.Euler(0f, -16f, 0f), 1.2f, true);
        PlaceDecorAsset(parent, $"{LabApparatusPrefabFolder}/Beaker.prefab", "Bench Beaker", new Vector3(-7.55f, 0.7f, -3.65f), Quaternion.Euler(0f, 35f, 0f), 0.42f, true);
        PlaceDecorAsset(parent, $"{LabApparatusPrefabFolder}/Erlenmeyer_flask.prefab", "Bench Flask", new Vector3(7.55f, 0.7f, -3.65f), Quaternion.Euler(0f, -28f, 0f), 0.46f, true);
        PlaceDecorAsset(parent, $"{LabApparatusPrefabFolder}/Graduated_Cylinder.prefab", "Bench Graduated Cylinder", new Vector3(-7.15f, 0.7f, -3.42f), Quaternion.Euler(0f, 12f, 0f), 0.44f, true);
        PlaceDecorAsset(parent, $"{LabApparatusPrefabFolder}/rack.prefab", "Bench Tube Rack", new Vector3(7.15f, 0.7f, -3.42f), Quaternion.Euler(0f, -12f, 0f), 0.5f, true);
        PlaceDecorAsset(parent, $"{LabApparatusPrefabFolder}/analytical_lab_instruments.prefab", "Rear Bench Instruments", new Vector3(0.72f, 0.7f, -7.38f), Quaternion.Euler(0f, -8f, 0f), 0.9f, true);
        PlaceDecorAsset(parent, $"{SciFiModularPrefabFolder}/WallDoor.prefab", "Imported Rear Sci-Fi Door", new Vector3(0f, 2.85f, 8.22f), Quaternion.Euler(0f, 180f, 0f), 3.0f, false);
        PlaceDecorAsset(parent, $"{SciFiModularPrefabFolder}/Wall12.prefab", "Imported Left Rear Wall Panel", new Vector3(-7.85f, 3.05f, 8.24f), Quaternion.Euler(0f, 180f, 0f), 2.45f, false);
        PlaceDecorAsset(parent, $"{SciFiModularPrefabFolder}/Wall12.prefab", "Imported Right Rear Wall Panel", new Vector3(7.85f, 3.05f, 8.24f), Quaternion.Euler(0f, 180f, 0f), 2.45f, false);
        PlaceDecorAsset(parent, $"{SciFiModularPrefabFolder}/ProfileWindow.prefab", "Imported Left Observation Window", new Vector3(-10.86f, 3.1f, 4.1f), Quaternion.Euler(0f, 90f, 0f), 1.75f, false);
        PlaceDecorAsset(parent, $"{SciFiModularPrefabFolder}/ProfileWindow.prefab", "Imported Right Observation Window", new Vector3(10.86f, 3.1f, 4.1f), Quaternion.Euler(0f, -90f, 0f), 1.75f, false);
        PlaceDecorAsset(parent, $"{SciFiModularPrefabFolder}/Light1.prefab", "Imported Left Ceiling Light Fixture", new Vector3(-4.1f, 6.42f, -2.9f), Quaternion.Euler(90f, 0f, 0f), 1.3f, false);
        PlaceDecorAsset(parent, $"{SciFiModularPrefabFolder}/Light2.prefab", "Imported Right Ceiling Light Fixture", new Vector3(4.1f, 6.42f, -2.9f), Quaternion.Euler(90f, 0f, 0f), 1.3f, false);
        PlaceDecorAsset(parent, $"{SciFiModularPrefabFolder}/Light1.prefab", "Imported Table Ceiling Light Fixture", new Vector3(0f, 6.42f, 4.25f), Quaternion.Euler(90f, 0f, 0f), 1.4f, false);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Pipe_01.prefab", "Imported Left Wall Pipe", new Vector3(-10.82f, 3.75f, -1.8f), Quaternion.Euler(0f, 90f, 0f), 2.35f, false);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Pipe_02.prefab", "Imported Right Wall Pipe", new Vector3(10.82f, 3.75f, -1.8f), Quaternion.Euler(0f, -90f, 0f), 2.35f, false);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Pipe_Corner_01.prefab", "Imported Left Rear Pipe Corner", new Vector3(-10.78f, 4.4f, 7.55f), Quaternion.Euler(0f, 90f, 0f), 1.35f, false);
        PlaceDecorAsset(parent, $"{HaniSciFiPrefabFolder}/HJD_SFB_Pipe_Corner_02.prefab", "Imported Right Rear Pipe Corner", new Vector3(10.78f, 4.4f, 7.55f), Quaternion.Euler(0f, -90f, 0f), 1.35f, false);
    }

    static void CreateGroundedSciFiLabMachines(Transform parent)
    {
        CreateMachinePad(parent, "Left Reactor Floor Base", new Vector3(-8.55f, 0.08f, 6.45f), new Vector3(1.9f, 0.16f, 1.65f), Cyan);
        CreateMachinePad(parent, "Right Pod Floor Base", new Vector3(8.55f, 0.08f, 6.45f), new Vector3(1.9f, 0.16f, 1.65f), Violet);
        CreateMachinePad(parent, "Left Biotank Floor Base", new Vector3(-8.8f, 0.08f, 2.4f), new Vector3(1.55f, 0.16f, 1.35f), Cyan);
        CreateMachinePad(parent, "Right Cryo Floor Base", new Vector3(8.8f, 0.08f, 2.4f), new Vector3(1.55f, 0.16f, 1.35f), Amber);
        CreateMachinePad(parent, "Left Robot Arm Base", new Vector3(-7.15f, 0.08f, -5.95f), new Vector3(1.6f, 0.16f, 1.35f), Cyan);
        CreateMachinePad(parent, "Right Robot Arm Base", new Vector3(7.15f, 0.08f, -5.95f), new Vector3(1.6f, 0.16f, 1.35f), Amber);
        CreateMachinePad(parent, "Rear Data Terminal Base", new Vector3(0f, 0.08f, -7.55f), new Vector3(1.7f, 0.16f, 1.1f), Violet);

        PlaceDecorAsset(parent, $"{SciFiLabModelFolder}/019_reactor_core.blend", "Grounded Sci-Fi Reactor Core", new Vector3(-8.55f, 0.18f, 6.45f), Quaternion.Euler(0f, 22f, 0f), 1.5f, true);
        PlaceDecorAsset(parent, $"{SciFiLabModelFolder}/026_containment_pod.blend", "Grounded Sci-Fi Containment Pod", new Vector3(8.55f, 0.18f, 6.45f), Quaternion.Euler(0f, -22f, 0f), 1.45f, true);
        PlaceDecorAsset(parent, $"{SciFiLabModelFolder}/005_biotank.blend", "Grounded Sci-Fi Left Biotank", new Vector3(-8.8f, 0.18f, 2.4f), Quaternion.Euler(0f, 70f, 0f), 1.25f, true);
        PlaceDecorAsset(parent, $"{SciFiLabModelFolder}/006_cryo_tube.blend", "Grounded Sci-Fi Right Cryo Tube", new Vector3(8.8f, 0.18f, 2.4f), Quaternion.Euler(0f, -70f, 0f), 1.25f, true);
        PlaceDecorAsset(parent, $"{SciFiLabModelFolder}/013_robot_arm.blend", "Grounded Left Robot Arm", new Vector3(-7.15f, 0.18f, -5.95f), Quaternion.Euler(0f, 42f, 0f), 1.15f, true);
        PlaceDecorAsset(parent, $"{SciFiLabModelFolder}/013_robot_arm.blend", "Grounded Right Robot Arm", new Vector3(7.15f, 0.18f, -5.95f), Quaternion.Euler(0f, -42f, 0f), 1.15f, true);
        PlaceDecorAsset(parent, $"{SciFiLabModelFolder}/022_data_terminal.blend", "Grounded Sci-Fi Data Terminal", new Vector3(0f, 0.18f, -7.55f), Quaternion.Euler(0f, 0f, 0f), 0.9f, true);

        CreateSciFiMachineGlow(parent, "Left Reactor Accent", new Vector3(-8.55f, 1.1f, 6.45f), Cyan);
        CreateSciFiMachineGlow(parent, "Right Pod Accent", new Vector3(8.55f, 1.1f, 6.45f), Violet);
        CreateSciFiMachineGlow(parent, "Robot Arm Accent", new Vector3(0f, 0.9f, -5.95f), Amber);
    }

    static void CreateMachinePad(Transform parent, string name, Vector3 position, Vector3 scale, Color accent)
    {
        CreateCube(parent, name, position, scale, new Color(0.045f, 0.055f, 0.06f));
        CreateEmissiveCube(parent, $"{name} Front Glow", position + new Vector3(0f, 0.095f, -scale.z * 0.5f - 0.015f), new Vector3(scale.x * 0.82f, 0.026f, 0.035f), accent, 0.4f);
        CreateEmissiveCube(parent, $"{name} Rear Glow", position + new Vector3(0f, 0.095f, scale.z * 0.5f + 0.015f), new Vector3(scale.x * 0.82f, 0.026f, 0.035f), accent, 0.24f);
    }

    static void CreateSciFiMachineGlow(Transform parent, string name, Vector3 position, Color accent)
    {
        CreatePointLight(parent, $"{name} Soft Light", position + Vector3.up * 0.45f, accent, 0.26f, 2.8f);
        CreateEmissiveCube(parent, $"{name} Floor Marker", new Vector3(position.x, 0.14f, position.z), new Vector3(1.15f, 0.025f, 0.06f), accent, 0.38f);
    }

    static void CreateWallConsole(Transform parent, string name, Vector3 position, float yaw, Color accent)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        CreateCube(root.transform, "Console Body", Vector3.zero, new Vector3(1.5f, 0.9f, 0.12f), new Color(0.045f, 0.06f, 0.07f));
        CreateCube(root.transform, "Console Screen", new Vector3(0f, 0.12f, -0.07f), new Vector3(1.1f, 0.48f, 0.035f), Color.Lerp(accent, Color.black, 0.45f));
        CreateCube(root.transform, "Console Scanline", new Vector3(0f, 0.36f, -0.095f), new Vector3(0.9f, 0.025f, 0.025f), accent);
        CreateCube(root.transform, "Console Base Line", new Vector3(0f, -0.36f, -0.095f), new Vector3(1.2f, 0.025f, 0.025f), accent);
    }

    static void CreatePrimitiveLabBench(Transform parent, string name, Vector3 position, float yaw)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        CreateCube(root.transform, "Bench Top", Vector3.zero, new Vector3(1.8f, 0.12f, 0.75f), new Color(0.055f, 0.065f, 0.07f));
        CreateCube(root.transform, "Bench Stem", new Vector3(0f, -0.36f, 0f), new Vector3(0.28f, 0.72f, 0.28f), LabPanel);
        CreateCylinder(root.transform, "Sample Dish", new Vector3(-0.52f, 0.12f, -0.15f), new Vector3(0.26f, 0.045f, 0.26f), new Color(0.48f, 0.32f, 0.12f));
        CreateCylinder(root.transform, "Vial", new Vector3(0.5f, 0.25f, -0.12f), new Vector3(0.1f, 0.28f, 0.1f), new Color(0.0f, 0.25f, 0.3f));
    }

    static void CreateCleanContainmentColumn(Transform parent, string name, Vector3 position, Color accent)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent);
        root.transform.position = position;

        CreateCylinder(root.transform, "Column Base", new Vector3(0f, -0.32f, 0f), new Vector3(0.58f, 0.1f, 0.58f), LabPanel);
        CreateCylinder(root.transform, "Dark Glass", new Vector3(0f, 0.34f, 0f), new Vector3(0.46f, 1.05f, 0.46f), new Color(0.025f, 0.08f, 0.09f));
        CreateCylinder(root.transform, "Column Cap", new Vector3(0f, 0.96f, 0f), new Vector3(0.58f, 0.1f, 0.58f), LabPanel);
        CreateCube(root.transform, "Inner Scanline", new Vector3(0f, 0.34f, 0f), new Vector3(0.045f, 0.9f, 0.045f), Color.Lerp(accent, Color.black, 0.35f));
    }

    static void CreateLabExperience(Transform parent)
    {
        var experience = new GameObject("Interactive Chemistry Exhibit");
        experience.transform.SetParent(parent);

        var manager = experience.AddComponent<ChemistryLabDisplayManager>();
        manager.SetModelAssets(BuildElementModelAssets());

        var table = CreatePeriodicTable(experience.transform, manager, out var categoryButtons, out var elementButtons, out var elementButtonRoot, out var tableGroupGlow);
        table.transform.position = new Vector3(0f, 2.95f, 6.35f);
        table.transform.rotation = Quaternion.identity;
        manager.SetTableGroupGlow(tableGroupGlow);

        var pedestalRoot = new GameObject("Pedestals");
        pedestalRoot.transform.SetParent(experience.transform);
        var pedestals = new ElementPedestal[4];
        var positions = new[]
        {
            new Vector3(-4.2f, 0f, -3.35f),
            new Vector3(-1.4f, 0f, -3.35f),
            new Vector3(1.4f, 0f, -3.35f),
            new Vector3(4.2f, 0f, -3.35f)
        };

        for (var i = 0; i < pedestals.Length; i++)
            pedestals[i] = CreatePedestal(pedestalRoot.transform, i + 1, positions[i]);

        CreatePedestalConduitLayout(experience.transform, positions);

        var labelRoot = new GameObject("Selected Element Label");
        labelRoot.transform.SetParent(experience.transform);
        labelRoot.transform.position = new Vector3(0f, 2.65f, -3.35f);
        var overheadLabel = LabText.Create(labelRoot.transform, "SelectedElementText", "Select\nElement", Vector3.zero, 0.3f, new Vector2(2.2f, 1.0f));
        overheadLabel.fontStyle = FontStyles.Bold;
        overheadLabel.color = Cyan;

        manager.Configure(pedestals, overheadLabel, elementButtonRoot.transform, categoryButtons.ToArray(), elementButtons.ToArray());
    }

    static void CreatePedestalConduitLayout(Transform parent, Vector3[] pedestalPositions)
    {
        var root = new GameObject("Pedestal Service Conduits");
        root.transform.SetParent(parent, false);

        CreateCube(root.transform, "Rear Service Spine", new Vector3(0f, 0.14f, -5.05f), new Vector3(9.45f, 0.06f, 0.18f), LabDark);
        CreateEmissiveCube(root.transform, "Rear Service Spine Glow", new Vector3(0f, 0.19f, -5.05f), new Vector3(8.8f, 0.025f, 0.04f), Cyan, 0.34f);

        for (var i = 0; i < pedestalPositions.Length; i++)
        {
            var position = pedestalPositions[i];
            var accent = i % 2 == 0 ? Cyan : Amber;
            var zCenter = (position.z - 5.05f) * 0.5f - 0.02f;
            var zLength = Mathf.Abs(position.z + 5.05f);

            CreateCube(root.transform, $"Pedestal {i + 1} Power Conduit", new Vector3(position.x, 0.135f, zCenter), new Vector3(0.15f, 0.05f, zLength), LabDark);
            CreateEmissiveCube(root.transform, $"Pedestal {i + 1} Signal Strip", new Vector3(position.x, 0.188f, zCenter), new Vector3(0.04f, 0.025f, Mathf.Max(0.12f, zLength - 0.22f)), accent, 0.36f);
            CreateCube(root.transform, $"Pedestal {i + 1} Access Plate", new Vector3(position.x, 0.145f, position.z + 0.85f), new Vector3(1.3f, 0.035f, 0.42f), new Color(0.08f, 0.095f, 0.105f));
            CreateEmissiveCube(root.transform, $"Pedestal {i + 1} Access Plate Front Tick", new Vector3(position.x, 0.18f, position.z + 1.06f), new Vector3(0.86f, 0.022f, 0.03f), accent, 0.38f);
        }
    }

    static GameObject CreatePeriodicTable(Transform parent, ChemistryLabDisplayManager manager, out List<LabSelectionButton> categoryButtons, out List<LabSelectionButton> elementButtons, out GameObject elementButtonRoot, out PeriodicTableGroupGlow tableGroupGlow)
    {
        categoryButtons = new List<LabSelectionButton>();
        elementButtons = new List<LabSelectionButton>();
        tableGroupGlow = null;

        var root = new GameObject("Periodic Table Exhibit");
        root.transform.SetParent(parent);

        CreateCube(root.transform, "Dark Table Backplate", new Vector3(0f, 0f, 0.08f), new Vector3(7.05f, 4.35f, 0.08f), new Color(0.025f, 0.035f, 0.04f));
        CreateCube(root.transform, "Table Wall Glow Plate", new Vector3(0f, 0f, 0.12f), new Vector3(7.55f, 4.75f, 0.035f), new Color(0.055f, 0.075f, 0.085f));
        CreateTablePresentationFrame(root.transform);
        var providedTable = PlacePrefab(root.transform, PeriodicTableModelPath, "Provided Periodic Table Base", Vector3.zero, Quaternion.identity, 6.45f, false);
        ColorProvidedPeriodicTable(providedTable);

        if (providedTable != null)
        {
            elementButtonRoot = new GameObject("Invisible Element Hitboxes");
            elementButtonRoot.transform.SetParent(providedTable.transform, false);
            elementButtonRoot.transform.localPosition = ElementHitboxRootOffset;
            CreateElementButtonGrid(elementButtonRoot.transform, manager, elementButtons);
            tableGroupGlow = CreateTableGroupGlow(providedTable.transform);
        }
        else
        {
            elementButtonRoot = new GameObject("Fallback Element Hitboxes");
            elementButtonRoot.transform.SetParent(root.transform, false);
            CreateElementButtonGrid(elementButtonRoot.transform, manager, elementButtons);
        }

        CreateCategoryButtonGrid(root.transform, manager, categoryButtons);
        CreateCube(root.transform, "Top Cyan Frame", new Vector3(0f, 1.72f, -0.22f), new Vector3(7.05f, 0.04f, 0.04f), Cyan);
        CreateCube(root.transform, "Bottom Amber Frame", new Vector3(0f, -2.25f, -0.22f), new Vector3(7.05f, 0.04f, 0.04f), Amber);
        CreateCube(root.transform, "Left Table Frame", new Vector3(-3.56f, -0.24f, -0.22f), new Vector3(0.04f, 3.95f, 0.04f), Cyan);
        CreateCube(root.transform, "Right Table Frame", new Vector3(3.56f, -0.24f, -0.22f), new Vector3(0.04f, 3.95f, 0.04f), Amber);
        return root;
    }

    static void CreateTablePresentationFrame(Transform parent)
    {
        CreateCube(parent, "Table Upper Support Beam", new Vector3(0f, 2.02f, -0.2f), new Vector3(8.25f, 0.16f, 0.14f), LabDark);
        CreateCube(parent, "Table Lower Support Beam", new Vector3(0f, -2.48f, -0.2f), new Vector3(8.25f, 0.16f, 0.14f), LabDark);
        CreateCube(parent, "Table Left Support Pylon", new Vector3(-4.03f, -0.24f, -0.2f), new Vector3(0.24f, 4.55f, 0.16f), LabPanel);
        CreateCube(parent, "Table Right Support Pylon", new Vector3(4.03f, -0.24f, -0.2f), new Vector3(0.24f, 4.55f, 0.16f), LabPanel);
        CreateEmissiveCube(parent, "Table Upper Blue Scan Rail", new Vector3(0f, 1.9f, -0.31f), new Vector3(7.35f, 0.035f, 0.035f), Cyan, 0.7f);
        CreateEmissiveCube(parent, "Table Lower Amber Scan Rail", new Vector3(0f, -2.34f, -0.31f), new Vector3(7.35f, 0.035f, 0.035f), Amber, 0.42f);
        CreateEmissiveCube(parent, "Table Left Pylon Glow", new Vector3(-4.18f, -0.24f, -0.31f), new Vector3(0.04f, 3.85f, 0.035f), Cyan, 0.45f);
        CreateEmissiveCube(parent, "Table Right Pylon Glow", new Vector3(4.18f, -0.24f, -0.31f), new Vector3(0.04f, 3.85f, 0.035f), Violet, 0.42f);
    }

    static void CreateElementButtonGrid(Transform parent, ChemistryLabDisplayManager manager, List<LabSelectionButton> buttons)
    {
        foreach (var record in ChemistryElementLibrary.All)
            buttons.Add(CreateElementButton(parent, manager, record, GetPeriodicSelectorPosition(record)));
    }

    static void CreateCategoryButtonGrid(Transform parent, ChemistryLabDisplayManager manager, List<LabSelectionButton> categoryButtons)
    {
        var legend = new GameObject("Element Group Selector Legend");
        legend.transform.SetParent(parent, false);
        legend.transform.localPosition = new Vector3(4.72f, -0.22f, -0.28f);

        CreateCube(legend.transform, "Legend Backplate", Vector3.zero, new Vector3(1.78f, 3.58f, 0.05f), new Color(0.018f, 0.025f, 0.032f));
        CreateEmissiveCube(legend.transform, "Legend Header Rail", new Vector3(0f, 1.62f, -0.045f), new Vector3(1.48f, 0.03f, 0.025f), Cyan, 0.78f);
        CreateEmissiveCube(legend.transform, "Legend Footer Rail", new Vector3(0f, -1.62f, -0.045f), new Vector3(1.48f, 0.022f, 0.025f), Violet, 0.5f);
        var header = LabText.Create(legend.transform, "Legend Header", "Element Groups", new Vector3(0f, 1.44f, -0.06f), 0.16f, new Vector2(1.54f, 0.28f));
        LabText.FacePeriodicTableSide(header.transform);
        header.fontStyle = FontStyles.Bold;
        header.color = Color.Lerp(Cyan, Color.white, 0.2f);

        var categories = new[]
        {
            ElementCategory.AlkaliMetal,
            ElementCategory.AlkalineEarthMetal,
            ElementCategory.TransitionMetal,
            ElementCategory.PostTransitionMetal,
            ElementCategory.Metalloid,
            ElementCategory.ReactiveNonmetal,
            ElementCategory.Halogen,
            ElementCategory.NobleGas,
            ElementCategory.Lanthanide,
            ElementCategory.Actinide,
            ElementCategory.Unknown
        };

        for (var i = 0; i < categories.Length; i++)
        {
            var category = categories[i];
            var button = CreateButtonBase(legend.transform, $"{ChemistryElementLibrary.GetCategoryLabel(category)} Button", new Vector3(0f, 1.15f - i * 0.245f, -0.08f), new Vector3(1.38f, 0.19f, 0.045f), ChemistryElementLibrary.GetCategoryColor(category));
            CreateCategoryButtonLabel(button.transform, GetCategoryButtonLabel(category));
            var selector = button.AddComponent<LabSelectionButton>();
            selector.ConfigureCategory(manager, category, button.GetComponent<Renderer>());
            categoryButtons.Add(selector);
        }
    }

    static PeriodicTableGroupGlow CreateTableGroupGlow(Transform parent)
    {
        var root = new GameObject("Periodic Table Group Glow");
        root.transform.SetParent(parent, false);
        root.transform.localPosition = ElementHitboxRootOffset;

        var byCategory = new Dictionary<ElementCategory, List<Renderer>>();
        foreach (ElementCategory category in System.Enum.GetValues(typeof(ElementCategory)))
            byCategory[category] = new List<Renderer>();

        foreach (var record in ChemistryElementLibrary.All)
        {
            var tile = CreateGlowTile(
                root.transform,
                $"{record.Symbol} {record.Category} Glow",
                GetPeriodicSelectorPosition(record) + new Vector3(0f, 0f, -0.034f),
                new Vector3(ObjTileWidth * 1.08f, ObjTileHeight * 1.08f, 0.014f),
                record.AccentColor,
                0.58f,
                2.65f);

            tile.SetActive(false);
            byCategory[record.Category].Add(tile.GetComponent<Renderer>());
        }

        var component = root.AddComponent<PeriodicTableGroupGlow>();
        var groups = new List<PeriodicTableGroupGlow.GlowGroup>();
        foreach (var pair in byCategory)
        {
            if (pair.Value.Count == 0)
                continue;

            groups.Add(new PeriodicTableGroupGlow.GlowGroup
            {
                Category = pair.Key,
                Renderers = pair.Value.ToArray()
            });
        }

        component.Configure(groups.ToArray());
        return component;
    }

    static string GetCategoryButtonLabel(ElementCategory category)
    {
        return category switch
        {
            ElementCategory.AlkaliMetal => "Alkali\nMetals",
            ElementCategory.AlkalineEarthMetal => "Alkaline\nEarth",
            ElementCategory.TransitionMetal => "Transition\nMetals",
            ElementCategory.PostTransitionMetal => "Post-Transition",
            ElementCategory.Metalloid => "Metalloids",
            ElementCategory.ReactiveNonmetal => "Reactive\nNonmetals",
            ElementCategory.Halogen => "Halogens",
            ElementCategory.NobleGas => "Noble\nGases",
            ElementCategory.Lanthanide => "Lanthanides",
            ElementCategory.Actinide => "Actinides",
            ElementCategory.Unknown => "Unknown",
            _ => ChemistryElementLibrary.GetCategoryLabel(category)
        };
    }

    static void CreateCategoryButtonLabel(Transform button, string text)
    {
        var label = LabText.Create(button.parent, $"{button.name} Label", text, button.localPosition + new Vector3(0f, 0f, -0.055f), 0.108f, new Vector2(1.25f, 0.17f));
        LabText.FacePeriodicTableSide(label.transform);
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
    }

    static LabSelectionButton CreateElementButton(Transform parent, ChemistryLabDisplayManager manager, ChemistryElementRecord record, Vector3 localPosition)
    {
        var button = CreateTransparentTile(parent, $"{record.Symbol} Element Hitbox", localPosition, new Vector3(ObjTileWidth, ObjTileHeight, 0.035f), record.AccentColor, 0.015f, true);
        var interactable = button.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        interactable.hoverEntered.AddListener(_ => button.transform.localScale = new Vector3(ObjTileWidth * 1.08f, ObjTileHeight * 1.08f, 0.05f));
        interactable.hoverExited.AddListener(_ => button.transform.localScale = new Vector3(ObjTileWidth, ObjTileHeight, 0.035f));

        var selector = button.AddComponent<LabSelectionButton>();
        selector.ConfigureElement(manager, record, button.GetComponent<Renderer>());
        return selector;
    }

    static Vector3 GetPeriodicSelectorPosition(ChemistryElementRecord record)
    {
        var tablePosition = ChemistryElementLibrary.GetTablePosition(record.AtomicNumber);
        if (tablePosition.period == 8 || tablePosition.period == 9)
        {
            var fBlockColumn = Mathf.Max(0, tablePosition.group - 3);
            var y = tablePosition.period == 8 ? ObjLanthanideY : ObjActinideY;
            return new Vector3(ObjFBlockStartX + fBlockColumn * ObjTilePitchX, y, ObjHitboxZ);
        }

        return new Vector3(
            ObjStartX + (tablePosition.group - 1) * ObjTilePitchX,
            ObjStartY - (tablePosition.period - 1) * ObjTilePitchY,
            ObjHitboxZ);
    }

    static void ColorProvidedPeriodicTable(GameObject table)
    {
        if (table == null)
            return;

        foreach (var renderer in table.GetComponentsInChildren<Renderer>(true))
        {
            var objectName = renderer.gameObject.name;
            if (objectName.Contains("Red_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.78f, 0.12f, 0.16f));
            else if (objectName.Contains("Orange_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.93f, 0.58f, 0.16f));
            else if (objectName.Contains("Blue_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.48f, 0.68f, 0.9f));
            else if (objectName.Contains("Lavender_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.62f, 0.47f, 0.72f));
            else if (objectName.Contains("Gold_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.95f, 0.8f, 0.16f));
            else if (objectName.Contains("Green_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.62f, 0.78f, 0.46f));
            else if (objectName.Contains("Beige_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.46f, 0.68f, 0.58f));
            else if (objectName.Contains("Gray_Cube") || objectName.Contains("Grey_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.55f, 0.55f, 0.55f));
            else if (objectName.Contains("Purple_Cube"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.88f, 0.55f, 0.7f));
            else if (objectName.Contains("Back_Board"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.1f, 0.12f, 0.14f));
            else if (objectName.Contains("Table_Border"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.018f, 0.022f, 0.026f));
            else if (objectName.StartsWith("Text"))
                renderer.sharedMaterial = CreateMaterial(new Color(0.015f, 0.018f, 0.02f));
        }
    }

    static ElementPedestal CreatePedestal(Transform parent, int number, Vector3 position)
    {
        var root = new GameObject($"Pedestal {number}");
        root.transform.SetParent(parent);
        root.transform.position = position;

        CreateCylinder(root.transform, "Base Ring", Vector3.zero, new Vector3(1.25f, 0.16f, 1.25f), new Color(0.035f, 0.045f, 0.05f));
        CreateCylinder(root.transform, "Base Accent", new Vector3(0f, 0.095f, 0f), new Vector3(1.02f, 0.028f, 1.02f), Color.Lerp(Cyan, Color.black, 0.42f));
        CreateCylinder(root.transform, "Lower Shadow Ring", new Vector3(0f, -0.12f, 0f), new Vector3(1.38f, 0.055f, 1.38f), Color.black);
        CreateEmissiveCube(root.transform, "Pedestal Front Glow Tag", new Vector3(0f, 0.13f, 0.73f), new Vector3(0.72f, 0.032f, 0.04f), Cyan, 0.62f);
        CreateEmissiveCube(root.transform, "Pedestal Rear Glow Tag", new Vector3(0f, 0.13f, -0.73f), new Vector3(0.72f, 0.032f, 0.04f), Amber, 0.34f);

        var platform = new GameObject("Lifting Platform");
        platform.transform.SetParent(root.transform, false);
        platform.transform.localPosition = new Vector3(0f, -0.72f, 0f);
        CreateCylinder(platform.transform, "Column", new Vector3(0f, 0.34f, 0f), new Vector3(0.34f, 0.75f, 0.34f), LabPanel);
        CreateCylinder(platform.transform, "Top", new Vector3(0f, 0.79f, 0f), new Vector3(1.02f, 0.11f, 1.02f), new Color(0.16f, 0.2f, 0.22f));
        CreateCylinder(platform.transform, "Top Accent Ring", new Vector3(0f, 0.865f, 0f), new Vector3(0.84f, 0.025f, 0.84f), Color.Lerp(Cyan, Color.black, 0.35f));

        var contentRoot = new GameObject("Content Root");
        contentRoot.transform.SetParent(platform.transform, false);
        contentRoot.transform.localPosition = new Vector3(0f, 1.14f, 0f);

        var title = LabText.Create(root.transform, "Pedestal Title", $"Pedestal {number}", new Vector3(0f, 0.3f, 0.78f), 0.16f, new Vector2(1.34f, 0.3f));
        title.fontStyle = FontStyles.Bold;
        title.color = Color.Lerp(Cyan, Color.white, 0.2f);

        var pedestal = root.AddComponent<ElementPedestal>();
        pedestal.Configure(platform.transform, contentRoot.transform, title);
        return pedestal;
    }

    static GameObject CreateButtonBase(Transform parent, string name, Vector3 localPosition, Vector3 scale, Color color)
    {
        CreateCube(parent, $"{name} Dark Backplate", localPosition + new Vector3(0f, 0f, 0.018f), new Vector3(scale.x + 0.08f, scale.y + 0.07f, 0.025f), new Color(0.018f, 0.024f, 0.03f));
        var button = CreateCube(parent, name, localPosition, scale, Color.Lerp(color, Color.black, 0.28f));
        CreateEmissiveCube(parent, $"{name} Top Glow Rail", localPosition + new Vector3(0f, scale.y * 0.62f, -0.038f), new Vector3(scale.x * 0.88f, 0.018f, 0.018f), color, 0.75f);
        CreateEmissiveCube(parent, $"{name} Bottom Glow Rail", localPosition + new Vector3(0f, -scale.y * 0.62f, -0.038f), new Vector3(scale.x * 0.88f, 0.014f, 0.018f), color, 0.5f);
        CreateEmissiveCube(parent, $"{name} Left Glow Tick", localPosition + new Vector3(-scale.x * 0.52f, 0f, -0.038f), new Vector3(0.018f, scale.y * 0.82f, 0.018f), color, 0.45f);
        CreateEmissiveCube(parent, $"{name} Right Glow Tick", localPosition + new Vector3(scale.x * 0.52f, 0f, -0.038f), new Vector3(0.018f, scale.y * 0.82f, 0.018f), color, 0.45f);
        var interactable = button.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        interactable.hoverEntered.AddListener(_ => button.transform.localScale = scale * 1.06f);
        interactable.hoverExited.AddListener(_ => button.transform.localScale = scale);
        return button;
    }

    static GameObject CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = position;
        cube.transform.localScale = scale;
        ApplyMaterial(cube, color);
        return cube;
    }

    static GameObject CreateCylinder(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
    {
        var cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.name = name;
        cylinder.transform.SetParent(parent, false);
        cylinder.transform.localPosition = position;
        cylinder.transform.localScale = scale;
        ApplyMaterial(cylinder, color);
        return cylinder;
    }

    static GameObject CreateTransparentTile(Transform parent, string name, Vector3 position, Vector3 scale, Color color, float alpha, bool keepCollider)
    {
        var tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tile.name = name;
        tile.transform.SetParent(parent, false);
        tile.transform.localPosition = position;
        tile.transform.localScale = scale;

        if (!keepCollider)
            Object.DestroyImmediate(tile.GetComponent<Collider>());

        var material = CreateMaterial(new Color(color.r, color.g, color.b, alpha));
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 1f);
        material.renderQueue = 3000;
        tile.GetComponent<Renderer>().sharedMaterial = material;
        return tile;
    }

    static GameObject CreateGlowTile(Transform parent, string name, Vector3 position, Vector3 scale, Color color, float alpha, float glow)
    {
        var tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tile.name = name;
        tile.transform.SetParent(parent, false);
        tile.transform.localPosition = position;
        tile.transform.localScale = scale;
        Object.DestroyImmediate(tile.GetComponent<Collider>());
        tile.GetComponent<Renderer>().sharedMaterial = CreateGlowMaterial(color, alpha, glow);
        return tile;
    }

    static void ApplyMaterial(GameObject target, Color color)
    {
        var renderer = target.GetComponent<Renderer>();
        if (renderer == null)
            return;

        renderer.sharedMaterial = CreateMaterial(color);
    }

    static GameObject CreateEmissiveCube(Transform parent, string name, Vector3 position, Vector3 scale, Color color, float glow)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = position;
        cube.transform.localScale = scale;
        cube.GetComponent<Renderer>().sharedMaterial = CreateEmissiveMaterial(color, glow);
        Object.DestroyImmediate(cube.GetComponent<Collider>());
        return cube;
    }

    static Material CreateMaterial(Color color)
    {
        var material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        material.color = color;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_EmissionColor"))
        {
            material.DisableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", Color.black);
        }

        return material;
    }

    static Material CreateEmissiveMaterial(Color color, float glow)
    {
        var material = CreateMaterial(Color.Lerp(color, Color.white, 0.18f));
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * glow);
        }

        return material;
    }

    static Material CreateGlowMaterial(Color color, float alpha, float glow)
    {
        var visibleColor = new Color(color.r, color.g, color.b, alpha);
        var material = CreateMaterial(visibleColor);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 1f);
        material.renderQueue = 3000;

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", visibleColor);

        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * glow);
        }

        return material;
    }

    static GameObject PlaceDecorAsset(Transform parent, string assetPath, string name, Vector3 localPosition, Quaternion localRotation, float targetMaxSize, bool alignBottom)
    {
        var instance = PlacePrefab(parent, assetPath, name, localPosition, localRotation, targetMaxSize, alignBottom);
        if (instance != null)
            SanitizeDecorAsset(instance);

        return instance;
    }

    static void SanitizeDecorAsset(GameObject root)
    {
        foreach (var light in root.GetComponentsInChildren<Light>(true))
            light.enabled = false;

        foreach (var camera in root.GetComponentsInChildren<Camera>(true))
            camera.enabled = false;

        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            var materials = renderer.sharedMaterials;
            for (var i = 0; i < materials.Length; i++)
            {
                if (materials[i] == null)
                    continue;

                var copiedMaterial = new Material(materials[i]);
                SanitizeDecorMaterial(copiedMaterial);
                materials[i] = copiedMaterial;
            }

            renderer.sharedMaterials = materials;
        }
    }

    static void SanitizeDecorMaterial(Material material)
    {
        if (material.HasProperty("_EmissionColor"))
        {
            material.DisableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", Color.black);
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", TameBrightColor(material.GetColor("_BaseColor"), 0.72f));

        if (material.HasProperty("_Color"))
            material.SetColor("_Color", TameBrightColor(material.GetColor("_Color"), 0.72f));
    }

    static Color TameBrightColor(Color color, float maxValue)
    {
        var maxChannel = Mathf.Max(color.r, color.g, color.b);
        if (maxChannel <= maxValue)
            return color;

        var scale = maxValue / maxChannel;
        return new Color(color.r * scale, color.g * scale, color.b * scale, color.a);
    }

    static GameObject PlacePrefab(Transform parent, string assetPath, string name, Vector3 localPosition, Quaternion localRotation, float targetMaxSize, bool alignBottom)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
            return null;

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        instance.name = name;
        instance.transform.localPosition = localPosition;
        instance.transform.localRotation = localRotation;
        instance.transform.localScale = Vector3.one;
        FitToMaxDimension(instance, targetMaxSize);

        if (alignBottom && TryGetRendererBounds(instance, out var bounds))
        {
            var targetWorldY = parent.TransformPoint(localPosition).y;
            instance.transform.position += Vector3.up * (targetWorldY - bounds.min.y);
        }

        return instance;
    }

    static void FitToMaxDimension(GameObject instance, float targetMaxSize)
    {
        if (targetMaxSize <= 0f || !TryGetRendererBounds(instance, out var bounds))
            return;

        var currentMax = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        if (currentMax > 0.0001f)
            instance.transform.localScale *= targetMaxSize / currentMax;
    }

    static bool TryGetRendererBounds(GameObject instance, out Bounds bounds)
    {
        var renderers = instance.GetComponentsInChildren<Renderer>();
        bounds = new Bounds(instance.transform.position, Vector3.zero);
        if (renderers.Length == 0)
            return false;

        bounds = renderers[0].bounds;
        for (var i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return true;
    }

    static ElementModelAssets[] BuildElementModelAssets()
    {
        var assets = new List<ElementModelAssets>();
        foreach (var record in ChemistryElementLibrary.All)
        {
            var fileStem = $"{record.AtomicNumber:000}_{record.Symbol}_{record.Name}";
            assets.Add(new ElementModelAssets
            {
                Symbol = record.Symbol,
                AtomModel = LoadModel($"{AtomModelFolder}/{fileStem}.blend"),
                PureFormModel = LoadModel($"{PureFormModelFolder}/{fileStem}_pure_form.blend"),
                RealWorldItemModel = LoadFirstModel(
                    $"{EverydayItemModelFolder}/{fileStem}_everyday_item.blend",
                    $"{LegacyEverydayItemModelFolder}/{fileStem}_everyday_item.blend")
            });
        }

        return assets.ToArray();
    }

    static GameObject LoadFirstModel(params string[] assetPaths)
    {
        foreach (var assetPath in assetPaths)
        {
            var model = LoadModel(assetPath);
            if (model != null)
                return model;
        }

        return null;
    }

    static GameObject LoadModel(string assetPath)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
    }

    static void AddSceneToBuildSettings(string scenePath)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (var scene in scenes)
        {
            if (scene.path == scenePath)
                return;
        }

        scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
