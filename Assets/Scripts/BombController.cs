using System;
using UnityEngine;

public class BombController : MonoBehaviour
{
    public float explodeTime = 3f;
    public GameObject explosionEffect;
    public float explodeRadius;
    public float explosionForce = 10f;

    public int damage;

    protected bool hasExploded = false;

    public int chainGeneration = 0;

    public bool dealDirectDamage = true;

    public GameObject bombSound;

    // Explosion event
    public event Action<BombController> OnExplode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
          Invoke(nameof(Explode), explodeTime);
    }

    public virtual void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        if (explosionEffect != null)
        {
            GameObject effectObj =Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy( effectObj,3f);
        }

        if(bombSound != null)
        {
            GameObject soundObj = Instantiate(
                bombSound,
                transform.position,
                Quaternion.identity
            );

            Destroy(soundObj, 5f);
        }

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            explodeRadius
        );

        foreach (Collider hit in hits)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddExplosionForce(
                    explosionForce,
                    transform.position,
                    explodeRadius
                );
            }

            if (dealDirectDamage)
            {
                ZombieHealth enemy = hit.GetComponent<ZombieHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage, chainGeneration);
                }
                Zombie2Health enemy2 = hit.GetComponent<Zombie2Health>();
                if (enemy2 != null)
                {
                    enemy2.TakeDamage(damage, chainGeneration);
                }
                BigZombieHealth enemyBig = hit.GetComponent<BigZombieHealth>();
                if (enemyBig != null)
                {
                    enemyBig.TakeDamage(damage, chainGeneration);
                }
                BossHealth boss = hit.GetComponent<BossHealth>();
                if (boss != null)
                {
                    boss.TakeDamage(damage, chainGeneration);
                }
            }

            BossMove bossMove = hit.GetComponent<BossMove>();

            if (bossMove != null)
            {
                bossMove.TakeDown();
            }
        }

        // Notify explosion listeners
        OnExplode?.Invoke(this);

        Destroy(gameObject);
    }

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") ||
            collision.gameObject.CompareTag("Floor") ||
            collision.gameObject.CompareTag("Boss"))
        {
            Explode();
        }
    }
}
