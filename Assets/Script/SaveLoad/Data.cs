using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Data
{
    public string sceneToSave;
    public Dictionary<string, SerializeVector3> characterPosDictionay = new Dictionary<string, SerializeVector3>();
    public Dictionary<string,float> floatDataDictionary = new Dictionary<string,float>();
    public Dictionary<string,bool> boolDataDictionary = new Dictionary<string,bool>();

    public void SaveScene(GameScene_SO saveScene)
    {
        sceneToSave = JsonUtility.ToJson(saveScene);
        Debug.Log(sceneToSave);
    }
    public GameScene_SO GetSaveScene()
    {
        var newScene = ScriptableObject.CreateInstance<GameScene_SO>();
        JsonUtility.FromJsonOverwrite(sceneToSave, newScene);
        return newScene;
    }
}
public class SerializeVector3
{
    //–Ú¡–ªØVector3
    public float x, y, z;

    public SerializeVector3(Vector3 pos)
    {
        this.x = pos.x;
        this.y = pos.y;
        this.z = pos.z;
    }
    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
}
