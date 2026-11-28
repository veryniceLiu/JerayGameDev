using System;
using System.Collections.Generic;
using static FrameBaseHotFix;
using static UnityUtility;
using static FrameDefine;
using static FrameUtility;

// Excel导出数据的管理器
public class ExcelManager : FrameSystem
{
	protected Dictionary<Type, ExcelTable> mTableList = new();  // 表格数据列表,根据表格中数据的类型进行索引,表格数据全部都是延迟加载,只有用到的时候才会加载
	// 资源可访问后开始加载所有的表格文件
	public override void resourceAvailable()
	{
		mTableList.forValue(item => item.setResourceAvailable(true));
	}
	// 异步加载所有Excel表格,先预加载资源包再逐个打开表格
	public void loadAllAsync(Action callback)
	{
		log("[HOTFIX] ExcelManager.loadAllAsync begin, tableCount:" + mTableList.Count);
		if (mTableList.Count == 0)
		{
			log("[HOTFIX] ExcelManager.loadAllAsync no table, callback direct");
			callback?.Invoke();
			return;
		}
		DateTime startTime = DateTime.Now;
		// 提前加载资源包和其中的子资源
		log("[HOTFIX] ExcelManager.preloadAssetBundleAsync EXCEL begin");
		mResourceManager.preloadAssetBundleAsync(EXCEL, (AssetBundleInfo assetBundle) =>
		{
			log("[HOTFIX] ExcelManager.preloadAssetBundleAsync EXCEL callback, assetBundle:" + (assetBundle == null ? "null" : "ok"));
			assetBundle?.loadAllSubAssets();
			// 然后再加载每个表格
			int tableCount = mTableList.Count;
			int finishCount = 0;
			foreach (var item in mTableList)
			{
				item.Value.openFileAsync(() =>
				{
					if (++finishCount == tableCount)
					{
						log("打开所有Excel表格耗时:" + (int)(DateTime.Now - startTime).TotalMilliseconds + "毫秒");
						log("[HOTFIX] ExcelManager.loadAllAsync all tables loaded callback");
						callback?.Invoke();
					}
				});
			}
		});
	}
	public Dictionary<Type, ExcelTable> getTableList() { return mTableList; }
	// 注册一个Excel表格,按数据类型索引
	public ExcelTable registe(string name, Type tableType, Type dataType)
	{
		var table = mTableList.add(dataType, createInstance<ExcelTable>(tableType));
		table.setDataType(dataType);
		table.setTableName(name);
		return table;
	}
	public void checkAll()
	{
		mTableList.forValue(item => item.checkAllData());
	}
}