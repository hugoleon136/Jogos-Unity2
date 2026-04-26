using UnityEngine;

public class LogicaTesouro : MonoBehaviour //Função para os tesouros da fase que permitem ganhar pontos

{
    [Header("Configurações de Áudio")]
    public AudioClip somMoeda; // Arraste o arquivo de som para cá no Inspector
    
    
    private void OnTriggerEnter2D(Collider2D outro)
    {
        // 1. Verifica se quem encostou foi o Herói
        if (outro.CompareTag("groundCheck"))
        {
            // Toca o som no local da moeda antes dela sumir
            if (somMoeda != null)
            {
                FindAnyObjectByType<GameManager>().TocarSom(somMoeda);
            }
            FindAnyObjectByType<GameManager>().GanharPontos(10);
            Destroy(gameObject);
        }
    }
}
