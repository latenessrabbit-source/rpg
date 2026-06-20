using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ClickToMoveController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float rotationSpeed = 540f;
    [SerializeField] private float stoppingDistance = 0.1f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private LayerMask groundMask = ~0;

    private CharacterController controller;
    private Animator animator;
    private Camera mainCamera;
    private bool hasDestination;
    private Vector3 destination;
    private float verticalVelocity;

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        HandleClick();
        Move();
    }

    private void HandleClick()
    {
        if (mainCamera == null || Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundMask))
        {
            destination = hit.point;
            hasDestination = true;
        }
    }

    private void Move()
    {
        Vector3 motion = Vector3.zero;
        bool isMoving = false;

        if (hasDestination)
        {
            Vector3 toDestination = destination - transform.position;
            toDestination.y = 0f;

            if (toDestination.magnitude <= stoppingDistance)
            {
                hasDestination = false;
            }
            else
            {
                Vector3 direction = toDestination.normalized;
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    Quaternion.LookRotation(direction),
                    rotationSpeed * Time.deltaTime);

                float step = Mathf.Min(moveSpeed * Time.deltaTime, toDestination.magnitude);
                motion = direction * step;
                isMoving = true;
            }
        }

        if (animator != null)
        {
            animator.SetBool(IsMovingHash, isMoving);
        }

        verticalVelocity = controller.isGrounded ? -0.1f : verticalVelocity + gravity * Time.deltaTime;
        motion.y = verticalVelocity * Time.deltaTime;

        controller.Move(motion);
    }
}
