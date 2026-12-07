using NUnit.Framework.Internal;
using UnityEngine;

public class NoBlindSpotsSkill : SkillScript
{
    [SerializeField] int bombCount = 8;
    [SerializeField] float spawnRadius = 1.5f;
    [SerializeField] GameObject effect;
    private GameObject currentEffect;
    PlayerCombat playerCombat;

    void Start()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }
    void LateUpdate()
    {
        if (currentEffect != null)
        {
            currentEffect.transform.position = transform.position;
        }
    }

    protected override void ActivateSkill()
    {
        if (playerCombat == null || playerCombat.bombPrefab == null || playerCombat.throwPoint == null)
            return;

        currentEffect = Instantiate(effect, transform.position, Quaternion.identity);

        for (int i = 0; i < bombCount; i++)
        {
            float angle = i * (360f / bombCount);

            playerCombat.ThrowSingleBomb(playerCombat.bombPrefab, angle, 0f, 1f, spawnRadius);
        }
    }

    public override void LevelUpSkill()
    {
        base.LevelUpSkill();

        skillCooldown = Mathf.Max(1f, skillCooldown - 1f);
    }
}
