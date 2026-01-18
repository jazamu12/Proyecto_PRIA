using UnityEngine;

namespace Starter.Shooter
{
    /// <summary>
    /// Componente para escaleras de mano verticales
    /// </summary>
    public class Ladder : MonoBehaviour
    {
        [Header("Ladder Settings")]
        [Tooltip("Velocidad de subida/bajada")]
        public float ClimbSpeed = 3f;
        
        [Tooltip("Posición donde el jugador se engancha (parte inferior)")]
        public Transform MountPoint;
        
        [Tooltip("Posición donde el jugador sale (parte superior)")]
        public Transform DismountPoint;
        
        [Tooltip("Dirección hacia adelante de la escalera")]
        public Vector3 ClimbDirection = Vector3.up;
        
        [Header("Detection")]
        [Tooltip("Distancia para detectar al jugador")]
        public float DetectionRadius = 1f;
        
        [Tooltip("Tecla para subir/bajar (por defecto W)")]
        public KeyCode InteractKey = KeyCode.W;

        private void OnDrawGizmos()
        {
            // Dibujar la escalera en el editor
            Gizmos.color = Color.yellow;
            
            Vector3 start = MountPoint != null ? MountPoint.position : transform.position;
            Vector3 end = DismountPoint != null ? DismountPoint.position : transform.position + Vector3.up * 5f;
            
            // Línea principal
            Gizmos.DrawLine(start, end);
            
            // Peldaños
            int steps = 8;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                Vector3 stepPos = Vector3.Lerp(start, end, t);
                Vector3 perpendicular = Vector3.Cross(ClimbDirection.normalized, Vector3.forward).normalized;
                if (perpendicular == Vector3.zero)
                    perpendicular = Vector3.Cross(ClimbDirection.normalized, Vector3.right).normalized;
                    
                Gizmos.DrawLine(stepPos - perpendicular * 0.3f, stepPos + perpendicular * 0.3f);
            }
            
            // Área de detección
            Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
            Gizmos.DrawWireSphere(start, DetectionRadius);
            
            // Punto de montaje y desmontaje
            Gizmos.color = Color.green;
            if (MountPoint != null)
                Gizmos.DrawSphere(MountPoint.position, 0.2f);
                
            Gizmos.color = Color.red;
            if (DismountPoint != null)
                Gizmos.DrawSphere(DismountPoint.position, 0.2f);
        }

        private void OnDrawGizmosSelected()
        {
            OnDrawGizmos();
        }

        // Método para verificar si el jugador puede usar esta escalera
        public bool IsPlayerInRange(Vector3 playerPosition)
        {
            Vector3 mountPos = MountPoint != null ? MountPoint.position : transform.position;
            return Vector3.Distance(playerPosition, mountPos) <= DetectionRadius;
        }

        // Obtener la posición de montaje
        public Vector3 GetMountPosition()
        {
            return MountPoint != null ? MountPoint.position : transform.position;
        }

        // Obtener la posición de desmontaje
        public Vector3 GetDismountPosition()
        {
            return DismountPoint != null ? DismountPoint.position : transform.position + Vector3.up * 5f;
        }

        // Validar en el editor
        private void OnValidate()
        {
            // Crear puntos de montaje si no existen
            if (MountPoint == null)
            {
                Transform mount = transform.Find("MountPoint");
                if (mount == null)
                {
                    GameObject mountObj = new GameObject("MountPoint");
                    mountObj.transform.SetParent(transform);
                    mountObj.transform.localPosition = Vector3.zero;
                    MountPoint = mountObj.transform;
                }
                else
                {
                    MountPoint = mount;
                }
            }

            if (DismountPoint == null)
            {
                Transform dismount = transform.Find("DismountPoint");
                if (dismount == null)
                {
                    GameObject dismountObj = new GameObject("DismountPoint");
                    dismountObj.transform.SetParent(transform);
                    dismountObj.transform.localPosition = Vector3.up * 5f;
                    DismountPoint = dismountObj.transform;
                }
                else
                {
                    DismountPoint = dismount;
                }
            }
        }
    }
}