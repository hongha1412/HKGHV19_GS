using System;
using System.Text;

namespace RxjhServer
{
	public class RC6
	{
		public Encoding Enc_default = Encoding.Unicode;

		private const int m_nWord = 32;

		private const int int_1 = 20;

		private const int int_2 = 4;

		private string string_0;

		public string m_sCryptedText;

		private int int_0;

		private uint[] m_nKeyExpandBox;

		private uint[] n_WordBox;

		public string KEY
		{
			get
			{
				return string_0;
			}
			set
			{
				string_0 = value;
			}
		}

		public int IV
		{
			get
			{
				return int_0;
			}
			set
			{
				int_0 = value;
			}
		}

		public uint ROTL(uint uint_0, uint uint_1, int int_1)
		{
			return (uint_0 << (int)(uint_1 & 0xFF)) | (uint_0 >> (int)(int_1 - (uint_1 & 0xFF)));
		}

		public uint ROTR(uint uint_0, uint uint_1, int int_1)
		{
			return (uint_0 >> (int)(uint_1 & 0xFF)) | (uint_0 << (int)(int_1 - (uint_1 & 0xFF)));
		}

		public RC6()
		{
			IV = 16;
			m_nKeyExpandBox = new uint[8 * int_0];
		}

		public RC6(int int_1)
		{
			IV = int_1;
			m_nKeyExpandBox = new uint[8 * int_0];
		}

		public int _IV()
		{
			if (int_0 < 16)
			{
				int_0 = 16;
			}
			if (int_0 > 32)
			{
				int_0 = 32;
			}
			return int_0;
		}

		private char[] method_0()
		{
			string text;
			text = string_0;
			byte[] array;
			array = Encoding.Convert(Encoding.Unicode, Encoding.ASCII, Encoding.Unicode.GetBytes((text.Length % int_0 != 0) ? text.PadRight(text.Length + (int_0 - text.Length % int_0), '\0') : text));
			char[] array2;
			array2 = new char[Encoding.ASCII.GetCharCount(array, 0, array.Length)];
			Encoding.ASCII.GetChars(array, 0, array.Length, array2, 0);
			return array2;
		}

		private void method_1()
		{
			int num;
			num = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			uint num6;
			num6 = 3084996963u;
			uint num7;
			num7 = 2654435769u;
			uint num8;
			num8 = 0u;
			uint num9;
			num9 = 0u;
			char[] array;
			array = method_0();
			n_WordBox = new uint[int_0 / 4];
			for (int i = 0; i < int_0; i++)
			{
				uint num10;
				num10 = (uint)((array[i] & 0xFF) << 8 * (i % 4));
				n_WordBox[i / 4] += num10;
			}
			m_nKeyExpandBox[0] = num6;
			for (num5 = 1; num5 < 2 * int_0 + 4; num5++)
			{
				m_nKeyExpandBox[num5] = m_nKeyExpandBox[num5 - 1] + num7;
			}
			num = 3 * Math.Max(n_WordBox.Length, 2 * int_0 + 4);
			num4 = 0;
			num3 = 0;
			while (num > 0)
			{
				num9 = ROTL(m_nKeyExpandBox[num3] + num9 + num8, 3u, 32);
				m_nKeyExpandBox[num3] = (byte)num9;
				uint num2;
				num2 = num8 + num9;
				num8 = ROTL(n_WordBox[num4] + num9 + num2, num9 + num2, 32);
				n_WordBox[num4] = num8;
				num3 = (num3 + 1) % (2 * int_0 + 4);
				num4 = (num4 + 1) % n_WordBox.Length;
				num--;
			}
		}

		public string Encrypt(string string_1, string string_2)
		{
			int num;
			num = 0;
			num = 2;
			int num11;
			num11 = 0;
			uint num12;
			num12 = 0u;
			byte[] array;
			array = null;
			uint num13;
			num13 = 0u;
			uint num14;
			num14 = 0u;
			uint num15;
			num15 = 0u;
			int num16;
			num16 = 0;
			uint num17;
			num17 = 0u;
			uint num18;
			num18 = 0u;
			int num2;
			num2 = 0;
			byte[] array2;
			array2 = null;
			uint[] array3;
			array3 = null;
			int num3;
			num3 = 2;
			while (true)
			{
				string text;
				char[] chars;
				switch ((string_1.Length % 32 == 0) ? 5 : 6)
				{
				case 5:
					num = 10;
					num3 = 10;
					goto case 10;
				case 6:
					text = string_1.PadRight(string_1.Length + (32 - string_1.Length % 32), '\0');
					goto IL_0313;
				case 10:
					text = string_1;
					goto IL_0313;
				case 15:
					if (num11 < 4)
					{
						num12 += (uint)((array[2 * num11] & 0xFF) << 8 * num11);
						num13 += (uint)((array[2 * num11 + 8] & 0xFF) << 8 * num11);
						num14 += (uint)((array[2 * num11 + 16] & 0xFF) << 8 * num11);
						num15 += (uint)((array[2 * num11 + 24] & 0xFF) << 8 * num11);
						num11++;
						num = 1;
						num3 = 1;
						goto case 1;
					}
					num = 11;
					num3 = 11;
					goto case 11;
				case 1:
				case 8:
					num = 15;
					num3 = 15;
					goto case 15;
				case 11:
					num18 = num13 + m_nKeyExpandBox[0];
					num17 = num15 + m_nKeyExpandBox[1];
					num16 = 1;
					num = 12;
					num3 = 12;
					goto case 7;
				case 14:
					if (num16 <= int_0)
					{
						uint num6;
						num6 = ROTL(num17 * (2 * num17 + 1), 5u, 32);
						uint num7;
						num7 = ROTL(num18 * (2 * num18 + 1), 5u, 32);
						uint num8;
						num8 = ROTL(num12 ^ num7, num6, 32) + m_nKeyExpandBox[2 * num16];
						uint num9;
						num9 = ROTL(num14 ^ num6, num7, 32) + m_nKeyExpandBox[2 * num16 + 1];
						uint num10;
						num10 = num8;
						num12 = num18;
						num18 = num9;
						num14 = num17;
						num17 = num10;
						num16++;
						num = 7;
						num3 = 7;
						goto case 7;
					}
					num = 3;
					num3 = 3;
					goto case 3;
				case 7:
				case 12:
					num = 14;
					num3 = 14;
					goto case 14;
				case 3:
				{
					array3 = new uint[4];
					uint num4;
					num4 = num12 + m_nKeyExpandBox[42];
					uint num5;
					num5 = num14 + m_nKeyExpandBox[43];
					array3[0] = num4;
					array3[1] = num18;
					array3[2] = num5;
					array3[3] = num17;
					num2 = 0;
					num = 13;
					num3 = 13;
					goto case 9;
				}
				case 4:
					if (num2 < 4)
					{
						array2[2 * num2] = (byte)((array3[0] >> 8 * num2) & 0xFF);
						array2[2 * num2 + 8] = (byte)((array3[1] >> 8 * num2) & 0xFF);
						array2[2 * num2 + 16] = (byte)((array3[2] >> 8 * num2) & 0xFF);
						array2[2 * num2 + 24] = (byte)((array3[3] >> 8 * num2) & 0xFF);
						num2++;
						num = 9;
						num3 = 9;
						goto case 9;
					}
					num = 0;
					num3 = 0;
					break;
				case 9:
				case 13:
					num = 4;
					num3 = 4;
					goto case 4;
				default:
					continue;
				case 0:
					break;
					IL_0313:
					string_1 = text;
					KEY = string_2;
					method_1();
					num15 = 0u;
					num14 = 0u;
					num13 = 0u;
					num12 = 0u;
					array = Encoding.Unicode.GetBytes(string_1);
					chars = new char[Encoding.ASCII.GetCharCount(array, 0, array.Length)];
					Encoding.ASCII.GetChars(array, 0, array.Length, chars, 0);
					array2 = new byte[array.Length];
					num11 = 0;
					num = 8;
					num3 = 8;
					goto case 1;
				}
				break;
			}
			char[] array4;
			array4 = new char[array2.Length];
			Encoding.Unicode.GetChars(array2, 0, array2.Length, array4, 0);
			m_sCryptedText = new string(array4, 0, array4.Length);
			Enc_default.GetBytes(m_sCryptedText);
			return m_sCryptedText;
		}

		public string Decrypt(string string_1, string string_2)
		{
			int num;
			num = 0;
			num = 15;
			uint num11;
			num11 = 0u;
			uint num12;
			num12 = 0u;
			uint num13;
			num13 = 0u;
			uint num14;
			num14 = 0u;
			int num15;
			num15 = 0;
			int num16;
			num16 = 0;
			byte[] array;
			array = null;
			uint num17;
			num17 = 0u;
			uint num18;
			num18 = 0u;
			int num2;
			num2 = 0;
			byte[] array2;
			array2 = null;
			uint num3;
			num3 = 0u;
			uint num4;
			num4 = 0u;
			int num5;
			num5 = 15;
			while (true)
			{
				string text;
				switch ((string_1.Length % 32 == 0) ? 7 : 6)
				{
				case 6:
					text = string_1.PadRight(string_1.Length + (32 - string_1.Length % 32), '\0');
					goto IL_02fd;
				case 7:
					num = 11;
					num5 = 11;
					goto case 11;
				case 11:
					text = string_1;
					goto IL_02fd;
				case 10:
					if (num2 < 4)
					{
						num14 += (uint)((array2[2 * num2] & 0xFF) << 8 * num2);
						num3 += (uint)((array2[2 * num2 + 8] & 0xFF) << 8 * num2);
						num12 += (uint)((array2[2 * num2 + 16] & 0xFF) << 8 * num2);
						num4 += (uint)((array2[2 * num2 + 24] & 0xFF) << 8 * num2);
						num2++;
						num = 0;
						num5 = 0;
						goto case 0;
					}
					num = 14;
					num5 = 14;
					goto case 14;
				case 0:
				case 9:
					num = 10;
					num5 = 10;
					goto case 10;
				case 14:
					num11 = num12 - m_nKeyExpandBox[43];
					num13 = num14 - m_nKeyExpandBox[42];
					num15 = 1;
					num = 3;
					num5 = 3;
					goto case 2;
				case 1:
					if (num15 <= int_0)
					{
						uint num6;
						num6 = num4;
						num4 = num11;
						uint num7;
						num7 = num3;
						num3 = num13;
						uint num8;
						num8 = num6;
						uint num9;
						num9 = ROTL(num4 * (2 * num4 + 1), 5u, 32);
						uint num10;
						num10 = ROTL(num3 * (2 * num3 + 1), 5u, 32);
						num11 = (ROTR(num7 - m_nKeyExpandBox[2 * (int_0 - num15) + 3], num10, 32) ^ num9);
						num13 = (ROTR(num8 - m_nKeyExpandBox[2 * (int_0 - num15) + 2], num9, 32) ^ num10);
						num15++;
						num = 2;
						num5 = 2;
						goto case 2;
					}
					num = 4;
					num5 = 4;
					goto case 4;
				case 2:
				case 3:
					num = 1;
					num5 = 1;
					goto case 1;
				case 4:
					num18 = num4 - m_nKeyExpandBox[1];
					num17 = num3 - m_nKeyExpandBox[0];
					num16 = 0;
					num = 8;
					num5 = 8;
					goto case 5;
				case 12:
					if (num16 < 4)
					{
						array[2 * num16] = (byte)((num13 >> 8 * num16) & 0xFF);
						array[2 * num16 + 8] = (byte)((num17 >> 8 * num16) & 0xFF);
						array[2 * num16 + 16] = (byte)((num11 >> 8 * num16) & 0xFF);
						array[2 * num16 + 24] = (byte)((num18 >> 8 * num16) & 0xFF);
						num16++;
						num = 5;
						num5 = 5;
						goto case 5;
					}
					num = 13;
					num5 = 13;
					break;
				case 5:
				case 8:
					num = 12;
					num5 = 12;
					goto case 12;
				default:
					continue;
				case 13:
					break;
					IL_02fd:
					string_1 = text;
					KEY = string_2;
					method_1();
					num4 = 0u;
					num12 = 0u;
					num3 = 0u;
					num14 = 0u;
					array2 = Enc_default.GetBytes(string_1);
					array = new byte[array2.Length];
					num2 = 0;
					num = 9;
					num5 = 9;
					goto case 0;
				}
				break;
			}
			char[] array3;
			array3 = new char[Enc_default.GetCharCount(array, 0, array.Length)];
			Enc_default.GetChars(array, 0, array.Length, array3, 0);
			m_sCryptedText = new string(array3, 0, array3.Length);
			Enc_default.GetBytes(m_sCryptedText);
			return m_sCryptedText;
		}
	}
}
