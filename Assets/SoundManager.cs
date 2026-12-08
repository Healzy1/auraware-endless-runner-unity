using UnityEngine;
using UnityEngine.SceneManagement; // Necessário para "ouvir" as mudanças de cena

public class SoundManager : MonoBehaviour
{
    // O "Instance" (Singleton) permite que este script seja acessado de qualquer outro script.
    public static SoundManager Instance;

    public AudioSource musicaDeFundo; // Arraste seu componente de som de MÚSICA aqui
    public AudioSource efeitosSonoros; // Arraste seu componente de som de EFEITOS aqui

    // --- ADICIONADO ---
    [Header("Clipes de Música")]
    public AudioClip menuMusicClip;
    public AudioClip gameplayMusicClip;

    [Header("Nomes das Cenas")]
    [Tooltip("O nome exato (case-sensitive) da sua cena de Menu")]
    public string menuSceneName = "MenuPrincipal"; // Mude no Inspector
    [Tooltip("O nome exato (case-sensitive) da sua cena de Gameplay")]
    public string gameplaySceneName = "Gameplay"; // Mude no Inspector
    // --- FIM DA ADIÇÃO ---


    private bool somAtivado = true;

    void Awake()
    {
        // --- O Padrão Singleton ---
        // Se já existe uma instância, destrua esta nova.
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        // Se não, esta é a instância.
        else
        {
            Instance = this;
            // Não destrua este objeto ao carregar novas cenas!
            DontDestroyOnLoad(gameObject);
            
            // --- ADICIONADO ---
            // Se inscreve no evento que é chamado toda vez que uma cena é carregada
            SceneManager.sceneLoaded += OnSceneLoaded;
            // --- FIM DA ADIÇÃO ---
        }
        // --- Fim do Singleton ---
    }

    // --- ADICIONADO ---
    // Limpa a inscrição no evento quando o SoundManager for destruído
    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
    // --- FIM DA ADIÇÃO ---


    // --- ADICIONADO ---
    // Este método é chamado automaticamente pelo Unity quando uma nova cena é carregada
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Checa o nome da cena que acabou de carregar
        if (scene.name == menuSceneName)
        {
            PlayMusic(menuMusicClip);
        }
        else if (scene.name == gameplaySceneName)
        {
            PlayMusic(gameplayMusicClip);
        }
        // Opcional: Se for outra cena e você quiser parar a música:
        // else 
        // {
        //     musicaDeFundo.Stop();
        // }
    }
    // --- FIM DA ADIÇÃO ---

    // --- ADICIONADO ---
    // Um método "helper" para trocar a música de forma segura
    private void PlayMusic(AudioClip clip)
    {
        // Se o clipe for nulo (não definido no inspector), não faz nada
        if (clip == null)
        {
            Debug.LogWarning("Clipe de música nulo, não tocará nada.");
            return;
        }

        // Se já estiver tocando essa música, não reinicie
        if (musicaDeFundo.clip == clip && musicaDeFundo.isPlaying)
        {
            return;
        }

        musicaDeFundo.clip = clip;
        musicaDeFundo.loop = true; // Músicas de fundo geralmente são em loop
        musicaDeFundo.Play();
    }
    // --- FIM DA ADIÇÃO ---


    // Método que será chamado pelo botão
    public void ToggleSound()
    {
        // Inverte o valor do bool
        somAtivado = !somAtivado;

        // Atualiza os componentes de áudio
        musicaDeFundo.mute = !somAtivado;
        efeitosSonoros.mute = !somAtivado;

        // (Opcional) Você pode adicionar lógica para salvar essa preferência
        // PlayerPrefs.SetInt("SomAtivado", somAtivado ? 1 : 0);
    }

    // Toca um clipe específico uma vez
    public void PlayClip(AudioClip clip)
    {
        // Verifica se o som está ativado e se o clipe não é nulo
        if (somAtivado && clip != null)
        {
            // Usamos PlayOneShot para que vários sons possam tocar ao mesmo tempo
            efeitosSonoros.PlayOneShot(clip);
        }
    }
}