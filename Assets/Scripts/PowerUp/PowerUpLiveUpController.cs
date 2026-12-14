using UnityEngine;

public class PowerUpLiveUpController : PowerUpController
{
    public override float Probabilidad => 0.05f;

    public override void Aplicar(GameObject pala)
    {
        CoreSingleton.Instance.SumarVida();     
    }
}
