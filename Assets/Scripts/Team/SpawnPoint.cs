using UnityEngine;
using System.Collections.Generic;

namespace Starter.Shooter
{
    /// <summary>
    /// Representa un punto de spawn con sistema de ocupación
    /// </summary>
    public class SpawnPoint : MonoBehaviour
    {
        public Team Team;
        public float Radius = 1f;
        
        [Header("Spawn Occupation Settings")]
        [Tooltip("Tiempo que el spawn está bloqueado después de usarse")]
        public float CooldownTime = 2f;
        
        [Tooltip("Radio de verificación para detectar jugadores cercanos")]
        public float OccupationCheckRadius = 2f;
        
        // Estado del spawn
        private float _lastSpawnTime = -999f;
        private bool _isOccupied = false;

        /// <summary>
        /// Verifica si este spawn está disponible para usar
        /// </summary>
        public bool IsAvailable()
        {
            // Verificar cooldown
            if (Time.time - _lastSpawnTime < CooldownTime)
            {
                Debug.Log($"[SpawnPoint] {gameObject.name} en cooldown");
                return false;
            }

            // Verificar si hay jugadores cerca
            _isOccupied = CheckIfOccupied();
            
            if (_isOccupied)
            {
                Debug.Log($"[SpawnPoint] {gameObject.name} está ocupado");
            }
            
            return !_isOccupied;
        }

        /// <summary>
        /// Verifica si hay jugadores en el área del spawn
        /// </summary>
        private bool CheckIfOccupied()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, OccupationCheckRadius);
            
            foreach (var collider in colliders)
            {
                // Verificar si es un jugador
                Player player = collider.GetComponentInParent<Player>();
                if (player != null)
                {
                    Debug.Log($"[SpawnPoint] Jugador {player.Nickname} detectado cerca de {gameObject.name}");
                    return true;
                }
            }
            
            return false;
        }

        /// <summary>
        /// Marca este spawn como usado
        /// </summary>
        public void MarkAsUsed()
        {
            _lastSpawnTime = Time.time;
            Debug.Log($"[SpawnPoint] {gameObject.name} marcado como usado en {_lastSpawnTime}");
        }

        /// <summary>
        /// Obtiene una posición de spawn dentro del radio
        /// </summary>
        public Vector3 GetSpawnPosition()
        {
            Vector2 randomOffset = Random.insideUnitCircle * Radius;
            return transform.position + new Vector3(randomOffset.x, 0f, randomOffset.y);
        }

        private void OnDrawGizmos()
        {
            // Color base del equipo
            Gizmos.color = Team == Team.Red ? Color.red : Color.blue;
            Gizmos.DrawWireSphere(transform.position, Radius);
            
            // Dibujar radio de ocupación
            Gizmos.color = new Color(1f, 1f, 0f, 0.3f); // Amarillo transparente
            Gizmos.DrawWireSphere(transform.position, OccupationCheckRadius);
        }

        private void OnDrawGizmosSelected()
        {
            // Mostrar estado en el editor
            Gizmos.color = Team == Team.Red ? Color.red : Color.blue;
            Gizmos.DrawSphere(transform.position, 0.2f);
            
            // Radio de spawn
            Gizmos.color = new Color(
                Team == Team.Red ? 1f : 0f,
                0f,
                Team == Team.Blue ? 1f : 0f,
                0.5f
            );
            Gizmos.DrawWireSphere(transform.position, Radius);
            
            // Radio de verificación de ocupación
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, OccupationCheckRadius);
        }
    }
}