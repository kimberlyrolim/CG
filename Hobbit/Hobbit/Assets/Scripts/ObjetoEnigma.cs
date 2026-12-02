using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjetoEnigma : MonoBehaviour
{
    [Header("Configuração do Enigma")]
    public string nomeEmIngles = "tree";
    public string pistaAoAcertar = "Pista: 'Diga...'";
    public string mensagemInteracao = "Pressione E para interagir";
    public Material materialBranco;
    public bool resolvido = false;

    [Header("Configuração de Porta (Opcional)")]
    public bool ehPortaTrocaCena = false;
    public string nomeProximaCena = "Interior";

    [Header("Configuração de Vitória (Opcional)")]
    public bool ehObjetoFinal = false;
    public GameObject painelVitoria;

    [HideInInspector] public bool jaResolvido = false;

    private Renderer[] renderers;
    private Material[][] materiaisOriginais;

    void Start()
    {
        // Se for a porta, não precisa trocar os materiais para branco
        if (ehPortaTrocaCena) return;

        renderers = GetComponentsInChildren<Renderer>();
        materiaisOriginais = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            materiaisOriginais[i] = renderers[i].materials;

            if (materialBranco != null)
            {
                Material[] brancos = new Material[materiaisOriginais[i].Length];
                for (int j = 0; j < brancos.Length; j++)
                {
                    brancos[j] = materialBranco;
                }
                renderers[i].materials = brancos;
            }
        }
    }

    public void RestaurarCor()
    {
        jaResolvido = true;
        resolvido = true;

        if (ehPortaTrocaCena)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nomeProximaCena);
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && materiaisOriginais[i] != null)
            {
                renderers[i].materials = materiaisOriginais[i];
            }
        }
    }
}