using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class LoadingManager
{
    public static string SceneToLoad;

    public static void LoadScene(string sceneName)
    {
        SceneToLoad = sceneName;
        SceneManager.LoadScene("LoadingScene");
    }
}

public class LoadingScreen : MonoBehaviour
{
    [Header("Loading UI")]
    [SerializeField]
    private Slider progressBar;

    private void Start()
    {
        StartCoroutine(LoadGameSceneAsync());
    }

    private IEnumerator LoadGameSceneAsync()
    {
        string sceneToLoad = LoadingManager.SceneToLoad;
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;
        while (!operation.isDone)
        {
            float displayProgress = Mathf.Clamp01(operation.progress / 0.9f);
            if (progressBar != null)
                progressBar.value = displayProgress;

            if (operation.progress >= 0.9f)
            {
                operation.allowSceneActivation = true;
                if (sceneToLoad == "MainMenu")
                    AudioManager.Instance.PlayMenuMusic();
                else if (sceneToLoad == "GameScene")
                    AudioManager.Instance.PlayGameplayMusic();
            }
            yield return null;
        }
    }
}
