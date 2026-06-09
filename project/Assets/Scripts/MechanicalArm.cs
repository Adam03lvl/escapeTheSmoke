using UnityEngine;

namespace ETS
{
  public class MechanicalArm : MonoBehaviour
  {
    public Transform handleR;
    public Transform handleL;
    public GameObject selectorBox;
    public Color hint;

    public float speed;
    private Material hintMaterial;
    private Vector3 movement = Vector3.zero;

    public GameObject item { get; private set; }
    public bool CanGrab { get; private set; } = false;
    private float GetSignedAngle(float angle) => (angle > 180) ? angle - 360 : angle;

    private void Start()
    {
      hintMaterial = selectorBox.GetComponent<MeshRenderer>().material;
    }

    void Update()
    {
      float angleRz = GetSignedAngle(handleR.rotation.eulerAngles.z);
      float angleRx = GetSignedAngle(handleR.rotation.eulerAngles.x);
      float angleLz = GetSignedAngle(handleL.rotation.eulerAngles.z);

      movement = new Vector3(-angleRz, -angleLz, angleRx) * 0.01f;
      transform.position += movement * speed * Time.deltaTime;

      transform.position = new Vector3(
          transform.position.x,
          transform.position.y,
          transform.position.z
      );
    }

    private void OnTriggerEnter(Collider other)
    {
      hint.a = 0.5f;
      hintMaterial.color = hint;
      CanGrab = true;
      item = other.gameObject;
    }

    private void OnTriggerExit(Collider other)
    {
      hint.a = 0f;
      hintMaterial.color = hint;
      CanGrab = false;
      item = null;
    }
  }
}
