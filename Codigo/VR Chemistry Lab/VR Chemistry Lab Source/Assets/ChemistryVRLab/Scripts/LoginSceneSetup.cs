using System;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;
using UnityEngine.XR.Management;

[DefaultExecutionOrder(-10000)]
public sealed class LoginSceneSetup : MonoBehaviour
{
    public enum LoginViewMode { Automatic, Headset, Desktop }

    public Transform RigPrefab;
    [Tooltip("Automatic detecta las gafas. Usa Headset o Desktop para forzar un modo al probar.")]
    public LoginViewMode Mode = LoginViewMode.Automatic;

    void Awake()
    {
        var login = UnityEngine.Object.FindAnyObjectByType<UILoginManager>();
        if (login == null) throw new Exception("Login manager missing.");
        var canvas = login.inputFieldID.GetComponentInParent<Canvas>();
        Camera viewCamera = Camera.main;
        bool headset = Mode == LoginViewMode.Headset || (Mode == LoginViewMode.Automatic && HeadsetPresent());
        Debug.Log("Login view mode: " + (headset ? "Headset (XR rig)" : "Desktop (mouse)"));
        if (headset)
        {
            if (RigPrefab == null) { Debug.LogError("Login XR rig prefab is missing."); return; }
            if (FindAnyObjectByType<XRInteractionManager>() == null)
                new GameObject("Login Interaction Manager").AddComponent<XRInteractionManager>();
            var rig = Instantiate(RigPrefab.gameObject);
            rig.name = "Login XR Rig";
            rig.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var origin = rig.GetComponent<XROrigin>();
            origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;
            origin.CameraYOffset = 1.65f;
            viewCamera = origin.Camera;
            foreach (var node in rig.GetComponentsInChildren<Transform>(true))
                if (node.name == "Locomotion") node.gameObject.SetActive(false);
            foreach (var camera in FindObjectsByType<Camera>())
                if (camera != viewCamera) camera.gameObject.SetActive(false);
        }
        else
        {
            viewCamera.transform.SetPositionAndRotation(new Vector3(0, 1.65f, 0), Quaternion.identity);
            viewCamera.fieldOfView = 70;
        }
        viewCamera.nearClipPlane = .03f;
        viewCamera.allowHDR = false;
        viewCamera.clearFlags = CameraClearFlags.SolidColor;
        viewCamera.backgroundColor = new Color(.025f, .045f, .052f);
        viewCamera.tag = "MainCamera";
        var events = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
        foreach (var module in events.GetComponents<BaseInputModule>()) { module.enabled = false; Destroy(module); }
        events.gameObject.AddComponent<XRUIInputModule>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = viewCamera;
        canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        var rect = (RectTransform)canvas.transform;
        rect.pivot = new Vector2(.5f, .5f);
        rect.sizeDelta = new Vector2(980, 960);
        rect.position = new Vector3(0, 1.65f, 1.8f);
        rect.rotation = Quaternion.identity;
        rect.localScale = Vector3.one * .0018f;
        if (canvas.GetComponent<TrackedDeviceGraphicRaycaster>() == null) canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();
        var background = canvas.GetComponent<Image>() ?? canvas.gameObject.AddComponent<Image>();
        background.color = Ink;
        background.raycastTarget = false;
        // Architectural lines and restrained teal accents match the lab's quiz stations.
        Surface(canvas.transform, "Top rail", 0, 478, 980, 4, Teal);
        Surface(canvas.transform, "Bottom rail", 0, -478, 980, 2, Border);
        Surface(canvas.transform, "Left rail", -489, 0, 2, 960, Border);
        Surface(canvas.transform, "Right rail", 489, 0, 2, 960, Border);
        Surface(canvas.transform, "Header divider", 0, 295, 860, 2, Border);
        Surface(canvas.transform, "Element tile", -370, 383, 120, 120, Panel);
        Surface(canvas.transform, "Element accent", -429, 383, 3, 120, Teal);
        Text(canvas.transform, "Element number", "01", -400, 423, 44, 22, 17, Teal);
        Text(canvas.transform, "Element symbol", "H", -370, 382, 100, 66, 58, White);
        Text(canvas.transform, "Element name", "HYDROGEN", -370, 340, 110, 20, 12, Muted);
        Text(canvas.transform, "Eyebrow", "CHEMISTRY / VIRTUAL LABORATORY", 64, 428, 660, 30, 18, Teal, TextAlignmentOptions.Left);
        Text(canvas.transform, "Login title", "Enter the lab.", 64, 380, 660, 70, 52, White, TextAlignmentOptions.Left);
        Text(canvas.transform, "Subtitle", "Explore elements. Build formulas. Discover reactions.", 64, 330, 660, 30, 19, Muted, TextAlignmentOptions.Left);
        Text(canvas.transform, "ID label", "STUDENT ID", 0, 267, 820, 28, 19, Muted, TextAlignmentOptions.Left);
        Place(login.inputFieldID.GetComponent<RectTransform>(), 0, 215, 820, 70);
        login.inputFieldID.text = "";
        StyleInput(login.inputFieldID, "Your student ID", 30);
        var server = login.serverAddress;
        if (server == null) server = UnityEngine.Object.Instantiate(login.inputFieldID, canvas.transform);
        server.name = "Server Address";
        server.text = "http://localhost:8080";
        Place(server.GetComponent<RectTransform>(), 0, 99, 820, 60);
        StyleInput(server, "http://computer-ip:8080", 25);
        login.serverAddress = server;
        Text(canvas.transform, "Server label", "LAB SERVER", -190, 146, 440, 26, 18, Muted, TextAlignmentOptions.Left);
        Text(canvas.transform, "Server hint", "Use your computer's network address", 170, 146, 480, 26, 16, Muted, TextAlignmentOptions.Right);
        Place(login.textoMensaje.rectTransform, 0, 25, 820, 65);
        login.textoMensaje.fontSize = 21;
        login.textoMensaje.alignment = TextAlignmentOptions.Center;
        login.textoMensaje.raycastTarget = false;
        login.textoMensaje.enableAutoSizing = true;
        login.textoMensaje.fontSizeMin = 17; login.textoMensaje.fontSizeMax = 21;
        Surface(canvas.transform, "Keyboard divider", 0, -20, 860, 1, Border);
        Place(login.botonLogin.GetComponent<RectTransform>(), 0, -405, 820, 68);
        StyleButton(login.botonLogin, true);
        login.botonLogin.GetComponentInChildren<TMP_Text>().text = "ENTER LAB  >";
        Text(canvas.transform, "Footer", "SELECT A FIELD  /  TYPE WITH THE KEYS BELOW", 0, -455, 840, 24, 15, Muted);
        var panel = canvas.GetComponent<LoginXRPanel>() ?? canvas.gameObject.AddComponent<LoginXRPanel>();
        panel.ViewCamera = viewCamera; panel.Login = login; panel.ServerInput = server;
        if (panel.KeyTemplate == null)
        {
            panel.KeyTemplate = UnityEngine.Object.Instantiate(login.botonLogin, canvas.transform);
            panel.KeyTemplate.name = "Keyboard key template";
            StyleButton(panel.KeyTemplate, false);
            panel.KeyTemplate.gameObject.SetActive(false);
        }
    }

    // La Login es la primera escena: en Awake las gafas todavia no reportan isDeviceActive,
    // pero el loader de OpenXR ya esta activo. Por eso tambien revisamos el loader.
    static bool HeadsetPresent()
    {
        if (Application.platform == RuntimePlatform.Android) return true;
        if (UnityEngine.XR.XRSettings.isDeviceActive) return true;
        var manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
        var loader = manager != null ? manager.activeLoader : null;
        return loader != null && !loader.GetType().Name.Contains("Simulation");
    }

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y); rect.sizeDelta = new Vector2(width, height);
        rect.localScale = Vector3.one;
    }

    static readonly Color Ink = new Color(.065f, .085f, .10f);
    static readonly Color Panel = new Color(.14f, .19f, .21f);
    static readonly Color Teal = new Color(.15f, .76f, .78f);
    static readonly Color White = new Color(.90f, .95f, .95f);
    static readonly Color Muted = new Color(.60f, .72f, .74f);
    static readonly Color Border = new Color(.24f, .34f, .37f);

    static void StyleInput(TMP_InputField input, string placeholder, int size)
    {
        var image = input.GetComponent<Image>();
        image.sprite = null; image.color = Color.white;
        input.targetGraphic = image;
        input.transition = Selectable.Transition.ColorTint;
        input.colors = Colors(Panel, new Color(.19f, .29f, .32f), new Color(.20f, .36f, .38f));
        input.textComponent.color = White;
        input.textComponent.fontSize = size;
        input.textComponent.fontStyle = FontStyles.Normal;
        input.textComponent.alignment = TextAlignmentOptions.MidlineLeft;
        var hint = (TMP_Text)input.placeholder;
        hint.text = placeholder; hint.color = Muted;
        hint.fontSize = size; hint.fontStyle = FontStyles.Normal;
        input.customCaretColor = true; input.caretColor = Teal;
        input.selectionColor = new Color(.15f, .76f, .78f, .35f);
        var viewport = input.textViewport;
        viewport.anchorMin = Vector2.zero; viewport.anchorMax = Vector2.one;
        viewport.offsetMin = new Vector2(20, 8); viewport.offsetMax = new Vector2(-20, -8);
    }

    public static void StyleButton(Button button, bool primary)
    {
        var image = button.GetComponent<Image>();
        image.sprite = null; image.color = Color.white;
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = primary ? Colors(Teal, new Color(.35f, .90f, .90f), new Color(.12f, .60f, .63f)) :
            Colors(Panel, new Color(.23f, .40f, .43f), new Color(.15f, .60f, .63f));
        var label = button.GetComponentInChildren<TMP_Text>(true);
        label.color = primary ? Ink : White;
        label.fontStyle = primary ? FontStyles.Bold : FontStyles.Normal;
        label.fontSize = primary ? 25 : 24;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.rectTransform.anchorMin = Vector2.zero; label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(4, 2); label.rectTransform.offsetMax = new Vector2(-4, -2);
    }

    static ColorBlock Colors(Color normal, Color hover, Color pressed)
    {
        var colors = ColorBlock.defaultColorBlock;
        colors.normalColor = normal; colors.highlightedColor = hover;
        colors.selectedColor = hover; colors.pressedColor = pressed;
        colors.disabledColor = new Color(.18f, .23f, .25f);
        colors.colorMultiplier = 1; colors.fadeDuration = .12f;
        return colors;
    }

    static void Surface(Transform parent, string name, float x, float y, float width, float height, Color color)
    {
        var image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color; image.raycastTarget = false;
        Place(image.rectTransform, x, y, width, height);
        image.transform.SetAsFirstSibling();
    }

    static void Text(Transform parent, string name, string value, float x, float y, float width, float height,
        int size, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var label = new GameObject(name, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        label.transform.SetParent(parent, false);
        label.text = value; label.fontSize = size; label.color = color;
        label.alignment = alignment; label.raycastTarget = false;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        Place(label.rectTransform, x, y, width, height);
    }
}
