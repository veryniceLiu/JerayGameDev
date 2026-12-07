using static GBR;
using static LayoutManager;

public class LayoutRegisterHotFix
{
	public static void registeAll()
	{
        // 需要添加auto generate start和auto generate end才会自动生成代码
        // auto generate start
		registeLayout<UIGame>(script =>							mUIGame = script);
		registeLayout<UILogin>(script =>						mUILogin = script);
		registeLayout<UITest>(script =>							mUITest = script);
        // auto generate end
		// 过渡界面放在自动生成区块外,避免被UGUIGenerator重新生成时覆盖
		registeLayout<UILoading>((UILoading script) => { });
    }
}