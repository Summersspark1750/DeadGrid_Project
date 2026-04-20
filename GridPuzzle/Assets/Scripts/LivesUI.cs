using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    public LivesManager lives;

    public Image[] hearts;

    public Sprite fullHeart;
    public Sprite emptyHeart;

    void Start()
    {
        UpdateUI();

        lives.OnLivesChanged += UpdateUI;
    }

    void UpdateUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < lives.currentLives)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }
}