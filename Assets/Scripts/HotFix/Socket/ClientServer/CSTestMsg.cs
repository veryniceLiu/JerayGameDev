using static FrameUtility;
using static GBR;
using static GU;

// auto generate start
// 测试消息:覆盖字符串、整数与数组,用于验证生成器与位序列化
public class CSTestMsg : NetPacketBit
{
	public BIT_STRING mText = new();
	public BIT_INT mNumber = new();
	public BIT_LONGS mIDList = new();
	public CSTestMsg()
	{
		addParam(mText, false);
		addParam(mNumber, false);
		addParam(mIDList, false);
	}
	public static CSTestMsg get() { return PACKET<CSTestMsg>(); }
	public override bool read(SerializerBitRead reader, bool needReadSign, ulong fieldFlag)
	{
		bool success = true;
		success = success && mText.read(reader, needReadSign);
		success = success && mNumber.read(reader, needReadSign);
		success = success && mIDList.read(reader, needReadSign);
		return success;
	}
	public override void write(SerializerBitWrite writer, bool needWriteSign, out ulong fieldFlag)
	{
		base.write(writer, needWriteSign, out fieldFlag);
		mText.write(writer, needWriteSign);
		mNumber.write(writer, needWriteSign);
		mIDList.write(writer, needWriteSign);
	}
	protected override bool generateHasSignInternal()
	{
		if (mNumber.mValue < 0)
		{
			return true;
		}
		foreach (long item in mIDList)
		{
			if (item < 0)
			{
				return true;
			}
		}
		return false;
	}
	// auto generate end
	public static void send()
	{
		sendPacket(get());
	}
}