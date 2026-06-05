using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingUI : PopupUI
{
    [Reference("Slider_LoadingBar")] public Slider slider;
    [Reference("Slider_LoadingBar/Text_Load_Value")] public TextMeshProUGUI progressText;

    public void SetProgress(float progress)
    {
        slider.value = progress;
        progressText.text = $"Loading...{(int)(progress * 100)}%";
    }
}