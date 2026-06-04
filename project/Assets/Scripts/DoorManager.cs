using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ETS
{
    public class DoorManager : MonoBehaviour
    {
        [Header("Slot Configuration")]
        [Tooltip("Assign the 3 door slots here.")]
        [SerializeField]
        private List<DoorSlot> doorSlots = new List<DoorSlot>(3);

        [Header("Success Events")]
        [Tooltip("Functions or events to trigger when all three vapes are correct.")]
        public UnityEvent onDoorUnlocked;

        [Header("Failure Events")]
        [Tooltip("Functions or events to trigger when the combination of vapes is incorrect.")]
        public UnityEvent onIncorrectVapes;

        [Header("Rotation Settings")]
        public float rotationDuration = 1f;
        public Vector3 openRotationAngle = new Vector3(0f, 90f, 0f);

        private bool _isRotating = false;
        private bool _isCheckingSlots = false;
        private Quaternion _startRotation;
        private Quaternion _targetRotation;

        private void Start()
        {
            // Set up the start and end angles relative to the door itself
            _startRotation = transform.localRotation;
            _targetRotation = _startRotation * Quaternion.Euler(openRotationAngle);
        }

        /// <summary>
        /// Checked automatically by individual slots when a vape snaps into place.
        /// </summary>
        public void CheckAllSlots()
        {
            // 1. Ensure all slots are physically occupied
            foreach (var slot in doorSlots)
            {
                if (slot == null || !slot.IsFull)
                    return; // Stop checking; someone is still holding or missing a vape
            }

            // wait if already running check
            if (_isCheckingSlots)
                return;

            // Start the delayed evaluation process
            StartCoroutine(EvaluateSlotsDelayedRoutine());
        }

        private IEnumerator EvaluateSlotsDelayedRoutine()
        {
            _isCheckingSlots = true;

            // Wait for exactly 1 second while vapes sit in the slots
            yield return new WaitForSeconds(1f);

            // 2. Evaluate if every single slot contains its matching color configuration
            bool allCorrect = true;
            foreach (var slot in doorSlots)
            {
                // Safety check in case a player managed to somehow rip an object out during the 1s delay
                if (slot == null || !slot.IsFull || !slot.IsCorrect)
                {
                    allCorrect = false;
                    break;
                }
            }

            // 3. Resolve State Outcome
            if (allCorrect)
            {
                HandleSuccess();
            }
            else
            {
                HandleFailure();
            }

            _isCheckingSlots = false;
        }

        private void HandleSuccess()
        {
            Debug.Log("Puzzle Solved! All 3 vapes are matching.");
            onDoorUnlocked?.Invoke();
            OpenDoor();
        }

        private void HandleFailure()
        {
            Debug.Log("Incorrect arrangement detected. Ejecting vapes!");
            onIncorrectVapes?.Invoke();

            foreach (var slot in doorSlots)
            {
                slot.EjectVape();
            }
        }

        public void OpenDoor()
        {
            foreach (DoorSlot slot in doorSlots)
            {
                slot.EjectVape();
            }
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
                transform.localRotation = Quaternion.Slerp(
                    _startRotation,
                    _targetRotation,
                    smoothT
                );
                yield return null;
            }

            // Ensure it snaps perfectly to the final angle
            transform.localRotation = _targetRotation;
            _isRotating = false;
        }
    }
}
