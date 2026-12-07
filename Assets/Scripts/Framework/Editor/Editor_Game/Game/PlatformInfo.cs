using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static EditorCommonUtility;
using static FrameBaseUtility;
using static GameEditorDefine;
using static FrameMacro;

// 游戏上架渠道,用于给添加后缀名,以及注入宏,来执行不同的sdk逻辑
public enum GAME_CHANNEL : byte
{
	NONE,
	TAP_TAP,			// TapTap平台,仅做示例
}

// 这个类负责实现生成一些名字,宏定义,创建当前平台实例等功能
public abstract class PlatformInfo : PlatformBase
{

	public static Dictionary<GAME_CHANNEL, string> GAME_CHANNEL_NAME_LIST = new()
	{
		{ GAME_CHANNEL.TAP_TAP, "_TapTap"},
		{ GAME_CHANNEL.NONE, ""},
	};
	public GAME_CHANNEL mGameChannel;                   // 上架渠道
	public PlatformInfo()
	{
		// 对象存储后端的初始化延迟到 create() 中,由 initObjectStorageSystem() 按"宏 + 平台"两级规则决定。
		// 原因:各平台会覆写 getDefaultStorageBackend(),构造函数阶段调用虚方法不安全。
	}

	// 该平台默认使用的对象存储后端,各平台子类覆写此方法实现"每个平台各自的上传逻辑"。
	// 若编译期定义了存储后端宏,则以宏为准覆盖此默认值。
	protected virtual STORAGE_BACKEND getDefaultStorageBackend() { return STORAGE_BACKEND.LOCAL_FOLDER; }

	// 按"宏优先,平台默认兜底"的规则解析最终后端:
	// 1) 定义了 USE_QI_NIU_YUN / USE_OBS / USE_LOCAL_STORAGE 任一宏 -> 全局强制使用该后端
	// 2) 未定义任何后端宏 -> 使用当前平台 getDefaultStorageBackend() 返回的后端
	protected STORAGE_BACKEND resolveStorageBackend()
	{
#if USE_QI_NIU_YUN
		return STORAGE_BACKEND.QI_NIU_YUN;
#elif USE_OBS
		return STORAGE_BACKEND.OBS;
#elif USE_LOCAL_STORAGE
		return STORAGE_BACKEND.LOCAL_FOLDER;
#else
		return getDefaultStorageBackend();
#endif
	}

	// 根据后端类型创建并初始化对应的 IObjectStorageSystem 实现,每种后端各走各自的初始化逻辑。
	// 放在 Editor_Game 程序集:这里能同时引用 Editor_Game 的 LocalFolderStorageSystem 与 Frame_HotFix 的云存储实现。
	protected IObjectStorageSystem createObjectStorageSystem(STORAGE_BACKEND backend)
	{
		// 云后端缺少密钥时自动降级为本地文件夹,避免未配置参数的平台直接上传失败
		if (backend == STORAGE_BACKEND.OBS && string.IsNullOrEmpty(StorageBackendConfig.OBS_ACCESS_KEY))
		{
			Debug.LogWarning("华为云OBS密钥未配置,自动降级为本地文件夹后端");
			backend = STORAGE_BACKEND.LOCAL_FOLDER;
		}
		else if (backend == STORAGE_BACKEND.QI_NIU_YUN && string.IsNullOrEmpty(StorageBackendConfig.QI_NIU_ACCESS_KEY))
		{
			Debug.LogWarning("七牛云密钥未配置,自动降级为本地文件夹后端");
			backend = STORAGE_BACKEND.LOCAL_FOLDER;
		}
		switch (backend)
		{
			case STORAGE_BACKEND.OBS:
			{
				mObjectStorageSystem = ObsSystem.get();
				mObjectStorageSystem.init(StorageBackendConfig.OBS_URL, StorageBackendConfig.OBS_BUCKET_NAME,
					StorageBackendConfig.OBS_ACCESS_KEY, StorageBackendConfig.OBS_SECURE_KEY);
				Debug.Log("对象存储后端:华为云OBS");
				break;
			}
			case STORAGE_BACKEND.QI_NIU_YUN:
			{
#if USE_QI_NIU_YUN
				mObjectStorageSystem = QiNiuYunSystem.get();
				mObjectStorageSystem.init(StorageBackendConfig.QI_NIU_URL, StorageBackendConfig.QI_NIU_BUCKET,
					StorageBackendConfig.QI_NIU_ACCESS_KEY, StorageBackendConfig.QI_NIU_SECURE_KEY);
				Debug.Log("对象存储后端:七牛云");
#else
				// 未启用USE_QI_NIU_YUN宏时QiNiuYunSystem不参与编译,此处仅作为兜底,正常不会进入
				Debug.LogError("选择了七牛云后端但未定义USE_QI_NIU_YUN宏,请检查后端宏配置");
				mObjectStorageSystem = null;
#endif
				break;
			}
			case STORAGE_BACKEND.LOCAL_FOLDER:
			default:
			{
				mObjectStorageSystem = LocalFolderStorageSystem.get();
				// 传空串时 LocalFolderStorageSystem 内部回退到 DEFAULT_SERVER_URL / DEFAULT_LOCAL_ROOT
				mObjectStorageSystem.init(StorageBackendConfig.LOCAL_URL, StorageBackendConfig.LOCAL_ROOT, "", "");
				Debug.Log("对象存储后端:本地文件夹(" + LocalFolderStorageSystem.DEFAULT_SERVER_URL + ")");
				break;
			}
		}
		return mObjectStorageSystem;
	}

	// 创建实例后立即调用,完成对象存储后端的初始化
	public void initObjectStorageSystem()
	{
		createObjectStorageSystem(resolveStorageBackend());
	}
	public static PlatformInfo create()
	{
		BuildTarget target = getBuildTarget();
		PlatformInfo info = null;
		if (target == BuildTarget.Android)
		{
			info = new PlatformAndroid();
		}
		else if (target == BuildTarget.iOS)
		{
			info = new PlatformIOS();
		}
		else if (target == BuildTarget.StandaloneWindows64 || target == BuildTarget.StandaloneWindows)
		{
			info = new PlatformWindows();
		}
		else if (target == BuildTarget.StandaloneOSX)
		{
			info = new PlatformMacOS();
		}
		else if (target == BuildTarget.WebGL)
		{
			info = new PlatformWebGL();
		}
		else
		{
			Debug.LogError("不支持的平台");
		}
		// 平台实例构造完成后初始化对象存储后端:先按宏覆盖,再取平台默认值
		info?.initObjectStorageSystem();
		return info;
	}
	public override void generateFolderPreName()
	{
		string folderPreName = GAME_NAME;
		if (mTestClient)
		{
			folderPreName += "_Test";
		}
		if (mEnableHotFix)
		{
			// 启用热更时,只有测试版才会添加HotFix,这是为了保证正式版的文件名是简洁的
			if (mTestClient)
			{
				folderPreName += "_HotFix";
			}
		}
		else
		{
			folderPreName += "_NoHotFix";
		}
		// 仅安卓平台才会在安装包的名字上面添加游戏渠道的后缀
		if (isAndroid())
		{
			folderPreName += GAME_CHANNEL_NAME_LIST.get(mGameChannel);
		}
		mFolderPreName = folderPreName;
	}
	public override string getDefaultPlatformDefine()
	{
		return USE_HYBRID_CLR + ";" + USE_URP;
		//return USE_HYBRID_CLR + ";" + USE_OBFUZ + ";" + PROJECT_2D + ";" + USE_URP + ";" + USE_SQLITE + ";" + USE_QI_NIU_YUN;
	}
	//------------------------------------------------------------------------------------------------------------------------------
	protected override string getBuildTimePlatformDefineInternal()
	{
		string platformDefine = "";
		// 添加宏定义
		// 安卓平台下根据要上架的不同平台添加对应的宏
		if (isAndroid())
		{
			if (mGameChannel == GAME_CHANNEL.TAP_TAP)
			{
				platformDefine += ";TAP_TAP";
			}
		}
		return platformDefine;
	}
}