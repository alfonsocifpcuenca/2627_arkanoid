using UnityEngine;

public class PowerUpSizeUpController : PowerUpController
{
    public override void Aplicar(GameObject pala)
    {
        pala.GetComponent<MoveController>()?.IncrementarTamano();
    }
}
