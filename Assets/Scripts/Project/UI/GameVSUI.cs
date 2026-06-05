using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameVSUI : PopupUI
{
    [Reference("Root_A_Side/Text_PlayerName")] public TMP_Text aSidePlayerNameText;
    [Reference("Root_B_Side/Text_PlayerName")] public TMP_Text bSidePlayerNameText;

    public void SetASidePlayerName(string name)
    {
        aSidePlayerNameText.text = name;
    }

    public void SetBSidePlayerName(string name)
    {
        bSidePlayerNameText.text = name;
    }
}
