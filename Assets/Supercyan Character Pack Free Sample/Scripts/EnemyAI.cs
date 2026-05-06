using UnityEngine;

public class EnemyAI_Capsule : MonoBehaviour
{
    public Transform player;       // arraste o Player no Inspector
    public float speed = 3f;       // velocidade de perseguição
    public float attackRange = 2f; // distância para atacar
    public int attackDamage = 10;  // dano por ataque
    public float attackCooldown = 1f;

    private float lastAttackTime = 0f;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > attackRange)
        {
            // mover em direção ao jogador
            Vector3 direction = (player.position - transform.position).normalized;
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
        }
        else
        {
            // atacar
            Attack();
        }
    }

    void Attack()
    {
        if (Time.time - lastAttackTime > attackCooldown)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
                Debug.Log("Capsule atacou jogador!");
            }
            lastAttackTime = Time.time;
        }
    }
}
