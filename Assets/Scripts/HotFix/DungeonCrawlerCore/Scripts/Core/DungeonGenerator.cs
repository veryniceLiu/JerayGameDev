using UnityEngine;
using System.Collections.Generic;

// 程序化地牢生成器（房间 + 走廊，简化 BSP 思路）
public static class DungeonGenerator
{
    public static GridMap Generate(int width, int height, int seed)
    {
        var map = new GridMap(width, height);
        var rand = new System.Random(seed);

        int rooms = 6;
        List<RectInt> roomList = new();

        for (int i = 0; i < rooms; i++)
        {
            int rw = rand.Next(5, 10);
            int rh = rand.Next(5, 10);
            int rx = rand.Next(1, width - rw - 1);
            int ry = rand.Next(1, height - rh - 1);

            var room = new RectInt(rx, ry, rw, rh);
            roomList.Add(room);

            for (int x = rx; x < rx + rw; x++)
                for (int y = ry; y < ry + rh; y++)
                    map.tiles[x, y] = TileType.Floor;
        }

        // 依次连接相邻房间
        for (int i = 1; i < roomList.Count; i++)
        {
            var a = Center(roomList[i - 1]);
            var b = Center(roomList[i]);
            CarveCorridor(map, a, b);
        }

        return map;
    }

    static Vector2Int Center(RectInt r)
        => new(r.x + r.width / 2, r.y + r.height / 2);

    static void CarveCorridor(GridMap map, Vector2Int a, Vector2Int b)
    {
        int x = a.x;
        while (x != b.x)
        {
            map.tiles[x, a.y] = TileType.Floor;
            x += System.Math.Sign(b.x - x);
        }

        int y = a.y;
        while (y != b.y)
        {
            map.tiles[b.x, y] = TileType.Floor;
            y += System.Math.Sign(b.y - y);
        }
    }
}
