using UnityEngine;

public class PlayerBounce : MonoBehaviour
{
    private PlayerMovement PlayerMov;
    public bool isGrounded;
    float bounceSpeed;
    bool bounceReady = false;
    void Start()
    {
        PlayerMov = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        isGrounded = PlayerMov.IsGrounded();
        if(PlayerMov.rb.linearVelocityY < 0 && PlayerMov.jumped && PlayerMov.CanBounce())
        {
            PlayerMov.jumped = false;

            bounceSpeed = PlayerMov.rb.linearVelocityY / 39 * -30;
            bounceReady = true;

        }

        if (isGrounded && bounceReady)
        {
            Bounce(bounceSpeed);
            bounceReady = false;
        }
    }

    void Bounce(float bs)
    {
        PlayerMov.Jump(bs);
        bounceReady = false;
    }
}
