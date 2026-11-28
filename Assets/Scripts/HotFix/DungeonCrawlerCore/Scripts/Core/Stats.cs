using System;

// 角色属性 + 升级
[Serializable]
public class Stats
{
    public int hp;
    public int maxHp;
    public int attack;
    public int level = 1;
    public int exp;

    // 获得经验，自动升级
    public void GainExp(int amount)
    {
        exp += amount;
        while (exp >= level * 10)
        {
            exp -= level * 10;
            level++;
            maxHp += 5;
            attack += 2;
            hp = maxHp; // 升级回满
        }
    }
}
