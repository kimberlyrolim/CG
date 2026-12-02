using UnityEngine;

public class AnimacaoGeometrica : MonoBehaviour
{
    [Header("Dependências")]
    public ObjetoEnigma enigmaCaldeirao;
    public GameObject avisoTeclaE;

    [Header("Gatilho")]
    public Transform jogador;
    public float distanciaAtivacao = 5f;

    [Header("1. Translação (Subir)")]
    public Vector3 deslocamento = new Vector3(0f, 1.2f, 0f);
    public float velocidadeMovimento = 2f;

    [Header("2. Escala (Crescer)")]
    public Vector3 escalaFinal = new Vector3(1.2f, 1.2f, 1.2f);

    [Header("3. Rotação (Girar)")]
    public Vector3 velocidadeRotacao = new Vector3(0f, 90f, 0f);

    private bool animacaoAtiva = false;
    private Vector3 posicaoInicial;
    private Vector3 posicaoAlvo;

    void Start()
    {
        posicaoInicial = transform.localPosition;
        posicaoAlvo = posicaoInicial + deslocamento;

        // Desativa colisores neste objeto e em todos os filhos para não bloquear o Raycast do caldeirão
        foreach (Collider col in GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        if (avisoTeclaE != null)
            avisoTeclaE.SetActive(false);
    }

    void Update()
    {
        // Bloqueia o aviso e a tecla E enquanto o caldeirão não for resolvido
        if (enigmaCaldeirao != null && !enigmaCaldeirao.resolvido && !enigmaCaldeirao.jaResolvido)
        {
            if (avisoTeclaE != null && avisoTeclaE.activeSelf)
                avisoTeclaE.SetActive(false);
            return;
        }

        // Após resolver o enigma, mostra [E] apenas ao chegar perto
        if (jogador != null && !animacaoAtiva)
        {
            float dist = Vector3.Distance(transform.position, jogador.position);
            bool estaPerto = dist <= distanciaAtivacao;

            if (avisoTeclaE != null && avisoTeclaE.activeSelf != estaPerto)
                avisoTeclaE.SetActive(estaPerto);

            if (estaPerto && Input.GetKeyDown(KeyCode.E))
            {
                animacaoAtiva = true;
                if (avisoTeclaE != null)
                    avisoTeclaE.SetActive(false);
            }
        }

        // Executa translação, escala e rotação simultaneamente
        if (animacaoAtiva)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, posicaoAlvo, Time.deltaTime * velocidadeMovimento);
            transform.localScale = Vector3.Lerp(transform.localScale, escalaFinal, Time.deltaTime * velocidadeMovimento);
            transform.Rotate(velocidadeRotacao * Time.deltaTime);
        }
    }
}