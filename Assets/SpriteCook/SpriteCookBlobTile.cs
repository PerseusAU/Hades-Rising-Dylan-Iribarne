using UnityEngine;
using UnityEngine.Tilemaps;

// SpriteCook single-grid blob tile (8-neighbour autotile, built-in 2D Tilemap only).
// Paint cells directly on one Tilemap; each cell picks its sprite from its 8 neighbours
// using a baked lookup table. This matches the 17-piece-base autotile from SpriteCook.
[CreateAssetMenu(menuName = "SpriteCook/Blob Tile")]
public class SpriteCookBlobTile : TileBase
{
    public Sprite[] Sprites;
    public int[] LookupByMask = new int[256]; // neighbour mask -> index into Sprites

    static readonly Vector3Int[] Offsets =
    {
        new Vector3Int(0, 1, 0),    // N  (bit 0)
        new Vector3Int(1, 0, 0),    // E  (bit 1)
        new Vector3Int(0, -1, 0),   // S  (bit 2)
        new Vector3Int(-1, 0, 0),   // W  (bit 3)
        new Vector3Int(1, 1, 0),    // NE (bit 4)
        new Vector3Int(1, -1, 0),   // SE (bit 5)
        new Vector3Int(-1, -1, 0),  // SW (bit 6)
        new Vector3Int(-1, 1, 0),   // NW (bit 7)
    };

    static bool Filled(ITilemap tilemap, Vector3Int p)
    {
        return tilemap.GetTile(p) != null;
    }

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        int mask = 0;
        for (int i = 0; i < 8; i++)
            if (Filled(tilemap, position + Offsets[i])) mask |= (1 << i);

        int idx = (LookupByMask != null && mask < LookupByMask.Length) ? LookupByMask[mask] : -1;
        tileData.sprite = (idx >= 0 && Sprites != null && idx < Sprites.Length) ? Sprites[idx] : null;
        tileData.color = Color.white;
        tileData.colliderType = Tile.ColliderType.None;
        tileData.flags = TileFlags.LockColor;
    }

    public override void RefreshTile(Vector3Int position, ITilemap tilemap)
    {
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
                tilemap.RefreshTile(position + new Vector3Int(dx, dy, 0));
    }
}
