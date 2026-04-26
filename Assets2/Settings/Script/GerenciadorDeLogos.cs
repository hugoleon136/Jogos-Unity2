using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciadorDeLogos : MonoBehaviour
{
    [Header("As Telas")]
    public GameObject logo1;
    public GameObject logo2;

    [Header("Configurações")]
    [Tooltip("Tempo em segundos que cada tela fica aparecendo")]
    public float tempoPorLogo = 3f;
    [Tooltip("O nome exato da cena do seu menu principal")]
    public string nomeDaCenaMenu = "MenuPrincipal";

    private float cronometro = 0f;
    private int logoAtual = 1; // Controla em qual logo estamos (1 ou 2)

    void Start()
    {
        // Garante que o jogo comece com a primeira tela ligada e a segunda desligada
        if (logo1 != null) logo1.SetActive(true);
        if (logo2 != null) logo2.SetActive(false);
    }

    void Update()
    {
        // O relógio começa a rodar sozinho
        cronometro += Time.deltaTime;

        // SE O JOGADOR APERTAR O BOTÃO PULAR (Enter, Espaço, ou clique) 
        // OU SE O TEMPO ACABAR:
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetButtonDown("Jump") || Input.GetButtonDown("Fire1") || cronometro >= tempoPorLogo)
        {
            AvancarTela();
        }
    }

    private void AvancarTela()
    {
        if (logoAtual == 1)
        {
            // Apaga a Logo 1 e acende a Logo 2
            if (logo1 != null) logo1.SetActive(false);
            if (logo2 != null) logo2.SetActive(true);
            
            // Zera o relógio para a Logo 2 ter seus próprios 3 segundos!
            cronometro = 0f; 
            logoAtual = 2;
        }
        else if (logoAtual == 2)
        {
            // Acabaram as logos! Vai direto para o Menu Principal.
            SceneManager.LoadScene(nomeDaCenaMenu);
        }
    }
}
