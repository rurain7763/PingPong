using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSystem : AppSystem
{
    public Transform bgmTransform;
    public Transform sfxTransform;

    ResourcesSystem resourcesSystem;

    AudioSource bgmAudioSource = new();

    List<AudioSource> sfxAudioSources = new();
    Queue<AudioSource> freeSfxAudioSources = new();

    bool isSfxMute = false;
    float sfxVolume = 1f;

    public override void OnAttach(AppManager appManager)
    {
        base.OnAttach(appManager);

        resourcesSystem = appManager.GetSystem<ResourcesSystem>();

        GameObject obj = new GameObject($"BGM_0");
        bgmAudioSource = obj.AddComponent<AudioSource>();
        bgmAudioSource.loop = true;
        bgmAudioSource.playOnAwake = false;
        obj.transform.SetParent(bgmTransform);
    }

    public override Type[] GetDependecySystemTypes()
    {
        return new Type[] { typeof(ResourcesSystem) };
    }

    public void PlayBGM(string bgm)
    {
        if (bgmAudioSource.isPlaying)
        {
            bgmAudioSource.Stop();
        }

        if (!resourcesSystem.TryGetAudioClip(bgm, out AudioClip clip))
        {
            Logger.Warn($"AudioManager: PlayBGM: BGM {bgm} not found.");
            return;
        }

        bgmAudioSource.clip = clip;
        bgmAudioSource.Play();
    }

    public void PauseBGM()
    {
        if (bgmAudioSource.isPlaying)
        {
            bgmAudioSource.Pause();
        }
    }

    public void ResumeBGM()
    {
        if (!bgmAudioSource.isPlaying && bgmAudioSource.clip != null)
        {
            bgmAudioSource.UnPause();
        }
    }

    public void StopBGM()
    {
        if (bgmAudioSource.isPlaying)
        {
            bgmAudioSource.Stop();
        }
    }

    public void PlaySFX(string sfx)
    {
        if (!resourcesSystem.TryGetAudioClip(sfx, out AudioClip clip))
        {
            Logger.Warn($"AudioManager: PlaySFX: SFX {sfx} not found.");
            return;
        }

        if (freeSfxAudioSources.Count == 0)
        {
            GameObject obj = new GameObject($"SFX_{sfxAudioSources.Count}");
            AudioSource newAudioSrc = obj.AddComponent<AudioSource>();
            newAudioSrc.mute = isSfxMute;
            newAudioSrc.volume = sfxVolume;
            newAudioSrc.loop = false;
            newAudioSrc.playOnAwake = false;
            obj.transform.SetParent(sfxTransform);
            sfxAudioSources.Add(newAudioSrc);
            freeSfxAudioSources.Enqueue(newAudioSrc);
        }

        AudioSource audioSrc = freeSfxAudioSources.Dequeue();
        audioSrc.clip = clip;

        StartCoroutine(PlaySFXCo(audioSrc));
    }

    IEnumerator PlaySFXCo(AudioSource audioSource)
    {
        audioSource.PlayOneShot(audioSource.clip);
        yield return new WaitUntil(() => !audioSource.isPlaying);
        freeSfxAudioSources.Enqueue(audioSource);
    }

    public void SetMuteBGM(bool isMute)
    {
        bgmAudioSource.mute = isMute;
    }

    public void SetMuteSFX(bool isMute)
    {
        foreach (var audioSrc in sfxAudioSources)
        {
            audioSrc.mute = isMute;
        }

        isSfxMute = isMute;
    }

    public void SetMute(bool isMute)
    {
        SetMuteBGM(isMute);
        SetMuteSFX(isMute);
    }

    public void SetBGMVolume(float volume)
    {
        bgmAudioSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        foreach (var audioSrc in sfxAudioSources)
        {
            audioSrc.volume = volume;
        }

        sfxVolume = volume;
    }

    public void SetVolume(float volume)
    {
        SetBGMVolume(volume);
        SetSFXVolume(volume);
    }
}
