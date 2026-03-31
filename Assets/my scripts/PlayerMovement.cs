using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private BoxCollider2D coll;
    private SpriteRenderer sprite;
    private Animator anim;
    [SerializeField] private LayerMask jumpableGround;
    private float dirX = 0f;
    [SerializeField]private float moveSpeed = 7f;
    [SerializeField]private float jumpforce = 14f;

    private enum MovementState { idle, running, jumping, falling }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb =  GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    private void Update()
    {
       dirX = Input.GetAxisRaw("Horizontal");
       rb.linearVelocity = new Vector2(dirX * moveSpeed, rb.linearVelocity.y);

       if (Input.GetButtonDown("Jump") && IsGrounded())
        {
           rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
        }
        UpdateAnimtionState();
    }

     private void UpdateAnimtionState()
    {
        MovementState state;
        
        if (dirX > 0f)
        {
            state = MovementState.running;
            sprite.flipX = false; 
        }
        else if (dirX < 0f)
        {
            state = MovementState.running;
            sprite.flipX = true;  
        }   
        else
        {
           state = MovementState.idle;  
        }

        if (rb.linearVelocity.y > .1f)
        {
            state = MovementState.jumping;
        }

        else if (rb.linearVelocity.y < -.1f)
        {
           state = MovementState.falling; 
        }

        anim.SetInteger("state", (int)state);
    }

    private bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }

}
