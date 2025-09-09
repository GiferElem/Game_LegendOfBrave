using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Newtonsoft.Json;
using System.IO;

[DefaultExecutionOrder(-100)]
public class DataManager : MonoBehaviour
{
    public static DataManager instance;

    private List<ISavable> savableList = new List<ISavable>();
    private string jsonFolder;
    public Data saveData;

    [Header("事件监听")]
    public VoidEvent_SO saveDataEvent_SO;
    public VoidEvent_SO loadGameDataEvent_SO;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            //移除父对象
            if (transform.parent != null)
            {
                transform.SetParent(null);
            }
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
        saveData = new Data();
        jsonFolder = Application.persistentDataPath + "/SaveData/";
        ReadSaveData();
    }
    private void OnEnable()
    {
        saveDataEvent_SO.OnEventRaise += Save;
        loadGameDataEvent_SO.OnEventRaise += Load;
    }
    private void OnDisable()
    {
        saveDataEvent_SO.OnEventRaise -= Save;
        loadGameDataEvent_SO.OnEventRaise -= Load;
    }
    private void Update()
    {
        //手动返回返回存档点
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            Load();
        }
    }
    private void ReadSaveData()
    {
        var resultPath = jsonFolder + "data.sav";
        if (File.Exists(resultPath))
        {
            var stringData = File.ReadAllText(resultPath);
            var jsonData = JsonConvert.DeserializeObject<Data>(stringData);

            saveData = jsonData;
        }
    }
    public void RegisterSaveData(ISavable savable)
    {
        if (!savableList.Contains(savable))
        {
            savableList.Add(savable);
        }
    }
    public void UnRegisterSaveData(ISavable savable)
    {
        savableList.Remove(savable);
    }

    public void Save()
    {
        //清空保存前数据
        saveData.boolDataDictionary.Clear();
        saveData.characterPosDictionay.Clear();
        saveData.floatDataDictionary.Clear();

        foreach (var savable in savableList)
        {
            savable.GetSaveData(saveData);
        }

        var resultPath = jsonFolder + "data.sav";
        var jsonData = JsonConvert.SerializeObject(saveData);
        if (!File.Exists(resultPath))
        {
            Directory.CreateDirectory(jsonFolder);
        }
        File.WriteAllText(resultPath, jsonData);
        //
        foreach (var i in saveData.characterPosDictionay)
        {
            Debug.Log("ID:" + i.Key + "   " + "Pos:" + i.Value);
        }
    }
    public void Load()
    {
        //foreach (var savable in savableList)
        //{
        //    Debug.Log("DataManager Load");
        //    savable.LoadData(saveData);
        //}
        var sceneLoad = savableList.Find(s => s is SceneLoadManager) as SceneLoadManager;
        if (sceneLoad != null)
        {
            Debug.Log("Load SceneData");
            //是否需要加载新场景
            bool isLoading = sceneLoad.isLoading;
            //加载存档点所在场景
            sceneLoad.LoadData(saveData);
            //如果 加载新场景，等待加载完成
            if (sceneLoad.isLoading && !isLoading)
            {
                Debug.Log("Waiting for scene load to complete before loading other data");
                sceneLoad.afterSceneLoadEvent_SO.OnEventRaise += OnSceneLoadComplete;
                return;
            }
        }
        //如果 不需要加载新场景，直接加载其他数据
        LoadOtherData();
    }
    private void OnSceneLoadComplete()
    {
        Debug.Log("SceneLoadComplete, LoadOtherData");
        var sceneLoad = savableList.Find(s => s is SceneLoadManager) as SceneLoadManager;
        if (sceneLoad != null)
        {
            sceneLoad.afterSceneLoadEvent_SO.OnEventRaise -= OnSceneLoadComplete;
        }
        //加载完新场景再加载其他数据
        LoadOtherData();
    }
    private void LoadOtherData()
    {
        //去掉空值
        //savableList.RemoveAll(savable => savable == null);
        //savableList.RemoveAll(savable => savable.GetDataID().ID == null);
        foreach (var savable in savableList)
        {
            //跳过SceneLoadManager，因为场景数据已经加载
            if (!(savable is SceneLoadManager))
            {
                Debug.Log("LoadData is: " + savable.GetType().Name + "  ID: " + savable.GetDataID().ID);
                savable.LoadData(saveData);
            }
        }
    }
}
