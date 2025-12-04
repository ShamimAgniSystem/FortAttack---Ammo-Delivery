using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private Animator m_Animator;
    public Animator Animator => m_Animator;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Physics Settings")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private float stickToGroundForce = 0.5f;

    private Vector3 moveInput;
    private Vector3 lastMoveInput;
    private CharacterController cc;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        m_Animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        HandleInput();
        Rotate();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void HandleInput()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.z = Input.GetAxisRaw("Vertical");
    }

    private void Move()
    {
        m_Animator.SetBool("isRunning", moveInput.magnitude > 0);

        Vector3 currentMotion = Vector3.zero;

        if (moveInput.magnitude > 0)
        {
            currentMotion = moveInput.normalized * moveSpeed;
            lastMoveInput = moveInput;
        }

        currentMotion.y = gravity;

        cc.Move(currentMotion * Time.fixedDeltaTime);
    }

    public void Rotate()
    {
        if (moveInput.magnitude > 0)
        {
            Quaternion tRot = Quaternion.LookRotation(lastMoveInput);
            transform.rotation = Quaternion.Slerp(transform.rotation, tRot, Time.deltaTime * rotationSpeed);
        }
    }
}