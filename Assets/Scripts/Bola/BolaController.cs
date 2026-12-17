using UnityEngine;
using UnityEngine.InputSystem;

// =====================================================================================
// BolaController: lanzamiento y rebotes de la bola
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En el prefab Bola. Necesita en el mismo objeto:
//     - Rigidbody2D de tipo Dynamic, con Gravity Scale = 0 (si no, la bola caería sola).
//     - Un Collider2D (CircleCollider2D) con el material BolaMaterial2D:
//       friction = 0 y bounciness = 1 → rebota sin perder velocidad.
//     - La etiqueta (Tag) "Bola", que usan los bloques y la zona de muerte para reconocerla.
//
// ¿CÓMO FUNCIONA?
//   1. Al empezar, la bola es HIJA de la pala: se mueve con ella sin hacer nada.
//   2. Al pulsar Espacio la soltamos (deja de ser hija) y le damos una velocidad.
//   3. A partir de ahí la mueve el motor de física: los rebotes en paredes y bloques
//      los calcula Unity solo, gracias al material físico.
//   4. Al chocar con la pala calculamos nosotros la dirección de salida (ver OnCollisionEnter2D).
//
// CONCEPTOS: ciclo de vida (Awake, Start, Update, FixedUpdate), Rigidbody2D, vectores,
//            jerarquía padre/hijo, colisiones, nuevo Input System, #if UNITY_EDITOR.
// =====================================================================================
public class BolaController : MonoBehaviour
{

    public static int NumeroBolas = 0;

    // Velocidad de la bola en unidades por segundo. No es [SerializeField] porque no la
    // elegimos en el Inspector: la calculamos en Start() según la dificultad.
    private float _velocidad;

    // Referencia a la pala, para poder volver a "pegar" la bola a ella (ver ResetBola).
    private GameObject _goPala;

    // [SerializeField] hace que una variable private aparezca en el Inspector.
    // Es mejor que ponerla public: la podemos ajustar en Unity, pero ningún otro script
    // puede cambiarla por accidente.
    // Aquí guardamos dónde se coloca la bola respecto a la pala cuando está pegada a ella.
    [SerializeField]
    private Vector3 _posicionInicial;

    // Parte vertical mínima de la dirección de la bola (0 = totalmente horizontal, 1 = vertical).
    // Sirve para que la bola no se quede rebotando de pared a pared casi en horizontal,
    // sin subir ni bajar nunca (ver CorregirDireccion). Se puede ajustar en el Inspector.
    [SerializeField]
    private float _componenteVerticalMinima = 0.2f;

    // Componente de física de la bola. Lo guardamos en una variable para no tener que
    // buscarlo con GetComponent cada vez (buscar componentes cuesta tiempo).
    // Si no se pone "private" ni "public", C# lo considera private.
    Rigidbody2D _rigidbody2D;

    // ¿Se ha lanzado ya la bola? false = sigue pegada a la pala esperando el Espacio.
    public bool EstaLanzada = false;


    // ----------------------------------------------------------------------------------
    // CICLO DE VIDA: Unity llama a estos métodos solo; nosotros nunca los llamamos.
    //   Awake  → una vez, nada más aparecer el objeto. Para prepararse UNO MISMO.
    //   Start  → una vez, antes del primer Update. Para hablar con OTROS objetos
    //            (cuando llega Start, todos los objetos de la escena ya han hecho su Awake).
    //   Update → una vez por cada frame (imagen) que dibuja el juego. Para leer el teclado.
    //   FixedUpdate → a intervalos fijos (50 veces por segundo por defecto). Para la física.
    // ----------------------------------------------------------------------------------

    private void Awake()
    {
        // GetComponent<T>() busca un componente de tipo T en ESTE mismo GameObject.
        this._rigidbody2D = GetComponent<Rigidbody2D>();

        this._goPala = this.GetPala();
        BolaController.NumeroBolas++;
    }

    private void Start()
    {
        // La velocidad depende de la dificultad elegida en el menú de Opciones,
        // que está guardada en el CoreSingleton.
        switch (CoreSingleton.Instance.DificultadJuego)
        {
            case TipoDificultad.Normal:
                this._velocidad = 8;
                break;
            case TipoDificultad.Facil:
                this._velocidad = 4;
                break;
            case TipoDificultad.Dificil:
                this._velocidad = 12;
                break;
        }
    }

    private GameObject GetPala()
    {
        // Busca en la escena el primer objeto con la etiqueta "Pala".
        // Las etiquetas se crean y asignan en el Inspector (desplegable "Tag", arriba).
        return GameObject.FindGameObjectWithTag("Pala");
    }

    private void Update()
    {
        // Time.timeScale es la "velocidad del tiempo" del juego: 1 = normal, 0 = parado.
        // El menú de pausa lo pone a 0. Eso congela la física y Time.deltaTime, pero
        // Update SE SIGUE EJECUTANDO. Por eso, si no lo comprobamos, se podría lanzar
        // la bola con el juego en pausa.
        // "return" sale del método: lo que hay debajo no se ejecuta en este frame.
        if (Time.timeScale == 0f)
            return;

        // Keyboard.current es el teclado (nuevo Input System).
        //   wasPressedThisFrame → true SOLO en el frame en que se pulsa la tecla.
        //   isPressed           → true en TODOS los frames mientras se mantiene pulsada.
        // Aquí queremos lanzar una sola vez, así que usamos wasPressedThisFrame.
        // "!" significa NO: "!this._estaLanzada" = "si todavía no está lanzada".
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !this.EstaLanzada)
        {
            this.EstaLanzada = true;

            // La dejamos "huérfana": deja de ser hija de la pala y ya no se mueve con ella.
            this.transform.parent = null;

            // La lanzamos hacia arriba a la derecha.
            // new Vector2(1, 1) apunta en diagonal, pero mide más de 1 (mide √2 ≈ 1,41).
            // .normalized lo convierte en un vector que mide exactamente 1 (solo dirección).
            // Multiplicado por _velocidad, la bola sale siempre con la misma rapidez.
            this._rigidbody2D.linearVelocity = new Vector2(1, 1).normalized * this._velocidad;
        }

#if UNITY_EDITOR
        // Esto es una "directiva del compilador": el código entre #if UNITY_EDITOR y #endif
        // solo existe cuando jugamos dentro del editor de Unity. En el juego final (la build)
        // desaparece, así que el jugador nunca podrá usar este truco.
        // TRUCO DE PRUEBAS: con la tecla 1 la bola sale en horizontal, para comprobar
        // que CorregirDireccion() funciona.
        if (Keyboard.current.digit1Key.wasPressedThisFrame && this.EstaLanzada)
        {
            this._rigidbody2D.linearVelocity = new Vector2(3, 0).normalized * this._velocidad;
        }
#endif
    }

    // Lo que tiene que ver con la física (velocidades, fuerzas) se hace en FixedUpdate,
    // porque es el ritmo al que Unity calcula la física.
    private void FixedUpdate()
    {
        if (this.EstaLanzada)
            this.CorregirDireccion();
    }

    // Evita que la bola se quede rebotando de lado a lado casi en horizontal para siempre.
    private void CorregirDireccion()
    {
        // La dirección es la velocidad "normalizada" (medida 1). Sus partes:
        //   direccion.x → cuánto va hacia los lados (-1 izquierda ... 1 derecha)
        //   direccion.y → cuánto va hacia arriba o abajo (-1 abajo ... 1 arriba)
        Vector2 direccion = this._rigidbody2D.linearVelocity.normalized;

        // ¿Va demasiado horizontal? Mathf.Abs quita el signo (Abs(-0.1) = 0.1), porque nos da
        // igual que suba o baje: solo nos importa que lo haga lo suficiente.
        // OJO: comparar un decimal (float) con "== 0" casi nunca funciona: por redondeos,
        // la Y puede valer 0.0001 y la bola estaría "casi" en horizontal igualmente.
        if (Mathf.Abs(direccion.y) < this._componenteVerticalMinima)
        {
            // Conservamos el sentido en que iba la bola: derecha (+1) o izquierda (-1),
            // arriba (+1) o abajo (-1).
            // "condición ? A : B" es un if en una línea: si se cumple vale A; si no, vale B.
            float signoX = direccion.x >= 0f ? 1f : -1f;
            float signoY = direccion.y >= 0f ? 1f : -1f;

            // Ponemos la Y mínima permitida y calculamos qué X hace falta para que la
            // dirección siga midiendo 1 (Pitágoras: x² + y² = 1  →  x = √(1 - y²)).
            // Así la bola cambia de ángulo pero NO de velocidad.
            float y = this._componenteVerticalMinima;
            float x = Mathf.Sqrt(1f - y * y);

            this._rigidbody2D.linearVelocity = new Vector2(signoX * x, signoY * y) * this._velocidad;
        }
    }

    // Vuelve a dejar la bola pegada a la pala y parada. Es public porque la llaman otros
    // scripts: ZonaMuerteController (al perder una vida) y BloqueContainer (al cambiar de nivel).
    public void ResetBola()
    {
        // Vector2.zero es (0, 0): la paramos del todo.
        this._rigidbody2D.linearVelocity = Vector2.zero;

        // La hacemos hija de la pala otra vez, para que se mueva con ella.
        this.transform.parent = this._goPala.transform;

        // localPosition es la posición RELATIVA AL PADRE (la pala), no la posición en el mundo.
        this.transform.localPosition = this._posicionInicial;

        this.EstaLanzada = false;
    }


    // Unity llama a este método cuando la bola CHOCA con otro collider
    // (los dos colliders con "Is Trigger" desactivado). En "collision" viene la información
    // del choque: con qué objeto, en qué punto, etc.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // CompareTag es la forma recomendada de mirar la etiqueta (más rápida que tag == "Pala").
        if (collision.gameObject.CompareTag("Pala"))
        {
            // IDEA: el ángulo de salida depende de en qué parte de la pala golpea la bola.
            //   Golpe en el centro    → sale recta hacia arriba.
            //   Golpe cerca del borde → sale muy inclinada hacia ese lado.
            // Así el jugador puede "apuntar" moviendo la pala.

            float posicionXBola = this.transform.position.x;
            float posicionXPala = collision.gameObject.transform.position.x;

            // Distancia de la bola al centro de la pala (negativa si golpea a la izquierda).
            float xRelativa = posicionXBola - posicionXPala;

            // La dividimos entre la mitad del ancho de la pala para tener un valor de -1 a 1:
            //   -1 = borde izquierdo, 0 = centro, 1 = borde derecho.
            float xDireccion = xRelativa / (collision.collider.bounds.size.x / 2);

            // Mathf.Clamp(valor, min, max) obliga a que el valor quede entre min y max.
            // Limitamos a ±0.8 para que la bola nunca salga demasiado tumbada.
            float xDireccionNormalizada = Mathf.Clamp(xDireccion, -0.8f, 0.8f);

            // Siempre hacia arriba (y = 1) y hacia el lado que toque. Normalizamos para que
            // la velocidad sea la misma salga con el ángulo que salga.
            Vector2 nuevaDireccion = new Vector2(xDireccionNormalizada, 1f).normalized;

            this._rigidbody2D.linearVelocity = nuevaDireccion * this._velocidad;
        }
    }
}
