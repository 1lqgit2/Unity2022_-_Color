using UnityEngine;

namespace ColorBlockOut.ScriptableObjects
{
    [CreateAssetMenu(fileName = "GateConfig", menuName = "ColorBlockOut/Gate Config")]
    public class GateConfigSO : ScriptableObject
    {
        [System.Serializable]
        public struct GateTransformConfig
        {
            public Vector3 rotation;
            public Vector3 offset;
        }

        [System.Serializable]
        public class GatePrefabConfig
        {
            public ColorGateName name;
            public ColorBlockRotate rotate;
            public GameObject prefab;
            public GateTransformConfig transform;
        }

        public GatePrefabConfig[] gateConfigs;

        public GatePrefabConfig GetConfigForType(ColorGateName name, ColorBlockRotate rotate)
        {
            foreach (var config in gateConfigs)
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