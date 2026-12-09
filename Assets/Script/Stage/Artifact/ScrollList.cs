using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

/*public abstract class Scroll
{
    protected int id;
    public Scroll(int id)
    {
        this.id = id;
    }
    public abstract void DoScroll();
}
public class Scroll571 : Scroll // 분노 스크롤
{
    private NamoDeckCreate namoDeckCreate;
    private int count;
    public Scroll571() : base(571)
    {
        count = 1;
        namoDeckCreate = StageBinder.namoDeckCreate;
        namoDeckCreate.OnNamoDeckAllCreate.Subscribe((_) =>
        {
            if(count<=0)return;
            for(int i=0;i<namoDeckCreate.CreatedNamoList.Count;i++)
            {
                namoDeckCreate.CreatedNamoList[i].AddState("AngryScroll");
            }
            count--;
        });
    }
    public override void DoScroll()
    {
    }
}
public class Scroll572 : Scroll //증진 스크롤
{
    private NamoDeckCreate namoDeckCreate;
    private int count;
    private int ind;
    private SelectUnit selectUnit;
    public Scroll572(SelectUnit selectUnit) : base(572)
    {
        namoDeckCreate = StageBinder.namoDeckCreate;
        this.selectUnit = selectUnit;
        count = 1;
        ind = 0;
        selectUnit.Open(new bool[]{true,true,true,true,true});
        for(int i=0;i<5;i++)
        {
            int index = i;
            selectUnit.OnSelectUnitSubject[index].Subscribe(_ =>
            {
                Do(index);
            });
        }

        namoDeckCreate.OnNamoDeckAllCreate.Subscribe((_) =>
        {
            if(count<=0)return;
            namoDeckCreate.CreatedNamoList[ind].AddState("AngryScroll2");
            
            count--;
        });
    }
    public void Do(int index)
    {
        ind = index;
        selectUnit.OnCloseSubject.OnNext(Unit.Default);
    }
    public override void DoScroll()
    {
    }
}
public class Scroll573 : Scroll // 보호 스크롤
{
    private NamoDeckCreate namoDeckCreate;
    private int count;
    public Scroll573() : base(573)
    {
        count = 1;
        namoDeckCreate = StageBinder.namoDeckCreate;
        namoDeckCreate.OnNamoDeckAllCreate.Subscribe((_) =>
        {
            if(count<=0)return;
            for(int i=0;i<namoDeckCreate.CreatedNamoList.Count;i++)
            {
                namoDeckCreate.CreatedNamoList[i].AddShield(15);
            }
            count--;
        });
    }
    public override void DoScroll()
    {
    }
}
public class Scroll574 : Scroll // 협상 스크롤
{
    private NamoDeckCreate namoDeckCreate;
    private ArtifactSelect artifactSelect;
    private int count;
    public Scroll574() : base(574)
    {

        namoDeckCreate = StageBinder.namoDeckCreate;
        artifactSelect = StageBinder.artifactSelect;
        for(int i=0;i<artifactSelect.artifacts.Length;i++)
        {
            artifactSelect.artifacts[i].price = (int)(artifactSelect.artifacts[i].price *7f/10f);
        }
        artifactSelect.DisplayArtifact();
    }
    public override void DoScroll()
    {
    }
}
public class Scroll575 : Scroll // 축복 스크롤
{
    private NamoDeckCreate namoDeckCreate;
    private int count;
    public Scroll575() : base(575)
    {
        StageBinder.artifactSelect.CloseNotSubject();
        StageBinder.manaShopSystem.StartBlessingSelect();
    }
    public override void DoScroll()
    {
    }
}*/