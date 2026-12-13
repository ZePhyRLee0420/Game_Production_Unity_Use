using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Comic300sSceneManager : MonoBehaviour
{
    InputAction inputAction1;
    InputAction inputAction2;

    float time = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputAction1 = InputSystem.actions.FindAction("Jump");
        inputAction2 = InputSystem.actions.FindAction("Throw");
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        if(time >= 1)
        {
            if (inputAction1.WasPressedThisFrame() == true || inputAction2.WasPressedThisFrame() == true)
            {
                SceneManager.LoadScene("ResultScene");
            }
        }
    }
}
