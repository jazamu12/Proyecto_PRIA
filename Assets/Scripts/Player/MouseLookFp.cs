using UnityEngine;

public class MouseLookFp : MonoBehaviour
{
    [Header("Sensibilidad")]
    public float mouseSensitivity = 2.0f;
    public float verticalClamp = 85f;

    [Header("Referencias")]
    public Transform playerBody;

    private float xRotation = 0f;
    private float yRotation = 0f;
    private Rigidbody playerRb;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Intentar encontrar el playerBody automáticamente
        if (playerBody is null)
        {
            // Primero intentar con el padre directo
            if (transform.parent is not null)
            {
                playerBody = transform.parent;
                Debug.Log($"PlayerBody encontrado (padre): {playerBody.name}");
            }
        }

        // Obtener el Rigidbody del player
        if (playerBody is not null)
        {
            playerRb = playerBody.GetComponent<Rigidbody>();
            
            if (playerRb is null)
            {
                Debug.LogError("¡No se encontró Rigidbody en el PlayerBody!");
            }
            else
            {
                Debug.Log($"Rigidbody encontrado correctamente en {playerBody.name}");
            }
            
            xRotation = 0f;
            yRotation = playerBody.eulerAngles.y;
        }
        else
        {
            Debug.LogError("¡PlayerBody es null! Asigna el Transform del Player en el Inspector.");
        }
    }

    void Update()
    {
        // Salir si presionas ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
            return;
        }

        if (playerBody is null || playerRb is null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotación vertical (cámara solamente - pitch)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotación horizontal (jugador completo - yaw)
        yRotation += mouseX;
    }

    void FixedUpdate()
    {
        if (playerRb == null && playerBody != null)
        {
            playerRb = playerBody.GetComponent<Rigidbody>();
            if (playerRb == null) return;
        }

        if (playerRb != null)
        {
            Quaternion targetRotation = Quaternion.Euler(0f, yRotation, 0f);
            playerRb.MoveRotation(targetRotation);
        }
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}