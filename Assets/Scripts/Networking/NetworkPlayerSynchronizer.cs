using UnityEngine;
using CyberpunkAction.Core;

namespace CyberpunkAction.Networking
{
    public class NetworkPlayerSynchronizer : MonoBehaviour
    {
        [Header("玩家标识")]
        public string playerId;
        public string playerName;
        public int teamId;
        public bool isLocalPlayer;

        [Header("同步设置")]
        public float positionLerpSpeed = 15f;
        public float rotationLerpSpeed = 15f;
        public float stateUpdateInterval = 0.1f;

        [Header("组件引用")]
        public SpriteRenderer spriteRenderer;
        public Animator animator;
        public Player.PlayerStats playerStats;
        public Player.PlayerCombat playerCombat;
        public Player.PlayerController playerController;

        private NetworkPlayer currentState;
        private NetworkPlayer targetState;
        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private float stateTimer;

        public string PlayerId => playerId;

        public void Initialize(NetworkPlayer playerData, bool isLocal)
        {
            playerId = playerData.playerId;
            playerName = playerData.playerName;
            teamId = playerData.teamId;
            isLocalPlayer = isLocal;
            currentState = playerData;
            targetState = playerData;
            transform.position = playerData.position;
            transform.rotation = playerData.rotation;
        }

        private void Update()
        {
            if (isLocalPlayer) return;

            UpdateNetworkTransform();
            UpdateNetworkState();
            UpdateVisuals();
        }

        public void UpdateState(NetworkPlayer newState)
        {
            if (newState == null) return;

            targetState = newState;
            targetPosition = newState.position;
            targetRotation = newState.rotation;
        }

        private void UpdateNetworkTransform()
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, positionLerpSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationLerpSpeed * Time.deltaTime);
        }

        private void UpdateNetworkState()
        {
            if (targetState == null || targetState.state == null) return;

            if (playerStats != null)
            {
                playerStats.currentHealth = targetState.state.health;
                playerStats.maxHealth = targetState.state.maxHealth;
                playerStats.currentEnergy = targetState.state.energy;
                playerStats.maxEnergy = targetState.state.maxEnergy;
            }

            if (animator != null)
            {
                animator.SetFloat("Speed", Mathf.Abs(targetState.state.horizontalInput));
                animator.SetBool("IsGrounded", targetState.state.isGrounded);
                animator.SetFloat("VerticalVelocity", targetState.state.verticalVelocity);
                animator.SetBool("IsDodging", targetState.state.isDodging);
                animator.SetBool("IsAttacking", targetState.state.isAttacking);
            }

            if (spriteRenderer != null)
            {
                if (targetState.state.horizontalInput > 0.1f)
                {
                    spriteRenderer.flipX = false;
                }
                else if (targetState.state.horizontalInput < -0.1f)
                {
                    spriteRenderer.flipX = true;
                }
            }

            currentState = targetState;
        }

        private void UpdateVisuals()
        {
            if (targetState == null) return;

            if (teamId == 1 && spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(spriteRenderer.color, new Color(0.7f, 0.7f, 1f), 0.1f);
            }
            else if (teamId == 2 && spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(spriteRenderer.color, new Color(1f, 0.7f, 0.7f), 0.1f);
            }

            if (targetState.state.isUltimateActive && spriteRenderer != null)
            {
                spriteRenderer.material.SetFloat("_Emission", 1f);
            }
            else if (spriteRenderer != null)
            {
                spriteRenderer.material.SetFloat("_Emission", 0f);
            }
        }

        public void PlaySkillAnimation(string skillType)
        {
            if (animator == null) return;

            switch (skillType)
            {
                case "melee":
                    animator.SetTrigger("MeleeAttack");
                    break;
                case "ranged":
                    animator.SetTrigger("RangedAttack");
                    break;
                case "dodge":
                    animator.SetTrigger("Dodge");
                    break;
                case "ultimate":
                    animator.SetTrigger("Ultimate");
                    break;
            }
        }

        public NetworkPlayer GetCurrentState()
        {
            return currentState;
        }
    }
}
