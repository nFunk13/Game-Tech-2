using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Awake()
    {
        // Locks the cursor to the game screen and shows it
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    // Loads the main level
    public void StartGame()
    {
        SceneManager.LoadScene("MainLevelScene");
    }

    // Quits the game
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("QUITTING GAME");
    }

    // Loads the main menu
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Loads the scene that explains the controls
    public void LoadControls()
    {
        SceneManager.LoadScene("ControlsMenu");
    }
}
