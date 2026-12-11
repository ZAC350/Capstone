using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UILoginManager : MonoBehaviour
{
    public TMP_InputField inputFieldID;
    public TMP_InputField serverAddress;
    public Button botonLogin;
    public TextMeshProUGUI textoMensaje;
    APIManager apiManager;
    bool cargando;

    void Start()
    {
        apiManager = FindAnyObjectByType<APIManager>();
        botonLogin.onClick.AddListener(IntentarLogin);
        MostrarMensaje(apiManager == null ? "Login service is missing." : "Enter your student ID to join the lab.", Color.white);
        botonLogin.interactable = apiManager != null;
    }

    public void IntentarLogin()
    {
        if (cargando || apiManager == null) return;
        string id = inputFieldID.text.Trim();
        if (string.IsNullOrEmpty(id)) { MostrarMensaje("Enter your student ID.", Color.yellow); return; }
        string address = serverAddress != null ? serverAddress.text : LabApiSettings.BaseUrl;
        if (!LabApiSettings.TryConfigure(address, out var error)) { MostrarMensaje(error, Color.yellow); return; }
        SetBusy(true);
        MostrarMensaje("Connecting...", Color.yellow);
        apiManager.LoginStudent(id, (success, message) => {
            if (this == null) return;
            MostrarMensaje(message, success ? Color.green : Color.yellow);
            if (success)
            {
                PlayerPrefs.Save();
                Invoke(nameof(CargarSiguienteEscena), 1.5f);
            }
            else SetBusy(false);
        });
    }

    void SetBusy(bool busy)
    {
        cargando = busy;
        botonLogin.interactable = !busy;
        inputFieldID.interactable = !busy;
        if (serverAddress != null) serverAddress.interactable = !busy;
    }

    void MostrarMensaje(string message, Color color)
    {
        if (textoMensaje != null) { textoMensaje.text = message; textoMensaje.color = color; }
        Debug.Log(message);
    }

    void CargarSiguienteEscena()
    {
        const string scene = "ChemistryVRLab_Expanded";
        if (!Application.CanStreamedLevelBeLoaded(scene))
        { MostrarMensaje("The lab scene is missing from this build.", Color.yellow); SetBusy(false); return; }
        SceneManager.LoadScene(scene);
    }
}
