using UnityEngine;

public class OkimiyageSkill : SkillScript
{
    [SerializeField] private GameObject effect;

    [SerializeField] private float duration = 7.5f;
    [SerializeField] private float spawnHeight = 0.5f;
    [SerializeField] private float spawnOffset = 1.5f;

    private GameObject currentEffect;

    private float durationTimer = 0f;

    public bool IsActive { get; private set; } = false;

    private PlayerDashController dashController;
    private PlayerCombat playerCombat;

    void Awake()
    {
        dashController = GetComponent<PlayerDashController>();
        playerCombat = GetComponent<PlayerCombat>();
    }

    void OnEnable()
    {
        if (dashController != null)
        {
            dashController.OnDashStart += LeaveBomb;
        }
    }

    protected override void ActivateSkill()
    {
        IsActive = true;
        durationTimer = duration;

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

    // Leave bombs when dashing
    void LeaveBomb()
    {
        if (!IsActive)
            return;

        if (playerCombat == null ||
            playerCombat.bombPrefab == null)
        {
            return;
        }

        Vector3 spawnPosition =
            transform.position +
            Vector3.up * spawnHeight -
            transform.forward * spawnOffset;

        playerCombat.ExecuteAttack(() =>
        {
            Vector3 spawnPosition = transform.position + Vector3.up * spawnHeight - transform.forward * spawnOffset;

            playerCombat.SpawnModifiedBomb(spawnPosition, Vector3.zero);
        });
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

    public override void LevelUpSkill()
    {
        base.LevelUpSkill();

        skillCooldown = Mathf.Max(
            1f,
            skillCooldown - 1f
        );
    }

    void OnDisable()
    {
        if (dashController != null)
        {
            dashController.OnDashStart -= LeaveBomb;
        }

        EndSkill();
    }

























    //[SerializeField] GameObject effect;
    //private GameObject currentEffect;
    //[SerializeField] float duration = 7.5f;
    //[SerializeField] float spawnHeight = 0.5f;
    //[SerializeField] float spawnOffset = 1.5f;
    //float durationTimer = 0f;
    //public bool IsActive { get; private set; } = false;

    //PlayerDashController dashController;
    //PlayerCombat playerCombat;
    //void Awake()
    //{
    //    dashController = GetComponent<PlayerDashController>();
    //    playerCombat = GetComponent<PlayerCombat>();
    //}
    //void OnEnable()
    //{
    //    if (dashController != null)
    //    {
    //        dashController.OnDashStart += LeaveBomb;
    //    }
    //}

    //protected override void ActivateSkill()
    //{
    //    IsActive = true;
    //    currentEffect = Instantiate(effect, transform.position, Quaternion.identity);
    //    durationTimer = duration;
    //}
    //protected override void Update()
    //{
    //    base.Update();

    //    if (!IsActive)
    //        return;

    //    durationTimer -= Time.deltaTime;

    //    if (durationTimer <= 0f)
    //    {
    //        IsActive = false;
    //        durationTimer = 0f;
    //    }
    //}
    //void LateUpdate()
    //{
    //    if (IsActive && currentEffect != null)
    //    {
    //        currentEffect.transform.position = transform.position;
    //    }
    //}
    //void LeaveBomb()
    //{
    //    if (!IsActive)
    //        return;

    //    if (playerCombat == null ||
    //        playerCombat.bombPrefab == null)
    //        return;

    //    Vector3 spawnPosition = transform.position + Vector3.up * spawnHeight - transform.forward * spawnOffset;

    //    GameObject bomb = Instantiate(
    //        playerCombat.bombPrefab,
    //        spawnPosition,
    //        Quaternion.identity
    //    );

    //    BombController bombController =
    //        bomb.GetComponent<BombController>();

    //    if (bombController != null)
    //    {
    //        bombController.damage = Mathf.RoundToInt(playerCombat.bombDamage * playerCombat.damageBoostMultiplier);
    //        bombController.explodeRadius = playerCombat.explosionRadius;
    //    }
    //}
    //public override void LevelUpSkill()
    //{
    //    base.LevelUpSkill();

    //    skillCooldown = Mathf.Max(1f, skillCooldown - 1f);
    //}
}
