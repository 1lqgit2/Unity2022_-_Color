using UnityEngine;

namespace ColorBlockOut.ScriptableObjects
{
    [CreateAssetMenu(fileName = "ColorConfig", menuName = "ColorBlockOut/Color Config")]
    public class ColorConfigSO : ScriptableObject
    {
        [System.Serializable]
        public class ColorConfig
        {
            public int colorId;
            public Material material;
            public Material shadowMaterial;
        }

        public ColorConfig[] colorConfigs;

        public ColorConfig GetConfigForColorId(int colorId)
        {
            foreach (var config in colorConfigs)
            {
                if (config.colorId == colorId)
                {
                    return config;
                }
            }
            return null;
        }

        public Material GetMaterialForColorId(int colorId)
        {
            var config = GetConfigForColorId(colorId);
            return config?.material;
        }

        public Material GetShadowMaterialForColorId(int colorId)
        {
            var config = GetConfigForColorId(colorId);
            return config?.shadowMaterial;
        }
    }
} 