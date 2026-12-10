using UnityEngine;

public class PowerUpSizeUpController : PowerUpController
{
    public override float Probabilidad => 0.15f;

    public override void Aplicar(GameObject pala)
    {
        pala.GetComponent<MoveController>()?.IncrementarTamano();
    }
}
