using UnityEngine;
using UnityEngine.UI;

// 启动更新薄壳:AOT层唯一在Resources中加载的UI,用于显示版本检查/资源下载的状态与进度。
// 说明:热更DLL要等下载完成才能加载,所以这段"正在更新X%"必须在AOT层写死,不能靠热更替换。
// 保持接口稳定,只做最薄的进度条+状态文字,其余展示逻辑放到热更层。
public class UIDemo : GameLayout
{
	protected Transform mBackground;
	protected Text mLabel;                  // 状态文字(检查版本/删除文件/下载资源/更新完毕)
	protected Image mProgressFill;          // 进度条填充,通过anchorMax.x拉伸

	public override void assignWindow()
	{
		base.assignWindow();
		getUIComponent(out mBackground, "Background");
		getUIComponent(out mLabel, "Label");
		getUIComponent(out mProgressFill, "ProgressFill");
	}
	public void setText(string text)
	{
		mLabel.text = text;
	}
	// 设置下载进度,progress范围0~1。进度条填充节点anchorMin.x=0,通过anchorMax.x拉伸。
	public void setProgress(float progress)
	{
		if (mProgressFill == null)
		{
			return;
		}
		progress = Mathf.Clamp01(progress);
		RectTransform rt = mProgressFill.rectTransform;
		rt.anchorMax = new Vector2(progress, 1.0f);
	}
	// 设置下载状态文字。resetProgress为true时先把进度归零(切换阶段用),false则保留当前进度。
	public void setDownloadInfo(string info, bool resetProgress = true)
	{
		mLabel.text = info;
		if (resetProgress)
		{
			setProgress(0.0f);
		}
	}
}
