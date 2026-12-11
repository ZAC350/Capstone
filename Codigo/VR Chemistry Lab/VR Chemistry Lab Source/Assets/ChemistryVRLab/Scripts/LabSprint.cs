using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

namespace ChemistryVRLab
{
    public sealed class LabSprint : MonoBehaviour
    {
        [Range(1, 3)] public float Multiplier = 2;
        public float Acceleration = 6;
        ContinuousMoveProvider[] providers;
        float[] walkingSpeeds;
        InputAction sprint;
        bool requested;
        public bool IsSprinting { get; private set; }

        void OnEnable()
        {
            providers = GetComponentsInChildren<ContinuousMoveProvider>(true);
            walkingSpeeds = new float[providers.Length];
            for (int i = 0; i < providers.Length; i++) walkingSpeeds[i] = providers[i].moveSpeed;
            sprint = new InputAction("Lab sprint", InputActionType.Button);
            sprint.AddBinding("<XRController>{LeftHand}/primary2DAxisClick");
#if UNITY_EDITOR
            sprint.AddBinding("<Keyboard>/leftShift");
#endif
            sprint.Enable();
        }

        // Also available to a future hand-accessible locomotion control.
        public void RequestSprint(bool value) => requested = value;

        void Update()
        {
            IsSprinting = Application.isFocused && (requested || sprint.IsPressed());
            for (int i = 0; i < providers.Length; i++)
                if (providers[i] != null)
                    providers[i].moveSpeed = Mathf.MoveTowards(providers[i].moveSpeed,
                        walkingSpeeds[i] * (IsSprinting ? Multiplier : 1), Acceleration * Time.unscaledDeltaTime);
        }

        void OnApplicationFocus(bool focused) { if (!focused) requested = false; }

        void OnDisable()
        {
            requested = false; IsSprinting = false;
            sprint?.Disable(); sprint?.Dispose(); sprint = null;
            if (providers == null) return;
            for (int i = 0; i < providers.Length; i++)
                if (providers[i] != null) providers[i].moveSpeed = walkingSpeeds[i];
        }
    }
}
