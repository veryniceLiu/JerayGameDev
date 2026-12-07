using UnityEditor.Build.Reporting;
using static EditorCommonUtility;
using static PlatformUtility;

public class PlatformWebGL : PlatformInfo
{
	// WebGL默认走云后端;密钥未配置时由基类自动降级为本地文件夹;也可被小游戏宏覆盖
	protected override STORAGE_BACKEND getDefaultStorageBackend() { return STORAGE_BACKEND.OBS; }
	protected override BuildResult buildInternal(out string outputFullPath)
	{
		// 打包生成的路径,需要加上版本号,然后进行打包
		outputFullPath = mOutputPath + mFolderPreName + "_" + mBuildVersion + "/";
		return buildWebGL(outputFullPath, generateBuildOption(mTestClient));
	}
}