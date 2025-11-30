using System;
using System.Runtime.InteropServices;

namespace loader
{
	public class GClass20
	{
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate uint Delegate0(IntPtr intptr_0, uint uint_0, IntPtr intptr_1);

		[DllImport("kernel32.dll")]
		private static extern bool VirtualProtect(IntPtr intptr_0, uint uint_0, uint uint_1, out uint uint_2);

		[DllImport("kernel32.dll")]
		private static extern IntPtr VirtualAlloc(IntPtr intptr_0, uint uint_0, uint uint_1, uint uint_2);

		[DllImport("kernel32.dll")]
		private static extern bool VirtualFree(IntPtr intptr_0, uint uint_0, uint uint_1);

		[DllImport("kernel32.dll")]
		private static extern IntPtr GetModuleHandle(string string_0);

		[DllImport("kernel32.dll")]
		private static extern IntPtr LoadLibrary(string string_0);

		[DllImport("kernel32.dll")]
		private static extern IntPtr GetProcAddress(IntPtr intptr_0, IntPtr intptr_1);

		[DllImport("kernel32.dll")]
		private static extern IntPtr RtlMoveMemory(IntPtr intptr_0, IntPtr intptr_1, uint uint_0);

		public static IntPtr smethod_0(IntPtr intptr_0, int int_0)
		{
			return new IntPtr(intptr_0.ToInt64() + int_0);
		}

		private static void smethod_1(byte[] byte_0, IntPtr intptr_0, IntPtr intptr_1, int int_0)
		{
			Class8.Struct8 struct8_;
			struct8_ = default(Class8.Struct8);
			Class8.smethod_0(ref struct8_, byte_0, 16);
			byte[] byte_;
			byte_ = new byte[int_0];
			Marshal.Copy(intptr_1, byte_, 0, int_0);
			Class8.smethod_1(ref struct8_, byte_, ref byte_, int_0);
			Marshal.Copy(byte_, 0, intptr_0, int_0);
		}

		private static void smethod_2(IntPtr intptr_0)
		{
			VirtualFree(intptr_0, 0u, 32768u);
		}

		public static IntPtr smethod_3(IntPtr intptr_0)
		{
			int uint_;
			uint_ = Marshal.ReadInt32(intptr_0, 60);
			return GClass21.smethod_1(intptr_0, (uint)uint_);
		}

		public static IntPtr smethod_4(IntPtr intptr_0)
		{
			int num;
			num = Marshal.ReadInt32(intptr_0, 60);
			int int_;
			int_ = num + 20 + 4;
			return smethod_0(intptr_0, int_);
		}

		public static IntPtr smethod_5(IntPtr intptr_0)
		{
			IntPtr intPtr;
			intPtr = smethod_4(intptr_0);
			short num;
			num = Marshal.ReadInt16(intPtr);
			int int_;
			int_ = 96;
			if (num != 267)
			{
				int_ = 112;
			}
			return smethod_0(intPtr, int_);
		}

		public static IntPtr smethod_6(IntPtr intptr_0)
		{
			IntPtr intPtr;
			intPtr = smethod_4(intptr_0);
			short num;
			num = Marshal.ReadInt16(intPtr);
			int num2;
			num2 = 96;
			if (num != 267)
			{
				num2 = 112;
			}
			return smethod_0(intPtr, num2 + 128);
		}

		private static bool smethod_7(IntPtr intptr_0)
		{
			IntPtr ptr;
			ptr = smethod_4(intptr_0);
			short num;
			num = Marshal.ReadInt16(ptr);
			if (num != 267)
			{
				return true;
			}
			return false;
		}

		private static uint smethod_8(IntPtr intptr_0)
		{
			IntPtr ptr;
			ptr = smethod_4(intptr_0);
			return (uint)Marshal.ReadInt32(ptr, 56);
		}

		private static uint smethod_9(IntPtr intptr_0)
		{
			IntPtr ptr;
			ptr = smethod_4(intptr_0);
			return (uint)Marshal.ReadInt32(ptr, 60);
		}

		public static IntPtr smethod_10(IntPtr intptr_0)
		{
			IntPtr ptr;
			ptr = smethod_4(intptr_0);
			int num;
			num = Marshal.ReadInt32(ptr, 16);
			if (num == 0)
			{
				return IntPtr.Zero;
			}
			return smethod_0(intptr_0, num);
		}

		private static void smethod_11(IntPtr intptr_0, IntPtr intptr_1)
		{
			int num;
			num = 0;
			Marshal.WriteInt32(intptr_0, 0, 23117);
			Marshal.WriteInt32(intptr_0, 60, 64);
			Marshal.WriteInt32(intptr_0, 64, 17744);
			ushort num2;
			num2 = (ushort)Marshal.ReadInt16(intptr_1, 4);
			Marshal.WriteInt16(intptr_0, 68, (short)num2);
			ushort num3;
			num3 = (ushort)Marshal.ReadInt16(intptr_1, 8);
			Marshal.WriteInt16(intptr_0, 84, (short)num3);
			num3 = (ushort)Marshal.ReadInt16(intptr_1, 10);
			Marshal.WriteInt16(intptr_0, 86, (short)num3);
			IntPtr zero;
			zero = IntPtr.Zero;
			if (num2 == 332)
			{
				num3 = (ushort)Marshal.ReadInt16(intptr_1, 12);
				Marshal.WriteInt16(intptr_0, 88, (short)num3);
				uint val;
				val = (uint)Marshal.ReadInt32(intptr_1, 18);
				Marshal.WriteInt32(intptr_0, 116, (int)val);
				num3 = (ushort)Marshal.ReadInt16(intptr_1, 42);
				Marshal.WriteInt16(intptr_0, 156, (short)num3);
				num3 = (ushort)Marshal.ReadInt16(intptr_1, 44);
				Marshal.WriteInt16(intptr_0, 158, (short)num3);
				Marshal.WriteInt32(intptr_0, 180, 16);
				zero = smethod_0(intptr_0, 184);
			}
			else
			{
				num3 = (ushort)Marshal.ReadInt16(intptr_1, 12);
				Marshal.WriteInt16(intptr_0, 88, (short)num3);
				long val2;
				val2 = Marshal.ReadInt64(intptr_1, 18);
				Marshal.WriteInt64(intptr_0, 112, val2);
				num3 = (ushort)Marshal.ReadInt16(intptr_1, 42);
				Marshal.WriteInt16(intptr_0, 156, (short)num3);
				num3 = (ushort)Marshal.ReadInt16(intptr_1, 44);
				Marshal.WriteInt16(intptr_0, 158, (short)num3);
				Marshal.WriteInt32(intptr_0, 196, 16);
				zero = smethod_0(intptr_0, 200);
			}
			uint val3;
			val3 = (uint)Marshal.ReadInt32(intptr_1, 14);
			Marshal.WriteInt32(intptr_0, 104, (int)val3);
			for (num = 0; num <= 2; num++)
			{
				uint val4;
				val4 = (uint)Marshal.ReadInt32(intptr_1, 46 + num * 8);
				Marshal.WriteInt32(zero, num * 8, (int)val4);
				val4 = (uint)Marshal.ReadInt32(intptr_1, 46 + num * 8 + 4);
				Marshal.WriteInt32(zero, num * 8 + 4, (int)val4);
			}
		}

		private static void smethod_12(IntPtr intptr_0, IntPtr intptr_1)
		{
			uint num;
			num = 0u;
			uint num2;
			num2 = 0u;
			uint num3;
			num3 = 0u;
			ushort num4;
			num4 = (ushort)Marshal.ReadInt16(intptr_1, 6);
			for (ushort num5 = 0; num5 < num4; num5 = (ushort)(num5 + 1))
			{
				num = (uint)Marshal.ReadInt32(intptr_1, 94 + 36 * num5);
				num2 = (uint)Marshal.ReadInt32(intptr_1, 94 + 36 * num5 + 12);
				num3 = (uint)Marshal.ReadInt32(intptr_1, 94 + 36 * num5 + 8);
				if (num3 != 0)
				{
					IntPtr source;
					source = smethod_0(intptr_1, 94 + 36 * num5 + 20);
					byte[] array;
					array = new byte[16];
					Marshal.Copy(source, array, 0, 16);
					smethod_1(array, smethod_0(intptr_0, (int)num), smethod_0(intptr_1, (int)num2), (int)num3);
				}
			}
			IntPtr ptr;
			ptr = smethod_3(intptr_0);
			Marshal.WriteInt16(ptr, 6, 1);
			IntPtr ptr2;
			ptr2 = smethod_6(intptr_0);
			int val;
			val = Marshal.ReadInt32(intptr_1, 34);
			Marshal.WriteInt32(ptr2, 8, val);
			Marshal.WriteInt32(ptr2, 12, 0);
			Marshal.WriteInt32(ptr2, 36, 1610612800);
		}

		public static IntPtr smethod_13(IntPtr intptr_0, IntPtr intptr_1)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			uint num3;
			num3 = 0u;
			IntPtr intPtr;
			intPtr = default(IntPtr);
			uint num4;
			num4 = 0u;
			uint num5;
			num5 = 0u;
			uint num6;
			num6 = 0u;
			uint num7;
			num7 = 0u;
			IntPtr zero;
			zero = IntPtr.Zero;
			uint num8;
			num8 = (uint)Marshal.ReadInt32(intptr_0, 0);
			if (num8 > 8)
			{
				num8 = (uint)Marshal.ReadInt32(intptr_0, 34);
				if (num8 == 0)
				{
					return IntPtr.Zero;
				}
				zero = VirtualAlloc(IntPtr.Zero, num8, 4096u, 64u);
				if (zero == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
				smethod_11(zero, intptr_0);
				smethod_12(zero, intptr_0);
			}
			else
			{
				num8 = smethod_8(intptr_1);
				if (num8 == 0)
				{
					return IntPtr.Zero;
				}
				num7 = 32768u;
				zero = VirtualAlloc(IntPtr.Zero, num8, 4096u, 64u);
				if (zero == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
				num8 = smethod_9(intptr_1);
				if (num8 == 0)
				{
					VirtualFree(zero, 0u, num7);
					return IntPtr.Zero;
				}
				RtlMoveMemory(zero, intptr_1, num8);
				IntPtr ptr;
				ptr = smethod_3(intptr_1);
				num2 = Marshal.ReadInt16(ptr, 6);
				intPtr = smethod_6(zero);
				for (num = 0; num < num2; num++)
				{
					num3 = (uint)Marshal.ReadInt32(intPtr, 8);
					num4 = (uint)Marshal.ReadInt32(intPtr, 12);
					num5 = (uint)Marshal.ReadInt32(intPtr, 16);
					num6 = (uint)Marshal.ReadInt32(intPtr, 20);
					if (num5 != 0 && num3 != 0)
					{
						IntPtr intptr_2;
						intptr_2 = smethod_0(intptr_1, (int)num6);
						IntPtr intptr_3;
						intptr_3 = smethod_0(zero, (int)num4);
						RtlMoveMemory(intptr_3, intptr_2, num5);
					}
					intPtr = smethod_0(intPtr, 40);
				}
			}
			return zero;
		}

		private static int smethod_14(IntPtr intptr_0, IntPtr intptr_1)
		{
			int num;
			num = 0;
			int num10;
			num10 = 0;
			IntPtr ptr;
			ptr = default(IntPtr);
			short num11;
			num11 = 0;
			int num12;
			num12 = 0;
			int num13;
			num13 = 0;
			int num14;
			num14 = 0;
			int num15;
			num15 = 0;
			long num16;
			num16 = 0L;
			bool flag;
			flag = smethod_7(intptr_1);
			int num17;
			num17 = 0;
			uint num2;
			num2 = (uint)Marshal.ReadInt32(intptr_0, 0);
			num = 21;
			int num3;
			num3 = 21;
			bool flag2;
			flag2 = true;
			while (true)
			{
				IL_042d:
				if (num2 <= 8)
				{
					IntPtr intptr_2;
					intptr_2 = smethod_5(intptr_1);
					IntPtr ptr2;
					ptr2 = smethod_0(intptr_2, 40);
					num17 = Marshal.ReadInt32(ptr2);
					ptr = smethod_4(intptr_1);
					num = 10;
					num3 = 10;
					goto IL_03d4;
				}
				num = 23;
				num3 = 23;
				goto IL_0385;
				IL_0358:
				while (true)
				{
					//IL_0358:
					num10 = Marshal.ReadInt32(intptr_1, num17 + 4);
					num = 8;
					num3 = 8;
					bool flag7;
					flag7 = true;
					while (true)
					{
						IL_00aa:
						bool flag3;
						flag3 = true;
						bool flag8;
						flag8 = true;
						while (true)
						{
							num = 17;
							num3 = 17;
							bool flag4;
							flag4 = true;
							bool flag9;
							flag9 = true;
							while (true)
							{
								IL_00c5:
								if (num10 != 0)
								{
									num13 = Marshal.ReadInt32(intptr_1, num17);
									num14 = num17 + 8;
									num2 = (uint)(num10 - 8) / 2u;
									num12 = 0;
									num = 4;
									num3 = 4;
									bool flag5;
									flag5 = true;
									bool flag10;
									flag10 = true;
									while (true)
									{
										IL_00fc:
										num = 15;
										num3 = 15;
										bool flag6;
										flag6 = true;
										bool flag11;
										flag11 = true;
										while (true)
										{
											IL_010d:
											if (num12 < num2)
											{
												num11 = Marshal.ReadInt16(intptr_1, num14 + num12 * 2);
												num = 1;
												num3 = 1;
												while (true)
												{
													switch (flag ? 7 : 20)
													{
													case 8:
													case 22:
														break;
													case 17:
														goto IL_00c5;
													case 4:
													case 9:
														goto IL_00fc;
													case 15:
														goto IL_010d;
													case 7:
														num = 2;
														num3 = 2;
														goto case 2;
													case 2:
														if ((num11 & 0xF000) == 40960)
														{
															num = 11;
															num3 = 11;
															goto case 11;
														}
														goto case 0;
													case 11:
													{
														long num4;
														num4 = Marshal.ReadInt64(intptr_1, num13 + (num11 & 0xFFF));
														long val;
														val = num4 + num16;
														Marshal.WriteInt64(intptr_1, num13 + (num11 & 0xFFF), val);
														num = 19;
														num3 = 19;
														goto case 0;
													}
													case 20:
														if ((num11 & 0xF000) == 12288)
														{
															num = 16;
															num3 = 16;
															goto case 16;
														}
														goto case 0;
													case 16:
													{
														int num5;
														num5 = Marshal.ReadInt32(intptr_1, num13 + (num11 & 0xFFF));
														num5 += num15;
														Marshal.WriteInt32(intptr_1, num13 + (num11 & 0xFFF), num5);
														num = 0;
														num3 = 0;
														goto case 0;
													}
													case 0:
													case 19:
														num12++;
														num = 9;
														num3 = 9;
														goto IL_00fc;
													default:
														num15 = 0;
														num16 = 0L;
														flag = smethod_7(intptr_1);
														num17 = 0;
														num2 = (uint)Marshal.ReadInt32(intptr_0, 0);
														num = 21;
														num3 = 21;
														goto IL_042d;
													case 1:
														continue;
													case 13:
														goto IL_02f8;
													case 5:
														goto IL_0331;
													case 3:
													case 6:
													case 18:
													case 24:
														goto IL_0358;
													case 12:
														goto IL_0365;
													case 23:
														goto IL_0385;
													case 25:
														goto IL_03a2;
													case 10:
														goto IL_03d4;
													case 14:
														goto IL_040b;
													case 21:
														goto IL_042d;
													}
													break;
												}
												break;
											}
											num = 13;
											num3 = 13;
											goto IL_02f8;
											IL_02f8:
											num17 += num10;
											num10 = Marshal.ReadInt32(intptr_1, num17 + 4);
											num = 22;
											num3 = 22;
											goto IL_00aa;
										}
										break;
									}
									break;
								}
								num = 5;
								num3 = 5;
								goto IL_0331;
								IL_0331:
								return 0;
							}
						}
					}
				}
				IL_03d4:
				if (!flag)
				{
					int num8;
					num8 = Marshal.ReadInt32(ptr, 28);
					num15 = (int)intptr_1 - num8;
					num = 18;
					num3 = 18;
					goto IL_0358;
				}
				num = 14;
				num3 = 14;
				goto IL_040b;
				IL_0385:
				IntPtr ptr3;
				ptr3 = smethod_0(intptr_0, 86);
				num17 = Marshal.ReadInt32(ptr3);
				num = 25;
				num3 = 25;
				goto IL_03a2;
				IL_03a2:
				if (flag)
				{
					num = 12;
					num3 = 12;
					goto IL_0365;
				}
				uint num7;
				num7 = (uint)Marshal.ReadInt32(intptr_0, 18);
				num15 = (int)intptr_1 - (int)num7;
				num = 6;
				num3 = 6;
				goto IL_0358;
				IL_040b:
				long num9;
				num9 = Marshal.ReadInt64(ptr, 24);
				num16 = (long)intptr_1 - num9;
				num = 24;
				num3 = 24;
				goto IL_0358;
				IL_0365:
				long num6;
				num6 = Marshal.ReadInt64(intptr_0, 18);
				num16 = (long)intptr_1 - num6;
				num = 3;
				num3 = 3;
				goto IL_0358;
			}
		}

		private static int smethod_15(IntPtr intptr_0, IntPtr intptr_1)
		{
			int num;
			num = 0;
			string text;
			text = null;
			int num2;
			num2 = 0;
			IntPtr intPtr;
			intPtr = default(IntPtr);
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			IntPtr intPtr2;
			intPtr2 = default(IntPtr);
			int num6;
			num6 = 0;
			uint num7;
			num7 = (uint)Marshal.ReadInt32(intptr_0, 0);
			if (num7 > 8)
			{
				IntPtr ptr;
				ptr = smethod_0(intptr_0, 54);
				num6 = Marshal.ReadInt32(ptr);
			}
			else
			{
				IntPtr intptr_2;
				intptr_2 = smethod_5(intptr_1);
				IntPtr ptr2;
				ptr2 = smethod_0(intptr_2, 8);
				num6 = Marshal.ReadInt32(ptr2);
			}
			num3 = Marshal.ReadInt32(intptr_1, num6);
			num4 = Marshal.ReadInt32(intptr_1, num6 + 16);
			num2 = Marshal.ReadInt32(intptr_1, num6 + 12);
			while (num3 != 0)
			{
				num = 0;
				text = Marshal.PtrToStringAnsi(smethod_0(intptr_1, num2));
				intPtr = GetModuleHandle(text);
				if (IntPtr.Zero == intPtr)
				{
					intPtr = LoadLibrary(text);
					if (IntPtr.Zero == intPtr)
					{
						return -1;
					}
				}
				num = Marshal.ReadInt32(intptr_1, num3);
				Marshal.ReadInt32(intptr_1, num4);
				while (num != 0)
				{
					intPtr2 = IntPtr.Zero;
					num5 = num;
					if ((uint)num5 > 2147483648u)
					{
						int value;
						value = (num5 & 0xFFFF);
						intPtr2 = GetProcAddress(intPtr, new IntPtr(value));
					}
					else
					{
						Marshal.PtrToStringAnsi(smethod_0(intptr_1, num5 + 2));
						intPtr2 = GetProcAddress(intPtr, smethod_0(intptr_1, num5 + 2));
					}
					if (!(IntPtr.Zero == intPtr2))
					{
						Marshal.WriteInt32(intptr_1, num4, (int)intPtr2);
						num3 += 4;
						num4 += 4;
						num = Marshal.ReadInt32(intptr_1, num3);
						Marshal.ReadInt32(intptr_1, num4);
						continue;
					}
					return -1;
				}
				num6 += 20;
				num3 = Marshal.ReadInt32(intptr_1, num6);
				num4 = Marshal.ReadInt32(intptr_1, num6 + 16);
				num2 = Marshal.ReadInt32(intptr_1, num6 + 12);
			}
			return 0;
		}

		private static int smethod_16(IntPtr intptr_0, IntPtr intptr_1)
		{
			long num;
			num = 0L;
			string text;
			text = null;
			int num2;
			num2 = 0;
			IntPtr intPtr;
			intPtr = default(IntPtr);
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			long num5;
			num5 = 0L;
			IntPtr intPtr2;
			intPtr2 = default(IntPtr);
			int num6;
			num6 = 0;
			uint num7;
			num7 = (uint)Marshal.ReadInt32(intptr_0, 0);
			if (num7 > 8)
			{
				IntPtr ptr;
				ptr = smethod_0(intptr_0, 54);
				num6 = Marshal.ReadInt32(ptr);
			}
			else
			{
				IntPtr intptr_2;
				intptr_2 = smethod_5(intptr_1);
				IntPtr ptr2;
				ptr2 = smethod_0(intptr_2, 8);
				num6 = Marshal.ReadInt32(ptr2);
			}
			num3 = Marshal.ReadInt32(intptr_1, num6);
			num4 = Marshal.ReadInt32(intptr_1, num6 + 16);
			num2 = Marshal.ReadInt32(intptr_1, num6 + 12);
			while (num3 != 0)
			{
				num = 0L;
				text = Marshal.PtrToStringAnsi(smethod_0(intptr_1, num2));
				intPtr = GetModuleHandle(text);
				if (IntPtr.Zero == intPtr)
				{
					intPtr = LoadLibrary(text);
					if (IntPtr.Zero == intPtr)
					{
						return -1;
					}
				}
				num = Marshal.ReadInt64(intptr_1, num3);
				Marshal.ReadInt64(intptr_1, num4);
				while (num != 0)
				{
					intPtr2 = IntPtr.Zero;
					num5 = num;
					if ((ulong)num5 > 9223372036854775808uL)
					{
						ulong value;
						value = (ulong)(num5 & 0xFFFF);
						intPtr2 = GetProcAddress(intPtr, new IntPtr((long)value));
					}
					else
					{
						Marshal.PtrToStringAnsi(smethod_0(intptr_1, (int)num5 + 2));
						intPtr2 = GetProcAddress(intPtr, smethod_0(intptr_1, (int)num5 + 2));
					}
					if (!(IntPtr.Zero == intPtr2))
					{
						Marshal.WriteInt64(intptr_1, num4, (long)intPtr2);
						num3 += 8;
						num4 += 8;
						num = Marshal.ReadInt64(intptr_1, num3);
						Marshal.ReadInt64(intptr_1, num4);
						continue;
					}
					return -1;
				}
				num6 += 20;
				num3 = Marshal.ReadInt32(intptr_1, num6);
				num4 = Marshal.ReadInt32(intptr_1, num6 + 16);
				num2 = Marshal.ReadInt32(intptr_1, num6 + 12);
			}
			return 0;
		}

		private static uint smethod_17(uint uint_0)
		{
			uint num;
			num = 536870912u;
			uint num2;
			num2 = 1073741824u;
			uint num3;
			num3 = 2147483648u;
			uint num4;
			num4 = 16u;
			uint num5;
			num5 = 32u;
			uint num6;
			num6 = 64u;
			uint num7;
			num7 = 4u;
			uint num8;
			num8 = 2u;
			uint num9;
			num9 = 0u;
			if ((uint_0 & 3758096384u) != 0)
			{
				return num9 | num6;
			}
			if ((uint_0 & (num2 | num3)) != 0)
			{
				return num9 | num7;
			}
			if ((uint_0 & (num | num2)) != 0)
			{
				return num9 | num5;
			}
			if ((uint_0 & num) != 0)
			{
				return num9 | num4;
			}
			return num9 | num8;
		}

		private static int smethod_18(IntPtr intptr_0, IntPtr intptr_1)
		{
			IntPtr intPtr;
			intPtr = default(IntPtr);
			ushort num;
			num = 0;
			ushort num2;
			num2 = 0;
			int num3;
			num3 = 0;
			IntPtr intPtr2;
			intPtr2 = default(IntPtr);
			int num4;
			num4 = 0;
			uint uint_;
			uint_ = 2u;
			uint num5;
			num5 = (uint)Marshal.ReadInt32(intptr_0, 0);
			if (num5 > 8)
			{
				num2 = (ushort)Marshal.ReadInt16(intptr_0, 6);
				intPtr = smethod_0(intptr_0, 94);
				for (num = 0; num < num2; num = (ushort)(num + 1))
				{
					uint uint_3;
					uint_3 = (uint)Marshal.ReadInt32(intPtr, 36 * num + 4);
					uint int_;
					int_ = (uint)Marshal.ReadInt32(intPtr, 36 * num);
					uint uint_4;
					uint_4 = (uint)Marshal.ReadInt32(intPtr, 36 * num + 16);
					uint uint_5;
					uint_5 = smethod_17(uint_4);
					uint uint_6;
					uint_6 = 0u;
					VirtualProtect(smethod_0(intptr_1, (int)int_), uint_3, uint_5, out uint_6);
				}
				num5 = (uint)Marshal.ReadInt32(intPtr, 0);
				uint uint_7;
				uint_7 = 0u;
				VirtualProtect(intptr_1, num5, uint_, out uint_7);
			}
			else
			{
				IntPtr ptr;
				ptr = smethod_3(intptr_1);
				num3 = Marshal.ReadInt16(ptr, 6);
				intPtr2 = smethod_6(intptr_1);
				for (num4 = 0; num4 < num3; num4++)
				{
					uint uint_8;
					uint_8 = (uint)Marshal.ReadInt32(intPtr2, 8);
					uint int_2;
					int_2 = (uint)Marshal.ReadInt32(intPtr2, 12);
					Marshal.ReadInt32(intPtr2, 16);
					Marshal.ReadInt32(intPtr2, 20);
					uint uint_9;
					uint_9 = (uint)Marshal.ReadInt32(intPtr2, 36);
					uint uint_10;
					uint_10 = smethod_17(uint_9);
					uint uint_2;
					uint_2 = 0u;
					VirtualProtect(smethod_0(intptr_1, (int)int_2), uint_8, uint_10, out uint_2);
					intPtr2 = smethod_0(intPtr2, 40);
				}
			}
			return 0;
		}

		public static IntPtr smethod_19(GStruct1 gstruct1_0, IntPtr intptr_0)
		{
			Delegate0 @delegate;
			@delegate = null;
			IntPtr zero;
			zero = IntPtr.Zero;
			IntPtr zero2;
			zero2 = IntPtr.Zero;
			int num;
			num = Marshal.ReadInt32(intptr_0, 0);
			byte[] array;
			array = new byte[16];
			Marshal.Copy(smethod_0(intptr_0, 8), array, 0, 16);
			IntPtr intptr_;
			intptr_ = smethod_0(intptr_0, 24);
			zero2 = Marshal.AllocHGlobal(num);
			smethod_1(array, zero2, intptr_, num);
			int int_;
			int_ = Marshal.ReadInt32(zero2, 0);
			zero = smethod_13(zero2, smethod_0(zero2, int_));
			if (zero == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			if (smethod_14(zero2, zero) != 0)
			{
				smethod_2(zero);
				return IntPtr.Zero;
			}
			if (!smethod_7(zero))
			{
				if (smethod_15(zero2, zero) != 0)
				{
					smethod_2(zero);
					return IntPtr.Zero;
				}
			}
			else if (smethod_16(zero2, zero) != 0)
			{
				smethod_2(zero);
				return IntPtr.Zero;
			}
			if (smethod_18(zero2, zero) != 0)
			{
				smethod_2(zero);
				return IntPtr.Zero;
			}
			IntPtr ptr;
			ptr = smethod_10(zero);
			@delegate = (Delegate0)Marshal.GetDelegateForFunctionPointer(ptr, typeof(Delegate0));
			if (@delegate(zero, 1u, IntPtr.Zero) == 0)
			{
				smethod_2(zero);
				return IntPtr.Zero;
			}
			Marshal.FreeHGlobal(zero2);
			return zero;
		}

		public static IntPtr smethod_20(IntPtr intptr_0, string string_0)
		{
			string text;
			text = null;
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			IntPtr intptr_;
			intptr_ = smethod_5(intptr_0);
			IntPtr ptr;
			ptr = smethod_0(intptr_, 0);
			int num5;
			num5 = Marshal.ReadInt32(ptr);
			Marshal.ReadInt32(intptr_0, num5);
			int num6;
			num6 = -1;
			int num7;
			num7 = 0;
			num7 = Marshal.ReadInt32(intptr_0, num5 + 20);
			int num8;
			num8 = Marshal.ReadInt32(intptr_0, num5 + 36);
			int num9;
			num9 = Marshal.ReadInt32(intptr_0, num5 + 16);
			if (string_0[0] == '#')
			{
				string value;
				value = string_0.Substring(1);
				num6 = Convert.ToInt32(value);
				num6 -= num9;
			}
			else
			{
				num = -1;
				num4 = Marshal.ReadInt32(intptr_0, num5 + 24);
				num3 = Marshal.ReadInt32(intptr_0, num5 + 32);
				for (num2 = 0; num2 < num4; num2++)
				{
					int int_;
					int_ = Marshal.ReadInt32(intptr_0, num3);
					text = Marshal.PtrToStringAnsi(smethod_0(intptr_0, int_));
					if (string.Compare(text, string_0) != 0)
					{
						num3 += 4;
						continue;
					}
					num = num2;
					break;
				}
				if (num >= 0)
				{
					num6 = Marshal.ReadInt16(intptr_0, num8 + num * 2);
				}
			}
			if (num6 != -1 && num6 <= num7)
			{
				int int_2;
				int_2 = Marshal.ReadInt32(intptr_0, num5 + 28);
				return smethod_0(intptr_0, Marshal.ReadInt32(smethod_0(intptr_0, int_2), num6 * 4));
			}
			return IntPtr.Zero;
		}

		public static IntPtr smethod_21(IntPtr intptr_0, IntPtr intptr_1)
		{
			int num;
			num = 11;
			int num2;
			num2 = 3;
			int num3;
			num3 = 3;
			string text;
			while (true)
			{
				switch ((intptr_1.ToInt64() >= 65535) ? 2 : 0)
				{
				case 0:
					num2 = 1;
					num3 = 1;
					goto case 1;
				case 1:
					text = "#" + intptr_1.ToInt64();
					break;
				case 2:
					text = Marshal.PtrToStringAnsi(intptr_1);
					break;
				default:
					continue;
				}
				break;
			}
			string string_;
			string_ = text;
			return smethod_20(intptr_0, string_);
		}

		public static int smethod_22(byte[] byte_0)
		{
			return BitConverter.ToInt32(byte_0, 60);
		}

		public static int smethod_23(byte[] byte_0)
		{
			int num;
			num = smethod_22(byte_0);
			return num + 20 + 4;
		}

		public static int smethod_24(byte[] byte_0)
		{
			int num;
			num = smethod_23(byte_0);
			short num2;
			num2 = BitConverter.ToInt16(byte_0, num);
			int num3;
			num3 = 96;
			if (num2 != 267)
			{
				num3 = 112;
			}
			return num + num3 + 128;
		}
	}
}
