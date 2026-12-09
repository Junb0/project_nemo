using UnityEngine;
using UniRx;
using Zenject;
public class TestLimitPackage : MonoBehaviour
{
    [Inject] LimitTimePackageSystem limitTimePackageSystem;

    [Inject]
    public void Construct()
    {


    }

    public bool IsActiveIOSJOTButton()
    {


       return false;
    }
}