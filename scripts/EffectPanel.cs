using UnityEngine;
using TMPro;

public class EffectPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI effectText;
    [SerializeField] private CanvasGroup canvasGroup;

    public void Show(string text)
    {
        Debug.Log($"EffectPanel.Show åƒÇŒÇÍÇ‹ÇµÇΩ: {text}");
        if (effectText != null)
        {
            effectText.text = text;
        }

        // ìßñæÇ≈Ç‡ÉNÉäÉbÉNÇí Ç∑ÇÊÇ§Ç…ê›íË
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }
    }
}
