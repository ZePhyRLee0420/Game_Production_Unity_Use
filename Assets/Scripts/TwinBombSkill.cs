using UnityEngine;

public class TwinBombSkill : SkillScript
{
    // Skill settings
    [SerializeField] private float duration = 10f;
    [SerializeField] private GameObject effect;

    // Small bomb settings
    [SerializeField] private GameObject smallBombPrefab;
    [SerializeField] private float splitForce = 5f;
    [SerializeField] private float radiusMultiplier = 0.5f;
    private GameObject currentEffect;
    private PlayerCombat playerCombat;

    private float durationTimer = 0f;

    public bool IsActive { get; private set; } = false;

    public float DamageMultiplier
    {
        get { return 0.5f + skillLevel * 0.1f; }
    }
    void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }

    void OnEnable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnModifyBomb += ModifyBomb;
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
            currentEffect = Instantiate(effect, transform.position, Quaternion.identity);
        }
    }
    // Register the split effect
    void ModifyBomb(BombData data)
    {
        if (!IsActive || smallBombPrefab == null)
            return;

        Vector3 direction = data.force.normalized;

        if (direction == Vector3.zero)
        {
            direction = transform.forward;
        }

        float multiplier = DamageMultiplier;

        data.onSpawned += (bomb) =>
        {
            BombController controller = bomb.GetComponent<BombController>();

            if (controller != null)
            {
                controller.OnExplode += (explodedBomb) =>
                {
                    SplitBomb(explodedBomb, direction, multiplier);
                };
            }
        };
    }

    // Split into two small bombs
    void SplitBomb(BombController parentBomb, Vector3 direction, float multiplier)
    {
        Vector3 forward = Vector3.ProjectOnPlane( direction, Vector3.up);

        Vector3 splitRight = Vector3.right;

        if (forward.sqrMagnitude > 0.001f)
        {
            splitRight = Vector3.Cross(Vector3.up, forward.normalized);
        }

        SpawnSmallBomb(parentBomb, -splitRight,multiplier);

        SpawnSmallBomb(parentBomb, splitRight, multiplier);
    }

    // Spawn a small bomb
    void SpawnSmallBomb(BombController parentBomb, Vector3 direction, float multiplier)
    {
        if (smallBombPrefab == null)
            return;

        Vector3 spawnPosition = parentBomb.transform.position + Vector3.up * 1f + direction * 0.5f;

        GameObject smallBomb = Instantiate(
            smallBombPrefab,
            spawnPosition,
            Quaternion.identity
        );

        BombController bomb = smallBomb.GetComponent<BombController>();

        if (bomb != null)
        {
            bomb.damage = Mathf.RoundToInt(parentBomb.damage * multiplier);

            bomb.explodeRadius = parentBomb.explodeRadius * radiusMultiplier;
        }

        Rigidbody rb = smallBomb.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 launchDirection = (direction + Vector3.up * 0.6f).normalized;

            rb.AddForce(
                launchDirection * splitForce,
                ForceMode.Impulse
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
        if (playerCombat != null)
        {
            playerCombat.OnModifyBomb -= ModifyBomb;
        }

        EndSkill();
    }













    //[SerializeField] float duration = 10f;
    //[SerializeField] GameObject effect;
    //private GameObject currentEffect;
    //float durationTimer = 0f;
    //public bool IsActive { get; private set; } = false;
    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{

    //}
    //public float DamageMultiplier
    //{
    //    get
    //    {
    //        return 0.5f + skillLevel * 0.1f;
    //    }
    //}

    //protected override void ActivateSkill()
    //{
    //    IsActive = true;
    //    currentEffect = Instantiate(effect, transform.position, Quaternion.identity);
    //    durationTimer = duration;
    //}

    //private void LateUpdate()
    //{
    //    if (IsActive && currentEffect != null)
    //    {
    //        currentEffect.transform.position = transform.position;
    //    }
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
    //void OnDisable()
    //{
    //    IsActive = false;
    //}
}
