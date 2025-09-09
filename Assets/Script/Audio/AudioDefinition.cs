using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioDefinition : MonoBehaviour
{
    public PlayAudioEvent_SO playAudioEvent_SO;
    public AudioClip audioClip;
    public bool isPlay;

    private void OnEnable()
    {
        if (isPlay)
        {
            PlayAudioClip();
        }
    }
    public void PlayAudioClip()
    {
        playAudioEvent_SO.RaiseEvent(audioClip);
    }
}
