using System;
using static FrameBaseUtility;
using static GBR;
using static LT;

public class GameHotFix : GameHotFixBase<GameHotFix>
{
	public GameHotFix()
	{
		// 关闭自动finish:要先等过渡界面UILoading异步加载并显示出来,再销毁AOT框架、进入主场景。
		// 否则AOT销毁(UIDemo消失)会抢在UILoading加载完成之前,中间露出黑屏空隙。
		// WebGL下AB只能异步加载,所以这里必须用异步+延迟finish,不能同步加载。
		mAutoCallFinish = false;
	}
	//----------------------------------------------------------------------------------------------------------------------------------
	protected override void registerAllTable()
	{
        ExcelRegister.registeAll();
    }
	protected override void registerAll()
	{
		LayoutRegisterHotFix.registeAll();
		PacketRegister.registeAll();
    }
	protected override void initFrameSystem()
	{
		registeFrameSystem<NetManager>((com) =>		{ mNetManager = com; });
		registeFrameSystem<DemoSystem>((com) =>		{ mDemoSystem = com; });
		registeFrameSystem<BattleSystem>((com) =>	{ mBattleSystem = com; });
	}
	protected override void onPostInit()
	{
		// 过渡界面:此刻热更系统组件已全部init/lateInit,而AOT框架尚未销毁(销毁在finishCallback中)。
		// 用ALWAYS_TOP_AUTO保证盖在最上层;UILoading属热更层,不受AOT框架销毁影响,
		// 加载完成后一直显示,直到MainSceneLogin里UILogin就绪时HIDE,填补UIDemo销毁到登录界面之间的空窗。
		// 进度由后续各加载阶段推进,这里先写入初始值。
		UILoading.updateLoading(0.05f, "正在初始化...");
		// 异步加载UILoading(WebGL兼容):加载完成并显示后,再在回调里销毁AOT框架+进入主场景,
		// 保证UIDemo消失时UILoading已经盖在原位,消除黑屏空隙。
		// mAutoCallFinish已在构造中置false,必须由这里的回调手动调用finishAndEnterScene,否则启动会卡住。
		LOAD_ASYNC_TOP<UILoading>(() => { finishAndEnterScene(); });
		if (isDevOrEditor())
		{
			//HotFixTest.runAll();
		}
	}
	protected override Type getStartGameSceneType() { return typeof(MainScene); }
}