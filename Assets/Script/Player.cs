using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int coins;
    public int Health = 100;
    public float moveSpeed = 5f;
    public float JumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius =0.2f;
    public LayerMask groundLayer;
    public int extraJumpsValue =1;
    public Image healthImage;


    private int extraJumps;
    private Rigidbody2D rb;
    private bool isGrounded;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    
    
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

         spriteRenderer = GetComponent<SpriteRenderer>();
        
        extraJumps= extraJumpsValue;
        
        
    }

    
    void Update()
    {
      float moveInput = Input.GetAxis("Horizontal");
      rb.linearVelocity=new Vector2(moveInput * moveSpeed,rb.linearVelocity.y); 

      if (isGrounded)
        {
            
        }

      if(Input.GetKeyDown(KeyCode.Space))
      if(isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x,JumpForce);
            
        }
        else if(extraJumps>0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x,JumpForce);
                extraJumps --;           

            }
        SetAnimation(moveInput);

       healthImage.fillAmount = Health / 100f;
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,groundLayer);
    }
    private void SetAnimation(float moveInput)
    {
        if(isGrounded)
        {
            if(moveInput ==0)
            {
                animator.Play("New Animation");

            }
            else
            {
                animator.Play("player_Run");
            }
        }
        else
        {
            if(rb.linearVelocityY > 0)
            {
                animator.Play("Player_jump");
            }
            else
            {
              animator.Play("Player_Fall");
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag =="Damage")
        {
            Health -=25;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x,JumpForce);
            StartCoroutine(BlinkRed());

            if(Health <=0)
            {
                Die();
            }
        }

    }
     private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color=Color.white;
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
  
      
      

}
