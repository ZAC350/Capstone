using System;
using System.Linq;
using ChemistryVRLab;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

public static class LabXRSetup
{
    const string HandsRig = "Assets/Samples/XR Interaction Toolkit/3.5.1/Hands Interaction Demo/Prefabs/XR Origin Hands (XR Rig).prefab";
    const string SimulatorPrefab = "Assets/Samples/XR Interaction Toolkit/3.5.1/XR Interaction Simulator/XR Interaction Simulator.prefab";

    public static void AddRig(Transform parent, Camera desktop)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HandsRig);
        var simulatorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SimulatorPrefab);
        if (prefab == null || simulatorPrefab == null) throw new InvalidOperationException("XR sample rig or simulator is missing.");
        var rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        rig.name = "05 XR Origin / Hands and Controllers";
        rig.transform.localPosition = new Vector3(0, .08f, .65f);
        rig.transform.localRotation = Quaternion.identity;
        var origin = rig.GetComponent<XROrigin>();
        if (origin == null || origin.Camera == null) throw new InvalidOperationException("XR rig has no tracked camera.");
        origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;
        origin.CameraYOffset = 1.65f;
        origin.Camera.allowHDR = false;
        origin.Camera.nearClipPlane = .03f;
        origin.Camera.farClipPlane = 110;
        origin.Camera.clearFlags = CameraClearFlags.SolidColor;
        origin.Camera.backgroundColor = new Color(.06f, .07f, .08f);
        var character = rig.GetComponent<CharacterController>();
        if (character != null) { character.radius = .22f; character.stepOffset = .2f; }
        foreach (var move in rig.GetComponentsInChildren<ContinuousMoveProvider>(true)) move.moveSpeed = 1.8f;
        foreach (var turn in rig.GetComponentsInChildren<SnapTurnProvider>(true)) { turn.turnAmount = 30; turn.enableTurnAround = false; }
        foreach (var turn in rig.GetComponentsInChildren<ContinuousTurnProvider>(true)) turn.enabled = false;
        // The sample includes advanced locomotion modes that this room does not need.
        foreach (var node in rig.GetComponentsInChildren<Transform>(true))
            if (node.name == "Jump" || node.name == "Grab Move" || node.name == "Climb" || node.name == "Climb Teleport") node.gameObject.SetActive(false);
        var modality = rig.GetComponent<XRInputModalityManager>();
        if (modality == null || modality.leftHand == null || modality.rightHand == null ||
            modality.leftController == null || modality.rightController == null)
            throw new InvalidOperationException("Both tracked hands and both controllers must be wired.");
        var simulator = (GameObject)PrefabUtility.InstantiatePrefab(simulatorPrefab, parent);
        simulator.name = "06 PC XR Interaction Simulator";
        var simulation = simulator.GetComponent<XRInteractionSimulator>();
        simulation.cameraTransform = origin.Camera.transform;
        simulation.leftControllerTransform = modality.leftController.transform;
        simulation.rightControllerTransform = modality.rightController.transform;
        var lifecycle = new SerializedObject(simulator.GetComponent<SimulatedDeviceLifecycleManager>());
        var removeDevices = lifecycle.FindProperty("m_RemoveOtherHMDDevices");
        if (removeDevices != null) { removeDevices.boolValue = false; lifecycle.ApplyModifiedPropertiesWithoutUndo(); }
        var mode = parent.gameObject.AddComponent<LabInputMode>();
        mode.XRRoot = rig; mode.Simulator = simulator; mode.XRCamera = origin.Camera; mode.DesktopCamera = desktop;
        // Start inactive so Awake selects exactly one camera and one input source before they enable.
        rig.SetActive(false); simulator.SetActive(false);
        var provider = rig.GetComponentInChildren<TeleportationProvider>(true);
        foreach (var box in parent.GetComponentsInChildren<BoxCollider>(true))
        {
            if (box.name != "Main floor 30 x 26 metres" && box.name != "Quiz wing floor") continue;
            var area = box.gameObject.AddComponent<TeleportationArea>();
            area.interactionLayers = 1 << 31;
            area.teleportationProvider = provider;
            area.matchOrientation = MatchOrientation.WorldSpaceUp;
        }
        ConfigureOpenXR();
    }

    static void ConfigureOpenXR()
    {
        foreach (var target in new[] { BuildTargetGroup.Android, BuildTargetGroup.Standalone })
        {
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(target);
            if (settings == null) throw new InvalidOperationException("OpenXR settings missing for " + target);
            string[] required = { "OculusTouchControllerProfile", "MetaQuestTouchPlusControllerProfile", "MetaQuestTouchProControllerProfile",
                "HandTracking", "MetaHandTrackingAim", "HandInteractionProfile" };
            foreach (var name in required)
            {
                var feature = settings.GetFeatures<OpenXRFeature>().FirstOrDefault(f => f.GetType().Name == name);
                if (feature == null) throw new InvalidOperationException("Required OpenXR feature missing: " + name);
                feature.enabled = true; EditorUtility.SetDirty(feature);
            }
            if (target == BuildTargetGroup.Android)
            {
                var quest = settings.GetFeatures<OpenXRFeature>().First(f => f.GetType().Name == "MetaQuestFeature");
                quest.enabled = true;
                var serialized = new SerializedObject(quest);
                var devices = serialized.FindProperty("targetDevices");
                for (int i = 0; devices != null && i < devices.arraySize; i++)
                {
                    var entry = devices.GetArrayElementAtIndex(i);
                    string device = entry.FindPropertyRelative("manifestName").stringValue;
                    if (device == "quest2" || device == "cambria" || device == "eureka") entry.FindPropertyRelative("enabled").boolValue = true;
                }
                serialized.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(quest);
            }
            var general = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(target);
            general.InitManagerOnStart = true;
            EditorUtility.SetDirty(general);
            EditorUtility.SetDirty(settings);
        }
    }

    [MenuItem("Chemistry VR Lab/Controls/Automatic - Headset or PC XR Simulator")]
    static void Automatic() => Choose(LabControlMode.Automatic);
    [MenuItem("Chemistry VR Lab/Controls/PC XR Simulator")]
    static void Simulated() => Choose(LabControlMode.XRSimulator);
    [MenuItem("Chemistry VR Lab/Controls/PC Mouse and Keyboard Preview")]
    static void Desktop() => Choose(LabControlMode.DesktopPreview);
    [MenuItem("Chemistry VR Lab/Controls/Connected Headset")]
    static void Headset() => Choose(LabControlMode.Headset);
    static void Choose(LabControlMode mode)
    {
        SessionState.SetInt(LabInputMode.EditorPreferenceKey, (int)mode);
        if (Application.isPlaying)
        {
            Debug.Log("Lab control mode will change on the next Play. Restart Play Mode to use " + mode);
            return;
        }
        Debug.Log("Next Play uses " + mode);
    }
}
