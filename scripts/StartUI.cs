using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Photon.Pun;
using Photon.Realtime; //  追加

// Photon コールバックを受け取るため MonoBehaviourPunCallbacks を継承
public class StartUI : MonoBehaviourPunCallbacks
{
    [SerializeField] private TMP_InputField nameInput;

    public void OnJoinButtonPressed()
    {
        string playerName = nameInput.text;

        if (string.IsNullOrWhiteSpace(playerName))
            playerName = "プレイヤー" + Random.Range(1, 1000);

        // PlayerPrefs に保存（再利用用）
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save();

        // Photon のニックネームに設定
        PhotonNetwork.NickName = playerName;

        // サーバー接続
        PhotonNetwork.ConnectUsingSettings();

        Debug.Log($"名前設定: {playerName}");
    }

    // マスターに接続完了時のコールバック
    public override void OnConnectedToMaster()
    {
        Debug.Log("Photonに接続しました！");

        // 直接ルームに入る（なければ作成）
        RoomOptions options = new RoomOptions { MaxPlayers = 4 };
        PhotonNetwork.JoinOrCreateRoom("DefaultRoom", options, TypedLobby.Default);
    }

    // ルームに参加できたとき
    public override void OnJoinedRoom()
    {
        Debug.Log("ルームに参加しました！");

        // ルームに最初に入った人（ホスト）の場合
        if (PhotonNetwork.IsMasterClient)
        {
            // ルームが自分しかいなければ PlayerCount = 2 にする
            if (PhotonNetwork.CurrentRoom.PlayerCount == 1)
            {
                PlayerPrefs.SetInt("PlayerCount", 2);
                PlayerPrefs.Save();
                Debug.Log("ホストなので PlayerCount=2 に設定しました");
            }
        }

        // ?? ここでロビーシーンに遷移してもよい
        SceneManager.LoadScene("LobbyScene");
    }
}
