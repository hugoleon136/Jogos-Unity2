using UnityEngine;

public class EfeitoParallax : MonoBehaviour //Efeito para que o fundo de tela do cenário tenha deslocamento
{
    [Header("Conexões")]
    [Tooltip("Arraste a sua Main Camera da Hierarchy para este espaço.")]
    public Transform cameraDoJogo; 
    
    [Header("Configuração de Profundidade")]
    [Tooltip("0 = Parado no mundo | 1 = Grudado na câmera | Valores como 0.5 dão o efeito 3D.")]
    public float velocidadeParallax; 

    private float posicaoInicialX;

    void Start()
    {
        // O script anota mentalmente onde a imagem nasceu no mapa
        posicaoInicialX = transform.position.x;
    }

    void Update()
    {
        // Calcula a distância mágica multiplicando a posição da câmera pelo peso do efeito
        float distancia = cameraDoJogo.position.x * velocidadeParallax;

        // Move a imagem acompanhando o movimento
        transform.position = new Vector3(posicaoInicialX + distancia, transform.position.y, transform.position.z);
    }
}
