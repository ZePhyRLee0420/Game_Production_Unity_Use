using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    // Bomb throwing
    public GameObject bombPrefab;
    public Transform throwPoint;
    public float throwForce = 15f;
    public int bombDamage = 10;
    public float damageBoostMultiplier = 1f;
    public float explosionRadius = 5f;
    public float throwCooldown = 0.5f;
    float cooldownTimer = 0f;
    PlayerInputHandler inputHandler;

    //twin bomb
    [SerializeField] GameObject twinBombPrefab;
    TwinBombSkill twinBombSkill;

    //mitsumata bomb
    MitsumataSkill mitsumataSkill;

    //overdrive skill
    OverdriveSkill overdriveSkill;

    [SerializeField] int overdriveBombCount = 10;
    [SerializeField] float overdriveInterval = 0.1f;
    bool isBurstFiring = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputHandler = GetComponent<PlayerInputHandler>();

        if (inputHandler != null)
        {
            inputHandler.OnThrow += ThrowBomb;
        }

        twinBombSkill = GetComponent<TwinBombSkill>();
        mitsumataSkill = GetComponent<MitsumataSkill>();
        overdriveSkill = GetComponent<OverdriveSkill>();
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
        //Debug.Log("Damage = " + bombDamage);
    }
    void ThrowBomb()
    {
        if (cooldownTimer > 0f || isBurstFiring)
            return;

        if (bombPrefab == null || throwPoint == null)
            return;

        // Overdrive: fire 10 bombs in one second
        if (overdriveSkill != null && overdriveSkill.IsActive)
        {
            StartCoroutine(OverdriveBurst());
        }
        else
        {
            cooldownTimer = throwCooldown;
            ThrowBombPattern();
        }
    }
    IEnumerator OverdriveBurst()
    {
        isBurstFiring = true;

        // Start the normal throwing cooldown
        cooldownTimer = throwCooldown;
        float multiplier = overdriveSkill.DamageMultiplier;

        for (int i = 0; i < overdriveBombCount; i++)
        {
            ThrowBombPattern(multiplier);

            if (i < overdriveBombCount - 1)
            {
                yield return new WaitForSeconds(overdriveInterval);
            }
        }

        isBurstFiring = false;
    }
    void ThrowBombPattern(float overdriveMultiplier = 1f)
    {   
        GameObject prefabToThrow = bombPrefab;

        //twin bomb skill check
        if (twinBombSkill != null &&
            twinBombSkill.IsActive &&
            twinBombPrefab != null)
        {
            prefabToThrow = twinBombPrefab;
        }

        //mitsumata skill check
        if (mitsumataSkill != null &&
            mitsumataSkill.IsActive)
        {
            float multiplier = mitsumataSkill.DamageMultiplier * overdriveMultiplier;

            ThrowSingleBomb(prefabToThrow, -20f, -0.6f, multiplier);
            ThrowSingleBomb(prefabToThrow, 0f, 0f, multiplier);
            ThrowSingleBomb(prefabToThrow, 20f, 0.6f, multiplier);
        }
        else
        {
            ThrowSingleBomb(prefabToThrow, 0f, 0f, overdriveMultiplier);
        }

        //GameObject bomb = Instantiate(prefabToThrow, throwPoint.position, Quaternion.identity);

        //BombController bombController = bomb.GetComponent<BombController>();

        //bombController.damage = bombDamage;

        //bombController.explodeRadius = explosionRadius;

        //TwinBombController twinBombController = bomb.GetComponent<TwinBombController>();

        //if (twinBombController != null && twinBombSkill != null)
        //{
        //    twinBombController.damageMultiplier =
        //        twinBombSkill.DamageMultiplier;
        //}

        //Rigidbody rb = bomb.GetComponent<Rigidbody>();

        //rb.AddForce(throwPoint.forward * throwForce, ForceMode.Impulse);
    }
    public void ThrowSingleBomb(GameObject prefab, float angle, float sideOffset, float damageMultiplier, float radialOffset = 0f)
    {
        Vector3 direction =
            Quaternion.AngleAxis(angle, Vector3.up) *
            throwPoint.forward;

        Vector3 spawnPosition =
            throwPoint.position +
            throwPoint.right * sideOffset;

        if (radialOffset > 0f)
        {
            Vector3 horizontalDirection = new Vector3(direction.x, 0f, direction.z).normalized;

            spawnPosition = new Vector3(transform.position.x, throwPoint.position.y, transform.position.z) + horizontalDirection * radialOffset;
        }

        GameObject bomb = Instantiate(
            prefab,
            spawnPosition,
            Quaternion.identity
        );

        BombController bombController =
            bomb.GetComponent<BombController>();

        if (bombController != null)
        {
            bombController.damage = Mathf.RoundToInt(bombDamage * damageMultiplier * damageBoostMultiplier);

            bombController.explodeRadius = explosionRadius;
        }

        // Apply Twin Bomb skill level
        TwinBombController twinBombController =
            bomb.GetComponent<TwinBombController>();

        if (twinBombController != null && twinBombSkill != null)
        {
            // Save the throwing direction
            twinBombController.SetThrowDirection(direction);

            // Apply Twin Bomb skill level
            twinBombController.damageMultiplier = twinBombSkill.DamageMultiplier;
        }

        Rigidbody rb = bomb.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(
                direction.normalized * throwForce,
                ForceMode.Impulse
            );
        }
    }

    //public void ThrowAllDirections(int bombCount)
    //{
    //    if (bombPrefab == null || throwPoint == null)
    //        return;

    //    if (bombCount <= 0)
    //        return;

    //    for (int i = 0; i < bombCount; i++)
    //    {
    //        float angle = i * (360f / bombCount);

    //        ThrowSingleBomb(bombPrefab, angle, 0f, 1f);
    //    }
    //}
    void OnDisable()
    {
        StopAllCoroutines();
        bombPrefab.GetComponent<BombController>().explosionEffect.transform.localScale = new Vector3(400f, 400f, 400f);
        isBurstFiring = false;
    }
    void OnDestroy()
    {
        if (inputHandler != null)
        {
            inputHandler.OnThrow -= ThrowBomb;
        }
    }
}
