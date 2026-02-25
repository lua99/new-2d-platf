using UnityEngine;

public class Player : MonoBehaviour
{

    public float moveSpeed;
    private float horizontalinput;
    private Rigidbody2D rb;

    public float jumpForce;

    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundcheckRadius;
    private bool isGrounded;


    private Animator anim;

    public bool isFacingright = true;

    public static Player instance;


    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        isFacingright = true;
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundcheckRadius, groundLayer);


        horizontalinput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horizontalinput * moveSpeed, rb.linearVelocityY);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            Audiomanager.instance.PlaySfx(4);
        }



        if (rb.linearVelocityX > 0 )
        {
            transform.localScale = new Vector3(1f, transform.localScale.y, transform.localScale.z);
            isFacingright = true;
            
        }

        else if (rb.linearVelocityX < 0)
        {
            transform.localScale = new Vector3(-1f, transform.localScale.y, transform.localScale.z);
            isFacingright = false;
            
        }


        anim.SetBool("Onground", isGrounded);
        anim.SetFloat("Speed", Mathf.Abs (rb.linearVelocityX));

      
    }
}
