using UnityEngine;

//大きいゾンビのステータス
//スポーン時に参照
public class BigZombieStatusOriginally : MonoBehaviour
{
    public int power = 5;
    public int Hp = 70;
    public float exp = 5f;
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

    int endressStatusUpCount = 1;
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

    //大きいゾンビの強化
    //30～60秒のステータス
    void SpownStatusUp1()
    {
        power = 20;

        Hp = 140;

        speed = 3f;

        exp = 5f;
    }

    //60～90秒のステータス
    void SpownStatusUp2()
    {
        power = 30;

        Hp = 360;

        speed = 3f;

        exp = 6f;
    }

    //90～120秒のステータス
    void SpownStatusUp3()
    {
        power = 40;

        Hp = 1000;

        speed = 4f;

        exp = 10f;
    }

    //120～150秒のステータス
    void SpownStatusUp4()
    {
        power = 50;

        Hp = 3000;

        speed = 4f;

        exp = 14f;
    }

    //150～180秒のステータス
    void SpownStatusUp5()
    {
        power = 60;

        Hp = 4000;

        speed = 4.5f;

        exp = 16f;
    }

    //180～210秒のステータス
    void SpownStatusUp6()
    {
        power = 70;

        Hp = 10000;

        speed = 5f;

        exp = 18f;
    }

    //210～240秒のステータス
    void SpownStatusUp7()
    {
        power = 80;

        Hp = 13000;

        speed = 5f;

        exp = 18f;
    }

    //240～270秒のステータス
    void SpownStatusUp8()
    {
        power = 90;

        Hp = 60000;

        speed = 5.5f;

        exp = 20f;
    }

    //270～300秒のステータス
    void SpownStatusUp9()
    {
        power = 100;

        Hp = 70000;

        speed = 6f;

        exp = 20f;
    }

    //300秒～ 15秒置きにHpと攻撃力強化
    void SpownStatusUpEndress()
    {
        power += endressStatusUpCount * 10;
        Hp += 35000 * endressStatusUpCount;
        speed += 0.25f;

        endressStatusUpCount++;
    }

    //300秒～　一分置きに経験値アップ
    void expUpEndress()
    {
        exp += 5f;
    }
}
