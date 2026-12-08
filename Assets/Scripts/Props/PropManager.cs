using System.Collections.Generic;
using UnityEngine;
using System;

public class PropManager : MonoBehaviour
{
    public static PropManager Instance { get; private set; }

    [Header("Props Configuration")]
    [SerializeField] private Sprite freezingBoosterIcon;
    [SerializeField] private Sprite hammerBoosterIcon;
    [SerializeField] private Sprite magicBoosterIcon;
    [SerializeField] private PropButton[] propBtn;

    public Dictionary<PropType, PropData> props = new Dictionary<PropType, PropData>();

    public event Action<PropType, int> OnPropUsesChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeProps();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeProps()
    {
        // Initialize all props with default values
        props.Add(PropType.Freezing, new PropData(PropType.Freezing, "时间冻结", freezingBoosterIcon));
        props.Add(PropType.Hammer, new PropData(PropType.Hammer, "锤子", hammerBoosterIcon));
        props.Add(PropType.Magic, new PropData(PropType.Magic, "魔法棒", magicBoosterIcon));

        // Load saved prop uses
        LoadPropUses();
    }

    public bool UseProp(PropType type)
    {
        //SoundManager.Instance.PlaySFX(SoundManager.Instance.usePropsClip);
        if (!props.ContainsKey(type)) return false;

        PropData prop = props[type];
        if (prop.remainingUses <= 0) return false;

        prop.remainingUses--;
        SavePropUses();
        OnPropUsesChanged?.Invoke(type, prop.remainingUses);
        return true;
    }

    public void AddPropUses(PropType type, int amount)
    {
        if (!props.ContainsKey(type)) return;

        PropData prop = props[type];
        prop.remainingUses += amount;
        SavePropUses();
        OnPropUsesChanged?.Invoke(type, prop.remainingUses);
    }

    public int GetPropUses(PropType type)
    {
        return props.ContainsKey(type) ? props[type].remainingUses : 0;
    }

    public PropData GetPropData(PropType type)
    {
        return props.ContainsKey(type) ? props[type] : null;
    }

    private void SavePropUses()
    {
        foreach (var prop in props)
        {
            PlayerPrefs.SetInt($"Prop_{prop.Key}", prop.Value.remainingUses);
        }
        PlayerPrefs.Save();
    }

    private void LoadPropUses()
    {
        foreach (var prop in props)
        {
            int savedUses = PlayerPrefs.GetInt($"Prop_{prop.Key}", 3);
            prop.Value.remainingUses = savedUses;
        }
    }

    // Prop-specific actions
    public void Freezing()
    {
        if (UseProp(PropType.Freezing))
        {
            GameManager.Instance.uiManager.uiGame.OnFreezing();
            Debug.Log("Freezing used");
        }
    }

    public void Hammer()
    {
        if (UseProp(PropType.Hammer))
        {
            GameManager.Instance.boardManager.DestroyOneBlock();
        }
    }

    public void Magic()
    {
        if (UseProp(PropType.Magic))
        {
            GameManager.Instance.boardManager.DestroyBlocksWithSameColor();
        }
    }
    public void RefreshPropBtn()
    {
        foreach (var prop in propBtn)
        {
            prop.RefreshPropBtn();
        }
    }
}