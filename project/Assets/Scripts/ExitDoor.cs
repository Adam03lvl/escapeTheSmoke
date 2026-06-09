using System.Collections;
using UnityEngine;

namespace ETS
{
  public class ExitDoor : MonoBehaviour
  {
    public GameObject wheelsParent;
    public float rotationDuration = 1f;

    [SerializeField]
    private Vector3 openRotationAngle = new Vector3(0f, 90f, 0f);
    private Quaternion startRotation;
    private Quaternion targetRotation;

    private WheelSelection[] wheels;
    private bool isRotating = false;

    public bool isEnabled { get; private set; } = false;
    public bool solved { get; private set; } = false;

    void Awake()
    {
      wheels = wheelsParent.GetComponentsInChildren<WheelSelection>();
      wheelsParent.SetActive(false);

      startRotation = transform.localRotation;
      targetRotation = startRotation * Quaternion.Euler(openRotationAngle);
    }

    void Update()
    {
      if (!isEnabled || solved)
        return;

      foreach (WheelSelection wheel in wheels)
      {
        if (!wheel.IsCorrect)
          return;
      }

      if (!isRotating)
        OpenDoor();

      solved = true;
    }

    public void enable()
    {
      isEnabled = true;
      wheelsParent.SetActive(true);
    }

    private void OpenDoor()
    {
      isRotating = true;
      StartCoroutine(RotateDoor());
    }

    private IEnumerator RotateDoor()
    {
      float elapsedTime = 0f;

      while (elapsedTime < rotationDuration)
      {
        elapsedTime += Time.deltaTime;
        float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsedTime / rotationDuration));
        transform.rotation = Quaternion.Lerp(startRotation, targetRotation, t);
        yield return null;
      }

      transform.rotation = targetRotation;
      isRotating = false;
    }
  }
}
