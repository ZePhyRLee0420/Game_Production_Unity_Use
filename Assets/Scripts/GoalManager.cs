using UnityEngine;

public class GoalManager : MonoBehaviour
{
    GameObject timerObject;

    Timer timer;

    [SerializeField] GameObject goal;
    [SerializeField] GameObject goalUI;

    bool flag = false;
    float time = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerObject = GameObject.Find("Timer");
        timer = timerObject.GetComponent<Timer>();
        goal.SetActive(false);
        goalUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(timer.time >= 300)
        {
            if (goal.activeSelf == false)
            {
                goal.SetActive(true);
            }

            if (goalUI.activeSelf == false && flag == false)
            {
                goalUI.SetActive(true);
                flag = true;
            }
        }

        if (flag == true)
        {
            time -= Time.deltaTime;

            if (time < 0)
            {
                if (goalUI.activeSelf == true)
                {
                    goalUI.SetActive(false);
                }
            }
        }
    }
}
