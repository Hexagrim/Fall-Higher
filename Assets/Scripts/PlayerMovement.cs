using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //changing the way i write code for this game jam to use the "right way" of coding and stuff

    [SerializeField] private float speed;
    [SerializeField] private float jumpSpeed;
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private Transform groundCheckPos;
    [SerializeField] private float radius;

    [SerializeField] private GameObject playerSprite;
    [SerializeField] private float rotationSpeed; //tis for the sprite rot accroding to ground ting


    [SerializeField] private Animator Anim;

    public Rigidbody2D.SlideMovement slideMovement = new Rigidbody2D.SlideMovement();
    Rigidbody2D.SlideResults slideResults;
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


        Anim.SetBool("isMoving", Input.GetAxisRaw("Horizontal") != 0f);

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
        moveDir = Input.GetAxisRaw("Horizontal");


        if(moveDir != 0)
        {
            lastMoveDir = moveDir;
        }

        Vector2 movement = new Vector2(moveDir * speed, rb.linearVelocityY);
        slideResults = rb.Slide(movement,Time.deltaTime,slideMovement);
        //turns out sliding the player stops it from slope jittering so im using that for now
        rb.linearDamping = IsGrounded() ? 5f : 0f;

        playerSprite.transform.localScale = new Vector2(lastMoveDir, playerSprite.transform.localScale.y);

    }
    //bool for checking if the player is grounded by a overlap circle:

    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheckPos.position, radius, groundLayers);
    }

    public bool CanBounce()
    {
        return Physics2D.Raycast(groundCheckPos.position,Vector2.down,1.65f,groundLayers);

            
    }

    //
    void JumpLogic()
    {
        
        //anim part:

        Anim.SetBool("isFalling", !IsGrounded());

        //

        if (IsGrounded())
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }
        
        //jump buffering to make player keys react before they land

        if (Input.GetKeyDown(KeyCode.W))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        //main jump ting:

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            //rb.linearVelocityY = jumpSpeed;
            //Anim.SetTrigger("takeOff");
            //jumpBufferCounter = 0f;
            //coyoteCounter = 0f;
            //jumped = true;
            jumped = true;
            Jump(jumpSpeed);
        }

        if (Input.GetKeyUp(KeyCode.W) && rb.linearVelocityY > 1f && !IsGrounded())
        {
            rb.linearVelocityY *= 0.5f;
        }

        //jump tweaks:
        if (rb.linearVelocityY > 0f)
        {
            rb.gravityScale = 3f;
        }

        else
        {
            rb.gravityScale = 7f;
        }


        rb.linearVelocityY = Mathf.Clamp(rb.linearVelocityY, -40, float.MaxValue);

    }
    public void Jump(float js)
    {

        rb.linearVelocityY = js;
        Anim.SetTrigger("takeOff");
        jumpBufferCounter = 0f;
        coyoteCounter = 0f;
    }
    void SpriteGroundAlignment()
    {
        float angle = 0f;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.225f, groundLayers);

        Debug.DrawRay(hit.point, hit.normal, Color.green);

        if (hit)
        {
            angle = Mathf.Atan2(hit.normal.y, hit.normal.x) * Mathf.Rad2Deg - 90f; //basic trig to convert the normal into angle via atan
        }

        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        playerSprite.transform.rotation = Quaternion.Lerp(playerSprite.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        
    }

    //debug shyt
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheckPos.position, radius);
    }
   
    public void Kill()
    {

        playerSprite.SetActive(false);
        Instantiate(deathParticle,transform.position,Quaternion.identity);

    }

}
