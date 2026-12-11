using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ChemistryVRLab.Quizzes
{
    public sealed partial class QuizRoomController
    {
        // Presentation-only locations; grading and the future API use atom counts, not geometry.
        readonly Dictionary<string, int> socketPositions = new Dictionary<string, int>();

        public bool IsOccupied(QuizDropTarget target, string exceptInstance = null)
        {
            if (!IsAttemptOpen) return false;
            return session.GetAnswer(target.QuestionId).Placements.Any(p => p.InstanceId != exceptInstance &&
                (target.SlotId == "cell" || (socketPositions.TryGetValue(p.InstanceId, out int index) && index == target.PlacementIndex)));
        }

        void Solid(string name, Vector3 position, Vector3 size, Color color, bool collider = true)
        {
            QuizVisuals.Shape(content.transform, name, position, size, color, collider: collider, unlit: false);
        }

        void Bench(string name, Vector3 center, Vector2 size, float top)
        {
            Solid(name + " worktop", new Vector3(center.x, top - .06f, center.z), new Vector3(size.x, .12f, size.y), QuizVisuals.Panel);
            Solid(name + " base", new Vector3(center.x, .06f, center.z), new Vector3(size.x - .14f, .12f, size.y - .14f), QuizVisuals.Ink);
            foreach (float side in new[] { -1f, 1f })
                Solid(name + " support", new Vector3(center.x + side * (size.x / 2 - .2f), top / 2, center.z),
                    new Vector3(.2f, top - .12f, size.y - .25f), new Color(.45f, .5f, .52f));
            QuizVisuals.Shape(content.transform, name + " light strip", new Vector3(center.x, top - .06f, center.z - size.y / 2 - .006f),
                new Vector3(size.x - .25f, .018f, .012f), QuizVisuals.Teal);
        }

        void DrawPhysicalTable()
        {
            Solid("Table rack backing", new Vector3(0, 1.98f, 2.15f), new Vector3(6.5f, 3.02f, .18f), QuizVisuals.Ink);
            foreach (float side in new[] { -1f, 1f })
            {
                Solid("Table rack upright", new Vector3(side * 3.25f, 1.75f, 2.15f), new Vector3(.12f, 3.5f, .24f), new Color(.5f, .55f, .57f));
                Solid("Table rack foot", new Vector3(side * 3.25f, .07f, 2.15f), new Vector3(.48f, .14f, 1.2f), QuizVisuals.Panel);
            }
            QuizVisuals.Shape(content.transform, "Table rail light", new Vector3(0, 3.49f, 2.02f), new Vector3(6.6f, .025f, .025f), QuizVisuals.Teal);
            var questions = session.Questions.ToDictionary(q => q.TableRow + ":" + q.TableColumn);
            foreach (var element in GetCatalog())
            {
                var p = new Vector3(-2.89f + (element.TableColumn - 1) * .34f, 3.14f - (element.TableRow - 1) * .28f, 2);
                if (questions.TryGetValue(element.TableRow + ":" + element.TableColumn, out var q))
                {
                    var target = PhysicalTarget(q.Id, "cell", p, new Vector3(.305f, .245f, .06f), -1, new Vector3(0, 0, -.13f));
                    target.SnapRadius = .18f;
                    foreach (var placed in session.GetAnswer(q.Id).Placements)
                        PhysicalToken(placed.TokenId, content.transform.InverseTransformPoint(target.SnapPosition), false, placed, q.Id);
                }
                else Solid("Inactive cell", p, new Vector3(.305f, .245f, .06f), new Color(.10f, .12f, .13f), false);
            }
            for (int column = 1; column <= 18; column++)
                QuizVisuals.Text(content.transform, "Group number", column.ToString(), new Vector3(-2.89f + (column - 1) * .34f, 3.36f, 1.98f),
                    new Vector2(.30f, .14f), 1.1f);
        }

        void DrawAssemblyBench(QuizQuestion q)
        {
            Bench("Assembly bench", new Vector3(.9f, 0, .9f), new Vector2(3.4f, 2.2f), 1.05f);
            Solid("Formula display support", new Vector3(.9f, 1.25f, 2.02f), new Vector3(.12f, .4f, .12f), QuizVisuals.Panel);
            Solid("Formula display", new Vector3(.9f, 1.55f, 2.02f), new Vector3(2.4f, .5f, .09f), QuizVisuals.Ink);
            var formulaLabel = QuizVisuals.Text(content.transform, "Bench formula", q.Prompt, new Vector3(.9f, 1.55f, 1.96f), new Vector2(2.25f, .38f), 3.2f, QuizVisuals.White);
            formulaLabel.richText = false;
            formulaLabel.fontSizeMin = .65f;
            var placed = session.GetAnswer(q.Id).Placements;
            int pages = Mathf.CeilToInt(q.PlacementCapacity / 40f);
            assemblyPage = Mathf.Clamp(assemblyPage, 0, pages - 1);
            for (int i = 0; i < placed.Length; i++)
            {
                if (socketPositions.ContainsKey(placed[i].InstanceId)) continue;
                var occupied = new HashSet<int>(placed.Where(p => socketPositions.ContainsKey(p.InstanceId)).Select(p => socketPositions[p.InstanceId]));
                socketPositions[placed[i].InstanceId] = Enumerable.Range(0, q.PlacementCapacity).First(index => !occupied.Contains(index));
            }
            for (int i = 0; i < 40; i++)
            {
                int index = assemblyPage * 40 + i;
                if (index >= q.PlacementCapacity) break;
                var p = new Vector3(.9f - 1.26f + i % 8 * .36f, 1.075f, .13f + i / 8 * .36f);
                var target = PhysicalTarget(q.Id, "atoms", p, new Vector3(.30f, .045f, .30f), index, Vector3.up * .15f);
                foreach (var atom in placed.Where(a => socketPositions[a.InstanceId] == index))
                    PhysicalToken(atom.TokenId, content.transform.InverseTransformPoint(target.SnapPosition), true, atom, q.Id);
            }
            if (pages > 1)
            {
                QuizVisuals.Button(content.transform, "Assembly previous", "<", new Vector3(.1f, .8f, -.24f), new Vector2(.4f, .24f),
                    () => { assemblyPage = (assemblyPage + pages - 1) % pages; RenderActivity(); }, font: 1.6f);
                QuizVisuals.Button(content.transform, "Assembly next", ">", new Vector3(1.7f, .8f, -.24f), new Vector2(.4f, .24f),
                    () => { assemblyPage = (assemblyPage + 1) % pages; RenderActivity(); }, font: 1.6f);
                QuizVisuals.Text(content.transform, "Assembly page", "ATOMS " + (assemblyPage + 1) + " / " + pages,
                    new Vector3(.9f, .8f, -.25f), new Vector2(1.1f, .2f), 1.3f);
            }
        }

        QuizDropTarget PhysicalTarget(string question, string slot, Vector3 position, Vector3 size, int index, Vector3 offset)
        {
            var go = QuizVisuals.Root(content.transform, "Socket " + question + " " + index, position);
            QuizVisuals.Shape(go.transform, "Socket rim", Vector3.zero, size, new Color(.3f, .38f, .4f), unlit: false);
            var inner = size * .86f;
            bool horizontal = size.y < size.z;
            var recess = horizontal ? new Vector3(0, size.y / 2 + .001f, 0) : new Vector3(0, 0, -size.z / 2 - .001f);
            QuizVisuals.Shape(go.transform, "Socket recess", recess, horizontal ? new Vector3(inner.x, .006f, inner.z) : new Vector3(inner.x, inner.y, .006f), QuizVisuals.Ink);
            var hit = go.AddComponent<BoxCollider>(); hit.size = size;
            var target = go.AddComponent<QuizDropTarget>();
            target.Owner = this; target.QuestionId = question; target.SlotId = slot;
            target.Physical = true; target.PlacementIndex = index; target.SnapOffset = offset;
            go.AddComponent<XRSimpleInteractable>(); go.AddComponent<QuizAction>().Action = target.Accept;
            targets.Add(target); return target;
        }

        QuizToken PhysicalToken(string id, Vector3 position, bool sphere, TokenPlacement saved = null, string question = null)
        {
            var go = QuizVisuals.Root(content.transform, "Token " + id, position);
            var record = ChemistryElementLibrary.All.First(e => e.Symbol == id);
            var size = sphere ? Vector3.one * .26f : new Vector3(.275f, .22f, .18f);
            QuizVisuals.Shape(go.transform, "Physical element body", Vector3.zero, size, record.AccentColor,
                sphere ? PrimitiveType.Sphere : PrimitiveType.Cube, unlit: false);
            for (int side = -1; side <= 1; side += 2)
            {
                var label = QuizVisuals.Text(go.transform, "Element symbol", id, new Vector3(0, 0, side * (size.z / 2 + .004f)),
                    new Vector2(.24f, .16f), 1.5f, QuizVisuals.Ink);
                if (side > 0) label.transform.localRotation = Quaternion.Euler(0, 180, 0);
            }
            if (sphere) go.AddComponent<SphereCollider>().radius = .13f;
            else go.AddComponent<BoxCollider>().size = size;
            var body = go.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
            var grab = go.AddComponent<XRGrabInteractable>(); grab.throwOnDetach = false;
            grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            var token = go.AddComponent<QuizToken>(); token.Owner = this; token.TokenId = id;
            token.InstanceId = saved?.InstanceId ?? Guid.NewGuid().ToString("N"); token.IsPlaced = saved != null;
            token.SourceQuestion = question; token.Home = position; token.HomeRotation = Quaternion.identity;
            tokens.Add(token); return token;
        }

        void DrawPhysicalTray(QuizQuestion q)
        {
            var available = q.AllowedTokens.AsEnumerable();
            if (q.Kind == QuizKind.PeriodicTable)
            {
                var used = new HashSet<string>(session.Questions.SelectMany(x => session.GetAnswer(x.Id).Placements).Select(p => p.TokenId));
                available = available.Where(id => !used.Contains(id));
            }
            var ids = available.OrderBy(id => GetCatalog().First(e => e.Symbol == id).AtomicNumber).ToArray();
            int pages = Mathf.Max(1, Mathf.CeilToInt(ids.Length / 12f));
            palettePage = Mathf.Clamp(palettePage, 0, pages - 1);
            Bench("Element supply", new Vector3(-4.55f, 0, .45f), new Vector2(1.55f, 1.7f), 1);
            for (int i = 0; i < Mathf.Min(12, ids.Length - palettePage * 12); i++)
            {
                var position = new Vector3(-4.95f + i % 3 * .4f, 1.15f, -.14f + i / 3 * .38f);
                PhysicalToken(ids[palettePage * 12 + i], position, q.Kind == QuizKind.Formula);
            }
            Solid("Tray fascia", new Vector3(-4.55f, 1.2f, 1.3f), new Vector3(1.55f, .4f, .1f), QuizVisuals.Ink);
            QuizVisuals.Text(content.transform, "Tray heading", "ELEMENTS", new Vector3(-4.55f, 1.22f, 1.24f), new Vector2(1.4f, .22f), 1.8f, QuizVisuals.Teal);
            if (pages > 1)
            {
                QuizVisuals.Button(content.transform, "Tray previous", "<", new Vector3(-5.05f, .83f, -.46f), new Vector2(.36f, .25f),
                    () => { palettePage = (palettePage + pages - 1) % pages; RenderActivity(); }, font: 1.6f);
                QuizVisuals.Button(content.transform, "Tray next", ">", new Vector3(-4.05f, .83f, -.46f), new Vector2(.36f, .25f),
                    () => { palettePage = (palettePage + 1) % pages; RenderActivity(); }, font: 1.6f);
                QuizVisuals.Text(content.transform, "Tray page", (palettePage + 1) + "/" + pages, new Vector3(-4.55f, .83f, -.52f), new Vector2(.55f, .2f), 1.4f);
            }
        }

        void DrawStationControls(bool table)
        {
            Solid("Controls foot", new Vector3(4.5f, .06f, .6f), new Vector3(1.9f, .12f, .8f), QuizVisuals.Ink);
            Solid("Controls support", new Vector3(4.5f, .55f, .6f), new Vector3(.25f, 1, .25f), QuizVisuals.Panel);
            Solid("Controls console", new Vector3(4.5f, 1.5f, .6f), new Vector3(1.9f, 1.7f, .16f), QuizVisuals.Panel);
            selectionText = QuizVisuals.Text(content.transform, "Selected token", "", new Vector3(4.5f, 2.21f, .5f), new Vector2(1.7f, .23f), 1.3f, QuizVisuals.Amber);
            selectionText.fontSizeMin = .65f;
            void Control(string id, string label, float y, Action action) => QuizVisuals.Button(content.transform, id, label,
                new Vector3(4.5f, y, .48f), new Vector2(1.65f, .22f), action, font: 1.6f);
            bool reaction = session.Questions[questionIndex].Kind == QuizKind.Reaction;
            if (!reaction) Control("Remove", "Remove selected", 1.58f, RemoveSelected);
            Control("Reset", reaction ? "Clear beaker" : "Clear answer", 1.31f, ConfirmClearAnswer);
            Control("Finish", "Finish quiz", 1.04f, ConfirmFinish);
            Control("Exit", "Exit quiz", .77f, ConfirmExit);
            if (!table)
            {
                QuizVisuals.Button(content.transform, "Previous", "<", new Vector3(4.05f, 1.98f, .48f), new Vector2(.7f, .23f), () => ChangeQuestion(-1), font: 1.6f);
                QuizVisuals.Button(content.transform, "Next", ">", new Vector3(4.95f, 1.98f, .48f), new Vector2(.7f, .23f), () => ChangeQuestion(1), font: 1.6f);
            }
        }

        void ConfirmClearAnswer()
        {
            bool reaction = session.Questions[questionIndex].Kind == QuizKind.Reaction;
            ClearView("Clear confirmation"); Heading(reaction ? "CLEAR BEAKER?" : "CLEAR ANSWER?",
                reaction ? "EMPTY THE BEAKER AND REFILL THE TANKS" : "PLACED PIECES WILL RETURN TO THE TRAY");
            Button("Continue", "Keep answer", -3, 3, 5, RenderActivity);
            Button("Confirm clear", "Clear answer", 3, 3, 5, ClearCurrentAnswer);
        }

        public void ClearCurrentAnswer()
        {
            if (!IsAttemptOpen) return;
            var questions = session.Questions[questionIndex].Kind == QuizKind.PeriodicTable ? session.Questions : new[] { session.Questions[questionIndex] };
            foreach (var q in questions)
            {
                pours.Remove(q.Id);
                var answer = session.GetAnswer(q.Id);
                foreach (var p in answer.Placements) socketPositions.Remove(p.InstanceId);
                answer.Placements = Array.Empty<TokenPlacement>(); session.Submit(answer);
            }
            RenderActivity();
        }
    }
}
