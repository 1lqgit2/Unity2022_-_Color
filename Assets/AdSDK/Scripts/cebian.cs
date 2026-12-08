using System;
using UnityEngine;
using UnityEngine.UI;
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;

/// <summary>
/// 侧边栏引导弹窗。
///
/// 旧版本的问题：按钮的 OnClick 在预制体里是空的，脚本也没挂在 cebianPanel 上，
/// 所以点「前往侧边栏」完全没有任何反应。
/// 现在由脚本自己找按钮、自己绑事件，即使预制体上漏绑也能正常工作。
/// </summary>
public class cebian : MonoBehaviour
{
    [Tooltip("「前往侧边栏」按钮，留空会自动按名字查找")]
    public Button btn_Go;

    [Tooltip("关闭按钮，留空会自动按名字查找")]
    public Button btn_Close;

    // 平台回调可能迟迟不回，用冷却时间代替 bool 锁，避免永久卡死
    private float lastClickTime = -10f;
    private const float CLICK_COOLDOWN = 1.2f;

    private void Awake()
    {
        BindButtons();
    }

    private void OnEnable()
    {
        // 面板每次显示都补一次绑定，防止重载/序列化丢失导致按钮又变哑巴
        BindButtons();
    }

    private void BindButtons()
    {
        if (btn_Go == null)
        {
            btn_Go = FindButton("go", "前往侧边栏");
        }

        if (btn_Close == null)
        {
            btn_Close = FindButton("close", null);
        }

        if (btn_Go != null)
        {
            btn_Go.onClick.RemoveListener(NavigateToSideBar);
            btn_Go.onClick.AddListener(NavigateToSideBar);
        }
        else
        {
            Debug.LogError("[侧边栏] 没找到「前往侧边栏」按钮，点击不会有任何反应，请检查 cebianPanel 预制体");
        }

        if (btn_Close != null)
        {
            btn_Close.onClick.RemoveListener(Close);
            btn_Close.onClick.AddListener(Close);
        }
    }

    private Button FindButton(string goName, string childText)
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].name == goName)
            {
                return buttons[i];
            }
        }

        if (!string.IsNullOrEmpty(childText))
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                Text label = buttons[i].GetComponentInChildren<Text>(true);
                if (label != null && !string.IsNullOrEmpty(label.text) && label.text.Contains(childText))
                {
                    return buttons[i];
                }
            }
        }

        return null;
    }

    /// <summary>
    /// 跳转到抖音侧边栏。目前平台只支持 scene = "sidebar"。
    /// </summary>
    public void NavigateToSideBar()
    {
        if (Time.unscaledTime - lastClickTime < CLICK_COOLDOWN)
        {
            Debug.Log("[侧边栏] 上一次跳转还没结束，忽略这次点击");
            return;
        }
        lastClickTime = Time.unscaledTime;

        try
        {
            var data = new JsonData { ["scene"] = "sidebar" };
            Debug.Log("[侧边栏] 调用 TT.NavigateToScene，scene=sidebar");

            TT.NavigateToScene(data,
                () =>
                {
                    Debug.Log("[侧边栏] 跳转成功");
                    Close();
                },
                () =>
                {
                    Debug.Log("[侧边栏] 调用结束（complete）");
                },
                (errCode, errMsg) =>
                {
                    Debug.LogError($"[侧边栏] 跳转失败 errCode={errCode} errMsg={errMsg}。" +
                                   "常见原因：小游戏未上线、后台未开通侧边栏能力、抖音客户端版本过低、或当前抖音不是通过侧边栏进入");
                });
        }
        catch (Exception e)
        {
            Debug.LogError("[侧边栏] 调用异常：" + e);
        }
    }

    /// <summary>
    /// 关闭弹窗。绑定在预制体的 close 按钮上，也可以被外部调用。
    /// </summary>
    public void Close()
    {
        gameObject.SetActive(false);
    }
}
