using UnityEngine;

public class Inicializador_Intro : MonoBehaviour
{
    private void Awake()
    {
        CoreSingleton.Instance.StartGame();     
    }
}
