using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BloqueContainer : MonoBehaviour
{
    [SerializeField]
    private TextAsset _textAsset;
    
    [SerializeField]
    private GameObject _bloqueBase;
    
    [SerializeField]
    private List<GameObject> _posiblesPowerUp = new List<GameObject>();

    private List<NivelData> _niveles;

    private void Awake()
    {
        this._niveles = JsonConvert.DeserializeObject<List<NivelData>>(this._textAsset.text);
        MontarNivel();
    }

    public void MontarNivel()
    {
        BloqueController.NumeroBloquesRestantes = 0;
        BolaController bolaController = GameObject.FindAnyObjectByType<BolaController>();
        bolaController?.ResetBola();

        NivelData nivelACargar = this._niveles.Where(x => x.level == Core.Nivel).FirstOrDefault();

        if (nivelACargar == null)
        {
            SceneManager.LoadScene("Win");
        } 
        else
        {
            for (int fila = 0; fila < nivelACargar.blocks.Length; fila++)
            {
                for (int columna = 0; columna < nivelACargar.blocks[fila].Length; columna++)
                {
                    int valorBloque = nivelACargar.blocks[fila][columna];

                    if (valorBloque > 0)
                    {
                        // Pintamos un bloque
                        GameObject nuevoBloque = Instantiate(this._bloqueBase, this.transform);
                        nuevoBloque.transform.localPosition = new Vector3(0 + columna, (0 + fila) * -0.5f);

                        BloqueController bloqueController = nuevoBloque.GetComponent<BloqueController>();
                        bloqueController.EstablecerGolpesRestantes(valorBloque);

                        // Establecer el powerUp
                        bloqueController.AnadirPowerUp(this._posiblesPowerUp.LastOrDefault());

                    }
                }
            }
        }
    }
}
