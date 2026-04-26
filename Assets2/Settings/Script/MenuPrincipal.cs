using UnityEngine;
using UnityEngine.SceneManagement; // Essencial para trocar de tela!

public class MenuPrincipal : MonoBehaviour
{
    [Header("Configurações")]
    [Tooltip("Escreva aqui o nome EXATO da cena da sua fase (com letras maiúsculas e minúsculas)")]
    public string nomeDaSuaFase = "Fase1"; 

    // Esta função será ativada pelo botão "Start"
    public void Jogar()
    {
        // Garante que o tempo do jogo está normal ao carregar a fase
        Time.timeScale = 1f; 
        
        // Carrega a cena da fase
        SceneManager.LoadScene(nomeDaSuaFase);
    }

    // Esta função será ativada pelo botão "Sair" (Opcional)
    public void Sair()
    {
        Debug.Log("Saindo do jogo..."); // Mostra um aviso no console do Unity
        Application.Quit(); // Fecha a janela do jogo (só funciona no jogo final exportado)
    }
}
