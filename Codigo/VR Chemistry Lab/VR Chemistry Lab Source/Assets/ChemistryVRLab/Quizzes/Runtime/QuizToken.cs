using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ChemistryVRLab.Quizzes
{
    public sealed class QuizToken : MonoBehaviour
    {
        public QuizRoomController Owner;
        public string TokenId;
        public string InstanceId;
        public string SourceQuestion;
        public bool IsPlaced;
        public Vector3 Home;
        public Quaternion HomeRotation;
        GameObject selection;
        bool pendingDrop;

        void Awake()
        {
            var grab = GetComponent<XRGrabInteractable>();
            if (grab == null) return;
            grab.selectEntered.AddListener(OnGrab);
            grab.selectExited.AddListener(OnRelease);
        }
        void OnGrab(SelectEnterEventArgs args) => Select();
        void OnRelease(SelectExitEventArgs args)
        {
            if (Owner == null || !isActiveAndEnabled || !Owner.IsAttemptOpen) return;
            pendingDrop = !args.isCanceled;
            if (args.isCanceled) ReturnHome();
        }
        void LateUpdate()
        {
            if (!pendingDrop) return;
            pendingDrop = false;
            if (Owner == null || !Owner.IsAttemptOpen) return;
            if (!Owner.DropNearest(this)) ReturnHome();
        }
        void OnDisable() => pendingDrop = false;
        public void Select() { if (Owner != null) Owner.SelectToken(this); }
        public void Highlight(bool active)
        {
            if (selection == null)
                selection = QuizVisuals.Shape(transform, "Selection marker", new Vector3(0, -.22f, -.02f),
                    new Vector3(.4f, .035f, .04f), QuizVisuals.Amber);
            selection.SetActive(active);
        }
        public void ReturnHome()
        {
            transform.localPosition = Home;
            transform.localRotation = HomeRotation;
            var body = GetComponent<Rigidbody>();
            if (body != null) { body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero; }
        }
    }
}
