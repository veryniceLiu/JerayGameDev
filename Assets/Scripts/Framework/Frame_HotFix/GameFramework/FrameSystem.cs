using UnityEngine;
using System;
using static UnityUtility;
using static FrameBaseUtility;
using static MathUtility;

// ============================================================================
// 【框架系统基类】—— 所有"管理器"（Manager/System）的父类，也是热更框架顶层节点
// ----------------------------------------------------------------------------
// 继承链：FrameSystem : ComponentOwner : CommandReceiver : ClassObject。
// 每个 FrameSystem 就是一个全局管理器（如 CommandSystem/CameraManager/NetManager），
// 由 GameFrameworkHotFix.registeFrameSystem 注册并按 order 排序、统一驱动。
//
// 【四阶段初始化，顺序不可乱】
//   1) preInitAsync(callback)：最早，异步，做不依赖其他系统的准备
//   2) initAsync(callback)   ：异步，可依赖 preInitAsync 的结果（如加载配置）
//   3) init()                ：同步，创建组件节点、initComponents()
//   4) lateInit()            ：同步，所有系统 init 完后再调，处理跨系统依赖
//   GameFrameworkHotFix 会"先跑完所有系统的 preInitAsync，再跑所有 initAsync，
//   再统一 init/lateInit"——是"按阶段"而非"按系统"推进，避免 A 系统 init 时
//   B 系统还没 init。
//
// 【order 三元组】initOrder/updateOrder/destroyOrder 分别决定初始化、更新、销毁顺序；
//   -1 表示用注册顺序。特别注意 ResourceManager 最后销毁（清理资源兜底），
//   LayoutManager 最后更新（等所有游戏逻辑 update 完再刷 UI）。
// mCreateObject：默认 false，避免为每个管理器在场景里生成一个可见节点。
// ============================================================================
// 系统组件基类,一般都是管理器
public class FrameSystem : ComponentOwner
{
	protected GameObject mObject;		// 管理器节点,一般用于作为管理物体的父节点,或者挂接调试脚本
	protected int mDestroyOrder;		// 销毁顺序
	protected int mUpdateOrder;			// 更新顺序
	protected int mInitOrder;			// 初始化顺序
	protected bool mCreateObject;		// 是否要创建管理器节点,默认不创建,为了避免在场景结构中显示过多不必要的系统组件节点
	public FrameSystem()
	{
		// 由于一般FrameSystem不会使用对象池来管理,所以构造时就设置当前对象为有效
		mHasDestroy = false;
	}
	// 组件的初始化顺序:
	// 首先是FrameHotFix层中的所有系统组件:所有组件的preInitAsync->所有组件的initAsync->所有组件的init->所有组件的lateInit
	// 加载所有表格,不过只是加载文件,后续实际需要访问数据时才会解析
	// HotFix层的所有系统组件:所有组件的init->所有组件的lateInit,因为一般HotFix层不会涉及到在初始化时立即去异步加载资源,所以没有异步的初始化
	public virtual void preInitAsync(Action callback) { callback?.Invoke(); }
	public virtual void initAsync(Action callback) { callback?.Invoke(); }
	public virtual void init()
	{
		if (mCreateObject)
		{
			mObject = createGameObject(GetType().ToString(), GameEntryBase.getInstanceObject());
		}
		initComponents();
	}
	// 等待所有系统组件的init调用完毕后会调用lateInit,如果在init中会有依赖于其他系统组件的初始化,则可以写在lateInit中
	public virtual void lateInit() { }
	// 即将销毁时调用,退出程序时会先调用一次全部系统的即将销毁,再全部调用一次销毁
	public virtual void willDestroy(){}
	public override void destroy()
	{
		destroyUnityObject(mObject);
		mObject = null;
		mHasDestroy = true;
		base.destroy();
	}
	// 资源更新完毕时调用
	public virtual void resourceAvailable() { }
	public void setInitOrder(int order) { mInitOrder = order; }
	public void setUpdateOrder(int order) { mUpdateOrder = order; }
	public void setDestroyOrder(int order) { mDestroyOrder = order; }
	public void setCreateObject(bool create) { mCreateObject = create; }
	public GameObject getGameObject() { return mObject; }
	public virtual void onDrawGizmos() { }
	// a小于b返回-1, a等于b返回0, a大于b返回1,升序排序
	public static int compareInit(FrameSystem a, FrameSystem b) { return sign(a.mInitOrder - b.mInitOrder); }
	// a小于b返回-1, a等于b返回0, a大于b返回1,升序排序
	public static int compareUpdate(FrameSystem a, FrameSystem b) { return sign(a.mUpdateOrder - b.mUpdateOrder); }
	// a小于b返回-1, a等于b返回0, a大于b返回1,升序排序
	public static int compareDestroy(FrameSystem a, FrameSystem b) { return sign(a.mDestroyOrder - b.mDestroyOrder); }
}