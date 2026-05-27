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

            // 2. Evaluate if every single slot contains its matching color configuration
            bool allCorrect = true;
            foreach (var slot in doorSlots)
            {
                if (!slot.IsCorrect)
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
        }

        private void HandleSuccess()
        {
            Debug.Log("Puzzle Solved! All 3 vapes are matching.");
            onDoorUnlocked?.Invoke();
        }

        private void HandleFailure()
        {
            Debug.Log("Incorrect arrangement detected. Ejecting vapes!");

            foreach (var slot in doorSlots)
            {
                slot.EjectVape();
            }
        }
    }
}
