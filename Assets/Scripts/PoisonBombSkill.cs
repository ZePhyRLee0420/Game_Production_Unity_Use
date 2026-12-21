
using UnityEngine;
using UnityEngine.AI;
using System;
using System.Collections.Generic;

public class PoisonBombSkill : SkillScript
{
    [SerializeField] private GameObject skillEffect;
    [SerializeField] private GameObject poisonBombPrefab;
    [SerializeField] private GameObject poisonEffect;

    [SerializeField] private float duration = 15f;
    [SerializeField] private float damageInterval = 0.5f;
    [SerializeField] private float effectHeight = 1f;

    private PlayerCombat playerCombat;
    GameObject currentEffect;

    private float PoisonDuration => duration + skillLevel;

    private float DamageMultiplier => 0.1f + skillLevel * 0.05f;

    private class PoisonData
    {
        public float remainingTime;
        public float damageTimer;
        public int damage;
        public Action<int> takeDamage;
        public GameObject effect;
    }

    private Dictionary<GameObject, PoisonData> poisonedEnemies = new Dictionary<GameObject, PoisonData>();

    private List<GameObject> enemiesToRemove = new List<GameObject>();

    void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }

    protected override void ActivateSkill()
    {
        if (playerCombat == null ||
            playerCombat.throwPoint == null)
            return;

        // Spawn skill activation effect
        if (skillEffect != null)
        {
            currentEffect = Instantiate(
                skillEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(currentEffect, 3f);
        }

        GameObject prefab = poisonBombPrefab != null
            ? poisonBombPrefab
            : playerCombat.bombPrefab;

        // Calculate poison stats when throwing
        int poisonDamage = Mathf.Max(1, Mathf.RoundToInt( playerCombat.bombDamage * DamageMultiplier));

        float poisonDuration = PoisonDuration;

        GameObject bomb = playerCombat.SpawnBomb(prefab, playerCombat.throwPoint.position, playerCombat.throwPoint.forward.normalized * playerCombat.throwForce);

        if (bomb == null)
            return;

        BombController bombController = bomb.GetComponent<BombController>();

        if (bombController == null)
            return;

        // Disable direct explosion damage
        bombController.damage = 0;
        bombController.dealDirectDamage = false;

        bombController.OnExplode += explodedBomb =>
        {
            if (this != null && isActiveAndEnabled)
            {
                ApplyPoison(
                    explodedBomb,
                    poisonDamage,
                    poisonDuration
                );
            }
        };
    }

    void ApplyPoison(BombController bomb, int damage, float poisonDuration)
    {
        Collider[] hits = Physics.OverlapSphere(bomb.transform.position, bomb.explodeRadius);

        foreach (Collider hit in hits)
        {
            NavMeshAgent agent = hit.GetComponentInParent<NavMeshAgent>();

            if (agent == null)
                continue;

            GameObject enemy = agent.gameObject;

            // Already poisoned: ignore
            if (poisonedEnemies.ContainsKey(enemy))
                continue;

            ZombieHealth zombie = enemy.GetComponent<ZombieHealth>();

            Zombie2Health zombie2 = enemy.GetComponent<Zombie2Health>();

            BigZombieHealth bigZombie = enemy.GetComponent<BigZombieHealth>();

            BossHealth boss = enemy.GetComponent<BossHealth>();

            Action<int> takeDamage = null;

            if (zombie != null && !zombie.DieFlag)
            {
                takeDamage = value => zombie.TakeDamage(value);
            }
            else if (zombie2 != null && !zombie2.DieFlag)
            {
                takeDamage = value => zombie2.TakeDamage(value);
            }
            else if (bigZombie != null && !bigZombie.DieFlag)
            {
                takeDamage = value => bigZombie.TakeDamage(value);
            }
            else if (boss != null && !boss.dieFlag)
            {
                takeDamage = value => boss.TakeDamage(value);
            }

            if (takeDamage == null)
                continue;

            PoisonData data = new PoisonData();

            data.remainingTime = poisonDuration;
            data.damageTimer = damageInterval;
            data.damage = damage;
            data.takeDamage = takeDamage;

            // Spawn poison effect
            if (poisonEffect != null)
            {
                data.effect = Instantiate(
                    poisonEffect,
                    enemy.transform.position
                        + Vector3.up * effectHeight,
                    Quaternion.identity,
                    enemy.transform
                );
            }

            poisonedEnemies.Add(enemy, data);
        }
    }

    protected override void Update()
    {
        base.Update();

        UpdatePoison();
    }

    private void LateUpdate()
    {
        // Follow the player
        if (currentEffect != null)
        {
            currentEffect.transform.position = transform.position;
        }
    }

    void UpdatePoison()
    {
        enemiesToRemove.Clear();

        foreach (var entry in poisonedEnemies)
        {
            GameObject enemy = entry.Key;
            PoisonData data = entry.Value;

            if (enemy == null || IsEnemyDead(enemy))
            {
                enemiesToRemove.Add(enemy);
                continue;
            }

            float elapsedTime = Mathf.Min(
                Time.deltaTime,
                data.remainingTime
            );

            data.remainingTime -= elapsedTime;
            data.damageTimer -= elapsedTime;

            // Apply damage every 0.5 seconds
            while (data.damageTimer <= 0.00001f)
            {
                data.takeDamage?.Invoke(data.damage);

                data.damageTimer += damageInterval;

                if (enemy == null || IsEnemyDead(enemy))
                    break;
            }

            if (data.remainingTime <= 0f ||
                enemy == null ||
                IsEnemyDead(enemy))
            {
                enemiesToRemove.Add(enemy);
            }
        }

        foreach (GameObject enemy in enemiesToRemove)
        {
            RemovePoison(enemy);
        }
    }

    bool IsEnemyDead(GameObject enemy)
    {
        ZombieHealth zombie =
            enemy.GetComponent<ZombieHealth>();

        if (zombie != null)
            return zombie.DieFlag;

        Zombie2Health zombie2 =
            enemy.GetComponent<Zombie2Health>();

        if (zombie2 != null)
            return zombie2.DieFlag;

        BigZombieHealth bigZombie =
            enemy.GetComponent<BigZombieHealth>();

        if (bigZombie != null)
            return bigZombie.DieFlag;

        BossHealth boss =
            enemy.GetComponent<BossHealth>();

        if (boss != null)
            return boss.dieFlag;

        return true;
    }

    void RemovePoison(GameObject enemy)
    {
        if (poisonedEnemies.TryGetValue(
            enemy, out PoisonData data))
        {
            if (data.effect != null)
            {
                Destroy(data.effect);
            }

            poisonedEnemies.Remove(enemy);
        }
    }

    void OnDisable()
    {
        foreach (var entry in poisonedEnemies)
        {
            if (entry.Value.effect != null)
            {
                Destroy(entry.Value.effect);
            }
        }

        poisonedEnemies.Clear();
        enemiesToRemove.Clear();
    }
}
