using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float minimumTimeBetweenShots = 0.2f;
    [SerializeField] float maximumTimeBetweenShots = 3f;
    [SerializeField] float shotCounter;

    [SerializeField] GameObject projectilePrefab;

    void CountdownAndShoot()
    {
        shotCounter -= Time.deltaTime;

        if (shotCounter <= 0f)
        {
            EnemyFire();
            shotCounter = Random.Range(minimumTimeBetweenShots, maximumTimeBetweenShots);
        }
    }

    void EnemyFire()
    {
        GameObject projectile = Instantiate(projectilePrefab,transform.position,Quaternion.identity);

        projectile.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0f, -5f);
    }

    void Start()
    {
        shotCounter = Random.Range(minimumTimeBetweenShots, maximumTimeBetweenShots);
    }

    void Update()
    {
        CountdownAndShoot();
    }
}
