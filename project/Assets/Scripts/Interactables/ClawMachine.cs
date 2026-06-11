using UnityEngine;

namespace ETS
{
  public class ClawMachine : MonoBehaviour
  {
    [SerializeField] private MechanicalArm arm;
    [SerializeField] private GameObject grabButton;
    [SerializeField] private GameObject releaseButton;
    [SerializeField] private bool rotate;

    private GameObject _grabbedItem = null;

    public float offset = 0.1f;
    private bool isGrabbing = false;

    void Awake()
    {
      grabButton.SetActive(true);
      releaseButton.SetActive(false);
    }

    private void Update()
    {
      if (isGrabbing)
        AttachItem();
    }

    public void Grab()
    {
      if (!arm.CanGrab)
        return;

      isGrabbing = true;
      _grabbedItem = arm.item;
      TogglePhysics(false);

      grabButton.SetActive(false);
      releaseButton.SetActive(true);
    }

    public void Release()
    {
      if (!isGrabbing)
        return;

      isGrabbing = false;
      TogglePhysics(true);
      _grabbedItem = null;

      releaseButton.SetActive(false);
      grabButton.SetActive(true);
    }

    private void TogglePhysics(bool on)
    {
      Rigidbody rb = _grabbedItem.GetComponent<Rigidbody>();
      if (rb != null)
      {
        rb.useGravity = on;
        rb.isKinematic = !on;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
      }

      Collider collider = _grabbedItem.GetComponent<Collider>();
      collider.enabled = on;
    }

    private void AttachItem() =>
      _grabbedItem.transform.SetPositionAndRotation(
            arm.transform.position - new Vector3(0, offset, 0),
            Quaternion.Euler(rotate ? -90f : 0f, 0f, 0f));
  }
}
