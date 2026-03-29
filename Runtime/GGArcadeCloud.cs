public class GGArcadeCloud
{
    public void SaveData(string key, object data)
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            GGArcadeBridge.SaveData(key, JsonUtility.ToJson(data));
    }

    public void LoadData(string key) // triggers event below
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            GGArcadeBridge.LoadData(key);
    }
}

// Optional: Add this event to GGArcade.cs if you want
// public static event Action<string, string> OnDataLoaded;