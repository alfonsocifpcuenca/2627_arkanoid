using UnityEngine;

public class PowerUpLiveUpController : PowerUpController
{
    public override void Aplicar(GameObject pala)
    {
        Core.SumarVida();
    }
}
