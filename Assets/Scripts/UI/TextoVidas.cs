using TMPro;
using UnityEngine;

public class TextoVidas : MonoBehaviour
{
    private TextMeshProUGUI _textMeshProUGUI;

    private void Awake()
    {
        this._textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        this._textMeshProUGUI.text = $"Vidas: {Core.Vidas}";
    }
}
