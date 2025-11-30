using System;
using System.Text;

namespace RxjhTool
{
	public class HelperTools
	{
		public static byte[] hexStringToByte(string string_0)
		{
			try
			{
				byte[] array;
				array = null;
				int num;
				num = string_0.Length / 2;
				byte[] array2;
				array2 = new byte[num];
				for (int i = 0; i < num; i++)
				{
					array2[i] = Convert.ToByte(string_0.Substring(i * 2, 2), 16);
				}
				return array2;
			}
			catch (Exception)
			{
				return new byte[string_0.Length];
			}
		}

		public static string ByteToString(byte[] byte_0)
		{
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			foreach (byte value in byte_0)
			{
				stringBuilder.Append(Convert.ToString((short)value, 16).PadLeft(2, '0').ToUpper());
			}
			return stringBuilder.ToString();
		}
	}
}
