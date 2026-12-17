using UnityEngine;
using UnityEngine.InputSystem;

// =====================================================================================
// PauseController: pausa y reanuda el juego con una tecla
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En el prefab PauseController, que lleva su propio Canvas con el panel de pausa.
//   En el Inspector hay que indicar:
//     - Pause Panel → el panel que se muestra al pausar (debe empezar DESACTIVADO).
//     - Key         → la tecla de pausa (en la escena Play es la P).
//   OJO: en el prefab la tecla está en "None". Si lo usas en otra escena, elige una.
//
// ¿CÓMO SE PAUSA UN JUEGO EN UNITY?
//   Con Time.timeScale, la "velocidad del tiempo":
//     1 = normal, 0.5 = cámara lenta, 0 = parado.
//   Con timeScale = 0:
//     - La física se detiene (la bola y los power-ups se quedan quietos).
//     - Time.deltaTime vale 0 (lo que se mueve con deltaTime, como la pala, se para).
//     - PERO Update se sigue ejecutando. Por eso este script puede seguir leyendo la
//       tecla para quitar la pausa... y por eso BolaController comprueba la pausa antes
//       de dejar lanzar la bola.
// =====================================================================================
public class PauseController : MonoBehaviour
{
    [SerializeField]
    private GameObject _pausePanel;

    [SerializeField]
    private Key _key;

    private bool _estaPausado = false;

    void Update()
    {
        if (Keyboard.current[this._key].wasPressedThisFrame)
        {
            // Invertimos el valor: si era true pasa a false, y al revés.
            // Así la misma tecla sirve para pausar y para reanudar.
            this._estaPausado = !this._estaPausado;

            if (this._estaPausado)
            {
                Time.timeScale = 0f;
                // SetActive(true/false) muestra u oculta un GameObject (y todos sus hijos).
                this._pausePanel.SetActive(true);
            }
            else
            {
                Time.timeScale = 1f;
                this._pausePanel.SetActive(false);
            }
        }
    }

    // PARA PENSAR: timeScale NO vuelve a 1 solo al cambiar de escena. Si algún día añades
    // una opción "volver al menú" desde la pausa, ¿qué pasaría al empezar otra partida?
}
