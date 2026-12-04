using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public BallController ball;
    public Transform cameraTransform;

    [Header("Movement")]
    public float moveSpeed = 4.5f;
    public float sprintMultiplier = 1.55f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;

    [Header("Ball Actions")]
    public float kickDistance = 2.0f;
    public float passForce = 7.5f;
    public float shootForce = 13f;
    public float liftForce = 1.4f;

    private CharacterController controller;
    private Vector2 mobileMoveInput;
    private bool hasMobileInput;
    private bool sprinting;
    private float verticalVelocity;

    public bool IsSprinting => sprinting;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        Vector2 input = hasMobileInput
            ? mobileMoveInput
            : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 move = CameraRelativeDirection(input);

        sprinting = Input.GetKey(KeyCode.LeftShift) || sprinting;
        float speed = moveSpeed * (sprinting ? sprintMultiplier : 1f);

        if (move.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                rotationSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (!hasMobileInput)
        {
            if (Input.GetKeyDown(KeyCode.Q)) Pass();
            if (Input.GetKeyDown(KeyCode.E)) Shoot();
            if (Input.GetKeyDown(KeyCode.Space)) Kick();
        }
    }

    private Vector3 CameraRelativeDirection(Vector2 input)
    {
        if (cameraTransform == null)
            return new Vector3(input.x, 0f, input.y);

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        return Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
    }

    public void SetMoveInput(Vector2 input)
    {
        hasMobileInput = true;
        mobileMoveInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void ClearMoveInput()
    {
        mobileMoveInput = Vector2.zero;
        hasMobileInput = false;
    }

    public void SetSprinting(bool value) => sprinting = value;
    public void ToggleSprint() => sprinting = !sprinting;

    public void Pass() => ApplyKick(passForce, 0.35f);
    public void Shoot() => ApplyKick(shootForce, 0.12f);
    public void Kick() => ApplyKick(passForce, liftForce);

    private void ApplyKick(float force, float lift)
    {
        if (ball == null || Vector3.Distance(transform.position, ball.transform.position) > kickDistance)
            return;

        Vector3 direction = transform.forward;
        direction.y = 0f;
        direction.Normalize();
        ball.Kick(direction * force + Vector3.up * lift);
    }
}
