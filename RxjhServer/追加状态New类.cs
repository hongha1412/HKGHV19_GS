using System;
using System.Timers;

namespace RxjhServer
{
	public class 追加状态New类 : IDisposable
	{
		public System.Timers.Timer npcyd;

		public DateTime time;

		public Players Play;

		private int _FLD_PID;

		private int _数量;

		private int _数量类型;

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

		public int 数量
		{
			get
			{
				return _数量;
			}
			set
			{
				_数量 = value;
			}
		}

		public int 数量类型
		{
			get
			{
				return _数量类型;
			}
			set
			{
				_数量类型 = value;
			}
		}

		public int FLD_sj => getsj();

		public int getsj()
		{
			return (int)time.Subtract(DateTime.Now).TotalMilliseconds;
		}

		public void Dispose()
		{
			int num;
			num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					npcyd.Enabled = false;
					npcyd.Close();
					npcyd.Dispose();
					npcyd = null;
					num = 2;
					continue;
				default:
					if (npcyd != null)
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
			Play = null;
		}

		public 追加状态New类(Players Play_, int 物品ID, int 时间, int 数量, int 数量类型)
		{
			FLD_PID = 物品ID;
			this.数量 = 数量;
			this.数量类型 = 数量类型;
			time = DateTime.Now;
			time = time.AddMilliseconds(时间);
			Play = Play_;
			npcyd = new System.Timers.Timer(时间);
			npcyd.Elapsed += 时间结束事件2;
			npcyd.Enabled = true;
			npcyd.AutoReset = false;
		}

		public void 时间结束事件2(object sender, ElapsedEventArgs e)
		{
			时间结束事件();
		}

		public void 时间结束事件()
		{
			int num;
			num = 11;
			int num2;
			num2 = 7;
			int num3;
			num3 = 7;
			bool flag;
			flag = true;
			while (true)
			{
				IL_0bad:
				if (npcyd != null)
				{
					num2 = 8;
					num3 = 8;
					goto IL_0028;
				}
				goto IL_0ba4;
				IL_0028:
				npcyd.Enabled = false;
				npcyd.Close();
				npcyd.Dispose();
				npcyd = null;
				num2 = 2;
				num3 = 2;
				goto IL_0ba4;
				IL_0ba4:
				while (true)
				{
					//IL_0ba4:
					num2 = 5;
					num3 = 5;
					while (true)
					{
						switch ((Play == null) ? 3 : 6)
						{
						case 8:
							break;
						case 3:
							Dispose();
							return;
						case 6:
							if (!Play.退出中)
							{
								num2 = 4;
								num3 = 4;
								goto case 4;
							}
							goto IL_0b8e;
						case 4:
							num2 = 10;
							num3 = 10;
							goto case 10;
						case 10:
							if (!Play.Client.Running)
							{
								goto IL_0b8e;
							}
							num2 = 11;
							num3 = 11;
							goto case 11;
						case 0:
							if (Play.追加状态New列表 != null)
							{
								num2 = 9;
								num3 = 9;
								goto case 9;
							}
							goto case 1;
						case 9:
							Play.追加状态New列表.Clear();
							num2 = 1;
							num3 = 1;
							goto case 1;
						case 1:
							Dispose();
							return;
						case 11:
							try
							{
								int fLD_PID;
								fLD_PID = FLD_PID;
								num2 = 41;
								switch (fLD_PID)
								{
								default:
									num2 = 105;
									num2 = 53;
									break;
								case 1:
									num2 = 61;
									if (数量类型 == 2)
									{
										num2 = 56;
										Play.delFLD_追加百分比_攻击(0.01 * (double)数量);
										num2 = 28;
										if (Play.FLD_追加百分比_攻击 < 0.0)
										{
											num2 = 94;
											Play.FLD_追加百分比_攻击 = 0.0;
											num2 = 70;
										}
									}
									else
									{
										num2 = 83;
										if (数量类型 == 1)
										{
											num2 = 86;
											Play.FLD_人物_追加_攻击 -= 数量;
											num2 = 0;
											if (Play.FLD_人物_追加_攻击 < 0)
											{
												num2 = 73;
												Play.FLD_人物_追加_攻击 = 0;
												num2 = 44;
											}
										}
									}
									Play.更新武功和状态();
									num2 = 104;
									break;
								case 2:
									num2 = 45;
									if (数量类型 == 2)
									{
										num2 = 21;
										Play.delFLD_追加百分比_防御(0.01 * (double)数量);
										num2 = 63;
										if (Play.FLD_追加百分比_防御 < 0.0)
										{
											num2 = 95;
											Play.FLD_追加百分比_防御 = 0.0;
											num2 = 111;
										}
									}
									else
									{
										num2 = 25;
										if (数量类型 == 1)
										{
											num2 = 65;
											Play.FLD_人物_追加_防御 -= 数量;
											num2 = 112;
											if (Play.FLD_人物_追加_防御 < 0)
											{
												num2 = 20;
												Play.FLD_人物_追加_防御 = 0;
												num2 = 102;
											}
										}
									}
									Play.更新武功和状态();
									num2 = 84;
									break;
								case 3:
									num2 = 35;
									if (数量类型 == 2)
									{
										num2 = 80;
										Play.FLD_追加百分比_HP上限 -= 0.01 * (double)数量;
										num2 = 60;
										if (Play.FLD_追加百分比_HP上限 < 0.0)
										{
											num2 = 34;
											Play.FLD_追加百分比_HP上限 = 0.0;
											num2 = 110;
										}
									}
									else
									{
										num2 = 6;
										if (数量类型 == 1)
										{
											num2 = 24;
											Play.人物追加最大_HP -= 数量;
											num2 = 77;
											if (Play.人物追加最大_HP < 0)
											{
												num2 = 92;
												Play.人物追加最大_HP = 0;
												num2 = 101;
											}
										}
									}
									num2 = 106;
									if (Play.人物_HP > Play.人物最大_HP)
									{
										num2 = 7;
										Play.人物_HP = Play.人物最大_HP;
										num2 = 2;
									}
									Play.更新HP_MP_SP();
									num2 = 3;
									break;
								case 4:
									num2 = 43;
									if (数量类型 == 2)
									{
										num2 = 88;
										Play.FLD_追加百分比_MP上限 -= 0.01 * (double)数量;
										num2 = 100;
										if (Play.FLD_追加百分比_MP上限 < 0.0)
										{
											num2 = 93;
											Play.FLD_追加百分比_MP上限 = 0.0;
											num2 = 37;
										}
									}
									else
									{
										num2 = 69;
										if (数量类型 == 1)
										{
											num2 = 29;
											Play.人物追加最大_MP -= 数量;
											num2 = 107;
											if (Play.人物追加最大_MP < 0)
											{
												num2 = 16;
												Play.人物追加最大_MP = 0;
												num2 = 22;
											}
										}
									}
									num2 = 19;
									if (Play.人物_MP > Play.人物最大_MP)
									{
										num2 = 31;
										Play.人物_MP = Play.人物最大_MP;
										num2 = 87;
									}
									Play.更新HP_MP_SP();
									num2 = 55;
									break;
								case 5:
									num2 = 46;
									if (数量类型 == 2)
									{
										num2 = 18;
										Play.FLD_追加百分比_命中 -= 0.01 * (double)数量;
										num2 = 96;
										if (Play.FLD_追加百分比_命中 < 0.0)
										{
											num2 = 9;
											Play.FLD_追加百分比_命中 = 0.0;
											num2 = 8;
										}
										Play.更新武功和状态();
										num2 = 36;
										break;
									}
									num2 = 81;
									if (数量类型 == 1)
									{
										num2 = 82;
										Play.FLD_人物_追加_命中 -= 数量;
										num2 = 76;
										if (Play.FLD_人物_追加_命中 < 0)
										{
											num2 = 66;
											Play.FLD_人物_追加_命中 = 0;
											num2 = 40;
										}
										Play.更新武功和状态();
										num2 = 38;
									}
									break;
								case 6:
									num2 = 52;
									if (数量类型 == 2)
									{
										num2 = 17;
										Play.FLD_人物_追加百分比_回避 -= 0.01 * (double)数量;
										num2 = 58;
										if (Play.FLD_人物_追加百分比_回避 < 0.0)
										{
											num2 = 62;
											Play.FLD_人物_追加百分比_回避 = 0.0;
											num2 = 79;
										}
										Play.更新武功和状态();
										num2 = 74;
										break;
									}
									num2 = 67;
									if (数量类型 == 1)
									{
										num2 = 33;
										Play.FLD_人物_追加_回避 -= 数量;
										num2 = 47;
										if (Play.FLD_人物_追加_回避 < 0)
										{
											num2 = 72;
											Play.FLD_人物_追加_回避 = 0;
											num2 = 4;
										}
										Play.更新武功和状态();
										num2 = 108;
									}
									break;
								case 7:
									num2 = 59;
									if (数量类型 == 2)
									{
										num2 = 68;
										Play.FLD_人物_武功攻击力增加百分比 -= 0.01 * (double)数量;
										num2 = 90;
										if (Play.FLD_人物_武功攻击力增加百分比 < 0.0)
										{
											num2 = 89;
											Play.FLD_人物_武功攻击力增加百分比 = 0.0;
											num2 = 5;
										}
									}
									Play.更新武功和状态();
									num2 = 13;
									break;
								case 8:
									num2 = 98;
									if (数量类型 == 2)
									{
										num2 = 97;
										Play.FLD_人物_武功防御力增加百分比 -= 0.01 * (double)数量;
										num2 = 12;
										if (Play.FLD_人物_武功防御力增加百分比 < 0.0)
										{
											num2 = 23;
											Play.FLD_人物_武功防御力增加百分比 = 0.0;
											num2 = 30;
										}
									}
									Play.更新武功和状态();
									num2 = 10;
									break;
								case 9:
									num2 = 51;
									if (数量类型 == 2)
									{
										num2 = 1;
										Play.FLD_人物_追加_经验百分比 -= 0.01 * (double)数量;
										num2 = 50;
										if (Play.FLD_人物_追加_经验百分比 < 0.0)
										{
											num2 = 85;
											Play.FLD_人物_追加_经验百分比 = 0.0;
											num2 = 27;
										}
									}
									break;
								case 10:
									num2 = 15;
									if (数量类型 == 2)
									{
										num2 = 99;
										Play.FLD_人物_追加_合成成功率百分比 -= 0.01 * (double)数量;
										num2 = 75;
									}
									break;
								case 12:
									num2 = 78;
									if (数量类型 == 2)
									{
										num2 = 109;
										Play.FLD_人物_追加_获得游戏币百分比 -= 0.01 * (double)数量;
										num2 = 71;
									}
									break;
								case 13:
									num2 = 91;
									if (数量类型 == 2)
									{
										num2 = 103;
										Play.FLD_人物_追加_物品掉落概率百分比 -= 0.01 * (double)数量;
										num2 = 11;
									}
									break;
								case 14:
									Play.FLD_人物_追加_气功 -= 数量;
									Play.更新气功();
									Play.更新武功和状态();
									num2 = 54;
									break;
								case 15:
									num2 = 48;
									if (数量类型 == 2)
									{
										num2 = 32;
										Play.FLD_人物_追加_历练百分比 -= 0.01 * (double)数量;
										num2 = 49;
										if (Play.FLD_人物_追加_历练百分比 < 0.0)
										{
											num2 = 39;
											Play.FLD_人物_追加_历练百分比 = 0.0;
											num2 = 26;
										}
									}
									break;
								case 11:
									break;
								}
								num2 = 42;
								if (Play.追加状态New列表 != null)
								{
									num2 = 64;
									Play.追加状态New列表.Remove(FLD_PID);
									num2 = 57;
								}
								Play.状态效果New(FLD_PID, 0, FLD_sj, 数量, 数量类型);
								Dispose();
								num2 = 14;
							}
							catch (Exception ex)
							{
								Form1.WriteLine(1, "追加状态New类 时间结束事件 出错：[" + FLD_PID + "]" + ex);
							}
							finally
							{
								Dispose();
							}
							return;
						case 5:
							continue;
						case 2:
							goto IL_0ba4;
						default:
							goto IL_0bad;
							IL_0b8e:
							num2 = 0;
							num3 = 0;
							goto case 0;
						}
						break;
					}
					break;
				}
				goto IL_0028;
			}
		}
	}
}
