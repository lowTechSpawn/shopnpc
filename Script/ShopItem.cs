using System.Collections.Generic;
using UnityEngine; // Bắt buộc thêm dòng này để dùng được Sprite

[System.Serializable]
public class ShopItem
{
    public string itemID;
    public string itemName;
    public int price;
    public int stock;
    public Sprite itemIcon; // THÊM DÒNG NÀY ĐỂ CHỨA HÌNH ẢNH
}

[System.Serializable]
public class ShopData
{
    public List<ShopItem> items = new List<ShopItem>();
}