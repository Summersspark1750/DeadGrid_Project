using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    public GameObject monsterPrefab;
    public Transform spawnPoint;

    private Monster monsterInstance;
    private bool triggered;
    private int stepsAfterTrigger;

    private GridPlayerController player;

    void Start()
    {
        player = FindAnyObjectByType<GridPlayerController>();

        if (player != null)
            player.OnPlayerStep += OnPlayerStep;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        stepsAfterTrigger = 0;
    }

    void OnPlayerStep()
    {
        if (!triggered) return;

        stepsAfterTrigger++;

        if (stepsAfterTrigger >= 2)
        {
            SpawnMonster();
            triggered = false;
        }
    }

    void SpawnMonster()
    {
        GameObject obj = Instantiate(monsterPrefab, spawnPoint.position, Quaternion.identity);

        monsterInstance = obj.GetComponent<Monster>();

        monsterInstance.SetSpawner(this);
        monsterInstance.ResetState(spawnPoint.position);
        monsterInstance.Init();
        monsterInstance.Active();

        Debug.Log("Monster spawned after 2 steps");
    }

    public void OnMonsterDestroyed()
    {
        monsterInstance = null;
    }

    public void ResetSelf()
    {
        triggered = false;
        stepsAfterTrigger = 0;

        if (monsterInstance != null)
        {
            Destroy(monsterInstance.gameObject);
            monsterInstance = null;
        }
    }

    void OnDestroy()
    {
        if (player != null)
            player.OnPlayerStep -= OnPlayerStep;
    }
}