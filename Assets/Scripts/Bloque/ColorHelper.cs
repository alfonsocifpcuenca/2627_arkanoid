using UnityEngine;

// =====================================================================================
// ColorHelper: la paleta de colores de los bloques
// -------------------------------------------------------------------------------------
// No es un MonoBehaviour: no se pone en ningún GameObject. Es una clase normal de C#
// que solo guarda datos. Se usa desde BloqueController así:
//     ColorHelper.ColoresBloque[0]   → el primer color (rosa)
//
//   static   → pertenece a la clase: no hace falta crear un ColorHelper para usarlo.
//   readonly → no se puede sustituir el array por otro una vez creado.
//
// Color32 usa valores de 0 a 255 para rojo, verde, azul y alfa (opacidad), igual que
// los programas de dibujo. (El tipo Color normal usa valores de 0 a 1).
//
// La POSICIÓN en el array depende de los golpes que le quedan al bloque:
// posición = golpes - 1, porque los arrays empiezan a contar en 0.
// =====================================================================================
public class ColorHelper
{
    public static readonly Color[] ColoresBloque = new Color[]
    {
        new Color32(255,  61, 127, 255), // [0] 1 golpe:  Rosa intenso    (#FF3D7F)
        new Color32(255, 140,  26, 255), // [1] 2 golpes: Naranja         (#FF8C1A)
        new Color32(255, 212,   0, 255), // [2] 3 golpes: Amarillo        (#FFD400)
        new Color32( 34, 204,  85, 255), // [3] 4 golpes: Verde           (#22CC55)
        new Color32( 30, 123, 255, 255), // [4] 5 golpes: Azul eléctrico  (#1E7BFF)
        new Color32(138,  43, 226, 255)  // [5] 6 golpes: Violeta         (#8A2BE2)
    };
}
