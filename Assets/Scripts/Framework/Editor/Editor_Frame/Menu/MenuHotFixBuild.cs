using System.Collections.Generic;
using System.IO;
using HybridCLR.Settings;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Compilation;
using UnityEditorInternal;
using UnityEngine;
using static FrameBaseDefine;
using static EditorDefine;

// 仅用于生成热更DLL的最小平台实现,不参与真正的出包流程
public class PlatformHotFixOnly : PlatformBase
{
	public override string getDefaultPlatformDefine() { return ""; }
	protected override BuildResult buildInternal(out string outputFullPath)
	{
		outputFullPath = "";
		return BuildResult.Succeeded;
	}
}

public class MenuHotFixBuild
{
	[MenuItem(MENU_ROOT_NAME + "HotFix/生成热更DLL到AB目录", false, 40)]
	public static void buildHotFixToAssetBundle()
	{
		if (!setupHotUpdateAssemblies())
		{
			return;
		}
		PlatformHotFixOnly platform = new();
		platform.mAssetBundleFullPath = F_ASSET_BUNDLE_PATH;
		platform.mEnableHotFix = true;
		if (!platform.buildHotFix(false))
		{
			Debug.LogError("热更DLL生成失败,请检查Console");
			return;
		}
		AssetDatabase.Refresh();
		Debug.Log("热更DLL已生成到:" + F_ASSET_BUNDLE_PATH);
	}

	// FrameSettings.HotFixList与HybridCLRSettings必须完全一致,否则buildHotFix只会报错误日志
	private static bool setupHotUpdateAssemblies()
	{
		string[] names = { "Frame_HotFix", "HotFix" };
		List<AssemblyDefinitionAsset> asmdefs = new();
		foreach (string name in names)
		{
			AssemblyDefinitionAsset asmdef = findAsmdefByFileName(name);
			if (asmdef == null)
			{
				Debug.LogError("未找到asmdef:" + name);
				return false;
			}
			asmdefs.Add(asmdef);
		}
		HybridCLRSettings settings = HybridCLRSettings.instance;
		settings.hotUpdateAssemblyDefinitions = asmdefs.ToArray();
		HybridCLRSettings.Save();
		return true;
	}

	private static AssemblyDefinitionAsset findAsmdefByFileName(string asmdefName)
	{
		foreach (string guid in AssetDatabase.FindAssets("t:AssemblyDefinitionAsset"))
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			if (Path.GetFileNameWithoutExtension(path) == asmdefName)
			{
				return AssetDatabase.LoadAssetAtPath<AssemblyDefinitionAsset>(path);
			}
		}
		return null;
	}
}
