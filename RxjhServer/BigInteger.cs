using System;

namespace RxjhServer
{
	public class BigInteger
	{
		private const int maxLength = 70;

		public static readonly int[] primesBelow2000 = new int[303]
		{
			2,
			3,
			5,
			7,
			11,
			13,
			17,
			19,
			23,
			29,
			31,
			37,
			41,
			43,
			47,
			53,
			59,
			61,
			67,
			71,
			73,
			79,
			83,
			89,
			97,
			101,
			103,
			107,
			109,
			113,
			127,
			131,
			137,
			139,
			149,
			151,
			157,
			163,
			167,
			173,
			179,
			181,
			191,
			193,
			197,
			199,
			211,
			223,
			227,
			229,
			233,
			239,
			241,
			251,
			257,
			263,
			269,
			271,
			277,
			281,
			283,
			293,
			307,
			311,
			313,
			317,
			331,
			337,
			347,
			349,
			353,
			359,
			367,
			373,
			379,
			383,
			389,
			397,
			401,
			409,
			419,
			421,
			431,
			433,
			439,
			443,
			449,
			457,
			461,
			463,
			467,
			479,
			487,
			491,
			499,
			503,
			509,
			521,
			523,
			541,
			547,
			557,
			563,
			569,
			571,
			577,
			587,
			593,
			599,
			601,
			607,
			613,
			617,
			619,
			631,
			641,
			643,
			647,
			653,
			659,
			661,
			673,
			677,
			683,
			691,
			701,
			709,
			719,
			727,
			733,
			739,
			743,
			751,
			757,
			761,
			769,
			773,
			787,
			797,
			809,
			811,
			821,
			823,
			827,
			829,
			839,
			853,
			857,
			859,
			863,
			877,
			881,
			883,
			887,
			907,
			911,
			919,
			929,
			937,
			941,
			947,
			953,
			967,
			971,
			977,
			983,
			991,
			997,
			1009,
			1013,
			1019,
			1021,
			1031,
			1033,
			1039,
			1049,
			1051,
			1061,
			1063,
			1069,
			1087,
			1091,
			1093,
			1097,
			1103,
			1109,
			1117,
			1123,
			1129,
			1151,
			1153,
			1163,
			1171,
			1181,
			1187,
			1193,
			1201,
			1213,
			1217,
			1223,
			1229,
			1231,
			1237,
			1249,
			1259,
			1277,
			1279,
			1283,
			1289,
			1291,
			1297,
			1301,
			1303,
			1307,
			1319,
			1321,
			1327,
			1361,
			1367,
			1373,
			1381,
			1399,
			1409,
			1423,
			1427,
			1429,
			1433,
			1439,
			1447,
			1451,
			1453,
			1459,
			1471,
			1481,
			1483,
			1487,
			1489,
			1493,
			1499,
			1511,
			1523,
			1531,
			1543,
			1549,
			1553,
			1559,
			1567,
			1571,
			1579,
			1583,
			1597,
			1601,
			1607,
			1609,
			1613,
			1619,
			1621,
			1627,
			1637,
			1657,
			1663,
			1667,
			1669,
			1693,
			1697,
			1699,
			1709,
			1721,
			1723,
			1733,
			1741,
			1747,
			1753,
			1759,
			1777,
			1783,
			1787,
			1789,
			1801,
			1811,
			1823,
			1831,
			1847,
			1861,
			1867,
			1871,
			1873,
			1877,
			1879,
			1889,
			1901,
			1907,
			1913,
			1931,
			1933,
			1949,
			1951,
			1973,
			1979,
			1987,
			1993,
			1997,
			1999
		};

		private uint[] data;

		public int dataLength;

		public BigInteger()
		{
			data = new uint[70];
			dataLength = 1;
		}

		public BigInteger(long long_0)
		{
			int num;
			num = 7;
			data = new uint[70];
			long num2;
			num2 = long_0;
			dataLength = 0;
			while (long_0 != 0L && dataLength < 70)
			{
				data[dataLength] = (uint)(long_0 & uint.MaxValue);
				long_0 >>= 32;
				dataLength++;
			}
			if (num2 > 0)
			{
				if (long_0 != 0L || (data[69] & 2147483648u) != 0)
				{
					throw new ArithmeticException("Positive overflow in constructor.");
				}
			}
			else if (num2 < 0 && (long_0 != -1 || ((int)data[dataLength - 1] & int.MinValue) == 0))
			{
				throw new ArithmeticException("Negative underflow in constructor.");
			}
			if (dataLength == 0)
			{
				dataLength = 1;
			}
		}

		public BigInteger(ulong ulong_0)
		{
			int num;
			num = 10;
			data = new uint[70];
			dataLength = 0;
			while (ulong_0 != 0L && dataLength < 70)
			{
				data[dataLength] = (uint)(ulong_0 & uint.MaxValue);
				ulong_0 >>= 32;
				dataLength++;
			}
			if (ulong_0 == 0L && ((int)data[69] & int.MinValue) == 0)
			{
				if (dataLength == 0)
				{
					dataLength = 1;
				}
				return;
			}
			throw new ArithmeticException("Positive overflow in constructor.");
		}

		public BigInteger(BigInteger bigInteger_0)
		{
			data = new uint[70];
			dataLength = bigInteger_0.dataLength;
			for (int i = 0; i < dataLength; i++)
			{
				data[i] = bigInteger_0.data[i];
			}
		}

		public BigInteger(string string_0, int int_0)
		{
			int num;
			num = 11;
			BigInteger bigInteger_;
			bigInteger_ = new BigInteger(1L);
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			string_0 = string_0.ToUpper().Trim();
			int num2;
			num2 = 0;
			if (string_0[0] == '-')
			{
				num2 = 1;
			}
			int num3;
			num3 = string_0.Length - 1;
			while (num3 >= num2)
			{
				int num4;
				num4 = string_0[num3];
				num4 = ((num4 >= 48 && num4 <= 57) ? (num4 - 48) : ((num4 < 65 || num4 > 90) ? 9999999 : (num4 - 65 + 10)));
				if (num4 < int_0)
				{
					if (string_0[0] == '-')
					{
						num4 = -num4;
					}
					bigInteger += bigInteger_ * num4;
					if (num3 - 1 >= num2)
					{
						bigInteger_ *= (BigInteger)int_0;
					}
					num3--;
					continue;
				}
				throw new ArithmeticException("Invalid string in constructor.");
			}
			if (string_0[0] == '-')
			{
				if (((int)bigInteger.data[69] & int.MinValue) == 0)
				{
					throw new ArithmeticException("Negative underflow in constructor.");
				}
			}
			else if ((bigInteger.data[69] & 2147483648u) != 0)
			{
				throw new ArithmeticException("Positive overflow in constructor.");
			}
			data = new uint[70];
			for (int i = 0; i < bigInteger.dataLength; i++)
			{
				data[i] = bigInteger.data[i];
			}
			dataLength = bigInteger.dataLength;
		}

		public BigInteger(byte[] byte_0)
		{
			int num;
			num = 13;
			dataLength = byte_0.Length >> 2;
			int num2;
			num2 = (byte_0.Length & 3);
			if (num2 != 0)
			{
				dataLength++;
			}
			if (dataLength > 70)
			{
				throw new ArithmeticException("Byte overflow in constructor.");
			}
			data = new uint[70];
			int num3;
			num3 = byte_0.Length - 1;
			int num4;
			num4 = 0;
			while (num3 >= 3)
			{
				data[num4] = (uint)((byte_0[num3 - 3] << 24) + (byte_0[num3 - 2] << 16) + (byte_0[num3 - 1] << 8) + byte_0[num3]);
				num3 -= 4;
				num4++;
			}
			switch (num2)
			{
			case 1:
				data[dataLength - 1] = byte_0[0];
				break;
			case 2:
				data[dataLength - 1] = (uint)((byte_0[0] << 8) + byte_0[1]);
				break;
			case 3:
				data[dataLength - 1] = (uint)((byte_0[0] << 16) + (byte_0[1] << 8) + byte_0[2]);
				break;
			}
			while (dataLength > 1 && data[dataLength - 1] == 0)
			{
				dataLength--;
			}
		}

		public BigInteger(byte[] byte_0, int int_0)
		{
			int num;
			num = 12;
			dataLength = int_0 >> 2;
			int num2;
			num2 = (int_0 & 3);
			if (num2 != 0)
			{
				dataLength++;
			}
			if (dataLength <= 70 && int_0 <= byte_0.Length)
			{
				data = new uint[70];
				int num3;
				num3 = int_0 - 1;
				int num4;
				num4 = 0;
				while (num3 >= 3)
				{
					data[num4] = (uint)((byte_0[num3 - 3] << 24) + (byte_0[num3 - 2] << 16) + (byte_0[num3 - 1] << 8) + byte_0[num3]);
					num3 -= 4;
					num4++;
				}
				switch (num2)
				{
				case 1:
					data[dataLength - 1] = byte_0[0];
					break;
				case 2:
					data[dataLength - 1] = (uint)((byte_0[0] << 8) + byte_0[1]);
					break;
				case 3:
					data[dataLength - 1] = (uint)((byte_0[0] << 16) + (byte_0[1] << 8) + byte_0[2]);
					break;
				}
				if (dataLength == 0)
				{
					dataLength = 1;
				}
				while (dataLength > 1 && data[dataLength - 1] == 0)
				{
					dataLength--;
				}
				return;
			}
			throw new ArithmeticException("Byte overflow in constructor.");
		}

		public BigInteger(uint[] uint_0)
		{
			int num;
			num = 18;
			dataLength = uint_0.Length;
			if (dataLength > 70)
			{
				throw new ArithmeticException("Byte overflow in constructor.");
			}
			data = new uint[70];
			int num2;
			num2 = dataLength - 1;
			int num3;
			num3 = 0;
			while (num2 >= 0)
			{
				data[num3] = uint_0[num2];
				num2--;
				num3++;
			}
			while (dataLength > 1 && data[dataLength - 1] == 0)
			{
				dataLength--;
			}
		}

		public static implicit operator BigInteger(long long_0)
		{
			return new BigInteger(long_0);
		}

		public static implicit operator BigInteger(ulong ulong_0)
		{
			return new BigInteger(ulong_0);
		}

		public static implicit operator BigInteger(int int_0)
		{
			return new BigInteger(int_0);
		}

		public static implicit operator BigInteger(uint uint_0)
		{
			return new BigInteger((ulong)uint_0);
		}

		public static BigInteger operator +(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			long num;
			num = 0L;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			bigInteger.dataLength = ((bigInteger_0.dataLength > bigInteger_1.dataLength) ? bigInteger_0.dataLength : bigInteger_1.dataLength);
			num = 0L;
			for (num3 = 0; num3 < bigInteger.dataLength; num3++)
			{
				long num4;
				num4 = (long)bigInteger_0.data[num3] + (long)bigInteger_1.data[num3] + num;
				num = num4 >> 32;
				bigInteger.data[num3] = (uint)(num4 & uint.MaxValue);
			}
			if (num != 0L && bigInteger.dataLength < 70)
			{
				bigInteger.data[bigInteger.dataLength] = (uint)num;
				bigInteger.dataLength++;
			}
			while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0)
			{
				bigInteger.dataLength--;
			}
			num2 = 69;
			if (((int)bigInteger_0.data[69] & int.MinValue) == ((int)bigInteger_1.data[69] & int.MinValue) && ((int)bigInteger.data[num2] & int.MinValue) != ((int)bigInteger_0.data[num2] & int.MinValue))
			{
				throw new ArithmeticException();
			}
			return bigInteger;
		}

		public static BigInteger operator ++(BigInteger bigInteger_0)
		{
			int num;
			num = 18;
			int num2;
			num2 = 0;
			BigInteger bigInteger;
			bigInteger = new BigInteger(bigInteger_0);
			long num3;
			num3 = 1L;
			int num4;
			num4 = 0;
			while (num3 != 0L && num4 < 70)
			{
				long num5;
				num5 = bigInteger.data[num4];
				num5++;
				bigInteger.data[num4] = (uint)(num5 & uint.MaxValue);
				num3 = num5 >> 32;
				num4++;
			}
			if (num4 > bigInteger.dataLength)
			{
				bigInteger.dataLength = num4;
			}
			else
			{
				while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0)
				{
					bigInteger.dataLength--;
				}
			}
			num2 = 69;
			if (((int)bigInteger_0.data[69] & int.MinValue) == 0 && ((int)bigInteger.data[num2] & int.MinValue) != ((int)bigInteger_0.data[num2] & int.MinValue))
			{
				throw new ArithmeticException("Overflow in ++.");
			}
			return bigInteger;
		}

		public static BigInteger operator -(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			long num3;
			num3 = 0L;
			long num4;
			num4 = 0L;
			int num5;
			num5 = 0;
			int num6;
			num6 = 0;
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			num = 12;
			int num7;
			num7 = 12;
			bool flag2;
			flag2 = true;
			while (true)
			{
				bigInteger.dataLength = ((bigInteger_0.dataLength <= bigInteger_1.dataLength) ? bigInteger_1.dataLength : bigInteger_0.dataLength);
				num4 = 0L;
				num2 = 0;
				num = 20;
				num7 = 20;
				bool flag;
				flag = true;
				while (true)
				{
					IL_0373:
					num = 19;
					num7 = 19;
					bool flag3;
					flag3 = true;
					while (true)
					{
						IL_006e:
						if (num2 < bigInteger.dataLength)
						{
							num3 = (long)bigInteger_0.data[num2] - (long)bigInteger_1.data[num2] - num4;
							bigInteger.data[num2] = (uint)(num3 & uint.MaxValue);
							num = 3;
							num7 = 3;
							while (true)
							{
								int num8;
								switch ((num3 < 0) ? 7 : 0)
								{
								case 12:
									break;
								case 19:
									goto IL_006e;
								case 0:
									num8 = 0;
									goto IL_01ad;
								case 7:
									num = 14;
									num7 = 14;
									goto case 14;
								case 14:
									num8 = 1;
									goto IL_01ad;
								default:
									bigInteger = new BigInteger();
									num = 12;
									num7 = 12;
									break;
								case 3:
									continue;
								case 21:
									goto IL_01d6;
								case 2:
									goto IL_021e;
								case 8:
									goto IL_0258;
								case 5:
									goto IL_0260;
								case 17:
									goto IL_027b;
								case 16:
									goto IL_0289;
								case 11:
								case 24:
									goto IL_029c;
								case 18:
									goto IL_02a6;
								case 15:
									goto IL_02d7;
								case 22:
									goto IL_0310;
								case 13:
									goto IL_0317;
								case 4:
								case 6:
									goto IL_0328;
								case 10:
									goto IL_0332;
								case 23:
									goto IL_0352;
								case 9:
									goto IL_035d;
								case 1:
								case 20:
									goto IL_0373;
									IL_01ad:
									num4 = num8;
									num2++;
									num = 1;
									num7 = 1;
									goto IL_0373;
								}
								break;
							}
							break;
						}
						num = 8;
						num7 = 8;
						goto IL_0258;
						IL_01d6:
						if (bigInteger.data[bigInteger.dataLength - 1] == 0)
						{
							bigInteger.dataLength--;
							num = 4;
							num7 = 4;
							goto IL_0328;
						}
						num = 17;
						num7 = 17;
						goto IL_027b;
						IL_0214:
						return bigInteger;
						IL_021e:
						if (((int)bigInteger.data[num6] & int.MinValue) != ((int)bigInteger_0.data[num6] & int.MinValue))
						{
							num = 22;
							num7 = 22;
							goto IL_0310;
						}
						goto IL_0214;
						IL_0258:
						num = 5;
						num7 = 5;
						goto IL_0260;
						IL_0260:
						if (num4 != 0)
						{
							num = 16;
							num7 = 16;
							goto IL_0289;
						}
						goto IL_0328;
						IL_027b:
						num6 = 69;
						num = 15;
						num7 = 15;
						goto IL_02d7;
						IL_0289:
						num5 = bigInteger.dataLength;
						num = 24;
						num7 = 24;
						goto IL_029c;
						IL_029c:
						num = 18;
						num7 = 18;
						goto IL_02a6;
						IL_02a6:
						if (num5 < 70)
						{
							bigInteger.data[num5] = uint.MaxValue;
							num5++;
							num = 11;
							num7 = 11;
							goto IL_029c;
						}
						num = 13;
						num7 = 13;
						goto IL_0317;
						IL_02d7:
						if (((int)bigInteger_0.data[69] & int.MinValue) != ((int)bigInteger_1.data[69] & int.MinValue))
						{
							num = 23;
							num7 = 23;
							goto IL_0352;
						}
						goto IL_0214;
						IL_0310:
						throw new ArithmeticException();
						IL_0317:
						bigInteger.dataLength = 70;
						num = 6;
						num7 = 6;
						goto IL_0328;
						IL_0328:
						num = 10;
						num7 = 10;
						goto IL_0332;
						IL_0332:
						if (bigInteger.dataLength > 1)
						{
							num = 9;
							num7 = 9;
							goto IL_035d;
						}
						goto IL_027b;
						IL_0352:
						num = 2;
						num7 = 2;
						goto IL_021e;
						IL_035d:
						num = 21;
						num7 = 21;
						goto IL_01d6;
					}
					break;
				}
			}
		}

		public static BigInteger operator --(BigInteger bigInteger_0)
		{
			int num;
			num = 18;
			int num2;
			num2 = 0;
			long num3;
			num3 = 0L;
			BigInteger bigInteger;
			bigInteger = new BigInteger(bigInteger_0);
			bool flag;
			flag = true;
			int num4;
			num4 = 0;
			while (flag && num4 < 70)
			{
				num3 = bigInteger.data[num4];
				num3--;
				bigInteger.data[num4] = (uint)(num3 & uint.MaxValue);
				if (num3 >= 0)
				{
					flag = false;
				}
				num4++;
			}
			if (num4 > bigInteger.dataLength)
			{
				bigInteger.dataLength = num4;
			}
			while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0)
			{
				bigInteger.dataLength--;
			}
			num2 = 69;
			if ((bigInteger_0.data[69] & 2147483648u) != 0 && ((int)bigInteger.data[num2] & int.MinValue) != ((int)bigInteger_0.data[num2] & int.MinValue))
			{
				throw new ArithmeticException("Underflow in --.");
			}
			return bigInteger;
		}

		public static BigInteger operator *(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 17;
			int num3;
			num3 = 0;
			BigInteger bigInteger;
			bigInteger = null;
			ulong num4;
			num4 = 0uL;
			int num5;
			num5 = 0;
			int num6;
			num6 = 0;
			bool flag;
			flag = false;
			int num7;
			num7 = 0;
			int num8;
			num8 = 69;
			bool flag2;
			flag2 = false;
			bool flag3;
			flag3 = false;
			num3 = 16;
			try
			{
				num3 = 0;
				if ((bigInteger_0.data[num8] & 2147483648u) != 0)
				{
					num3 = 5;
					flag2 = true;
					bigInteger_0 = -bigInteger_0;
					num3 = 4;
				}
				num3 = 2;
				if ((bigInteger_1.data[num8] & 2147483648u) != 0)
				{
					num3 = 3;
					flag3 = true;
					bigInteger_1 = -bigInteger_1;
					num3 = 6;
				}
				num3 = 1;
			}
			catch (Exception)
			{
			}
			bigInteger = new BigInteger();
			num3 = 27;
			try
			{
				bool flag4;
				flag4 = true;
				bool flag6;
				flag6 = true;
				while (true)
				{
					IL_0098:
					int num9;
					num9 = 0;
					num3 = 3;
					int num10;
					num10 = 3;
					bool flag5;
					flag5 = true;
					bool flag7;
					flag7 = true;
					while (true)
					{
						IL_00aa:
						num3 = 8;
						num10 = 8;
						while (true)
						{
							switch ((num9 >= bigInteger_0.dataLength) ? 13 : 6)
							{
							case 9:
								break;
							default:
								goto IL_0098;
							case 3:
							case 10:
								goto IL_00aa;
							case 6:
								if (bigInteger_0.data[num9] != 0)
								{
									num3 = 5;
									num10 = 5;
									goto case 5;
								}
								goto case 7;
							case 5:
								num4 = 0uL;
								num5 = 0;
								num6 = num9;
								num3 = 4;
								num10 = 4;
								goto case 2;
							case 11:
								if (num5 < bigInteger_1.dataLength)
								{
									ulong num2;
									num2 = (ulong)((long)bigInteger_0.data[num9] * (long)bigInteger_1.data[num5] + bigInteger.data[num6]) + num4;
									bigInteger.data[num6] = (uint)(num2 & uint.MaxValue);
									num4 = num2 >> 32;
									num5++;
									num6++;
									num3 = 2;
									num10 = 2;
									goto case 2;
								}
								num3 = 0;
								num10 = 0;
								goto case 0;
							case 2:
							case 4:
								num3 = 11;
								num10 = 11;
								goto case 11;
							case 0:
								num3 = 12;
								num10 = 12;
								goto case 12;
							case 12:
								if (num4 != 0)
								{
									num3 = 1;
									num10 = 1;
									goto case 1;
								}
								goto case 7;
							case 1:
								bigInteger.data[num9 + bigInteger_1.dataLength] = (uint)num4;
								num3 = 7;
								num10 = 7;
								goto case 7;
							case 7:
								num9++;
								num3 = 10;
								num10 = 10;
								goto IL_00aa;
							case 13:
								num3 = 9;
								num10 = 9;
								break;
							case 8:
								continue;
							}
							break;
						}
						break;
					}
					break;
				}
			}
			catch (Exception)
			{
				throw new ArithmeticException("Multiplication overflow.");
			}
			bigInteger.dataLength = bigInteger_0.dataLength + bigInteger_1.dataLength;
			num3 = 24;
			if (bigInteger.dataLength > 70)
			{
				num3 = 23;
				bigInteger.dataLength = 70;
				num3 = 2;
			}
			while (true)
			{
				num3 = 3;
				if (bigInteger.dataLength <= 1)
				{
					break;
				}
				num3 = 13;
				num3 = 25;
				if (bigInteger.data[bigInteger.dataLength - 1] == 0)
				{
					bigInteger.dataLength--;
					num3 = 12;
					continue;
				}
				num3 = 26;
				break;
			}
			num3 = 28;
			if ((bigInteger.data[num8] & 2147483648u) != 0)
			{
				num3 = 20;
				num3 = 9;
				if (flag2 != flag3)
				{
					num3 = 17;
					num3 = 10;
					if (bigInteger.data[num8] == 2147483648u)
					{
						num3 = 19;
						num3 = 18;
						if (bigInteger.dataLength == 1)
						{
							num3 = 1;
							return bigInteger;
						}
						flag = true;
						num7 = 0;
						num3 = 8;
						while (true)
						{
							num3 = 14;
							if (!(num7 < bigInteger.dataLength - 1 && flag))
							{
								break;
							}
							num3 = 11;
							if (bigInteger.data[num7] != 0)
							{
								num3 = 15;
								flag = false;
								num3 = 7;
							}
							num7++;
							num3 = 4;
						}
						num3 = 6;
						num3 = 0;
						if (flag)
						{
							num3 = 21;
							return bigInteger;
						}
					}
				}
				throw new ArithmeticException("Multiplication overflow.");
			}
			num3 = 5;
			if (flag2 != flag3)
			{
				num3 = 22;
				return -bigInteger;
			}
			return bigInteger;
		}

		public static BigInteger operator <<(BigInteger bigInteger_0, int int_0)
		{
			BigInteger bigInteger;
			bigInteger = new BigInteger(bigInteger_0);
			bigInteger.dataLength = smethod_0(bigInteger.data, int_0);
			return bigInteger;
		}

		private static int smethod_0(uint[] uint_0, int int_0)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			ulong num3;
			num3 = 0uL;
			int num4;
			num4 = 0;
			int num5;
			num5 = 32;
			int num6;
			num6 = uint_0.Length;
			num = 12;
			int num7;
			num7 = 12;
			while (true)
			{
				bool flag;
				flag = true;
				while (true)
				{
					IL_0255:
					num = 6;
					num7 = 6;
					bool flag2;
					flag2 = true;
					while (true)
					{
						if (num6 > 1)
						{
							num = 1;
							num7 = 1;
							goto IL_023b;
						}
						goto IL_0231;
						IL_0050:
						if (uint_0[num6 - 1] == 0)
						{
							break;
						}
						num = 19;
						num7 = 19;
						goto IL_0231;
						IL_0231:
						while (true)
						{
							//IL_0231:
							num2 = int_0;
							num = 16;
							num7 = 16;
							bool flag3;
							flag3 = true;
							while (true)
							{
								IL_0088:
								num = 11;
								num7 = 11;
								while (true)
								{
									switch ((num2 <= 0) ? 17 : 9)
									{
									case 6:
										break;
									case 13:
										goto IL_0050;
									case 8:
									case 16:
										goto IL_0088;
									case 9:
										if (num2 < num5)
										{
											num = 15;
											num7 = 15;
											goto case 15;
										}
										goto case 3;
									case 15:
										num5 = num2;
										num = 3;
										num7 = 3;
										goto case 3;
									case 3:
										num3 = 0uL;
										num4 = 0;
										num = 4;
										num7 = 4;
										goto case 4;
									case 2:
										if (num4 < num6)
										{
											ulong num8;
											num8 = (ulong)uint_0[num4] << num5;
											num8 |= num3;
											uint_0[num4] = (uint)(num8 & uint.MaxValue);
											num3 = num8 >> 32;
											num4++;
											num = 18;
											num7 = 18;
											goto case 4;
										}
										num = 14;
										num7 = 14;
										goto case 14;
									case 4:
									case 18:
										num = 2;
										num7 = 2;
										goto case 2;
									case 14:
										num = 10;
										num7 = 10;
										goto case 10;
									case 10:
										if (num3 != 0)
										{
											num = 0;
											num7 = 0;
											goto case 0;
										}
										goto case 20;
									case 0:
										num = 5;
										num7 = 5;
										goto case 5;
									case 5:
										if (num6 + 1 <= uint_0.Length)
										{
											num = 7;
											num7 = 7;
											goto case 7;
										}
										goto case 20;
									case 7:
										uint_0[num6] = (uint)num3;
										num6++;
										num = 20;
										num7 = 20;
										goto case 20;
									case 20:
										num2 -= num5;
										num = 8;
										num7 = 8;
										goto IL_0088;
									default:
										num5 = 32;
										num6 = uint_0.Length;
										num = 12;
										num7 = 12;
										goto IL_0255;
									case 17:
										return num6;
									case 11:
										continue;
									case 19:
										goto IL_0231;
									case 1:
										goto IL_023b;
									case 12:
									case 21:
										goto IL_0255;
									}
									break;
								}
								break;
							}
							break;
						}
						continue;
						IL_023b:
						num = 13;
						num7 = 13;
						goto IL_0050;
					}
					break;
				}
				num6--;
				num = 21;
				num7 = 21;
			}
		}

		public static BigInteger operator >>(BigInteger bigInteger_0, int int_0)
		{
			int num;
			num = 0;
			uint num2;
			num2 = 0u;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			bool flag;
			flag = true;
			bool flag7;
			flag7 = true;
			while (true)
			{
				IL_0012:
				BigInteger bigInteger;
				bigInteger = new BigInteger(bigInteger_0);
				bigInteger.dataLength = smethod_1(bigInteger.data, int_0);
				num = 3;
				int num5;
				num5 = 3;
				bool flag2;
				flag2 = true;
				bool flag8;
				flag8 = true;
				while (true)
				{
					IL_003d:
					if ((bigInteger_0.data[69] & 2147483648u) != 0)
					{
						num = 9;
						num5 = 9;
						bool flag3;
						flag3 = true;
						bool flag9;
						flag9 = true;
						while (true)
						{
							IL_006a:
							num4 = 69;
							num = 2;
							num5 = 2;
							while (true)
							{
								bool flag10;
								flag10 = true;
								while (true)
								{
									IL_0082:
									num = 1;
									num5 = 1;
									bool flag4;
									flag4 = true;
									while (num4 < bigInteger.dataLength)
									{
										num = 12;
										num5 = 12;
										bool flag5;
										flag5 = true;
										bool flag11;
										flag11 = true;
										while (true)
										{
											IL_00a1:
											num2 = 2147483648u;
											num3 = 0;
											num = 6;
											num5 = 6;
											bool flag6;
											flag6 = true;
											bool flag12;
											flag12 = true;
											while (true)
											{
												IL_00b8:
												num = 7;
												num5 = 7;
												while (true)
												{
													switch ((num3 >= 32) ? 4 : 11)
													{
													case 3:
														goto IL_003d;
													case 9:
														goto IL_006a;
													case 0:
													case 2:
														goto IL_0082;
													case 12:
														goto IL_00a1;
													case 6:
													case 10:
														goto IL_00b8;
													case 11:
														if ((bigInteger.data[bigInteger.dataLength - 1] & num2) == 0)
														{
															num = 5;
															num5 = 5;
															goto case 5;
														}
														goto case 4;
													case 5:
														bigInteger.data[bigInteger.dataLength - 1] |= num2;
														num2 >>= 1;
														num3++;
														num = 10;
														num5 = 10;
														goto IL_00b8;
													case 4:
														bigInteger.dataLength = 70;
														num = 8;
														num5 = 8;
														goto IL_0200;
													case 7:
														continue;
													case 1:
														goto IL_01bd;
													case 8:
														goto IL_0200;
													}
													break;
												}
												break;
											}
											break;
										}
										goto IL_0012;
										IL_01bd:;
									}
									break;
								}
								bigInteger.data[num4] = uint.MaxValue;
								num4--;
								num = 0;
								num5 = 0;
							}
						}
					}
					goto IL_0200;
					IL_0200:
					return bigInteger;
				}
			}
		}

		private static int smethod_1(uint[] uint_0, int int_0)
		{
			int num;
			num = 0;
			ulong num2;
			num2 = 0uL;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 32;
			int num6;
			num6 = 0;
			int num7;
			num7 = uint_0.Length;
			num = 13;
			int num8;
			num8 = 13;
			while (true)
			{
				bool flag;
				flag = true;
				while (true)
				{
					IL_026e:
					num = 1;
					num8 = 1;
					bool flag2;
					flag2 = true;
					while (true)
					{
						if (num7 > 1)
						{
							num = 2;
							num8 = 2;
							goto IL_0254;
						}
						goto IL_024a;
						IL_0053:
						if (uint_0[num7 - 1] == 0)
						{
							break;
						}
						num = 16;
						num8 = 16;
						goto IL_024a;
						IL_024a:
						while (true)
						{
							//IL_024a:
							num4 = int_0;
							num = 17;
							num8 = 17;
							bool flag3;
							flag3 = true;
							while (true)
							{
								IL_008b:
								num = 11;
								num8 = 11;
								while (true)
								{
									switch ((num4 <= 0) ? 7 : 12)
									{
									case 1:
										break;
									case 20:
										goto IL_0053;
									case 0:
									case 17:
										goto IL_008b;
									case 12:
										if (num4 < num5)
										{
											num = 10;
											num8 = 10;
											goto case 10;
										}
										goto case 22;
									case 10:
										num5 = num4;
										num6 = 32 - num5;
										num = 22;
										num8 = 22;
										goto case 22;
									case 22:
										num2 = 0uL;
										num3 = num7 - 1;
										num = 15;
										num8 = 15;
										goto case 4;
									case 19:
										if (num3 >= 0)
										{
											ulong num9;
											num9 = (ulong)uint_0[num3] >> num5;
											num9 |= num2;
											num2 = (ulong)uint_0[num3] << num6;
											uint_0[num3] = (uint)num9;
											num3--;
											num = 4;
											num8 = 4;
											goto case 4;
										}
										num = 14;
										num8 = 14;
										goto case 14;
									case 4:
									case 15:
										num = 19;
										num8 = 19;
										goto case 19;
									case 14:
										num4 -= num5;
										num = 0;
										num8 = 0;
										goto IL_008b;
									default:
										num5 = 32;
										num6 = 0;
										num7 = uint_0.Length;
										num = 13;
										num8 = 13;
										goto IL_026e;
									case 7:
										num = 6;
										num8 = 6;
										goto case 6;
									case 3:
										if (num7 > 1)
										{
											num = 9;
											num8 = 9;
											goto case 9;
										}
										goto case 18;
									case 9:
										num = 8;
										num8 = 8;
										goto case 8;
									case 8:
										if (uint_0[num7 - 1] == 0)
										{
											num7--;
											num = 21;
											num8 = 21;
											goto case 6;
										}
										num = 18;
										num8 = 18;
										goto case 18;
									case 6:
									case 21:
										num = 3;
										num8 = 3;
										goto case 3;
									case 18:
										return num7;
									case 11:
										continue;
									case 16:
										goto IL_024a;
									case 2:
										goto IL_0254;
									case 5:
									case 13:
										goto IL_026e;
									}
									break;
								}
								break;
							}
							break;
						}
						continue;
						IL_0254:
						num = 20;
						num8 = 20;
						goto IL_0053;
					}
					break;
				}
				num7--;
				num = 5;
				num8 = 5;
			}
		}

		public static BigInteger operator ~(BigInteger bigInteger_0)
		{
			BigInteger bigInteger;
			bigInteger = new BigInteger(bigInteger_0);
			for (int i = 0; i < 70; i++)
			{
				bigInteger.data[i] = ~bigInteger_0.data[i];
			}
			bigInteger.dataLength = 70;
			while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0)
			{
				bigInteger.dataLength--;
			}
			return bigInteger;
		}

		public static BigInteger operator -(BigInteger bigInteger_0)
		{
			int num;
			num = 9;
			BigInteger bigInteger;
			bigInteger = null;
			long num2;
			num2 = 0L;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			if (bigInteger_0.dataLength == 1 && bigInteger_0.data[0] == 0)
			{
				return new BigInteger();
			}
			bigInteger = new BigInteger(bigInteger_0);
			for (num4 = 0; num4 < 70; num4++)
			{
				bigInteger.data[num4] = ~bigInteger_0.data[num4];
			}
			num2 = 1L;
			num3 = 0;
			while (num2 != 0L && num3 < 70)
			{
				long num5;
				num5 = bigInteger.data[num3];
				num5++;
				bigInteger.data[num3] = (uint)(num5 & uint.MaxValue);
				num2 = num5 >> 32;
				num3++;
			}
			if (((int)bigInteger_0.data[69] & int.MinValue) == ((int)bigInteger.data[69] & int.MinValue))
			{
				throw new ArithmeticException("Overflow in negation.\n");
			}
			bigInteger.dataLength = 70;
			while (bigInteger.dataLength > 1 && bigInteger.data[bigInteger.dataLength - 1] == 0)
			{
				bigInteger.dataLength--;
			}
			return bigInteger;
		}

		public static bool operator ==(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			return bigInteger_0.Equals(bigInteger_1);
		}

		public static bool operator !=(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			return !bigInteger_0.Equals(bigInteger_1);
		}

		public override bool Equals(object object_0)
		{
			int num;
			num = 0;
			BigInteger bigInteger;
			bigInteger = (BigInteger)object_0;
			if (dataLength != bigInteger.dataLength)
			{
				return false;
			}
			for (num = 0; num < dataLength; num++)
			{
				if (data[num] != bigInteger.data[num])
				{
					return false;
				}
			}
			return true;
		}

		public override int GetHashCode()
		{
			return ToString().GetHashCode();
		}

		public static bool operator >(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_027d:
				int num;
				num = 69;
				int num2;
				num2 = 4;
				int num3;
				num3 = 4;
				bool flag3;
				flag3 = true;
				while (true)
				{
					if ((bigInteger_0.data[69] & 2147483648u) != 0)
					{
						num2 = 3;
						num3 = 3;
						goto IL_0268;
					}
					goto IL_0064;
					IL_003e:
					if ((bigInteger_1.data[num] & 2147483648u) != 0)
					{
						goto IL_0064;
					}
					num2 = 19;
					num3 = 19;
					goto IL_0262;
					IL_0064:
					num2 = 1;
					num3 = 1;
					bool flag2;
					flag2 = true;
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_0072:
						if (((int)bigInteger_0.data[num] & int.MinValue) == 0)
						{
							num2 = 8;
							num3 = 8;
							goto IL_024c;
						}
						goto IL_00bc;
						IL_0096:
						if (((int)bigInteger_1.data[num] & int.MinValue) == 0)
						{
							goto IL_00bc;
						}
						num2 = 11;
						num3 = 11;
						goto IL_0246;
						IL_00bc:
						num2 = 15;
						num3 = 15;
						while (true)
						{
							int num4;
							switch ((bigInteger_0.dataLength <= bigInteger_1.dataLength) ? 14 : 2)
							{
							case 4:
								break;
							case 9:
								goto IL_003e;
							case 1:
								goto IL_0072;
							case 20:
								goto IL_0096;
							case 2:
								num4 = bigInteger_0.dataLength;
								goto IL_022c;
							case 14:
								num2 = 12;
								num3 = 12;
								goto case 12;
							case 12:
								num4 = bigInteger_1.dataLength;
								goto IL_022c;
							case 18:
								if (num >= 0)
								{
									num2 = 6;
									num3 = 6;
									goto case 6;
								}
								goto case 7;
							case 6:
								num2 = 16;
								num3 = 16;
								goto case 16;
							case 16:
								if (bigInteger_0.data[num] == bigInteger_1.data[num])
								{
									num--;
									num2 = 5;
									num3 = 5;
									goto case 5;
								}
								num2 = 7;
								num3 = 7;
								goto case 7;
							case 5:
							case 13:
								num2 = 18;
								num3 = 18;
								goto case 18;
							case 7:
								num2 = 21;
								num3 = 21;
								goto case 21;
							case 21:
								if (num >= 0)
								{
									num2 = 10;
									num3 = 10;
									goto case 10;
								}
								return false;
							case 10:
								num2 = 17;
								num3 = 17;
								goto case 17;
							case 17:
								if (bigInteger_0.data[num] > bigInteger_1.data[num])
								{
									num2 = 0;
									num3 = 0;
									goto case 0;
								}
								return false;
							case 0:
								return true;
							case 15:
								continue;
							case 11:
								goto IL_0246;
							case 8:
								goto IL_024c;
							case 19:
								goto IL_0262;
							case 3:
								goto IL_0268;
							default:
								goto IL_027d;
								IL_022c:
								num = num4 - 1;
								num2 = 13;
								num3 = 13;
								goto case 5;
							}
							break;
						}
						break;
						IL_0246:
						return true;
						IL_024c:
						num2 = 20;
						num3 = 20;
						goto IL_0096;
					}
					continue;
					IL_0262:
					return false;
					IL_0268:
					num2 = 9;
					num3 = 9;
					goto IL_003e;
				}
			}
		}

		public static bool operator <(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_027d:
				int num;
				num = 69;
				int num2;
				num2 = 4;
				int num3;
				num3 = 4;
				bool flag3;
				flag3 = true;
				while (true)
				{
					if ((bigInteger_0.data[69] & 2147483648u) != 0)
					{
						num2 = 3;
						num3 = 3;
						goto IL_0268;
					}
					goto IL_0064;
					IL_003e:
					if ((bigInteger_1.data[num] & 2147483648u) != 0)
					{
						goto IL_0064;
					}
					num2 = 19;
					num3 = 19;
					goto IL_0262;
					IL_0064:
					num2 = 1;
					num3 = 1;
					bool flag2;
					flag2 = true;
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_0072:
						if (((int)bigInteger_0.data[num] & int.MinValue) == 0)
						{
							num2 = 8;
							num3 = 8;
							goto IL_024c;
						}
						goto IL_00bc;
						IL_0096:
						if (((int)bigInteger_1.data[num] & int.MinValue) == 0)
						{
							goto IL_00bc;
						}
						num2 = 11;
						num3 = 11;
						goto IL_0246;
						IL_00bc:
						num2 = 15;
						num3 = 15;
						while (true)
						{
							int num4;
							switch ((bigInteger_0.dataLength <= bigInteger_1.dataLength) ? 14 : 2)
							{
							case 4:
								break;
							case 9:
								goto IL_003e;
							case 1:
								goto IL_0072;
							case 20:
								goto IL_0096;
							case 2:
								num4 = bigInteger_0.dataLength;
								goto IL_022c;
							case 14:
								num2 = 12;
								num3 = 12;
								goto case 12;
							case 12:
								num4 = bigInteger_1.dataLength;
								goto IL_022c;
							case 18:
								if (num >= 0)
								{
									num2 = 6;
									num3 = 6;
									goto case 6;
								}
								goto case 7;
							case 6:
								num2 = 16;
								num3 = 16;
								goto case 16;
							case 16:
								if (bigInteger_0.data[num] == bigInteger_1.data[num])
								{
									num--;
									num2 = 5;
									num3 = 5;
									goto case 5;
								}
								num2 = 7;
								num3 = 7;
								goto case 7;
							case 5:
							case 13:
								num2 = 18;
								num3 = 18;
								goto case 18;
							case 7:
								num2 = 21;
								num3 = 21;
								goto case 21;
							case 21:
								if (num >= 0)
								{
									num2 = 10;
									num3 = 10;
									goto case 10;
								}
								return false;
							case 10:
								num2 = 17;
								num3 = 17;
								goto case 17;
							case 17:
								if (bigInteger_0.data[num] < bigInteger_1.data[num])
								{
									num2 = 0;
									num3 = 0;
									goto case 0;
								}
								return false;
							case 0:
								return true;
							case 15:
								continue;
							case 11:
								goto IL_0246;
							case 8:
								goto IL_024c;
							case 19:
								goto IL_0262;
							case 3:
								goto IL_0268;
							default:
								goto IL_027d;
								IL_022c:
								num = num4 - 1;
								num2 = 13;
								num3 = 13;
								goto case 5;
							}
							break;
						}
						break;
						IL_0246:
						return false;
						IL_024c:
						num2 = 20;
						num3 = 20;
						goto IL_0096;
					}
					continue;
					IL_0262:
					return true;
					IL_0268:
					num2 = 9;
					num3 = 9;
					goto IL_003e;
				}
			}
		}

		public static bool operator >=(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			if (!(bigInteger_0 == bigInteger_1))
			{
				return bigInteger_0 > bigInteger_1;
			}
			return true;
		}

		public static bool operator <=(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			if (!(bigInteger_0 == bigInteger_1))
			{
				return bigInteger_0 < bigInteger_1;
			}
			return true;
		}

		private static void smethod_2(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2, BigInteger bigInteger_3)
		{
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			ulong num;
			num = 0uL;
			int num11;
			num11 = 0;
			BigInteger bigInteger3;
			bigInteger3 = null;
			int num12;
			num12 = 0;
			int num13;
			num13 = 0;
			bool flag;
			flag = false;
			int num14;
			num14 = 0;
			int num15;
			num15 = 0;
			ulong num16;
			num16 = 0uL;
			ulong num17;
			num17 = 0uL;
			int num18;
			num18 = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			uint[] array;
			array = null;
			ulong num4;
			num4 = 0uL;
			uint[] array2;
			array2 = new uint[70];
			int num5;
			num5 = bigInteger_0.dataLength + 1;
			uint[] array3;
			array3 = new uint[num5];
			uint num6;
			num6 = 2147483648u;
			uint num7;
			num7 = bigInteger_1.data[bigInteger_1.dataLength - 1];
			int num8;
			num8 = 0;
			int num9;
			num9 = 0;
			while (num6 != 0 && (num7 & num6) == 0)
			{
				num8++;
				num6 >>= 1;
			}
			for (num18 = 0; num18 < bigInteger_0.dataLength; num18++)
			{
				array3[num18] = bigInteger_0.data[num18];
			}
			smethod_0(array3, num8);
			bigInteger_1 <<= num8;
			num15 = num5 - bigInteger_1.dataLength;
			num14 = num5 - 1;
			num16 = bigInteger_1.data[bigInteger_1.dataLength - 1];
			num4 = bigInteger_1.data[bigInteger_1.dataLength - 2];
			num3 = bigInteger_1.dataLength + 1;
			array = new uint[num3];
			while (num15 > 0)
			{
				ulong num10;
				num10 = ((ulong)array3[num14] << 32) + array3[num14 - 1];
				num = num10 / num16;
				num17 = num10 % num16;
				flag = false;
				while (!flag)
				{
					flag = true;
					if (num == 4294967296L || num * num4 > (num17 << 32) + array3[num14 - 2])
					{
						num--;
						num17 += num16;
						if (num17 < 4294967296L)
						{
							flag = false;
						}
					}
				}
				for (num2 = 0; num2 < num3; num2++)
				{
					array[num2] = array3[num14 - num2];
				}
				bigInteger2 = new BigInteger(array);
				for (bigInteger = bigInteger_1 * (long)num; bigInteger > bigInteger2; bigInteger -= bigInteger_1)
				{
					num--;
				}
				bigInteger3 = bigInteger2 - bigInteger;
				for (num12 = 0; num12 < num3; num12++)
				{
					array3[num14 - num12] = bigInteger3.data[bigInteger_1.dataLength - num12];
				}
				array2[num9++] = (uint)num;
				num14--;
				num15--;
			}
			bigInteger_2.dataLength = num9;
			num11 = 0;
			num13 = bigInteger_2.dataLength - 1;
			while (num13 >= 0)
			{
				bigInteger_2.data[num11] = array2[num13];
				num13--;
				num11++;
			}
			for (; num11 < 70; num11++)
			{
				bigInteger_2.data[num11] = 0u;
			}
			while (bigInteger_2.dataLength > 1 && bigInteger_2.data[bigInteger_2.dataLength - 1] == 0)
			{
				bigInteger_2.dataLength--;
			}
			if (bigInteger_2.dataLength == 0)
			{
				bigInteger_2.dataLength = 1;
			}
			bigInteger_3.dataLength = smethod_1(array3, num8);
			for (num11 = 0; num11 < bigInteger_3.dataLength; num11++)
			{
				bigInteger_3.data[num11] = array3[num11];
			}
			for (; num11 < 70; num11++)
			{
				bigInteger_3.data[num11] = 0u;
			}
		}

		private static void smethod_3(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2, BigInteger bigInteger_3)
		{
			ulong num;
			num = 0uL;
			int num2;
			num2 = 0;
			ulong num3;
			num3 = 0uL;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			uint[] array;
			array = new uint[70];
			int num6;
			num6 = 0;
			for (int i = 0; i < 70; i++)
			{
				bigInteger_3.data[i] = bigInteger_0.data[i];
			}
			bigInteger_3.dataLength = bigInteger_0.dataLength;
			while (bigInteger_3.dataLength > 1 && bigInteger_3.data[bigInteger_3.dataLength - 1] == 0)
			{
				bigInteger_3.dataLength--;
			}
			num = bigInteger_1.data[0];
			num2 = bigInteger_3.dataLength - 1;
			num3 = bigInteger_3.data[num2];
			if (num3 >= num)
			{
				ulong num7;
				num7 = num3 / num;
				array[num6++] = (uint)num7;
				bigInteger_3.data[num2] = (uint)(num3 % num);
			}
			num2--;
			while (num2 >= 0)
			{
				num3 = ((ulong)bigInteger_3.data[num2 + 1] << 32) + bigInteger_3.data[num2];
				ulong num8;
				num8 = num3 / num;
				array[num6++] = (uint)num8;
				bigInteger_3.data[num2 + 1] = 0u;
				bigInteger_3.data[num2--] = (uint)(num3 % num);
			}
			bigInteger_2.dataLength = num6;
			num4 = 0;
			num5 = bigInteger_2.dataLength - 1;
			while (num5 >= 0)
			{
				bigInteger_2.data[num4] = array[num5];
				num5--;
				num4++;
			}
			for (; num4 < 70; num4++)
			{
				bigInteger_2.data[num4] = 0u;
			}
			while (bigInteger_2.dataLength > 1 && bigInteger_2.data[bigInteger_2.dataLength - 1] == 0)
			{
				bigInteger_2.dataLength--;
			}
			if (bigInteger_2.dataLength == 0)
			{
				bigInteger_2.dataLength = 1;
			}
			while (bigInteger_3.dataLength > 1 && bigInteger_3.data[bigInteger_3.dataLength - 1] == 0)
			{
				bigInteger_3.dataLength--;
			}
		}

		public static BigInteger operator /(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 0;
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			BigInteger bigInteger_2;
			bigInteger_2 = new BigInteger();
			int num2;
			num2 = 69;
			bool flag;
			flag = false;
			bool flag2;
			flag2 = false;
			num = 8;
			int num3;
			num3 = 8;
			bool flag3;
			flag3 = true;
			while (true)
			{
				IL_01e4:
				if ((bigInteger_0.data[69] & 2147483648u) != 0)
				{
					num = 7;
					num3 = 7;
					goto IL_0048;
				}
				goto IL_01db;
				IL_0048:
				bigInteger_0 = -bigInteger_0;
				flag2 = true;
				num = 2;
				num3 = 2;
				goto IL_01db;
				IL_01db:
				while (true)
				{
					//IL_01db:
					num = 11;
					num3 = 11;
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_0072:
						if ((bigInteger_1.data[num2] & 2147483648u) != 0)
						{
							num = 0;
							num3 = 0;
							goto IL_0094;
						}
						goto IL_01c7;
						IL_0094:
						bigInteger_1 = -bigInteger_1;
						flag = true;
						num = 10;
						num3 = 10;
						goto IL_01c7;
						IL_01c7:
						while (true)
						{
							//IL_01c7:
							num = 3;
							num3 = 3;
							while (true)
							{
								switch ((bigInteger_0 < bigInteger_1) ? 13 : 6)
								{
								case 7:
									break;
								case 11:
									goto IL_0072;
								case 0:
									goto IL_0094;
								default:
									bigInteger = new BigInteger();
									bigInteger_2 = new BigInteger();
									num2 = 69;
									flag = false;
									flag2 = false;
									num = 8;
									num3 = 8;
									goto IL_01e4;
								case 6:
									if (bigInteger_1.dataLength == 1)
									{
										num = 12;
										num3 = 12;
										goto case 12;
									}
									smethod_2(bigInteger_0, bigInteger_1, bigInteger, bigInteger_2);
									num = 1;
									num3 = 1;
									goto case 1;
								case 12:
									smethod_3(bigInteger_0, bigInteger_1, bigInteger, bigInteger_2);
									num = 5;
									num3 = 5;
									goto case 1;
								case 1:
								case 5:
									num = 4;
									num3 = 4;
									goto case 4;
								case 4:
									if (flag2 != flag)
									{
										num = 9;
										num3 = 9;
										goto case 9;
									}
									return bigInteger;
								case 9:
									return -bigInteger;
								case 13:
									return bigInteger;
								case 3:
									continue;
								case 10:
									goto IL_01c7;
								case 2:
									goto IL_01db;
								case 8:
									goto IL_01e4;
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				goto IL_0048;
			}
		}

		public static BigInteger operator %(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 0;
			BigInteger bigInteger_2;
			bigInteger_2 = new BigInteger();
			BigInteger bigInteger;
			bigInteger = new BigInteger(bigInteger_0);
			int num2;
			num2 = 69;
			bool flag;
			flag = false;
			num = 8;
			int num3;
			num3 = 8;
			bool flag2;
			flag2 = true;
			while (true)
			{
				IL_01d6:
				if ((bigInteger_0.data[69] & 2147483648u) != 0)
				{
					num = 7;
					num3 = 7;
					goto IL_0046;
				}
				goto IL_01cd;
				IL_0046:
				bigInteger_0 = -bigInteger_0;
				flag = true;
				num = 2;
				num3 = 2;
				goto IL_01cd;
				IL_01cd:
				while (true)
				{
					//IL_01cd:
					num = 11;
					num3 = 11;
					bool flag3;
					flag3 = true;
					while (true)
					{
						IL_0070:
						if ((bigInteger_1.data[num2] & 2147483648u) != 0)
						{
							num = 0;
							num3 = 0;
							goto IL_0092;
						}
						goto IL_01b9;
						IL_0092:
						bigInteger_1 = -bigInteger_1;
						num = 10;
						num3 = 10;
						goto IL_01b9;
						IL_01b9:
						while (true)
						{
							//IL_01b9:
							num = 3;
							num3 = 3;
							while (true)
							{
								switch ((bigInteger_0 < bigInteger_1) ? 13 : 6)
								{
								case 7:
									break;
								case 11:
									goto IL_0070;
								case 0:
									goto IL_0092;
								default:
									bigInteger_2 = new BigInteger();
									bigInteger = new BigInteger(bigInteger_0);
									num2 = 69;
									flag = false;
									num = 8;
									num3 = 8;
									goto IL_01d6;
								case 6:
									if (bigInteger_1.dataLength == 1)
									{
										num = 12;
										num3 = 12;
										goto case 12;
									}
									smethod_2(bigInteger_0, bigInteger_1, bigInteger_2, bigInteger);
									num = 1;
									num3 = 1;
									goto case 1;
								case 12:
									smethod_3(bigInteger_0, bigInteger_1, bigInteger_2, bigInteger);
									num = 5;
									num3 = 5;
									goto case 1;
								case 1:
								case 5:
									num = 4;
									num3 = 4;
									goto case 4;
								case 4:
									if (flag)
									{
										num = 9;
										num3 = 9;
										goto case 9;
									}
									return bigInteger;
								case 9:
									return -bigInteger;
								case 13:
									return bigInteger;
								case 3:
									continue;
								case 10:
									goto IL_01b9;
								case 2:
									goto IL_01cd;
								case 8:
									goto IL_01d6;
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				goto IL_0046;
			}
		}

		public static BigInteger operator &(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			num = 12;
			int num4;
			num4 = 12;
			while (true)
			{
				int num5;
				switch ((bigInteger_0.dataLength <= bigInteger_1.dataLength) ? 9 : 3)
				{
				default:
					bigInteger = new BigInteger();
					num = 12;
					num4 = 12;
					continue;
				case 3:
					num5 = bigInteger_0.dataLength;
					goto IL_0160;
				case 9:
					num = 4;
					num4 = 4;
					goto case 4;
				case 4:
					num5 = bigInteger_1.dataLength;
					goto IL_0160;
				case 13:
					if (num2 < num3)
					{
						uint num6;
						num6 = (bigInteger_0.data[num2] & bigInteger_1.data[num2]);
						bigInteger.data[num2] = num6;
						num2++;
						num = 8;
						num4 = 8;
						goto case 6;
					}
					num = 5;
					num4 = 5;
					goto case 5;
				case 6:
				case 8:
					num = 13;
					num4 = 13;
					goto case 13;
				case 5:
					bigInteger.dataLength = 70;
					num = 10;
					num4 = 10;
					goto case 7;
				case 1:
					if (bigInteger.dataLength <= 1)
					{
						break;
					}
					num = 11;
					num4 = 11;
					goto case 11;
				case 11:
					num = 0;
					num4 = 0;
					goto case 0;
				case 0:
					if (bigInteger.data[bigInteger.dataLength - 1] == 0)
					{
						bigInteger.dataLength--;
						num = 7;
						num4 = 7;
						goto case 7;
					}
					num = 2;
					num4 = 2;
					break;
				case 7:
				case 10:
					num = 1;
					num4 = 1;
					goto case 1;
				case 12:
					continue;
				case 2:
					break;
					IL_0160:
					num3 = num5;
					num2 = 0;
					num = 6;
					num4 = 6;
					goto case 6;
				}
				break;
			}
			return bigInteger;
		}

		public static BigInteger operator |(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			num = 12;
			int num4;
			num4 = 12;
			while (true)
			{
				int num5;
				switch ((bigInteger_0.dataLength <= bigInteger_1.dataLength) ? 9 : 3)
				{
				default:
					bigInteger = new BigInteger();
					num = 12;
					num4 = 12;
					continue;
				case 3:
					num5 = bigInteger_0.dataLength;
					goto IL_0160;
				case 9:
					num = 4;
					num4 = 4;
					goto case 4;
				case 4:
					num5 = bigInteger_1.dataLength;
					goto IL_0160;
				case 13:
					if (num2 < num3)
					{
						uint num6;
						num6 = (bigInteger_0.data[num2] | bigInteger_1.data[num2]);
						bigInteger.data[num2] = num6;
						num2++;
						num = 8;
						num4 = 8;
						goto case 6;
					}
					num = 5;
					num4 = 5;
					goto case 5;
				case 6:
				case 8:
					num = 13;
					num4 = 13;
					goto case 13;
				case 5:
					bigInteger.dataLength = 70;
					num = 10;
					num4 = 10;
					goto case 7;
				case 1:
					if (bigInteger.dataLength <= 1)
					{
						break;
					}
					num = 11;
					num4 = 11;
					goto case 11;
				case 11:
					num = 0;
					num4 = 0;
					goto case 0;
				case 0:
					if (bigInteger.data[bigInteger.dataLength - 1] == 0)
					{
						bigInteger.dataLength--;
						num = 7;
						num4 = 7;
						goto case 7;
					}
					num = 2;
					num4 = 2;
					break;
				case 7:
				case 10:
					num = 1;
					num4 = 1;
					goto case 1;
				case 12:
					continue;
				case 2:
					break;
					IL_0160:
					num3 = num5;
					num2 = 0;
					num = 6;
					num4 = 6;
					goto case 6;
				}
				break;
			}
			return bigInteger;
		}

		public static BigInteger operator ^(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			num = 12;
			int num4;
			num4 = 12;
			while (true)
			{
				int num5;
				switch ((bigInteger_0.dataLength <= bigInteger_1.dataLength) ? 9 : 3)
				{
				default:
					bigInteger = new BigInteger();
					num = 12;
					num4 = 12;
					continue;
				case 3:
					num5 = bigInteger_0.dataLength;
					goto IL_0160;
				case 9:
					num = 4;
					num4 = 4;
					goto case 4;
				case 4:
					num5 = bigInteger_1.dataLength;
					goto IL_0160;
				case 13:
					if (num2 < num3)
					{
						uint num6;
						num6 = (bigInteger_0.data[num2] ^ bigInteger_1.data[num2]);
						bigInteger.data[num2] = num6;
						num2++;
						num = 8;
						num4 = 8;
						goto case 6;
					}
					num = 5;
					num4 = 5;
					goto case 5;
				case 6:
				case 8:
					num = 13;
					num4 = 13;
					goto case 13;
				case 5:
					bigInteger.dataLength = 70;
					num = 10;
					num4 = 10;
					goto case 7;
				case 1:
					if (bigInteger.dataLength <= 1)
					{
						break;
					}
					num = 11;
					num4 = 11;
					goto case 11;
				case 11:
					num = 0;
					num4 = 0;
					goto case 0;
				case 0:
					if (bigInteger.data[bigInteger.dataLength - 1] == 0)
					{
						bigInteger.dataLength--;
						num = 7;
						num4 = 7;
						goto case 7;
					}
					num = 2;
					num4 = 2;
					break;
				case 7:
				case 10:
					num = 1;
					num4 = 1;
					goto case 1;
				case 12:
					continue;
				case 2:
					break;
					IL_0160:
					num3 = num5;
					num2 = 0;
					num = 6;
					num4 = 6;
					goto case 6;
				}
				break;
			}
			return bigInteger;
		}

		public BigInteger method_2(BigInteger bigInteger_0)
		{
			if (this > bigInteger_0)
			{
				return new BigInteger(this);
			}
			return new BigInteger(bigInteger_0);
		}

		public BigInteger method_3(BigInteger bigInteger_0)
		{
			if (this < bigInteger_0)
			{
				return new BigInteger(this);
			}
			return new BigInteger(bigInteger_0);
		}

		public BigInteger method_4()
		{
			if ((data[69] & 2147483648u) != 0)
			{
				return -this;
			}
			return new BigInteger(this);
		}

		public override string ToString()
		{
			return ToString(10);
		}

		public string ToString(int int_0)
		{
			int num;
			num = 1;
			BigInteger bigInteger;
			bigInteger = null;
			string text;
			text = null;
			char c;
			c = '\0';
			BigInteger bigInteger2;
			bigInteger2 = null;
			string text2;
			text2 = null;
			bool flag;
			flag = false;
			BigInteger bigInteger3;
			bigInteger3 = null;
			BigInteger bigInteger4;
			bigInteger4 = null;
			if (int_0 >= 2 && int_0 <= 36)
			{
				text2 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
				text = "";
				bigInteger = this;
				flag = false;
				if ((bigInteger.data[69] & 2147483648u) != 0)
				{
					flag = true;
					try
					{
						bigInteger = -bigInteger;
					}
					catch (Exception)
					{
					}
				}
				bigInteger3 = new BigInteger();
				bigInteger2 = new BigInteger();
				bigInteger4 = new BigInteger(int_0);
				if (bigInteger.dataLength == 1 && bigInteger.data[0] == 0)
				{
					text = "0";
				}
				else
				{
					while (bigInteger.dataLength > 1 || (bigInteger.dataLength == 1 && bigInteger.data[0] != 0))
					{
						smethod_3(bigInteger, bigInteger4, bigInteger3, bigInteger2);
						string text3;
						text3 = ((bigInteger2.data[0] >= 10) ? (text2[(int)(bigInteger2.data[0] - 10)] + text) : (bigInteger2.data[0] + text));
						text = text3;
						bigInteger = bigInteger3;
					}
					if (flag)
					{
						text = "-" + text;
					}
				}
				return text;
			}
			throw new ArgumentException("Radix must be >= 2 and <= 36");
		}

		public string ToHexString()
		{
			int num;
			num = 4;
			string text;
			text = data[dataLength - 1].ToString("X");
			for (int num2 = dataLength - 2; num2 >= 0; num2--)
			{
				text += data[num2].ToString("X8");
			}
			return text;
		}

		public BigInteger modPow(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			if ((bigInteger_0.data[69] & 2147483648u) != 0)
			{
				throw new ArithmeticException("Positive exponents only.");
			}
			BigInteger bigInteger;
			bigInteger = 1;
			bool flag;
			flag = false;
			BigInteger bigInteger2;
			if ((data[69] & 2147483648u) != 0)
			{
				bigInteger2 = -this % bigInteger_1;
				flag = true;
			}
			else
			{
				bigInteger2 = this % bigInteger_1;
			}
			if ((bigInteger_1.data[69] & 2147483648u) != 0)
			{
				bigInteger_1 = -bigInteger_1;
			}
			BigInteger bigInteger3;
			bigInteger3 = new BigInteger();
			int num;
			num = bigInteger_1.dataLength << 1;
			bigInteger3.data[num] = 1u;
			bigInteger3.dataLength = num + 1;
			bigInteger3 /= bigInteger_1;
			int num2;
			num2 = bigInteger_0.bitCount();
			int num3;
			num3 = 0;
			for (int i = 0; i < bigInteger_0.dataLength; i++)
			{
				uint num4;
				num4 = 1u;
				for (int j = 0; j < 32; j++)
				{
					if ((bigInteger_0.data[i] & num4) != 0)
					{
						bigInteger = method_0(bigInteger * bigInteger2, bigInteger_1, bigInteger3);
					}
					num4 <<= 1;
					bigInteger2 = method_0(bigInteger2 * bigInteger2, bigInteger_1, bigInteger3);
					if (bigInteger2.dataLength != 1 || bigInteger2.data[0] != 1)
					{
						num3++;
						if (num3 == num2)
						{
							break;
						}
						continue;
					}
					if (flag && (bigInteger_0.data[0] & 1) != 0)
					{
						return -bigInteger;
					}
					return bigInteger;
				}
			}
			if (flag && (bigInteger_0.data[0] & 1) != 0)
			{
				return -bigInteger;
			}
			return bigInteger;
		}

		private BigInteger method_0(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2)
		{
			BigInteger bigInteger;
			bigInteger = null;
			int num;
			num = 0;
			BigInteger bigInteger2;
			bigInteger2 = null;
			BigInteger bigInteger3;
			bigInteger3 = null;
			BigInteger bigInteger4;
			bigInteger4 = null;
			int num8;
			num8 = 0;
			int num9;
			num9 = 0;
			ulong num10;
			num10 = 0uL;
			int num11;
			num11 = 0;
			int num12;
			num12 = 0;
			int num13;
			num13 = 0;
			int num14;
			num14 = 0;
			int num15;
			num15 = bigInteger_1.dataLength;
			int num2;
			num2 = num15 + 1;
			int num3;
			num3 = num15 - 1;
			BigInteger bigInteger5;
			bigInteger5 = new BigInteger();
			int num4;
			num4 = num3;
			int num5;
			num5 = 0;
			while (num4 < bigInteger_0.dataLength)
			{
				bigInteger5.data[num5] = bigInteger_0.data[num4];
				num4++;
				num5++;
			}
			bigInteger5.dataLength = bigInteger_0.dataLength - num3;
			if (bigInteger5.dataLength <= 0)
			{
				bigInteger5.dataLength = 1;
			}
			bigInteger4 = bigInteger5 * bigInteger_2;
			bigInteger3 = new BigInteger();
			num8 = num2;
			num9 = 0;
			while (num8 < bigInteger4.dataLength)
			{
				bigInteger3.data[num9] = bigInteger4.data[num8];
				num8++;
				num9++;
			}
			bigInteger3.dataLength = bigInteger4.dataLength - num2;
			if (bigInteger3.dataLength <= 0)
			{
				bigInteger3.dataLength = 1;
			}
			bigInteger = new BigInteger();
			int num6;
			num6 = ((bigInteger_0.dataLength > num2) ? num2 : bigInteger_0.dataLength);
			num13 = num6;
			for (num14 = 0; num14 < num13; num14++)
			{
				bigInteger.data[num14] = bigInteger_0.data[num14];
			}
			bigInteger.dataLength = num13;
			bigInteger2 = new BigInteger();
			for (num12 = 0; num12 < bigInteger3.dataLength; num12++)
			{
				if (bigInteger3.data[num12] != 0)
				{
					num10 = 0uL;
					num11 = num12;
					num = 0;
					while (num < bigInteger_1.dataLength && num11 < num2)
					{
						ulong num7;
						num7 = (ulong)((long)bigInteger3.data[num12] * (long)bigInteger_1.data[num] + bigInteger2.data[num11]) + num10;
						bigInteger2.data[num11] = (uint)(num7 & uint.MaxValue);
						num10 = num7 >> 32;
						num++;
						num11++;
					}
					if (num11 < num2)
					{
						bigInteger2.data[num11] = (uint)num10;
					}
				}
			}
			bigInteger2.dataLength = num2;
			while (bigInteger2.dataLength > 1 && bigInteger2.data[bigInteger2.dataLength - 1] == 0)
			{
				bigInteger2.dataLength--;
			}
			bigInteger -= bigInteger2;
			if ((bigInteger.data[69] & 2147483648u) != 0)
			{
				BigInteger bigInteger6;
				bigInteger6 = new BigInteger();
				bigInteger6.data[num2] = 1u;
				bigInteger6.dataLength = num2 + 1;
				bigInteger += bigInteger6;
			}
			for (; bigInteger >= bigInteger_1; bigInteger -= bigInteger_1)
			{
			}
			return bigInteger;
		}

		public BigInteger method_5(BigInteger bigInteger_0)
		{
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			BigInteger bigInteger3;
			bigInteger3 = null;
			BigInteger bigInteger4;
			bigInteger4 = ((((int)data[69] & int.MinValue) == 0) ? this : (-this));
			bigInteger = bigInteger4;
			BigInteger bigInteger5;
			bigInteger5 = ((((int)bigInteger_0.data[69] & int.MinValue) == 0) ? bigInteger_0 : (-bigInteger_0));
			bigInteger3 = bigInteger5;
			bigInteger2 = bigInteger3;
			while (bigInteger.dataLength > 1 || (bigInteger.dataLength == 1 && bigInteger.data[0] != 0))
			{
				bigInteger2 = bigInteger;
				bigInteger = bigInteger3 % bigInteger;
				bigInteger3 = bigInteger2;
			}
			return bigInteger2;
		}

		public void genRandomBits(int int_0, Random random_0)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = int_0 >> 5;
			int num5;
			num5 = (int_0 & 0x1F);
			if (num5 != 0)
			{
				num4++;
			}
			if (num4 > 70)
			{
				throw new ArithmeticException("Number of required bits > maxLength.");
			}
			for (num2 = 0; num2 < num4; num2++)
			{
				data[num2] = (uint)(random_0.NextDouble() * 4294967296.0);
			}
			for (num3 = num4; num3 < 70; num3++)
			{
				data[num3] = 0u;
			}
			if (num5 != 0)
			{
				uint num6;
				num6 = (uint)(1 << num5 - 1);
				data[num4 - 1] |= num6;
				num6 = uint.MaxValue >> 32 - num5;
				data[num4 - 1] &= num6;
			}
			else
			{
				data[num4 - 1] |= 2147483648u;
			}
			dataLength = num4;
			if (dataLength == 0)
			{
				dataLength = 1;
			}
		}

		public int bitCount()
		{
			uint num;
			num = 0u;
			uint num2;
			num2 = 0u;
			int num3;
			num3 = 0;
			while (dataLength > 1 && data[dataLength - 1] == 0)
			{
				dataLength--;
			}
			num = data[dataLength - 1];
			num2 = 2147483648u;
			num3 = 32;
			while (num3 > 0 && (num & num2) == 0)
			{
				num3--;
				num2 >>= 1;
			}
			return num3 + (dataLength - 1 << 5);
		}

		public bool FermatLittleTest(int int_0)
		{
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			BigInteger bigInteger3;
			bigInteger3 = null;
			bool flag;
			flag = false;
			BigInteger bigInteger4;
			bigInteger4 = null;
			BigInteger bigInteger5;
			bigInteger5 = null;
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			Random random;
			random = null;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			BigInteger bigInteger6;
			bigInteger6 = ((((int)data[69] & int.MinValue) == 0) ? this : (-this));
			bigInteger = bigInteger6;
			if (bigInteger.dataLength == 1)
			{
				if (bigInteger.data[0] == 0 || bigInteger.data[0] == 1)
				{
					return false;
				}
				if (bigInteger.data[0] == 2 || bigInteger.data[0] == 3)
				{
					return true;
				}
			}
			if ((bigInteger.data[0] & 1) == 0)
			{
				return false;
			}
			num3 = bigInteger.bitCount();
			bigInteger3 = new BigInteger();
			bigInteger5 = bigInteger - new BigInteger(1L);
			random = new Random();
			for (num2 = 0; num2 < int_0; num2++)
			{
				flag = false;
				while (!flag)
				{
					for (num4 = 0; num4 < 2; num4 = (int)(random.NextDouble() * (double)num3))
					{
					}
					bigInteger3.genRandomBits(num4, random);
					num5 = bigInteger3.dataLength;
					if (num5 > 1 || (num5 == 1 && bigInteger3.data[0] != 1))
					{
						flag = true;
					}
				}
				bigInteger4 = bigInteger3.method_5(bigInteger);
				if (bigInteger4.dataLength != 1 || bigInteger4.data[0] == 1)
				{
					bigInteger2 = bigInteger3.modPow(bigInteger5, bigInteger);
					num = bigInteger2.dataLength;
					if (num > 1 || (num == 1 && bigInteger2.data[0] != 1))
					{
						return false;
					}
					continue;
				}
				return false;
			}
			return true;
		}

		public bool RabinMillerTest(int int_0)
		{
			BigInteger bigInteger;
			bigInteger = null;
			int num;
			num = 0;
			int num2;
			num2 = 0;
			bool flag;
			flag = false;
			BigInteger bigInteger2;
			bigInteger2 = null;
			int num3;
			num3 = 0;
			BigInteger bigInteger3;
			bigInteger3 = null;
			BigInteger bigInteger4;
			bigInteger4 = null;
			uint num4;
			num4 = 0u;
			int num5;
			num5 = 0;
			int num6;
			num6 = 0;
			BigInteger bigInteger5;
			bigInteger5 = null;
			bool flag2;
			flag2 = false;
			int num7;
			num7 = 0;
			Random random;
			random = null;
			int num8;
			num8 = 0;
			BigInteger bigInteger6;
			bigInteger6 = null;
			int num9;
			num9 = 0;
			BigInteger bigInteger7;
			bigInteger7 = ((((int)data[69] & int.MinValue) == 0) ? this : (-this));
			bigInteger = bigInteger7;
			if (bigInteger.dataLength == 1)
			{
				if (bigInteger.data[0] == 0 || bigInteger.data[0] == 1)
				{
					return false;
				}
				if (bigInteger.data[0] == 2 || bigInteger.data[0] == 3)
				{
					return true;
				}
			}
			if ((bigInteger.data[0] & 1) == 0)
			{
				return false;
			}
			bigInteger2 = bigInteger - new BigInteger(1L);
			num3 = 0;
			for (num = 0; num < bigInteger2.dataLength; num++)
			{
				num4 = 1u;
				for (num5 = 0; num5 < 32; num5++)
				{
					if ((bigInteger2.data[num] & num4) == 0)
					{
						num4 <<= 1;
						num3++;
						continue;
					}
					num = bigInteger2.dataLength;
					break;
				}
			}
			bigInteger6 = bigInteger2 >> num3;
			num8 = bigInteger.bitCount();
			bigInteger3 = new BigInteger();
			random = new Random();
			for (num2 = 0; num2 < int_0; num2++)
			{
				flag2 = false;
				while (!flag2)
				{
					for (num7 = 0; num7 < 2; num7 = (int)(random.NextDouble() * (double)num8))
					{
					}
					bigInteger3.genRandomBits(num7, random);
					num9 = bigInteger3.dataLength;
					if (num9 > 1 || (num9 == 1 && bigInteger3.data[0] != 1))
					{
						flag2 = true;
					}
				}
				bigInteger4 = bigInteger3.method_5(bigInteger);
				if (bigInteger4.dataLength != 1 || bigInteger4.data[0] == 1)
				{
					bigInteger5 = bigInteger3.modPow(bigInteger6, bigInteger);
					flag = false;
					if (bigInteger5.dataLength == 1 && bigInteger5.data[0] == 1)
					{
						flag = true;
					}
					num6 = 0;
					while (!flag && num6 < num3)
					{
						if (!(bigInteger5 == bigInteger2))
						{
							bigInteger5 = bigInteger5 * bigInteger5 % bigInteger;
							num6++;
							continue;
						}
						flag = true;
						break;
					}
					if (!flag)
					{
						return false;
					}
					continue;
				}
				return false;
			}
			return true;
		}

		public bool SolovayStrassenTest(int int_0)
		{
			BigInteger bigInteger;
			bigInteger = null;
			int num;
			num = 0;
			BigInteger bigInteger2;
			bigInteger2 = null;
			BigInteger bigInteger3;
			bigInteger3 = null;
			BigInteger bigInteger4;
			bigInteger4 = null;
			Random random;
			random = null;
			int num2;
			num2 = 0;
			BigInteger bigInteger5;
			bigInteger5 = null;
			BigInteger bigInteger6;
			bigInteger6 = null;
			BigInteger bigInteger7;
			bigInteger7 = null;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			bool flag;
			flag = false;
			BigInteger bigInteger8;
			bigInteger8 = ((((int)data[69] & int.MinValue) == 0) ? this : (-this));
			bigInteger = bigInteger8;
			if (bigInteger.dataLength == 1)
			{
				if (bigInteger.data[0] == 0 || bigInteger.data[0] == 1)
				{
					return false;
				}
				if (bigInteger.data[0] == 2 || bigInteger.data[0] == 3)
				{
					return true;
				}
			}
			if ((bigInteger.data[0] & 1) == 0)
			{
				return false;
			}
			num = bigInteger.bitCount();
			bigInteger2 = new BigInteger();
			bigInteger3 = bigInteger - 1;
			bigInteger4 = bigInteger3 >> 1;
			random = new Random();
			for (num2 = 0; num2 < int_0; num2++)
			{
				flag = false;
				while (!flag)
				{
					for (num3 = 0; num3 < 2; num3 = (int)(random.NextDouble() * (double)num))
					{
					}
					bigInteger2.genRandomBits(num3, random);
					num4 = bigInteger2.dataLength;
					if (num4 > 1 || (num4 == 1 && bigInteger2.data[0] != 1))
					{
						flag = true;
					}
				}
				bigInteger7 = bigInteger2.method_5(bigInteger);
				if (bigInteger7.dataLength != 1 || bigInteger7.data[0] == 1)
				{
					bigInteger5 = bigInteger2.modPow(bigInteger4, bigInteger);
					if (bigInteger5 == bigInteger3)
					{
						bigInteger5 = -1;
					}
					bigInteger6 = Jacobi(bigInteger2, bigInteger);
					if (bigInteger5 != bigInteger6)
					{
						return false;
					}
					continue;
				}
				return false;
			}
			return true;
		}

		public bool LucasStrongTest()
		{
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = ((((int)data[69] & int.MinValue) == 0) ? this : (-this));
			bigInteger = bigInteger2;
			if (bigInteger.dataLength == 1)
			{
				if (bigInteger.data[0] == 0 || bigInteger.data[0] == 1)
				{
					return false;
				}
				if (bigInteger.data[0] == 2 || bigInteger.data[0] == 3)
				{
					return true;
				}
			}
			if ((bigInteger.data[0] & 1) == 0)
			{
				return false;
			}
			return method_1(bigInteger);
		}

		private bool method_1(BigInteger bigInteger_0)
		{
			int num;
			num = 0;
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			int num6;
			num6 = 0;
			int num7;
			num7 = 0;
			BigInteger[] array;
			array = null;
			bool flag;
			flag = false;
			int num8;
			num8 = 0;
			BigInteger bigInteger3;
			bigInteger3 = null;
			int num9;
			num9 = 0;
			long num10;
			num10 = 0L;
			int num11;
			num11 = 0;
			BigInteger bigInteger4;
			bigInteger4 = null;
			uint num12;
			num12 = 0u;
			long num13;
			num13 = 5L;
			long num2;
			num2 = -1L;
			long num3;
			num3 = 0L;
			bool flag2;
			flag2 = false;
			num = 38;
			BigInteger bigInteger5;
			bigInteger5 = null;
			int num4;
			num4 = 38;
			bool flag4;
			flag4 = true;
			while (true)
			{
				bool flag3;
				flag3 = true;
				while (true)
				{
					IL_0866:
					num = 58;
					bigInteger5 = null;
					num4 = 58;
					while (true)
					{
						if (!flag2)
						{
							num7 = Jacobi(num13, bigInteger_0);
							num = 23;
							bigInteger5 = null;
							num4 = 23;
							goto IL_0094;
						}
						num = 36;
						bigInteger5 = null;
						num4 = 36;
						goto IL_00d9;
						IL_07f3:
						num = 54;
						bigInteger5 = null;
						num4 = 54;
						goto IL_0833;
						IL_0833:
						if (array[1].data[0] == 0)
						{
							num = 56;
							bigInteger5 = null;
							num4 = 56;
							goto IL_07b1;
						}
						goto IL_0189;
						IL_00d9:
						num10 = 1 - num13 >> 2;
						bigInteger4 = bigInteger_0 + 1;
						num9 = 0;
						num11 = 0;
						num = 20;
						bigInteger5 = null;
						num4 = 20;
						goto IL_0103;
						IL_0103:
						num = 25;
						bigInteger5 = null;
						num4 = 25;
						goto IL_0110;
						IL_0110:
						if (num11 >= bigInteger4.dataLength)
						{
							num = 43;
							bigInteger5 = null;
							num4 = 43;
							goto IL_0729;
						}
						num12 = 1u;
						num6 = 0;
						num = 41;
						bigInteger5 = null;
						num4 = 41;
						goto IL_015f;
						IL_0146:
						num = 2;
						bigInteger5 = null;
						num4 = 2;
						goto IL_0151;
						IL_07b1:
						flag = true;
						num = 17;
						bigInteger5 = null;
						num4 = 17;
						goto IL_0189;
						IL_015f:
						num = 61;
						bigInteger5 = null;
						num4 = 61;
						goto IL_016c;
						IL_016c:
						num = ((num6 < 32) ? 8 : 49);
						goto IL_01a4;
						IL_0197:
						num = 51;
						bigInteger5 = null;
						num4 = 51;
						goto IL_017a;
						IL_017a:
						num = ((num8 < num9) ? 45 : 7);
						goto IL_01a4;
						IL_0189:
						num8 = 1;
						num = 1;
						bigInteger5 = null;
						num4 = 1;
						goto IL_0197;
						IL_01a4:
						bigInteger5 = null;
						switch (num)
						{
						case 23:
							break;
						case 11:
						case 31:
							goto IL_00c2;
						case 36:
							goto IL_00d9;
						case 20:
						case 42:
							goto IL_0103;
						case 25:
							goto IL_0110;
						case 59:
							goto IL_0146;
						case 2:
							goto IL_0151;
						case 24:
						case 41:
							goto IL_015f;
						case 61:
							goto IL_016c;
						case 51:
							goto IL_017a;
						case 17:
							goto IL_0189;
						case 1:
						case 44:
							goto IL_0197;
						case 57:
							array[1] = bigInteger_0.method_0(array[1] * array[1], bigInteger_0, bigInteger5);
							array[1] = (array[1] - (array[2] << 1)) % bigInteger_0;
							num = 27;
							bigInteger5 = null;
							num4 = 27;
							goto case 27;
						case 27:
							if (array[1].dataLength == 1)
							{
								num = 46;
								bigInteger5 = null;
								num4 = 46;
								goto case 46;
							}
							goto case 15;
						case 46:
							num = 52;
							bigInteger5 = null;
							num4 = 52;
							goto case 52;
						case 52:
							if (array[1].data[0] == 0)
							{
								num = 47;
								bigInteger5 = null;
								num4 = 47;
								goto case 47;
							}
							goto case 15;
						case 47:
							flag = true;
							num = 15;
							bigInteger5 = null;
							num4 = 15;
							goto case 15;
						case 15:
							array[2] = bigInteger_0.method_0(array[2] * array[2], bigInteger_0, bigInteger5);
							num8++;
							num = 44;
							bigInteger5 = null;
							num4 = 44;
							goto IL_0197;
						case 19:
						case 49:
							num11++;
							num = 42;
							bigInteger5 = null;
							num4 = 42;
							goto IL_0103;
						case 45:
							if (!flag)
							{
								num = 57;
								bigInteger5 = null;
								num4 = 57;
								goto case 57;
							}
							goto case 15;
						case 37:
							num6++;
							num = 24;
							bigInteger5 = null;
							num4 = 24;
							goto IL_015f;
						case 12:
							num12 <<= 1;
							num9++;
							num = 37;
							bigInteger5 = null;
							num4 = 37;
							goto case 37;
						case 8:
							if ((bigInteger4.data[num11] & num12) == 0)
							{
								num = 12;
								bigInteger5 = null;
								num4 = 12;
								goto case 12;
							}
							num11 = bigInteger4.dataLength;
							num = 19;
							bigInteger5 = null;
							num4 = 19;
							goto case 19;
						default:
							num13 = 5L;
							num2 = -1L;
							num3 = 0L;
							flag2 = false;
							num = 38;
							bigInteger5 = null;
							num4 = 38;
							goto IL_0866;
						case 16:
							if (!(Math.Abs(num13) < bigInteger_0))
							{
								goto case 34;
							}
							num = 10;
							bigInteger5 = null;
							num4 = 10;
							goto case 10;
						case 60:
							num = 34;
							bigInteger5 = null;
							num4 = 34;
							goto case 34;
						case 34:
							num = 40;
							bigInteger5 = null;
							num4 = 40;
							goto case 40;
						case 40:
							if (num3 == 20)
							{
								num = 63;
								bigInteger5 = null;
								num4 = 63;
								goto case 63;
							}
							goto IL_0700;
						case 63:
							bigInteger = bigInteger_0.sqrt();
							num = 35;
							bigInteger5 = null;
							num4 = 35;
							goto case 35;
						case 35:
							if (!(bigInteger * bigInteger == bigInteger_0))
							{
								goto IL_0700;
							}
							num = 0;
							bigInteger5 = null;
							num4 = 0;
							goto case 0;
						case 7:
							num = 22;
							bigInteger5 = null;
							num4 = 22;
							goto case 22;
						case 10:
							return false;
						case 22:
							if (flag)
							{
								num = 48;
								bigInteger5 = null;
								num4 = 48;
								goto case 48;
							}
							goto case 6;
						case 48:
							bigInteger2 = bigInteger_0.method_5(num10);
							num = 62;
							bigInteger5 = null;
							num4 = 62;
							goto case 62;
						case 62:
							if (bigInteger2.dataLength == 1)
							{
								num = 55;
								bigInteger5 = null;
								num4 = 55;
								goto case 55;
							}
							goto case 6;
						case 55:
							num = 18;
							bigInteger5 = null;
							num4 = 18;
							goto case 18;
						case 18:
							if (bigInteger2.data[0] == 1)
							{
								num = 13;
								bigInteger5 = null;
								num4 = 13;
								goto case 13;
							}
							goto case 6;
						case 13:
							num = 33;
							bigInteger5 = null;
							num4 = 33;
							goto case 33;
						case 33:
							if ((array[2].data[69] & 2147483648u) != 0)
							{
								num = 39;
								bigInteger5 = null;
								num4 = 39;
								goto case 39;
							}
							goto case 50;
						case 39:
						{
							BigInteger[] array2;
							array2 = array;
							BigInteger[] array3;
							array3 = array2;
							BigInteger[] array4;
							array4 = array3;
							BigInteger[] array5;
							array5 = array4;
							BigInteger[] array6;
							array6 = array5;
							BigInteger[] array7;
							array7 = array6;
							array7[2] += bigInteger_0;
							num = 50;
							bigInteger5 = null;
							num4 = 50;
							goto case 50;
						}
						case 50:
							bigInteger3 = num10 * Jacobi(num10, bigInteger_0) % bigInteger_0;
							num = 26;
							bigInteger5 = null;
							num4 = 26;
							goto case 26;
						case 26:
							if ((bigInteger3.data[69] & 2147483648u) != 0)
							{
								num = 53;
								bigInteger5 = null;
								num4 = 53;
								goto case 53;
							}
							goto case 9;
						case 53:
							bigInteger3 += bigInteger_0;
							num = 9;
							bigInteger5 = null;
							num4 = 9;
							goto case 9;
						case 9:
							num = 4;
							bigInteger5 = null;
							num4 = 4;
							goto case 4;
						case 4:
							if (array[2] != bigInteger3)
							{
								num = 21;
								bigInteger5 = null;
								num4 = 21;
								goto case 21;
							}
							goto case 6;
						case 21:
							flag = false;
							num = 6;
							bigInteger5 = null;
							num4 = 6;
							goto case 6;
						case 6:
							return flag;
						case 0:
							return false;
						case 43:
							goto IL_0729;
						case 14:
							goto IL_078f;
						case 56:
							goto IL_07b1;
						case 28:
							goto IL_07c4;
						case 5:
							goto IL_07cf;
						case 29:
							goto IL_07f3;
						case 32:
							goto IL_0800;
						case 3:
							goto IL_080b;
						case 54:
							goto IL_0833;
						case 58:
							continue;
						case 30:
						case 38:
							goto IL_0866;
							IL_0700:
							num13 = (Math.Abs(num13) + 2) * num2;
							num2 = -num2;
							num = 31;
							bigInteger5 = null;
							num4 = 31;
							goto IL_00c2;
						}
						goto IL_0094;
						IL_0729:
						BigInteger bigInteger_;
						bigInteger_ = bigInteger4 >> num9;
						bigInteger5 = new BigInteger();
						int num5;
						num5 = bigInteger_0.dataLength << 1;
						bigInteger5.data[num5] = 1u;
						bigInteger5.dataLength = num5 + 1;
						bigInteger5 /= bigInteger_0;
						array = smethod_4(1, num10, bigInteger_, bigInteger_0, bigInteger5, 0);
						flag = false;
						num = 14;
						bigInteger5 = null;
						num4 = 14;
						goto IL_078f;
						IL_078f:
						if (array[0].dataLength == 1)
						{
							num = 28;
							bigInteger5 = null;
							num4 = 28;
							goto IL_07c4;
						}
						goto IL_0800;
						IL_0151:
						num = ((num7 != 0) ? 60 : 16);
						goto IL_01a4;
						IL_07c4:
						num = 5;
						bigInteger5 = null;
						num4 = 5;
						goto IL_07cf;
						IL_07cf:
						if (array[0].data[0] == 0)
						{
							goto IL_07b1;
						}
						num = 32;
						bigInteger5 = null;
						num4 = 32;
						goto IL_0800;
						IL_0094:
						if (num7 != -1)
						{
							num = 59;
							bigInteger5 = null;
							num4 = 59;
							goto IL_0146;
						}
						flag2 = true;
						num = 11;
						bigInteger5 = null;
						num4 = 11;
						goto IL_00c2;
						IL_0800:
						num = 3;
						bigInteger5 = null;
						num4 = 3;
						goto IL_080b;
						IL_080b:
						if (array[1].dataLength != 1)
						{
							goto IL_0189;
						}
						num = 29;
						bigInteger5 = null;
						num4 = 29;
						goto IL_07f3;
						IL_00c2:
						num3++;
						num = 30;
						bigInteger5 = null;
						num4 = 30;
						break;
					}
					break;
				}
			}
		}

		public bool isProbablePrime(int int_0)
		{
			int num;
			num = 5;
			BigInteger bigInteger;
			bigInteger = null;
			int num2;
			num2 = 0;
			BigInteger bigInteger2;
			bigInteger2 = null;
			int num3;
			num3 = 5;
			while (true)
			{
				BigInteger bigInteger3;
				switch (((data[69] & 2147483648u) != 0) ? 10 : 3)
				{
				case 3:
					bigInteger3 = this;
					goto IL_013c;
				case 10:
					num = 1;
					num3 = 1;
					goto case 1;
				case 1:
					bigInteger3 = -this;
					goto IL_013c;
				case 13:
					num = 2;
					num3 = 2;
					goto case 2;
				case 2:
					if ((bigInteger % bigInteger2).IntValue() != 0)
					{
						num2++;
						num = 11;
						num3 = 11;
						goto case 4;
					}
					num = 12;
					num3 = 12;
					goto case 12;
				case 7:
					if (num2 < primesBelow2000.Length)
					{
						bigInteger2 = primesBelow2000[num2];
						num = 6;
						num3 = 6;
						goto case 6;
					}
					num = 8;
					num3 = 8;
					goto case 8;
				case 6:
					if (!(bigInteger2 >= bigInteger))
					{
						num = 13;
						num3 = 13;
						goto case 13;
					}
					goto case 8;
				case 4:
				case 11:
					num = 7;
					num3 = 7;
					goto case 7;
				case 12:
					return false;
				case 8:
					num = 9;
					num3 = 9;
					goto case 9;
				case 9:
					if (bigInteger.RabinMillerTest(int_0))
					{
						num = 0;
						num3 = 0;
						break;
					}
					return false;
				default:
					continue;
				case 0:
					break;
					IL_013c:
					bigInteger = bigInteger3;
					num2 = 0;
					num = 4;
					num3 = 4;
					goto case 4;
				}
				break;
			}
			return true;
		}

		public bool isProbablePrime()
		{
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			bool flag;
			flag = false;
			BigInteger bigInteger3;
			bigInteger3 = null;
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			BigInteger bigInteger4;
			bigInteger4 = null;
			int num4;
			num4 = 0;
			uint num5;
			num5 = 0u;
			int num6;
			num6 = 0;
			BigInteger bigInteger5;
			bigInteger5 = ((((int)data[69] & int.MinValue) == 0) ? this : (-this));
			bigInteger3 = bigInteger5;
			if (bigInteger3.dataLength == 1)
			{
				if (bigInteger3.data[0] == 0 || bigInteger3.data[0] == 1)
				{
					return false;
				}
				if (bigInteger3.data[0] == 2 || bigInteger3.data[0] == 3)
				{
					return true;
				}
			}
			if ((bigInteger3.data[0] & 1) == 0)
			{
				return false;
			}
			for (num4 = 0; num4 < primesBelow2000.Length; num4++)
			{
				bigInteger4 = primesBelow2000[num4];
				if (bigInteger4 >= bigInteger3)
				{
					break;
				}
				if ((bigInteger3 % bigInteger4).IntValue() == 0)
				{
					return false;
				}
			}
			bigInteger2 = bigInteger3 - new BigInteger(1L);
			num = 0;
			for (num2 = 0; num2 < bigInteger2.dataLength; num2++)
			{
				num5 = 1u;
				for (num3 = 0; num3 < 32; num3++)
				{
					if ((bigInteger2.data[num2] & num5) == 0)
					{
						num5 <<= 1;
						num++;
						continue;
					}
					num2 = bigInteger2.dataLength;
					break;
				}
			}
			BigInteger bigInteger_;
			bigInteger_ = bigInteger2 >> num;
			bigInteger3.bitCount();
			bigInteger = ((BigInteger)2).modPow(bigInteger_, bigInteger3);
			flag = false;
			if (bigInteger.dataLength == 1 && bigInteger.data[0] == 1)
			{
				flag = true;
			}
			num6 = 0;
			while (!flag && num6 < num)
			{
				if (!(bigInteger == bigInteger2))
				{
					bigInteger = bigInteger * bigInteger % bigInteger3;
					num6++;
					continue;
				}
				flag = true;
				break;
			}
			if (flag)
			{
				flag = method_1(bigInteger3);
			}
			return flag;
		}

		public int IntValue()
		{
			return (int)data[0];
		}

		public long LongValue()
		{
			long num;
			num = 0L;
			num = data[0];
			try
			{
				num |= (long)((ulong)data[1] << 32);
				return num;
			}
			catch (Exception)
			{
				if ((data[0] & 2147483648u) != 0)
				{
					return (int)data[0];
				}
				return num;
			}
		}

		public static int Jacobi(BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 0;
			BigInteger bigInteger;
			bigInteger = null;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			uint num6;
			num6 = 0u;
			if ((bigInteger_1.data[0] & 1) == 0)
			{
				throw new ArgumentException("Jacobi defined only for odd integers.");
			}
			if (bigInteger_0 >= bigInteger_1)
			{
				bigInteger_0 %= bigInteger_1;
			}
			if (bigInteger_0.dataLength == 1 && bigInteger_0.data[0] == 0)
			{
				return 0;
			}
			if (bigInteger_0.dataLength == 1 && bigInteger_0.data[0] == 1)
			{
				return 1;
			}
			if (bigInteger_0 < 0)
			{
				if (((bigInteger_1 - 1).data[0] & 2) == 0)
				{
					return Jacobi(-bigInteger_0, bigInteger_1);
				}
				return -Jacobi(-bigInteger_0, bigInteger_1);
			}
			num2 = 0;
			for (num4 = 0; num4 < bigInteger_0.dataLength; num4++)
			{
				num6 = 1u;
				for (num5 = 0; num5 < 32; num5++)
				{
					if ((bigInteger_0.data[num4] & num6) == 0)
					{
						num6 <<= 1;
						num2++;
						continue;
					}
					num4 = bigInteger_0.dataLength;
					break;
				}
			}
			bigInteger = bigInteger_0 >> num2;
			num3 = 1;
			if ((num2 & 1) != 0 && ((bigInteger_1.data[0] & 7) == 3 || (bigInteger_1.data[0] & 7) == 5))
			{
				num3 = -1;
			}
			if ((bigInteger_1.data[0] & 3) == 3 && (bigInteger.data[0] & 3) == 3)
			{
				num3 = -num3;
			}
			if (bigInteger.dataLength == 1 && bigInteger.data[0] == 1)
			{
				return num3;
			}
			return num3 * Jacobi(bigInteger_1 % bigInteger, bigInteger);
		}

		public static BigInteger genPseudoPrime(int int_0, int int_1, Random random_0)
		{
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			bool flag;
			flag = false;
			while (!flag)
			{
				bigInteger.genRandomBits(int_0, random_0);
				bigInteger.data[0] |= 1u;
				flag = bigInteger.isProbablePrime(int_1);
			}
			return bigInteger;
		}

		public BigInteger genCoPrime(int int_0, Random random_0)
		{
			BigInteger bigInteger;
			bigInteger = null;
			bool flag;
			flag = false;
			BigInteger bigInteger2;
			bigInteger2 = new BigInteger();
			while (!flag)
			{
				bigInteger2.genRandomBits(int_0, random_0);
				bigInteger = bigInteger2.method_5(this);
				if (bigInteger.dataLength == 1 && bigInteger.data[0] == 1)
				{
					flag = true;
				}
			}
			return bigInteger2;
		}

		public BigInteger modInverse(BigInteger bigInteger_0)
		{
			int num;
			num = 8;
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			BigInteger bigInteger3;
			bigInteger3 = null;
			BigInteger[] array;
			array = new BigInteger[2]
			{
				0,
				1
			};
			BigInteger[] array2;
			array2 = new BigInteger[2];
			BigInteger[] array3;
			array3 = new BigInteger[2]
			{
				0,
				0
			};
			int num2;
			num2 = 0;
			BigInteger bigInteger_;
			bigInteger_ = bigInteger_0;
			BigInteger bigInteger4;
			bigInteger4 = this;
			while (bigInteger4.dataLength > 1 || (bigInteger4.dataLength == 1 && bigInteger4.data[0] != 0))
			{
				bigInteger2 = new BigInteger();
				bigInteger3 = new BigInteger();
				if (num2 > 1)
				{
					BigInteger bigInteger5;
					bigInteger5 = (array[0] - array[1] * array2[0]) % bigInteger_0;
					array[0] = array[1];
					array[1] = bigInteger5;
				}
				if (bigInteger4.dataLength == 1)
				{
					smethod_3(bigInteger_, bigInteger4, bigInteger2, bigInteger3);
				}
				else
				{
					smethod_2(bigInteger_, bigInteger4, bigInteger2, bigInteger3);
				}
				array2[0] = array2[1];
				array3[0] = array3[1];
				array2[1] = bigInteger2;
				array3[1] = bigInteger3;
				bigInteger_ = bigInteger4;
				bigInteger4 = bigInteger3;
				num2++;
			}
			if (array3[0].dataLength <= 1 && (array3[0].dataLength != 1 || array3[0].data[0] == 1))
			{
				bigInteger = (array[0] - array[1] * array2[0]) % bigInteger_0;
				if ((bigInteger.data[69] & 2147483648u) != 0)
				{
					bigInteger += bigInteger_0;
				}
				return bigInteger;
			}
			throw new ArithmeticException("No inverse!");
		}

		public byte[] getBytes()
		{
			byte[] array;
			array = null;
			int num;
			num = 0;
			uint num2;
			num2 = 0u;
			int num3;
			num3 = 0;
			uint num4;
			num4 = 0u;
			int num5;
			num5 = bitCount();
			int num6;
			num6 = num5 >> 3;
			if ((num5 & 7) != 0)
			{
				num6++;
			}
			array = new byte[num6];
			num = 0;
			num4 = data[dataLength - 1];
			if ((num2 = ((num4 >> 24) & 0xFF)) != 0)
			{
				array[num++] = (byte)num2;
			}
			if ((num2 = ((num4 >> 16) & 0xFF)) != 0)
			{
				array[num++] = (byte)num2;
			}
			if ((num2 = ((num4 >> 8) & 0xFF)) != 0)
			{
				array[num++] = (byte)num2;
			}
			if ((num2 = (num4 & 0xFF)) != 0)
			{
				array[num++] = (byte)num2;
			}
			num3 = dataLength - 2;
			while (num3 >= 0)
			{
				num4 = data[num3];
				array[num + 3] = (byte)(num4 & 0xFF);
				num4 >>= 8;
				array[num + 2] = (byte)(num4 & 0xFF);
				num4 >>= 8;
				array[num + 1] = (byte)(num4 & 0xFF);
				num4 >>= 8;
				array[num] = (byte)(num4 & 0xFF);
				num3--;
				num += 4;
			}
			return array;
		}

		public void setBit(uint uint_0)
		{
			uint num;
			num = uint_0 >> 5;
			byte b;
			b = (byte)(uint_0 & 0x1F);
			uint num2;
			num2 = (uint)(1 << (int)b);
			data[num] |= num2;
			if (num >= dataLength)
			{
				dataLength = (int)(num + 1);
			}
		}

		public void unsetBit(uint uint_0)
		{
			uint num;
			num = uint_0 >> 5;
			if (num < dataLength)
			{
				byte b;
				b = (byte)(uint_0 & 0x1F);
				uint num2;
				num2 = (uint)(1 << (int)b);
				uint num3;
				num3 = (uint.MaxValue ^ num2);
				data[num] &= num3;
				if (dataLength > 1 && data[dataLength - 1] == 0)
				{
					dataLength--;
				}
			}
		}

		public BigInteger sqrt()
		{
			int num;
			num = 0;
			BigInteger bigInteger;
			bigInteger = null;
			uint num2;
			num2 = 0u;
			int num3;
			num3 = 0;
			uint num4;
			num4 = 0u;
			byte b;
			b = 0;
			uint num5;
			num5 = (uint)bitCount();
			num = 5;
			int num6;
			num6 = 5;
			while (true)
			{
				int num7;
				switch (((num5 & 1) != 0) ? 7 : 17)
				{
				default:
					num5 = (uint)bitCount();
					num = 5;
					num6 = 5;
					continue;
				case 7:
					num = 3;
					num6 = 3;
					goto case 3;
				case 3:
					num7 = (int)((num5 >> 1) + 1);
					goto IL_01ba;
				case 17:
					num7 = (int)(num5 >> 1);
					goto IL_01ba;
				case 11:
					if (b == 0)
					{
						num = 15;
						num6 = 15;
						goto case 15;
					}
					num4 = (uint)(1 << (int)b);
					num2++;
					num = 16;
					num6 = 16;
					goto case 14;
				case 15:
					num4 = 2147483648u;
					num = 14;
					num6 = 14;
					goto case 14;
				case 14:
				case 16:
					bigInteger.dataLength = (int)num2;
					num3 = (int)(num2 - 1);
					num = 13;
					num6 = 13;
					goto case 1;
				case 12:
					if (num3 < 0)
					{
						num = 4;
						num6 = 4;
						break;
					}
					goto case 8;
				case 2:
					if (num4 != 0)
					{
						bigInteger.data[num3] ^= num4;
						num = 0;
						num6 = 0;
						goto case 0;
					}
					num = 10;
					num6 = 10;
					goto case 10;
				case 0:
					if (bigInteger * bigInteger > this)
					{
						num = 9;
						num6 = 9;
						goto case 9;
					}
					goto case 6;
				case 9:
					bigInteger.data[num3] ^= num4;
					num = 6;
					num6 = 6;
					goto case 6;
				case 6:
					num4 >>= 1;
					num = 8;
					num6 = 8;
					goto case 8;
				case 8:
					num = 2;
					num6 = 2;
					goto case 2;
				case 10:
					num4 = 2147483648u;
					num3--;
					num = 1;
					num6 = 1;
					goto case 1;
				case 1:
				case 13:
					num = 12;
					num6 = 12;
					goto case 12;
				case 5:
					continue;
				case 4:
					break;
					IL_01ba:
					num5 = (uint)num7;
					num2 = num5 >> 5;
					b = (byte)(num5 & 0x1F);
					bigInteger = new BigInteger();
					num = 11;
					num6 = 11;
					goto case 11;
				}
				break;
			}
			return bigInteger;
		}

		public static BigInteger[] LucasSequence(BigInteger P, BigInteger Q, BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			if (bigInteger_0.dataLength == 1 && bigInteger_0.data[0] == 0)
			{
				return new BigInteger[3]
				{
					0,
					2 % bigInteger_1,
					1 % bigInteger_1
				};
			}
			BigInteger bigInteger;
			bigInteger = new BigInteger();
			int num;
			num = bigInteger_1.dataLength << 1;
			bigInteger.data[num] = 1u;
			bigInteger.dataLength = num + 1;
			bigInteger /= bigInteger_1;
			int num2;
			num2 = 0;
			for (int i = 0; i < bigInteger_0.dataLength; i++)
			{
				uint num3;
				num3 = 1u;
				for (int j = 0; j < 32; j++)
				{
					if ((bigInteger_0.data[i] & num3) == 0)
					{
						num3 <<= 1;
						num2++;
						continue;
					}
					i = bigInteger_0.dataLength;
					break;
				}
			}
			BigInteger bigInteger_2;
			bigInteger_2 = bigInteger_0 >> num2;
			return smethod_4(P, Q, bigInteger_2, bigInteger_1, bigInteger, num2);
		}

		private static BigInteger[] smethod_4(BigInteger bigInteger_0, BigInteger bigInteger_1, BigInteger bigInteger_2, BigInteger bigInteger_3, BigInteger bigInteger_4, int int_0)
		{
			int num;
			num = 10;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			BigInteger bigInteger;
			bigInteger = null;
			uint num4;
			num4 = 0u;
			bool flag;
			flag = false;
			BigInteger bigInteger2;
			bigInteger2 = null;
			BigInteger bigInteger3;
			bigInteger3 = null;
			BigInteger bigInteger4;
			bigInteger4 = null;
			BigInteger[] array;
			array = new BigInteger[3];
			if ((bigInteger_2.data[0] & 1) == 0)
			{
				throw new ArgumentException("Argument k must be odd.");
			}
			int num5;
			num5 = bigInteger_2.bitCount();
			num4 = (uint)(1 << (num5 & 0x1F) - 1);
			bigInteger4 = 2 % bigInteger_3;
			bigInteger = 1 % bigInteger_3;
			bigInteger3 = bigInteger_0 % bigInteger_3;
			bigInteger2 = bigInteger;
			flag = true;
			for (num3 = bigInteger_2.dataLength - 1; num3 >= 0; num3--)
			{
				while (num4 != 0 && (num3 != 0 || num4 != 1))
				{
					if ((bigInteger_2.data[num3] & num4) != 0)
					{
						bigInteger2 = bigInteger2 * bigInteger3 % bigInteger_3;
						bigInteger4 = (bigInteger4 * bigInteger3 - bigInteger_0 * bigInteger) % bigInteger_3;
						bigInteger3 = bigInteger_3.method_0(bigInteger3 * bigInteger3, bigInteger_3, bigInteger_4);
						bigInteger3 = (bigInteger3 - (bigInteger * bigInteger_1 << 1)) % bigInteger_3;
						if (flag)
						{
							flag = false;
						}
						else
						{
							bigInteger = bigInteger_3.method_0(bigInteger * bigInteger, bigInteger_3, bigInteger_4);
						}
						bigInteger = bigInteger * bigInteger_1 % bigInteger_3;
					}
					else
					{
						bigInteger2 = (bigInteger2 * bigInteger4 - bigInteger) % bigInteger_3;
						bigInteger3 = (bigInteger4 * bigInteger3 - bigInteger_0 * bigInteger) % bigInteger_3;
						bigInteger4 = bigInteger_3.method_0(bigInteger4 * bigInteger4, bigInteger_3, bigInteger_4);
						bigInteger4 = (bigInteger4 - (bigInteger << 1)) % bigInteger_3;
						if (flag)
						{
							bigInteger = bigInteger_1 % bigInteger_3;
							flag = false;
						}
						else
						{
							bigInteger = bigInteger_3.method_0(bigInteger * bigInteger, bigInteger_3, bigInteger_4);
						}
					}
					num4 >>= 1;
				}
				num4 = 2147483648u;
			}
			bigInteger2 = (bigInteger2 * bigInteger4 - bigInteger) % bigInteger_3;
			bigInteger4 = (bigInteger4 * bigInteger3 - bigInteger_0 * bigInteger) % bigInteger_3;
			if (flag)
			{
				flag = false;
			}
			else
			{
				bigInteger = bigInteger_3.method_0(bigInteger * bigInteger, bigInteger_3, bigInteger_4);
			}
			bigInteger = bigInteger * bigInteger_1 % bigInteger_3;
			for (num2 = 0; num2 < int_0; num2++)
			{
				bigInteger2 = bigInteger2 * bigInteger4 % bigInteger_3;
				bigInteger4 = (bigInteger4 * bigInteger4 - (bigInteger << 1)) % bigInteger_3;
				if (flag)
				{
					bigInteger = bigInteger_1 % bigInteger_3;
					flag = false;
				}
				else
				{
					bigInteger = bigInteger_3.method_0(bigInteger * bigInteger, bigInteger_3, bigInteger_4);
				}
			}
			array[0] = bigInteger2;
			array[1] = bigInteger4;
			array[2] = bigInteger;
			return array;
		}

		public static void MulDivTest(int int_0)
		{
			int num;
			num = 11;
			bool flag;
			flag = false;
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			BigInteger bigInteger3;
			bigInteger3 = null;
			int num2;
			num2 = 0;
			BigInteger bigInteger4;
			bigInteger4 = null;
			BigInteger bigInteger5;
			bigInteger5 = null;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			Random random;
			random = new Random();
			byte[] array;
			array = new byte[64];
			byte[] array2;
			array2 = new byte[64];
			int num6;
			num6 = 0;
			while (true)
			{
				if (num6 >= int_0)
				{
					return;
				}
				for (num3 = 0; num3 == 0; num3 = (int)(random.NextDouble() * 65.0))
				{
				}
				for (num2 = 0; num2 == 0; num2 = (int)(random.NextDouble() * 65.0))
				{
				}
				flag = false;
				while (!flag)
				{
					for (num5 = 0; num5 < 64; num5++)
					{
						if (num5 < num3)
						{
							array[num5] = (byte)(random.NextDouble() * 256.0);
						}
						else
						{
							array[num5] = 0;
						}
						if (array[num5] != 0)
						{
							flag = true;
						}
					}
				}
				flag = false;
				while (!flag)
				{
					for (num4 = 0; num4 < 64; num4++)
					{
						if (num4 < num2)
						{
							array2[num4] = (byte)(random.NextDouble() * 256.0);
						}
						else
						{
							array2[num4] = 0;
						}
						if (array2[num4] != 0)
						{
							flag = true;
						}
					}
				}
				while (array[0] == 0)
				{
					array[0] = (byte)(random.NextDouble() * 256.0);
				}
				while (array2[0] == 0)
				{
					array2[0] = (byte)(random.NextDouble() * 256.0);
				}
				Console.WriteLine(num6);
				bigInteger2 = new BigInteger(array, num3);
				bigInteger3 = new BigInteger(array2, num2);
				bigInteger5 = bigInteger2 / bigInteger3;
				bigInteger4 = bigInteger2 % bigInteger3;
				bigInteger = bigInteger5 * bigInteger3 + bigInteger4;
				if (bigInteger != bigInteger2)
				{
					break;
				}
				num6++;
			}
			Console.WriteLine("Error at " + num6);
			object obj;
			obj = bigInteger2?.ToString();
			Console.WriteLine((string)obj + "\n");
			object obj2;
			obj2 = bigInteger3?.ToString();
			Console.WriteLine((string)obj2 + "\n");
			object obj3;
			obj3 = bigInteger5?.ToString();
			Console.WriteLine((string)obj3 + "\n");
			object obj4;
			obj4 = bigInteger4?.ToString();
			Console.WriteLine((string)obj4 + "\n");
			object obj5;
			obj5 = bigInteger?.ToString();
			Console.WriteLine((string)obj5 + "\n");
		}

		public static void RSATest(int int_0)
		{
			int num;
			num = 3;
			BigInteger bigInteger;
			bigInteger = null;
			bool flag;
			flag = false;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			Random random;
			random = new Random(1);
			byte[] array;
			array = new byte[64];
			BigInteger bigInteger2;
			bigInteger2 = new BigInteger("a932b948feed4fb2b692609bd22164fc9edb59fae7880cc1eaff7b3c9626b7e5b241c27a974833b2622ebe09beb451917663d47232488f23a117fc97720f1e7", 16);
			BigInteger bigInteger3;
			bigInteger3 = new BigInteger("4adf2f7a89da93248509347d2ae506d683dd3a16357e859a980c4f77a4e2f7a01fae289f13a851df6e9db5adaa60bfd2b162bbbe31f7c8f828261a6839311929d2cef4f864dde65e556ce43c89bbbf9f1ac5511315847ce9cc8dc92470a747b8792d6a83b0092d2e5ebaf852c85cacf34278efa99160f2f8aa7ee7214de07b7", 16);
			BigInteger bigInteger4;
			bigInteger4 = new BigInteger("e8e77781f36a7b3188d711c2190b560f205a52391b3479cdb99fa010745cbeba5f2adc08e1de6bf38398a0487c4a73610d94ec36f17f3f46ad75e17bc1adfec99839589f45f95ccc94cb2a5c500b477eb3323d8cfab0c8458c96f0147a45d27e45a4d11d54d77684f65d48f15fafcc1ba208e71e921b9bd9017c16a5231af7f", 16);
			Console.WriteLine("e =\n" + bigInteger2.ToString(10));
			Console.WriteLine("\nd =\n" + bigInteger3.ToString(10));
			Console.WriteLine("\nn =\n" + bigInteger4.ToString(10) + "\n");
			int num4;
			num4 = 0;
			while (true)
			{
				if (num4 >= int_0)
				{
					return;
				}
				for (num3 = 0; num3 == 0; num3 = (int)(random.NextDouble() * 65.0))
				{
				}
				flag = false;
				while (!flag)
				{
					for (num2 = 0; num2 < 64; num2++)
					{
						if (num2 < num3)
						{
							array[num2] = (byte)(random.NextDouble() * 256.0);
						}
						else
						{
							array[num2] = 0;
						}
						if (array[num2] != 0)
						{
							flag = true;
						}
					}
				}
				while (array[0] == 0)
				{
					array[0] = (byte)(random.NextDouble() * 256.0);
				}
				Console.Write("Round = " + num4);
				bigInteger = new BigInteger(array, num3);
				if (bigInteger.modPow(bigInteger2, bigInteger4).modPow(bigInteger3, bigInteger4) != bigInteger)
				{
					break;
				}
				Console.WriteLine(" <PASSED>.");
				num4++;
			}
			Console.WriteLine("\nError at round " + num4);
			object obj;
			obj = bigInteger?.ToString();
			Console.WriteLine((string)obj + "\n");
		}

		public static void RSATest2(int int_0)
		{
			int num;
			num = 4;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			BigInteger bigInteger3;
			bigInteger3 = null;
			bool flag;
			flag = false;
			Random random;
			random = new Random();
			byte[] array;
			array = new byte[64];
			byte[] byte_;
			byte_ = new byte[64]
			{
				133,
				132,
				100,
				253,
				112,
				106,
				159,
				240,
				148,
				12,
				62,
				44,
				116,
				52,
				5,
				201,
				85,
				179,
				133,
				50,
				152,
				113,
				249,
				65,
				33,
				95,
				2,
				158,
				234,
				86,
				141,
				140,
				68,
				204,
				238,
				238,
				61,
				44,
				157,
				44,
				18,
				65,
				30,
				241,
				197,
				50,
				195,
				170,
				49,
				74,
				82,
				216,
				232,
				175,
				66,
				244,
				114,
				161,
				42,
				13,
				151,
				177,
				49,
				179
			};
			byte[] byte_2;
			byte_2 = new byte[64]
			{
				153,
				152,
				202,
				184,
				94,
				215,
				229,
				220,
				40,
				92,
				111,
				14,
				21,
				9,
				89,
				110,
				132,
				243,
				129,
				205,
				222,
				66,
				220,
				147,
				194,
				122,
				98,
				172,
				108,
				175,
				222,
				116,
				227,
				203,
				96,
				32,
				56,
				156,
				33,
				195,
				220,
				200,
				162,
				77,
				198,
				42,
				53,
				127,
				243,
				169,
				232,
				29,
				123,
				44,
				120,
				250,
				184,
				2,
				85,
				128,
				155,
				194,
				165,
				203
			};
			BigInteger bigInteger_;
			bigInteger_ = new BigInteger(byte_);
			BigInteger bigInteger4;
			bigInteger4 = new BigInteger(byte_2);
			BigInteger bigInteger5;
			bigInteger5 = (bigInteger_ - 1) * (bigInteger4 - 1);
			BigInteger bigInteger6;
			bigInteger6 = bigInteger_ * bigInteger4;
			int num4;
			num4 = 0;
			while (true)
			{
				if (num4 >= int_0)
				{
					return;
				}
				bigInteger = bigInteger5.genCoPrime(512, random);
				bigInteger2 = bigInteger.modInverse(bigInteger5);
				Console.WriteLine("\ne =\n" + bigInteger.ToString(10));
				Console.WriteLine("\nd =\n" + bigInteger2.ToString(10));
				Console.WriteLine("\nn =\n" + bigInteger6.ToString(10) + "\n");
				for (num3 = 0; num3 == 0; num3 = (int)(random.NextDouble() * 65.0))
				{
				}
				flag = false;
				while (!flag)
				{
					for (num2 = 0; num2 < 64; num2++)
					{
						if (num2 < num3)
						{
							array[num2] = (byte)(random.NextDouble() * 256.0);
						}
						else
						{
							array[num2] = 0;
						}
						if (array[num2] != 0)
						{
							flag = true;
						}
					}
				}
				while (array[0] == 0)
				{
					array[0] = (byte)(random.NextDouble() * 256.0);
				}
				Console.Write("Round = " + num4);
				bigInteger3 = new BigInteger(array, num3);
				if (bigInteger3.modPow(bigInteger, bigInteger6).modPow(bigInteger2, bigInteger6) != bigInteger3)
				{
					break;
				}
				Console.WriteLine(" <PASSED>.");
				num4++;
			}
			Console.WriteLine("\nError at round " + num4);
			object obj;
			obj = bigInteger3?.ToString();
			Console.WriteLine((string)obj + "\n");
		}

		public static void SqrtTest(int int_0)
		{
			int num;
			num = 17;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			BigInteger bigInteger;
			bigInteger = null;
			BigInteger bigInteger2;
			bigInteger2 = null;
			Random random;
			random = new Random();
			int num4;
			num4 = 0;
			num2 = 10;
			int num5;
			num5 = 10;
			bool flag;
			flag = true;
			bool flag6;
			flag6 = true;
			while (true)
			{
				IL_0027:
				num2 = 3;
				num5 = 3;
				while (num4 < int_0)
				{
					num2 = 8;
					num5 = 8;
					bool flag2;
					flag2 = true;
					bool flag7;
					flag7 = true;
					while (true)
					{
						IL_0041:
						num3 = 0;
						num2 = 11;
						num5 = 11;
						while (true)
						{
							bool flag8;
							flag8 = true;
							while (true)
							{
								IL_005a:
								num2 = 9;
								num5 = 9;
								bool flag3;
								flag3 = true;
								while (num3 != 0)
								{
									num2 = 7;
									num5 = 7;
									bool flag4;
									flag4 = true;
									bool flag9;
									flag9 = true;
									while (true)
									{
										IL_0079:
										Console.Write("Round = " + num4);
										bigInteger = new BigInteger();
										bigInteger.genRandomBits(num3, random);
										bigInteger2 = bigInteger.sqrt();
										num2 = 1;
										num5 = 1;
										bool flag5;
										flag5 = true;
										bool flag10;
										flag10 = true;
										while (true)
										{
											IL_00b7:
											if ((bigInteger2 + 1) * (bigInteger2 + 1) <= bigInteger)
											{
												Console.WriteLine("\nError at round " + num4);
												num2 = 5;
												num5 = 5;
												while (true)
												{
													object obj;
													switch (((object)bigInteger != null) ? 12 : 0)
													{
													case 4:
													case 10:
														break;
													case 8:
														goto IL_0041;
													case 6:
													case 11:
														goto IL_005a;
													case 7:
														goto IL_0079;
													case 1:
														goto IL_00b7;
													default:
														random = new Random();
														num4 = 0;
														num2 = 10;
														num5 = 10;
														break;
													case 0:
														num2 = 13;
														num5 = 13;
														goto case 13;
													case 12:
														obj = bigInteger.ToString();
														goto IL_01a7;
													case 13:
														obj = null;
														goto IL_01a7;
													case 5:
														continue;
													case 2:
														goto IL_01d7;
													case 9:
														goto IL_020a;
													case 3:
														goto IL_024d;
														IL_01a7:
														Console.WriteLine((string)obj + "\n");
														return;
													}
													break;
												}
												break;
											}
											num2 = 2;
											num5 = 2;
											goto IL_01d7;
											IL_01d7:
											Console.WriteLine(" <PASSED>.");
											num4++;
											num2 = 4;
											num5 = 4;
											break;
										}
										break;
									}
									goto IL_0027;
									IL_020a:;
								}
								break;
							}
							num3 = (int)(random.NextDouble() * 1024.0);
							num2 = 6;
							num5 = 6;
						}
					}
					IL_024d:;
				}
				break;
			}
		}
	}
}
