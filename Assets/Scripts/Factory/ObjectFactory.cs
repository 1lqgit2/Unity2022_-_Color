using UnityEngine;
using ColorBlockOut.ScriptableObjects;

public class ObjectFactory : MonoBehaviour
{
    [Header("Basic Prefabs")]
    public GameObject planePrefab;

    [Header("Brick Configuration")]
    public BrickConfigSO brickConfig;

    [Header("Gate Configuration")]
    public GateConfigSO gateConfig;

    [Header("Block Configuration")]
    public BlockConfigSO blockConfig;

    [Header("Color Configuration")]
    public ColorConfigSO colorConfig;

    public GameObject CreateBrick(Brick.BrickType type, Vector2 position, Transform parent)
    {
        var config = brickConfig.GetConfigForType(type);
        if (config == null)
        {
            Debug.LogError($"No configuration found for brick type: {type}");
            return null;
        }

        Vector3 worldPosition = new Vector3(position.x, position.y, 0) + config.transform.offset;
        GameObject brick = Instantiate(config.prefab, worldPosition, Quaternion.Euler(config.transform.rotation), parent);

        Brick brickComponent = brick.GetComponent<Brick>() ?? brick.AddComponent<Brick>();
        brickComponent.type = type;

        return brick;
    }

    public GameObject CreateNewBrick(Brick.BrickType type, Vector2 position, Transform parent, float rotation = 0)
    {
        var config = brickConfig.GetConfigForType(type);
        if (config == null)
        {
            Debug.LogError($"No configuration found for brick type: {type}");
            return null;
        }

        Vector3 worldPosition = new Vector3(position.x, position.y, 0);
        GameObject brick = Instantiate(config.prefab, worldPosition, Quaternion.Euler(0, 0, rotation), parent);

        Brick brickComponent = brick.GetComponent<Brick>() ?? brick.AddComponent<Brick>();
        brickComponent.type = type;
        brickComponent.isNewGeneration = true;

        return brick;
    }

    public GameObject CreatePlane(Vector2 position, Transform parent) =>
        Instantiate(planePrefab, position, Quaternion.identity, parent);

    public GameObject CreateGate(ColorGateName name, ColorBlockRotate rotate, int colorId, Vector2 position, Transform parent)
    {
        var config = gateConfig.GetConfigForType(name, rotate);
        if (config == null)
        {
            Debug.LogError($"No configuration found for gate name: {name}, rotate: {rotate}");
            return null;
        }

        Vector3 worldPosition = new Vector3(position.x, position.y, 0) + config.transform.offset;
        GameObject gate = Instantiate(config.prefab, worldPosition, Quaternion.Euler(config.transform.rotation), parent);

        Gate gateComponent = gate.GetComponent<Gate>() ?? gate.AddComponent<Gate>();
        gateComponent.colorId = colorId;
        gateComponent.colorBlockRotate = rotate;
        gateComponent.SetColor(colorConfig);
        return gate;
    }

    public GameObject CreateBlock(BlockGroupName name, ColorBlockRotate rotate, BlockGroupMoveType moveType,int colorId, Vector2 position, Transform parent)
    {
        var config = blockConfig.GetConfigForType(name, rotate);
        if (config == null)
        {
            Debug.LogError($"No configuration found for block name: {name}, rotate: {rotate}");
            return null;
        }

        Vector3 worldPosition = new Vector3(position.x, position.y, 0) + config.transform.offset;
        GameObject block = Instantiate(config.prefab, worldPosition, Quaternion.Euler(config.transform.rotation), parent);
        
        Block blockComponent = block.GetComponent<Block>() ?? block.AddComponent<Block>();
        blockComponent.name = name;
        blockComponent.colorBlockRotate = rotate;
        blockComponent.colorId = colorId;
        blockComponent.moveType = moveType;
        blockComponent.SetArrow();
        blockComponent.SetColor(colorId, colorConfig);
        return block;
    }
}