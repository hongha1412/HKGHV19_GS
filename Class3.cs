using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[CompilerGenerated]
internal sealed class Class3
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 32)]
	private struct Struct0
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 36)]
	private struct Struct1
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 64)]
	private struct Struct2
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 150)]
	private struct Struct3
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1024)]
	private struct Struct4
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1212)]
	private struct Struct5
	{
	}

	private static readonly Struct0 struct0_0;

	private static readonly Struct4 struct4_0;

	private static readonly Struct2 struct2_0;

	private static readonly Struct2 struct2_1;

	private static readonly Struct2 struct2_2;

	internal static readonly long long_0;

	private static readonly Struct5 AE7403CB8E1F18EE4BC7F393E29CEC17BD61C7113E81F786B632AF02ED952080;

	private static readonly Struct3 EBD5C0A06B7FF339746C3B460A209C0146932644FF0AF1620BC43015444C5FEE;

	private static readonly Struct1 F1F94F4D46FEC92344B73A98FD22A2CA0D854C06394B271690D0647B48C4DAEF;

	internal static uint smethod_0(string string_0)
	{
		int num;
		num = 0;
		uint num2;
		num2 = 0u;
		if (string_0 != null)
		{
			num2 = 2166136261u;
			for (num = 0; num < string_0.Length; num++)
			{
				num2 = (string_0[num] ^ num2) * 16777619;
			}
		}
		return num2;
	}
}
