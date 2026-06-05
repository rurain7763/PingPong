using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : PopupUI
{
    [Reference("Popup/Button_Close")] public Button closeButton;

    [SerializeField, Reference("Popup/Group_Left/SFXVolumeList/Icon")] private Image sfxStateIconImg;
    [SerializeField, Reference("Popup/Group_Left/SFXVolumeList/Slider")] private Slider sfxVolumeSlider;

    [Reference("Popup/Group_Left/MusicVolumeList/Icon")] public Image musicStateIconImg;
    [Reference("Popup/Group_Left/MusicVolumeList/Slider")] public Slider musicVolumeSlider;

    Action<float> onSFXVolumeChangedCB;
    Action<float> onMusicVolumeChangedCB;

    public override void Init(UISystem system)
    {
        base.Init(system);

        sfxVolumeSlider.onValueChanged.AddListener((value) => {
            sfxStateIconImg.sprite = value <= 0 ? PingPong.Instance.ResourcesSys.GetSprite(Local.SPR_SFX_OFF) : PingPong.Instance.ResourcesSys.GetSprite(Local.SPR_SFX_ON);
            onSFXVolumeChangedCB?.Invoke(value);
        });

        musicVolumeSlider.onValueChanged.AddListener((value) => {
            musicStateIconImg.sprite = value <= 0 ? PingPong.Instance.ResourcesSys.GetSprite(Local.SPR_MUSIC_OFF) : PingPong.Instance.ResourcesSys.GetSprite(Local.SPR_MUSIC_ON);
            onMusicVolumeChangedCB?.Invoke(value);
        });
    }

    public void SetOnClickCloseButton(Action onClick)
    {
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolumeSlider.value = volume;
    }

    public void SetOnChangedSFXVolume(Action<float> onChanged)
    {
        onSFXVolumeChangedCB = onChanged;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolumeSlider.value = volume;
    }

    public void SetOnChangedMusicVolume(Action<float> onChanged)
    {
        onMusicVolumeChangedCB = onChanged;
    }
}
