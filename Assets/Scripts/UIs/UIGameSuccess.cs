using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class UIGameSuccess : UIPanel
{
    [SerializeField] private Text uiLevel;
    [SerializeField] private Text uiTextReward;
    [SerializeField] private Text uiTextX2Reward;
    [SerializeField] private Button btnHome;
    [SerializeField] private Button btnX2Coin;
    [SerializeField] private Button btnContinue;
    [SerializeField] private int rewardCoins = 40;
    [SerializeField] private ParticleSystem confetti1;
    [SerializeField] private ParticleSystem confetti2;
    [SerializeField] private CanvasGroup textCanvas;
    [SerializeField] private GameObject coinPrefab; // Prefab của coin image
    [SerializeField] private Transform coinBar; // Transform của coin bar
    [SerializeField] private int coinCount = 10; // Số lượng coin trong animation
    [SerializeField] private float spreadRadius = 50f; // Bán kính lan tỏa
    [SerializeField] private float flyDuration = 1f; // Thời gian bay đến coin bar
    [SerializeField] private float delayBetweenCoins = 0.1f; // Delay giữa các coin

    private List<GameObject> coinPool = new List<GameObject>();
    private int completedCoins = 0;

    private bool isActiveCoinPooling = false;

    public void InitUI()
    {
        uiLevel.text = "第 " + GameManager.Instance.GetCurrentLevel() + " 关";
        uiTextReward.text = rewardCoins.ToString();
        uiTextX2Reward.text = (rewardCoins * 2).ToString();
        textCanvas.alpha = 0;
        btnContinue.GetComponent<CanvasGroup>().alpha = 0;
        btnContinue.interactable = false;
        btnX2Coin.GetComponent<CanvasGroup>().alpha = 0;
        btnX2Coin.interactable = false;

        if (isActiveCoinPooling)
            return;
        // Khởi tạo pool coin
        for (int i = 0; i < coinCount; i++)
        {
            GameObject coin = Instantiate(coinPrefab, transform);
            coin.SetActive(false);
            coinPool.Add(coin);
        }
        isActiveCoinPooling = true;
    }

    private void Start()
    {
        isActiveCoinPooling = false;
        btnContinue.onClick.AddListener(OnContinueClicked);
        btnX2Coin.onClick.AddListener(OnX2CoinClicked);
        btnHome.onClick.AddListener(OnHomeClicked);
    }

    public void ShowSuccess(int level)
    {
        uiLevel.text = "第 " + level + " 关";
        uiTextReward.text = "+" + rewardCoins.ToString();
    }

    private void OnContinueClicked()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        PlayCoinAnimation(btnContinue.transform.position, rewardCoins);
        GameManager.Instance.AddCoins(rewardCoins);
        btnContinue.interactable = false;
        btnX2Coin.interactable = false;

    }

    private void OnX2CoinClicked()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        WatchAds();
    }

    private void OnHomeClicked()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        Hide();
        GameManager.Instance.ReturnToHome();
    }

    private void PlayCoinAnimation(Vector2 startPos, int coins)
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.coinCollect);
        completedCoins = 0; // Reset counter
        for (int i = 0; i < coinCount; i++)
        {
            GameObject coin = coinPool[i];
            coin.SetActive(true);
            coin.transform.position = startPos;

            // Tính toán vị trí lan tỏa ngẫu nhiên trong vòng tròn
            float angle = Random.Range(0f, 360f);
            float radius = Random.Range(0f, spreadRadius);
            Vector2 spreadPos = startPos + new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad) * radius,
                Mathf.Sin(angle * Mathf.Deg2Rad) * radius
            );

            // Sequence animation
            Sequence sequence = DOTween.Sequence();

            // Lan tỏa
            sequence.Append(coin.transform.DOMove(spreadPos, 0.3f).SetEase(Ease.OutQuad));

            // Delay giữa các coin
            sequence.AppendInterval(i * delayBetweenCoins);

            // Bay đến coin bar
            sequence.Append(coin.transform.DOMove(coinBar.position, flyDuration)
                .SetEase(Ease.InQuad)
                .OnComplete(() =>
                {
                    coin.SetActive(false);
                    completedCoins++;
                    if (completedCoins >= coinCount)
                    {
                        SoundManager.Instance.PlaySFX(SoundManager.Instance.receiveReward);
                        GameManager.Instance.LoadNextLevel();
                        GameManager.Instance.uiManager.uiCoinDisplay.Hide();
                        Hide();
                    }
                }));
        }
    }

    public override void Show()
    {
        base.Show();
        GameManager.Instance.uiManager.uiCoinDisplay.Show();
        confetti1.Play();
        confetti2.Play();
        textCanvas.DOFade(1, 1.0f).OnComplete(() =>
        {
            SoundManager.Instance.PlaySFX(SoundManager.Instance.levelSuccess);
            btnX2Coin.GetComponent<CanvasGroup>().DOFade(1, 0.5f);
            btnContinue.GetComponent<CanvasGroup>().DOFade(1, 0.5f).SetDelay(1.5f);
            btnX2Coin.interactable = true;
            btnContinue.interactable = true;
        });
    }

    public void WatchAds()
    {
        AdsControl.Instance.ShowRewardedVideoAd(OnAdRewardSuccess, OnAdRewardFail);
    }

    /// <summary>
    /// 看完激励视频双倍金币
    /// </summary>
    private void OnAdRewardSuccess()
    {
        PlayCoinAnimation(btnX2Coin.transform.position, rewardCoins * 2);
        GameManager.Instance.AddCoins(rewardCoins * 2);
        btnContinue.interactable = false;
        btnX2Coin.interactable = false;
    }

    private void OnAdRewardFail(string message)
    {
        Debug.LogWarning($"[广告] 双倍金币广告未完成：{message}");
    }


}
