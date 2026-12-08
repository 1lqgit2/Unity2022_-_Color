using UnityEngine;
using UnityEngine.UI;

public class UIHeartInfo : UIDialog
{
    [SerializeField] private Text uiHeartCount;
    // [SerializeField] private Text uiTxtFull;
    [SerializeField] private GameObject uiTimerObject;
    [SerializeField] private Text timerText;
    //[SerializeField] private GameObject buyBtnNode;
    [SerializeField] private Button uiBtnAd;
    [SerializeField] private Button uiBtnCoin;
    [SerializeField] private Button uiBtnClose;

    private void Start()
    {
        uiBtnAd.onClick.AddListener(OnWatchAd);
        uiBtnCoin.onClick.AddListener(OnBuyHeart);
        uiBtnClose.onClick.AddListener(Hide);
    }

    public override void Show()
    {
        base.Show();
        UpdateHeartUI();
    }

    /// <summary>
    /// Update UI Heart Info
    /// </summary>
    private void UpdateHeartUI()
    {
        int currentHeart = HeartManager.Instance.GetHeart();
        uiHeartCount.text = currentHeart.ToString();

        bool isFull = currentHeart >= HeartManager.MaxHeart;

        // 满心时禁用「看广告加心」：广告照播但心加不进去，等于让玩家白看一次
        if (uiBtnAd != null)
            uiBtnAd.interactable = !isFull;

        if (isFull)
        {
            //buyBtnNode.SetActive(false);
            //uiTxtFull.gameObject.SetActive(true);
            uiTimerObject.SetActive(false);
        }
        else
        {
            //buyBtnNode.SetActive(true);
            //uiTxtFull.gameObject.SetActive(false);
            uiTimerObject.SetActive(HeartManager.Instance.HasHeartTimer());

            if (uiTimerObject.activeSelf)
            {
                UpdateTimer();
            }
        }
    }

    private void UpdateTimer()
    {
        int remainingTime = HeartManager.Instance.GetHeartTimer();
        timerText.text = FormatTime(remainingTime);
        // 重复 Show 时会重复注册，先取消上一次，否则倒计时每秒会被执行多次
        CancelInvoke(nameof(UpdateCountdown));
        InvokeRepeating(nameof(UpdateCountdown), 1f, 1f);
    }

    private void UpdateCountdown()
    {
        int remainingTime = HeartManager.Instance.GetHeartTimer();
        timerText.text = FormatTime(remainingTime);

        if (remainingTime <= 0)
        {
            CancelInvoke(nameof(UpdateCountdown));
            HeartManager.Instance.AddHeart();
            UpdateHeartUI();
        }
    }

    private string FormatTime(int seconds)
    {
        int minutes = seconds / 60;
        int sec = seconds % 60;
        return $"{minutes:D2}:{sec:D2}";
    }

    private void OnWatchAd()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        WatchAds();
    }

    private void OnBuyHeart()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        if (GameManager.Instance.GetCoin() >= 1000)
        {
            GameManager.Instance.SpendCoins(1000);
            HeartManager.Instance.RefillHeart();
            UpdateHeartUI();
            Hide();
        }
        else
        {
            GameManager.Instance.uiManager.uiHeartDisplay.Show();
            GameManager.Instance.uiManager.uiCoinDisplay.Show();
            GameManager.Instance.uiManager.uiShop.Show();
        }
    }

    private void OnClaimFreeHeart()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        WatchAds();
    }

    public override void Hide()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        base.Hide();
        GameManager.Instance.uiManager.uiHeartDisplay.Hide();
        GameManager.Instance.uiManager.uiCoinDisplay.Hide();
    }

    public void WatchAds()
    {
        // 按钮已禁用，这里再兜一层，避免从别的入口调进来时白看一次广告
        if (HeartManager.Instance.GetHeart() >= HeartManager.MaxHeart)
        {
            Debug.LogWarning("[广告] 生命已满，跳过加心广告");
            UpdateHeartUI();
            return;
        }

        AdsControl.Instance.ShowRewardedVideoAd(OnAdRewardSuccess, OnAdRewardFail);
    }

    /// <summary>
    /// 看完激励视频送一颗心
    /// </summary>
    private void OnAdRewardSuccess()
    {
        HeartManager.Instance.AddHeart();
        UpdateHeartUI();
    }

    private void OnAdRewardFail(string message)
    {
        Debug.LogWarning($"[广告] 送心广告未完成：{message}");
    }
}