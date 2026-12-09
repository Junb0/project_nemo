using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Unity.Mathematics;

public class TraitDrone : MonoBehaviour
{
    Namo myNamo;

    public float speed = 1f; // 드론의 이동 속도
    public float radius = 0.48f; // 드론의 회전 반경
    public float angle = 0f; // 드론의 현재 각도

    public int level = 1; // 드론의 레벨
    public int count = 0;

    public float damageMultiplier = 1f; // 드론의 공격력 배율

    public float angleTemp = 0f; // 드론의 각도 초기화용 변수

    public float timer = 0f;
    public void Update()
    {
        timer += Time.deltaTime;
        angle = (Time.time+angleTemp) * speed; // 시간에 따라 각도 증가

        //삼각함수로 중심을 기준으로 회전하는 드론을 구현
        transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);
        transform.rotation = myNamo.transform.rotation; // 드론이 항상 Namo를 바라보도록 회전

        if(timer>2)
        {
            
            if(myNamo.GetTargetNamo() == null) 
            {
                timer = 1f;
                return;
            }
            timer = 0f;
            
            count++;
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Trait/Temp/ScienceAttack"));
            G.transform.position = transform.position;
            AttThrowObject att = G.GetComponent<AttThrowObject>();
            att.SetDefault(null,1,Team.White,transform.position,100,3,life:6);
            att.SetNetureDamage(myNamo.GetAttDamage()*1.5f * damageMultiplier);
            if(level>=2)
            {
                if(count>=3)
                {
                    count = 0;
                    att.meetDestroy = false;
                }
                else
                {
                    att.meetDestroy = true;
                }
            }
            else
            att.meetDestroy = true;
            Vector2 pos = myNamo.GetTargetNamo().GetMyTransform().position;
            att.transform.rotation = Quaternion.Euler(0,0,Mathf.Atan2(pos.y - att.transform.position.y, pos.x-att.transform.position.x)*Mathf.Rad2Deg);
            att.transform.Rotate(0,0,-90);
            att.SetSoundEffect(512);
            att.SetStartTrail(Color.red);
            att.SetEndTrail(Color.red);

            AttObjectChainData data = new AttObjectChainData()
            {
                myNamo = myNamo,
                attObject = att,
                attType = AttType.Throw,
                isInjection = true,
                isCopy = false
            };
            myNamo.AttackObjChain(data);
        }

    }
    public void Init(Namo namo, float damageMultiplier, int level = 1)
    {
        this.damageMultiplier = damageMultiplier;
        this.level = level;
        myNamo = namo;
        transform.localPosition = Vector2.zero; // 드론의 초기 위치를 Namo의 위치로 설정
        transform.rotation = myNamo.transform.rotation; // 드론의 초기 회전을 Namo의 회전으로 설정
        if(level == 4)
        {
            angleTemp = math.PI; // 드론의 각도 초기화
        }
        else
        {
            angleTemp = 0f; // 드론의 각도 초기화
        }
    }
}
