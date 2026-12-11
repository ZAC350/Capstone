using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class LoginRequest { public string studentId; }
[Serializable]
public class LoginResponse
{
    public bool success;
    public string message;
    public string studentId;
    public string studentName;
}

public class APIManager : MonoBehaviour
{
    public void LoginStudent(string id, Action<bool, string> callback) => StartCoroutine(LoginRoutine(id, callback));

    IEnumerator LoginRoutine(string id, Action<bool, string> callback)
    {
        using (var request = new UnityWebRequest(LabApiSettings.Endpoint("login"), "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(new LoginRequest { studentId = id })));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 15;
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            { callback?.Invoke(false, "Cannot reach the server. Check its address, Wi-Fi and that the server is running. " + request.error); yield break; }
            LoginResponse response = null;
            try { response = JsonUtility.FromJson<LoginResponse>(request.downloadHandler.text); }
            catch (Exception exception) { Debug.LogWarning("Invalid login response: " + exception.Message); }
            if (response == null) { callback?.Invoke(false, "The server returned an invalid login response."); yield break; }
            if (!response.success) { callback?.Invoke(false, string.IsNullOrEmpty(response.message) ? "Student ID was not accepted." : response.message); yield break; }
            PlayerPrefs.SetString("StudentId", string.IsNullOrEmpty(response.studentId) ? id : response.studentId);
            PlayerPrefs.SetString("StudentName", response.studentName ?? "");
            callback?.Invoke(true, "Welcome, " + (response.studentName ?? id));
        }
    }
}
