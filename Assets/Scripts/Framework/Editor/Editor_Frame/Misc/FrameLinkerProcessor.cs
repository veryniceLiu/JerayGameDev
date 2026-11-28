using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.PackageManager;
using UnityEditor.UnityLinker;
using UnityEngine;

// UPM 包中的 link.xml 通过此构建回调交给 UnityLinker，所有项目共用框架保留规则。
// 框架直接放在 Assets 下时 PackageInfo.FindForAssembly 返回 null，需要回退到 AssetDatabase 查找。
public class FrameLinkerProcessor : IUnityLinkerProcessor
{
	private const string linkXmlFileName = "link.xml";
	private const string linkXmlFolderName = "Frame_Base";

	public int callbackOrder
	{
		get
		{
			return 0;
		}
	}
	public string GenerateAdditionalLinkXmlFile(BuildReport report, UnityLinkerBuildPipelineData data)
	{
        // 框架作为 UPM 包安装：link.xml 位于包的 Runtime/Frame_Base 下。
        UnityEditor.PackageManager.PackageInfo packageInfo = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(FrameLinkerProcessor).Assembly);
		if (packageInfo != null)
		{
			string packagePath = Path.Combine(packageInfo.resolvedPath, "Runtime", linkXmlFolderName, linkXmlFileName);
			if (File.Exists(packagePath))
			{
				return Path.GetFullPath(packagePath);
			}
		}

		// 框架直接放在 Assets 下：PackageInfo 为 null，通过 AssetDatabase 定位 link.xml。
		foreach (string guid in AssetDatabase.FindAssets("link"))
		{
			string assetPath = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
			if (Path.GetFileName(assetPath) == linkXmlFileName &&
				assetPath.Contains("/" + linkXmlFolderName + "/"))
			{
				return Path.GetFullPath(assetPath, Path.GetDirectoryName(Application.dataPath));
			}
		}

		Debug.LogWarning("[FrameLinkerProcessor] 未找到 Frame_Base/link.xml，本次构建不会追加框架保留规则。");
		return null;
	}
}
