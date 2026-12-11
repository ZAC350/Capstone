using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryVRLab;
using ChemistryVRLab.Quizzes;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class LabIntegrationVerification
{
    const string Key = "ChemistryVRLab.IntegrationVerification";
    const string Output = "Verification/QuizIntegration";
    static Queue<Action> steps;
    static double next;
    static readonly List<string> checks = new List<string>();
    static QuizRoomController room;
    static Camera camera;
    static LabSlidingDoor door;
    static bool stopping;

    static LabIntegrationVerification()
    {
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += state => {
            if (state == PlayModeStateChange.ExitingPlayMode) SessionState.SetBool(Key, false);
        };
    }

    [MenuItem("Chemistry VR Lab/Verify Expanded Lab in Play Mode")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before verification.");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(LabExpansionBuilder.ScenePath);
        Directory.CreateDirectory(Output);
        stopping = false; steps = null;
        SessionState.SetBool("ChemistryVRLab.XRVerification", false);
        SessionState.SetInt(Key + ".PreviousMode", SessionState.GetInt(LabInputMode.EditorPreferenceKey, 0));
        SessionState.SetInt(LabInputMode.EditorPreferenceKey, (int)LabControlMode.DesktopPreview);
        SessionState.SetBool(Key, true);
        EditorApplication.EnterPlaymode();
    }

    static void Tick()
    {
        if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying || stopping) return;
        try
        {
            if (steps == null)
            {
                room = UnityEngine.Object.FindFirstObjectByType<QuizRoomController>();
                camera = Camera.main;
                if (room == null || camera == null) return;
                camera.GetComponent<DesktopPreviewCamera>().enabled = false;
                camera.GetComponent<QuizDesktopInput>().enabled = false;
                door = UnityEngine.Object.FindFirstObjectByType<LabSlidingDoor>();
                checks.Clear(); steps = new Queue<Action>(); SetUp();
                next = EditorApplication.timeSinceStartup + 3;
            }
            if (EditorApplication.timeSinceStartup < next) return;
            if (steps.Count == 0) { End(true); return; }
            steps.Dequeue()(); next = EditorApplication.timeSinceStartup + .9;
        }
        catch (Exception e) { checks.Add("FAIL " + e); Debug.LogException(e); End(false); }
    }

    static void SetUp()
    {
        steps.Enqueue(() => {
            Assert(camera.enabled && !camera.allowHDR, "Desktop camera remains enabled without HDR");
            Assert(UnityEngine.Object.FindObjectsByType<ElementPedestal>(FindObjectsSortMode.None).Length == 4, "Four original pedestals preserved");
            Assert(room.Session == null, "Quiz starts at selection, with no automatic attempt");
            Capture("01-main-start");
            View(new Vector3(-8, 3.3f, -5), new Vector3(1, 2.7f, 5));
        });
        steps.Enqueue(() => { Capture("02-main-overview");
            UnityEngine.Object.FindFirstObjectByType<ChemistryLabDisplayManager>().SelectElement("He");
            View(new Vector3(0, 2.1f, 3f), new Vector3(0, 1.6f, -3.35f)); });
        steps.Enqueue(() => { Capture("03-pedestal-gallery");
            UnityEngine.Object.FindFirstObjectByType<ChemistryLabDisplayManager>().SelectElement("Na"); });
        steps.Enqueue(() => { Capture("04-element-change");
            View(new Vector3(13, 1.65f, 0), new Vector3(17, 1.7f, 0)); });
        steps.Enqueue(() => {
            Assert(door.IsOpen, "Door opens when the player approaches");
            Assert(!Physics.Raycast(new Vector3(13, 1.65f, 0), Vector3.right, 4, ~0, QueryTriggerInteraction.Ignore), "Doorway has a clear walking path");
            Capture("05-doorway"); QuizView(); });
        steps.Enqueue(() => { Capture("06-quiz-menu"); room.ShowOptions(QuizKind.Reaction); });
        steps.Enqueue(() => { Capture("07-reaction-options");
            room.Begin(new QuizOptions { Kind = QuizKind.Formula, ActivityIds = new[] { "H2O" } });
            Assert(room.Targets.Count == 40 && room.Targets.All(t => t.Physical), "Formula bench has 40 physical sockets");
            Assert(room.Tokens.All(t => t.GetComponent<SphereCollider>() != null), "Formula atoms have spherical grab colliders");
            Place("H", "atoms"); Place("H", "atoms"); Place("O", "atoms");
            room.SelectToken(room.Tokens.First(t => !t.IsPlaced));
            Assert(!room.PlaceSelected(room.Targets.First(t => room.IsOccupied(t))), "Occupied socket rejects a second atom without changing the answer");
            Assert(room.Tokens.Where(t => t.IsPlaced).Select(t => t.transform.position).Distinct().Count() == 3, "Placed atoms occupy distinct physical positions");
            Assert(room.LastResult == null && room.IsAttemptOpen, "No score before Finish");
            View(new Vector3(23, 2.7f, -2.7f), new Vector3(26.8f, 1.2f, .8f));
        });
        steps.Enqueue(() => { Capture("08-formula-placement");
            Assert(room.Finish().Earned == 1, "PC selection and placement grades H2O correctly"); QuizView(); });
        steps.Enqueue(() => {
            Capture("09-final-score");
            var attempt = room.LastResult.AttemptId;
            Assert(room.Finish().AttemptId == attempt, "Repeat finish is the same attempt");
            room.Begin(new QuizOptions { Kind = QuizKind.Formula, ActivityIds = new[] { "H2O" } });
            Place("H", "atoms"); Place("H", "atoms"); Place("O", "atoms"); Place("O", "atoms");
            Assert(room.Finish().Earned == 0, "Extra atoms receive no credit");
            room.Begin(new QuizOptions { Kind = QuizKind.Formula, ActivityIds = new[] { "H2O" } });
            Place("H", "atoms"); room.ClearCurrentAnswer();
            Assert(room.Session.AnsweredCount == 0 && !room.Tokens.Any(t => t.IsPlaced), "Clear answer returns all physical pieces to the supply");
            room.Begin(new QuizOptions { Kind = QuizKind.ElectronShells, Symbols = new[] { "O" } });
            Assert(room.Targets.Count == 80 && room.Targets.All(t => t.Physical), "Electron model has spatial shell sockets");
            Assert(room.Targets.Max(t => t.SnapPosition.z) - room.Targets.Min(t => t.SnapPosition.z) > 1.5f, "Electron shells extend through real depth");
            Place("electron", "shell-1"); Place("electron", "shell-1");
            for (int i = 0; i < 6; i++) Place("electron", "shell-2");
            View(new Vector3(23.6f, 2.4f, -3.4f), new Vector3(26, 1.8f, 1));
        });
        steps.Enqueue(() => { Capture("10-electron-shells"); Assert(room.Finish().Earned == 1, "Shell placement produces correct neutral oxygen");
            room.Begin(new QuizOptions { Kind = QuizKind.ElectronShells, Symbols = new[] { "O" } });
            Place("electron", "shell-1"); for (int i = 0; i < 7; i++) Place("electron", "shell-2");
            Assert(room.Finish().Earned == 0, "Right total in wrong shells earns zero");
            room.Begin(new QuizOptions { Kind = QuizKind.ElectronShells, Symbols = new[] { "H", "He" } });
            Place("electron", "shell-2");
            room.SelectToken(room.Tokens.Single(t => t.IsPlaced));
            Assert(room.PlaceSelected(room.Targets.First(t => t.SlotId == "shell-1")), "Placed electron can move between shells");
            Assert(room.Session.GetAnswer(room.Session.Questions[0].Id).Placements.Single().SlotId == "shell-1", "Moving electron removes its previous shell assignment");
            room.ChangeQuestion(1); room.ChangeQuestion(-1);
            Assert(room.Tokens.Count(t => t.IsPlaced) == 1, "Electron placements survive changing questions");
            room.ClearCurrentAnswer(); Assert(!room.Tokens.Any(t => t.IsPlaced), "Clear removes electrons from the model");
            room.Begin(new QuizOptions { Kind = QuizKind.PeriodicTable, TableScope = TableScope.RandomSubset, QuestionCount = 10, Seed = 34 });
            var questions = room.Session.Questions.ToArray();
            foreach (var q in questions)
            {
                string symbol = ExistingElementCatalog.Read().Single(e => e.TableRow == q.TableRow && e.TableColumn == q.TableColumn).Symbol;
                Place(symbol, "cell", q.Id);
            }
            View(new Vector3(26, 2, -4.3f), new Vector3(26, 1.9f, 2));
        });
        steps.Enqueue(() => { Capture("11-periodic-placement"); Assert(room.Finish().Earned == 10, "All ten table placements grade correctly");
            room.Begin(new QuizOptions { Kind = QuizKind.PeriodicTable, TableScope = TableScope.Symbols, Symbols = new[] { "H", "He" } });
            var h = room.Session.Questions.Single(q => q.TableColumn == 1).Id;
            var he = room.Session.Questions.Single(q => q.TableColumn == 18).Id;
            Place("H", "cell", he);
            room.SelectToken(room.Tokens.Single(t => t.IsPlaced && t.TokenId == "H"));
            room.PlaceSelected(room.Targets.Single(t => t.QuestionId == h));
            Assert(room.Session.GetAnswer(he).Placements.Length == 0, "Moving a tile clears its old cell");
            room.SelectToken(room.Tokens.Single(t => t.IsPlaced)); room.RemoveSelected();
            Assert(room.Session.AnsweredCount == 0, "Removal clears a recorded placement");
            room.Begin(new QuizOptions { Kind = QuizKind.PeriodicTable });
        });
        steps.Enqueue(() => { Capture("12-full-blank-table"); Assert(room.Targets.Count == 118, "Full blank table exposes 118 placement targets");
            Assert(room.Tokens.All(t => t.GetComponent<BoxCollider>().size.z >= .18f), "Table blocks have physical depth");
            Assert(room.Targets.All(t => t.transform.localPosition.z < 3), "Blank table is freestanding in the room, not on the wall");
            QuizView();
            room.Begin(new QuizOptions { Kind = QuizKind.Reaction, ActivityIds = new[] { "gas-bubbles" } });
            Assert(room.Targets.Count == 0 && room.GetComponentInChildren<QuizPourBeaker>() != null, "Reaction station has an open pouring beaker instead of docking ports");
            Assert(room.Tokens.Where(t => t.TokenId.StartsWith("reagent:")).All(t => t.GetComponent<QuizPourTank>() != null && t.GetComponent<BoxCollider>() != null), "Reagents are grabbable pouring tanks");
            VerifyReactionModel("ReactionVessel", new Vector3(1.595f, 1.448f, 1.48f), .035f);
            Assert(room.Session.Questions.All(q => q.Slots.SequenceEqual(new[] { "ingredients" }) && q.AllowedTokens.All(id => id.StartsWith("reagent:"))), "Reaction assignments expose only reagent choices");
            Assert(!room.GetComponentsInChildren<Transform>().Any(t => t.name.Contains("Prediction") || t.name.Contains("cartridge")), "Prediction equipment is absent from the room");
            Place("reagent:baking-soda", "ingredients"); Place("reagent:vinegar", "ingredients");
            Assert(room.LastResult == null && UnityEngine.Object.FindFirstObjectByType<QuizReactionEffect>() == null, "Experiment answer stays unrevealed before finish");
            View(new Vector3(22.8f, 2.5f, -3.5f), new Vector3(26.5f, 1.4f, 1));
        });
        steps.Enqueue(() => { Capture("13-reaction-answer"); Assert(room.Finish().Earned == 1, "Correct reagents alone earn full reaction credit");
            room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Replay").Activate(); });
        steps.Enqueue(() => { Capture("14-bubbling-replay");
            room.Begin(new QuizOptions { Kind = QuizKind.Reaction, ActivityIds = new[] { "virtual-explosion" } });
            Place("reagent:hydrogen", "ingredients"); Place("reagent:oxygen", "ingredients");
            Assert(room.Finish().Earned == 1, "Virtual explosion quiz grades correctly");
            room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Replay").Activate();
        });
        steps.Enqueue(() => { Capture("15-contained-explosion");
            Assert(UnityEngine.Object.FindFirstObjectByType<QuizReactionEffect>() != null, "Reaction replay is running");
            Assert(UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).All(l => !l.enabled || l.intensity <= .82f), "All enabled lighting stays within brightness guard");
            Assert(room.LastResultJson.Contains("AttemptId"), "Completed result is available to a future API adapter");
            room.ShowMenu();
        });
        steps.Enqueue(() => View(new Vector3(18, 2.7f, -6.5f), new Vector3(27, 3, 4)));
        steps.Enqueue(() => { Capture("16-assessment-architecture"); View(new Vector3(9, 2.4f, 1), new Vector3(15, 2.2f, 0)); });
        steps.Enqueue(() => { Capture("17-door-surround"); View(new Vector3(4, 2.4f, -5), new Vector3(-12, 3, -8)); });
        steps.Enqueue(() => Capture("18-equipment-bays"));
        foreach (var activity in new[] { "oxygen-foam", "neutralisation", "precipitate", "copper-displacement" })
        {
            string id = activity;
            steps.Enqueue(() => {
                room.Begin(new QuizOptions { Kind = QuizKind.Reaction, ActivityIds = new[] { id } });
                string[] reagents = id == "oxygen-foam" ? new[] { "hydrogen-peroxide", "yeast-catalyst", "soap" } :
                    id == "neutralisation" ? new[] { "hydrochloric-acid", "sodium-hydroxide", "indicator" } :
                    id == "copper-displacement" ? new[] { "iron", "copper-sulfate" } : new[] { "calcium-chloride", "baking-soda" };
                foreach (string reagent in reagents) Place("reagent:" + reagent, "ingredients");
                Assert(room.Finish().Earned == 1, id + " grades physical reagent placements correctly");
                room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Replay").Activate();
                View(new Vector3(24, 2.1f, -2.2f), new Vector3(26, 1.7f, 1.55f));
            });
            for (int frame = 0; frame < 5; frame++) steps.Enqueue(() => { });
            steps.Enqueue(() => {
                Capture("19-" + id);
                if (id == "precipitate")
                {
                    var effect = room.GetComponentInChildren<QuizReactionEffect>();
                    var medium = effect.transform.Find("Reaction medium").GetComponent<Renderer>().sharedMaterial;
                    Assert(medium.GetFloat("_Surface") == 1 && medium.color.a < .5f, "Precipitate liquid allows the settled solid to remain visible");
                    Assert(effect.transform.Find("Settled solid").localScale.y > .1f, "Precipitate builds a sediment layer over time");
                }
            });
        }
        steps.Enqueue(() => {
            var incorrect = new[] {
                new[] { "baking-soda" },
                new[] { "baking-soda", "soap" },
                new[] { "baking-soda", "vinegar", "soap" },
                new[] { "baking-soda", "vinegar", "vinegar" }
            };
            string[] cases = { "Missing", "Wrong", "Extra", "Duplicate" };
            for (int i = 0; i < incorrect.Length; i++)
            {
                room.Begin(new QuizOptions { Kind = QuizKind.Reaction, ActivityIds = new[] { "gas-bubbles" } });
                foreach (string reagent in incorrect[i]) Place("reagent:" + reagent, "ingredients");
                Assert(room.LastResult == null, "No live score for " + cases[i].ToLowerInvariant() + " reagents");
                Assert(room.Finish().Earned == (cases[i] == "Duplicate" ? 1 : 0),
                    cases[i] == "Duplicate" ? "Repeated pours count as one reagent" : cases[i] + " reagents receive no reaction credit");
            }
            room.Begin(new QuizOptions { Kind = QuizKind.Reaction, ActivityIds = new[] { "gas-bubbles" } });
            bool rejected = false;
            try { room.Session.Submit(new QuizAnswer { QuestionId = room.Session.Questions[0].Id,
                Placements = new[] { new TokenPlacement { InstanceId = "obsolete", SlotId = "prediction", TokenId = "outcome:carbon-dioxide" } } }); }
            catch (ArgumentException) { rejected = true; }
            Assert(rejected, "Obsolete prediction submissions are rejected");
            room.ShowMenu();
        });
        steps.Enqueue(() => {
            var archive = room.GetComponentInChildren<LabStudyArchive>();
            Assert(archive != null && archive.transform.position.x < 15, "Study archive remains in the main lab across quiz changes");
            View(new Vector3(10, 1.9f, -8), new Vector3(10, 1.9f, -5));
        });
        for (int topic = 0; topic < LabStudyArchive.Topics.Length; topic++)
        {
            int t = topic;
            steps.Enqueue(() => room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Archive topic " + t).Activate());
            for (int page = 0; page < LabStudyArchive.Topics[t].Length; page++)
            {
                int p = page;
                steps.Enqueue(() => {
                    var archive = room.GetComponentInChildren<LabStudyArchive>();
                    Assert(archive.Topic == t && archive.PageIndex == p, "Archive navigation " + t + "/" + p);
                    Capture("20-study-" + t + "-" + p);
                    room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Archive next").Activate();
                });
            }
        }
        float pausedTime = 0;
        steps.Enqueue(() => {
            room.GetComponentInChildren<LabStudyArchive>().ShowTopic(0);
            room.Begin(new QuizOptions { Kind = QuizKind.Reaction, ActivityIds = new[] { "gas-bubbles" } });
            room.Finish();
            room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Replay").Activate();
        });
        steps.Enqueue(() => {
            var effect = room.GetComponentInChildren<QuizReactionEffect>();
            Assert(effect.ElapsedSeconds > 0, "Reaction animation advances");
            room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Pause replay").Activate();
            pausedTime = effect.ElapsedSeconds;
        });
        steps.Enqueue(() => {
            var effect = room.GetComponentInChildren<QuizReactionEffect>();
            Assert(effect.Paused && effect.ElapsedSeconds == pausedTime, "Replay pause freezes the simulation");
            Assert(effect.GetComponentsInChildren<Light>().Length == 0, "Reaction effect adds no lights");
            room.GetComponentsInChildren<QuizAction>().Single(a => a.name == "Restart replay").Activate();
            Assert(!effect.Paused && effect.ElapsedSeconds == 0, "Restart resets time and resumes playback");
            room.ShowMenu();
        });
    }

    static void VerifyReactionModel(string asset, Vector3 expectedSize, float tolerance)
    {
        var instance = room.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "Blender " + asset);
        Assert(instance != null, asset + " uses the imported Blender mesh");
        var renderers = instance.GetComponentsInChildren<Renderer>();
        var bounds = renderers[0].bounds;
        foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
        var size = bounds.size / instance.lossyScale.x;
        Assert(Vector3.Distance(size, expectedSize) < tolerance, asset + " has the correct upright metre-scale bounds: " + size);
        Assert(renderers.SelectMany(r => r.sharedMaterials).All(m => m != null && m.shader != null && !m.IsKeywordEnabled("_EMISSION")),
            asset + " materials have no HDR emission");
    }

    static void Place(string tokenId, string slot, string questionId = null)
    {
        var token = room.Tokens.FirstOrDefault(t => !t.IsPlaced && t.TokenId == tokenId);
        for (int i = 0; token == null && i < 20; i++)
        {
            var next = room.GetComponentsInChildren<QuizAction>().FirstOrDefault(a => a.name == "Tray next");
            if (next == null) break;
            next.Activate(); token = room.Tokens.FirstOrDefault(t => !t.IsPlaced && t.TokenId == tokenId);
        }
        if (token == null) throw new Exception("Token is not accessible in the palette: " + tokenId);
        if (slot == "ingredients")
        {
            var tank = token.GetComponent<QuizPourTank>();
            var beaker = room.GetComponentInChildren<QuizPourBeaker>();
            Assert(tank != null && beaker != null && tank.BeginDesktopHold(), "Hold reagent tank " + tokenId);
            tank.transform.rotation = Quaternion.Euler(0, 0, 100);
            tank.transform.position += beaker.Mouth + Vector3.up * .2f - tank.SpoutPosition;
            Physics.SyncTransforms();
            tank.SendMessage("Update");
            tank.EndDesktopHold();
            Assert(room.Session.GetAnswer(token.SourceQuestion).Placements.Any(p => p.TokenId == tokenId), "Pour " + tokenId + " into beaker");
            return;
        }
        room.SelectToken(token);
        var target = room.Targets.First(t => t.SlotId == slot && (questionId == null || t.QuestionId == questionId) && (!t.Physical || !room.IsOccupied(t)));
        Assert(room.PlaceSelected(target), "Place " + tokenId + " in " + slot);
    }

    static void QuizView() => View(new Vector3(26, 2.5f, -4.2f), new Vector3(26, 3.25f, 6));
    static void View(Vector3 position, Vector3 target) { camera.transform.position = position; camera.transform.LookAt(target); }
    static void Assert(bool passed, string message)
    { if (!passed) throw new Exception(message); checks.Add("PASS " + message); }

    static void Capture(string name)
    {
        foreach (var info in UnityEngine.Object.FindObjectsByType<TextMeshPro>(FindObjectsSortMode.None).Where(t => t.name == "InfoText"))
        {
            info.ForceMeshUpdate();
            if (info.isTextOverflowing || !info.text.Contains("Neutral electrons:"))
                throw new Exception("Element study information is missing or clipped: " + info.text);
        }
        foreach (var text in room.GetComponentsInChildren<TextMeshPro>())
        {
            text.ForceMeshUpdate();
            if (text.isTextOverflowing) throw new Exception("Text does not fit: " + text.text + " at " + text.name);
        }
        var target = RenderTexture.GetTemporary(1600, 900, 24, RenderTextureFormat.ARGB32);
        var oldTarget = camera.targetTexture;
        var oldActive = RenderTexture.active;
        var image = new Texture2D(1600, 900, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target; LabMaterialPreview.RenderCamera(camera); RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); image.Apply();
            File.WriteAllBytes(Path.Combine(Output, name + ".png"), image.EncodeToPNG());
            var pixels = image.GetPixels32();
            int white = pixels.Count(p => p.r > 249 && p.g > 249 && p.b > 249);
            int distinct = pixels.Where((p, i) => i % 97 == 0).Select(p => p.r + p.g * 256 + p.b * 65536).Distinct().Count();
            Assert(white < pixels.Length * .15f, name + " has no broad clipped-white region");
            Assert(distinct > 100, name + " is nonblank");
        }
        finally
        {
            camera.targetTexture = oldTarget; RenderTexture.active = oldActive;
            RenderTexture.ReleaseTemporary(target); UnityEngine.Object.Destroy(image);
        }
    }

    static void End(bool success)
    {
        stopping = true; SessionState.SetBool(Key, false);
        SessionState.SetInt(LabInputMode.EditorPreferenceKey, SessionState.GetInt(Key + ".PreviousMode", 0));
        File.WriteAllLines(Path.Combine(Output, "results.txt"), new[] { success ? "PASS" : "FAIL" }.Concat(checks));
        Debug.Log("QUIZ_INTEGRATION_VERIFICATION_" + (success ? "PASS" : "FAIL") + " " + checks.Count + " checks");
        EditorApplication.ExitPlaymode();
    }
}
