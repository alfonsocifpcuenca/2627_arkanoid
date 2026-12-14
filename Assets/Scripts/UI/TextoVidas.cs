using TMPro;
using UnityEngine;

public class TextoVidas : MonoBehaviour
{
    private TextMeshProUGUI _textMeshProUGUI;

    private void Awake()
    {
        this._textMeshProUGUI = GetComponent<TextMeshProUGUI>();
        
    }

    private void Start()
    {
        CoreSingleton.Instance.OnVidasCambiadas.AddListener(ActualizaTexto);
        this.ActualizaTexto();
    }

    private void ActualizaTexto()
    {
        this._textMeshProUGUI.text = $"Vidas: {CoreSingleton.Instance.Vidas}";
    }
}
