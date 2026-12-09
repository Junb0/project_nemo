using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;

public class BackendResetButton : MonoBehaviour
{
    public void ResetBackend()
    {
        Backend.BMember.DeleteGuestInfo();
    }
}
