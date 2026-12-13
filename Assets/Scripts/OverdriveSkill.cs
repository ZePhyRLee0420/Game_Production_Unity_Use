using UnityEngine;
using System.Collections;
using System;

public class OverdriveSkill : SkillScript
{
    [SerializeField] private float baseDuration = 5f;
    [SerializeField] private GameObject effect;

    // Burst settings
    [SerializeField] private int bombCount = 10;
    [SerializeField] private float interval = 0.1f;

    private GameObject currentEffect;
    private PlayerCombat playerCombat;

    private float durationTimer = 0f;
    private int activeBursts = 0;

    private bool isBurstAttack = false;
    private float burstDamageMultiplier = 1f;

    public bool IsActive { get; private set; } = false;

    public float DamageMultiplier
    {
        get { return 0.3f + skillLevel * 0.05f; }
    }

    void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }

    void OnEnable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnModifyAttack += ModifyAttack;
            playerCombat.OnModifyBomb += ModifyBomb;
        }
    }

    protected override void ActivateSkill()
    {
        IsActive = true;
        durationTimer = baseDuration;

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

    // Modify the attack function
    Action ModifyAttack(Action attack)
    {
        if (!IsActive)
            return attack;

        return () =>
        {
            StartCoroutine(OverdriveBurst(attack));
        };
    }

    // Execute multiple attacks
    IEnumerator OverdriveBurst(Action attack)
    {
        activeBursts++;
        playerCombat.IsAttackLocked = true;

        float multiplier = DamageMultiplier;

        try
        {
            for (int i = 0; i < bombCount; i++)
            {
                isBurstAttack = true;
                burstDamageMultiplier = multiplier;

                try
                {
                    attack.Invoke();
                }
                finally
                {
                    isBurstAttack = false;
                    burstDamageMultiplier = 1f;
                }

                if (i < bombCount - 1)
                {
                    yield return new WaitForSeconds(interval);
                }
            }
        }
        finally
        {
            activeBursts--;

            if (activeBursts <= 0)
            {
                activeBursts = 0;
                playerCombat.IsAttackLocked = false;
            }
        }
    }

    // Modify each bomb's damage
    void ModifyBomb(BombData data)
    {
        if (!isBurstAttack)
            return;

        data.damageMultiplier *= burstDamageMultiplier;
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
        StopAllCoroutines();

        if (playerCombat != null)
        {
            playerCombat.OnModifyAttack -= ModifyAttack;
            playerCombat.OnModifyBomb -= ModifyBomb;

            playerCombat.IsAttackLocked = false;
        }

        activeBursts = 0;
        isBurstAttack = false;
        burstDamageMultiplier = 1f;

        EndSkill();
    }
}






























    //[SerializeField] float baseDuration = 5f;
    //[SerializeField] GameObject effect;
    //private GameObject currentEffect;

    //float durationTimer = 0f;

    //public bool IsActive { get; private set; } = false;

    ////public float Duration
    ////{
    ////    get
    ////    {
    ////        return baseDuration + skillLevel * 1f;
    ////    }
    ////}
    //public float DamageMultiplier
    //{
    //    get
    //    {
    //        return 0.3f + skillLevel * 0.05f;
    //    }
    //}
    //protected override void ActivateSkill()
    //{
    //    IsActive = true;
    //    currentEffect = Instantiate(effect, transform.position, Quaternion.identity);
    //    durationTimer = baseDuration;
    //}

    //void LateUpdate()
    //{
    //    if (IsActive && currentEffect != null)
    //    {
    //        currentEffect.transform.position = transform.position;
    //    }
    //}
    //// Update is called once per frame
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
    //void OnDisable()
    //{
    //    IsActive = false;
    //    durationTimer = 0f;
    //}
    //}


