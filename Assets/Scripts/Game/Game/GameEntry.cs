
public class GameEntry : GameEntryBase
{
	public override void Awake()
	{
		FrameBaseUtility.logBase("[BOOT] GameEntry.Awake begin");
		base.Awake();
		FrameBaseUtility.logBase("[BOOT] GameEntry.Awake base.Awake done");
		Game framework = new();
		FrameBaseUtility.logBase("[BOOT] GameEntry.Awake new Game done");
		framework.init();
		FrameBaseUtility.logBase("[BOOT] GameEntry.Awake framework.init done");
		setFrameworkAOT(framework);
		FrameBaseUtility.logBase("[BOOT] GameEntry.Awake setFrameworkAOT done");
	}
}