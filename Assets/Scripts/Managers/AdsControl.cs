using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 抖音（TTSDK）广告入口。
///
/// 调用链：UI / GameManager -> AdsControl -> AdManager -> TikTokPlatform -> TTSDK
///
/// 本类在场景里挂在 MainPlay 的常驻对象上，是整个游戏唯一的广告调用点。
/// 它同时负责在运行时确保 AdManager 存在，并把小游戏 AppID、广告位 ID 传给 AdManager，
/// 这样场景里不用额外再挂一个 AdManager（参数只需要在这里配一次）。
/// </summary>
[DisallowMultipleComponent]
public class AdsControl : MonoBehaviour
{
    /// <summary>PlayerPrefs 里去广告标记的键，沿用旧值，老存档仍然有效。</summary>
    private const string RemoveAdsKey = "removeAds";

    private static AdsControl instance;

    public static AdsControl Instance { get { return instance; } }

    [Header("抖音小游戏 AppID（tt 开头，抖音开放平台获取）")]
    public string AppId = "";

    [Header("激励视频广告位 ID（可填多个，每次随机取一个）")]
    public List<string> videoAdIdList = new List<string>();

    [Header("插屏广告位 ID（可填多个，每次随机取一个）")]
    public List<string> interAdIdList = new List<string>();

#if UNITY_EDITOR
    [Header("仅编辑器生效：模拟广告")]
    [Tooltip("开启后编辑器里点广告不播真实广告，直接走成功回调，方便验证奖励流程；打包/真机自动走抖音广告")]
    public bool simulateAdsInEditor = true;
    [Tooltip("模拟激励视频的等待时长（秒）")]
    public float editorAdDelay = 0.4f;
#endif

    private AdManager adManager;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        EnsureAdManager();
    }

    /// <summary>
    /// 取到（没有就创建）AdManager，并把本类的配置灌进去。
    /// 广告位为空时 AdManager 内部会自动回退到默认广告位，并打 Warn 日志。
    /// </summary>
    private void EnsureAdManager()
    {
        adManager = AdManager.Instance;

        if (adManager == null)
        {
            // AddComponent 会立刻执行 AdManager.Awake（设为单例 + 跨场景常驻），
            // 但 Start 要到本帧末尾才跑，所以紧接着赋参数是安全的。
            var go = new GameObject("[AdManager]");
            adManager = go.AddComponent<AdManager>();
        }

        // 场景里已经有配好参数的 AdManager 时不覆盖，避免把已有配置冲掉
        if (string.IsNullOrEmpty(adManager.AppId))
        {
            adManager.AppId = AppId;
        }

        if ((adManager.videoAdIdList == null || adManager.videoAdIdList.Count == 0) && videoAdIdList != null)
        {
            adManager.videoAdIdList = new List<string>(videoAdIdList);
        }

        if ((adManager.interAdIdList == null || adManager.interAdIdList.Count == 0) && interAdIdList != null)
        {
            adManager.interAdIdList = new List<string>(interAdIdList);
        }
    }

    /// <summary>
    /// 播放激励视频广告。
    /// 只有完整看完才会回调 onSuccess；中途关闭、加载失败、平台未初始化都走 onFail。
    /// </summary>
    public void ShowRewardedVideoAd(Action onSuccess, Action<string> onFail = null)
    {
#if UNITY_EDITOR
        // 编辑器里 TTSDK 没有真实实现（ttsdk.dll 在 Editor 平台被禁用），
        // 直接调会抛异常、奖励永远到不了，所以这里模拟「看完广告」。
        if (simulateAdsInEditor)
        {
            Debug.LogWarning($"[广告] 编辑器模拟激励视频：{editorAdDelay:F1} 秒后直接发放奖励（真机走抖音广告）");
            StartCoroutine(SimulateRewardAd(onSuccess));
            return;
        }
#endif

        if (adManager == null)
        {
            EnsureAdManager();
        }

        if (adManager == null)
        {
            Debug.LogError("[广告] 广告管理器未初始化，无法播放激励视频");
            onFail?.Invoke("广告未初始化");
            return;
        }

        adManager.ShowRewardedVideoAd(onSuccess, onFail);
    }

#if UNITY_EDITOR
    private IEnumerator SimulateRewardAd(Action onSuccess)
    {
        // 用 Realtime 等待：即使 Time.timeScale 被置 0 也不会卡住
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, editorAdDelay));
        onSuccess?.Invoke();
    }
#endif

    /// <summary>
    /// 播放插屏广告。买了去广告内购的用户直接跳过。
    /// </summary>
    public void ShowInterstitialAd()
    {
        if (IsRemoveAds())
        {
            return;
        }

#if UNITY_EDITOR
        // 抖音插屏是原生层全屏广告，编辑器里没有渲染目标，只能确认调用时机是否正确
        Debug.LogWarning("[广告] 编辑器模拟插屏：已到达展示时机（真机/抖音开发者工具才会全屏展示）");
        return;
#endif

        if (adManager == null)
        {
            EnsureAdManager();
        }

        adManager?.ShowInterstitialAd();
    }

    /// <summary>旧拼写，保留以免漏改的调用方编译不过。</summary>
    [Obsolete("拼写已修正，请改用 ShowInterstitialAd()")]
    public void ShowInterstital()
    {
        ShowInterstitialAd();
    }

    /// <summary>
    /// 跳转抖音侧边栏（侧边栏复访）。
    ///
    /// 之所以从这里走而不是让 UI 直接调 AdManager.Instance：
    /// AdManager 是运行时才被创建出来的，UI 在它之前弹出来时 Instance 是 null，
    /// 直接点按钮就是一句 NullReferenceException，界面上表现为「点了没反应」。
    /// 这里会先补齐 AdManager 再跳，失败也一定回调 onFail。
    /// </summary>
    public void NavigateToSidebar(Action onSuccess = null, Action<string> onFail = null)
    {
        if (adManager == null)
        {
            EnsureAdManager();
        }

        if (adManager == null)
        {
            Debug.LogError("[侧边栏] 广告管理器未初始化，无法跳转侧边栏");
            onFail?.Invoke("广告未初始化");
            return;
        }

        adManager.NavigateToScene(onSuccess, onFail);
    }

    /// <summary>
    /// 侧边栏奖励的存档键。AppId 还没就绪时退化为固定键，
    /// 避免在 UI 初始化早于广告模块时抛空引用。
    /// </summary>
    public string AwardSaveKey
    {
        get
        {
            string id = AppId;
            if (string.IsNullOrEmpty(id) && adManager != null) id = adManager.AppId;
            if (string.IsNullOrEmpty(id)) id = "miniApp";
            return id + "Award";
        }
    }

    /// <summary>购买「移除广告」礼包后调用：只影响插屏，激励视频仍然可以主动观看。</summary>
    public void RemoveAds()
    {
        PlayerPrefs.SetInt(RemoveAdsKey, 1);
        PlayerPrefs.Save();
    }

    public bool IsRemoveAds()
    {
        return PlayerPrefs.GetInt(RemoveAdsKey, 0) == 1;
    }
}
