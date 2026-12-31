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

    float UItime = 0;

    bool UIFlag = false;

    [SerializeField] GameObject bossSpownUISoundObj;

    BossSpownUISound bossSpownUISound;

    [SerializeField] GameObject spawnEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        timerObject = GameObject.Find("Timer");
        timer = timerObject.GetComponent<Timer>();

        BossManager = GameObject.Find("BossManager");
        bossStatusOriginally = BossManager.GetComponent<BossStatusOriginally>();
        bossUI.SetActive(false);

        bossSpownUISound = bossSpownUISoundObj.GetComponent<BossSpownUISound>();
    }

    // Update is called once per frame
    void Update()
    {
        a = (int)timer.time / interval;

        if(a == b)
        {
            Instantiate(Boss, transform.position, transform.rotation);
            UIFlag = true;
            bossUI.SetActive(true);
            bossStatusOriginally.statusUpFlag = true;
            bossSpownUISound.sound = true;
            b++;

            GameObject effectObj = Instantiate(spawnEffect, transform.position, transform.rotation);
            Destroy(effectObj, 5f);
        }

        if(UIFlag == true)
        {
            UItime += Time.deltaTime;
        }

        if(UItime >= 10)
        {
            bossUI.SetActive (false);
            UItime = 0;
            UIFlag = false;
        }

    }
}
