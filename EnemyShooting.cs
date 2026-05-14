using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public Transform player;
    public Transform shootPoint;
    public GameObject bulletPrefab;

    public float shootDistance = 20f;
    public float fireRate = 3f;

    float nextShot = 1f;

    void Update()
    {
        float d = Vector3.Distance(transform.position, player.position);

        if (d <= shootDistance)
        {
            transform.LookAt(player);

            if (Time.time >= nextShot)
            {
                Shoot();
                nextShot = Time.time + fireRate;
            }
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
    }
}
