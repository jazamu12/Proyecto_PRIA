using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerRigidbodyController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 6f;

    [Header("Salto")]
    public float jumpForce = 5f;
    public float groundCheckDistance = 0.15f;
    public LayerMask groundMask;

    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    private float inputX, inputZ;
    private bool jumpRequest;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();
    
        rb.mass = 1f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    void Update()
    {
        inputX = Input.GetAxis("Horizontal");
        inputZ = Input.GetAxis("Vertical");

        if (Input.GetButtonDown("Jump"))
            jumpRequest = true;
    }

    void FixedUpdate()
    {
        bool isGrounded = CheckGround();

        Vector3 moveDirection = CalculateMoveDirection();

        Vector3 vel = rb.linearVelocity;
        Vector3 targetXZ = moveDirection * moveSpeed;
        
        vel.x = targetXZ.x;
        vel.z = targetXZ.z;
        
        if (jumpRequest && isGrounded)
        {
            vel.y = jumpForce;
        }

        rb.linearVelocity = vel;

        jumpRequest = false;
    }

    Vector3 CalculateMoveDirection()
    {
        if (Mathf.Abs(inputX) < 0.01f && Mathf.Abs(inputZ) < 0.01f)
            return Vector3.zero;

        Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 right = new Vector3(transform.right.x, 0f, transform.right.z).normalized;
        
        return (forward * inputZ + right * inputX).normalized;
    }

    bool CheckGround()
    {
        Vector3 center = capsuleCollider.bounds.center;
        float checkDistance = capsuleCollider.bounds.extents.y + groundCheckDistance;
        return Physics.Raycast(center, Vector3.down, checkDistance, groundMask, QueryTriggerInteraction.Ignore);
    }
}
