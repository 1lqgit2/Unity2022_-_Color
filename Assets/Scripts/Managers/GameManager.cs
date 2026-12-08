using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public enum GameState
{
    InHome,
    InPause,
    Preparing,
    Playing,
    InHammer,
    InMagic,
    OutOfTimer,
    GameOver,
    LevelComplete
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Managers")]
    public UIManager uiManager;
    public BoardManager boardManager;
    public LevelManager levelManager;

    [Header("Game Economy")]
    private const string COIN_KEY = "player_coins";
    public int CurrentCoins { get; private set; }
    public List<UICoinDisplay> coinDisplays = new List<UICoinDisplay>();

    [Header("Timer Settings")]
    [SerializeField] private float gameTimeLimit = 180f; // 3 minutes in seconds
    private float currentGameTime;
    private bool isTimerRunning = false;
    private float pausedTime; // Add this to store the time when paused
    public event System.Action<float> OnTimerChanged;
    public GameState currentState;
    private int unlockedSlots = 4;

    private const string HEART_KEY = "player_hearts";
    private const string HEART_TIMER_KEY = "heart_timer";
    private const int MAX_HEARTS = 5;
    private const int HEART_RECOVERY_TIME = 1800;
    private Coroutine heartRecoveryCoroutine;
    public bool isTestMode;

    public event Action<int> OnLevelChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 60;
    }
    private void Start()
    {
        // LoadBoosterCount();
        LoadCoin(); // Load coin khi khởi động
        isTimerRunning = false;
        currentState = GameState.InHome;
        uiManager.uiHome.InitUI();
        uiManager.uiHome.Show();
    }
    private void Update()
    {
        if (isTimerRunning && currentState == GameState.Playing)
        {
            currentGameTime -= Time.deltaTime;
            OnTimerChanged?.Invoke(currentGameTime);

            if (currentGameTime <= 0)
            {
                currentGameTime = 0;
                OnTimerChanged?.Invoke(currentGameTime);
                isTimerRunning = false;
                currentState = GameState.OutOfTimer;
                StopTimer();
                StartCoroutine(OutTimerIE());
            }
        }

        // if (Input.GetKeyDown(KeyCode.G))
        // {
        //    AddCoins(5000);
        // }
    }
    public int GetCurrentLevel()
    {
        if (PlayerPrefs.HasKey("CurrentLevel"))
        {
            return PlayerPrefs.GetInt("CurrentLevel", 1);
        }
        return 1;
    }
    public void SaveCurrentLevel(int currentLevel)
    {
        PlayerPrefs.SetInt("CurrentLevel", currentLevel);
    }

    public int GetCurrentHardLevel()
    {
        if (PlayerPrefs.HasKey("PlayerHardLevel"))
        {
            return PlayerPrefs.GetInt("PlayerHardLevel", 1);
        }

        return 1;
    }
    public bool IsHardMode()
    {
        int currentLevel = GetCurrentLevel();
        int currentHardLevel = GetCurrentHardLevel();

        return false;
    }

    public void LoadGame()
    {
        currentState = GameState.Playing;

        uiManager.HideAllPanels();
        uiManager.uiGame.InitUI();
        uiManager.uiGame.Show();

        int levelIndex = GetCurrentLevel();
        PropManager.Instance.RefreshPropBtn();
        BoardData levelData = levelManager.GetLevelData(levelIndex);

        if (levelData == null)
        {
            Debug.LogError($"❌ Không tìm thấy dữ liệu level {levelIndex}!");
            return;
        }

        if (!isTestMode)
            boardManager.SetLevelData(levelData);
        else
            boardManager.SetLevelData(LevelManager.Instance.testLevel);
        boardManager.GenerateLevel();

        uiManager.uiGame.UpdateUI();
        gameTimeLimit = levelData.limitTime;
        currentGameTime = gameTimeLimit;
        StartTimer();
    }

    /// <summary>
    /// Restart level when fail
    /// </summary>
    public void RestartLevel()
    {
        boardManager.ClearBoard();
        LoadGame();
    }

    /// <summary>
    /// update game state
    /// </summary>
    public void SetGameState(GameState newState)
    {
        currentState = newState;
    }

    /// <summary>
    /// get current game state
    /// </summary>
    public GameState GetGameState()
    {
        return currentState;
    }

    public void LoadNextLevel()
    {
        boardManager.ClearBoard();
        int nextLevel = GetCurrentLevel() + 1;
        SaveCurrentLevel(nextLevel);
        LoadGame();
    }

    /// <summary>
    /// load coin 
    /// </summary>
    private void LoadCoin()
    {
        CurrentCoins = PlayerPrefs.GetInt(COIN_KEY, 0);
        UpdateAllCoinDisplays();
    }

    /// <summary>
    /// save coin
    /// </summary>
    private void SaveCoin()
    {
        PlayerPrefs.SetInt(COIN_KEY, CurrentCoins);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// check have enough coin
    /// </summary>
    public bool HasEnoughCoins(int amount)
    {
        return CurrentCoins >= amount;
    }

    /// <summary>
    /// add coin
    /// </summary>
    public void AddCoins(int amount)
    {
        CurrentCoins += amount;
        SaveCoin();
        UpdateAllCoinDisplays();
    }

    /// <summary>
    /// spend coin
    /// </summary>
    public bool SpendCoins(int amount)
    {
        if (HasEnoughCoins(amount))
        {
            CurrentCoins -= amount;
            SaveCoin();
            UpdateAllCoinDisplays();
            return true;
        }
        return false;
    }

    public void SpendBooster(int amount, PropType type)
    {
        if (PropManager.Instance != null)
        {
            PropManager.Instance.UseProp(type);
        }
    }

    public void MoreBooster(int amount, PropType type)
    {
        if (PropManager.Instance != null)
        {
            PropManager.Instance.AddPropUses(type, amount);
        }
    }

    /// <summary>
    /// update coin display
    /// </summary>
    public void RegisterCoinDisplay(UICoinDisplay display)
    {
        if (!coinDisplays.Contains(display))
        {
            coinDisplays.Add(display);
        }
        display.UpdateCoinText(CurrentCoins);
    }

    /// <summary>
    /// update all coin display
    /// </summary>
    private void UpdateAllCoinDisplays()
    {
        uiManager.uiCoinDisplay.UpdateCoinText(CurrentCoins);
        uiManager.uiHome.UpdateCoinText(CurrentCoins);
    }

    /// <summary>
    /// Shuffle cups in queue while keeping color counts unchanged
    /// </summary>

    public void ToggleSound()
    {
        SoundManager.Instance.ToggleSound();
    }

    public void ToggleMusic()
    {
        SoundManager.Instance.ToggleMusic();
    }

    public void ToggleShock()
    {
        SoundManager.Instance.ToggleShock();
    }

    public void ToggleNotification()
    {
        PlayerPrefs.SetInt("Notification", PlayerPrefs.GetInt("Notification", 1) == 1 ? 0 : 1);
    }

    public bool IsSoundOn() => PlayerPrefs.GetInt("Sound", 1) == 1;
    public bool IsMusicOn() => PlayerPrefs.GetInt("Music", 1) == 1;
    public bool IsShockOn() => PlayerPrefs.GetInt("Shock", 1) == 1;
    public bool IsNotificationOn() => PlayerPrefs.GetInt("Notification", 1) == 1;

    public void ReturnToHome()
    {
        boardManager.ClearBoard();
        uiManager.uiGame.Hide();
        currentState = GameState.InHome;
        uiManager.uiHome.InitUI();
        uiManager.uiHome.Show();
    }
    public void RePlay()
    {
        boardManager.ClearBoard();
        LoadGame();

    }
    public int GetCoin()
    {
        return PlayerPrefs.GetInt(COIN_KEY, 0);
    }

    public void GameWin()
    {
        currentState = GameState.LevelComplete;
        StopTimer();
        StartCoroutine(GameWinIE());
    }

    IEnumerator GameWinIE()
    {
        yield return new WaitForSeconds(1.0f);
        uiManager.uiGameSuccess.InitUI();
        uiManager.uiGameSuccess.Show();
        SoundManager.Instance.PlaySFX(SoundManager.Instance.fireworks);
        yield return new WaitForSeconds(3.0f);
        AdsControl.Instance.ShowInterstitialAd();
    }
    IEnumerator OutTimerIE()
    {
        yield return new WaitForSeconds(0.5f);
        uiManager.uiCoinDisplay.Show();
        uiManager.uiOutOfTime.Show();
        yield return new WaitForSeconds(3.0f);
        AdsControl.Instance.ShowInterstitialAd();
    }
    public void StartTimer()
    {
        if (!isTimerRunning)
        {
            currentGameTime = gameTimeLimit;
            isTimerRunning = true;
        }
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    public void ResetTimer()
    {
        currentGameTime = gameTimeLimit;
        pausedTime = gameTimeLimit;
        isTimerRunning = false;
        OnTimerChanged?.Invoke(currentGameTime);
    }
    public void ResumeTimer()
    {
        isTimerRunning = true;
    }

    public void ExtendTimer(int seconds)
    {
        currentGameTime += seconds;
        isTimerRunning = true;
        OnTimerChanged?.Invoke(currentGameTime);
    }

    /// <summary>
    /// 复活（看激励视频或花金币后调用）：补时间并交还操作权。
    /// 只看 UI 隐藏而不改状态的话，玩家会看到一个空转的棋盘 —— 时间不走了，但也不能操作。
    /// </summary>
    public void ReviveWithAd(int extraSeconds = 20)
    {
        ExtendTimer(extraSeconds);
        currentState = GameState.Playing;
    }
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(currentGameTime / 60);
        int seconds = Mathf.FloorToInt(currentGameTime % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}