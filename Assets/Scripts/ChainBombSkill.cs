
using UnityEngine;

public class ChainBombSkill : SkillScript
{
    [SerializeField] private GameObject effect;

    // Skill settings
    [SerializeField] private float duration = 2f;

    // Bomb settings
    [SerializeField] private float spawnHeight = 1f;
    [SerializeField] private float spawnRadius = 0.5f;
    [SerializeField] private float splitForce = 5f;

    private GameObject currentEffect;
    private PlayerCombat playerCombat;

    private float durationTimer = 0f;

    public bool IsActive { get; private set; } = false;

    public float DamageMultiplier
    {
        get { return 0.3f + skillLevel * 0.05f; }
    }

    public int BombCount
    {
        get { return 1 + skillLevel; }
    }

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
        IsActive = true;

        durationTimer = duration + skillLevel * 0.5f;

        if (currentEffect != null)
        {
            Destroy(currentEffect);
        }

        if (effect != null)
        {
            currentEffect = Instantiate(
                effect,
                transform.position,
                Quaternion.identity
            );
        }
    }

    // Called when an enemy dies
    void SpawnChainBombs(Vector3 deathPosition)
    {
        if (!IsActive)
            return;

        if (playerCombat == null ||
            playerCombat.bombPrefab == null)
        {
            return;
        }

        SpawnBombPattern(
       deathPosition,
       BombCount,
       DamageMultiplier
   );
    }

    // Spawn bombs in different directions
    void SpawnBombPattern(
    Vector3 deathPosition,
    int count,
    float multiplier)
    {
        float startAngle = Random.Range(0f, 360f);

        for (int i = 0; i < count; i++)
        {
            float angle =
                startAngle + i * (360f / count);

            Vector3 direction =
                Quaternion.AngleAxis(angle, Vector3.up) *
                Vector3.forward;

            Vector3 spawnPosition =
                deathPosition +
                Vector3.up * spawnHeight +
                direction * spawnRadius;

            Vector3 force =
                (direction + Vector3.up * 0.6f)
                .normalized * splitForce;

            playerCombat.SpawnBomb(
                playerCombat.bombPrefab,
                spawnPosition,
                force,
                multiplier
            );
        }
    }

    protected override void Update()
    {
        base.Update();

        if (!IsActive)
            return;

        durationTimer -= Time.deltaTime;

        if (durationTimer <= 0f)
        {
            EndSkill();
        }
    }

    void LateUpdate()
    {
        if (IsActive && currentEffect != null)
        {
            currentEffect.transform.position =
                transform.position;
        }
    }

    void EndSkill()
    {
        IsActive = false;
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
