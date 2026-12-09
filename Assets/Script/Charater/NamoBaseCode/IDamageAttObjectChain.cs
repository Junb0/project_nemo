using UnityEngine;
public class AttObjectChainData
{
    public Namo myNamo;
    public AttObject attObject;
    public AttType attType;
    public bool isInjection;
    public bool isCopy;
}
public interface IAttObjectChain
{
    AttObjectChainData OnDamageChain(AttObjectChainData damageData);
}
public class DChainCopyMeleeAttack: IAttObjectChain
{
    public AttObjectChainData OnDamageChain(AttObjectChainData damageData)
    {
        AttObject attObject = damageData.attObject;
        if(damageData.attType == AttType.Melee && damageData.isCopy == false)
        {
            GameObject attCopy =  BattlePullingManager.InstantiatePulling(attObject.gameObject);
            AttThrowObject attCopyObj = attCopy.GetComponent<AttThrowObject>();
            attCopyObj.Copy(attObject);

            
            AttObjectChainData data = new AttObjectChainData()
            {
                myNamo = damageData.myNamo,
                attObject = attCopyObj,
                attType = AttType.Melee,
                isInjection = false,
                isCopy = true,
            };
            damageData.myNamo.AttackObjChain(data);
        }
        
        return damageData;
    }
}
public class DChainCrashMeleeAttack: IAttObjectChain
{
    public GameObject crashObj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
    public Sprite crashSprite= AddressableLoader.Load<Sprite>("Nemo/AttackObj/CrashEffect");
    public AttObjectChainData OnDamageChain(AttObjectChainData damageData)
    {
        if(damageData.attType == AttType.Melee && damageData.isCopy == false)
        {
            GameObject attCopy =  BattlePullingManager.InstantiatePulling(crashObj);
            AttExplodeObject att = attCopy.GetComponent<AttExplodeObject>();
            
            att.SetDefault(damageData.myNamo, 0, Team.White, crashSprite, damageData.attObject.transform.position,  speed: 0, persent: 100);
            att.SetNetureDamage(damageData.myNamo.GetAttDamage() * 2 + damageData.myNamo.GetHpm() * 0.02f);
            att.meetDestroy = false;
            att.GetComponent<TrailRenderer>().startColor = Color.white;
            att.GetComponent<TrailRenderer>().endColor = Color.white;
            att.SetAnimation("CrashField");        
        }

        return damageData;
    }
}


public class DChain2xDamage: IAttObjectChain
{
    public AttObjectChainData OnDamageChain(AttObjectChainData damageData)
    {
        AttObject attObject = damageData.attObject;
        if(damageData.isInjection)
        {
            attObject.AdddamageMultiplier(0.5f);
        }
        return damageData;
    }
}
public class DChainCopyInjection: IAttObjectChain
{
    public AttObjectChainData OnDamageChain(AttObjectChainData damageData)
    {
        AttObject attObject = damageData.attObject;
        if(damageData.isInjection)
        {
            if(attObject is AttThrowObject && damageData.isCopy == false)
            {
                GameObject attCopy =  BattlePullingManager.InstantiatePulling(attObject.gameObject);
                AttThrowObject attCopyObj = attCopy.GetComponent<AttThrowObject>();
                attCopyObj.Copy((AttThrowObject)attObject);
                attCopy.transform.position += attObject.transform.up * -0.3f + attObject.transform.right * 0.1f;
                

                    
                AttObjectChainData data = new AttObjectChainData()
                {
                    myNamo = damageData.myNamo,
                    attObject = attCopyObj,
                    attType = AttType.Throw,
                    isInjection = true,
                    isCopy = true,
                };
                damageData.myNamo.AttackObjChain(data);
            }
        }

        return damageData;
    }
}

