using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("Shop Settings")]
    public List<ShopItem> defaultItems;
    public Animator npcAnimator;

    [Header("UI References")]
    public Transform shopContentPanel;
    public GameObject shopItemPrefab;
    public TextMeshProUGUI playerGoldText; // Kéo chữ PlayerGoldText ở góc trái bảng vào đây

    private ShopData currentData;
    private string savePath;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        savePath = Application.persistentDataPath + "/shopData.json";

        // THÊM DÒNG NÀY VÀO ĐỂ XÓA SẠCH FILE CŨ (Chỉ dùng 1 lần)
        if (File.Exists(savePath)) File.Delete(savePath);
    }

    private void Start()
    {
        LoadShopData();
        GenerateShopUI();
        UpdateGoldUI(); // Hiển thị tiền ngay khi mở game
    }

    private void Update()
    {
        // Phím R để xóa file Save cũ (Cực kỳ quan trọng lúc này)
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetShopData();
            Debug.Log("Đã reset Shop!");
        }
    }

    // --- HÀM MUA HÀNG MỚI ---
    public void TryBuyItem(ShopItem item, ShopItemUI uiElement)
    {
        if (item.stock > 0)
        {
            if (PlayerManager.Instance != null && PlayerManager.Instance.currentGold >= item.price)
            {
                // 1. Trừ tiền Player
                PlayerManager.Instance.currentGold -= item.price;

                // 2. Trừ hàng trong kho
                item.stock--;

                // 3. Lưu file và cập nhật giao diện
                SaveShopData();
                UpdateGoldUI();      // Cập nhật lại số tiền góc dưới
                uiElement.UpdateUI(); // Chỉ cập nhật đúng cái ô vừa bấm mua cho mượt

                CheckSoldOutCondition(); // Kiểm tra xem cả shop đã hết sạch hàng chưa
            }
            else
            {
                Debug.Log("Không đủ vàng!");
            }
        }
    }

    public void UpdateGoldUI()
    {
        if (playerGoldText != null && PlayerManager.Instance != null)
        {
            playerGoldText.text = "GOLD: " + PlayerManager.Instance.currentGold.ToString();
        }
    }

    // --- HỆ THỐNG LƯU TRỮ ---
    public void LoadShopData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            currentData = JsonUtility.FromJson<ShopData>(json);
        }
        else { ResetShopData(); }
        CheckSoldOutCondition();
    }

    public void SaveShopData()
    {
        string json = JsonUtility.ToJson(currentData, true);
        File.WriteAllText(savePath, json);
    }

    public void ResetShopData()
    {
        currentData = new ShopData();
        foreach (var item in defaultItems)
        {
            currentData.items.Add(new ShopItem
            {
                itemID = item.itemID,
                itemName = item.itemName,
                price = item.price,
                stock = item.stock // Lấy số kho mặc định
            });
        }
        SaveShopData();
        RefreshUI();
        UpdateGoldUI();
        if (npcAnimator != null) npcAnimator.SetBool("isClosing", false);
    }

    public void GenerateShopUI()
    {
        foreach (Transform child in shopContentPanel) Destroy(child.gameObject);

        foreach (var item in currentData.items)
        {
            GameObject go = Instantiate(shopItemPrefab, shopContentPanel);
            ShopItemUI uiScript = go.GetComponent<ShopItemUI>();

            if (uiScript != null)
            {
                // Tìm hình ảnh gốc trong DefaultItems dựa theo ID
                Sprite iconToShow = null;
                foreach (var defaultItem in defaultItems)
                {
                    if (defaultItem.itemID == item.itemID)
                    {
                        iconToShow = defaultItem.itemIcon;
                        break;
                    }
                }

                // Truyền data và hình ảnh vào UI
                uiScript.Setup(item, iconToShow);
            }
        }
    }

    public void RefreshUI() { GenerateShopUI(); }

    public void CheckSoldOutCondition()
    {
        if (currentData == null || currentData.items.Count == 0) return;

        bool allSoldOut = true;
        foreach (var item in currentData.items)
        {
            if (item.stock > 0) { allSoldOut = false; break; }
        }

        if (npcAnimator != null) npcAnimator.SetBool("isClosing", allSoldOut);
    }
}