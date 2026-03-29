using System;

public class GGArcadeAds
{
    public void ShowRewarded()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            GGArcadeBridge.ShowRewardedAd();
        else
            GGArcade.OnRewardedAdCompleted?.Invoke(false);
    }

    public void Show() // interstitial/fullscreen
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            GGArcadeBridge.ShowAd();
    }
}