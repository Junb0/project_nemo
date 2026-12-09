using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

/// <summary>
/// 적 목록 조회와 '적이 쓰러질 때' 알림. 적 사망을 한꺼번에 알려 주는 신호가 없어서,
/// 0.2초마다 상대 팀 부모(NamoCreateManager 흑/백 Transform) 아래 살아 있는 유닛을 훑어 각자의 OnDie를 구독한다.
/// 유닛은 풀링으로 재사용되므로 같은 유닛의 사망을 두 번 세지 않게 watched 집합으로 거른다.
/// 검투사(관중의 열광), 보석술사(프리즘 난사·수호 결정)에서 쓴다.
/// </summary>
public class NamoEnemyWatcher
{
    private readonly Namo owner;
    private readonly Action<Namo> onEnemyDie;
    private readonly HashSet<Namo> watched = new HashSet<Namo>();
    private float timer;

    public NamoEnemyWatcher(Namo owner, Action<Namo> onEnemyDie)
    {
        this.owner = owner;
        this.onEnemyDie = onEnemyDie;
    }

    /// <summary>owner의 상대 팀에서 살아 있는 유닛.</summary>
    public static List<Namo> GetEnemies(Namo owner)
    {
        return GetTeam(owner, true);
    }

    /// <summary>owner와 같은 팀에서 살아 있는 유닛(자신 포함).</summary>
    public static List<Namo> GetAllies(Namo owner)
    {
        return GetTeam(owner, false);
    }

    private static List<Namo> GetTeam(Namo owner, bool enemy)
    {
        var list = new List<Namo>();
        if (StageBinder.namoDeckCreate == null) return list;
        var manager = StageBinder.namoDeckCreate.GetComponent<NamoCreateManager>();
        if (manager == null) return list;
        bool white = owner.GetMyTeam() == Team.White;
        Transform root = white == enemy ? manager.GetBlackTransform() : manager.GetWhiteTransform();
        if (root == null) return list;
        for (int i = 0; i < root.childCount; i++)
        {
            var child = root.GetChild(i);
            if (!child.gameObject.activeSelf) continue;
            var namo = child.GetComponent<Namo>();
            if (namo == null || namo.GetHp() <= 0) continue;
            list.Add(namo);
        }
        return list;
    }

    /// <summary>owner의 Update에서 부른다.</summary>
    public void Tick()
    {
        timer -= Time.deltaTime;
        if (timer > 0) return;
        timer = 0.2f;
        foreach (var enemy in GetEnemies(owner))
        {
            if (!watched.Add(enemy)) continue;
            var target = enemy;
            target.OnDie.Subscribe(_ =>
            {
                if (!watched.Remove(target)) return;
                if (owner == null || !owner.gameObject.activeInHierarchy) return;
                onEnemyDie(target);
            }).AddTo(owner);
        }
    }
}
