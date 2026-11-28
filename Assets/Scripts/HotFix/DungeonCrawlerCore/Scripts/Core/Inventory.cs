using System.Collections.Generic;
using UnityEngine;

// 背包
public class Inventory
{
    public List<Item> items = new();
    public int capacity = 12;

    public bool Add(Item item)
    {
        if (items.Count >= capacity)
        {
            Debug.Log("背包已满");
            return false;
        }
        items.Add(item);
        return true;
    }

    // 使用第 index 个物品（示例：回血）
    public bool Use(int index, Entity owner)
    {
        if (index < 0 || index >= items.Count) return false;

        var item = items[index];
        owner.stats.hp = Mathf.Min(owner.stats.hp + item.healAmount, owner.stats.maxHp);
        Debug.Log($"{owner.name} 使用了 {item.itemName}，回复 {item.healAmount} HP");

        items.RemoveAt(index);
        return true;
    }

    // 怪物掉落（简单示例）
    public static Item RollDrop()
    {
        int r = Random.Range(0, 3);
        if (r == 0) return new Item { id = "potion", itemName = "小红药", healAmount = 10 };
        return null;
    }
}
