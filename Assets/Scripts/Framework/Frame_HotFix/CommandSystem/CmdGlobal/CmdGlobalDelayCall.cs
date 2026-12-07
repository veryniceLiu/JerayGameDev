using System;

// ============================================================================
// 【延迟回调命令 + 防"对象已回收"守卫】
// 命令家族范式示例：继承 Command → resetProperty 清空字段 → setXxx 设置参数 →
// execute 里执行。由 CommandSystem.newCmd 从对象池取，用完全自动回收。
//
// 【mGuard 守卫机制】延迟调用最怕"函数所属对象已经销毁/回收"，此时回调会访问无效对象。
//   setGuard 记录 IRecyclable 对象当前的 assignID；execute 时再比对，若 assignID 变了
//   （说明原对象已回收并被复用给他人）或对象失效，就跳过回调。这是本工程延迟回调
//   统一的安全写法。CmdGlobalDelayCallParam1~5 是带 1~5 个参数的同款变体。
// ============================================================================
// 用于延迟调用指定的函数
public class CmdGlobalDelayCall : Command
{
	public Action mFunction;			// 延迟调用的函数
	protected IRecyclable mGuard;		// 用于校验是否可以执行延迟函数
	protected long mGuardAssignID;		// 用于校验是否可以执行延迟函数
	public override void resetProperty()
	{
		base.resetProperty();
		mFunction = null;
		mGuard = null;
		mGuardAssignID = 0;
	}
	public void setGuard(IRecyclable guard)
	{
		mGuard = guard;
		mGuardAssignID = mGuard.getAssignID();
	}
	public override void execute()
	{
		if (mGuard != null && mGuard.getAssignID() != mGuardAssignID)
		{
			return;
		}
		mFunction?.Invoke();
	}
}