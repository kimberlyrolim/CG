using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject painelInicio;
    public GameObject painelPausa;
    public GameObject painelInstrucoes;

    [Header("Configuração")]
    public string exterior = "Exterior";

    private bool estaPausado = false;
    private bool estaNoInicio = false;

    void Start()
    {
        painelPausa.SetActive(false);
        painelInstrucoes.SetActive(false);

        // Verifica se a cena atual é a Exterior
        if (SceneManager.GetActiveScene().name == exterior && painelInicio != null)
        {
            painelInicio.SetActive(true);
            estaNoInicio = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            if (painelInicio != null) painelInicio.SetActive(false);
            estaNoInicio = false;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        // Impede de abrir o menu de pausa enquanto estiver na tela inicial
        if (estaNoInicio) return;

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (estaPausado)
                Continuar();
            else
                Pausar();
        }
    }

    public void IniciarJogo()
    {
        painelInicio.SetActive(false);
        estaNoInicio = false;
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Pausar()
    {
        painelPausa.SetActive(true);
        painelInstrucoes.SetActive(false);
        Time.timeScale = 0f;
        estaPausado = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Continuar()
    {
        painelPausa.SetActive(false);
        painelInstrucoes.SetActive(false);
        Time.timeScale = 1f;
        estaPausado = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReiniciarCena()
    {
        Time.timeScale = 1f;
        Scene cenaAtual = SceneManager.GetActiveScene();
        SceneManager.LoadScene(cenaAtual.buildIndex);
    }

    public void AbrirInstrucoes()
    {
        painelPausa.SetActive(false);
        painelInstrucoes.SetActive(true);
    }

    public void ReiniciarJogo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(exterior);
    }

    public void FecharInstrucoes()
    {
        painelInstrucoes.SetActive(false);
        painelPausa.SetActive(true);
    }
}