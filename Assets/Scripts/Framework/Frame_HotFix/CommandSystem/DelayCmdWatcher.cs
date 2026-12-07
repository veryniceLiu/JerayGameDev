using System.Collections.Generic;
using static UnityUtility;
using static FrameBaseHotFix;

// ============================================================================
// 【延迟命令组管理器】—— 把一组延迟命令"打包"，支持整组撤销
// ----------------------------------------------------------------------------
// 典型场景：界面进入/退出的动画序列。进入时投递一堆延迟命令，若中途界面被关闭，
// 需要一次性中断所有尚未执行的命令，否则关闭后动画还会继续改已销毁的界面。
//
// 机制：addDelayCmd 把命令 assignID 存入 HashSet，并给命令挂"开始执行"回调；
//       命令真正执行时 onCmdStarted 把它从集合移除（已执行的无需撤销）；
//       destroy() 或 interruptAllCommand() 时，对集合里剩余的未执行命令逐个中断。
// 与 CommandReceiver 引用计数的区别：Watcher 是"业务主动按组撤销"，Receiver 计数是
// "对象销毁时被动兜底"，两者互补。
// ============================================================================
// 用于监听延迟命令的类,确保延迟命令能够得到很好的控制
public class DelayCmdWatcher : ClassObject
{
	protected HashSet<long> mDelayCmdList;		// 布局显示和隐藏时的延迟命令列表,当命令执行时,会从列表中移除该命令
	protected CommandCallback mCmdCallback;		// 命令开始执行的回调
	public DelayCmdWatcher()
	{
		mCmdCallback = onCmdStarted;
	}
	public override void resetProperty()
	{
		base.resetProperty();
		mDelayCmdList?.Clear();
		// mCmdCallback不重置
		// mCmdCallback = null;
	}
	public override void destroy()
	{
		base.destroy();
		interruptAllCommand();
	}
	public void addDelayCmd(Command cmd)
	{
		mDelayCmdList ??= new();
		mDelayCmdList.Add(cmd.getAssignID());
		cmd.addStartCommandCallback(mCmdCallback);
	}
	public void interruptCommand(ref long assignID, bool showError = true)
	{
		if (assignID == 0)
		{
			return;
		}
		if (mDelayCmdList != null && mDelayCmdList.Remove(assignID))
		{
			mCommandSystem?.interruptCommand(assignID, showError);
		}
		assignID = 0;
	}
	public void interruptAllCommand()
	{
		mDelayCmdList.For(item => mCommandSystem?.interruptCommand(item, false));
		mDelayCmdList?.Clear();
	}
	//------------------------------------------------------------------------------------------------------------------------------
	protected virtual void onCmdStarted(Command cmd)
	{
		if (mDelayCmdList != null && !mDelayCmdList.Remove(cmd.getAssignID()))
		{
			logError("命令执行后移除命令失败!");
		}
	}
}