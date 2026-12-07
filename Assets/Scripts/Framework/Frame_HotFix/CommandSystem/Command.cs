using System.Collections.Generic;
using static FrameUtility;

// ============================================================================
// 【命令模式：命令基类】—— 本工程所有"动作"的最小执行单元
// ----------------------------------------------------------------------------
// 继承关系：Command : ClassObject（走对象池，不 new，用 CommandSystem.newCmd 获取）。
// 生命周期：newCmd 取对象 → setReceiver/setDelayTime 等设置 → 由 CommandSystem
//           在合适时机 execute() → destroy 回收进池 → resetProperty 清空状态。
//
// 关键约定（易踩坑）：
//   - mCmdID 在构造时分配且 resetProperty 不重置：它标识"命令对象本身"，跨复用保持一致；
//     而命令"某次投递"的标识是 ClassObject.assignID（见 getAssignID），每次 new 不同。
//     中断命令用的是 assignID，不是 mCmdID。
//   - mResult/BYTE 等 BOOL 类型是框架的可空值包装，用来表示"部分命令才关心执行结果"。
//   - 子类只需重写 execute()，并在 resetProperty() 里清空自己新增的字段。
// ============================================================================
// 命令基类
public class Command : ClassObject
{
	protected List<CommandCallback> mStartCallback = new(); // 命令开始执行时的回调函数
	protected List<CommandCallback> mEndCallback = new();	// 命令执行完毕时的回调函数
	protected CommandReceiver mReceiver;					// 命令接受者
	protected BOOL mResult;									// 命令的执行结果,只用于部分需要知道执行结果的命令使用
	protected float mDelayTime;								// 命令当前延迟时间
	protected int mCmdID;									// 命令ID,每一个命令对象拥有一个唯一ID
	protected bool mIgnoreTimeScale;						// 命令的延迟时间是否不受时间缩放影响
	protected bool mThreadCommand;							// 是否是由多线程对象池创建的命令
	protected bool mDelayCommand;							// 是否是延迟执行的命令
	protected EXECUTE_STATE mCmdState;						// 命令执行状态
	protected LOG_LEVEL mCmdLogLevel = LOG_LEVEL.NORMAL;	// 当前命令的日志等级
	public Command()
	{
		mCmdID = makeID();
	}
	public override void resetProperty()
	{
		base.resetProperty();
		mStartCallback.Clear();
		mEndCallback.Clear();
		mReceiver = null;
		mResult = null;
		mDelayTime = 0.0f;
		mIgnoreTimeScale = false;
		mThreadCommand = false;
		mDelayCommand = false;
		mCmdState = EXECUTE_STATE.NOT_EXECUTE;
		mCmdLogLevel = LOG_LEVEL.NORMAL;
		// CmdID不重置
		// mCmdID = 0;
	}
	// 命令执行
	public virtual void execute() { }
	public virtual void onInterrupted() { }
	// 调试信息，由CommandSystem调用
	public virtual void debugInfo(MyStringBuilder builder) { builder.add(GetType().ToString(), ":"); }
	public LOG_LEVEL getCmdLogLevel()					{ return mCmdLogLevel; }
	public bool isDelayCommand()						{ return mDelayCommand; }
	public CommandReceiver getReceiver()				{ return mReceiver; }
	public EXECUTE_STATE getState()						{ return mCmdState; }
	public float getDelayTime()							{ return mDelayTime; }
	public bool isIgnoreTimeScale()						{ return mIgnoreTimeScale; }
	public int getID()									{ return mCmdID; }
	public bool isThreadCommand()						{ return mThreadCommand; }
	public void setCmdLogLevel(LOG_LEVEL level)			{ mCmdLogLevel = level; }
	public void setDelayCommand(bool delay)				{ mDelayCommand = delay; }
	public void setReceiver(CommandReceiver receiver)	{ mReceiver = receiver; }
	public void setState(EXECUTE_STATE state)			{ mCmdState = state; }
	public void setDelayTime(float time)				{ mDelayTime = time; }
	public void setIgnoreTimeScale(bool ignore)			{ mIgnoreTimeScale = ignore; }
	public void setResultListen(BOOL result)			{ mResult = result; }
	public void setThreadCommand(bool threadCmd)		{ mThreadCommand = threadCmd; }
	public void addEndCommandCallback(CommandCallback cmdCallback)
	{
		mEndCallback.addNotNull(cmdCallback);
	}
	public void addStartCommandCallback(CommandCallback cmdCallback)
	{
		mStartCallback.addNotNull(cmdCallback);
	}
	public void invokeEndCallBack()
	{
		mEndCallback.For(callback => callback(this));
		mEndCallback.Clear();
	}
	public void invokeStartCallBack()
	{
		mStartCallback.For(callback => callback(this));
		mStartCallback.Clear();
	}
}