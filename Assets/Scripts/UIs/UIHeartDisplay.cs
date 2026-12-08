using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHeartDisplay : UIPanel
{
    [SerializeField] private Text heartValueText;
    [SerializeField] private GameObject timerObject;
    [SerializeField] private Text timerText;
    [SerializeField] private GameObject fullText;

    private void Start()
    {
        UpdateHeartUI();
        InvokeRepeating(nameof(UpdateTimer), 1f, 1f);
    }

    /// <summary>
    /// Update UI Heart on status bar
    /// </summary>
    public void UpdateHeartUI()
    {
        int currentHeart = HeartManager.Instance.GetHeart();
        
        // Check if infinite heart is active
        if (HeartManager.Instance.IsInfiniteHeartActive())
        {
            heartValueText.text = "∞"; // Display infinity symbol
            fullText.SetActive(false); // Hide full text when infinite heart is active
            timerObject.SetActive(true);
            UpdateInfiniteTimer();
        }
        else
        {
            heartValueText.text = currentHeart.ToString();

            if (currentHeart >= 5)
            {
                fullText.SetActive(true);
                timerObject.SetActive(false);
            }
            else
            {
                fullText.SetActive(false);
                timerObject.SetActive(HeartManager.Instance.HasHeartTimer());

                if (timerObject.activeSelf)
                {
                    UpdateTimer();
                }
            }
        }
    }

    private void UpdateTimer()
    {
        int remainingTime = HeartManager.Instance.GetHeartTimer();
        timerText.text = FormatTime(remainingTime);

        if (remainingTime <= 0)
        {
            HeartManager.Instance.AddHeart();
            UpdateHeartUI();
        }
    }

    private void UpdateInfiniteTimer()
    {
        int remainingTime = HeartManager.Instance.GetInfiniteHeartRemainingTime();
        int hours = remainingTime / 3600;
        int minutes = (remainingTime % 3600) / 60;
        int seconds = remainingTime % 60;

        if (hours > 0)
        {
            timerText.text = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
        }
        else
        {
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private string FormatTime(int seconds)
    {
        int minutes = seconds / 60;
        int sec = seconds % 60;
        return $"{minutes:D2}:{sec:D2}";
    }
}
