
// auto generate member start
// generate from:Assets/GameResources/UI/UIPrefab/UITest.prefab
// 登录节点测试
public class UITest : LayoutScript
{
	protected myUGUIObject mLogin;
	protected ScrollViewPanelTest mScrollViewPanelTest;
	// auto generate member end
	public UITest()
	{
		// auto generate constructor start
		mScrollViewPanelTest = new(this);
		// auto generate constructor end
	}
	public override void assignWindow()
	{
		// auto generate assignWindow start
		newObject(out mLogin, "Login");
		mScrollViewPanelTest.assignWindow(mRoot, "ScrollViewPanelTest");
		// auto generate assignWindow end
	}
	public override void init()
	{
		base.init();
		// auto generate init start
		// auto generate init end
	}
	public override void onGameState()
	{
		base.onGameState();
	}
}
