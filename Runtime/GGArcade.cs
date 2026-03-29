using UnityEngine;
using System;

public class GGArcade : MonoBehaviour
{
    public static GGArcade Instance { get; private set; }

    public GGArcadeAds Ads { get; private set; }
    public GGArcadeCloud Cloud { get; private set; }
    public GGArcadePlayer Player { get; private set; }

    // Events (same as Godot signals)
    public static event Action<bool> OnRewardedAdCompleted;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Ads = new GGArcadeAds();
        Cloud = new GGArcadeCloud();
        Player = new GGArcadePlayer();
    }

    private void Start()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            GGArcadeBridge.Init();
    }
}