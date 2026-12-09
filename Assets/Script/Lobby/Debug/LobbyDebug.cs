using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Numerics;
public class LobbyDebug : MonoBehaviour
{
    [SerializeField] private TMP_InputField worldIdInputField;
    [SerializeField] private TMP_InputField stageIdInputField;

    [SerializeField] private TMP_InputField hardworldIdInputField;
    [SerializeField] private TMP_InputField hardstageIdInputField;

    [SerializeField] private TMP_InputField itemIdInputField;
    [SerializeField] private TMP_InputField itemCountInputField;

    [SerializeField] private GameObject image;
    public void ClearStage()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();

        int stage = int.Parse(stageIdInputField.text);
        int world = int.Parse(worldIdInputField.text);
        stageDB.SetLastClearStage(world, stage, false);
    }

    public void ClearHardStage()
    {
        HardStageDB stageDB = DatabaseCenter.Get<HardStageDB>();

        int stage = int.Parse(hardstageIdInputField.text);
        int world = int.Parse(hardworldIdInputField.text);
        stageDB.SetLastClearStage(world, stage, false);
    }

    public void AddItem()
    {
        ItemsDB itemDB = DatabaseCenter.Get<ItemsDB>();
        int itemId = int.Parse(itemIdInputField.text);
        BigInteger itemCount = BigInteger.Parse(itemCountInputField.text);
        itemDB.AddItem(itemId, itemCount);
    }

    public void OnAdd24Hour()
    {
        Clock.AddOffset(System.TimeSpan.FromHours(24));
    }

    public void OnToggleImage(bool isOn)
    {
        image.SetActive(!image.activeSelf);
    }
}
