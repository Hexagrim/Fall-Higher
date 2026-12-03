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
        if(PlayerMov.rb.linearVelocityY < -1f && PlayerMov.jumped && PlayerMov.CanBounce())
        {
            PlayerMov.jumped = false;

            bounceSpeed = Mathf.Pow((PlayerMov.rb.linearVelocityY / -40), 1/1.1f) * 32;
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
        if (bs <= 5f) return;
        PlayerMov.Jump(bs , true);
        bounceReady = false;

        //FindAnyObjectByType<CamShake>().Shake(20f);
    }
}
    