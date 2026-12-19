using UnityEngine;

public class player : MonoBehaviour
{
    public GameObject Player;
    public CharacterController controller;
    public Camera cam;



    // Movement Variables
    [SerializeField] private float speed = 9f;
    [SerializeField] private float walkspeed = 9f;
    [SerializeField] private float sprintSpeed = 14f;
    Vector3 velocity;


    // Rotation Variables
    [SerializeField] private float turnSmoothTime = 0.5f;
    float turnSmoothVelocity;

    
    // jump
    [Header ("Jump")]
    [SerializeField] float jump_speed = 2f;
    bool was_grounded;
    [SerializeField] float gravity = 9.81f;

    // Ground Detection
    [Header ("Ground Detection")]
    public Transform groundCheck;
    public float groundDistance = 0.3f;
    public LayerMask GroundLayer;
        //bool is_grounded;


    //Animotion
    public Animator animator;
    bool jumping;
    bool grounded;
    private bool IsMoving;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        float animSpeed = Mathf.Clamp(Mathf.Abs(horizontal) + Mathf.Abs(vertical), 0f, 0.2f);
        // Sprinting
        if (Input.GetKey(KeyCode.LeftShift) && (horizontal != 0 || vertical != 0))
        {
            speed = sprintSpeed;
            animSpeed += 0.5f;
            animator.SetBool("IsMoving", true);
        }
        else
        {
            speed = walkspeed;
            animSpeed += 0f;
            animator.SetBool("IsMoving", true);
        }





        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
        
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.transform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }

        animator.SetFloat("Speed", animSpeed, 0.2f, Time.deltaTime);

        //GroundCheck();
        Gravity();
        Jump();

        // falling animation
        if (!controller.isGrounded)
        {
            animator.SetBool("falling", true);
        }
        else
        {
            animator.SetBool("falling", false);   
        }
        
    }   


    //private void GroundCheck()
    //{
        //is_grounded = Physics.CheckSphere(groundCheck.position, groundDistance, GroundLayer);
        //if (is_grounded && velocity.y < 0)
        //{
       //     velocity.y = -2f;
        //}
    //}
void Gravity()
{
    if (controller.isGrounded && velocity.y < 0)
    {
        velocity.y = -2f;
        animator.SetBool("grounded", true);
        animator.SetBool("jump", false);
        animator.SetBool("falling", false);
        jumping = false;
        grounded = true;
    }

    else
    {

        animator.SetBool("grounded", false);
        grounded = false;
        
        if ((velocity.y < 0 && jumping) || velocity.y < -2)
        {
            animator.SetBool("falling", true);
        }
    }

    velocity.y += gravity * Time.deltaTime;

    controller.Move(velocity * Time.deltaTime);
}
    void Jump()
    {
        
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jump_speed * -2f * gravity);
            animator.SetBool("jump", true);
            jumping = true;
            
        }

    }
}
