using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class UIGameFail : UIDialog
{
    public Button btnReplay;
    public Button btnHome;

    private void Start()
    {
        btnReplay.onClick.AddListener(OnReplay);
        btnHome.onClick.AddListener(OnClose);
    }

    private void OnReplay()
    {
        Hide();
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        HeartManager.Instance.SpendHeart();
        GameManager.Instance.RePlay();
        HideWithEffect();
    }

    private void OnClose()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        HeartManager.Instance.SpendHeart();
        Hide();
        GameManager.Instance.ReturnToHome();
    }

    public override void Show()
    {
        base.Show();
    }

}