using System;

// ============================================================================
// 【组件基类】—— 仿 Unity MonoBehaviour 的"轻量组件"，但不是 MonoBehaviour
// ----------------------------------------------------------------------------
// 为什么不用 MonoBehaviour：本工程大量逻辑在热更层（HybridCLR），热更类不能挂到
//   GameObject 上（ Unity 组件类型必须 AOT），因此用纯 C# 类模拟组件思想：
//   ComponentOwner（宿主）持有 List<GameComponent>，宿主 update 时遍历调用各组件 update。
//
// 生命周期：CLASS 从对象池取 → init(owner) 绑定宿主 → setActive → update/fixedUpdate/
//   lateUpdate 由宿主驱动 → setActive(false) 停用 → destroy 回收进池 → resetProperty 清空。
//
// 【互斥机制】setActive(true) 时调 owner.notifyComponentStart(this)，宿主会触发
//   breakComponent：把同类互斥接口（如 IComponentModifyPosition）的其他组件停用，
//   保证"同一时刻只有一个组件控制某个属性"（如位置不能同时被 Move 和 Lerp 控制）。
//   mDefaultActive 记录初始激活态，用于恢复。
// ============================================================================
// 组件基类,只是使用了MonoBehaviour的组件思想
public abstract class GameComponent : ClassObject
{
	protected ComponentOwner mComponentOwner;   // 该组件的拥有者
	protected bool mIgnoreTimeScale;			// 更新时是否忽略时间缩放
	protected bool mDefaultActive;				// 默认的启用状态
	protected bool mActive;                     // 是否激活组件
	protected string mTypeName;					// 一般给Profiler传参用
	public GameComponent()
	{
		mActive = true;
	}
	public virtual void init(ComponentOwner owner) { mComponentOwner = owner; }
	public virtual void update(float elapsedTime){}
	public virtual void fixedUpdate(float elapsedTime){}
	public virtual void lateUpdate(float elapsedTime){}
	public override void destroy()
	{
		base.destroy();
		mComponentOwner = null;
	}
	public bool isActive() { return mActive; }
	public override void resetProperty() 
	{
		base.resetProperty();
		mComponentOwner = null;
		mIgnoreTimeScale = false;
		mDefaultActive = false;
		mActive = true;
		// mTypeName = null;
	}
	public string getTypeName()
	{
		mTypeName ??= GetType().Name;
		return mTypeName;
	}
	public virtual bool setActive(bool active) 
	{
		mActive = active;
		if (mActive)
		{
			mComponentOwner.notifyComponentStart(this);
		}
		return mActive;
	}
	public void setDefaultActive(bool active) { mDefaultActive = active; }
	public virtual void setIgnoreTimeScale(bool ignore) { mIgnoreTimeScale = ignore; }
	// 获得成员变量
	public ComponentOwner getOwner() { return mComponentOwner; }
	public bool isComponentActive() { return mActive; }
	public bool isIgnoreTimeScale() { return mIgnoreTimeScale; }
	public bool isDefaultActive() { return mDefaultActive; }
	public Type getType() { return GetType(); }
	// 通知
	public virtual void notifyOwnerActive(bool active) { }
}