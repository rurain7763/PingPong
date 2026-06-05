using System;
using TMPro;
using UnityEngine.UI;

public class MessagePopupUI : PopupUI
{
    [Reference("Popup/Text_Title")] public TMP_Text titleText;
    [Reference("Popup/Text_Info")] public TMP_Text messageText;
    [Reference("Popup/Button_Ok")] public Button okButton;

    Action onClickOk;

    void Awake()
    {
        okButton.onClick.AddListener(() => {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClickOk?.Invoke();
            CloseThis();
        });
    }

    public void SetTitle(string title)
    {
        titleText.text = title;
    }

    public void SetMessage(string message)
    {
        messageText.text = message;
    }

    public void SetOnClickOk(Action onClick) {
        onClickOk = onClick;
    }
}