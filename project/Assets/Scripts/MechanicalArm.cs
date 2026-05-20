using UnityEngine;

public class MechanicalArm : MonoBehaviour
{
    public float speed;

    public Transform handleR;
    public Transform handleL;

    public GameObject selectorBox;
    public Color hint;

    public bool canGrabTube = false;
    public bool isGrabbingTube = false;

    private Vector3 movement = Vector3.zero;

    void Update()
    {
        float angleRz = -GetSignedAngle(handleR.rotation.eulerAngles.z);
        float angleRx = GetSignedAngle(handleR.rotation.eulerAngles.x);
        float angleLz = -GetSignedAngle(handleL.rotation.eulerAngles.z);

        movement = new Vector3(angleRz, angleLz, angleRx) * 0.01f;

        transform.position += movement * speed * Time.deltaTime;

        transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            transform.position.z
        );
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
        hint.a = 0.5f;
        selectorBox.GetComponent<MeshRenderer>().material.color = hint;
        other.attachedRigidbody.useGravity = false;
        canGrabTube = true;
    }

    private void OnTriggerExit(Collider other)
    {
        hint.a = 0f;
        selectorBox.GetComponent<MeshRenderer>().material.color = hint;
        canGrabTube = false;
    }
}
