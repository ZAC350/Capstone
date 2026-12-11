using UnityEngine;

namespace ChemistryVRLab.Quizzes
{
    public sealed class QuizDropTarget : MonoBehaviour
    {
        public QuizRoomController Owner;
        public string QuestionId;
        public string SlotId;
        public int PlacementIndex = -1;
        public bool Physical;
        public Vector3 SnapOffset;
        public float SnapRadius = .22f;
        public Vector3 SnapPosition => transform.TransformPoint(SnapOffset);
        public void Accept() { if (Owner != null) Owner.PlaceSelected(this); }
    }
}
