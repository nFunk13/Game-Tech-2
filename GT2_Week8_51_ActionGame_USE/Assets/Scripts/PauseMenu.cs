using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    private PlayerControls playerControls;
    private InputAction menu;

    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private bool isPaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = new PlayerControls();
        playerControls.Player.PauseMenu.performed += emty => Pause();
        pauseMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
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
        isPaused = !isPaused;

        if(isPaused)
        {
            ActivationMenu();
        }
        else
        {
            DeactivationMenu();
        }
    }

    void ActivationMenu()
    {
        Time.timeScale = 0;
        pauseMenu.SetActive(true);
    }

    void DeactivationMenu()
    {
        Time.timeScale = 0;
        pauseMenu.SetActive(false);
        isPaused = false;
    }
}
