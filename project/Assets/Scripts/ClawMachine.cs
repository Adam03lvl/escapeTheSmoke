using UnityEngine;

namespace ETS
{
  public class ClawMachine : MonoBehaviour
  {
    public MechanicalArm arm;

    public GameObject grabButton;
    public GameObject releaseButton;

    private bool isGrabbing = false;
    private GameObject item => arm.item;

    void Awake()
    {
      grabButton.SetActive(true);
      releaseButton.SetActive(false);
    }

    private void Update()
    {
      if (isGrabbing)
        item.transform.position = arm.transform.position;
    }

    public void Grab()
    {
      if (!arm.canGrab)
        return;

      isGrabbing = true;

      item.GetComponent<Rigidbody>().useGravity = false;
      grabButton.SetActive(false);
      releaseButton.SetActive(true);
    }

    public void Release()
    {
      if (!isGrabbing)
        return;

      isGrabbing = false;

      item.GetComponent<Rigidbody>().useGravity = true;
      releaseButton.SetActive(false);
      grabButton.SetActive(true);
    }
  }
}
