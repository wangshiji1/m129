using UnityEngine;
using CyberpunkAction.Core;

namespace CyberpunkAction.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerStats), typeof(PlayerCombat))]
    public class PlayerController : MonoBehaviour
    {
        [Header("移动设置")]
        public float moveSpeed = 8f;
        public float jumpForce = 16f;
        public float groundCheckDistance = 0.2f;
        public LayerMask groundLayer;

        [Header("闪避设置")]
        public float dodgeDistance = 5f;
        public float dodgeDuration = 0.2f;
        public float dodgeCooldown = 2f;

        [Header("组件引用")]
        public Transform groundCheck;
        public SpriteRenderer spriteRenderer;
        public Animator animator;

        private Rigidbody2D rb;
        private PlayerStats playerStats;
        private PlayerCombat playerCombat;

        private float horizontalInput;
        private bool isGrounded;
        private bool isDodging;
        private bool isFacingRight = true;
        private float dodgeTimer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            playerStats = GetComponent<PlayerStats>();
            playerCombat = GetComponent<PlayerCombat>();
        }

        private void Update()
        {
            if (GameManager.Instance.currentState != GameState.Playing) return;
            if (isDodging) return;

            GetInput();
            CheckGrounded();
            HandleJump();
            HandleSkills();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance.currentState != GameState.Playing) return;
            if (isDodging) return;

            Move();
        }

        private void GetInput()
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
        }

        private void CheckGrounded()
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckDistance, groundLayer);
        }

        private void Move()
        {
            rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);

            if (horizontalInput > 0 && !isFacingRight)
            {
                Flip();
            }
            else if (horizontalInput < 0 && isFacingRight)
            {
                Flip();
            }
        }

        private void HandleJump()
        {
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
        }

        private void HandleSkills()
        {
            if (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0))
            {
                playerCombat.UseMeleeAttack();
            }

            if (Input.GetKeyDown(KeyCode.K) || Input.GetMouseButtonDown(1))
            {
                playerCombat.UseRangedAttack();
            }

            if (Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.LeftShift))
            {
                PerformDodge();
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                playerCombat.UseUltimate();
            }
        }

        private void PerformDodge()
        {
            if (!playerStats.CanUseSkill(playerStats.dodgeSkill)) return;
            if (isDodging) return;

            playerStats.dodgeSkill.currentCooldown = playerStats.dodgeSkill.cooldown;
            playerStats.ConsumeEnergy(playerStats.dodgeSkill.energyCost);
            EventManager.TriggerEvent(EventNames.SkillUsed, "dodge");

            isDodging = true;
            dodgeTimer = dodgeDuration;

            Physics2D.IgnoreLayerCollision(gameObject.layer, LayerMask.NameToLayer("Enemy"), true);
            spriteRenderer.color = new Color(1f, 1f, 1f, 0.5f);

            Vector2 dodgeDirection = isFacingRight ? Vector2.right : Vector2.left;
            rb.velocity = new Vector2(dodgeDirection.x * dodgeDistance / dodgeDuration, 0);

            Invoke(nameof(EndDodge), dodgeDuration);
        }

        private void EndDodge()
        {
            isDodging = false;
            Physics2D.IgnoreLayerCollision(gameObject.layer, LayerMask.NameToLayer("Enemy"), false);
            spriteRenderer.color = Color.white;
        }

        private void Flip()
        {
            isFacingRight = !isFacingRight;
            transform.Rotate(0f, 180f, 0f);
        }

        private void UpdateAnimator()
        {
            if (animator == null) return;

            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetFloat("VerticalVelocity", rb.velocity.y);
            animator.SetBool("IsDodging", isDodging);
        }

        public bool IsFacingRight()
        {
            return isFacingRight;
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckDistance);
            }
        }
    }
}
