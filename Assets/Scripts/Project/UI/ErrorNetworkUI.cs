using System;
using UnityEngine;
using UnityEngine.UI;

public class ErrorNetworkUI : PopupUI
{
    [Reference("Popup/Root_Alert")] public GameObject alertRoot;
    [Reference("Popup/Image_Retry")] public GameObject retryRoot;
    [Reference("Popup/Root_Alert/Button_Ok")] public Button okButton;

    public void SetAlertMode()
    {
        alertRoot.SetActive(true);
        retryRoot.SetActive(false);
    }

    public void SetRetryMode()
    {
        alertRoot.SetActive(false);
        retryRoot.SetActive(true);
    }

    public void SetOnClickOk(Action onClick)
    {
        okButton.onClick.RemoveAllListeners();
        okButton.onClick.AddListener(() => { onClick?.Invoke(); });
    }
}
