using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UISetting : UIDialog
{
    public enum SettingType
    {
        Setting,
        Pause
    }
    public SettingType settingType;

    [Header("Buttons")]
    public Button btnContinue;
    public Button btnQuit;
    public Button btnSound;
    public Button btnMusic;
    public Button btnShock;
    public Button btnNotification;
    public Button btnRemoveAds;
    public Button btnRestorePurchase;
    public Button btnTerm;
    public Button btnPolicy;

    [Header("Icons")]
    public GameObject soundOn;
    public GameObject soundOff;
    public GameObject musicOn;
    public GameObject musicOff;
    public GameObject shockOn;
    public GameObject shockOff;
    public GameObject notificationOn;
    public GameObject notificationOff;
    public Text txtTitle;

    [Header("打开设置时的插屏广告")]
    [Tooltip("界面弹出后延迟多久再弹插屏（秒），留一点时间让玩家看到设置界面")]
    [SerializeField] private float interstitialDelay = 0.35f;
    [Tooltip("客户端节流：两次插屏至少间隔多少秒（抖音平台本身限制 30 秒，留 5 秒余量避免刚好被拒）")]
    [SerializeField] private float interstitialCooldown = 35f;

    /// <summary>上一次成功请求插屏的时间，用真实时间计时，不受 Time.timeScale 影响。</summary>
    private static float lastInterstitialTime = -999f;

    private Coroutine interstitialCo;

    private void Start()
    {
        // Gán sự kiện nút
        btnContinue.onClick.AddListener(OnContinue);
        btnQuit.onClick.AddListener(OnQuit);
        btnSound.onClick.AddListener(ToggleSound);
        btnMusic.onClick.AddListener(ToggleMusic);
        btnShock.onClick.AddListener(ToggleShock);
        btnNotification.onClick.AddListener(ToggleNotification);
        if (btnRemoveAds != null)
            btnRemoveAds.onClick.AddListener(RemoveAds);
        if (btnRestorePurchase != null)
            btnRestorePurchase.onClick.AddListener(RestorePurchase);
        if (btnTerm != null)
            btnTerm.onClick.AddListener(Term);
        if (btnPolicy != null)
            btnPolicy.onClick.AddListener(Policy);

        UpdateUI();
    }

    private void OnQuit()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        Hide();
        if (settingType == SettingType.Pause)
        {
            GameManager.Instance.ReturnToHome();
        }
        else
        {
            Application.Quit();
        }
    }

    private void OnContinue()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        Hide();
    }

    /// <summary>
    /// Update UI when opening Setting
    /// </summary>
    public void Show(SettingType settingType)
    {
        base.Show();
        this.settingType = settingType;
        if (GameManager.Instance.currentState == GameState.Playing)
            GameManager.Instance.currentState = GameState.InPause;
        UpdateUI();

        // 打开设置界面时弹插屏广告
        if (interstitialCo != null)
            StopCoroutine(interstitialCo);
        interstitialCo = StartCoroutine(ShowInterstitialAfterOpen());
    }

    /// <summary>
    /// 等设置界面弹出动画播完再弹插屏：一来玩家能看清自己点了什么，
    /// 二来抖音广告模块启动 15 秒内不允许出插屏，太早调用只会被平台丢掉。
    /// </summary>
    private IEnumerator ShowInterstitialAfterOpen()
    {
        // 用 Realtime：看激励视频时 Time.timeScale 可能为 0，普通 WaitForSeconds 会永远等下去
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, interstitialDelay));
        interstitialCo = null;

        // 玩家已经关掉设置界面就不再补弹
        if (canvasGroup == null || !gameObject.activeInHierarchy || canvasGroup.alpha < 0.5f)
            yield break;

        if (Time.realtimeSinceStartup - lastInterstitialTime < interstitialCooldown)
            yield break;

        lastInterstitialTime = Time.realtimeSinceStartup;

        // 用 != null 而不是 ?.：UnityEngine.Object 被销毁后 ?. 仍然会走进去
        if (AdsControl.Instance != null)
            AdsControl.Instance.ShowInterstitialAd();
    }

    /// <summary>
    /// Update UI of sound, music, shock
    /// </summary>
    private void UpdateUI()
    {
        soundOn.SetActive(GameManager.Instance.IsSoundOn());
        soundOff.SetActive(!GameManager.Instance.IsSoundOn());
        musicOn.SetActive(GameManager.Instance.IsMusicOn());
        musicOff.SetActive(!GameManager.Instance.IsMusicOn());
        shockOn.SetActive(GameManager.Instance.IsShockOn());
        shockOff.SetActive(!GameManager.Instance.IsShockOn());
        notificationOn.SetActive(GameManager.Instance.IsNotificationOn());
        notificationOff.SetActive(!GameManager.Instance.IsNotificationOn());
        txtTitle.text = settingType == SettingType.Setting ? "设置" : "暂停";
    }

    /// <summary>
    /// Handle toggle sound
    /// </summary>
    private void ToggleSound()
    {
        GameManager.Instance.ToggleSound();
        UpdateUI();
    }

    /// <summary>
    /// Handle toggle music
    /// </summary>
    private void ToggleMusic()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.ToggleMusic();
        UpdateUI();
    }

    /// <summary>
    /// Handle toggle shock
    /// </summary>
    private void ToggleShock()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.ToggleShock();
        UpdateUI();
    }

    private void ToggleNotification()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.ToggleNotification();
        UpdateUI();
    }

    /// <summary>
    /// Handle Remove Ads
    /// </summary>
    private void RemoveAds()
    {

    }

    /// <summary>
    /// Handle Restore Purchase
    /// </summary>
    private void RestorePurchase()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        IAPManager.instance.RestorePurchases();
    }


    public override void Hide()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        base.Hide();
        if (GameManager.Instance.currentState == GameState.InPause)
            GameManager.Instance.currentState = GameState.Playing;
    }

    /// <summary>
    /// Opens the Terms of Service URL
    /// </summary>
    public void Term()
    {
        string termsUrl = "https://www.google.com"; // Replace with actual URL
        Application.OpenURL(termsUrl);
    }

    /// <summary>
    /// Opens the Privacy Policy URL
    /// </summary>
    public void Policy()
    {
        string policyUrl = "https://www.google.com"; // Replace with actual URL
        Application.OpenURL(policyUrl);
    }
}