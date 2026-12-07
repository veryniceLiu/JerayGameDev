
// auto generate classname start
// generate from:Assets/GameResources/UI/UIPrefab/UITest.prefab
// 子节点窗口
public class ScrollViewPanelTest : WindowObjectUGUI
// auto generate classname end
{
	// auto generate member start
	protected myUGUIObject mFilterTree;
	// auto generate member end
	public ScrollViewPanelTest(IWindowObjectOwner parent) : base(parent)
	{
		// auto generate constructor start
		// auto generate constructor end
	}
	protected override void assignWindowInternal()
	{
		// auto generate assignWindowInternal start
		newObject(out mFilterTree, "FilterTree");
		// auto generate assignWindowInternal end
	}
	public override void init()
	{
		base.init();
		// auto generate init start
		// auto generate init end
	}
	public override void onShow()
	{
		base.onShow();
	}
}
