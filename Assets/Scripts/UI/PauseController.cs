using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [SerializeField]
    private GameObject _pausePanel;

    [SerializeField]
    private Key _key;

    private bool _estaPausado = false;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[this._key].wasPressedThisFrame)
        {
            this._estaPausado = !this._estaPausado;

            if (this._estaPausado)
            {
                Time.timeScale = 0f;
                this._pausePanel.SetActive(true);
            } 
            else
            {
                Time.timeScale = 1f;
                this._pausePanel.SetActive(false);
            }
        }
        
    }
}
