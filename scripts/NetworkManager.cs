using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    private void Awake()
    {
        PhotonNetwork.AutomaticallySyncScene = true; //  シーン同期を有効化
        DontDestroyOnLoad(gameObject); // シーンを跨いでも残す
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Photonに接続しました！");
        PhotonNetwork.JoinLobby(); // ロビーに入る
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("ロビーに入りました！");
        SceneManager.LoadScene("LobbyScene");
    }
}
