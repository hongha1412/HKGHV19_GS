#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace loader
{
	public class GClass19
	{
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate IntPtr GDelegate0(string string_0);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate IntPtr GDelegate1(IntPtr intptr_0, IntPtr intptr_1);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate int GDelegate2(IntPtr intptr_0, int int_0, [MarshalAs(UnmanagedType.LPArray)] byte[] byte_0, int int_1, [MarshalAs(UnmanagedType.LPArray)] byte[] byte_1, ref int int_2, int int_3);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate IntPtr GDelegate3(IntPtr intptr_0, IntPtr intptr_1, int int_0);

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct GStruct2
		{
			public IntPtr message;

			public IntPtr zero0;

			public GDelegate0 gdelegate0_0;

			public GDelegate1 gdelegate1_0;

			public IntPtr execute;

			public GDelegate3 gdelegate3_0;

			public IntPtr zero1;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct GStruct3
		{
			public int int_0;

			public uint uint_0;

			public GStruct2 gstruct2_0;
		}

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate int GDelegate4(ref GStruct3 gstruct3_0, IntPtr intptr_0);

		public static IntPtr imagebase;

		public static byte[] g_loader_context = new byte[48]
		{
			44,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			160,
			71,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			112,
			143,
			15,
			37,
			168,
			105,
			95,
			76,
			99,
			106,
			252,
			17,
			215,
			153,
			167,
			133,
			221,
			221,
			221,
			221
		};

		public static GStruct1 gstruct1_0;

		public static IntPtr g_hHeap = IntPtr.Zero;

		public static GStruct3 gstruct3_0;

		private static List<GStruct0> g_module = new List<GStruct0>();

		private static StreamWriter streamWriter_0 = null;

		private static string string_0 = "log.txt";

		private static int int_0 = 0;

		public static byte[] vb_key = new byte[32]
		{
			71,
			78,
			85,
			0,
			244,
			97,
			255,
			43,
			125,
			27,
			216,
			151,
			25,
			248,
			255,
			88,
			230,
			71,
			133,
			225,
			148,
			157,
			26,
			220,
			69,
			213,
			236,
			187,
			227,
			146,
			124,
			70
		};

		private static void smethod_0(int int_1)
		{
			Environment.Exit(int_1);
			Environment.FailFast($"{int_1:X}");
		}

		[DllImport("kernel32.dll")]
		private static extern IntPtr HeapCreate(int int_1, UIntPtr uintptr_0, UIntPtr uintptr_1);

		[DllImport("kernel32.dll")]
		private static extern IntPtr HeapAlloc(IntPtr intptr_0, int int_1, UIntPtr uintptr_0);

		[DllImport("kernel32.dll")]
		private static extern int HeapFree(IntPtr intptr_0, int int_1, IntPtr intptr_1);

		public static IntPtr smethod_1(int int_1)
		{
			int num;
			num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					g_hHeap = HeapCreate(0, UIntPtr.Zero, UIntPtr.Zero);
					num = 2;
					continue;
				default:
					if (g_hHeap == IntPtr.Zero)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					break;
				}
				break;
			}
			return HeapAlloc(g_hHeap, 0, (UIntPtr)(ulong)int_1);
		}

		public static IntPtr smethod_2(IntPtr intptr_0, IntPtr intptr_1, int int_1)
		{
			Class8.Struct8 struct8_;
			struct8_ = default(Class8.Struct8);
			Class8.smethod_0(ref struct8_, gstruct1_0.byte_0, 16);
			byte[] byte_;
			byte_ = new byte[int_1];
			Marshal.Copy(intptr_1, byte_, 0, int_1);
			Class8.smethod_1(ref struct8_, byte_, ref byte_, int_1);
			Marshal.Copy(byte_, 0, intptr_0, int_1);
			return intptr_0;
		}

		public static void smethod_3(IntPtr intptr_0)
		{
			HeapFree(g_hHeap, 0, intptr_0);
		}

		public static IntPtr smethod_4(string string_1)
		{
			int num;
			num = 0;
			num = 1;
			List<GStruct0>.Enumerator enumerator;
			enumerator = default(List<GStruct0>.Enumerator);
			int num2;
			num2 = 0;
			byte[] array;
			array = null;
			GStruct0 gStruct;
			gStruct = default(GStruct0);
			string text;
			text = null;
			IntPtr intPtr;
			intPtr = default(IntPtr);
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(string_1))
					{
						num = 2;
						break;
					}
					enumerator = g_module.GetEnumerator();
					num = 0;
					break;
				case 2:
					return imagebase;
				case 0:
					try
					{
						num = 11;
						while (true)
						{
							num = 1;
							if (!enumerator.MoveNext())
							{
								break;
							}
							gStruct = enumerator.Current;
							num2 = 0;
							array = new byte[12];
							num = 6;
							while (true)
							{
								num = 12;
								if (num2 < 12)
								{
									array[num2] = (byte)((gStruct.name[num2] - 1) ^ gStruct.byte_0[num2]);
									num = 9;
									if (array[num2] == 0)
									{
										break;
									}
									num = 2;
									num2++;
									num = 8;
									continue;
								}
								num = 0;
								break;
							}
							text = Encoding.ASCII.GetString(array, 0, num2);
							num = 4;
							if (string_1 == text)
							{
								num = 3;
								intPtr = (IntPtr)(long)gStruct.ulong_0;
								num = 7;
								return intPtr;
							}
						}
						num = 10;
						num = 5;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					return IntPtr.Zero;
				}
			}
		}

		private static void smethod_5(string string_1)
		{
			Debug.Write(string_1);
		}

		private static void smethod_6(string string_1)
		{
			Debug.WriteLine(string_1);
		}

		private static void smethod_7()
		{
			int num;
			num = 3;
			int num2;
			num2 = 0;
			string name;
			name = Assembly.GetExecutingAssembly().GetModules()[0].Name;
			string text;
			text = DateTime.Now.ToLocalTime().ToString("yyyy.MM.dd_hh.mm.ss");
			string str;
			str = "log_" + name + "_execute_" + text + ".txt";
			num2 = 10;
			int num3;
			num3 = 10;
			while (true)
			{
				switch ((!Directory.Exists("d:")) ? 3 : 5)
				{
				case 11:
					return;
				default:
					name = Assembly.GetExecutingAssembly().GetModules()[0].Name;
					text = DateTime.Now.ToLocalTime().ToString("yyyy.MM.dd_hh.mm.ss");
					str = "log_" + name + "_execute_" + text + ".txt";
					num2 = 10;
					num3 = 10;
					continue;
				case 3:
					string_0 = str;
					num2 = 7;
					num3 = 7;
					goto case 0;
				case 5:
					if (!Directory.Exists("d:\\log"))
					{
						num2 = 6;
						num3 = 6;
						goto case 6;
					}
					goto case 4;
				case 6:
					Directory.CreateDirectory("d:\\log");
					num2 = 4;
					num3 = 4;
					goto case 4;
				case 4:
					num2 = 9;
					num3 = 9;
					goto case 9;
				case 9:
					if (Directory.Exists("d:\\log"))
					{
						num2 = 8;
						num3 = 8;
						goto case 8;
					}
					goto case 0;
				case 8:
					string_0 = "d:\\log\\" + str;
					num2 = 0;
					num3 = 0;
					goto case 0;
				case 0:
				case 7:
					smethod_5("log file: " + string_0);
					streamWriter_0 = new StreamWriter(string_0, false);
					num2 = 2;
					num3 = 2;
					goto case 2;
				case 2:
					if (streamWriter_0 != null)
					{
						num2 = 1;
						num3 = 1;
						break;
					}
					return;
				case 10:
					continue;
				case 1:
					break;
				}
				break;
			}
			streamWriter_0.WriteLine(DateTime.Now.ToLocalTime().ToString());
			streamWriter_0.Close();
			streamWriter_0 = new StreamWriter(string_0, true);
			num2 = 11;
			num3 = 11;
		}

		private static void smethod_8(string string_1)
		{
			int num;
			num = 6;
			try
			{
				int_0++;
				if (int_0 >= 100)
				{
					int_0 = 0;
					streamWriter_0.Close();
					streamWriter_0 = new StreamWriter(string_0, true);
				}
				if (streamWriter_0 == null)
				{
					smethod_7();
				}
				if (streamWriter_0 != null)
				{
					streamWriter_0.Write(string_1);
					streamWriter_0.Flush();
				}
				else
				{
					smethod_5("fail to output: " + string_1);
				}
			}
			catch (Exception ex)
			{
				smethod_5("fail to output: " + string_1 + "as " + ex.Message);
			}
		}

		private static void smethod_9(string string_1)
		{
			int num;
			num = 16;
			try
			{
				int_0++;
				if (int_0 >= 100)
				{
					int_0 = 0;
					streamWriter_0.Close();
					streamWriter_0 = new StreamWriter(string_0, true);
				}
				if (streamWriter_0 == null)
				{
					smethod_7();
				}
				if (streamWriter_0 != null)
				{
					streamWriter_0.WriteLine(string_1);
					streamWriter_0.Flush();
				}
				else
				{
					smethod_5("fail to outputline: " + string_1);
				}
			}
			catch (Exception ex)
			{
				smethod_5("fail to outputline: " + string_1 + "as " + ex.Message);
			}
		}

		public static int smethod_10(object[] object_0, int int_1, int int_2, int int_3)
		{
			int num;
			num = 5;
			try
			{
				StackTrace stackTrace;
				stackTrace = new StackTrace();
				StackFrame frame;
				frame = stackTrace.GetFrame(1);
				MethodBase method;
				method = frame.GetMethod();
				smethod_8("execute: " + method.ToString());
				if (method.ReflectedType != null)
				{
					smethod_9(" in " + method.ReflectedType.ToString());
				}
			}
			catch (Exception)
			{
				smethod_9("\t----catch exeption when logging execution");
			}
			IntPtr intptr_;
			intptr_ = GClass21.smethod_5(imagebase, (uint)int_1);
			byte[] array;
			array = GClass21.smethod_7(object_0);
			byte[] array2;
			array2 = new byte[array.Length];
			int int_4;
			int_4 = array.Length;
			GDelegate2 gDelegate;
			gDelegate = (GDelegate2)Marshal.GetDelegateForFunctionPointer(gstruct3_0.gstruct2_0.execute, typeof(GDelegate2));
			gDelegate(intptr_, int_2, array, int_4, array2, ref int_4, int_3);
			object[] array3;
			array3 = GClass21.smethod_14(array2);
			for (int i = 0; i < array3.Length; i++)
			{
				object_0[i] = array3[i];
			}
			return 0;
		}

		public static int smethod_11(byte[] byte_0, byte[] byte_1)
		{
			int num;
			num = byte_1.Length;
			IntPtr intPtr;
			intPtr = Marshal.AllocHGlobal(num);
			Marshal.Copy(byte_1, 0, intPtr, num);
			gstruct3_0.gstruct2_0.gdelegate3_0(intPtr, intPtr, num);
			Marshal.Copy(intPtr, byte_0, 0, num);
			Marshal.FreeHGlobal(intPtr);
			return 0;
		}

		public static IntPtr smethod_12(IntPtr intptr_0, IntPtr intptr_1, int int_1)
		{
			Class8.Struct8 struct8_;
			struct8_ = default(Class8.Struct8);
			byte[] array;
			array = new byte[32];
			for (int i = 0; i < 32; i++)
			{
				array[i] = (byte)((vb_key[i] ^ 0x3C) - 195);
			}
			Class8.smethod_0(ref struct8_, array, 32);
			byte[] byte_;
			byte_ = new byte[int_1];
			Marshal.Copy(intptr_1, byte_, 0, int_1);
			Class8.smethod_1(ref struct8_, byte_, ref byte_, int_1);
			Marshal.Copy(byte_, 0, intptr_0, int_1);
			return intptr_0;
		}

		public static void smethod_13(GStruct1 gstruct1_1)
		{
			gstruct3_0.int_0 = Marshal.SizeOf(gstruct3_0);
			gstruct3_0.uint_0 = gstruct1_1.uint_0;
			gstruct3_0.gstruct2_0.message = IntPtr.Zero;
			gstruct3_0.gstruct2_0.gdelegate0_0 = smethod_4;
			gstruct3_0.gstruct2_0.gdelegate1_0 = GClass20.smethod_21;
			gstruct3_0.gstruct2_0.gdelegate3_0 = smethod_12;
		}

		public static IntPtr smethod_14(GStruct0 gstruct0_0, IntPtr intptr_0)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			IntPtr intPtr;
			intPtr = intptr_0;
			int num3;
			num3 = Marshal.ReadInt32(intptr_0, 4);
			if ((num3 & 1) != 0)
			{
				int num4;
				num4 = Marshal.ReadInt32(intptr_0, 0);
				IntPtr intPtr2;
				intPtr2 = smethod_1(num4);
				IntPtr source;
				source = GClass21.smethod_1(intptr_0, 12u);
				IntPtr destination;
				destination = GClass21.smethod_1(intPtr2, 12u);
				int num5;
				num5 = num4 - 12;
				Class8.Struct8 struct8_;
				struct8_ = default(Class8.Struct8);
				Class8.smethod_0(ref struct8_, gstruct0_0.byte_0, 16);
				byte[] byte_;
				byte_ = new byte[num5];
				Marshal.Copy(source, byte_, 0, num5);
				Class8.smethod_1(ref struct8_, byte_, ref byte_, num5);
				Marshal.Copy(byte_, 0, destination, num5);
				Marshal.WriteInt32(intPtr2, num4);
				int val;
				val = Marshal.ReadInt32(intptr_0, 8);
				Marshal.WriteInt32(intPtr2, 8, val);
				intPtr = intPtr2;
			}
			num2 = Marshal.ReadInt32(intPtr, 8);
			if (num2 != 0)
			{
				for (num = Marshal.ReadInt32(intPtr, num2); num != 0; num = Marshal.ReadInt32(intPtr, num2))
				{
					int uint_;
					uint_ = Marshal.ReadInt32(intPtr, num);
					IntPtr intptr_;
					intptr_ = GClass21.smethod_1(intPtr, (uint)uint_);
					GClass21.smethod_0(intPtr, num, intptr_);
					num2 += 4;
				}
			}
			return intPtr;
		}

		public static int smethod_15(ref GStruct0 gstruct0_0)
		{
			IntPtr intPtr;
			intPtr = GClass20.smethod_19(gstruct1_0, GClass21.smethod_5(imagebase, (uint)gstruct0_0.ulong_0));
			if (intPtr == IntPtr.Zero)
			{
				return 10;
			}
			gstruct0_0.ulong_0 = (ulong)(long)intPtr;
			return 0;
		}

		public static int smethod_16(ref GStruct3 gstruct3_1)
		{
			int num;
			num = 10;
			int num2;
			num2 = 0;
			IntPtr intPtr;
			intPtr = default(IntPtr);
			GDelegate4 gDelegate;
			gDelegate = null;
			IntPtr intPtr2;
			intPtr2 = default(IntPtr);
			IntPtr intptr_;
			intptr_ = default(IntPtr);
			bool flag;
			flag = true;
			while (true)
			{
				IL_031a:
				int num3;
				num3 = 0;
				IntPtr intPtr3;
				intPtr3 = GClass21.smethod_5(imagebase, gstruct1_0.uint_2);
				int num4;
				num4 = Marshal.SizeOf(intPtr3) * 8;
				GStruct0 gstruct0_;
				gstruct0_ = (GStruct0)Marshal.PtrToStructure(intPtr3, typeof(GStruct0));
				num2 = 13;
				int num5;
				num5 = 13;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num2 = 5;
					num5 = 5;
					while (true)
					{
						switch ((gstruct0_.ulong_0 == 0L) ? 14 : 15)
						{
						case 4:
						case 13:
							break;
						case 15:
							if (gstruct0_.uint_0 == num4)
							{
								num2 = 8;
								num5 = 8;
								goto case 8;
							}
							goto case 3;
						case 8:
							num3 = smethod_15(ref gstruct0_);
							num2 = 1;
							num5 = 1;
							goto case 1;
						case 1:
							if (num3 != 0)
							{
								num2 = 7;
								num5 = 7;
								goto case 7;
							}
							goto case 9;
						case 7:
							smethod_0(num3);
							num2 = 9;
							num5 = 9;
							goto case 9;
						case 9:
							g_module.Add(gstruct0_);
							intPtr2 = GClass20.smethod_20((IntPtr)(long)gstruct0_.ulong_0, "vb_onload");
							num2 = 12;
							num5 = 12;
							goto case 12;
						case 12:
							if (intPtr2 != IntPtr.Zero)
							{
								num2 = 16;
								num5 = 16;
								goto case 16;
							}
							goto case 3;
						case 16:
							intptr_ = IntPtr.Zero;
							num2 = 2;
							num5 = 2;
							goto case 2;
						case 2:
							if (gstruct0_.ulong_1 != 0)
							{
								num2 = 17;
								num5 = 17;
								goto case 17;
							}
							goto case 0;
						case 17:
							intPtr = smethod_14(gstruct0_, GClass21.smethod_5(imagebase, (uint)gstruct0_.ulong_1));
							num2 = 18;
							num5 = 18;
							goto case 18;
						case 18:
							if (intPtr != IntPtr.Zero)
							{
								num2 = 11;
								num5 = 11;
								goto case 11;
							}
							goto case 0;
						case 11:
							intptr_ = GClass21.smethod_1(intPtr, 12u);
							num2 = 0;
							num5 = 0;
							goto case 0;
						case 0:
							gDelegate = (GDelegate4)Marshal.GetDelegateForFunctionPointer(intPtr2, typeof(GDelegate4));
							num2 = 10;
							num5 = 10;
							goto case 10;
						case 10:
							if (gDelegate(ref gstruct3_1, intptr_) != 0)
							{
								num2 = 6;
								num5 = 6;
								goto case 6;
							}
							goto case 3;
						case 6:
							smethod_0(12);
							num2 = 3;
							num5 = 3;
							goto case 3;
						case 3:
							intPtr3 = GClass21.smethod_1(intPtr3, (uint)Marshal.SizeOf(gstruct0_));
							gstruct0_ = (GStruct0)Marshal.PtrToStructure(intPtr3, typeof(GStruct0));
							num2 = 4;
							num5 = 4;
							break;
						case 14:
						{
							int num6;
							num6 = gstruct1_0.byte_0.Length;
							IntPtr intPtr4;
							intPtr4 = Marshal.AllocHGlobal(num6);
							Marshal.Copy(gstruct1_0.byte_0, 0, intPtr4, num6);
							gstruct3_0.gstruct2_0.gdelegate3_0(intPtr4, intPtr4, num6);
							Marshal.Copy(intPtr4, gstruct1_0.byte_0, 0, num6);
							Marshal.FreeHGlobal(intPtr4);
							return num3;
						}
						case 5:
							continue;
						default:
							goto IL_031a;
						}
						break;
					}
				}
			}
		}

		public static void smethod_17()
		{
		}

		public static void smethod_18(byte[] byte_0)
		{
			Class8.Struct8 struct8_;
			struct8_ = default(Class8.Struct8);
			byte[] array;
			array = new byte[32];
			for (int i = 0; i < 32; i++)
			{
				array[i] = (byte)((vb_key[i] ^ 0x3C) - 195);
			}
			Class8.smethod_0(ref struct8_, array, 32);
			Class8.smethod_1(ref struct8_, byte_0, ref byte_0, byte_0.Length);
		}
	}
}
