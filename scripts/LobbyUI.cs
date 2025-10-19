using UnityEngine;
using UnityEngine.UI;

using TMPro;
using Photon.Pun;
using Photon.Realtime;

public class LobbyUI : MonoBehaviourPunCallbacks
{
    [SerializeField] private TMP_Text playerListText; // 参加者一覧用
    [SerializeField] private TMP_Text myNameText;     // 自分の名前用
    [SerializeField] private Button startButton;

    private void Start()
    {
        // 自分の名前を表示
        myNameText.text = $"あなた: {PhotonNetwork.NickName}";
        UpdatePlayerList();

        // ホストだけボタンを有効化
        startButton.interactable = PhotonNetwork.IsMasterClient;
    }

    // プレイヤーが入った時に呼ばれる
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
    }

    // プレイヤーが抜けた時に呼ばれる
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
    }

    // 一覧を更新
    private void UpdatePlayerList()
    {
        playerListText.text = "参加者一覧:\n";
        foreach (var player in PhotonNetwork.PlayerList)
        {
            playerListText.text += $"{player}\n";
        }
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        // ホストが変わったらボタン権限を更新
        startButton.interactable = PhotonNetwork.IsMasterClient;
    }

    // ホストが押したとき
    public void OnStartButtonPressed()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            // 全員を同時にゲームシーンへ
            PhotonNetwork.LoadLevel("GameScene");
        }
    }
}
