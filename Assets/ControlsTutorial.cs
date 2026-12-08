using UnityEngine;

public class ControlsTutorial : MonoBehaviour
{
    [Header("Painéis de UI")]
    [Tooltip("Arraste o painel/imagem com os controles de PC aqui")]
    public GameObject pcControlsUI;

    [Tooltip("Arraste o painel/imagem com os controles de Mobile aqui")]
    public GameObject mobileControlsUI;

    [Tooltip("Arraste o botão de Pause normal do seu jogo aqui")]
    public GameObject pauseButton; // Botão de pause da gameplay

    private bool tutorialAtivo = true;

    // --- NOVO ---
    // Chave para salvar o progresso do tutorial no PlayerPrefs
    private const string TUTORIAL_VISTO_KEY = "TutorialVisto";
    // --- FIM DO NOVO ---

    void Awake()
    {
        // --- LÓGICA ATUALIZADA ---
        // Checa se o jogador já viu o tutorial
        if (PlayerPrefs.GetInt(TUTORIAL_VISTO_KEY, 0) == 1)
        {
            // O jogador já jogou antes.
            // Começa o jogo imediatamente e se auto-destrói.
            tutorialAtivo = false;
            Time.timeScale = 1f; // Garante que o jogo não está pausado
            if (pauseButton != null)
            {
                pauseButton.SetActive(true); // Garante que o botão de pause apareça
            }
            Destroy(gameObject); // Não precisamos mais deste script
            return; // Para de executar o resto do Awake()
        }
        // --- FIM DA LÓGICA ATUALIZADA ---

        // Se chegou aqui, é a PRIMEIRA VEZ do jogador.
        // 1. Pausa o jogo
        Time.timeScale = 0f;
        tutorialAtivo = true;

        // Esconde o botão de pause normal
        if (pauseButton != null)
        {
            pauseButton.SetActive(false);
        }

        // Esconde os dois painéis para garantir
        if (pcControlsUI != null) pcControlsUI.SetActive(false);
        if (mobileControlsUI != null) mobileControlsUI.SetActive(false);

        // 2. Decide qual painel mostrar
        #if UNITY_EDITOR || UNITY_STANDALONE
            if (pcControlsUI != null)
            {
                pcControlsUI.SetActive(true);
            }
        #elif UNITY_ANDROID || UNITY_IOS
             if (mobileControlsUI != null)
            {
                mobileControlsUI.SetActive(true);
            }
        #endif
    }

    void Update()
    {
        if (!tutorialAtivo) return;

        // 3. Espera por qualquer input para fechar o tutorial
        if (Input.GetButtonDown("Jump") || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            StartGame();
        }
    }

    private void StartGame()
    {
        // 4. Despausa o jogo
        Time.timeScale = 1f;
        tutorialAtivo = false;

        // Esconde os painéis de tutorial
        if (pcControlsUI != null) pcControlsUI.SetActive(false);
        if (mobileControlsUI != null) mobileControlsUI.SetActive(false);

        // Mostra o botão de pause normal
        if (pauseButton != null)
        {
            pauseButton.SetActive(true);
        }

        // --- NOVO ---
        // Salva que o jogador viu o tutorial, para não mostrar de novo
        PlayerPrefs.SetInt(TUTORIAL_VISTO_KEY, 1);
        PlayerPrefs.Save();
        // --- FIM DO NOVO ---

        // Opcional: Destrói este objeto
        Destroy(gameObject);
    }
}