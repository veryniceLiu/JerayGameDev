using UnityEngine;

// 战斗计算
public static class Combat
{
    // 伤害 = 攻击力 + 0~2 随机浮动
    public static int CalculateDamage(Entity attacker, Entity target)
    {
        return attacker.stats.attack + Random.Range(0, 3);
    }

    public static void Attack(Entity attacker, Entity target)
    {
        int dmg = CalculateDamage(attacker, target);
        target.TakeDamage(dmg);
        Debug.Log($"{attacker.name} 攻击 {target.name}，造成 {dmg} 伤害，{target.name} 剩余 {target.stats.hp} HP");

        if (target.IsDead)
            Debug.Log($"{target.name} 被击败！");
    }
}
