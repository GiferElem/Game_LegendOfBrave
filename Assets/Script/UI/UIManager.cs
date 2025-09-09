using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public PlayStatusBar playStatusBar;
    [Header("事件监听")]
    public CharacterEvent_SO healthEvent_SO;
    public SceneLoadEvent_SO sceneUnloadEvent_SO;
    public VoidEvent_SO loadGameDataEvent_SO;
    public VoidEvent_SO gameOverEvent_SO;
    public VoidEvent_SO backToMenuEvent_SO;
    public FloatEvent_SO syncVolumeEvent_SO;

    [Header("广播")]
    public VoidEvent_SO pauseEvent_SO;

    [Header("组件")]
    public GameObject gameOverPanel;
    public GameObject restartButton;
    public GameObject mobileTouch;
    public GameObject pausePanel;
    public Button setButton;
    public Slider volumeSlider;
    private void Awake()
    {
#if UNITY_STANDALONE
        mobileTouch.SetActive(false);
#endif

        setButton.onClick.AddListener(TogglePausePanel);
    }
    private void OnEnable()
    {
        healthEvent_SO.OnEventRaise += OnHealthEvent;
        sceneUnloadEvent_SO.OnLoadRequestEvent += OnUnloadEvent;
        loadGameDataEvent_SO.OnEventRaise += OnLoadGameDataEvent;
        backToMenuEvent_SO.OnEventRaise += OnLoadGameDataEvent;
        gameOverEvent_SO.OnEventRaise += OnGameOverEvent;
        syncVolumeEvent_SO.OnEventRaise += OnSyncVolumeEvent;
    }
    private void OnDisable()
    {
        healthEvent_SO.OnEventRaise -= OnHealthEvent;
        sceneUnloadEvent_SO.OnLoadRequestEvent -= OnUnloadEvent;
        loadGameDataEvent_SO.OnEventRaise -= OnLoadGameDataEvent;
        backToMenuEvent_SO.OnEventRaise -= OnLoadGameDataEvent;
        gameOverEvent_SO.OnEventRaise -= OnGameOverEvent;
        syncVolumeEvent_SO.OnEventRaise -= OnSyncVolumeEvent;
    }

    private void OnHealthEvent(Character character)
    {
        var pecentage = character.currentHealth / character.maxHealth;
        playStatusBar.OnHealthChange(pecentage);
        playStatusBar.OnPowerChange(character);
    }
    private void OnUnloadEvent(GameScene_SO sceneToGo, Vector3 arg1, bool arg2)
    {
        var isMenu = sceneToGo.sceneType == SceneType.Menu;
        playStatusBar.gameObject.SetActive(!isMenu);
    }
    private void OnLoadGameDataEvent()
    {
        gameOverPanel.SetActive(false);
    }
    private void OnGameOverEvent()
    {
        Debug.Log("死亡面板");
        gameOverPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(restartButton);
    }
    private void TogglePausePanel()
    {
        if (pausePanel.activeInHierarchy)
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1;
        }
        else
        {
            pauseEvent_SO.RaiseEvent();

            pausePanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
    private void OnSyncVolumeEvent(float numVolume)
    {
        volumeSlider.value = (numVolume + 80) / 100;
    }
}
