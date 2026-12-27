using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public Button playButton;

    public Button exitButton;

    private void OnEnable()
    {
        GetPlayButton();
        GetExitButton();
    }

    private void OnDisable()
    {
        if (playButton != null)
            playButton.onClick.RemoveAllListeners();

        if (exitButton != null)
            exitButton.onClick.RemoveAllListeners();
    }

    private void Start()
    {
        if (playButton != null)
        {
            playButton.onClick.AddListener(AudioManager.Instance.PlayButtonClickSound);
            playButton.onClick.AddListener(LoadGameScene);
        }

        if (exitButton != null)
        {
            playButton.onClick.AddListener(AudioManager.Instance.PlayButtonClickSound);
            exitButton.onClick.AddListener(ExitGame);
        }

        AudioManager.Instance.PlayMenuMusic();
    }

    private void GetPlayButton()
    {
        GameObject playButtonContainer = GameObject.FindWithTag("PlayButton");
        playButton = playButtonContainer?.GetComponent<Button>();
    }

    private void GetExitButton()
    {
        GameObject exitButtonContainer = GameObject.FindWithTag("ExitButton");
        exitButton = exitButtonContainer?.GetComponent<Button>();
    }

    private void LoadGameScene()
    {
        LoadingManager.LoadScene("GameScene");
    }

    private void ExitGame()
    {
        Application.Quit();
    }
}
