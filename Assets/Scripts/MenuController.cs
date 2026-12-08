using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuController : MonoBehaviour
{
    [Header("Sons")]
    public AudioClip somDeClique;

    [Header("Configurações")]
    public string gameSceneName = "GameScene";
    public GameObject optionsPanel;
    public GameObject skinsPanel;
    
    [Header("UI Texts")]
    public TextMeshProUGUI totalAurasText;
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        if (optionsPanel) optionsPanel.SetActive(false);
        if (skinsPanel) skinsPanel.SetActive(false);
        AtualizarDisplayDeAuras();
        AtualizarDisplayDeRecorde();
    }
    
    public void AtualizarDisplayDeAuras()
    {
        if (totalAurasText != null)
        {
            int aurasTotais = PlayerPrefs.GetInt("TotalAuras", 0);
            totalAurasText.text = "Aura Points: " + aurasTotais.ToString();
        }
    }

    void AtualizarDisplayDeRecorde()
    {
        if (highScoreText != null)
        {
            float recorde = PlayerPrefs.GetFloat("HighScore", 0f);
            highScoreText.text = "Record: " + recorde.ToString("F2");
        }
    }
    
    // --- MÉTODOS PARA OS BOTÕES ---

    public void OnRequestAuraReward_Click()
    {   
        PlayClickSound();
        if (AdsManager.Instance != null)
        {
            AdsManager.Instance.ShowRewardedAd(AdsManager.Instance.GrantAuraReward);
        }
    }

    public void OnSkinsButton_Click() { PlayClickSound(); if (skinsPanel != null) skinsPanel.SetActive(true); }
    public void OnSkinsPanel_CloseButton_Click() { PlayClickSound(); if (skinsPanel != null) skinsPanel.SetActive(false); }
    
    // ATUALIZADO AQUI
    public void OnPlayButton()
    {
        PlayClickSound();
        // NOVO: Chama o banner ad para aparecer na cena do jogo
        if (AdsManager.Instance != null)
        {
            AdsManager.Instance.ShowBannerAd();
        }
        SceneManager.LoadScene(gameSceneName); 
    }

    public void OnOptionsButton() { PlayClickSound(); if (optionsPanel) optionsPanel.SetActive(true); }
    public void OnCloseOptions() { PlayClickSound(); if (optionsPanel) optionsPanel.SetActive(false); }
    public void OnQuitButton()
    {
        PlayClickSound();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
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