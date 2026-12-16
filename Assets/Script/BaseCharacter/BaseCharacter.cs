using UnityEngine;

public class BaseCharacter : MonoBehaviour
{
    [Header("Player Variable")]
    public float MaxHP = 100; // ◄ Variabel dipindahkan ke sini
    public float currentHP; // ◄ Variabel dipindahkan ke sini
    public float MaxStamina = 100; // ◄ Variabel dipindahkan ke sini
    public float currentStamina;
    public float staminaRegenRate = 5f; // ◄ Variabel dipindahkan ke sini
    public float maxMP = 100; // ◄ Variabel dipindahkan ke sini
    public float currentMP; // ◄ Variabel dipindahkan ke sini


    [Header("Movement Settings")]
    public float walkSpeed = 3f;
    public float runSpeed = 5f;

    [Header("Character Status")]
    public PlayerState currentState = PlayerState.Idle;

    [HideInInspector] public float activeSpeed; 
    [HideInInspector] public Vector2 facingDirection = new Vector2(0f, -1f); 

    [Header("Combat Settings")] // ◄ Variabel dipindahkan ke sini
    public float attackRange = 0.8f;          
    public float attackRadius = 0.5f;         
    public LayerMask enemyLayer;              
    public int attackDamage = 10;
}