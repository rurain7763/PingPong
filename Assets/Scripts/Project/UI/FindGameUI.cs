using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FindGameUI : PopupUI
{
    [Reference("Popup/Text_Title")] public TextMeshProUGUI titleText;
    [Reference("Popup/FindGameGos")] public GameObject findGameGos;
    [Reference("Popup/FindGameGos/Button_Ok")] public Button okButton;
    [Reference("Popup/FindGameGos/Button_Cancel")] public Button cancelButton;
    [Reference("Popup/FindGameSuccessGos")] public GameObject findGameSuccessGos;

    public void SetOnClickOkButton(Action onClick)
    {
        okButton.onClick.RemoveAllListeners();
        okButton.onClick.AddListener(() =>
        {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetOnClickCancelButton(Action onClick)
    {
        cancelButton.onClick.RemoveAllListeners();
        cancelButton.onClick.AddListener(() =>
        {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetFindingGameState(bool isFinding)
    {
        titleText.text = isFinding ? "Finding Game" : "Game Found";
        findGameGos.SetActive(isFinding);
        findGameSuccessGos.SetActive(!isFinding);
    }
}
