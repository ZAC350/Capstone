using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryVRLab;
using ChemistryVRLab.Quizzes;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

[InitializeOnLoad]
public static class LabXRVerification
{
    const string Key = "ChemistryVRLab.XRVerification";
    const string Output = "Verification/XRIntegration";
    static Queue<Action> steps;
    static readonly List<string> checks = new List<string>();
    static LabInputMode mode;
    static QuizRoomController room;
    static XRBaseInteractor interactor;
    static QuizToken held;
    static LabSprint sprint;
    static ContinuousMoveProvider movement;
    static float walkSpeed;
    static double next;
    static bool stopping;

    static LabXRVerification()
    {
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += state => {
            if (state == PlayModeStateChange.ExitingPlayMode) SessionState.SetBool(Key, false);
        };
    }

    [MenuItem("Chemistry VR Lab/Verify XR Controls in Play Mode")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before verification.");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(LabExpansionBuilder.ScenePath);
        Directory.CreateDirectory(Output);
        stopping = false; steps = null;
        SessionState.SetBool("ChemistryVRLab.IntegrationVerification", false);
        SessionState.SetInt(Key + ".PreviousMode", SessionState.GetInt(LabInputMode.EditorPreferenceKey, 0));
        SessionState.SetInt(LabInputMode.EditorPreferenceKey, (int)LabControlMode.XRSimulator);
        SessionState.SetBool(Key, true);
        EditorApplication.EnterPlaymode();
    }

    static void Tick()
    {
        if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying || stopping) return;
        try
        {
            if (steps == null)
            {
                mode = UnityEngine.Object.FindFirstObjectByType<LabInputMode>();
                if (mode == null) throw new Exception("Expanded scene has not been rebuilt with the XR rig.");
                room = UnityEngine.Object.FindFirstObjectByType<QuizRoomController>();
                checks.Clear(); steps = new Queue<Action>(); SetUp();
                next = EditorApplication.timeSinceStartup + 5;
            }
            if (EditorApplication.timeSinceStartup < next) return;
            if (steps.Count == 0) { End(true); return; }
            steps.Dequeue()(); next = EditorApplication.timeSinceStartup + 1;
        }
        catch (Exception e) { checks.Add("FAIL " + e); Debug.LogException(e); End(false); }
    }

    static void SetUp()
    {
        steps.Enqueue(() => {
            Assert(mode.ActiveMode == LabControlMode.XRSimulator, "XR simulator is the active control mode");
            Assert(Camera.main == mode.XRCamera && mode.XRCamera.isActiveAndEnabled, "Tracked camera is the main camera");
            Assert(!mode.DesktopCamera.isActiveAndEnabled, "Desktop camera and mouse controls are inactive");
            Assert(!mode.XRCamera.allowHDR && mode.XRRoot.activeInHierarchy, "Brightness guard preserves the XR rig without HDR");
            Assert(InputSystem.devices.OfType<XRSimulatedHMD>().Any(), "Simulated tracked headset exists");
            Assert(InputSystem.devices.OfType<XRSimulatedController>().Count() == 2, "Both simulated controllers exist");
            var modality = mode.XRRoot.GetComponent<XRInputModalityManager>();
            Assert(modality.leftHand != null && modality.rightHand != null, "Both hand-tracking rigs are assigned");
            Assert(modality.leftController.activeInHierarchy && modality.rightController.activeInHierarchy, "Controller modality is active");
            Assert(Vector3.Dot(mode.XRCamera.transform.forward, Vector3.forward) > .9f, "Player starts facing the periodic table");
            Assert(mode.XRCamera.transform.position.y > 1 && mode.XRCamera.transform.position.y < 2.3f,
                "Tracked camera starts at standing height (camera=" + mode.XRCamera.transform.position + ", origin=" + mode.XRRoot.transform.position + ")");
            Assert(UnityEngine.Object.FindObjectsByType<TeleportationArea>(FindObjectsSortMode.None).Length == 2, "Both rooms have teleportation surfaces");
            sprint = mode.XRRoot.GetComponent<LabSprint>();
            movement = mode.XRRoot.GetComponentsInChildren<ContinuousMoveProvider>(true).First();
            walkSpeed = movement.moveSpeed;
            Assert(sprint != null && sprint.enabled, "VR rig has sprint support");
            sprint.RequestSprint(true);
            Capture("01-xr-start");
            interactor = modality.rightController.GetComponentsInChildren<XRBaseInteractor>().First(i =>
                i.isActiveAndEnabled && (i.interactionLayers.value & 1) != 0);
            var button = room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Mode Formula");
            interactor.StartManualInteraction((IXRSelectInteractable)button.GetComponent<XRSimpleInteractable>());
            interactor.EndManualInteraction();
        });
        steps.Enqueue(() => {
            Assert(sprint.IsSprinting && movement.moveSpeed > walkSpeed * 1.5f, "Sprint smoothly increases continuous movement speed");
            sprint.RequestSprint(false);
            Assert(room.transform.Find("Quiz options") != null, "XR select opens quiz options through the actual event listener");
            room.Begin(new QuizOptions { Kind = QuizKind.Formula, ActivityIds = new[] { "H2O" } });
            held = room.Tokens.First(t => t.TokenId == "H");
            interactor.StartManualInteraction((IXRSelectInteractable)held.GetComponent<XRGrabInteractable>());
            Assert(held.GetComponent<XRGrabInteractable>().isSelected, "Controller grabs a quiz token through XRI");
        });
        steps.Enqueue(() => {
            Assert(!sprint.IsSprinting && Mathf.Abs(movement.moveSpeed - walkSpeed) < .05f, "Releasing sprint restores walking speed");
            interactor.EndManualInteraction();
            held.transform.position = room.Targets.First(t => t.SlotId == "atoms").SnapPosition;
        });
        steps.Enqueue(() => {
            Assert(room.Session.GetAnswer(room.Session.Questions[0].Id).Placements.Length == 1, "Releasing a token at a target records its answer");
            Assert(room.LastResult == null, "XR placement does not reveal a live score");
            held = room.Tokens.First(t => !t.IsPlaced && t.TokenId == "O");
            interactor.StartManualInteraction((IXRSelectInteractable)held.GetComponent<XRGrabInteractable>());
            interactor.EndManualInteraction(); held.transform.position = new Vector3(26, 1, -5);
        });
        steps.Enqueue(() => {
            Assert(held != null && Vector3.Distance(held.transform.localPosition, held.Home) < .01f, "An invalid drop returns the token to its tray");
            Assert(room.Session.GetAnswer(room.Session.Questions[0].Id).Placements.Length == 1, "Invalid drops do not add answers");
            var origin = mode.XRRoot.GetComponent<XROrigin>();
            origin.MoveCameraToWorldLocation(new Vector3(26, 1.7f, -3));
        });
        steps.Enqueue(() => { Capture("02-xr-quiz-wing"); });
        steps.Enqueue(() => {
            room.Begin(new QuizOptions { Kind = QuizKind.ElectronShells, Symbols = new[] { "O" } });
            held = room.Tokens.First();
            interactor.StartManualInteraction((IXRSelectInteractable)held.GetComponent<XRGrabInteractable>());
            Assert(held.GetComponent<XRGrabInteractable>().isSelected, "XRI grabs a 3D electron");
        });
        steps.Enqueue(() => {
            interactor.EndManualInteraction();
            held.transform.position = room.Targets.First(t => t.SlotId == "shell-2").SnapPosition;
        });
        steps.Enqueue(() => {
            Assert(room.Session.GetAnswer(room.Session.Questions[0].Id).Placements.Single().SlotId == "shell-2", "Electron release snaps to the chosen spatial shell");
            Capture("03-xr-spatial-atom");
            room.Begin(new QuizOptions { Kind = QuizKind.Reaction, ActivityIds = new[] { "gas-bubbles" } });
            held = room.Tokens.First(t => t.TokenId.StartsWith("reagent:"));
            interactor.StartManualInteraction((IXRSelectInteractable)held.GetComponent<XRGrabInteractable>());
            Assert(held.GetComponent<XRGrabInteractable>().isSelected && held.GetComponent<QuizPourTank>() != null, "XRI grabs a pouring tank");
        });
        steps.Enqueue(() => {
            interactor.EndManualInteraction();
            held.transform.position = room.GetComponentInChildren<QuizPourBeaker>().Mouth;
        });
        steps.Enqueue(() => {
            Assert(room.Session.GetAnswer(room.Session.Questions[0].Id).Placements.Length == 0, "Releasing a tank without pouring does not submit a reagent");
            Assert((held.transform.localPosition - held.Home).sqrMagnitude < .001f, "Released tank returns to supply");
            Assert(room.LastResult == null, "Handling a reaction tank does not reveal a score");
            Capture("04-xr-reaction-bench");
            var topic = room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Archive topic 3");
            interactor.StartManualInteraction((IXRSelectInteractable)topic.GetComponent<XRSimpleInteractable>());
            interactor.EndManualInteraction();
        });
        steps.Enqueue(() => {
            var archive = room.GetComponentInChildren<LabStudyArchive>();
            Assert(archive.Topic == 3 && archive.PageIndex == 0, "XR select changes the study archive topic");
            var nextPage = room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Archive next");
            interactor.StartManualInteraction((IXRSelectInteractable)nextPage.GetComponent<XRSimpleInteractable>());
            interactor.EndManualInteraction();
        });
        steps.Enqueue(() => {
            Assert(room.GetComponentInChildren<LabStudyArchive>().PageIndex == 1, "XR select turns the study archive page");
        });
    }

    static void Assert(bool ok, string message) { if (!ok) throw new Exception(message); checks.Add("PASS " + message); }

    static void Capture(string name)
    {
        var camera = mode.XRCamera;
        var target = RenderTexture.GetTemporary(1280, 720, 24);
        var previous = camera.targetTexture; var active = RenderTexture.active;
        var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target; camera.Render(); RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
            File.WriteAllBytes(Path.Combine(Output, name + ".png"), image.EncodeToPNG());
            var pixels = image.GetPixels32();
            Assert(pixels.Where((p, i) => i % 97 == 0).Select(p => p.r + p.g * 256 + p.b * 65536).Distinct().Count() > 100, name + " is nonblank");
            Assert(pixels.Count(p => p.r > 249 && p.g > 249 && p.b > 249) < pixels.Length * .15f, name + " avoids clipped white lighting");
        }
        finally
        {
            camera.targetTexture = previous; RenderTexture.active = active;
            RenderTexture.ReleaseTemporary(target); UnityEngine.Object.Destroy(image);
        }
    }

    static void End(bool success)
    {
        stopping = true; SessionState.SetBool(Key, false);
        SessionState.SetInt(LabInputMode.EditorPreferenceKey, SessionState.GetInt(Key + ".PreviousMode", 0));
        File.WriteAllLines(Path.Combine(Output, "results.txt"), new[] { success ? "PASS" : "FAIL" }.Concat(checks));
        Debug.Log("XR_INTEGRATION_VERIFICATION_" + (success ? "PASS" : "FAIL") + " " + checks.Count + " checks");
        EditorApplication.ExitPlaymode();
    }
}
