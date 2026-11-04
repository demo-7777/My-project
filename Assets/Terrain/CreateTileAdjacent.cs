using UnityEngine;

public class CreateTileAdjacent : MonoBehaviour
{
    void MakeTileAdjacent(Terrain neighbor, Vector2 offset) {
        TerrainData orig = neighbor.terrainData;
        TerrainData tdata = new TerrainData();

        tdata.heightmapResolution = orig.heightmapResolution;
        tdata.size = orig.size;
        tdata.SetHeights(0,0,orig.GetHeights(0,0,orig.heightmapResolution,orig.heightmapResolution));
        GameObject go = Terrain.CreateTerrainGameObject(tdata);
        go.transform.position = neighbor.transform.position + new Vector3(offset.x * orig.size.x, 0, offset.y * orig.size.z);
    }
}
