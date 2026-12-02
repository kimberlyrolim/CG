using UnityEngine;

public class PortaAbrir : MonoBehaviour
{
    [Header("Configurações")]
    public Transform jogador;
    public float distancia = 3f;
    public float anguloAbertura = 90f;
    public float velocidade = 3f;
    public bool abrirAutomatico = false; // Marque no Inspector se não quiser apertar E

    private bool estaAberta = false;
    private Quaternion rotacaoFechada;
    private Quaternion rotacaoAberta;

    void Start()
    {
        rotacaoFechada = transform.rotation;
        rotacaoAberta = Quaternion.Euler(transform.eulerAngles + new Vector3(0, anguloAbertura, 0));
    }

    void Update()
    {
        if (jogador == null) return;

        float dist = Vector3.Distance(transform.position, jogador.position);

        if (abrirAutomatico)
        {
            estaAberta = dist <= distancia;
        }
        else if (dist <= distancia && Input.GetKeyDown(KeyCode.E))
        {
            estaAberta = !estaAberta; // Abre se estiver fechada, fecha se estiver aberta
        }

        Quaternion alvo = estaAberta ? rotacaoAberta : rotacaoFechada;
        transform.rotation = Quaternion.Lerp(transform.rotation, alvo, Time.deltaTime * velocidade);
    }
}