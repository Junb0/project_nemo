using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class FireStormBuf : BufBase
{
    private float timer;
    public FireStormBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        timer = 1f;
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            if (namo.GetTargetNamo() == null) return;
            timer = 10f;

            Vector2 pos = namo.GetTargetPos();
            float fireLevel = namo.GetStat(NamoStat.StatType.k_Fire);
            float scale = 1f + 0.05f * fireLevel;
            float tickPersent = (700f / 3f) * (1f + 0.1f * fireLevel);

            SpawnContinuousFireVfx(pos, scale);

            for (int i = 0; i < 3; i++)
            {
                float delay = i;
                Timer.AddTimer(delay, () => FireStormPulse(pos, scale, tickPersent));
            }
        }
    }
    void SpawnContinuousFireVfx(Vector2 pos, float scale)
    {
        GameObject fireVfx = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/FX/FireStorm"));
        fireVfx.transform.position = pos;
        fireVfx.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        fireVfx.transform.localScale = Vector3.one * scale;
        Timer.AddTimer(3f, () => fireVfx.SetActive(false));
    }
    void FireStormPulse(Vector2 pos, float scale, float tickPersent)
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/PoisonExplode"));
        AttExplodeObject att = G.GetComponent<AttExplodeObject>();
        att.SetDefault(namo, 0, namo.GetMyTeam(), persent: tickPersent);
        att.meetDestroy = false;
        att.transform.position = pos;
        att.transform.localScale = Vector3.one * 3f * scale;
        att.SetLife(0.8f);
        att.GetComponent<TrailRenderer>().startColor = new Color(1f, 0.42f, 0f, 1f);
        att.GetComponent<TrailRenderer>().endColor = new Color(1f, 0.8f, 0.2f, 0f);
        att.SetAnimation("PoisonExplode");
    }
}
