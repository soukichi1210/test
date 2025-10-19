using UnityEngine;
using TMPro;

public class UILogger : MonoBehaviour
{
    [SerializeField] private TMP_Text logText;

    private static UILogger instance;

    private void Awake()
    {
        // シングルトンにする（どこからでも呼べるように）
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public static void Log(string message)
    {
        if (instance != null && instance.logText != null)
        {
            instance.logText.text += message + "\n";
        }
    }
}
