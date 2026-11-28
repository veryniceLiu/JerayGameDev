using UnityEngine;
using System;

// 网格地图数据
[Serializable]
public class GridMap
{
    public int width;
    public int height;
    public TileType[,] tiles;

    public GridMap(int w, int h)
    {
        width = w;
        height = h;
        tiles = new TileType[w, h];
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                tiles[x, y] = TileType.Wall;
    }

    // 该格子是否可以行走
    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height) return false;
        return tiles[x, y] != TileType.Wall;
    }
}
