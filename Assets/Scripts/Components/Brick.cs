using UnityEngine;

public class Brick : MonoBehaviour
{
    public enum BrickType
    {
        TopLeftCorner,
        TopSide,
        TopRightCorner,
        RightSide,
        BottomRightCorner,
        BottomSide,
        BottomLeftCorner,
        LeftSide
    }
    
    public BrickType type;
    public bool isNewGeneration;
} 