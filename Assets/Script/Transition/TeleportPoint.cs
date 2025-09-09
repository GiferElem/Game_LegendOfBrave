using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportPoint : MonoBehaviour, IInteractable
{
    public SceneLoadEvent_SO sceneLoadEvent_SO;
    public GameScene_SO sceneToGo;
    public Vector3 positionToGo;

    public void TriggerAction()
    {
        Debug.Log("Transfer");

        sceneLoadEvent_SO.RaiseLoadRequestEvent(sceneToGo, positionToGo, true);
    }
}
