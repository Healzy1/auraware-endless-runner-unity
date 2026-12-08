using UnityEngine;

public class ToggleSoundUI : MonoBehaviour
{
    // Mantém o método para Toggle (se futuramente usar Toggle UI)
    public void OnToggleChanged(bool value)
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.ToggleSound();
        else
            Debug.LogWarning("SoundManager.Instance é null ao tentar alternar som.");
    }

    // NOVO: método sem parâmetro para ligar ao Button -> OnClick()
    public void OnToggleButtonClicked()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.ToggleSound();
        else
            Debug.LogWarning("SoundManager.Instance é null ao tentar alternar som.");
    }
}