using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterAbilitySlot : MonoBehaviour
{
    [Reference("Mask/Icon")] public Image iconImage;
    [Reference("Mask/Dim")] public Image dimImage;
    [Reference("Text_Cooldown")] public TextMeshProUGUI cooldownText;
    [Reference("Image_Focus")] public Image focusImage;
    [Reference("Button")] public Button button;

    CharacterAbility ability;

    Action onClick;

    public CharacterAbility Ability => ability;

    void Awake()
    {
        button.onClick.AddListener(() =>
        {
            onClick?.Invoke();
        });
    }

    public void SetAbility(CharacterAbility ability)
    {
        if (this.ability != null)
        {
            this.ability.OnCooldownChanged -= OnCooldownChanged;
        }

        if (PP.ResourcesSys.TryGetSprite(Local.GetAbilityIconPath(ability.AbilityID), out var iconSprite))
        {
            iconImage.sprite = iconSprite;
        }

        SetCooldown(ability.Cooldown, ability.MaxCooldown);
        ability.OnCooldownChanged += OnCooldownChanged;

        this.ability = ability;
    }

    private void OnCooldownChanged()
    {
        SetCooldown(ability.Cooldown, ability.MaxCooldown);
    }

    public void SetCooldown(float currentCooldown, float maxCooldown)
    {
        if (maxCooldown > 0)
        {
            dimImage.fillAmount = currentCooldown / maxCooldown;
            cooldownText.text = currentCooldown > 0 ? currentCooldown.ToString() : "";
        }
        else
        {
            dimImage.fillAmount = 0;
            cooldownText.text = "";
        }
    }

    public void SetFocused(bool isFocused)
    {
        focusImage.gameObject.SetActive(isFocused);
    }

    public void SetOnClick(Action onClick)
    {
        this.onClick = onClick;
    }
}
