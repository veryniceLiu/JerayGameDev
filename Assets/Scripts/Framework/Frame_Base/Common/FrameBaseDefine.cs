using UnityEngine;
#if UNITY_WEIXINMINIGAME
using WeChatWASM;
#endif
using static FrameBaseUtility;

// ============================================================================
// 【平台相关的路径常量中心】—— 全工程路径/平台名的单一事实来源
// ----------------------------------------------------------------------------
// 命名约定（读懂本工程路径代码的关键）：
//   - 无前缀（如 ASSETS、WEBGL）     ：纯文件夹名常量
//   - P_ 开头（P_ASSETS_PATH）       ：Project 相对路径，一般相对 Assets 目录
//   - F_ 开头（F_PERSISTENT_DATA_PATH）：Full，绝对路径
//   - R_ 开头（R_UI_PATH）           ：Resources 目录下的相对路径
//   - SA_ 开头（SA_VIDEO_PATH）      ：StreamingAssets 目录下的相对路径
//
// 【平台差异 / 三方依赖说明】
//   - STREAMING_ASSETS：Android 真机上打包后目录名不同，故只在 Editor/iOS/其他
//     平台定义该常量，Android 分支刻意不定义（避免误用）。
//   - F_ASSET_BUNDLE_PATH：各平台 AB 包放在 StreamingAssets 的不同子目录，避免
//     多平台打包资源互相覆盖。新增平台时需在这里补分支。
//   - F_PERSISTENT_DATA_PATH：小游戏平台（字节 BYTE_DANCE / 微信 / OPPO / VIVO）
//     不能用 Application.persistentDataPath，必须走各自 SDK 的用户数据目录：
//       * 字节：调用 FrameBaseUtility.GetTTPersistantPath() → 需 TTSDK（BYTE_DANCE 宏）
//       * 微信：WXBase.env.USER_DATA_PATH → 需 WeChatWASM（UNITY_WEIXINMINIGAME 宏）
//       * OPPO/VIVO：调用 QuickGameFileSystem → 需 QGMiniGame（OPPO/VIVO 宏）
//     结论：这些分支"切换平台宏 + 导入对应小游戏 SDK 包"后才可用；普通 App 平台
//     无需任何额外包。
// ============================================================================
public class FrameBaseDefine
{
	public const string ASSETS = "Assets";
	public const string ANDROID = "Android";
	public const string WINDOWS = "Windows";
	public const string WEBGL = "WebGL";
	public const string IOS = "iOS";
	public const string MACOS = "MacOS";
	public const string RESOURCES = "Resources";
	// 安卓真机上没有STREAMING_ASSETS的定义
#if UNITY_EDITOR
	public const string STREAMING_ASSETS = "StreamingAssets";
#elif UNITY_IOS
	public const string STREAMING_ASSETS = "Raw";
#elif !UNITY_ANDROID
	public const string STREAMING_ASSETS = "StreamingAssets";
#endif
	// Windows下才能使用临时目录
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
	public static string F_TEMPORARY_CACHE_PATH = Application.temporaryCachePath + "/";
#endif
	public static string F_STREAMING_ASSETS_PATH = Application.streamingAssetsPath + "/";
	// 各个平台下的AssetBundle路径不一样,为了避免打包资源时冲突
#if UNITY_ANDROID
	public static string F_ASSET_BUNDLE_PATH = F_STREAMING_ASSETS_PATH + ANDROID + "/";
#elif UNITY_STANDALONE_WIN
	public static string F_ASSET_BUNDLE_PATH = F_STREAMING_ASSETS_PATH + WINDOWS + "/";
#elif UNITY_IOS
	public static string F_ASSET_BUNDLE_PATH = F_STREAMING_ASSETS_PATH + IOS + "/";
#elif UNITY_STANDALONE_OSX
	public static string F_ASSET_BUNDLE_PATH = F_STREAMING_ASSETS_PATH + MACOS + "/";
#elif UNITY_WEBGL
	public static string F_ASSET_BUNDLE_PATH = F_STREAMING_ASSETS_PATH + WEBGL + "/";
#endif
	// 绝对路径,以F_开头,表示Full
#if !UNITY_EDITOR && UNITY_WEBGL
#if BYTE_DANCE
	public static string F_PERSISTENT_DATA_PATH = GetTTPersistantPath();
#elif UNITY_WEIXINMINIGAME
	public static string F_PERSISTENT_DATA_PATH = WXBase.env.USER_DATA_PATH + "/";
#elif OPPO_MINI_GAME || VIVO_MINI_GAME
	public static string F_PERSISTENT_DATA_PATH = GetQuickGamePersistentPath().TrimEnd('/') + "/";
#else
	public static string F_PERSISTENT_DATA_PATH = Application.persistentDataPath + "/";
#endif
#else
	public static string F_PERSISTENT_DATA_PATH = Application.persistentDataPath + "/";
#endif
	public static string F_PERSISTENT_ASSETS_PATH = F_PERSISTENT_DATA_PATH + "Assets/";
	public static string F_ASSETS_PATH = Application.dataPath + "/";
	public const string P_ASSETS_PATH = ASSETS + "/";
	public const string P_RESOURCES_PATH = P_ASSETS_PATH + RESOURCES + "/";
	public const string UGUI_ROOT = "UGUIRoot";
	public const string VERSION = "Version";
	public const string FILE_LIST = "FileList";
	public const string DYNAMIC_DOWNLOAD_LIST = "DynamicDownloadList.json";
	public const string DYNAMIC_SECRET_FILE = "DynamicSecretKey.bytes";
	public const string HOTFIX = "HotFix";                                              // 主要的热更程序集名字
																						// 语言名
	public const string LANGUAGE_CHINESE_TRADITIONAL = "ChineseTraditional";            // 中文繁体语言的名字
	public const string LANGUAGE_CHINESE = "Chinese";                                   // 中文简体语言的名字
	public const string LANGUAGE_ENGLISH = "English";                                   // 英文语言的名字

	public const string RUNTIME_SETTINGS_RES_PATH = "Settings/FrameSettings.asset";     // Resources 下的运行时设置路径
}