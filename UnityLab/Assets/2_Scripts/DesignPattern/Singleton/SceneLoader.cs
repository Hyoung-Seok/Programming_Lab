using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : Singleton<SceneLoader>
{
    [SerializeField] private CanvasGroup fadePanel;
    [SerializeField] private float fadeTime = 0.5f;

    private bool _isLoading = false;

    public void StartSceneLoad(string sceneName)
    {
        if (_isLoading)
            return;
        
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isLoading = true;

        yield return Fade(1f);
        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return Fade(0f);
        
        _isLoading = false;
    }

    private IEnumerator Fade(float target)
    {
        while (!Mathf.Approximately(fadePanel.alpha, target))
        {
            fadePanel.alpha = Mathf.MoveTowards(fadePanel.alpha, target, 
                Time.unscaledDeltaTime / fadeTime);
            yield return null;
        }
    }
}
