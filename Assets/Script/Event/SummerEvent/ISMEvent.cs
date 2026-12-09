using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISMEvent
{
    public int ID { get; }

    public void Init(int id);
}
