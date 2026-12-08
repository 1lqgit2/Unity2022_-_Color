using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class UIGame : UIPanel
{
    [Header("Level UI")]
    public Text txtLevel;

    [Header("Helper Buttons")]
    [Header("Booster Buttons")]
    public GameObject btnFreezing;
    public GameObject btnHammer;
    public GameObject btnMagic;
    public Button btnSetting;
    public Button replayBtn;

    [Header("Banner & Ads")]
    public GameObject bannerAd;
    [SerializeField] private Text timerText;

    private Coroutine freezingCoroutine;
    public bool isFreezing = false;
    public GameObject freezingBackground;
    public GameObject freezingBanner;

    [Header("Booster Panel")]
    public GameObject boosterPanel;
    public Text boosterText;
    public Image boosterIcon;
    public Sprite magicIcon;
    public Sprite hammerIcon;
    public Button closeBoosterPanel;
    public void InitUI()
    {
        UpdateUI();
        InitializeBoosters();
    }

    /// <summary>
    /// Initialize boosters with initial state
    /// </summary>
    public void InitializeBoosters()
    {
       
    }

    private void Start()
    {
        GameManager.Instance.OnTimerChanged += UpdateTimerDisplay;
        replayBtn.onClick.AddListener(OnReplayBtnClick);
        btnSetting.onClick.AddListener(OnSetting);
        closeBoosterPanel.onClick.AddListener(OnCloseBoosterPanel);
    }

    public void OnMagic()
    {
        GameManager.Instance.currentState = GameState.InMagic;
        boosterPanel.SetActive(true);
        boosterText.text = "选择一种颜色消除";
        boosterIcon.sprite = magicIcon;
        DisableBoosterBtn();
    }

    public void OnHammer()
    {
        GameManager.Instance.currentState = GameState.InHammer;
        boosterPanel.SetActive(true);
        boosterText.text = "选择一块消除";
        boosterIcon.sprite = hammerIcon;
        DisableBoosterBtn();
    }

    public void OnCloseBoosterPanel()
    {
        GameManager.Instance.currentState = GameState.Playing;
        boosterPanel.SetActive(false);
        EnableBoosterBtn();
    }
    private void DisableBoosterBtn()
    {
        btnFreezing.gameObject.SetActive(false);
        btnHammer.gameObject.SetActive(false);
        btnMagic.gameObject.SetActive(false);
    }
    private void EnableBoosterBtn()
    {
        btnFreezing.gameObject.SetActive(true);
        btnHammer.gameObject.SetActive(true);
        btnMagic.gameObject.SetActive(true);
    }
    private void OnReplayBtnClick()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        if (HeartManager.Instance.GetHeart() >= 1)
        {
            GameManager.Instance.StopTimer();
            GameManager.Instance.uiManager.uiReplay.Show();
        }
        else
        {
            GameManager.Instance.StopTimer();
            GameManager.Instance.uiManager.uiHeartInfo.Show();
        }

    }

    /// <summary>
    /// Update UI when game starts
    /// </summary>
    public void UpdateUI()
    {
        txtLevel.text = "第 " + GameManager.Instance.GetCurrentLevel() + " 关";
        StopFreezing();
    }

    private void StopFreezing()
    {
        if (isFreezing)
        {
            GameManager.Instance.ResumeTimer();
            isFreezing = false;
            freezingBackground.SetActive(false);
            freezingBanner.SetActive(false);
        }
    }

    /// <summary>
    /// Handle event when adding coin button is pressed
    /// </summary>
    private void OnAddCoin()
    {
        // SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        // GameManager.Instance.uiManager.uiShop.Show();
        // GameManager.Instance.uiManager.uiShop.ShowEffect();
    }

    /// <summary>
    /// Handle event when setting button is pressed
    /// </summary>
    private void OnSetting()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.currentState = GameState.InPause;
        GameManager.Instance.uiManager.uiSetting.Show(UISetting.SettingType.Pause);
    }

    /// <summary>
    /// Show UI Game when entering the game.
    /// </summary>
    public override void Show()
    {
        base.Show();
    }

    /// <summary>
    /// Hide UI Game when switching to another screen.
    /// </summary>
    public override void Hide()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        base.Hide();
    }
    private void UpdateTimerDisplay(float timeRemaining)
    {
        if (timerText != null)
        {
            timerText.text = GameManager.Instance.GetFormattedTime();
        }
    }

    public void OnFreezing()
    {
        if (!isFreezing)
        {
            if (freezingCoroutine != null)
                StopCoroutine(freezingCoroutine);
            freezingCoroutine = StartCoroutine(DoFreezing());
        }
    }

    private IEnumerator DoFreezing()
    {
        isFreezing = true;
        freezingBackground.SetActive(true);
        freezingBanner.SetActive(true);
        GameManager.Instance.StopTimer();
        float freezeTime = 20f;
        float elapsed = 0f;
        while (elapsed < freezeTime)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        GameManager.Instance.ResumeTimer();
        isFreezing = false;
        freezingBackground.SetActive(false);
        freezingBanner.SetActive(false);
    }

}