using UnityEngine;
using UnityEngine.SceneManagement;

namespace AuraWare
{
    /// <summary>
    /// Controla o menu de pausa: ativa/desativa o painel e ajusta Time.timeScale.
    /// Conecte os botões UI a OnPauseButton e OnResumeButton.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [Tooltip("Arraste o GameObject do painel de pause (PauseMenu_Panel)")]
        public GameObject PauseMenu_Panel;
        public GameObject pauseButtonObject; // Arrastar botão de pause

        // Guarda o timeScale anterior caso o jogo use valores diferentes de 1
        private float previousTimeScale = 1f;

        [Header("Sons")]
        public AudioClip somDeClique;

        private void Start()
        {
            // Garante que o painel esteja oculto no início
            if (PauseMenu_Panel != null)
                PauseMenu_Panel.SetActive(false);
        }

        private void Update()
        {
            // Opcional: alterna com a tecla Escape
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (PauseMenu_Panel != null && PauseMenu_Panel.activeSelf)
                    OnResumeButton();
                else
                    OnPauseButton();
            }
        }

        /// <summary>
        /// Chamado quando o botão Pause é clicado. Ativa o painel e pausa o jogo.
        /// </summary>
        public void OnPauseButton()
        {
            SoundManager.Instance.musicaDeFundo.Pause();
            if (PauseMenu_Panel == null) return;
            PlayClickSound();
            // Guarda o timeScale atual e pausa            
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            PauseMenu_Panel.SetActive(true);

            // Mudar visibilidade do botão de pause
            if (pauseButtonObject != null)
            {
                pauseButtonObject.SetActive(false); // Esconde o botão de pause
            }
        }

        /// <summary>
        /// Chamado quando o botão Resume é clicado. Desativa o painel e retoma o jogo.
        /// </summary>
        public void OnResumeButton()
        {
            SoundManager.Instance.musicaDeFundo.UnPause();
            if (PauseMenu_Panel == null) return;
            PlayClickSound();
            // Restaura o timeScale anterior
            Time.timeScale = previousTimeScale != 0f ? previousTimeScale : 1f;
            PauseMenu_Panel.SetActive(false);

            // Mostra o botão de pause novamente
            if (pauseButtonObject != null)
            {
                pauseButtonObject.SetActive(true);
            }
        }

        public void onRestartButton()
        {
            if (PauseMenu_Panel == null) return;
            PlayClickSound();
            // Restaura o timeScale anterior
            Time.timeScale = previousTimeScale != 0f ? previousTimeScale : 1f;
            PauseMenu_Panel.SetActive(false);
            SceneManager.LoadScene(1);
        }

        public void onMainMenuButton()
        {
            if (PauseMenu_Panel == null) return;
            PlayClickSound();
            // Restaura o timeScale anterior
            Time.timeScale = previousTimeScale != 0f ? previousTimeScale : 1f;
            PauseMenu_Panel.SetActive(false);
            SceneManager.LoadScene("MainMenu");
        }

        private void PlayClickSound()
    {
        // Pede ao SoundManager (que sobreviveu do DontDestroyOnLoad) para tocar
        if (SoundManager.Instance != null && somDeClique != null)
        {
            SoundManager.Instance.PlayClip(somDeClique);
        }
    }

    }

    
}