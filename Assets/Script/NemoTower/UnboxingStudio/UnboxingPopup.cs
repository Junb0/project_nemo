using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UniRx;
public class UnboxingPopup : MonoBehaviour
{
    private UnboxingDatabase unboxingDatabase;
    [SerializeField] private UnboxingBoxSpawner unboxingBoxSpawner;

    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private SlicedFilledImage powerGauge;
    [SerializeField] private TextMeshProUGUI powerReLeftTime;

    private System.DateTime lastSaveTime = System.DateTime.MinValue;

    public void Awake()
    {
        unboxingDatabase = DatabaseCenter.Get<UnboxingDatabase>();

        unboxingDatabase.OnChangePower.Subscribe(power =>
        {
            powerText.text = unboxingDatabase.GetPower().ToString() + "/" + unboxingDatabase.GetMaxPower();
            powerGauge.fillAmount = (float)unboxingDatabase.GetPower() / unboxingDatabase.GetMaxPower();
        }).AddTo(this);
    }

    public void OnEnable()
    {
        unboxingDatabase.LoadMap();
        unboxingBoxSpawner.InitMap(unboxingDatabase.GetMap());

        unboxingDatabase = DatabaseCenter.Get<UnboxingDatabase>();
        powerText.text = unboxingDatabase.GetPower().ToString() + "/" + unboxingDatabase.GetMaxPower();
        powerGauge.fillAmount = (float)unboxingDatabase.GetPower() / unboxingDatabase.GetMaxPower();
    }

    public void Update()
    {
        unboxingDatabase.CheckFrame();

        powerReLeftTime.text = string.Format("{0:D2}:{1:D2}", unboxingDatabase.LeftTime.Minutes, unboxingDatabase.LeftTime.Seconds);
    }

    public void OnDisable()
    {
        unboxingDatabase.SaveMap();
        unboxingBoxSpawner.ClearBox();
        if(lastSaveTime == System.DateTime.MinValue)
        {
            lastSaveTime = System.DateTime.Now;
        }
        else if(System.DateTime.Now - lastSaveTime > System.TimeSpan.FromMinutes(1))
        {
            lastSaveTime = System.DateTime.Now;
        }
    }
}
