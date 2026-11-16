using Unity.VisualScripting;
using UnityEngine;

public class ZonaMuerteController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bola")
        {
            // Tenemos que volver a poner su "estaLanzada" a false
            BolaController bolaController = collision.gameObject.GetComponent<BolaController>();
            bolaController?.ResetBola();

            Core.RestarVida();
        }
    }
}
