using UnityEngine;

public class PowerUpLiveUpController : PowerUpController
{
    public override float Probabilidad => 0.2f;

    public override void Aplicar(GameObject pala)
    {
        Core.SumarVida();
    }
}
