using static FrameBaseDefine;
using static StringUtility;
using static FrameBase;
using static FrameBaseUtility;
using static FileUtility;
using static GameBase;

public class LaunchSceneFileList : SceneProcedure
{
	public string mRemoteListMD5;
	public override void init()
	{
		logBase("[BOOT] LaunchSceneFileList.init begin");
		base.init();
		mAssetVersionSystem.setRemoteDynamicDownloadList(null);
		mUIDemo?.setDownloadInfo("正在获取资源信息...");
		// 普通HTTP静态资源服没有OBS列举接口,直接下载FileList并计算MD5
		string fileListURL = LaunchSceneConfig.getVersionResourceURL(mAssetVersionSystem.getRemoteVersion()) + FILE_LIST;
		logBase("[BOOT] LaunchSceneFileList.request FileList MD5 begin:" + fileListURL);
		ResourceUtility.loadAssetsFromUrl(fileListURL, (byte[] fileListBytes) =>
		{
			string md5 = fileListBytes == null || fileListBytes.Length == 0 ? null : generateFileMD5(fileListBytes);
			logBase("[BOOT] LaunchSceneFileList.getFileMD5 callback, md5:" + md5);
			mRemoteListMD5 = md5;
			logBase("[BOOT] LaunchSceneFileList.startCheckFileList begin");
			mAssetVersionSystem.startCheckFileList(mRemoteListMD5, null, null, onSuccess, onFailed, checkNeedRequestRemoteFileList);
		});
	}
	//------------------------------------------------------------------------------------------------------------------------------
	protected void onSuccess()
	{
		logBase("[BOOT] LaunchSceneFileList.onSuccess, load DYNAMIC_DOWNLOAD_LIST begin");
		ResourceUtility.loadAssetsFromUrl(mResourceManager.getDownloadURL() + DYNAMIC_DOWNLOAD_LIST, bytes =>
		{
			logBase("[BOOT] LaunchSceneFileList.DYNAMIC_DOWNLOAD_LIST callback, bytes:" + (bytes == null ? 0 : bytes.Length));
			if (bytes == null || !DynamicDownloadConfig.tryParse(bytesToString(bytes), mAssetVersionSystem.getRemoteVersion(), out DynamicDownloadConfig config))
			{
				logErrorBase("动态下载列表获取失败，停止更新");
				return;
			}
			mAssetVersionSystem.setRemoteDynamicDownloadList(config.Directories);
			logBase("[BOOT] LaunchSceneFileList goto LaunchSceneDownload");
			mGameSceneManager.getCurScene().changeProcedure<LaunchSceneDownload>();
		});
	}
	protected void onFailed()
	{
		logBase("[BOOT] LaunchSceneFileList.onFailed, retry startCheckFileList");
		// 可选弹窗提示是否重试
		//dialogYesNoResource("最新文件列表获取失败,是否重试?", (bool ok) =>
		//{
		//	if (ok)
		//	{
		//		mAssetVersionSystem.startCheckFileList(mRemoteListMD5, null, null, onSuccess, onFailed, checkNeedRequestRemoteFileList);
		//	}
		//	else
		//	{
		//		stopApplication();
		//	}
		//});
		mAssetVersionSystem.startCheckFileList(mRemoteListMD5, null, null, onSuccess, onFailed, checkNeedRequestRemoteFileList);
	}
	// 对比本地和远端的文件列表,如果不一致,则将远端的文件列表下载到本地
	protected void checkNeedRequestRemoteFileList(StringCallback callback)
	{
		logBase("[BOOT] LaunchSceneFileList.checkNeedRequestRemoteFileList begin");
		string fileListPath = LaunchSceneConfig.getVersionResourceURL(mAssetVersionSystem.getRemoteVersion()) + FILE_LIST;
		logBase("[BOOT] LaunchSceneFileList.checkNeedRequestRemoteFileList request:" + fileListPath);
		ResourceUtility.loadAssetsFromUrl(fileListPath, (byte[] content) => {
			logBase("[BOOT] LaunchSceneFileList.checkNeedRequestRemoteFileList callback, contentLength:" + (content == null ? 0 : content.Length));
			callback?.Invoke(bytesToString(content));
		});
	}
}