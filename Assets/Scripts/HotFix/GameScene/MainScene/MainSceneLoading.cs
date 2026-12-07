using static FrameUtility;
using static GBR;

public class MainSceneLoading : SceneProcedure
{
	protected override void onInit(SceneProcedure lastProcedure)
	{
		UnityUtility.log("[HOTFIX] MainSceneLoading.onInit begin, connect server");
		// 进度同步:开始连接服务器
		UILoading.updateLoading(0.3f, "正在连接服务器...");
		// 连接服务器
		mNetManager.connect(success =>
		{
			UnityUtility.log("[HOTFIX] MainSceneLoading.connect callback, success:" + success);
			// 进度同步:连接完成,进入登录界面加载阶段
			UILoading.updateLoading(0.6f, "正在加载登录界面...");
			changeProcedure<MainSceneLogin>();
		});
	}
	protected override void onExit(SceneProcedure nextProcedure) { }
}