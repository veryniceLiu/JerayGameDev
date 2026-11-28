using System;

// 物品数据
[Serializable]
public class Item
{
    public string id;
    public string itemName;
    public int healAmount;  // 使用回复量（示例只做回血道具）
}
