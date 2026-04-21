using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public CharacterController controller;

    public float walkSpeed = 4f;
    public float runSpeed = 8f;

    private Vector2 moveInput;
    private Animator animator;
    private PlayerInteraction playerInteraction;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        playerInteraction = GetComponentInChildren<PlayerInteraction>();
    }

    void Update()
    {
        Move();
        Interact();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void Move()
    {
        Vector3 dir = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

        bool isRunning = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

        if (dir.magnitude < 0.1f)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetBool("Running", false);
            return;
        }

        float speed = isRunning ? runSpeed : walkSpeed;

        Vector3 move = dir * speed * Time.deltaTime;

        transform.rotation = Quaternion.LookRotation(dir);
        controller.Move(move);

        animator.SetFloat("Speed", dir.magnitude);
        animator.SetBool("Running", isRunning);
    }

    void Interact()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (playerInteraction != null)
            {
                playerInteraction.Interact();
            }
        }
    }
}