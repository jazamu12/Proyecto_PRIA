using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerRigidbodyController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 6f;
    public float acceleration = 10f;

    [Header("Salto")]
    public float jumpForce = 5f;
    public float groundCheckDistance = 0.15f;
    public LayerMask groundMask;

    [Header("Física")]
    public float maxFallSpeed = -15f;

    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    private float inputX, inputZ;
    private bool jumpRequest;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        
        CharacterController cc = GetComponent<CharacterController>();
        if (cc is not null)
        {
            Debug.LogError("¡ELIMINA el Character Controller! No puede usarse con Rigidbody.");
            Destroy(cc);
        }
        
        rb.mass = 1f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    void Update()
    {
        inputX = Input.GetAxis("Horizontal");
        inputZ = Input.GetAxis("Vertical");

        // Sólo registrar la petición de salto en Update (sin chequear isGrounded aquí)
        if (Input.GetButtonDown("Jump"))
            jumpRequest = true;
    }

    void FixedUpdate()
    {
        // Actualizar estado de suelo usando un método más robusto
        isGrounded = CheckGround();

        Vector3 moveDirection = CalculateMoveDirection();
        ApplyMovement(moveDirection);

        // Limitar velocidad de caída (compatibilidad: usa linearVelocity si tu Unity lo soporta)
        Vector3 vel = rb.linearVelocity; // si tu Unity no tiene linearVelocity, cámbialo por rb.velocity
        if (vel.y < maxFallSpeed)
        {
            vel.y = maxFallSpeed;
            rb.linearVelocity = vel;
        }

        // Procesar salto: sólo si se pidió salto y estamos en el suelo ahora
        if (jumpRequest && isGrounded)
        {
            Jump();
        }
        // Resetear petición cada FixedUpdate (evita saltos repetidos)
        jumpRequest = false;
    }

    Vector3 CalculateMoveDirection()
    {
        if (Mathf.Abs(inputX) < 0.01f && Mathf.Abs(inputZ) < 0.01f)
            return Vector3.zero;

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();
        
        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();
        
        return (forward * inputZ + right * inputX).normalized;
    }

    void ApplyMovement(Vector3 direction)
    {
        Vector3 targetVelocity = direction * moveSpeed;
        Vector3 currentVelocityXZ = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 velocityDifference = targetVelocity - currentVelocityXZ;
        Vector3 force = velocityDifference * acceleration;
        rb.AddForce(force, ForceMode.Force);

        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (horizontalVelocity.magnitude > moveSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);
        }
    }

    void Jump()
    {
        // Reiniciar componente vertical y aplicar impulso
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    bool CheckGround()
    {
        // Comprobación de suelo usando una esfera en la base del capsule collider (más robusto)
        Vector3 center = capsuleCollider.bounds.center;
        float radius = capsuleCollider.radius * 0.9f * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
        float halfHeight = capsuleCollider.bounds.extents.y - radius;
        Vector3 spherePos = center + Vector3.down * halfHeight;

        bool grounded = Physics.CheckSphere(spherePos, radius, groundMask, QueryTriggerInteraction.Ignore);
        return grounded;
    }

    void OnDrawGizmosSelected()
    {
        if (capsuleCollider is null)
            capsuleCollider = GetComponent<CapsuleCollider>();
        
        if (capsuleCollider is not null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Vector3 center = capsuleCollider.bounds.center;
            float radius = capsuleCollider.radius * 0.9f * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
            float halfHeight = capsuleCollider.bounds.extents.y - radius;
            Vector3 spherePos = center + Vector3.down * halfHeight;
            Gizmos.DrawWireSphere(spherePos, radius);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (rb.linearVelocity.magnitude > 15f)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * 15f;
            Debug.LogWarning("Colisión con velocidad alta, limitando...");
        }
    }
}
