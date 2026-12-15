using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseScript : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject upgradePanel;
    public GameObject resumeButton;
    public PlayerInputHandler inputHandler;

    public GameObject settingsPanel;
    public GameObject controlsPanel;

    public GameObject optionsButton;
    public GameObject controlsButton;
    public GameObject optionsBackButton;
    public GameObject controlsBackButton;

    InputAction pauseAction;

    bool isPaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseAction = InputSystem.actions.FindAction("System/Pause");
        pauseAction.Enable();

        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        controlsPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (pauseAction.WasPressedThisFrame())
        {
            if (isPaused)
            {
                if (settingsPanel.activeSelf)
                {
                    BackFromOptions();
                }
                else if (controlsPanel.activeSelf)
                {
                    BackFromControls();
                }
                else
                {
                    ResumeGame();
                }
            }
            else if (Time.timeScale > 0f && !upgradePanel.activeSelf)
            {
                PauseGame();
            }
        }
    }
    public void PauseGame()
    {
        isPaused = true;

        Time.timeScale = 0f;

        inputHandler.DisablePlayerInput();

        pausePanel.SetActive(true);

        SelectButton(resumeButton);
    }
    public void ResumeGame()
    {
        isPaused = false;

        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        controlsPanel.SetActive(false);

        inputHandler.EnablePlayerInput();

        Time.timeScale = 1f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void Options()
    {
        //pausePanel.SetActive(false);
        settingsPanel.SetActive(true);

        SelectButton(optionsBackButton);
    }

    public void Controls()
    {
        //pausePanel.SetActive(false);
        controlsPanel.SetActive(true);

        SelectButton(controlsBackButton);
    }

    public void BackFromOptions()
    {
        settingsPanel.SetActive(false);
        //pausePanel.SetActive(true);

        SelectButton(optionsButton);
    }

    public void BackFromControls()
    {
        controlsPanel.SetActive(false);
        //pausePanel.SetActive(true);

        SelectButton(controlsButton);
    }

    public void BackToMenu()
    {
        inputHandler.EnablePlayerInput();
        Time.timeScale = 1f;

        SceneManager.LoadScene("TitleScene");
    }

    void SelectButton(GameObject button)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }
}
