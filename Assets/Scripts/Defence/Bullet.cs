using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 50f;
    public int damage = 10;
    public float lifeTime = 3f;
    
    [Header("Effects")]
    public GameObject hitEffect;
    
    private Rigidbody rb;
    private bool hasHit = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        //Shoot();
    }

    public void Shoot()
    {
        Destroy(gameObject, lifeTime);
        rb.AddForce(transform.forward * speed, ForceMode.Impulse);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null && enemy.isAlive)
            {
                enemy.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }

    private void OnDestroy()
    {
        GameObject bullet = Instantiate(hitEffect, transform.position, Quaternion.identity);
        Destroy(bullet, 2f);
    }
}