using static LT;

public class MainSceneLogin : SceneProcedure
{
	protected override void onInit(SceneProcedure lastProcedure)
	{
		UnityUtility.log("[HOTFIX] MainSceneLogin.onInit LOAD_ASYNC<UILogin> begin");
		// 进度同步:开始异步加载登录界面资源
		UILoading.updateLoading(0.8f, "正在进入游戏...");
		// 登录界面加载成功后:进度拉满,并隐藏过渡界面,完成AOT→热更的无缝衔接
		LOAD_ASYNC<UILogin>(() =>
		{
			UILoading.updateLoading(1.0f, "加载完成");
			HIDE<UILoading>();
		});
	}
	protected override void onExit(SceneProcedure nextProcedure)
	{
		UnityUtility.log("[HOTFIX] MainSceneLogin.onExit HIDE<UILogin> begin");
		HIDE<UILogin>();
	}
}