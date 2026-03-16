using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    public Image iconImage;                // THÊM: Kéo GameObject chứa hình bình máu vào đây

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI stockText;
    public Button buyButton;
    public TextMeshProUGUI buyButtonText;
    public GameObject soldOutOverlay;

    private ShopItem myItemData;

    // SỬA LẠI HÀM SETUP: Thêm tham số Sprite icon
    public void Setup(ShopItem itemData, Sprite icon)
    {
        myItemData = itemData;

        // Cập nhật hình ảnh hiển thị
        if (iconImage != null && icon != null)
        {
            iconImage.sprite = icon;
        }

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyClicked);

        UpdateUI();
    }

    public void UpdateUI()
    {
        if (nameText != null) nameText.text = myItemData.itemName;
        if (priceText != null) priceText.text = myItemData.price.ToString();
        if (stockText != null) stockText.text = "In Stock: " + myItemData.stock.ToString();

        if (myItemData.stock <= 0)
        {
            buyButton.interactable = false;
            if (buyButtonText != null) buyButtonText.text = "Hết";
            if (soldOutOverlay != null) soldOutOverlay.SetActive(true);
        }
        else
        {
            buyButton.interactable = true;
            if (buyButtonText != null) buyButtonText.text = "Buy";
            if (soldOutOverlay != null) soldOutOverlay.SetActive(false);
        }
    }

    private void OnBuyClicked()
    {
        ShopManager.Instance.TryBuyItem(myItemData, this);
    }
}