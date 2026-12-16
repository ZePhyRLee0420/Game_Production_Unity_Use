using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Comic300sSceneManager : MonoBehaviour
{
    InputActionMap UIActionMap;
    InputAction inputAction1;
    InputAction inputAction2;

    float time = 0;

    bool once = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIActionMap = InputSystem.actions.FindActionMap("UI");
        inputAction1 = UIActionMap.FindAction("Submit");
        inputAction2 = UIActionMap.FindAction("Click");
        Time.timeScale = 1f;
        time = 0;
        once = false;
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        if(time >= 1)
        {
            if (inputAction1.WasPressedThisFrame() == true || inputAction2.WasPressedThisFrame() == true)
            {
                once = true;
            }
        }

        if(once == true)
        {
            once = false;
            SceneManager.LoadScene("ResultScene");
        }

    }
}
