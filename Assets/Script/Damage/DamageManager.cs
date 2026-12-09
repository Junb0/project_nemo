using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageManager : MonoBehaviour
{
    [SerializeField]
    private int damageCount;
    [SerializeField]
    private GameObject damage;
    [SerializeField]
    private GameObject Cdamage;
    [SerializeField]
    private GameObject Heal;

    private int ind = 0;

    private GraphicSystemDB graphicSystemDB;

    public void OnEnable()
    {
        graphicSystemDB = DatabaseCenter.Get<GraphicSystemDB>();
        ShowDamage(transform, 0, Team.White);
        ShowCritDamage(transform, 0, Team.White);
        ShowHeal(transform, 0, Team.White);
    }
    public void ShowDamage(Transform T, float damage, Team team)
    {
        if (!graphicSystemDB.damageEffect)
            return;
        GameObject G = BattlePullingManager.InstantiatePulling(this.damage, transform);
        G.GetComponent<DamageEffect>().ShowDamage(T, damage, team);
    }
    public void ShowCritDamage(Transform T, float damage, Team team)
    {
        if (!graphicSystemDB.damageEffect)
            return;
        GameObject G = BattlePullingManager.InstantiatePulling(this.Cdamage, transform);
        G.GetComponent<DamageEffect>().ShowCritDamage(T, damage, team);
    }
    public void ShowHeal(Transform T, float heal, Team team)
    {
        if (!graphicSystemDB.damageEffect)
            return;
        GameObject G = BattlePullingManager.InstantiatePulling(Heal, transform);
        G.GetComponent<DamageEffect>().ShowHeal(T, heal, team);
    }
    public void ShowShield(Transform T, float shield, Team team)
    {
        if (!graphicSystemDB.damageEffect)
            return;
        GameObject G = BattlePullingManager.InstantiatePulling(Heal, transform);
        G.GetComponent<DamageEffect>().ShowShield(T, shield, team);
    }
    public void ShowPoison(Transform T, float damage, Team team)
    {
        if (!graphicSystemDB.damageEffect)
            return;
        GameObject G = BattlePullingManager.InstantiatePulling(Heal, transform);
        G.GetComponent<DamageEffect>().ShowPoison(T, damage, team);
    }
    public void ShowFire(Transform T, float damage, Team team)
    {
        if (!graphicSystemDB.damageEffect)
            return;
        GameObject G = BattlePullingManager.InstantiatePulling(Heal, transform);
        G.GetComponent<DamageEffect>().ShowFire(T, damage, team);
    }
}
