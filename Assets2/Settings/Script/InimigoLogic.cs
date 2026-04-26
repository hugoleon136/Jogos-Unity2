using UnityEngine;

public class InimigoLogic : MonoBehaviour //Lógica do inimigo
{
    [Header("Status do Inimigo")]
    public int vida = 3; // A caveira morre com 3 golpes

    private Animator anim;
    private Collider2D colisorCorpo;
    private Rigidbody2D rb2d;

    void Start()
    {
        anim = GetComponent<Animator>();
        // Pega o colisor do corpo da caveira (não o da espada dela)
        colisorCorpo = GetComponent<Collider2D>(); 
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Função que sente a hitbox animada do jogador
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se o que bateu na caveira tem a tag da espada do herói...
        if (collision.gameObject.CompareTag("AtaqueHeroKnight"))
        {
            TomarDano();
        }
    }

    private void TomarDano()
    {
        vida -= 1;

        if (vida <= 0)
        {
            // A Caveira Morre
            anim.SetTrigger("Morreu"); // Dispara a animação de morte do inimigo
            
            rb2d.linearVelocity = Vector2.zero; // Zera a velocidade para não escorregar
            rb2d.bodyType = RigidbodyType2D.Kinematic; // Desliga a gravidade do corpo
            colisorCorpo.enabled = false; // Desliga a colisão para o herói passar direto
            this.enabled = false; // Desliga esse script

            // Destrói o objeto da caveira depois de 2 segundos para sumir da tela
            Destroy(gameObject, 2f); 
        }
        else
        {
            // Se ainda tem vida, toca a animação de apanhar
            anim.SetTrigger("TomouDano");
        }
    }
}
