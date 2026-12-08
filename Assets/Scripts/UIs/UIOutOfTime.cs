using UnityEngine;
using UnityEngine.UI;

public class UIOutOfTime : UIDialog
{
    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnContinueByCoin;
    [SerializeField] private Button btnContinueByAds;

    protected override void Awake()
    {
        base.Awake();
    }

    void Start()
    {
        btnClose.onClick.AddListener(OnCloseClicked);
        btnContinueByCoin.onClick.AddListener(OnContinueByCoinClicked);
        btnContinueByAds.onClick.AddListener(OnContinueByAdsClicked);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCloseClicked()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.currentState = GameState.GameOver;
        Hide();
        GameManager.Instance.uiManager.uiGameFail.Show();
    }

    private void OnContinueByCoinClicked()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        if (GameManager.Instance.HasEnoughCoins(1000))
        {
            if (GameManager.Instance.currentState == GameState.InPause ||
       GameManager.Instance.currentState == GameState.OutOfTimer)
                GameManager.Instance.currentState = GameState.Playing;
            GameManager.Instance.SpendCoins(1000);
            Hide();
            GameManager.Instance.ExtendTimer(20);
        }
        else
        {
            GameManager.Instance.uiManager.uiHeartDisplay.Show();
            GameManager.Instance.uiManager.uiCoinDisplay.Show();
            GameManager.Instance.uiManager.uiShop.Show();
        }

    }

    private void OnContinueByAdsClicked()
    {
        WatchAds();
    }
    public void WatchAds()
    {
        AdsControl.Instance.ShowRewardedVideoAd(OnAdRewardSuccess, OnAdRewardFail);
    }

    /// <summary>
    /// 看完激励视频才给 +20 秒
    /// </summary>
    private void OnAdRewardSuccess()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        if (GameManager.Instance.currentState == GameState.InPause ||
        GameManager.Instance.currentState == GameState.OutOfTimer)
            GameManager.Instance.currentState = GameState.Playing;
        Hide();
        GameManager.Instance.ExtendTimer(20);
    }

    private void OnAdRewardFail(string message)
    {
        Debug.LogWarning($"[广告] 加时广告未完成：{message}");
    }

    public override void Hide()
    {
        base.Hide();
        GameManager.Instance.uiManager.uiHeartDisplay.Hide();
        GameManager.Instance.uiManager.uiCoinDisplay.Hide();
    }
}
