using Starter.Shooter;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public Camera playerCamera;
    public Transform firePoint;
    public GameObject projectilePrefab;
    public LayerMask hitMask;

    public float projectileSpeed = 20f;
    public float fireRate = 0.5f;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Fire();
        }
    }

    void Fire()
    {
        Vector3 shootDirection = playerCamera.transform.forward;
        RaycastHit hitInfo;

        // Hitscan: aplica daño
        if (Physics.Raycast(playerCamera.transform.position, shootDirection, out hitInfo, 200f, hitMask))
        {
            Player targetPlayer = hitInfo.collider.GetComponentInParent<Player>();
            if (targetPlayer != null)
            {
                // No daño a ti mismo ni a tu equipo
                Player shooterPlayer = GetComponent<Player>();
                if (targetPlayer != shooterPlayer && targetPlayer.Team != shooterPlayer.Team)
                {
                    targetPlayer.Health.TakeHit(1, true);
                }
            }
        }

        // Proyectil visual
        if (projectilePrefab != null)
        {
            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Projectile projScript = proj.GetComponent<Projectile>();
            if (projScript != null)
                projScript.Launch(shootDirection); // solo movimiento visual
        }
    }
}