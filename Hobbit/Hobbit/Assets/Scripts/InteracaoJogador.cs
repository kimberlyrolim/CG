using UnityEngine;
using TMPro;

public class InteracaoJogador : MonoBehaviour
{
    [Header("Configuração")]
    public float distanciaInteracao = 6f;
    public float raioDeteccao = 0.4f;
    public KeyCode teclaInteracao = KeyCode.E; // Pode mudar para E no Inspector se preferir
    public Transform cameraJogador;

    [Header("Travar Jogador (Arraste do PlayerCapsule)")]
    public MonoBehaviour scriptMovimento;
    public MonoBehaviour scriptInput;

    [Header("Interface (UI)")]
    public GameObject painelDigitar;
    public TMP_InputField campoTexto;
    public TMP_Text textoFeedback;
    public TMP_Text textoAvisoInteracao; 

    private ObjetoEnigma objetoAtual;
    private bool digitando = false;

    void Start()
    {
        if (textoAvisoInteracao != null)
            textoAvisoInteracao.gameObject.SetActive(false);
    }

    void Update()
    {
        // Não interage enquanto o jogo estiver pausado ou na tela inicial
        if (Time.timeScale == 0f)
        {
            EsconderAviso();
            return;
        }

        if (digitando)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                VerificarResposta();
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                FecharPainel();
            }
            return;
        }

        Ray raio = new Ray(cameraJogador.position, cameraJogador.forward);
        if (Physics.SphereCast(raio, raioDeteccao, out RaycastHit hit, distanciaInteracao))
        {
            ObjetoEnigma obj = hit.collider.GetComponentInParent<ObjetoEnigma>();
            if (obj != null && !obj.jaResolvido)
            {
                objetoAtual = obj;
                MostrarAviso(obj);

                // Só abre o painel quando o jogador pressionar a tecla escolhida
                if (Input.GetKeyDown(teclaInteracao))
                {
                    EsconderAviso();
                    AbrirPainel();
                }
                return;
            }
        }

        objetoAtual = null;
        EsconderAviso();
    }

    void MostrarAviso(ObjetoEnigma obj)
    {
        if (textoAvisoInteracao == null) return;

        textoAvisoInteracao.gameObject.SetActive(true);

        if (obj.ehPortaTrocaCena)
        {
            textoAvisoInteracao.text = $"Pressione [{teclaInteracao}]";
        }
        else
        {
            textoAvisoInteracao.text = $"Pressione [{teclaInteracao}]";
        }
    }

    void EsconderAviso()
    {
        if (textoAvisoInteracao != null && textoAvisoInteracao.gameObject.activeSelf)
        {
            textoAvisoInteracao.gameObject.SetActive(false);
        }
    }

    void AbrirPainel()
    {
        digitando = true;
        painelDigitar.SetActive(true);

        if (objetoAtual.ehPortaTrocaCena)
        {
            textoFeedback.text = "Desvende o enigma:";
        }
        else
        {
            textoFeedback.text = "Qual o nome deste objeto em inglês?";
        }

        campoTexto.text = "";
        campoTexto.ActivateInputField();

        // Trava o movimento e libera o mouse
        if (scriptMovimento != null) scriptMovimento.enabled = false;
        if (scriptInput != null) scriptInput.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void VerificarResposta()
    {
        if (objetoAtual == null) return;

        string resposta = campoTexto.text.Trim().ToLower();
        string correta = objetoAtual.nomeEmIngles.Trim().ToLower();

        if (resposta == correta)
        {
            objetoAtual.RestaurarCor();
            objetoAtual.resolvido = true;

            // Se for o objeto final (watermelon), abre a tela de vitória
            if (objetoAtual.ehObjetoFinal && objetoAtual.painelVitoria != null)
            {
                digitando = false;
                painelDigitar.SetActive(false);
                objetoAtual.painelVitoria.SetActive(true);
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                objetoAtual = null;
                return;
            }

            textoFeedback.text = "Acertou! " + objetoAtual.pistaAoAcertar;
            objetoAtual = null;
            Invoke(nameof(FecharPainel), 2f);
        }
        else
        {
            textoFeedback.text = "Ops, tente novamente! (ESC para sair)";
            campoTexto.text = "";
            campoTexto.ActivateInputField();
        }
    }

    void FecharPainel()
    {
        digitando = false;
        painelDigitar.SetActive(false);

        // Volta o movimento e trava o mouse na tela
        if (scriptMovimento != null) scriptMovimento.enabled = true;
        if (scriptInput != null) scriptInput.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}