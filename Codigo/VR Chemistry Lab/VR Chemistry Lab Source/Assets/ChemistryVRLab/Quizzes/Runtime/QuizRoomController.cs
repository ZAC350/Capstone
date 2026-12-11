using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ChemistryVRLab.Quizzes
{
    public sealed partial class QuizRoomController : MonoBehaviour
    {
        QuizSession session;
        QuizOptions lastOptions;
        GameObject content;
        QuizToken selected;
        readonly List<QuizToken> tokens = new List<QuizToken>();
        readonly List<QuizDropTarget> targets = new List<QuizDropTarget>();
        int questionIndex;
        int palettePage;
        int assemblyPage;
        TextMeshPro selectionText;
        ElementSpec[] catalog;
        bool refreshPending;

        public QuizResult LastResult { get; private set; }
        public string LastResultJson => LastResult == null ? string.Empty : JsonUtility.ToJson(LastResult, true);
        public QuizSession Session => session;
        public bool IsAttemptOpen => session != null && !session.IsFinished;
        public IReadOnlyList<QuizToken> Tokens => tokens;
        public IReadOnlyList<QuizDropTarget> Targets => targets;
        public event Action<QuizResult> Completed;

        // --- URLS DE LA API ---
        private string configApiUrl = "http://localhost:8080/api/getQuizConfig?id=";
        private string saveApiUrl = "http://localhost:8080/api/saveGrade";
        private string listApiUrl = "http://localhost:8080/api/getQuizzesByType?kind=";

        void Start()
        {
            if (GetComponentInChildren<LabStudyArchive>() == null)
            {
                var archive = QuizVisuals.Root(transform, "Main lab study archive", new Vector3(-16, 0, -5));
                archive.AddComponent<LabStudyArchive>();
            }
            if (content == null) ShowMenu();
        }

        void LateUpdate()
        {
            if (refreshPending && !AnyTokenHeld()) { refreshPending = false; RenderActivity(); }
        }

        bool AnyTokenHeld() => tokens.Any(t => t != null && (t.GetComponent<XRGrabInteractable>().isSelected ||
            (t.TryGetComponent<QuizPourTank>(out var tank) && tank.DesktopHeld)));

        void ClearView(string name)
        {
            pourBeaker = null;
            refreshPending = false;
            selected = null;
            tokens.Clear(); targets.Clear();
            if (content != null) { content.SetActive(false); Destroy(content); }
            content = QuizVisuals.Root(transform, name);
            selectionText = null;
        }

        void Heading(string title, string sub = "")
        {
            var heading = QuizVisuals.Text(content.transform, "Heading", title, new Vector3(0, 5.65f, 6), new Vector2(15, .65f), 4.6f);
            heading.richText = false;
            heading.fontSizeMin = .8f;
            QuizVisuals.Text(content.transform, "Subheading", sub, new Vector3(0, 5.05f, 5.98f), new Vector2(14, .38f), 2.4f, QuizVisuals.Teal);
        }

        void Button(string id, string label, float x, float y, float width, Action action, Color? color = null)
        {
            QuizVisuals.Button(content.transform, id, label, new Vector3(x, y, 5.75f), new Vector2(width, .58f), action, color);
        }

        public void ShowMenu()
        {
            session = null;
            ClearView("Quiz selection");
            Heading("QUIZ LAB", "ASSESSMENT WING  /  04 ACTIVITIES");
            string[] names = { "01  Reaction experiments", "02  Periodic table", "03  Build a formula", "04  Electron shells" };
            for (int i = 0; i < 4; i++)
            {
                var kind = (QuizKind)i;
                QuizVisuals.Button(content.transform, "Mode " + kind, names[i],
                    new Vector3(i % 2 == 0 ? -3.65f : 3.65f, 3.65f - i / 2 * 1.45f, 5.8f),
                    new Vector2(6.7f, 1.05f), () => ShowOptions(kind), font: 3.5f);
            }
        }

        public void ShowOptions(QuizKind kind)
        {
            ClearView("Quiz options");
            Heading(kind == QuizKind.PeriodicTable ? "PERIODIC TABLE" : kind == QuizKind.Formula ? "FORMULA BUILDER" :
                kind == QuizKind.Reaction ? "REACTION EXPERIMENTS" : "ELECTRON SHELLS", "SELECT AN ASSIGNMENT");

            Button("Back", "Back", -6.5f, .6f, 2, ShowMenu);

            // --- BOTON PARA CARGAR LA LISTA DE QUIZZES DESDE LA BASE DE DATOS ---
            Button("LoadDB", "Load Teacher's Quizzes", 0, 4.25f, 6,
                () => StartCoroutine(LoadQuizListFromDatabase(kind)));

            // Botones por defecto (opcionales)
            if (kind == QuizKind.PeriodicTable)
            {
                Button("Full table", "Full table / 118 elements", -3.7f, 3.5f, 6.5f, () => Begin(new QuizOptions { Kind = kind }));
                Button("Random ten", "Random / 10 elements", 3.7f, 3.5f, 6.5f, () => Begin(new QuizOptions
                {
                    Kind = kind,
                    TableScope = TableScope.RandomSubset,
                    QuestionCount = 10,
                    Seed = Environment.TickCount
                }));
            }
            else
            {
                Button("All", kind == QuizKind.ElectronShells ? "All 20 atoms" : "Complete set", 0, 3.5f, 6,
                    () => Begin(new QuizOptions { Kind = kind }));
            }
        }

        void ShowGroups()
        {
            ClearView("Table groups"); Heading("PERIODIC TABLE", "SELECT A GROUP");
            var groups = GetCatalog().Select(e => e.Category).Distinct().ToArray();
            for (int i = 0; i < groups.Length; i++)
            {
                string category = groups[i];
                var value = (ElementCategory)Enum.Parse(typeof(ElementCategory), category);
                Button(category, ChemistryElementLibrary.GetCategoryLabel(value), (i % 3 - 1) * 4.8f, 4 - i / 3 * .8f, 4.4f,
                    () => Begin(new QuizOptions
                    {
                        Kind = QuizKind.PeriodicTable,
                        TableScope = TableScope.Categories,
                        Categories = new[] { category }
                    }), Color.Lerp(QuizVisuals.Panel, ChemistryElementLibrary.GetCategoryColor(value), .22f));
            }
            Button("Back", "Back", -6.5f, .6f, 2, () => ShowOptions(QuizKind.PeriodicTable));
        }

        ElementSpec[] GetCatalog() => catalog ?? (catalog = ExistingElementCatalog.Read());

        public void Begin(QuizOptions options)
        {
            var next = QuizFactory.Create(options, GetCatalog());
            lastOptions = JsonUtility.FromJson<QuizOptions>(JsonUtility.ToJson(options));
            session = next; LastResult = null; questionIndex = 0; palettePage = 0; assemblyPage = 0;
            socketPositions.Clear();
            pours.Clear();
            RenderActivity();
        }

        public void RenderActivity()
        {
            if (!IsAttemptOpen) return;
            if (AnyTokenHeld()) { refreshPending = true; return; }
            ClearView("Active quiz");
            var q = session.Questions[questionIndex];
            bool table = q.Kind == QuizKind.PeriodicTable;
            Heading(table ? "PERIODIC TABLE" : q.Prompt,
                table ? session.AnsweredCount + " / " + session.Questions.Count + " PLACED" :
                (questionIndex + 1) + " / " + session.Questions.Count + "   |   " + KindLabel(q.Kind));
            if (table) DrawPhysicalTable();
            else if (q.Kind == QuizKind.Formula) DrawAssemblyBench(q);
            else if (q.Kind == QuizKind.ElectronShells) DrawSpatialAtom(q);
            else DrawReactionBench(q);
            if (table || q.Kind == QuizKind.Formula) DrawPhysicalTray(q);
            else DrawEquipmentTray(q);
            DrawStationControls(table);
        }

        static string KindLabel(QuizKind kind) => kind == QuizKind.Formula ? "FORMULA BUILDER" :
            kind == QuizKind.Reaction ? "TARGET REACTION" : "ELECTRON SHELLS";

        public void SelectToken(QuizToken token)
        {
            if (!IsAttemptOpen || token == null) return;
            if (selected != null) selected.Highlight(false);
            selected = token; selected.Highlight(true);
            if (selectionText != null) selectionText.text = ActivityCatalog.TokenLabels.TryGetValue(token.TokenId, out var label) ? label : token.TokenId;
        }

        public bool PlaceSelected(QuizDropTarget target)
        {
            if (!IsAttemptOpen || selected == null || target == null) return false;
            if (target.Owner != this || !targets.Contains(target) || !tokens.Contains(selected)) return false;
            var token = selected;
            if (target.Physical && IsOccupied(target, token.InstanceId)) return false;
            var question = session.Questions.First(q => q.Id == target.QuestionId);
            if (question.Kind == QuizKind.Reaction && (target.SlotId != "ingredients" || !token.TokenId.StartsWith("reagent:", StringComparison.Ordinal))) return false;
            var targetAnswer = session.GetAnswer(target.QuestionId);
            var placements = targetAnswer.Placements.Where(p => p.InstanceId != token.InstanceId).ToList();
            if (target.SlotId == "cell")
                placements.RemoveAll(p => p.SlotId == target.SlotId);
            int max = question.Kind == QuizKind.Reaction ? 8 : question.PlacementCapacity;
            if (placements.Count >= max) return false;
            if (token.IsPlaced && token.SourceQuestion != target.QuestionId)
            {
                var old = session.GetAnswer(token.SourceQuestion);
                old.Placements = old.Placements.Where(p => p.InstanceId != token.InstanceId).ToArray(); session.Submit(old);
            }
            placements.Add(new TokenPlacement { InstanceId = token.InstanceId, TokenId = token.TokenId, SlotId = target.SlotId });
            targetAnswer.Placements = placements.ToArray(); session.Submit(targetAnswer);
            token.SourceQuestion = target.QuestionId; token.IsPlaced = true;
            if (target.Physical)
            {
                if (target.PlacementIndex >= 0) socketPositions[token.InstanceId] = target.PlacementIndex;
                token.transform.position = target.SnapPosition;
                token.transform.localRotation = Quaternion.identity;
                token.Home = token.transform.localPosition;
            }
            RenderActivity(); return true;
        }

        public bool DropNearest(QuizToken token)
        {
            if (token == null || !IsAttemptOpen) return false;
            var physical = targets.Where(t => t.Physical)
                .OrderBy(t => Vector3.Distance(t.SnapPosition, token.transform.position)).FirstOrDefault();
            if (physical != null)
            {
                if (Vector3.Distance(physical.SnapPosition, token.transform.position) > physical.SnapRadius) return false;
                SelectToken(token); return PlaceSelected(physical);
            }
            var nearby = targets.SelectMany(t => t.GetComponents<Collider>().Select(c => new {
                Target = t,
                Distance = Vector3.Distance(c.ClosestPoint(token.transform.position), token.transform.position)
            }))
                .OrderBy(x => x.Distance).FirstOrDefault();
            if (nearby == null || nearby.Distance > .3f) return false;
            SelectToken(token); return PlaceSelected(nearby.Target);
        }

        public void RemoveSelected()
        {
            if (!IsAttemptOpen || selected == null || !selected.IsPlaced) return;
            var answer = session.GetAnswer(selected.SourceQuestion);
            socketPositions.Remove(selected.InstanceId);
            answer.Placements = answer.Placements.Where(p => p.InstanceId != selected.InstanceId).ToArray();
            session.Submit(answer); RenderActivity();
        }

        public void ChangeQuestion(int delta)
        {
            if (!IsAttemptOpen) return;
            questionIndex = (questionIndex + delta + session.Questions.Count) % session.Questions.Count;
            palettePage = 0; assemblyPage = 0; RenderActivity();
        }

        void ConfirmExit()
        {
            ClearView("Exit confirmation"); Heading("LEAVE THIS ATTEMPT?", "THIS ATTEMPT WILL BE DISCARDED");
            Button("Continue", "Continue quiz", -3, 3, 5, RenderActivity);
            Button("Discard", "Discard and leave", 3, 3, 5, ShowMenu);
        }

        void ConfirmFinish()
        {
            ClearView("Finish confirmation"); Heading("FINISH QUIZ?", session.AnsweredCount + " / " + session.Questions.Count + " ANSWERED");
            Button("Continue", "Continue quiz", -3, 3, 5, RenderActivity);
            Button("Confirm finish", "Finish and see score", 3, 3, 5, () => Finish());
        }

        public QuizResult Finish()
        {
            if (session == null) return null;
            bool notify = !session.IsFinished;
            LastResult = session.Finish();
            ClearView("Final score"); Heading("QUIZ COMPLETE");
            QuizVisuals.Text(content.transform, "Score", LastResult.Earned + " / " + LastResult.Possible,
                new Vector3(0, 3.9f, 5.85f), new Vector2(10, 1.1f), 5f, QuizVisuals.Teal);
            QuizVisuals.Text(content.transform, "Percentage", LastResult.Percent.ToString("0") + "%",
                new Vector3(0, 2.9f, 5.85f), new Vector2(8, .7f), 4.5f);
            Button("Retry", "Retry", -3, 1.8f, 4.5f, () => Begin(lastOptions));
            Button("Menu", "Choose another quiz", 3, 1.8f, 4.5f, ShowMenu);
            if (lastOptions.Kind == QuizKind.Reaction)
                Button("Replay", "View experiment", 0, .7f, 5, ShowReactionReplay);

            if (notify)
            {
                Completed?.Invoke(session.Finish());
                StartCoroutine(EnviarNotaAlServidor(LastResult));
            }
            return LastResult;
        }

        void ShowReactionReplay()
        {
            ClearView("Reaction replay");
            var q = session.Questions[questionIndex];
            var reaction = ActivityCatalog.Reactions.First(r => "reaction-" + r.Id == q.Id);
            Heading(reaction.Title, reaction.Equation);
            DrawReactionBench(q, true);
            DrawReplayControls();
        }

        // ==========================================
        // NUEVAS FUNCIONES PARA CONECTAR CON LA API
        // ==========================================

        // Dropdown: al presionar "Load Teacher's Quizzes" se abre la lista debajo del boton.
        // Presionarlo otra vez la cierra y vuelve a las opciones normales.
        IEnumerator LoadQuizListFromDatabase(QuizKind kind)
        {
            string url = listApiUrl + kind.ToString();
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();

                // Redibujamos la pantalla de opciones con el dropdown abierto
                ClearView("Quiz options");
                Heading(kind == QuizKind.PeriodicTable ? "PERIODIC TABLE" : kind == QuizKind.Formula ? "FORMULA BUILDER" :
                    kind == QuizKind.Reaction ? "REACTION EXPERIMENTS" : "ELECTRON SHELLS", "SELECT AN ASSIGNMENT");
                Button("Back", "Back", -6.5f, .6f, 2, ShowMenu);
                Button("LoadDB", "Teacher's Quizzes  -", 0, 4.25f, 6, () => ShowOptions(kind));

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Button("Error", "Error connecting to server", 0, 3.6f, 6, () => ShowOptions(kind));
                    yield break;
                }

                var response = JsonUtility.FromJson<QuizListResponse>(request.downloadHandler.text);
                if (response == null || !response.success || response.quizzes == null || response.quizzes.Length == 0)
                {
                    Button("NoDB", "No quizzes found", 0, 3.6f, 6, () => ShowOptions(kind));
                    yield break;
                }

                // Una opcion del dropdown por cada quiz que devuelve la API
                for (int i = 0; i < response.quizzes.Length; i++)
                {
                    var quizData = response.quizzes[i];
                    Button("Quiz " + i, quizData.title, 0, 3.6f - i * .65f, 6,
                        () => StartCoroutine(LoadSpecificQuizConfig(quizData.quizId, kind)), QuizVisuals.Panel);
                }
            }
        }

        IEnumerator LoadSpecificQuizConfig(string quizId, QuizKind kind)
        {
            using (UnityWebRequest request = UnityWebRequest.Get(configApiUrl + quizId))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var dbConfig = JsonUtility.FromJson<DBQuizConfig>(request.downloadHandler.text);
                    if (dbConfig.success)
                    {
                        QuizOptions options = new QuizOptions();
                        options.Kind = kind;
                        options.AssignmentId = quizId; // La nota se guardara con el ID de este quiz
                        options.QuestionCount = dbConfig.questionCount;
                        options.Categories = dbConfig.categories ?? Array.Empty<string>();
                        options.Symbols = dbConfig.symbols ?? Array.Empty<string>();
                        options.ActivityIds = dbConfig.activityIds ?? Array.Empty<string>();

                        if (dbConfig.tableScope == "Categories") options.TableScope = TableScope.Categories;
                        else if (dbConfig.tableScope == "Symbols") options.TableScope = TableScope.Symbols;
                        else options.TableScope = TableScope.All;

                        try { Begin(options); }
                        catch (Exception e) { Debug.LogError("No se pudo crear el quiz " + quizId + ": " + e.Message); }
                    }
                    else Debug.LogError("Quiz no encontrado: " + quizId);
                }
                else Debug.LogError("Error al cargar el quiz " + quizId + ": " + request.error);
            }
        }

        IEnumerator EnviarNotaAlServidor(QuizResult result)
        {
            string studentId = PlayerPrefs.GetString("StudentId", "S111");

            // Quiz del profesor: usa su ID. Quiz por defecto ("local"): usa el ID fijo segun el tipo.
            string quizId = result.AssignmentId;
            if (string.IsNullOrEmpty(quizId) || quizId == "local")
            {
                if (result.Kind == QuizKind.Reaction) quizId = "REACCIONES";
                else if (result.Kind == QuizKind.Formula) quizId = "FORMULAS";
                else if (result.Kind == QuizKind.PeriodicTable) quizId = "TABLA";
                else quizId = "ELECTRONES";
            }

            string json = "{\"studentId\":\"" + studentId + "\",\"quizId\":\"" + quizId + "\",\"score\":" + result.Earned + ",\"maxScore\":" + result.Possible + "}";

            using (UnityWebRequest request = new UnityWebRequest(saveApiUrl, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                    Debug.Log("Nota guardada en la DB (" + quizId + "): " + request.downloadHandler.text);
                else
                    Debug.LogError("Error al guardar nota: " + request.error);
            }
        }

        [System.Serializable]
        public class DBQuizConfig
        {
            public bool success;
            public string message;
            public string quizId;
            public string kind;
            public string tableScope;
            public string[] categories;
            public string[] symbols;
            public string[] activityIds;
            public int questionCount;
            public int maxScore;
        }

        [System.Serializable]
        public class QuizListResponse
        {
            public bool success;
            public QuizListItem[] quizzes;
        }

        [System.Serializable]
        public class QuizListItem
        {
            public string quizId;
            public string title;
        }
    }
}