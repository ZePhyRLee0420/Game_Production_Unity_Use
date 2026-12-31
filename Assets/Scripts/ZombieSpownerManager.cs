using UnityEngine;
using System;                    // Array.Sort用
using System.Collections.Generic; // List<T>用
using System.Linq;               // OrderBy, Where, Select用

public class ZombieSpownerManager : MonoBehaviour
{
    [SerializeField] GameObject zombie;
    [SerializeField] GameObject zombie2;

    [SerializeField] GameObject bigZombie;

    [SerializeField] GameObject zombieL;
    [SerializeField] GameObject zombie2L;

    [SerializeField] GameObject bigZombieL;

    [SerializeField] GameObject timerObject;

    Timer timer;

    int interval = 1;

    int a = 0;

    int b = 1;

    GameObject bossManager;

    BossFlag bossFlagScript;

    int zombieCount = 0;

    int zombieCountMax = 500;

    GameObject ZombieCountObject;

    ZombieCount zombieCountScript;

    GameObject[] spownerobjects;

    float[] distances;
    int maxSpowner = 5;

    int spownerUpInterval = 60;

    int c = 0;

    int d = 1;

    int zombie2SpownCount = 0;

    GameObject player;

    bool bigZombieSpownStartFlag = false;
    float bigZombieSpownInterbal = 60;

    float bigZombieTime = 0.1f;

    [SerializeField] GameObject SpwanEffect;

    [SerializeField] GameObject SpwanEffectBig;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");

        timerObject = GameObject.Find("Timer");
        timer = timerObject.GetComponent<Timer>();

        bossManager = GameObject.Find("BossManager");
        bossFlagScript = bossManager.GetComponent<BossFlag>();

        ZombieCountObject = GameObject.Find("ZombieCounter");

        zombieCountScript = ZombieCountObject.GetComponent<ZombieCount>();

        spownerobjects = GameObject.FindGameObjectsWithTag("ZombieSpowner");

        int spownerNum = spownerobjects.Length;

        distances = new float[spownerNum];

    }

    // Update is called once per frame
    void Update()
    {
        if(timer.time >= 150)
        {
            zombie2SpownCount = ((int)timer.time + 30) / 60 - 2;
        }

        if(timer.time >= 90)
        {
            bigZombieSpownStartFlag = true;
        }

        

        if (timer.time >= 300)
        {
            bigZombieSpownInterbal = 30;
        }

        if (bigZombieSpownStartFlag == true)
        {
            bigZombieTime -= Time.deltaTime;
        }

        var SpownerList = new List<(GameObject obj, float num)>();

        for(int i = 0;  i < spownerobjects.Length; i++)
        {
            distances[i] = Vector3.Distance(player.transform.position, spownerobjects[i].transform.position);
            SpownerList.Add((spownerobjects[i], distances[i]));
        }

        var sorted = SpownerList.OrderBy(x => x.num).ToList();

        zombieCount = zombieCountScript.count;

        a = (int)timer.time / interval;
        c = (int)timer.time / spownerUpInterval;

        if(c == d)
        {
            if(maxSpowner < spownerobjects.Length)
            {
                maxSpowner++;
            }
            d++;
        }

        if (a == b)
        {
            for (int i = 0; i < maxSpowner; i++)
            {
                if (zombieCount < zombieCountMax)
                {
                    var spownpoint = sorted[i];

                    Vector3 offset = new Vector3(UnityEngine.Random.Range(-6,6),0f, UnityEngine.Random.Range(-3, 3));

                    if(zombie2SpownCount > 0)
                    {

                        int r = UnityEngine.Random.Range(0, 2);


                        if (r == 1)
                        {
                            Instantiate(zombie2, spownpoint.obj.transform.position + offset, spownpoint.obj.transform.rotation);
                        }

                        else
                        {
                            Instantiate(zombie2L, spownpoint.obj.transform.position + offset, spownpoint.obj.transform.rotation);
                        }
                        zombie2SpownCount--;
                        GameObject spawnObj = Instantiate(SpwanEffect, spownpoint.obj.transform.position + offset, spownpoint.obj.transform.rotation);
                        Destroy(spawnObj, 5f);
                    }

                    else
                    {
                        int r = UnityEngine.Random.Range(0, 2);
                        if (r == 1)
                        {
                            Instantiate(zombie, spownpoint.obj.transform.position + offset, spownpoint.obj.transform.rotation);
                        }

                        else
                        {
                            Instantiate(zombieL, spownpoint.obj.transform.position + offset, spownpoint.obj.transform.rotation);
                        }

                        GameObject spawnObj = Instantiate(SpwanEffect, spownpoint.obj.transform.position + offset, spownpoint.obj.transform.rotation);
                        Destroy(spawnObj, 5f);
                    }


                    if (bigZombieTime <= 0)
                    {
                        int r = UnityEngine.Random.Range(0, 2);
                        if (r == 1)
                        {
                            Instantiate(bigZombie, spownpoint.obj.transform.position, spownpoint.obj.transform.rotation);
                        }

                        else
                        {
                            Instantiate(bigZombieL, spownpoint.obj.transform.position, spownpoint.obj.transform.rotation);
                        }
                        bigZombieTime = bigZombieSpownInterbal;

                        GameObject spawnObj = Instantiate(SpwanEffectBig, spownpoint.obj.transform.position, spownpoint.obj.transform.rotation);
                        Destroy(spawnObj, 5f);
                    }
                }
            }

            b++;
        }

        SpownerList.RemoveAll(x => x.num >= 0 );
        sorted.RemoveAll(x => x.num >= 0);

    }
}
