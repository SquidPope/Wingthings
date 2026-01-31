using UnityEngine;

public class GameController : MonoBehaviour
{
    // Controls the game state- mostly just quitting
    [SerializeField] GameObject quitConfirmPanel;

    void Start()
    {
        quitConfirmPanel.SetActive(false);
    }
    public void OnQuitPush()
    {
        quitConfirmPanel.SetActive(true);
    }

    public void OnQuitConfirmPush()
    {
        Application.Quit();
    }

    public void OnQuitCancelPush()
    {
        quitConfirmPanel.SetActive(false);
    }
}
