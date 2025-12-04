using UnityEngine;
using System;
using UnityEngine.Pool;

public class Tower : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private int maxAmmo = 10;
    public int MaxAmmo => maxAmmo;
    [SerializeField] private float attackRange = 15f;
    [SerializeField] private float fireDelay = 1f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private Transform pivot;
    [SerializeField] private LayerMask enemyLayer;
    private int currentAmmo;
    public int CurrentAmmo => currentAmmo;

    [Header("Bullet System")]
    [SerializeField]
    private Armory armory;
    [SerializeField]
    private float collectRadius = 2f;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;

    [Header("Effects & Audio")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource gunAudio;

    private float fireCooldown = 0f;
    private Enemy currentTarget;
    private Quaternion targetRotation;
    private Player player;

    private bool isPlayerInRange = false;
    public Enemy CurrentTarget => currentTarget;

    private void Start()
    {
        currentAmmo = maxAmmo;
        player = GameManager.Instance.Player;
    }

    private void Update()
    {
        HandleAmmoRefill();
        if (currentTarget == null || !currentTarget.isAlive)
        {
            //When no target or target is dead or out of LOS, find a new target
            FindNearestEnemy();
            return;
        }
        else
        {
            CombatBehavior();
        }

        if (fireCooldown > 0f)
            fireCooldown -= Time.deltaTime;
    }


    private void CombatBehavior()
    {
        if(currentAmmo <= 0)
            return;

        RotateTowards();

        if (fireCooldown > 0f || HasLOS(currentTarget))
            return;

        currentAmmo--;
        fireCooldown = fireDelay;

        if (muzzleFlash)
            muzzleFlash.Play();

        if (gunAudio)
            gunAudio.Play();

        Vector3 direction = (currentTarget.transform.position - transform.position).normalized;
        direction.y = 0;
        Bullet bullet = Instantiate(bulletPrefab);
        bullet.gameObject.SetActive(false);
        bullet.transform.position = bulletSpawnPoint.position;
        bullet.transform.rotation = Quaternion.LookRotation(direction);
        bullet.gameObject.SetActive(true);
        bullet.Shoot();
    }

    private void RotateTowards()
    {
        Vector3 direction = (currentTarget.transform.position - transform.position).normalized;
        direction.y = 0;
        targetRotation = Quaternion.LookRotation(direction);
        pivot.rotation = Quaternion.Slerp(pivot.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    private void FindNearestEnemy()
    {
        if(currentTarget && currentTarget.isAlive)
            return;


        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange, enemyLayer);

        Enemy nearestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy == null || !enemy.isAlive || HasLOS(enemy))
                continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                nearestEnemy = enemy;
                closestDistance = distance;
            }
        }

        currentTarget = nearestEnemy;
    }


    //Has Line of Sight to target
    public bool HasLOS(Enemy enemy)
    {
        if (!enemy || !enemy.isAlive)
            return false;

        Vector3 direction = (enemy.transform.position - transform.position).normalized;
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, attackRange))
        {
            // Check if the hit object is the current target
            return hit.transform && hit.transform == enemy.transform;
        }

        // No valid target hit
        return false;
    }



    private void HandleAmmoRefill()
    {
        if(currentAmmo > maxAmmo/2)
            return;

        isPlayerInRange = Vector3.Distance(transform.position, player.transform.position) <= collectRadius;

        if(!isPlayerInRange)
            return;

        int ammoNeeded = maxAmmo - currentAmmo;
        int ammoAvailable = Mathf.Min(armory.CurrentCarry, ammoNeeded);
        armory.TakeAmmo(ammoAvailable);
        currentAmmo += ammoAvailable;
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, collectRadius);
    }
}
