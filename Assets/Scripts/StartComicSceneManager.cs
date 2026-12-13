using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartComicSceneManager : MonoBehaviour
{
    InputAction inputAction1;
    InputAction inputAction2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputAction1 = InputSystem.actions.FindAction("Jump");
        inputAction2 = InputSystem.actions.FindAction("Throw");
    }

    // Update is called once per frame
    void Update()
    {
        if(inputAction1.WasPressedThisFrame() == true || inputAction2.WasPressedThisFrame() == true)
        {
            SceneManager.LoadScene("GameScene");
        }
    }
}
