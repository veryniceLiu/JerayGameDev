#if USE_OBFUZ
using Obfuz;
using Obfuz.EncryptionVM;
#endif
using System;
using System.Collections.Generic;
using UnityEngine;
using static FrameBaseHotFix;
using static FrameBaseDefine;
using static UnityUtility;
using static FrameUtility;
using static FrameBaseUtility;

// HotFix中顶层管理器的基类,负责热更的启动和框架组件的初始化,以及一些热更相关的全局操作
// T需要是子类自己,这样在父类中就可以创建子类的实例
#if USE_OBFUZ
[ObfuzIgnore]
#endif
public abstract class GameHotFixBase<T> where T : GameHotFixBase<T>
{
	protected static GameHotFixBase<T> mInstance;               // 在子类中创建
	protected List<FrameSystem> mFrameComponentInit = new();    // 存储框架组件,用于初始化,由于这里向GameFrameworkHotFix注册后,已经过了GameFrameworkHotFix集中调用init的时机,所以需要单独进行初始化操作
	protected Action mFinishCallback;                           // 存储的启动热更完成的回调
	protected bool mAutoCallFinish = true;                      // 是否允许在初始化以后自动调用start传递的callback参数,如果不自动调用,就需要手动调用,可以在派生类的构造中设置此变量
	public void start(Action callback)
	{
		log("[HOTFIX] GameHotFixBase.start begin");
		mFinishCallback = callback;
		GameFrameworkHotFix.startHotFix(() =>
		{
			log("[HOTFIX] GameHotFixBase.startHotFix callback begin");
			// 创建系统组件
			initFrameSystem();
			mGameFrameworkHotFix.sortList();
			mFrameComponentInit.Sort(FrameSystem.compareInit);
			log("[HOTFIX] GameHotFixBase.initFrameSystem done, count:" + mFrameComponentInit.Count);

			// 注册表格类型,单独将注册表格写到一个函数中,是因为其他的注册系统很可能会访问表格
			// 所以尽量先把表格加载完,再去注册其他的系统
			log("[HOTFIX] GameHotFixBase.registerAllTable begin");
			registerAllTable();
			log("[HOTFIX] GameHotFixBase.registerAllTable done");

#if USE_SQLITE
			log("[HOTFIX] GameHotFixBase.SQLite loadAllAsync begin");
			mSQLiteManager.loadAllAsync(() =>
			{
				log("[HOTFIX] GameHotFixBase.SQLite loadAllAsync callback");
#endif
				log("[HOTFIX] GameHotFixBase.Excel loadAllAsync begin");
				mExcelManager.loadAllAsync(() =>
				{
					log("[HOTFIX] GameHotFixBase.Excel loadAllAsync callback");
					// 表格加载完后才注册对象类型
					registerAll();
					log("[HOTFIX] GameHotFixBase.registerAll done");
					onAllLoaded();
				});
#if USE_SQLITE
			});
#endif
		});
	}
	public static void callbackFinish()
	{
		log("[HOTFIX] GameHotFixBase.callbackFinish");
		mInstance.mFinishCallback?.Invoke();
	}
	public static GameHotFixBase<T> createHotFixInstance()
	{
		mInstance = createInstance<GameHotFixBase<T>>(typeof(T));
		return mInstance;
	}
	//----------------------------------------------------------------------------------------------------------------------------------
	protected void onAllLoaded()
	{
		log("[HOTFIX] GameHotFixBase.onAllLoaded begin");
		if (isEditor())
		{
			log("[HOTFIX] GameHotFixBase.onAllLoaded checkAll begin");
			mExcelManager.checkAll();
#if USE_SQLITE
			mSQLiteManager.checkAll();
#endif
		}

		log("[HOTFIX] GameHotFixBase.onAllLoaded onPreInit begin");
		onPreInit();
		// 初始化所有系统组件
		log("[HOTFIX] GameHotFixBase.onAllLoaded frame init begin, count:" + mFrameComponentInit.Count);
		foreach (FrameSystem frame in mFrameComponentInit)
		{
			try
			{
				DateTime start = DateTime.Now;
				log("[HOTFIX] GameHotFixBase.onAllLoaded frame init begin:" + frame.getName());
				frame.init();
				log("[HOTFIX] GameHotFixBase.onAllLoaded frame init done:" + frame.getName());
				if (isDevOrEditor() && (int)(DateTime.Now - start).TotalMilliseconds > 1)
				{
					log(frame.getName() + "初始化消耗时间:" + (int)(DateTime.Now - start).TotalMilliseconds + "毫秒");
				}
			}
			catch (Exception e)
			{
				logError("init failed! :" + frame.getName() + ", info:" + e.Message + ", stack:" + e.StackTrace);
			}
		}
		log("[HOTFIX] GameHotFixBase.onAllLoaded frame lateInit begin, count:" + mFrameComponentInit.Count);
		foreach (FrameSystem frame in mFrameComponentInit)
		{
			try
			{
				DateTime start = DateTime.Now;
				log("[HOTFIX] GameHotFixBase.onAllLoaded frame lateInit begin:" + frame.getName());
				frame.lateInit();
				log("[HOTFIX] GameHotFixBase.onAllLoaded frame lateInit done:" + frame.getName());
				if (isDevOrEditor() && (int)(DateTime.Now - start).TotalMilliseconds > 1)
				{
					log(frame.getName() + " late初始化消耗时间:" + (int)(DateTime.Now - start).TotalMilliseconds + "毫秒");
				}
			}
			catch (Exception e)
			{
				logError("late init failed! :" + frame.getName() + ", info:" + e.Message + ", stack:" + e.StackTrace);
			}
		}
		log("[HOTFIX] GameHotFixBase.onAllLoaded onPostInit begin");
		onPostInit();
		mGameFrameworkHotFix.setAllInited(true);
		log("启动游戏耗时:" + (int)(DateTime.Now - mGameFrameworkHotFix.getStartTime()).TotalMilliseconds + "毫秒");
		if (mAutoCallFinish)
		{
			finishAndEnterScene();
		}
	}
	// 完成启动:触发finishCallback(销毁AOT框架)并进入主场景。
	// 当子类在构造中把mAutoCallFinish置为false时,需自行在合适的时机(如过渡界面加载完成回调)手动调用此方法,
	// 否则既不会销毁AOT也不会进入主场景。拆出此方法是为了让"销毁AOT"和"进入主场景"作为不可分割的整体一起延迟。
	protected void finishAndEnterScene()
	{
		log("[HOTFIX] GameHotFixBase.finishAndEnterScene finishCallback begin");
		mFinishCallback?.Invoke();
		log("[HOTFIX] GameHotFixBase.finishAndEnterScene finishCallback done");
		// 进入主场景
		log("[HOTFIX] GameHotFixBase.finishAndEnterScene enterScene begin:" + getStartGameSceneType());
		enterScene(getStartGameSceneType());
		log("[HOTFIX] GameHotFixBase.finishAndEnterScene enterScene done");
	}
	protected abstract void registerAll();
	protected abstract void registerAllTable();
	protected abstract void initFrameSystem();
	protected virtual void onPreInit() { }
	protected virtual void onPostInit() { }
	protected abstract Type getStartGameSceneType();
	protected void registeFrameSystem<T0>(Action<T0> callback) where T0 : FrameSystem, new()
	{
		mFrameComponentInit.Add(mGameFrameworkHotFix.registeFrameSystem(callback));
	}
	// [ObfuzIgnore]指示Obfuz不要混淆这个函数
	// 初始化EncryptionService后被混淆的代码才能正常运行，
	// 此函数通过反射进行调用,并且不能使用任何会被混淆的代码
#if USE_OBFUZ
	[ObfuzIgnore]
#endif
	protected static void preStart(Action callback)
	{
#if !USE_OBFUZ
		callback?.Invoke();
#else
		if (isEditor())
		{
			callback?.Invoke();
			return;
		}

		// 在这之前需要确保PersistentAssets中的密钥文件是最新的
		string filePath = F_PERSISTENT_ASSETS_PATH + DYNAMIC_SECRET_FILE;
		GameEntryBase.startCoroutine(openFileAsyncInternal(filePath, true, (byte[] bytes) =>
		{
			if (bytes == null || bytes.Length == 0)
			{
				throw new InvalidOperationException("热更动态密钥读取失败:" + filePath);
			}
#if USE_OBFUZ
			EncryptionService<DefaultDynamicEncryptionScope>.Encryptor = new GeneratedEncryptionVirtualMachine(bytes);
#endif
			try
			{
				callback?.Invoke();
			}
			catch (Exception e)
			{
				Debug.LogException(e);
			}
		}));
#endif
	}
}