using Oculus.Interaction;
using UnityEngine;

namespace ETS
{
  public class InputSlot : MonoBehaviour
  {
    public Transform snapTransform;
    public int answer;
    public bool isCorrect { get; private set; } = false;
    public bool isFull { get; private set; } = false;

    private void OnTriggerStay(Collider other)
    {
      if (isFull)
        return;

      bool isGrabbed = other.GetComponent<Grabbable>().SelectingPointsCount > 0;
      if (!isGrabbed)
      {
        other.transform.position = snapTransform.position;
        other.transform.rotation = snapTransform.rotation;
        isFull = true;
        isCorrect = int.Parse(other.tag) == answer;
      }
    }

    private void OnTriggerExit(Collider other)
    {
      isFull = false;
      isCorrect = false;
    }
  }
}
