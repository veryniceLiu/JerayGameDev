# DungeonCrawler Core (Unity / C#)

DungeonCrawler2（Java + LibGDX）核心玩法的 Unity C# 重写版：程序化地牢 + A* 寻路 + 回合制战斗 + 经验升级 + 背包掉落。纯逻辑与表现分离，无第三方依赖，直接放进 Unity 就能跑。

## 目录结构
```
Assets/Scripts/
├── Core/                 逻辑层（纯 C#，不依赖场景）
│   ├── TileType.cs       格子类型枚举
│   ├── GridMap.cs        网格地图数据
│   ├── DungeonGenerator.cs  房间 + 走廊程序化生成
│   ├── AStar.cs          A* 寻路
│   ├── Stats.cs          属性 + 升级
│   ├── Entity.cs         实体（玩家/怪物）
│   ├── Combat.cs         战斗伤害计算
│   ├── Item.cs           物品数据
│   └── Inventory.cs      背包 + 掉落
└── Game/
    └── GameManager.cs    总控：生成/绘制/输入/敌人AI（MonoBehaviour）
```

## 导入步骤
1. 新建 Unity 项目（2D 模板即可），版本 2020 LTS 及以上。
2. 把 `Scripts` 整个文件夹复制到工程的 `Assets/` 下。
3. 场景里新建一个空物体，命名为 `GameManager`。
4. 把 `GameManager.cs` 挂到该物体上。
5. 按需在 Inspector 调整 `mapWidth / mapHeight / seed`。
6. 运行。

## 操作
- 方向键 / WASD：移动（撞向敌人 = 攻击）
- 空格：原地等待一回合
- H：使用背包装备栏第 0 个物品（回血）

## 对应原项目系统
| 原系统 | 本实现 |
|--------|--------|
| 程序化地图 | ✅ 房间 + 走廊 |
| 怪物 AI 寻路 | ✅ A* |
| 战斗/属性 | ✅ 攻击力 + 随机浮动 |
| 升级 | ✅ 经验自动升级 |
| 背包掉落 | ✅ Item + Inventory |
| 2D 光照 | ❌ 可后接 URP 2D Light |
| 自研 GUI | ❌ 用 Unity UI 替代 |

## 说明
`GameManager.Redraw()` 用 Quad 拼格子仅为演示，正式项目请换成 Tilemap / Prefab 渲染，并把逻辑层（Core）与表现层拆开。
