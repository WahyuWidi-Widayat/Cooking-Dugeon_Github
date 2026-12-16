using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BaseCharacter))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb; 
    private BaseCharacter character; 
    
    [HideInInspector] public Vector2 rawMovementInput; 
    private Vector2 movement;

    [Header("Stabilizer Settings")]
    public float diagonalBufferDuration = 0.06f; 
    private Vector2 lastValidDiagonal;
    private float diagonalBufferTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        character = GetComponent<BaseCharacter>();
    }

    void Update()
    {
        // PENGAMAN INPUT: Jika sedang menyerang, abaikan tombol WASD total
        if (character.currentState == PlayerState.Attack)
        {
            rawMovementInput = Vector2.zero;
            movement = Vector2.zero;
            return; 
        }

        // Ambil input mentah keyboard
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        // Logika Stabilizer Diagonal
        if (input.x != 0 && input.y != 0)
        {
            lastValidDiagonal = input;
            diagonalBufferTimer = diagonalBufferDuration;
        }
        else if (input == Vector2.zero)
        {
            diagonalBufferTimer = 0f;
        }
        else
        {
            if (diagonalBufferTimer > 0f)
            {
                diagonalBufferTimer -= Time.deltaTime;
                input = lastValidDiagonal;
            }
        }

        rawMovementInput = input;
        movement = rawMovementInput;

        // Simpan arah hadap terakhir ke data BaseCharacter
        if (rawMovementInput != Vector2.zero)
        {
            character.facingDirection = rawMovementInput.normalized;
        }

        if (movement.magnitude > 1f)
        {
            movement = movement.normalized;
        }

        DeterminePlayerState();
    }

    void FixedUpdate()
    {
        // PENGAMAN FISIKA: Hentikan laju badan seketika saat menyerang (anti-meluncur)
        if (character.currentState == PlayerState.Attack)
        {
            // Catatan: Jika menggunakan Unity versi sangat lama, ganti linearVelocity menjadi velocity
            rb.linearVelocity = Vector2.zero; 
            return;
        }

        rb.MovePosition(rb.position + movement * character.activeSpeed * Time.fixedDeltaTime);
    }

    void DeterminePlayerState()
    {
        if (movement == Vector2.zero)
        {
            character.currentState = PlayerState.Idle;
            character.activeSpeed = 0f;
        }
        else 
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                character.currentState = PlayerState.Run;
                character.activeSpeed = character.runSpeed;
            }
            else 
            {
                character.currentState = PlayerState.Walk;
                character.activeSpeed = character.walkSpeed;
            }
        }
    }
}