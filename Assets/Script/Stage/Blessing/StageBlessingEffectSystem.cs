using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class StageBlessingEffectSystem : MonoBehaviour
{

    
    [SerializeField] private StageBlessingController stageBlessingController;
    [SerializeField] private Transform effectParent;

    private List<int> notShowBlessing = new List<int>
    {
        129
    };

    public void Start()
    {
        stageBlessingController.OnUseBlessing
            .Subscribe(id =>
            {
                if (notShowBlessing.Contains(id) || SteamResume.Restoring)
                {
                    return;
                }
                GameObject effect = AddressableLoader.Load<GameObject>("UI/StageBlessingEffect");
                effect = Instantiate(effect, effectParent);
                effect.transform.SetAsLastSibling();
                effect.GetComponent<StageBlessingEffectPopup>().ShowEffect(id);
            })
            .AddTo(this);
    }

}