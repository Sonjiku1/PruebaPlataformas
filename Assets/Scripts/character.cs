using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerInput playerInput;

    public float speed = 5f;
    public float jumpForce = 8f;

    public Transform groundChecker;
    public float groundDistance = 0.15f;
    public LayerMask groundLayer;

    public int maxJumps = 2;
    private int jumpsRemaining;

    private Vector2 movement;

    private bool isGrounded;
    private bool jumpPressed;
    SpriteRenderer sr;
    private object movementInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();

        sr = GetComponent<SpriteRenderer>();

        jumpsRemaining = maxJumps;
    }





    void Update()
    {
        // INPUT DE MOVIMIENTO
        movement = playerInput.actions["move"].ReadValue<Vector2>();

        // INPUT DE SALTO
        if (playerInput.actions["Jump"].WasPressedThisFrame())
        {
            jumpPressed = true;
        }

        // COMPROBAR SUELO
        isGrounded = Physics2D.Raycast(
            groundChecker.position,
            Vector2.down,
            groundDistance,
            groundLayer
        );

        if (isGrounded && rb.linearVelocity.y <= 0.01f)
        {
            jumpsRemaining = maxJumps;
        }

        // SPRITE FLIP
        if (movement.x != 0f)
        {
            if (movement.x > 0f)
            {
                sr.flipX = false;
            }
            else
            {
                sr.flipX = true;
            }
        }

        // si el jugador llega al objeto con la tag key, se destruye el objeto y se imprime un mensaje en la consola "player has collected the key"

        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 0.5f);
            foreach (Collider2D collider in colliders)
            {
                if (collider.CompareTag("key"))
                {
                    Destroy(collider.gameObject);
                    Debug.Log("player has collected the key");
                }
            }
        }

        //si el jugador tiene el objeto con la tag key y llega al objeto con la tag door la puerta se destruye y se imprime un mensaje en la consola "player has opened the door"

        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 0.5f);
            foreach (Collider2D collider in colliders)
            {
                if (collider.CompareTag("door"))
                {
                    if (GameObject.FindGameObjectWithTag("key") == null)
                    {
                        Destroy(collider.gameObject);
                        Debug.Log("player has opened the door");
                    }
                    else
                    {
                        Debug.Log("player needs the key to open the door");
                    }
                }
            }
        }



    }

    void FixedUpdate()
    {
        // MOVIMIENTO HORIZONTAL
        rb.linearVelocity = new Vector2(
            movement.x * speed,
            rb.linearVelocity.y
        );

        // SALTO Y DOBLE SALTO
        if (jumpPressed)
        {
            if (jumpsRemaining > 0)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpForce
                );

                jumpsRemaining--;
            }

            jumpPressed = false;
        }


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("enemy"))
        {
            Debug.Log("player has been hit by the enemy");

            transform.position = GameObject.FindGameObjectWithTag("respawn").transform.position;
        }
    }
}