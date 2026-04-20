using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class Monster : MonoBehaviour
{
    public float moveSpeed = 10f;

    [SerializeField] private Tilemap wallTilemap;

    private GridPlayerController player;
    private SpikeManager spike;

    private Vector2Int gridPos;
    private bool isMoving;
    private bool isActive;

    private bool skipFirstStep;
    private MonsterSpawner spawner;

    // SPAWNER
    public void SetSpawner(MonsterSpawner s)
    {
        spawner = s;
    }


    // INIT
    void Awake()
    {
        if (wallTilemap == null)
            wallTilemap = GameObject.Find("LP_Wall")?.GetComponent<Tilemap>();
    }

    public void Init()
    {
        player = FindAnyObjectByType<GridPlayerController>();
        spike = FindAnyObjectByType<SpikeManager>();

        gridPos = WorldToGrid(transform.position);
        transform.position = GridToWorld(gridPos);

        isMoving = false;
        isActive = false;

        if (player != null)
            player.OnPlayerStep += OnPlayerStep;
    }

    // ACTIVE
    public void Active()
    {
        isActive = true;
        skipFirstStep = true;
    }

    // RESET
    public void ResetState(Vector3 spawnWorldPos)
    {
        StopAllCoroutines();

        isActive = false;
        isMoving = false;
        skipFirstStep = false;

        gridPos = WorldToGrid(spawnWorldPos);
        transform.position = GridToWorld(gridPos);
    }

    // STEP TRIGGER
    void OnPlayerStep()
    {
        if (!isActive || isMoving || player == null)
            return;

        if (skipFirstStep)
        {
            skipFirstStep = false;
            return;
        }

        Tick();
    }

    // PUBLIC ENTRY 
        public void Tick()
    {
        Step();
    }

    public void Step()
    {
        CheckPlayer();

        Vector2Int target = player.GetGridPos();
        Vector2Int dir = FindPathDirection(target);

        TryMove(dir);
    }

    // PATHFINDING
    Vector2Int FindPathDirection(Vector2Int target)
    {
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        Vector2Int[] dirs =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        queue.Enqueue(gridPos);
        cameFrom[gridPos] = gridPos;

        while (queue.Count > 0)
        {
            Vector2Int cur = queue.Dequeue();

            if (cur == target)
                break;

            foreach (var d in dirs)
            {
                Vector2Int next = cur + d;

                if (cameFrom.ContainsKey(next)) continue;
                if (IsBlocked(next)) continue;

                queue.Enqueue(next);
                cameFrom[next] = cur;
            }
        }

        if (!cameFrom.ContainsKey(target))
            return Vector2Int.zero;

        Vector2Int step = target;

        while (cameFrom[step] != gridPos)
            step = cameFrom[step];

        return step - gridPos;
    }

    // BLOCK SYSTEM (WALL + BOX)
    bool IsBlocked(Vector2Int pos)
    {
        if (wallTilemap != null && wallTilemap.HasTile((Vector3Int)pos))
            return true;

        Collider2D box = Physics2D.OverlapBox(
            GridToWorld(pos),
            new Vector2(0.8f, 0.8f),
            0f
        );

        return box != null && box.CompareTag("Box");
    }

    // MOVE
    void TryMove(Vector2Int dir)
    {
        if (!isActive || isMoving || dir == Vector2Int.zero)
            return;

        Vector2Int target = gridPos + dir;

        if (IsBlocked(target))
        {
            //debug-if hit box or wall, destory self
            Destroy(gameObject);
            return;
        }

        gridPos = target;
        StartCoroutine(Move(GridToWorld(gridPos)));
    }

    System.Collections.IEnumerator Move(Vector3 target)
    {
        isMoving = true;

        while ((transform.position - target).sqrMagnitude > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;
        isMoving = false;

        CheckPlayer();
        CheckSpike();
    }

    // CHECKS
    void CheckPlayer()
    {
        if (player != null && player.GetGridPos() == gridPos)
            player.KillPlayer();
    }

    void CheckSpike()
    {
        if (spike != null && spike.IsDanger(gridPos))
            Destroy(gameObject);
    }

    // CLEANUP
    void OnDestroy()
    {
        if (player != null)
            player.OnPlayerStep -= OnPlayerStep;

        if (spawner != null)
            spawner.OnMonsterDestroyed();
    }

    // GRID
    Vector3 GridToWorld(Vector2Int g)
        => new Vector3(g.x + 0.5f, g.y + 0.5f, 0);

    Vector2Int WorldToGrid(Vector3 w)
        => new Vector2Int(
            Mathf.RoundToInt(w.x - 0.5f),
            Mathf.RoundToInt(w.y - 0.5f)
        );
}