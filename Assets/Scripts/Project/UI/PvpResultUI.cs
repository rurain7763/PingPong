using System;
using UnityEngine.UI;

public class PvpResultUI : PopupUI
{
    [Reference("Button_Claim")] public Button claimButton;

    public void SetOnClickClaimButton(Action action)
    {
        claimButton.onClick.RemoveAllListeners();
        claimButton.onClick.AddListener(() => {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            action?.Invoke();
        });
    }
}