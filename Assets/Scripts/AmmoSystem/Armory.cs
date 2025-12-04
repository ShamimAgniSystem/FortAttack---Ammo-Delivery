using System;
using UnityEngine;

[DisallowMultipleComponent]
public class Armory : MonoBehaviour
{
    [SerializeField]
    private float collectRadius = 2f;
    [SerializeField]
    private float collectionDuration = 2f;
    public float CollectionDuration => collectionDuration;

    [SerializeField, Range(1, 100)]
    private int maxCarry = 5;
    public int MaxCarry => maxCarry;

    private int currentCarry = 0;
    public int CurrentCarry => currentCarry;

    private Player player;
    private float collectTimer = 0f;
    public float CollectTimer => collectTimer;
    private bool isPlayerInRange = false;
    private bool isCollecting = false;
    public bool IsCollecting => isCollecting;


    private void Awake()
    {
        player = GameManager.Instance.Player;
    }

    public void CollectAmmo()
    {
        currentCarry = maxCarry;
    }

    public void TakeAmmo(int amount)
    {
        if (amount < 0)
            return;

        if (amount >= currentCarry)
        {
            currentCarry = 0;
            return;
        }

        currentCarry -= amount;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            currentCarry = 0;
        }
        CheckForPlayer();

        if (!isCollecting)
            return;

        if (collectTimer > 0)
            collectTimer -= Time.deltaTime;
        
        if (collectTimer < 0)
        {
            CollectAmmo();
        }
    }

    private void CheckForPlayer()
    {
        isPlayerInRange = Vector3.Distance(transform.position, player.transform.position) <= collectRadius;

        if(isCollecting && !isPlayerInRange)
        {
            isCollecting = false;
            return;
        }

        if(currentCarry >= maxCarry)
        {
            isCollecting = false;
            return;
        }

        // Only start collecting if not already collecting
        if (!isCollecting && isPlayerInRange)
        {
            collectTimer = collectionDuration;
            isCollecting = true;
            Debug.Log("Collection Started.");
        }

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, collectRadius);
    }
}