using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace loader
{
	public class GClass21
	{
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct GStruct4
		{
			public IntPtr BaseAddress;

			public IntPtr AllocationBase;

			public int int_0;

			public int int_1;

			public int int_2;

			public int int_3;

			public int int_4;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct GStruct5
		{
			public IntPtr BaseAddress;

			public IntPtr AllocationBase;

			public int int_0;

			public int int_1;

			public ulong ulong_0;

			public int int_2;

			public int int_3;

			public int int_4;

			public int int_5;
		}

		public enum GEnum0
		{
			STKTYPE_I32 = 0,
			STKTYPE_I32_B1 = 1,
			STKTYPE_I32_C2 = 2,
			STKTYPE_I32_I1 = 3,
			STKTYPE_I32_U1 = 4,
			STKTYPE_I32_I2 = 5,
			STKTYPE_I32_U2 = 6,
			STKTYPE_I32_I4 = 7,
			STKTYPE_I32_U4 = 8,
			STKTYPE_I64 = 0x10,
			STKTYPE_I64_I8 = 17,
			STKTYPE_I64_U8 = 18,
			STKTYPE_F80 = 33
		}

		public struct GStruct6
		{
			public uint uint_0;

			public uint uint_1;

			public ulong ulong_0;
		}

		public const int PAGE_READWRITE = 4;

		public const int PAGE_READONLY = 2;

		private static int int_0 = 16;

		public static bool bool_0 = false;

		public static byte[] image_bytes;

		[DllImport("kernel32.dll")]
		private static extern bool VirtualProtect(IntPtr intptr_0, int int_1, int int_2, out int int_3);

		[DllImport("kernel32.dll")]
		private static extern int VirtualQuery(IntPtr intptr_0, out GStruct4 gstruct4_0, int int_1);

		[DllImport("kernel32.dll", EntryPoint = "VirtualQuery")]
		private static extern int VirtualQuery_1(IntPtr intptr_0, out GStruct5 gstruct5_0, int int_1);

		public static void smethod_0(IntPtr intptr_0, int int_1, IntPtr intptr_1)
		{
			GStruct4 gStruct;
			gStruct = default(GStruct4);
			GStruct5 gStruct2;
			gStruct2 = default(GStruct5);
			if (Marshal.SizeOf(intptr_0) == 4)
			{
				gStruct = default(GStruct4);
				VirtualQuery(intptr_0, out gStruct, Marshal.SizeOf(gStruct));
				if ((gStruct.int_3 & 2) != 0)
				{
					int int_2;
					int_2 = 0;
					VirtualProtect(intptr_0, int_1 + 8, 4, out int_2);
					Marshal.WriteIntPtr(intptr_0, int_1, intptr_1);
					VirtualProtect(intptr_0, int_1 + 8, int_2, out int_2);
				}
				else
				{
					Marshal.WriteIntPtr(intptr_0, int_1, intptr_1);
				}
			}
			else
			{
				gStruct2 = default(GStruct5);
				VirtualQuery_1(intptr_0, out gStruct2, Marshal.SizeOf(gStruct2));
				if ((gStruct2.int_3 & 2) != 0)
				{
					int int_3;
					int_3 = 0;
					VirtualProtect(intptr_0, int_1 + 8, 4, out int_3);
					Marshal.WriteIntPtr(intptr_0, int_1, intptr_1);
					VirtualProtect(intptr_0, int_1 + 8, int_3, out int_3);
				}
				else
				{
					Marshal.WriteIntPtr(intptr_0, int_1, intptr_1);
				}
			}
		}

		public static IntPtr smethod_1(IntPtr intptr_0, uint uint_0)
		{
			return new IntPtr(intptr_0.ToInt64() + uint_0);
		}

		public static IntPtr smethod_2()
		{
			Assembly executingAssembly;
			executingAssembly = Assembly.GetExecutingAssembly();
			Module i;
			i = executingAssembly.GetModules()[0];
			return Marshal.GetHINSTANCE(i);
		}

		public static bool smethod_3(IntPtr intptr_0)
		{
			int num;
			num = 0;
			bool result;
			result = false;
			while (true)
			{
				IntPtr intptr_;
				intptr_ = GClass20.smethod_5(intptr_0);
				IntPtr ptr;
				ptr = smethod_1(intptr_, 112u);
				int num2;
				num2 = Marshal.ReadInt32(ptr);
				num = 2;
				int num3;
				num3 = 2;
				while (true)
				{
					switch ((num2 == 0) ? 1 : 0)
					{
					case 0:
						try
						{
							while (true)
							{
								int num4;
								num4 = Marshal.ReadInt32(intptr_0, num2);
								num = 3;
								int num5;
								num5 = 3;
								while (true)
								{
									switch ((num4 != 72) ? 1 : 0)
									{
									case 1:
										goto end_IL_0052;
									case 0:
										result = false;
										num = 2;
										num5 = 2;
										goto case 2;
									case 2:
										return result;
									case 3:
										continue;
									}
									break;
								}
							}
							end_IL_0052:;
						}
						catch (Exception)
						{
						}
						return true;
					case 1:
						return false;
					case 2:
						continue;
					}
					break;
				}
			}
		}

		private static uint smethod_4(IntPtr intptr_0, uint uint_0)
		{
			uint num;
			num = 0u;
			uint num2;
			num2 = 0u;
			uint num3;
			num3 = 0u;
			uint result;
			result = 0u;
			IntPtr ptr;
			ptr = GClass20.smethod_3(intptr_0);
			int num4;
			num4 = Marshal.ReadInt16(ptr, 6);
			IntPtr intPtr;
			intPtr = GClass20.smethod_6(intptr_0);
			for (int i = 0; i < num4; i++)
			{
				num2 = (uint)Marshal.ReadInt32(intPtr, 8);
				num = (uint)Marshal.ReadInt32(intPtr, 12);
				Marshal.ReadInt32(intPtr, 16);
				num3 = (uint)Marshal.ReadInt32(intPtr, 20);
				if (uint_0 < num || uint_0 >= num + num2)
				{
					intPtr = smethod_1(intPtr, 40u);
					continue;
				}
				result = num3 + (uint_0 - num);
				break;
			}
			return result;
		}

		public static IntPtr smethod_5(IntPtr intptr_0, uint uint_0)
		{
			uint uint_;
			uint_ = uint_0;
			if (smethod_3(intptr_0))
			{
				uint_ = smethod_4(intptr_0, uint_0);
			}
			return smethod_1(intptr_0, uint_);
		}

		public static object smethod_6(byte[] byte_0, Type type_0)
		{
			int num;
			num = Marshal.SizeOf(type_0);
			if (num > byte_0.Length)
			{
				return null;
			}
			IntPtr intPtr;
			intPtr = Marshal.AllocHGlobal(num);
			Marshal.Copy(byte_0, 0, intPtr, num);
			object result;
			result = Marshal.PtrToStructure(intPtr, type_0);
			Marshal.FreeHGlobal(intPtr);
			return result;
		}

		public static byte[] smethod_7(object[] object_0)
		{
			int num;
			num = 19;
			object obj;
			obj = null;
			GStruct6[] array;
			array = new GStruct6[object_0.Length];
			int num2;
			num2 = 0;
			for (int i = 0; i < object_0.Length; i++)
			{
				obj = object_0[i];
				if (obj is bool)
				{
					array[num2].uint_0 = 1u;
					array[num2].ulong_0 = (ulong)(int)(((bool)obj) ? 1u : 0u);
				}
				else if (obj is char)
				{
					array[num2].uint_0 = 2u;
					array[num2].ulong_0 = (char)obj;
				}
				else if (obj is byte)
				{
					array[num2].uint_0 = 4u;
					array[num2].ulong_0 = (byte)obj;
				}
				else if (obj is sbyte)
				{
					array[num2].uint_0 = 3u;
					array[num2].ulong_0 = (ulong)(sbyte)obj;
				}
				else if (obj is short)
				{
					array[num2].uint_0 = 5u;
					array[num2].ulong_0 = (ulong)(short)obj;
				}
				else if (obj is ushort)
				{
					array[num2].uint_0 = 6u;
					array[num2].ulong_0 = (ushort)obj;
				}
				else if (obj is int)
				{
					array[num2].uint_0 = 7u;
					array[num2].ulong_0 = (ulong)(int)obj;
				}
				else if (obj is uint)
				{
					array[num2].uint_0 = 8u;
					array[num2].ulong_0 = (uint)obj;
				}
				else if (obj is long)
				{
					array[num2].uint_0 = 17u;
					array[num2].ulong_0 = (ulong)(long)obj;
				}
				else
				{
					if (!(obj is ulong))
					{
						throw new Exception("unexpected runtime type");
					}
					array[num2].uint_0 = 18u;
					array[num2].ulong_0 = (ulong)obj;
				}
				num2++;
			}
			return smethod_10(array);
		}

		public static void smethod_8(byte[] byte_0, int int_1, uint uint_0)
		{
			byte_0[int_1] = (byte)(uint_0 & 0xFF);
			byte_0[int_1 + 1] = (byte)((uint_0 >> 8) & 0xFF);
			byte_0[int_1 + 2] = (byte)((uint_0 >> 16) & 0xFF);
			byte_0[int_1 + 3] = (byte)((uint_0 >> 24) & 0xFF);
		}

		public static void smethod_9(byte[] byte_0, int int_1, ulong ulong_0)
		{
			smethod_8(byte_0, int_1, (uint)(ulong_0 & uint.MaxValue));
			smethod_8(byte_0, int_1 + 4, (uint)((ulong_0 >> 32) & uint.MaxValue));
		}

		public static byte[] smethod_10(GStruct6[] gstruct6_0)
		{
			byte[] array;
			array = new byte[gstruct6_0.Length * int_0];
			int num;
			num = 0;
			for (int i = 0; i < gstruct6_0.Length; i++)
			{
				GStruct6 gStruct;
				gStruct = gstruct6_0[i];
				smethod_8(array, num * int_0, gStruct.uint_0);
				smethod_8(array, num * int_0 + 4, gStruct.uint_1);
				smethod_9(array, num * int_0 + 8, gStruct.ulong_0);
				num++;
			}
			return array;
		}

		public static uint smethod_11(byte[] byte_0, int int_1)
		{
			uint num;
			num = 0u;
			num = (uint)(0 | byte_0[int_1]);
			num |= (uint)(byte_0[int_1 + 1] << 8);
			num |= (uint)(byte_0[int_1 + 2] << 16);
			return num | (uint)(byte_0[int_1 + 3] << 24);
		}

		public static ulong smethod_12(byte[] byte_0, int int_1)
		{
			ulong num;
			num = 0uL;
			num = (0uL | (ulong)smethod_11(byte_0, int_1));
			return num | ((ulong)smethod_11(byte_0, int_1 + 4) << 32);
		}

		private static GStruct6[] smethod_13(byte[] byte_0)
		{
			GStruct6[] array;
			array = new GStruct6[byte_0.Length / int_0];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].uint_0 = smethod_11(byte_0, i * int_0);
				array[i].uint_1 = smethod_11(byte_0, i * int_0 + 4);
				array[i].ulong_0 = smethod_12(byte_0, i * int_0 + 8);
			}
			return array;
		}

		public static object[] smethod_14(byte[] byte_0)
		{
			int num;
			num = 19;
			uint num2;
			num2 = 0u;
			GStruct6[] array;
			array = smethod_13(byte_0);
			object[] array2;
			array2 = new object[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				switch (array[i].uint_0)
				{
				case 1u:
					array2[i] = ((array[i].ulong_0 & uint.MaxValue) != 0);
					break;
				case 2u:
					array2[i] = (char)array[i].ulong_0;
					break;
				case 3u:
					array2[i] = (sbyte)array[i].ulong_0;
					break;
				case 4u:
					array2[i] = (byte)array[i].ulong_0;
					break;
				case 5u:
					array2[i] = (short)array[i].ulong_0;
					break;
				case 6u:
					array2[i] = (ushort)array[i].ulong_0;
					break;
				case 7u:
					array2[i] = (int)array[i].ulong_0;
					break;
				case 8u:
					array2[i] = (uint)array[i].ulong_0;
					break;
				case 17u:
					array2[i] = (long)array[i].ulong_0;
					break;
				case 18u:
					array2[i] = array[i].ulong_0;
					break;
				default:
					throw new Exception("unexpected returned type");
				}
			}
			return array2;
		}

		public static void smethod_15()
		{
			int num;
			num = 17;
			try
			{
				Assembly executingAssembly;
				executingAssembly = Assembly.GetExecutingAssembly();
				Module module;
				module = executingAssembly.GetModules()[0];
				Marshal.GetHINSTANCE(module);
				string fullyQualifiedName;
				fullyQualifiedName = module.FullyQualifiedName;
				int num2;
				num2 = (int)new FileInfo(fullyQualifiedName).Length;
				byte[] buffer;
				buffer = new byte[num2];
				new FileStream(fullyQualifiedName, FileMode.Open, FileAccess.Read).Read(buffer, 0, num2);
				image_bytes = buffer;
			}
			catch (Exception ex)
			{
				throw new Exception("sense exception: fail to open maps file, with exception message: " + ex.Message);
			}
		}

		private static uint smethod_16(byte[] byte_0, uint uint_0)
		{
			uint num;
			num = 0u;
			uint num2;
			num2 = 0u;
			uint num3;
			num3 = 0u;
			uint result;
			result = 0u;
			int num4;
			num4 = GClass20.smethod_22(byte_0);
			int num5;
			num5 = BitConverter.ToInt16(byte_0, num4 + 4 + 2);
			int num6;
			num6 = GClass20.smethod_24(byte_0);
			for (int i = 0; i < num5; i++)
			{
				num2 = BitConverter.ToUInt32(byte_0, num6 + 8);
				num = BitConverter.ToUInt32(byte_0, num6 + 8 + 4);
				BitConverter.ToUInt32(byte_0, num6 + 8 + 4 + 4);
				num3 = BitConverter.ToUInt32(byte_0, num6 + 8 + 4 + 4 + 4);
				if (uint_0 < num || uint_0 >= num + num2)
				{
					num6 += 40;
					continue;
				}
				result = num3 + (uint_0 - num);
				break;
			}
			return result;
		}

		public static byte[] smethod_17(uint uint_0, int int_1)
		{
			byte[] array;
			array = new byte[int_1];
			if (bool_0)
			{
				uint sourceIndex;
				sourceIndex = smethod_16(image_bytes, uint_0);
				Array.Copy(image_bytes, (int)sourceIndex, array, 0, int_1);
			}
			else
			{
				IntPtr source;
				source = smethod_5(GClass19.imagebase, uint_0);
				Marshal.Copy(source, array, 0, int_1);
			}
			return array;
		}
	}
}
