using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// =====================================================================================
// MoveController: movimiento de la pala y recogida de power-ups
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En el prefab Pala. Necesita en el mismo objeto:
//     - SpriteRenderer (para saber cuánto mide la pala).
//     - Un Collider2D (para que rebote la bola y para recoger power-ups).
//     - Rigidbody2D de tipo Kinematic: no le afectan la gravedad ni los golpes,
//       solo se mueve cuando nosotros la movemos por código.
//     - La etiqueta "Pala".
//   En la escena tiene que haber una pared con la etiqueta "ParedDerecha".
//
// ¿CÓMO FUNCIONA?
//   Cada frame mira las flechas del teclado, mueve la pala y, si se pasa de los límites
//   (las paredes), la vuelve a colocar justo en el límite.
//
// CONCEPTOS: Update y Time.deltaTime, Transform (position y localScale), bounds de un
//            sprite, triggers, jerarquía padre/hijo.
// =====================================================================================
public class MoveController : MonoBehaviour
{
    // Velocidad de la pala en unidades por segundo. Se ajusta en el Inspector.
    [SerializeField]
    private float _velocidad;

    // Hasta qué X puede llegar el centro de la pala sin meterse en la pared.
    // Se calcula en RecalcularLimites().
    private float _limite;

    private GameObject _paredDerecha;

    private SpriteRenderer _spriteRenderer;

    // Escala con la que empieza la pala (la que tiene en el prefab/escena), para poder
    // volver a ella cuando se pierde el power-up de tamaño. Así no escribimos números
    // "mágicos" como (2, 0.25, 1): si alguien cambia el prefab, el código sigue funcionando.
    private Vector3 _escalaOriginal;

    private Coroutine _sizeCoroutine;

    private void Awake()
    {
        // Awake: nos preparamos a nosotros mismos (guardar componentes y valores iniciales).
        this._spriteRenderer = GetComponent<SpriteRenderer>();
        this._escalaOriginal = this.transform.localScale;

        // Buscamos la pared derecha por su etiqueta.
        this._paredDerecha = this.GetParedDerecha();
    }

    void Start()
    {
        this.RecalcularLimites();
    }

    void Update()
    {
        // direccion valdrá: 1 (derecha), -1 (izquierda) o 0 (quieta, o las dos pulsadas).
        float direccion = 0f;

        // isPressed (y no wasPressedThisFrame) porque queremos que se mueva MIENTRAS
        // se mantiene la tecla pulsada, no solo en el momento de pulsarla.
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            direccion = direccion + 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            direccion = direccion - 1f;
        }

        // MOVER: posición nueva = posición actual + desplazamiento.
        //   Vector3.right  → (1, 0, 0), hacia la derecha.
        //   Time.deltaTime → segundos que han pasado desde el frame anterior (p. ej. 0,016 a 60 fps).
        // ¿Por qué deltaTime? Sin él, un ordenador que va a 120 fps movería la pala el doble
        // de rápido que uno a 60 fps. Con él, la pala recorre "_velocidad" unidades por SEGUNDO
        // en cualquier ordenador. Además, en pausa (timeScale = 0) deltaTime vale 0 y la pala no se mueve.
        this.transform.position = this.transform.position + (Vector3.right * Time.deltaTime * this._velocidad * direccion);

        // LIMITAR: si se ha pasado de la pared, la colocamos justo en el límite.
        // No se puede cambiar solo la x de transform.position: hay que crear un Vector3 nuevo
        // copiando la y y la z que ya tenía.
        if (this.transform.position.x > this._limite)
            this.transform.position = new Vector3(this._limite, this.transform.position.y, this.transform.position.z);

        // Usamos -_limite para la pared izquierda: suponemos que el campo está centrado en x = 0
        // (la pared izquierda está a la misma distancia del centro que la derecha).
        if (this.transform.position.x < -this._limite)
            this.transform.position = new Vector3(-this._limite, this.transform.position.y, this.transform.position.z);
    }

    private GameObject GetParedDerecha()
    {
        return GameObject.FindGameObjectWithTag("ParedDerecha");
    }

    // Calcula hasta dónde se puede mover el centro de la pala.
    // Hay que volver a calcularlo cada vez que la pala cambia de tamaño.
    public void RecalcularLimites()
    {
        SpriteRenderer spriteRenderer = this._paredDerecha.GetComponent<SpriteRenderer>();

        // bounds es la "caja" que ocupa el sprite en el mundo:
        //   bounds.min.x  → su borde izquierdo
        //   bounds.size.x → su ancho
        // El centro de la pala puede llegar hasta el borde izquierdo de la pared
        // MENOS media pala (si no, media pala se metería dentro de la pared).
        this._limite = spriteRenderer.bounds.min.x - (this._spriteRenderer.bounds.size.x / 2);
    }

    // Unity llama a este método cuando un collider marcado como "Is Trigger" se mete
    // dentro del nuestro. Un trigger no rebota: solo AVISA de que algo ha entrado.
    // Los power-ups son triggers, por eso usamos OnTriggerEnter2D y no OnCollisionEnter2D.
    public void OnTriggerEnter2D(Collider2D collision)
    {
        // ¿Lo que ha entrado es un power-up?
        if (collision.gameObject.CompareTag("PowerUp"))
        {
            // No sabemos (ni nos importa) QUÉ power-up es: todos heredan de PowerUpController
            // y todos tienen el método Aplicar. Cada uno hará lo suyo (ver PowerUpController.cs).
            PowerUpController powerUpController = collision.gameObject.GetComponent<PowerUpController>();
            powerUpController.Aplicar(this.gameObject);

            // Una vez recogido, el power-up desaparece.
            Destroy(collision.gameObject);
        }
    }

    // La llama el power-up de tamaño (PowerUpSizeUpController).
    public void IncrementarTamano()
    {
        // Si la corrutina está lanzada la paramos y la lanzamos nuevamente. De este modo nos aseguramos
        // que si cogemos dos PowerUps de aumentar tamaño el tiempo de duración será el doble, o dicho de otro modo
        // son N segundos desde que cogemos el último PowerUp de este tipo
        if (this._sizeCoroutine != null)
            StopCoroutine(this._sizeCoroutine);

        // La pala pasa a medir 1,3 veces su ancho original (la altura no cambia).
        this._sizeCoroutine = StartCoroutine(IncrementarTamanoCoroutine());
    }

    // Corrutina
    private IEnumerator IncrementarTamanoCoroutine() {
        // Cambiamos la escala de la pala
        this.CambiarEscala(new Vector3(this._escalaOriginal.x * 1.3f, this._escalaOriginal.y, this._escalaOriginal.z));

        // Devolvemos el control a Unity con la condición de volver a este punto en 5 segundos
        yield return new WaitForSeconds(5);

        // Cambiamos la escala una vez vuelve la ejecución a este punto (tras 5 segundos)
        this.CambiarEscala(this._escalaOriginal);
    }


    // La llama la zona de muerte al perder una vida: la pala vuelve a su tamaño normal.
    public void ResetPala()
    {
        this.CambiarEscala(this._escalaOriginal);
    }

    // Todos los cambios de tamaño pasan por aquí, para no repetir código.
    private void CambiarEscala(Vector3 nuevaEscala)
    {
        // PROBLEMA: cuando la bola está pegada a la pala, es su HIJA. Un hijo hereda la
        // escala de su padre: si estiramos la pala a lo ancho, la bola también se estiraría
        // y dejaría de ser redonda.
        // SOLUCIÓN: la soltamos un momento, cambiamos la escala y la volvemos a enganchar.

        // GetComponentInChildren busca el componente en los hijos. Si la bola no está
        // pegada (va volando), no es hija y devuelve null.
        BolaController bola = GetComponentInChildren<BolaController>();
        if (bola != null)
            // SetParent(null, true): quitar el padre. El "true" significa "mantén la posición,
            // rotación y tamaño que tiene ahora en el mundo".
            bola.transform.SetParent(null, true);

        this.transform.localScale = nuevaEscala;

        if (bola != null)
            // La volvemos a hacer hija. Con "true", Unity ajusta su escala local para que
            // en el mundo siga teniendo el mismo tamaño que antes.
            bola.transform.SetParent(this.transform, true);

        // Con otro tamaño, el punto donde la pala toca la pared también cambia.
        this.RecalcularLimites();
    }
}
