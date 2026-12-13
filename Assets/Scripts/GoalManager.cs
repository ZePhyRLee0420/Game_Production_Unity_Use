using UnityEngine;

public class GoalManager : MonoBehaviour
{
    GameObject timerObject;

    Timer timer;

    [SerializeField] GameObject goal300;
    [SerializeField] GameObject goalUI300;

    [SerializeField] GameObject goal600;
    [SerializeField] GameObject goalUI600;

    bool flag = false;
    float time = 30;

    bool flag2 = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerObject = GameObject.Find("Timer");
        timer = timerObject.GetComponent<Timer>();
        goal300.SetActive(false);
        goalUI300.SetActive(false);
        goal600.SetActive(false);
        goalUI600.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(timer.time >= 600)
        {
            if (goal600.activeSelf == false)
            {
                goal600.SetActive(true);
            }

            if (goal300.activeSelf == true)
            {
                goal300.SetActive(false);
            }

            if (goalUI600.activeSelf == false && flag == false)
            {
                goalUI600.SetActive(true);
            }
        }

        else if(timer.time >= 300)
        {
            if (goal300.activeSelf == false)
            {
                goal300.SetActive(true);
            }

            if (goalUI300.activeSelf == false && flag == false)
            {
                goalUI300.SetActive(true);
                flag = true;
            }
        }

        if (flag == true)
        {
            time -= Time.deltaTime;

            if (time < 0)
            {
                if (goalUI300.activeSelf == true)
                {
                    goalUI300.SetActive(false);
                }
            }
        }
    }
}
