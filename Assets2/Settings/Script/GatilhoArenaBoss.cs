using UnityEngine;

public class GatilhoArenaBoss : MonoBehaviour
{
    [Header("Configurações")]
    public Transform pontoCentralDaCamera;
    public GameObject grupoDeParedes;

    private Camera cameraPrincipal;
    private bool lutaComecou = false;

    void Start()
    {
        cameraPrincipal = Camera.main;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se o herói pisar na entrada e a luta ainda não começou
        if (collision.CompareTag("groundCheck") && !lutaComecou)
        {
            lutaComecou = true;
        
            if (grupoDeParedes != null) grupoDeParedes.SetActive(true);

            TravarCamera();

            // --- A MÁGICA: Encontra o chefe e manda ele mostrar a barra ---
            BossHeavyBandit boss = FindAnyObjectByType<BossHeavyBandit>();
            if (boss != null)
            {
                boss.AtivarChefe();
            }
        }
    }

    void TravarCamera()
    {
        // O Truque Mágico: Pega todos os scripts grudados na câmera (como CameraFollow) e desliga!
        MonoBehaviour[] scripts = cameraPrincipal.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            script.enabled = false;
        }

        // Teletransporta a câmera para o meio da Arena
        cameraPrincipal.transform.position = new Vector3(
            pontoCentralDaCamera.position.x, 
            pontoCentralDaCamera.position.y, 
            cameraPrincipal.transform.position.z
        );
    }
}