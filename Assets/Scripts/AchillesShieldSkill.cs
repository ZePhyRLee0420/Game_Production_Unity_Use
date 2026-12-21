
using Unity.VisualScripting;
using UnityEngine;

public class AchillesShieldSkill : SkillScript
{
    [SerializeField] GameObject skillEffect;
    [SerializeField] GameObject shieldEffect;

    [SerializeField] float duration = 7.5f;
    [SerializeField] float skillEffectDuration = 2f;
    [SerializeField] float shieldHeight = 1f;

    private PlayerHealth playerHealth;

    private GameObject currentShield;

    private float durationTimer;
    private int remainingBlocks;

    private bool isActive = false;

    private int MaxBlocks => 1 + skillLevel;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnBlockDamage += BlockDamage;
        }
    }

    protected override void ActivateSkill()
    {
        isActive = true;

        durationTimer = duration;
        remainingBlocks = MaxBlocks;

        // Spawn skill activation effect
        if (skillEffect != null)
        {
            GameObject effect = Instantiate(
                skillEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, skillEffectDuration);
        }

        // Spawn rotating shield effect
        if (shieldEffect != null && currentShield == null)
        {
            currentShield = Instantiate(
                shieldEffect,
                transform.position + Vector3.up * shieldHeight,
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
        if (skillEffect != null && currentShield != null)
        {
            skillEffect.transform.position = transform.position;
            currentShield.transform.position = transform.position + Vector3.up * shieldHeight;
        }
    }

    bool BlockDamage(int damage)
    {
        if (!isActive || remainingBlocks <= 0)
        {
            return false;
        }

        // Consume one shield charge
        remainingBlocks--;

        // End skill when all charges are consumed
        if (remainingBlocks <= 0)
        {
            EndSkill();
        }

        // Block incoming damage
        return true;
    }

    void EndSkill()
    {
        isActive = false;

        durationTimer = 0f;
        remainingBlocks = 0;

        // Destroy rotating shield
        if (currentShield != null)
        {
            Destroy(currentShield);
            currentShield = null;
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
        if (playerHealth != null)
        {
            playerHealth.OnBlockDamage -= BlockDamage;
        }

        EndSkill();
    }
}
