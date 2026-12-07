// ============================================================================
// 【三方 SDK：微信小游戏文件系统适配层】
// 依赖：UNITY_WEIXINMINIGAME 宏 + WeChatWASM（微信小游戏 Unity SDK）包，且 WebGL。
//       切换平台宏并导入 SDK 后，WXBase.GetFileSystemManager() 才可用；非微信平台
//       走空实现。
// 差异点：微信 SDK 的 AccessSync 返回字符串 "access:ok"（见 LegalCode），不像字节
//         返回 bool；ReadFile 走 success/fail 回调而非同步。这些差异都被本类抹平。
// ============================================================================
#if UNITY_WEIXINMINIGAME
using WeChatWASM;
#endif

using System;
using System.Collections;

public class WeChatFileSystem
{
	private const string LegalCode = "access:ok";
	public static bool isDirectoryExist(string dirPath)
	{
#if UNITY_WEIXINMINIGAME
        return WXBase.GetFileSystemManager().AccessSync(dirPath) == LegalCode;
#else
		return false;
#endif
	}
	public static void createDirectory(string dirPath)
	{
#if UNITY_WEIXINMINIGAME
        WXBase.GetFileSystemManager().MkdirSync(dirPath, true);
#endif
	}
	public static void deleteDirectory(string dirPath)
	{
#if UNITY_WEIXINMINIGAME
        if (WXBase.GetFileSystemManager().AccessSync(dirPath) == LegalCode)
        {
            WXBase.GetFileSystemManager().RmdirSync(dirPath, true);   
        }
#endif
	}
	public static bool isFileExist(string filePath)
	{
#if UNITY_WEIXINMINIGAME
        return WXBase.GetFileSystemManager().AccessSync(filePath) == LegalCode;
#else
		return false;
#endif
	}
	public static void deleteFile(string filePath)
	{
		if (isFileExist(filePath))
		{
#if UNITY_WEIXINMINIGAME
			WXBase.GetFileSystemManager().UnlinkSync(filePath);
#endif
		}
	}
	public static void copyFile(string sourceFilePath, string destFilePath, bool overwrite)
	{
#if UNITY_WEIXINMINIGAME
        WXBase.GetFileSystemManager().CopyFileSync(sourceFilePath, destFilePath);
#endif
	}
	public static void writeText(string filePath, string fileContent)
	{
#if UNITY_WEIXINMINIGAME
        WXBase.GetFileSystemManager().WriteFileSync(filePath, fileContent);
#endif
	}
	public static void writeBytes(string filePath, byte[] byteArray)
	{
#if UNITY_WEIXINMINIGAME
        WXBase.GetFileSystemManager().WriteFileSync(filePath, byteArray);
#endif
	}
	public static byte[] readBytes(string filePath)
	{
#if UNITY_WEIXINMINIGAME
		return WXBase.GetFileSystemManager().ReadFileSync(FrameBaseUtility.getMiniGameFilePath(filePath));
#else
		return null;
#endif
	}
	public static IEnumerator readBytesAsync(string filePath, BytesCallback callback)
	{
		bool isLoading = true;
		byte[] byteData = null;
#if UNITY_WEIXINMINIGAME
		WXBase.GetFileSystemManager().ReadFile(new ReadFileParam()
		{
			filePath = FrameBaseUtility.getMiniGameFilePath(filePath),
			success = res =>
			{
				isLoading = false;
				byteData = res.binData;
			},
			fail = res =>
			{
				isLoading = false;
				FrameBaseUtility.logWarningBase($"WeChatFileSystem read file bytes async failed - {res.errCode}");
			},
			position = 0
		});
#else
		isLoading = false;
#endif
		while (isLoading)
		{
			yield return null;
		}
		callback?.Invoke(byteData);
	}
}