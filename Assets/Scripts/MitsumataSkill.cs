using System.Collections.Generic;
using UnityEngine;

public class MitsumataSkill : SkillScript
{
    [SerializeField] private float duration = 5f;
    [SerializeField] private GameObject effect;

    [SerializeField] private float spreadAngle = 20f;
    [SerializeField] private float sideOffset = 0.6f;

    private GameObject currentEffect;
    private PlayerCombat playerCombat;

    private float durationTimer = 0f;

    public bool IsActive { get; private set; } = false;

    public float DamageMultiplier
    {
        get { return 0.8f + skillLevel * 0.1f; }
    }

    void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
    }

    void OnEnable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnModifyPattern += ModifyPattern;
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

    // Modify the bomb pattern
    void ModifyPattern(List<BombData> bombs)
    {
        if (!IsActive)
            return;

        List<BombData> newBombs = new List<BombData>();

        foreach (BombData original in bombs)
        {
            BombData left = CreateBomb(
                original, -spreadAngle, -sideOffset
            );

            BombData center = CreateBomb(
                original, 0f, 0f
            );

            BombData right = CreateBomb(
                original, spreadAngle, sideOffset
            );

            newBombs.Add(left);
            newBombs.Add(center);
            newBombs.Add(right);
        }

        bombs.Clear();
        bombs.AddRange(newBombs);
    }

    // Create a modified bomb
    BombData CreateBomb(
        BombData original,
        float angle,
        float offset)
    {
        BombData data = original.Copy();

        Vector3 forward = Vector3.ProjectOnPlane(
            original.force,
            Vector3.up
        );

        if (forward.sqrMagnitude < 0.001f)
        {
            forward = transform.forward;
        }

        Vector3 right = Vector3.Cross(
            Vector3.up,
            forward.normalized
        );

        data.position += right * offset;

        data.force =
            Quaternion.AngleAxis(angle, Vector3.up) *
            original.force;

        data.damageMultiplier *= DamageMultiplier;

        return data;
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
            playerCombat.OnModifyPattern -= ModifyPattern;
        }

        EndSkill();
    }


















    //[SerializeField] float duration = 5f;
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
    //        return 0.8f + skillLevel * 0.1f;
    //    }
    //}

    //protected override void ActivateSkill()
    //{
    //    IsActive = true;
    //    currentEffect = Instantiate(effect, transform.position, Quaternion.identity);
    //    durationTimer = duration;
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
}
