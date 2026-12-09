using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class NemoExchangeOpenButton : MonoBehaviour
{
    [SerializeField] private GameObject buttonObject;

    public void OnEnable()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        
        userNemoDB.OnChangeGradeData
            .Subscribe(_ => CheckButton())
            .AddTo(this);

        CheckButton();
    }

    public void CheckButton()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int[] hasIds = userNemoDB.GetHasNemoIds();
        hasIds = System.Array.FindAll(hasIds, id => userNemoDB.GetNemoGrade(id) >= 10);

        buttonObject.SetActive(hasIds.Length > 0);
    }

}
