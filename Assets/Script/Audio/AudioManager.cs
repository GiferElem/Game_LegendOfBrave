using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [Header("ÊÂ¼þ¼àÌý")]
    public PlayAudioEvent_SO FXEvent_SO;
    public PlayAudioEvent_SO BGMEvent_SO;
    public FloatEvent_SO volumeChangeEvent_SO;
    public VoidEvent_SO pauseEvent_SO;

    [Header("ºô½Ð")]
    public FloatEvent_SO syncVolumeEvent_SO;

    [Header("ÉùÔ´")]
    public AudioSource FXSource;
    public AudioSource BGMSource;
    public AudioMixer mixer;

    private void OnEnable()
    {
        FXEvent_SO.OnEventRaise += OnFXEvent;
        BGMEvent_SO.OnEventRaise += OnBGMEvent;
        volumeChangeEvent_SO.OnEventRaise += OnVolumeChangeEvent;
        pauseEvent_SO.OnEventRaise += OnPauseEvent;
    }
    private void OnDisable()
    {
        FXEvent_SO.OnEventRaise -= OnFXEvent;
        BGMEvent_SO.OnEventRaise -= OnBGMEvent;
        volumeChangeEvent_SO.OnEventRaise -= OnVolumeChangeEvent;
        pauseEvent_SO.OnEventRaise -= OnPauseEvent;
    }

    private void OnFXEvent(AudioClip audioClip)
    {
        FXSource.clip = audioClip;
        FXSource.Play();
    }
    private void OnBGMEvent(AudioClip audioClip)
    {
        BGMSource.clip = audioClip;
        BGMSource.Play();
    }
    private void OnPauseEvent()
    {
        float numVolume;
        mixer.GetFloat("MasterVolume", out numVolume);

        syncVolumeEvent_SO.RaiseEvent(numVolume);
    }
    private void OnVolumeChangeEvent(float numVolume)
    {
        mixer.SetFloat("MasterVolume", numVolume * 100 -80);
    }
}
