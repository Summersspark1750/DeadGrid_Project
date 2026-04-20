using UnityEngine;
using UnityEngine.Tilemaps;

public class SpikeManager : MonoBehaviour
{
    public Tilemap spikeTilemap;

    public TileBase spikeOff;
    public TileBase spikeOn;

    public int stepCount;

    private BoundsInt cachedBounds;

    void Start()
    {
        cachedBounds = spikeTilemap.cellBounds;
        CacheInitialState();
        UpdateVisual();
    }

    // INITIAL STATE STORAGE
    private System.Collections.Generic.Dictionary<Vector3Int, int> initialState
        = new System.Collections.Generic.Dictionary<Vector3Int, int>();

    void CacheInitialState()
    {
        initialState.Clear();

        foreach (var pos in cachedBounds.allPositionsWithin)
        {
            if (!spikeTilemap.HasTile(pos)) continue;

            // judge spike - on/off
            int state = (spikeTilemap.GetTile(pos) == spikeOn) ? 1 : 0;

            initialState[pos] = state;
        }
    }

    // STEP SYSTEM
    public void AddStep()
    {
        stepCount++;
        UpdateVisual();
    }

    public void ResetSteps()
    {
        stepCount = 0;
        UpdateVisual();
    }

    // DANGER CHECK
    public bool IsDanger(Vector2Int gridPos)
    {
        Vector3Int pos = (Vector3Int)gridPos;

        if (!initialState.ContainsKey(pos))
            return false;

        int baseState = initialState[pos];

        return (baseState + stepCount) % 2 == 1;
    }

    // VISUAL UPDATE
    void UpdateVisual()
    {
        foreach (var kv in initialState)
        {
            Vector3Int pos = kv.Key;
            int baseState = kv.Value;

            bool danger = (baseState + stepCount) % 2 == 1;

            spikeTilemap.SetTile(pos, danger ? spikeOn : spikeOff);
        }
    }
}