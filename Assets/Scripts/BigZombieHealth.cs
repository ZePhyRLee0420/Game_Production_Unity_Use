using UnityEngine;

public class BigZombieHealth : MonoBehaviour
{
    [SerializeField]int maxHp;
    [SerializeField]int currentHp;
    GameObject player;

    GameObject originalStatusObject;
    BigZombieStatusOriginally originallyStatus;

    [SerializeField] GameObject damageUI;

    float exp;

    BigZombieMove controller;

    public bool DieFlag = false;

    float DieTime = 1.5f;

    Collider col;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        originalStatusObject = GameObject.Find("ZombieStatusOriginally");
        originallyStatus = originalStatusObject.GetComponent<BigZombieStatusOriginally>();

        maxHp = originallyStatus.Hp;
        currentHp = maxHp;

        exp = originallyStatus.exp;

        player = GameObject.Find("Player");

        controller = GetComponent<BigZombieMove>();

        col = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (currentHp <= 0 && DieFlag == false)
        {
            Die();
        }

        if (DieFlag == true)
        {
            DieTime -= Time.deltaTime;

            if (DieTime <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    public void TakeDamage(int value)
    {
        if (DieFlag)
            return;

        currentHp -= value;

        //ダメージUIの処理
        Vector3 DamageUIpos = transform.position;
        DamageUIpos.x -= 2f;
        DamageUIpos.y += 1f;
        DamageUIpos.z += 3f;


        GameObject obj = Instantiate(damageUI, DamageUIpos, Quaternion.identity);
        //obj.transform.SetParent(this.transform);

        Transform childTransform = obj.transform.Find("Text");
        GameObject child = childTransform.gameObject;

        if (child != null)
        {
            DamageUIController controller = child.GetComponent<DamageUIController>();
            controller.damage = value;
        }

        Destroy(obj, 1f);

        if (currentHp > 0)
        {
            Vector3 force = new Vector3(0f, 5f, 0);
            Vector3 random = new Vector3(Random.Range(-3, 3), 0, Random.Range(-3, 3));
            force += random;

            //controller.LaunchUpward(force);
        }

    }

    void Die()
    {
        DieFlag = true;
        col.enabled = false;

        // Notify enemy death
        EnemyDeathEvent.NotifyDeath(transform.position);

        PlayerEXP playerEXP = player.GetComponent<PlayerEXP>();

        if (playerEXP != null)
        {
            playerEXP.GainEXP(exp);
        }

        SaveData.instance.zombieKillCount++;

        Vector3 force = new Vector3(0, 1600, 0);
        Vector3 random = new Vector3(Random.Range(-1500, 1500), 0, Random.Range(-1500, 1500));
        force += random;

        controller.LaunchUpward(force);

    }
}
