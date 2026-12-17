using UnityEngine;

// =====================================================================================
// PowerUpLiveUpController: power-up que da una vida extra
// -------------------------------------------------------------------------------------
// ": PowerUpController" significa que HEREDA de PowerUpController: ya cae solo y ya
// sabe todo lo común. Aquí solo escribimos lo que lo hace distinto.
// Se pone en el prefab PU_1Up.
// =====================================================================================
public class PowerUpLiveUpController : PowerUpController
{
    // override: escribimos NUESTRA versión de lo que el padre declaró.
    // 0.05 → peso 5. Es más raro que el SizeUp (0.15): sale 1 de cada 4 power-ups.
    public override float Probabilidad => 0.05f;

    public override void Aplicar(GameObject pala)
    {
        // Este power-up no necesita la pala: las vidas están en el Core.
        CoreSingleton.Instance.SumarVida();
    }
}
