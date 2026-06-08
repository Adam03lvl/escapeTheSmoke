using Oculus.Interaction;
using UnityEngine;

public class SubstanceWheel : MonoBehaviour
{
  private Grabbable grabbable;
  private SubstanceWheelTransformer transformer;
  private float PercentageToAngle(int percentage) => (percentage / 100f) * 360f;

  public bool IsSelected => grabbable.SelectingPointsCount > 0;

  private void Awake()
  {
    grabbable = GetComponent<Grabbable>();
    transformer = GetComponent<SubstanceWheelTransformer>();
    SetRotation(25);
  }

  public int GetPercentage()
  {
    float zRot = transform.rotation.eulerAngles.z;
    float normalized = (zRot / 360f) * 100f;

    if (normalized < 4f) return 0;

    int floored = Mathf.CeilToInt(normalized / 5f) * 5;
    return floored;
  }

  public void Constrain(int percentage)
  {
    transformer.maxAngle = PercentageToAngle(percentage);
  }

  public void SetRotation(int percentage)
  {
    float zRot = PercentageToAngle(percentage);
    zRot = Mathf.Clamp(zRot, 1, 359);
    transform.localRotation = Quaternion.Euler(0f, 0f, zRot);
  }
}
