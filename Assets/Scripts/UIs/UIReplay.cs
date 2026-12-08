using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIReplay : UIDialog
{
    public Button replayBtn;
    public Button closeBtn;
    // Start is called before the first frame update
    void Start()
    {
        replayBtn.onClick.AddListener(OnReplayBtnClick);
        closeBtn.onClick.AddListener(OnCloseBtnClick);
    }

    private void OnCloseBtnClick()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        GameManager.Instance.ResumeTimer();
        Hide();
    }

    private void OnReplayBtnClick()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        Hide();
        HeartManager.Instance.SpendHeart();
        GameManager.Instance.RePlay();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
