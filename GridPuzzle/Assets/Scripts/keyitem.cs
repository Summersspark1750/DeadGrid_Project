using UnityEngine;

public class KeyItem : MonoBehaviour
{
    private bool collected;
    private Vector3 startPos;
    private bool hasInit;

    void Awake()
    {
        startPos = transform.position;
        hasInit = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        GridPlayerController player = other.GetComponent<GridPlayerController>();
        if (player == null) return;

        collected = true;
        player.hasKey = true;

        Debug.Log("Key collected!");

        gameObject.SetActive(false);
    }

    public void ResetSelf()
    {
        if (!hasInit) return;

        collected = false;
        transform.position = startPos;
        gameObject.SetActive(true);

        Debug.Log("Key reset");
    }
}