using System;
using System.Collections;
using UnityEngine;
using UObject = UnityEngine.Object;
using static FrameBaseUtility;
using static FrameBaseDefine;

// 资源管理器,管理所有资源的加载
public class ResourceUtility
{
	// 无进展超时:连续多少秒未收到任何字节则判定卡死
	public const float STALL_TIMEOUT = 30.0f;
	// 整体硬超时:UnityWebRequest自身兜底,防止协程异常或连接挂起导致永久等待(秒)
	public const int HARD_TIMEOUT = 120;
	// 最近一次下载失败的原因,供调度层(GameDownload)决定退避策略与提示
	protected static DOWNLOAD_ERROR mLastFailReason = DOWNLOAD_ERROR.NONE;
	public static DOWNLOAD_ERROR getLastFailReason() { return mLastFailReason; }

	public static void loadAssetsFromUrl(string url, BytesCallback callback, DownloadCallback downloadingCallback = null)
	{
		GameEntryBase.startCoroutine(loadAssetsUrl(url, (UObject _, UObject[] _, byte[] bytes, string _) =>
		{
			callback?.Invoke(bytes);
		}, downloadingCallback));
	}
	public static IEnumerator loadAssetsUrl(string url, AssetLoadDoneCallback callback, DownloadCallback downloadingCallback)
	{
		// 这里由于需要计算下载进度,就不再支持小游戏上读取本地文件了
		if ((isByteDance() || isWeiXin() || isOppo() || isVivo()) &&
			(url.startWith(F_ASSET_BUNDLE_PATH) || url.startWith(F_PERSISTENT_ASSETS_PATH)))
		{
			logErrorBase("小游戏上不支持使用loadFileWithURL读取本地文件");
			callback?.Invoke(null, null, null, url);
			yield break;
		}
		logBase("开始下载: " + url);
		mLastFailReason = DOWNLOAD_ERROR.NONE;
		float timer = 0.0f;
		ulong lastDownloaded = 0;
		using var www = unityWebRequest(url);
		// 注意:不要手动设置Connection头。UnityWebRequest把Connection交给libcurl自动管理,
		// 手动SetRequestHeader("Connection","close")会触发"The header Connection is managed
		// automatically"警告,且与服务端keep-alive超时形成双端竞态关闭,表现为
		// Curl error 56 Recv failure: Connection was reset(接收响应途中被对端RST)。
		// 连接数问题应由服务端sconnnm扩容解决,而不是在客户端抢着关连接。
		// 不依赖无限等待,交给UnityWebRequest一个整体硬超时兜底,防止协程异常时永久挂起
		www.timeout = HARD_TIMEOUT;
		www.SendWebRequest();
		DateTime lastProgressTime = DateTime.Now;
		bool timeout = false;
		while (!www.isDone)
		{
			// 累计每秒下载的字节数,计算下载速度
			int downloadDelta = 0;
			if (www.downloadedBytes > lastDownloaded)
			{
				downloadDelta = (int)(www.downloadedBytes - lastDownloaded);
				lastDownloaded = www.downloadedBytes;
				timer = 0.0f;
			}
			else
			{
				timer += Time.unscaledDeltaTime;
				// 无进展超时:区分"一个字节都没收到"(通常是连接排队/耗尽)与"传输中途停滞"
				if (timer >= STALL_TIMEOUT)
				{
					mLastFailReason = lastDownloaded == 0 ? DOWNLOAD_ERROR.CONNECT_TIMEOUT : DOWNLOAD_ERROR.DOWNLOAD_FAILED;
					logBase("下载超时(" + (lastDownloaded == 0 ? "无响应,疑似服务端连接排队或耗尽" : "传输停滞") + "):" + url);
					timeout = true;
					www.Abort();
					break;
				}
			}
			DateTime now = DateTime.Now;
			double deltaTimeMillis = Math.Max(1.0, (now - lastProgressTime).TotalMilliseconds);
			lastProgressTime = now;
			downloadingCallback?.Invoke(www.downloadedBytes, downloadDelta, deltaTimeMillis, www.downloadProgress);
			yield return null;
		}
		// UnityWebRequest自身的硬超时(如DNS卡死、整体超时)也归类为连接超时,便于上层决策退避
		if (!timeout && www.result == UnityEngine.Networking.UnityWebRequest.Result.ConnectionError && www.error != null)
		{
			mLastFailReason = DOWNLOAD_ERROR.CONNECT_TIMEOUT;
		}
		try
		{
			byte[] datas = www.downloadHandler?.data;
			if (timeout || www.result != UnityEngine.Networking.UnityWebRequest.Result.Success || datas == null)
			{
				// 非超时的失败(404/连接被拒等)统一归类为普通下载失败,避免残留上一次的原因
				if (mLastFailReason == DOWNLOAD_ERROR.NONE)
				{
					mLastFailReason = DOWNLOAD_ERROR.DOWNLOAD_FAILED;
				}
				logBase("下载失败 : " + url + ", info : " + www.error);
				callback?.Invoke(null, null, null, url);
			}
			else
			{
				mLastFailReason = DOWNLOAD_ERROR.NONE;
				logBase("下载成功:" + url + ", size:" + datas.Length);
				callback?.Invoke(null, null, datas, url);
			}
		}
		catch (Exception e)
		{
			logExceptionBase(e);
		}
	}
}