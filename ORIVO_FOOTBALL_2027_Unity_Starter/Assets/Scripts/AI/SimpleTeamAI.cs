using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleTeamAI : MonoBehaviour
{
    public BallController ball;
    public Transform homePosition;
    public float moveSpeed = 3.5f;
    public float chaseRadius = 9f;
    public float rotationSpeed = 7f;
    public float stoppingDistance = 1.2f;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (homePosition == null)
        {
            GameObject anchor = new GameObject(name + "_HomePosition");
            anchor.transform.position = transform.position;
            homePosition = anchor.transform;
        }
    }

    private void Update()
    {
        if (ball == null) return;

        Vector3 target = homePosition.position;
        float ballDistance = Vector3.Distance(transform.position, ball.transform.position);

        // Simple prototype behavior: nearest AI can pressure the ball; others return to shape.
        if (ballDistance < chaseRadius)
            target = ball.transform.position;

        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.magnitude <= stoppingDistance) return;

        Vector3 move = direction.normalized;
        Quaternion look = Quaternion.LookRotation(move, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, rotationSpeed * Time.deltaTime);
        controller.Move(move * moveSpeed * Time.deltaTime);
    }
}
