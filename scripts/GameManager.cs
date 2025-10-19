using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;
using Photon.Pun;
using Photon.Realtime;

public class GameManager : MonoBehaviourPunCallbacks
{
    public static GameManager Instance { get; private set; }

    [Header("ゲーム設定")]
    [SerializeField] private int startingHP = 20;
    [SerializeField] private int startingMP = 5;
    [SerializeField] private int startingMoney = 0;
    [SerializeField] private int startingHandSize = 3;

    [Header("ハンドUI関連")]
    [SerializeField] private HandSpawner handSpawner;

    [Header("カードプール（確率付き）")]
    [SerializeField] private List<WeightedCard> cardPool;

    [Header("UI関連")]
    [SerializeField] private GameObject playerUIPrefab;
    [SerializeField] private Transform playerUIParent;
    [SerializeField] private TMP_Text turnText;

    private List<PlayerData> players = new List<PlayerData>();
    private int currentPlayerIndex = 0;
    private int turnCount = 0;
    public GuardianType Guardian { get; private set; } = GuardianType.None;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        var photonPlayers = PhotonNetwork.PlayerList;
        int count = photonPlayers.Length;

        // プレイヤーが1人なら CPU を追加
        if (count == 1)
        {
            count = 2;
        }

        for (int i = 0; i < count; i++)
        {
            string playerName;
            bool isCPU;

            // 既存のネットワークプレイヤーか、それ以外かで判定
            if (i < photonPlayers.Length)
            {
                playerName = photonPlayers[i].NickName;
                isCPU = false;
            }
            else
            {
                playerName = $"CPUプレイヤー{i + 1}";
                isCPU = true;
            }

            // PlayerData の生成
            var player = new PlayerData(
                i,
                startingHP,
                startingMP,
                startingMoney,
                playerName,
                isCPU
            );

            // Photon の ActorNumber を記録（人間プレイヤーのみ）
            if (!isCPU && i < photonPlayers.Length)
            {
                player.PhotonActorNumber = photonPlayers[i].ActorNumber;
            }

            // 初期手札を配る
            for (int j = 0; j < startingHandSize; j++)
            {
                player.Hand.Add(DrawWeightedCard());
            }

            players.Add(player);

            // UI生成と関連付け
            var uiObj = Instantiate(playerUIPrefab, playerUIParent);
            var ui = uiObj.GetComponent<PlayerUI>();
            ui.SetPlayer(player);
        }

        // 全プレイヤーの手札UIを表示
        foreach (var p in players)
        {
            handSpawner.SpawnHand(p);
        }

        // マスタークライアントが最初のターンを開始
        if (PhotonNetwork.IsMasterClient)
        {
            photonView.RPC("RpcStartTurn", RpcTarget.All, 0, 1);
        }
    }



    // 重み付きランダムカード
    public Card DrawWeightedCard()
    {
        int totalWeight = 0;
        foreach (var wc in cardPool) totalWeight += wc.weight;

        int rand = Random.Range(0, totalWeight);
        foreach (var wc in cardPool)
        {
            rand -= wc.weight;
            if (rand < 0)
                return wc.card;
        }
        return cardPool[0].card;
    }

    [PunRPC]
    private void RpcStartTurn(int playerIndex, int newTurnCount)
    {
        currentPlayerIndex = playerIndex;
        turnCount = newTurnCount;

        var player = players[currentPlayerIndex];

        foreach (var p in players)
            p.UI.SetHighlight(p == player);

        Debug.Log($"ターン {turnCount} 開始: {player.PlayerName}");

        if (turnText != null)
            turnText.text = $"ターン: {turnCount}";

        // 自分のターンの場合だけUI更新
        if (player.PlayerName == PhotonNetwork.NickName)
        {
            handSpawner.SpawnHand(player);
        }
        // CPUの場合だけ自動でカードを出すように変更
        else if (player.IsCPU)
        {
            if (player.Hand.Count > 0)
            {
                var cardToPlay = player.Hand[0]; // 左端のカード
                Debug.Log($"CPU {player.PlayerName} が {cardToPlay.cardName} を出した");
                PlayCard(player, cardToPlay);
            }
        }
        // 他の人間プレイヤーのターンでは何もしない
    }


    // ターン終了（Masterだけが呼ぶ）
    public void EndTurn()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        var currentPlayer = players[currentPlayerIndex];

        // 守護神の行動チェック（50%）
        if (currentPlayer.Guardian != GuardianType.None && Random.value < 0.5f)
        {
            GuardianAction(currentPlayer);
        }
        int nextIndex = (currentPlayerIndex + 1) % players.Count;
        photonView.RPC("RpcStartTurn", RpcTarget.All, nextIndex, turnCount + 1);
    }

    // カード効果（全員に同期）
    public void PlayCard(PlayerData attacker, Card card)
    {
        if (attacker.PlayerId != currentPlayerIndex) return; // 自分のターン以外は無視

        photonView.RPC("RpcPlayCard", RpcTarget.All, attacker.PlayerId, card.cardName);
    }

    [PunRPC]
    private void RpcPlayCard(int attackerId, string cardName)
    {
        var attacker = players.Find(p => p.PlayerId == attackerId);
        var card = cardPool.Find(wc => wc.card.cardName == cardName).card;

        switch (card.effectType)
        {
            case CardEffectType.Attack:
                var target = GetRandomOpponent(attacker);
                if (target != null)
                {
                    target.TakeDamage(card.powerValue);
                    Debug.Log($"{attacker.PlayerName} → {target.PlayerName} に {card.powerValue} ダメージ！");
                    CheckVictory();
                }
                break;

            case CardEffectType.Heal:
                attacker.Heal(card.powerValue);
                Debug.Log($"{attacker.PlayerName} が {card.powerValue} 回復！");
                break;

            case CardEffectType.Special:
                if (card.cardName == "守護神のつぼ")
                {
                    Debug.Log($"{attacker.PlayerName} が {card.cardName} を発動！");

                    SummonGuardian(attacker); // 守護神呼び出し
                }
                else
                {
                    Debug.Log($"{card.cardName} の特殊効果を発動！（未実装）");
                }
                break;
        }

        attacker.Hand.Remove(card);
        attacker.DrawCard(cardPool);
        attacker.UI?.UpdateUI();

        // 自分が攻撃者なら手札UIを更新
        if (attacker.PlayerName == PhotonNetwork.NickName)
        {
            handSpawner.SpawnHand(attacker);
        }
        if (PhotonNetwork.IsMasterClient)
            EndTurn();
    }

    private PlayerData GetRandomOpponent(PlayerData attacker)
    {
        var opponents = players.FindAll(p => p != attacker && p.HP > 0);
        if (opponents.Count == 0) return null;
        return opponents[Random.Range(0, opponents.Count)];
    }

    private void CheckVictory()
    {
        var alivePlayers = players.FindAll(p => p.HP > 0);

        if (alivePlayers.Count == 1)
        {
            var winner = alivePlayers[0];
            Debug.Log($"🎉 {winner.PlayerName} の勝利！ 🎉");

            PlayerPrefs.SetString("WinnerName", winner.PlayerName);
            PlayerPrefs.Save();

            SceneManager.LoadScene("ResultScene");
        }
        else if (alivePlayers.Count == 0)
        {
            Debug.Log("全員死亡！引き分け！");
            turnText.text = "引き分け！";
        }
    }

    // 自分のターンかどうか
    public bool IsMyTurn()
    {
        return players[currentPlayerIndex].PlayerName == PhotonNetwork.NickName;
    }

    private void SummonGuardian(PlayerData player)
    {
        GuardianType[] guardians = { GuardianType.Thunder, GuardianType.Fire, GuardianType.Heal };
        int index = Random.Range(0, guardians.Length);
        var chosen = guardians[index];
        player.SetGuardian(chosen);

        Debug.Log($"{player.PlayerName} に {chosen} が現れた！");
    }


    private void GuardianAction(PlayerData player)
    {
        switch (player.Guardian)
        {
            case GuardianType.Thunder:
                var target = GetRandomOpponent(player);
                if (target != null)
                {
                    target.TakeDamage(2);
                    Debug.Log($"⚡ {player.PlayerName} の守護神が雷を放ち {target.PlayerName} に 2 ダメージ！");
                }
                break;

            case GuardianType.Fire:
                foreach (var opponent in players)
                {
                    if (opponent != player && !opponent.IsDead)
                    {
                        opponent.TakeDamage(1);
                    }
                }
                Debug.Log($"🔥 {player.PlayerName} の守護神が全体攻撃！");
                break;

            case GuardianType.Heal:
                player.Heal(2);
                Debug.Log($"✨ {player.PlayerName} の守護神が癒しを与え 2 回復！");
                break;
        }
    }

}
