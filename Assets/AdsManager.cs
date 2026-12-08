using UnityEngine;
using UnityEngine.Advertisements;
using System;       // Essencial para usar 'Action'
using System.Collections; // NOVO: Essencial para usar Coroutines

public class AdsManager : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    public static AdsManager Instance { get; private set; }

    [Header("Ad Unit IDs")]
    [SerializeField] private string _androidGameId = "YOUR_ANDROID_GAME_ID";
    [SerializeField] private string _iosGameId = "";
    [SerializeField] private bool _testMode = true;
    [SerializeField] private string _androidInterstitialUnitId = "Interstitial_Android";
    [SerializeField] private string _androidRewardedUnitId = "Rewarded_Android";
    [SerializeField] private string _androidBannerUnitId = "Banner_Android";
    
    [Header("Settings")]
    [Tooltip("Mostrar anúncio Interstitial a cada X mortes")]
    [SerializeField] private int _showInterstitialOnDeathCount = 3;
    [Tooltip("Auras ganhas ao assistir um anúncio no menu principal")]
    [SerializeField] private int _menuAuraRewardAmount = 500;

    // NOVO: Configuração de Refresh do Banner
    [Header("Banner Settings")]
    [Tooltip("Tempo (em segundos) para atualizar o banner")]
    [SerializeField] private float _bannerRefreshRate = 30f;

    private Action _onRewardedAdSuccessCallback; 
    private static int _currentDeathCount = 0;
    private string _gameId;

    // NOVO: Variáveis para controlar o refresh do banner
    private Coroutine _refreshBannerCoroutine;
    private bool _isBannerActive = false;

    void Awake()
    {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
        } else {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAds();
        }
    }

    public void InitializeAds()
    {
        _gameId = (Application.platform == RuntimePlatform.IPhonePlayer) ? _iosGameId : _androidGameId;
        if (!Advertisement.isInitialized && Advertisement.isSupported) {
            Advertisement.Initialize(_gameId, _testMode, this);
        }
    }

    // --- Public Methods ---
    public void ShowInterstitialAdAfterDefeat()
    {
        _currentDeathCount++;
        if (_currentDeathCount > 0 && _currentDeathCount % _showInterstitialOnDeathCount == 0) {
            ShowAd(_androidInterstitialUnitId);
        }
    }

    public void ShowRewardedAd(Action onCompleteCallback)
    {
        _onRewardedAdSuccessCallback = onCompleteCallback;
        ShowAd(_androidRewardedUnitId);
    }
    
    public void GrantAuraReward()
    {
        int currentAuras = PlayerPrefs.GetInt("TotalAuras", 0);
        PlayerPrefs.SetInt("TotalAuras", currentAuras + _menuAuraRewardAmount);
        PlayerPrefs.Save();
        
        MenuController menu = FindFirstObjectByType<MenuController>();
        if(menu != null) {
            menu.AtualizarDisplayDeAuras();
        }
    }

    // --- LÓGICA DE BANNER ATUALIZADA ---
    public void ShowBannerAd()
    {
        if (_isBannerActive) return; // Se o banner já está ativo, não faz nada

        Debug.Log("Mostrando Banner Ad e iniciando Refresh Loop.");
        _isBannerActive = true;
        Advertisement.Banner.SetPosition(BannerPosition.TOP_CENTER);
        Advertisement.Banner.Show(_androidBannerUnitId);

        // Para o caso de uma rotina antiga ainda estar rodando
        if (_refreshBannerCoroutine != null) {
            StopCoroutine(_refreshBannerCoroutine);
        }
        // Inicia o loop de atualização
        _refreshBannerCoroutine = StartCoroutine(RefreshBannerLoop());
    }

    public void HideBannerAd()
    {
        if (!_isBannerActive) return; // Se o banner já está escondido, não faz nada

        Debug.Log("Escondendo Banner Ad e parando Refresh Loop.");
        _isBannerActive = false;
        Advertisement.Banner.Hide();

        // Para o loop de atualização
        if (_refreshBannerCoroutine != null) {
            StopCoroutine(_refreshBannerCoroutine);
            _refreshBannerCoroutine = null;
        }
    }

    // NOVO: A Coroutine que faz a atualização
    private IEnumerator RefreshBannerLoop()
    {
        // Espera o tempo definido (ex: 30 segundos)
        yield return new WaitForSeconds(_bannerRefreshRate);

        while (_isBannerActive)
        {
            Debug.Log("Atualizando banner (Hide/Show)...");
            // Esconde o banner atual
            Advertisement.Banner.Hide();
            // Espera um frame para garantir que foi escondido
            yield return new WaitForSeconds(0.5f);
            // Mostra um novo banner (puxando um novo anúncio)
            Advertisement.Banner.Show(_androidBannerUnitId);

            // Espera o próximo ciclo de atualização
            yield return new WaitForSeconds(_bannerRefreshRate);
        }
    }

    // --- FIM DA LÓGICA DE BANNER ---

    private void LoadAd(string adUnitId) { Advertisement.Load(adUnitId, this); }
    private void ShowAd(string adUnitId) { Advertisement.Show(adUnitId, this); }

    // --- IUnityAds Callbacks ---
    public void OnInitializationComplete()
    {
        LoadAd(_androidInterstitialUnitId);
        LoadAd(_androidRewardedUnitId);
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message) { }
    public void OnUnityAdsAdLoaded(string adUnitId) { }
    public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message) { }
    public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message) { }
    public void OnUnityAdsShowStart(string adUnitId) { }
    public void OnUnityAdsShowClick(string adUnitId) { }

    public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState)
    {
        if (adUnitId.Equals(_androidRewardedUnitId) && showCompletionState == UnityAdsShowCompletionState.COMPLETED)
        {
            _onRewardedAdSuccessCallback?.Invoke();
        }
        _onRewardedAdSuccessCallback = null;
        LoadAd(adUnitId);
    }
}