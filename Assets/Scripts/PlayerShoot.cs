using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header ("Weapon Settings")]
    public GameObject bulletPrefab;

    public float fireRate = 0.5f;
    public float attackRange = 10f;

    private float fireTimer;

    void Update()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer >= fireRate)
        {
            Transform nearestEnemy =  FindNearestEnemy();
            if (nearestEnemy != null)
            {
                Shoot(nearestEnemy);
                fireTimer = 0f;
            }
        }
    }

    Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        Transform closestEnemy = null;
        float closestDistance = attackRange;

        foreach ( GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < closestDistance)
            {
                closestDistance = distanceToEnemy;
                closestEnemy = enemy.transform;
            }
        }

        return closestEnemy;
    }

    void Shoot(Transform target)
    {
        Vector2 direction = (target.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion bulletRotation = Quaternion.Euler(0,0, angle);
        Instantiate(bulletPrefab, transform.position, bulletRotation);
    }
}
