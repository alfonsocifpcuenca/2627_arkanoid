using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CargaEscena : MonoBehaviour
{
    [SerializeField]
    private string _nombreEscenaACargar;

    [SerializeField]
    private Key _teclaAPulsar;


    void Update()
    {
        if (Keyboard.current[this._teclaAPulsar].isPressed)
        {
            CargarEscena();
        }
    }

    private void CargarEscena()
    {
        SceneManager.LoadScene(this._nombreEscenaACargar);
    }
}
