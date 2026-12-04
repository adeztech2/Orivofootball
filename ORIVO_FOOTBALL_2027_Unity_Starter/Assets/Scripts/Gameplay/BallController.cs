using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class BallController : MonoBehaviour
{
    public float maxSpeed = 28f;
    private Rigidbody body;

    public Vector3 Velocity => body != null ? body.velocity : Vector3.zero;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 0.43f;
        body.drag = 0.05f;
        body.angularDrag = 0.05f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void Kick(Vector3 impulse)
    {
        body.AddForce(impulse, ForceMode.Impulse);
    }

    private void FixedUpdate()
    {
        if (body.velocity.sqrMagnitude > maxSpeed * maxSpeed)
            body.velocity = body.velocity.normalized * maxSpeed;
    }

    public void ResetBall(Vector3 position)
    {
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = position;
    }
}
