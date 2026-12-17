using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// =====================================================================================
// BloqueController: un ladrillo que se rompe a golpes de bola
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En el prefab Bloque. No se colocan bloques a mano en la escena: los crea
//   BloqueContainer leyendo el fichero de niveles (Levels.json).
//   Necesita un SpriteRenderer (para cambiarle el color) y un Collider2D (para que
//   la bola rebote en él).
//
// ¿CÓMO FUNCIONA?
//   - Cada bloque aguanta un número de golpes (viene del JSON) y su color indica cuántos le quedan.
//   - Cada golpe suma 10 puntos; romperlo suma 100 más.
//   - Si llevaba un power-up, lo suelta al romperse.
//   - Entre todos los bloques llevan la cuenta de cuántos quedan. Cuando se rompe el
//     último, se pasa al siguiente nivel.
//
// CONCEPTOS: variables static, OnCollisionEnter2D, Instantiate y Destroy, arrays,
//            métodos públicos para que otros scripts configuren el bloque.
// =====================================================================================
public class BloqueController : MonoBehaviour
{
    // static: esta variable NO es de cada bloque, es de la CLASE. Hay UNA sola para
    // todos los bloques, y todos la ven y la modifican. Por eso sirve como contador común.
    // Se usa escribiendo el nombre de la clase delante: BloqueController.NumeroBloquesRestantes
    // (Las variables normales, como _numeroDeGolpesRestantes, son distintas en cada bloque).
    public static int NumeroBloquesRestantes;

    // Golpes que le quedan a ESTE bloque.
    private int _numeroDeGolpesRestantes;

    private SpriteRenderer _spriteRenderer;

    // El prefab de power-up que soltará este bloque al romperse.
    // Si vale null, el bloque no lleva ninguno.
    private GameObject _powerUp;

    private void Awake()
    {
        this._spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // Cada bloque, al nacer, suma 1 al contador común.
        // Primero contamos y luego pintamos: si pintar fallara (un error), al menos el
        // contador ya estaría bien. Si un error ocurre en una línea, las de debajo
        // NO se ejecutan.
        BloqueController.NumeroBloquesRestantes++;

        // No pintamos en Awake porque el número de golpes nos lo dice BloqueContainer
        // DESPUÉS de crearnos (con EstablecerGolpesRestantes). Cuando llega Start ya lo sabemos.
        this.ColorBloqueSegunVida();
    }

    // Unity lo llama cuando algo CHOCA con el bloque.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Solo nos interesa la bola (podría chocar otra cosa).
        if (collision.gameObject.CompareTag("Bola"))
        {
            CoreSingleton.Instance.SumarPuntos(10);
            this._numeroDeGolpesRestantes--;
            this.ColorBloqueSegunVida();

            // ¿Era el último golpe?
            if (this._numeroDeGolpesRestantes <= 0)
            {
                // Si llevaba power-up, creamos una copia en la posición del bloque.
                // Instantiate(prefab, posición, rotación) crea un objeto nuevo en la escena.
                // Quaternion.identity significa "sin rotación".
                if (this._powerUp != null)
                {
                    Instantiate(this._powerUp, transform.position, Quaternion.identity);
                }

                // Destroy NO borra el objeto al instante: lo marca para borrarlo al final
                // de este frame. Por eso podemos seguir usando "this" en las líneas de abajo.
                Destroy(this.gameObject);
                this.ContarBloquesRestantes();
                CoreSingleton.Instance.SumarPuntos(100);
            }
        }
    }

    private void ContarBloquesRestantes()
    {
        BloqueController.NumeroBloquesRestantes--;

        // ¿Era el último bloque del nivel?
        if (BloqueController.NumeroBloquesRestantes <= 0)
        {
            // Borramos los power-ups que estén cayendo, para que no pasen al nivel siguiente.
            // FindObjectsByType busca TODOS los objetos de la escena con ese componente.
            // ToList() los convierte en una lista; ForEach ejecuta algo para cada elemento.
            // "x => Destroy(x.gameObject)" es una lambda: una función cortita escrita en el sitio.
            // Se lee: "para cada x, destruye su gameObject".
            List<PowerUpController> powerUps = GameObject.FindObjectsByType<PowerUpController>(FindObjectsSortMode.None).ToList();
            powerUps.ForEach(x => Destroy(x.gameObject));

            // Siguiente nivel: lo apuntamos en el Core y le pedimos al contenedor que lo monte.
            CoreSingleton.Instance.EstablecerNivel(CoreSingleton.Instance.Nivel + 1);
            BloqueContainer bloqueContainerGameObject = GameObject.FindAnyObjectByType<BloqueContainer>();
            bloqueContainerGameObject.MontarNivel();
        }
    }

    private void ColorBloqueSegunVida()
    {
        // El color depende de los golpes que le quedan. Los colores están en un array
        // en ColorHelper. Los arrays empiezan a contar en 0, así que:
        //   1 golpe  → posición 0 (rosa)
        //   2 golpes → posición 1 (naranja)
        //   ...      → golpes - 1
        // Mathf.Clamp(valor, min, max) nos asegura no salirnos del array:
        //   - Un bloque recién roto tiene 0 golpes → 0 - 1 = -1 → Clamp lo deja en 0.
        //   - Si en el JSON hubiera un bloque de 9 golpes y solo hay 6 colores, usaría el último.
        // Salirse de un array provoca un error (IndexOutOfRangeException) que corta el método.
        int indiceColor = Mathf.Clamp(this._numeroDeGolpesRestantes - 1, 0, ColorHelper.ColoresBloque.Length - 1);
        Color nuevoColor = ColorHelper.ColoresBloque[indiceColor];
        this._spriteRenderer.color = nuevoColor;
    }

    // Métodos públicos para que BloqueContainer configure el bloque nada más crearlo.
    // Así las variables siguen siendo private, pero se pueden establecer desde fuera de forma controlada.
    public void EstablecerGolpesRestantes(int numeroDeGolpes)
    {
        this._numeroDeGolpesRestantes = numeroDeGolpes;
    }

    public void AnadirPowerUp(GameObject prefabPowerUp)
    {
        this._powerUp = prefabPowerUp;
    }
}
