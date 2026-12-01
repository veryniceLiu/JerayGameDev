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
		string versionURL = LaunchSceneConfig.getVersionURL();
		logBase("[BOOT] LaunchSceneVersion request version:" + versionURL);
		ResourceUtility.loadAssetsFromUrl(versionURL, (byte[] versionBytes) =>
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
			// 设置具体版本的资源下载地址,后续FileList、DLL、AssetBundle都从这个地址下载
			string downloadURL = LaunchSceneConfig.getVersionResourceURL(mAssetVersionSystem.getRemoteVersion());
			mResourceManager.setDownloadURL(downloadURL);
			logBase("[BOOT] LaunchSceneVersion download URL:" + downloadURL);
			logBase("[BOOT] LaunchSceneVersion goto LaunchSceneFileList");
			mGameSceneManager.getCurScene().changeProcedure<LaunchSceneFileList>();
		}
	}
}