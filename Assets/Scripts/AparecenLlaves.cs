using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class AparecenLlaves : MonoBehaviour
{
    public int puntosNecesarios;  // Ajusta este valor a la cantidad de puntos necesarios para que aparezca el objeto.
    public Player player;
    private int _nLlaves;

    private void Start()
    {
        _nLlaves = 0;
        player = GameManager.Instance.player;
    }

    private void Update()
    {
        Debug.Log(player._points);
        // Verifica si el jugador ha alcanzado los puntos necesarios.
        if (player._points >= puntosNecesarios)
        {
            Debug.Log("Hola");
            // Activa el objeto.
            gameObject.SetActive(true);
        }
        else
        {
            //Debug.Log("HEY");
            // Desactiva el objeto.
            gameObject.SetActive(false);
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (player._points >= puntosNecesarios && collision.gameObject.tag.Equals("player"))
        {
            if (_nLlaves < 2) 
            {
                ++_nLlaves;
                Destroy(gameObject);
            }
            if (_nLlaves == 2)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
        }
    }
}
