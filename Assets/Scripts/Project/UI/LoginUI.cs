using System;
using TMPro;
using UnityEngine.UI;

public class LoginUI : PopupUI
{
    [Reference("Popup/InputField_ID")] public TMP_InputField idInputField;
    [Reference("Popup/InputField_Pssword")] public TMP_InputField passwordInputField;
    [Reference("Popup/Button_SignUp")] public Button signUpButton;
    [Reference("Popup/Button_Blue")] public Button loginButton;

    Action<string, string, string> onClickSignUp;

    private void Awake()
    {
        signUpButton.onClick.AddListener(() => {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));

            var ui = PP.UISys.OpenPopup<SignUpUI>();
            ui.SetOnClickSignUp((id, nickname, password) => {
                onClickSignUp?.Invoke(id, nickname, password);
                ui.CloseThis();
            });
        });
    }

    public void SetOnClickLogin(Action<string, string> onClick)
    {
        loginButton.onClick.RemoveAllListeners();
        loginButton.onClick.AddListener(() =>
        {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke(idInputField.text, passwordInputField.text);
        });
    }

    public void SetInteractableLoginButton(bool enable)
    {
        loginButton.interactable = enable;
    }

    public void SetOnClickSignUp(Action<string, string, string> onClick)
    {
        onClickSignUp = onClick;
    }
}