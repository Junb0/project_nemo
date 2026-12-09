using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

public class NamoLightningWizard : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite whiteRightHand;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite blackRightHand;
    [SerializeField]
    private GameObject effect;
    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private GameObject lighting;

    [SerializeField]
    private Sprite[] lightningIcon;

    public int chainPlus = 0;

    public int upgradeAttackCount = 0;

    private int statId = -1;    

    public override void Init()
    {
        chainPlus = 0;
        id = 1042;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "LightningWizard Attack"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"NamoLightningWizardSkill1"));
        //if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1,animation:"NamoLightningWizardSkill2"));
        //if(Skill3()) updateOperate.Add(new SkillBase(this, this, CreateDefObj, 2));
        if(Skill3())Invoke("Skill3Effect",0.2f);
    }
    public void Skill3Effect()
    {
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 0.3f,
            layer = StatLayer.FinalMultiply,
        });
        AddCriticalDamage(30f);
    }
    private void Upgrade()
    {
        statId = StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
        AddCritical(100);
        if( NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.DUNGEON)
        {
            chainPlus += 7;
        }
    }
    private void DownGrade()
    {
        StatRemove(statId, NamoStat.StatType.Damage);
        AddCritical(-100);
        if (NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.DUNGEON)
        {
            chainPlus -= 7;
        }
    }
    public void CreateAttObj()
    {
        if(GetTargetNamo() == null)return;
        bool upgrade = false;
        if(upgradeAttackCount > 0)
        {
            upgrade = true;
            upgradeAttackCount--;
            Upgrade();
        }
        for(int k=0;k<abilityStat.attackCopy;k++)
        {
            Transform parent = GetTargetNamo().GetMyTransform().parent;

            Transform undoPos = GetMyRightHand();
            Namo now = GetTargetNamo();
            int chainCount = 0;
            int maxChain = 3+chainPlus;

            int damageP = 100;
            HashSet<GameObject> hitNamo = new HashSet<GameObject>();

            while (chainCount < maxChain)
            {
                for (int i = 0; i < 3; i++)
                {

                    GameObject G = SummonAttackObj(lighting);

                    NamoLightningWizardAttackEffect att = G.transform.GetComponent<NamoLightningWizardAttackEffect>();

                    att.SetBasePosition(undoPos, now.GetMyTransform());
                }
                NemoTypeInfoDatabase namoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
                NemoTypeInfoDatabase.NemoTypeInfo info = namoTypeInfoDatabase.GetNemoTypeInfo(now.GetId());
                float plus = 1.3f;
                if(info!=null)
                {
                    if(info.attackType != NemoTypeInfoDatabase.NemoType.Range)
                    {
                        plus = 1;
                    }
                    else
                    {
                        plus = 1.3f;
                    }
                }
                now.GetDamage(GetAttDamage() * plus, critical, criticalDamage, this, damageP);
                hitNamo.Add(now.gameObject);
                
                //GameObject G2 = SummonAttackObj(effect);
                //G2.transform.position = now.GetMyTransform().position;
                EventBroadcaster.Broadcast(new PlaySFX(522, transform.position));


                chainCount++;
                Vector3 nowPos = now.GetMyTransform().position;
                undoPos = now.GetMyTransform();
                float minDist = float.MaxValue;
                for(int i=0;i<parent.childCount;i++)
                {
                    Transform child = parent.GetChild(i);
                    if(hitNamo.Contains(child.gameObject)) continue;
                    if(child.transform.position == nowPos) continue;
                    if(child.gameObject.activeSelf == false) continue;
                    if(minDist > Vector2.Distance(nowPos, child.position) && Vector2.Distance(nowPos, child.position) <= 1.5f)
                    {
                        minDist = Vector2.Distance(nowPos, child.position);
                        now = child.GetComponent<Namo>();
                    }
                }
                damageP = 50;

                if(minDist == float.MaxValue) break;
            }
        }
        if(upgrade)
        {
            DownGrade();
        }
        if(Skill1())LightningIcon();
    }
    public void OnSkill2()
    {
        if(Skill2())
        {
             NemoInfoDatabase.NemoStatData stat = NemoStatGetter.GetNemoStatData(id);
            upgradeAttackCount = (int)((stat.attackSpeed+0.3f) / 0.5f);
        }
        //AddState(new LightningBuff(this, 2), null);
    }

    public class LightningBuff : BufBase
    {
        private int statId = -1;
        Namo namo;
        int duration;
        public LightningBuff(Namo owner, int duration) : base(owner, duration)
        {
            namo = owner;
            this.duration = duration;
        }

        public override void Init()
        {
            statId = namo.StatAdd(new modifierStat()
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.5f,
                layer = StatLayer.FinalMultiply,
            });
            namo.AddCritical(100);
            namo.TryGetComponent<NamoLightningWizard>(out var namoLightningWizard);
            if(namoLightningWizard != null && (NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.DUNGEON))
            {
                namoLightningWizard.chainPlus += 7;
            }
        }
        public override bool RemoveBuf()
        {
            namo.StatRemove(statId, NamoStat.StatType.Damage);
            namo.AddCritical(-100);
            namo.TryGetComponent<NamoLightningWizard>(out var namoLightningWizard);
            if(namoLightningWizard != null && (NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.DUNGEON))
            {
                namoLightningWizard.chainPlus -= 7;
            }
            return base.RemoveBuf();
        }
    }

    public void LightningIcon()
    {
        if(IsState<DummyBuff>())
        {
            AddState(new DummyBuff2(this,10),lightningIcon[1]);
            RemoveState<DummyBuff>();
        }
        else if(IsState<DummyBuff2>())
        {
            RemoveState<DummyBuff2>();
            AddState(new DummyBuff3(this,10),lightningIcon[2]);
        }
        else if(IsState<DummyBuff3>())
        {
            RemoveState<DummyBuff3>();
            AddState(new DummyBuff4(this,10),lightningIcon[3]);
        }
        else if(IsState<DummyBuff4>())
        {
            RemoveState<DummyBuff4>();
            AddState(new DummyBuff5(this,10),lightningIcon[4]);
        }
        else if(IsState<DummyBuff5>())
        {
            RemoveState<DummyBuff5>();
            OnSkill2();
        }
        else
        {
            AddState(new DummyBuff(this,10),lightningIcon[0]);
        }
    }
}