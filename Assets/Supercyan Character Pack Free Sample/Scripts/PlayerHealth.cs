using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    private bool isDead = false;

    void Start()
    {
        // Define a vida atual como máxima no início
        currentHealth = maxHealth;
    }

    // Esta é a função que o inimigo vai chamar
    public void TakeDamage(int damageAmount)
    {
        if (isDead) return; // Se já morreu, não faz nada

        currentHealth -= damageAmount;
        Debug.Log("Player tomou " + damageAmount + " de dano! Vida: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("O Player Morreu!");
        
        // Aqui podemos desativar o jogador, por exemplo
        // gameObject.SetActive(false);
    }
}