using UnityEngine;
using System.Collections;

public class LogicaCorvo : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float velocidadePatrulha = 2f;
    public float velocidadePerseguicao = 5f;
    public float distanciaPatrulha = 5f;
    
    [Header("Detecção")]
    public Transform jogador;
    public float raioDeteccao = 7f;

    [Header("Combate")]
    public int dano = 1;
    public float forcaRecuo = 3f;
    public float tempoRecuo = 1f;

    private Vector2 pontoInicial;
    private Vector2 destinoPatrulha;
    private Rigidbody2D rb;
    private Animator anim; // <-- Adicionado para a animação
    private bool emRecuo = false;
    private bool taMorto = false; // <-- Variável de morte

    private enum EstadoCorvo { Patrulhando, Perseguindo, Recuando }
    private EstadoCorvo estadoAtual = EstadoCorvo.Patrulhando;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        rb.gravityScale = 0; 
        pontoInicial = transform.position;
        DefinirNovoDestinoPatrulha();
    }

    void Update()
    {
        // Se estiver morto ou no meio do recuo, não pensa em mais nada!
        if (taMorto || jogador == null || emRecuo) return;

        float distanciaProJogador = Vector2.Distance(transform.position, jogador.position);

        if (distanciaProJogador <= raioDeteccao)
        {
            estadoAtual = EstadoCorvo.Perseguindo;
        }
        else if (distanciaProJogador > raioDeteccao + 2f)
        {
            estadoAtual = EstadoCorvo.Patrulhando;
        }

        switch (estadoAtual)
        {
            case EstadoCorvo.Patrulhando:
                MoverPatrulha();
                break;
            case EstadoCorvo.Perseguindo:
                MoverPerseguicao();
                break;
        }

        VirarSprite();
    }

    void MoverPatrulha()
    {
        transform.position = Vector2.MoveTowards(transform.position, destinoPatrulha, velocidadePatrulha * Time.deltaTime);

        if (Vector2.Distance(transform.position, destinoPatrulha) < 0.2f)
        {
            DefinirNovoDestinoPatrulha();
        }
    }

    void MoverPerseguicao()
    {
        transform.position = Vector2.MoveTowards(transform.position, jogador.position, velocidadePerseguicao * Time.deltaTime);
    }

    void DefinirNovoDestinoPatrulha()
    {
        float deslocamentoX = Random.Range(-distanciaPatrulha, distanciaPatrulha);
        destinoPatrulha = pontoInicial + new Vector2(deslocamentoX, 0);
    }

    void VirarSprite()
    {
        float direcaoX = rb.linearVelocity.x; 
        
        if (estadoAtual == EstadoCorvo.Perseguindo)
            direcaoX = jogador.position.x - transform.position.x;
        else
            direcaoX = destinoPatrulha.x - transform.position.x;

        if (direcaoX > 0) 
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else if (direcaoX < 0) 
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (taMorto) return; // Se já morreu, ignora qualquer colisão

        // 1. SE O CORVO BATER NO CAVALEIRO (Dar Dano)
        if (collision.CompareTag("groundCheck") && !emRecuo)
        {
            collision.GetComponent<PlayerLogic>()?.SofrerDano(GetComponent<Collider2D>());
            StartCoroutine(RotinaRecuo());
        }

        // 2. SE A ESPADA DO CAVALEIRO BATER NO CORVO (Morte Instantânea)
        // Garanta que a tag aqui ("AtaqueHeroKnight") seja exatamente a mesma da espada do seu herói
        if (collision.CompareTag("AtaqueHeroKnight"))
        {
            Morrer();
        }
    }

    IEnumerator RotinaRecuo()
    {
        emRecuo = true;
        estadoAtual = EstadoCorvo.Recuando;

        float tempo = 0;
        Vector2 direcaoRecuo = new Vector2(0, 1); 

        while (tempo < tempoRecuo)
        {
            transform.Translate(direcaoRecuo * forcaRecuo * Time.deltaTime);
            tempo += Time.deltaTime;
            yield return null;
        }

        emRecuo = false;
        estadoAtual = EstadoCorvo.Patrulhando;
    }

    void Morrer()
    {
        taMorto = true;
        StopAllCoroutines(); // Aborta qualquer voo de recuo que estiver acontecendo
        
        rb.linearVelocity = Vector2.zero; // Zera a velocidade
        rb.gravityScale = 2f; // Liga a gravidade para ele cair duro no chão da fase!
        
        if (anim != null) anim.SetTrigger("Morreu"); // Se você tiver uma animação de morte, isso vai ativá-la
        
        GetComponent<Collider2D>().enabled = false; // Desliga o colisor para ele não machucar mais ninguém
        
        // Tenta dar pontos ao jogador (puxando o mesmo sistema do Goblin)
        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null) gm.GanharPontos(20);

        this.enabled = false; // Desliga a Inteligência Artificial

        Destroy(gameObject, 0.2f); // Some do cenário após 2 segundos
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, raioDeteccao);
    }
}