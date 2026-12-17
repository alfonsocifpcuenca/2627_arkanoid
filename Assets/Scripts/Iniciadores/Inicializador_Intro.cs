using UnityEngine;

// =====================================================================================
// Inicializador_Intro: prepara una partida nueva al entrar en el menú principal
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En un GameObject de la escena Intro.
//
// ¿POR QUÉ HACE FALTA?
//   El CoreSingleton no se destruye nunca. Si terminas una partida (Win o Lose) y vuelves
//   a la Intro, seguiría teniendo los puntos y el nivel de la partida anterior.
//   Este script los pone a cero cada vez que se entra en la Intro.
//
// Como la escena Opciones vuelve también a la Intro, al empezar a jugar las vidas
// ya se calculan con la dificultad que el jugador acaba de elegir.
// =====================================================================================
public class Inicializador_Intro : MonoBehaviour
{
    // Awake es lo PRIMERO que Unity ejecuta de un script, en cuanto el objeto aparece.
    private void Awake()
    {
        CoreSingleton.Instance.StartGame();
    }
}
