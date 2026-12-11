using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ChemistryVRLab.Quizzes
{
    public sealed class QuizPourTank : MonoBehaviour
    {
        enum Phase { Liquid, Solid, Gas }
        QuizRoomController owner;
        QuizPourBeaker beaker;
        ReactionPourState state;
        XRGrabInteractable grab;
        QuizTankContents contents;
        TextMeshPro gauge;
        LineRenderer stream;
        readonly Transform[] grains = new Transform[12];
        string questionId, reagentId;
        Phase phase;
        float animationTime;
        public bool DesktopHeld { get; private set; }
        readonly Vector3 nozzle = new Vector3(0, .285f, -.1f);
        public Vector3 SpoutPosition => transform.TransformPoint(nozzle + Vector3.up * .04f);

        public static bool IsGas(string reagent) => reagent == "reagent:hydrogen" || reagent == "reagent:oxygen";
        public static bool IsSolid(string reagent) => reagent == "reagent:iron" || reagent == "reagent:baking-soda" ||
            reagent == "reagent:calcium-chloride" || reagent == "reagent:yeast-catalyst";

        public bool BeginDesktopHold()
        {
            if (owner == null || !owner.CanPour(questionId) || grab.isSelected) return false;
            DesktopHeld = true;
            GetComponent<QuizToken>().Select();
            return true;
        }

        public void EndDesktopHold()
        {
            DesktopHeld = false;
            HideStream();
            GetComponent<QuizToken>().ReturnHome();
        }

        public void Initialize(QuizRoomController controller, string question, string reagent,
            ReactionPourState tankState, QuizPourBeaker target)
        {
            owner = controller; questionId = question; reagentId = reagent; state = tankState; beaker = target;
            grab = GetComponent<XRGrabInteractable>();
            phase = IsGas(reagent) ? Phase.Gas : IsSolid(reagent) ? Phase.Solid : Phase.Liquid;
            Color color = reagent == "reagent:copper-sulfate" ? new Color(.15f, .48f, .79f) :
                reagent == "reagent:iron" ? new Color(.38f, .41f, .44f) :
                reagent == "reagent:indicator" ? new Color(.66f, .3f, .51f) :
                phase == Phase.Solid ? new Color(.8f, .77f, .64f) :
                phase == Phase.Gas ? new Color(.65f, .8f, .9f, .14f) : new Color(.53f, .75f, .8f);

            var glass = QuizVisuals.Shape(transform, "Tank glass", Vector3.zero, new Vector3(.34f, .23f, .34f),
                new Color(.65f, .8f, .85f, .12f), PrimitiveType.Cylinder, unlit: false);
            QuizTankContents.Transparent(glass.GetComponent<Renderer>().sharedMaterial);
            glass.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            foreach (float y in new[] { -.23f, .23f })
                QuizVisuals.Shape(transform, "Tank collar", new Vector3(0, y, 0), new Vector3(.37f, .025f, .37f),
                    QuizVisuals.Panel, PrimitiveType.Cylinder, unlit: false);
            QuizVisuals.Shape(transform, "Pouring spout", nozzle, new Vector3(.085f, .035f, .085f),
                QuizVisuals.Panel, PrimitiveType.Cylinder, unlit: false);
            QuizVisuals.Shape(transform, "Spout opening", nozzle + Vector3.up * .036f,
                new Vector3(.062f, .002f, .062f), QuizVisuals.Ink, PrimitiveType.Cylinder);
            var liquidRoot = QuizVisuals.Root(transform, "Stored reactant");
            contents = liquidRoot.AddComponent<QuizTankContents>(); contents.Initialize(color, phase == Phase.Gas);
            foreach (int side in new[] { -1, 1 })
            {
                QuizVisuals.Shape(transform, "Tank label plate", new Vector3(0, -.13f, side * .175f),
                    new Vector3(.29f, .15f, .012f), QuizVisuals.Ink);
                var label = QuizVisuals.Text(transform, "Reagent label", ActivityCatalog.TokenLabels[reagent] + "\n" + phase.ToString().ToUpperInvariant(),
                    new Vector3(0, -.13f, side * .184f), new Vector2(.28f, .14f), .8f, QuizVisuals.White);
                label.fontSizeMin = .45f;
                if (side > 0) label.transform.localRotation = Quaternion.Euler(0, 180, 0);
            }
            gauge = QuizVisuals.Text(transform, "Tank level", "", new Vector3(0, .16f, -.18f), new Vector2(.24f, .06f), .55f);
            var streamRoot = QuizVisuals.Root(transform, "Pour stream");
            stream = streamRoot.AddComponent<LineRenderer>();
            stream.useWorldSpace = true; stream.positionCount = 13; stream.widthMultiplier = .018f;
            stream.numCapVertices = 3;
            Color streamColor = new Color(color.r, color.g, color.b, 1);
            stream.sharedMaterial = QuizVisuals.Material(streamColor);
            streamRoot.AddComponent<QuizOwnedMaterial>().Owned = stream.sharedMaterial;
            for (int i = 0; i < grains.Length; i++)
                grains[i] = QuizVisuals.Shape(transform, phase == Phase.Gas ? "Gas transfer marker" : "Falling granule",
                    Vector3.zero, Vector3.one * (phase == Phase.Gas ? .028f : .02f), streamColor,
                    phase == Phase.Solid ? PrimitiveType.Cube : PrimitiveType.Sphere, unlit: false).transform;
            HideStream(); Refresh();
        }

        void Update()
        {
            if (owner == null || state == null) return;
            Refresh();
            // A held, tilted tank opens its spout. Upright, released and empty tanks cannot pour.
            float tilt = Vector3.Dot(transform.up, Vector3.up);
            if (!owner.CanPour(questionId) || grab == null || (!grab.isSelected && !DesktopHeld) || tilt > .45f || state.Remaining(reagentId) <= 0)
            { HideStream(); return; }
            Vector3 origin = SpoutPosition;
            Vector3 velocity = transform.up * .3f;
            float duration = .42f;
            bool caught = beaker != null && beaker.CatchStream(origin, velocity, out duration);
            if (!caught || duration <= 0) duration = .55f;
            duration = Mathf.Min(duration, .55f);
            Vector3 previous = origin;
            float visibleDuration = duration;
            // Stop the stream on intervening equipment rather than pouring through the worktop.
            for (int i = 1; i <= 12; i++)
            {
                Vector3 next = Point(origin, velocity, duration * i / 12);
                Vector3 segment = next - previous;
                foreach (var hit in Physics.RaycastAll(previous, segment.normalized, segment.magnitude, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (hit.collider.transform.IsChildOf(transform)) continue;
                    caught = false;
                    visibleDuration = Mathf.Min(visibleDuration,
                        duration * (i - 1 + hit.distance / Mathf.Max(.0001f, segment.magnitude)) / 12);
                }
                if (visibleDuration < duration) break;
                previous = next;
            }
            float amount = Mathf.Min(Time.deltaTime, .05f) * Mathf.Lerp(.18f, .42f, Mathf.InverseLerp(.45f, -.7f, tilt));
            float accepted = state.Pour(reagentId, amount, caught);
            if (accepted > 0)
            {
                owner.RecordPour(questionId, state);
                beaker.Refresh();
            }
            animationTime += Time.deltaTime;
            stream.enabled = phase == Phase.Liquid;
            for (int i = 0; i <= 12; i++) stream.SetPosition(i, Point(origin, velocity, visibleDuration * i / 12));
            for (int i = 0; i < grains.Length; i++)
            {
                grains[i].gameObject.SetActive(phase != Phase.Liquid);
                float t = Mathf.Repeat(animationTime * 1.4f + i / (float)grains.Length, 1) * visibleDuration;
                grains[i].position = Point(origin, velocity, t);
                grains[i].rotation = Quaternion.Euler(i * 31 + animationTime * 90, i * 43, i * 17);
            }
            Refresh();
        }

        static Vector3 Point(Vector3 origin, Vector3 velocity, float seconds) =>
            origin + velocity * seconds + Vector3.down * (4.905f * seconds * seconds);

        void Refresh()
        {
            float remaining = state.Remaining(reagentId);
            contents.SetFill(phase == Phase.Gas && remaining > 0 ? 1 : remaining);
            gauge.text = remaining <= .001f ? "EMPTY" : Mathf.CeilToInt(remaining * 100) + (phase == Phase.Gas ? "% GAS" : "%");
        }

        void HideStream()
        {
            if (stream != null) stream.enabled = false;
            foreach (var grain in grains) if (grain != null) grain.gameObject.SetActive(false);
        }
        void OnDisable() { DesktopHeld = false; HideStream(); }
    }
}
