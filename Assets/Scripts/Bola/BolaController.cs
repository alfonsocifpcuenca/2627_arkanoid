using UnityEngine;
using UnityEngine.InputSystem;

public class BolaController : MonoBehaviour
{
    [SerializeField]
    private float _velocidad;

    [SerializeField]
    private GameObject _goPala;

    [SerializeField]
    private Vector3 _posicionInicial;

    Rigidbody2D _rigidbody2D;
    private bool _estaLanzada = false;


    private void Awake()
    {
        this._rigidbody2D = GetComponent<Rigidbody2D>();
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
}
