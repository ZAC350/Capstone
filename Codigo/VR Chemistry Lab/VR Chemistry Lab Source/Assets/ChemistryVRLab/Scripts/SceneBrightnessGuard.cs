using UnityEngine;

namespace ChemistryVRLab
{
    public sealed class SceneBrightnessGuard : MonoBehaviour
    {
        int reapplyFrames = 12;

        void Awake()
        {
            Apply();
        }

        void OnEnable()
        {
            Apply();
        }

        void Start()
        {
            Apply();
        }

        void LateUpdate()
        {
            if (reapplyFrames <= 0)
                return;

            reapplyFrames--;
            Apply();
        }

        void Apply()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.19f, 0.205f, 0.215f);

            Camera desktopPreviewCamera = null;
            // Integrated scenes own camera/input selection; brightness must never disable the XR rig.
            bool managedInput = FindAnyObjectByType<LabInputMode>() != null;

            foreach (var camera in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (camera.name.Contains("Desktop Preview"))
                {
                    desktopPreviewCamera = camera;
                    break;
                }
            }

            foreach (var camera in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!managedInput && desktopPreviewCamera != null)
                    camera.enabled = camera == desktopPreviewCamera;

                if (camera == desktopPreviewCamera)
                    camera.depth = 100f;

                camera.allowHDR = false;
                camera.allowMSAA = false;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.06f, 0.07f, 0.08f);
            }

            if (!managedInput && desktopPreviewCamera != null)
                DisableDesktopBlockingXrObjects();

            foreach (var light in FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                light.intensity = Mathf.Min(light.intensity, 0.82f);
                light.color = Color.Lerp(light.color, Color.white, 0.12f);
            }

            foreach (var component in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (component == null)
                    continue;

                var typeName = component.GetType().FullName;
                if (typeName != null && (typeName.Contains("PostProcess") || typeName.EndsWith(".Volume")))
                    component.enabled = false;
            }
        }

        static void DisableDesktopBlockingXrObjects()
        {
            foreach (var transform in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var objectName = transform.name;
                if (objectName.Contains("XR Origin") || objectName.Contains("Left Hand") || objectName.Contains("Right Hand") ||
                    objectName.Contains("Left Controller") || objectName.Contains("Right Controller") ||
                    objectName.Contains("Bio Capsule") || objectName.Contains("Asset Ceiling Light"))
                {
                    transform.gameObject.SetActive(false);
                }
            }
        }
    }
}
