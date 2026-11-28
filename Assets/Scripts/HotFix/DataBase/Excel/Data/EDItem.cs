// auto generate start
using System;
using System.Collections.Generic;
using UnityEngine;

// ?????????
public class EDItem : ExcelDataT<EDItem>
{
	public string mParamName;						// ??????
	public string mParamType;						// ????????
	public string mParamValue;						// ?????
	public string mDesc;							// ces
	public override bool read(SerializerRead reader)
	{
		bool result = base.read(reader);
		result = result && reader.readString(out mParamName);
		result = result && reader.readString(out mParamType);
		result = result && reader.readString(out mParamValue);
		result = result && reader.readString(out mDesc);
		return result;
	}
}
// auto generate end