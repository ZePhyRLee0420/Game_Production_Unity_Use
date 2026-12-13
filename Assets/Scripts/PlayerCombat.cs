using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;

// General bomb data
public class BombData
{
    public GameObject prefab;
    public Vector3 position;
    public Vector3 force;

    public float damageMultiplier = 1f;

    public Action<GameObject> onSpawned;

    public BombData Copy()
    {
        return (BombData)MemberwiseClone();
    }
}

public class PlayerCombat : MonoBehaviour
{
    // Basic bomb stats
    public GameObject bombPrefab;
    public Transform throwPoint;

    public float throwForce = 15f;
    public int bombDamage = 10;
    public float explosionRadius = 5f;
    public float throwCooldown = 0.5f;

    private float cooldownTimer = 0f;

    public bool IsAttackLocked { get; set; } = false;

    private PlayerInputHandler inputHandler;

    // Attack modifiers
    public event Func<Action, Action> OnModifyAttack;

    // Bomb pattern modifiers
    public event Action<List<BombData>> OnModifyPattern;

    // Individual bomb modifiers
    public event Action<BombData> OnModifyBomb;

    void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
    }

    void OnEnable()
    {
        if (inputHandler != null)
        {
            inputHandler.OnThrow += ThrowBomb;
        }
    }

    void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    // Normal attack input
    void ThrowBomb()
    {
        if (cooldownTimer > 0f || IsAttackLocked)
            return;

        if (bombPrefab == null || throwPoint == null)
            return;

        cooldownTimer = throwCooldown;

        ExecuteAttack(ThrowNormalBomb);
    }

    // Execute an attack with skill effects
    public void ExecuteAttack(Action attack)
    {
        if (!isActiveAndEnabled || attack == null)
            return;

        if (OnModifyAttack != null)
        {
            foreach (Func<Action, Action> modifier
                in OnModifyAttack.GetInvocationList())
            {
                attack = modifier(attack);
            }
        }

        attack.Invoke();
    }

    // Normal bomb throwing
    void ThrowNormalBomb()
    {
        SpawnModifiedBomb(
            throwPoint.position,
            throwPoint.forward.normalized * throwForce
        );
    }

    // Spawn bombs with continuous skill effects
    public void SpawnModifiedBomb(
        Vector3 position,
        Vector3 force,
        float damageMultiplier = 1f)
    {
        if (!isActiveAndEnabled)
            return;

        BombData data = new BombData();

        data.prefab = bombPrefab;
        data.position = position;
        data.force = force;
        data.damageMultiplier = damageMultiplier;

        List<BombData> bombs = new List<BombData>();

        bombs.Add(data);

        OnModifyPattern?.Invoke(bombs);

        foreach (BombData bombData in bombs)
        {
            OnModifyBomb?.Invoke(bombData);

            GameObject bomb = SpawnBomb(
                bombData.prefab,
                bombData.position,
                bombData.force,
                bombData.damageMultiplier
            );

            if (bomb != null)
            {
                bombData.onSpawned?.Invoke(bomb);
            }
        }
    }

    // Spawn a single bomb without skill effects
    public GameObject SpawnBomb(
        GameObject prefab,
        Vector3 position,
        Vector3 force,
        float damageMultiplier = 1f)
    {
        if (prefab == null)
            return null;

        GameObject bomb = Instantiate(
            prefab,
            position,
            Quaternion.identity
        );

        BombController bombController =
            bomb.GetComponent<BombController>();

        if (bombController != null)
        {
            bombController.damage = Mathf.RoundToInt(
                bombDamage * damageMultiplier
            );

            bombController.explodeRadius = explosionRadius;
        }

        Rigidbody rb = bomb.GetComponent<Rigidbody>();

        if (rb != null && force != Vector3.zero)
        {
            rb.AddForce(force, ForceMode.Impulse);
        }

        return bomb;
    }

    void OnDisable()
    {
        if (inputHandler != null)
        {
            inputHandler.OnThrow -= ThrowBomb;
        }

        IsAttackLocked = false;

        if (bombPrefab != null)
        {
            BombController bombController =
                bombPrefab.GetComponent<BombController>();

            if (bombController != null &&
                bombController.explosionEffect != null)
            {
                bombController.explosionEffect.transform.localScale =
                    new Vector3(400f, 400f, 400f);
            }
        }
    }
}