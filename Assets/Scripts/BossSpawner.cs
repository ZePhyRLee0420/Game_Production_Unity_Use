using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    [SerializeField] GameObject Boss;

    [SerializeField] GameObject timerObject;

    Timer timer;

    [SerializeField]int interval = 60;

    int a = 0;

    int b = 1;

    GameObject BossManager;

    BossStatusOriginally bossStatusOriginally;

    [SerializeField] GameObject bossUI;

    float abc = 0;

    bool flag = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        timerObject = GameObject.Find("Timer");
        timer = timerObject.GetComponent<Timer>();

        BossManager = GameObject.Find("BossManager");
        bossStatusOriginally = BossManager.GetComponent<BossStatusOriginally>();
    }

    // Update is called once per frame
    void Update()
    {
        a = (int)timer.time / interval;

        if(a == b)
        {
            Instantiate(Boss, transform.position, transform.rotation);
            flag = true;
            bossUI.SetActive(true);
            bossStatusOriginally.statusUpFlag = true;
            b++;
        }

        if(flag == true)
        {
            abc += Time.deltaTime;
        }

        if(abc >= 2)
        {
            bossUI.SetActive (false);
            abc = 0;
            flag = false;
        }

    }
}
