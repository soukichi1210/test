using UnityEngine;

public class HandSpawner : MonoBehaviour
{
    [Header("UI 親（HorizontalLayoutGroup 推奨）")]
    [SerializeField] private RectTransform handParent;

    [Header("カード1枚分のUIプレハブ")]
    [SerializeField] private GameObject cardPrefab;

    [Header("右上に効果文を出すパネル")]
    [SerializeField] private EffectPanel effectPanel;

    // 手札UIを生成
    public void SpawnHand(PlayerData player)
    {
        // 既存UIをクリア
        foreach (Transform child in handParent)
        {
            Destroy(child.gameObject);
        }

        // プレイヤーの手札を UI に並べる
        foreach (var card in player.Hand)
        {
            var go = Instantiate(cardPrefab, handParent);
            var display = go.GetComponent<CardDisplay>();
            if (display != null)
            {
                display.SetCard(card);

                // シングルクリックでプレビュー（効果パネルに表示）
                display.OnPreview += (previewCard) =>
                {
                    Debug.Log($"HandSpawner.OnCardPreview: {previewCard.effectText}");
                    effectPanel?.Show(previewCard.effectText);
                };

                // ダブルクリックで選択・使用
                display.OnSelect += (clickedCard) =>
                {
                    Debug.Log($"HandSpawner.OnCardSelect: {clickedCard.effectText}");
                    effectPanel?.Show(clickedCard.effectText);
                    GameManager.Instance.PlayCard(player, clickedCard);
                };
            }
        }

    }
}
