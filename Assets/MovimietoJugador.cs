using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float velocidadMovimiento = 5f;   // Velocidad de movimiento
    public float fuerzaSalto = 10f;          // Fuerza del salto
    public LayerMask capaSuelo;              // Capa donde están los colliders del suelo

    private Rigidbody2D rb;                  // Componente Rigidbody2D del jugador
    private bool isGrounded;        // Si el jugador está tocando el suelo
    private Animator animatorPlayer;

    void Start()
    {
        // Obtener el Rigidbody2D
        rb = GetComponent<Rigidbody2D>();
        animatorPlayer = GetComponent<Animator>();
    }

    void Update()
    {
        // Obtener la entrada horizontal
        float movimientoHorizontal = Input.GetAxis("Horizontal");

        // Mover al jugador usando el Rigidbody2D y su velocity
        MoverJugador(movimientoHorizontal);

        // Saltar si está en el suelo y presiona la tecla de salto
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            Saltar();
        }

        animatorPlayer.SetBool("estaSuelo",isGrounded);
    }

    void MoverJugador(float movimientoHorizontal)
    {
        // Establecer la velocidad horizontal usando LinearVelocity
           rb.linearVelocity= new Vector2(movimientoHorizontal * velocidadMovimiento, rb.linearVelocity.y);
        animatorPlayer.SetFloat("movimiento", Mathf.Abs(Input.GetAxis("Horizontal")));

        if (Input.GetAxisRaw("Horizontal") != 0)
        {
            transform.localScale = new Vector3(Input.GetAxisRaw("Horizontal"), 1, 1);
        }
    }

    void Saltar()
    {
        // Aplicar una fuerza hacia arriba para saltar
        rb.linearVelocity= new Vector2(rb.linearVelocity.x, fuerzaSalto);
        isGrounded = false;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Suelo"))
        {
            isGrounded=true;
        }
    }
}