using UnityEngine;

public enum CardEffectType
{
    Attack,   // 攻撃
    Heal,     // 回復
    Special   // 特殊効果（将来的に追加）
}

[CreateAssetMenu(fileName = "NewCard", menuName = "Card Game/Card")]
public class Card : ScriptableObject
{
    [Header("基本情報")]
    public string cardName;
    public Sprite artwork;

    [Header("効果")]
    public CardEffectType effectType;  // 攻撃 / 回復 / 特殊
    public int powerValue;             // 効果量（ダメージや回復量）

    [Header("説明文")]
    [TextArea] public string effectText;
}
