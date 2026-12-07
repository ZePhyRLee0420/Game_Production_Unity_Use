using NUnit.Framework.Internal;
using UnityEngine;

public class GunpowderSkill : SkillScript
{
    [SerializeField] GameObject effect;
    private GameObject currentEffect;
    [SerializeField] float duration = 2.5f;
    float durationTimer = 0f;
    public bool IsActive { get; private set; } = false;
    PlayerCombat playerCombat;
    void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }

    public float DamageMultiplier
    {
        get
        {
            return 3f + skillLevel * 0.4f;
        }
    }
    protected override void ActivateSkill()
    {
        if (playerCombat == null)
            return;

        IsActive = true;

        currentEffect = Instantiate(effect, transform.position, Quaternion.identity);

        durationTimer = duration + skillLevel * 0.5f;

        // Increase bomb damage
        playerCombat.damageBoostMultiplier = DamageMultiplier;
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
            currentEffect.transform.position = transform.position;
        }
    }
    void EndSkill()
    {
        IsActive = false;
        durationTimer = 0f;

        // Reset damage multiplier
        if (playerCombat != null)
        {
            playerCombat.damageBoostMultiplier = 1f;
        }
    }
    void OnDisable()
    {
        if (IsActive)
        {
            EndSkill();
        }
    }
}
