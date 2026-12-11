using System;
using System.IO;
using System.Linq;
using ChemistryVRLab;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Runs only on request; never saves scenes or changes gameplay settings.
[InitializeOnLoad]
public static class LabMaterialPreview
{
    const string Key = "ChemistryVRLab.MaterialPreview";
    const string Output = "Verification/VisualRepair";
    static int frames;
    static LabMaterialPreview() { EditorApplication.update += Tick; }
    public static void Login() => Run("Login");
    public static void Lab() => Run("ChemistryVRLab_Expanded");
    static void Run(string scene)
    {
        SessionState.SetString(Key, scene);
        SessionState.SetInt(Key + ".PreviousMode", SessionState.GetInt(LabInputMode.EditorPreferenceKey, 0));
        SessionState.SetInt(LabInputMode.EditorPreferenceKey, (int)LabControlMode.DesktopPreview);
        EditorSceneManager.OpenScene("Assets/ChemistryVRLab/Scenes/" + scene + ".unity");
        EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        string scene = SessionState.GetString(Key, "");
        if (scene == "" || !EditorApplication.isPlaying) return;
        if (++frames < 180) return;
        if (scene == "Login" && UnityEngine.Object.FindAnyObjectByType<LoginLabEnvironment>() == null) return;
        if (scene != "Login" && UnityEngine.Object.FindAnyObjectByType<LabVisualPolish>()?.Applied != true) return;
        bool success = false;
        try
        {
            Directory.CreateDirectory(Output);
            var materials = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .SelectMany(r => r.sharedMaterials).Distinct().ToArray();
            var issues = materials.Where(m => m == null || m.shader == null || !m.shader.isSupported ||
                m.shader.name == "Hidden/InternalErrorShader" || m.shader.name == "Standard" || LabMaterialRepair.IsBuiltinUnlit(m.shader.name) || m.shader.name.StartsWith("Legacy Shaders/")).ToArray();
            File.WriteAllLines(Output + "/" + scene + "-shaders.txt", materials.Select(m => m == null ? "MISSING" : m.name + " : " + m.shader.name + " : base=" + (m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString() : "none") + " id=" + m.GetEntityId()));
            if (issues.Length > 0) throw new Exception(issues.Length + " incompatible runtime materials");
            foreach (string name in new[] { "LitOpaque", "LitTransparent", "UnlitOpaque", "UnlitTransparent" })
            {
                var mat = Resources.Load<Material>("LabMaterials/" + name);
                bool transparent = name.EndsWith("Transparent");
                if (mat == null || (mat.GetFloat("_Surface") == 1) != transparent || mat.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT") != transparent || (mat.GetInt("_ZWrite") == 0) != transparent)
                    throw new Exception("Incorrect player material template: " + name);
            }
            var camera = Camera.main;
            if (camera == null) throw new Exception("No preview camera");
            if (scene == "Login") Capture(camera, Output + "/login.png");
            else
            {
                View(camera, new Vector3(0,2,-1.5f), new Vector3(0,3.3f,6.7f), "exhibit");
                UnityEngine.Object.FindFirstObjectByType<ChemistryLabDisplayManager>().SelectElement("Cu");
                View(camera, new Vector3(0,2,1), new Vector3(0,2.7f,-7.8f), "gallery");
                View(camera, new Vector3(7,2,4), new Vector3(15,2,2), "door-archive");
                View(camera, new Vector3(26,2,-4), new Vector3(26,3.3f,6), "assessment");
                CaptureActivities(camera);
            }
            File.WriteAllText(Output + "/" + scene + "-result.txt", "PASS: " + materials.Length + " runtime materials compatible; opaque/transparent player templates verified; screenshots captured. No headset test.");
            success = true;
        }
        catch (Exception e) { Debug.LogException(e); File.WriteAllText(Output + "/" + scene + "-result.txt", "FAIL: " + e); }
        finally
        {
            SessionState.EraseString(Key);
            SessionState.SetInt(LabInputMode.EditorPreferenceKey, SessionState.GetInt(Key + ".PreviousMode", 0));
            if (Application.isBatchMode) EditorApplication.Exit(success ? 0 : 1);
            else EditorApplication.ExitPlaymode();
        }
    }
    static void CaptureActivities(Camera camera)
    {
        // Local presentation previews only: never Finish an attempt or submit grades.
        var room = UnityEngine.Object.FindFirstObjectByType<ChemistryVRLab.Quizzes.QuizRoomController>();
        room.Begin(new ChemistryVRLab.Quizzes.QuizOptions { Kind = ChemistryVRLab.Quizzes.QuizKind.Formula, ActivityIds = new[] { "H2O" } });
        PlacePreviewToken(room, "H", "atoms"); PlacePreviewToken(room, "H", "atoms"); PlacePreviewToken(room, "O", "atoms");
        View(camera, new Vector3(23, 2.7f, -2.7f), new Vector3(26.8f, 1.2f, .8f), "formula-builder");
        room.Begin(new ChemistryVRLab.Quizzes.QuizOptions { Kind = ChemistryVRLab.Quizzes.QuizKind.ElectronShells, Symbols = new[] { "O" } });
        PlacePreviewToken(room, "electron", "shell-1"); PlacePreviewToken(room, "electron", "shell-1");
        for (int i = 0; i < 6; i++) PlacePreviewToken(room, "electron", "shell-2");
        View(camera, new Vector3(23.6f, 2.4f, -3.4f), new Vector3(26, 1.8f, 1), "electron-shells");
        room.Begin(new ChemistryVRLab.Quizzes.QuizOptions { Kind = ChemistryVRLab.Quizzes.QuizKind.PeriodicTable });
        View(camera, new Vector3(26, 2, -4.3f), new Vector3(26, 1.9f, 2), "table-activity");
        room.Begin(new ChemistryVRLab.Quizzes.QuizOptions { Kind = ChemistryVRLab.Quizzes.QuizKind.Reaction, ActivityIds = new[] { "gas-bubbles" } });
        View(camera, new Vector3(22.8f, 2.5f, -3.5f), new Vector3(26.5f, 1.4f, 1), "reaction-station");
        room.ShowMenu();
    }
    static void PlacePreviewToken(ChemistryVRLab.Quizzes.QuizRoomController room, string tokenId, string slot)
    {
        room.SelectToken(room.Tokens.First(t => !t.IsPlaced && t.TokenId == tokenId));
        if (!room.PlaceSelected(room.Targets.First(t => t.SlotId == slot && !room.IsOccupied(t))))
            throw new Exception("Preview placement failed: " + tokenId);
    }
    static void View(Camera camera, Vector3 position, Vector3 target, string name)
    {
        camera.transform.position = position; camera.transform.LookAt(target);
        Capture(camera, Output + "/" + name + ".png");
    }
    public static void RenderCamera(Camera camera)
    {
        var pipeline = (UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
        bool batching = pipeline.useSRPBatcher;
        try
        {
            // Batch captures can reuse stale per-material buffers without regular Game-view rendering.
            // This affects the capture only; player and interactive Editor settings are preserved.
            if (Application.isBatchMode) pipeline.useSRPBatcher = false;
            UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,
                new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = camera.targetTexture });
        }
        finally { pipeline.useSRPBatcher = batching; }
    }
    static void Capture(Camera camera, string path)
    {
        var target = RenderTexture.GetTemporary(1600, 1000, 24);
        var previous = camera.targetTexture; var active = RenderTexture.active;
        var pixels = new Texture2D(1600, 1000, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target; RenderCamera(camera); RenderTexture.active = target;
            pixels.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0); pixels.Apply();
            File.WriteAllBytes(path, pixels.EncodeToPNG());
        }
        finally { camera.targetTexture = previous; RenderTexture.active = active; RenderTexture.ReleaseTemporary(target); UnityEngine.Object.DestroyImmediate(pixels); }
    }
}
