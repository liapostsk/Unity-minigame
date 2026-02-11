using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed;      // Velocidad de movimiento del enemigo
    public float distance;   // Distancia que el enemigo recorrerá de lado a lado

    public Player player;

    private float targetX;    // Posición x objetivo

    private bool movingRight = false;  // Indica si el enemigo se está moviendo hacia la derecha

    private Animator animator;

    [SerializeField] private float _tiempoDaño;
    private float _tiempoSiguienteDaño;

    void Start()
    {
        player = GameManager.Instance.player;
        // Configurar la posición x objetivo inicial
        targetX = transform.position.x + distance;
        animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("bala"))
        {
            Animator enemyAnimator = GetComponent<Animator>();
            enemyAnimator.SetTrigger("EnemyKill");
            player._points += 5;
            Invoke("DestroyEnemy", 0.2f);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag.Equals("player"))
        {
            _tiempoSiguienteDaño -= Time.deltaTime;
            if (_tiempoSiguienteDaño <= 0)
            {
                collision.GetComponent<Player>().Daño(5);
                _tiempoSiguienteDaño = _tiempoDaño;
            }
        }
    }

    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    void FixedUpdate()
    {
        // Mueve el enemigo de lado a lado
        transform.Translate(Vector2.right * (movingRight ? 1 : -1) * speed * Time.deltaTime);

        // Verifica si ha alcanzado la posición x objetivo
        if ((movingRight && transform.position.x >= targetX) || (!movingRight && transform.position.x <= targetX))
        {
            // Cambia la dirección y actualiza la posición x objetivo
            movingRight = !movingRight;
            targetX = movingRight ? transform.position.x + distance : transform.position.x - distance;
            Flip();
        }
    }

    // Voltea la orientación del enemigo
    void Flip()
    {
        // Cambia la rotación del enemigo según la dirección
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}