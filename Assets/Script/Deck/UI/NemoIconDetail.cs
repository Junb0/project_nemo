using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using Zenject;
public class NemoIconDetail : NemoIcon
{
    [SerializeField] private TextMeshProUGUI nemoName;
    [SerializeField] private TextMeshProUGUI nemoPower;
    [SerializeField] private EquipmentIcon[] equipmentIcon;
    [SerializeField] private Button detailButton;
    public Button DetailButton
    {
        get { return detailButton; }
    }

    [SerializeField] private Image selectedImage;
    public Image SelectedImage
    {
        get { return selectedImage; }
    }

    [Inject] private PopupAgent popupAgent;

    private System.IDisposable disposable;

    private bool isLockLoadTotalPower = false;
    public bool IsLockLoadTotalPower
    {
        get { return isLockLoadTotalPower; }
        set { isLockLoadTotalPower = value; }
    }

    private int power = 0;
    public int Power
    {
        get{ return power; }
    }
    public override void SetId(int id, bool isCallEvent = true, bool isUpdate = true)
    {
        if (disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        base.SetId(id, isCallEvent);
        NemoInfoDatabase.NemoInfoData nemoInfoData = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);

        if (id != 0)
        {
            if (nemoName != null)
                nemoName.text = nemoInfoData.name;

            if(!isLockLoadTotalPower)
            {
                // nemoPower.text = NemoStatGetter.GetTotalPower(id).ToString();
                power = NemoStatGetter.GetTotalPower(id);
                // nemoPower.text = power.ToString();
                nemoPower.text = BigNumber.FloatUnit.FormatNumber(power, "0.#");
            }
            UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

            if (isUpdate)
            {
                disposable = userEquipmentDB.EquipmentingNemoChange.Subscribe((_) =>
                {
                    // if(_.nemoId == id)
                    // {
                    UpdateEquipmentIcon();
                    power = NemoStatGetter.GetTotalPower(id);
                    nemoPower.text = BigNumber.FloatUnit.FormatNumber(power, "0.#");
                    // }
                }).AddTo(this);
            }

            UpdateEquipmentIcon();
        }
        else
        {
            if (nemoName != null) nemoName.text = "";
            nemoPower.text = "";
            // nemoLevel.text = "";
            for (int i = 0; i < equipmentIcon.Length; i++)
            {
                equipmentIcon[i].SetActiveEquipmentInfo(false);
                equipmentIcon[i].SetEquipmentData(null);
            }
        }
    }
    
    public void SetNemoBattlePoint(int battlePoint)
    {
        if (nemoPower != null)
        {
            nemoPower.text = BigNumber.FloatUnit.FormatNumber(battlePoint, "0");
        }
    }

    public void UpdateEquipmentIcon()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentData[] equip = userEquipmentDB.GetEquipmentDatas(id);
        for (int i = 0; i < equipmentIcon.Length; i++)
        {
            if (equip.Length > i && equip[i] != null)
            {
                equipmentIcon[i].SetActiveEquipmentInfo(false);
                equipmentIcon[i].SetEquipmentData(equip[i]);
            }
            else
            {
                equipmentIcon[i].SetActiveEquipmentInfo(false);
                equipmentIcon[i].SetEquipmentData(null);
            }
        }
    }

    public void OnOpenInfoPopup()
    {
        if (id <= 0) return;  
        GameObject target = popupAgent.PushPopup("Popup/UnitInfo");
        NemoInfoUI popup = target.GetComponent<NemoInfoUI>();
        if(popup != null)
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
            int realLevel = userNemoDB.GetNemoData(id).level;
            int specLevel = userNemoDB.GetLevel(id);
            popup.SetId(id, realLevel, specLevel);
        }
    }

}
