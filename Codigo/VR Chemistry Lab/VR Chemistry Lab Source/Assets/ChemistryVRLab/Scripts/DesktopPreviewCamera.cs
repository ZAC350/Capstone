using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ChemistryVRLab
{
    public sealed class DesktopPreviewCamera : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 3.5f;
        [SerializeField] float sprintMultiplier = 2.2f;
        [SerializeField] float lookSensitivity = 2.4f;
        [SerializeField] bool startFacingPeriodicTable = true;
        [SerializeField] bool respectLabWalls;

        public void EnableWalkCollision() => respectLabWalls = true;

        static readonly Vector3 TableStartPosition = new Vector3(0f, 1.65f, 0.65f);
        static readonly Vector3 TableLookTarget = new Vector3(0f, 2.55f, 6.35f);

        float yaw;
        float pitch;

        void Start()
        {
            if (startFacingPeriodicTable)
            {
                transform.position = TableStartPosition;
                transform.LookAt(TableLookTarget, Vector3.up);
            }

            var angles = transform.eulerAngles;
            yaw = angles.y;
            pitch = angles.x;
        }

        void Update()
        {
#if ENABLE_INPUT_SYSTEM
            var mouse = Mouse.current;
            var keyboard = Keyboard.current;
            if (mouse == null || keyboard == null)
                return;

            if (mouse.rightButton.isPressed)
            {
                var delta = mouse.delta.ReadValue();
                yaw += delta.x * lookSensitivity * 0.05f;
                pitch -= delta.y * lookSensitivity * 0.05f;
                pitch = Mathf.Clamp(pitch, -80f, 80f);
                transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            }

            var movement = Vector3.zero;
            if (keyboard.aKey.isPressed)
                movement.x -= 1f;
            if (keyboard.dKey.isPressed)
                movement.x += 1f;
            if (keyboard.sKey.isPressed)
                movement.z -= 1f;
            if (keyboard.wKey.isPressed)
                movement.z += 1f;
            if (keyboard.eKey.isPressed)
                movement.y += 1f;
            if (keyboard.qKey.isPressed)
                movement.y -= 1f;

            if (movement.sqrMagnitude > 1f)
                movement.Normalize();

            var speed = keyboard.leftShiftKey.isPressed ? moveSpeed * sprintMultiplier : moveSpeed;
            Move(movement, speed);
#else
            if (Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * lookSensitivity;
                pitch -= Input.GetAxis("Mouse Y") * lookSensitivity;
                pitch = Mathf.Clamp(pitch, -80f, 80f);
                transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            }

            var movement = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            if (Input.GetKey(KeyCode.E))
                movement.y += 1f;
            if (Input.GetKey(KeyCode.Q))
                movement.y -= 1f;

            if (movement.sqrMagnitude > 1f)
                movement.Normalize();

            var speed = Input.GetKey(KeyCode.LeftShift) ? moveSpeed * sprintMultiplier : moveSpeed;
            Move(movement, speed);
#endif
        }

        void Move(Vector3 movement, float speed)
        {
            if (!respectLabWalls)
            {
                transform.position += transform.TransformDirection(movement) * (speed * Time.deltaTime);
                return;
            }
            var forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            var delta = (transform.right * movement.x + forward * movement.z + Vector3.up * movement.y) * (speed * Time.deltaTime);
            if (delta.sqrMagnitude < .000001f) return;
            if (Physics.SphereCast(transform.position, .2f, delta.normalized, out var hit, delta.magnitude + .04f, ~0, QueryTriggerInteraction.Ignore))
                delta = delta.normalized * Mathf.Max(0, hit.distance - .04f);
            transform.position += delta;
        }
    }
}
