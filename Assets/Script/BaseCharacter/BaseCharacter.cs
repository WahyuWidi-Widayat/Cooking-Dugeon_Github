using UnityEngine;

public class BaseCharacter : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 3f;
    public float runSpeed = 5f;

    [Header("Character Status")]
    public PlayerState currentState = PlayerState.Idle;

    // Menyimpan kecepatan yang sedang aktif agar bisa dibaca oleh script lain (misal: Script Animasi)
    [HideInInspector] public float activeSpeed; 
}