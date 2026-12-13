using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartButtonScript : MonoBehaviour
{
    //background image references
    [SerializeField] Image background2;

    //menu references
    [SerializeField] RectTransform initialMenu;
    [SerializeField] RectTransform mainMenu;

    //button references
    [SerializeField] Button startButton;
    [SerializeField] Button gameStartButton;
    [SerializeField] Button optionsButton;
    [SerializeField] Button optionsBackButton;
    [SerializeField] Button controlsButton;
    [SerializeField] Button controlsBackButton; 

    //panel references
    [SerializeField] GameObject optionsPanel;
    [SerializeField] GameObject controlsPanel;

    //animation duration
    [SerializeField] float animationDuration = 0.6f;

    Vector2 initialMenuPosition;
    Vector2 mainMenuPosition;

    float screenWidth;

    bool isAnimating = false;
    bool isMainMenu = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialMenuPosition = initialMenu.anchoredPosition;
        mainMenuPosition = mainMenu.anchoredPosition;

        screenWidth = initialMenu.rect.width;

        // Set the initial state of the menus
        SetBackgroundAlpha(0f);

        initialMenu.gameObject.SetActive(true);
        mainMenu.gameObject.SetActive(false);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);

        mainMenu.anchoredPosition = mainMenuPosition + Vector2.left * screenWidth;

        SelectButton(startButton.gameObject);
    }

    public void OpenMainMenu()
    {
        if (isAnimating || isMainMenu)
            return;

        StartCoroutine(MenuTransition(true));
    }

    public void BackToInitialMenu()
    {
        if (isAnimating || !isMainMenu)
            return;

        StartCoroutine(MenuTransition(false));
    }

    IEnumerator MenuTransition(bool open)
    {
        isAnimating = true;

        EventSystem.current.SetSelectedGameObject(null);

        initialMenu.gameObject.SetActive(true);
        mainMenu.gameObject.SetActive(true);

        float timer = 0f;

        while (timer < animationDuration)
        {
            timer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(timer / animationDuration);

            // Ease Out
            t = 1f - Mathf.Pow(1f - t, 3f);

            float progress = open ? t : 1f - t;

            UpdateTransition(progress);

            yield return null;
        }

        // Ensure the final state is set correctly
        UpdateTransition(open ? 1f : 0f);

        isMainMenu = open;
        isAnimating = false;

        if (open)
        {
            initialMenu.gameObject.SetActive(false);

            SelectButton(gameStartButton.gameObject);
        }
        else
        {
            mainMenu.gameObject.SetActive(false);

            SelectButton(startButton.gameObject);
        }
    }

    void UpdateTransition(float progress)
    {
        // Background2 alpha changes from 0 to 1 as the transition progresses
        SetBackgroundAlpha(progress);

        // Initial menu moves to the right
        initialMenu.anchoredPosition = Vector2.Lerp(initialMenuPosition, initialMenuPosition + Vector2.right * screenWidth, progress);

        // New menu enters from the left
        mainMenu.anchoredPosition = Vector2.Lerp(mainMenuPosition + Vector2.left * screenWidth, mainMenuPosition, progress);
    }

    void SetBackgroundAlpha(float alpha)
    {
        Color color = background2.color;
        color.a = alpha;
        background2.color = color;
    }

    void SelectButton(GameObject button)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }

    public void StartGame()
    {
        if (isAnimating || !isMainMenu)
            return;

        SceneManager.LoadScene("StartComicScene");
    }

    public void Options()
    {
        optionsPanel.SetActive(true);

        SelectButton(optionsBackButton.gameObject);
    }

    public void BackToMainMenu(GameObject button)
    {
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        SelectButton(button);
    }

    public void Controls()
    {
        controlsPanel.SetActive(true);

        SelectButton(controlsBackButton.gameObject);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
