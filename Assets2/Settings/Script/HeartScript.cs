using UnityEngine;
using UnityEngine.UI;

public class HeartScript : MonoBehaviour //Função para a animação da tela do coração
{
    public Image[] coracao;
    public Sprite cheio;
    public Sprite vazio;

    // Transformamos a função em PUBLIC e pedimos a vida do Herói como parâmetro
    public void AtualizarCoracoes(int vidaDoHeroi, int vidaMaximaDoHeroi)
    {
        for (int i = 0; i < coracao.Length; i++)
        {
            // A mesma lógica, mas usando as variáveis que vieram do Herói
            if(i < vidaDoHeroi)
            {
                coracao[i].sprite = cheio;
            }
            else
            {
                coracao[i].sprite = vazio;
            }

            if(i < vidaMaximaDoHeroi)
            {
                coracao[i].enabled = true;
            }
            else
            {
                coracao[i].enabled = false;
            }
        }
    }
}