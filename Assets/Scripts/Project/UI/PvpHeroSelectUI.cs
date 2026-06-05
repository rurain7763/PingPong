using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Gpm.Ui;
using System;

public class PvpHeroSelectUI : PopupUI
{
    [Reference("Top/Button_Show")] public Button showButton;
    [Reference("Top/Button_Hide")] public Button hideButton;
    [Reference("ScrollRect")] public InfiniteScroll heroListScroll;
    [Reference("Button_Select")] public Button selectButton;

    RectTransform rectTransform;

    bool doNotDisturb = false;

    HeroScrollItemSlot selectedItemSlot;

    public override void OnOpen(Transform parent)
    {
        base.OnOpen(parent);

        rectTransform = transform as RectTransform;

        SetShowHideButtons();
        SetHeroListScroll();
    }

    void SetShowHideButtons()
    {
        showButton.gameObject.SetActive(false);
        hideButton.gameObject.SetActive(true);

        showButton.onClick.AddListener(() => {
            if (doNotDisturb)
            {
                return;
            }

            doNotDisturb = true;
            showButton.gameObject.SetActive(false);
            hideButton.gameObject.SetActive(true);
            DOTween.To(() => rectTransform.anchoredPosition, p => rectTransform.anchoredPosition = p, new Vector2(0, 0), 0.25f).onComplete += () => doNotDisturb = false;
        });

        // TODO: -560 is magic number so we need to fix it later because of different screen sizes
        hideButton.onClick.AddListener(() => {
            if (doNotDisturb)
            {
                return;
            }

            doNotDisturb = true;
            showButton.gameObject.SetActive(true);
            hideButton.gameObject.SetActive(false);
            DOTween.To(() => rectTransform.anchoredPosition, p => rectTransform.anchoredPosition = p, new Vector2(0, -1280), 0.25f).onComplete += () => doNotDisturb = false;
        });
    }

    void SetHeroListScroll()
    {
        heroListScroll.Clear();

        var characterTable = PP.AppDataSys.GetTable<CharacterDataTable>();
        var userHeroTable = PP.UserDataSys.GetTable<UserHeroDataTable>();
        for (int i = 0; i < characterTable.CharacterDatas.Count; i++)
        {
            var charData = characterTable.CharacterDatas[i];
            var userHeroData = userHeroTable.GetUserHeroData(charData.ID);

            HeroScrollItemSlotData data = new HeroScrollItemSlotData();
            data.CharactData = charData;
            data.UserHeroData = userHeroData;
            data.IsSelected = false;
            data.OnClick = (itemSlot) =>
            {
                if (selectedItemSlot != null)
                {
                    selectedItemSlot.SetFocus(false);
                }

                selectedItemSlot = itemSlot;
                selectedItemSlot.SetFocus(true);
            };

            heroListScroll.InsertData(data);
        }
    }

    public void SetOnClickSelect(Action<CharacterData, UserHeroData> onClick)
    {
        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() => {
            if (selectedItemSlot == null)
            {
                return;
            }

            onClick?.Invoke(selectedItemSlot.GetCharacterData(), selectedItemSlot.GetUserHeroData());
        });
    }
}