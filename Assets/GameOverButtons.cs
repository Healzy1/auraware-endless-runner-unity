using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";
    
    [Header("Referências")]
    [Tooltip("Arraste o botão de Reviver aqui")]
    public GameObject reviveButton;

    private PlayerMovement _player;
    
    [Header("Sons")]
    public AudioClip somDeClique;

    // A função OnEnable é chamada toda vez que o painel se torna ativo
    private void OnEnable()
    {
        SoundManager.Instance.musicaDeFundo.Pause();
        // Encontra o jogador na cena automaticamente
        if (_player == null)
        {
            _player = FindFirstObjectByType<PlayerMovement>();
        }

        // Verifica se o botão de reviver deve aparecer
        if (reviveButton != null && _player != null)
        {
            reviveButton.SetActive(_player.CanReviveThisRun);
        }
        else if (reviveButton != null)
        {
            reviveButton.SetActive(false);
        }
    }

    // CORRIGIDO: Agora chama a função correta 'AttemptRevive' do PlayerMovement
    public void OnReviveButtonClick()
    {
        SoundManager.Instance.musicaDeFundo.UnPause();
        PlayClickSound();
        if (_player != null)
        {
            _player.AttemptRevive();
        }
        else
        {
            Debug.LogError("Referência do Jogador não encontrada! Não é possível reviver.");
        }
    }

    // Conecte ao botão de Reiniciar
    public void OnRestartButton()
    {
        PlayClickSound();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Conecte ao botão de Voltar ao Menu
    public void OnMainMenuButton()
    {
        PlayClickSound();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Método para tocar som de clique usando o SoundManager (se existir)
    private void PlayClickSound()
    {
        if (SoundManager.Instance != null && somDeClique != null)
        {
            SoundManager.Instance.PlayClip(somDeClique);
        }
    }
}
