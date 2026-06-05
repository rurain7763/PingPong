using System;
using System.Collections;
using UnityEngine;

public class SceneSystem : AppSystem
{
    private Coroutine loadSceneCo;

    public void LoadSceneAsync(int sceneIdx, Action<float> progress = null, Action onComplete = null)
    {
        if (loadSceneCo != null)
        {
            Logger.Warn("SceneManager::LoadSceneAsync A scene is already loading.");
            return;
        }

        loadSceneCo = StartCoroutine(LoadSceneAsyncCoroutine(sceneIdx, progress, onComplete));
    }

    private IEnumerator LoadSceneAsyncCoroutine(int sceneIdx, Action<float> progress, Action onComplete)
    {
        AsyncOperation async = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneIdx);

        async.allowSceneActivation = false;

        while (!async.isDone)
        {
            progress?.Invoke(async.progress / 0.9f);
            if (async.progress >= 0.9f)
            {
                break;
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        onComplete?.Invoke();

        loadSceneCo = null;
        async.allowSceneActivation = true;
    }
}
