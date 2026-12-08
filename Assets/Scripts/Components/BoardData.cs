using UnityEngine;

[CreateAssetMenu(fileName = "BoardData", menuName = "ScriptableObjects/BoardData")]
public class BoardData : ScriptableObject
{
	public int limitTime;

	//public Array2DInt map2D;

	public MyArray2D map;

	public ColorBlockGroup[] colorBlockGroups;

	public ColorGate[] colorGates;

	//public Array2DInt objectMap2D;

	public MyArray2D objectMap;

	public MyArray2D colorFullPathMap;

	public BlockPair[] blockPairs;

	public BlockArray[] woodBlockArray;

}
