using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event/SceneLoadEvent_SO")]
public class SceneLoadEvent_SO : ScriptableObject
{
    public UnityAction<GameScene_SO, Vector3, bool> OnLoadRequestEvent;

    /// <summary>
    /// 场景加载请求
    /// </summary>
    /// <param name="sceneToGo">要加载的场景</param>
    /// <param name="positionToGo">传送后的坐标</param>
    /// <param name="isFadeSreen">是否进行画面渐变</param>
    public void RaiseLoadRequestEvent(GameScene_SO sceneToGo, Vector3 positionToGo, bool isFadeSreen)
    {
        OnLoadRequestEvent?.Invoke(sceneToGo, positionToGo, isFadeSreen);
    }
}
