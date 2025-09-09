using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public class SceneLoadManager : MonoBehaviour,ISavable
{
    public System.Action OnSceneLoadCompleted;
    private ISavable savable => this;
    private DataDefinition dataID;
    public Transform playerTrans;
    public Vector3 firstPosition;
    public Vector3 menuPosition;
    public GameObject objectToMove;

    [Header("事件监听")]
    public SceneLoadEvent_SO sceneLoadEvent_SO;
    public VoidEvent_SO newGameEvent_SO;
    public VoidEvent_SO backToMenuEvent_SO;

    [Header("广播")]
    public VoidEvent_SO afterSceneLoadEvent_SO;
    public FadeEvent_SO fadeEvent_SO;
    public SceneLoadEvent_SO sceneUnloadEvent_SO;

    [Header("场景")]
    public GameScene_SO menuScene;
    public GameScene_SO firstLoadScene;
    public GameScene_SO currentScene;
    private GameScene_SO sceneToGo;

    private Vector3 positionToGo;
    private bool isFadeScreen;

    public bool isLoading;
    public float fadeDuration;

    private void Awake()
    {
        //firstLoadScene.sceneRefernce.LoadSceneAsync(LoadSceneMode.Additive);
        //currentScene = firstLoadScene;
        dataID = GetComponent<DataDefinition>();
    }
    private void Start()
    {
        sceneLoadEvent_SO.RaiseLoadRequestEvent(menuScene, menuPosition, true);
        //NewGame();
    }
    private void OnEnable()
    {
        sceneLoadEvent_SO.OnLoadRequestEvent += LoadReqeustEvent;
        newGameEvent_SO.OnEventRaise += NewGame;
        backToMenuEvent_SO.OnEventRaise += OnBackToMenuEvent;

        savable.RegisterSaveData();
    }
    private void OnDisable()
    {
        sceneLoadEvent_SO.OnLoadRequestEvent -= LoadReqeustEvent;
        newGameEvent_SO.OnEventRaise -= NewGame;
        backToMenuEvent_SO.OnEventRaise -= OnBackToMenuEvent;

        savable.UnRegisterSaveData();
    }
    public void NewGame()
    {
        sceneToGo = firstLoadScene;
        //LoadReqeustEvent(sceneToGo, firstPosition, true);
        sceneLoadEvent_SO.RaiseLoadRequestEvent(sceneToGo, firstPosition, true);
    }

    /// <summary>
    /// 场景加载
    /// </summary>
    /// <param name="sceneToGo"></param>
    /// <param name="positionToGo"></param>
    /// <param name="isFadeScreen"></param>
    private void LoadReqeustEvent(GameScene_SO sceneToGo, Vector3 positionToGo, bool isFadeScreen)
    {
        if (isLoading) return;

        Debug.Log("SceneLoadRequest");
        isLoading = true;
        this.sceneToGo = sceneToGo;
        this.positionToGo = positionToGo;
        this.isFadeScreen = isFadeScreen;

        if (currentScene != null)
        {
            StartCoroutine(UnloadCurrentScene());
        }
        else
        {
            LoadNewScene();
        }
    }
    private IEnumerator UnloadCurrentScene()
    {
        Debug.Log("UnloadCurrentScene Function");
        if (isFadeScreen)
        {
            //渐入
            fadeEvent_SO.FadeIn(fadeDuration);
        }
        yield return new WaitForSeconds(fadeDuration);

        //关闭人物
        playerTrans.gameObject.SetActive(false);

        //广播需要调整UI
        sceneUnloadEvent_SO.RaiseLoadRequestEvent(sceneToGo, positionToGo, true);
        //卸载场景
        yield return currentScene.sceneRefernce.UnLoadScene(); 
        
        //加载场景
        LoadNewScene();
    }
    private void LoadNewScene()
    {
        Debug.Log("SceneLoadNewScene");
        var loading = sceneToGo.sceneRefernce.LoadSceneAsync(LoadSceneMode.Additive);
        loading.Completed += LoadSceneCompleted;
    }
    private void LoadSceneCompleted(AsyncOperationHandle<SceneInstance> obj)
    {
        currentScene = sceneToGo;
        playerTrans.position = positionToGo;
        playerTrans.gameObject.SetActive(true);

        if (isFadeScreen)
        {
            //渐出
            fadeEvent_SO.FadeOut(fadeDuration);
        }
        isLoading = false;

        //告诉所有订阅者场景加载完成
        Debug.Log("LoadSceneFinish");
        OnSceneLoadCompleted?.Invoke();
        afterSceneLoadEvent_SO.RaiseEvent();
    }
    private void OnBackToMenuEvent()
    {
        var deathUI = GameObject.FindWithTag("DeathUI");//先不用gameOverPanel
        deathUI?.SetActive(false);

        Debug.Log("LoadMenuScene");
        sceneToGo = menuScene;
        sceneLoadEvent_SO.RaiseLoadRequestEvent(sceneToGo, menuPosition, true);
    }

    public DataDefinition GetDataID()
    {
        return dataID;
    }

    public void GetSaveData(Data data)
    {
        data.SaveScene(currentScene);
    }

    public void LoadData(Data data)
    {
        if (isLoading) return;

        Debug.Log("SceneLoadData");
        var playerID = playerTrans.GetComponent<DataDefinition>().ID;
        if (data.characterPosDictionay.ContainsKey(playerID))
        {
            positionToGo = data.characterPosDictionay[playerID].ToVector3();
            //加载的场景=Data里转换的string场景名
            sceneToGo = data.GetSaveScene();

            if (currentScene.sceneRefernce.AssetGUID == sceneToGo.sceneRefernce.AssetGUID)
            {
                playerTrans.position = positionToGo;
            }
            else
            {
                LoadReqeustEvent(sceneToGo, positionToGo, true);
            }
        }
    }
}
