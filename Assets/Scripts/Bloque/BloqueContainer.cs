using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// =====================================================================================
// BloqueContainer: construye cada nivel a partir del fichero Levels.json
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En un GameObject vacío de la escena Play, colocado donde debe ir el PRIMER bloque
//   (arriba a la izquierda). Los bloques se crean como hijos suyos.
//   En el Inspector hay que arrastrar:
//     - Text Asset    → el fichero Data/Levels.json
//     - Bloque Base   → el prefab Bloque
//     - Posibles Power Up → los prefabs de power-up que pueden aparecer
//
// ¿POR QUÉ LOS NIVELES EN UN JSON?
//   Separar los DATOS (cómo es cada nivel) del CÓDIGO (cómo se monta un nivel).
//   Para hacer un nivel nuevo no hay que programar ni crear escenas: basta con
//   añadir una entrada al JSON. Un diseñador sin saber programar podría hacerlo.
//
// FORMATO DE CADA NIVEL EN EL JSON:
//   { "name": "Earth", "level": 1, "blocks": [ [0,0,2,0], [1,1,1,1] ] }
//   Cada fila de "blocks" es una fila de bloques. Cada número es un bloque:
//   0 = hueco vacío, 1 = bloque de 1 golpe, 2 = bloque de 2 golpes...
//
// CONCEPTOS: TextAsset, JSON y deserialización, prefabs e Instantiate, bucles anidados,
//            LINQ, aleatoriedad con pesos.
// =====================================================================================
public class BloqueContainer : MonoBehaviour
{
    // Un TextAsset es cualquier fichero de texto (.json, .txt...) arrastrado al Inspector.
    // Con _textAsset.text obtenemos todo su contenido como un string.
    [SerializeField]
    private TextAsset _textAsset;

    // El prefab del que haremos copias para cada bloque.
    [SerializeField]
    private GameObject _bloqueBase;

    // Lista de prefabs de power-up que pueden aparecer. List<T> es como un array pero
    // puede crecer o encoger. Se rellena en el Inspector.
    [SerializeField]
    private List<GameObject> _posiblesPowerUp = new List<GameObject>();

    // Suma de las probabilidades de todos los power-ups (ver CalcularProbabilidadTotal).
    private float _probabilidadTotalDeObtenerPU = 0f;

    // Todos los niveles leídos del JSON.
    private List<NivelData> _niveles;

    private void Awake()
    {
        // DESERIALIZAR: convertir el texto JSON en objetos de C#.
        // JsonConvert (librería Newtonsoft.Json) lee el texto y crea una List<NivelData>,
        // rellenando cada NivelData con los campos del JSON que tengan el MISMO nombre
        // (name, level, blocks). Ver NivelData.cs.
        this._niveles = JsonConvert.DeserializeObject<List<NivelData>>(this._textAsset.text);
        CalcularProbabilidadTotal();
    }

    private void Start()
    {
        // ¿Por qué en Start y no en Awake?
        // MontarNivel llama a la bola (ResetBola), y la bola prepara su Rigidbody2D en su
        // propio Awake. Unity NO garantiza en qué orden se ejecutan los Awake de objetos
        // distintos: si el nuestro fuera antes que el de la bola, la bola aún no estaría
        // lista y daría error (NullReferenceException).
        // En cambio, cuando llega cualquier Start, TODOS los Awake ya se han ejecutado.
        // REGLA: en Awake me preparo yo; en Start hablo con los demás.
        MontarNivel();
    }

    private void CalcularProbabilidadTotal()
    {
        // Sumamos la probabilidad de cada power-up. Por ejemplo:
        //   SizeUp 0.15 + 1Up 0.05 = 0.20 → un 20% de los bloques llevará algún power-up.
        // "var" deja que C# deduzca el tipo solo (aquí sería GameObject).
        foreach (var goPu in this._posiblesPowerUp)
        {
            // GetComponent también funciona sobre un prefab, sin que esté en la escena.
            var powerUpController = goPu.GetComponent<PowerUpController>();
            if (powerUpController != null)
                this._probabilidadTotalDeObtenerPU += powerUpController.Probabilidad;
        }
    }


    // Monta el nivel que indique el Core. Es public porque también la llama
    // BloqueController cuando se rompe el último bloque.
    public void MontarNivel()
    {
        // Ponemos el contador común a 0: cada bloque nuevo sumará 1 en su Start.
        BloqueController.NumeroBloquesRestantes = 0;

        // Devolvemos la bola a la pala. "?." → solo si se ha encontrado una bola.
        BolaController bolaController = GameObject.FindAnyObjectByType<BolaController>();
        bolaController?.ResetBola();

        // LINQ: buscar en la lista el nivel cuyo número coincide con el del Core.
        //   Where(x => condición) → se queda con los elementos que cumplen la condición.
        //   FirstOrDefault()      → el primero de ellos, o null si no hay ninguno.
        NivelData nivelACargar = this._niveles.Where(x => x.level == CoreSingleton.Instance.Nivel).FirstOrDefault();

        // Si no existe ese nivel es que ya hemos pasado el último: ¡hemos ganado!
        if (nivelACargar == null)
        {
            SceneManager.LoadScene("Win");
        }
        else
        {
            // Recorremos la matriz de bloques: un bucle para las filas y, dentro,
            // otro para las columnas de cada fila (bucles ANIDADOS).
            // blocks es un "array de arrays": blocks[fila][columna]
            for (int fila = 0; fila < nivelACargar.blocks.Length; fila++)
            {
                for (int columna = 0; columna < nivelACargar.blocks[fila].Length; columna++)
                {
                    int valorBloque = nivelACargar.blocks[fila][columna];

                    // 0 = hueco, no se crea nada
                    if (valorBloque > 0)
                    {
                        // Creamos una copia del prefab como HIJA de este objeto (this.transform).
                        GameObject nuevoBloque = Instantiate(this._bloqueBase, this.transform);

                        // La colocamos según su fila y columna, RELATIVO al contenedor (localPosition):
                        //   cada columna, 1 unidad a la derecha;
                        //   cada fila, 0,5 unidades hacia abajo (por eso el signo menos).
                        // Si cambias el tamaño del prefab Bloque, ajusta estos números.
                        nuevoBloque.transform.localPosition = new Vector3(0 + columna, (0 + fila) * -0.5f);

                        // Configuramos el bloque recién creado.
                        BloqueController bloqueController = nuevoBloque.GetComponent<BloqueController>();
                        bloqueController.EstablecerGolpesRestantes(valorBloque);

                        // ¿LLEVA POWER-UP? Se decide en dos pasos.
                        // PASO 1: ¿lleva alguno? Random.value da un número al azar entre 0 y 1.
                        //   Si la probabilidad total es 0.20, saldrá <= 0.20 un 20% de las veces.
                        var random = Random.value;
                        if (random <= this._probabilidadTotalDeObtenerPU)
                        {
                            // PASO 2: ¿cuál? Sorteo "con pesos", como una ruleta en la que
                            // cada power-up ocupa un trozo proporcional a su probabilidad:
                            //   [---- SizeUp 0.15 ----][- 1Up 0.05 -]
                            //   0                    0.15          0.20
                            // Tiramos un número entre 0 y el total y vamos restando el trozo
                            // de cada power-up. Aquel con el que el número llega a 0 o menos
                            // es el elegido. El SizeUp saldrá 3 veces más que el 1Up.
                            float probabilidadPowerUp = Random.Range(0f, this._probabilidadTotalDeObtenerPU);

                            foreach (GameObject powerUpPosible in this._posiblesPowerUp)
                            {
                                probabilidadPowerUp -= powerUpPosible.GetComponent<PowerUpController>().Probabilidad;
                                if (probabilidadPowerUp <= 0f)
                                {
                                    bloqueController.AnadirPowerUp(powerUpPosible);
                                    // break: sale del foreach, ya hemos elegido.
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
