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

        void Awake()
        {
            grabButton.SetActive(true);
            releaseButton.SetActive(false);
        }

        private void Update()
        {
            if (isGrabbing)
            {
                item.transform.position = arm.transform.position - new Vector3(0, offset, 0);
                item.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            }
            else
            {
                item.GetComponent<Rigidbody>().isKinematic = false;
                item.GetComponent<Rigidbody>().useGravity = true;
            }
        }

        public void Grab()
        {
            if (!arm.canGrab)
                return;
            isGrabbing = true;
            Rigidbody rb = item.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            grabButton.SetActive(false);
            releaseButton.SetActive(true);

            // If player grabs the item while the claw holds it, call Release()
            if (item.TryGetComponent<Grabbable>(out var grabbable))
            {
                _grabbedGrabbable = grabbable;
                _grabbedGrabbable.WhenPointerEventRaised += OnItemPointerEvent;
            }
        }

        public void Release()
        {
            if (!isGrabbing)
                return;
            isGrabbing = false;
            Rigidbody rb = item.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            releaseButton.SetActive(false);
            grabButton.SetActive(true);
            arm.item = null;
            arm.canGrab = false;

            ClearGrabbable();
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
