using System;
using TMPro;
using UnityEngine.UI;

public class SignUpUI : PopupUI
{
    [Reference("Popup/InputFields/InputField_ID")] public TMP_InputField idInputField;
    [Reference("Popup/InputFields/InputField_Nickname")] public TMP_InputField nicknameInputField;
    [Reference("Popup/InputFields/InputField_Password")] public TMP_InputField passwordInputField;
    [Reference("Popup/Button_SignUp")] public Button signUpButton;
    [Reference("Popup/Button_Close")] public Button closeButton;

    private void Awake()
    {
        closeButton.onClick.AddListener(() =>
        {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            uiSystem.ClosePopup(this);
        });
    }

    public void SetOnClickSignUp(Action<string, string, string> onClick)
    {
        signUpButton.onClick.RemoveAllListeners();
        signUpButton.onClick.AddListener(() =>
        {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke(idInputField.text, nicknameInputField.text, passwordInputField.text);
        });
    }
}
