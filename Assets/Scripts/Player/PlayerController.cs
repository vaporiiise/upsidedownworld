using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;
    
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [Header("Attack Settings")] [SerializeField]
    public Transform attackPoint; 
    public float attackRange = 0.5f;
    
    public LayerMask boxLayer;
    private Rigidbody2D rb;
    private PlayerControls controls;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool isUpsideDown = false;
    private GravityManager _gravityManager;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controls = new PlayerControls();
        _gravityManager = GetComponent<GravityManager>();
        

        controls.Player.Jump.performed += ctx => Jump();
        controls.Player.Attack.performed += ctx => Attack();
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    private void Update()
    {
        moveInput = controls.Player.Move.ReadValue<Vector2>();
        CheckGround();
        //_gravityManager.FlipSpriteDirection();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }

    void Attack()
    {
        _gravityManager.FlipGravity();
        
        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, boxLayer);

        foreach (Collider2D obj in hitObjects)
        {
            IDamageable damageable = obj.GetComponent<IDamageable>();
            
            if (damageable != null)
            {
                damageable.Damage(1); 
            }
        }
    }

    private void Jump()
    {
        if (isGrounded)
        {
            float direction = isUpsideDown ? -1f : 1f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * direction);
        }
    }

    
    
    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}