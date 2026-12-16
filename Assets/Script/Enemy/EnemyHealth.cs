using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 30;
    private int currentHealth;

    [Header("Visual Effects")]
    public float flashDuration = 0.15f;
    
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isDead = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        
        // Set HP musuh penuh di awal game
        currentHealth = maxHealth;
    }

    // Fungsi yang dipanggil oleh PlayerAttack.cs
    public void TakeDamage(int damage)
    {
        // Jika musuh sudah mati, abaikan serangan berikutnya
        if (isDead) return;

        // 1. Kurangi HP musuh
        currentHealth -= damage;

        // 2. DEBUG LOG: Memantau damage dan HP tersisa secara real-time
        Debug.Log($"<color=orange>[COMBAT - ENEMY]</color> <b>{gameObject.name}</b> terkena hit! " +
                  $"Damage: <color=red>-{damage}</color> | HP Sekarang: <color=green><b>{currentHealth}/{maxHealth}</b></color>");

        // Efek visual berkedip merah saat dipukul
        StartCoroutine(FlashRedRoutine());

        // 3. Cek apakah HP habis
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator FlashRedRoutine()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
        }
    }

    void Die()
    {
        isDead = true;

        // DEBUG LOG: Menandakan objek musuh resmi mati
        Debug.Log($"<color=red>[DEATH]</color> HP <b>{gameObject.name}</b> habis! Objek dihancurkan dari game.");
        
        // 4. Hancurkan objek musuh dari Scene
        Destroy(gameObject);
    }
}