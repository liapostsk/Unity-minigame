using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlataformaCae : MonoBehaviour
{
    [SerializeField] private float _wait;

    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            StartCoroutine(CaidaPlataforma(collision));
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("suelo")) Destroy(gameObject);
    }
    private IEnumerator CaidaPlataforma(Collision2D collision) 
    {
        yield return new WaitForSeconds(_wait);
        Physics2D.IgnoreCollision(transform.GetComponent<Collider2D>(), collision.transform.GetComponent<Collider2D>());
        _rb.constraints = RigidbodyConstraints2D.None;
        _rb.AddForce(new Vector2(0.1f, 0));
    }
}
