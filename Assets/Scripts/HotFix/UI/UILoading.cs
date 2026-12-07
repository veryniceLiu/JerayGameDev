// auto generate member start
// generate from:Assets/GameResources/UI/UIPrefab/UILoading.prefab
// 热更过渡界面:在关闭AOT框架之前打开,填补UIDemo销毁到Login界面加载之间的空窗,避免黑屏
public class UILoading : LayoutScript
{
	protected myUGUIObject mBackground;
	protected myUGUIText mLabel;            // 状态文字("正在进入游戏…")
	protected myUGUIImage mProgressFill;    // 进度条填充,通过RectTransform.anchorMax.x拉伸
	// auto generate member end

	// 启动流程的各阶段可能在UILoading异步加载完成之前就推进了进度,
	// 因此用静态缓存暂存最新进度/文字,待界面就绪后统一应用,避免早期进度丢失。
	private static UILoading mInstance;
	private static float mCachedProgress;
	private static string mCachedInfo = "";
	public override void assignWindow()
	{
		// auto generate assignWindow start
		newObject(out mBackground, "Background", false);
		newObject(out mLabel, mBackground, "Label");
		newObject(out mProgressFill, mBackground, "ProgressBg/ProgressFill");
		// auto generate assignWindow end
	}
	public override void init()
	{
		base.init();
		// auto generate init start
		// auto generate init end
		// 界面就绪:记录实例并把已缓存的进度/文字应用到控件
		mInstance = this;
		applyProgress();
	}
	// 加载流程各阶段的统一入口:更新进度(0~1)与状态文字;界面未就绪时只写缓存。
	// 用静态方法是为了让外部无需持有实例引用,也不受异步加载时序影响。
	public static void updateLoading(float progress, string info)
	{
		mCachedProgress = UnityEngine.Mathf.Clamp01(progress);
		if (info != null)
		{
			mCachedInfo = info;
		}
		if (mInstance != null)
		{
			mInstance.applyProgress();
		}
	}
	// 把缓存的进度和文字应用到界面控件
	private void applyProgress()
	{
		mLabel?.setText(mCachedInfo);
		if (mProgressFill != null)
		{
			mProgressFill.getRectTransform().anchorMax = new UnityEngine.Vector2(mCachedProgress, 1.0f);
		}
	}
	// 设置状态文字
	public void setDownloadInfo(string info)
	{
		updateLoading(mCachedProgress, info);
	}
	// 设置进度,范围0~1
	public void setProgress(float progress)
	{
		updateLoading(progress, null);
	}
}