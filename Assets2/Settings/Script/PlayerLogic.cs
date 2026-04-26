using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; 

public class PlayerLogic : MonoBehaviour 
{
    [Header("Movimentação")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 15f; 
    
    [Header("Controle de Cutscene")]
    public bool demoTerminou = false;
    
    private float inputDirection;
    private Rigidbody2D rb2d;
    private Animator anim; 
    private bool isGrounded;
    private bool querPular; 
    private float tamanhoOriginalX; 
    private float tamanhoOriginalY;

    [Header("Status e Vida")]
    public int vida = 4;
    public int vidaMaxima = 4;
    
    [Header("Dano de Queda Gradual")]
    public float alturaMinimaDano = 10f; 
    public float unidadesPorCoracaoExtra = 4f;
    public float alturaMorteInstantanea = 25f;
    private float alturaMaximaAlcancada; 

    [Header("Combate")]
    public bool taInvencivel = false; 
    public bool sofrendoKnockback = false; 
    public float tempoDoAtaque = 0.4f; 
    public bool estaAtacando = false;  
    public bool estaDefendendo = false; 
    
    [Header("Trava Pós-Defesa")]
    public bool isBlocked = false; 
    
    private Collider2D colisorDoInimigo; 
    private GameObject plataformaAtual; 

    [Header("Sons do Herói")]
    public AudioClip somPulo;
    public AudioClip somAtaque;
    public AudioClip somDano;
    public AudioClip somPasso;
    public AudioClip somBloqueioEscudo; 
    public float tempoDoPasso = 0.3f;
    private float cronometroPasso = 0f;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        tamanhoOriginalX = Mathf.Abs(transform.localScale.x);
        tamanhoOriginalY = transform.localScale.y;
        FindAnyObjectByType<HeartScript>().AtualizarCoracoes(vida, vidaMaxima);
    } 

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (!isGrounded)
        {
            if (transform.position.y > alturaMaximaAlcancada)
                alturaMaximaAlcancada = transform.position.y;
        }
        else
        {
            alturaMaximaAlcancada = transform.position.y;
        }

        // --- SE ESTIVER TRAVADO, IGNORA TODOS OS COMANDOS ---
        if (isBlocked) 
        {
            inputDirection = 0f;
            querPular = false;
            estaDefendendo = false;
        }
        else if (demoTerminou)
        {
            inputDirection = 1f; 
            taInvencivel = true; 
        }
        else
        {
            inputDirection = Input.GetAxisRaw("Horizontal");

            if ((Input.GetKey(KeyCode.X) || Input.GetButton("Fire2")) && !estaAtacando && !sofrendoKnockback)
            {
                estaDefendendo = true;
                inputDirection = 0f; 
            }
            else
            {
                estaDefendendo = false;
            }

            if (Input.GetButtonDown("Jump") && isGrounded && !estaAtacando && !estaDefendendo)
            {
                if (Input.GetAxisRaw("Vertical") < -0.5f && plataformaAtual != null)
                {
                    StartCoroutine(DescerPlataforma());
                }
                else
                {
                    querPular = true; 
                    if (somPulo != null) FindAnyObjectByType<GameManager>().TocarSom(somPulo);
                }
            }

            if ((Input.GetKeyDown(KeyCode.Z) || Input.GetButtonDown("Fire1")) && !estaAtacando && !sofrendoKnockback && !estaDefendendo)
            {
                anim.SetTrigger("Atacar");
                estaAtacando = true; 
                if (somAtaque != null) FindAnyObjectByType<GameManager>().TocarSom(somAtaque);
                rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
                Invoke("FimDoAtaque", tempoDoAtaque); 
            }
        }

        if (!estaAtacando && !estaDefendendo && !isBlocked) ViraPersonagem();

        anim.SetBool("isDefending", estaDefendendo);

        if (inputDirection != 0f && !estaAtacando && isGrounded && !estaDefendendo && !isBlocked)
        {
            anim.SetBool("isWalking", true); 
            cronometroPasso -= Time.deltaTime;
            if (cronometroPasso <= 0f)
            {
                if (somPasso != null) FindAnyObjectByType<GameManager>().TocarSom(somPasso);
                cronometroPasso = tempoDoPasso;
            }
        }
        else
        {
            anim.SetBool("isWalking", false); 
            cronometroPasso = 0f; 
        }

        anim.SetBool("isJumping", !isGrounded);
    }

    private void FixedUpdate()
    {
        if (isBlocked)
        {
            rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
            return;
        }

        if (!sofrendoKnockback && !estaAtacando && !estaDefendendo)
            rb2d.linearVelocity = new Vector2(inputDirection * moveSpeed, rb2d.linearVelocity.y);

        if (querPular && !sofrendoKnockback && !estaAtacando && !estaDefendendo)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpForce);
            querPular = false; 
            isGrounded = false; 
        }
    }

    private void VerificarDanoDeQueda()
    {
        float distanciaDaQueda = alturaMaximaAlcancada - transform.position.y;

        if (distanciaDaQueda >= alturaMorteInstantanea) MorteInstantanea();
        else if (distanciaDaQueda >= alturaMinimaDano)
        {
            float distanciaExtra = distanciaDaQueda - alturaMinimaDano;
            int danoCalculado = 1 + Mathf.FloorToInt(distanciaExtra / unidadesPorCoracaoExtra);
            AplicarDanoDeQueda(danoCalculado);
        }

        alturaMaximaAlcancada = transform.position.y;
    }

    private void AplicarDanoDeQueda(int quantidade)
    {
        if (taInvencivel) return; 

        taInvencivel = true;
        estaAtacando = false; 
        estaDefendendo = false; 
        sofrendoKnockback = true; 
        Invoke("FimDoKnockback", 0.4f); 

        if (somDano != null) FindAnyObjectByType<GameManager>().TocarSom(somDano);
        Invoke("DesligarInvencibilidade", 1.5f);

        rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
        
        vida -= quantidade;
        FindAnyObjectByType<HeartScript>().AtualizarCoracoes(vida, vidaMaxima);

        if (vida <= 0)
        {
            anim.SetTrigger("Morreu");
            rb2d.linearVelocity = Vector2.zero; 
            this.enabled = false; 
            rb2d.bodyType = RigidbodyType2D.Kinematic;
            GetComponent<Collider2D>().enabled = false;
            Invoke("ReiniciarFase", 2f); 
        }
        else anim.SetTrigger("TomouDano"); 
    }

    void ViraPersonagem()
    {
        if (inputDirection > 0f) transform.localScale = new Vector3(tamanhoOriginalX, tamanhoOriginalY, 1f);
        else if (inputDirection < 0f) transform.localScale = new Vector3(-tamanhoOriginalX, tamanhoOriginalY, 1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        AvaliarColisao(collision);
        if (collision.gameObject.CompareTag("Inimigo")) SofrerDano(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        AvaliarColisao(collision);
        if (collision.gameObject.CompareTag("Inimigo")) SofrerDano(collision.collider); 
        if (collision.gameObject.GetComponent<PlatformEffector2D>() != null)
            plataformaAtual = collision.gameObject;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
        if (collision.gameObject == plataformaAtual) plataformaAtual = null;
    }

    private void AvaliarColisao(Collision2D collision)
    {
        bool estavaNoChao = isGrounded;
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 direcaoSuperficie = collision.contacts[i].normal;
            if (direcaoSuperficie.y > 0.5f)
            {
                isGrounded = true;
                if (!estavaNoChao) VerificarDanoDeQueda();
                return; 
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("AtaqueInimigo")) SofrerDano(collision); 
        if (collision.gameObject.CompareTag("Fogo")) SofrerDano(collision); 
        if (collision.gameObject.CompareTag("Espinhos")) MorteInstantanea(); 
    }

    public void MorteInstantanea()
    {
        if (somDano != null) FindAnyObjectByType<GameManager>().TocarSom(somDano);
        vida = 0;
        FindAnyObjectByType<HeartScript>().AtualizarCoracoes(vida, vidaMaxima);
        anim.SetTrigger("Morreu");
        rb2d.linearVelocity = Vector2.zero; 
        this.enabled = false; 
        rb2d.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Collider2D>().enabled = false;
        Invoke("ReiniciarFase", 2f); 
    }

    public void SofrerDano(Collider2D colisorAtaque)
    {
        if (taInvencivel || isBlocked) return; 

        // --- A MÁGICA DA DEFESA ---
        if (estaDefendendo)
        {
            if (somBloqueioEscudo != null) FindAnyObjectByType<GameManager>().TocarSom(somBloqueioEscudo);
            StartCoroutine(TravarPorDoisSegundos()); // Chama a rotina
            return; 
        }

        taInvencivel = true;
        sofrendoKnockback = true; 
        estaAtacando = false; 
        
        if (somDano != null) FindAnyObjectByType<GameManager>().TocarSom(somDano);
        
        if (colisorAtaque.CompareTag("AtaqueInimigo") || colisorAtaque.CompareTag("Fogo"))
        {
            if (colisorAtaque.transform.parent != null)
                colisorDoInimigo = colisorAtaque.transform.parent.GetComponent<Collider2D>();
        }
        else colisorDoInimigo = colisorAtaque;

        if (colisorDoInimigo != null) Physics2D.IgnoreCollision(GetComponent<Collider2D>(), colisorDoInimigo, true);
        
        Invoke("DesligarInvencibilidade", 1.5f);
        Invoke("FimDoKnockback", 0.3f); 
        rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
        
        vida -= 1;
        FindAnyObjectByType<HeartScript>().AtualizarCoracoes(vida, vidaMaxima);
        
        if (vida <= 0)
        {
            anim.SetTrigger("Morreu");
            rb2d.linearVelocity = Vector2.zero; 
            this.enabled = false; 
            rb2d.bodyType = RigidbodyType2D.Kinematic;
            GetComponent<Collider2D>().enabled = false;
            Invoke("ReiniciarFase", 2f); 
        }
        else anim.SetTrigger("TomouDano"); 
    }
    
    // --- COROTINA CORRIGIDA QUE CONVERSA COM O ANIMATOR ---
    private IEnumerator TravarPorDoisSegundos()
    {
        isBlocked = true;
        estaDefendendo = false; 
        
        anim.SetBool("isBlocked", true); 
        
        yield return new WaitForSeconds(0.54f);
        
        isBlocked = false; 
        anim.SetBool("isBlocked", false); // <-- E ESQUECI ESSA TAMBÉM!
    }

    private void DesligarInvencibilidade()
    {
        taInvencivel = false; 
        if (colisorDoInimigo != null)
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), colisorDoInimigo, false);
            colisorDoInimigo = null; 
        }
    }

    private void FimDoKnockback() { sofrendoKnockback = false; }
    private void FimDoAtaque() { estaAtacando = false; }
    private void ReiniciarFase() { FindAnyObjectByType<GameManager>().PerderVida(); }

    private IEnumerator DescerPlataforma()
    {
        Collider2D meuColisor = GetComponent<Collider2D>();
        Collider2D colisorDaPlataforma = plataformaAtual.GetComponent<Collider2D>();
        Physics2D.IgnoreCollision(meuColisor, colisorDaPlataforma, true);
        rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, -8f);
        yield return new WaitForSeconds(0.8f);
        Physics2D.IgnoreCollision(meuColisor, colisorDaPlataforma, false);
    }

    public void ReceberCura(int quantidade)
    {
        if (vida < vidaMaxima)
        {
            vida += quantidade;
            FindAnyObjectByType<HeartScript>().AtualizarCoracoes(vida, vidaMaxima);
        }
    }

    public void IniciarFimDaDemo()
    {
        demoTerminou = true;
        Invoke("VoltarParaOMenu", 3.5f);
    }

    private void VoltarParaOMenu()
    {
        SceneManager.LoadScene("MenuPrincipal"); 
    }
}