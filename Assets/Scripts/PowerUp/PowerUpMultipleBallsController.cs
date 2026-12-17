using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

// =====================================================================================
// PowerUpMultipleBallsController: power-up que añade bolas hasta un total de 3
// -------------------------------------------------------------------------------------
// ": PowerUpController" significa que HEREDA de PowerUpController: ya cae solo y ya
// sabe todo lo común. Aquí solo escribimos lo que lo hace distinto.
// Se pone en el prefab PU_MultipleBalls.
// =====================================================================================
public class PowerUpMultipleBallsController : PowerUpController
{
    // override: escribimos NUESTRA versión de lo que el padre declaró.
    // 0.05 → peso 5. Es más raro que el SizeUp (0.15): sale 1 de cada 4 power-ups.
    public override float Probabilidad => 0.2f;

    private const int MAX_BOLAS = 3;

    public override void Aplicar(GameObject pala)
    {
        // Buscamos las bolas que hay
        List<BolaController> bolas = GameObject.FindObjectsByType<BolaController>(FindObjectsSortMode.None).ToList();

        if (bolas.Count >= PowerUpMultipleBallsController.MAX_BOLAS)
            return;

        BolaController bolaAClonar = bolas.Where(x => x.transform.parent == null).FirstOrDefault();

        for (int i = bolas.Count; i < PowerUpMultipleBallsController.MAX_BOLAS; i++)
        {
            BolaController nuevaBola = Instantiate(bolaAClonar, bolaAClonar.transform.position, Quaternion.identity);
            nuevaBola.GetComponent<Rigidbody2D>().linearVelocity = Quaternion.Euler(0, 0, 15f) * bolaAClonar.GetComponent<Rigidbody2D>().linearVelocity;
            nuevaBola.EstaLanzada = true;
        }        
    }
}
