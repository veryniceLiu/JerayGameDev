# Android Java 插件(FrameAndroidPlugin.jar)

## 作用

本插件补齐框架在 Android 平台缺失的 Java 层,提供 C# 侧
`AndroidAssetLoader.cs` / `AndroidMainClass.cs` 所依赖的两个 Java 类:

| Java 类 | 包名 | 对应 C# |
|---|---|---|
| `AssetLoader` | `com.DefaultCompany.UnityGameDev` | `AndroidAssetLoader.cs`(Frame_Game / Frame_HotFix 两份共用同一 Java API) |
| `MainClass` | `com.DefaultCompany.UnityGameDev` | `AndroidMainClass.cs` |

没有这个插件时,APK 内 StreamingAssets 文件(FileList、所有 AB 字节)
全部无法读取——启动后表现就是"没加载任何资源"。

## Java API 对照

- `getAssetLoader(AssetManager)` — C# initJava 时传入 MainActivity.getAssets()
- 实例方法(assets 内,相对路径):`loadAsset` / `loadTxtAsset` / `isAssetExist`
  / `startFindAssets` / `startFindAssetsFolder` / `copyAssetToPersistentPath`
- 静态方法(persistentDataPath,绝对路径):`loadFile` / `loadTxtFile` /
  `writeFile` / `writeTxtFile` / `deleteFile` / `isDirExist` / `isFileExist`
  / `getFileSize` / `startFindFiles` / `startFindFolders` /
  `createDirectoryRecursive` / `deleteDirectory` / `generateMD5` /
  `getListSize` / `getListElement`
- `MainClass.gameStart(Activity, Application)` / `MainClass.getBatteryEnergy()`(微安)

## 重新编译

```
bash AndroidPlugin/build.sh
```

编译产物输出到 `Assets/Plugins/Android/FrameAndroidPlugin.jar`,
Unity 中 Refresh 后重新打 Android 包生效。

## 相关配置

- `ProjectSettings.asset` → applicationIdentifier.Android:
  `com.DefaultCompany.UnityGameDev`(必须与 Java 包名一致)
- `Assets/Resources/Settings/FrameSettings.asset` →
  AndroidPluginBundleName: `com.DefaultCompany.UnityGameDev`
  (C# 用它拼出 Java 类全名:`<包名>.AssetLoader` / `<包名>.MainClass`)
