namespace loader
{
	public interface GInterface0
	{
		string Int32ToHex(int int32);

		string Int16ToHex(int int16);

		string Int8ToHex(int int8);

		string Argument(int ordinal);

		string EscapedString(string string_0);

		string Label(int offset);

		string MultipleLabels(int[] offsets);

		string SigByteArrayToString(byte[] byte_0);
	}
}
