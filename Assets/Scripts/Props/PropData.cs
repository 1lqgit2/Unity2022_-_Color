using UnityEngine;

[System.Serializable]
public class PropData
{
    public PropType type;
    public string displayName;
    public Sprite icon;
    public int remainingUses;
    public int coinPrice = 1000;

    public PropData(PropType type, string displayName, Sprite icon)
    {
        this.type = type;
        this.displayName = displayName;
        this.icon = icon;
        this.remainingUses = 3; // Default starting uses
    }
} 