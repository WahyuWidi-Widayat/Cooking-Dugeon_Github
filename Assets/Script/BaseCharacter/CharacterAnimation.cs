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
        bool isMoving = (character.currentState != PlayerState.Idle);

        // 3. Logika Arah Hadap (Kritis untuk 8 Sumbu & Idle)
        if (isMoving)
        {
            // Jika bergerak, update Blend Tree berdasarkan arah pergerakan sekarang
            animator.SetFloat("InputX", currentInput.x);
            animator.SetFloat("InputY", currentInput.y);

            // Simpan arah ini sebagai arah terakhir dilihat
            // (Agar saat Idle, player tetap hadap arah terakhir)
            lastLookDirection = currentInput;
        }
        else
        {
            // Jika diam (Idle), gunakan arah terakhir yang disimpan
            animator.SetFloat("InputX", lastLookDirection.x);
            animator.SetFloat("InputY", lastLookDirection.y);
        }

        // 4. Update Parameter State Boolean
        // Beritahu Animator apakah sedang bergerak atau diam
        animator.SetBool("IsMoving", isMoving);

        // Beritahu Animator apakah sedang berlari (Run)
        // Kita bandingkan state dari BaseCharacter
        animator.SetBool("IsRunning", character.currentState == PlayerState.Run);
    }
}