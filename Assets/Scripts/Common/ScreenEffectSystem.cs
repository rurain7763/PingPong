using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenEffectSystem : AppSystem
{
    public Image fullScreenImg;

    private Coroutine fadeCorutine;

    public void FadeIn(float duration, Action onComplete = null)
    {
        if (fadeCorutine != null)
        {
            StopCoroutine(fadeCorutine);
        }

        fadeCorutine = StartCoroutine(FadeCoroutine(1f, 0f, duration, onComplete));
    }

    public void FadeOut(float duration, Action onComplete = null)
    {
        if (fadeCorutine != null)
        {
            StopCoroutine(fadeCorutine);
        }
        fadeCorutine = StartCoroutine(FadeCoroutine(0f, 1f, duration, onComplete));
    }

    public void FadeInOut(float duration, Action onComplete = null)
    {
        float halfDuration = duration / 2f;
        FadeIn(halfDuration, () => { FadeOut(halfDuration, onComplete); });
    }

    public void FadeOutIn(float duration, Action onComplete = null)
    {
        float halfDuration = duration / 2f;
        FadeOut(halfDuration, () => { FadeIn(halfDuration, onComplete); });
    }

    private IEnumerator FadeCoroutine(float from, float to, float duration, Action onComplete)
    {
        float elapsedTime = 0f;
        Color color = fullScreenImg.color;
        color.a = from;
        fullScreenImg.color = color;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(from, to, elapsedTime / duration);
            fullScreenImg.color = color;
            yield return null;
        }
        color.a = to;
        fullScreenImg.color = color;
        fadeCorutine = null;
        onComplete?.Invoke();
    }

    public void Reset()
    {
        if (fadeCorutine != null)
        {
            StopCoroutine(fadeCorutine);
            fadeCorutine = null;
        }

        Color color = fullScreenImg.color;
        color.a = 0f;

        fullScreenImg.color = color;
    }
}
