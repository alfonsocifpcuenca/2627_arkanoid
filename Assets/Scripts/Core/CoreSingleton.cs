using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

// =====================================================================================
// CoreSingleton: el "cerebro" de la partida
// -------------------------------------------------------------------------------------
// ¿QUÉ HACE?
//   Guarda los datos que tienen que sobrevivir al cambiar de escena: vidas, nivel,
//   puntos y dificultad. Cuando Unity carga una escena nueva destruye TODOS los objetos
//   de la anterior, así que estos datos no pueden vivir en la pala, en la bola, etc.
//
// ¿DÓNDE SE PONE?
//   En ningún sitio. No hay que arrastrarlo a ninguna escena: se crea solo la primera
//   vez que alguien escribe CoreSingleton.Instance (ver más abajo).
//
// CONCEPTOS QUE APARECEN:
//   - Patrón Singleton: una clase de la que solo existe UN objeto en todo el juego,
//     y a la que cualquiera puede acceder escribiendo CoreSingleton.Instance.
//   - static: algo que pertenece a la CLASE y no a cada objeto. Por eso se puede usar
//     sin tener una referencia (sin arrastrar nada en el Inspector).
//   - DontDestroyOnLoad: le dice a Unity "no destruyas este objeto al cambiar de escena".
//   - Encapsulación: los datos son private y solo se cambian con métodos (RestarVida,
//     SumarPuntos...). Así nadie puede poner las vidas a -50 "por error".
//   - Eventos (UnityEvent): avisar a otros scripts cuando algo cambia.
//   - #region / #endregion: solo sirven para agrupar y poder plegar el código en el
//     editor. No cambian nada del programa.
// =====================================================================================
public class CoreSingleton : MonoBehaviour
{
    #region Singleton
    // La única instancia que existe. Es static: hay UNA para toda la clase, no una por objeto.
    // Empieza valiendo null (todavía no se ha creado).
    private static CoreSingleton _instance;

    // Propiedad para acceder al singleton desde cualquier script:
    //     CoreSingleton.Instance.SumarPuntos(10);
    // Solo tiene "get" (se puede leer, pero nadie puede asignarle otro valor desde fuera).
    public static CoreSingleton Instance
    {
        get
        {
            // La primera vez que alguien lo pide todavía no existe: lo creamos.
            // A esto se le llama "inicialización perezosa" (lazy): no se crea hasta que hace falta.
            if (_instance == null)
            {
                // 1. Creamos un GameObject vacío en la escena, con este nombre
                GameObject go = new GameObject("CoreSingleton");

                // 2. Le añadimos este script como componente y lo guardamos
                _instance = go.AddComponent<CoreSingleton>();

                // 3. Le decimos a Unity que no lo destruya al cambiar de escena.
                //    (Con el juego en marcha lo verás en la Jerarquía, dentro de "DontDestroyOnLoad")
                DontDestroyOnLoad(go);
            }

            // Las siguientes veces ya existe: simplemente lo devolvemos
            return _instance;
        }
    }

    // Permite preguntar si el singleton existe SIN crearlo.
    // ¿Por qué? Porque leer "Instance" lo crea si no existe. Al cerrar el juego, Unity
    // destruye los objetos y llama a OnDisable/OnDestroy; si ahí usáramos Instance,
    // estaríamos creando un singleton nuevo justo mientras el juego se está cerrando.
    // "=>" es una forma corta de escribir una propiedad de solo lectura.
    public static bool Existe => _instance != null;
    #endregion

    #region Vidas
    // El dato real es private: nadie de fuera puede escribir _vidas = 100.
    private int _vidas = 3;

    // Propiedad pública de solo lectura: cualquiera puede CONSULTAR las vidas...
    public int Vidas => _vidas;

    // ...pero para CAMBIARLAS hay que pasar por estos métodos. Así controlamos qué pasa
    // cada vez que cambian (avisar al marcador, comprobar si se ha acabado la partida...).
    public void RestarVida()
    {
        this._vidas--;

        // Avisamos a todos los que estén "escuchando" (por ejemplo, TextoVidas).
        // El "?." significa: "solo si no es null". Si nadie escucha, no pasa nada.
        this.OnVidasCambiadas?.Invoke();

        // Con 3 vidas se juegan 3 bolas: al llegar a 0 se acaba la partida.
        // OJO: si pusiéramos "< 0" en lugar de "<= 0", con 3 vidas tendríamos 4 bolas
        // y el marcador llegaría a enseñar "Vidas: -1".
        if (this._vidas <= 0)
        {
            // El nombre tiene que coincidir EXACTAMENTE con el de la escena,
            // y la escena tiene que estar añadida en File > Build Profiles (Build Settings).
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
        this.OnNivelCompletado?.Invoke();
    }
    #endregion

    #region Puntos

    private int _puntos = 0;
    public int Puntos => _puntos;

    public void SumarPuntos(int puntosASumar)
    {
        // "+=" es lo mismo que: _puntos = _puntos + puntosASumar;
        this._puntos += puntosASumar;
        this.OnPuntosCambiados?.Invoke();
    }
    #endregion

    #region Dificultad

    // TipoDificultad es un enum (ver TipoDificultad.cs): solo puede valer Facil, Normal o Dificil.
    private TipoDificultad _dificultadJuego = TipoDificultad.Normal;
    public TipoDificultad DificultadJuego => _dificultadJuego;

    public void EstablecerDificultad(TipoDificultad dificultadAEstablecer)
    {
        this._dificultadJuego = dificultadAEstablecer;
    }
    #endregion

    // EVENTO: una "lista de métodos a los que avisar".
    //   - Quien quiere enterarse se apunta:   OnVidasCambiadas.AddListener(MiMetodo);
    //   - Quien quiere dejar de enterarse:    OnVidasCambiadas.RemoveListener(MiMetodo);
    //   - Cuando algo cambia, avisamos a todos: OnVidasCambiadas.Invoke();
    // Ventaja: el Core no necesita saber quién está escuchando (un texto, un sonido...).
    public UnityEvent OnVidasCambiadas = new UnityEvent();
    public UnityEvent OnPuntosCambiados = new UnityEvent();

    public UnityEvent OnNivelCompletado = new UnityEvent();

    // Prepara una partida nueva. Se llama desde Inicializador_Intro al entrar en la escena Intro.
    // Las vidas dependen de la dificultad elegida en la escena Opciones.
    public void StartGame()
    {
        // switch: elige qué código ejecutar según el valor de una variable.
        // Cada "case" termina con break para no seguir ejecutando el siguiente.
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
