using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event/VoidEvent_SO")]
public class VoidEvent_SO : ScriptableObject
{
    public UnityAction OnEventRaise;

    public void RaiseEvent()
    {
        OnEventRaise?.Invoke();
    }
}
