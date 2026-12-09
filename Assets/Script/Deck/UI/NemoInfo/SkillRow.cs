using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class SkillRow : MonoBehaviour
{
    [SerializeField] private Image skillIcon;
    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI skillDescription;

    [SerializeField] private GameObject lockObject;
    [SerializeField] private GameObject lockIcon;


    private ISkillUI addSkillUI;

    private int skillIndex = 0;
    private int nemoId = 0;
    private System.IDisposable awakenDisposable;

    public void Awake()
    {
        addSkillUI = GetComponent<ISkillUI>();
    }

    private void OnDestroy()
    {
        awakenDisposable?.Dispose();
    }

    public void SetSkill(int nemoId, int skillIndex)
    {
        this.skillIndex = skillIndex;
        Sprite sprite = AddressableLoader.GetSprite(string.Format("Skill/{0}/{1}", nemoId, skillIndex));
        skillIcon.sprite = sprite;

        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfoData = nemoInfoDatabase.GetNemoInfo(nemoId);

        SkillInfoDatabase skillInfoDatabase = DatabaseCenter.Get<SkillInfoDatabase>();
        SkillInfoDatabase.SkillInfo skillInfo = skillInfoDatabase.GetSkillInfo(nemoId);

        skillName.text = skillInfo.GetName(skillIndex);
        skillDescription.text = nemoInfoData.nemoSkillDescription[skillIndex];
        // 각성한 스킬은 각성 이름과 추가 설명(NemoAwakening, 표 nemo_awakening)
        var awakening = NemoAwakening.GetInfo(nemoId);
        if (awakening != null && awakening.skill_index == skillIndex && NemoAwakening.IsAwakenedId(nemoId))
        {
            skillName.text = awakening.skill_name;
            skillDescription.text += "\n" + awakening.description.Replace(" / ", "\n");
        }
        if (awakenDisposable == null)
            awakenDisposable = UniRx.ObservableExtensions.Subscribe(NemoAwakening.OnAwakened, id => { if (id == this.nemoId) SetSkill(id, this.skillIndex); });
        this.nemoId = nemoId;

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int grade = userNemoDB.GetNemoGrade(nemoId);
        if(addSkillUI != null)
        {
            addSkillUI.SetSkill(nemoId, skillIndex, grade);
        }

        lockObject.gameObject.SetActive(!SkillInfoDatabase.IsUnlock(skillIndex, grade));
    }

    public bool CheckUnlock(int nemoId, int skillIndex)
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        bool isBeforeLock = lockObject.gameObject.activeSelf;
        bool isUnlock = SkillInfoDatabase.IsUnlock(skillIndex, userNemoDB.GetNemoGrade(nemoId));
        
        int grade = userNemoDB.GetNemoGrade(nemoId);
        // lockObject.gameObject.SetActive(!SkillInfoDatabase.IsUnlock(skillIndex, grade));

        if(skillIndex + 1 != grade)
        {
            return false;
        }
        
        lockIcon.transform.DOScale(0.8f, 0.4f).OnComplete(() =>
        {
            lockIcon.transform.DOScale(1.3f, 0.4f).OnComplete(() =>
            {
                lockObject.gameObject.SetActive(false);
            });
        });
        return true;
    }
}
