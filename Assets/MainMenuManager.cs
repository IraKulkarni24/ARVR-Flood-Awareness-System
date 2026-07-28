using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject modePanel;
    public GameObject startButton;   // 👈 MUST be here

    public void StartGame()
    {
        modePanel.SetActive(true);
        startButton.SetActive(false);   // 👈 hides button
    }

    public void LoadTutorial()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void LoadGameMode()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
