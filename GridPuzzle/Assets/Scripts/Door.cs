using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Door : MonoBehaviour
{
    private bool opened;
    private Vector3 startPos;
    private bool hasInit;

    private Collider2D col;

    void Awake()
    {
        startPos = transform.position;
        hasInit = true;

        col = GetComponent<Collider2D>();

        col.isTrigger = false;
    }

    // CALLED BY PLAYER BEFORE MOVE
    public bool CanEnter(GridPlayerController player)
    {
        if (opened) return true;

        return player.hasKey;
    }

    // INTERACT
    public bool TryOpen(GridPlayerController player)
    {
        if (opened) return true;

        if (!player.hasKey)
        {
            Debug.Log("Need key!");
            return false;
        }

        Open();
        return true;
    }

    void Open()
    {
        opened = true;

        // debug - unlock the physical block
        if (col != null)
            col.enabled = false;

        gameObject.SetActive(false);

        Debug.Log("Door opened!");
    }

    // RESET
    public void ResetSelf()
    {
        if (!hasInit) return;

        opened = false;
        transform.position = startPos;
        gameObject.SetActive(true);

        if (col != null)
            col.enabled = true;
    }
}