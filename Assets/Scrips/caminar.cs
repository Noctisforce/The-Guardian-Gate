using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class caminar : MonoBehaviour
{
    public float speed = 5f;
    public float runSpeed = 9f;
    public float rotationSpeed = 200f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    public float x, y;

    private Animator anim;
    private CharacterController controller;
    private float verticalVelocity;
    private bool isRunning;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");

        // Carrera
        isRunning = Input.GetKey(KeyCode.LeftShift) && y > 0;

        float currentSpeed = isRunning ? runSpeed : speed;

        // Rotación
        transform.Rotate(0, x * rotationSpeed * Time.deltaTime, 0);

        // Movimiento
        Vector3 movimiento = transform.forward * y * currentSpeed;

        // Detección del suelo
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        
        verticalVelocity += gravity * Time.deltaTime;

        movimiento.y = verticalVelocity;

        controller.Move(movimiento * Time.deltaTime);

      
        anim.SetFloat("VelX", x);
        anim.SetFloat("VelY", isRunning ? y * 2f : y);
        anim.SetBool("EnAire", !controller.isGrounded);
    }
}
