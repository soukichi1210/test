using UnityEngine;
using TMPro;
using UnityEngine.UI;  //  これを追加

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text mpText;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Image background;  //  背景色変更用

    [SerializeField] private Image guardianIcon;
    // 守護神ごとのスプライトを登録する
    [Header("守護神アイコン")]
    [SerializeField] private Sprite thunderSprite;
    [SerializeField] private Sprite fireSprite;
    [SerializeField] private Sprite healSprite;


    private PlayerData player;

    public void SetPlayer(PlayerData data)
    {
        player = data;
        player.UI = this;
        UpdateUI();
    }

    private void UpdateGuardianIcon()
    {
        if (guardianIcon == null) return;

        switch (player.Guardian)
        {
            case GuardianType.Thunder:
                guardianIcon.sprite = thunderSprite;
                guardianIcon.enabled = true;
                break;

            case GuardianType.Fire:
                guardianIcon.sprite = fireSprite;
                guardianIcon.enabled = true;
                break;

            case GuardianType.Heal:
                guardianIcon.sprite = healSprite;
                guardianIcon.enabled = true;
                break;

            default:
                guardianIcon.enabled = false; // 守護神なしなら非表示
                break;
        }
    }

    public void UpdateUI()
    {
        if (player == null) return;

        //  名前を表示（変更点）
        if (nameText != null)
        {
            nameText.text = player.PlayerName;
        }

        hpText.text = $"HP: {player.HP}";
        mpText.text = $"MP: {player.MP}";
        moneyText.text = $"金: {player.Money}";
        statusText.text = $"状態: {player.Status}";
        UpdateGuardianIcon();
    }

    //  強調表示のON/OFFを切り替え
    public void SetHighlight(bool active)
    {
        if (background != null)
        {
            background.color = active ? Color.yellow : Color.white;
        }
    }
}
