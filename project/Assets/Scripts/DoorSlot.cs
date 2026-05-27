using UnityEngine;

namespace ETS
{
    public class DoorSlot : BaseSlot
    {
        [Header("Door Slot Settings")]
        [Tooltip("The correct color required for this specific slot.")]
        public Color correctColor;

        [Tooltip("Direction and power to launch the vape when ejected.")]
        [SerializeField]
        private Vector3 ejectForceDirection = new Vector3(0f, 1f, -1f);

        [SerializeField]
        private float ejectForceStrength = 5f;

        private DoorManager _manager;

        private void Start()
        {
            _manager = GetComponentInParent<DoorManager>();
            if (_manager == null)
            {
                Debug.LogError(
                    $"DoorSlot on {gameObject.name} requires a DoorManager component in its parent hierarchy!"
                );
            }
        }

        protected override void OnTriggerStay(Collider other)
        {
            if (IsFull)
                return;

            // Check if it's a vape object
            if (!other.TryGetComponent<Vape>(out _))
                return;

            // Check if the vape is still being grabbed
            var grabbable = other.GetComponent<Oculus.Interaction.Grabbable>();
            if (grabbable != null && grabbable.SelectingPointsCount > 0)
                return; // Still being held, don't snap yet

            // If we get here, the vape is in the trigger and NOT being held
            SnapObject(other.gameObject);
        }

        protected override bool CheckIfCorrect(GameObject obj)
        {
            // get meshRenderer directly from the object that entered the slot
            if (obj.TryGetComponent<MeshRenderer>(out var renderer))
            {
                // check that this specific vape has a 3rd material slot just in case (vape prefab has 3 materials)
                if (renderer.sharedMaterials.Length > 2)
                {
                    // Create an empty property block instance to read instance-specific render states
                    MaterialPropertyBlock block = new MaterialPropertyBlock();
                    // Extract data specifically assigned to Element 2 (the 3rd slot)
                    renderer.GetPropertyBlock(block, 2);
                    // Read the real-time calculated color modified by your Vape properties on the fly
                    Color vapeColor = block.GetColor("_BaseColor"); // Use "_Color" if using legacy built-in shaders instead of URP
                    return ColorsMatch(vapeColor, correctColor);
                }
                else
                {
                    Debug.LogWarning(
                        $"{obj.name} entered the slot but doesn't have a 3rd material slot (Index 2)!"
                    );
                }
            }
            return false;
        }

        protected override void SnapObject(GameObject obj)
        {
            base.SnapObject(obj);
            // Turn off physics while snapped so it doesn't drift or glitch
            if (obj.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.isKinematic = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            // Tell the manager to check if all three slots are now full
            if (_manager != null)
            {
                _manager.CheckAllSlots();
            }
        }

        public void EjectVape()
        {
            if (!IsFull || CurrentObject == null)
                return;
            GameObject vapeToEject = CurrentObject;
            ClearSlot(); // Clears base references cleanly
            // Re-enable physics and apply physical launch force
            if (vapeToEject.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.isKinematic = false;
                // Transform local direction vector to world space relative to the slot orientation
                Vector3 worldForce = transform.TransformDirection(ejectForceDirection.normalized);
                rb.AddForce(worldForce * ejectForceStrength, ForceMode.Impulse);
            }
        }

        private bool ColorsMatch(Color c1, Color c2, float threshold = 0.05f)
        {
            return Mathf.Abs(c1.r - c2.r) < threshold
                && Mathf.Abs(c1.g - c2.g) < threshold
                && Mathf.Abs(c1.b - c2.b) < threshold;
        }
    }
}
