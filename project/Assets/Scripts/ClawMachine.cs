using UnityEngine;

namespace ETS
{
    public class ClawMachine : MonoBehaviour
    {
        public MechanicalArm arm;

        public GameObject grabButton;
        public GameObject releaseButton;

        private bool isGrabbing = false;
        private GameObject item => arm.item;

        void Awake()
        {
            grabButton.SetActive(true);
            releaseButton.SetActive(false);
        }

        private void Update()
        {
            if (isGrabbing)
                item.transform.position = arm.transform.position;
        }

        public void Grab()
        {
            if (!arm.canGrab)
                return;

            isGrabbing = true;

            Rigidbody rb = item.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true; // <--- Forces physics to ignore manual updates
                rb.useGravity = false;
                rb.linearVelocity = Vector3.zero; // Clear out previous energy
                rb.angularVelocity = Vector3.zero;
            }
            grabButton.SetActive(false);
            releaseButton.SetActive(true);
        }

        public void Release()
        {
            if (!isGrabbing)
                return;

            isGrabbing = false;

            Rigidbody rb = item.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false; // <--- Returns control back to physics simulation
                rb.useGravity = true;
                rb.linearVelocity = Vector3.zero; // Ensures it drops perfectly straight down
                rb.angularVelocity = Vector3.zero;
            }
            releaseButton.SetActive(false);
            grabButton.SetActive(true);
            arm.item = null;
            arm.canGrab = false;
        }
    }
}
