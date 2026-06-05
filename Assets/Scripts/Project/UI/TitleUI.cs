using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TitleUI : StaticUI
{
    [Reference("WelcomeGos")] public GameObject welcomeGo;
    [Reference("Background")] public Button backgroundImg;
    [Reference("Slider_LoadingBar")] public Slider loadingProgressBar;
    [Reference("Slider_LoadingBar/Text")] public TextMeshProUGUI loadingProgressText;

    public void SetActiveWelcome(bool isActive)
    {
        welcomeGo.SetActive(isActive);
    }

    public void SetActiveLodingPorgressBar(bool isActive)
    {
        loadingProgressBar.gameObject.SetActive(isActive);
    }

    public void SetOnClickBackground(Action onClick)
    {
        backgroundImg.onClick.RemoveAllListeners();
        backgroundImg.onClick.AddListener(() => {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetLodingProgressBar(float progress)
    {
        loadingProgressBar.value = progress;
        loadingProgressText.text = $"{(int)(progress * 100)}%";
    }
}