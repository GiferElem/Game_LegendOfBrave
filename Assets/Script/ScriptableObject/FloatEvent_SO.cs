using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event/FloatEvent_SO")]
public class FloatEvent_SO : ScriptableObject
{
    public UnityAction<float> OnEventRaise;

    public void RaiseEvent(float numVolume)
    {
        OnEventRaise?.Invoke(numVolume);
    }
}
