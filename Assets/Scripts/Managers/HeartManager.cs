using System;
using UnityEngine;

public class HeartManager : MonoBehaviour
{
    private const string HEART_KEY = "PlayerHeart";
    private const string TIMER_KEY = "HeartTimer";
    private const string INFINITE_HEART_TIMER_KEY = "InfiniteHeartTimer";
    private const int MAX_HEART = 5;
    private const int HEART_RECOVERY_TIME = 30 * 60;

    /// <summary>生命上限，UI 判断「已满」时用这个，避免各处硬编码 5。</summary>
    public static int MaxHeart { get { return MAX_HEART; } }

    public static HeartManager Instance;
    private bool isInfiniteHeart = false;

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

    private void Start()
    {
        CheckInfiniteHeartTimer();
    }

    private void Update()
    {
        if (isInfiniteHeart)
        {
            CheckInfiniteHeartTimer();
        }
        //for testing
        if (Input.GetKeyDown(KeyCode.L))
        {
            Debug.Log("Infinitive Heart Active");
            ActivateInfiniteHeart(30);
        }
    }

    private void CheckInfiniteHeartTimer()
    {
        if (PlayerPrefs.HasKey(INFINITE_HEART_TIMER_KEY))
        {
            string savedTime = PlayerPrefs.GetString(INFINITE_HEART_TIMER_KEY);
            if (!string.IsNullOrEmpty(savedTime))
            {
                long savedTimestamp;
                if (long.TryParse(savedTime, out savedTimestamp))
                {
                    long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    if (currentTime >= savedTimestamp)
                    {
                        // Infinite heart time expired
                        isInfiniteHeart = false;
                        PlayerPrefs.DeleteKey(INFINITE_HEART_TIMER_KEY);
                        RefillHeart();
                    }
                    else
                    {
                        isInfiniteHeart = true;
                    }
                }
            }
        }
    }

    /// <summary>
    /// get current heart
    /// </summary>
    public int GetHeart()
    {
        return PlayerPrefs.GetInt(HEART_KEY, MAX_HEART);
    }

    /// <summary>
    /// update heart
    /// </summary>
    public void SetHeart(int amount)
    {
        amount = Mathf.Clamp(amount, 0, MAX_HEART);
        PlayerPrefs.SetInt(HEART_KEY, amount);
        PlayerPrefs.Save();

        if (amount == MAX_HEART)
        {
            PlayerPrefs.DeleteKey(TIMER_KEY);
        }

        GameManager.Instance.uiManager.barHeartManager.UpdateHeartUI();
        GameManager.Instance.uiManager.uiHeartDisplay.UpdateHeartUI();
        GameManager.Instance.uiManager.uiHome.UpdateHeartUI();
    }

    /// <summary>
    /// check have heart timer
    /// </summary>
    public bool HasHeartTimer()
    {
        return PlayerPrefs.HasKey(TIMER_KEY);
    }

    /// <summary>
    /// get heart timer
    /// </summary>
    public int GetHeartTimer()
    {
        if (!HasHeartTimer()) return 0;

        string savedTime = PlayerPrefs.GetString(TIMER_KEY, "");

        if (string.IsNullOrEmpty(savedTime))
        {
            return 0;
        }

        long savedTimestamp;
        if (!long.TryParse(savedTime, out savedTimestamp))
        {
            return 0;
        }

        long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        int remainingTime = (int)(HEART_RECOVERY_TIME - (currentTime - savedTimestamp));

        return Mathf.Max(0, remainingTime);
    }

    /// <summary>
    /// start heart timer
    /// </summary>
    public void StartHeartTimer()
    {
        if (!HasHeartTimer())
        {
            long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            PlayerPrefs.SetString(TIMER_KEY, currentTime.ToString());
            PlayerPrefs.Save();
        }

        GameManager.Instance.uiManager.barHeartManager.UpdateHeartUI();
        GameManager.Instance.uiManager.uiHeartDisplay.UpdateHeartUI();
        GameManager.Instance.uiManager.uiHome.UpdateHeartUI();
    }

    /// <summary>
    /// add heart
    /// </summary>
    public void AddHeart()
    {
        int currentHeart = GetHeart();
        if (currentHeart < MAX_HEART)
        {
            SetHeart(currentHeart + 1);
            if (currentHeart + 1 == MAX_HEART)
            {
                PlayerPrefs.DeleteKey(TIMER_KEY);
            }
        }
    }

    /// <summary>
    /// spend heart
    /// </summary>
    public bool SpendHeart()
    {
        if (isInfiniteHeart)
        {
            return true;
        }

        int currentHeart = GetHeart();
        if (currentHeart > 0)
        {
            currentHeart--;
            SetHeart(currentHeart);

            if (currentHeart < MAX_HEART && !HasHeartTimer())
            {
                StartHeartTimer();
                GameManager.Instance.uiManager.barHeartManager.UpdateHeartUI();
                GameManager.Instance.uiManager.uiHeartDisplay.UpdateHeartUI();
                GameManager.Instance.uiManager.uiHome.UpdateHeartUI();
            }

            return true;
        }

        return false;
    }

    /// <summary>
    /// Refill Heart
    /// </summary>
    public void RefillHeart()
    {
        SetHeart(MAX_HEART);
        PlayerPrefs.DeleteKey(TIMER_KEY);
    }

    /// <summary>
    /// Activate infinite heart for a specific duration in seconds
    /// </summary>
    public void ActivateInfiniteHeart(int durationInSeconds)
    {
        long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long endTime = currentTime + durationInSeconds;
        PlayerPrefs.SetString(INFINITE_HEART_TIMER_KEY, endTime.ToString());
        PlayerPrefs.Save();
        isInfiniteHeart = true;

        // Set heart to MAX_HEART when activating infinite heart
        SetHeart(MAX_HEART);

        GameManager.Instance.uiManager.barHeartManager.UpdateHeartUI();
        GameManager.Instance.uiManager.uiHeartDisplay.UpdateHeartUI();
        GameManager.Instance.uiManager.uiHome.UpdateHeartUI();
    }

    /// <summary>
    /// Check if infinite heart is active
    /// </summary>
    public bool IsInfiniteHeartActive()
    {
        return isInfiniteHeart;
    }

    /// <summary>
    /// Get remaining infinite heart time in seconds
    /// </summary>
    public int GetInfiniteHeartRemainingTime()
    {
        if (!isInfiniteHeart || !PlayerPrefs.HasKey(INFINITE_HEART_TIMER_KEY))
        {
            return 0;
        }

        string savedTime = PlayerPrefs.GetString(INFINITE_HEART_TIMER_KEY);
        if (string.IsNullOrEmpty(savedTime))
        {
            return 0;
        }

        long savedTimestamp;
        if (!long.TryParse(savedTime, out savedTimestamp))
        {
            return 0;
        }

        long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        return Mathf.Max(0, (int)(savedTimestamp - currentTime));
    }
}