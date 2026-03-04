using TMPro;
using UnityEngine;

public class MechanicalArm : MonoBehaviour
{
  public float speed;

  public Transform handleR;
  public Transform handleL;
  public TextMeshProUGUI debug;

  public GameObject selectorBox;
  public Color hint;

  private Vector3 movement = Vector3.zero;

  void Update()
  {
    float angleRz = -GetSignedAngle(handleR.rotation.eulerAngles.z);
    float angleRx = GetSignedAngle(handleR.rotation.eulerAngles.x);
    float angleLz = -GetSignedAngle(handleL.rotation.eulerAngles.z);

    movement = new Vector3(angleRz, angleLz, angleRx) * 0.01f;
    debug.text = $"Rotation: {handleR.rotation.eulerAngles}\nMovement: {movement.ToString()}";

    transform.position += movement * speed * Time.deltaTime;
  }

  private float GetSignedAngle(float angle)
  {
    float deadzoned = (angle > 180) ? angle - 360 : angle;

    if (Mathf.Abs(deadzoned) <= 10f)
      return 0;
    return deadzoned;
  }

  private void OnTriggerEnter(Collider other)
  {
    hint.a = .5f;
    selectorBox.GetComponent<MeshRenderer>().material.color = hint;
  }

  private void OnTriggerStay(Collider other)
  {
    if (XRInput.Instance.GetLeftTrigger() || XRInput.Instance.GetRightTrigger())
    {
      hint.a = 0f;
      selectorBox.GetComponent<MeshRenderer>().material.color = hint;
      other.attachedRigidbody.useGravity = false;
      other.transform.position = selectorBox.transform.position + Vector3.down * .1f;
    }
    else
    {
      hint.a = 0.5f;
      selectorBox.GetComponent<MeshRenderer>().material.color = hint;
      other.attachedRigidbody.useGravity = true;
    }
  }

  private void OnTriggerExit(Collider other)
  {
    hint.a = 0f;
    selectorBox.GetComponent<MeshRenderer>().material.color = hint;
  }
}
