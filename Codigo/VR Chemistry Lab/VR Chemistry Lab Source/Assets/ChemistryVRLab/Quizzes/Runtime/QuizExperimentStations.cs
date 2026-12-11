using System;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ChemistryVRLab.Quizzes
{
    public sealed partial class QuizRoomController
    {
        void StationPlaque(string name, string label, Vector3 position, float width = 2)
        {
            float supportHeight = position.y < 1 ? position.y - .16f : .46f;
            var supportCenter = position.y < 1 ? new Vector3(position.x, supportHeight / 2, position.z) : position + Vector3.down * .23f;
            Solid(name + " support", supportCenter, new Vector3(.09f, supportHeight, .09f), QuizVisuals.Panel);
            Solid(name + " plaque", position, new Vector3(width, .32f, .07f), QuizVisuals.Ink);
            var text = QuizVisuals.Text(content.transform, name + " label", label, position + Vector3.back * .045f,
                new Vector2(width - .1f, .24f), 1.8f, QuizVisuals.White);
            text.fontSizeMin = .7f;
        }

        void DrawReactionBench(QuizQuestion q, bool replay = false)
        {
            if (!replay) { DrawPouringBench(q); return; }
            Bench("Reactor bench", new Vector3(0, 0, 1), new Vector2(3.7f, 2.5f), 1.05f);
            var chamber = new Vector3(0, 1.08f, 1.55f);
            var frame = ReactionModelAssets.Create("ContainmentFrame", content.transform, chamber);
            float vesselHeight = frame != null ? .40f : .36f;
            if (frame == null)
            {
                Solid("Containment base", chamber, new Vector3(1.8f, .07f, 1.3f), QuizVisuals.Ink);
                Solid("Containment lid", chamber + Vector3.up * 1.34f, new Vector3(1.8f, .12f, 1.3f), QuizVisuals.Panel);
                foreach (float x in new[] { -.85f, .85f })
                    foreach (float z in new[] { -.6f, .6f })
                        Solid("Containment column", chamber + new Vector3(x, .67f, z), new Vector3(.06f, 1.34f, .06f), new Color(.42f, .49f, .51f));
            }
            QuizVisuals.Shape(content.transform, "Containment status", chamber + new Vector3(0, 1.34f, -.67f),
                new Vector3(1.55f, .025f, .025f), QuizVisuals.Teal);
            QuizVisuals.Text(content.transform, "Containment label", "SIMULATION CHAMBER", chamber + new Vector3(0, 1.34f, -.72f), new Vector2(1.5f, .09f), .65f);
            StationPlaque("Reaction replay", "REACTION OBSERVATION", new Vector3(0, .76f, -.28f), 2.3f);
            if (replay)
            {
                var reaction = ActivityCatalog.Reactions.First(r => "reaction-" + r.Id == q.Id);
                var effect = QuizVisuals.Root(content.transform, "Contained reaction", chamber + Vector3.up * vesselHeight);
                effect.transform.localScale = Vector3.one * .52f;
                var simulation = effect.AddComponent<QuizReactionEffect>();
                simulation.Cue = reaction.EffectCue; simulation.IncludeHousing = false;
                return;
            }
        }

        void EnsureSocketPositions(TokenPlacement[] placements, string slot, int start, int count)
        {
            var inSlot = placements.Where(p => p.SlotId == slot).ToArray();
            foreach (var p in inSlot)
            {
                if (socketPositions.TryGetValue(p.InstanceId, out int index) && index >= start && index < start + count) continue;
                var occupied = inSlot.Where(a => a.InstanceId != p.InstanceId && socketPositions.ContainsKey(a.InstanceId))
                    .Select(a => socketPositions[a.InstanceId]).ToArray();
                socketPositions[p.InstanceId] = Enumerable.Range(start, count).First(i => !occupied.Contains(i));
            }
        }

        void DrawReplayControls()
        {
            Bench("Replay console", new Vector3(3.6f, 0, .6f), new Vector2(2, .85f), 1);
            Solid("Replay console panel", new Vector3(3.6f, 1.6f, .6f), new Vector3(2, 1.25f, .12f), QuizVisuals.Panel);
            QuizVisuals.Button(content.transform, "Results", "Results", new Vector3(3.6f, 2.05f, .49f),
                new Vector2(1.8f, .23f), () => Finish(), font: 1.6f);
            QuizVisuals.Button(content.transform, "Next experiment", "Next experiment", new Vector3(3.6f, 1.75f, .49f),
                new Vector2(1.8f, .23f), () => {
                    questionIndex = (questionIndex + 1) % session.Questions.Count; ShowReactionReplay();
                }, font: 1.6f);
            QuizVisuals.Button(content.transform, "Pause replay", "Pause / Resume", new Vector3(3.6f, 1.45f, .49f),
                new Vector2(1.8f, .23f), () => {
                    var effect = content.GetComponentInChildren<QuizReactionEffect>();
                    if (effect != null) effect.SetPaused(!effect.Paused);
                }, font: 1.6f);
            QuizVisuals.Button(content.transform, "Restart replay", "Restart", new Vector3(3.6f, 1.15f, .49f),
                new Vector2(1.8f, .23f), () => content.GetComponentInChildren<QuizReactionEffect>()?.Restart(), font: 1.6f);
        }

        void DrawSpatialAtom(QuizQuestion q)
        {
            var center = new Vector3(0, 1.85f, 1);
            Bench("Atom projector", new Vector3(0, 0, 1), new Vector2(1.1f, 1.1f), .35f);
            QuizVisuals.Shape(content.transform, "Projector lens", new Vector3(0, .37f, 1), new Vector3(.65f, .045f, .65f), QuizVisuals.Teal, PrimitiveType.Cylinder);
            // This is a shell-population teaching model, not a literal electron trajectory.
            var nucleus = QuizVisuals.Root(content.transform, "Spatial nucleus", center);
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 2.39996f;
                var p = i == 0 ? Vector3.zero : new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), Mathf.Sin(i * 1.1f)) * .085f;
                QuizVisuals.Shape(nucleus.transform, "Nucleon", p, Vector3.one * .14f,
                    i % 2 == 0 ? new Color(.65f, .25f, .29f) : new Color(.32f, .47f, .61f), PrimitiveType.Sphere, unlit: false);
            }
            var answer = session.GetAnswer(q.Id).Placements;
            for (int shell = 1; shell <= 4; shell++)
            {
                string slot = "shell-" + shell;
                float radius = .16f + shell * .30f;
                var orientation = Quaternion.Euler(15 + shell * 13, shell * 27, shell * 8);
                var wire = QuizVisuals.Root(content.transform, "Spatial shell " + shell, center);
                wire.transform.localRotation = orientation;
                for (int plane = 0; plane < 3; plane++)
                {
                    var ring = QuizVisuals.Root(wire.transform, "Shell meridian " + plane);
                    ring.transform.localRotation = plane == 0 ? Quaternion.identity : Quaternion.Euler(plane == 1 ? 90 : 0, plane == 2 ? 90 : 0, 0);
                    QuizVisuals.Ring(ring.transform, "Shell curve", Vector3.zero, radius,
                        Color.Lerp(new Color(.18f, .33f, .37f), new Color(.52f, .63f, .65f), shell / 5f));
                    ring.GetComponentInChildren<LineRenderer>().widthMultiplier = .009f;
                }
                EnsureSocketPositions(answer, slot, shell * 100, 20);
                for (int i = 0; i < 20; i++)
                {
                    float angle = i * Mathf.PI * 2 / 20;
                    var p = center + orientation * new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
                    var go = QuizVisuals.Root(content.transform, "Electron socket " + shell + " " + i, p);
                    QuizVisuals.Shape(go.transform, "Socket bead", Vector3.zero, Vector3.one * .035f, QuizVisuals.Teal, PrimitiveType.Sphere);
                    go.AddComponent<SphereCollider>().radius = .055f;
                    var target = go.AddComponent<QuizDropTarget>();
                    target.Owner = this; target.QuestionId = q.Id; target.SlotId = slot;
                    target.Physical = true; target.PlacementIndex = shell * 100 + i; target.SnapRadius = .13f;
                    go.AddComponent<XRSimpleInteractable>(); go.AddComponent<QuizAction>().Action = target.Accept;
                    targets.Add(target);
                    foreach (var placed in answer.Where(a => a.SlotId == slot && socketPositions[a.InstanceId] == target.PlacementIndex))
                        EquipmentToken("electron", p, placed, q.Id);
                }
                var labelPosition = center + orientation * Vector3.right * radius;
                QuizVisuals.Text(content.transform, "Shell number", shell.ToString(), labelPosition + new Vector3(.11f, .09f, -.04f), new Vector2(.15f, .15f), 1.1f);
            }
            StationPlaque("Atom assignment", q.Prompt, new Vector3(0, .69f, -.55f), 2.3f);
        }

        QuizToken EquipmentToken(string id, Vector3 position, TokenPlacement saved = null, string question = null)
        {
            bool electron = id == "electron";
            bool reagent = id.StartsWith("reagent:", StringComparison.Ordinal);
            if (reagent) return CreateReagentTank(id, position);
            if (!electron && !reagent) throw new ArgumentException("Unsupported equipment token: " + id);
            var go = QuizVisuals.Root(content.transform, "Token " + id, position);
            if (electron)
            {
                QuizVisuals.Shape(go.transform, "Electron sphere", Vector3.zero, Vector3.one * .11f, new Color(.25f, .72f, .8f), PrimitiveType.Sphere, unlit: false);
                for (int side = -1; side <= 1; side += 2)
                    QuizVisuals.Shape(go.transform, "Electron charge", new Vector3(0, 0, side * .055f), new Vector3(.045f, .012f, .008f), QuizVisuals.White);
                go.AddComponent<SphereCollider>().radius = .055f;
            }
            var body = go.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
            var grab = go.AddComponent<XRGrabInteractable>(); grab.throwOnDetach = false; grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            var token = go.AddComponent<QuizToken>(); token.Owner = this; token.TokenId = id;
            token.InstanceId = saved?.InstanceId ?? Guid.NewGuid().ToString("N"); token.IsPlaced = saved != null;
            token.SourceQuestion = question; token.Home = position; token.HomeRotation = Quaternion.identity;
            tokens.Add(token); return token;
        }

        void DrawEquipmentTray(QuizQuestion q)
        {
            bool electrons = q.Kind == QuizKind.ElectronShells;
            var ids = electrons ? Enumerable.Repeat("electron", 8).ToArray() : q.AllowedTokens.ToArray();
            int pages = Mathf.Max(1, Mathf.CeilToInt(ids.Length / 8f));
            palettePage = Mathf.Clamp(palettePage, 0, pages - 1);
            Bench("Equipment supply", new Vector3(-4.6f, 0, .65f), new Vector2(3.1f, 1.7f), 1);
            StationPlaque("Equipment supply", electrons ? "ELECTRONS" : "REAGENTS", new Vector3(-4.6f, 1.4f, 1.5f), 3);
            for (int i = 0; i < Mathf.Min(8, ids.Length - palettePage * 8); i++)
            {
                string id = ids[palettePage * 8 + i];
                float height = electrons ? 1.065f : 1.28f;
                EquipmentToken(id, new Vector3(-5.72f + i % 4 * .75f, height, .15f + i / 4 * .65f));
            }
            if (pages <= 1) return;
            QuizVisuals.Button(content.transform, "Tray previous", "<", new Vector3(-5.6f, .83f, -.25f), new Vector2(.5f, .25f),
                () => { palettePage = (palettePage + pages - 1) % pages; RenderActivity(); }, font: 1.6f);
            QuizVisuals.Button(content.transform, "Tray next", ">", new Vector3(-3.6f, .83f, -.25f), new Vector2(.5f, .25f),
                () => { palettePage = (palettePage + 1) % pages; RenderActivity(); }, font: 1.6f);
            QuizVisuals.Text(content.transform, "Tray page", (palettePage + 1) + "/" + pages, new Vector3(-4.6f, .83f, -.31f), new Vector2(.7f, .2f), 1.5f);
        }
    }
}
