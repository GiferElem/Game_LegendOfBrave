using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class Character : MonoBehaviour,ISavable
{
    private ISavable savable => this;
    private DataDefinition dataID;

    [Header("属性")]
    public float maxHealth;
    public float currentHealth;
    public float maxPower;
    public float currentPower;
    public float powerRecoverSpeed;
    public bool isDead;

    [Header("受伤无敌")]
    public float invulnerableDuration;
    public bool isInvulnerable;
    private float invulnerableTimer;

    [Header("事件监听")]
    public VoidEvent_SO newGameEvent_SO;

    public UnityEvent<Character> OnHealthChange;
    public UnityEvent<Transform> OnTakeDamage;
    public UnityEvent OnDie;
    private void Awake()
    {
        currentHealth = maxHealth;
        dataID = GetComponent<DataDefinition>();
    }
    private void OnEnable()
    {
        newGameEvent_SO.OnEventRaise += NewGame;
        savable.RegisterSaveData();
    }
    private void OnDisable()
    {
        newGameEvent_SO.OnEventRaise -= NewGame;
        savable.UnRegisterSaveData();
    }
    private void NewGame()
    {
        currentHealth = maxHealth;
        currentPower = maxPower;
        OnHealthChange?.Invoke(this);
    }
    private void Update()
    {
        if (isInvulnerable)
        {
            invulnerableTimer -= Time.deltaTime;
            if (invulnerableTimer <= 0)
            {
                isInvulnerable = false;
            }
        }
        if (currentPower < maxPower)
        {
            currentPower += powerRecoverSpeed * Time.deltaTime;
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Water")){
            if (currentHealth <= 0 || isDead) return;

            currentHealth = 0;
            isDead = true;
            OnHealthChange?.Invoke(this);
            OnDie?.Invoke();
        }
    }
    //无敌
    private void OnInvulnerable()
    {
        if (!isInvulnerable)
        {
            isInvulnerable = true;
            invulnerableTimer = invulnerableDuration;
        }
    }
    //受伤
    public void TakeDamage(Attack attacker)
    {
        if (isInvulnerable || isDead) return;

        Debug.Log(attacker.name + "攻击了" + attacker.damage + "伤害");
        if (currentHealth - attacker.damage > 0)
        {
            currentHealth -= attacker.damage;
            //受伤反馈
            OnTakeDamage?.Invoke(attacker.transform);
            OnInvulnerable();
        }
        else
        {
            currentHealth = 0;
            isDead = true;
            //执行死亡
            OnDie?.Invoke();
        }
        OnHealthChange?.Invoke(this);
    }
    //滑铲消耗
    public void OnSlide(int cost)
    {
        currentPower -= cost;
        OnHealthChange?.Invoke(this);
    }

    public DataDefinition GetDataID()
    {
        return dataID;
    }

    public void GetSaveData(Data data)
    {
        data.characterPosDictionay[dataID.ID] = new SerializeVector3(transform.position);
        data.floatDataDictionary[dataID.ID + "Health"] = this.currentHealth;
        data.floatDataDictionary[dataID.ID + "Power"] = this.currentPower;
    }

    public void LoadData(Data data)
    {
        if (data.characterPosDictionay.ContainsKey(dataID.ID))
        {
            //transform.position = data.characterPosDictionay[dataID.ID].ToVector3();
            this.currentHealth = data.floatDataDictionary[dataID.ID + "Health"];
            this.currentPower = data.floatDataDictionary[dataID.ID + "Power"];
        }

        OnHealthChange?.Invoke(this);
    }
}
