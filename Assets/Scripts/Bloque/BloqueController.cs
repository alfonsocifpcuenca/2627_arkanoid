using UnityEngine;
using UnityEngine.SceneManagement;

public class BloqueController : MonoBehaviour
{
    public static int NumeroBloquesRestantes;

    private int _numeroDeGolpesRestantes;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        this._spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        this.ColorBloqueSegunVida();
        BloqueController.NumeroBloquesRestantes++;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bola"))
        {
            Core.SumarPuntos(10);
            this._numeroDeGolpesRestantes--;
            this.ColorBloqueSegunVida();

            if (this._numeroDeGolpesRestantes <= 0)
            {
                Destroy(this.gameObject);
                this.ContarBloquesRestantes();
                Core.SumarPuntos(100);
            }
        }
    }

    private void ContarBloquesRestantes()
    {
        BloqueController.NumeroBloquesRestantes--;

        if (BloqueController.NumeroBloquesRestantes <= 0)
        {
            Core.EstablecerNivel(Core.Nivel + 1);
            BloqueContainer bloqueContainerGameObject = GameObject.FindAnyObjectByType<BloqueContainer>();
            bloqueContainerGameObject.MontarNivel();
        }  
    }

    private void ColorBloqueSegunVida()
    {
        Color nuevoColor = ColorHelper.ColoresBloque[this._numeroDeGolpesRestantes];
        this._spriteRenderer.color = nuevoColor;
    }

    public void EstablecerGolpesRestantes(int numeroDeGolpes)
    {
        this._numeroDeGolpesRestantes = numeroDeGolpes;
    }
}