using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class SavePoint : MonoBehaviour, IInteractable
{
    [Header("ºô½Ð")]
    public VoidEvent_SO saveDataEvent_SO;

    [Header("²ÎÊý")]
    public SpriteRenderer spriteRenderer;
    public GameObject lightObj;
    public Sprite darkSprite;
    public Sprite lightSprite;
    public bool isFinish;

    private void OnEnable()
    {
       spriteRenderer.sprite = isFinish ? lightSprite : darkSprite;
        lightObj.SetActive(isFinish);
    }
    public void TriggerAction()
    {
        Debug.Log("Save Success");
        if (!isFinish)
        {
            Save();
        }
    }
    private void Save()
    {
        spriteRenderer.sprite = lightSprite;
        isFinish = true;
        lightObj.SetActive(true);
        saveDataEvent_SO.RaiseEvent();

        this.gameObject.tag = "Untagged";
    }

}
