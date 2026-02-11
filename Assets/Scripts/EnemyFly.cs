using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFly : MonoBehaviour
{
    public bool can_move;
    public Player player;

    public float enemyspeed;

    private bool derecha;

    private Animator animator;

    [SerializeField] private float _tiempoDaño;
    private float _tiempoSiguienteDaño;

    // Start is called before the first frame update

    void Start()
    {
        //initialPosition = transform.position;
        can_move = false;
        player = GameManager.Instance.player;
        derecha = false;
        animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("bala"))
        {
            Animator enemyAnimator = GetComponent<Animator>();
            enemyAnimator.SetTrigger("EnemyKill");
            player._points += 10;
            Invoke("DestroyEnemy", 0.2f);
        }
    }

    private void DestroyEnemy()
    {   
        Destroy(gameObject);
    }

    private void Direccion()
    {
        if (player.GetComponent<Rigidbody2D>().velocity.x > 0f)
        {
            derecha = true;
        }
        else if (player.GetComponent<Rigidbody2D>().velocity.x < 0f) derecha = false;
    }

    private void FixedUpdate()
    {   
        Direccion();
        //player.dir
        if (can_move)
        {
            gameObject.transform.position = Vector3.MoveTowards(transform.position, player.transform.position, enemyspeed * Time.fixedDeltaTime);
        }
        if (derecha) transform.eulerAngles = new Vector3(0, 180, 0);
        else if (!derecha) transform.eulerAngles = new Vector3(0, 0, 0);
    }
}
//Duda: Como hacer que el enemigo me este mirando cuando me persigue
/*
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Equals("bala"))
        {
            Destroy(collision.gameObject, 0.5f);
            // Destruir la bala
            Destroy(gameObject, 0.5f);
        }
    }
*/
