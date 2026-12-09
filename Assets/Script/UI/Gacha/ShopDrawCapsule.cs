using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using TMPro;
using UnityEngine.UI;

public class ShopDrawCapsule : MonoBehaviour
{
    private bool isDrawn = false;

    public Subject<ShopDrawCapsule> OnDrawnEvent = new Subject<ShopDrawCapsule>();

    [SerializeField]
    private ShopDrawCapsuleHalo capsuleHalo;

    [SerializeField]
    private TextMeshProUGUI textUnitName;

    [SerializeField]
    private NemoIcon nemoIcon;
    [SerializeField] private ItemIconUI itemIconUI;

    [SerializeField]
    private UnityEngine.UI.Image nemoPieceImage;
    [SerializeField]
    private TextMeshProUGUI nemoPieceText;
    [SerializeField] private Star star;

    [Header("Image")]
    [SerializeField] private ShopDrawCapsuleGraphic capsuleGraphic;

    public void SetID(int id, ShopDrawMenu.CapsuleData capsuleData)
    {
        if(capsuleData.capculeType == ShopDrawMenu.CapsuleData.CapculeType.Equipment)
        {
            EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
            itemIconUI.gameObject.SetActive(true);
            itemIconUI.SetItem(id, 1);

            star.gameObject.SetActive(false);
            
            EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(id);
            textUnitName.text = infoData.name;
            // topImage.sprite = equipmentImage;
            capsuleGraphic.SetEquipmentCapsule();
            nemoPieceImage.transform.parent.gameObject.SetActive(false);
            nemoIcon.gameObject.SetActive(false);
            capsuleHalo.SetID(id);
            return;
        }
        nemoIcon.gameObject.SetActive(true);
        // topImage.sprite = nemoImage;
        capsuleGraphic.SetNemoCapsule();

        itemIconUI.gameObject.SetActive(false);
        star.gameObject.SetActive(true);
        

        NemoInfoDatabase.NemoInfoData nemoInfoData = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);
        nemoIcon.SetId(id);
        capsuleHalo.SetID(id);
        textUnitName.text = nemoInfoData.name;
        nemoIcon.gameObject.SetActive(false);

        star.SetStar(nemoInfoData.grade, 0);

        if(!capsuleData.isPiece)
        {
            nemoIcon.SetColor(Color.white);
            nemoPieceImage.transform.parent.gameObject.SetActive(false);

        }
        else
        {
            nemoIcon.SetColor(new Color(1,1,1,0.5f));
            nemoPieceImage.transform.parent.gameObject.SetActive(true);
            nemoPieceText.text = "x" + capsuleData.count;
            nemoPieceImage.sprite = nemoIcon.IconImage.sprite;
        }
    }

    public void PlayAnimation(bool isPlaySFX)
    {
        if (isDrawn)
            return;

        GetComponent<Animation>().Play();
        isDrawn = true;

        OnDrawnEvent.OnNext(this);
        if(isPlaySFX)
        {
            EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(16, Vector3.zero));
            Observable.Timer(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ => 
            {
                EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(101, Vector3.zero));    
            });
            
        }
    }

    public void ResetAnimation()
    {
        isDrawn = false;
        Animation animation = GetComponent<Animation>();
        animation.Rewind();
        animation.Play();
        animation.Sample();
        animation.Stop();
    }
}
