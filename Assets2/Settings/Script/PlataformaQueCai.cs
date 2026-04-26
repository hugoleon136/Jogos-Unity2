using UnityEngine;
using System.Collections;

public class PlataformaQueCai : MonoBehaviour
{
    [Header("Configurações da Queda")]
    [Tooltip("Tempo em segundos que a plataforma espera antes de despencar")]
    public float tempoParaCair = 0.4f;

    [Tooltip("Tempo até a madeira sumir do jogo para não pesar a memória")]
    public float tempoParaDestruir = 2f;

    private Rigidbody2D rb2d;
    private bool jaPisou = false;

    void Start()
    {
        // Pega o componente de física da madeira
        rb2d = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica se quem bateu foi o Jogador e se a ponte já não está caindo
        if (collision.gameObject.CompareTag("groundCheck") && !jaPisou)
        {
            // Uma checagem de segurança extra: garante que o jogador está em cima da madeira 
            // (Para a ponte não cair se ele apenas bater a cabeça por baixo dela)
            if (collision.transform.position.y > transform.position.y)
            {
                jaPisou = true;
                StartCoroutine(Despencar());
            }
        }
    }

    private IEnumerator Despencar()
    {
        // 1. Opcional: Aqui você pode tocar um som de madeira quebrando usando o seu GameManager!
        // FindAnyObjectByType<GameManager>().TocarSom(somMadeiraQuebrando);

        // 2. Espera a fração de segundo que você configurou no Inspector
        yield return new WaitForSeconds(tempoParaCair);

        // 3. LIGA A GRAVIDADE! (O Kinematic vira Dynamic e a madeira cai)
        rb2d.bodyType = RigidbodyType2D.Dynamic;

        // 4. Manda o Unity destruir o objeto depois de um tempo para não encher a memória do computador
        Destroy(gameObject, tempoParaDestruir);
    }
}
