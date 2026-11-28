using UnityEngine;

// 游戏实体（玩家 / 怪物通用）
public class Entity
{
    public string name;
    public Vector2Int pos;
    public bool isPlayer;
    public Stats stats = new();

    public bool IsDead => stats.hp <= 0;

    public void TakeDamage(int dmg)
    {
        stats.hp -= dmg;
        if (stats.hp < 0) stats.hp = 0;
    }
}
