using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fondo : MonoBehaviour
{
    private Vector2 _offset;
    public Vector2 _velocidad;
    private Material _mat;

    private Rigidbody2D RBplayer;
    private void Awake()
    { 
        _mat = GetComponent<SpriteRenderer>().material;
        RBplayer = GameObject.FindGameObjectWithTag("player").GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        _offset = (RBplayer.velocity.x * 0.1f) * _velocidad * Time.deltaTime;
        _mat.mainTextureOffset += _offset;
    }
}
