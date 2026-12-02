using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TutorialFadeOut : MonoBehaviour
{
    [SerializeField] private Image tutorialImage;
    [SerializeField] private float fadeDuration = 1f;
    InputAction skill;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skill = InputSystem.actions.FindAction("UseSkill");
    }

    // Update is called once per frame
    void Update()
    {
        if(skill.WasPressedThisFrame())
        {
            // Handle the action
            tutorialImage.CrossFadeAlpha(0f, fadeDuration, false);
        }
    }
}
