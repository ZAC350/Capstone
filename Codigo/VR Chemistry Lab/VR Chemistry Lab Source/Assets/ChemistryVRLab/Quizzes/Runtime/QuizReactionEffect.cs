using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace ChemistryVRLab.Quizzes
{
    // Bounded schematic animation: no lights, post-processing, physics impulse or spawning per frame.
    public sealed class QuizReactionEffect : MonoBehaviour
    {
        public string Cue;
        public bool IncludeHousing = true;
        public bool Paused { get; private set; }
        public float ElapsedSeconds { get; private set; }
        readonly List<Transform> particles = new List<Transform>();
        Renderer liquid, metalStrip;
        Transform sediment, pulse;
        TextMeshPro phaseLabel;
        Color liquidStart;
        public void Restart() { ElapsedSeconds = 0; Paused = false; }
        public void SetPaused(bool paused) => Paused = paused;

        public static GameObject CreateVessel(Transform parent)
        {
            var root = QuizVisuals.Root(parent, "Graduated reaction vessel");
            var model = ReactionModelAssets.Create("ReactionVessel", root.transform);
            if (model == null)
            {
                QuizVisuals.Shape(root.transform, "Vessel base", new Vector3(0, -.61f, 0), new Vector3(1.48f, .055f, 1.48f), QuizVisuals.Panel, PrimitiveType.Cylinder, unlit: false);
                var glass = QuizVisuals.Shape(root.transform, "Glass wall", new Vector3(0, .10f, 0), new Vector3(1.37f, .69f, 1.37f),
                    new Color(.5f, .73f, .77f, .09f), PrimitiveType.Cylinder, unlit: false);
                var renderer = glass.GetComponent<Renderer>();
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                var material = renderer.sharedMaterial;
                MakeTransparent(material);
                foreach (float y in new[] { -.57f, .8f })
                {
                    var ring = QuizVisuals.Root(root.transform, "Vessel rim", new Vector3(0, y, 0));
                    ring.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    QuizVisuals.Ring(ring.transform, "Rim", Vector3.zero, .69f, new Color(.48f, .64f, .67f));
                    ring.GetComponentInChildren<LineRenderer>().widthMultiplier = .026f;
                }
            }
            for (int i = 0; i < 7; i++)
                QuizVisuals.Shape(root.transform, "Graduation", new Vector3(.33f, -.4f + i * .17f, -.61f),
                    new Vector3(i % 2 == 0 ? .19f : .1f, .012f, .012f), QuizVisuals.White);
            return root;
        }

        static void MakeTransparent(Material material)
        {
            LabMaterials.SetTransparent(material);
        }

        void Start()
        {
            CreateVessel(transform);
            if (IncludeHousing)
                QuizVisuals.Shape(transform, "Safety plinth", new Vector3(0, -.75f, 0), new Vector3(2.6f, .18f, 2), QuizVisuals.Panel);
            liquidStart = Cue == "indicator-neutral" ? new Color(.65f, .19f, .28f) : new Color(.18f, .39f, .49f);
            if (Cue == "copper-deposit") liquidStart = new Color(.12f, .44f, .72f, .32f);
            liquid = QuizVisuals.Shape(transform, "Reaction medium", new Vector3(0, -.32f, 0), new Vector3(1.19f, .22f, 1.19f),
                liquidStart, PrimitiveType.Cylinder, unlit: false).GetComponent<Renderer>();
            if (Cue == "white-precipitate" || Cue == "copper-deposit")
            {
                liquidStart.a = .28f;
                MakeTransparent(liquid.sharedMaterial);
                liquid.shadowCastingMode = ShadowCastingMode.Off;
            }
            if (Cue == "copper-deposit")
                metalStrip = QuizVisuals.Shape(transform, "Iron strip", new Vector3(0, -.16f, 0),
                    new Vector3(.25f, .74f, .07f), new Color(.48f, .51f, .54f), unlit: false).GetComponent<Renderer>();
            sediment = QuizVisuals.Shape(transform, "Settled solid", new Vector3(0, -.53f, 0), new Vector3(1.15f, .01f, 1.15f),
                new Color(.74f, .79f, .77f), PrimitiveType.Cylinder, unlit: false).transform;
            sediment.gameObject.SetActive(Cue == "white-precipitate");
            pulse = QuizVisuals.Root(transform, "Contained pressure wave", new Vector3(0, .28f, 0)).transform;
            pulse.localRotation = Quaternion.Euler(90, 0, 0);
            QuizVisuals.Ring(pulse, "Wave", Vector3.zero, 1, new Color(.83f, .48f, .21f));
            pulse.gameObject.SetActive(Cue == "contained-virtual-burst");
            int count = Cue == "indicator-neutral" ? 12 : 48;
            for (int i = 0; i < count; i++)
            {
                Color color = Cue == "oxygen-foam" ? new Color(.65f, .79f, .76f) :
                    Cue == "copper-deposit" ? new Color(.66f, .29f, .13f) :
                    Cue == "white-precipitate" ? new Color(.76f, .8f, .78f) :
                    Cue == "contained-virtual-burst" ? new Color(.8f, .36f + i % 3 * .10f, .12f) : new Color(.43f, .68f, .76f);
                particles.Add(QuizVisuals.Shape(transform, "Reaction particle", Vector3.zero, Vector3.one * .08f,
                    color, PrimitiveType.Sphere, unlit: false).transform);
            }
            QuizVisuals.Shape(transform, "Observation plaque", new Vector3(0, -.53f, -.89f),
                new Vector3(2.6f, .22f, .08f), QuizVisuals.Ink);
            phaseLabel = QuizVisuals.Text(transform, "Observation", "", new Vector3(0, -.53f, -.94f),
                new Vector2(2.4f, .18f), 1.3f, QuizVisuals.White);
            phaseLabel.fontSizeMin = .75f;
            RenderFrame();
        }

        void Update()
        {
            if (!Paused) ElapsedSeconds += Time.deltaTime;
            RenderFrame();
        }

        void RenderFrame()
        {
            if (liquid == null) return;
            float t = ElapsedSeconds % 12;
            float progress = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / 6));
            liquid.sharedMaterial.color = Cue == "indicator-neutral" ?
                Color.Lerp(liquidStart, new Color(.22f, .57f, .34f), progress) :
                Cue == "white-precipitate" ? Color.Lerp(liquidStart, new Color(.55f, .66f, .65f, .38f), progress * .75f) : liquidStart;
            if (Cue == "copper-deposit")
            {
                liquid.sharedMaterial.color = Color.Lerp(liquidStart, new Color(.51f, .68f, .49f, .28f), progress);
                metalStrip.sharedMaterial.color = Color.Lerp(new Color(.48f, .51f, .54f), new Color(.66f, .29f, .13f), progress);
            }
            sediment.localScale = new Vector3(1.15f, .015f + progress * .12f, 1.15f);
            pulse.localScale = Vector3.one * Mathf.Lerp(.08f, 1.1f, Mathf.Clamp01(t / 2.5f));
            pulse.gameObject.SetActive(Cue == "contained-virtual-burst" && t < 2.5f);
            for (int i = 0; i < particles.Count; i++)
            {
                float angle = i * 2.399963f;
                float radius = .10f + (i % 7) * .07f;
                float phase = Mathf.Repeat(t * .46f + i * .173f, 1);
                float y = -.4f + phase * 1.35f;
                float size = .045f + (i % 3) * .018f;
                var p = new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);
                if (Cue == "oxygen-foam")
                {
                    float layer = i / 8;
                    float rise = progress * 1.25f;
                    p = new Vector3(Mathf.Cos(angle) * (.12f + i % 4 * .10f), -.12f + layer * .19f * progress, Mathf.Sin(angle) * (.12f + i % 4 * .10f));
                    size = Mathf.Min(.25f, rise) * (.85f + .15f * Mathf.Sin(t + i));
                }
                else if (Cue == "white-precipitate")
                {
                    p.y = Mathf.Lerp(-.05f + (i % 5) * .09f, -.44f + i % 4 * .025f, Mathf.Clamp01(progress * 1.5f - i * .008f));
                    size = .025f + progress * .045f;
                }
                else if (Cue == "copper-deposit")
                {
                    p = new Vector3((i % 6 - 2.5f) * .038f, -.47f + (i / 6) * .043f,
                        (i % 2 == 0 ? -1 : 1) * .043f);
                    size = .025f * Mathf.Clamp01(progress * 2 - i / (float)particles.Count);
                }
                else if (Cue == "indicator-neutral")
                {
                    p = new Vector3(Mathf.Cos(angle + t) * radius, -.12f, Mathf.Sin(angle + t) * radius);
                    size = .04f * (1 - progress);
                }
                else if (Cue == "contained-virtual-burst")
                {
                    float expansion = Mathf.Sin(Mathf.Clamp01(t / 2.5f) * Mathf.PI);
                    if (t < 2.5f)
                    {
                        p = new Vector3(Mathf.Cos(angle), Mathf.Sin(i * 1.7f) * .65f, Mathf.Sin(angle)) * expansion * (.5f + i % 5 * .12f);
                        p.y += .25f;
                        size = .05f + expansion * .06f;
                    }
                    else
                    {
                        p.y = .55f - Mathf.Repeat((t - 2.5f) * .3f + i * .11f, 1) * .9f;
                        size = .045f;
                    }
                }
                particles[i].localPosition = p;
                particles[i].localScale = Cue == "contained-virtual-burst" && t >= 2.5f ?
                    new Vector3(size, size * 1.6f, size) : Vector3.one * size;
                if (Cue == "contained-virtual-burst")
                    particles[i].GetComponent<Renderer>().sharedMaterial.color = t < 2.5f ?
                        new Color(.8f, .36f + i % 3 * .10f, .12f) : new Color(.35f, .61f, .71f);
            }
            phaseLabel.text = Cue == "co2-bubbles" ? "GAS EVOLUTION / CO2" :
                Cue == "oxygen-foam" ? "OXYGEN TRAPPED IN FOAM" :
                Cue == "indicator-neutral" ? "INDICATOR / TOWARD NEUTRAL" :
                Cue == "white-precipitate" ? "SOLID FORMS AND SETTLES" :
                Cue == "copper-deposit" ? "COPPER COATS IRON / SOLUTION TURNS GREEN" :
                t < 2.5f ? "CONTAINED ENERGY RELEASE" : "WATER / SCHEMATIC DROPLETS";
        }
    }
}
