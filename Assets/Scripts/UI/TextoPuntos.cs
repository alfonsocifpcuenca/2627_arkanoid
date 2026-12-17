using TMPro;
using UnityEngine;

// =====================================================================================
// TextoPuntos: muestra los puntos en pantalla
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En un objeto de texto de la interfaz (UI > Text - TextMeshPro), dentro del Canvas.
//
// Este script PREGUNTA al Core en cada frame cuántos puntos hay y reescribe el texto.
// Es la forma más sencilla, pero repite el trabajo 60 veces por segundo aunque los
// puntos no hayan cambiado (y cada vez crea un string nuevo que luego hay que limpiar).
//
// EJERCICIO: TextoVidas hace lo mismo con un EVENTO, que solo trabaja cuando algo
// cambia. Crea en el Core un evento OnPuntosCambiados y haz que este script lo use.
// =====================================================================================
public class TextoPuntos : MonoBehaviour
{
    private TextMeshProUGUI _textMeshProUGUI;

    private void Awake()
    {
        this._textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        CoreSingleton.Instance.OnPuntosCambiados.AddListener(ActualizaTexto);
        this.ActualizaTexto();

    }

    private void OnDisable()
    {
        if (CoreSingleton.Existe)
            CoreSingleton.Instance.OnPuntosCambiados.RemoveListener(ActualizaTexto);
    }

    private void ActualizaTexto()
    {
        // $"..." es una cadena interpolada: lo que va entre { } se sustituye por su valor.
        this._textMeshProUGUI.text = $"{CoreSingleton.Instance.Puntos} puntos";
    }
}
