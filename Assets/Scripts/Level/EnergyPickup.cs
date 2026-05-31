using UnityEngine;
using CyberpunkAction.Core;

namespace CyberpunkAction.Level
{
    public class EnergyPickup : MonoBehaviour
    {
        [Header("补给设置")]
        public PickupType pickupType;
        public int amount = 25;
        public float bobHeight = 0.3f;
        public float bobSpeed = 2f;
        public float rotationSpeed = 50f;

        [Header("特效")]
        public GameObject collectEffect;
        public AudioClip collectSound;

        private Vector3 startPosition;

        private enum PickupType
        {
            Health,
            Energy,
            Credits
        }

        private void Start()
        {
            startPosition = transform.position;
        }

        private void Update()
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Player.PlayerStats playerStats = other.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    CollectPickup(playerStats);
                }
            }
        }

        private void CollectPickup(Player.PlayerStats playerStats)
        {
            switch (pickupType)
            {
                case PickupType.Health:
                    playerStats.Heal(amount);
                    break;
                case PickupType.Energy:
                    playerStats.RestoreEnergy(amount);
                    break;
                case PickupType.Credits:
                    playerStats.AddCredits(amount);
                    break;
            }

            EventManager.TriggerEvent(EventNames.ItemCollected, pickupType.ToString());

            if (collectEffect != null)
            {
                Instantiate(collectEffect, transform.position, Quaternion.identity);
            }

            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }

            Destroy(gameObject);
        }
    }
}
