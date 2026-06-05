using Coffee.UIExtensions;
using Spine.Unity;
using System;
using UnityEngine;

public class AbilityCutsceneUI : PopupUI
{
    [Serializable]
    struct Cutscene
    {
        public GameObject root;
        public SkeletonGraphic characterSkeleton;
        public UIParticle vfx;
    }

    [SerializeField] private Cutscene leftSideCutscene;
    [SerializeField] private Cutscene rightSideCutscene;

    private void Awake()
    {
        leftSideCutscene.root.SetActive(false);
        rightSideCutscene.root.SetActive(false);
    }

    public void PlayLeftCutscene(uint characterId)
    {
        PlaySideCutscene(leftSideCutscene, characterId);
    }

    public void PlayRightCutscene(uint characterId)
    {
        PlaySideCutscene(rightSideCutscene, characterId);
    }

    private void PlaySideCutscene(Cutscene cutscene, uint characterId)
    {
        if (PP.ResourcesSys.TryGetResource(Local.GetCharacterSkeletonData(characterId), out SkeletonDataAsset skeletonData))
        {
            cutscene.characterSkeleton.skeletonDataAsset = skeletonData;
            cutscene.characterSkeleton.initialSkinName = "S00"; // TODO: Set skin based on heroData later
            cutscene.characterSkeleton.Initialize(true);
            cutscene.characterSkeleton.MatchRectTransformWithBounds();
            cutscene.characterSkeleton.transform.localScale = new Vector3(2.5f, 2.5f, 1f);
            cutscene.characterSkeleton.AnimationState.SetAnimation(0, "Win", true);
        }

        cutscene.root.SetActive(true);

        PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Beam));
        cutscene.vfx.Play();
    }
}