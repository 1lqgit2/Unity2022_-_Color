using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UIRevive : UIDialog
{
    public Button btnPlayByAd;
    public Button btnPlayByCoin;
    public Button btnClose;

    private void Start()
    {
        btnPlayByAd.onClick.AddListener(OnPlayByAd);
        btnPlayByCoin.onClick.AddListener(OnPlayByCoin);
        btnClose.onClick.AddListener(OnClose);
    }

    private void OnPlayByAd()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        WatchAds();

    }

    private void OnPlayByCoin()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        if (GameManager.Instance.GetCoin() >= 900)
        {
            GameManager.Instance.SpendCoins(900);
            HideWithEffect();
            GameManager.Instance.ReviveWithAd(20);
        }
        else
        {
            GameManager.Instance.uiManager.uiShop.Show();
        }
    }

    private void OnClose()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        HideWithEffect();
        GameManager.Instance.SetGameState(GameState.GameOver);
        GameManager.Instance.uiManager.uiGameFail.Show();

    }

    /// <summary>
    /// 看激励视频复活
    /// </summary>
    public void WatchAds()
    {
        AdsControl.Instance.ShowRewardedVideoAd(OnAdRewardSuccess, OnAdRewardFail);
    }

    /// <summary>
    /// 只看完广告才给复活，和花金币复活后的表现保持一致
    /// </summary>
    private void OnAdRewardSuccess()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        HideWithEffect();
        GameManager.Instance.ReviveWithAd(20);
    }

    private void OnAdRewardFail(string message)
    {
        Debug.LogWarning($"[广告] 复活广告未完成：{message}");
    }
}
