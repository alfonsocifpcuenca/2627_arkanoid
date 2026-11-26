using UnityEngine.SceneManagement;

public class Core
{

    #region Vidas
    private static int _vidas = 3;
    public static int Vidas => _vidas;
    public static void RestarVida()
    {
        _vidas--;
        if (_vidas < 0)
        {
            SceneManager.LoadScene("Lose");
        }
    }

    public static void SumarVida()
    {
        _vidas++;
    }
    #endregion

    #region Nivel
    private static int _nivel = 1;
    public static int Nivel => _nivel;

    /// <summary>
    /// Método para establecer el nivel en el que estamos
    /// </summary>
    /// <param name="nivel">Indica el nivel a establecer</param>
    public static void EstablecerNivel(int nivel)
    {
        _nivel = nivel;
    }
    #endregion

    #region Puntos
    private static int _puntos = 0;
    public static int Puntos => _puntos;
    public static void SumarPuntos(int puntos)
    {
        _puntos += puntos;
    }
    #endregion

    #region Dificultad
    private static TipoDificultad _dificultadJuego = TipoDificultad.Normal;
    public static TipoDificultad DificultadJuego => _dificultadJuego;
    public static void EstablecerDificultad(TipoDificultad dificultadAEstablecer)
    {
        _dificultadJuego = dificultadAEstablecer;
    }
    #endregion

    public static void StartGame()
    {
        switch (Core.DificultadJuego)
        {
            case TipoDificultad.Normal:
                _vidas = 3;
                break;
            case TipoDificultad.Facil:
                _vidas = 6;
                break;
            case TipoDificultad.Dificil:
                _vidas = 1;
                break;
        }

        _nivel = 1;
        _puntos = 0;
    }
}

public enum TipoDificultad
{
    Facil,
    Normal,
    Dificil
}
