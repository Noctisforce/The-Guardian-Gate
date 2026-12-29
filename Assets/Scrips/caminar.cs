using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class caminar : MonoBehaviour
{
    public float speed = 5.0f;
    public float rotationSpeed = 200.0f;
    public float gravity = -9.81f;

    public float x, y;

    private Animator anim;
    private CharacterController controller;
    private float verticalVelocity;

    void Start()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");

        // Rotación del personaje
        transform.Rotate(0, x * rotationSpeed * Time.deltaTime, 0);

        // Movimiento hacia adelante y atrás
        Vector3 movimiento = transform.forward * y * speed;

        // Gravedad
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        movimiento.y = verticalVelocity;

        // Aplicar movimiento
        controller.Move(movimiento * Time.deltaTime);

        // Animaciones
        anim.SetFloat("VelX", x);
        anim.SetFloat("VelY", y);
    }
}
