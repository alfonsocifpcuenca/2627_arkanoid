using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// =====================================================================================
// TextoDificultad: muestra la dificultad y la cambia al pulsar una tecla
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En un texto (TextMeshPro) de la escena Opciones. En el Inspector se elige la tecla.
//
// Cada pulsación pasa a la siguiente dificultad, dando la vuelta al llegar al final:
//   Facil → Normal → Dificil → Facil → ...
// La dificultad se guarda en el CoreSingleton para que siga ahí al volver a la Intro
// y al empezar a jugar.
// =====================================================================================
public class TextoDificultad : MonoBehaviour
{
    private TextMeshProUGUI _TextMeshProUGUI;

    // "Key" es un enum del Input System con todas las teclas. Al ser [SerializeField],
    // en el Inspector aparece un desplegable para elegirla, sin tocar el código.
    [SerializeField]
    private Key _teclaAPulsar;

    private void Awake()
    {
        this._TextMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        // Mostramos la dificultad actual nada más entrar en la escena.
        this.ActualizarTexto();
    }

    void Update()
    {
        // Keyboard.current[tecla] → el estado de esa tecla concreta.
        // wasPressedThisFrame: solo en el frame en que se pulsa. Con isPressed, mantener
        // la tecla pulsada cambiaría la dificultad en todos los frames, a toda velocidad.
        if (Keyboard.current[_teclaAPulsar].wasPressedThisFrame)
        {
            this.CambiarDificultad();
            this.ActualizarTexto();
        }
    }

    private void ActualizarTexto()
    {
        // Al meter un enum en un texto se muestra su nombre: "Dificultad: Normal".
        this._TextMeshProUGUI.text = $"Dificultad: {CoreSingleton.Instance.DificultadJuego}";
    }

    private void CambiarDificultad()
    {
        // Según la dificultad actual, ponemos la siguiente.
        switch (CoreSingleton.Instance.DificultadJuego)
        {
            case TipoDificultad.Facil:
                CoreSingleton.Instance.EstablecerDificultad(TipoDificultad.Normal);
                break;

            case TipoDificultad.Normal:
                CoreSingleton.Instance.EstablecerDificultad(TipoDificultad.Dificil);
                break;

            case TipoDificultad.Dificil:
                CoreSingleton.Instance.EstablecerDificultad(TipoDificultad.Facil);
                break;
        }
    }
}
