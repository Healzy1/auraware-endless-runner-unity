using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System; // Precisamos disso para Action

public class PlayerMovement : MonoBehaviour
{
    // Evento para notificar mudanças no estado do player
    public static event Action<bool, bool> OnPlayerStateChanged; // bool isGrounded, bool isSliding
    // LÓGICA DE PULO E MOVIMENTO
    public float jump;
    public float strongJump;
    private Rigidbody2D rb;
    private bool isGrounded;
    public Animator anim;
    public AudioClip jumpSound;

    [Header("Slide Logic")]
    public float maxSlideDuration = 1.0f; // Tempo máximo (em segundos) que o slide pode durar
    private float _slideTimer;             // Timer interno para contar o tempo de slide
    private bool _slideForcedStop = false; // Flag para impedir o slide de re-começar se o botão for segurado

    [Header("Effects")]
    public GhostEffect ghostEffect; // Referência para o script que cria fantasmas

    [Header("Game Over UI")]
    public GameObject GameOver_Panel;
    public TextMeshProUGUI finalAuraText;
    public TextMeshProUGUI highScoreText; 

    // Lógica de Revive
    private bool _canReviveThisRun = true;
    public bool CanReviveThisRun => _canReviveThisRun;
    
    private GameObject _lastCollidedEnemy;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (GameOver_Panel != null) GameOver_Panel.SetActive(false);
        _canReviveThisRun = true;

        OnPlayerStateChanged?.Invoke(isGrounded, false);
    }

    

    // --- LÓGICA DE UPDATE REESTRUTURADA PARA EVITAR CONFLITOS ---
    void Update()
    {
        // 1. Variáveis para guardar a intenção do jogador neste frame
        bool wantsToJump = false;
        bool wantsToSlide = false;

        // --- CONTROLES DE PC (TECLADO) ---
        // Apenas lê os inputs, mas não executa a ação ainda
        #if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            wantsToJump = true;
        }
        // Usa GetKey para permitir segurar o botão para agachar
        if (Input.GetKey(KeyCode.LeftShift))
        {
            wantsToSlide = true;
        }
        #endif

        // --- CONTROLES MOBILE (TOQUE NA TELA) ---
        // Se houver toques, a lógica de agachar do toque terá prioridade
        #if UNITY_ANDROID || UNITY_IOS
        if (Input.touchCount > 0)
        {
            bool touchWantsToSlide = false;
            foreach (Touch touch in Input.touches)
            {
                // Lado Direito da Tela = Pular
                if (touch.position.x > Screen.width / 2)
                {
                    if (touch.phase == TouchPhase.Began && isGrounded)
                    {
                        wantsToJump = true;
                    }
                }
                // Lado Esquerdo da Tela = Agachar
                else 
                {
                    touchWantsToSlide = true;
                }
            }
            // A intenção do toque sobrescreve a do teclado para o agache
            wantsToSlide = touchWantsToSlide;
        }
#endif

        // 2. Executa as ações UMA VEZ no final do Update, baseado na intenção final
        if (wantsToJump)
        {
            PerformJump();
        }

        // Dispara o evento de estado do jogador (se mudou)
        // Isso é importante para o AngelEyeTracker e talvez outros sistemas
        bool currentIsSliding = anim.GetBool("IsSliding"); // Pega o estado real do animator
        if (OnPlayerStateChanged != null)
        {
            OnPlayerStateChanged.Invoke(isGrounded, currentIsSliding);
        }

        // --- NOVA LÓGICA DE SLIDE COM TIMER ---
        // Substitui a linha antiga 'SetSliding(wantsToSlide);'

        bool isCurrentlySliding = anim.GetBool("IsSliding");

        if (wantsToSlide)
        {
            // O jogador está segurando o botão de slide

            if (isCurrentlySliding)
            {
                // Já estamos deslizando, então atualiza o timer
                _slideTimer += Time.deltaTime;
                if (_slideTimer > maxSlideDuration)
                {
                    // O tempo acabou! Força o fim do slide
                    SetSliding(false);
                    _slideForcedStop = true; // Impede de recomeçar o slide até soltar o botão
                }
            }
            else if (!_slideForcedStop && isGrounded) // Só pode começar a deslizar se estiver no chão
            {
                // Não estamos deslizando, e o timer não nos forçou a parar
                // Começa um novo slide
                _slideTimer = 0f;
                SetSliding(true);
            }
        }
        else
        {
            // O jogador SOLTOU o botão de slide
            _slideForcedStop = false; // Reseta o bloqueio, permitindo deslizar novamente
            if (isCurrentlySliding)
            {
                // Para o slide se ele estava ativo
                SetSliding(false);
            }
        }
        // --- FIM DA NOVA LÓGICA DE SLIDE ---
        
    }

    private void PerformJump()
    {
        isGrounded = false;
        anim.SetBool("isGrounded", false);

        rb.AddForce(Vector2.up * jump);

        if (anim.GetBool("IsSliding"))
        {
            anim.SetTrigger("StrongJump");
            rb.AddForce(Vector2.up * strongJump);
            
        }
        else
        {
            anim.SetTrigger("Jump");
            rb.AddForce(Vector2.up * jump);
        }
        if (jumpSound != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayClip(jumpSound);
        }
    }
    

    private void SetSliding(bool isSliding)
    {
        anim.SetBool("IsSliding", isSliding);

        if (ghostEffect != null)
        {
            ghostEffect.makeGhosts = isSliding;
        }
    }
    
    void OnCollisionEnter2D(Collision2D other) 
    { 
        if (other.gameObject.CompareTag("Ground")) 
        {
            isGrounded = true; 
            anim.SetBool("isGrounded", true);
            OnPlayerStateChanged?.Invoke(isGrounded, anim.GetBool("IsSliding"));
        } 
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            _lastCollidedEnemy = other.gameObject;
            Time.timeScale = 0f;
            float distanciaFinal = GameManager.Instance != null ? GameManager.Instance.Distance : 0f;
            
            if (finalAuraText != null) finalAuraText.text = "Final Aura: " + distanciaFinal.ToString("F2");
            float recordeAntigo = PlayerPrefs.GetFloat("HighScore", 0f);
            if (distanciaFinal > recordeAntigo)
            {
                PlayerPrefs.SetFloat("HighScore", distanciaFinal);
                recordeAntigo = distanciaFinal;
            }
            if (highScoreText != null) highScoreText.text = "Recorde: " + recordeAntigo.ToString("F2");
            int aurasGanhas = Mathf.FloorToInt(distanciaFinal);
            int aurasAntigas = PlayerPrefs.GetInt("TotalAuras", 0);
            PlayerPrefs.SetInt("TotalAuras", aurasAntigas + aurasGanhas);
            PlayerPrefs.Save();
            
            if (GameOver_Panel != null) GameOver_Panel.SetActive(true);
            if (AdsManager.Instance != null)
            {
                AdsManager.Instance.HideBannerAd();
                AdsManager.Instance.ShowInterstitialAdAfterDefeat();
            }
        }
    }

    public void AttemptRevive()
    {
        if (AdsManager.Instance != null && _canReviveThisRun)
        {
            AdsManager.Instance.ShowRewardedAd(ExecuteRevive);
        }
    }

    private void ExecuteRevive()
    {
        _canReviveThisRun = false;
        if (GameOver_Panel != null)
        {
            GameOver_Panel.SetActive(false);
        }
        
        if (_lastCollidedEnemy != null)
        {
            Destroy(_lastCollidedEnemy);
        }

        Time.timeScale = 1f;
        transform.position = new Vector3(transform.position.x, transform.position.y + 2f, transform.position.z);
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}

