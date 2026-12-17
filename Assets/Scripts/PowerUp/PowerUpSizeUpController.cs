using UnityEngine;

// =====================================================================================
// PowerUpSizeUpController: power-up que agranda la pala
// -------------------------------------------------------------------------------------
// Hereda de PowerUpController (ver ese fichero). Se pone en el prefab PU_SizeUp.
// El efecto dura hasta que se pierde una vida (la zona de muerte llama a ResetPala).
// =====================================================================================
public class PowerUpSizeUpController : PowerUpController
{
    // Peso 0.15: es el power-up más común (3 de cada 4 power-ups serán este).
    public override float Probabilidad => 0.15f;

    public override void Aplicar(GameObject pala)
    {
        // Buscamos el script de movimiento de la pala y le pedimos que crezca.
        // "?." → solo si lo encuentra (si la pala no tuviera ese script, no hace nada
        // en lugar de dar error).
        pala.GetComponent<MoveController>()?.IncrementarTamano();
    }
}
