using UnityEngine;
using static FrameBaseUtility;

// ============================================================================
// 【三方 SDK：腾讯 Bugly 崩溃上报转发器】（当前已禁用实际调用）
// ----------------------------------------------------------------------------
// 作用：订阅 Unity 的日志回调（含子线程日志），把 Error/Exception 级别的消息
//       转发给 Bugly。一个运行周期只上报一次错误（mHasReportedError 去重），
//       避免同一个错误刷屏。
//
// 【当前状态】工程未集成 Bugly 的 Android SDK（Plugins/Android 下无对应 aar/jar），
//   Android 真机调用 AndroidJavaClass("com.tencent.bugly.crashreport.CrashReport")
//   会抛 ClassNotFoundException。因此三个方法内的实际调用已整体注释，
//   对外接口保留空实现，调用点无需改动；如后续集成 SDK，取消注释即可恢复。
//
// 【易错点】
//   init() 同时订阅 logMessageReceived（主线程）与 logMessageReceivedThreaded
//   （子线程），因为两个回调互不覆盖，漏订阅会丢子线程崩溃。
// ============================================================================
public class BuglyForwarder
{
	protected static bool mHasReportedError;
	public static void init()
    {
        // 已注释：未集成 Bugly SDK，不再订阅日志回调
        // if (isEditor())
        // {
        //     return;
        // }
        // Application.logMessageReceived += reportError;
        // Application.logMessageReceivedThreaded += reportError;
    }
	public static void setVersion(AndroidJavaObject mainActivity, string version)
	{
        // 已注释：未集成 Bugly SDK，跳过反射调用
        // if (isAndroid())
        // {
        //     using AndroidJavaClass crashReport = new("com.tencent.bugly.crashreport.CrashReport");
        //     crashReport.CallStatic("setAppVersion", mainActivity, version);
        // }
        // else if (isIOS())
        // {
        //     iOSDllImportFrameBase.setUserData("unity_version", version);
        // }
	}
    public static void reportError(string condition, string stackTrace, LogType type)
    {
        // 已注释：未集成 Bugly SDK，跳过反射调用
        // if (type == LogType.Exception || type == LogType.Error)
        // {
        //     if (mHasReportedError)
        //     {
        //         return;
        //     }
        //     mHasReportedError = true;
        //     string name = condition;
        //     if (name.Contains("error:"))
        //     {
        //         name = name[name.IndexOf("error:")..];
        //     }
        //     if (isAndroid())
        //     {
        //         using AndroidJavaClass crashReport = new("com.tencent.bugly.crashreport.CrashReport");
        //         crashReport.CallStatic("postException", 4, name, condition, stackTrace, null);
        //     }
        //     else if (isIOS())
        //     {
        //         iOSDllImportFrameBase.reportException(name, condition, stackTrace);
        //     }
        // }
    }
}
