using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable,ISavable
{
    private DataDefinition dataID;
    private ISavable savable => this;
    private SpriteRenderer spriteRenderer;
    public Sprite closeSprite;
    public Sprite openSprite;
    public bool isFinish;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        dataID = GetComponent<DataDefinition>();
    }
    private void OnEnable()
    {
        UpdataChestSprite();

        savable.RegisterSaveData();
    }
    private void OnDisable()
    {
        savable.UnRegisterSaveData();
    }
    public void TriggerAction()
    {
        Debug.Log("Open Chest");
        if (!isFinish)
        {
            OpenChest();
        }
    }
    private void OpenChest()
    {
        isFinish = true;
        UpdataChestSprite();
    }
    private void UpdataChestSprite()
    {
        spriteRenderer.sprite = isFinish ? openSprite : closeSprite;
        if (isFinish)
        {
            this.gameObject.tag = "Untagged";
        }
        else
        {
            this.gameObject.tag = "Interactable";
        }
    }
    public DataDefinition GetDataID()
    {
        return dataID;
    }
    public void GetSaveData(Data data)
    {
        data.boolDataDictionary[dataID.ID] = isFinish;
    }
    public void LoadData(Data data)
    {
        if (data.boolDataDictionary.ContainsKey(dataID.ID))
        {
            isFinish = data.boolDataDictionary[dataID.ID];
        }
        UpdataChestSprite();
    }
}
