using UnityEngine;

namespace ETS
{
  public class ExitDoor : MonoBehaviour
  {
    public GameObject wheelsParent;
    public float rotationDuration = 1f;

    private WheelSelection[] wheels;
    private Quaternion _startRotation;
    private Quaternion _targetRotation;
    private float _elapsedTime = 0f;
    private bool _isRotating = false;


    public bool isEnabled { get; private set; } = false;
    public bool solved { get; private set; } = false;

    void Awake()
    {
      wheels = wheelsParent.GetComponentsInChildren<WheelSelection>();
      wheelsParent.SetActive(false);

      _startRotation = transform.rotation;
      _targetRotation = Quaternion.Euler(0, 90f, 0);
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

      if (!_isRotating)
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
      _isRotating = true;
      _elapsedTime = 0f;
      StartCoroutine(RotateDoor());
    }

    private System.Collections.IEnumerator RotateDoor()
    {
      while (_elapsedTime < rotationDuration)
      {
        _elapsedTime += Time.deltaTime;
        float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_elapsedTime / rotationDuration));
        transform.rotation = Quaternion.Lerp(_startRotation, _targetRotation, t);
        yield return null;
      }

      transform.rotation = _targetRotation;
      _isRotating = false;
    }
  }
}
