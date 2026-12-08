using UnityEngine;

public class AngelEyeTracker : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Arraste o GameObject da Íris/Pupila (centro escuro) aqui")]
    public Transform irisTransform; // Para a pupila (iris_0)

    [Tooltip("Arraste o GameObject do Olho (círculo amarelo) aqui")]
    public Transform olhoTransform; // Para a íris amarela (olho_0)

    [Tooltip("Arraste o GameObject do seu Player aqui")]
    public Transform playerTransform; 

    [Header("Configurações de Movimento (Geral)")]
    [Tooltip("Velocidade com que o olho segue o player")]
    public float followSpeed = 5f;
    [Tooltip("Distância máxima que o olho pode se mover do centro (baseado no Player)")]
    public float maxIrisOffset = 0.5f; // Este offset se aplica a AMBOS

    [Header("Ajustes Y Específicos do Player")]
    [Tooltip("Offset Y do olho quando o player está no chão")]
    public float groundOffsetY = 0f;
    [Tooltip("Offset Y adicional quando o player está agachado (valor NEGATIVO para descer)")]
    public float slideOffsetY = -0.2f;
    [Tooltip("Offset Y adicional quando o player está no ar (valor POSITIVO para subir)")]
    public float airOffsetY = 0.2f;

    // --- EFEITO DE FLUTUAÇÃO (NOISE) ---
    [Header("Efeito de Flutuação (Noise)")]
    [Tooltip("Velocidade da flutuação (hover)")]
    public float hoverSpeed = 1f;
    [Tooltip("Amplitude (distância) da flutuação no eixo Y (para cima/baixo)")]
    public float hoverAmountY = 0.1f;
    [Tooltip("Amplitude (distância) da flutuação no eixo X (para os lados)")]
    public float hoverAmountX = 0.05f;
    // --- FIM DA FLUTUAÇÃO ---

    private Vector3 _originalIrisLocalPosition; // Posição da pupila
    private Vector3 _originalOlhoLocalPosition; // Posição do olho amarelo
    
    // --- POSIÇÃO DO ANJO (PAI) ---
    private Vector3 _originalAngelPosition; // Posição ORIGINAL do Anjo no mundo
    // --- FIM DA POSIÇÃO ---

    private float _targetOffsetY; 
    private bool _isPlayerSliding = false;
    private bool _isPlayerInAir = false;


    void Awake()
    {
        // Checagem da Pupila (iris_0)
        if (irisTransform == null)
        {
            Debug.LogError("[AngelEyeTracker] 'Iris Transform' (Pupila) não atribuído no Inspector! O script será desativado.");
            enabled = false;
            return;
        }
        
        // Checagem do Olho Amarelo (olho_0)
        if (olhoTransform == null)
        {
            Debug.LogError("[AngelEyeTracker] 'Olho Transform' (Olho Amarelo) não atribuído no Inspector! O script será desativado.");
            enabled = false;
            return;
        }

        if (playerTransform == null)
        {
            Debug.LogError("[AngelEyeTracker] 'Player Transform' não atribuído no Inspector!");
            enabled = false;
            return;
        }

        _originalIrisLocalPosition = irisTransform.localPosition;
        _originalOlhoLocalPosition = olhoTransform.localPosition; 

        // Guarda a Posição Original do Anjo (Pai)
        _originalAngelPosition = transform.position;
    }

    void OnEnable()
    {
        PlayerMovement.OnPlayerStateChanged += UpdatePlayerState;
        Debug.Log("[AngelEyeTracker] Inscrito nos eventos do Player.");
    }

    void OnDisable()
    {
        PlayerMovement.OnPlayerStateChanged -= UpdatePlayerState;
        Debug.Log("[AngelEyeTracker] Desinscrito dos eventos do Player.");
    }

    // Este método controla o TARGET (baseado no Player)
    private void UpdatePlayerState(bool isGrounded, bool isSliding)
    {
        _isPlayerSliding = isSliding;
        _isPlayerInAir = !isGrounded; 

        if (_isPlayerSliding)
        {
            _targetOffsetY = slideOffsetY;
        }
        else if (_isPlayerInAir)
        {
            _targetOffsetY = airOffsetY;
        }
        else // No chão e não deslizando
        {
            _targetOffsetY = groundOffsetY;
        }
    }

    void Update()
    {
        if (playerTransform == null) return; 
        
        // --- LÓGICA 1: MOVIMENTO DA PUPILA (iris_0) ---
        // A flutuação (hover) NÃO é aplicada aqui, pois o PAI (Anjo) já está flutuando
        float targetIrisY_Player = _originalIrisLocalPosition.y + _targetOffsetY;
        float clampedIrisY_Player = Mathf.Clamp(
            targetIrisY_Player,
            _originalIrisLocalPosition.y - maxIrisOffset,
            _originalIrisLocalPosition.y + maxIrisOffset
        );

        Vector3 finalIrisLocalPosition = new Vector3(
            _originalIrisLocalPosition.x, // Apenas posição X original
            clampedIrisY_Player,          // Apenas posição Y (do Player)
            _originalIrisLocalPosition.z
        );

        // Suaviza o movimento
        irisTransform.localPosition = Vector3.Lerp(
            irisTransform.localPosition,
            finalIrisLocalPosition,
            followSpeed * Time.deltaTime
        );
        // --- FIM DA LÓGICA 1 ---


        // --- LÓGICA 2: MOVIMENTO DO OLHO AMARELO (olho_0) ---
        // A flutuação (hover) NÃO é aplicada aqui, pois o PAI (Anjo) já está flutuando
        float targetOlhoY_Player = _originalOlhoLocalPosition.y + _targetOffsetY;
        float clampedOlhoY_Player = Mathf.Clamp(
            targetOlhoY_Player,
            _originalOlhoLocalPosition.y - maxIrisOffset,
            _originalOlhoLocalPosition.y + maxIrisOffset
        );

        Vector3 finalOlhoLocalPosition = new Vector3(
            _originalOlhoLocalPosition.x, // Apenas posição X original
            clampedOlhoY_Player,          // Apenas posição Y (do Player)
            _originalOlhoLocalPosition.z
        );

        // Suaviza o movimento
        olhoTransform.localPosition = Vector3.Lerp(
            olhoTransform.localPosition,
            finalOlhoLocalPosition,
            followSpeed * Time.deltaTime 
        );
        // --- FIM DA LÓGICA 2 ---

        
        // --- LÓGICA 3: FLUTUAÇÃO DO ANJO INTEIRO ---
        // (Isso move o Corpo, Sclera, Olho e Íris juntos)
        float hoverY = _originalAngelPosition.y + (Mathf.Sin(Time.time * hoverSpeed) * hoverAmountY);
        float hoverX = _originalAngelPosition.x + (Mathf.Cos(Time.time * hoverSpeed * 0.7f) * hoverAmountX); 

        // Aplica a flutuação AO ANJO INTEIRO (o objeto pai)
        transform.position = new Vector3(hoverX, hoverY, _originalAngelPosition.z);
        // --- FIM DA LÓGICA 3 ---
    }
}