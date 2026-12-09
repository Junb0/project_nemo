using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SMEventSystem : ISMEvent
{
    public int ID { get; private set; }

    public void Init(int id)
    {
        ID = id;
        // Additional initialization logic can be added here
    }
}
