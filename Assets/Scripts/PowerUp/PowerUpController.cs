using UnityEngine;

// =====================================================================================
// PowerUpController: la CLASE BASE (el "padre") de todos los power-ups
// -------------------------------------------------------------------------------------
// HERENCIA: aquí se escribe lo que tienen EN COMÚN todos los power-ups (caer hacia
// abajo, tener una probabilidad de aparecer, poder aplicarse a la pala). Cada power-up
// concreto es una clase HIJA que hereda todo esto y solo escribe lo que la hace distinta:
//
//                      PowerUpController  (padre, abstracto)
//                       /                 \
//        PowerUpSizeUpController     PowerUpLiveUpController
//         (agranda la pala)            (da una vida extra)
//
// abstract: no se puede usar esta clase tal cual (no hay un power-up "genérico");
//           solo existen sus hijas. No pongas este script en un objeto: pon una hija.
//
// POLIMORFISMO: la pala (MoveController) hace powerUpController.Aplicar(...) sin saber
// qué power-up es. Cada hija responde a su manera. Para añadir un power-up nuevo basta
// con crear otra hija: NO hay que tocar ni la pala ni BloqueContainer.
//
// ¿DÓNDE SE PONEN LAS HIJAS?
//   En los prefabs PU_SizeUp y PU_1Up, que necesitan además:
//     - Rigidbody2D Kinematic con Gravity Scale = 0 (cae a velocidad constante, la que le damos).
//     - Collider2D con "Is Trigger" activado (avisa al tocar la pala, pero no rebota).
//     - La etiqueta "PowerUp".
// =====================================================================================
public abstract class PowerUpController : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;

    private void Awake()
    {
        this._rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Lo hacemos caer hacia abajo a 2 unidades por segundo (y negativa = hacia abajo).
        // Las clases hijas heredan este comportamiento sin escribir nada.
        this._rigidbody2D.linearVelocityY = -2f;
    }

    // abstract: el padre dice "todo power-up TIENE una probabilidad", pero no dice cuál.
    // Cada hija está OBLIGADA a escribir la suya con "override".
    // { get; } → es una propiedad de solo lectura.
    public abstract float Probabilidad { get; }

    // virtual: el padre da una versión "por defecto" que las hijas PUEDEN sustituir
    // (override) si quieren. Recibe la pala por si el power-up necesita modificarla.
    // PARA PENSAR: todas las hijas lo sustituyen. ¿No sería mejor hacerlo abstract,
    // para obligar a que cada power-up diga qué hace?
    public virtual void Aplicar(GameObject pala)
    {
        Debug.Log("Aplicamos el powerup");
    }
}
