using UnityEngine;

namespace ETS
{
  public class BreathingMachine : MonoBehaviour
  {
    public TubeSlot startSlot;
    public TubeSlot targetSlot;
    public MechanicalArm arm;
    public bool solved = false;

    public GameObject grabButton;
    public GameObject releaseButton;

    private GameObject tube => startSlot.tube;
    private bool isGrabbing = false;
    private float timer = 0;

    void Awake()
    {
      grabButton.SetActive(true);
      releaseButton.SetActive(false);
    }

    void Update()
    {
      if (solved)
        return;

      if (targetSlot.IsCorrect)
        solved = true;

      if (isGrabbing)
      {
        tube.transform.position = arm.transform.position;
        tube.transform.rotation = arm.transform.rotation;
      }
    }

    public void GrabTube()
    {
      if (!arm.canGrabTube || solved)
        return;

      startSlot.isDisabled = true;
      targetSlot.isDisabled = true;
      tube.GetComponent<Rigidbody>().useGravity = false;
      isGrabbing = true;

      grabButton.SetActive(false);
      releaseButton.SetActive(true);
    }

    public void releaseTube()
    {
      if (!isGrabbing || solved)
        return;

      startSlot.isDisabled = false;
      targetSlot.isDisabled = false;

      tube.GetComponent<Rigidbody>().useGravity = true;
      isGrabbing = false;

      releaseButton.SetActive(false);
      grabButton.SetActive(true);
    }
  }
}
