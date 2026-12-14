using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class CoreSingleton : MonoBehaviour
{
    #region Singleton
    private static CoreSingleton _instance;

    public static CoreSingleton Instance
    {
        get
        {
            if (_instance == null)
            {
                // Creamos la instancia
                GameObject go = new GameObject("CoreSingleton");
                _instance = go.AddComponent<CoreSingleton>();

                DontDestroyOnLoad(go);
            }

            // Devolvemos la instancia
            return _instance;
        }
    }
    #endregion

    #region Vidas
    private int _vidas = 3;
    public int Vidas => _vidas;

    public void RestarVida()
    {
        this._vidas--;
        this.OnVidasCambiadas?.Invoke();
        if (this._vidas < 0)
        {
            SceneManager.LoadScene("Lose");
        }
    }
    public void SumarVida()
    {
        
        this._vidas++;
        this.OnVidasCambiadas?.Invoke();
    }
    #endregion

    #region Nivel
    private int _nivel = 1;

    public int Nivel => _nivel;

    public void EstablecerNivel(int nuevoNivel)
    {
        this._nivel = nuevoNivel;
    }
    #endregion

    #region Puntos

    private int _puntos = 0;
    public int Puntos => _puntos;
    public void SumarPuntos(int puntosASumar)
    {
        this._puntos += puntosASumar;
    }
    #endregion

    #region Dificultad

    private TipoDificultad _dificultadJuego = TipoDificultad.Normal;
    public TipoDificultad DificultadJuego => _dificultadJuego;
    public void EstablecerDificultad(TipoDificultad dificultadAEstablecer)
    {
        this._dificultadJuego = dificultadAEstablecer;
    }
    #endregion

    public UnityEvent OnVidasCambiadas = new UnityEvent();

    public void StartGame()
    {
        switch (this._dificultadJuego)
        {
            case TipoDificultad.Normal:
                this._vidas = 3;
                break;
            case TipoDificultad.Facil:
                this._vidas = 6;
                break;
            case TipoDificultad.Dificil:
                this._vidas = 1;
                break;
        }

        this._nivel = 1;
        this._puntos = 0;
    }

}
