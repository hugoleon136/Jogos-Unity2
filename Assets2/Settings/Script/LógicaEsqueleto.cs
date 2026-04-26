using UnityEngine;

public class InimigoAvancado : MonoBehaviour //Lógica da caveira
{
    [Header("Configurações de Vida")]
    public int vida = 3;
    private bool taMorto = false;
    private Collider2D colisorCorpo;

    [Header("Configurações de Movimento")]
    public float velocidade = 2f;
    public Transform pontoA;
    public Transform pontoB;

    [Header("Configurações de Tempo")]
    public float tempoParado = 2f; 
    private float contadorTempo;

    [Header("Configurações de Ataque")]
    public Transform jogador; 
    public float distanciaDeAtaque = 1.5f; 
    public float tempoDeRecarga = 1f; 
    private float cronometroAtaque;

    private Transform alvoAtual;
    private Rigidbody2D rb;
    private Animator anim; 

    private float tamanhoOriginalX; 
    private float tamanhoOriginalY;

    // --- ESTADOS ---
    private enum EstadoInimigo { Andando, Parado, Atacando, Atordoado }
    private EstadoInimigo estadoAtual;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        colisorCorpo = GetComponent<Collider2D>(); // Puxa o colisor para poder desligar na morte

        tamanhoOriginalX = Mathf.Abs(transform.localScale.x);
        tamanhoOriginalY = transform.localScale.y;

        alvoAtual = pontoB;
        estadoAtual = EstadoInimigo.Andando; 
    }

    void Update()
    {
        // Se estiver morto, a IA para de pensar!
        if (taMorto) return;

        if (cronometroAtaque > 0)
        {
            cronometroAtaque -= Time.deltaTime;
        }

        // Só tenta caçar/atacar se NÃO estiver atordoado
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

    void ComportamentoAndar()
    {
        anim.SetBool("isWalking", true); 

        float distanciaParaOAlvo = alvoAtual.position.x - transform.position.x;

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

        if (Mathf.Abs(distanciaParaOAlvo) < 0.5f)
        {
            if (alvoAtual == pontoA) alvoAtual = pontoB;
            else alvoAtual = pontoA;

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
            estadoAtual = EstadoInimigo.Andando;
        }
    }

    // --- O QUE FAZER QUANDO APANHA ---
    void ComportamentoAtordoado()
    {
        // Fica totalmente travado no lugar!
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetBool("isWalking", false);
    }

    // --- SISTEMA DE DANO ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se a espada do herói bater...
        if (collision.gameObject.CompareTag("AtaqueHeroKnight") && !taMorto)
        {
            TomarDano();
        }
    }

    private void TomarDano()
    {
        vida -= 1;
        
        // Entra no estado de atordoamento imediatamente (cancela andar e atacar)
        estadoAtual = EstadoInimigo.Atordoado;

        if (vida <= 0)
        {
            taMorto = true;

            // AVISA PARA DAR PONTOS:
            FindAnyObjectByType<GameManager>().GanharPontos(100);

            rb.linearVelocity = Vector2.zero; 
            rb.bodyType = RigidbodyType2D.Kinematic; 
            
            if (colisorCorpo != null) colisorCorpo.enabled = false; 
            this.enabled = false; 
           
            anim.SetTrigger("Morreu"); 

            Destroy(gameObject, 0.5f); 
        }
        else
        {
            anim.SetTrigger("TomouDano");
            // Fica atordoado por 0.5s e depois recobra os sentidos
            Invoke("FimDoAtordoamento", 0.5f);
        }
    }

    private void FimDoAtordoamento()
    {
        if (!taMorto) 
        {
            // Volta a patrulhar ou checa se o jogador ainda está perto para bater de novo!
            estadoAtual = EstadoInimigo.Andando; 
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaDeAtaque);
    }
}