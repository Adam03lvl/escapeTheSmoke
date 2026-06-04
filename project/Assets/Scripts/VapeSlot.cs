using Oculus.Interaction;
using UnityEngine;

namespace ETS
{
    public class VapeSlot : MonoBehaviour
    {
        private Material material;
        private Color hintColor;
        public bool isFull = false;
        public GameObject item;
        public Vape Vape => item ? item.GetComponent<Vape>() : null;

        [SerializeField]
        private float ejectCooldown = 1.5f;
        private float _cooldownTimer = 0f;

        private GameObject _pendingVape = null;
        private Grabbable _pendingGrabbable = null;
        private Grabbable _snappedGrabbable = null; // track grab on snapped object

        private void Awake()
        {
            material = GetComponent<MeshRenderer>().material;
            hintColor = material.color;
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer < 0f)
                    _cooldownTimer = 0f;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            hintColor.a = .5f;
            material.SetColor("_BaseColor", hintColor);

            if (isFull || _cooldownTimer > 0f)
                return;
            if (!other.TryGetComponent<Vape>(out _))
                return;

            var grabbable = other.GetComponent<Grabbable>();

            if (grabbable == null || grabbable.SelectingPointsCount <= 0)
            {
                SnapObject(other.gameObject);
                return;
            }

            _pendingVape = other.gameObject;
            _pendingGrabbable = grabbable;
            _pendingGrabbable.WhenPointerEventRaised += OnPendingPointerEvent;
        }

        private void OnTriggerExit(Collider other)
        {
            if (isFull && other.gameObject == item)
                return;

            if (other.gameObject == _pendingVape)
                ClearPending();

            isFull = false;
            item = null;
            hintColor.a = 0f;
            material.SetColor("_BaseColor", hintColor);
            _cooldownTimer = ejectCooldown;
        }

        private void OnTriggerStay(Collider other)
        {
            if (isFull || _cooldownTimer > 0f)
                return;
            if (!other.TryGetComponent<Vape>(out _))
                return;

            var grabbable = other.GetComponent<Grabbable>();
            if (grabbable != null && grabbable.SelectingPointsCount > 0)
                return;

            SnapObject(other.gameObject);
        }

        private void OnPendingPointerEvent(PointerEvent evt)
        {
            if (evt.Type != PointerEventType.Unselect)
                return;

            if (_pendingVape != null && !isFull && _cooldownTimer <= 0f)
                SnapObject(_pendingVape);

            ClearPending();
        }

        private void OnSnappedPointerEvent(PointerEvent evt)
        {
            // Player grabbed the snapped vape — restore physics and free the slot
            if (evt.Type != PointerEventType.Select)
                return;

            if (item != null && item.TryGetComponent<Rigidbody>(out var rb))
                rb.isKinematic = false;

            isFull = false;
            item = null;
            _cooldownTimer = ejectCooldown;

            if (_snappedGrabbable != null)
            {
                _snappedGrabbable.WhenPointerEventRaised -= OnSnappedPointerEvent;
                _snappedGrabbable = null;
            }
        }

        private void SnapObject(GameObject obj)
        {
            obj.transform.position = transform.position;
            obj.transform.rotation = transform.rotation;

            if (obj.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.isKinematic = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Quaternion localOffset = Quaternion.Euler(-90f, 0f, 0f);
            obj.transform.rotation = transform.rotation * localOffset;

            isFull = true;
            item = obj;
            hintColor.a = 0f;
            material.SetColor("_BaseColor", hintColor);

            // Subscribe to detect when the player grabs it back out
            if (obj.TryGetComponent<Grabbable>(out var grabbable))
            {
                _snappedGrabbable = grabbable;
                _snappedGrabbable.WhenPointerEventRaised += OnSnappedPointerEvent;
            }
        }

        private void ClearPending()
        {
            if (_pendingGrabbable != null)
                _pendingGrabbable.WhenPointerEventRaised -= OnPendingPointerEvent;

            _pendingVape = null;
            _pendingGrabbable = null;
        }
    }
}
