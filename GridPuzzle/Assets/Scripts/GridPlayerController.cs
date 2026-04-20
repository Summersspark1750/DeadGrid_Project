using UnityEngine;
using UnityEngine.Tilemaps;

public class GridPlayerController : MonoBehaviour
{
    public Tilemap wallTilemap;
    public float moveSpeed = 10f;

    public bool hasKey = false;
    public bool invincible;

    private Vector2Int gridPos;
    private bool isMoving;
    private bool isProcessingDeath;

    private SpikeManager spike;
    private LivesManager lives;

    public System.Action OnPlayerStep;

    private Monster[] monsters;

    public Vector2Int GetGridPos()
    {
        return gridPos;
    }

    // KILL PLAYER
    public void KillPlayer()
    {
        if (lives == null)
            return;

        if (isProcessingDeath)
            return;

        isProcessingDeath = true;
        lives.LoseLife();
    }
    // INIT
    void Start()
    {
        hasKey = false;

        gridPos = WorldToGrid(transform.position);
        transform.position = GridToWorld(gridPos);

        spike = FindAnyObjectByType<SpikeManager>();
        lives = FindAnyObjectByType<LivesManager>();

        monsters = FindObjectsByType<Monster>(FindObjectsSortMode.None);
    }

    // UPDATE INPUT
    void Update()
    {
        if (isMoving) return;

        Vector2Int dir = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.W)) dir = Vector2Int.up;
        else if (Input.GetKeyDown(KeyCode.S)) dir = Vector2Int.down;
        else if (Input.GetKeyDown(KeyCode.A)) dir = Vector2Int.left;
        else if (Input.GetKeyDown(KeyCode.D)) dir = Vector2Int.right;

        if (dir != Vector2Int.zero)
            TryMove(dir);
    }


    // MOVE REQUEST
    void TryMove(Vector2Int dir)
    {
        Vector2Int target = gridPos + dir;

        // WALL
        if (wallTilemap.HasTile((Vector3Int)target))
            return;


        // DOOR
        Collider2D doorCol = Physics2D.OverlapBox(
            GridToWorld(target),
            new Vector2(0.8f, 0.8f),
            0f
        );

        if (doorCol != null && doorCol.CompareTag("Door"))
        {
            Door door = doorCol.GetComponent<Door>();

            if (door != null)
            {
                //debug-direct block
         
                if (!door.CanEnter(this))
                {
                    Debug.Log("Blocked by door");
                    return;
                }

                door.TryOpen(this);
            }
        }


        // BOX PUSH
        Collider2D box = Physics2D.OverlapBox(
            GridToWorld(target),
            new Vector2(0.8f, 0.8f),
            0f
        );

        if (box != null && box.CompareTag("Box"))
        {
            Vector2Int boxTarget = target + dir;

            if (wallTilemap.HasTile((Vector3Int)boxTarget))
                return;

            Collider2D block = Physics2D.OverlapBox(
                GridToWorld(boxTarget),
                new Vector2(0.8f, 0.8f),
                0f
            );

            if (block != null)
                return;

            box.transform.position = GridToWorld(boxTarget);
        }

        // MOVE START
        gridPos = target;
        StartCoroutine(Move(GridToWorld(gridPos)));
    }

    // MOVE EXECUTION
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


        // STEP SYSTEM
        spike?.AddStep();

        monsters = FindObjectsByType<Monster>(FindObjectsSortMode.None);

        foreach (var m in monsters)
        {
            if (m != null)
                m.Step();
        }

        OnPlayerStep?.Invoke();

        if (!invincible && spike != null && spike.IsDanger(gridPos))
        {
            if (isProcessingDeath) yield break;

            isProcessingDeath = true;
            lives?.LoseLife();
        }
    }

    // RESET
    public void ResetGridPosition(Vector3 worldPos)
    {
        StopAllCoroutines();

        gridPos = WorldToGrid(worldPos);
        transform.position = worldPos;

        isMoving = false;
        isProcessingDeath = false;
    }

    // GRID
    Vector3 GridToWorld(Vector2Int grid)
    {
        return new Vector3(grid.x + 0.5f, grid.y + 0.5f, 0);
    }

    Vector2Int WorldToGrid(Vector3 world)
    {
        return new Vector2Int(
            Mathf.RoundToInt(world.x - 0.5f),
            Mathf.RoundToInt(world.y - 0.5f)
        );
    }
}