using UnityEngine;

namespace Starter.Shooter
{
    /// <summary>
    /// Represents a spawning point in the environment.
    /// </summary>
    public class SpawnPoint : MonoBehaviour
    {
        public Team Team; // Este spawn pertenece a un equipo
        public float Radius = 1f;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Team == Team.Red ? Color.red : Color.blue;
            Gizmos.DrawWireSphere(transform.position, Radius);
        }
    }
}