using UnityEngine;

// 游戏总控：地图生成 / 绘制 / 输入 / 敌人 AI
public class GameManager : MonoBehaviour
{
    public int mapWidth = 40;
    public int mapHeight = 40;
    public int seed = 12345;

    public GridMap map;
    public Entity player;
    public Entity enemy;
    public Inventory playerBag = new();

    void Start()
    {
        map = DungeonGenerator.Generate(mapWidth, mapHeight, seed);

        player = new Entity
        {
            name = "玩家",
            pos = new Vector2Int(2, 2),
            isPlayer = true
        };
        player.stats.maxHp = 30;
        player.stats.hp = 30;
        player.stats.attack = 5;

        enemy = new Entity
        {
            name = "史莱姆",
            pos = new Vector2Int(8, 8)
        };
        enemy.stats.maxHp = 20;
        enemy.stats.hp = 20;
        enemy.stats.attack = 3;

        Redraw();
    }

    void Update()
    {
        // 玩家移动：方向键
        Vector2Int move = Vector2Int.zero;
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))    move = Vector2Int.up;
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))  move = Vector2Int.down;
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))  move = Vector2Int.left;
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) move = Vector2Int.right;

        if (move != Vector2Int.zero)
        {
            TryMovePlayer(player.pos + move);
            // 玩家动完轮到敌人
            EnemyTurn();
            Redraw();
        }

        // 空格：原地等待一回合（敌人照样行动）
        if (Input.GetKeyDown(KeyCode.Space))
        {
            EnemyTurn();
            Redraw();
        }

        // H：喝药
        if (Input.GetKeyDown(KeyCode.H))
            playerBag.Use(0, player);
    }

    void TryMovePlayer(Vector2Int next)
    {
        if (!map.IsWalkable(next.x, next.y)) return;

        // 撞到敌人 = 攻击
        if (enemy != null && !enemy.IsDead && enemy.pos == next)
        {
            Combat.Attack(player, enemy);
            if (enemy.IsDead)
            {
                player.stats.GainExp(15); // 击杀给经验
                var drop = Inventory.RollDrop();
                if (drop != null) playerBag.Add(drop);
                enemy = null;
            }
            return;
        }

        player.pos = next;
    }

    void EnemyTurn()
    {
        if (enemy == null || enemy.IsDead) return;

        // 贴脸就打
        if (Vector2Int.Distance(enemy.pos, player.pos) <= 1.5f)
        {
            Combat.Attack(enemy, player);
            return;
        }

        // 否则朝玩家寻路走一步
        var path = AStar.FindPath(map, enemy.pos, player.pos);
        if (path != null && path.Count > 1)
            enemy.pos = path[1];
    }

    // 简易绘制（用 Quad 拼格子，仅演示用）
    void Redraw()
    {
        // 清掉上一帧
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        for (int x = 0; x < map.width; x++)
        {
            for (int y = 0; y < map.height; y++)
            {
                if (map.tiles[x, y] == TileType.Wall) continue;

                var cube = GameObject.CreatePrimitive(PrimitiveType.Quad);
                cube.transform.SetParent(transform);
                cube.transform.position = new Vector3(x, y, 0);
                cube.transform.localScale = Vector3.one * 0.9f;

                var color = Color.gray; // 地板
                if (player != null && player.pos == new Vector2Int(x, y))
                    color = Color.green;
                else if (enemy != null && !enemy.IsDead && enemy.pos == new Vector2Int(x, y))
                    color = Color.red;

                cube.GetComponent<Renderer>().material.color = color;
            }
        }
    }
}
