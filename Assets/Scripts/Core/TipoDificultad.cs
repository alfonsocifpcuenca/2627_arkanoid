// =====================================================================================
// TipoDificultad: los niveles de dificultad posibles
// -------------------------------------------------------------------------------------
// Un enum (enumeración) es un tipo que solo puede tomar unos valores fijos con nombre.
//
// ¿Por qué no usar un int (0, 1, 2) o un string ("facil", "normal"...)?
//   - Con un int, nadie sabe qué significa "2" al leer el código.
//   - Con un string, si escribes "Dificl" (mal escrito) el programa compila igual y falla
//     en silencio. Con un enum, si escribes TipoDificultad.Dificl, Visual Studio te avisa.
//
// Uso:  TipoDificultad miDificultad = TipoDificultad.Normal;
// Truco: al imprimirlo ($"{miDificultad}") se muestra su nombre: "Normal".
//
// No es un MonoBehaviour: no se pone en ningún GameObject, es solo un tipo de dato.
// =====================================================================================
public enum TipoDificultad
{
    Facil,
    Normal,
    Dificil
}
