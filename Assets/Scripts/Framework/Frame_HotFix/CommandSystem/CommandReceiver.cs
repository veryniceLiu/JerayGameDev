using System.Threading;
using static FrameBaseUtility;
using static FrameBaseHotFix;

// ============================================================================
// 【命令接收者】—— 命令的目标对象，同时是"延迟命令引用计数"的持有者
// ----------------------------------------------------------------------------
// 继承链：CommandReceiver : ClassObject → ComponentOwner : CommandReceiver →
//         FrameSystem / 各类游戏对象。只有本类子类能作为命令的 receiver。
//
// 【最核心机制：延迟命令引用计数】
//   addReceiveDelayCmd / removeReceiveDelayCmd 成对出现，分别在主线程计数
//   (mDelayCmdCountMainThread) 和子线程计数 (mDelayCmdCountSubThread)。
//   子线程用 Interlocked 原子操作，因为多线程投递命令可能同时加减。
//   为什么要计数？—— receiver 销毁时（destroy），若还有指向它的延迟命令在队列里，
//   必须通知 CommandSystem.notifyReceiverDestroied 把这些命令撤销，否则命令执行时
//   receiver 已是无效对象，会访问已回收内存/触发异常。计数>0 才需要通知，是性能优化。
// ============================================================================
// 命令接收者基类,只有命令接收者的子类可以接收命令
public class CommandReceiver : ClassObject
{
	protected string mName;						// 接收者名字
	protected long mDelayCmdCountSubThread;		// 子线程中此对象剩余未执行的延迟命令数量
	protected long mDelayCmdCountMainThread;    // 主线程中此对象剩余未执行的延迟命令数量
	public override void resetProperty()
	{
		base.resetProperty();
		mName = null;
		mDelayCmdCountSubThread = 0;
		mDelayCmdCountMainThread = 0;
	}
	public string getName() { return mName; }
	public virtual void setName(string name) { mName = name; }
	public void addReceiveDelayCmd()
	{
		if (isMainThread())
		{
			++mDelayCmdCountMainThread;
		}
		else
		{
			Interlocked.Increment(ref mDelayCmdCountSubThread);
		}
	}
	public void removeReceiveDelayCmd() 
	{
		if (isMainThread())
		{
			--mDelayCmdCountMainThread;
		}
		else
		{
			Interlocked.Decrement(ref mDelayCmdCountSubThread);
		}
	}
	public override void destroy()
	{
		base.destroy();
		// 通知命令系统有一个命令接受者已经被销毁了,需要取消命令缓冲区中的即将发给该接受者的命令
		if (Interlocked.Read(ref mDelayCmdCountSubThread) + mDelayCmdCountMainThread > 0)
		{
			mCommandSystem?.notifyReceiverDestroied(this);
		}
	}
}