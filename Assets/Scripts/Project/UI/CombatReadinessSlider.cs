using System.Collections.Generic;
using UnityEngine;

public class CombatReadinessSlider : MonoBehaviour
{
    public RectTransform sliderTransform;
    public CharacterBadge badgePrefab;

    List<CharacterBadge> badgeList = new();
    Dictionary<ulong, CharacterBadge> badgeDict = new();

    public void SetCombatReadinessList(IReadOnlyList<CombatReadiness> combatReadinessList)
    {
        for (int i = 0; i < combatReadinessList.Count; i++)
        {
            var combatReadiness = combatReadinessList[i];

            var badgeObj = Instantiate(badgePrefab, sliderTransform);
            
            var badgeRect = badgeObj.transform as RectTransform;
            badgeRect.anchorMin = new Vector2(0, 0.5f);
            badgeRect.anchorMax = new Vector2(0, 0.5f);

            badgeObj.SetCharacter(combatReadiness.Character.ID);

            SetPosition(combatReadiness.Value, badgeObj);
            combatReadiness.OnReadinessChanged += () => SetPosition(combatReadiness.Value, badgeObj);

            badgeList.Add(badgeObj);
        }
    }

    public void UpdateCombatReadinessesSlider(IReadOnlyList<NetCombatReadiness> netCombatReadinessList)
    {
        SortedDictionary<float, CharacterBadge> sorted = new();
        for (int i = 0; i < netCombatReadinessList.Count; i++)
        {
            var netCombatReadiness = netCombatReadinessList[i];

            if (!badgeDict.TryGetValue(netCombatReadiness.character_uuid, out CharacterBadge badge))
            {
                badge = Instantiate(badgePrefab, sliderTransform);

                var badgeRect = badge.transform as RectTransform;
                badgeRect.anchorMin = new Vector2(0, 0.5f);
                badgeRect.anchorMax = new Vector2(0, 0.5f);

                badge.SetCharacter(netCombatReadiness.character_id);

                badgeDict[netCombatReadiness.character_uuid] = badge;
            }

            SetPosition(netCombatReadiness.value, badge);

            if (netCombatReadiness.value < 0f)
            {
                badgeDict.Remove(netCombatReadiness.character_uuid);
                Destroy(badge.gameObject);
            }
            else
            {
                sorted[netCombatReadiness.value] = badge;
            }
        }

        int siblingIndex = 0;
        foreach (var kvp in sorted)
        {
            kvp.Value.transform.SetSiblingIndex(siblingIndex++);
        }
    }

    void SetPosition(float value, CharacterBadge badge)
    {
        float clampedReadiness = Mathf.Clamp01(value);
        float sliderWidth = sliderTransform.rect.width;

        float badgeX = sliderWidth * clampedReadiness;

        var badgeRect = badge.transform as RectTransform;
        badgeRect.anchoredPosition = new Vector2(badgeX, badgeRect.anchoredPosition.y);
    }

    public void Clear()
    {
        foreach (CharacterBadge badge in badgeList)
        {
            Destroy(badge.gameObject);
        }
        badgeList.Clear();
    }
}
