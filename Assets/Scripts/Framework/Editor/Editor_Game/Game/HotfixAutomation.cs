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

	private static void writeResult(string content)
	{
		File.WriteAllText(RESULT_FILE, content);
	}
}
