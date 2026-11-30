using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HoleMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody rb;
    private IHoleController holeController;

    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        holeController = GetComponent<IHoleController>();

        if (holeController == null)
        {
            Debug.LogError("IHoleController not found!", this);
        }
    }

    private void Update()
    {
        if (holeController == null)
            return;

        moveInput = holeController.GetMoveInput();
    }

    private void FixedUpdate()
    {
        if (holeController == null)
            return;

        Vector3 moveDirection = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        Vector3 newPosition = rb.position +
            moveDirection * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }
}