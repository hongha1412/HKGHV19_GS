using RxjhServer.HelperTools;
using System;
using System.Timers;

namespace RxjhServer
{
	public class 异常掉蓝状态类 : IDisposable
	{
		public System.Timers.Timer 怪物状态;

		public System.Timers.Timer 异常掉蓝时间;

		public System.Timers.Timer 人物状态;

		public double ycztsl;

		public DateTime time;

		public Players Play;

		public NpcClass Npc;

		public int NpcPlayId;

		private int _FLD_PID;

		public int FLD_PID
		{
			get
			{
				return _FLD_PID;
			}
			set
			{
				_FLD_PID = value;
			}
		}

		public void Dispose()
		{
			int num;
			num = 11;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异常状态类-Dispose");
			}
			if (怪物状态 != null)
			{
				怪物状态.Enabled = false;
				怪物状态.Close();
				怪物状态.Dispose();
				怪物状态 = null;
			}
			if (人物状态 != null)
			{
				人物状态.Enabled = false;
				人物状态.Close();
				人物状态.Dispose();
				人物状态 = null;
			}
			if (异常掉蓝时间 != null)
			{
				异常掉蓝时间.Enabled = false;
				异常掉蓝时间.Close();
				异常掉蓝时间.Dispose();
				异常掉蓝时间 = null;
			}
			Play = null;
			Npc = null;
		}

		public 异常掉蓝状态类(Players Play_, int 时间, int 异常ID, int 异常数量)
		{
			int num;
			num = 7;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异常掉蓝状态类-NEW");
			}
			FLD_PID = 异常ID;
			time = DateTime.Now;
			time = time.AddMilliseconds(时间);
			Play = Play_;
			人物状态 = new System.Timers.Timer(时间);
			人物状态.Elapsed += 时间结束事件1;
			人物状态.Enabled = true;
			人物状态.AutoReset = false;
			状态效果(FLD_PID, 1, 异常数量, 时间 / 1000);
		}

		public void 异常状态类掉蓝(double ycztsll)
		{
			int num;
			num = 14;
			int num2;
			num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 0:
					Form1.WriteLine(0, "异常掉蓝状态类-异常掉蓝状态类出血");
					num2 = 1;
					continue;
				default:
					if (World.jlMsg == 1)
					{
						num2 = 0;
						continue;
					}
					break;
				case 1:
					break;
				}
				break;
			}
			ycztsl = ycztsll;
			异常掉蓝时间 = new System.Timers.Timer(1000.0);
			异常掉蓝时间.Elapsed += 异常掉蓝事件;
			异常掉蓝时间.Enabled = true;
			异常掉蓝时间.AutoReset = true;
		}

		public void 异常掉蓝事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 0;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异常掉蓝事件");
			}
			if (Play != null)
			{
				Play.人物_MP -= (int)ycztsl;
				if (Play.人物_MP <= 0 && 异常掉蓝时间 != null)
				{
					异常掉蓝时间.Enabled = false;
					异常掉蓝时间.Close();
					异常掉蓝时间.Dispose();
					异常掉蓝时间 = null;
				}
				Play.更新HP_MP_SP();
			}
		}

		public 异常掉蓝状态类(NpcClass Play_, int _NpcPlayId, int 时间, int 异常ID, int 异常数量)
		{
			NpcPlayId = _NpcPlayId;
			FLD_PID = 异常ID;
			time = DateTime.Now;
			time = time.AddMilliseconds(时间);
			Npc = Play_;
			怪物状态 = new System.Timers.Timer(时间);
			怪物状态.Elapsed += 时间结束事件1;
			怪物状态.Enabled = true;
			怪物状态.AutoReset = false;
		}

		public void 时间结束事件1(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 13;
			int num2;
			num2 = 0;
			while (true)
			{
				switch (num2)
				{
				default:
					if (World.jlMsg == 1)
					{
						num2 = 2;
						continue;
					}
					break;
				case 2:
					Form1.WriteLine(0, "时间结束事件1");
					num2 = 1;
					continue;
				case 1:
					break;
				}
				break;
			}
			时间结束事件();
		}

		public void 时间结束事件()
		{
			int num;
			num = 5;
			int num2;
			num2 = 1;
			if (World.jlMsg == 1)
			{
				num2 = 0;
				Form1.WriteLine(0, "异常状态类-时间结束事件");
				num2 = 2;
			}
			num2 = 3;
			try
			{
				num2 = 6;
				int num3;
				num3 = 6;
				bool flag;
				flag = true;
				while (true)
				{
					IL_01eb:
					if (怪物状态 != null)
					{
						num2 = 3;
						num3 = 3;
						goto IL_004b;
					}
					goto IL_01e2;
					IL_004b:
					怪物状态.Enabled = false;
					怪物状态.Close();
					怪物状态.Dispose();
					怪物状态 = null;
					num2 = 9;
					num3 = 9;
					goto IL_01e2;
					IL_01e2:
					while (true)
					{
						//IL_01e2:
						num2 = 13;
						num3 = 13;
						while (true)
						{
							switch ((Npc != null) ? 11 : 5)
							{
							case 4:
								return;
							case 3:
								break;
							case 5:
								if (Play != null)
								{
									num2 = 12;
									num3 = 12;
									goto case 12;
								}
								goto case 7;
							case 11:
								num2 = 10;
								num3 = 10;
								goto case 10;
							case 10:
								if (Npc.异常状态 != null)
								{
									num2 = 15;
									num3 = 15;
									goto case 15;
								}
								goto case 14;
							case 12:
								num2 = 0;
								num3 = 0;
								goto case 0;
							case 0:
								if (Play.异常掉蓝状态 != null)
								{
									num2 = 1;
									num3 = 1;
									goto case 1;
								}
								goto case 2;
							case 1:
								Play.异常掉蓝状态.Remove(FLD_PID);
								num2 = 2;
								num3 = 2;
								goto case 2;
							case 2:
								状态效果(FLD_PID, 0, 0, 0);
								Dispose();
								num2 = 7;
								num3 = 7;
								goto case 7;
							case 15:
								Npc.异常状态.Remove(FLD_PID);
								num2 = 14;
								num3 = 14;
								goto case 14;
							case 14:
								Dispose();
								num2 = 8;
								num3 = 8;
								goto case 7;
							case 7:
							case 8:
								num2 = 4;
								num3 = 4;
								return;
							case 13:
								continue;
							case 9:
								goto IL_01e2;
							default:
								goto IL_01eb;
							}
							break;
						}
						break;
					}
					goto IL_004b;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "异常掉蓝状态类 时间结束事件 出错：[" + FLD_PID + "]" + ex);
			}
			finally
			{
				Dispose();
			}
		}

		public void 状态效果(int 异常ID, int 开关, int 异常数量, int 时间)
		{
			int num;
			num = 17;
			int num2;
			num2 = 1;
			byte[] array;
			array = null;
			int num3;
			num3 = 1;
			bool flag;
			flag = true;
			while (true)
			{
				IL_021f:
				if (World.jlMsg == 1)
				{
					num2 = 8;
					num3 = 8;
					goto IL_002a;
				}
				goto IL_0216;
				IL_002a:
				Form1.WriteLine(0, "异常掉蓝状态类-状态效果");
				num2 = 10;
				num3 = 10;
				goto IL_0216;
				IL_0216:
				while (true)
				{
					//IL_0216:
					array = Converter.hexStringToByte("AA5546003527401538008C0300002C0100000900000001000000000000006016A2496016A2492600000014000000000000008C030000E80300000900000001000000000000000000000055AA");
					System.Buffer.BlockCopy(BitConverter.GetBytes(异常ID), 0, array, 18, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(异常ID), 0, array, 58, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(开关), 0, array, 22, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(开关), 0, array, 62, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(时间), 0, array, 38, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(异常数量), 0, array, 42, 4);
					num2 = 3;
					num3 = 3;
					while (true)
					{
						switch ((Play != null) ? 5 : 7)
						{
						case 0:
							return;
						case 8:
							break;
						case 5:
							System.Buffer.BlockCopy(BitConverter.GetBytes(Play.UserSessionID), 0, array, 14, 2);
							System.Buffer.BlockCopy(BitConverter.GetBytes(Play.UserSessionID), 0, array, 4, 2);
							num2 = 9;
							num3 = 9;
							goto case 9;
						case 7:
							if (Npc != null)
							{
								num2 = 4;
								num3 = 4;
								goto case 4;
							}
							return;
						case 4:
							System.Buffer.BlockCopy(BitConverter.GetBytes(Npc.FLD_INDEX), 0, array, 14, 2);
							System.Buffer.BlockCopy(BitConverter.GetBytes(Npc.FLD_INDEX), 0, array, 4, 2);
							Npc.广播数据(array, array.Length);
							num2 = 0;
							num3 = 0;
							return;
						case 9:
							if (Play.Client != null)
							{
								num2 = 2;
								num3 = 2;
								goto case 2;
							}
							goto case 6;
						case 2:
							Play.Client.Send多包(array, array.Length);
							num2 = 6;
							num3 = 6;
							goto case 6;
						case 6:
							Play.发送当前范围广播数据多包(array, array.Length);
							return;
						case 3:
							continue;
						case 10:
							goto IL_0216;
						default:
							goto IL_021f;
						}
						break;
					}
					break;
				}
				goto IL_002a;
			}
		}
	}
}
