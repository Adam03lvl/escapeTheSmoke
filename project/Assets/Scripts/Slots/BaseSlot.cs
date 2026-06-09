using Oculus.Interaction;
using UnityEngine;

namespace ETS
{
  public abstract class BaseSlot : MonoBehaviour
  {
    [Header("Base Slot Settings")]
    public Transform snapTransform;

    [SerializeField] private Color hint;
    [SerializeField] private Material hintMaterial;

    public bool IsFull { get; protected set; } = false;
    public bool IsCorrect { get; protected set; } = false;
    public GameObject CurrentObject { get; protected set; }
    public Rigidbody CurrentRb { get; protected set; }

    private void Awake()
    {
      hintMaterial = GetComponent<MeshRenderer>().material;
    }

    protected abstract bool CheckIfCorrect(GameObject obj);

    protected virtual void OnTriggerStay(Collider other)
    {
      if (IsFull)
        return;

      if (IsObjectHeld(other))
        SetHint(true);
      else
      {
        SetHint(false);
        SnapObject(other.gameObject);
      }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
      SetHint(false);
      if (other.gameObject == CurrentObject)
        ClearSlot();
    }

    protected virtual void SnapObject(GameObject obj)
    {
      CurrentObject = obj;
      CurrentRb = obj.GetComponent<Rigidbody>();

      Transform target = snapTransform != null ? snapTransform : transform;

      CurrentObject.transform.SetPositionAndRotation(
        target.position,
        target.rotation);

      Rigidbody objRb = obj.GetComponent<Rigidbody>();
      CurrentRb.linearVelocity = Vector3.zero;
      CurrentRb.angularVelocity = Vector3.zero;
      CurrentRb.freezeRotation = true;
      CurrentRb.useGravity = false;

      IsFull = true;
      IsCorrect = CheckIfCorrect(obj);
    }

    protected virtual void ClearSlot()
    {
      CurrentRb.linearVelocity = Vector3.zero;
      CurrentRb.angularVelocity = Vector3.zero;
      CurrentRb.freezeRotation = false;
      CurrentRb.useGravity = true;

      CurrentObject = null;
      CurrentRb = null;
      IsFull = false;
      IsCorrect = false;
      SetHint(false);
    }

    protected bool IsObjectHeld(Collider other)
    {
      Grabbable grabbable = other.GetComponent<Grabbable>();
      return grabbable != null && grabbable.SelectingPointsCount > 0;
    }

    protected void SetHint(bool on)
    {
      hint.a = on ? 0.5f : 0.0f;
      hintMaterial.SetColor("_BaseColor", hint);
    }
  }
}
