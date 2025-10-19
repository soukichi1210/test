using System.Collections.Generic;
using UnityEngine;

// enum はクラスの外に定義
public enum GuardianType
{
    None,
    Thunder,
    Fire,
    Heal
}

public class PlayerData
{
    public string Name { get; private set; }
    public int PlayerId { get; private set; }
    public string PlayerName { get; private set; }   // 名前
    public int HP { get; private set; }
    public int MP { get; private set; }
    public int Money { get; private set; }

    public List<Card> Hand { get; private set; }
    public StatusEffect Status { get; private set; } = StatusEffect.None;

    public PlayerUI UI { get; set; }
    public bool IsDead => HP <= 0;
    public bool IsCPU { get; private set; }
    public int PhotonActorNumber { get; set; }


    // 守護神の状態を管理するフィールド 
    public GuardianType Guardian { get; private set; } = GuardianType.None;

    public PlayerData(int id, int hp, int mp, int money, string playerName = null,bool isCPU=false)
    {
        PlayerId = id;
        PlayerName = $"{playerName}";
        HP = hp;
        MP = mp;
        Money = money;
        Hand = new List<Card>();
        IsCPU = isCPU;
    }

    public void SetName(string newName)
    {
        PlayerName = newName;
        UI?.UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        HP -= amount;
        if (HP == 0)
        {
            Die();
        }
        if (HP < 0) HP = 0;
        UI?.UpdateUI();
    }

    public void Heal(int amount)
    {
        HP += amount;
        UI?.UpdateUI();
    }

    public void ApplyStatus(StatusEffect effect)
    {
        Status = effect;
        UI?.UpdateUI();
    }

    public void ClearStatus()
    {
        Status = StatusEffect.None;
        UI?.UpdateUI();
    }

    public void DrawCard(List<WeightedCard> cardPool)
    {
        if (cardPool.Count == 0) return;

        int totalWeight = 0;
        foreach (var wc in cardPool)
            totalWeight += wc.weight;

        int rand = UnityEngine.Random.Range(0, totalWeight);
        foreach (var wc in cardPool)
        {
            if (rand < wc.weight)
            {
                Hand.Add(wc.card);
                return;
            }
            rand -= wc.weight;
        }
    }

    private void Die()
    {
        Debug.Log($"プレイヤー {PlayerId} は倒れた！");
        ClearStatus();
        UI?.SetHighlight(false);
    }

    // SetGuardian メソッドはクラスの中に入れる
    public void SetGuardian(GuardianType guardian)
    {
        Guardian = guardian;
        UI?.UpdateUI();
    }

}
