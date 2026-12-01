using UnityEngine;
using UnityEngine.UI;

public class BossHpBar : MonoBehaviour
{
    [SerializeField] BossHealth bossHealth;

    [SerializeField]Slider slider;

    Transform mainCameraTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCameraTransform = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        //transform.LookAt(mainCameraTransform);
        //transform.Rotate(0, 180, 0);

        slider.maxValue = bossHealth.maxHp;
        slider.value = bossHealth.currentHp;
    }
}
