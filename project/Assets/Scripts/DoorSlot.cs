using UnityEngine;
using UnityEngine.Events;

namespace ETS
{
    public class DoorSlot : BaseSlot
    {
        [Header("Color changing")]
        public GameObject[] modelParts;

        [Header("Door Slot Settings")]
        [Tooltip("The correct CMYK color required for this specific slot.")]
        [SerializeField]
        private float correctCyan;

        [SerializeField]
        private float correctMagenta;

        [SerializeField]
        private float correctYellow;

        [SerializeField]
        private float correctKey;

        public float tolerance = 0.07f;

        [Header("Snap Events")]
        [Tooltip("Functions or events to trigger when a vape is snapped into place")]
        public UnityEvent onSnapVape;

        [Tooltip("Direction and power to launch the vape when ejected.")]
        [SerializeField]
        private Vector3 ejectForceDirection = new Vector3(0f, 1f, -1f);

        [SerializeField]
        private float ejectForceStrength = 5f;
        private DoorManager _manager;

        [Tooltip("Time in seconds the slot ignores new objects after an ejection.")]
        [SerializeField]
        private float ejectCooldown = 1.5f;

        private float _cooldownTimer = 0f; // Track remaining cooldown time

        private void Start()
        {
            _manager = GetComponentInParent<DoorManager>();
            if (_manager == null)
            {
                Debug.LogError(
                    $"DoorSlot on {gameObject.name} requires a DoorManager component in its parent hierarchy!"
                );
            }

            if (modelParts.Length > 0)
            {
                foreach (var item in modelParts)
                {
                    MeshRenderer meshRenderer = item.GetComponent<MeshRenderer>();
                    if (meshRenderer == null)
                        continue;

                    Color newColor = CMYKToRGB(
                        correctCyan,
                        correctMagenta,
                        correctYellow,
                        correctKey
                    );

                    // Enable emission on the shared material once
                    meshRenderer.sharedMaterial.EnableKeyword("_EMISSION");

                    // Use a property block just like Vape does
                    MaterialPropertyBlock propBlock = new MaterialPropertyBlock();
                    meshRenderer.GetPropertyBlock(propBlock);
                    propBlock.SetColor("_BaseColor", newColor);
                    propBlock.SetColor("_EmissionColor", newColor * 1.5f);
                    meshRenderer.SetPropertyBlock(propBlock);
                }
            }
        }

        private void Update()
        {
            // Optimized cooldown tracking
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer < 0f)
                    _cooldownTimer = 0f;
            }
        }

        /// Converts CMYK (0-1 range) to RGB (0-1 range)
        private Color CMYKToRGB(float cyan, float magenta, float yellow, float key)
        {
            float r = (1f - cyan) * (1f - key);
            float g = (1f - magenta) * (1f - key);
            float b = (1f - yellow) * (1f - key);
            return new Color(r, g, b, 1f);
        }

        protected override void OnTriggerStay(Collider other)
        {
            if (IsFull || _cooldownTimer > 0)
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
            // Get the Vape component directly
            if (obj.TryGetComponent<Vape>(out var vape))
            {
                // Compare the vape's CMYK values directly to the correct values
                bool matches = CMYKMatches(
                    vape.CyanValue,
                    vape.MagentaValue,
                    vape.YellowValue,
                    vape.KeyValue,
                    correctCyan,
                    correctMagenta,
                    correctYellow,
                    correctKey,
                    tolerance
                );
                return matches;
            }
            Debug.LogWarning($"{obj.name} doesn't have a Vape component!");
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

            Quaternion localOffset = Quaternion.Euler(-90f, 0f, 0f);
            obj.transform.rotation = transform.rotation * localOffset;

            //unity event
            onSnapVape?.Invoke();

            if (_manager != null)
            {
                _manager.CheckAllSlots();
            }
        }

        [ContextMenu("Debug: Eject This Vape")]
        public void EjectVape()
        {
            if (!IsFull || CurrentObject == null)
            {
                return;
            }

            GameObject vapeToEject = CurrentObject;

            // Re-enable physics and apply physical launch force first before clearing the slot
            if (vapeToEject.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.isKinematic = false;

                // Transform local direction vector to world space relative to the slot orientation
                Vector3 worldForce = transform.TransformDirection(ejectForceDirection.normalized);

                rb.AddForce(worldForce * ejectForceStrength, ForceMode.Impulse);
            }

            ClearSlot(); // Clears base references cleanly AFTER force is applied

            _cooldownTimer = ejectCooldown;
        }

        private bool CMYKMatches(
            float c1,
            float m1,
            float y1,
            float k1,
            float c2,
            float m2,
            float y2,
            float k2,
            float threshold = 0.05f
        )
        {
            return Mathf.Abs(c1 - c2) < threshold
                && Mathf.Abs(m1 - m2) < threshold
                && Mathf.Abs(y1 - y2) < threshold
                && Mathf.Abs(k1 - k2) < threshold;
        }
    }
}
