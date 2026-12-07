using UnityEditor.Build.Reporting;
using static EditorCommonUtility;
using static GameEditorDefine;
using static PlatformUtility;

public class PlatformWindows : PlatformInfo
{
	// Windows默认用本地文件夹后端,便于本地调试;可用USE_OBS/USE_QI_NIU_YUN宏全局覆盖
	protected override STORAGE_BACKEND getDefaultStorageBackend() { return STORAGE_BACKEND.LOCAL_FOLDER; }
	protected override BuildResult buildInternal(out string outputFullPath)
	{
		// 打包生成的exe所在的路径,需要加上版本号,然后进行打包
		outputFullPath = mOutputPath + mFolderPreName + "_" + mBuildVersion + "/" + GAME_NAME + ".exe";
		return buildWindows(outputFullPath, generateBuildOption(mTestClient));
	}
}