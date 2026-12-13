using UnityEngine;

public class GoalUI : MonoBehaviour
{
    Transform mainCameraTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCameraTransform = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(mainCameraTransform);
        transform.Rotate(0, 180, 0);
    }
}
