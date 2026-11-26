using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TextoDificultad : MonoBehaviour
{
    private TextMeshProUGUI _TextMeshProUGUI;
    [SerializeField]
    private Key _teclaAPulsar;

    private void Awake()
    {
        this._TextMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        this.ActualizarTexto();
    }
        
    void Update()
    {
        if (Keyboard.current[_teclaAPulsar].wasPressedThisFrame)
        {
            this.CambiarDificultad();
            this.ActualizarTexto();
        }
    }

    private void ActualizarTexto()
    {
        this._TextMeshProUGUI.text = $"Dificultad: {Core.DificultadJuego}";
    }

    private void CambiarDificultad()
    {
        switch (Core.DificultadJuego)
        {
            case TipoDificultad.Facil:
                Core.EstablecerDificultad(TipoDificultad.Normal);
                break;

            case TipoDificultad.Normal:
                Core.EstablecerDificultad(TipoDificultad.Dificil);
                break;

            case TipoDificultad.Dificil:
                Core.EstablecerDificultad(TipoDificultad.Facil);
                break;

        }
    }
}
