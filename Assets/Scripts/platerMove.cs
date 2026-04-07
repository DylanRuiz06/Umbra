using UnityEngine;

public class Playermovement : MonoBehaviour
{
    private float horizontal; //Input horizontal
    private float speed = 8f; //Velocidad del jugador
    private float jumpingPower = 8f; //Fuerza del salto
    private bool isFacingRight = true; //Variable para controlar la dirección del jugador

    [SerializeField] private Rigidbody2D rb; //Referecia al componente Rigidbody2D del jugador
    [SerializeField] private Transform GroundChecker; //Objeto vacío para verificar si el jugador está tocando el suelo
    [SerializeField] private LayerMask GorundLayer; //Capa que representa el suelo para la verificación de colisión


    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        flip();
    }

    private void FixedUpdate() //Para mover al jugador
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    private bool IsGrounded() //Verificar si el jugador está tocando el suelo con un circulo de colision en la posición del GroundChecker
    {
        return Physics2D.OverlapCircle(GroundChecker.position, 1f, GorundLayer);
    }
    void OnDrawGizmos() //Dibujar un círculo en el editor para visualizar el área de verificación del suelo
    {
        if (GroundChecker != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(GroundChecker.position, 0.4f);
        }
    }
    private void flip() //Girar al jugador dependiendo de la dirección del movimiento
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale; //escala del jugador (x,y,z)
            localScale.x *= -1f; // (-x,y,z)
            transform.localScale = localScale; //aplicar 
        }
    }
}