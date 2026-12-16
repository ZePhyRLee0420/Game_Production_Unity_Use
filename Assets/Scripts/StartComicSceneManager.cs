using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartComicSceneManager : MonoBehaviour
{
    InputActionMap UIActionMap;
    InputAction inputAction1;

    InputAction inputAction2;

    public bool once = false;

    float time = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIActionMap = InputSystem.actions.FindActionMap("UI");
        inputAction1 = UIActionMap.FindAction("Submit");
        inputAction2 = UIActionMap.FindAction("Click");
        once = false;
        time = 0;

    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        if (inputAction1.WasPressedThisFrame() || inputAction2.WasPressedThisFrame())
        {
            if(once == false && time > 0.1)
            {
                once = true;
            }
        }

        if(once == true)
        {
            SceneManager.LoadScene("GameScene");
            once = false;
        }
    }
}
