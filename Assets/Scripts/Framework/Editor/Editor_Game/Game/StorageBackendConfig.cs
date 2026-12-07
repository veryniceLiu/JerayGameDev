// 对象存储后端类型,用于"宏 + 平台"两级选择
public enum STORAGE_BACKEND : byte
{
	LOCAL_FOLDER,   // 本地文件夹(映射到本地静态资源服)
	OBS,            // 华为云OBS
	QI_NIU_YUN,     // 七牛云
}

// 对象存储后端的连接参数集中配置。
// PlatformInfo 在选择后端时从这里读取参数,每个后端各取自己需要的字段。
// 实际发布时请填入自己的密钥;本地调试默认使用 LocalFolderStorageSystem 的默认值。
public static class StorageBackendConfig
{
	// 华为云OBS:ObsSystem.init(url, bucket, accessKey, secureKey)
	public const string OBS_URL = "";
	public const string OBS_BUCKET_NAME = "";
	public const string OBS_ACCESS_KEY = "";
	public const string OBS_SECURE_KEY = "";

	// 七牛云:QiNiuYunSystem.init(url, bucket, accessKey, secureKey)
	public const string QI_NIU_URL = "";
	public const string QI_NIU_BUCKET = "";
	public const string QI_NIU_ACCESS_KEY = "";
	public const string QI_NIU_SECURE_KEY = "";

	// 本地文件夹:LocalFolderStorageSystem.init(url, localRoot, accessKey, secureKey)
	// 传空串时 LocalFolderStorageSystem 内部会使用自己的 DEFAULT_ 常量
	public const string LOCAL_URL = "";
	public const string LOCAL_ROOT = "";
}
