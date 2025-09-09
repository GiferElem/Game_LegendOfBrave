using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FadeCanvas : MonoBehaviour
{
    [Header("ÊÂ¼þ¼àÌý")]
    public FadeEvent_SO fadeEvent_SO;

    public Image fadeImage;

    private void OnEnable()
    {
        fadeEvent_SO.OnFadeEventRaise += OnFadeEvent;
    }
    private void OnDisable()
    {
        fadeEvent_SO.OnFadeEventRaise -= OnFadeEvent;

    }
    public void OnFadeEvent(Color targetColor,float fadeDuration,bool isFadeIn)
    {
        fadeImage.DOBlendableColor(targetColor, fadeDuration);
    }
}
