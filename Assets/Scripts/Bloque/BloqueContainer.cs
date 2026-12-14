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

    private float _probabilidadTotalDeObtenerPU = 0f;

    private List<NivelData> _niveles;

    private void Awake()
    {
        this._niveles = JsonConvert.DeserializeObject<List<NivelData>>(this._textAsset.text);
        CalcularProbabilidadTotal();
        MontarNivel();
    }

    private void CalcularProbabilidadTotal()
    {
        foreach(var goPu in this._posiblesPowerUp)
        {
            var powerUpController = goPu.GetComponent<PowerUpController>();
            if (powerUpController != null)
                this._probabilidadTotalDeObtenerPU += powerUpController.Probabilidad;
        }
    }


    public void MontarNivel()
    {
        BloqueController.NumeroBloquesRestantes = 0;
        BolaController bolaController = GameObject.FindAnyObjectByType<BolaController>();
        bolaController?.ResetBola();

        NivelData nivelACargar = this._niveles.Where(x => x.level == CoreSingleton.Instance.Nivel).FirstOrDefault();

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

                        // Calculamos si debemos montar o no PU
                        var random = Random.value;
                        if (random <= this._probabilidadTotalDeObtenerPU)
                        {
                            Debug.Log($"Pr: {random}");
                            float probabilidadPowerUp = Random.Range(0f, this._probabilidadTotalDeObtenerPU);

                            // Recorremos todos los PU y restamos la Probabilidad al valor
                            foreach (GameObject powerUpPosible in this._posiblesPowerUp)
                            {
                                probabilidadPowerUp -= powerUpPosible.GetComponent<PowerUpController>().Probabilidad;
                                if (probabilidadPowerUp <= 0f)
                                {
                                    bloqueController.AnadirPowerUp(powerUpPosible);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
