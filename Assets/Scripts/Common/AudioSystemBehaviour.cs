using UnityEngine;

public class AudioSystemBehaviour : MonoBehaviour
{
    public void PlayBGM(string bgmName)
    {
        var audioSys = AppManager.Instance.GetSystem<AudioSystem>();

        if (audioSys == null)
        {
            return;
        }

        audioSys.PlayBGM(bgmName);
    }

    public void StopBGM()
    {
        var audioSys = AppManager.Instance.GetSystem<AudioSystem>();

        if (audioSys == null)
        {
            return;
        }

        audioSys.StopBGM();
    }

    public void PlaySFX(string sfxName)
    {
        var audioSys = AppManager.Instance.GetSystem<AudioSystem>();

        if (audioSys == null)
        {
            return;
        }

        audioSys.PlaySFX(sfxName);
    }
}