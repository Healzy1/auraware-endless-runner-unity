using UnityEngine;

public class GhostFade : MonoBehaviour
{
    [Tooltip("Quanto tempo (em segundos) o fantasma leva para desaparecer")]
    public float fadeDuration = 0.5f;
    [Tooltip("A cor para a qual o fantasma vai desaparecer (Alpha 0)")]
    public Color fadeColor = new Color(0f, 0.5f, 1f, 0.7f); // Cor azulada/ciano semi-transparente

    private SpriteRenderer sr;
    private float fadeTimer;

    private float scrollSpeed;

    public void SetupGhost(SpriteRenderer playerSr, float newScrollSpeed)
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null || playerSr == null)
        {
            if (sr == null) Debug.LogError("[GhostFade] O GhostPrefab não possui um componente SpriteRenderer.");
            if (playerSr == null) Debug.LogError("[GhostFade] SetupGhost recebeu playerSr nulo.");

            gameObject.SetActive(false);
            return;
        }

        sr.sprite = playerSr.sprite;
        sr.flipX = playerSr.flipX;

        Color startColor = fadeColor;
        startColor.a = 1f;
        sr.color = startColor;

        fadeTimer = 0f;
        scrollSpeed = newScrollSpeed;
    }

    void Update()
    {
        transform.Translate(Vector3.left * scrollSpeed * Time.deltaTime, Space.World);

        fadeTimer += Time.deltaTime;
        float alpha = 1.0f - (fadeTimer / fadeDuration);

        Color newColor = sr.color;
        newColor.a = alpha;
        sr.color = newColor;

        if (fadeTimer >= fadeDuration)
        {
            gameObject.SetActive(false);
        }
    }
}