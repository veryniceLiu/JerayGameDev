using static FrameUtility;
using static GBR;

public class MainSceneLoading : SceneProcedure
{
	protected override void onInit(SceneProcedure lastProcedure)
	{
		UnityUtility.log("[HOTFIX] MainSceneLoading.onInit begin, connect server");
		// 连接服务器
		mNetManager.connect(success =>
		{
			UnityUtility.log("[HOTFIX] MainSceneLoading.connect callback, success:" + success);
			changeProcedure<MainSceneLogin>();
		});
	}
	protected override void onExit(SceneProcedure nextProcedure) { }
}