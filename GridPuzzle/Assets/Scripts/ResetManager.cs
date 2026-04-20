using System.Collections;
using UnityEngine;

public class ResetManager : MonoBehaviour
{
    public GridPlayerController player;
    public GameObject[] boxes;

    public KeyItem[] keys;
    public Door[] doors;
    public SpikeManager spike;

    private Vector3 playerStart;
    private Vector3[] boxStart;

    private bool isResetting;

    public MonsterSpawner[] monsterSpawners;

    void Start()
    {
        playerStart = player.transform.position;

        boxStart = new Vector3[boxes.Length];
        for (int i = 0; i < boxes.Length; i++)
            boxStart[i] = boxes[i].transform.position;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            ResetLevel();
    }

    public void ResetLevel()
    {
        if (isResetting) return;
        StartCoroutine(ResetRoutine());
    }

    IEnumerator ResetRoutine()
    {
        isResetting = true;

        player.StopAllCoroutines();
        player.transform.position = playerStart;
        player.ResetGridPosition(playerStart);
        player.hasKey = false;

        for (int i = 0; i < boxes.Length; i++)
            boxes[i].transform.position = boxStart[i];

        // clear once
        Monster[] monsters = FindObjectsByType<Monster>(FindObjectsSortMode.None);
        foreach (var m in monsters)
            Destroy(m.gameObject);

        foreach (var k in keys)
            if (k != null) k.ResetSelf();

        foreach (var d in doors)
            if (d != null) d.ResetSelf();

        if (spike != null)
            spike.ResetSteps();

        foreach (var s in monsterSpawners)
            if (s != null) s.ResetSelf();

        yield return null;

        isResetting = false;
    }
}