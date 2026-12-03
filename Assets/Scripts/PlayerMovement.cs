using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpSpeed;
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private Transform groundCheckPos;
    [SerializeField] private float radius;

    [SerializeField] private GameObject playerSprite;
    [SerializeField] private float rotationSpeed;

    [SerializeField] private Animator Anim;

    public Rigidbody2D.SlideMovement slideMovement = new Rigidbody2D.SlideMovement();
    public Rigidbody2D.SlideResults slideResults;
    public Rigidbody2D rb;

    private float moveDir;
    float lastMoveDir = 1f;

    public bool jumped;

    [SerializeField] private float coyoteTime = 0.15f;
    [SerializeField] private float jumpBufferTime = 0.15f;

    private float coyoteCounter;
    private float jumpBufferCounter;

    public bool killed;

    public GameObject deathParticle;

    public Vector2 platformMovement;

    bool wasGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!killed)
        {
            JumpLogic();
        }

        SpriteGroundAlignment();

        Anim.SetBool("isMoving",
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.RightArrow));
    }

    private void FixedUpdate()
    {
        if (!killed)
        {
            MoveLogic();
        }
    }

    void MoveLogic()
    {
        moveDir = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            moveDir -= 1f;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            moveDir += 1f;

        if (moveDir != 0)
            lastMoveDir = moveDir;

        Vector2 movement = new Vector2(
            moveDir * speed * ((Mathf.Abs(rb.linearVelocityY) <= 0.5f) ? 1.2f : 1),
            rb.linearVelocityY
        );

        slideResults = rb.Slide(movement, Time.fixedDeltaTime, slideMovement);

        if (platformMovement != Vector2.zero)
        {
            rb.MovePosition(rb.position + platformMovement);
            platformMovement = Vector2.zero;
        }

        rb.linearDamping = IsGrounded() ? 5f : 0f;

        playerSprite.transform.localScale = new Vector2(
            lastMoveDir,
            playerSprite.transform.localScale.y
        );
    }

    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(
            groundCheckPos.position,
            radius,
            groundLayers
        );
    }

    public bool CanBounce()
    {
        return Physics2D.Raycast(
            groundCheckPos.position,
            Vector2.down,
            1.65f,
            groundLayers
        );
    }

    void JumpLogic()
    {
        Anim.SetBool("isFalling", !IsGrounded());

        if (IsGrounded() && !wasGrounded)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.land);
        }

        wasGrounded = IsGrounded();

        if (IsGrounded())
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.Space))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            jumped = true;
            Jump(jumpSpeed);
        }

        if ((Input.GetKeyUp(KeyCode.W) ||
             Input.GetKeyUp(KeyCode.UpArrow) ||
             Input.GetKeyUp(KeyCode.Space)) &&
             rb.linearVelocityY > 1f && !IsGrounded())
        {
            rb.linearVelocityY *= 0.5f;
        }

        if (rb.linearVelocityY > 0f)
        {
            rb.gravityScale = 3f;
        }
        else
        {
            rb.gravityScale = 7f;
        }

        rb.linearVelocityY = Mathf.Clamp(
            rb.linearVelocityY,
            -40,
            float.MaxValue
        );
    }

    public void Jump(float js, bool bounced = false)
    {
        rb.linearVelocityY = js;

        Anim.SetTrigger("takeOff");

        jumpBufferCounter = 0f;
        coyoteCounter = 0f;

        if (bounced)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.bounce);
        else
            AudioManager.Instance.PlaySFX(AudioManager.Instance.jump);
    }

    void SpriteGroundAlignment()
    {
        float angle = 0f;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            0.225f,
            groundLayers
        );

        Debug.DrawRay(hit.point, hit.normal, Color.green);

        if (hit)
        {
            angle = Mathf.Atan2(hit.normal.y, hit.normal.x) *
                    Mathf.Rad2Deg - 90f;
        }

        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);

        playerSprite.transform.rotation = Quaternion.Lerp(
            playerSprite.transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheckPos.position, radius);
    }

    public void Kill()
    {
        playerSprite.SetActive(false);

        Instantiate(
            deathParticle,
            transform.position,
            Quaternion.identity
        );
    }
}
