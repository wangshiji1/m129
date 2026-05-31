using UnityEngine;
using System.Collections;

namespace CyberpunkAction.Level
{
    public class LaserTrap : MonoBehaviour
    {
        [Header("激光设置")]
        public float laserLength = 5f;
        public float laserWidth = 0.2f;
        public int damagePerSecond = 30;
        public LayerMask playerLayer;
        public LayerMask obstacleLayer;
        public LayerMask collisionLayers;

        [Header("闪烁设置")]
        public bool isBlinking = true;
        public float onTime = 2f;
        public float offTime = 1f;

        [Header("组件")]
        public Transform laserStart;
        public Transform laserEnd;

        private LineRenderer lineRenderer;
        private bool isLaserActive = true;
        private float blinkTimer;
        private float actualLaserLength;

        private void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
            }

            collisionLayers = playerLayer | obstacleLayer;
            actualLaserLength = laserLength;
            SetupLineRenderer();
        }

        private void Start()
        {
            blinkTimer = onTime;
            UpdateLaserState();
        }

        private void SetupLineRenderer()
        {
            lineRenderer.startWidth = laserWidth;
            lineRenderer.endWidth = laserWidth;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startColor = Color.cyan;
            lineRenderer.endColor = Color.magenta;
        }

        private void Update()
        {
            if (isBlinking)
            {
                UpdateBlinking();
            }

            if (isLaserActive)
            {
                UpdateLaser();
                CheckPlayerCollision();
            }
        }

        private void UpdateBlinking()
        {
            blinkTimer -= Time.deltaTime;
            
            if (blinkTimer <= 0)
            {
                isLaserActive = !isLaserActive;
                blinkTimer = isLaserActive ? onTime : offTime;
                UpdateLaserState();
            }
        }

        private void UpdateLaserState()
        {
            lineRenderer.enabled = isLaserActive;
        }

        private void UpdateLaser()
        {
            Vector2 startPos = laserStart != null ? laserStart.position : transform.position;
            Vector2 direction = laserEnd != null 
                ? (laserEnd.position - laserStart.position).normalized
                : transform.right;

            float radius = laserWidth * 0.5f;
            RaycastHit2D hit = Physics2D.CircleCast(startPos, radius, direction, laserLength, obstacleLayer);

            Vector2 endPos;
            if (hit.collider != null)
            {
                endPos = hit.centroid;
                actualLaserLength = hit.distance;
            }
            else
            {
                endPos = startPos + direction * laserLength;
                actualLaserLength = laserLength;
            }

            lineRenderer.SetPosition(0, startPos);
            lineRenderer.SetPosition(1, endPos);
        }

        private void CheckPlayerCollision()
        {
            Vector2 startPos = laserStart != null ? laserStart.position : transform.position;
            Vector2 direction = laserEnd != null 
                ? (laserEnd.position - laserStart.position).normalized
                : transform.right;

            float radius = laserWidth * 0.5f;
            RaycastHit2D[] allHits = Physics2D.CircleCastAll(startPos, radius, direction, actualLaserLength, collisionLayers);

            float closestObstacleDistance = float.MaxValue;
            float playerHitDistance = float.MaxValue;
            bool playerHit = false;

            foreach (RaycastHit2D hit in allHits)
            {
                if (((1 << hit.collider.gameObject.layer) & obstacleLayer) != 0)
                {
                    if (hit.distance < closestObstacleDistance)
                    {
                        closestObstacleDistance = hit.distance;
                    }
                }
                else if (((1 << hit.collider.gameObject.layer) & playerLayer) != 0)
                {
                    if (hit.distance < playerHitDistance)
                    {
                        playerHitDistance = hit.distance;
                        playerHit = true;
                    }
                }
            }

            if (playerHit && playerHitDistance <= closestObstacleDistance)
            {
                RaycastHit2D playerRay = System.Array.Find(allHits, h => 
                    ((1 << h.collider.gameObject.layer) & playerLayer) != 0 && 
                    h.distance == playerHitDistance);

                if (playerRay.collider != null)
                {
                    Player.PlayerStats playerStats = playerRay.collider.GetComponent<Player.PlayerStats>();
                    if (playerStats != null)
                    {
                        playerStats.TakeDamage(Mathf.RoundToInt(damagePerSecond * Time.deltaTime));
                    }
                }
            }
        }

        public void SetLaserActive(bool active)
        {
            isLaserActive = active;
            UpdateLaserState();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Vector2 startPos = laserStart != null ? laserStart.position : transform.position;
            Vector2 endPos = laserEnd != null ? laserEnd.position : transform.position + transform.right * laserLength;
            Gizmos.DrawLine(startPos, endPos);
        }
    }
}
