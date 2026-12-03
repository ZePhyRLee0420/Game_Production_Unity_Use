using UnityEngine;

//強いゾンビの方だよ
//強化ゾンビのステータスがスポーンするときに参照するスクリプト
public class Zombie2StatusOriginally : MonoBehaviour
{
    public int power = 5;
    public int Hp = 70;
    public float exp = 1f;
    public float speed = 2.5f;

    GameObject timerObject;

    Timer timer;
    int endressStatusUpinterval = 15;

    int count = 0;

    int b = 21;

    int c = 6;

    int intervalExp = 60;

    int count2 = 0;

    float currentTime = 0;

    int endressStatusUpCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerObject = GameObject.Find("Timer");
        timer = timerObject.GetComponent<Timer>();
    }

    // Update is called once per frame
    void Update()
    {
        count = (int)timer.time / endressStatusUpinterval;
        count2 = (int)timer.time / intervalExp;

        currentTime = timer.time;

        if (currentTime >= 30f && currentTime <= 60f)
        {
            SpownStatusUp1();
        }

        else if (currentTime >= 60f && currentTime <= 90f)
        {
            SpownStatusUp2();
        }

        else if (currentTime >= 90f && currentTime <= 120f)
        {
            SpownStatusUp3();
        }

        else if (currentTime >= 120f && currentTime <= 150f)
        {
            SpownStatusUp4();
        }

        else if (currentTime >= 150f && currentTime <= 180f)
        {
            SpownStatusUp5();
        }

        else if (currentTime >= 180f && currentTime <= 210f)
        {
            SpownStatusUp6();
        }

        else if (currentTime >= 210f && currentTime <= 240f)
        {
            SpownStatusUp7();
        }

        else if (currentTime >= 240f && currentTime <= 270f)
        {
            SpownStatusUp8();
        }

        else if (currentTime >= 270f && currentTime <= 300f)
        {
            SpownStatusUp9();
        }

        if (count == b)
        {

            SpownStatusUpEndress();

            b++;
        }

        if (count2 == c)
        {
            expUpEndress();
            c++;
        }
    }

    //強いゾンビの強化
    //30～60秒のステータス
    void SpownStatusUp1()
    {
        power = 8;

        Hp = 70;

        speed = 3f;

        exp = 1f;
    }

    //60～90秒のステータス
    void SpownStatusUp2()
    {
        power = 10;

        Hp = 180;

        speed = 3f;

        exp = 1.5f;
    }

    //90～120秒のステータス
    void SpownStatusUp3()
    {
        power = 13;

        Hp = 360;

        speed = 3.25f;

        exp = 1.5f;
    }

    //120～150秒のステータス
    void SpownStatusUp4()
    {
        power = 15;

        Hp = 720;

        speed = 3.25f;

        exp = 2f;
    }

    //150～180秒のステータス
    void SpownStatusUp5()
    {
        power = 20;

        Hp = 1500;

        speed = 3.5f;

        exp = 2f;
    }

    //180～210秒のステータス
    void SpownStatusUp6()
    {
        power = 25;

        Hp = 2600;

        speed = 3.5f;

        exp = 3.5f;
    }

    //210～240秒のステータス
    void SpownStatusUp7()
    {
        power = 30;

        Hp = 4000;

        speed = 3.75f;

        exp = 3.5f;
    }

    //240～270秒のステータス
    void SpownStatusUp8()
    {
        power = 35;

        Hp = 5400;

        speed = 3.75f;

        exp = 4f;
    }

    //270～300秒のステータス
    void SpownStatusUp9()
    {
        power = 40;

        Hp = 8500;

        speed = 4f;

        exp = 4f;
    }

    //300秒～ 15秒置きにHpと攻撃力強化
    void SpownStatusUpEndress()
    {
        power += endressStatusUpCount * 5;
        Hp += 3000 + endressStatusUpCount * 500;
        speed += 0.25f;

        endressStatusUpCount++;
    }

    //300秒～　一分置きに経験値アップ
    void expUpEndress()
    {
        exp += 0.2f;
    }
}
