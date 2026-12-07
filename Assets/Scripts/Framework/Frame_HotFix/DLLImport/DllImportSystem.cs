// ============================================================================
// 【三方原生库动态导入系统】—— 工程内两种 DllImport 方式的说明
// ----------------------------------------------------------------------------
// 方式一：C# 特性 [DllImport("xxx.dll")] 直接声明 extern 函数（编译期静态绑定）。
//   如 Kernel32/User32/HID/Winmm：无需导入 C# 包，Windows 系统 DLL 自带，
//   切到 UNITY_STANDALONE_WIN/EDITOR 即可；移动/WebGL 平台这些类被宏裁掉。
//
// 方式二：本系统提供的"运行时动态加载"（本文件 + Dll.cs）：
//   init 时 registerDLL 登记库名 → Dll.init 用 Kernel32.LoadLibrary 加载 →
//   getFunction 用 GetProcAddress + Marshal.GetDelegateForFunctionPointer 把函数指针
//   转成委托。优点是可按需加载/切换实现，缺点：仅 Windows 可用，且 DLL 必须放在
//   Assets/Plugins 下（F_PLUGINS_PATH）。
//
// 结论：两种方式都"不需要导入 NuGet 包"；方式一依赖系统 DLL，方式二依赖你自己
//   放到 Plugins 目录的原生 .dll + Windows 平台。非 Windows 平台本系统为空壳。
// ============================================================================
using System;
using System.Collections.Generic;
using static UnityUtility;
using static FrameBaseUtility;

// Dll导入系统
// Dll导入可以使用两种方式
// 1.直接使用DllImport标签对函数进行导入声明
// 2.通过自定义的Dll类,注册要导入的库文件名,然后内部通过Kernel32中的函数去获取想要调用的函数(仅windows可用)
public class DllImportSystem : FrameSystem
{
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
	protected Dictionary<string, Dll> mDllLibraryList = new();		// 通过Kernel32导入的动态库列表
	// 将要执行的函数转换为委托
	public T invoke<T>(string library, string funcName) where T : Delegate
	{
		if (!mDllLibraryList.TryGetValue(library, out Dll dll))
		{
			logError("找不到动态库:" + library + ", 请确认该库是否已注册");
			return default;
		}
		return dll.getFunction<T>(funcName, typeof(T));
	}
	public override void init()
	{
		base.init();
		if (isEditor() || isWindows())
		{
			registerDLL(Winmm.WINMM_DLL);
		}
	}
	public override void destroy()
	{
		mDllLibraryList.forValue(library => library.destroy());
		mDllLibraryList.Clear();
		base.destroy();
	}
	//------------------------------------------------------------------------------------------------------------------------------
	protected void registerDLL(string name)
	{
		mDllLibraryList.add(name, new()).init(name);
	}
#endif
}