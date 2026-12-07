using System.Collections.Generic;
using System;
using static UnityUtility;
using static FrameBaseHotFix;
using static FrameBaseUtility;

// ============================================================================
// 【命令系统核心】—— 全工程命令的调度中心（命令模式 + 双缓冲 + 主线程归并）
// ----------------------------------------------------------------------------
// 【为什么要双缓冲】
//   mCommandBufferInput ：收集"这一帧里各个线程"投递的命令（子线程也能投递）
//   mCommandBufferProcess：主线程每帧 sync 一次，真正被处理的列表
//   mBufferLock + ThreadLockScope：保护 Input 列表的线程安全，避免子线程写入时
//   主线程正在 moveTo。这样设计保证"业务线程只管发命令，命令在主线程统一执行"，
//   满足 Unity API 必须在主线程调用的限制。
//
// 【两条执行路径】
//   pushCommand       ：立即在当前线程执行（本就是主线程时才安全）。
//   pushDelayCommand  ：延迟执行，写入 Process 列表，每帧扣减 delayTime，
//                       to 0 后再走 pushCommand 真正执行——延迟命令最终一定在主线程执行。
//
// 【中断命令的三个安全点】
//   Process 列表：直接移除并回收；Execute 列表（本帧待执行）：无法删除元素，
//   只能把 receiver 置 null 让命令失效；正在执行的命令：无法中断。这是刻意的
//   取舍——绝不允许在命令执行过程中把它从列表移除，否则索引错乱。
//
// 【命令对象来源】必须由 CommandSystem.newCmd（对象池）创建，否则 isDestroy 校验失败。
// ============================================================================
// 命令系统,用于处理所有命令相关逻辑
public class CommandSystem : FrameSystem
{
	protected List<Command> mCommandBufferProcess = new();	// 用于处理的命令列表
	protected List<Command> mCommandBufferInput = new();	// 用于放入命令的命令列表,收集一帧中各个线程的命令
	protected List<Command> mExecuteList = new();			// 即将在这一帧执行的命令
	protected ThreadLock mBufferLock = new();				// mCommandBufferInput的线程锁
	public override void destroy()
	{
		mCommandBufferInput.Clear();
		mCommandBufferProcess.Clear();
		mBufferLock.destroy();
		base.destroy();
	}
	public override void update(float elapsedTime)
	{
		base.update(elapsedTime);
		// 同步命令输入列表到命令处理列表中
		syncCommandBuffer();
		// 执行之前需要先清空列表
		mExecuteList.Clear();
		// 开始处理命令处理列表
		int count = mCommandBufferProcess.Count;
		for (int i = 0; i < count; ++i)
		{
			Command cmd = mCommandBufferProcess[i];
			cmd.setDelayTime(cmd.getDelayTime() - (!cmd.isIgnoreTimeScale() ? elapsedTime : mGameFrameworkHotFix.getUnscaledTime()));
			if (cmd.getDelayTime() <= 0.0f)
			{
				// 命令的延迟执行时间到了,则执行命令
				mExecuteList.Add(cmd);
				mCommandBufferProcess.RemoveAt(i--);
				--count;
			}
		}
		foreach (Command cmd in mExecuteList)
		{
			cmd.setDelayCommand(false);
			CommandReceiver receiver = cmd.getReceiver();
			if (receiver != null)
			{
				receiver.removeReceiveDelayCmd();
				pushCommand(cmd, receiver);
			}
		}
		// 执行完后清空列表
		mExecuteList.Clear();
	}
	public void interruptCommand(List<long> assignIDList, bool showError = true)
	{
		assignIDList.For(id => interruptCommand(id, showError));
	}
	// 中断命令
	public bool interruptCommand(long assignID, bool showError = true)
	{
		// 如果命令系统已经销毁了,则不能再中断命令
		if (mHasDestroy)
		{
			return true;
		}
		if (!isMainThread())
		{
			logError("只能在主线程中中断命令");
		}
		if (assignID < 0)
		{
			if (showError)
			{
				logError("assignID invalid! : " + assignID);
			}
			return false;
		}

		syncCommandBuffer();
		int count = mCommandBufferProcess.Count;
		for (int i = 0; i < count; ++i)
		{
			Command cmd = mCommandBufferProcess[i];
			if (cmd.getAssignID() == assignID)
			{
				using var a = new MyStringBuilderScope(out var builder);
				cmd.onInterrupted();
				builder.add("CMD : interrupt command ", assignID.LToS(), " : ");
				cmd.debugInfo(builder);
				builder.add(", receiver : ", cmd.getReceiver().getName());
				log(builder.ToString(), LOG_LEVEL.HIGH);
				mCommandBufferProcess.RemoveAt(i);
				// 销毁回收命令
				destroyCmd(cmd);
				return true;
			}
		}

		// 在即将执行的列表中查找,不能删除列表元素，只能将接收者设置为空来阻止命令执行,如果正在执行该命令,则没有效果
		// 确保一定不会出现在命令执行过程中中断了当前正在执行的命令,以及已经执行过的命令
		bool success = mExecuteList.find(cmd => cmd.getAssignID() == assignID && cmd.getReceiver() != null && cmd.isDelayCommand(), out Command cmd0);
		if (success)
		{
			cmd0.getReceiver().removeReceiveDelayCmd();
			cmd0.setReceiver(null);
		}
		else if (showError)
		{
			logError("not find cmd with assignID! " + assignID);
		}
		return success;
	}
	// 在当前线程中执行命令
	public void pushCommand(Command cmd, CommandReceiver cmdReceiver)
	{
		// 如果命令系统已经销毁了,则不能再发送命令
		if (mHasDestroy || cmd == null || cmdReceiver == null)
		{
			return;
		}
		if (cmd.isDestroy())
		{
			logError("cmd is invalid! make sure create cmd use CommandSystem.newCmd! pushCommand cmd type : "
				+ cmd.GetType() + "cmd id : " + cmd.getAssignID());
			return;
		}
		if (cmd.isDelayCommand())
		{
			using var a = new MyStringBuilderScope(out var builder);
			builder.add("cmd is a delay cmd! can not use pushCommand!", cmd.getAssignID().LToS(), ", ");
			cmd.debugInfo(builder);
			logError(builder.ToString());
			return;
		}

		cmd.setReceiver(cmdReceiver);
		if (isDevOrEditor())
		{
			if (cmd.getCmdLogLevel() >= getLogLevel())
			{
				if (isMainThread())
				{
					using var a = new MyStringBuilderScope(out var builder);
					builder.add(cmd.GetType().ToString(), " : ", cmd.getAssignID().LToS(), ", ");
					cmd.debugInfo(builder);
					builder.add(", receiver : ", cmdReceiver.getName());
					log(builder.ToString(), cmd.getCmdLogLevel());
				}
				else
				{
					using var a = new ClassThreadScope<MyStringBuilder>(out var builder);
					builder.add(cmd.GetType().ToString(), " : ", cmd.getAssignID().LToS(), ", ");
					cmd.debugInfo(builder);
					builder.add(", receiver : ", cmdReceiver.getName());
					log(builder.ToString(), cmd.getCmdLogLevel());
				}
			}
		}
		cmd.invokeStartCallBack();
		cmd.setState(EXECUTE_STATE.EXECUTING);
		try
		{
			using var a = new ProfilerScope(cmd.GetType().ToString());
			cmd.execute();
		}
		catch (Exception e)
		{
			logException(e);
		}
		cmd.setState(EXECUTE_STATE.EXECUTED);
		cmd.invokeEndCallBack();
		// 销毁回收命令
		destroyCmd(cmd);
	}
	// 延迟执行命令,会延迟到主线程执行
	public void pushDelayCommand(Command cmd, CommandReceiver cmdReceiver, float delayExecute, DelayCmdWatcher watcher)
	{
		// 如果命令系统已经销毁了,则不能再发送命令
		if (mHasDestroy || cmd == null || cmdReceiver == null)
		{
			return;
		}
		if (watcher != null && watcher.isDestroy())
		{
			return;
		}
		cmdReceiver.addReceiveDelayCmd();
		if (cmd.isDestroy())
		{
			logError("cmd is invalid! make sure create cmd use CommandSystem.newCmd! pushDelayCommand cmd type : "
				+ cmd.GetType() + "cmd id : " + cmd.getAssignID());
			return;
		}
		if (!cmd.isDelayCommand())
		{
			using var a = new MyStringBuilderScope(out var builder);
			builder.add("cmd is not a delay command, Command : ", cmd.getAssignID().LToS(), ", ");
			cmd.debugInfo(builder);
			logError(builder.ToString());
			return;
		}
		delayExecute = delayExecute.clampMin();
		if (isDevOrEditor())
		{
			if (cmd.getCmdLogLevel() >= getLogLevel())
			{
				if (isMainThread())
				{
					using var b = new MyStringBuilderScope(out var builder);
					builder.add("CMD : delay cmd : ", cmd.getAssignID().LToS(), ", ", delayExecute.FToS(), ", info : ");
					cmd.debugInfo(builder);
					builder.add(", receiver : ", cmdReceiver.getName());
					log(builder.ToString(), cmd.getCmdLogLevel());
				}
				else
				{
					using var c = new ClassThreadScope<MyStringBuilder>(out var builder);
					builder.add("CMD : delay cmd : ", cmd.getAssignID().LToS(), ", ", delayExecute.FToS(), ", info : ");
					cmd.debugInfo(builder);
					builder.add(", receiver : ", cmdReceiver.getName());
					log(builder.ToString(), cmd.getCmdLogLevel());
				}
			}
		}
		cmd.setDelayTime(delayExecute);
		cmd.setReceiver(cmdReceiver);
		if (isMainThread())
		{
			mCommandBufferProcess.Add(cmd);
		}
		else
		{
			using (new ThreadLockScope(mBufferLock))
			{
				mCommandBufferInput.Add(cmd);
			}
		}
		watcher?.addDelayCmd(cmd);
	}
	public void notifyReceiverDestroied(CommandReceiver receiver)
	{
		if (mHasDestroy)
		{
			return;
		}
		// 先同步命令列表
		syncCommandBuffer();
		int processCount = mCommandBufferProcess.Count;
		for (int i = 0; i < processCount; ++i)
		{
			Command cmd = mCommandBufferProcess[i];
			if (cmd.getReceiver() == receiver)
			{
				destroyCmd(cmd);
				mCommandBufferProcess.RemoveAt(i--);
				--processCount;
			}
		}
		// 执行列表中
		foreach (Command cmd in mExecuteList)
		{
			// 已执行或正在执行的命令不作判断,该列表无法删除元素,只能将接收者设置为null
			if (cmd.getReceiver() == receiver && cmd.getState() == EXECUTE_STATE.NOT_EXECUTE)
			{
				cmd.setReceiver(null);
			}
		}
	}
	//------------------------------------------------------------------------------------------------------------------------------
	protected void syncCommandBuffer()
	{
		if (mCommandBufferInput.Count == 0)
		{
			return;
		}
		using (new ThreadLockScope(mBufferLock))
		{
			mCommandBufferInput.moveTo(mCommandBufferProcess);
		}
	}
	protected void destroyCmd(Command cmd)
	{
		if (cmd == null)
		{
			return;
		}
		if (cmd.isThreadCommand())
		{
			mClassPoolThread?.destroyClass(ref cmd);
		}
		else
		{
			mClassPool?.destroyClass(ref cmd);
		}
	}
}