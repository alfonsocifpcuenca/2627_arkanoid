using TMPro;
using UnityEngine;

// =====================================================================================
// TextoVidas: muestra las vidas en pantalla
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En un objeto de texto de la interfaz (UI > Text - TextMeshPro), dentro del Canvas.
//
// ¿CÓMO SE ENTERA DE QUE HAN CAMBIADO LAS VIDAS?
//   Con un EVENTO. En lugar de preguntar al Core en cada frame "¿han cambiado?",
//   nos apuntamos a su lista de avisos (OnVidasCambiadas) y él nos llama cuando cambian.
//   Comparado con TextoPuntos y TextoNivel, que preguntan en cada Update:
//     - Preguntar en cada frame: sencillo, pero repite trabajo 60 veces por segundo
//       aunque no haya cambiado nada.
//     - Evento: solo se trabaja cuando de verdad cambia algo.
// =====================================================================================
public class TextoVidas : MonoBehaviour
{
    // El componente de texto de TextMeshPro para la interfaz (UGUI = dentro de un Canvas).
    private TextMeshProUGUI _textMeshProUGUI;

    private void Awake()
    {
        this._textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    // OnEnable: Unity lo llama cada vez que el objeto se ACTIVA (al aparecer y al volver a
    // activarlo). OnDisable: cada vez que se DESACTIVA o se destruye (por ejemplo, al
    // cambiar de escena).
    //
    // REGLA DE ORO: lo que me SUSCRIBO en OnEnable, me lo DESUSCRIBO en OnDisable.
    // ¿Por qué? El Core vive para siempre (DontDestroyOnLoad), pero este texto se destruye
    // al cambiar de escena. Si no nos borramos de la lista, el Core seguiría guardando
    // un aviso a un texto que ya no existe, y en cada partida se acumularía uno más.
    private void OnEnable()
    {
        // Nos apuntamos: "cuando cambien las vidas, llama a mi método ActualizaTexto".
        // Ojo: se pasa el NOMBRE del método, sin paréntesis (no lo estamos llamando ahora).
        CoreSingleton.Instance.OnVidasCambiadas.AddListener(ActualizaTexto);

        // Y lo pintamos ya una vez, para no esperar al primer cambio.
        this.ActualizaTexto();
    }

    private void OnDisable()
    {
        // Comprobamos con "Existe" (y no con Instance) porque, al cerrar el juego, el Core
        // puede haberse destruido ya, y usar Instance crearía uno nuevo.
        if (CoreSingleton.Existe)
            CoreSingleton.Instance.OnVidasCambiadas.RemoveListener(ActualizaTexto);
    }

    private void ActualizaTexto()
    {
        // $"..." es una cadena interpolada: lo que va entre { } se sustituye por su valor.
        this._textMeshProUGUI.text = $"Vidas: {CoreSingleton.Instance.Vidas}";
    }
}
