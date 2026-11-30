using LightsPattern.Entities.Player;
using UnityEngine;

namespace LightsPattern.Entities.Pickup
{
    public sealed class Spark : MonoBehaviour
    {
        private bool _isCollected;

        private void Reset()
        {
            GetComponent<CircleCollider2D>().isTrigger = true;
        }

        private void OnEnable()
        {
            _isCollected = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isCollected)
            {
                return;
            }

            PickupHandler pickupHandler = other.GetComponentInParent<PickupHandler>();

            if (pickupHandler == null)
            {
                return;
            }

            _isCollected = true;

            if (!pickupHandler.TryCollectSpark(transform.position))
            {
                _isCollected = false;
                return;
            }

            gameObject.SetActive(false);
        }
    }
}