using UnityEngine;

namespace ETS
{
    [RequireComponent(typeof(MeshRenderer))]
    public class Vape : MonoBehaviour
    {
        private MeshRenderer _meshRenderer;
        private MaterialPropertyBlock _propBlock;

        // Internal float variables for the 3 color channels
        private float _redValue;
        private float _greenValue;
        private float _blueValue;

        [Header("Vape Color Channels")]
        // Modifying these values from any script automatically updates the 3rd material instantly
        public float RedValue
        {
            get => _redValue;
            set
            {
                _redValue = Mathf.Clamp01(value); // Keeps math safely between 0.0 and 1.0
                UpdateVapeColor();
            }
        }

        public float GreenValue
        {
            get => _greenValue;
            set
            {
                _greenValue = Mathf.Clamp01(value);
                UpdateVapeColor();
            }
        }

        public float BlueValue
        {
            get => _blueValue;
            set
            {
                _blueValue = Mathf.Clamp01(value);
                UpdateVapeColor();
            }
        }

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _propBlock = new MaterialPropertyBlock();

            RedValue = 1f;
            GreenValue = 0f;
            BlueValue = 1f;

            // Set an initial starting color based on default values
            UpdateVapeColor();
        }

        private void UpdateVapeColor()
        {
            // Safety check: Make sure the mesh actually has a 3rd material slot (Index 2)
            if (_meshRenderer == null || _meshRenderer.sharedMaterials.Length <= 2)
                return;

            // 1. Combine the 3 independent values into a single RGBA Color structure
            Color newColor = new Color(_redValue, _greenValue, _blueValue, 1f);

            // 2. Fetch the current property configuration explicitly for Element 2 (Index 2)
            _meshRenderer.GetPropertyBlock(_propBlock, 2);

            // 3. Inject the color data into the property block without modifying the master asset file
            _propBlock.SetColor("_BaseColor", newColor); // Note: Change to "_Color" if using legacy standard shaders instead of URP

            // 4. Push the changes back to the graphics renderer for Element 2
            _meshRenderer.SetPropertyBlock(_propBlock, 2);
        }
    }
}
