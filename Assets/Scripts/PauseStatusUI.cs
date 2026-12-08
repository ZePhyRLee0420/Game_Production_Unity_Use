using UnityEngine;
using TMPro;

public class PauseStatusUI : MonoBehaviour
{
    //Game data
    [SerializeField] PlayerEXP playerEXP;
    [SerializeField] Timer timer;
    [SerializeField] SkillManager skillManager;
    [SerializeField] UpgradeIconManager upgradeIconManager;

    //Text UI
    [SerializeField] TMP_Text levelText;
    [SerializeField] TMP_Text timeText;

    //Icon UI
    [SerializeField] UpgradeIconUI skillIconPrefab;
    [SerializeField] UpgradeIconUI statusIconPrefab;
    [SerializeField] Transform skillIconContainer;
    [SerializeField] Transform upgradeIconContainer;


    void OnEnable()
    {
        UpdateLevel();
        UpdateTime();
        UpdateSkillIcons();
        UpdateUpgradeIcons();
    }

    void UpdateLevel()
    {
        levelText.text = playerEXP.currentLevel.ToString();
    }

    void UpdateTime()
    {
        int minutes = Mathf.FloorToInt(timer.time / 60);
        int seconds = Mathf.FloorToInt(timer.time % 60);
        timeText.text = $"{minutes:00}:{seconds:00}";
    }
    void UpdateSkillIcons()
    {
        ClearIcons(skillIconContainer);

        foreach (SkillScript skill in skillManager.GetOwnedSkills())
        {
            UpgradeIconUI newIcon = Instantiate(skillIconPrefab, skillIconContainer);

            newIcon.SetupSkill(skill.SkillIcon, skill.GetSkillLevel()
            );
        }
    }
    void UpdateUpgradeIcons()
    {
        ClearIcons(upgradeIconContainer);

        foreach (var upgrade in upgradeIconManager.GetIcons())
        {
            UpgradeIconUI newIcon = Instantiate(statusIconPrefab, upgradeIconContainer);

            Sprite icon = upgrade.Value.GetIcon();

            int level = upgradeIconManager.GetUpgradeLevel(upgrade.Key);

            newIcon.SetupStatus(icon, level);
        }
    }
    void ClearIcons(Transform container)
    {
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }
}