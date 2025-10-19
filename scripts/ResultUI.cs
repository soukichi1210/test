using UnityEngine;
using TMPro;
using Photon.Pun;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;

    private void Start()
    {
        // 保存された勝者名を取得して表示
        string winner = PlayerPrefs.GetString("WinnerName", "不明");
        resultText.text = $"勝者: {winner}";
    }

    // ホストが押したとき
    public void OnStartButtonPressed()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            // 全員を同時にゲームシーンへ
            PhotonNetwork.LoadLevel("title");
        }
    }
}
