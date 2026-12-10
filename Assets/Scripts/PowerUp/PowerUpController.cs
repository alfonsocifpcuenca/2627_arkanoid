using UnityEngine;

public abstract class PowerUpController : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;

    private void Awake()
    {
        this._rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        this._rigidbody2D.linearVelocityY = -2f;
    }

    public abstract float Probabilidad { get; }

    public virtual void Aplicar(GameObject pala)
    {
        Debug.Log("Aplicamos el powerup");
    }
}
