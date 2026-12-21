
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class NonAggressionPactSkill : SkillScript
{
    [SerializeField] private GameObject skillEffect;
    [SerializeField] private GameObject slowEffect;

    [SerializeField] private float duration = 7.5f;
    [SerializeField] private float radius = 5f;
    [SerializeField] private float checkInterval = 0.1f;
    [SerializeField] private float effectHeight = 0f;

    private GameObject currentEffect;

    private float durationTimer;
    private float checkTimer;

    private bool isActive = false;

    private float SlowMultiplier => Mathf.Clamp01(1f - (0.4f + skillLevel * 0.1f));

    // Store original enemy movement speeds
    private Dictionary<NavMeshAgent, float> slowedEnemies = new Dictionary<NavMeshAgent, float>();

    // Store enemy slow effects
    private Dictionary<NavMeshAgent, GameObject> enemyEffects  = new Dictionary<NavMeshAgent, GameObject>();

    private HashSet<NavMeshAgent> enemiesInRange = new HashSet<NavMeshAgent>();

    private List<NavMeshAgent> enemiesToRemove = new List<NavMeshAgent>();

    protected override void ActivateSkill()
    {
        isActive = true;
        durationTimer = duration;
        checkTimer = checkInterval;

        // Spawn player skill effect
        if (skillEffect != null && currentEffect == null)
        {
            currentEffect = Instantiate(
                skillEffect,
                transform.position,
                Quaternion.identity
            );
        }

        UpdateSlowEffect();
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
            return;
        }

        checkTimer -= Time.deltaTime;

        if (checkTimer <= 0f)
        {
            UpdateSlowEffect();
            checkTimer = checkInterval;
        }
    }

    void LateUpdate()
    {
        // Follow the player
        if (currentEffect != null)
        {
            currentEffect.transform.position = transform.position;
        }
    }

    void UpdateSlowEffect()
    {
        enemiesInRange.Clear();

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            radius
        );

        foreach (Collider hit in hits)
        {
            NavMeshAgent agent =
                hit.GetComponentInParent<NavMeshAgent>();

            if (agent == null || !agent.enabled)
                continue;

            if (!agent.CompareTag("Enemy") &&
                !agent.CompareTag("Boss"))
                continue;

            // Prevent duplicate detection
            if (!enemiesInRange.Add(agent))
                continue;

            // Save original movement speed
            if (!slowedEnemies.ContainsKey(agent))
            {
                slowedEnemies.Add(agent, agent.speed);

                SpawnSlowEffect(agent);
            }

            // Apply slow effect
            agent.speed =
                slowedEnemies[agent] * SlowMultiplier;
        }

        enemiesToRemove.Clear();

        foreach (var enemy in slowedEnemies)
        {
            NavMeshAgent agent = enemy.Key;

            // Remove destroyed enemies
            if (agent == null)
            {
                enemiesToRemove.Add(agent);
                continue;
            }

            // Restore enemies outside the range
            if (!enemiesInRange.Contains(agent))
            {
                agent.speed = enemy.Value;

                enemiesToRemove.Add(agent);
            }
        }

        foreach (NavMeshAgent agent in enemiesToRemove)
        {
            RemoveSlowEffect(agent);

            slowedEnemies.Remove(agent);
        }
    }

    void SpawnSlowEffect(NavMeshAgent agent)
    {
        if (slowEffect == null)
            return;

        if (enemyEffects.ContainsKey(agent))
            return;

        GameObject effect = Instantiate(
            slowEffect,
            agent.transform.position + Vector3.up * effectHeight,
            Quaternion.identity,
            agent.transform
        );

        enemyEffects.Add(agent, effect);
    }

    void RemoveSlowEffect(NavMeshAgent agent)
    {
        if (enemyEffects.TryGetValue(agent, out GameObject effect))
        {
            if (effect != null)
            {
                Destroy(effect);
            }

            enemyEffects.Remove(agent);
        }
    }

    void EndSkill()
    {
        isActive = false;
        durationTimer = 0f;
        checkTimer = 0f;

        // Restore all enemy movement speeds
        foreach (var enemy in slowedEnemies)
        {
            if (enemy.Key != null)
            {
                enemy.Key.speed = enemy.Value;
            }
        }

        // Destroy all enemy slow effects
        foreach (var enemy in enemyEffects)
        {
            if (enemy.Value != null)
            {
                Destroy(enemy.Value);
            }
        }

        slowedEnemies.Clear();
        enemyEffects.Clear();
        enemiesInRange.Clear();
        enemiesToRemove.Clear();

        // Destroy player skill effect
        if (currentEffect != null)
        {
            Destroy(currentEffect);
            currentEffect = null;
        }
    }

    public override void LevelUpSkill()
    {
        base.LevelUpSkill();

        skillCooldown = Mathf.Max(1f, skillCooldown - 1f);
    }

    void OnDisable()
    {
        EndSkill();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
