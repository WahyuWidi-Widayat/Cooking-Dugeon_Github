using UnityEngine;

// Menambahkan atribut ini agar Unity otomatis menambahkan Rigidbody2D jika belum ada
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    
    // Ubah menjadi private agar tidak memenuhi Inspector, atau biarkan public juga tidak apa-apa
    private Rigidbody2D rb; 
    private Vector2 movement;

    void Awake()
    {
        // Mencari dan mengisi komponen Rigidbody2D secara otomatis saat game loading
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        // Sekarang rb tidak akan null lagi
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}