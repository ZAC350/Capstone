using TMPro;
using System.Linq;
using UnityEngine;

namespace ChemistryVRLab.Quizzes
{
    public sealed class QuizPourBeaker : MonoBehaviour
    {
        ReactionPourState state;
        Transform mixture, solids;
        TextMeshPro contents;
        public Vector3 Mouth => transform.TransformPoint(new Vector3(0, .8f, 0));
        public float Radius => .59f * transform.lossyScale.x;

        public void Initialize(ReactionPourState value)
        {
            state = value;
            mixture = QuizVisuals.Shape(transform, "Collected mixture", Vector3.zero, Vector3.one,
                new Color(.3f, .52f, .57f), PrimitiveType.Cylinder, unlit: false).transform;
            solids = QuizVisuals.Shape(transform, "Collected solids", Vector3.zero, Vector3.one,
                new Color(.62f, .61f, .55f), PrimitiveType.Cylinder, unlit: false).transform;
            contents = QuizVisuals.Text(transform, "Beaker contents", "", new Vector3(0, -.38f, -.75f),
                new Vector2(1.3f, .22f), 1.15f, QuizVisuals.White);
            Refresh();
        }

        public void Refresh()
        {
            float fill = Mathf.Clamp01(state.TotalReceived / ReactionPourState.Capacity);
            var ingredients = state.Answer("").Placements;
            float solidVolume = ingredients.Where(p => QuizPourTank.IsSolid(p.TokenId)).Sum(p => state.Received(p.TokenId));
            float liquidVolume = ingredients.Where(p => !QuizPourTank.IsSolid(p.TokenId) && !QuizPourTank.IsGas(p.TokenId))
                .Sum(p => state.Received(p.TokenId));
            float sedimentHeight = solidVolume / ReactionPourState.Capacity * 1.12f;
            float height = liquidVolume / ReactionPourState.Capacity * 1.12f;
            solids.gameObject.SetActive(solidVolume > 0);
            solids.localScale = new Vector3(1.14f, Mathf.Max(.001f, sedimentHeight / 2), 1.14f);
            solids.localPosition = new Vector3(0, -.52f + sedimentHeight / 2, 0);
            mixture.gameObject.SetActive(liquidVolume > 0);
            mixture.localScale = new Vector3(1.15f, Mathf.Max(.001f, height / 2), 1.15f);
            mixture.localPosition = new Vector3(0, -.52f + sedimentHeight + height / 2, 0);
            contents.text = fill >= .999f ? "BEAKER FULL" : ingredients.Length == 0 ? "EMPTY" :
                ingredients.Length + (ingredients.Length == 1 ? " REAGENT ADDED" : " REAGENTS ADDED");
        }

        public bool CatchStream(Vector3 origin, Vector3 velocity, out float seconds)
        {
            // Solve the stream's gravity arc at the horizontal mouth plane.
            float height = origin.y - Mouth.y;
            seconds = 0;
            if (height < .015f || height > 1.2f) return false;
            seconds = (velocity.y + Mathf.Sqrt(velocity.y * velocity.y + 2 * 9.81f * height)) / 9.81f;
            Vector3 hit = origin + velocity * seconds + Vector3.down * (4.905f * seconds * seconds);
            Vector3 delta = hit - Mouth;
            return delta.x * delta.x + delta.z * delta.z <= Radius * Radius;
        }
    }
}
