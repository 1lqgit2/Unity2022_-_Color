using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance; 

    [Header("🎵 Sound Clips")]
    public AudioClip backgroundMusic;

    public AudioClip coinCollect;
    public AudioClip levelFail;
    public AudioClip levelSuccess;
    public AudioClip fireworks;
    public AudioClip clickSfx;
    public AudioClip startGameSfx;
    public AudioClip blockBreak;
    public AudioClip blockDestroy;
    public AudioClip useHammer;
    public AudioClip receiveReward;
    private AudioSource sfxSource;
    private AudioSource musicSource;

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
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.clip = backgroundMusic;
        musicSource.volume = 0.5f;
        musicSource.Play();
        LoadSettings();
    }

    /// <summary>
    /// play sfx
    /// </summary>
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    /// <summary>
    /// load sound settings
    /// </summary>
    private void LoadSettings()
    {
        SetMusic(PlayerPrefs.GetInt("Music", 1) == 1);
        SetSound(PlayerPrefs.GetInt("Sound", 1) == 1);
        SetShock(PlayerPrefs.GetInt("Shock", 1) == 1);
    }

    /// <summary>
    /// toggle sound
    /// </summary>
    public void ToggleSound()
    {
        bool isOn = !IsSoundOn();
        PlayerPrefs.SetInt("Sound", isOn ? 1 : 0);
        PlayerPrefs.Save();
        SetSound(isOn);
    }

    /// <summary>
    /// toggle music
    /// </summary>
    public void ToggleMusic()
    {
        bool isOn = !IsMusicOn();
        PlayerPrefs.SetInt("Music", isOn ? 1 : 0);
        PlayerPrefs.Save();
        SetMusic(isOn);
    }

    /// <summary>
    /// toggle shock
    /// </summary>
    public void ToggleShock()
    {
        bool isOn = !IsShockOn();
        PlayerPrefs.SetInt("Shock", isOn ? 1 : 0);
        PlayerPrefs.Save();
        SetShock(isOn);
        VibrationManager.Instance.Refresh();
    }

    /// <summary>
    /// check sound status
    /// </summary>
    public bool IsSoundOn() => PlayerPrefs.GetInt("Sound", 1) == 1;

    /// <summary>
    /// check music status
    /// </summary>
    public bool IsMusicOn() => PlayerPrefs.GetInt("Music", 1) == 1;

    /// <summary>
    /// check shock status
    /// </summary>
    public bool IsShockOn() => PlayerPrefs.GetInt("Shock", 1) == 1;

    /// <summary>
    /// toggle music
    /// </summary>
    private void SetMusic(bool isOn)
    {
        if (musicSource != null)
        {
            musicSource.mute = !isOn;
        }
    }

    /// <summary>
    /// toggle sound
    /// </summary>
    private void SetSound(bool isOn)
    {
        if (sfxSource != null)
        {
            sfxSource.mute = !isOn;
        }
    }

    /// <summary>
    /// toggle shock
    /// </summary>
    private void SetShock(bool isOn)
    {
        if (!isOn)
        {
            Vibrate();
        }
    }

    /// <summary>
    /// 短震动。Handheld 只在移动端存在，WebGL（抖音小游戏）平台 Unity 会把它整个剔除，
    /// 直接引用会编译报 CS0103，所以小游戏改走 TTSDK 的原生震动接口。
    /// </summary>
    private static void Vibrate()
    {
#if UNITY_WEBGL
        // 编辑器里即使切了 WebGL 目标也不真震，避免 SDK 在编辑器环境报错
        if (Application.isEditor)
            return;

        TTSDK.TT.VibrateShort(new TTSDK.VibrateShortParam());
#elif UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}