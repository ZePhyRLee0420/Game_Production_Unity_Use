using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] float fadeDuration = 1f;
    [SerializeField] float displayImageDuration = 0.5f;
    [SerializeField] CanvasGroup canvasGroup;

    float m_Timer = 0f;

    bool isFading = false;
    string nextScene;

    void Start()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }

    void Update()
    {
        if (isFading)
        {
            FadeOut();
        }
    }

    public void FadeToScene(string sceneName)
    {
        if (isFading)
            return;

        nextScene = sceneName;
        m_Timer = 0f;
        isFading = true;
        canvasGroup.blocksRaycasts = true;
    }

    void FadeOut()
    {
        m_Timer += Time.unscaledDeltaTime;

        canvasGroup.alpha =        Mathf.Clamp01(m_Timer / fadeDuration);

        if (m_Timer >= fadeDuration + displayImageDuration)
        {
            isFading = false;

            Time.timeScale = 0f;

            SceneManager.LoadScene(nextScene);
        }
    }
}