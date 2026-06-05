using System.Threading.Tasks;
using UnityEngine;

public class UserSettingsDataTable : UserDataTable
{
    public ObservableValue<float> SFXVolume = new(1f);
    public ObservableValue<float> MusicVolume = new(1f);

    bool initialized = false;

    public override void Clear()
    {
        SFXVolume.Value = 1f;
        MusicVolume.Value = 1f;

        initialized = false;
    }

    public override bool IsValid()
    {
        if (!initialized)
        {
            return false;
        }

        return true;
    }

    public override Task<bool> IsValidAsync()
    {
        return Task.FromResult(IsValid());
    }

    public override void Update()
    {
        SFXVolume.Value = PlayerPrefs.GetFloat(nameof(SFXVolume), 1f);
        MusicVolume.Value = PlayerPrefs.GetFloat(nameof(MusicVolume), 1f);
    }

    public override Task UpdateAsync()
    {
        Update();

        return Task.CompletedTask;
    }

    public override void Upload()
    {
        PlayerPrefs.SetFloat(nameof(SFXVolume), SFXVolume.Value);
        PlayerPrefs.SetFloat(nameof(MusicVolume), MusicVolume.Value);
        PlayerPrefs.Save();
    }

    public override Task UploadAsync()
    {
        Upload();

        return Task.CompletedTask;
    }
}
