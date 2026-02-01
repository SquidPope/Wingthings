using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Controls the game state on the main menu
    [SerializeField] GameObject howPanel;

    void Start()
    {
        howPanel.SetActive(false);
    }

    public void OnPlayPush()
    {
        SceneManager.LoadSceneAsync("SampleScene");
    }

    public void OnHowPush()
    {
        howPanel.SetActive(true);
    }

    public void OnCancelPush()
    {
        howPanel.SetActive(false);
    }

    public void OnQuitPush()
    {
        Application.Quit();
    }
}
