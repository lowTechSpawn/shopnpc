using UnityEngine;

public class NPCShopInteract : MonoBehaviour
{
    [Header("UI References")]
    public GameObject shopPanel;       // Kéo ShopPanel vào đây
    public GameObject interactPrompt;  // Kéo chữ E (E_Prompt) vào đây
    private bool inRange;

    private void Start()
    {
        // Ép buộc tắt Shop và chữ E ngay khi vừa vào game
        if (shopPanel != null) shopPanel.SetActive(false);
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    private void Update()
    {
        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            if (shopPanel != null)
            {
                // Bật/Tắt bảng UI
                shopPanel.SetActive(!shopPanel.activeSelf);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = true;
            if (interactPrompt != null) interactPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = false;
            if (interactPrompt != null) interactPrompt.SetActive(false);
            if (shopPanel != null) shopPanel.SetActive(false); // Đi xa tự đóng shop
        }
    }
}