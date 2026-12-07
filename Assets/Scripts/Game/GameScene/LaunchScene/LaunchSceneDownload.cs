using static FrameBaseUtility;
using static GameBase;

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
			mUIDemo?.setDownloadInfo("");
		}
		else if (tip == DOWNLOAD_ERROR.DOWNLOAD_FAILED)
		{
			mUIDemo?.setDownloadInfo("文件下载失败,正在重试...");
			// 这里可选弹窗让用户选择是否重试
			//dialogYesNoResource("文件下载失败,是否重试?", retry);
		}
		else if (tip == DOWNLOAD_ERROR.CONNECT_TIMEOUT)
		{
			// 连接长时间无响应,多次退避重试仍失败,通常是资源服不可达或并发连接耗尽
			logWarningBase("[BOOT] 下载连接超时,请检查资源服是否可达及其并发连接数配置");
			mUIDemo?.setDownloadInfo("连接资源服务器超时,正在重试...");
			//dialogYesNoResource("连接资源服务器超时,是否重试?", retry);
		}
		else if (tip == DOWNLOAD_ERROR.NOT_IN_REMOTE_FILE_LIST)
		{
			mUIDemo?.setDownloadInfo("资源列表校验失败,正在重试...");
			// 这里可选弹窗让用户选择是否重试
			//dialogYesNoResource("已下载的文件不存在与远端文件列表,是否重试?", retry);
		}
		else if (tip == DOWNLOAD_ERROR.VERIFY_FAILED)
		{
			mUIDemo?.setDownloadInfo("文件校验失败,正在重试...");
			// 这里可选弹窗让用户选择是否重试
			//dialogYesNoResource("下载文件错误,是否重试?", retry);
		}
	}
	protected void onDownloadProgress(float progress, PROGRESS_TYPE type, string info, int bytesPerSecond, int downloadRemainSeconds)
	{
		logBase("[BOOT] LaunchSceneDownload.progress type:" + type + ", progress:" + progress + ", info:" + info);
		// 薄壳进度条:切换阶段(非下载中)时归零,下载中保留当前进度
		mUIDemo?.setProgress(progress);
		if (type == PROGRESS_TYPE.CHECKING_UPDATE)
		{
			mUIDemo?.setDownloadInfo("正在检查更新...");
		}
		else if (type == PROGRESS_TYPE.DELETE_FILE)
		{
			mUIDemo?.setDownloadInfo("正在删除无用文件");
			mUIDemo?.setProgress(0.0f);
		}
		else if (type == PROGRESS_TYPE.DOWNLOAD_RESOURCE)
		{
			int percent = (int)(progress * 100.0f);
			string speed = formatSpeed(bytesPerSecond);
			string tip = "正在下载资源 " + percent + "%";
			if (!string.IsNullOrEmpty(speed))
			{
				tip += "  " + speed;
			}
			if (downloadRemainSeconds > 0)
			{
				tip += "  剩余" + downloadRemainSeconds + "秒";
			}
			mUIDemo?.setDownloadInfo(tip, false);
		}
		else if (type == PROGRESS_TYPE.FINISH)
		{
			logBase("[BOOT] LaunchSceneDownload progress FINISH, launch begin");
			mUIDemo?.setDownloadInfo("更新完毕,即将进入游戏...");
			mUIDemo?.setProgress(1.0f);
			launch();
			logBase("[BOOT] LaunchSceneDownload progress FINISH, launch returned");
		}
	}
	// 将字节/秒格式化为可读速度,保留整数避免依赖额外命名空间
	protected string formatSpeed(int bytesPerSecond)
	{
		if (bytesPerSecond <= 0)
		{
			return "";
		}
		if (bytesPerSecond >= 1024 * 1024)
		{
			return (bytesPerSecond / (1024 * 1024)) + "MB/s";
		}
		return (bytesPerSecond / 1024) + "KB/s";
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