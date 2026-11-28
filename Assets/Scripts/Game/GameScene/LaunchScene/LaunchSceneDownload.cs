using static FrameBaseUtility;

// 下载更新资源,部分代码可自己实现
public class LaunchSceneDownload : SceneProcedure
{
	protected GameDownload mInstance;
	public LaunchSceneDownload()
	{
		mInstance = new GameDownload();
		mInstance.setErrorCallback(onDownloadError);
		mInstance.setProgressCallback(onDownloadProgress);
	}
	public override void init()
	{
		logBase("[BOOT] LaunchSceneDownload.init begin");
		base.init();
		logBase("[BOOT] LaunchSceneDownload.init GameDownload.start begin");
		mInstance.start();
		logBase("[BOOT] LaunchSceneDownload.init GameDownload.start returned");
	}
	public override void exit()
	{
		base.exit();
		//mUIDownload?.close();
	}
	public override void willDestroy()
	{
		base.willDestroy();
		mInstance.willDestroy();
	}
	//------------------------------------------------------------------------------------------------------------------------------
	protected void retry(bool yes)
	{
		logBase("[BOOT] LaunchSceneDownload.retry, yes:" + yes);
		if (yes)
		{
			mInstance.start();
		}
		else
		{
			stopApplication();
		}
	}
	protected void onDownloadError(DOWNLOAD_ERROR tip)
	{
		logBase("[BOOT] LaunchSceneDownload.onDownloadError:" + tip);
		if (tip == DOWNLOAD_ERROR.NONE)
		{
			//mUIDownload.setDownloadInfo("");
		}
		else if (tip == DOWNLOAD_ERROR.DOWNLOAD_FAILED)
		{
			// 这里可选弹窗让用户选择是否重试
			//dialogYesNoResource("文件下载失败,是否重试?", retry);
		}
		else if (tip == DOWNLOAD_ERROR.NOT_IN_REMOTE_FILE_LIST)
		{
			// 这里可选弹窗让用户选择是否重试
			//dialogYesNoResource("已下载的文件不存在与远端文件列表,是否重试?", retry);
		}
		else if (tip == DOWNLOAD_ERROR.VERIFY_FAILED)
		{
			// 这里可选弹窗让用户选择是否重试
			//dialogYesNoResource("下载文件错误,是否重试?", retry);
		}
	}
	protected void onDownloadProgress(float progress, PROGRESS_TYPE type, string info, int bytesPerSecond, int downloadRemainSeconds)
	{
		logBase("[BOOT] LaunchSceneDownload.progress type:" + type + ", progress:" + progress + ", info:" + info);
		//mUIDownload.setProgress(progress);
		if (type == PROGRESS_TYPE.DELETE_FILE)
		{
			//mUIDownload.setDownloadInfo("正在删除无用文件");
		}
		else if (type == PROGRESS_TYPE.DOWNLOAD_RESOURCE)
		{
			//mUIDownload.setDownloadInfo("正在下载资源", false);
		}
		else if (type == PROGRESS_TYPE.FINISH)
		{
			logBase("[BOOT] LaunchSceneDownload progress FINISH, launch begin");
			//mUIDownload.setDownloadInfo("更新完毕,即将进入游戏...");
			launch();
			logBase("[BOOT] LaunchSceneDownload progress FINISH, launch returned");
		}
	}
	protected void onLaunchError()
	{
		logBase("[BOOT] LaunchSceneDownload.onLaunchError, retry launch begin");
		// 可选重试弹窗提示
		//dialogYesNoResource("资源加载失败,是否重试?", (bool yes) =>
		//{
		//	if (yes)
		//	{
		//		launch();
		//	}
		//	else
		//	{
		//		stopApplication();
		//	}
		//});
		launch();
	}
	protected void launch()
	{
		logBase("[BOOT] LaunchSceneDownload.launch HybridCLRSystem.launchHotFix begin");
		// 下载或者加载程序集
		HybridCLRSystem.launchHotFix(onLaunchError);
		logBase("[BOOT] LaunchSceneDownload.launch HybridCLRSystem.launchHotFix returned");
	}
}