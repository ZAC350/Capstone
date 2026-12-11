using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ChemistryVRLab
{
    [RequireComponent(typeof(Camera))]
    public sealed class DesktopClickSelector : MonoBehaviour
    {
        [SerializeField] float maxDistance = 25f;

        Camera previewCamera;

        void Awake()
        {
            previewCamera = GetComponent<Camera>();
        }

        void Update()
        {
            if (!WasLeftMousePressed())
                return;

            var mousePosition = GetMousePosition();
            var ray = previewCamera.ScreenPointToRay(mousePosition);
            if (!Physics.Raycast(ray, out var hit, maxDistance))
                return;

            var button = hit.collider.GetComponentInParent<LabSelectionButton>();
            if (button != null)
                button.Activate();
        }

        static bool WasLeftMousePressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }

        static Vector2 GetMousePosition()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
            return Input.mousePosition;
#endif
        }
    }
}
