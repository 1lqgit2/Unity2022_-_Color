using UnityEngine;
using UnityEngine.UI;

public class UIBuyItem : UIDialog
{
    [Header("UI Components")]
    public Text uiTextTitle;
    public Text uiTextDesc;
    public Image rewardIcon;

    public Button uiBtnBuy;
    public Button uiBtnWatch;
    public Button uiBtnClose;

    private int boosterAmountCoin = 3;
    private int boosterAmountVideo = 1;
    private int boosterPrice = 2000;

    private PropType currentBoosterType;

    /// <summary>打开购买弹窗前的游戏状态，关闭时原样恢复（主页进的不能变成 Playing）。</summary>
    private GameState stateBeforeShow = GameState.Playing;

    private void Start()
    {
        uiBtnBuy.onClick.AddListener(BuyBoosterWithCoin);
        uiBtnWatch.onClick.AddListener(BuyBoosterWithVideo);
        uiBtnClose.onClick.AddListener(Hide);
        boosterAmountCoin = 1;
        boosterAmountVideo = 1;
        boosterPrice = 2000;
    }

    /// <summary>
    /// Show Dialog with booster data
    /// </summary>
    public void Show(PropType boosterType)
    {
        base.Show();
        stateBeforeShow = GameManager.Instance.currentState;
        GameManager.Instance.currentState = GameState.InPause;
        currentBoosterType = boosterType;

        uiTextTitle.text = PropManager.Instance.props[boosterType].displayName;
        uiTextDesc.text = "再获得 1 个" + PropManager.Instance.props[boosterType].displayName;
        rewardIcon.sprite = PropManager.Instance.props[boosterType].icon;
    }

    /// <summary>
    /// Buy booster with coin
    /// </summary>
    private void BuyBoosterWithCoin()
    {
        if (GameManager.Instance.HasEnoughCoins(boosterPrice))
        {
            GameManager.Instance.SpendCoins(boosterPrice);
            GameManager.Instance.MoreBooster(boosterAmountCoin, currentBoosterType);
            Hide();
        }
        else
        {
            GameManager.Instance.uiManager.uiHeartDisplay.Show();
            GameManager.Instance.uiManager.uiCoinDisplay.Show();
            GameManager.Instance.uiManager.uiShop.Show();
        }
    }

    /// <summary>
    /// Buy booster with video
    /// </summary>
    private void BuyBoosterWithVideo()
    {
        WatchAds();
    }

    public void WatchAds()
    {
        AdsControl.Instance.ShowRewardedVideoAd(OnAdRewardSuccess, OnAdRewardFail);
    }

    /// <summary>
    /// 看完激励视频送道具
    /// </summary>
    private void OnAdRewardSuccess()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.receiveReward);
        GameManager.Instance.MoreBooster(boosterAmountVideo, currentBoosterType);
        RefreshBoosterUI();
        Hide();
    }

    private void OnAdRewardFail(string message)
    {
        Debug.LogWarning($"[广告] 道具广告未完成：{message}");
    }

    private void RefreshBoosterUI()
    {

    }

    public override void Hide()
    {
        base.Hide();
        GameManager.Instance.uiManager.uiCoinDisplay.Hide();
        GameManager.Instance.currentState = stateBeforeShow;
    }
}
