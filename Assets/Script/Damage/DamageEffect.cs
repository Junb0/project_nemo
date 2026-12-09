using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class DamageEffect : MonoBehaviour
{
    private TMP_Text text;

    private float xspeed;
    private float yspeed;

    [SerializeField]
    private float friction;

    private float color = 2;
    public void Awake()
    {
        text = GetComponent<TMP_Text>();
        // 스팀판 가로 전장: 카메라가 90도 돌아 있으니 숫자를 화면 기준으로 세운다(SteamLandscape).
        if (SteamLandscape.Enabled) transform.rotation = SteamLandscape.ViewRotation;
    }
    public void ShowDamage(Transform t, float damage, Team team)
    {
        Timer.AddTimer(1, Dead);
        color =2;
        transform.position = t.position;
        text.text = Math.Ceiling(damage).ToString();
        if(team == Team.Black)
        text.color = new Color(1, 0.5971026f, 0.1568627f, 1);
        else
        text.color = new Color(0.1568627f, 0.5971026f, 1, 1);
        xspeed = UnityEngine.Random.Range(-0.3f, 0.3f);
        yspeed = UnityEngine.Random.Range(0.7f, 1f);
    }
    public void ShowCritDamage(Transform t, float damage, Team team)
    {
        Timer.AddTimer(1, Dead);
        color =2;
        transform.position = t.position;
        text.text = "<sprite=5>"+Math.Ceiling(damage).ToString();
        if(team == Team.Black)
        text.color = new Color(1, 0, 0, 1);
        else
        text.color = new Color(0, 0, 1, 1);
        xspeed = UnityEngine.Random.Range(-0.3f, 0.3f);
        yspeed = UnityEngine.Random.Range(0.7f, 1f);
    }
    public void ShowHeal(Transform t, float heal, Team team)
    {
        Timer.AddTimer(1, Dead);
        color =2;
        transform.position = t.position;
        text.text = "<sprite=4>" + Math.Ceiling(heal).ToString();
        if(team == Team.Black)
        text.color = new Color(0.3002342f, 1, 0.2688679f, 1);
        else
        text.color = new Color(0.2688679f, 1, 0.3002342f, 1);
        xspeed = UnityEngine.Random.Range(-0.3f, 0.3f);
        yspeed = UnityEngine.Random.Range(0.7f, 1f);
    }
    public void ShowShield(Transform t, float shield, Team team)
    {
        Timer.AddTimer(1, Dead);
        color =2;
        transform.position = t.position;
        text.text = "<sprite=6>" + Math.Ceiling(shield).ToString();
        if(team == Team.Black)
        text.color = new Color(0.9f, 0.9f, 0.9f, 1);
        else
        text.color = new Color(0.9f, 0.9f, 0.9f, 1);
        xspeed = UnityEngine.Random.Range(-0.3f, 0.3f);
        yspeed = UnityEngine.Random.Range(0.1f, 1.3f);
    }
    public void ShowPoison(Transform t, float damage, Team team)
    {
        Timer.AddTimer(1, Dead);
        color =2;
        transform.position = t.position;
        text.text = "<sprite=7>" + Math.Ceiling(damage).ToString();
        if(team == Team.Black)
        text.color = new Color(0.25f, 0.7f, 0.3f, 1);
        else
        text.color = new Color(0.25f, 0.7f, 0.3f, 1);
        xspeed = UnityEngine.Random.Range(-0.3f, 0.3f);
        yspeed = UnityEngine.Random.Range(0.7f, 1f);
    }
    public void ShowFire(Transform t, float damage, Team team)
    {
        Timer.AddTimer(1, Dead);
        color =2;
        transform.position = t.position;
        text.text = "<sprite=8>" + Math.Ceiling(damage).ToString();
        if(team == Team.Black)
        text.color = new Color(1f, 0.4157f, 0f, 1);
        else
        text.color = new Color(1f, 0.4157f, 0f, 1);
        xspeed = UnityEngine.Random.Range(-0.3f, 0.3f);
        yspeed = UnityEngine.Random.Range(0.7f, 1f);
    }
    void Update()
    {
        UpdateSpeed();
        color -= Time.deltaTime*2;
        text.color = new Color(text.color.r, text.color.g, text.color.b, color);
        transform.Translate(Vector3.right * xspeed * Time.deltaTime + Vector3.up * yspeed * Time.deltaTime); 
    }
    void UpdateSpeed()
    {
        xspeed = xspeed * Mathf.Pow(friction, Time.deltaTime);
        yspeed = yspeed * Mathf.Pow(friction, Time.deltaTime);

        transform.position += new Vector3(xspeed, yspeed) * Time.deltaTime;

    }
    void Dead()
    {
        gameObject.SetActive(false);
    }
}
