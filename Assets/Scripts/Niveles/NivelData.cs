using UnityEngine;

// =====================================================================================
// NivelData: el "molde" de un nivel tal como viene en Levels.json
// -------------------------------------------------------------------------------------
// No es un MonoBehaviour: es una clase de datos. No hace nada, solo guarda información.
// BloqueContainer lee el JSON y Newtonsoft.Json crea un NivelData por cada nivel,
// rellenando cada campo con el valor del JSON que tiene el mismo nombre.
//
//   JSON:  { "name": "Earth", "level": 1, "blocks": [[0,2,0],[1,1,1]] }
//   C#:      name = "Earth"   level = 1   blocks = {{0,2,0},{1,1,1}}
//
// Por eso los campos se llaman en inglés, aunque el resto del proyecto esté en español:
// tienen que llamarse igual que en el JSON. (Newtonsoft no distingue mayúsculas, así que
// "Level" también valdría). Si un nombre no coincide (por ejemplo "nivel" en lugar de
// "level"), ese dato no se carga y se queda con su valor por defecto (0 o null),
// SIN dar ningún error. Es un fallo difícil de encontrar: ¡ojo con los nombres!
//
// int[][] es un "array de arrays": un array de filas, y cada fila es un array de números.
// =====================================================================================
public class NivelData
{
    public string name;      // Nombre del nivel (de momento no se usa en el juego)
    public int level;        // Número de nivel: 1, 2, 3...
    public int[][] blocks;   // Filas de bloques: 0 = hueco, N = bloque de N golpes
}
