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
    [Tooltip("Waktu toleransi untuk mempertahankan input diagonal (dalam detik)")]
    public float diagonalBufferDuration = 0.06f; // Sekitar 3-4 frame toleransi
    
    private Vector2 lastValidDiagonal;
    private float diagonalBufferTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        character = GetComponent<BaseCharacter>();
    }

    void Update()
    {
        // 1. Ambil input mentah dari keyboard
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        // 2. LOGIKA STABILIZER DIAGONAL
        if (input.x != 0 && input.y != 0)
        {
            // KONDISI A: Jika benar-benar menekan diagonal (WA, WD, dll), simpan nilainya
            lastValidDiagonal = input;
            diagonalBufferTimer = diagonalBufferDuration; // Reset timer toleransi
        }
        else if (input == Vector2.zero)
        {
            // KONDISI B: Jika semua tombol dilepas, langsung matikan timer agar player responsif berhenti
            diagonalBufferTimer = 0f;
        }
        else
        {
            // KONDISI C: Jika salah satu sumbu mendadak drop ke 0 (tapi tidak berhenti total)
            if (diagonalBufferTimer > 0f)
            {
                diagonalBufferTimer -= Time.deltaTime;
                input = lastValidDiagonal; // Paksa input tetap bernilai diagonal terakhir
            }
        }

        // 3. Masukkan input yang sudah distabilkan ke variabel pergerakan
        rawMovementInput = input;
        movement = rawMovementInput;

        if (movement.magnitude > 1f)
        {
            movement = movement.normalized;
        }

        DeterminePlayerState();
    }

    void FixedUpdate()
    {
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