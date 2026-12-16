using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(BaseCharacter))]
[RequireComponent(typeof(PlayerMovement))]
public class CharacterAnimation : MonoBehaviour
{
    private Animator animator;
    private BaseCharacter character;
    private PlayerMovement movementScript;

    // Menyimpan arah terakhir yang dilihat (Default hadap bawah saat game mulai)
    private Vector2 lastLookDirection = new Vector2(0f, -1f); 

    void Awake()
    {
        // Ambil semua referensi komponen yang dibutuhkan
        animator = GetComponent<Animator>();
        character = GetComponent<BaseCharacter>();
        movementScript = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        // Jalankan update animasi setiap frame
        UpdateAnimationParameters();
    }

    void UpdateAnimationParameters()
    {
        // 1. Ambil input mentah dari script movement
        Vector2 currentInput = movementScript.rawMovementInput;

        // 2. Tentukan apakah player sedang bergerak atau tidak
        bool isMoving = (character.currentState == PlayerState.Walk || character.currentState == PlayerState.Run);
        bool isAttacking = (character.currentState == PlayerState.Attack);

        // 3. Logika Arah Hadap (Kritis untuk 8 Sumbu & Idle)
            if (isMoving)
        {
            animator.SetFloat("InputX", currentInput.x);
            animator.SetFloat("InputY", currentInput.y);
            lastLookDirection = currentInput;
        }
        else
        {
            // Saat Idle ATAU Attack, gunakan arah terakhir yang disimpan (lastLookDirection)
            animator.SetFloat("InputX", lastLookDirection.x);
            animator.SetFloat("InputY", lastLookDirection.y);
        }

        // Kirim data ke parameter Animator
        animator.SetBool("IsMoving", isMoving);
        animator.SetBool("IsRunning", character.currentState == PlayerState.Run);
        animator.SetBool("IsAttacking", isAttacking); // ◄ Parameter baru untuk Animator
    }
}