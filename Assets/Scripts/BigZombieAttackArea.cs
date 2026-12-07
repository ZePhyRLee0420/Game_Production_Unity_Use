using UnityEngine;

public class BigZombieAttackArea : MonoBehaviour
{
    GameObject originalStatusObject;
    BigZombieStatusOriginally originallyStatus;

    int damage;

    bool onceDamageFlag = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalStatusObject = GameObject.Find("ZombieStatusOriginally");
        originallyStatus = originalStatusObject.GetComponent<BigZombieStatusOriginally>();

        damage = originallyStatus.power;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        onceDamageFlag = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {

                if (onceDamageFlag)
                {
                    playerHealth.takeDamage(damage);
                    onceDamageFlag = false;
                }
            }
        }
    }
}
