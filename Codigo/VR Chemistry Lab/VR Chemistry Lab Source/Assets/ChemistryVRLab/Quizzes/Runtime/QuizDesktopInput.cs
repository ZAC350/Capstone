using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ChemistryVRLab.Quizzes
{
    [RequireComponent(typeof(Camera))]
    public sealed class QuizDesktopInput : MonoBehaviour
    {
        Camera view;
        QuizPourTank heldTank;
        float holdDistance, tilt;
        void Awake() => view = GetComponent<Camera>();
        void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null) { ReleaseTank(); return; }
            var position = Mouse.current.position.ReadValue();
            bool pressed = Mouse.current.leftButton.wasPressedThisFrame;
            bool held = Mouse.current.leftButton.isPressed;
            float scroll = Mouse.current.scroll.ReadValue().y * .15f;
#else
            Vector2 position = Input.mousePosition;
            bool pressed = Input.GetMouseButtonDown(0);
            bool held = Input.GetMouseButton(0);
            float scroll = Input.GetAxis("Mouse ScrollWheel") * 180;
#endif
            if (heldTank != null)
            {
                if (!held || !heldTank.isActiveAndEnabled) { ReleaseTank(); return; }
                tilt = Mathf.Clamp(tilt + scroll, 0, 140);
                heldTank.transform.position = view.ScreenPointToRay(position).GetPoint(holdDistance);
                heldTank.transform.rotation = Quaternion.Euler(0, view.transform.eulerAngles.y, 0) * Quaternion.Euler(tilt, 0, 0);
                return;
            }
            if (!pressed) return;
            if (!Physics.Raycast(view.ScreenPointToRay(position), out var hit, 35, ~0, QueryTriggerInteraction.Ignore)) return;
            var tank = hit.collider.GetComponentInParent<QuizPourTank>();
            if (tank != null && tank.BeginDesktopHold())
            {
                heldTank = tank; holdDistance = Mathf.Clamp(hit.distance, .6f, 2); tilt = 0;
                return;
            }
            var token = hit.collider.GetComponentInParent<QuizToken>();
            if (token != null) { token.Select(); return; }
            var target = hit.collider.GetComponentInParent<QuizDropTarget>();
            if (target != null) { target.Accept(); return; }
            var action = hit.collider.GetComponentInParent<QuizAction>();
            if (action != null) action.Activate();
        }

        void ReleaseTank()
        {
            if (heldTank != null) heldTank.EndDesktopHold();
            heldTank = null;
        }
        void OnDisable() => ReleaseTank();
    }
}
