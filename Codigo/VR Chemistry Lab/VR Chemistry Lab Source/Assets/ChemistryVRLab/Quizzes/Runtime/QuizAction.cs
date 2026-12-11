using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ChemistryVRLab.Quizzes
{
    public sealed class QuizAction : MonoBehaviour
    {
        public Action Action;
        bool pending;
        void Awake()
        {
            var interactable = GetComponent<XRSimpleInteractable>();
            if (interactable != null) interactable.selectEntered.AddListener(OnSelected);
        }
        // Menu actions can destroy their own interactable; wait until XR finishes dispatching events.
        void OnSelected(SelectEnterEventArgs args) => pending = true;
        void LateUpdate() { if (pending) { pending = false; Activate(); } }
        void OnDisable() => pending = false;
        public void Activate() { if (isActiveAndEnabled) Action?.Invoke(); }
    }
}
