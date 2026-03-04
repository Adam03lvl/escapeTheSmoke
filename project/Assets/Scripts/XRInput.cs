using UnityEngine;
using UnityEngine.XR;

public class XRInput : MonoBehaviour
{
  public static XRInput Instance { get; private set; }

  private InputDevice _rightController;
  private InputDevice _leftController;

  private void Awake()
  {
    if (Instance != null && Instance != this)
    {
      Destroy(gameObject); // Remove entire duplicate GameObject
      return;
    }
    Instance = this;
    DontDestroyOnLoad(gameObject); // Persist across scenes

    // Initial device search
    FindControllers();

    // Listen for connection events
    InputDevices.deviceConnected += OnDeviceConnected;
    InputDevices.deviceDisconnected += OnDeviceDisconnected;
  }

  private void OnDestroy()
  {
    InputDevices.deviceConnected -= OnDeviceConnected;
    InputDevices.deviceDisconnected -= OnDeviceDisconnected;
  }

  private void FindControllers()
  {
    _rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    _leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
  }

  private void OnDeviceConnected(InputDevice device)
  {
    // Re-check controllers when any device connects (simplified)
    FindControllers();
  }

  private void OnDeviceDisconnected(InputDevice device)
  {
    // Optionally clear the reference if the disconnected device matches
    if (device == _rightController) _rightController = default;
    if (device == _leftController) _leftController = default;
  }

  public bool GetRightTrigger()
  {
    return _rightController.isValid
        && _rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed)
        && pressed;
  }

  public bool GetLeftTrigger()
  {
    return _leftController.isValid
        && _leftController.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed)
        && pressed;
  }
}
