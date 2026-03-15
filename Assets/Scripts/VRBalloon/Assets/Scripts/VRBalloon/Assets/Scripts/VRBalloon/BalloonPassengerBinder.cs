using UnityEngine;

namespace VRBalloon
{
    /// <summary>
    /// Привязывает XR Origin к корзине шара, когда игрок внутри.
    /// Это позволяет стабильно ходить по платформе во время движения шара.
    /// </summary>
    public class BalloonPassengerBinder : MonoBehaviour
    {
        [SerializeField] private Transform balloonRoot;
        [SerializeField] private string xrOriginTag = "XROrigin";

        private void Reset()
        {
            balloonRoot = transform.root;
        }

        private void Awake()
        {
            if (balloonRoot == null)
            {
                balloonRoot = transform.root;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(xrOriginTag))
            {
                return;
            }

            other.transform.SetParent(balloonRoot, true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag(xrOriginTag))
            {
                return;
            }

            if (other.transform.parent == balloonRoot)
            {
                other.transform.SetParent(null, true);
            }
        }
    }
}