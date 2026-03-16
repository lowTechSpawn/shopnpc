using UnityEngine;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    [Header("Currency")]
    public int currentGold = 1000; // Số tiền khởi điểm

    [Header("Inventory")]
    public List<string> inventoryItemIDs = new List<string>(); // Danh sách ID vật phẩm người chơi đang có

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    // Hàm kiểm tra và trừ tiền
    public bool SpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            // TODO: Cập nhật Text UI hiển thị tiền của người chơi trên màn hình
            Debug.Log("Đã tiêu: " + amount + " Vàng. Còn lại: " + currentGold);
            return true; // Giao dịch thành công
        }

        return false; // Giao dịch thất bại (không đủ tiền)
    }

    // Hàm thêm vật phẩm vào túi đồ
    public void AddItemToInventory(string itemID)
    {
        inventoryItemIDs.Add(itemID);
        // TODO: Gọi hàm update UI của Inventory tại đây để hiện icon vật phẩm
        Debug.Log("Đã cất vật phẩm " + itemID + " vào túi đồ.");
    }
}