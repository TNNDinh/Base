using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IScreenLogic
{
    public event Action<Action> OnClose;
    
    void SetData(object data);
}
