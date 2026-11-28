using static FrameBaseDefine;
using static StringUtility;
using static FrameBase;
using static FrameBaseUtility;

public class LaunchSceneFileList : SceneProcedure
{
	public string mRemoteListMD5;
	public override void init()
	{
		logBase("[BOOT] LaunchSceneFileList.init begin");
		base.init();
		mAssetVersionSystem.setRemoteDynamicDownloadList(null);
		//mUIDownload.setDownloadInfo("正在获取资源信息...");
		// 这里需要自己构造一个远端路径和url
		logBase("[BOOT] LaunchSceneFileList.init ObsSystem.getFileMD5 begin");
		ObsSystem.getFileMD5(/*OBS_URL*/"", /*getRemoteFolder(mAssetVersionSystem.getRemoteVersion()) +*/ FILE_LIST, (string md5)=>
		{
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
		// 这里需要自己构造一个远端路径
		string fileListPath = /*OBS_URL + getRemoteFolder(mAssetVersionSystem.getRemoteVersion()) +*/ FILE_LIST;
		ResourceUtility.loadAssetsFromUrl(fileListPath, (byte[] content) => {
			logBase("[BOOT] LaunchSceneFileList.checkNeedRequestRemoteFileList callback, contentLength:" + (content == null ? 0 : content.Length));
			callback?.Invoke(bytesToString(content));
		});
	}
}