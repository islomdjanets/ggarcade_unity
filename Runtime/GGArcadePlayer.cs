public class GGArcadePlayer
{
    public string GetId()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            return GGArcadeBridge.GetPlayerId();
        return "unknown_user";
    }
}