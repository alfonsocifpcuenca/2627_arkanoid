public class Core
{
    private static int _vidas = 3;
    public static int Vidas => _vidas;

    private static int _nivel = 1;
    public static int Nivel => _nivel;

    private static int _puntos = 0;
    public static int Puntos => _puntos;

    public static void StartGame()
    {
        _vidas = 3;
        _nivel = 1;
        _puntos = 0;
    }

    public static void RestarVida()
    {
        _vidas--;
    }

    public static void SumarVida()
    {
        _vidas++;
    }

    public static void SumarPuntos(int puntos)
    {
        _puntos += puntos;
    }

    public static void EstablecerNivel(int nivel)
    {
        _nivel = nivel;
    }
}
