using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public interface ISkillUI
{
    void SetSkill(int nemoId, int skillIndex, int nemoGrade);
}

public class StageSkillTextButton : MonoBehaviour, ISkillUI, IPointerDownHandler//, IPointerUpHandler
{
    private StageSkillTextPopup popup;
    [SerializeField] private Vector3 offset;
    [SerializeField] private Transform target;

    private int nemoId;
    private int skillIndex;
    private int nemoGrade;

    public void OnDisable()
    {
        if(popup != null)
        {
            popup.gameObject.SetActive(false);
        }
    }

    public void SetSkill(int nemoId, int skillIndex, int nemoGrade)
    {
        this.nemoId = nemoId;
        this.skillIndex = skillIndex;
        this.nemoGrade = nemoGrade;
    }

    public StageSkillTextPopup GetPopup()
    {
        if(popup == null)
        {
            StageSkillTextPopup prefab = AddressableLoader.Load<GameObject>("UI/StageSkillTextPopup").GetComponent<StageSkillTextPopup>();
            popup = Instantiate(prefab, target == null ? transform : target);
        }
        else
        {
            popup.transform.parent = target == null ? transform : target;
        }
        return popup;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SkillInfoDatabase skillInfoDatabase = DatabaseCenter.Get<SkillInfoDatabase>();
        GetPopup().gameObject.SetActive(true);
        SkillInfoDatabase.SkillInfo skillInfo = skillInfoDatabase.GetSkillInfo(nemoId);
        string skillName = skillInfo.GetName(skillIndex);
        string effect = skillInfo.GetEffect(skillIndex, nemoGrade-1);
        // 각성한 스킬은 각성 이름과 추가 설명(NemoAwakening)
        var awakening = NemoAwakening.GetInfo(nemoId);
        if (awakening != null && awakening.skill_index == skillIndex && NemoAwakening.IsAwakenedId(nemoId))
        {
            skillName = awakening.skill_name;
            effect += "\n" + awakening.description.Replace(" / ", "\n");
        }
        GetPopup().SetText(nemoId, skillIndex, skillName, effect, skillInfo.GetCoolTime(skillIndex));

        if(target != null)
            GetPopup().transform.position = target.position;
        else
            GetPopup().transform.position = transform.position + offset;
    }

    // public void OnPointerUp(PointerEventData eventData)
    // {
    //     GetPopup().gameObject.SetActive(false);
    // }
}
