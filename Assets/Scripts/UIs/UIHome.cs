using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public class UIHome : UIPanel
{
    [Header("Game UI Elements")]
    public Text levelText;
    public Text coinText;
    public Button playButton;
    public Button btnSetting;
    public Button btnHeart;
    public GameObject addHeartObj;
    public Button btnCoin;

    public void InitUI()
    {
        UpdateLevelText(GameManager.Instance.GetCurrentLevel());
        UpdateHeartUI();
    }

    /// <summary>
    /// 首页顶栏自己就带一套金币 / 爱心（和头像、设置排成一行），
    /// 而 uiCoinDisplay / uiHeartDisplay 是给商店、买道具、超时弹窗用的「全局 HUD」。
    /// 两套默认都是可见的，位置几乎重合，会在顶部叠成一团数字。
    /// 全局 HUD 本来就是按需 Show 的（见 UIHome.OnShowShop、UIBuyItem、PropButton），
    /// 所以回到首页时把它关掉即可。
    /// </summary>
    public override void Show()
    {
        base.Show();
        HideGlobalHud();
    }

    private static void HideGlobalHud()
    {
        var manager = GameManager.Instance != null ? GameManager.Instance.uiManager : null;
        if (manager == null) return;

        if (manager.uiCoinDisplay != null) manager.uiCoinDisplay.Hide();
        if (manager.uiHeartDisplay != null) manager.uiHeartDisplay.Hide();
    }
    public void UpdateHeartUI()
    {
        if (HeartManager.Instance.GetHeart() >= 5 || HeartManager.Instance.IsInfiniteHeartActive())
        {
            btnHeart.interactable = false;
            addHeartObj.SetActive(false);
        }
        else
        {
            btnHeart.interactable = true;
            addHeartObj.SetActive(true);
        }
    }
    private void Start()
    {
        playButton.onClick.AddListener(OnPlayButtonClicked);
        btnSetting.onClick.AddListener(() => OnSetting());
        btnHeart.onClick.AddListener(() => OnMoreHeart());
        btnCoin.onClick.AddListener(() => OnShowShop());
    }

    private void OnSetting()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.uiManager.uiSetting.Show(UISetting.SettingType.Pause);
    }

    private void OnMoreHeart()
    {
        Debug.Log("OnMoreHeart");
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.uiManager.uiHeartInfo.Show();
    }

    private void OnPlayButtonClicked()
    {
        if (HeartManager.Instance.GetHeart() >= 1)
        {
            SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
            Hide();
            GameManager.Instance.uiManager.uiGame.Show();
            GameManager.Instance.LoadGame();
        }
        else
        {
            GameManager.Instance.uiManager.uiHeartInfo.Show();
        }


    }

    public void UpdateLevelText(int level)
    {
        levelText.text = level.ToString();
    }

    public void OnShowShop()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.uiManager.uiCoinDisplay.Show();
        GameManager.Instance.uiManager.uiHeartDisplay.Show();
        GameManager.Instance.uiManager.uiShop.Show();
    }

    public void UpdateCoinText(int currentCoins)
    {
        coinText.text = currentCoins.ToString();
    }
}
