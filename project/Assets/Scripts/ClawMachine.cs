using Oculus.Interaction;
using UnityEngine;

namespace ETS
{
    public class ClawMachine : MonoBehaviour
    {
        public MechanicalArm arm;
        public GameObject grabButton;
        public GameObject releaseButton;
        public float offset = 0.1f;
        private bool isGrabbing = false;
        private GameObject item => arm.item;
        private Grabbable _grabbedGrabbable = null;

        private GameObject _grabbedItem = null;
        private Collider _itemCollider = null;

        void Awake()
        {
            grabButton.SetActive(true);
            releaseButton.SetActive(false);
        }

        private void Update()
        {
            if (isGrabbing && _grabbedItem != null)
            {
                _grabbedItem.transform.position =
                    arm.transform.position - new Vector3(0, offset, 0);
                _grabbedItem.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            }
        }

        public void Grab()
        {
            // arm.item check here prevents a null reference if the arm isn't touching anything
            if (!arm.canGrab || arm.item == null)
                return;

            isGrabbing = true;
            _grabbedItem = arm.item; // Lock down the reference before disabling physics

            // Disable collider so Oculus hand tracking ignores it completely
            _itemCollider = _grabbedItem.GetComponent<Collider>();
            if (_itemCollider != null)
            {
                _itemCollider.enabled = false;
            }

            Rigidbody rb = _grabbedItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            grabButton.SetActive(false);
            releaseButton.SetActive(true);

            if (_grabbedItem.TryGetComponent<Vape>(out var vape))
            {
                vape.AddExternalHold();
            }
        }

        public void Release()
        {
            if (!isGrabbing || _grabbedItem == null)
                return;

            isGrabbing = false;

            // Restore the collider so VR hands can pick it up again
            if (_itemCollider != null)
            {
                _itemCollider.enabled = true;
                _itemCollider = null;
            }

            if (_grabbedItem.TryGetComponent<Vape>(out var vape))
            {
                vape.RemoveExternalHold();
            }

            Rigidbody rb = _grabbedItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            releaseButton.SetActive(false);
            grabButton.SetActive(true);

            // Clean up our active hold reference
            _grabbedItem = null;

            // Clear the arm target safely
            arm.item = null;
            arm.canGrab = false;
        }

        private void OnItemPointerEvent(PointerEvent evt)
        {
            if (evt.Type != PointerEventType.Select)
                return;

            Release();
        }

        private void ClearGrabbable()
        {
            if (_grabbedGrabbable != null)
            {
                _grabbedGrabbable.WhenPointerEventRaised -= OnItemPointerEvent;
                _grabbedGrabbable = null;
            }
        }
    }
}
