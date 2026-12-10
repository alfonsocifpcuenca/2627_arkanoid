using UnityEngine;

public class PowerUpSizeUpController : PowerUpController
{
    public override float Probabilidad => 0.1f;

    public override void Aplicar(GameObject pala)
    {
        pala.GetComponent<MoveController>()?.IncrementarTamano();
    }
}
