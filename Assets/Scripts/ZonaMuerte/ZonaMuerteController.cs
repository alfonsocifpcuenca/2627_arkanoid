using UnityEngine;

// =====================================================================================
// ZonaMuerteController: la zona invisible bajo la pala donde se pierde la bola
// -------------------------------------------------------------------------------------
// ¿DÓNDE SE PONE?
//   En el prefab ZonaMuerte: un objeto alargado colocado por debajo de la pala,
//   con un BoxCollider2D marcado como "Is Trigger". No necesita sprite: no se ve.
//
// ¿POR QUÉ UN TRIGGER?
//   Un collider normal haría rebotar la bola, como una pared más. Un trigger deja
//   pasar las cosas y solo AVISA (OnTriggerEnter2D) de que algo ha entrado.
//
// ¿QUÉ HACE?
//   - Si entra la bola    → se pierde una vida y todo vuelve a la posición de saque.
//   - Si entra un power-up → lo destruye (el jugador no lo ha recogido).
// =====================================================================================
public class ZonaMuerteController : MonoBehaviour
{
    // Unity lo llama cuando otro collider entra en nuestro trigger.
    // En "collision" viene el collider que ha entrado.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Un power-up que no se recoge sigue cayendo hasta aquí. Si no lo destruyéramos,
        // seguiría cayendo para siempre por debajo de la pantalla, ocupando memoria y
        // gastando cálculos de física (y cada vez habría más).
        if (collision.gameObject.CompareTag("PowerUp"))
        {
            Destroy(collision.gameObject);

            // return: salimos del método; ya no hay nada más que hacer.
            return;
        }

        if (collision.gameObject.CompareTag("Bola"))
        {
            BolaController.NumeroBolas--;

            if (BolaController.NumeroBolas == 0)
            {
                BolaController.NumeroBolas++;
                // 1. La pala vuelve a su tamaño normal (se pierde el power-up de tamaño).
                //    FindAnyObjectByType busca en la escena un objeto que tenga ese componente.
                MoveController moveController = GameObject.FindAnyObjectByType<MoveController>();
                moveController.ResetPala();

                // 2. La bola vuelve a pegarse a la pala, parada y lista para lanzarse otra vez.
                //    Aquí no hace falta buscarla: es el objeto que acaba de entrar.
                BolaController bolaController = collision.gameObject.GetComponent<BolaController>();
                bolaController?.ResetBola();

                // 3. Restamos una vida. El Core avisará al marcador y, si no quedan vidas,
                //    cargará la escena Lose.
                CoreSingleton.Instance.RestarVida();

            } 
            else
            {
                Destroy(collision.gameObject);
            }
        }
    }
}
