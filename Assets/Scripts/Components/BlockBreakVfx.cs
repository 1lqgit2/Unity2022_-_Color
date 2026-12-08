using UnityEngine;
using ColorBlockOut.ScriptableObjects;
using DG.Tweening;

namespace ColorBlockOut.Components
{
    public class BlockBreakVfx : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particleSystem;
        [SerializeField] private ColorConfigSO colorConfig;
        [SerializeField] private float particleDuration = 1f;
        [SerializeField] private float particleSpeed = 2f;
        [SerializeField] private float particleSize = 0.2f;
        [SerializeField] private int particleCount = 20;

        private void Awake()
        {
            if (particleSystem == null)
            {
                particleSystem = GetComponent<ParticleSystem>();
            }

        }

        public void PlayBreakEffect(int colorId, Vector3 position, Vector2 direction)
        {
            if (particleSystem == null || colorConfig == null) return;

            // Get the color from the config
            var colorConfigData = colorConfig.GetConfigForColorId(colorId);
            if (colorConfigData == null) return;

            // Set the particle color
            var main = particleSystem.main;
            main.startColor = colorConfigData.material.color;

            // Position the effect
            transform.position = position;

            // Rotate the effect based on gate direction using localScale
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
           
           // Debug.Log("angle " + angle);
            
            // Set scale based on direction
            if (angle == 90.0f)
            {
                 transform.rotation = Quaternion.Euler(0, 0, 0);
                // Horizontal direction
                transform.localScale = new Vector3(1, -1, 1);
            }
            else if (angle == -90.0f)
            {
                // Vertical direction
                transform.rotation = Quaternion.Euler(0, 0, 180);
                transform.localScale = new Vector3(1, -1, 1);
            }
             else if (angle == 180.0f)
            {
                // Vertical direction
                transform.rotation = Quaternion.Euler(0, 0, 90);
                transform.localScale = new Vector3(1, -1, 1);
            }
               else if (angle == 0.0f)
            {
                // Vertical direction
                transform.rotation = Quaternion.Euler(0, 0, 270);
                transform.localScale = new Vector3(1, -1, 1);
            }

            // Play the effect
            particleSystem.Play();
        }
    }
} 