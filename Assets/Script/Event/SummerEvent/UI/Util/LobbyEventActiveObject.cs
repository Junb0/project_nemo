using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;

public class LobbyEventActiveObject : MonoBehaviour
{
    [SerializeField] private GameObject[] activeObject;
    [SerializeField] private GameObject[] doneObject;

    [SerializeField] private int eventId;

    [Inject] private OutGameEventSystem outGameEventSystem;

    [Header("NULLABLE")]
    [SerializeField] private TextMeshProUGUI leftTimeText;

    private float checkTimer = 2f;

    private void Start()
    {
        // if (outGameEventSystem.IsEventActive(eventId))
        // {
        //     foreach (var obj in targetObjects)
        //     {
        //         obj.SetActive(true);
        //     }
        // }
        // else
        // {
        //     foreach (var obj in targetObjects)
        //     {
        //         obj.SetActive(false);
        //     }
        // }
    }

    public void Update()
    {
        if(checkTimer > 1)
        {
            foreach (var obj in activeObject)
            {
                obj.SetActive(outGameEventSystem.IsEventActive(eventId));
            }

            foreach (var obj in doneObject)
            {
                obj.SetActive(!outGameEventSystem.IsEventActive(eventId));
            }

            if(leftTimeText != null)
            {
            //    leftTimeText.text = outGameEventSystem.GetLeftTime(eventId).ToString(@"dd\:hh\:mm\:ss");
            
                //dd일 hh:mm:ss로 표기
                System.TimeSpan leftTime = outGameEventSystem.GetLeftTime(eventId);
                leftTimeText.text = string.Format("{0}일 {1:D2}:{2:D2}:{3:D2}", leftTime.Days, leftTime.Hours, leftTime.Minutes, leftTime.Seconds);
            }
        }
        else
        {
            checkTimer += Time.deltaTime;
        }
    }
}
