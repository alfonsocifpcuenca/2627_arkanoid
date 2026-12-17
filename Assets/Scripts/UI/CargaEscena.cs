using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// =====================================================================================
// CargaEscena: cambia de escena al pulsar una tecla
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En cualquier objeto de las escenas de menú. Es REUTILIZABLE: el mismo script sirve
//   para todas las escenas, porque la tecla y la escena se eligen en el Inspector.
//   Ejemplo, en la Intro hay dos:  Enter → "Play"   y   Tab → "Opciones".
//
// IMPORTANTE: para poder cargar una escena por su nombre, tiene que estar añadida a la
// lista de escenas en File > Build Profiles (en versiones antiguas, Build Settings).
// =====================================================================================
public class CargaEscena : MonoBehaviour
{
    // Nombre EXACTO de la escena a cargar (mayúsculas incluidas).
    [SerializeField]
    private string _nombreEscenaACargar;

    // Tecla que hay que pulsar. En el Inspector aparece como un desplegable.
    [SerializeField]
    private Key _teclaAPulsar;


    void Update()
    {
        // wasPressedThisFrame: solo el frame en que se pulsa la tecla.
        // Con isPressed, si el jugador mantiene la tecla, se intentaría cargar la escena
        // en cada frame, y si la escena siguiente usa la misma tecla, ¡también la saltaría!
        if (Keyboard.current[this._teclaAPulsar].wasPressedThisFrame)
        {
            CargarEscena();
        }
    }

    private void CargarEscena()
    {
        // SceneManager.LoadScene destruye todo lo de la escena actual (salvo lo marcado
        // con DontDestroyOnLoad, como el CoreSingleton) y carga la nueva.
        SceneManager.LoadScene(this._nombreEscenaACargar);
    }
}
