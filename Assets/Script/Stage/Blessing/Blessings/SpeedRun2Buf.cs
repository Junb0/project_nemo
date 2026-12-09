using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SpeedRun2Buf : moveSpeedBuf
{
    public SpeedRun2Buf(Namo namo, float time, float speed) : base(namo, time, speed)
    {
    }
}
