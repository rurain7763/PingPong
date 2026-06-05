using Gpm.Ui;
using System;
using UnityEngine;
using UnityEngine.UI;

public class HeroListUI : PopupUI
{
    [Reference("Top/Button_Back")] public Button backButton;
    [Reference("ScrollRect")] public InfiniteScroll heroListScroll;

    int currentHeroInfoIndex = -1;

    Action<CharacterData, UserHeroData, Equipment> onClickEquip;

    void Awake()
    {
        backButton.onClick.AddListener(() =>
        {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            CloseThis();
        });
    }

    public override void OnOpen(Transform parent)
    {
        base.OnOpen(parent);

        SetHeroListScroll();
    }

    void SetHeroListScroll()
    {
        heroListScroll.Clear();

        var characterTable = PP.AppDataSys.GetTable<CharacterDataTable>();
        var userHeroTable = PP.UserDataSys.GetTable<UserHeroDataTable>();
        for (int i = 0; i < characterTable.CharacterDatas.Count; i++)
        {
            var characterData = characterTable.CharacterDatas[i];
            var userHeroData = userHeroTable.GetUserHeroData(characterData.ID);

            int index = i;

            HeroScrollItemSlotData data = new HeroScrollItemSlotData();
            data.CharactData = characterData;
            data.UserHeroData = userHeroData;
            data.IsSelected = false;
            data.OnClick = (itemSlot) => {
                var heroInfoUI = PingPong.Instance.UISys.OpenPopup<HeroInfoUI>();
                heroInfoUI.SetHero(characterData, userHeroData);
                heroInfoUI.SetOnClickEquip(onClickEquip);
                heroInfoUI.SetOnClickNext(() =>
                {
                    currentHeroInfoIndex = Helper.NextRepeat(currentHeroInfoIndex, heroListScroll.GetDataCount());
                    var data = heroListScroll.GetData(currentHeroInfoIndex) as HeroScrollItemSlotData;
                    heroInfoUI.SetHero(data.CharactData, data.UserHeroData);
                });
                heroInfoUI.SetOnClickPrevious(() =>
                {
                    currentHeroInfoIndex = Helper.PreviousRepeat(currentHeroInfoIndex, heroListScroll.GetDataCount());
                    var data = heroListScroll.GetData(currentHeroInfoIndex) as HeroScrollItemSlotData;
                    heroInfoUI.SetHero(data.CharactData, data.UserHeroData);
                });

                currentHeroInfoIndex = index;
            };

            heroListScroll.InsertData(data);
        }
    }

    public void SetOnClickEquip(Action<CharacterData, UserHeroData, Equipment> action)
    {
        onClickEquip = action;
    }
}