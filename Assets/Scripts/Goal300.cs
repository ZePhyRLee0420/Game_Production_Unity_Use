using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal300 : MonoBehaviour
{
    [SerializeField]
    SceneTransition sceneTransition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Time.timeScale = 0f;

            sceneTransition.FadeToScene("Comic300sScene");
        }
    }
}
