using UnityEngine;

namespace ETS
{
  [RequireComponent(typeof(MeshRenderer))]
  public class Vape : MonoBehaviour
  {
    private MeshRenderer _meshRenderer;
    private MaterialPropertyBlock _propBlock;

    private float _cyanValue;
    private float _magentaValue;
    private float _yellowValue;
    private float _keyValue;

    [Header("Vape Color Channels (CMYK)")]
    /*
     * Modifying these values from any script 
     * automatically updates the vape material instantly
     */
    public float CyanValue
    {
      get => _cyanValue;
      set
      {
        _cyanValue = Mathf.Clamp01(value);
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
      _meshRenderer.sharedMaterials[2].EnableKeyword("_EMISSION");
      _propBlock = new MaterialPropertyBlock();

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

    /* 
     * The third material (Index 2 in the mesh renderer) 
     * is the Center of the vape
     */
    private void UpdateVapeColor()
    {
      if (_meshRenderer == null || _meshRenderer.sharedMaterials.Length <= 2)
        return;

      Color rgbColor = CMYKToRGB(_cyanValue, _magentaValue, _yellowValue, _keyValue);

      _meshRenderer.GetPropertyBlock(_propBlock, 2);

      _propBlock.SetColor("_BaseColor", rgbColor);
      _propBlock.SetColor("_EmissionColor", rgbColor * 1.5f);

      _meshRenderer.SetPropertyBlock(_propBlock, 2);
    }

    private Color CMYKToRGB(float cyan, float magenta, float yellow, float key)
    {
      float r = (1f - cyan) * (1f - key);
      float g = (1f - magenta) * (1f - key);
      float b = (1f - yellow) * (1f - key);
      return new Color(r, g, b, 1f);
    }
  }
}
