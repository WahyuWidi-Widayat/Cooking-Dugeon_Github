using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    
    [Header("AI Radar Settings")]
    [Tooltip("Jarak musuh mulai bisa melihat dan mengejar player")]
    public float chaseRange = 5f;
    [Tooltip("Jarak aman musuh berhenti mendekat agar tidak menumpuk dengan player")]
    public float attackRangeTolerant = 0.6f;

    private Transform playerTransform;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Mengunci rotasi Rigidbody agar musuh pixel art tidak berputar-putar seperti gasing
        rb.freezeRotation = true; 
        
        // Memastikan gravitasi 0 karena ini game Top-Down 2D
        rb.gravityScale = 0f; 
    }

    void Start()
    {
        // Mencari objek player di awal game menggunakan Tag "Player"
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        // Hitung jarak antara musuh dan player
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // Jika player masuk radar, dan belum terlalu dekat (toleransi)
        if (distanceToPlayer <= chaseRange && distanceToPlayer > attackRangeTolerant)
        {
            // Hitung arah menuju player
            Vector2 direction = ((Vector2)playerTransform.position - rb.position).normalized;
            
            // Gerakkan musuh menuju player
            rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
        }
        else
        {
            // Jika di luar jarak atau terlalu dekat, hentikan gerak fisik Rigidbody
            rb.linearVelocity = Vector2.zero; // Gunakan rb.velocity jika Unity Anda versi lama
        }
    }

    // Menggambar lingkaran radar di scene view agar mudah disesuaikan jarak pandangnya
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        
    }
}