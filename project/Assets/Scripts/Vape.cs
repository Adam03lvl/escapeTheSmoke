using UnityEngine;

namespace ETS
{
    [RequireComponent(typeof(MeshRenderer))]
    public class Vape : MonoBehaviour
    {
        private MeshRenderer _meshRenderer;
        private MaterialPropertyBlock _propBlock;

        // Internal float variables for the 4 color channels (cmyk)
        private float _cyanValue;
        private float _magentaValue;
        private float _yellowValue;
        private float _keyValue; //black

        [Header("Vape Color Channels (CMYK)")]
        // Modifying these values from any script automatically updates the 3rd material instantly
        public float CyanValue
        {
            get => _cyanValue;
            set
            {
                _cyanValue = Mathf.Clamp01(value); // Keeps math safely between 0.0 and 1.0
                UpdateVapeColor();
            }
        }

        public float MagentaValue
        {
            get => _magentaValue;
            set
            {
                _magentaValue = Mathf.Clamp01(value);
                UpdateVapeColor();
            }
        }

        public float YellowValue
        {
            get => _yellowValue;
            set
            {
                _yellowValue = Mathf.Clamp01(value);
                UpdateVapeColor();
            }
        }

        public float KeyValue
        {
            get => _keyValue;
            set
            {
                _keyValue = Mathf.Clamp01(value);
                UpdateVapeColor();
            }
        }

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _propBlock = new MaterialPropertyBlock();

            // Set an initial starting color based on default values
            UpdateVapeColor();
        }

        public void SetVapeColor(float cyan, float magenta, float yellow, float key)
        {
            CyanValue = cyan;
            MagentaValue = magenta;
            YellowValue = yellow;
            KeyValue = key;

            UpdateVapeColor();
        }

        private void UpdateVapeColor()
        {
            // Safety check: Make sure the mesh actually has a 3rd material slot (Index 2)
            if (_meshRenderer == null || _meshRenderer.sharedMaterials.Length <= 2)
                return;

            // Convert CMYK to RGB
            Color rgbColor = CMYKToRGB(_cyanValue, _magentaValue, _yellowValue, _keyValue);
            // Fetch the current property configuration explicitly for Element 2 (Index 2)
            _meshRenderer.GetPropertyBlock(_propBlock, 2);
            // Inject the color data into the property block without modifying the master asset file
            _propBlock.SetColor("_BaseColor", rgbColor);
            // Push the changes back to the graphics renderer for Element 2
            _meshRenderer.SetPropertyBlock(_propBlock, 2);
        }

        /// Converts CMYK (0-1 range) to RGB (0-1 range)
        private Color CMYKToRGB(float cyan, float magenta, float yellow, float key)
        {
            float r = (1f - cyan) * (1f - key);
            float g = (1f - magenta) * (1f - key);
            float b = (1f - yellow) * (1f - key);
            return new Color(r, g, b, 1f);
        }
    }
}
