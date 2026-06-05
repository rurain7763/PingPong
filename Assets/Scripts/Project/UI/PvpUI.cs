using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PvpUI : StaticUI
{
    [Reference("Time_Score/Text_Time")] public TimeText elapsedTime;
    [Reference("Ability_Info")] public RectTransform abilityInfoAnchor;
    [Reference("Ability_Info")] public CharacterAbilitySlot[] abilitySlots;
    [Reference("Slider_CR")] public CombatReadinessSlider combatReadinessSlider;
    [Reference("Text_Notify")] public TMP_Text notifyText;

    int validAbilityCount = 0;

    public void SetElapsedTime(float timeInSeconds)
    {
        elapsedTime.SetTime(timeInSeconds);
    }

    public void SetAbilityInfos(IReadOnlyList<Ability> abilities, Action<CharacterAbilitySlot> onClick)
    {
        validAbilityCount = 0;
        for (int i = 0; i < abilitySlots.Length; i++)
        {
            var slot = abilitySlots[i];
            if (i < abilities.Count)
            {
                var ability = abilities[i] as CharacterAbility;

                slot.SetAbility(ability);
                slot.SetFocused(false);
                slot.SetOnClick(() => onClick?.Invoke(slot));
                slot.gameObject.SetActive(true);

                validAbilityCount++;
            }
            else
            {
                slot.gameObject.SetActive(false);
            }
        }
    }

    public void SetActiveAbilityInfo(bool isActive)
    {
        abilityInfoAnchor.gameObject.SetActive(isActive);
    }

    public void PlayAbilityIconsAnim(Action onComplete = null)
    {
        StartCoroutine(PlayAbilityIconAnimCo(onComplete));
    }

    IEnumerator PlayAbilityIconAnimCo(Action onComplete)
    {
        for (int i = 0; i < validAbilityCount; i++)
        {
            var slot = abilitySlots[i];

            slot.gameObject.SetActive(false);
        }

        yield return new WaitForEndOfFrame();

        Sequence totalSeq = DOTween.Sequence();

        for (int i = 0; i < validAbilityCount; i++)
        {
            var slot = abilitySlots[i];
            var rectTransform = slot.transform as RectTransform;

            slot.gameObject.SetActive(true);
            rectTransform.localScale = Vector3.zero;

            var slotSeqScale = rectTransform
                .DOScale(Vector3.one, 0.1f)
                .SetEase(Ease.OutBack)
                .SetDelay(i * 0.05f);

            var slotSeqRot = rectTransform
                .DORotate(new Vector3(0, 0, 0), 0.1f)
                .From(new Vector3(0, 0, 5.0f))
                .SetEase(Ease.OutBack)
                .SetDelay(i * 0.05f);

            totalSeq.Join(slotSeqScale);
            totalSeq.Join(slotSeqRot);
        }

        yield return totalSeq.WaitForCompletion();

        onComplete?.Invoke();
    }

    public void SetActiveCombatReadinessSlider(bool isActive)
    {
        combatReadinessSlider.gameObject.SetActive(isActive);
    }

    public void SetCombatReadinessList(IReadOnlyList<CombatReadiness> combatReadinessList)
    {
        combatReadinessSlider.Clear();
        combatReadinessSlider.SetCombatReadinessList(combatReadinessList);
    }

    public void UpdateCombatReadinessesSlider(IReadOnlyList<NetCombatReadiness> netCombatReadinessList)
    {
        combatReadinessSlider.UpdateCombatReadinessesSlider(netCombatReadinessList);
    }

    public void PlaySelectHeroesStateNotifyAnim(Action onComplete)
    {
        notifyText.gameObject.SetActive(true);
        notifyText.text = "Select Heroes!";

        var seq = DOTween.Sequence();
        seq.Append(notifyText.DOFade(0.3f, 0.5f));
        seq.Append(notifyText.DOFade(1f, 0.5f));
        seq.SetLoops(3, LoopType.Yoyo);
        seq.OnComplete(() =>
        {
            notifyText.gameObject.SetActive(false);
            onComplete?.Invoke();
        });
    }

    public void PlaySelectYourHeroNotifyAnim(Action onComplete)
    {
        notifyText.gameObject.SetActive(true);
        notifyText.text = "Select Your Hero!";

        var seq = DOTween.Sequence();
        seq.Append(notifyText.DOFade(0.3f, 0.5f));
        seq.Append(notifyText.DOFade(1f, 0.5f));
        seq.SetLoops(3, LoopType.Yoyo);
        seq.OnComplete(() =>
        {
            notifyText.gameObject.SetActive(false);
            onComplete?.Invoke();
        });
    }

    public void SetActiveOpponentSelectingHeroNotify(bool isActive)
    {
        if (isActive)
        {
            notifyText.gameObject.SetActive(true);
            notifyText.text = "Opponent is Selecting Hero...";

            var seq = DOTween.Sequence();
            seq.Append(notifyText.DOFade(0.3f, 0.5f));
            seq.Append(notifyText.DOFade(1f, 0.5f));
            seq.SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            notifyText.gameObject.SetActive(false);
        }
    }
}
