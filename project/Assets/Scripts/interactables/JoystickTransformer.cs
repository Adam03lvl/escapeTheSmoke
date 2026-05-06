using Oculus.Interaction;
using UnityEngine;

namespace ETS.Interactables
{
  public class JoystickTransformer : MonoBehaviour, ITransformer
  {
    public bool IsForwardFixed = false;
    public Vector3 FixedForward = Vector3.forward;
    public float MaxAngleDeg = 45f;

    private IGrabbable _grabbable;
    private Vector3 _initPosition;

    public void Initialize(IGrabbable grabbable)
    {
      _grabbable = grabbable;
    }

    public void BeginTransform()
    {
      _initPosition = _grabbable.Transform.position;

      if (IsForwardFixed)
        _grabbable.Transform.rotation = Quaternion.LookRotation(FixedForward, Vector3.up);
    }

    public void UpdateTransform()
    {
      _grabbable.Transform.position = _initPosition;

      var grabPoints = _grabbable.GrabPoints;
      if (grabPoints == null || grabPoints.Count == 0) return;

      Vector3 dir = (grabPoints[0].position - _initPosition).normalized;
      if (dir == Vector3.zero) return;

      Vector3 clampedUp = ClampDirectionToCone(dir);

      if (IsForwardFixed)
      {
        _grabbable.Transform.rotation =
            Quaternion.LookRotation(FixedForward, clampedUp);
      }
      else
      {
        _grabbable.Transform.rotation *=
            Quaternion.FromToRotation(_grabbable.Transform.up, clampedUp);
      }
    }

    public void EndTransform()
    {
      _grabbable.Transform.position = _initPosition;
      _grabbable.Transform.rotation = IsForwardFixed
          ? Quaternion.Euler(0f, 90f, 0f)
          : Quaternion.Euler(0f, 0f, 0f);
    }

    private Vector3 ClampDirectionToCone(Vector3 direction)
    {
      float angle = Vector3.Angle(direction, Vector3.up);
      if (angle <= MaxAngleDeg) return direction;

      Vector3 axis = Vector3.Cross(Vector3.up, direction).normalized;
      return Quaternion.AngleAxis(MaxAngleDeg, axis) * Vector3.up;
    }
  }
}