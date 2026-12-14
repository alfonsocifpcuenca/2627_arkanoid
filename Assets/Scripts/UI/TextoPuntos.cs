using TMPro;
using UnityEngine;

public class TextoPuntos : MonoBehaviour
{
    private TextMeshProUGUI _textMeshProUGUI;

    private void Awake()
    {
        this._textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        this._textMeshProUGUI.text = $"{CoreSingleton.Instance.Puntos} puntos";
    }
}
