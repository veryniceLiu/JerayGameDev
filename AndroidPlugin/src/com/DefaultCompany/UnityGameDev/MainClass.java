package com.DefaultCompany.UnityGameDev;

import android.app.Activity;
import android.app.Application;
import android.content.Context;
import android.os.BatteryManager;
import android.util.Log;

/**
 * Android 主类,对应 C# 侧 AndroidMainClass.cs。
 * C# 在 GameFramework.init 中通过 AndroidMainClass.initJava(包名 + ".MainClass")
 * 拿到本类引用,再调用以下静态方法。
 */
public class MainClass
{
	private static final String TAG = "MainClass";
	private static Activity mActivity;          // UnityPlayerActivity
	private static Application mApplication;    // Application

	/** 游戏启动时由 C# 调用,缓存 Activity 与 Application 供后续使用 */
	public static void gameStart(Activity activity, Application application)
	{
		mActivity = activity;
		mApplication = application;
		Log.i(TAG, "gameStart");
	}

	/** 获取当前电流大小,单位微安(对应 C# getBatteryEnergy) */
	public static int getBatteryEnergy()
	{
		Context context = mApplication != null ? mApplication : mActivity;
		if (context == null)
		{
			return 0;
		}
		try
		{
			BatteryManager batteryManager = (BatteryManager)context.getSystemService(Context.BATTERY_SERVICE);
			if (batteryManager == null)
			{
				return 0;
			}
			return batteryManager.getIntProperty(BatteryManager.BATTERY_PROPERTY_CURRENT_NOW);
		}
		catch (Exception e)
		{
			Log.e(TAG, "getBatteryEnergy failed", e);
			return 0;
		}
	}
}
