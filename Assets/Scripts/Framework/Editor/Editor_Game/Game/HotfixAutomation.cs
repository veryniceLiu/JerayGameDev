using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using static FrameBaseDefine;
using static StringUtility;

// 临时自动化入口：通过 Temp/HotfixAutomationCommand.txt 驱动当前已打开的Unity Editor执行构建。
[InitializeOnLoad]
public static class HotfixAutomation
{
	private const string COMMAND_FILE = "E:/UnityDev/UnityGameDev/Temp/HotfixAutomationCommand.txt";
	private const string RESULT_FILE = "E:/UnityDev/UnityGameDev/Temp/HotfixAutomationResult.txt";
	private static bool mRunning;

	static HotfixAutomation()
	{
		EditorApplication.update += tryExecute;
	}

	private static void tryExecute()
	{
		if (mRunning || EditorApplication.isCompiling || EditorApplication.isUpdating || !File.Exists(COMMAND_FILE))
		{
			return;
		}
		string command = File.ReadAllText(COMMAND_FILE).Trim();
		File.Delete(COMMAND_FILE);
		if (command.isEmpty())
		{
			writeResult("EMPTY COMMAND");
			return;
		}
		mRunning = true;
		EditorApplication.delayCall += () =>
		{
			try
			{
				execute(command);
				writeResult("OK:" + command);
			}
			catch (Exception e)
			{
				writeResult("FAIL:" + command + "\n" + e);
				Debug.LogError("[HOTFIX_AUTOMATION] " + e);
			}
			finally
			{
				mRunning = false;
			}
		};
	}

	private static void execute(string command)
	{
		switch (command)
		{
			case "PING":
				Debug.Log("[HOTFIX_AUTOMATION] PONG");
				break;
			case "BUILD_HOTFIX":
				MenuHotFixBuild.buildHotFixToAssetBundle();
				break;
			case "BUILD_WINDOWS":
				buildWindows();
				break;
			case "BUILD_REMOTE_HOTFIX_0_1_2":
				buildRemoteHotfix("0.1.2");
				break;
			case "UPLOAD_ONLY":
				uploadOnly("0.1.1");
				break;
			case "UPLOAD_ONLY_0_2_1":
				uploadOnly("0.2.1");
				break;
			case "BUILD_AND_UPLOAD_0_1_2":
				buildAndUpload("0.1.2");
				break;
			default:
				throw new InvalidOperationException("未知命令:" + command);
		}
	}

	private static PlatformInfo createPlatform(string version)
	{
		PlatformInfo platform = PlatformInfo.create();
		if (platform == null)
		{
			throw new InvalidOperationException("PlatformInfo.create返回null");
		}
		platform.mIgnoreFile = new() { VERSION, FILE_LIST, platform.mName, platform.mName + ".manifest" };
		platform.mGameChannel = GAME_CHANNEL.NONE;
		platform.mTestClient = true;
		platform.mEnableHotFix = true;
		platform.mOpenExplorer = false;
		platform.mVersionNumber = version.split('.');
		platform.mBuildVersion = version;
		platform.mRemoteVersion = version;
		platform.generateFolderPreName();
		platform.updateLocalVersion();
		return platform;
	}

	private static void buildWindows()
	{
		PlatformInfo platform = createPlatform("0.1.1");
		if (!platform.build(true, false))
		{
			throw new InvalidOperationException("Windows打包失败,请查看Editor.log");
		}
		Debug.Log("[HOTFIX_AUTOMATION] Windows打包完成:" + platform.mOutputPath + platform.mFolderPreName + "_" + platform.mBuildVersion);
	}

	private static void buildRemoteHotfix(string version)
	{
		PlatformInfo platform = createPlatform(version);
		if (!platform.buildHotFix(false))
		{
			throw new InvalidOperationException("热更DLL生成失败,请查看Editor.log");
		}
		platform.writeVersion();
		if (!platform.writeFileList(platform.mAssetBundleFullPath))
		{
			throw new InvalidOperationException("FileList写入失败,请查看Editor.log");
		}
		AssetDatabase.Refresh();
		Debug.Log("[HOTFIX_AUTOMATION] 远端热更资源生成完成,版本:" + version + ",路径:" + platform.mAssetBundleFullPath);
	}

	// 仅上传当前 StreamingAssets 中已有的资源到资源服,验证上传链路(不重新打包)
	private static void uploadOnly(string version)
	{
		PlatformInfo platform = createPlatform(version);
		platform.writeVersion();
		if (!platform.writeFileList(platform.mAssetBundleFullPath))
		{
			throw new System.InvalidOperationException("FileList写入失败,请查看Editor.log");
		}
		if (!platform.uploadResources(false))
		{
			throw new System.InvalidOperationException("上传失败,请查看Editor.log");
		}
		if (!platform.uploadVersion())
		{
			throw new System.InvalidOperationException("版本号上传失败,请查看Editor.log");
		}
		Debug.Log("[HOTFIX_AUTOMATION] 资源+版本号上传完成,远端根目录:" + LocalFolderStorageSystem.get().getLocalRoot());
	}
	// 完整链路:打包AB + 生成热更dll + 写版本号/文件列表 + 上传
	private static void buildAndUpload(string version)
	{
		PlatformInfo platform = createPlatform(version);
		if (!MenuAssetBundle.packAssetBundle(platform.mTarget, fullPathToProjectPath(platform.mAssetBundleFullPath), false))
		{
			throw new System.InvalidOperationException("打包AB失败,请查看Editor.log");
		}
		if (!platform.buildHotFix(false))
		{
			throw new System.InvalidOperationException("热更DLL生成失败,请查看Editor.log");
		}
		platform.writeVersion();
		if (!platform.writeFileList(platform.mAssetBundleFullPath))
		{
			throw new System.InvalidOperationException("FileList写入失败,请查看Editor.log");
		}
		if (!platform.uploadResources(false))
		{
			throw new System.InvalidOperationException("上传失败,请查看Editor.log");
		}
		Debug.Log("[HOTFIX_AUTOMATION] 打包+上传完成,版本:" + version + ",远端根目录:" + LocalFolderStorageSystem.get().getLocalRoot());
	}
	private static void writeResult(string content)
	{
		File.WriteAllText(RESULT_FILE, content);
	}
}
