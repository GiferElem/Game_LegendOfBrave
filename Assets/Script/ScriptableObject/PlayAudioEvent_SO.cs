using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event/PlayAudioEvent_SO")]
public class PlayAudioEvent_SO : ScriptableObject
{
    public UnityAction<AudioClip> OnEventRaise;

    public void RaiseEvent(AudioClip audioClip)
    {
        OnEventRaise?.Invoke(audioClip);
    }
}
