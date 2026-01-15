using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public Camera playerCamera;       // Cámara del jugador
    public GameObject projectilePrefab; // Prefab del proyectil
    public Transform firePoint;       // El punto de disparo (por lo general, la cámara o una posición frente al jugador)
    public float fireRate = 0.5f;     // Tasa de disparo (en segundos)
    public float projectileSpeed = 20f; // Velocidad del proyectil

    private float nextFireTime = 0f;

    void Update()
    {
        // Detectar si se presiona el botón de disparo (por defecto "Fire1", que está configurado en "Ctrl" o el botón izquierdo del ratón)
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate; // Controlar la tasa de disparo
            Shoot();
        }
    }

    void Shoot()
    {
        // Si el prefab de proyectil no está asignado, salir
        if (!projectilePrefab || !playerCamera)
            return;

        // Crear el proyectil en el punto de disparo
        Vector3 shootDirection = playerCamera.transform.forward; // Dirección de disparo: hacia donde apunta la cámara
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // Llamar al método Launch del proyectil para darle dirección y velocidad
        Projectile projScript = projectile.GetComponent<Projectile>();
        if (projScript)
        {
            projScript.Launch(shootDirection);
        }
    }
}