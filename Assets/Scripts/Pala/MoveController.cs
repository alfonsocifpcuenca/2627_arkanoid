using System;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveController : MonoBehaviour
{
    [SerializeField]
    private float _velocidad;
    private float _limite;

    private GameObject _paredDerecha;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        this._spriteRenderer = GetComponent<SpriteRenderer>();

        // Buscamos la paredDerecha
        this._paredDerecha = this.GetParedDerecha();
    }

    void Start()
    {
        this.RecalcularLimites();
    }

    void Update()
    {
        float direccion = 0f;

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            direccion = direccion + 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            direccion = direccion - 1f;
        }


        this.transform.position = this.transform.position + (Vector3.right * Time.deltaTime * this._velocidad * direccion); 

        if (this.transform.position.x > this._limite)
            this.transform.position = new Vector3(this._limite, this.transform.position.y, this.transform.position.z);

        if (this.transform.position.x < -this._limite)
            this.transform.position = new Vector3(-this._limite, this.transform.position.y, this.transform.position.z);

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            this.RecalcularLimites();
    }

    private GameObject GetParedDerecha()
    {
        return GameObject.FindGameObjectWithTag("ParedDerecha");
    }

    public void RecalcularLimites()
    {
        SpriteRenderer spriteRenderer = this._paredDerecha.GetComponent<SpriteRenderer>();
        this._limite = spriteRenderer.bounds.min.x - (this._spriteRenderer.bounds.size.x / 2);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobamos si ha chocado un PU
        if (collision.gameObject.CompareTag("PowerUp"))
        {
            PowerUpController powerUpController = collision.gameObject.GetComponent<PowerUpController>();
            powerUpController.Aplicar(this.gameObject);
            Destroy(collision.gameObject);
        }
    }

    public void IncrementarTamano()
    {
        this.transform.localScale = new Vector3(3, 0.25f, 1);
    }

    public void ResetPala()
    {
        this.transform.localScale = new Vector3(2, 0.25f, 1);
    }
}
