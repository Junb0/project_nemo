using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SummonUpgradeBuf : BufBase
{
    BuffData buffData;
    public SummonUpgradeBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        this.buffData = buffData;
    }
    public override void Init()
    {
        namo.AddSummonChain(new DChainMinionUpgrade());
        int[] arr = NemoStageStatGetter.GetArtifactList(buffData.pos).Select(a => a.id).ToArray();
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        int count = 0;
        for(int i=0;i<arr.Length;i++)
        {
            //keywords는 List<KeywordData>
            //KeywordData는 keyword,level의 int형 변수로 이루어진 클래스
            //keywords안에 KeywordData의 id 10이 있을시, 즉 미니언 관련 아티팩트일시,
            if(artifactInfoDB.ArtifactDic[arr[i]].keywords.Any(k => k.keyword == 1108))
            {
                count++;
            }
        }
        NemoStageStatGetter.SetArtifactMax(buffData.pos, count / 2,"SummonUpgradeBuf");

    }
}
