using UnityEngine;
using UnityEngine.UI;

public class CharacterBadge : MonoBehaviour
{
    [Reference("Bg_Mask/Character")] public Image characterIconImg;

    public void SetCharacter(uint id)
    {
        if (PP.ResourcesSys.TryGetSprite(Local.GetCharacterIconPath(id), out var sprite))
        {
            characterIconImg.sprite = sprite;
        }
    }
}
