using UnityEngine;

namespace ETS
{
    public abstract class BaseSlot : MonoBehaviour
    {
        [Header("Base Slot Settings")]
        [Tooltip("The exact position and orientation the object should snap to.")]
        public Transform snapTransform;

        public bool IsFull { get; protected set; } = false;
        public bool IsCorrect { get; protected set; } = false;
        protected GameObject CurrentObject { get; private set; }

        // Abstract method: Every child class MUST declare how it validates "correctness"
        protected abstract bool CheckIfCorrect(GameObject obj);

        protected virtual void OnTriggerStay(Collider other)
        {
            if (IsFull)
                return;

            // Handle checking grab state safely across frameworks
            if (IsObjectHeld(other))
                return;

            SnapObject(other.gameObject);
        }

        protected virtual void OnTriggerExit(Collider other)
        {
            if (other.gameObject == CurrentObject)
            {
                ClearSlot();
            }
        }

        protected virtual void SnapObject(GameObject obj)
        {
            CurrentObject = obj;

            // Fallback to slot transform if no specific snapTransform is assigned
            Transform target = snapTransform != null ? snapTransform : transform;

            obj.transform.position = target.position;
            obj.transform.rotation = target.rotation;

            IsFull = true;
            IsCorrect = CheckIfCorrect(obj);
        }

        protected virtual void ClearSlot()
        {
            CurrentObject = null;
            IsFull = false;
            IsCorrect = false;
        }

        // Helper helper method to check both Meta (Oculus) and standard XRI grab scripts
        protected bool IsObjectHeld(Collider other)
        {
            // Check Meta Interaction SDK
            var metaGrab = other.GetComponent<Oculus.Interaction.Grabbable>();
            if (metaGrab != null && metaGrab.SelectingPointsCount > 0)
                return true;

            // Check Unity XR Interaction Toolkit
            var xriGrab =
                other.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (xriGrab != null && xriGrab.isSelected)
                return true;

            return false;
        }
    }
}
