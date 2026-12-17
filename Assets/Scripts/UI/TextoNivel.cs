using TMPro;
using UnityEngine;

// =====================================================================================
// TextoNivel: muestra el número de nivel en pantalla
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En un objeto de texto de la interfaz (UI > Text - TextMeshPro), dentro del Canvas.
//
// Igual que TextoPuntos: pregunta al Core en cada frame. El nivel solo cambia al
// terminar un nivel, así que casi siempre reescribe el mismo texto.
//
// EJERCICIO: crea en el Core un evento OnNivelCambiado (como OnVidasCambiadas) y
// haz que este script solo actualice el texto cuando cambie el nivel.
// =====================================================================================
public class TextoNivel : MonoBehaviour
{
    private TextMeshProUGUI _textMeshProUGUI;

    private void Awake()
    {
        // GetComponent busca el componente de texto en este mismo objeto.
        this._textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        // Cambiar el texto desde el código: basta con asignar un string a .text
        this._textMeshProUGUI.text = $"Nivel: {CoreSingleton.Instance.Nivel}";
    }
}
