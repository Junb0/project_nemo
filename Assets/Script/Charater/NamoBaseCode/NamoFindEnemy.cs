using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoFindEnemy : ThinkDeco
{
    private Namo namo;
    public NamoFindEnemy(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        Transform p;
        if (namo.GetMyTeam() == Team.White)
            p = namo.GetMyTransform().parent.parent.GetChild(1);
        else
            p = namo.GetMyTransform().parent.parent.GetChild(0);

        float dis = 1000;
        Vector3 pos = namo.GetMyTransform().position;

        bool shadow = false;
        bool shadow_check = false;
        bool taunt = false;
        bool taunt_check = false;

        int id = 0;

        for(int i=0;i<p.childCount;i++)
        {
            Transform t = p.GetChild(i).transform;
            if (!t.gameObject.activeSelf) continue;

            float temp = (namo.GetMyTransform().position - t.position).magnitude;
            Namo namoTemp = t.GetComponent<Namo>();
            if(namoTemp == null)continue;
            if (temp == 0) continue;
            
            if(namoTemp.isShadow){temp+=100;shadow_check = true;}
            else { shadow_check = false; }
            if(namoTemp.isTaunt){temp-=100;taunt_check = true;}
            else { taunt_check = false; }
            if (temp < dis)
            {
                if(shadow_check)shadow = true;
                else shadow = false;
                if(taunt_check)taunt = true;
                else taunt = false;

                dis = temp;
                pos = p.GetChild(i).transform.position;
                id = i;
            }
        }
        if(shadow)namo.SetTargetDis(dis-100);
        else if(taunt)namo.SetTargetDis(dis+100);
        else namo.SetTargetDis(dis);
        namo.SetTargetPos(pos);
        
        
        if(p.childCount > 0)
        namo.SetTargetNamo(p.GetChild(id).GetComponent<Namo>());

    }
}
