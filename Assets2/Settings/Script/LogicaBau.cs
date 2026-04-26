using UnityEngine;

public class LogicaBau : MonoBehaviour
{
    private Animator anim;
    private bool jaAberto = false; // Impede que o jogador ganhe pontos infinitos

    [Header("Configurações do Tesouro")]
    public int pontosDoBau = 200;
    public AudioClip somAbrir; // <-- A NOVA VARIÁVEL DO SOM AQUI!

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se a ESPADA do Cavaleiro bater no baú E ele ainda não estiver aberto...
        if (collision.CompareTag("AtaqueHeroKnight") && !jaAberto)
        {
            AbrirTesouro();
        }
    }

    void AbrirTesouro()
    {
        jaAberto = true; // Tranca o baú para não dar mais pontos e nem tocar o som de novo
        
        anim.SetTrigger("Abrir"); // Chama a animação

        // Procura o GameManager na fase
        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null)
        {
            gm.GanharPontos(pontosDoBau); // Entrega os pontos
            
            // --- TOCA O SOM SE VOCÊ TIVER COLOCADO UM LÁ NO UNITY ---
            if (somAbrir != null) 
            {
                gm.TocarSom(somAbrir);
            }
        }
    }
}
