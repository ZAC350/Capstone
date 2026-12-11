using UnityEngine;

public class PersistentXR : MonoBehaviour
{
    void Awake()
    {
        // Esto le dice a Unity que NO destruya este objeto al cambiar de escena
        DontDestroyOnLoad(this.gameObject);
    }
}
