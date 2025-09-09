using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(menuName = "GameScene/GameScene_SO")]
public class GameScene_SO : ScriptableObject
{
    public SceneType sceneType;
    public AssetReference sceneRefernce;
}
