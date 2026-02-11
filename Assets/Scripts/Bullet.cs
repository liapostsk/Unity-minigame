using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("enemigo"))
        {
            // Destruir el enemigo
            Destroy(collision.gameObject);
        }

        // Destruir la bala independientemente de si colisiona con un enemigo o no
        Destroy(gameObject);
    }
}