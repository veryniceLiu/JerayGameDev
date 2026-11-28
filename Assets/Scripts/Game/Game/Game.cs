using static FrameBaseUtility;
using static FrameBase;

public class Game : GameFramework
{
	public override void init()
	{
		logBase("[BOOT] Game.init begin");
		mOnInitFrameSystem += gameInitFrameSystem;
		mOnRegisteStuff += gameRegiste;

		logBase("[BOOT] Game.init base.init begin");
		base.init();
		logBase("[BOOT] Game.init base.init done");

		if (isEditor())
		{
			//GameTest.runAll();
		}
		// 编辑器中或者非热更版就强制从StreamingAssets中读取资源
		if (!isEnableHotFix() || isEditor())
		{
			logBase("[BOOT] Game.init read path = StreamingAssetsOnly");
			mAssetVersionSystem.setAssetReadPath(ASSET_READ_PATH.STREAMING_ASSETS_ONLY);
		}
		else
		{
			logBase("[BOOT] Game.init read path = SameToRemote");
			mAssetVersionSystem.setAssetReadPath(ASSET_READ_PATH.SAME_TO_REMOTE);
		}
		logBase("[BOOT] Game.init enterScene<LaunchScene> begin");
		mGameSceneManager.enterScene<LaunchScene>();
		logBase("[BOOT] Game.init enterScene<LaunchScene> done");
	}
	//-------------------------------------------------------------------------------------------------------------
	protected void gameInitFrameSystem(){}
	protected void gameRegiste()
	{
		LayoutRegister.registeAllLayout();
	}
}