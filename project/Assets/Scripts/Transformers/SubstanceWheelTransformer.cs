using Oculus.Interaction;
using UnityEngine;

public class SubstanceWheelTransformer : MonoBehaviour, ITransformer
{
  private IGrabbable _grabbable;
  private Vector3 _rotationAxis;
  private Vector3 _previousHandsVector;

  [SerializeField, Optional]
  private Transform _pivotTransform = null;
  private Transform PivotTransform =>
      _pivotTransform != null ? _pivotTransform : _grabbable.Transform;


  public float maxAngle = 360f;

  public void EndTransform() { }

  public void Initialize(IGrabbable grabbable)
  {
    _grabbable = grabbable;
  }

  public void BeginTransform()
  {
    _rotationAxis = Vector3.forward;
    _previousHandsVector = GetProjectedHandsVectorOnPlane(_rotationAxis);
  }

  public void UpdateTransform()
  {
    Vector3 handsVector = GetProjectedHandsVectorOnPlane(_rotationAxis);
    float angleDelta = Vector3.SignedAngle(_previousHandsVector, handsVector, _rotationAxis);

    float currentAngle = PivotTransform.eulerAngles.z + angleDelta;
    if (currentAngle > 1 && currentAngle < maxAngle)
    {
      _grabbable.Transform.RotateAround(PivotTransform.position, Vector3.forward, angleDelta);
    }

    _previousHandsVector = handsVector;
  }

  private Vector3 GetProjectedHandsVectorOnPlane(Vector3 planeNormal)
  {
    Vector3[] grabPoints =
    {
      Vector3.ProjectOnPlane(_grabbable.GrabPoints[0].position, planeNormal),
      Vector3.ProjectOnPlane(_grabbable.GrabPoints[1].position, planeNormal),
    };

    return grabPoints[1] - grabPoints[0];
  }
}
