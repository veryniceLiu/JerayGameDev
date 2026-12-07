using System.Collections;
using UnityEngine;
using static FrameBaseUtility;
using static StringUtility;
using static FrameBaseDefine;
using static FrameBase;
using static GameBase;

public class LaunchSceneVersion : SceneProcedure
{
	// 远端版本请求的重试上限,应对偶发的连接重置(Curl error 56)/瞬时网络抖动
	protected const int MAX_VERSION_RETRY = 5;
	protected int mVersionRetryCount;
	protected bool mRemoteDone;
	protected bool mStreamingAndPersistDone;
	public override void init()
	{
		logBase("[BOOT] LaunchSceneVersion.init begin");
		base.init();
		logBase("[BOOT] LaunchSceneVersion.init executeAsync<UIDemo> begin");
		CmdLayoutManagerLoad.executeAsync<UIDemo>(0, () =>
		{
			logBase("[BOOT] LaunchSceneVersion UIDemo loaded callback");
			if (isEditor() || !isEnableHotFix())
			{
				logBase("[BOOT] LaunchSceneVersion editor or no-hotfix branch, goto LaunchSceneDownload");
				mAssetVersionSystem.setStreamingAssetsVersion(null);
                mGameSceneManager.getCurScene().changeProcedure<LaunchSceneDownload>();
                return;
			}
			// 正在检查版本号
			mUIDemo?.setDownloadInfo("正在检查版本号...");
			logBase("[BOOT] LaunchSceneVersion doGetRemoteVersion begin");
			doGetRemoteVersion();
			logBase("[BOOT] LaunchSceneVersion loadStreamingAndPersistentVersion begin");
			mAssetVersionSystem.loadStreamingAndPersistentVersion(() =>
			{
				logBase("[BOOT] LaunchSceneVersion loadStreamingAndPersistentVersion callback");
				mStreamingAndPersistDone = true;
				checkEnterNext();
			});
		});
	}
	protected void doGetRemoteVersion()
	{
		string versionURL = LaunchSceneConfig.getVersionURL();
		logBase("[BOOT] LaunchSceneVersion request version:" + versionURL + ", retry:" + mVersionRetryCount);
		ResourceUtility.loadAssetsFromUrl(versionURL, (byte[] versionBytes) =>
		{
			logBase("[BOOT] LaunchSceneVersion remote version callback");
			string version = bytesToString(versionBytes);
			if (version.isEmpty())
			{
				// 远端版本为空:可能连接被重置/网络抖动/服务器暂不可达,做指数退避重试
				logBase("[BOOT] LaunchSceneVersion remote version empty, retry:" + mVersionRetryCount + "/" + MAX_VERSION_RETRY);
				if (mVersionRetryCount < MAX_VERSION_RETRY)
				{
					float backoff = Mathf.Min(0.5f * (1 << mVersionRetryCount), 8.0f);
					mUIDemo?.setDownloadInfo("连接资源服务器失败,正在重试(" + (mVersionRetryCount + 1) + "/" + MAX_VERSION_RETRY + ")...");
					GameEntryBase.startCoroutine(retryVersionCoroutine(backoff));
				}
				else
				{
					// 重试耗尽:保持提示,不再无限卡死等待
					logErrorBase("[BOOT] LaunchSceneVersion 获取远端版本失败,已重试" + MAX_VERSION_RETRY + "次,请检查资源服");
					mUIDemo?.setDownloadInfo("无法连接资源服务器,请检查网络后重新启动游戏");
					// 可选弹窗提示是否退出
					//dialogYesNoResource("无法连接到资源服务器,是否退出?", (bool ok) => { if (ok) { stopApplication(); } });
				}
				return;
			}
			logBase("[BOOT] LaunchSceneVersion remote version:" + version);
			mAssetVersionSystem.setRemoteVersion(version);
			mRemoteDone = true;
			checkEnterNext();
		});
	}
	// 退避后重新请求版本;期间不阻塞其它逻辑,用计数上限防止无限重试
	protected IEnumerator retryVersionCoroutine(float backoff)
	{
		yield return new WaitForSecondsRealtime(backoff);
		++mVersionRetryCount;
		doGetRemoteVersion();
	}
	protected void checkEnterNext()
	{
		logBase("[BOOT] LaunchSceneVersion.checkEnterNext, remoteDone:" + mRemoteDone + ", streamingAndPersistDone:" + mStreamingAndPersistDone);
		if (mRemoteDone && mStreamingAndPersistDone)
		{
			logBase("StreamingVersion:" + mAssetVersionSystem.getStreamingAssetsVersion() +
					", PersistVersion:" + mAssetVersionSystem.getPersistentDataVersion() +
					", RemoteVersion:" + mAssetVersionSystem.getRemoteVersion());
			// 设置具体版本的资源下载地址,后续FileList、DLL、AssetBundle都从这个地址下载
			string downloadURL = LaunchSceneConfig.getVersionResourceURL(mAssetVersionSystem.getRemoteVersion());
			mResourceManager.setDownloadURL(downloadURL);
			logBase("[BOOT] LaunchSceneVersion download URL:" + downloadURL);
			logBase("[BOOT] LaunchSceneVersion goto LaunchSceneFileList");
			mGameSceneManager.getCurScene().changeProcedure<LaunchSceneFileList>();
		}
	}
}