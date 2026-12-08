using System;

[Serializable]
public class GateBlockObject
{
	public bool star;

	public bool door;

	public bool initOpenDoor;

	public int iceBlockRequire;

	public MovingDoorDirection movingDoorDirection;

	public int[] moreColorIds;
}
