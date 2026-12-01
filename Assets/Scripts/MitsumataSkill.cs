using UnityEngine;

public class MitsumataSkill : SkillScript
{
    [SerializeField] float duration = 5f;
    [SerializeField] GameObject effect;
    private GameObject currentEffect;
    float durationTimer = 0f;
    public bool IsActive { get; private set; } = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public float DamageMultiplier
    {
        get
        {
            return 0.8f + skillLevel * 0.1f;
        }
    }

    protected override void ActivateSkill()
    {
        IsActive = true;
        currentEffect = Instantiate(effect, transform.position, Quaternion.identity);
        durationTimer = duration;
    }

    void LateUpdate()
    {
        if (IsActive && currentEffect != null)
        {
            currentEffect.transform.position = transform.position;
        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (!IsActive)
            return;

        durationTimer -= Time.deltaTime;

        if (durationTimer <= 0f)
        {
            IsActive = false;
            durationTimer = 0f;
        }
    }
    void OnDisable()
    {
        IsActive = false;
        durationTimer = 0f;
    }
}
