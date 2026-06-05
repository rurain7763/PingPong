using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class StartCounterUI : PopupUI
{
    [Serializable]
    public struct Counter
    {
        public RectTransform transform;
        public string audioPath;
    }

    [Reference("")] public Counter[] counters;

    private void Start()
    {
        for (int i = 0; i < counters.Length; i++)
        {
            counters[i].transform.gameObject.SetActive(false);
        }
    }

    public void Play(Action onComplete = null)
    {
        if (counters.Length == 0)
        {
            onComplete?.Invoke();
            return;
        }

        StopAllCoroutines();
        StartCoroutine(PlayCo(onComplete));
    }

    IEnumerator PlayCo(Action onComplete)
    {
        yield return null;

        for (int i = 0; i < counters.Length; i++)
        {
            var counter = counters[i];

            counter.transform.localScale = Vector3.zero;
            counter.transform.gameObject.SetActive(true);

            yield return null;

            Sequence seq = DOTween.Sequence();
            seq.Append(counter.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack));
            seq.Join(counter.transform.DOAnchorPos(Vector2.zero, 0.5f).SetEase(Ease.OutQuad));
            seq.AppendInterval(0.3f);
            seq.Append(counter.transform.DOScale(0f, 0.3f).SetEase(Ease.InBack));

            if (!string.IsNullOrEmpty(counter.audioPath))
            {
                PP.AudioSys.PlaySFX(counter.audioPath);
            }

            yield return seq.WaitForCompletion();

            yield return new WaitForSeconds(0.2f);

            counter.transform.gameObject.SetActive(false);
        }

        onComplete?.Invoke();
    }
}