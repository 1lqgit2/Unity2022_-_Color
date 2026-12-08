using UnityEngine;

namespace ColorBlockOut.ScriptableObjects
{
    [CreateAssetMenu(fileName = "BlockConfig", menuName = "ColorBlockOut/Block Config")]
    public class BlockConfigSO : ScriptableObject
    {
        [System.Serializable]
        public struct BlockTransformConfig
        {
            public Vector3 rotation;
            public Vector3 offset;
        }

        [System.Serializable]
        public class BlockPrefabConfig
        {
            public BlockGroupName name;
            public ColorBlockRotate rotate;
            public GameObject prefab;
            public BlockTransformConfig transform;
        }

        public BlockPrefabConfig[] blockConfigs;

        public BlockPrefabConfig GetConfigForType(BlockGroupName name, ColorBlockRotate rotate)
        {
            foreach (var config in blockConfigs)
            {
                if (config.name == name && config.rotate == rotate)
                {
                    return config;
                }
            }
            return null;
        }
    }
} 