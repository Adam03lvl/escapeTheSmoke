using UnityEngine;

public class LiquidController : MonoBehaviour
{
  [Range(0f, 1f)]
  public float fillAmount = 0.5f;

  MeshRenderer _renderer;
  Material _material;
  Vector3 _lastPos;
  Quaternion _lastRot;
  float _wobbleX, _wobbleZ;
  float _velX, _velZ;

  static readonly int BoundsMin = Shader.PropertyToID("_BoundsMin");
  static readonly int BoundsMax = Shader.PropertyToID("_BoundsMax");
  static readonly int Fill = Shader.PropertyToID("_FillAmount");

  void Awake()
  {
    _renderer = GetComponent<MeshRenderer>();

    _material = _renderer.material;
    _lastPos = transform.position;
    _lastRot = transform.rotation;
  }

  void Update()
  {
    UpdateBounds();
  }

  void UpdateBounds()
  {
    Bounds b = _renderer.bounds;
    _material.SetVector(BoundsMin, b.min);
    _material.SetVector(BoundsMax, b.max);
    _material.SetFloat(Fill, fillAmount);
  }
}