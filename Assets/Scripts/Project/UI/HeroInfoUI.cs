using Spine.Unity;
using System;
using UnityEngine.UI;

public class HeroInfoUI : PopupUI
{
    [Reference("Group_Center/Character/Skeleton_Character")] public SkeletonGraphic heroSkeletonGraphic;
    [Reference("Group_Center/BottomMenu/Button_Equipment")] public Button equipmentButton;
    [Reference("Group_Center/Button_Next")] public Button nextButton;
    [Reference("Group_Center/Button_Previous")] public Button previousButton;
    [Reference("Top/Button_Back")] public Button backButton;

    CharacterData characterData;
    UserHeroData heroData;

    Action<CharacterData, UserHeroData, Equipment> onClickEquip;

    void Awake()
    {
        backButton.onClick.AddListener(() => {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            CloseThis();
        });
    }

    public void SetHero(CharacterData characterData, UserHeroData heroData)
    {
        this.characterData = characterData;
        this.heroData = heroData;

        if (PP.ResourcesSys.TryGetResource(Local.GetCharacterSkeletonData(characterData.ID), out SkeletonDataAsset skeletonData))
        {
            heroSkeletonGraphic.skeletonDataAsset = skeletonData;
            heroSkeletonGraphic.initialSkinName = "S00"; // TODO: Set skin based on heroData later
            heroSkeletonGraphic.Initialize(true);
            heroSkeletonGraphic.MatchRectTransformWithBounds();
            heroSkeletonGraphic.transform.localScale = new UnityEngine.Vector3(3, 3, 1);
            heroSkeletonGraphic.AnimationState.SetAnimation(0, "Idle", true);
        }

        equipmentButton.onClick.RemoveAllListeners();
        equipmentButton.onClick.AddListener(() =>
        {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));

            var equipmentUI = PingPong.Instance.UISys.OpenPopup<HeroEquipmentUI>();
            equipmentUI.SetHero(characterData, heroData);
            equipmentUI.SetOnClickEquip(onClickEquip);
        });
    }

    public void SetOnClickEquip(Action<CharacterData, UserHeroData, Equipment> action)
    {
        onClickEquip = action;
    }

    public void SetOnClickNext(Action action)
    {
        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(() =>
        {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            action?.Invoke();
        });
    }

    public void SetOnClickPrevious(Action action)
    {
        previousButton.onClick.RemoveAllListeners();
        previousButton.onClick.AddListener(() =>
        {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            action?.Invoke();
        });
    }
}