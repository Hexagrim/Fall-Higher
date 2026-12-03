
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform point0;
    [SerializeField] private Transform point1;
    [SerializeField] private float speed = 2f;

    private Rigidbody2D rb;
    private PlayerMovement player;
    private float t;
    private bool forward = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float distance = Vector2.Distance(point0.position, point1.position);

        if (distance <= 0.001f)
            return;

        t += (forward ? 1f : -1f) * speed * Time.fixedDeltaTime / distance;

        if (t >= 1f)
        {
            t = 1f;
            forward = false;
        }
        else if (t <= 0f)
        {
            t = 0f;
            forward = true;
        }

        Vector2 target = Vector2.Lerp(point0.position, point1.position, t);
        Vector2 movement = target - rb.position;

        rb.MovePosition(target);
        if (player != null)
        {
            player.platformMovement += movement;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerMovement movement))
            player = movement;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerMovement movement) && player == movement)
            player = null;
    }
}
