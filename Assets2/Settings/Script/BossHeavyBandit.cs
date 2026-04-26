using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BossHeavyBandit : MonoBehaviour
{
    [Header("Interface (UI)")]
    public Slider barraDeVida;

    [Header("Tamanho Visual")]
    public float tamanhoFixo = 1.5f;

    [Header("Status do Chefe")]
    public int vida = 6;
    public float velocidadeDeMovimento = 3f;
    
    [Header("Pulo e Plataformas")] // <-- NOVA SEÇÃO
    public float forcaPulo = 12f;
    public float diferencaDeAlturaParaPular = 2f; // O quão alto o herói precisa estar para o chefe pular
    public Transform pontoCheckChao; // Onde ficam os pés do chefe
    public LayerMask layerChao; // O que é considerado chão/plataforma
    
    [Header("Animações (AnimState)")]
    public int estadoParado = 0;
    public int estadoCorrendo = 1;

    [Header("Combate")]
    public float distanciaParaAtacar = 1.5f;
    public float tempoEntreAtaques = 1.5f;

    [Header("Controles Internos")]
    public bool podeAgir = true; 

    private Transform jogador;
    private Animator anim;
    private Rigidbody2D rb2d;
    
    private bool taMorto = false;
    private bool taAtacando = false;
    private bool estaNoChao = true; // <-- NOVA VARIÁVEL
    private float cronometroAtaque = 0f;
    private float direcaoVisual = 1f; 
    private float tempoInvulneravel = 0f; 

    void Start()
    {
        jogador = GameObject.FindGameObjectWithTag("groundCheck").transform;
        anim = GetComponent<Animator>();
        rb2d = GetComponent<Rigidbody2D>();

        if (barraDeVida != null)
        {
            barraDeVida.maxValue = vida;
            barraDeVida.value = vida;
            barraDeVida.gameObject.SetActive(false); 
        }
    }

    void Update()
    {
        if (taMorto || jogador == null) return;

        // --- VERIFICA SE OS PÉS ESTÃO NO CHÃO ---
        if (pontoCheckChao != null)
        {
            estaNoChao = Physics2D.OverlapCircle(pontoCheckChao.position, 0.2f, layerChao);
            
            // Atualiza o Animator para ele saber se está caindo ou no chão (pelo print que você mandou antes)
            anim.SetBool("Grounded", estaNoChao); 
            anim.SetFloat("AirSpeed", rb2d.linearVelocity.y);
        }

        cronometroAtaque -= Time.deltaTime;
        if (tempoInvulneravel > 0f) tempoInvulneravel -= Time.deltaTime;

        if (!podeAgir)
        {
            rb2d.linearVelocity = new Vector2(0, rb2d.linearVelocity.y);
            return; 
        }

        float distanciaHorizontal = Mathf.Abs(transform.position.x - jogador.position.x);

        if (!taAtacando)
        {
            if (distanciaHorizontal <= distanciaParaAtacar && estaNoChao) // Só ataca se estiver no chão
            {
                if (cronometroAtaque <= 0f) StartCoroutine(RotinaDeAtaque());
                else
                {
                    anim.SetInteger("AnimState", estadoParado);
                    rb2d.linearVelocity = new Vector2(0, rb2d.linearVelocity.y);
                }
            }
            else if (distanciaHorizontal <= 12f) 
            {
                PerseguirJogador();
            }
            else
            {
                anim.SetInteger("AnimState", estadoParado);
                rb2d.linearVelocity = new Vector2(0, rb2d.linearVelocity.y);
            }
        }
    }

    private void LateUpdate()
    {
        transform.localScale = new Vector3(direcaoVisual * tamanhoFixo, tamanhoFixo, 1f);
    }

    void PerseguirJogador()
    {
        // 1. O Chefe olha a altura do herói (Eixo Y)
        float diferencaDeAltura = jogador.position.y - transform.position.y;

        // 2. Lógica do Pulo: Se o herói estiver muito no alto E o chefe estiver no chão... PULA!
        if (diferencaDeAltura > diferencaDeAlturaParaPular && estaNoChao)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, forcaPulo);
            anim.SetTrigger("Jump"); // Dispara a animação de pulo
        }

        // 3. Continua correndo na direção do herói (Eixo X)
        if (estaNoChao) anim.SetInteger("AnimState", estadoCorrendo); // Só toca corrida se estiver no chão
        
        float direcaoX = Mathf.Sign(jogador.position.x - transform.position.x);
        rb2d.linearVelocity = new Vector2(direcaoX * velocidadeDeMovimento, rb2d.linearVelocity.y);

        if (direcaoX > 0) direcaoVisual = -1f; 
        else if (direcaoX < 0) direcaoVisual = 1f;
    }

    // ... (MANTENHA TODO O RESTO DO CÓDIGO IGUAL A PARTIR DAQUI: RotinaDeAtaque, TomarDano, Morrer, etc) ...

    private IEnumerator RotinaDeAtaque()
    {
        taAtacando = true;
        rb2d.linearVelocity = new Vector2(0, rb2d.linearVelocity.y);
        anim.SetTrigger("Attack");
        
        yield return new WaitForSeconds(0.8f);
        
        cronometroAtaque = tempoEntreAtaques; 
        taAtacando = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("AtaqueHeroKnight") && !taMorto) TomarDano();
    }

    public void TomarDano()
    {
        if (taMorto || tempoInvulneravel > 0f) return;
        vida--;
        if (barraDeVida != null) barraDeVida.value = vida;

        if (vida <= 0) Morrer();
        else 
        {
            StopAllCoroutines(); 
            taAtacando = false; 
            StartCoroutine(RotinaDeStun());
        }
    }

    private IEnumerator RotinaDeStun()
    {
        tempoInvulneravel = 0.5f;
        podeAgir = false;
        rb2d.linearVelocity = new Vector2(0, rb2d.linearVelocity.y);
        
        anim.SetTrigger("Hurt");
        anim.SetInteger("AnimState", estadoParado);

        yield return new WaitForSeconds(0.5f);
        anim.Play("Idle"); 

        cronometroAtaque = tempoEntreAtaques;
        podeAgir = true;
    }

    void Morrer()
    {
        taMorto = true;
        podeAgir = false;
        StopAllCoroutines(); 
        
        anim.SetTrigger("Death"); 
        rb2d.linearVelocity = Vector2.zero;
        
        Collider2D meuColisor = GetComponent<Collider2D>();
        if (meuColisor != null) meuColisor.enabled = false;
        
        rb2d.bodyType = RigidbodyType2D.Kinematic;
        if (barraDeVida != null) barraDeVida.gameObject.SetActive(false);

        GameObject paredes = GameObject.Find("ParedesDaArena");
        if (paredes != null) Destroy(paredes);

        if (jogador != null)
        {
            PlayerLogic scriptDoHeroi = jogador.GetComponentInParent<PlayerLogic>();
            if (scriptDoHeroi != null) scriptDoHeroi.IniciarFimDaDemo();
        }
        Destroy(gameObject, 4f); 
    }

    public void AtivarChefe()
    {
        if (barraDeVida != null) barraDeVida.gameObject.SetActive(true);
    }

    private void OnDrawGizmosSelected()
    {
        if (pontoCheckChao != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(pontoCheckChao.position, 0.2f); // Desenha a bolinha do pé
        }
    }
}