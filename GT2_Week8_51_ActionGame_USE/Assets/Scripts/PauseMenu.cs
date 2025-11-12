using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private PlayerControls playerControls;
    private InputAction menu;

    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private bool isPaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerControls = new PlayerControls();
        playerControls.Player.PauseMenu.performed += emty => Pause();
        pauseMenu.SetActive(false);
        isPaused = false;
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    public void Pause()
    {
        // sets isPaused to the opposite of itself
        isPaused = !isPaused;

        // if the game is paused, activate the pause menu
        if(isPaused)
        {
            ActivationMenu();
        }
        // if the game is not paused, deactivate the pause menu
        else
        {
            DeactivationMenu();
        }
    }

    void ActivationMenu()
    {
        // Unlocks and shows the cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        //Freezes the time
        Time.timeScale = 0;
        //Sets the pause menu to true
        pauseMenu.SetActive(true);
    }

    public void DeactivationMenu()
    {
        // Locks and hides the cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Unfreezes the time
        Time.timeScale = 1;
        // Deactivates the pause menu
        pauseMenu.SetActive(false);
        isPaused = false;
    }

    public void SwitchToMainMenu()
    {
        // sets the time scale back to 1 and unfreezes the game
        Time.timeScale = 1;
        isPaused = false;
        // Loads the main menu scene
        SceneManager.LoadScene("MainMenu");
    }
}
