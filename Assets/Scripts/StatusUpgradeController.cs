using UnityEngine;
using UnityEngine.EventSystems;

public enum StatusUpgradeType
{
    Damage,
    MaxHP,
    MoveSpeed,
    BombRadius,
    //SkillCooldown,
    EXPBoost,
    Heal,

}
public class StatusUpgradeController : MonoBehaviour
{
    public PlayerEXP playerEXP;
    public PlayerController playerController;
    public PlayerHealth playerHealth;
    public PlayerCombat playerCombat;
    public GameObject bombPrefab;
    public PlayerInputHandler inputHandler;
    public PlayerCameraController cameraController;
    public GameObject upgradePanel;
    public StatusUpgradeButton[] upgradeButtons;
    public GameObject skillPanel;
    StatusUpgradeType[] allUpgrades =
    {
        StatusUpgradeType.MaxHP,
        StatusUpgradeType.MoveSpeed,
        StatusUpgradeType.BombRadius,
        StatusUpgradeType.Damage,
        //StatusUpgradeType.SkillCooldown,
        StatusUpgradeType.EXPBoost,
        StatusUpgradeType.Heal,
    };

    public int statusAttackLevel = 0;

    [SerializeField] UpgradeIconManager upgradeIconManager;

    [SerializeField] Sprite maxHPIcon;
    [SerializeField] Sprite damageIcon;
    [SerializeField] Sprite moveSpeedIcon;
    [SerializeField] Sprite bombRadiusIcon;
    [SerializeField] Sprite expBoostIcon;

    //企画が変更していいよ
    //ここから
    //札の出る確率
    //例10%にしたいなら10を代入して
    int DamageUpProbability = 30;//攻撃札の出る確率
    int HpUpProbability = 10;//HpUp札の出る確率
    int MoveSpeedUpProbability = 10;//速度up札の出る確率
    int ExpUpProbability = 20;//経験値upの出る確率
    int BombRadiusUpProbability = 20;//爆発半径upの出る確率
    int HealProbability = 10;//回復が出る確率
    //ここまで

    int sumProbability = 101;//札の出る確率の合計+1　Random,Rengeの上限に使う

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEXP = GetComponent<PlayerEXP>();
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();
        playerCombat = GetComponent<PlayerCombat>();
        inputHandler = GetComponent<PlayerInputHandler>();
        cameraController = GetComponent<PlayerCameraController>();
        
        //パネル出して札選択させる方
        //playerEXP.OnLevelUp += StartUpgrade;

        //ランダムで強化する方
        playerEXP.OnLevelUp += RandomUpGrade2;

        upgradePanel.SetActive(false);

        HpUpProbability += DamageUpProbability;
        MoveSpeedUpProbability += HpUpProbability;
        ExpUpProbability += MoveSpeedUpProbability;
        BombRadiusUpProbability += ExpUpProbability;
        HealProbability += BombRadiusUpProbability;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void StartUpgrade()
    {
        Time.timeScale = 0f;

        inputHandler.DisablePlayerInput();
        //inputHandler.inputEnabled = false;
        //cameraController.inputEnabled = false;

        RandomUpgrade();

        upgradePanel.SetActive(true);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(upgradeButtons[0].gameObject);
    }
    void EndUpgrade()
    {
        upgradePanel.SetActive(false);

        if(skillPanel.activeSelf)
        {
            return;
        }
        else if(!skillPanel.activeSelf)
        {
            inputHandler.EnablePlayerInput();
            //inputHandler.inputEnabled = true;
            //cameraController.inputEnabled = true;

            Time.timeScale = 1f;
        }

        
    }
    public void ApplyUpgrade(StatusUpgradeType upgrade)
    {
        switch (upgrade)
        {
            case StatusUpgradeType.MaxHP:
                playerHealth.maxHP += 50;
                playerHealth.currentHP += 50;

                upgradeIconManager.AddUpgrade(upgrade.ToString(), maxHPIcon);
                break;

            case StatusUpgradeType.Damage:
                statusAttackLevel++;
                playerCombat.bombDamage = 10 + (playerEXP.currentLevel * ((1 + statusAttackLevel) * (1 + statusAttackLevel)));

                upgradeIconManager.AddUpgrade(upgrade.ToString(), damageIcon);
                break;

            case StatusUpgradeType.MoveSpeed:
                playerController.moveSpeed += 0.1f;

                upgradeIconManager.AddUpgrade(upgrade.ToString(), moveSpeedIcon);
                break;

            case StatusUpgradeType.BombRadius:
                playerCombat.explosionRadius += 0.15f;
                bombPrefab.GetComponent<BombController>().explosionEffect.transform.localScale += new Vector3(15f, 15f, 15f);
                if(bombPrefab.GetComponent<BombController>().explosionEffect.transform.localScale.x >= 700f)
                {
                    bombPrefab.GetComponent<BombController>().explosionEffect.transform.localScale = new Vector3(700f, 700f, 700f);
                }

                upgradeIconManager.AddUpgrade(upgrade.ToString(), bombRadiusIcon);
                break;

            //case StatusUpgradeType.SkillCooldown:
            //    playerCombat.skillCooldown -= 0.5f;
            //    break;

            case StatusUpgradeType.EXPBoost:
                playerEXP.EXPMultiplier += 0.15f;

                upgradeIconManager.AddUpgrade(upgrade.ToString(), expBoostIcon);
                break;

            case StatusUpgradeType.Heal:
                playerHealth.currentHP += playerHealth.maxHP * 0.33f;
                if(playerHealth.currentHP > playerHealth.maxHP)
                {
                    playerHealth.currentHP = playerHealth.maxHP;
                }
                break;
        }

        EndUpgrade();
    }

    void RandomUpgrade()
    {
        for (int i = 0; i < allUpgrades.Length; i++)
        {
            int randomIndex = Random.Range(i, allUpgrades.Length);

            StatusUpgradeType temp = allUpgrades[i];
            allUpgrades[i] = allUpgrades[randomIndex];
            allUpgrades[randomIndex] = temp;
        }

        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            upgradeButtons[i].SetUpgrade(allUpgrades[i]);
        }
    }
    void OnDestroy()
    {
        if (playerEXP != null)
        {
           // playerEXP.OnLevelUp -= StartUpgrade;
            playerEXP.OnLevelUp -= RandomUpGrade2;
        }
    }

    //企画は、ここを変更して
    //レベルアップ時にランダムで札を得る
    void RandomUpGrade2()
    {
        StatusUpgradeType upgrade = StatusUpgradeType.Damage;
        int num = Random.Range(0, sumProbability);

        if (num <= DamageUpProbability)
        {
            upgrade = StatusUpgradeType.Damage;
        }

        else if(num <= HpUpProbability )
        {
            upgrade = StatusUpgradeType.MaxHP;
        }

        else if(num <= MoveSpeedUpProbability)
        {
            upgrade = StatusUpgradeType.MoveSpeed;
        }

        else if (num <= ExpUpProbability)
        {
            upgrade = StatusUpgradeType.EXPBoost;
        }

        else if (num <= BombRadiusUpProbability)
        {
            upgrade = StatusUpgradeType.BombRadius;
        }

        else if (num <= HealProbability)
        {
            upgrade = StatusUpgradeType.Heal;
        }

        switch (upgrade)
        {
            case StatusUpgradeType.MaxHP:
                playerHealth.maxHP += 70;
                playerHealth.currentHP += 70;

                upgradeIconManager.AddUpgrade(upgrade.ToString(), maxHPIcon);
                break;

            case StatusUpgradeType.Damage:
                statusAttackLevel++;
                playerCombat.bombDamage = 10 + (playerEXP.currentLevel * 10) + (statusAttackLevel * 15);

                upgradeIconManager.AddUpgrade(upgrade.ToString(), damageIcon);
                break;

            case StatusUpgradeType.MoveSpeed:
                playerController.moveSpeed += 0.6f;

                upgradeIconManager.AddUpgrade(upgrade.ToString(), moveSpeedIcon);
                break;

            case StatusUpgradeType.BombRadius:
                playerCombat.explosionRadius += 0.15f;
                bombPrefab.GetComponent<BombController>().explosionEffect.transform.localScale += new Vector3(15f, 15f, 15f);
                if (bombPrefab.GetComponent<BombController>().explosionEffect.transform.localScale.x >= 700f)
                {
                    bombPrefab.GetComponent<BombController>().explosionEffect.transform.localScale = new Vector3(700f, 700f, 700f);
                }

                upgradeIconManager.AddUpgrade(upgrade.ToString(), bombRadiusIcon);
                break;

            case StatusUpgradeType.EXPBoost:
                playerEXP.EXPMultiplier += 0.6f;

                upgradeIconManager.AddUpgrade(upgrade.ToString(), expBoostIcon);
                break;

            case StatusUpgradeType.Heal:
                playerHealth.currentHP += playerHealth.maxHP * 0.4f;
                if (playerHealth.currentHP > playerHealth.maxHP)
                {
                    playerHealth.currentHP = playerHealth.maxHP;
                }
                break;
        }

    }
}
