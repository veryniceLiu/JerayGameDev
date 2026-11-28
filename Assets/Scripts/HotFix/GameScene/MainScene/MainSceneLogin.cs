using static LT;

public class MainSceneLogin : SceneProcedure
{
	protected override void onInit(SceneProcedure lastProcedure)
	{
		UnityUtility.log("[HOTFIX] MainSceneLogin.onInit LOAD_ASYNC<UILogin> begin");
		LOAD_ASYNC<UILogin>();
	}
	protected override void onExit(SceneProcedure nextProcedure)
	{
		UnityUtility.log("[HOTFIX] MainSceneLogin.onExit HIDE<UILogin> begin");
		HIDE<UILogin>();
	}
}