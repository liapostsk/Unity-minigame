using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Pinchos : MonoBehaviour
{
    [SerializeField] private float _tiempoDaño;
    private float _tiempoSiguienteDaño;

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
}
