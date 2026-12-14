using TMPro;
using UnityEngine;

public class TextoNivel : MonoBehaviour
{

    private TextMeshProUGUI _textMeshProUGUI;

    private void Awake()
    {
        this._textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        // Cambiar el texto desde el código
        this._textMeshProUGUI.text = $"Nivel: {CoreSingleton.Instance.Nivel}";
    }

}
