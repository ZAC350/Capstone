using System;
using UnityEngine;

public static class LabApiSettings
{
    public const string PreferenceKey = "ChemistryVRLab.ApiBaseUrl";
    public static string BaseUrl => PlayerPrefs.GetString(PreferenceKey, "http://localhost:8080").TrimEnd('/');
    public static string Endpoint(string path) => BaseUrl + "/api/" + path;

    public static bool TryConfigure(string value, out string error)
    {
        error = null;
        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != "http" && uri.Scheme != "https") || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
        { error = "Enter the server address, e.g. http://192.168.1.10:8080"; return false; }
        if (Application.platform == RuntimePlatform.Android && uri.IsLoopback)
        { error = "Use your computer's network IP, not localhost, on the headset."; return false; }
        PlayerPrefs.SetString(PreferenceKey, value.Trim().TrimEnd('/'));
        PlayerPrefs.Save();
        return true;
    }
}
