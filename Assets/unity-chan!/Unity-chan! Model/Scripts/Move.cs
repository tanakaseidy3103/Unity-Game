using UnityEngine;

public class Move : MonoBehaviour
{
    public float speed = 5f;      // Velocidade de movimento
    public float turnSpeed = 100f; // Velocidade de rotação

    void Update()
    {
        // Movimentar para frente
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }

        // Girar para a esquerda
        if (Input.GetKey(KeyCode.Q))
        {
            transform.Rotate(Vector3.up, -turnSpeed * Time.deltaTime);
        }

        // Girar para a direita (opcional)
        if (Input.GetKey(KeyCode.E))
        {
            transform.Rotate(Vector3.up, turnSpeed * Time.deltaTime);
        }
    }
}