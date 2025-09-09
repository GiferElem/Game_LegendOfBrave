using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event/FadeEvent_SO")]
public class FadeEvent_SO : ScriptableObject
{
    public UnityAction<Color, float, bool> OnFadeEventRaise;

    //逐渐进入黑布
    public void FadeIn(float fadeDuration)
    {
        RaiseFadeEvent(Color.black, fadeDuration, true);
    }
    //逐渐出黑布
    public void FadeOut(float fadeDuration)
    {
        RaiseFadeEvent(Color.clear, fadeDuration, false);
    }

    public void RaiseFadeEvent(Color tagetColor,float fadeDuration,bool isFadeIn)
    {
        OnFadeEventRaise?.Invoke(tagetColor, fadeDuration, isFadeIn);
    }
}
