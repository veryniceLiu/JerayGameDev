using System;
using System.Collections;
using System.Reflection;
using System.Collections.Generic;
#if USE_HYBRID_CLR
using HybridCLR;
#endif
using static FileUtility;
using static FrameBaseDefine;
using static StringUtility;
using static UnityUtility;
using static FrameBaseUtility;
using static FrameBase;

// HybridCLR系统,用于启动HybridCLR热更
public class HybridCLRSystem
{
	protected static bool mHotFixLaunching;
	protected static bool mHotFixLaunched;
	// 项目可在解密后解码压缩传输格式；未设置时使用原始 DLL。
	public static Func<byte[], byte[]> mDecodeHotFixAssembly;
	public static void launchHotFix(Action errorCallback = null)
	{
		logBase("[BOOT] HybridCLRSystem.launchHotFix begin");
		if (mHotFixLaunched)
		{
			logErrorBase("已经启动了热更逻辑,无法再次启动");
			return;
		}
		if (mHotFixLaunching)
		{
			logErrorBase("热更逻辑正在启动中,无法重复启动");
			return;
		}
		mHotFixLaunching = true;

		// 启动之前需要确认拷贝一下混淆密钥
		logBase("[BOOT] HybridCLRSystem.launchHotFix call preLaunch begin");
		preLaunch(() =>
		{
			logBase("[BOOT] HybridCLRSystem.preLaunch callback begin");
			try
			{
				// 存储所有需要跨域的参数
				backupFrameParam();
				logBase("[BOOT] HybridCLRSystem.backupFrameParam done");
				// 启动热更系统
				if (isEditor() || !isUseHybridCLR())
				{
					logBase("[BOOT] HybridCLRSystem.launchEditor begin");
					launchEditor(errorCallback);
				}
				else
				{
					logBase("[BOOT] HybridCLRSystem.launchRuntime begin");
					launchRuntime(errorCallback);
				}
			}
			catch (Exception e)
			{
				logExceptionBase(e);
				notifyLaunchFailed(errorCallback);
			}
		}, errorCallback);
		logBase("[BOOT] HybridCLRSystem.launchHotFix call preLaunch returned");
	}
	//------------------------------------------------------------------------------------------------------------------------------
	protected static void preLaunch(Action callback, Action errorCallback)
	{
		logBase("[BOOT] HybridCLRSystem.preLaunch begin");
#if !USE_OBFUZ
		logBase("[BOOT] HybridCLRSystem.preLaunch no obfuz, direct callback");
		callback?.Invoke();
		return;
#else
		if (isEditor())
		{
			callback?.Invoke();
			return;
		}
		if (!isEnableHotFix())
		{
			copyFileAsync(F_ASSET_BUNDLE_PATH + DYNAMIC_SECRET_FILE, F_PERSISTENT_ASSETS_PATH + DYNAMIC_SECRET_FILE, callback);
			return;
		}
		// 更新流程可能已提交新版本号,不能用版本相同判断缓存密钥仍与程序集匹配。
		// 密钥与DLL使用相同的资源选择策略,并校验实际文件内容。
		string sourcePath = availableReadPath(DYNAMIC_SECRET_FILE);
		string persistentPath = F_PERSISTENT_ASSETS_PATH + DYNAMIC_SECRET_FILE;
		GameFileInfo sourceInfo = sourcePath == persistentPath ?
			mAssetVersionSystem.getPersistentAssetsFile().get(DYNAMIC_SECRET_FILE) :
			mAssetVersionSystem.getStreamingAssetsFile().get(DYNAMIC_SECRET_FILE);
		if (sourcePath.isEmpty() || sourceInfo == null)
		{
			logErrorBase("找不到当前资源版本的混淆密钥:" + DYNAMIC_SECRET_FILE);
			notifyLaunchFailed(errorCallback);
			return;
		}
		byte[] persistentBytes = openFileSync(persistentPath, false);
		if (persistentBytes != null && 
			persistentBytes.LongLength == sourceInfo.mFileSize &&
			generateFileMD5(persistentBytes) == sourceInfo.mMD5)
		{
			logBase("热更启动:混淆密钥校验通过");
			callback?.Invoke();
			return;
		}
		if (sourcePath == persistentPath)
		{
			logErrorBase("当前资源版本的缓存混淆密钥校验失败:" + DYNAMIC_SECRET_FILE);
			notifyLaunchFailed(errorCallback);
			return;
		}
		copyFileAsync(sourcePath, persistentPath, () =>
		{
			try
			{
				// copyFileAsync没有返回拷贝结果,所以回调后必须重新读取目标文件确认拷贝确实成功.
				byte[] copiedBytes = openFileSync(F_PERSISTENT_ASSETS_PATH + DYNAMIC_SECRET_FILE, false);
				if (copiedBytes == null || 
					copiedBytes.LongLength != sourceInfo.mFileSize ||
					!string.Equals(generateFileMD5(copiedBytes), sourceInfo.mMD5, StringComparison.OrdinalIgnoreCase))
				{
					logErrorBase("混淆密钥文件拷贝后校验失败:" + DYNAMIC_SECRET_FILE);
					notifyLaunchFailed(errorCallback);
					return;
				}

				var persistAssetsFiles = mAssetVersionSystem.getPersistentAssetsFile();
				GameFileInfo persistInfo = persistAssetsFiles.get(DYNAMIC_SECRET_FILE);
				if (persistInfo == null)
				{
					persistInfo = new();
					persistAssetsFiles.add(DYNAMIC_SECRET_FILE, persistInfo);
				}
				persistInfo.mFileName = sourceInfo.mFileName;
				persistInfo.mFileSize = sourceInfo.mFileSize;
				persistInfo.mMD5 = sourceInfo.mMD5;
				// 拷贝完并校验通过以后才更新FileList
				if (!writeFileList(F_PERSISTENT_ASSETS_PATH, mAssetVersionSystem.generatePersistentAssetFileList()))
				{
					logErrorBase("混淆密钥文件列表写入失败");
					notifyLaunchFailed(errorCallback);
					return;
				}
				logBase("热更启动:混淆密钥同步并校验完成");
				callback?.Invoke();
			}
			catch (Exception e)
			{
				logExceptionBase(e);
				notifyLaunchFailed(errorCallback);
			}
		});
#endif
	}
	protected static void backupFrameParam()
	{
		FrameCrossParam.mLocalizationName = ResLocalizationText.mCurLanguage;
		FrameCrossParam.mDownloadURL = mResourceManager.getDownloadURL();
		FrameCrossParam.mStreamingAssetsVersion = mAssetVersionSystem.getStreamingAssetsVersion();
		FrameCrossParam.mPersistentDataVersion = mAssetVersionSystem.getPersistentDataVersion();
		FrameCrossParam.mRemoteVersion = mAssetVersionSystem.getRemoteVersion();
		FrameCrossParam.mStreamingAssetsFileList.setRange(mAssetVersionSystem.getStreamingAssetsFile());
		FrameCrossParam.mPersistentAssetsFileList.setRange(mAssetVersionSystem.getPersistentAssetsFile());
		FrameCrossParam.mRemoteAssetsFileList.setRange(mAssetVersionSystem.getRemoteAssetsFile());
		FrameCrossParam.mTotalDownloadedFiles.setRange(mAssetVersionSystem.getTotalDownloadedFiles());
		FrameCrossParam.mTotalDownloadByteCount = mAssetVersionSystem.getTotalDownloadedByteCount();
		FrameCrossParam.mAssetReadPath = mAssetVersionSystem.getAssetReadPath();
	}
	// 执行AOT补充元数据
	protected static void loadMetaDataForAOT(Action callback, Action errorCallback)
	{
		logBase("[BOOT] HybridCLRSystem.loadMetaDataForAOT begin");
#if USE_HYBRID_CLR
		Dictionary<string, byte[]> files = new();
		List<string> fileNames = new();
		foreach (string name in AOTGenericReferences.PatchedAOTAssemblyList)
		{
			logBase("[BOOT] HybridCLRSystem.loadMetaDataForAOT request file:" + name + ".bytes");
			fileNames.Add(name + ".bytes");
		}
		loadRuntimeFiles(fileNames, files, () =>
		{
			logBase("[BOOT] HybridCLRSystem.loadMetaDataForAOT loadRuntimeFiles callback begin");
			try
			{
				foreach (string name in AOTGenericReferences.PatchedAOTAssemblyList)
				{
					logBase("[BOOT] HybridCLRSystem.loadMetaDataForAOT patch begin:" + name);
					LoadImageErrorCode err = RuntimeApi.LoadMetadataForAOTAssembly(files.get(name + ".bytes"), HomologousImageMode.SuperSet);
					if (err != LoadImageErrorCode.OK)
					{
						logErrorBase("LoadMetadataForAOTAssembly失败:" + name + ", " + err);
						notifyLaunchFailed(errorCallback);
						return;
					}
					logBase("[BOOT] HybridCLRSystem.loadMetaDataForAOT patch done:" + name);
				}
				logBase("[BOOT] HybridCLRSystem.loadMetaDataForAOT end");
				callback?.Invoke();
			}
			catch (Exception e)
			{
				logExceptionBase(e);
				notifyLaunchFailed(errorCallback);
			}
		}, errorCallback);
#else
		logBase("[BOOT] HybridCLRSystem.loadMetaDataForAOT no USE_HYBRID_CLR, direct callback");
		callback?.Invoke();
#endif
	}
	protected static void launchRuntime(Action errorCallback)
	{
		logBase("[BOOT] HybridCLRSystem.launchRuntime begin");
		loadMetaDataForAOT(() =>
		{
			logBase("[BOOT] HybridCLRSystem.launchRuntime loadMetaDataForAOT callback begin");
			Dictionary<string, byte[]> files = new();
			List<string> fileNames = new();
			foreach (string name in FrameSettings.getHotFixList())
			{
				logBase("[BOOT] HybridCLRSystem.launchRuntime request hotfix file:" + name + ".dll.bytes");
				fileNames.Add(name + ".dll.bytes");
			}
			logBase("[BOOT] HybridCLRSystem.launchRuntime loadRuntimeFiles begin, count:" + fileNames.Count);
			loadRuntimeFiles(fileNames, files, () =>
			{
				logBase("[BOOT] HybridCLRSystem.launchRuntime loadRuntimeFiles callback begin");
				try
				{
					Assembly hotfix = null;
					foreach (var item in files)
					{
						logBase("[BOOT] HybridCLRSystem.launchRuntime decrypt and Assembly.Load begin:" + item.Key);
						byte[] assemblyBytes = decryptAES(item.Value, FrameSettings.getAESKey(), FrameSettings.getAESIV());
						Assembly assembly = Assembly.Load(mDecodeHotFixAssembly != null ? mDecodeHotFixAssembly(assemblyBytes) : assemblyBytes);
						logBase("[BOOT] HybridCLRSystem.launchRuntime Assembly.Load done:" + item.Key + ", assembly:" + assembly.FullName);
						if (item.Key == "HotFix.dll.bytes")
						{
							logBase("[BOOT] HybridCLRSystem.launchRuntime found HotFix assembly");
							hotfix = assembly;
						}
					}
					logBase("[BOOT] HybridCLRSystem.launchRuntime hotfix assembly:" + (hotfix == null ? "null" : hotfix.FullName));
					logBase("[BOOT] HybridCLRSystem.launchRuntime launchInternal begin");
					launchInternal(hotfix, errorCallback);
				}
				catch (Exception e)
				{
					logExceptionBase(e);
					notifyLaunchFailed(errorCallback);
				}
			}, errorCallback);
		}, errorCallback);
	}
	protected static void loadRuntimeFiles(List<string> fileNames, Dictionary<string, byte[]> files, Action callback, Action errorCallback)
	{
		logBase("[BOOT] HybridCLRSystem.loadRuntimeFiles begin, count:" + fileNames.Count);
		if (isWebGL() && !isEditor() && !isByteDance() && !isWeiXin() && !isOppo() && !isVivo())
		{
			logBase("[BOOT] HybridCLRSystem.loadRuntimeFiles webgl async branch");
			GameEntryBase.startCoroutine(loadRuntimeFilesWebGL(fileNames, files, callback, errorCallback));
			return;
		}
		try
		{
			foreach (string name in fileNames)
			{
				logBase("[BOOT] HybridCLRSystem.loadRuntimeFiles openFileSync begin:" + name);
				byte[] bytes = openFileSync(availableReadPath(name), true);
				if (bytes == null)
				{
					logErrorBase("读取热更文件失败:" + name);
					notifyLaunchFailed(errorCallback);
					return;
				}
				files.add(name, bytes);
				logBase("[BOOT] HybridCLRSystem.loadRuntimeFiles openFileSync done:" + name + ", bytes:" + bytes.Length);
			}
			logBase("[BOOT] HybridCLRSystem.loadRuntimeFiles end");
			callback?.Invoke();
		}
		catch (Exception e)
		{
			logExceptionBase(e);
			notifyLaunchFailed(errorCallback);
		}
	}
	protected static IEnumerator loadRuntimeFilesWebGL(List<string> fileNames, Dictionary<string, byte[]> files, Action callback, Action errorCallback)
	{
		foreach (string name in fileNames)
		{
			byte[] bytes = null;
			yield return openFileAsyncInternal(availableReadPath(name), true, (byte[] data) => { bytes = data; });
			if (bytes == null)
			{
				logErrorBase("读取热更文件失败:" + name);
				notifyLaunchFailed(errorCallback);
				yield break;
			}
			files.add(name, bytes);
		}
		callback?.Invoke();
	}
	protected static void launchEditor(Action errorCallback)
	{
		logBase("[BOOT] HybridCLRSystem.launchEditor begin");
		try
		{
			Assembly hotFixAssembly = null;
			foreach (Assembly item in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (item.GetName().Name == "HotFix")
				{
					hotFixAssembly = item;
					break;
				}
			}
			if (hotFixAssembly == null)
			{
				logErrorBase("编辑器中找不到HotFix程序集");
				notifyLaunchFailed(errorCallback);
				return;
			}
			logBase("[BOOT] HybridCLRSystem.launchEditor found assembly:" + hotFixAssembly.FullName);
			launchInternal(hotFixAssembly, errorCallback);
		}
		catch (Exception e)
		{
			logExceptionBase(e);
			notifyLaunchFailed(errorCallback);
		}
	}
	protected static void launchInternal(Assembly hotFixAssembly, Action errorCallback)
	{
		logBase("[BOOT] HybridCLRSystem.launchInternal begin:" + (hotFixAssembly == null ? "null" : hotFixAssembly.FullName));
		if (hotFixAssembly == null)
		{
			logErrorBase("加载热更程序集失败:" + "HotFix");
			notifyLaunchFailed(errorCallback);
			return;
		}
		Type type = hotFixAssembly.GetType("GameHotFix");
		if (type == null)
		{
			logErrorBase("在热更程序集中找不到GameHotFix类");
			notifyLaunchFailed(errorCallback);
			return;
		}
		logBase("[BOOT] HybridCLRSystem.launchInternal found GameHotFix:" + type.FullName);
		if (type.BaseType?.Name != "GameHotFixBase`1")
		{
			logErrorBase("GameHotFix类需要继承自GameHotFixBase");
			notifyLaunchFailed(errorCallback);
			return;
		}
		Action preStartCallback = () =>
		{
			logBase("[BOOT] HybridCLRSystem.launchInternal preStart callback begin");
			try
			{
				// 由于createHotFixInstance是在基类中的,而查找静态函数是不会自动去基类中查找的,所以这里需要手动去基类中查找
				MethodInfo methodCreate = type.BaseType.GetMethod("createHotFixInstance");
				if (methodCreate == null)
				{
					logErrorBase("在GameHotFix类中找不到静态函数createHotFixInstance");
					notifyLaunchFailed(errorCallback);
					return;
				}
				// 查找start函数,会自动从基类中查找
				MethodInfo methodStart = type.GetMethod("start");
				if (methodStart == null)
				{
					logErrorBase("在GameHotFix类中找不到函数start");
					notifyLaunchFailed(errorCallback);
					return;
				}
				// 执行热更的启动函数
				Action callback = () =>
				{
					logBase("[BOOT] HybridCLRSystem.launchInternal hotfix init callback begin");
					logBase("热更初始化完毕");
					// 到这里才表示热更真正启动成功
					mHotFixLaunching = false;
					mHotFixLaunched = true;
					// 热更初始化完毕后将非热更层加载的所有资源都清除,这样避免中间的黑屏
					logBase("[BOOT] HybridCLRSystem.launchInternal destroy AOT framework begin");
					GameEntryBase.getInstance().getFrameworkAOT().destroy();
					GameEntryBase.getInstance().setFrameworkAOT(null);
					logBase("[BOOT] HybridCLRSystem.launchInternal destroy AOT framework done");
				};
				// 使用createHotFixInstance创建一个HotFix的实例,然后调用此实例的start函数
				logBase("[BOOT] HybridCLRSystem.launchInternal createHotFixInstance begin");
				object hotFixInstance = methodCreate.Invoke(null, null);
				if (hotFixInstance == null)
				{
					logErrorBase("createHotFixInstance创建热更实例失败");
					notifyLaunchFailed(errorCallback);
					return;
				}
				logBase("[BOOT] HybridCLRSystem.launchInternal createHotFixInstance done");
				logBase("[BOOT] HybridCLRSystem.launchInternal GameHotFix.start begin");
				methodStart.Invoke(hotFixInstance, new object[1] { callback });
				logBase("[BOOT] HybridCLRSystem.launchInternal GameHotFix.start invoke returned");
			}
			catch (Exception e)
			{
				logExceptionBase(e);
				notifyLaunchFailed(errorCallback);
			}
		};
		try
		{
			logBase("[BOOT] HybridCLRSystem.launchInternal find preStart begin");
			MethodInfo methodPreStart = getMethodRecursive(type, "preStart", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (methodPreStart == null)
			{
				logErrorBase("在GameHotFix类或者父类中找不到静态函数preStart");
				notifyLaunchFailed(errorCallback);
				return;
			}
			logBase("[BOOT] HybridCLRSystem.launchInternal preStart invoke begin");
			methodPreStart.Invoke(null, new object[1] { preStartCallback });
			logBase("[BOOT] HybridCLRSystem.launchInternal preStart invoke returned");
		}
		catch (Exception e)
		{
			logExceptionBase(e);
			notifyLaunchFailed(errorCallback);
		}
	}
	protected static void notifyLaunchFailed(Action errorCallback)
	{
		logBase("[BOOT] HybridCLRSystem.notifyLaunchFailed");
		// 同一轮启动可能存在多个后续回调,失败以后只允许通知一次
		if (!mHotFixLaunching)
		{
			return;
		}
		mHotFixLaunching = false;
		mHotFixLaunched = false;
		errorCallback?.Invoke();
	}
}
