using UnityEngine;

namespace CyberpunkAction.Enemy
{
    public class LaserBeam : MonoBehaviour
    {
        [Header("设置")]
        public float maxLength = 20f;
        public float laserWidth = 0.5f;
        public LayerMask collisionLayer;
        public LayerMask playerLayer;

        private LineRenderer lineRenderer;
        private Vector2 direction;
        private int damage;
        private float duration;
        private float timer;
        private bool isActive = false;

        private void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
                lineRenderer.startWidth = laserWidth;
                lineRenderer.endWidth = laserWidth;
                lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                lineRenderer.startColor = Color.red;
                lineRenderer.endColor = Color.yellow;
            }
        }

        public void Initialize(Vector2 direction, int damage, float duration)
        {
            this.direction = direction.normalized;
            this.damage = damage;
            this.duration = duration;
            this.timer = duration;
            this.isActive = true;

            Destroy(gameObject, duration);
        }

        private void Update()
        {
            if (!isActive) return;

            UpdateLaser();
            CheckPlayerCollision();

            timer -= Time.deltaTime;
            float alpha = timer / duration;
            lineRenderer.startColor = new Color(1f, 0f, 0f, alpha);
            lineRenderer.endColor = new Color(1f, 1f, 0f, alpha);
        }

        private void UpdateLaser()
        {
            Vector2 startPosition = transform.position;
            RaycastHit2D hit = Physics2D.Raycast(startPosition, direction, maxLength, collisionLayer);

            Vector2 endPosition;
            if (hit.collider != null)
            {
                endPosition = hit.point;
            }
            else
            {
                endPosition = startPosition + direction * maxLength;
            }

            lineRenderer.SetPosition(0, startPosition);
            lineRenderer.SetPosition(1, endPosition);
        }

        private void CheckPlayerCollision()
        {
            Vector2 startPosition = transform.position;
            RaycastHit2D hit = Physics2D.Raycast(startPosition, direction, maxLength, playerLayer);

            if (hit.collider != null)
            {
                Player.PlayerStats playerStats = hit.collider.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(Mathf.RoundToInt(damage * Time.deltaTime));
                }
            }
        }
    }
}
