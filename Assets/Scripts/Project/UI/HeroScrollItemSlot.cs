using Gpm.Ui;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroScrollItemSlotData : InfiniteScrollData
{
    public CharacterData CharactData;
    public UserHeroData UserHeroData;
    public bool IsSelected;
    public Action<HeroScrollItemSlot> OnClick;
}

public class HeroScrollItemSlot : InfiniteScrollItem
{
    [Reference("Text_Name")] public TextMeshProUGUI nameText;
    [Reference("Mask/Character")] public Image heroIconImg;
    [Reference("Frame_Focus")] public Image focusImg;
    [Reference("Slider/Level/Text_Level")] public TextMeshProUGUI levelText;
    [Reference("Button")] public Button button;

    CharacterData characterData;
    UserHeroData userHeroData;

    Action<HeroScrollItemSlot> onClick;

    void Awake()
    {
        button.onClick.AddListener(OnClick);
    }

    override public void UpdateData(InfiniteScrollData scrollData)
    {
        base.UpdateData(scrollData);

        HeroScrollItemSlotData data = scrollData as HeroScrollItemSlotData;
        if (data == null)
        {
            Logger.Warn("HeroScrollItemSlot UpdateData fail, data is not HeroScrollItemSlotData");
            return;
        }

        characterData = data.CharactData;
        userHeroData = data.UserHeroData;

        if (characterData != null)
        {
            nameText.text = characterData.Name;

            if (PP.ResourcesSys.TryGetSprite(Local.GetCharacterIconPath(characterData.ID), out Sprite spr))
            {
                heroIconImg.sprite = spr;
            }
        }
        else
        {
            // TODO: Handle missing character data
        }

        if (data.CharactData != null)
        {
            levelText.text = $"{userHeroData.Level}";
        }
        else
        {
            levelText.text = "0";
        }

        onClick = data.OnClick;

        SetFocus(data.IsSelected);
    }

    public void SetFocus(bool focus)
    {
        focusImg.gameObject.SetActive(focus);
    }

    public void OnClick()
    {
        onClick?.Invoke(this);
        PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
    }

    public CharacterData GetCharacterData()
    {
        return characterData;
    }

    public UserHeroData GetUserHeroData()
    {
        return userHeroData;
    }
}