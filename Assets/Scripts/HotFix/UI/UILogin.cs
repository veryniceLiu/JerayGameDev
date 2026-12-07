using static FrameUtility;
using static UnityUtility;
using static GBR;

// auto generate member start
// generate from:Assets/GameResources/UI/UIPrefab/UILogin.prefab
// 登录界面
public class UILogin : LayoutScript
{
	protected myUGUIObject mLogin;
	protected ScrollViewPanel mScrollViewPanel;
	// auto generate member end
	public UILogin()
	{
		// auto generate constructor start
		mScrollViewPanel = new(this);
		// auto generate constructor end
		mNeedUpdate = true;
	}
	public override void assignWindow()
	{
		// auto generate assignWindow start
		newObject(out mLogin, "Login");
		mScrollViewPanel.assignWindow(mRoot, "ScrollViewPanel");
		// auto generate assignWindow end
	}
	public override void init()
	{
		base.init();
		// auto generate init start
		mLogin.registeCollider(onLoginClick);
		// auto generate init end
		delayCall(() => { mLogin.SEQUENCE(); });
	}
    public override void onGameState()
    {
        base.onGameState();
		EDTest data = mExcelTest.query(1);
		foreach (string item in data.mTestStringList)
		{
			log(item);
		}
    }
	public override void update(float elapsedTime)
	{
		base.update(elapsedTime);
		mScrollViewPanel.update(elapsedTime);
	}
	//------------------------------------------------------------------------------------------------------------------------------
	protected void onLoginClick()
	{
		// 诊断:确认点击回调是否真正触发,以及点击瞬间的网络连接状态。
		// 恢复自更早会话删除的原始日志;仅日志,不影响任何逻辑,定位后可移除。
		log("[HOTFIX] UILogin.onLoginClick, connected:" + mNetManager.isConnected());
		if (mNetManager.isConnected())
		{
			CSLogin.send();
		}
		else
		{
			changeProcedure<MainSceneGaming>();
		}
	}
}