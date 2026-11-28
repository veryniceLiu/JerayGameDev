using static FrameBaseUtility;
using static StringUtility;
using static FrameBaseDefine;
using static FrameBase;

public class LaunchSceneVersion : SceneProcedure
{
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
			//mUIDownload.setDownloadInfo("正在检查版本号...");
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
		ResourceUtility.loadAssetsFromUrl(/*OBS_URL + getRemoteFolder("") +*/ VERSION, (byte[] versionBytes) =>
		{
			logBase("[BOOT] LaunchSceneVersion remote version callback");
			string version = bytesToString(versionBytes);
			if (version.isEmpty())
			{
				logBase("[BOOT] LaunchSceneVersion remote version empty, wait/stop");
				// 可选弹窗提示是否重试
				//dialogYesNoResource("无法获取到远端服务器,是否重试?", (bool ok) =>
				//{
				//	if (ok)
				//	{
				//		doGetRemoteVersion();
				//	}
				//	else
				//	{
				//		stopApplication();
				//	}
				//});
				return;
			}
			logBase("[BOOT] LaunchSceneVersion remote version:" + version);
			mAssetVersionSystem.setRemoteVersion(version);
			mRemoteDone = true;
			checkEnterNext();
		});
	}
	protected void checkEnterNext()
	{
		logBase("[BOOT] LaunchSceneVersion.checkEnterNext, remoteDone:" + mRemoteDone + ", streamingAndPersistDone:" + mStreamingAndPersistDone);
		if (mRemoteDone && mStreamingAndPersistDone)
		{
			logBase("StreamingVersion:" + mAssetVersionSystem.getStreamingAssetsVersion() +
					", PersistVersion:" + mAssetVersionSystem.getPersistentDataVersion() +
					", RemoteVersion:" + mAssetVersionSystem.getRemoteVersion());
			// 需要设置自己的远端下载路径
			//mResourceManager.setDownloadURL(OBS_URL + getRemoteFolder(mAssetVersionSystem.getRemoteVersion()));
			logBase("[BOOT] LaunchSceneVersion goto LaunchSceneFileList");
			mGameSceneManager.getCurScene().changeProcedure<LaunchSceneFileList>();
		}
	}
}