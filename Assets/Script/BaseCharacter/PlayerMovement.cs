using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BaseCharacter))] // Memastikan BaseCharacter otomatis terpasang
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb; 
    private BaseCharacter character; // Tempat menyimpan referensi ke BaseCharacter
    private Vector2 movement;
    private PlayerState previousState = PlayerState.Idle;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        character = GetComponent<BaseCharacter>(); // Mengambil komponen BaseCharacter
        
        // Debug kondisi awal mengambil data dari script BaseCharacter
        Debug.Log($"<color=cyan>[State Awal]</color> Player memulai dengan kondisi: <b>{character.currentState}</b>");
    }

    void Update()
    {
        // 1. Ambil Input WASD
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.magnitude > 1f)
        {
            movement = movement.normalized;
        }

        // 2. Jalankan logika State dan Kecepatan (Data disimpan di script character)
        DeterminePlayerState();

        // 3. Debug cek perubahan state
        CheckStateChange();
    }

    void FixedUpdate()
    {
        // Gerakkan player menggunakan activeSpeed dari script BaseCharacter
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
                character.activeSpeed = character.runSpeed; // Mengambil nilai runSpeed dari BaseCharacter
            }
            else 
            {
                character.currentState = PlayerState.Walk;
                character.activeSpeed = character.walkSpeed; // Mengambil nilai walkSpeed dari BaseCharacter
            }
        }
    }

    void CheckStateChange()
    {
        // Cek perubahan berdasarkan data di BaseCharacter
        if (character.currentState != previousState)
        {
            Debug.Log($"<color=orange>[State Perubahan]</color> <b>{previousState}</b> ➔ <color=green><b>{character.currentState}</b></color> (Kecepatan: {character.activeSpeed})");
            previousState = character.currentState;
        }
    }
}