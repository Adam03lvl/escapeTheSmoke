using System.Collections;
using UnityEngine;

public class SolveDoor : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationDuration = 1f;
    public Vector3 openRotationAngle = new Vector3(0f, 90f, 0f);

    private bool _isRotating = false;
    private Quaternion _startRotation;
    private Quaternion _targetRotation;

    private void Start()
    {
        // Set up the start and end angles relative to the door itself
        _startRotation = transform.localRotation;
        _targetRotation = _startRotation * Quaternion.Euler(openRotationAngle);

        OpenDoor();
    }

    public void OpenDoor()
    {
        if (!_isRotating)
        {
            StartCoroutine(RotateDoor());
        }
    }

    private IEnumerator RotateDoor()
    {
        _isRotating = true;
        float elapsedTime = 0f;

        while (elapsedTime < rotationDuration)
        {
            // Use unscaledDeltaTime so it doesn't freeze when the game is paused
            elapsedTime += Time.unscaledDeltaTime;

            float t = elapsedTime / rotationDuration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            transform.localRotation = Quaternion.Slerp(_startRotation, _targetRotation, smoothT);
            yield return null;
        }

        // Ensure it snaps perfectly to the final angle
        transform.localRotation = _targetRotation;
        _isRotating = false;
    }
}
