using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BloqueController : MonoBehaviour
{
    public static int NumeroBloquesRestantes;
    private int _numeroDeGolpesRestantes;
    private SpriteRenderer _spriteRenderer;

    private GameObject _powerUp;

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
            CoreSingleton.Instance.SumarPuntos(10);
            this._numeroDeGolpesRestantes--;
            this.ColorBloqueSegunVida();

            if (this._numeroDeGolpesRestantes <= 0)
            {
                if (this._powerUp != null)
                {
                    var powerUp = Instantiate(this._powerUp, transform.position, Quaternion.identity);
                    powerUp.transform.parent = null;
                }

                Destroy(this.gameObject);
                this.ContarBloquesRestantes();
                CoreSingleton.Instance.SumarPuntos(100);
            }
        }
    }

    private void ContarBloquesRestantes()
    {
        BloqueController.NumeroBloquesRestantes--;

        if (BloqueController.NumeroBloquesRestantes <= 0)
        {
            List<PowerUpController> powerUps = GameObject.FindObjectsByType<PowerUpController>(FindObjectsSortMode.None).ToList();
            powerUps.ForEach(x => Destroy(x.gameObject)); ;


            CoreSingleton.Instance.EstablecerNivel(CoreSingleton.Instance.Nivel + 1);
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

    public void AnadirPowerUp(GameObject firstOrDefault)
    {
        this._powerUp = firstOrDefault;
    }
}