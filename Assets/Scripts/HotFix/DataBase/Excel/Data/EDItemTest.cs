// auto generate start
using System;
using System.Collections.Generic;
using UnityEngine;

// ItemTest
public class EDItemTest : ExcelDataT<EDItemTest>
{
	public string mtest1;							// ce
	public int mtest11;								// ce
	public string mtest12;							// ce
	public int mtest13;								// ce
	public int mtest14;								// ce
	public override bool read(SerializerRead reader)
	{
		bool result = base.read(reader);
		result = result && reader.readString(out mtest1);
		result = result && reader.read(out mtest11);
		result = result && reader.readString(out mtest12);
		result = result && reader.read(out mtest13);
		result = result && reader.read(out mtest14);
		return result;
	}
}
// auto generate end