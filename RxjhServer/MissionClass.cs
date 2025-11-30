using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using System;

namespace RxjhServer
{
	public class MissionClass : IDisposable
	{
		private Players Play;

		public MissionClass(Players Playr)
		{
			Play = Playr;
		}

		~MissionClass()
		{
		}

		public void Dispose()
		{
			Play = null;
		}

		public void 任务(byte[] data, int length)
		{
			Play.封包修改(data, length);
			int num;
			num = BitConverter.ToUInt16(data, 10);
			int num2;
			num2 = BitConverter.ToUInt16(data, 12);
			int 任务阶段ID;
			任务阶段ID = BitConverter.ToInt16(data, 14);
			if (num <= 300)
			{
				switch (num)
				{
				case 12:
					任务12(num, num2, 任务阶段ID);
					return;
				case 11:
					任务11(num, num2, 任务阶段ID);
					return;
				case 45:
					任务45(num, num2, 任务阶段ID);
					return;
				case 18:
					任务18(num, num2, 任务阶段ID);
					return;
				case 73:
					任务73(num, num2, 任务阶段ID);
					return;
				case 46:
					任务46(num, num2, 任务阶段ID);
					return;
				case 300:
					任务300(num, num2, 任务阶段ID);
					return;
				case 178:
					任务178(num, num2, 任务阶段ID);
					return;
				case 74:
					任务74(num, num2, 任务阶段ID);
					return;
				}
			}
			else if (num <= 617)
			{
				if (num <= 408)
				{
					if (num == 301)
					{
						任务301(num, num2, 任务阶段ID);
						return;
					}
					if ((uint)(num - 400) <= 8u)
					{
						goto IL_01d5;
					}
				}
				else
				{
					if (num == 410)
					{
						goto IL_01d5;
					}
					if (num == 615 || num == 617)
					{
						goto IL_02e2;
					}
				}
			}
			else if (num <= 750)
			{
				if (num == 620)
				{
					goto IL_02e2;
				}
				if ((uint)(num - 748) <= 2u)
				{
					任务十转(num, num2, 任务阶段ID);
					return;
				}
			}
			else
			{
				switch (num)
				{
				case 1002:
					任务1002(num, num2, 任务阶段ID);
					return;
				case 1003:
					任务1003(num, num2, 任务阶段ID);
					return;
				case 1004:
					任务1004(num, num2, 任务阶段ID);
					return;
				case 1005:
					任务1005(num, num2, 任务阶段ID);
					return;
				case 1006:
					任务1006(num, num2, 任务阶段ID);
					return;
				}
				switch (num)
				{
				case 9998:
					任务9998(num, num2, 任务阶段ID);
					return;
				case 9202:
					任务9202(num, num2, 任务阶段ID);
					return;
				}
			}
			if (num2 == 1)
			{
				任务提示(num, 11, 任务阶段ID);
			}
			if (num2 == 3)
			{
				任务提示(num, 31, 任务阶段ID);
			}
			if (num2 == 5)
			{
				任务提示(num, 51, 任务阶段ID);
			}
			return;
			IL_02e2:
			任务九转(num, num2, 任务阶段ID);
			return;
			IL_01d5:
			任务八转(num, num2, 任务阶段ID);
		}

		public bool 任务1002(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 2;
			int num2;
			num2 = 2;
			while (true)
			{
				switch ((Play.人物灵兽 == null) ? 5 : 4)
				{
				case 4:
					if (Play.人物灵兽.FLD_LEVEL >= 15)
					{
						num = 3;
						num2 = 3;
						goto case 3;
					}
					break;
				case 3:
					num = 0;
					num2 = 0;
					goto case 0;
				case 0:
					if (Play.人物灵兽.FLD_JOB_LEVEL == 0)
					{
						num = 1;
						num2 = 1;
						goto case 1;
					}
					break;
				case 1:
					Play.灵兽转职业(0, 1);
					Play.人物灵兽.计算基本数据();
					Play.更新灵兽HP_MP_SP();
					Play.更新灵兽武功和状态();
					Play.更新灵兽负重();
					Play.召唤更新Display已装备物品(Play);
					任务提示(任务ID, 10, 0);
					Play.更新人物任务();
					return true;
				case 5:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				default:
					continue;
				}
				break;
			}
			任务提示(任务ID, 12, 任务阶段ID);
			return false;
		}

		public bool 任务1003(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 1;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((Play.人物灵兽 == null) ? 2 : 0)
				{
				case 0:
					if (Play.人物灵兽.FLD_LEVEL >= 50)
					{
						num = 4;
						num2 = 4;
						goto case 4;
					}
					goto IL_00a4;
				case 2:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				case 4:
					num = 3;
					num2 = 3;
					goto case 3;
				case 3:
					if (Play.人物灵兽.FLD_JOB_LEVEL == 1)
					{
						num = 5;
						num2 = 5;
						break;
					}
					goto IL_00a4;
				default:
					continue;
				case 5:
					break;
					IL_00a4:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				}
				break;
			}
			Play.灵兽转职业(1, 2);
			Play.人物灵兽.计算基本数据();
			Play.更新灵兽HP_MP_SP();
			Play.更新灵兽武功和状态();
			Play.更新灵兽负重();
			Play.召唤更新Display已装备物品(Play);
			任务提示(任务ID, 10, 0);
			Play.更新人物任务();
			return true;
		}

		public bool 任务1004(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 1;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((Play.人物灵兽 == null) ? 2 : 0)
				{
				case 0:
					if (Play.人物灵兽.FLD_LEVEL >= 50)
					{
						num = 4;
						num2 = 4;
						goto case 4;
					}
					goto IL_00a4;
				case 2:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				case 4:
					num = 3;
					num2 = 3;
					goto case 3;
				case 3:
					if (Play.人物灵兽.FLD_JOB_LEVEL == 1)
					{
						num = 5;
						num2 = 5;
						break;
					}
					goto IL_00a4;
				default:
					continue;
				case 5:
					break;
					IL_00a4:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				}
				break;
			}
			Play.灵兽转职业(2, 2);
			Play.人物灵兽.计算基本数据();
			Play.更新灵兽HP_MP_SP();
			Play.更新灵兽武功和状态();
			Play.更新灵兽负重();
			Play.召唤更新Display已装备物品(Play);
			Play.更新人物任务();
			return true;
		}

		public bool 任务1005(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 1;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((Play.人物灵兽 == null) ? 2 : 0)
				{
				case 0:
					if (Play.人物灵兽.FLD_LEVEL >= 75)
					{
						num = 4;
						num2 = 4;
						goto case 4;
					}
					goto IL_00a4;
				case 2:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				case 4:
					num = 3;
					num2 = 3;
					goto case 3;
				case 3:
					if (Play.人物灵兽.FLD_JOB_LEVEL == 2)
					{
						num = 5;
						num2 = 5;
						break;
					}
					goto IL_00a4;
				default:
					continue;
				case 5:
					break;
					IL_00a4:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				}
				break;
			}
			Play.灵兽转职业(1, 3);
			Play.人物灵兽.计算基本数据();
			Play.更新灵兽HP_MP_SP();
			Play.更新灵兽武功和状态();
			Play.更新灵兽负重();
			Play.召唤更新Display已装备物品(Play);
			Play.更新人物任务();
			return true;
		}

		public bool 任务1006(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 1;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((Play.人物灵兽 == null) ? 2 : 0)
				{
				case 0:
					if (Play.人物灵兽.FLD_LEVEL >= 75)
					{
						num = 4;
						num2 = 4;
						goto case 4;
					}
					goto IL_00a4;
				case 2:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				case 4:
					num = 3;
					num2 = 3;
					goto case 3;
				case 3:
					if (Play.人物灵兽.FLD_JOB_LEVEL == 2)
					{
						num = 5;
						num2 = 5;
						break;
					}
					goto IL_00a4;
				default:
					continue;
				case 5:
					break;
					IL_00a4:
					任务提示(任务ID, 12, 任务阶段ID);
					return false;
				}
				break;
			}
			Play.灵兽转职业(2, 3);
			Play.人物灵兽.计算基本数据();
			Play.更新灵兽HP_MP_SP();
			Play.更新灵兽武功和状态();
			Play.更新灵兽负重();
			Play.召唤更新Display已装备物品(Play);
			Play.更新人物任务();
			return true;
		}

		public void 任务提示(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA551400000084000600120033000000000000000000000055AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(任务ID), 0, array, 10, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(操作ID), 0, array, 12, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(任务阶段ID), 0, array, 14, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(Play.UserSessionID), 0, array, 4, 2);
			if (Play.Client != null)
			{
				Play.Client.Send(array, array.Length);
			}
		}

		public void 任务18(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 10 && Play.Player_Job_leve < 1)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				Play.人物转职业(0, 1);
				任务提示(任务ID, 21, 1);
				设置任务(任务ID, 1);
				Play.新学气功(5, 0);
				Play.Player_Money += 1000000L;
				Play.Update_Money_Weight();
				num = Play.得到包裹空位(Play);
				if (num != -1)
				{
					Play.AddItemOptions(1008000055, num, 10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				Play.更新人物数据(Play);
				Play.更新武功和状态();
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务11(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 35 && Play.Player_Job_leve < 2 && Play.Player_Zx == 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				Play.人物转职业(1, 2);
				任务提示(任务ID, 21, 1);
				设置任务(任务ID, 1);
				Play.新学气功(6, 0);
				Play.Player_Money += 2000000L;
				Play.神女武功点数 += 5;
				Play.Update_Money_Weight();
				Play.更新人物数据(Play);
				Play.Update_Equipment_Effectivenessto(Play, Play);
				Play.更新武功和状态();
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务12(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 35 && Play.Player_Job_leve < 2 && Play.Player_Zx == 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				Play.人物转职业(2, 2);
				任务提示(任务ID, 21, 1);
				设置任务(任务ID, 1);
				Play.新学气功(6, 0);
				Play.Player_Money += 2000000L;
				Play.神女武功点数 += 5;
				Play.Update_Money_Weight();
				Play.更新人物数据(Play);
				Play.Update_Equipment_Effectivenessto(Play, Play);
				Play.更新武功和状态();
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务45(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 60 && Play.Player_Job_leve < 3 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				Play.人物转职业(Play.Player_Zx, 3);
				任务提示(任务ID, 21, 1);
				设置任务(任务ID, 1);
				Play.新学气功(7, 0);
				Play.Player_Money += 3000000L;
				Play.神女武功点数 += 5;
				Play.Update_Money_Weight();
				Play.更新武功和状态();
				Play.Initialize_Equip_Item();
				Play.更新人物数据(Play);
				num = Play.得到包裹空位(Play);
				if (num != -1)
				{
					Play.AddItemOptions(1008000003, num, 8, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				num2 = Play.得到包裹空位(Play);
				if (num2 != -1)
				{
					Play.AddItemOptions(1008000055, num2, 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务46(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 60 && Play.Player_Job_leve < 3 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				Play.人物转职业(Play.Player_Zx, 3);
				任务提示(任务ID, 21, 1);
				设置任务(任务ID, 1);
				Play.新学气功(7, 0);
				Play.Player_Money += 3000000L;
				Play.神女武功点数 += 5;
				Play.Update_Money_Weight();
				Play.更新人物数据(Play);
				Play.更新武功和状态();
				num = Play.得到包裹空位(Play);
				if (num != -1)
				{
					Play.AddItemOptions(1008000003, num, 8, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				num2 = Play.得到包裹空位(Play);
				if (num2 != -1)
				{
					Play.AddItemOptions(1008000055, num2, 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务73(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
			int num7;
			num7 = 0;
			int num8;
			num8 = 0;
			int num9;
			num9 = 0;
			int num10;
			num10 = 0;
			if (操作ID == 1)
			{
				if (Play.Player_Level >= 80 && Play.Player_Job_leve < 4 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
			}
			switch (操作ID)
			{
			case 2:
				Play.人物转职业(Play.Player_Zx, 4);
				任务提示(任务ID, 21, 1);
				设置任务(任务ID, 1);
				Play.新学气功(8, 0);
				Play.新学气功(9, 0);
				Play.Player_Money += 5000000L;
				Play.神女武功点数 += 5;
				Play.更新人物数据(Play);
				Play.Update_Money_Weight();
				Play.更新武功和状态();
				num9 = Play.得到包裹空位(Play);
				if (num9 != -1)
				{
					num8 = 0;
					if (Play.Player_Job == 1)
					{
						int num11;
						num11 = ((Play.Player_Zx != 1) ? 100202028 : 100201027);
						num8 = num11;
					}
					else if (Play.Player_Job == 2)
					{
						int num12;
						num12 = ((Play.Player_Zx != 1) ? 200202028 : 200201027);
						num8 = num12;
					}
					else if (Play.Player_Job == 3)
					{
						int num13;
						num13 = ((Play.Player_Zx != 1) ? 300202028 : 300201027);
						num8 = num13;
					}
					else if (Play.Player_Job == 4)
					{
						int num14;
						num14 = ((Play.Player_Zx != 1) ? 400202028 : 400201027);
						num8 = num14;
					}
					else if (Play.Player_Job == 5)
					{
						int num2;
						num2 = ((Play.Player_Zx != 1) ? 500202028 : 500201027);
						num8 = num2;
					}
					else if (Play.Player_Job == 6)
					{
						int num3;
						num3 = ((Play.Player_Zx != 1) ? 700202028 : 700201027);
						num8 = num3;
					}
					else if (Play.Player_Job == 7)
					{
						int num4;
						num4 = ((Play.Player_Zx != 1) ? 800202028 : 800201027);
						num8 = num4;
					}
					else if (Play.Player_Job == 8)
					{
						num8 = 100204005;
					}
					else if (Play.Player_Job == 9)
					{
						num8 = 200204005;
					}
					else if (Play.Player_Job == 10)
					{
						int num5;
						num5 = ((Play.Player_Zx != 1) ? 900202030 : 900201029);
						num8 = num5;
					}
					else if (Play.Player_Job == 11)
					{
						int num6;
						num6 = ((Play.Player_Zx != 1) ? 400204015 : 400204005);
						num8 = num6;
					}
					else if (Play.Player_Job == 12)
					{
						num8 = 300204005;
					}
					else if (Play.Player_Job == 13)
					{
						num8 = 500204005;
					}
					if (Play.Player_Job != 4 && Play.Player_Job != 6)
					{
						Play.AddItemOptions(num8, num9, 1, 10000007, 70000023, 70000023, 70000023, 70000023, 0, 0, 0, 0, 0);
					}
					else
					{
						Play.AddItemOptions(num8, num9, 1, 10000007, 10000013, 10000013, 10000013, 10000013, 0, 0, 0, 0, 0);
					}
				}
				num10 = Play.得到包裹空位(Play);
				if (num10 != -1)
				{
					Play.AddItemOptions(1008000003, num10, 10, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				num = Play.得到包裹空位(Play);
				if (num != -1)
				{
					Play.AddItemOptions(1008000006, num, 5, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				num7 = Play.得到包裹空位(Play);
				if (num7 != -1)
				{
					Play.AddItemOptions(1008000055, num7, 25, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务74(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
			int num7;
			num7 = 0;
			int num8;
			num8 = 0;
			int num9;
			num9 = 0;
			int num10;
			num10 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 80 && Play.Player_Job_leve < 4 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				Play.人物转职业(Play.Player_Zx, 4);
				任务提示(任务ID, 21, 1);
				设置任务(任务ID, 1);
				Play.新学气功(8, 0);
				Play.新学气功(9, 0);
				Play.Player_Money += 10000000L;
				Play.神女武功点数 += 5;
				Play.更新人物数据(Play);
				Play.Update_Money_Weight();
				Play.更新武功和状态();
				num8 = Play.得到包裹空位(Play);
				if (num8 != -1)
				{
					num10 = 0;
					if (Play.Player_Job == 1)
					{
						int num11;
						num11 = ((Play.Player_Zx != 1) ? 100202028 : 100201027);
						num10 = num11;
					}
					else if (Play.Player_Job == 2)
					{
						int num12;
						num12 = ((Play.Player_Zx != 1) ? 200202028 : 200201027);
						num10 = num12;
					}
					else if (Play.Player_Job == 3)
					{
						int num13;
						num13 = ((Play.Player_Zx != 1) ? 300202028 : 300201027);
						num10 = num13;
					}
					else if (Play.Player_Job == 4)
					{
						int num14;
						num14 = ((Play.Player_Zx != 1) ? 400202028 : 400201027);
						num10 = num14;
					}
					else if (Play.Player_Job == 5)
					{
						int num2;
						num2 = ((Play.Player_Zx != 1) ? 500202028 : 500201027);
						num10 = num2;
					}
					else if (Play.Player_Job == 6)
					{
						int num3;
						num3 = ((Play.Player_Zx != 1) ? 700202028 : 700201027);
						num10 = num3;
					}
					else if (Play.Player_Job == 7)
					{
						int num4;
						num4 = ((Play.Player_Zx != 1) ? 800202028 : 800201027);
						num10 = num4;
					}
					else if (Play.Player_Job == 8)
					{
						num10 = 100204005;
					}
					else if (Play.Player_Job == 9)
					{
						num10 = 200204005;
					}
					else if (Play.Player_Job == 10)
					{
						int num5;
						num5 = ((Play.Player_Zx != 1) ? 900202030 : 900201029);
						num10 = num5;
					}
					else if (Play.Player_Job == 11)
					{
						int num6;
						num6 = ((Play.Player_Zx != 1) ? 400204015 : 400204005);
						num10 = num6;
					}
					else if (Play.Player_Job == 12)
					{
						num10 = 300204005;
					}
					else if (Play.Player_Job == 13)
					{
						num10 = 500204005;
					}
					if (Play.Player_Job != 4 && Play.Player_Job != 6)
					{
						Play.AddItemOptions(num10, num8, 1, 10000007, 70000023, 70000023, 70000023, 70000023, 0, 0, 0, 0, 0);
					}
					else
					{
						Play.AddItemOptions(num10, num8, 1, 10000007, 10000013, 10000013, 10000013, 10000013, 0, 0, 0, 0, 0);
					}
				}
				num = Play.得到包裹空位(Play);
				if (num != -1)
				{
					Play.AddItemOptions(1008000003, num, 10, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				num7 = Play.得到包裹空位(Play);
				if (num7 != -1)
				{
					Play.AddItemOptions(1008000006, num7, 5, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				num9 = Play.得到包裹空位(Play);
				if (num9 != -1)
				{
					Play.AddItemOptions(1008000055, num9, 25, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务178(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 100 && Play.Player_Job_leve < 5 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				Play.人物转职业(Play.Player_Zx, 5);
				任务提示(任务ID, 21, 1);
				设置任务(任务ID, 1);
				Play.新学气功(10, 0);
				Play.学习技能(0, 25);
				Play.学习技能(0, 26);
				Play.学习技能(0, 27);
				Play.更新人物数据(Play);
				Play.更新经验和历练();
				Play.Player_Money += 20000000L;
				Play.神女武功点数 += 5;
				Play.Update_Money_Weight();
				Play.更新武功和状态();
				num2 = Play.得到包裹空位(Play);
				if (num2 != -1)
				{
					Play.AddItemOptions(1008000003, num2, 15, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				num = Play.得到包裹空位(Play);
				if (num != -1)
				{
					Play.AddItemOptions(1008000006, num, 5, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				num3 = Play.得到包裹空位(Play);
				if (num3 != -1)
				{
					Play.AddItemOptions(1008000055, num3, 30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务300(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 115 && Play.Player_Job_leve < 6 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				num4 = Play.得到包裹空位(Play);
				if (num4 != -1)
				{
					Play.人物转职业(Play.Player_Zx, 6);
					任务提示(任务ID, 21, 1);
					设置任务(任务ID, 1);
					Play.发送六转技能书(num4);
					Play.更新人物数据(Play);
					Play.更新经验和历练();
					Play.Initialize_Equip_Item();
					Play.Player_Money += 30000000L;
					Play.神女武功点数 += 5;
					Play.Update_Money_Weight();
					Play.更新武功和状态();
					num5 = Play.得到包裹空位(Play);
					if (num5 != -1)
					{
						Play.AddItemOptions(1008000003, num5, 20, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num2 = Play.得到包裹空位(Play);
					if (num2 != -1)
					{
						Play.AddItemOptions(1008000006, num2, 10, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num3 = Play.得到包裹空位(Play);
					if (num3 != -1)
					{
						Play.AddItemOptions(1008000055, num3, 40, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					Play.GameMessage("Không coì chôÞ trôìng trong khe thiêìt biò。");
					任务提示(任务ID, 31, 任务阶段ID);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务301(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 2;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 120 && Play.Player_Job_leve < 7 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				num4 = Play.得到包裹空位(Play);
				if (num4 != -1)
				{
					Play.人物转职业(Play.Player_Zx, 7);
					任务提示(任务ID, 21, 1);
					设置任务(任务ID, 1);
					Play.发送七转技能书(num4);
					Play.更新人物数据(Play);
					Play.更新经验和历练();
					Play.Initialize_Equip_Item();
					Play.Player_Money += 50000000L;
					Play.神女武功点数 += 5;
					Play.Update_Money_Weight();
					Play.更新武功和状态();
					num3 = Play.得到包裹空位(Play);
					if (num3 != -1)
					{
						Play.AddItemOptions(1008000003, num3, 20, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num5 = Play.得到包裹空位(Play);
					if (num5 != -1)
					{
						Play.AddItemOptions(1008000006, num5, 10, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num2 = Play.得到包裹空位(Play);
					if (num2 != -1)
					{
						Play.AddItemOptions(1008000055, num2, 50, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					Play.GameMessage("Không coì chôÞ trôìng trong khe thiêìt biò。");
					任务提示(任务ID, 31, 任务阶段ID);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务八转(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 5;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 130 && Play.Player_Job_leve < 8 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 12, 任务阶段ID);
				}
				break;
			case 2:
				num4 = Play.得到包裹空位(Play);
				if (num4 != -1)
				{
					Play.人物转职业(Play.Player_Zx, 8);
					任务提示(任务ID, 21, 1);
					设置任务(任务ID, 1);
					Play.发送八转技能书(num4);
					Play.更新人物数据(Play);
					Play.更新经验和历练();
					Play.Initialize_Equip_Item();
					Play.Player_Money += 80000000L;
					Play.神女武功点数 += 5;
					Play.Update_Money_Weight();
					Play.更新武功和状态();
					num3 = Play.得到包裹空位(Play);
					if (num3 != -1)
					{
						Play.AddItemOptions(1008000003, num3, 30, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num5 = Play.得到包裹空位(Play);
					if (num5 != -1)
					{
						Play.AddItemOptions(1008000006, num5, 20, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num2 = Play.得到包裹空位(Play);
					if (num2 != -1)
					{
						Play.AddItemOptions(1008000055, num2, 100, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					Play.GameMessage("Không coì chôÞ trôìng trong khe thiêìt biò。");
					任务提示(任务ID, 31, 任务阶段ID);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务九转(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 5;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 140 && Play.Player_Job_leve < 9 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 10, 任务阶段ID);
				}
				break;
			case 2:
				num4 = Play.得到包裹空位(Play);
				if (num4 != -1)
				{
					Play.人物转职业(Play.Player_Zx, 9);
					任务提示(任务ID, 21, 1);
					设置任务(任务ID, 1);
					Play.Player_Money += 100000000L;
					Play.神女武功点数 += 5;
					Play.发送九转技能书(num4);
					Play.更新人物数据(Play);
					Play.更新经验和历练();
					Play.Initialize_Equip_Item();
					Play.Update_Money_Weight();
					Play.更新武功和状态();
					num3 = Play.得到包裹空位(Play);
					if (num3 != -1)
					{
						Play.AddItemOptions(1008000003, num3, 30, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num5 = Play.得到包裹空位(Play);
					if (num5 != -1)
					{
						Play.AddItemOptions(1008000006, num5, 20, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num2 = Play.得到包裹空位(Play);
					if (num2 != -1)
					{
						Play.AddItemOptions(1008000055, num2, 200, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					Play.GameMessage("Không coì chôÞ trôìng trong khe thiêìt biò。");
					任务提示(任务ID, 31, 任务阶段ID);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 任务十转(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 13;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			switch (操作ID)
			{
			case 1:
				if (Play.Player_Level >= 150 && Play.Player_Job_leve < 10 && Play.Player_Zx != 0)
				{
					任务提示(任务ID, 11, 任务阶段ID);
				}
				else
				{
					任务提示(任务ID, 10, 任务阶段ID);
				}
				break;
			case 2:
				if (Play.得到包裹空位(Play) != -1)
				{
					Play.人物转职业(Play.Player_Zx, 10);
					任务提示(任务ID, 21, 1);
					设置任务(任务ID, 1);
					Play.Player_Money += 200000000L;
					Play.神女武功点数 += 5;
					Play.发送十转技能书();
					Play.更新人物数据(Play);
					Play.更新经验和历练();
					Play.Initialize_Equip_Item();
					Play.Update_Money_Weight();
					Play.更新武功和状态();
					num4 = Play.得到包裹空位(Play);
					if (num4 != -1)
					{
						Play.AddItemOptions(1008000003, num4, 30, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num2 = Play.得到包裹空位(Play);
					if (num2 != -1)
					{
						Play.AddItemOptions(1008000006, num2, 20, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					num3 = Play.得到包裹空位(Play);
					if (num3 != -1)
					{
						Play.AddItemOptions(1008000055, num3, 200, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					Play.GameMessage("Không coì chôÞ trôìng trong khe thiêìt biò。");
					任务提示(任务ID, 31, 任务阶段ID);
				}
				break;
			case 3:
				任务提示(任务ID, 31, 任务阶段ID);
				break;
			case 4:
				if (Play.任务.ContainsKey(任务ID))
				{
					Play.任务.Remove(任务ID);
				}
				任务提示(任务ID, 41, 任务阶段ID);
				break;
			case 5:
				任务提示(任务ID, 51, 任务阶段ID);
				break;
			}
		}

		public void 设置任务(int 任务ID, int 任务阶段ID)
		{
			任务类 任务类;
			任务类 = null;
			任务类 value;
			value = null;
			if (Play.任务.TryGetValue(任务ID, out value))
			{
				value.任务阶段ID = 任务阶段ID;
				return;
			}
			任务类 = new 任务类();
			任务类.任务ID = 任务ID;
			任务类.任务阶段ID = 任务阶段ID;
			if (!Play.任务.ContainsKey(任务ID))
			{
				Play.任务.Add(任务ID, 任务类);
			}
		}

		public void 任务9998(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
			if (任务阶段ID == 0)
			{
				switch (操作ID)
				{
				case 4:
					break;
				case 1:
					任务提示(任务ID, 11, 任务阶段ID);
					break;
				case 2:
					任务提示(任务ID, 21, 任务阶段ID);
					设置任务(任务ID, 1);
					break;
				case 3:
					任务提示(任务ID, 31, 任务阶段ID);
					break;
				case 5:
					任务提示(任务ID, 51, 任务阶段ID);
					break;
				}
			}
			else
			{
				num = Play.得到包裹空位(Play);
				if (num != -1)
				{
					Play.增加物品2(BitConverter.GetBytes(RxjhClass.GetDBItmeId()), BitConverter.GetBytes(1700101), num, BitConverter.GetBytes(1), new byte[56]);
					任务提示(任务ID, 11, 2);
					设置任务(任务ID, 2);
				}
				else
				{
					任务提示(任务ID, 10, 任务阶段ID);
				}
			}
		}

		public void 任务9202(int 任务ID, int 操作ID, int 任务阶段ID)
		{
			int num;
			num = 0;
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
			if (任务阶段ID == 0)
			{
				switch (操作ID)
				{
				case 1:
					任务提示(任务ID, 11, 任务阶段ID);
					break;
				case 2:
					任务提示(任务ID, 21, 任务阶段ID);
					设置任务(任务ID, 1);
					break;
				case 3:
					任务提示(任务ID, 31, 任务阶段ID);
					break;
				}
				return;
			}
			num = 0;
			num2 = 0;
			num6 = 0;
			num4 = 0;
			num7 = 0;
			for (num5 = 0; num5 < 36; num5++)
			{
				if (BitConverter.ToInt32(Play.Item_In_Bag[num5].物品ID, 0) == 1000000161)
				{
					num = 1;
				}
				else if (BitConverter.ToInt32(Play.Item_In_Bag[num5].物品ID, 0) == 1000000162)
				{
					num2 = 1;
				}
				else if (BitConverter.ToInt32(Play.Item_In_Bag[num5].物品ID, 0) == 1000000163)
				{
					num6 = 1;
				}
				else if (BitConverter.ToInt32(Play.Item_In_Bag[num5].物品ID, 0) == 1000000164)
				{
					num4 = 1;
				}
				else if (BitConverter.ToInt32(Play.Item_In_Bag[num5].物品ID, 0) == 1000000199)
				{
					num7 = 1;
				}
			}
			if (num != 0 && num2 != 0 && num6 != 0 && num4 != 0 && num7 != 0)
			{
				for (num3 = 0; num3 < 36; num3++)
				{
					if (BitConverter.ToInt32(Play.Item_In_Bag[num3].物品ID, 0) == 1000000161)
					{
						Play.减去物品(num3, 1);
					}
					else if (BitConverter.ToInt32(Play.Item_In_Bag[num3].物品ID, 0) == 1000000162)
					{
						Play.减去物品(num3, 1);
					}
					else if (BitConverter.ToInt32(Play.Item_In_Bag[num3].物品ID, 0) == 1000000163)
					{
						Play.减去物品(num3, 1);
					}
					else if (BitConverter.ToInt32(Play.Item_In_Bag[num3].物品ID, 0) == 1000000164)
					{
						Play.减去物品(num3, 1);
					}
					else if (BitConverter.ToInt32(Play.Item_In_Bag[num3].物品ID, 0) == 1000000199)
					{
						Play.减去物品(num3, 1);
					}
				}
				Play.增加物品(BitConverter.GetBytes(RxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000365), Play.得到包裹空位(Play), BitConverter.GetBytes(1), new byte[56]);
				任务提示(任务ID, 11, 2);
				设置任务(任务ID, 3);
			}
			else
			{
				任务提示(任务ID, 12, 任务阶段ID);
			}
		}
	}
}
