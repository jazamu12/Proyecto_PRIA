using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera firstPersonCamera;   // Cámara en primera persona
    public Camera thirdPersonCamera;   // Cámara en tercera persona
    public Transform thirdPersonTarget; // Objetivo de la cámara en tercera persona (el jugador)
    public float thirdPersonDistance = 5f; // Distancia de la cámara en tercera persona
    public float thirdPersonHeight = 2f;   // Altura de la cámara en tercera persona

    private bool isThirdPerson = false;   // Indicador de si estamos en tercera persona

    void Start()
    {
        // Asegurarnos de que ambas cámaras estén asignadas y solo una esté activa al principio
        firstPersonCamera.enabled = true;
        thirdPersonCamera.enabled = false;
    }

    void Update()
    {
        // Cambiar entre vistas con la tecla "V"
        if (Input.GetKeyDown(KeyCode.V))
        {
            isThirdPerson = !isThirdPerson;
            ToggleCameras();
        }

        // Si estamos en tercera persona, actualizamos la posición de la cámara
        if (isThirdPerson)
        {
            UpdateThirdPersonCamera();
        }
    }

    void ToggleCameras()
    {
        if (isThirdPerson)
        {
            firstPersonCamera.enabled = false;
            thirdPersonCamera.enabled = true;
        }
        else
        {
            firstPersonCamera.enabled = true;
            thirdPersonCamera.enabled = false;
        }
    }

    void UpdateThirdPersonCamera()
    {
        // Actualizar la posición de la cámara en tercera persona
        Vector3 targetPosition = thirdPersonTarget.position - thirdPersonTarget.forward * thirdPersonDistance + Vector3.up * thirdPersonHeight;
        thirdPersonCamera.transform.position = Vector3.Lerp(thirdPersonCamera.transform.position, targetPosition, Time.deltaTime * 5f);
        thirdPersonCamera.transform.LookAt(thirdPersonTarget.position);
    }
}