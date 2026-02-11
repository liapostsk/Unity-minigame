using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoY : MonoBehaviour
{
    public float velocidad; // Velocidad de movimiento
    public float amplitud; // Amplitud del movimiento en el eje Y

    private Vector3 posicionInicial;
    public Player player;
    private Animator animator;

    [SerializeField] private float _tiempoDaño;
    private float _tiempoSiguienteDaño;

    void Start()
    {
        player = GameManager.Instance.player;
        // Almacena la posición inicial del objeto
        posicionInicial = transform.position;
        animator = GetComponent<Animator>();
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("bala"))
        {
            Animator enemyAnimator = GetComponent<Animator>();
            enemyAnimator.SetTrigger("EnemyKill");
            player._points += 5;
            Invoke("DestroyEnemy", 0.5f);
        }
    }

    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    void Update()
    {
        // Calcula el desplazamiento en el eje Y usando la función sinusoidal
        float desplazamientoY = amplitud * Mathf.Sin(Time.time * velocidad);

        // Calcula la nueva posición en función del desplazamiento y la posición inicial
        Vector3 nuevaPosicion = new Vector3(posicionInicial.x, posicionInicial.y + desplazamientoY, posicionInicial.z);

        // Actualiza la posición del objeto
        transform.position = nuevaPosicion;
    }
}