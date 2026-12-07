using System.Runtime.InteropServices;

// ============================================================================
// 【平台依赖：iOS 原生日志/崩溃上报桥接】
// ----------------------------------------------------------------------------
// 作用：把 C# 的日志转发到 iOS 原生层（NSLog）与 Bugly SDK，因为 iOS 真机上
//       UnityEngine.Debug.Log 不会进入 Bugly 的自动捕获通道。
//
// 是否需要导入包 / 切换平台？
//   - 不需要在 C# 侧导入任何 NuGet 或 Unity 包；
//   - 只需把构建平台切到 iOS（UNITY_IOS 宏生效），下面的 [DllImport("__Internal")]
//     会在打包时由 IL2CPP 链接到 iOS 工程里同名 C 函数。
//   - 前提是 iOS Xcode 工程中已实现 reportException / setUserData / iOSLog 这三个
//     C 函数（通常由 Bugly/自定义 .mm 文件提供）。若符号不存在，编译/链接会报错。
//   - 非 iOS 平台走 #else 空实现，iOSLog 退化为 Debug.Log，可安全调用。
//
// 【关键机制】
//   "__Internal" 是 Unity/IL2CPP 的特殊约定：表示符号在当前最终二进制里，
//   而不是某个外部 .dll/.so。这与桌面端 DllImport("user32.dll") 的加载方式不同。
// ============================================================================
public class iOSDllImportFrameBase
{
#if UNITY_IOS
    [DllImport("__Internal")]
	static public extern void reportException(string name, string reason, string stack);
	[DllImport("__Internal")]
	static public extern void setUserData(string name, string value);
    [DllImport("__Internal")]
    static public extern void iOSLog(string str);
#else
	static public void reportException(string name, string reason, string stack) { }
	static public void setUserData(string name, string value) { }
	static public void iOSLog(string str) { UnityEngine.Debug.Log(str); }
#endif
}