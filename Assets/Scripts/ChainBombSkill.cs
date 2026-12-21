
using UnityEngine;

public class ChainBombSkill : SkillScript
{
    [SerializeField] private GameObject skillEffect;

    [SerializeField] private float duration = 2f;
    [SerializeField] private float spawnHeight = 1f;
    [SerializeField] private float spawnRadius = 0.5f;
    [SerializeField] private float splitForce = 5f;

    private PlayerCombat playerCombat;
    private GameObject currentEffect;

    private float durationTimer;
    private bool isActive = false;

    private float DamageMultiplier => 0.3f + skillLevel * 0.05f;
    private int BombCount => 1 + skillLevel;

    void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }

    void OnEnable()
    {
        EnemyDeathEvent.OnEnemyDeath += SpawnChainBombs;
    }

    protected override void ActivateSkill()
    {
        isActive = true;
        durationTimer = duration + skillLevel * 0.5f;

        if (skillEffect != null && currentEffect == null)
        {
            currentEffect = Instantiate(
                skillEffect,
                transform.position,
                Quaternion.identity
            );
        }
    }

    protected override void Update()
    {
        base.Update();

        if (!isActive)
            return;

        durationTimer -= Time.deltaTime;

        if (durationTimer <= 0f)
        {
            EndSkill();
        }
    }

    void LateUpdate()
    {
        if (currentEffect != null)
        {
            currentEffect.transform.position = transform.position;
        }
    }

    void SpawnChainBombs(Vector3 deathPosition, int damage, int chainGeneration)
    {
        if (!isActive)
            return;

        if (playerCombat == null || playerCombat.bombPrefab == null)
            return;

        int baseDamage;

        if (chainGeneration == 0)
        {
            baseDamage = playerCombat.bombDamage;
        }
        else
        {
            baseDamage = damage;
        }

        int nextDamage = Mathf.FloorToInt(baseDamage * DamageMultiplier);

        if (nextDamage <= 0)
            return;

        SpawnBombPattern(deathPosition, BombCount, nextDamage, chainGeneration + 1);
    }

    void SpawnBombPattern(Vector3 deathPosition, int count, int damage, int chainGeneration)
    {
        float startAngle = Random.Range(0f, 360f);

        for (int i = 0; i < count; i++)
        {
            float angle = startAngle + i * (360f / count);

            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward;

            Vector3 spawnPosition = deathPosition + Vector3.up * spawnHeight + direction * spawnRadius;

            Vector3 force = (direction + Vector3.up * 0.6f).normalized * splitForce;

            GameObject bomb = playerCombat.SpawnBomb(playerCombat.bombPrefab, spawnPosition, force);

            if (bomb != null)
            {
                BombController bombController = bomb.GetComponent<BombController>();

                if (bombController != null)
                {
                    bombController.damage = damage;
                    bombController.chainGeneration = chainGeneration;
                }
            }
        }
    }

    void EndSkill()
    {
        isActive = false;
        durationTimer = 0f;

        if (currentEffect != null)
        {
            Destroy(currentEffect);
            currentEffect = null;
        }
    }

    void OnDisable()
    {
        EnemyDeathEvent.OnEnemyDeath -= SpawnChainBombs;

        EndSkill();
    }
}