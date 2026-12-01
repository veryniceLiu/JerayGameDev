using static FrameBaseUtility;

// 启动更新阶段的资源服配置
public static class LaunchSceneConfig
{
	// 资源服根地址,改成自己的HTTP静态资源服地址,必须以http://或https://开头
	// 例如:http://127.0.0.1:8080/
	public const string RESOURCE_SERVER_URL = "http://127.0.0.1:200/";
	//------------------------------------------------------------------------------------------------------------------------------
	public static string getServerURL()
	{
		return RESOURCE_SERVER_URL.TrimEnd('/', '\\') + "/";
	}
	// 与编辑器PlatformBase.getRemotePathInEditor保持一致
	// 资源服目录规则:<资源服根>/<GameName>/Assets_[Test_]<Platform>/<Version>/
	public static string getRemoteFolder(string version)
	{
		string folder = FrameSettings.getGameName() + "/Assets_";
		if (isTestClient())
		{
			folder += "Test_";
		}
		string platformName = getPlatformName();
		if (!string.IsNullOrEmpty(platformName))
		{
			folder += platformName + "/";
		}
		if (!string.IsNullOrEmpty(version))
		{
			folder += version + "/";
		}
		return folder;
	}
	// Version文件在远端根目录,不在具体版本目录内
	public static string getVersionURL()
	{
		return getServerURL() + getRemoteFolder(null) + FrameBaseDefine.VERSION;
	}
	// 具体版本资源目录,FileList、DynamicDownloadList.json、unity3d、dll.bytes都在这个目录下
	public static string getVersionResourceURL(string version)
	{
		return getServerURL() + getRemoteFolder(version);
	}
}
