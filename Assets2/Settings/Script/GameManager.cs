using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static int pontosGlobais = 0;
    public static int vidasGlobais = 3;

    [Header("Textos da Tela")]
    public TextMeshProUGUI textoPontos; 
    public TextMeshProUGUI textoVidas;
    public TextMeshProUGUI textoTempo; 

    [Header("Interfaces")]
    public GameObject telaGameOver;
    public GameObject painelPausa; 

    [Header("Áudio")]
    public AudioSource emissorDeEfeitos; 

    [Header("Relógio")]
    public float tempoMaximo = 300f; 
    private float tempoAtual;
    private bool jogoPausado = false;
    private bool tempoEsgotado = false;

    void Start()
    {
        if (telaGameOver != null) telaGameOver.SetActive(false);
        if (painelPausa != null) painelPausa.SetActive(false);
        
        // GARANTE QUE O RELÓGIO VOLTE A APARECER AO INICIAR/REINICIAR
        if (textoTempo != null) textoTempo.gameObject.SetActive(true);

        tempoAtual = tempoMaximo; 
        Time.timeScale = 1f; 
        AtualizarTela();
    }

    void Update()
    {
        if (telaGameOver != null && telaGameOver.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                ReiniciarJogo();
            }
        }
        else 
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                TogglePause();
            }
        }

        if (!jogoPausado && !tempoEsgotado && (telaGameOver == null || !telaGameOver.activeSelf))
        {
            tempoAtual -= Time.deltaTime; 

            if (tempoAtual <= 0f)
            {
                tempoAtual = 0f;
                tempoEsgotado = true;
                FimDoTempo();
            }
            
            AtualizarRelogio();
        }
    }

    public void TogglePause()
    {
        jogoPausado = !jogoPausado; 

        if (jogoPausado)
        {
            Time.timeScale = 0f; 
            if (painelPausa != null) painelPausa.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f; 
            if (painelPausa != null) painelPausa.SetActive(false);
        }
    }

    public void GanharPontos(int valor) { pontosGlobais += valor; AtualizarTela(); }

    public void PerderVida()
    {
        vidasGlobais -= 1;
        AtualizarTela();
        
        if (vidasGlobais <= 0) 
        {
            if (telaGameOver != null) telaGameOver.SetActive(true);
            
            // --- ESTA LINHA FAZ O RELÓGIO SUMIR NO GAME OVER ---
            if (textoTempo != null) textoTempo.gameObject.SetActive(false);
            
            Time.timeScale = 0f;
        } 
        else 
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void TocarSom(AudioClip som)
    {
        if (emissorDeEfeitos != null && som != null)
        {
            emissorDeEfeitos.PlayOneShot(som); 
        }
    }

    private void AtualizarTela() 
    {
        if (textoPontos != null) textoPontos.text = "Pontos: " + pontosGlobais;
        if (textoVidas != null) textoVidas.text = "Vidas: " + vidasGlobais;
    }

    private void AtualizarRelogio()
    {
        if (textoTempo != null)
        {
            int minutos = Mathf.FloorToInt(tempoAtual / 60);
            int segundos = Mathf.FloorToInt(tempoAtual % 60);
            textoTempo.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
    }

    private void FimDoTempo()
    {
        PlayerLogic heroi = FindAnyObjectByType<PlayerLogic>();
        if (heroi != null)
        {
            heroi.MorteInstantanea();
        }
    }

    public void ReiniciarJogo() 
    {
        pontosGlobais = 0;
        vidasGlobais = 3;
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}