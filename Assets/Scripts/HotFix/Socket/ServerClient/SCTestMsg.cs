using static BinaryUtility;
using static FrameUtility;
using static GBR;
using static GU;

// auto generate start
// 测试消息:覆盖 Optional 字段位图与结构体数组,用于验证生成器与位序列化
public class SCTestMsg : NetPacketBit
{
	public BIT_INT mResult = new();
	public BIT_STRING mDesc = new();
	public NetStructItemInfo_List mItems = new();
	public SCTestMsg()
	{
		addParam(mResult, true);
		addParam(mDesc, true);
		addParam(mItems, false);
	}
	public override bool read(SerializerBitRead reader, bool needReadSign, ulong fieldFlag)
	{
		bool success = true;
		if (hasBit(fieldFlag, 0))
		{
			success = success && mResult.read(reader, needReadSign);
		}
		if (hasBit(fieldFlag, 1))
		{
			success = success && mDesc.read(reader, needReadSign);
		}
		success = success && mItems.read(reader, needReadSign);
		return success;
	}
	public override void write(SerializerBitWrite writer, bool needWriteSign, out ulong fieldFlag)
	{
		base.write(writer, needWriteSign, out fieldFlag);
		if (mResult.mValid)
		{
			setBitOne(ref fieldFlag, 0);
			mResult.write(writer, needWriteSign);
		}
		if (mDesc.mValid)
		{
			setBitOne(ref fieldFlag, 1);
			mDesc.write(writer, needWriteSign);
		}
		mItems.write(writer, needWriteSign);
	}
	protected override bool generateHasSignInternal()
	{
		if (mResult.mValid && mResult.mValue < 0)
		{
			return true;
		}
		foreach (NetStructItemInfo item in mItems)
		{
			if (item.hasSign())
			{
				return true;
			}
		}
		return false;
	}
	// auto generate end
	public override void execute()
	{}
}