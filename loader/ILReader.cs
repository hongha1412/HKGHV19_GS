using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace loader
{
	public sealed class ILReader : IEnumerable<GClass1>, IEnumerable
	{
		private static Type s_runtimeMethodInfoType;

		private static Type s_runtimeConstructorInfoType;

		private static OpCode[] s_OneByteOpCodes;

		private static OpCode[] s_TwoByteOpCodes;

		private int m_position;

		private GInterface2 m_resolver;

		private GInterface1 m_ilProvider;

		private byte[] m_byteArray;

		static ILReader()
		{
			int num;
			num = 3;
			int num2;
			num2 = 0;
			ushort num3;
			num3 = 0;
			OpCode opCode;
			opCode = default(OpCode);
			s_runtimeMethodInfoType = Type.GetType("System.Reflection.RuntimeMethodInfo");
			s_runtimeConstructorInfoType = Type.GetType("System.Reflection.RuntimeConstructorInfo");
			s_OneByteOpCodes = new OpCode[256];
			s_TwoByteOpCodes = new OpCode[256];
			FieldInfo[] fields;
			fields = typeof(OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public);
			FieldInfo[] array;
			array = fields;
			FieldInfo[] array2;
			array2 = array;
			int num4;
			num4 = 0;
			num2 = 7;
			int num5;
			num5 = 7;
			bool flag;
			flag = true;
			while (true)
			{
				IL_01ea:
				num2 = 4;
				num5 = 4;
				bool flag2;
				flag2 = true;
				while (true)
				{
					if (num4 < array2.Length)
					{
						FieldInfo fieldInfo;
						fieldInfo = array2[num4];
						opCode = (OpCode)fieldInfo.GetValue(null);
						num3 = (ushort)opCode.Value;
						num2 = 1;
						num5 = 1;
						while (true)
						{
							switch ((num3 < 256) ? 6 : 9)
							{
							case 2:
								return;
							case 4:
								break;
							default:
								s_runtimeMethodInfoType = Type.GetType("System.Reflection.RuntimeMethodInfo");
								s_runtimeConstructorInfoType = Type.GetType("System.Reflection.RuntimeConstructorInfo");
								s_OneByteOpCodes = new OpCode[256];
								s_TwoByteOpCodes = new OpCode[256];
								fields = typeof(OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public);
								array = fields;
								array2 = array;
								num4 = 0;
								num2 = 7;
								num5 = 7;
								goto IL_01ea;
							case 6:
								s_OneByteOpCodes[num3] = opCode;
								num2 = 3;
								num5 = 3;
								goto case 3;
							case 9:
								if ((num3 & 0xFF00) == 65024)
								{
									num2 = 8;
									num5 = 8;
									goto case 8;
								}
								goto case 3;
							case 8:
								s_TwoByteOpCodes[num3 & 0xFF] = opCode;
								num2 = 5;
								num5 = 5;
								goto case 3;
							case 3:
							case 5:
								num4++;
								num2 = 0;
								num5 = 0;
								goto IL_01ea;
							case 1:
								continue;
							case 0:
							case 7:
								goto IL_01ea;
							}
							break;
						}
						continue;
					}
					num2 = 2;
					num5 = 2;
					break;
				}
				break;
			}
		}

		public ILReader(MethodBase method, byte[] code)
		{
			int num;
			num = 18;
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			Type type;
			type = method.GetType();
			if (type != s_runtimeMethodInfoType && type != s_runtimeConstructorInfoType)
			{
				throw new ArgumentException("method must be RuntimeMethodInfo or RuntimeConstructorInfo for this constructor.");
			}
			m_ilProvider = new MethodBaseILProvider(method);
			m_resolver = new ModuleScopeTokenResolver(method);
			m_byteArray = new byte[code.Length];
			Array.Copy(code, m_byteArray, code.Length);
			m_position = 0;
		}

		public ILReader(GInterface1 ilProvider, GInterface2 tokenResolver)
		{
			int num;
			num = 2;
			if (ilProvider == null)
			{
				throw new ArgumentNullException("ilProvider");
			}
			m_resolver = tokenResolver;
			m_ilProvider = ilProvider;
			m_position = 0;
		}

		public IEnumerator<GClass1> GetEnumerator()
		{
			int num;
			num = 0;
			while (true)
			{
				int num2;
				num2 = num;
				int num3;
				num3 = 0;
				while (true)
				{
					switch (num3)
					{
					case 1:
						yield break;
					case 4:
					case 7:
						num3 = 2;
						continue;
					case 5:
						num3 = ((num2 != 1) ? 1 : 4);
						continue;
					case 3:
						num3 = 5;
						continue;
					case 2:
						if (m_position >= m_byteArray.Length)
						{
							num3 = 6;
							continue;
						}
						yield return Next();
						break;
					case 0:
						num3 = ((num2 == 0) ? 7 : 3);
						continue;
					case 6:
						m_position = 0;
						yield break;
					}
					break;
				}
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		private GClass1 Next()
		{
			int num;
			num = 5;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int[] array;
			array = null;
			OperandType operandType;
			operandType = OperandType.InlineBrTarget;
			int position;
			position = m_position;
			OpCode nop;
			nop = OpCodes.Nop;
			int num4;
			num4 = 0;
			byte b;
			b = ReadByte();
			if (b != 254)
			{
				nop = s_OneByteOpCodes[b];
			}
			else
			{
				b = ReadByte();
				nop = s_TwoByteOpCodes[b];
			}
			switch (nop.OperandType)
			{
			case OperandType.InlineBrTarget:
			{
				int int_;
				int_ = ReadInt32();
				return new GClass3(position, nop, int_);
			}
			case OperandType.InlineField:
				num4 = ReadInt32();
				return new GClass11(m_resolver, position, nop, num4);
			case OperandType.InlineI:
			{
				int int_2;
				int_2 = ReadInt32();
				return new GClass6(position, nop, int_2);
			}
			case OperandType.InlineI8:
			{
				long long_;
				long_ = ReadInt64();
				return new GClass7(position, nop, long_);
			}
			case OperandType.InlineMethod:
				num4 = ReadInt32();
				return new GClass12(position, nop, num4, m_resolver);
			case OperandType.InlineNone:
				return new GClass2(position, nop);
			case OperandType.InlineR:
			{
				double double_;
				double_ = ReadDouble();
				return new GClass9(position, nop, double_);
			}
			default:
				throw new BadImageFormatException("unexpected OperandType " + nop.OperandType);
			case OperandType.InlineSig:
				num4 = ReadInt32();
				return new GClass14(position, nop, num4, m_resolver);
			case OperandType.InlineString:
				num4 = ReadInt32();
				return new GClass16(position, nop, num4, m_resolver);
			case OperandType.InlineSwitch:
				num3 = ReadInt32();
				array = new int[num3];
				for (num2 = 0; num2 < num3; num2++)
				{
					array[num2] = ReadInt32();
				}
				return new GClass5(position, nop, array);
			case OperandType.InlineTok:
				num4 = ReadInt32();
				return new GClass15(position, nop, num4, m_resolver);
			case OperandType.InlineType:
				num4 = ReadInt32();
				return new GClass13(position, nop, num4, m_resolver);
			case OperandType.InlineVar:
			{
				ushort ushort_;
				ushort_ = ReadUInt16();
				return new GClass17(position, nop, ushort_);
			}
			case OperandType.ShortInlineBrTarget:
			{
				sbyte sbyte_;
				sbyte_ = ReadSByte();
				return new GClass4(position, nop, sbyte_);
			}
			case OperandType.ShortInlineI:
			{
				byte byte_2;
				byte_2 = ReadByte();
				return new GClass8(position, nop, byte_2);
			}
			case OperandType.ShortInlineR:
			{
				float float_;
				float_ = ReadSingle();
				return new GClass10(position, nop, float_);
			}
			case OperandType.ShortInlineVar:
			{
				byte byte_;
				byte_ = ReadByte();
				return new GClass18(position, nop, byte_);
			}
			}
		}

		public void Accept(GClass0 visitor)
		{
			int num;
			num = 9;
			int num2;
			num2 = 1;
			IEnumerator<GClass1> enumerator;
			enumerator = null;
			while (true)
			{
				switch (num2)
				{
				default:
					if (visitor == null)
					{
						num2 = 2;
						break;
					}
					enumerator = GetEnumerator();
					num2 = 0;
					break;
				case 2:
					throw new ArgumentNullException("argument 'visitor' can not be null");
				case 0:
					try
					{
						num2 = 3;
						while (true)
						{
							num2 = 1;
							if (!enumerator.MoveNext())
							{
								break;
							}
							GClass1 current;
							current = enumerator.Current;
							current.Accept(visitor);
							num2 = 0;
						}
						num2 = 4;
						num2 = 2;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							default:
								if (enumerator != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					return;
				}
			}
		}

		private byte ReadByte()
		{
			return m_byteArray[m_position++];
		}

		private sbyte ReadSByte()
		{
			return (sbyte)ReadByte();
		}

		private ushort ReadUInt16()
		{
			int position;
			position = m_position;
			m_position += 2;
			return BitConverter.ToUInt16(m_byteArray, position);
		}

		private uint ReadUInt32()
		{
			int position;
			position = m_position;
			m_position += 4;
			return BitConverter.ToUInt32(m_byteArray, position);
		}

		private ulong ReadUInt64()
		{
			int position;
			position = m_position;
			m_position += 8;
			return BitConverter.ToUInt64(m_byteArray, position);
		}

		private int ReadInt32()
		{
			int position;
			position = m_position;
			m_position += 4;
			return BitConverter.ToInt32(m_byteArray, position);
		}

		private long ReadInt64()
		{
			int position;
			position = m_position;
			m_position += 8;
			return BitConverter.ToInt64(m_byteArray, position);
		}

		private float ReadSingle()
		{
			int position;
			position = m_position;
			m_position += 4;
			return BitConverter.ToSingle(m_byteArray, position);
		}

		private double ReadDouble()
		{
			int position;
			position = m_position;
			m_position += 8;
			return BitConverter.ToDouble(m_byteArray, position);
		}
	}
}
