using RxjhServer.HelperTools;
using System;
using System.Timers;

namespace RxjhServer
{
	public class 异常状态类 : IDisposable
	{
		public System.Timers.Timer npcyd;

		public System.Timers.Timer yczt;

		public double ycztsl;

		public DateTime time;

		public Players Play;

		public NpcClass Npc;

		public int NpcPlayId;

		private int _FLD_PID;

		private double _FLD_NUM;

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

		public double FLD_NUM
		{
			get
			{
				return _FLD_NUM;
			}
			set
			{
				_FLD_NUM = value;
			}
		}

		public void Dispose()
		{
			int num;
			num = 9;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异常状态类-Dispose");
			}
			if (npcyd != null)
			{
				npcyd.Enabled = false;
				npcyd.Close();
				npcyd.Dispose();
				npcyd = null;
			}
			if (yczt != null)
			{
				yczt.Enabled = false;
				yczt.Close();
				yczt.Dispose();
				yczt = null;
			}
			Play = null;
			Npc = null;
		}

		public 异常状态类(Players Play_, int 时间, int 异常ID, double 异常数量)
		{
			int num;
			num = 10;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异常状态类-NEW");
			}
			FLD_PID = 异常ID;
			FLD_NUM = 异常数量;
			time = DateTime.Now;
			time = time.AddMilliseconds(时间);
			Play = Play_;
			npcyd = new System.Timers.Timer(时间);
			npcyd.Elapsed += 时间结束事件1;
			npcyd.Enabled = true;
			npcyd.AutoReset = false;
			状态效果(FLD_PID, 1, (int)异常数量, 时间 / 1000);
		}

		public void 异常状态类出血(double ycztsll)
		{
			int num;
			num = 5;
			int num2;
			num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
					Form1.WriteLine(0, "异常状态类-异常状态类出血");
					num2 = 2;
					continue;
				default:
					if (World.jlMsg == 1)
					{
						num2 = 0;
						continue;
					}
					break;
				case 2:
					break;
				}
				break;
			}
			ycztsl = ycztsll;
			yczt = new System.Timers.Timer(1000.0);
			yczt.Elapsed += yczt_Elapsed;
			yczt.Enabled = true;
			yczt.AutoReset = true;
		}

		public void 时间结束事活血散()
		{
			int num;
			num = 7;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异常状态类-时间结束事件");
			}
			try
			{
				if (Play != null)
				{
					Play.异常状态.Remove(19);
					状态效果(19, 0, 0, 0);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "异常状态类 时间结束事件 出错：[" + FLD_PID + "]" + ex);
			}
			finally
			{
				Dispose();
			}
		}

		public void 时间结束玉蜂浆()
		{
			int num;
			num = 6;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异常状态类-时间结束事件");
			}
			try
			{
				if (Play != null)
				{
					Play.异常状态.Remove(20);
					状态效果(20, 0, 0, 0);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "异常状态类 时间结束事件 出错：[" + FLD_PID + "]" + ex);
			}
			finally
			{
				Dispose();
			}
		}

		public void yczt_Elapsed(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 1;
			int num2;
			num2 = 9;
			int num3;
			num3 = 9;
			bool flag;
			flag = true;
			while (true)
			{
				IL_0348:
				if (World.jlMsg == 1)
				{
					num2 = 16;
					num3 = 16;
					goto IL_002a;
				}
				goto IL_033f;
				IL_002a:
				Form1.WriteLine(0, "yczt_Elapsed");
				num2 = 19;
				num3 = 19;
				goto IL_033f;
				IL_033f:
				while (true)
				{
					//IL_033f:
					num2 = 26;
					num3 = 26;
					while (true)
					{
						switch ((Play != null) ? 18 : 10)
						{
						case 2:
						case 6:
						case 22:
							return;
						case 16:
							break;
						case 10:
							if (Npc == null)
							{
								num2 = 22;
								num3 = 22;
								return;
							}
							Npc.Rxjh_HP -= (int)ycztsl;
							num2 = 15;
							num3 = 15;
							goto case 15;
						case 15:
							if (Npc.Rxjh_HP <= 0)
							{
								num2 = 1;
								num3 = 1;
								goto case 1;
							}
							return;
						case 1:
							Npc.发送死亡数据(NpcPlayId);
							num2 = 13;
							num3 = 13;
							goto case 13;
						case 13:
							if (yczt != null)
							{
								num2 = 17;
								num3 = 17;
								goto case 17;
							}
							return;
						case 17:
							yczt.Enabled = false;
							yczt.Close();
							yczt.Dispose();
							yczt = null;
							num2 = 2;
							num3 = 2;
							return;
						case 18:
							num2 = 21;
							num3 = 21;
							goto case 21;
						case 21:
							if (!Play.Player死亡)
							{
								num2 = 5;
								num3 = 5;
								goto case 5;
							}
							return;
						case 5:
							num2 = 20;
							num3 = 20;
							goto case 20;
						case 20:
							if (!Play.退出中)
							{
								num2 = 12;
								num3 = 12;
								goto case 12;
							}
							return;
						case 12:
							num2 = 14;
							num3 = 14;
							goto case 14;
						case 14:
							if (!Play.交易.交易中)
							{
								num2 = 23;
								num3 = 23;
								goto case 23;
							}
							return;
						case 23:
							num2 = 7;
							num3 = 7;
							goto case 7;
						case 7:
							if (!Play.打开仓库中)
							{
								num2 = 24;
								num3 = 24;
								goto case 24;
							}
							return;
						case 24:
							num2 = 25;
							num3 = 25;
							goto case 25;
						case 25:
							if (Play.进店中)
							{
								num2 = 6;
								num3 = 6;
								return;
							}
							Play.人物_HP -= (int)ycztsl;
							num2 = 11;
							num3 = 11;
							goto case 11;
						case 11:
							if (Play.人物_HP <= 0)
							{
								num2 = 4;
								num3 = 4;
								goto case 4;
							}
							goto case 3;
						case 4:
							Play.死亡();
							num2 = 0;
							num3 = 0;
							goto case 0;
						case 0:
							if (yczt != null)
							{
								num2 = 8;
								num3 = 8;
								goto case 8;
							}
							goto case 3;
						case 8:
							yczt.Enabled = false;
							yczt.Close();
							yczt.Dispose();
							yczt = null;
							num2 = 3;
							num3 = 3;
							goto case 3;
						case 3:
							Play.更新HP_MP_SP();
							return;
						case 26:
							continue;
						case 19:
							goto IL_033f;
						default:
							goto IL_0348;
						}
						break;
					}
					break;
				}
				goto IL_002a;
			}
		}

		public 异常状态类(NpcClass Play_, int _NpcPlayId, int 时间, int 异常ID, double 异常数量)
		{
			NpcPlayId = _NpcPlayId;
			FLD_PID = 异常ID;
			time = DateTime.Now;
			time = time.AddMilliseconds(时间);
			Npc = Play_;
			npcyd = new System.Timers.Timer(时间);
			npcyd.Elapsed += 时间结束事件1;
			npcyd.Enabled = true;
			npcyd.AutoReset = false;
			FLD_NUM = 异常数量;
			状态效果(FLD_PID, 1, (int)异常数量, 时间 / 1000);
		}

		public void 时间结束事件1(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 8;
			int num2;
			num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 0:
					Form1.WriteLine(0, "时间结束事件1");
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
			时间结束事件();
		}

		public void 时间结束事件()
		{
			int num;
			num = 14;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			try
			{
				num2 = 5;
				int num4;
				num4 = 0;
				int num5;
				num5 = 5;
				bool flag;
				flag = true;
				while (true)
				{
					IL_04b4:
					if (npcyd != null)
					{
						num2 = 24;
						num5 = 24;
						goto IL_0034;
					}
					goto IL_04ab;
					IL_0034:
					num3 = 1;
					npcyd.Enabled = false;
					num3 = 2;
					npcyd.Close();
					num3 = 3;
					npcyd.Dispose();
					num3 = 4;
					npcyd = null;
					num2 = 2;
					num5 = 2;
					goto IL_04ab;
					IL_04ab:
					while (true)
					{
						//IL_04ab:
						num3 = 5;
						num2 = 17;
						num5 = 17;
						while (true)
						{
							switch ((Npc != null) ? 25 : 11)
							{
							case 12:
								return;
							case 24:
								break;
							case 11:
								if (Play != null)
								{
									num2 = 7;
									num5 = 7;
									goto case 7;
								}
								goto case 8;
							case 7:
								num3 = 11;
								num4 = FLD_PID;
								num2 = 6;
								num5 = 6;
								goto case 6;
							case 6:
								switch (num4)
								{
								case 1:
									num3 = 12;
									Play.addFLD_追加百分比_攻击(FLD_NUM * 0.01);
									Play.更新武功和状态();
									num3 = 13;
									num2 = 3;
									num5 = 3;
									goto IL_048f;
								case 2:
									num3 = 14;
									Play.addFLD_追加百分比_防御(FLD_NUM * 0.01);
									Play.更新武功和状态();
									num3 = 15;
									num2 = 23;
									num5 = 23;
									goto IL_048f;
								case 3:
									num3 = 16;
									Play.中毒 = false;
									num3 = 17;
									num2 = 20;
									num5 = 20;
									goto IL_048f;
								case 4:
									Play.人物锁定 = false;
									num2 = 16;
									num5 = 16;
									goto IL_048f;
								case 8:
									Play.人物锁定 = false;
									num2 = 26;
									num5 = 26;
									goto IL_048f;
								case 9:
									num3 = 18;
									Play.addFLD_追加百分比_防御(0.07);
									Play.更新武功和状态();
									num3 = 19;
									num2 = 13;
									num5 = 13;
									goto IL_048f;
								case 5:
								case 6:
								case 7:
									goto IL_048f;
								}
								num2 = 14;
								num5 = 14;
								goto case 14;
							case 14:
								num2 = 1;
								num5 = 1;
								goto case 1;
							case 1:
								if (num4 != 17)
								{
									num2 = 9;
									num5 = 9;
									goto case 9;
								}
								Play.人物锁定 = false;
								num2 = 21;
								num5 = 21;
								goto IL_048f;
							case 9:
								num2 = 0;
								num5 = 0;
								goto case 0;
							case 0:
								if (num4 == 242)
								{
									num2 = 15;
									num5 = 15;
									goto case 15;
								}
								goto IL_048f;
							case 15:
								num3 = 20;
								Play.FLD_人物_追加_攻击 -= 15;
								Play.FLD_人物_追加_防御 -= 15;
								Play.人物追加最大_HP -= 300;
								Play.人物追加最大_MP -= 300;
								Play.FLD_人物_追加_经验百分比 -= 0.2;
								Play.FLD_结婚礼物_追加_属性石 = 0;
								Play.更新武功和状态();
								Play.更新HP_MP_SP();
								num3 = 21;
								num2 = 18;
								num5 = 18;
								goto IL_048f;
							case 25:
							{
								int fLD_PID;
								fLD_PID = FLD_PID;
								num3 = 6;
								num2 = 29;
								num5 = 29;
								goto case 29;
							}
							case 22:
								if (Play.异常状态 != null)
								{
									num2 = 4;
									num5 = 4;
									goto case 4;
								}
								goto case 28;
							case 4:
								num3 = 23;
								Play.异常状态.Remove(FLD_PID);
								num2 = 28;
								num5 = 28;
								goto case 28;
							case 28:
								num3 = 24;
								状态效果(FLD_PID, 0, 0, 0);
								num3 = 25;
								Dispose();
								num2 = 8;
								num5 = 8;
								goto case 8;
							case 29:
								if (Npc.异常状态 != null)
								{
									num2 = 27;
									num5 = 27;
									goto case 27;
								}
								goto case 10;
							case 27:
								num3 = 7;
								Npc.异常状态.Remove(FLD_PID);
								num3 = 8;
								num2 = 10;
								num5 = 10;
								goto case 10;
							case 10:
								num3 = 9;
								状态效果(FLD_PID, 0, 0, 0);
								num3 = 10;
								Dispose();
								num2 = 19;
								num5 = 19;
								goto case 8;
							case 8:
							case 19:
								num2 = 12;
								num5 = 12;
								return;
							case 3:
							case 13:
							case 16:
							case 18:
							case 20:
							case 21:
							case 23:
							case 26:
								goto IL_048f;
							case 17:
								continue;
							case 2:
								goto IL_04ab;
							default:
								goto IL_04b4;
								IL_048f:
								num3 = 22;
								num2 = 22;
								num5 = 22;
								goto case 22;
							}
							break;
						}
						break;
					}
					goto IL_0034;
				}
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[5]
				{
					num3.ToString(),
					"|异常状态类 时间结束事件 出错：[",
					FLD_PID.ToString(),
					"]",
					null
				};
				array[4] = ex?.ToString();
				Form1.WriteLine(100, string.Concat(array));
			}
			finally
			{
				Dispose();
			}
		}

		public void 状态效果(int 异常ID, int 开关, int 异常数量, int 时间)
		{
			int num;
			num = 19;
			int num2;
			num2 = 5;
			byte[] array;
			array = null;
			int num3;
			num3 = 5;
			bool flag;
			flag = true;
			while (true)
			{
				IL_021f:
				if (World.jlMsg == 1)
				{
					num2 = 7;
					num3 = 7;
					goto IL_002a;
				}
				goto IL_0216;
				IL_002a:
				Form1.WriteLine(0, "异常状态类-状态效果");
				num2 = 0;
				num3 = 0;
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
					num2 = 8;
					num3 = 8;
					while (true)
					{
						switch ((Play != null) ? 1 : 2)
						{
						case 10:
							return;
						case 7:
							break;
						case 1:
							System.Buffer.BlockCopy(BitConverter.GetBytes(Play.UserSessionID), 0, array, 14, 2);
							System.Buffer.BlockCopy(BitConverter.GetBytes(Play.UserSessionID), 0, array, 4, 2);
							num2 = 9;
							num3 = 9;
							goto case 9;
						case 2:
							if (Npc != null)
							{
								num2 = 6;
								num3 = 6;
								goto case 6;
							}
							return;
						case 6:
							System.Buffer.BlockCopy(BitConverter.GetBytes(Npc.FLD_INDEX), 0, array, 14, 2);
							System.Buffer.BlockCopy(BitConverter.GetBytes(Npc.FLD_INDEX), 0, array, 4, 2);
							Npc.广播数据(array, array.Length);
							num2 = 10;
							num3 = 10;
							return;
						case 9:
							if (Play.Client != null)
							{
								num2 = 4;
								num3 = 4;
								goto case 4;
							}
							goto case 3;
						case 4:
							Play.Client.Send多包(array, array.Length);
							num2 = 3;
							num3 = 3;
							goto case 3;
						case 3:
							Play.发送当前范围广播数据多包(array, array.Length);
							return;
						case 8:
							continue;
						case 0:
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
