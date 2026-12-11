using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;

namespace ChemistryVRLab
{
    public enum LabControlMode { Automatic, Headset, XRSimulator, DesktopPreview }

    [DefaultExecutionOrder(-20000)]
    public sealed class LabInputMode : MonoBehaviour
    {
        public const string EditorPreferenceKey = "ChemistryVRLab.PlayControlMode";
        public LabControlMode RequestedMode = LabControlMode.Automatic;
        public GameObject XRRoot;
        public GameObject Simulator;
        public Camera XRCamera;
        public Camera DesktopCamera;
        public LabControlMode ActiveMode { get; private set; }
        public Camera ActiveCamera => ActiveMode == LabControlMode.DesktopPreview ? DesktopCamera : XRCamera;

        void Awake()
        {
            var requested = RequestedMode;
#if UNITY_EDITOR
            requested = (LabControlMode)UnityEditor.SessionState.GetInt(EditorPreferenceKey, (int)requested);
#endif
            if (requested == LabControlMode.Automatic)
                requested = Application.platform == RuntimePlatform.Android || HasPhysicalHeadset() ?
                    LabControlMode.Headset : LabControlMode.XRSimulator;
            SetMode(requested);
        }

        static bool HasPhysicalHeadset()
        {
            var manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            var loader = manager != null ? manager.activeLoader : null;
            return XRSettings.isDeviceActive && loader != null && !loader.GetType().Name.Contains("Simulation");
        }

        public void SetMode(LabControlMode mode)
        {
            if (mode == LabControlMode.Automatic) throw new System.ArgumentException("Resolve automatic mode before switching.");
            if (Application.platform == RuntimePlatform.Android) mode = LabControlMode.Headset;
            if (XRRoot == null || XRCamera == null || DesktopCamera == null)
            { Debug.LogError("Lab input mode references are incomplete.", this); return; }
            bool desktop = mode == LabControlMode.DesktopPreview;
            if (XRRoot.GetComponent<LabSprint>() == null) XRRoot.AddComponent<LabSprint>();
            if (Simulator != null) Simulator.SetActive(false);
            DesktopCamera.tag = desktop ? "MainCamera" : "Untagged";
            XRCamera.tag = desktop ? "Untagged" : "MainCamera";
            DesktopCamera.gameObject.SetActive(desktop);
            XRRoot.SetActive(!desktop);
            DesktopCamera.enabled = desktop;
            XRCamera.enabled = !desktop;
            ActiveMode = mode;
            if (Simulator != null) Simulator.SetActive(mode == LabControlMode.XRSimulator);
            Debug.Log("Lab controls: " + mode, this);
        }
    }
}
