using UnityEngine;

namespace ChemistryVRLab.Quizzes
{
    public sealed class LabSlidingDoor : MonoBehaviour
    {
        public Transform LeftLeaf;
        public Transform RightLeaf;
        public float OpenDistance = 3.6f;
        float openness;
        public bool IsOpen => openness > .95f;
        void Update()
        {
            var camera = Camera.main;
            if (camera == null || LeftLeaf == null || RightLeaf == null) return;
            var delta = camera.transform.position - transform.position;
            delta.y = 0;
            openness = Mathf.MoveTowards(openness, delta.magnitude < OpenDistance ? 1f : 0f, Time.deltaTime * 1.6f);
            LeftLeaf.localPosition = new Vector3(0, 1.65f, -.88f - openness * 1.82f);
            RightLeaf.localPosition = new Vector3(0, 1.65f, .88f + openness * 1.82f);
        }
    }
}
