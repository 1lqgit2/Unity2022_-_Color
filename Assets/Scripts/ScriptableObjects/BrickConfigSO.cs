using UnityEngine;

namespace ColorBlockOut.ScriptableObjects
{
    [CreateAssetMenu(fileName = "BrickConfig", menuName = "ColorBlockOut/Brick Config")]
    public class BrickConfigSO : ScriptableObject
    {
        [System.Serializable]
        public struct BrickTransformConfig
        {
            public Vector3 rotation;
            public Vector3 offset;
        }

        [System.Serializable]
        public class BrickPrefabConfig
        {
            public Brick.BrickType type;
            public GameObject prefab;
            public BrickTransformConfig transform;
        }

        public BrickPrefabConfig[] brickConfigs;

        public BrickPrefabConfig GetConfigForType(Brick.BrickType type)
        {
            foreach (var config in brickConfigs)
            {
                if (config.type == type)
                {
                    return config;
                }
            }
            return null;
        }
    }
} 