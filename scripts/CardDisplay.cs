using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardDisplay : MonoBehaviour, IPointerClickHandler
{
    [Header("表示要素")]
    [SerializeField] private Image cardImage;
    [SerializeField] private Text nameText;
    [SerializeField] private Text descriptionText;

    [Header("ダブルクリック判定までの猶予(秒)")]
    [SerializeField] private float doubleClickThreshold = 0.25f;

    private Card card;
    public Card Card => card;

    // 既存互換: 選択時に従来の Clicked も呼ぶ
    public event System.Action<Card> Clicked;         // 選択（ダブルクリック）
    public event System.Action<Card> OnPreview;       // プレビュー（シングルクリック）
    public event System.Action<Card> OnSelect;        // 選択（ダブルクリック）

    private Coroutine singleClickRoutine;

    public void SetCard(Card c)
    {
        card = c;
        if (cardImage) cardImage.sprite = c.artwork;
        if (nameText) nameText.text = c.cardName;
        if (descriptionText) descriptionText.text = c.effectText;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (card == null) return;

        // 2回目のクリックが来たらシングル待機をキャンセル
        if (singleClickRoutine != null)
        {
            StopCoroutine(singleClickRoutine);
            singleClickRoutine = null;
        }

        // ダブルクリック（=選択）
        if (eventData.clickCount >= 2)
        {
            if (!GameManager.Instance.IsMyTurn())
            {
                Debug.Log("自分のターンではないため、選択は無効。プレビューのみ表示。");
                // ターン外は選択不可。代わりに即プレビューだけ出す。
                FirePreviewImmediate();
                return;
            }

            Debug.Log($"ダブルクリック: {card.cardName} を選択");
            OnSelect?.Invoke(card);
            Clicked?.Invoke(card); // 互換イベント
            return;
        }

        // シングルクリック（=プレビュー予約）
        singleClickRoutine = StartCoroutine(WaitThenPreview());
    }

    private IEnumerator WaitThenPreview()
    {
        yield return new WaitForSeconds(doubleClickThreshold);
        FirePreviewImmediate();
    }

    private void FirePreviewImmediate()
    {
        OnPreview?.Invoke(card);
        singleClickRoutine = null;
        Debug.Log($"プレビュー: {card.cardName}");
    }

    private void OnDisable()
    {
        if (singleClickRoutine != null)
        {
            StopCoroutine(singleClickRoutine);
            singleClickRoutine = null;
        }
    }
}
