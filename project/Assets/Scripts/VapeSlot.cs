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

        private void Awake()
        {
            material = GetComponent<MeshRenderer>().material;
            hintColor = material.color;
        }

        private void OnTriggerEnter(Collider other)
        {
            hintColor.a = .5f;
            material.SetColor("_BaseColor", hintColor);
        }

        private void OnTriggerExit(Collider other)
        {
            isFull = false;
            hintColor.a = 0f;
            material.SetColor("_BaseColor", hintColor);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!isFull && other.GetComponent<Grabbable>().SelectingPointsCount <= 0)
            {
                isFull = true;
                other.transform.position = transform.position;
                other.transform.rotation = transform.rotation;
                other.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                item = other.gameObject;
            }
        }
    }
}
