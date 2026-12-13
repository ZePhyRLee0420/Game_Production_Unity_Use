using NUnit.Framework.Internal;
using UnityEngine;

public class NoBlindSpotsSkill : SkillScript
{
    [SerializeField] private int bombCount = 8;
    [SerializeField] private float spawnRadius = 1.5f;
    [SerializeField] private GameObject effect;

    private GameObject currentEffect;
    private PlayerCombat playerCombat;

    void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }

    protected override void ActivateSkill()
    {
        if (playerCombat == null ||
            playerCombat.bombPrefab == null ||
            playerCombat.throwPoint == null)
        {
            return;
        }

        if (effect != null)
        {
            currentEffect = Instantiate(
                effect,
                transform.position,
                Quaternion.identity
            );
        }

        // Spawn bombs in all directions
        for (int i = 0; i < bombCount; i++)
        {
            float angle = i * (360f / bombCount);

            Vector3 direction =
                Quaternion.AngleAxis(angle, Vector3.up) *
                playerCombat.throwPoint.forward;

            Vector3 horizontalDirection = new Vector3(
                direction.x,
                0f,
                direction.z
            ).normalized;

            Vector3 spawnPosition = new Vector3(
                transform.position.x,
                playerCombat.throwPoint.position.y,
                transform.position.z
            );

            spawnPosition +=
                horizontalDirection * spawnRadius;

            Vector3 force =
                direction.normalized *
                playerCombat.throwForce;

            playerCombat.SpawnBomb(
                playerCombat.bombPrefab,
                spawnPosition,
                force
            );
        }
    }

    void LateUpdate()
    {
        if (currentEffect != null)
        {
            currentEffect.transform.position =
                transform.position;
        }
    }

    public override void LevelUpSkill()
    {
        base.LevelUpSkill();

        skillCooldown = Mathf.Max(1f, skillCooldown - 1f);
    }
}