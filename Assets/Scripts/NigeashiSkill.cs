using UnityEngine;

public class NigeashiSkill : SkillScript
{
    [SerializeField] float duration = 10f;
    [SerializeField] float speedMultiplier = 2f;
    float durationTimer = 0f;

    public bool IsActive { get; private set; } = false;

    PlayerController playerController;
    void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    protected override void ActivateSkill()
    {
        if (playerController == null)
            return;

        IsActive = true;

        durationTimer = duration + skillLevel * 1f;

        // Increase movement speed
        playerController.moveSpeedMultiplier = speedMultiplier;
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
    void EndSkill()
    {
        IsActive = false;
        durationTimer = 0f;

        // Reset movement speed
        if (playerController != null)
        {
            playerController.moveSpeedMultiplier = 1f;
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
