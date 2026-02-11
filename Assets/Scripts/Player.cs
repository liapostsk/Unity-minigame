using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    public float SpeedX;
    public float SpeedY;
    public float dir;
    [SerializeField]
    private Rigidbody2D _rb;
    [SerializeField]
    private bool _jump;
    public LayerMask layer;

    private bool _estaSuelo;

    private Animator _anim;

    [SerializeField] private float _vida;
    [SerializeField] private float maximVida;
    [SerializeField] private BarraDeVida _barraDeVida;

    public GameObject firepoint; //punto de disparo
    public GameObject bullet;

    public float bulletspeed;

    private float _nBellotas;
    
    
    private bool _pause;
    public GameObject menuPausa;
    public GameObject menuMuerte;
    public int _points;

    public TMP_Text contador; //texto, elemento TMP_Text
    public TMP_Text vidas;
    public TMP_Text puntuacion;

    public GameObject descripcion;

    private float tiempo_descripcion = 5;

    private void Awake()
    {
        var gm = GameManager.Instance;
        gm.player = this; //s guarda en el game manager, la instancia del player de este script, al player activo
    }

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>(); //rigid body del objeto donde el codigo esta puesto
        _anim = GetComponent<Animator>();
        _jump = false;
        _estaSuelo = true;

        _vida = maximVida;
        _barraDeVida.InicializarBarraVida(_vida);

        _nBellotas = 0;
        _points = 0;

        
        _pause = false;
        menuPausa.SetActive(false); //hace la funcion del campo del menuPause del inspector donde poner tik o no tik
        menuMuerte.SetActive(false);
        

        descripcion.SetActive(true);
        Invoke("DesactivarObjeto", tiempo_descripcion);
    }

    private void DesactivarObjeto()
    {
        descripcion.SetActive(false);
    }

    public void Da�o(float da�o)
    {
        _vida -= da�o;
        _barraDeVida.CambiarVidaActual(_vida);
        if (_vida <= 0)
        {
            //Destroy(gameObject);
            /*
            _vida = 20;
            _barraDeVida.CambiarVidaActual(_vida);
            */
            _anim.SetTrigger("dead");
            Invoke("RutinaMuerteJugador", 1f); 
            //SceneManager.LoadScene(1);
        }
    }

    public void RutinaMuerteJugador()
    {
        _pause = true;
        Time.timeScale = 0;
        menuMuerte.SetActive(true);
    }

    public void Curar(float botequin)
    {
        if ((_vida + botequin) > maximVida)
        {
            _vida = maximVida;
        }
        else
        {
            _vida += botequin;
        }
        _barraDeVida.CambiarVidaActual(_vida);
    }

    // Update is called once per frame, se llama cada frame pero depende del pc (depende de frame rate)
    void Update()
    {
        
        //hp_slider.value = hp;
        contador.text = "Acorns: " + _nBellotas;
        vidas.text = _vida + "/20";
        puntuacion.text = "Points: " + _points;
       
    }
    //en cambio el fixed update va cada un x tiempo que es igual para todos los pc's
    private void FixedUpdate()
    {
        _anim.SetBool("estaEnsuelo", _estaSuelo);
        // if (Physics2D.Raycast(gameObject.transform.position, Vector2.down, 2.5f, layer)) Debug.Log("hit");
        Debug.DrawLine(gameObject.transform.position, gameObject.transform.position - new Vector3(0, 1.5f, 0), Color.red, 0.5f);//ver el rayo pintado
        _rb.velocity = new Vector2(dir * SpeedX, _rb.velocity.y);
        /*
         * direccion(-1 o 1) por la velocidad 
         */
        if (_jump && Physics2D.Raycast(gameObject.transform.position, Vector2.down, 1.5f, layer)) _rb.velocity += Vector2.up * SpeedY;
        _anim.SetFloat("speed", dir);
        //_anim.SetFloat("speedY", _rb.velocity.y);

        if (dir < 0) transform.eulerAngles = new Vector3(0, 180, 0);
        else if (dir > 0) transform.eulerAngles = new Vector3(0, 0, 0);
    }

    private void Shoot()
    {
        if (_nBellotas > 0)
        {
            var b = Instantiate(bullet, firepoint.transform.position, Quaternion.identity);
            b.GetComponent<Rigidbody2D>().velocity = new Vector2((firepoint.transform.position.x - transform.position.x) * bulletspeed, 0);
            Destroy(b, 1f); //al paso de 2 segundos esta bala se muere
            --_nBellotas;
        }
        //Shoot_particle.Play();
    }

    
    public void Pause()
    {
        if (_pause)
        {
            _pause = false;
            Time.timeScale = 1; //juego avanza, 0 no avanza, 0.5 camara lenta -> pero con esto se ralentiza todo a la mitad
            menuPausa.SetActive(false);

        }
        else
        {
            _pause = true;
            Time.timeScale = 0;
            menuPausa.SetActive(true);
        }
    }

    /* Estas son las lineas que se conectan con los eventos de input, es por ellos
     * que lo que hay dentro dice: Si nos llega la se�al a la cual esta conectada esta funci�n
     * (esto es lo que se decide en el input del Player) pues hacemos esto:
     * En estos casos llaman a una funcion que haga el trabajo.
    */
    public void OnMovement(InputAction.CallbackContext ctx)
    {
        dir = ctx.ReadValue<float>(); //queremos que nos lo lea y que lo guarde en tipo float

    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        _jump = ctx.performed;
    }

    public void OnShoot(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) Shoot();
    }
    public void OnPause(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) Pause();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        //AudioSource.PlayClipAtPoint(clip, gameObject.transform.position, 0.8f);
        //_aSource.pitch = Random.Range(0.5f, 1f);
        //_aSource.PlayOneShot(clip, 0.8f);
        //o poner gameObject.tag.Equals("enemigo")
        //collision.gameObject.tag == "enemigo"
        if (collision.gameObject.tag.Equals("suelo") || collision.gameObject.tag.Equals("plataforma")) _estaSuelo = true;
        if (collision.gameObject.tag.Equals("muerte"))
        {
            Da�o(_vida);

        }
        if (collision.gameObject.tag.Equals("botequin"))
        {
            _points += 5;
            Curar(5);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag.Equals("bellota"))
        {
            ++_points;
            ++_nBellotas;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag.Equals("BellotaEspecial"))
        {
            _points += 15;
            _nBellotas += 3;
            Destroy(collision.gameObject);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Equals("suelo") || collision.gameObject.tag.Equals("plataforma")) _estaSuelo = false;
    }

    /*
    private IEnumerator PlayParticlesAndLoadScene()
    {
        Dead_particle.Play();
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    */

    /*
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //o poner gameObject.tag.Equals("enemigo")
        //collision.gameObject.tag == "enemigo"
        if (collision.gameObject.tag.Equals("coin"))
        {
            Destroy(collision.gameObject, 0.5f);
            coin_particle.Play();
            ++hp;
            //vcam.screenShake(10, 2);
        }
    }
    */
}
