using System;
using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 侧边栏弹窗
/// </summary>
public class AdSliderBar : MonoBehaviour
{
    private static AdSliderBar instance;
    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnConfirm;
    [SerializeField] private GameObject awardPanel;
    private Action onCompleted;
    private bool showAward = false; 

    public static void Show(Action callBack)
    {
        if (instance == null)
        {
            // 加载 AdConfirm 预制体
            GameObject prefab = Resources.Load<GameObject>("AdSliderBar");
            if (prefab == null)
            {
                Debug.LogError("AdSliderBar 预制体未找到，请确保其位于 Resources 文件夹中。");
                return;
            }

            // 实例化 AdConfirm
            GameObject adConfirmInstance = Instantiate(prefab);
            instance = adConfirmInstance.GetComponent<AdSliderBar>();

            if (instance == null)
            {
                Debug.LogError("AdConfirm 脚本未附加到预制体上，请检查预制体设置。");
                Destroy(adConfirmInstance);
                return;
            }
        }

        // 设置回调并显示弹窗
        instance.onCompleted = callBack;
        instance.gameObject.SetActive(true);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        gameObject.SetActive(false);
        btnClose?.onClick.AddListener(this.OnClose);
        btnConfirm?.onClick.AddListener(this.OnConfirm);

        // 预制体里的按钮如果没挂上，点「进入侧边栏」会完全没反应，
        // 这里直接报错，省得在真机上靠猜。
        if (btnConfirm == null) Debug.LogError("[侧边栏] AdSliderBar 预制体的 btnConfirm 没有绑定，确认按钮点不动");
        if (btnClose == null) Debug.LogWarning("[侧边栏] AdSliderBar 预制体的 btnClose 没有绑定");
    }

    private void OnEnable()
    {
        // 如果超过24小时 不显示awardPanel：
        this.showAward = this.CheckAwardState();
        if (this.awardPanel != null)
        {
            this.awardPanel.SetActive(this.showAward);
        }
    }

    private void OnClose()
    {
        this.gameObject.SetActive(false);
    }

    private void OnConfirm()
    {
        this.OnClose();

        if (!this.showAward)
        {
            Debug.Log("上次领取奖励未满24小时");
        }

        // showAward 在这一帧之后就无意义了，先抓到局部变量里，回调里用快照。
        bool awardThisTime = this.showAward;

        if (AdsControl.Instance == null && AdManager.Instance == null)
        {
            Debug.LogError("[侧边栏] 广告模块还没起来（AdsControl / AdManager 都是空），无法跳转侧边栏");
            return;
        }

        Action onSuccess = () =>
        {
            Debug.Log("进入侧边栏成功！");
            if (!awardThisTime) return;

            onCompleted?.Invoke();
            PlayerPrefs.SetString(this.GetAwardKey(), DateTime.UtcNow.ToString("o")); // ISO 8601
            PlayerPrefs.Save();
        };

        Action<string> onFail = (msg) =>
        {
            Debug.LogWarning($"[侧边栏] 跳转失败：{msg}");
        };

        if (AdsControl.Instance != null)
        {
            AdsControl.Instance.NavigateToSidebar(onSuccess, onFail);
        }
        else
        {
            AdManager.Instance.NavigateToScene(onSuccess, onFail);
        }
    }

    private string GetAwardKey()
    {
        // 必须和老版本保持同一个键（AppId + "Award"），否则用户已有的领取记录会失效。
        string appId = null;

        if (AdsControl.Instance != null)
        {
            appId = AdsControl.Instance.AppId;
        }

        if (string.IsNullOrEmpty(appId) && AdManager.Instance != null)
        {
            appId = AdManager.Instance.AppId;
        }

        return (string.IsNullOrEmpty(appId) ? "miniApp" : appId) + "Award";
    }

    private bool CheckAwardState()
    {
        string awardKey = this.GetAwardKey();
        string lastDisplayTimeStr = PlayerPrefs.GetString(awardKey, null);
        if (string.IsNullOrEmpty(lastDisplayTimeStr))
        {
            return true;
        }
        if (DateTime.TryParse(lastDisplayTimeStr, out DateTime lastDisplayTime))
        {
            TimeSpan timeSinceLastDisplay = DateTime.UtcNow - lastDisplayTime;
            return timeSinceLastDisplay.TotalHours >= 24;
        }
        return true;
    }
}
