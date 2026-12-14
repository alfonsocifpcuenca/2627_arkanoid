using UnityEngine;
using UnityEngine.InputSystem;

public class BolaController : MonoBehaviour
{
    private float _velocidad;

    private GameObject _goPala;

    [SerializeField]
    private Vector3 _posicionInicial;

    Rigidbody2D _rigidbody2D;
    private bool _estaLanzada = false;


    private void Awake()
    {
        this._rigidbody2D = GetComponent<Rigidbody2D>();

        this._goPala = this.GetPala();
    }

    private void Start()
    {
        switch(CoreSingleton.Instance.DificultadJuego)
        {
            case TipoDificultad.Normal:
                this._velocidad = 8;
                break;
            case TipoDificultad.Facil:
                this._velocidad = 4;
                break;
            case TipoDificultad.Dificil:
                this._velocidad = 12;
                break;
        }    
    }

    private GameObject GetPala()
    {
        return GameObject.FindGameObjectWithTag("Pala");
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !this._estaLanzada)
        {
            this._estaLanzada = true;

            // lo dejamos húerfano
            this.transform.parent = null;

            // lanzamos la bola
            this._rigidbody2D.linearVelocity = new Vector2(1, 1).normalized * this._velocidad;
        }

        if (this._rigidbody2D.linearVelocityY == 0 && this._estaLanzada)
        {
            this._rigidbody2D.linearVelocity = new Vector2(this._rigidbody2D.linearVelocityX, this._rigidbody2D.linearVelocityX).normalized * this._velocidad;
        }


        if (Keyboard.current.digit1Key.wasPressedThisFrame && this._estaLanzada)
        {
            this._rigidbody2D.linearVelocity = new Vector2(3, 0).normalized * this._velocidad;
        }
    }

    public void ResetBola()
    {
        this._rigidbody2D.linearVelocity = Vector2.zero;
        this.transform.parent = this._goPala.transform;
        this.transform.localPosition = this._posicionInicial;
        this._estaLanzada = false;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pala"))
        {
            float posicionXBola = this.transform.position.x;
            float posicionXPala = collision.gameObject.transform.position.x;

            float xRelativa = posicionXBola - posicionXPala;
            float xDireccion = xRelativa / (collision.collider.bounds.size.x / 2);

            float xDireccionNormalizada = Mathf.Clamp(xDireccion, -0.8f, 0.8f);

            Vector2 nuevaDireccion = new Vector2(xDireccionNormalizada, 1f).normalized;
            
            this._rigidbody2D.linearVelocity = nuevaDireccion * this._velocidad;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Pala"))
        {
            float posicionXBola = this.transform.position.x;
            float posicionXPala = collision.gameObject.transform.position.x;

            float xRelativa = posicionXBola - posicionXPala;
            float xDireccion = xRelativa / (collision.bounds.size.x / 2);

            float xDireccionNormalizada = Mathf.Clamp(xDireccion, -0.8f, 0.8f);

            Vector2 nuevaDireccion = new Vector2(xDireccionNormalizada, 1f).normalized;

            this._rigidbody2D.linearVelocity = nuevaDireccion * this._velocidad;
        }
    }
}
