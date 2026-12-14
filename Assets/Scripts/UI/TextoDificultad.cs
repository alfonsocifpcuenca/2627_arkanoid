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
        this._TextMeshProUGUI.text = $"Dificultad: {CoreSingleton.Instance.DificultadJuego}";
    }

    private void CambiarDificultad()
    {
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
