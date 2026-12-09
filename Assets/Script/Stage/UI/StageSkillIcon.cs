using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StageSkillIcon : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI coolTimeText;
    [SerializeField] private Image coolTimeProgressImage;

    private ISkillUI addSkillUI;

    private Namo targetNamo;
    private int index = 0;
    private int nemoId = 0;

    private bool imageActive = false;

    public void Awake()
    {
        addSkillUI = GetComponent<ISkillUI>();
    }

    public void SetNamo(Namo namo, int nemoId, int index)
    {
        this.index = index;
        this.nemoId = nemoId;
        targetNamo = namo;
        
        Sprite sprite = AddressableLoader.GetSprite(string.Format("Skill/{0}/{1}", nemoId, index));
        iconImage.sprite = sprite;

        if(addSkillUI != null)
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
            int grade = userNemoDB.GetNemoGrade(nemoId);
            addSkillUI.SetSkill(nemoId, index, grade);

            if (grade - 1 < index)
            {
                imageActive = false;
                iconImage.color = new Color(0.34f, 0.34f, 0.34f, 1);
            }
            else
            {
                imageActive = true;
                iconImage.color = new Color(1, 1, 1, 1);
            }
        }
    }

    public void Update()
    {
        if(targetNamo == null)
        {
            return;
        }
        float coolTime = targetNamo.GetCooltimeCount()[index];

        if(coolTime <= 0)
        {
            coolTimeText.text = "";
            coolTimeProgressImage.fillAmount = 0;
            coolTimeText.gameObject.SetActive(false);
            coolTimeProgressImage.gameObject.SetActive(false);
        
            return;
        }
        coolTimeText.gameObject.SetActive(imageActive);
        coolTimeProgressImage.gameObject.SetActive(imageActive);

        coolTimeText.text = coolTime.ToString("N1");
        coolTimeProgressImage.fillAmount = coolTime / targetNamo.GetSkillCoolDown(index);
    }
}
