using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ChemistryVRLab.Quizzes
{
    public sealed partial class QuizRoomController
    {
        readonly Dictionary<string, ReactionPourState> pours = new Dictionary<string, ReactionPourState>();
        QuizPourBeaker pourBeaker;

        ReactionPourState PourState(QuizQuestion question)
        {
            if (!pours.TryGetValue(question.Id, out var state))
                pours[question.Id] = state = new ReactionPourState(question.AllowedTokens);
            return state;
        }

        void DrawPouringBench(QuizQuestion question)
        {
            Bench("Reaction bench", new Vector3(0, 0, .7f), new Vector2(2.4f, 1.5f), 1.05f);
            var vessel = QuizVisuals.Root(content.transform, "Mixing beaker", new Vector3(0, 1.4f, .55f));
            vessel.transform.localScale = Vector3.one * .52f;
            QuizReactionEffect.CreateVessel(vessel.transform);
            pourBeaker = vessel.AddComponent<QuizPourBeaker>();
            pourBeaker.Initialize(PourState(question));
            StationPlaque("Pouring guide", "HOLD A TANK AND TILT OVER THE BEAKER", new Vector3(0, .78f, -.15f), 2.3f);
            QuizVisuals.Text(content.transform, "Mixing note", "Finish quiz to view the reaction", new Vector3(0, 1.08f, -.16f),
                new Vector2(2.2f, .16f), 1.1f, QuizVisuals.White);
        }

        QuizToken CreateReagentTank(string id, Vector3 position)
        {
            var question = session.Questions[questionIndex];
            var root = QuizVisuals.Root(content.transform, "Reagent tank " + id, position);
            var collider = root.AddComponent<BoxCollider>();
            collider.size = new Vector3(.39f, .62f, .39f);
            collider.center = new Vector3(0, .035f, 0);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true; body.useGravity = false;
            var grab = root.AddComponent<XRGrabInteractable>();
            grab.throwOnDetach = false;
            grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            var token = root.AddComponent<QuizToken>();
            token.Owner = this; token.TokenId = id; token.InstanceId = question.Id + "/tank/" + id;
            token.SourceQuestion = question.Id; token.Home = position; token.HomeRotation = Quaternion.identity;
            tokens.Add(token);
            root.AddComponent<QuizPourTank>().Initialize(this, question.Id, id, PourState(question), pourBeaker);
            return token;
        }

        public bool CanPour(string questionId) => IsAttemptOpen && !refreshPending && content != null && content.activeSelf &&
            session.Questions[questionIndex].Id == questionId;

        public void RecordPour(string questionId, ReactionPourState state)
        {
            if (CanPour(questionId) && pours.TryGetValue(questionId, out var current) && current == state)
                session.Submit(state.Answer(questionId));
        }
    }
}
