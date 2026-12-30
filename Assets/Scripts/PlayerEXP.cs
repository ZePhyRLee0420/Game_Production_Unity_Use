using UnityEngine;
using UnityEngine.VFX;

public class PlayerEXP : MonoBehaviour
{
    public float currentEXP = 0;
    public int currentLevel = 1;
    public float EXPtoNextLevel = 10;
    public float EXPMultiplier = 1f;
    [SerializeField] AudioClip levelUpSound;

    AudioSource audioSource;
    PlayerHealth health;
    PlayerCombat damage;

    StatusUpgradeController statusUpgradeController;
    
    public delegate void LevelUpHandler();
    public event LevelUpHandler OnLevelUp;

    [SerializeField] private VisualEffect vfx;//レベルアップエフェクト
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<PlayerHealth>();
        damage = GetComponent<PlayerCombat>();
        statusUpgradeController = GetComponent<StatusUpgradeController>();
        audioSource = GetComponent<AudioSource>();
        Initiate();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Initiate()
    {
        currentEXP = 0;
        currentLevel = 1;
        EXPtoNextLevel = 10;
    }
    public void GainEXP(float exp)
    {
        currentEXP += exp * EXPMultiplier;
        //Debug.Log("Current EXP = " + currentEXP + " / " + EXPtoNextLevel);
        while (currentEXP >= EXPtoNextLevel)
        {
            LevelUp();
        }
    }
    void LevelUp()
    {
        currentEXP -= EXPtoNextLevel;

        currentLevel++;

        health.maxHP += 20;
        health.currentHP += 20;

        damage.bombDamage = 10 + (currentLevel * 15) + (statusUpgradeController.statusAttackLevel * 20);
        
        EXPtoNextLevel += 10;

        audioSource.PlayOneShot(levelUpSound);

        OnLevelUp?.Invoke();

        //レベルアップエフェクトの再生
        vfx.SendEvent("OnPlay");

        Debug.Log("Level = " + currentLevel);
    }

}
