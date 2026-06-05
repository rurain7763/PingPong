using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : StaticUI
{
    [SerializeField, Reference("StatusBar_Group/Stats_Gold/Text_Value")] private IntegralNumberText goldText;
    [SerializeField, Reference("StatusBar_Group/Stats_Gem/Text_Value")] private IntegralNumberText gemText;
    [Reference("Button_Settings")] public Button settingsButton;
    [Reference("Bottom/Button_Battle")] public Button battleButton;
    [Reference("Bottom/Button_Battle/Text_Battle")] public GameObject battleButtonGo;
    [Reference("Bottom/Button_Battle/Text_Search")] public GameObject battleSearchGo;
    [Reference("User_Info/Text_Nickname")] public TMP_Text nicknameText;
    [Reference("Bottom/MainMenu/Button_Heroes")] public Button heroesButton;
    [Reference("Button_Chat")] public Button chatButton;
    [SerializeField, Reference("SideSubMenu/Button_Inbox")] private Button inboxButton;

    public override void OnOpen(Transform parent)
    {
        base.OnOpen(parent);

        nicknameText.text = PP.UserDataSys.Info.NickName;
    }

    public void SetGolds(ulong golds)
    {
        goldText.SetNumber(golds);
    }

    public void SetGems(ulong gems)
    {
        gemText.SetNumber(gems);
    }

    public void SetOnClickSettings(Action onClick)
    {
        settingsButton.onClick.RemoveAllListeners();
        settingsButton.onClick.AddListener(() => {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetOnClickBattle(Action onClick)
    {
        battleButton.onClick.RemoveAllListeners();
        battleButton.onClick.AddListener(() => {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetFindingGameState(bool isFinding)
    {
        battleButtonGo.SetActive(!isFinding);
        battleSearchGo.SetActive(isFinding);
    }

    public void SetOnClickHeroes(Action onClick)
    {
        heroesButton.onClick.RemoveAllListeners();
        heroesButton.onClick.AddListener(() =>
        {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetOnClickChat(Action onClick)
    {
        chatButton.onClick.RemoveAllListeners();
        chatButton.onClick.AddListener(() =>
        {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetOnClickInbox(Action onClick)
    {
        inboxButton.onClick.RemoveAllListeners();
        inboxButton.onClick.AddListener(() =>
        {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }
}