using UnityEngine;

public class CameraComLimite : MonoBehaviour
{
    [Header("Quem a câmera deve seguir?")]
    public Transform jogador;

    [Header("Ajuste de Altura")]
    public float alturaCamera = 2f;

    [Header("Limites da Fase")]
    public float limiteEsquerdo = -40f;
    public float limiteDireito;
    public float limiteInferior;
    public float limiteSuperior;

    void LateUpdate()
    {
        // Se o jogador existir, a câmera faz os cálculos
        if (jogador != null)
        {
            // Pega a altura do jogador e SOMA a altura extra que queremos
            float alvoY = jogador.position.y + alturaCamera;
            
            // O Mathf.Clamp pega a posição do jogador e "prende" ela entre o mínimo e o máximo
            float posicaoX = Mathf.Clamp(jogador.position.x, limiteEsquerdo, limiteDireito);
            float posicaoY = Mathf.Clamp(alvoY, limiteInferior, limiteSuperior);

            // Move a câmera para a posição presa, mantendo o eixo Z em -10
            transform.position = new Vector3(posicaoX, posicaoY, -10f);
        }
    }
}
