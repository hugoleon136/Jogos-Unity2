using UnityEngine;

public class LogicaGoblin : MonoBehaviour 
{
    [Header("Configurações de Vida")]
    public int vida = 3;
    private bool taMorto = false;
    private Collider2D colisorCorpo;

    [Header("Configurações de Movimento Automático")]
    public float velocidade = 2f;
    public float distanciaMinima = 2f;
    public float distanciaMaxima = 5f;
    
    private float posicaoDestinoX; 
    private int direcaoAtual = 1; 

    [Header("Detecção de Parede (Olhos)")] // <-- NOVA SEÇÃO
    public Transform pontoVisao; 
    public float distanciaVisao = 0.5f; 
    public LayerMask layerParede; 

    [Header("Configurações de Tempo")]
    public float tempoParado = 2f; 
    private float contadorTempo;

    [Header("Configurações de Ataque")]
    public Transform jogador; 
    public float distanciaDeAtaque = 1.5f; 
    public float tempoDeRecarga = 1f; 
    private float cronometroAtaque;

    private Rigidbody2D rb;
    private Animator anim; 

    private float tamanhoOriginalX; 
    private float tamanhoOriginalY;

    // --- ESTADOS---
    private enum EstadoInimigo { Andando, Parado, Atacando, Atordoado }
    private EstadoInimigo estadoAtual;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        colisorCorpo = GetComponent<Collider2D>(); 

        tamanhoOriginalX = Mathf.Abs(transform.localScale.x);
        tamanhoOriginalY = transform.localScale.y;

        direcaoAtual = Random.Range(0, 2) == 0 ? 1 : -1; 
        
        DefinirNovoDestinoAleatorio();
        estadoAtual = EstadoInimigo.Andando; 
    }

    void Update()
    {
        if (taMorto) return;

        if (cronometroAtaque > 0)
        {
            cronometroAtaque -= Time.deltaTime;
        }

        if (jogador != null && estadoAtual != EstadoInimigo.Atordoado)
        {
            float distancia = Vector2.Distance(transform.position, jogador.position);
            
            if (distancia <= distanciaDeAtaque && estadoAtual != EstadoInimigo.Atacando)
            {
                estadoAtual = EstadoInimigo.Atacando;
            }
        }

        switch (estadoAtual)
        {
            case EstadoInimigo.Andando:
                ComportamentoAndar();
                break;
            case EstadoInimigo.Parado:
                ComportamentoParado();
                break;
            case EstadoInimigo.Atacando:
                ComportamentoAtacando();
                break;
            case EstadoInimigo.Atordoado:
                ComportamentoAtordoado();
                break;
        }
    }

    void DefinirNovoDestinoAleatorio()
    {
        direcaoAtual *= -1; 
        float distanciaSorteada = Random.Range(distanciaMinima, distanciaMaxima);
        posicaoDestinoX = transform.position.x + (distanciaSorteada * direcaoAtual);
    }

    void ComportamentoAndar()
    {
        // --- O SENSOR DE PAREDE ---
        if (pontoVisao != null)
        {
            // Atira um "laser" para a direção que ele está andando
            bool bateuNaParede = Physics2D.Raycast(pontoVisao.position, Vector2.right * direcaoAtual, distanciaVisao, layerParede);
            
            if (bateuNaParede)
            {
                // Opa, tem parede! Fica parado um pouquinho e vira para o outro lado.
                estadoAtual = EstadoInimigo.Parado;
                contadorTempo = tempoParado; 
                return; // Corta o resto do código para ele não dar nem mais um passo
            }
        }

        anim.SetBool("isWalking", true); 

        float distanciaParaOAlvo = posicaoDestinoX - transform.position.x;

        if (distanciaParaOAlvo > 0) 
        {
            rb.linearVelocity = new Vector2(velocidade, rb.linearVelocity.y);
            transform.localScale = new Vector3(tamanhoOriginalX, tamanhoOriginalY, 1); 
        }
        else 
        {
            rb.linearVelocity = new Vector2(-velocidade, rb.linearVelocity.y);
            transform.localScale = new Vector3(-tamanhoOriginalX, tamanhoOriginalY, 1); 
        }

        if (Mathf.Abs(distanciaParaOAlvo) < 0.2f)
        {
            estadoAtual = EstadoInimigo.Parado;
            contadorTempo = tempoParado; 
        }
    }

    void ComportamentoParado()
    {
        anim.SetBool("isWalking", false); 
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 

        contadorTempo -= Time.deltaTime;

        if (contadorTempo <= 0)
        {
            DefinirNovoDestinoAleatorio();
            estadoAtual = EstadoInimigo.Andando;
        }
    }

    void ComportamentoAtacando()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetBool("isWalking", false); 

        if (jogador.position.x > transform.position.x)
            transform.localScale = new Vector3(tamanhoOriginalX, tamanhoOriginalY, 1); 
        else
            transform.localScale = new Vector3(-tamanhoOriginalX, tamanhoOriginalY, 1); 

        if (cronometroAtaque <= 0)
        {
            anim.SetTrigger("Atacar");
            cronometroAtaque = tempoDeRecarga; 
        }

        float distanciaAtual = Vector2.Distance(transform.position, jogador.position);
        if (distanciaAtual > distanciaDeAtaque)
        {
            DefinirNovoDestinoAleatorio(); 
            estadoAtual = EstadoInimigo.Andando;
        }
    }

    void ComportamentoAtordoado()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetBool("isWalking", false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("AtaqueHeroKnight") && !taMorto)
        {
            TomarDano();
        }
        if (collision.gameObject.CompareTag("Espinhos") && !taMorto)
        {
            anim.SetTrigger("Morreu"); 
            rb.linearVelocity = Vector2.zero; 
            rb.bodyType = RigidbodyType2D.Kinematic; 
            
            
            Destroy(gameObject, 1f); 
        }
    }

    private void TomarDano()
    {
        vida -= 1;
        estadoAtual = EstadoInimigo.Atordoado;

        if (vida <= 0)
        {
            taMorto = true;
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null) gm.GanharPontos(50);
            
            anim.SetTrigger("Morreu"); 
            rb.linearVelocity = Vector2.zero; 
            rb.bodyType = RigidbodyType2D.Kinematic; 
            
            if (colisorCorpo != null) colisorCorpo.enabled = false; 
            this.enabled = false; 

            Destroy(gameObject, 2f); 
        }
        else
        {
            anim.SetTrigger("TomouDano");
            Invoke("FimDoAtordoamento", 0.5f);
        }
    }

    private void FimDoAtordoamento()
    {
        if (!taMorto) 
        {
            cronometroAtaque = 0f; 
            estadoAtual = EstadoInimigo.Atacando;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaDeAtaque);

        if (Application.isPlaying && estadoAtual == EstadoInimigo.Andando)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, new Vector3(posicaoDestinoX, transform.position.y, transform.position.z));
        }

        // --- DESENHA O LASER DE VISÃO NO EDITOR ---
        if (pontoVisao != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(pontoVisao.position, pontoVisao.position + (Vector3)(Vector2.right * direcaoAtual * distanciaVisao));
        }
    }
}