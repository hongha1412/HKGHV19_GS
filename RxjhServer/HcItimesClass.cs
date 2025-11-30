using System;

namespace RxjhServer
{
	public class HcItimesClass
	{
		private int int_0;

		private byte[] _物品;

		private byte[] _物品id;

		private int int_1;

		private int int_2;

		private int int_3;

		private int int_4;

		private int int_5;

		private Itimesx itimesx_0;

		private Itimesx itimesx_1;

		private Itimesx itimesx_2;

		private Itimesx itimesx_3;

		public int 位置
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

		public byte[] 物品
		{
			get
			{
				return _物品;
			}
			set
			{
				_物品 = value;
			}
		}

		public byte[] 物品id
		{
			get
			{
				return 得到物品Id();
			}
			set
			{
				_物品id = value;
			}
		}

		public byte[] 物品全局ID => 得到全局ID();

		public byte[] 物品数量
		{
			get
			{
				return 得到物品数量();
			}
			set
			{
				设置物品数量(value);
			}
		}

		public byte[] 物品属性 => 得到物品属性();

		public int 强化类型
		{
			get
			{
				return int_1;
			}
			set
			{
				int_1 = value;
			}
		}

		public int 强化数量
		{
			get
			{
				return int_2;
			}
			set
			{
				int_2 = value;
			}
		}

		public int 阶段类型
		{
			get
			{
				return int_3;
			}
			set
			{
				int_3 = value;
			}
		}

		public int 气功属性类型
		{
			get
			{
				return int_4;
			}
			set
			{
				int_4 = value;
			}
		}

		public int 阶段数量
		{
			get
			{
				return int_5;
			}
			set
			{
				int_5 = value;
			}
		}

		public Itimesx 属性1
		{
			get
			{
				return itimesx_0;
			}
			set
			{
				itimesx_0 = value;
			}
		}

		public Itimesx 属性2
		{
			get
			{
				return itimesx_1;
			}
			set
			{
				itimesx_1 = value;
			}
		}

		public Itimesx 属性3
		{
			get
			{
				return itimesx_2;
			}
			set
			{
				itimesx_2 = value;
			}
		}

		public Itimesx 属性4
		{
			get
			{
				return itimesx_3;
			}
			set
			{
				itimesx_3 = value;
			}
		}

		public int FLD_FJ_觉醒
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(物品, 62, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, 物品, 62, 4);
			}
		}

		public int FLD_FJ_四神之力
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(物品, 71, array, 0, 1);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, 物品, 71, 1);
			}
		}

		public int FLD_FJ_NJ
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(物品, 60, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, 物品, 60, 2);
			}
		}

		public int FLD_FJ_中级附魂
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(物品, 40, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (value > 0)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						System.Buffer.BlockCopy(Buffer.GetBytes(1), 0, 物品, 38, 2);
						num = 1;
						continue;
					case 1:
						break;
					}
					break;
				}
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, 物品, 40, 2);
			}
		}

		public byte[] 得到物品属性()
		{
			byte[] array;
			array = new byte[56];
			try
			{
				System.Buffer.BlockCopy(物品, 16, array, 0, 56);
				return array;
			}
			catch
			{
				return array;
			}
		}

		public byte[] 得到物品Id()
		{
			byte[] array;
			array = new byte[4];
			try
			{
				System.Buffer.BlockCopy(物品, 8, array, 0, 4);
				return array;
			}
			catch
			{
				return array;
			}
		}

		public byte[] 得到物品数量()
		{
			byte[] array;
			array = new byte[4];
			try
			{
				System.Buffer.BlockCopy(物品, 12, array, 0, 4);
				return array;
			}
			catch
			{
				return array;
			}
		}

		public void 设置物品数量(byte[] byte_0)
		{
			System.Buffer.BlockCopy(byte_0, 0, 物品, 12, 4);
		}

		public void 设置属性()
		{
			int num;
			num = 14;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				int num6;
				num6 = 0;
				int num7;
				num7 = 0;
				bool flag;
				flag = true;
				bool flag3;
				flag3 = true;
				while (true)
				{
					IL_001d:
					string s;
					s = "00000000";
					string s2;
					s2 = "00000000";
					string s3;
					s3 = "00000000";
					string s4;
					s4 = "00000000";
					num2 = 130;
					int num8;
					num8 = 130;
					bool flag2;
					flag2 = true;
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_0050:
						if (World.是否支持扩展物品属性位数 != 0)
						{
							num2 = 8;
							num8 = 8;
							while (true)
							{
								if (属性1.属性数量 != 0)
								{
									num2 = 15;
									num8 = 15;
									goto IL_1337;
								}
								goto IL_01de;
								IL_03f2:
								switch (num7)
								{
								default:
									num2 = 131;
									break;
								case 1:
									num2 = 95;
									break;
								case 2:
								{
									string str16;
									str16 = 属性1.属性类型.ToString();
									string str17;
									str17 = "00000";
									num3 = 属性1.属性数量;
									s = str16 + str17 + num3;
									num2 = 149;
									break;
								}
								case 3:
								{
									string str14;
									str14 = 属性1.属性类型.ToString();
									string str15;
									str15 = "0000";
									num3 = 属性1.属性数量;
									s = str14 + str15 + num3;
									num2 = 91;
									break;
								}
								case 4:
								{
									string str11;
									str11 = 属性1.属性类型.ToString();
									string str13;
									str13 = "000";
									num3 = 属性1.属性数量;
									s = str11 + str13 + num3;
									num2 = 46;
									break;
								}
								case 5:
								{
									string str9;
									str9 = 属性1.属性类型.ToString();
									string str10;
									str10 = "00";
									num3 = 属性1.属性数量;
									s = str9 + str10 + num3;
									num2 = 65;
									break;
								}
								}
								goto IL_06a8;
								IL_01de:
								num2 = 64;
								num8 = 64;
								goto IL_01e8;
								IL_01e8:
								if (属性2.属性数量 != 0)
								{
									num2 = 5;
									num8 = 5;
									goto IL_135e;
								}
								goto IL_022e;
								IL_020a:
								num3 = 属性3.属性数量;
								num6 = num3.ToString().Length;
								num2 = 84;
								num8 = 84;
								goto IL_0268;
								IL_022e:
								num2 = 161;
								num8 = 161;
								goto IL_023e;
								IL_023e:
								if (属性3.属性数量 != 0)
								{
									num2 = 129;
									num8 = 129;
									goto IL_020a;
								}
								goto IL_03b5;
								IL_0268:
								switch (num6)
								{
								default:
									num2 = 67;
									break;
								case 1:
									num2 = 22;
									break;
								case 2:
								{
									string str7;
									str7 = 属性3.属性类型.ToString();
									string str8;
									str8 = "00000";
									num3 = 属性3.属性数量;
									s3 = str7 + str8 + num3;
									num2 = 140;
									break;
								}
								case 3:
								{
									string str5;
									str5 = 属性3.属性类型.ToString();
									string str6;
									str6 = "0000";
									num3 = 属性3.属性数量;
									s3 = str5 + str6 + num3;
									num2 = 37;
									break;
								}
								case 4:
								{
									string str3;
									str3 = 属性3.属性类型.ToString();
									string str4;
									str4 = "000";
									num3 = 属性3.属性数量;
									s3 = str3 + str4 + num3;
									num2 = 51;
									break;
								}
								case 5:
								{
									string str56;
									str56 = 属性3.属性类型.ToString();
									string str2;
									str2 = "00";
									num3 = 属性3.属性数量;
									s3 = str56 + str2 + num3;
									num2 = 159;
									break;
								}
								}
								goto IL_06a8;
								IL_03b5:
								num2 = 133;
								num8 = 133;
								goto IL_03c5;
								IL_03c5:
								if (属性4.属性数量 == 0)
								{
									break;
								}
								num2 = 168;
								num8 = 168;
								goto IL_053f;
								IL_0094:
								switch (num5)
								{
								default:
									num2 = 134;
									break;
								case 1:
									num2 = 44;
									break;
								case 2:
								{
									string str54;
									str54 = 属性2.属性类型.ToString();
									string str55;
									str55 = "00000";
									num3 = 属性2.属性数量;
									s2 = str54 + str55 + num3;
									num2 = 99;
									break;
								}
								case 3:
								{
									string str45;
									str45 = 属性2.属性类型.ToString();
									string str53;
									str53 = "0000";
									num3 = 属性2.属性数量;
									s2 = str45 + str53 + num3;
									num2 = 62;
									break;
								}
								case 4:
								{
									string str23;
									str23 = 属性2.属性类型.ToString();
									string str34;
									str34 = "000";
									num3 = 属性2.属性数量;
									s2 = str23 + str34 + num3;
									num2 = 50;
									break;
								}
								case 5:
								{
									string str;
									str = 属性2.属性类型.ToString();
									string str12;
									str12 = "00";
									num3 = 属性2.属性数量;
									s2 = str + str12 + num3;
									num2 = 28;
									break;
								}
								}
								goto IL_06a8;
								IL_053f:
								num3 = 属性4.属性数量;
								num4 = num3.ToString().Length;
								num2 = 63;
								num8 = 63;
								goto IL_0562;
								IL_0562:
								switch (num4)
								{
								case 5:
								{
									string str25;
									str25 = 属性4.属性类型.ToString();
									string str26;
									str26 = "00";
									num3 = 属性4.属性数量;
									s4 = str25 + str26 + num3;
									num2 = 137;
									break;
								}
								case 4:
								{
									string str22;
									str22 = 属性4.属性类型.ToString();
									string str24;
									str24 = "000";
									num3 = 属性4.属性数量;
									s4 = str22 + str24 + num3;
									num2 = 71;
									break;
								}
								case 3:
								{
									string str20;
									str20 = 属性4.属性类型.ToString();
									string str21;
									str21 = "0000";
									num3 = 属性4.属性数量;
									s4 = str20 + str21 + num3;
									num2 = 35;
									break;
								}
								case 2:
								{
									string str18;
									str18 = 属性4.属性类型.ToString();
									string str19;
									str19 = "00000";
									num3 = 属性4.属性数量;
									s4 = str18 + str19 + num3;
									num2 = 43;
									break;
								}
								case 1:
									num2 = 170;
									break;
								default:
									num2 = 39;
									break;
								}
								goto IL_06a8;
								IL_06a8:
								string text;
								string text4;
								string text3;
								string text2;
								switch (num2)
								{
								case 139:
									return;
								case 130:
									goto IL_0050;
								case 143:
									goto IL_0094;
								case 46:
								case 65:
								case 91:
								case 114:
								case 128:
								case 149:
									goto IL_01de;
								case 64:
									goto IL_01e8;
								case 129:
									goto IL_020a;
								case 28:
								case 50:
								case 62:
								case 96:
								case 99:
								case 106:
									goto IL_022e;
								case 161:
									goto IL_023e;
								case 84:
									goto IL_0268;
								case 37:
								case 51:
								case 127:
								case 140:
								case 150:
								case 159:
									goto IL_03b5;
								case 133:
									goto IL_03c5;
								case 122:
									goto IL_03f2;
								case 168:
									goto IL_053f;
								case 63:
									goto IL_0562;
								case 22:
									if (属性3.属性类型 == 8)
									{
										num2 = 109;
										num8 = 109;
										goto case 109;
									}
									goto IL_12a2;
								case 67:
									num2 = 127;
									num8 = 127;
									goto IL_03b5;
								case 109:
									num2 = 49;
									num8 = 49;
									goto case 49;
								case 49:
									if (属性3.气功属性类型 != 0)
									{
										num2 = 48;
										num8 = 48;
										goto case 48;
									}
									goto IL_12a2;
								case 48:
									num3 = 属性3.气功属性类型;
									num2 = 166;
									num8 = 166;
									goto case 166;
								case 108:
								{
									string str31;
									str31 = num3.ToString();
									string str32;
									str32 = "000000";
									text = str31 + str32 + 属性3.属性数量;
									goto IL_12eb;
								}
								case 166:
									if (num3.ToString().Length <= 2)
									{
										num2 = 2;
										num8 = 2;
										goto case 2;
									}
									num2 = 90;
									num8 = 90;
									goto case 90;
								case 2:
									num2 = 72;
									num8 = 72;
									goto case 72;
								case 72:
								{
									string[] array21;
									array21 = new string[5]
									{
										属性3.属性类型.ToString(),
										"000",
										属性3.气功属性类型.ToString(),
										"0",
										null
									};
									array21[4] = 属性3.属性数量.ToString();
									text = string.Concat(array21);
									goto IL_12eb;
								}
								case 90:
								{
									string[] array;
									array = new string[5]
									{
										属性3.属性类型.ToString(),
										"00",
										属性3.气功属性类型.ToString(),
										"0",
										null
									};
									array[4] = 属性3.属性数量.ToString();
									text = string.Concat(array);
									goto IL_12eb;
								}
								case 44:
									if (属性2.属性类型 == 8)
									{
										num2 = 151;
										num8 = 151;
										goto case 151;
									}
									goto IL_1302;
								case 134:
									num2 = 106;
									num8 = 106;
									goto IL_022e;
								case 151:
									num2 = 158;
									num8 = 158;
									goto case 158;
								case 158:
									if (属性2.气功属性类型 != 0)
									{
										num2 = 113;
										num8 = 113;
										goto case 113;
									}
									goto IL_1302;
								case 113:
									num3 = 属性2.气功属性类型;
									num2 = 118;
									num8 = 118;
									goto case 118;
								case 118:
									if (num3.ToString().Length <= 2)
									{
										num2 = 92;
										num8 = 92;
										goto case 92;
									}
									num2 = 16;
									num8 = 16;
									goto case 16;
								case 92:
									num2 = 68;
									num8 = 68;
									goto case 68;
								case 68:
								{
									string[] array22;
									array22 = new string[5]
									{
										属性2.属性类型.ToString(),
										"000",
										属性2.气功属性类型.ToString(),
										"0",
										null
									};
									array22[4] = 属性2.属性数量.ToString();
									text4 = string.Concat(array22);
									goto IL_1321;
								}
								case 16:
								{
									string[] array23;
									array23 = new string[5]
									{
										属性2.属性类型.ToString(),
										"00",
										属性2.气功属性类型.ToString(),
										"0",
										null
									};
									array23[4] = 属性2.属性数量.ToString();
									text4 = string.Concat(array23);
									goto IL_1321;
								}
								case 155:
								{
									string str33;
									str33 = num3.ToString();
									string str35;
									str35 = "000000";
									text4 = str33 + str35 + 属性2.属性数量;
									goto IL_1321;
								}
								case 95:
									if (属性1.属性类型 == 8)
									{
										num2 = 79;
										num8 = 79;
										goto case 79;
									}
									goto IL_12bb;
								case 79:
									num2 = 14;
									num8 = 14;
									goto case 14;
								case 14:
									if (属性1.气功属性类型 != 0)
									{
										num2 = 0;
										num8 = 0;
										goto case 0;
									}
									goto IL_12bb;
								case 0:
									num3 = 属性1.气功属性类型;
									num2 = 119;
									num8 = 119;
									goto case 119;
								case 11:
								{
									string str29;
									str29 = num3.ToString();
									string str30;
									str30 = "000000";
									text3 = str29 + str30 + 属性1.属性数量;
									goto IL_12d4;
								}
								case 119:
									if (num3.ToString().Length <= 2)
									{
										num2 = 12;
										num8 = 12;
										goto case 12;
									}
									num2 = 32;
									num8 = 32;
									goto case 32;
								case 12:
									num2 = 70;
									num8 = 70;
									goto case 70;
								case 70:
								{
									string[] array19;
									array19 = new string[5]
									{
										属性1.属性类型.ToString(),
										"000",
										属性1.气功属性类型.ToString(),
										"0",
										null
									};
									array19[4] = 属性1.属性数量.ToString();
									text3 = string.Concat(array19);
									goto IL_12d4;
								}
								case 32:
								{
									string[] array20;
									array20 = new string[5]
									{
										属性1.属性类型.ToString(),
										"00",
										属性1.气功属性类型.ToString(),
										"0",
										null
									};
									array20[4] = 属性1.属性数量.ToString();
									text3 = string.Concat(array20);
									goto IL_12d4;
								}
								case 131:
									num2 = 114;
									num8 = 114;
									goto IL_01de;
								case 39:
									num2 = 160;
									num8 = 160;
									goto IL_1e6a;
								case 170:
									if (属性4.属性类型 == 8)
									{
										num2 = 80;
										num8 = 80;
										goto case 80;
									}
									goto IL_1272;
								case 80:
									num2 = 52;
									num8 = 52;
									goto case 52;
								case 52:
									if (属性4.气功属性类型 != 0)
									{
										num2 = 40;
										num8 = 40;
										goto case 40;
									}
									goto IL_1272;
								case 40:
									num3 = 属性4.气功属性类型;
									num2 = 4;
									num8 = 4;
									goto case 4;
								case 4:
									if (num3.ToString().Length <= 2)
									{
										num2 = 29;
										num8 = 29;
										goto case 29;
									}
									num2 = 144;
									num8 = 144;
									goto case 144;
								case 29:
									num2 = 58;
									num8 = 58;
									goto case 58;
								case 58:
								{
									string[] array12;
									array12 = new string[5]
									{
										属性4.属性类型.ToString(),
										"000",
										属性4.气功属性类型.ToString(),
										"0",
										null
									};
									array12[4] = 属性4.属性数量.ToString();
									text2 = string.Concat(array12);
									goto IL_1291;
								}
								case 144:
								{
									string[] array18;
									array18 = new string[5]
									{
										属性4.属性类型.ToString(),
										"00",
										属性4.气功属性类型.ToString(),
										"0",
										null
									};
									array18[4] = 属性4.属性数量.ToString();
									text2 = string.Concat(array18);
									goto IL_1291;
								}
								case 145:
								{
									string str27;
									str27 = num3.ToString();
									string str28;
									str28 = "000000";
									text2 = str27 + str28 + 属性4.属性数量;
									goto IL_1291;
								}
								case 15:
									goto IL_1337;
								case 5:
									goto IL_135e;
								case 8:
									continue;
								case 34:
									goto IL_139f;
								case 169:
									goto IL_13d4;
								case 156:
									goto IL_13de;
								case 3:
									goto IL_140b;
								case 135:
									goto IL_141b;
								case 76:
									goto IL_143f;
								case 18:
									goto IL_14ac;
								case 59:
									goto IL_14b6;
								case 103:
									goto IL_14e5;
								case 101:
									goto IL_151a;
								case 30:
									goto IL_1524;
								case 121:
									goto IL_155e;
								case 17:
									goto IL_1568;
								case 74:
									goto IL_158c;
								case 27:
									goto IL_15be;
								case 147:
									goto IL_15da;
								case 7:
									goto IL_161b;
								case 110:
									goto IL_1625;
								case 132:
									goto IL_1692;
								case 87:
									goto IL_169f;
								case 165:
									goto IL_1728;
								case 123:
									goto IL_175d;
								case 116:
									goto IL_17ca;
								case 45:
									goto IL_17ee;
								case 115:
									goto IL_1815;
								case 60:
									goto IL_181f;
								case 141:
									goto IL_1841;
								case 6:
									goto IL_1860;
								case 93:
									goto IL_1876;
								case 78:
									goto IL_18a3;
								case 126:
									goto IL_18ad;
								case 100:
									goto IL_18b7;
								case 38:
									goto IL_1924;
								case 1:
									goto IL_195c;
								case 163:
									goto IL_19e2;
								case 88:
									goto IL_1a22;
								case 20:
									goto IL_1a2c;
								case 148:
									goto IL_1a50;
								case 83:
									goto IL_1a82;
								case 73:
									goto IL_1a8c;
								case 98:
									goto IL_1abb;
								case 26:
									goto IL_1ac8;
								case 86:
									goto IL_1ad2;
								case 102:
									goto IL_1afc;
								case 157:
									goto IL_1b09;
								case 54:
									goto IL_1b13;
								case 111:
									goto IL_1b37;
								case 77:
									goto IL_1b47;
								case 136:
									goto IL_1b63;
								case 146:
									goto IL_1b92;
								case 57:
									goto IL_1bb9;
								case 69:
									goto IL_1bc3;
								case 31:
									goto IL_1c30;
								case 105:
									goto IL_1c9d;
								case 33:
									goto IL_1d20;
								case 56:
									goto IL_1d55;
								case 81:
									goto IL_1d7c;
								case 24:
									goto IL_1da6;
								case 152:
									goto IL_1dc2;
								case 55:
									goto IL_1dcc;
								case 164:
									goto IL_1df0;
								case 47:
									goto IL_1e22;
								case 82:
									goto IL_1e38;
								case 35:
								case 43:
								case 71:
								case 107:
								case 124:
								case 137:
								case 160:
									goto IL_1e6a;
								case 53:
									goto IL_1f01;
								case 36:
									goto IL_1f0b;
								case 75:
									goto IL_1f78;
								case 117:
									goto IL_1f85;
								case 21:
									goto IL_2005;
								case 85:
									goto IL_2045;
								case 42:
									goto IL_204f;
								case 112:
									goto IL_2079;
								case 138:
									goto IL_20e6;
								case 41:
									goto IL_20f0;
								case 19:
									goto IL_2125;
								case 162:
									goto IL_2192;
								case 97:
									goto IL_219c;
								case 9:
									goto IL_21dc;
								case 153:
									goto IL_21ec;
								case 142:
									goto IL_2210;
								case 120:
									goto IL_2242;
								case 13:
									goto IL_2258;
								case 61:
									goto IL_2298;
								case 89:
									goto IL_22a2;
								case 154:
									goto IL_230f;
								case 94:
									goto IL_2336;
								case 25:
									goto IL_23b9;
								case 104:
									goto IL_23ee;
								case 66:
									goto IL_245b;
								case 125:
									goto IL_2498;
								case 23:
									goto IL_24a2;
								case 10:
									goto IL_24cc;
								case 167:
									goto IL_24df;
									IL_1272:
									num3 = 属性4.属性类型;
									num2 = 145;
									num8 = 145;
									goto case 145;
									IL_1291:
									s4 = text2;
									num2 = 124;
									num8 = 124;
									goto IL_1e6a;
									IL_12a2:
									num3 = 属性3.属性类型;
									num2 = 108;
									num8 = 108;
									goto case 108;
									IL_12bb:
									num3 = 属性1.属性类型;
									num2 = 11;
									num8 = 11;
									goto case 11;
									IL_12d4:
									s = text3;
									num2 = 128;
									num8 = 128;
									goto IL_01de;
									IL_12eb:
									s3 = text;
									num2 = 150;
									num8 = 150;
									goto IL_03b5;
									IL_1302:
									num3 = 属性2.属性类型;
									num2 = 155;
									num8 = 155;
									goto case 155;
									IL_1321:
									s2 = text4;
									num2 = 96;
									num8 = 96;
									goto IL_022e;
								}
								goto IL_001d;
								IL_135e:
								num3 = 属性2.属性数量;
								num5 = num3.ToString().Length;
								num2 = 143;
								num8 = 143;
								goto IL_0094;
								IL_1337:
								num3 = 属性1.属性数量;
								num7 = num3.ToString().Length;
								num2 = 122;
								num8 = 122;
								goto IL_03f2;
							}
							goto IL_1e6a;
						}
						num2 = 3;
						num8 = 3;
						goto IL_140b;
						IL_139f:
						if (num3.ToString().Length <= 2)
						{
							num2 = 169;
							num8 = 169;
							goto IL_13d4;
						}
						num2 = 123;
						num8 = 123;
						goto IL_175d;
						IL_13d4:
						num2 = 76;
						num8 = 76;
						goto IL_143f;
						IL_13de:
						if (属性4.气功属性类型 != 0)
						{
							num2 = 141;
							num8 = 141;
							goto IL_1841;
						}
						goto IL_247f;
						IL_140b:
						num2 = 135;
						num8 = 135;
						goto IL_141b;
						IL_141b:
						if (属性1.属性数量 != 0)
						{
							num2 = 18;
							num8 = 18;
							goto IL_14ac;
						}
						goto IL_1a22;
						IL_143f:
						string[] array24;
						array24 = new string[5]
						{
							属性3.属性类型.ToString(),
							"000",
							属性3.气功属性类型.ToString(),
							"0",
							null
						};
						array24[4] = 属性3.属性数量.ToString();
						string text5;
						text5 = string.Concat(array24);
						goto IL_1607;
						IL_14ac:
						num2 = 59;
						num8 = 59;
						goto IL_14b6;
						IL_14b6:
						if (属性1.属性数量 >= 10)
						{
							num2 = 101;
							num8 = 101;
							goto IL_151a;
						}
						num2 = 116;
						num8 = 116;
						goto IL_17ca;
						IL_14e5:
						string str36;
						str36 = num3.ToString();
						string str37;
						str37 = "000000";
						string text6;
						text6 = str36 + str37 + 属性4.属性数量;
						goto IL_2287;
						IL_151a:
						num2 = 30;
						num8 = 30;
						goto IL_1524;
						IL_1524:
						if (属性1.属性类型 == 8)
						{
							num2 = 121;
							num8 = 121;
							goto IL_155e;
						}
						goto IL_170c;
						IL_1548:
						num3 = 属性3.属性类型;
						num2 = 74;
						num8 = 74;
						goto IL_158c;
						IL_155e:
						num2 = 17;
						num8 = 17;
						goto IL_1568;
						IL_1568:
						if (属性1.气功属性类型 != 0)
						{
							num2 = 27;
							num8 = 27;
							goto IL_15be;
						}
						goto IL_170c;
						IL_158c:
						string str38;
						str38 = num3.ToString();
						string str39;
						str39 = "000000";
						text5 = str38 + str39 + 属性3.属性数量;
						goto IL_1607;
						IL_15be:
						num3 = 属性1.气功属性类型;
						num2 = 147;
						num8 = 147;
						goto IL_15da;
						IL_15da:
						if (num3.ToString().Length <= 2)
						{
							num2 = 7;
							num8 = 7;
							goto IL_161b;
						}
						num2 = 87;
						num8 = 87;
						goto IL_169f;
						IL_1607:
						s3 = text5;
						num2 = 132;
						num8 = 132;
						goto IL_1692;
						IL_161b:
						num2 = 110;
						num8 = 110;
						goto IL_1625;
						IL_1625:
						string[] array2;
						array2 = new string[5]
						{
							属性1.属性类型.ToString(),
							"000",
							属性1.气功属性类型.ToString(),
							"0",
							null
						};
						array2[4] = 属性1.属性数量.ToString();
						string text7;
						text7 = string.Concat(array2);
						goto IL_1a14;
						IL_1692:
						num2 = 45;
						num8 = 45;
						goto IL_17ee;
						IL_169f:
						string[] array3;
						array3 = new string[5]
						{
							属性1.属性类型.ToString(),
							"00",
							属性1.气功属性类型.ToString(),
							"0",
							null
						};
						array3[4] = 属性1.属性数量.ToString();
						text7 = string.Concat(array3);
						goto IL_1a14;
						IL_170c:
						num3 = 属性1.属性类型;
						num2 = 165;
						num8 = 165;
						goto IL_1728;
						IL_1728:
						string str40;
						str40 = num3.ToString();
						string str41;
						str41 = "00000";
						text7 = str40 + str41 + 属性1.属性数量;
						goto IL_1a14;
						IL_175d:
						string[] array4;
						array4 = new string[5]
						{
							属性3.属性类型.ToString(),
							"00",
							属性3.气功属性类型.ToString(),
							"0",
							null
						};
						array4[4] = 属性3.属性数量.ToString();
						text5 = string.Concat(array4);
						goto IL_1607;
						IL_17ca:
						if (属性1.属性类型 == 8)
						{
							num2 = 115;
							num8 = 115;
							goto IL_1815;
						}
						goto IL_19c6;
						IL_17ee:
						if (属性4.属性数量 != 0)
						{
							num2 = 78;
							num8 = 78;
							goto IL_18a3;
						}
						goto IL_1e6a;
						IL_1815:
						num2 = 60;
						num8 = 60;
						goto IL_181f;
						IL_181f:
						if (属性1.气功属性类型 != 0)
						{
							num2 = 6;
							num8 = 6;
							goto IL_1860;
						}
						goto IL_19c6;
						IL_1841:
						num3 = 属性4.气功属性类型;
						num2 = 148;
						num8 = 148;
						goto IL_1a50;
						IL_1860:
						num3 = 属性1.气功属性类型;
						num2 = 93;
						num8 = 93;
						goto IL_1876;
						IL_1876:
						if (num3.ToString().Length <= 2)
						{
							num2 = 126;
							num8 = 126;
							goto IL_18ad;
						}
						num2 = 1;
						num8 = 1;
						goto IL_195c;
						IL_18a3:
						num2 = 38;
						num8 = 38;
						goto IL_1924;
						IL_18ad:
						num2 = 100;
						num8 = 100;
						goto IL_18b7;
						IL_18b7:
						string[] array5;
						array5 = new string[5]
						{
							属性1.属性类型.ToString(),
							"000",
							属性1.气功属性类型.ToString(),
							"0",
							null
						};
						array5[4] = 属性1.属性数量.ToString();
						text7 = string.Concat(array5);
						goto IL_1a14;
						IL_1924:
						if (属性4.属性数量 >= 10)
						{
							num2 = 98;
							num8 = 98;
							goto IL_1abb;
						}
						num2 = 154;
						num8 = 154;
						goto IL_230f;
						IL_195c:
						string[] array6;
						array6 = new string[5]
						{
							属性1.属性类型.ToString(),
							"00",
							属性1.气功属性类型.ToString(),
							"0",
							null
						};
						array6[4] = 属性1.属性数量.ToString();
						text7 = string.Concat(array6);
						goto IL_1a14;
						IL_19c6:
						num3 = 属性1.属性类型;
						num2 = 163;
						num8 = 163;
						goto IL_19e2;
						IL_19e2:
						string str42;
						str42 = num3.ToString();
						string str43;
						str43 = "000000";
						text7 = str42 + str43 + 属性1.属性数量;
						goto IL_1a14;
						IL_1a14:
						s = text7;
						num2 = 88;
						num8 = 88;
						goto IL_1a22;
						IL_1a22:
						num2 = 20;
						num8 = 20;
						goto IL_1a2c;
						IL_1a2c:
						if (属性2.属性数量 != 0)
						{
							num2 = 83;
							num8 = 83;
							goto IL_1a82;
						}
						goto IL_2045;
						IL_1a50:
						if (num3.ToString().Length <= 2)
						{
							num2 = 102;
							num8 = 102;
							goto IL_1afc;
						}
						num2 = 19;
						num8 = 19;
						goto IL_2125;
						IL_1a82:
						num2 = 73;
						num8 = 73;
						goto IL_1a8c;
						IL_1a8c:
						if (属性2.属性数量 >= 10)
						{
							num2 = 26;
							num8 = 26;
							goto IL_1ac8;
						}
						num2 = 81;
						num8 = 81;
						goto IL_1d7c;
						IL_1abb:
						num2 = 56;
						num8 = 56;
						goto IL_1d55;
						IL_1ac8:
						num2 = 86;
						num8 = 86;
						goto IL_1ad2;
						IL_1ad2:
						if (属性2.属性类型 == 8)
						{
							num2 = 157;
							num8 = 157;
							goto IL_1b09;
						}
						goto IL_1d0a;
						IL_1afc:
						num2 = 31;
						num8 = 31;
						goto IL_1c30;
						IL_1b09:
						num2 = 54;
						num8 = 54;
						goto IL_1b13;
						IL_1b13:
						if (属性2.气功属性类型 != 0)
						{
							num2 = 77;
							num8 = 77;
							goto IL_1b47;
						}
						goto IL_1d0a;
						IL_1b37:
						num2 = 146;
						num8 = 146;
						goto IL_1b92;
						IL_1b47:
						num3 = 属性2.气功属性类型;
						num2 = 136;
						num8 = 136;
						goto IL_1b63;
						IL_1b63:
						if (num3.ToString().Length <= 2)
						{
							num2 = 57;
							num8 = 57;
							goto IL_1bb9;
						}
						num2 = 105;
						num8 = 105;
						goto IL_1c9d;
						IL_1b92:
						if (属性4.气功属性类型 != 0)
						{
							num2 = 24;
							num8 = 24;
							goto IL_1da6;
						}
						goto IL_21c0;
						IL_1bb9:
						num2 = 69;
						num8 = 69;
						goto IL_1bc3;
						IL_1bc3:
						string[] array7;
						array7 = new string[5]
						{
							属性2.属性类型.ToString(),
							"000",
							属性2.气功属性类型.ToString(),
							"0",
							null
						};
						array7[4] = 属性2.属性数量.ToString();
						string text8;
						text8 = string.Concat(array7);
						goto IL_2037;
						IL_1c30:
						string[] array8;
						array8 = new string[5]
						{
							属性4.属性类型.ToString(),
							"000",
							属性4.气功属性类型.ToString(),
							"0",
							null
						};
						array8[4] = 属性4.属性数量.ToString();
						text6 = string.Concat(array8);
						goto IL_2287;
						IL_1c9d:
						string[] array9;
						array9 = new string[5]
						{
							属性2.属性类型.ToString(),
							"00",
							属性2.气功属性类型.ToString(),
							"0",
							null
						};
						array9[4] = 属性2.属性数量.ToString();
						text8 = string.Concat(array9);
						goto IL_2037;
						IL_1d0a:
						num3 = 属性2.属性类型;
						num2 = 33;
						num8 = 33;
						goto IL_1d20;
						IL_1d20:
						string str44;
						str44 = num3.ToString();
						string str46;
						str46 = "00000";
						text8 = str44 + str46 + 属性2.属性数量;
						goto IL_2037;
						IL_1d55:
						if (属性4.属性类型 == 8)
						{
							num2 = 111;
							num8 = 111;
							goto IL_1b37;
						}
						goto IL_21c0;
						IL_1d7c:
						if (属性2.属性类型 == 8)
						{
							num2 = 152;
							num8 = 152;
							goto IL_1dc2;
						}
						goto IL_1fef;
						IL_1da6:
						num3 = 属性4.气功属性类型;
						num2 = 164;
						num8 = 164;
						goto IL_1df0;
						IL_1dc2:
						num2 = 55;
						num8 = 55;
						goto IL_1dcc;
						IL_1dcc:
						if (属性2.气功属性类型 != 0)
						{
							num2 = 47;
							num8 = 47;
							goto IL_1e22;
						}
						goto IL_1fef;
						IL_1df0:
						if (num3.ToString().Length <= 2)
						{
							num2 = 75;
							num8 = 75;
							goto IL_1f78;
						}
						num2 = 104;
						num8 = 104;
						goto IL_23ee;
						IL_1e22:
						num3 = 属性2.气功属性类型;
						num2 = 82;
						num8 = 82;
						goto IL_1e38;
						IL_1e38:
						if (num3.ToString().Length <= 2)
						{
							num2 = 53;
							num8 = 53;
							goto IL_1f01;
						}
						num2 = 117;
						num8 = 117;
						goto IL_1f85;
						IL_1e6a:
						byte[] bytes;
						bytes = Buffer.GetBytes(int.Parse(s));
						byte[] bytes2;
						bytes2 = Buffer.GetBytes(int.Parse(s2));
						byte[] bytes3;
						bytes3 = Buffer.GetBytes(int.Parse(s3));
						byte[] bytes4;
						bytes4 = Buffer.GetBytes(int.Parse(s4));
						byte[] 物品;
						物品 = this.物品;
						System.Buffer.BlockCopy(bytes, 0, 物品, 20, 4);
						System.Buffer.BlockCopy(bytes2, 0, this.物品, 24, 4);
						System.Buffer.BlockCopy(bytes3, 0, this.物品, 28, 4);
						System.Buffer.BlockCopy(bytes4, 0, this.物品, 32, 4);
						num2 = 139;
						num8 = 139;
						break;
						IL_1f01:
						num2 = 36;
						num8 = 36;
						goto IL_1f0b;
						IL_1f0b:
						string[] array10;
						array10 = new string[5]
						{
							属性2.属性类型.ToString(),
							"000",
							属性2.气功属性类型.ToString(),
							"0",
							null
						};
						array10[4] = 属性2.属性数量.ToString();
						text8 = string.Concat(array10);
						goto IL_2037;
						IL_1f78:
						num2 = 112;
						num8 = 112;
						goto IL_2079;
						IL_1f85:
						string[] array11;
						array11 = new string[5]
						{
							属性2.属性类型.ToString(),
							"00",
							属性2.气功属性类型.ToString(),
							"0",
							null
						};
						array11[4] = 属性2.属性数量.ToString();
						text8 = string.Concat(array11);
						goto IL_2037;
						IL_1fef:
						num3 = 属性2.属性类型;
						num2 = 21;
						num8 = 21;
						goto IL_2005;
						IL_2005:
						string str47;
						str47 = num3.ToString();
						string str48;
						str48 = "000000";
						text8 = str47 + str48 + 属性2.属性数量;
						goto IL_2037;
						IL_2037:
						s2 = text8;
						num2 = 85;
						num8 = 85;
						goto IL_2045;
						IL_2045:
						num2 = 42;
						num8 = 42;
						goto IL_204f;
						IL_204f:
						if (属性3.属性数量 != 0)
						{
							num2 = 138;
							num8 = 138;
							goto IL_20e6;
						}
						goto IL_1692;
						IL_2079:
						string[] array13;
						array13 = new string[5]
						{
							属性4.属性类型.ToString(),
							"000",
							属性4.气功属性类型.ToString(),
							"0",
							null
						};
						array13[4] = 属性4.属性数量.ToString();
						text6 = string.Concat(array13);
						goto IL_2287;
						IL_20e6:
						num2 = 41;
						num8 = 41;
						goto IL_20f0;
						IL_20f0:
						if (属性3.属性数量 >= 10)
						{
							num2 = 162;
							num8 = 162;
							goto IL_2192;
						}
						num2 = 66;
						num8 = 66;
						goto IL_245b;
						IL_2125:
						string[] array14;
						array14 = new string[5]
						{
							属性4.属性类型.ToString(),
							"00",
							属性4.气功属性类型.ToString(),
							"0",
							null
						};
						array14[4] = 属性4.属性数量.ToString();
						text6 = string.Concat(array14);
						goto IL_2287;
						IL_2192:
						num2 = 97;
						num8 = 97;
						goto IL_219c;
						IL_219c:
						if (属性3.属性类型 == 8)
						{
							num2 = 9;
							num8 = 9;
							goto IL_21dc;
						}
						goto IL_23a3;
						IL_21c0:
						num3 = 属性4.属性类型;
						num2 = 142;
						num8 = 142;
						goto IL_2210;
						IL_21dc:
						num2 = 153;
						num8 = 153;
						goto IL_21ec;
						IL_21ec:
						if (属性3.气功属性类型 != 0)
						{
							num2 = 120;
							num8 = 120;
							goto IL_2242;
						}
						goto IL_23a3;
						IL_2210:
						string str49;
						str49 = num3.ToString();
						string str50;
						str50 = "00000";
						text6 = str49 + str50 + 属性4.属性数量;
						goto IL_2287;
						IL_2242:
						num3 = 属性3.气功属性类型;
						num2 = 13;
						num8 = 13;
						goto IL_2258;
						IL_2258:
						if (num3.ToString().Length <= 2)
						{
							num2 = 61;
							num8 = 61;
							goto IL_2298;
						}
						num2 = 94;
						num8 = 94;
						goto IL_2336;
						IL_2287:
						s4 = text6;
						num2 = 107;
						num8 = 107;
						goto IL_1e6a;
						IL_2298:
						num2 = 89;
						num8 = 89;
						goto IL_22a2;
						IL_22a2:
						string[] array15;
						array15 = new string[5]
						{
							属性3.属性类型.ToString(),
							"000",
							属性3.气功属性类型.ToString(),
							"0",
							null
						};
						array15[4] = 属性3.属性数量.ToString();
						text5 = string.Concat(array15);
						goto IL_1607;
						IL_230f:
						if (属性4.属性类型 == 8)
						{
							num2 = 10;
							num8 = 10;
							goto IL_24cc;
						}
						goto IL_247f;
						IL_2336:
						string[] array16;
						array16 = new string[5]
						{
							属性3.属性类型.ToString(),
							"00",
							属性3.气功属性类型.ToString(),
							"0",
							null
						};
						array16[4] = 属性3.属性数量.ToString();
						text5 = string.Concat(array16);
						goto IL_1607;
						IL_23a3:
						num3 = 属性3.属性类型;
						num2 = 25;
						num8 = 25;
						goto IL_23b9;
						IL_23b9:
						string str51;
						str51 = num3.ToString();
						string str52;
						str52 = "00000";
						text5 = str51 + str52 + 属性3.属性数量;
						goto IL_1607;
						IL_23ee:
						string[] array17;
						array17 = new string[5]
						{
							属性4.属性类型.ToString(),
							"00",
							属性4.气功属性类型.ToString(),
							"0",
							null
						};
						array17[4] = 属性4.属性数量.ToString();
						text6 = string.Concat(array17);
						goto IL_2287;
						IL_245b:
						if (属性3.属性类型 == 8)
						{
							num2 = 125;
							num8 = 125;
							goto IL_2498;
						}
						goto IL_1548;
						IL_247f:
						num3 = 属性4.属性类型;
						num2 = 103;
						num8 = 103;
						goto IL_14e5;
						IL_2498:
						num2 = 23;
						num8 = 23;
						goto IL_24a2;
						IL_24a2:
						if (属性3.气功属性类型 == 0)
						{
							goto IL_1548;
						}
						num2 = 167;
						num8 = 167;
						goto IL_24df;
						IL_24cc:
						num2 = 156;
						num8 = 156;
						goto IL_13de;
						IL_24df:
						num3 = 属性3.气功属性类型;
						num2 = 34;
						num8 = 34;
						goto IL_139f;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "合成   设置属性   出错：" + ex);
			}
		}

		public void 得到属性()
		{
			int num;
			num = 13;
			try
			{
				byte[] array;
				array = new byte[4];
				byte[] array2;
				array2 = new byte[4];
				byte[] array3;
				array3 = new byte[4];
				byte[] array4;
				array4 = new byte[4];
				System.Buffer.BlockCopy(物品, 20, array, 0, 4);
				System.Buffer.BlockCopy(物品, 24, array2, 0, 4);
				System.Buffer.BlockCopy(物品, 28, array3, 0, 4);
				System.Buffer.BlockCopy(物品, 32, array4, 0, 4);
				属性1 = new Itimesx(array);
				属性2 = new Itimesx(array2);
				属性3 = new Itimesx(array3);
				属性4 = new Itimesx(array4);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "合成   得到属性   出错：" + ex);
			}
		}

		public void 设置阶段属性()
		{
			int num;
			num = 0;
			try
			{
				string text;
				text = null;
				string s;
				s = "00000000";
				string s2;
				s2 = "0000000000";
				if (强化数量 != 0)
				{
					if (强化数量 >= 10)
					{
						string str;
						str = 强化类型.ToString();
						string str2;
						str2 = 强化数量.ToString();
						text = str + "00000" + str2;
					}
					else
					{
						string str3;
						str3 = 强化类型.ToString();
						string str4;
						str4 = 强化数量.ToString();
						text = str3 + "000000" + str4;
					}
					s = text;
				}
				if (阶段数量 != 0)
				{
					阶段数量--;
					string str5;
					str5 = 阶段类型.ToString();
					string str6;
					str6 = 阶段数量.ToString();
					s2 = "100000" + str5 + str6 + "00";
				}
				System.Buffer.BlockCopy(Buffer.GetBytes(int.Parse(s) + int.Parse(s2)), 0, 物品, 16, 4);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "合成   设置阶段属性   出错：" + ex);
			}
		}

		public byte[] 得到全局ID()
		{
			byte[] array;
			array = new byte[8];
			try
			{
				System.Buffer.BlockCopy(物品, 0, array, 0, 8);
				return array;
			}
			catch
			{
				return array;
			}
		}

		public void 强化属性阶段()
		{
			int num;
			num = 13;
			try
			{
				int num2;
				num2 = 0;
				while (true)
				{
					byte[] array;
					array = new byte[4];
					System.Buffer.BlockCopy(物品, 16, array, 0, 4);
					string text;
					text = Buffer.ToInt32(array, 0).ToString();
					int length;
					length = text.Length;
					num2 = 17;
					int num3;
					num3 = 17;
					bool flag;
					flag = true;
					while (true)
					{
						IL_03dc:
						switch (length)
						{
						case 6:
							阶段类型 = int.Parse(text.Substring(0, 1));
							num2 = 8;
							num3 = 8;
							while (true)
							{
								switch ((阶段类型 == 8) ? 12 : 10)
								{
								case 1:
									return;
								case 10:
									if (World.是否支持扩展物品属性位数 == 0)
									{
										num2 = 18;
										num3 = 18;
										goto case 18;
									}
									阶段数量 = int.Parse(text) - int.Parse(text.Substring(0, 1)) * 100000;
									num2 = 20;
									num3 = 20;
									goto IL_0390;
								case 12:
									气功属性类型 = int.Parse(text.Substring(1, 3));
									阶段数量 = int.Parse(text.Substring(4, 2));
									num2 = 19;
									num3 = 19;
									goto IL_0390;
								case 18:
									阶段数量 = int.Parse(text.Substring(4, 2));
									num2 = 15;
									num3 = 15;
									goto IL_0390;
								case 8:
									break;
								case 7:
									goto IL_0317;
								case 14:
									goto IL_031f;
								case 4:
									goto IL_0356;
								case 9:
									goto IL_0372;
								case 0:
								case 2:
								case 3:
								case 5:
								case 6:
								case 11:
								case 13:
								case 15:
								case 19:
								case 20:
								case 21:
									goto IL_0390;
								case 16:
									goto IL_0398;
								case 17:
									goto IL_03dc;
								default:
									goto end_IL_005a;
								}
							}
						default:
							num2 = 7;
							num3 = 7;
							goto IL_0317;
						case 2:
							阶段数量 = int.Parse(text.Substring(0, 2));
							num2 = 11;
							num3 = 11;
							goto IL_0390;
						case 7:
							阶段类型 = int.Parse(text.Substring(0, 1));
							num2 = 14;
							num3 = 14;
							goto IL_031f;
						case 8:
							强化类型 = int.Parse(text.Substring(0, 1));
							强化数量 = int.Parse(text.Substring(text.Length - 2, 2));
							num2 = 2;
							num3 = 2;
							goto IL_0390;
						case 9:
							强化类型 = int.Parse(text.Substring(0, 2));
							强化数量 = int.Parse(text.Substring(text.Length - 2, 2));
							num2 = 21;
							num3 = 21;
							goto IL_0390;
						case 10:
							阶段类型 = int.Parse(text.Substring(6, 1));
							阶段数量 = int.Parse(text.Substring(7, 1)) + 1;
							强化类型 = int.Parse(text.Substring(2, 1));
							强化数量 = int.Parse(text.Substring(text.Length - 2, 2));
							num2 = 0;
							num3 = 0;
							goto IL_0390;
						case 3:
						case 4:
						case 5:
							goto IL_0390;
							IL_0317:
							num2 = 3;
							num3 = 3;
							goto IL_0390;
							IL_031f:
							if (阶段类型 == 2)
							{
								num2 = 9;
								num3 = 9;
								goto IL_0372;
							}
							阶段类型 = int.Parse(text.Substring(0, 2));
							num2 = 16;
							num3 = 16;
							goto IL_0398;
							IL_0356:
							阶段数量 = int.Parse(text.Substring(5, 2));
							num2 = 5;
							num3 = 5;
							goto IL_0390;
							IL_0372:
							阶段类型 = int.Parse(text.Substring(3, 1));
							num2 = 13;
							num3 = 13;
							goto IL_0390;
							IL_0390:
							num2 = 1;
							num3 = 1;
							return;
							IL_0398:
							if (World.是否支持扩展物品属性位数 == 0)
							{
								num2 = 4;
								num3 = 4;
								goto IL_0356;
							}
							阶段数量 = int.Parse(text) - int.Parse(text.Substring(0, 2)) * 100000;
							num2 = 6;
							num3 = 6;
							goto IL_0390;
							end_IL_005a:
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "合成   强化属性阶段   出错：" + ex);
			}
		}
	}
}
