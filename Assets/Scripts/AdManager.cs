using System;
using UnityEngine;
using Unity.Services.LevelPlay;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    [Header("LevelPlay Settings")]
    [SerializeField] private string appKey = "2722c7d95";
    [SerializeField] private string interstitialAdUnitId = "YOUR_INTERSTITIAL_AD_UNIT_ID";

    private LevelPlayInterstitialAd interstitialAd;
    private Action onAdClosedCallback;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Bind LevelPlay initialization events
        LevelPlay.OnInitSuccess += OnAdInitSuccess;
        LevelPlay.OnInitFailed += OnAdInitFailed;

        // Initialize LevelPlay SDK
        LevelPlay.Init(appKey);
    }

    private void OnAdInitSuccess(LevelPlayConfiguration config)
    {
        Debug.Log("AdManager: LevelPlay successfully initialized!");
        InitializeInterstitialAd();
    }

    private void OnAdInitFailed(LevelPlayInitError error)
    {
        Debug.LogError("AdManager: LevelPlay initialization failed: " + error.ErrorMessage);
    }

    private void InitializeInterstitialAd()
    {
        if (string.IsNullOrEmpty(interstitialAdUnitId) || interstitialAdUnitId == "YOUR_INTERSTITIAL_AD_UNIT_ID")
        {
            Debug.LogWarning("AdManager: Interstitial Ad Unit ID is not set or invalid!");
            return;
        }

        // Create the interstitial ad object
        interstitialAd = new LevelPlayInterstitialAd(interstitialAdUnitId);

        // Register to Interstitial Events
        interstitialAd.OnAdLoaded += OnAdLoaded;
        interstitialAd.OnAdLoadFailed += OnAdLoadFailed;
        interstitialAd.OnAdDisplayed += OnAdDisplayed;
        interstitialAd.OnAdDisplayFailed += OnAdDisplayFailed;
        interstitialAd.OnAdClosed += OnAdClosed;

        // Initial Load
        LoadInterstitialAd();
    }

    public void LoadInterstitialAd()
    {
        if (interstitialAd != null)
        {
            Debug.Log("AdManager: Loading Interstitial Ad...");
            interstitialAd.LoadAd();
        }
    }

    public void ShowInterstitialAd(Action onClosedCallback)
    {
        if (interstitialAd != null && interstitialAd.IsAdReady())
        {
            onAdClosedCallback = onClosedCallback;
            Debug.Log("AdManager: Showing Interstitial Ad...");
            interstitialAd.ShowAd();
        }
        else
        {
            Debug.LogWarning("AdManager: Interstitial Ad is not ready or not initialized! Executing callback immediately.");
            onClosedCallback?.Invoke();
            // Try to load again for next time
            LoadInterstitialAd();
        }
    }

    // --- Interstitial Callbacks ---

    private void OnAdLoaded(LevelPlayAdInfo adInfo)
    {
        Debug.Log("AdManager: Interstitial Ad Loaded successfully.");
    }

    private void OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogWarning($"AdManager: Interstitial Ad Load Failed: {error.ErrorMessage}");
    }

    private void OnAdDisplayed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("AdManager: Interstitial Ad Displayed.");
    }

    private void OnAdDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogError($"AdManager: Interstitial Ad Display Failed: {error.ErrorMessage}");
        TriggerAdClosedCallback();
    }

    private void OnAdClosed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("AdManager: Interstitial Ad Closed.");
        TriggerAdClosedCallback();
        // Load the next ad for future use
        LoadInterstitialAd();
    }

    private void TriggerAdClosedCallback()
    {
        if (onAdClosedCallback != null)
        {
            var callback = onAdClosedCallback;
            onAdClosedCallback = null;
            callback.Invoke();
        }
    }

    private void OnDestroy()
    {
        // Unbind LevelPlay initialization events to prevent memory leaks
        LevelPlay.OnInitSuccess -= OnAdInitSuccess;
        LevelPlay.OnInitFailed -= OnAdInitFailed;

        // Unsubscribe from ad events if initialized
        if (interstitialAd != null)
        {
            interstitialAd.OnAdLoaded -= OnAdLoaded;
            interstitialAd.OnAdLoadFailed -= OnAdLoadFailed;
            interstitialAd.OnAdDisplayed -= OnAdDisplayed;
            interstitialAd.OnAdDisplayFailed -= OnAdDisplayFailed;
            interstitialAd.OnAdClosed -= OnAdClosed;
        }
    }
}