using UnityEngine;

public class DoorUITrigger : MonoBehaviour
{
    [Header("UI")]
    public GameObject doorCanvasUI;

    void Awake()
    {
        HideUI();
    }

    // TRIGGER UI
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        ShowUI();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        HideUI();
    }

    // UI CONTROL
    void ShowUI()
    {
        if (doorCanvasUI != null)
            doorCanvasUI.SetActive(true);
    }

    public void HideUI()
    {
        if (doorCanvasUI != null)
            doorCanvasUI.SetActive(false);
    }
}