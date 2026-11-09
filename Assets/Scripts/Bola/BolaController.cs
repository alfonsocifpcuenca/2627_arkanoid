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
}
