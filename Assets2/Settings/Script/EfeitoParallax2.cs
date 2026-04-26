using UnityEngine;

public class EfeitoParallax2 : MonoBehaviour //Efeito melhorado para que o fundo do cenário tenha deslocamento tanto no eixo "x" quanto no eixo "y"
{
    [Header("Conexões")]
    [Tooltip("Arraste a sua Main Camera da Hierarchy para este espaço.")]
    public Transform cameraDoJogo; 
    
    [Header("Configuração de Profundidade")]
    [Tooltip("0 = Parado no mundo | 1 = Grudado na câmera")]
    public float velocidadeParallaxX; // Controla o movimento Esquerda/Direita
    public float velocidadeParallaxY; // Controla o movimento Cima/Baixo

    private float posicaoInicialX;
    private float posicaoInicialY; // O código agora memoriza a altura inicial também

    void Start()
    {
        // Anota onde a imagem nasceu (X e Y)
        posicaoInicialX = transform.position.x;
        posicaoInicialY = transform.position.y;
    }

    void Update()
    {
        // Calcula a distância pros dois lados
        float distanciaX = cameraDoJogo.position.x * velocidadeParallaxX;
        float distanciaY = cameraDoJogo.position.y * velocidadeParallaxY;

        // Move a imagem acompanhando a câmera nos dois eixos
        transform.position = new Vector3(posicaoInicialX + distanciaX, posicaoInicialY + distanciaY, transform.position.z);
    }
}