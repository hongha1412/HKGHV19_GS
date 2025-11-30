using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace RxjhServer.HelperTools
{
	public class Converter
	{
		public static Dictionary<string, byte[]> Hexstring = new Dictionary<string, byte[]>();

		public static byte ToByte(byte[] byte_0, ref int int_0)
		{
			return byte_0[int_0++];
		}

		public static void ToBytes(byte byte_0, byte[] byte_1, ref int int_0)
		{
			byte_1[int_0++] = byte_0;
		}

		public static void ToBytes(BitArray bitArray_0, byte[] byte_0, ref int int_0)
		{
			bitArray_0.CopyTo(byte_0, int_0);
			int_0 += bitArray_0.Length / 8;
		}

		public static void ToBytes(double double_0, byte[] byte_0, ref int int_0)
		{
			byte[] bytes;
			bytes = BitConverter.GetBytes(double_0);
			System.Buffer.BlockCopy(bytes, 0, byte_0, int_0, bytes.Length);
			int_0 += bytes.Length;
		}

		public static void ToBytes(short short_0, byte[] byte_0, ref int int_0)
		{
			byte_0[int_0++] = (byte)(short_0 & 0xFF);
			byte_0[int_0++] = (byte)((short_0 >> 8) & 0xFF);
		}

		public static void ToBytes(int int_0, byte[] byte_0, ref int int_1)
		{
			byte_0[int_1++] = (byte)(int_0 & 0xFF);
			byte_0[int_1++] = (byte)((int_0 >> 8) & 0xFF);
			byte_0[int_1++] = (byte)((int_0 >> 16) & 0xFF);
			byte_0[int_1++] = (byte)((int_0 >> 24) & 0xFF);
		}

		public static void ToBytes(long long_0, byte[] byte_0, ref int int_0)
		{
			ToBytes((ulong)long_0, byte_0, ref int_0);
		}

		public static void ToBytes(object object_0, byte[] byte_0, ref int int_0)
		{
			if (object_0 is int)
			{
				ToBytes((int)object_0, byte_0, ref int_0);
			}
			if (object_0 is uint)
			{
				ToBytes((uint)object_0, byte_0, ref int_0);
			}
			else if (object_0 is ulong)
			{
				ToBytes((ulong)object_0, byte_0, ref int_0);
			}
			else if (object_0 is long)
			{
				ToBytes((long)object_0, byte_0, ref int_0);
			}
			else if (object_0 is ushort)
			{
				ToBytes((ushort)object_0, byte_0, ref int_0);
			}
			else if (object_0 is short)
			{
				ToBytes((short)object_0, byte_0, ref int_0);
			}
			else if (object_0 is byte)
			{
				ToBytes((byte)object_0, byte_0, ref int_0);
			}
			else if (object_0 is string)
			{
				ToBytes((string)object_0, byte_0, ref int_0);
			}
		}

		public static void ToBytes(float float_0, byte[] byte_0, ref int int_0)
		{
			byte[] bytes;
			bytes = BitConverter.GetBytes(float_0);
			System.Buffer.BlockCopy(bytes, 0, byte_0, int_0, bytes.Length);
			int_0 += bytes.Length;
		}

		public static void ToBytes(string string_0, byte[] byte_0, ref int int_0)
		{
			char[] array;
			array = string_0.ToCharArray();
			char[] array2;
			array2 = array;
			char[] array3;
			array3 = array2;
			char[] array4;
			array4 = array3;
			char[] array5;
			array5 = array4;
			foreach (char c in array5)
			{
				byte_0[int_0++] = (byte)c;
			}
		}

		public static void ToBytes(ushort ushort_0, byte[] byte_0, ref int int_0)
		{
			byte_0[int_0++] = (byte)(ushort_0 & 0xFF);
			byte_0[int_0++] = (byte)((ushort_0 >> 8) & 0xFF);
		}

		public static void ToBytes(uint uint_0, byte[] byte_0, ref int int_0)
		{
			byte_0[int_0++] = (byte)(uint_0 & 0xFF);
			byte_0[int_0++] = (byte)((uint_0 >> 8) & 0xFF);
			byte_0[int_0++] = (byte)((uint_0 >> 16) & 0xFF);
			byte_0[int_0++] = (byte)((uint_0 >> 24) & 0xFF);
		}

		public static void ToBytes(ulong ulong_0, byte[] byte_0, ref int int_0)
		{
			byte_0[int_0++] = (byte)(ulong_0 & 0xFF);
			byte_0[int_0++] = (byte)((ulong_0 >> 8) & 0xFF);
			byte_0[int_0++] = (byte)((ulong_0 >> 16) & 0xFF);
			byte_0[int_0++] = (byte)((ulong_0 >> 24) & 0xFF);
			byte_0[int_0++] = (byte)((ulong_0 >> 32) & 0xFF);
			byte_0[int_0++] = (byte)((ulong_0 >> 40) & 0xFF);
			byte_0[int_0++] = (byte)((ulong_0 >> 48) & 0xFF);
			byte_0[int_0++] = (byte)((ulong_0 >> 56) & 0xFF);
		}

		public static void ToBytes(BitArray bitArray_0, byte[] byte_0, ref int int_0, int int_1)
		{
			bitArray_0.CopyTo(byte_0, int_0);
			int_0 += int_1;
		}

		public static double ToDouble(byte[] byte_0, ref int int_0)
		{
			double result;
			result = BitConverter.ToDouble(byte_0, int_0);
			int_0 += 8;
			return result;
		}

		public static float ToFloat(byte[] byte_0, ref int int_0)
		{
			float result;
			result = BitConverter.ToSingle(byte_0, int_0);
			int_0 += 4;
			return result;
		}

		public static short ToInt16(byte[] byte_0, ref int int_0)
		{
			short result;
			result = BitConverter.ToInt16(byte_0, int_0);
			int_0 += 2;
			return result;
		}

		public static int ToInt32(byte[] byte_0, ref int int_0)
		{
			int result;
			result = BitConverter.ToInt32(byte_0, int_0);
			int_0 += 4;
			return result;
		}

		public static long ToInt64(byte[] byte_0, ref int int_0)
		{
			long result;
			result = BitConverter.ToInt64(byte_0, int_0);
			int_0 += 8;
			return result;
		}

		public static ushort ToUInt16(byte[] byte_0, ref int int_0)
		{
			ushort result;
			result = BitConverter.ToUInt16(byte_0, int_0);
			int_0 += 2;
			return result;
		}

		public static uint ToUInt32(byte[] byte_0, ref int int_0)
		{
			uint result;
			result = BitConverter.ToUInt32(byte_0, int_0);
			int_0 += 4;
			return result;
		}

		public static ulong ToUInt64(byte[] byte_0, ref int int_0)
		{
			ulong result;
			result = BitConverter.ToUInt64(byte_0, int_0);
			int_0 += 8;
			return result;
		}

		public static void ToGuidMark(ulong ulong_0, byte[] byte_0, ref int int_0)
		{
			int num;
			num = 0;
			byte b;
			b = 0;
			byte[] array;
			array = new byte[8];
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			num = 5;
			int num4;
			num4 = 5;
			while (true)
			{
				num = 4;
				num4 = 4;
				while (true)
				{
					switch ((num3 >= 8) ? 2 : 3)
					{
					default:
						b = 0;
						array = new byte[8];
						num2 = 0;
						num3 = 0;
						num = 5;
						num4 = 5;
						break;
					case 3:
						if (((ulong_0 >> 8 * num3) & 0xFF) != 0)
						{
							num = 1;
							num4 = 1;
							goto case 1;
						}
						goto case 0;
					case 1:
						b = (byte)(b + (byte)Math.Pow(2.0, num3));
						array[num2] = (byte)((ulong_0 >> 8 * num3) & 0xFF);
						num2++;
						num = 0;
						num4 = 0;
						goto case 0;
					case 0:
						num3++;
						num = 6;
						num4 = 6;
						break;
					case 2:
						byte_0[int_0++] = b;
						System.Buffer.BlockCopy(array, 0, byte_0, int_0, num2);
						int_0 += num2;
						return;
					case 4:
						continue;
					case 5:
					case 6:
						break;
					}
					break;
				}
			}
		}

		public static ulong ReadGuidToUlong(byte[] byte_0, int int_0)
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_00db:
				byte b;
				b = byte_0[int_0++];
				byte[] array;
				array = new byte[8];
				int num;
				num = 0;
				int num2;
				num2 = 6;
				int num3;
				num3 = 6;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num2 = 1;
					num3 = 1;
					while (true)
					{
						switch ((num >= 8) ? 5 : 2)
						{
						case 6:
						case 7:
							break;
						case 2:
							if ((byte)((b >> num) & 1) != 0)
							{
								num2 = 4;
								num3 = 4;
								goto case 4;
							}
							array[num] = 0;
							num2 = 0;
							num3 = 0;
							goto case 0;
						case 4:
							array[num] = byte_0[int_0++];
							num2 = 3;
							num3 = 3;
							goto case 0;
						case 0:
						case 3:
							num++;
							num2 = 7;
							num3 = 7;
							break;
						case 5:
							return BitConverter.ToUInt64(array, 0);
						case 1:
							continue;
						default:
							goto IL_00db;
						}
						break;
					}
				}
			}
		}

		public static string ToString(byte[] byte_0)
		{
			int num;
			num = 18;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder(byte_0.Length * 2);
			foreach (byte b in byte_0)
			{
				stringBuilder.Append(b.ToString("X2"));
			}
			return stringBuilder.ToString();
		}

		public static string ToString1(byte[] byte_0)
		{
			int num;
			num = 7;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder(byte_0.Length * 2);
			foreach (byte b in byte_0)
			{
				stringBuilder.Append(b.ToString("X2"));
			}
			return "0x" + stringBuilder.ToString();
		}

		public static string ToString2(byte[] byte_0)
		{
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			foreach (byte value in byte_0)
			{
				stringBuilder.Append(Convert.ToString((short)value, 16).PadLeft(2, '0').ToUpper());
			}
			return stringBuilder.ToString();
		}

		public static byte[] hexStringToByte(string string_0)
		{
			int num;
			num = 1;
			string key;
			key = null;
			byte[] value;
			value = null;
			int num2;
			num2 = 1;
			while (true)
			{
				string text;
				switch ((string_0.Length <= 40) ? 4 : 2)
				{
				case 2:
					text = string_0.Remove(40, string_0.Length - 40);
					goto IL_00a2;
				case 4:
					num = 0;
					num2 = 0;
					goto case 0;
				case 0:
					text = string_0;
					goto IL_00a2;
				case 5:
					if (Hexstring.TryGetValue(key, out value))
					{
						break;
					}
					num = 3;
					num2 = 3;
					goto case 3;
				case 3:
					value = hexStringToByte2(string_0);
					Hexstring.Add(key, value);
					num = 6;
					num2 = 6;
					break;
				default:
					continue;
				case 6:
					break;
					IL_00a2:
					key = text;
					num = 5;
					num2 = 5;
					goto case 5;
				}
				break;
			}
			byte[] array;
			array = new byte[value.Length];
			value.CopyTo(array, 0);
			return array;
		}

		public static byte[] hexStringToByte2(string string_0)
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

		private static byte smethod_0(char char_0)
		{
			return (byte)"0123456789ABCDEF".IndexOf(char_0);
		}

		public static int getitmeid(string string_0)
		{
			string str;
			str = string_0.Substring(4, 2);
			string str2;
			str2 = string_0.Substring(2, 2);
			string str3;
			str3 = string_0.Substring(0, 2);
			return int.Parse(str + str2 + str3, NumberStyles.HexNumber);
		}

		public static int getItmeid(string string_0)
		{
			string str;
			str = string_0.Substring(6, 2);
			string str2;
			str2 = string_0.Substring(4, 2);
			string str3;
			str3 = string_0.Substring(2, 2);
			string str4;
			str4 = string_0.Substring(0, 2);
			return int.Parse(str + str2 + str3 + str4, NumberStyles.HexNumber);
		}
	}
}
