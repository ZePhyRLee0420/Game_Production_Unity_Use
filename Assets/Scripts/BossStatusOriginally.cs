using UnityEngine;

public class BossStatusOriginally : MonoBehaviour
{
    //初期ステータス
    public int power = 30;
    public int  Hp = 1000;
    public float speed = 2.5f;
    //ここまで

    int LoopCount = 1;

    BossFlag bossFlag;

    float waitTime = 0;
    
    public bool statusUpFlag = false;

    int count = 0;

    int EndressCount = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bossFlag = GetComponent<BossFlag>();
    }

    // Update is called once per frame
    void Update()
    {
        if(statusUpFlag == true)
        {
            waitTime += Time.deltaTime;
        }

        if(statusUpFlag == true && waitTime >= 1f)
        {
            if(count == 0)
            {
                StatusUp1();
            }

            else if (count == 1)
            {
                StatusUp2();
            }

            else if (count == 2)
            {
                StatusUp3();
            }

            else if (count == 3)
            {
                StatusUp4();
            }

            else
            {
                StatusUpEndress();
            }



            statusUpFlag = false;
            waitTime = 0;
            count++;
        }
    }

    //2体目のボスのステータス
    void StatusUp1()
    {
        power = 50;

        Hp = 4000;

        speed = 3f;
    }

    //3体目のボスのステータス
    void StatusUp2()
    {
        power = 70;

        Hp = 24000;

        speed = 3.5f;
    }

    //4体目のボスのステータス
    void StatusUp3()
    {
        power = 100;


        Hp = 120000;

        speed = 4.5f;
    }

    //5体目のボスのステータス
    void StatusUp4()
    {
        power = 140;

        Hp = 250000;

        speed = 5.5f;
    }

    //5体以降ボスのステータス
    void StatusUpEndress()
    {
        power += 40;

        Hp = EndressCount * EndressCount;

        for(int i = 1; i < EndressCount; i++)
        {
            Hp *= 10;
        }  

        speed += 1f;

        EndressCount++;
    }
}
