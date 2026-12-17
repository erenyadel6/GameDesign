using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private LayerMask groundlayer;
    [SerializeField] private LayerMask Walllayer;
    [SerializeField] private float Speed = 10f;
    [SerializeField] private float JumpForce = 5f;

    private Animator anim;
    private BoxCollider2D boxCollider;
    private Rigidbody2D body;
    private float wallJumpCooldown;
    private float horizontalInput;
    [Header("SFX")]
    [SerializeField] private AudioClip jumpSound;

    [Header("Coyote Time")]
    [SerializeField] private float coyoteTime; //How much time the player can hang in the air befor jumping
    private float coyoteCounter; // how much counter passed since player rann of object

    [Header("Multiple Jumps")]
    [SerializeField] private float extraJumps; 
    private float jumpCounter;

    [Header("Wall Jumping")]
    [SerializeField] private float wallJumpX; //Horixontal wall jump force
    [SerializeField] private float wallJumpY; //vertical

    void Start()
    {
        //grap the rigidbody component from the player object
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        // flip player when moving left or right
        if (horizontalInput > 0.01f)
        {
            transform.localScale = Vector3.one;
        }
        else if (horizontalInput < -0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        // set animation parameters
        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("grounded", IsGrounded());

        //// wall jump logic
        //if (wallJumpCooldown > 0.2f)
        //{

        //    body.velocity = new Vector2(horizontalInput * Speed, body.velocity.y);

        //    if (OnWall() && !IsGrounded())
        //    {
        //        body.velocity = Vector3.zero;
        //        body.gravityScale = 0;

        //    }
        //    else
        //        body.gravityScale = 5f;

        //    if (Input.GetKeyDown(KeyCode.Space))
        //    {
        //        jump();
        //        if (Input.GetKeyDown(KeyCode.Space)&&IsGrounded())
        //            SoundManager.instance.PlaySound(jumpSound);

        //    }
        //}
        //else
        //    wallJumpCooldown += Time.deltaTime;

        //jump
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jump();

        }
        if (Input.GetKeyUp(KeyCode.Space) && body.velocity.y>0)
        {
            body.velocity=new Vector2(body.velocity.x, body.velocity.y/2);
        }
        if (OnWall())
            {
            body.gravityScale = 0;

            body.velocity = Vector2.zero;

             }
        else
        {
            body.gravityScale = 7;

            body.velocity =new Vector2(horizontalInput * Speed,body.velocity.y);

        }
        if (IsGrounded())
        {
            coyoteCounter = coyoteTime; //Reset coyote when on the ground 
            jumpCounter=extraJumps; // Reset  jump 
        }
        else
            coyoteCounter -= Time.deltaTime;//Start dex=creasing coyote couter when not on the groud
    }
      
    void jump()
    {
        if (coyoteCounter < 0 && !OnWall() &&jumpCounter<=0) return; //if coyote is 0 or less and not on the wall donot do anything
        SoundManager.instance.PlaySound(jumpSound);
        if (OnWall())
            WallJump();
        else
        {
            if (IsGrounded())
            {
                body.velocity = new Vector2(body.velocity.x, JumpForce);

            }
            else
            {
                //if not on the groind end coyote counter bigger than 0 do a normal jump
                if(coyoteCounter>0)
                    body.velocity = new Vector2(body.velocity.x, JumpForce);
                else
                {
                    if (jumpCounter > 0)
                    {
                        body.velocity = new Vector2(body.velocity.x, JumpForce);

                        jumpCounter--;

                    }
                }
            }
            //Reset coyote counter to 0 avoid double jumps
            coyoteCounter = 0;
        }
            //if (IsGrounded()) {
            //    body.velocity = new Vector2(body.velocity.x, JumpForce);
            //   // anim.SetTrigger("jump");

            //}
            //else if(OnWall() && !IsGrounded())
            //{
            //    if (horizontalInput == 0)
            //    {
            //        body.velocity = new Vector3(-Mathf.Sign(transform.localScale.x) * 10, 0);
            //        transform.localScale =new Vector3(-Mathf.Sign(transform.localScale.x) , transform.localScale.y, transform.localScale.z);

            //    }
            //    else
            //        body.velocity = new Vector3(-Mathf.Sign(transform.localScale.x) * 4, 15);

            //    wallJumpCooldown = 0;
            //}

        }
    private void WallJump()
    {
        body.AddForce(new Vector2(-Mathf.Sign(transform.localScale.x) * wallJumpX, wallJumpY));
        wallJumpCooldown = 0;

    }
    private bool IsGrounded()
    {
        RaycastHit2D hit= Physics2D.BoxCast(boxCollider.bounds.center,boxCollider.bounds.size,0,Vector2.down,0.1f, groundlayer);
        return hit.collider !=null;
    }
    private bool OnWall()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x,0), 0.1f, Walllayer);
        return hit.collider != null;
    }
    public bool CanAttack()
    {
        return horizontalInput==0 && IsGrounded() && !OnWall();
    } 
}
