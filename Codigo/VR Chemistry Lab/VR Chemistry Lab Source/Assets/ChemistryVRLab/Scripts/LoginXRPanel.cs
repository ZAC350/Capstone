using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class LoginXRPanel : MonoBehaviour
{
    public Camera ViewCamera;
    public UILoginManager Login;
    public TMP_InputField ServerInput;
    public Button KeyTemplate;
    const float MinPanelHeight = 1.3f; // centro del panel, en metros sobre el piso
    TMP_InputField activeInput;
    bool lowerCase;

    IEnumerator Start()
    {
        ServerInput.text = LabApiSettings.BaseUrl;
        activeInput = Login.inputFieldID;
        Login.inputFieldID.onSelect.AddListener(_ => activeInput = Login.inputFieldID);
        ServerInput.onSelect.AddListener(_ => activeInput = ServerInput);
        Login.inputFieldID.shouldHideSoftKeyboard = true;
        ServerInput.shouldHideSoftKeyboard = true;
        string[] rows = { "1234567890", "QWERTYUIOP", "ASDFGHJKL", "ZXCVBNM", ".:/-_" };
        for (int row = 0; row < rows.Length; row++)
            for (int col = 0; col < rows[row].Length; col++)
            {
                string key = rows[row][col].ToString();
                AddKey(key, (col - (rows[row].Length - 1) * .5f) * 79, -60 - row * 54,
                    () => { if (activeInput.interactable) activeInput.text += lowerCase ? key.ToLowerInvariant() : key; });
            }
        AddKey("a / A", -280, -335, () => lowerCase = !lowerCase, 240);
        AddKey("Delete", 0, -335, () => {
            if (activeInput.interactable && activeInput.text.Length > 0)
                activeInput.text = activeInput.text.Substring(0, activeInput.text.Length - 1);
        }, 240);
        AddKey("Clear", 280, -335, () => { if (activeInput.interactable) activeInput.text = ""; }, 240);
        KeyTemplate.gameObject.SetActive(false);
        // Wait for the tracked camera's initial pose before placing the panel in front of the user.
        yield return null;
        yield return new WaitForSeconds(.5f);
        if (ViewCamera != null)
        {
            Vector3 forward = Vector3.ProjectOnPlane(ViewCamera.transform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .1f) forward = Vector3.forward;
            // El panel mide ~1.7 m de alto. Si la camara reporta una altura baja (sentada, o el piso
            // del Guardian mal calibrado), el panel quedaba enterrado en el piso. Le ponemos una altura minima.
            Vector3 position = ViewCamera.transform.position + forward * 1.8f;
            position.y = Mathf.Max(position.y, MinPanelHeight);
            transform.position = position;
            transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
            new GameObject("Login / Arrival Bay").AddComponent<LoginLabEnvironment>().Build(transform);
        }
    }

    void AddKey(string label, float x, float y, UnityEngine.Events.UnityAction action, float width = 72)
    {
        var button = Instantiate(KeyTemplate, transform);
        button.name = "Key " + label;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(action);
        var rect = (RectTransform)button.transform;
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, 49);
        button.GetComponentInChildren<TMP_Text>().text = label;
        button.gameObject.SetActive(true);
    }
}