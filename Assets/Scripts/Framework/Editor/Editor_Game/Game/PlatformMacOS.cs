using UnityEditor.Build.Reporting;
using static EditorCommonUtility;
using static GameEditorDefine;
using static PlatformUtility;

public class PlatformMacOS : PlatformInfo
{
	// macOS默认用本地文件夹后端;可用USE_OBS/USE_QI_NIU_YUN宏全局覆盖
	protected override STORAGE_BACKEND getDefaultStorageBackend() { return STORAGE_BACKEND.LOCAL_FOLDER; }
	protected override BuildResult buildInternal(out string outputFullPath)
	{
		// 打包生成的exe所在的路径,需要加上版本号
		mFolderPreName += "_mac";
		// 打包
		outputFullPath = mOutputPath + mFolderPreName + "_" + mBuildVersion + "/" + GAME_NAME + ".app";
		return buildMacOS(outputFullPath, generateBuildOption(mTestClient));
	}
}