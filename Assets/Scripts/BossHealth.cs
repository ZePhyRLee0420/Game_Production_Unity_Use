using UnityEngine;

public class BossHealth : MonoBehaviour
{
    long maxHp;
    [SerializeField]long currentHp;


    GameObject bossManager;

    GameObject player;
    BossStatusOriginally originally;

    [SerializeField] GameObject damageUI;

    //skill selection panel
    [SerializeField] GameObject skillSelectionPanel;

    GameObject SkillPanelActivate;

    SkillPanelActivate SkillPanelActivateScript;

    public bool dieFlag = false;

    float dieTime = 1.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bossManager = GameObject.Find("BossManager");
        originally = bossManager.GetComponent<BossStatusOriginally>();

        maxHp = originally.Hp;
        currentHp = maxHp;

        player = GameObject.Find("Player");

        if (skillSelectionPanel == null)
        {
            GameObject canvas = GameObject.Find("Canvas");

            if (canvas != null)
            {
                Transform panel = canvas.transform.Find("SkillPanel");

                if (panel != null)
                {
                    skillSelectionPanel = panel.gameObject;
                }
            }
        }

        SkillPanelActivate = GameObject.Find("SkillPanelActivate");
        SkillPanelActivateScript = SkillPanelActivate.GetComponent<SkillPanelActivate>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("Boss HP: " + currentHp);

        if (currentHp <= 0)
        {
            dieFlag = true;
        }

        if(dieFlag == true)
        {
            dieTime -= Time.deltaTime;
        }

        if(dieTime <= 0)
        {
            Die();
        }
    }

    public void TakeDamage(long value)
    {
        if(dieFlag == true)
        {
            return;
        }

        currentHp -= value;

        //ダメージUIの処理
        Vector3 DamageUIpos = transform.position;
        DamageUIpos.x += 3f;
        DamageUIpos.y += 6f;
        DamageUIpos.z -= 3f;

        GameObject obj = Instantiate(damageUI, DamageUIpos, Quaternion.identity);
        //obj.transform.SetParent(this.transform);

        Transform childTransform = obj.transform.Find("Text");
        GameObject child = childTransform.gameObject;

        if (child != null)
        {
            DamageUIController controller = child.GetComponent<DamageUIController>();
            controller.damage = value;
        }

        Destroy(obj, 1f);

    }

    void Die()
    {
        if (skillSelectionPanel != null)
        {
            //skillSelectionPanel.SetActive(true);
            SkillPanelActivateScript.skillPanelActiveFlag = true;
            //Debug.Log("Panel: " + skillSelectionPanel.name);
            //Debug.Log("Parent: " + skillSelectionPanel.transform.parent?.name);
            //Debug.Log("activeSelf: " + skillSelectionPanel.activeSelf);
            //Debug.Log("activeInHierarchy: " + skillSelectionPanel.activeInHierarchy);
            //Debug.Log("Panel Object", skillSelectionPanel);
        }

        Destroy(gameObject);
    }

}
