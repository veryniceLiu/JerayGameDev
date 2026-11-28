using UnityEngine;
using System.Collections.Generic;

// A* 寻路
public static class AStar
{
    class Node
    {
        public Vector2Int pos;
        public int g;      // 起点到当前的实际代价
        public int f;      // g + 启发值
        public Node parent;
    }

    public static List<Vector2Int> FindPath(GridMap map, Vector2Int start, Vector2Int target)
    {
        var open = new List<Node>();
        var closed = new HashSet<Vector2Int>();

        open.Add(new Node { pos = start, g = 0, f = Heuristic(start, target) });

        while (open.Count > 0)
        {
            open.Sort((a, b) => a.f.CompareTo(b.f));
            var current = open[0];
            open.RemoveAt(0);

            if (current.pos == target)
                return Reconstruct(current);

            closed.Add(current.pos);

            foreach (var dir in Directions())
            {
                var next = current.pos + dir;
                if (!map.IsWalkable(next.x, next.y)) continue;
                if (closed.Contains(next)) continue;

                int g = current.g + 1;
                var exist = open.Find(n => n.pos == next);

                if (exist == null)
                {
                    open.Add(new Node
                    {
                        pos = next,
                        g = g,
                        f = g + Heuristic(next, target),
                        parent = current
                    });
                }
                else if (g < exist.g)
                {
                    exist.g = g;
                    exist.f = g + Heuristic(next, target);
                    exist.parent = current;
                }
            }
        }

        return null; // 无路可走
    }

    static List<Vector2Int> Reconstruct(Node node)
    {
        var path = new List<Vector2Int>();
        while (node != null)
        {
            path.Insert(0, node.pos);
            node = node.parent;
        }
        return path;
    }

    // 曼哈顿距离启发
    static int Heuristic(Vector2Int a, Vector2Int b)
        => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

    static Vector2Int[] Directions()
        => new[]
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };
}
