using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	public class EvePVPClass : IDisposable
	{
		private ThreadSafeDictionary<int, Players> playlist;

		private System.Timers.Timer 时间1;

		private System.Timers.Timer 时间2;

		private System.Timers.Timer 时间3;

		private System.Timers.Timer 时间4;

		private System.Timers.Timer 时间5;

		private System.Timers.Timer 时间6;

		private DateTime kssj;

		private DateTime eval_g;

		private int kssjint;

		private Players PlayerA;

		private Players PlayerB;

		public EvePVPClass(ThreadSafeDictionary<int, Players> players)
		{
			int num;
			num = 11;
			playlist = new ThreadSafeDictionary<int, Players>();
			try
			{
				foreach (Players value in players.Values)
				{
					playlist.Add(value.UserSessionID, value);
					if (PlayerA == null)
					{
						PlayerA = value;
						PlayerA.PVP分数 = 0;
						PlayerA.PVP逃跑次数 = 0;
					}
					else if (PlayerB == null)
					{
						PlayerB = value;
						PlayerB.PVP分数 = 0;
						PlayerB.PVP逃跑次数 = 0;
					}
				}
				kssj = DateTime.Now.AddMinutes(3.0);
				World.Eve90进程 = 1;
				时间1 = new System.Timers.Timer(60000.0);
				时间1.Elapsed += 时间结束事件1;
				时间1.Enabled = true;
				时间1.AutoReset = true;
				时间结束事件1(null, null);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP EveClass 出错：" + ex);
			}
		}

		public void 时间结束事件1(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 4;
			try
			{
				int num2;
				num2 = 0;
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				int num3;
				num3 = (int)kssj.Subtract(DateTime.Now).TotalSeconds;
				num2 = 4;
				if (num3 <= 0)
				{
					num2 = 8;
					World.Eve90进程 = 2;
					num3 = 0;
					num2 = 6;
				}
				kssjint = num3;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				num2 = 12;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 3;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players = enumerator.Current;
						num2 = 5;
						if (!players.Client.挂机)
						{
							num2 = 2;
							players.GameMessage("[" + PlayerA.UserName + "] với  [" + PlayerB.UserName + "]Sắp thi đấu tại đấu trường tiên tiến, hệ thống sẽ " + kssjint + "Ghi điểm sau vài giây 。", 2, "Báo cáo trận chiến PVP ");
							players.GameMessage("Người chơi có thể nhập lệnh [! Cược nâng cao đơn] hoặc [! Cược nâng cao gấp đôi] để đặt cược. Số tiền cược này là " + World.允许玩家押注数量 + "Thỏi ", 13, "thông báo hệ thống ");
							num2 = 0;
						}
					}
					num2 = 4;
					num2 = 6;
				}
				finally
				{
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 1:
							enumerator.Dispose();
							num2 = 2;
							continue;
						default:
							if (enumerator != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 3;
				if (kssjint <= 0)
				{
					num2 = 5;
					num2 = 11;
					if (PlayerA.检查玩家是否在对练区内(PlayerA))
					{
						num2 = 7;
						PlayerA.Move(120f, 0f, 15f, 2301);
						num2 = 9;
					}
					num2 = 0;
					if (PlayerB.检查玩家是否在对练区内(PlayerB))
					{
						num2 = 10;
						PlayerB.Move(120f, 0f, 15f, 2301);
						num2 = 2;
					}
					PlayerA.THONG_BA0_HE_THONG_Gg("Bãìt ðaÌu ghi baÌn...");
					PlayerB.THONG_BA0_HE_THONG_Gg("Bãìt ðaÌu ghi baÌn...");
					时间1.Enabled = false;
					时间1.Close();
					时间1.Dispose();
					World.Eve90进程 = 3;
					eval_g = DateTime.Now.AddMinutes(10.0);
					时间2 = new System.Timers.Timer(10000.0);
					时间2.Elapsed += 时间结束事件2;
					时间2.Enabled = true;
					时间2.AutoReset = true;
					时间6 = new System.Timers.Timer(1000.0);
					时间6.Elapsed += 时间结束事件6;
					时间6.Enabled = true;
					时间6.AutoReset = true;
					num2 = 1;
				}
				num2 = 13;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP 时间结束事件1 出错：" + ex);
			}
		}

		public void 时间结束事件2(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 2;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = (World.Eve90时间 = (int)eval_g.Subtract(DateTime.Now).TotalSeconds);
				IEnumerator<Players> enumerator;
				enumerator = playlist.Values.GetEnumerator();
				num2 = 3;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 2;
						if (!enumerator.MoveNext())
						{
							break;
						}
						Players current;
						current = enumerator.Current;
						current.GameMessage(PlayerA.UserName + "->[" + PlayerA.PVP分数 + "] VS " + PlayerB.UserName + "->[" + PlayerA.PVP分数 + "] 比赛结束倒计时" + World.Eve90时间 + "秒！", 13, "比赛实况");
						num2 = 0;
					}
					num2 = 3;
					num2 = 4;
				}
				finally
				{
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 1:
							enumerator.Dispose();
							num2 = 2;
							continue;
						default:
							if (enumerator != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 1;
				if (num3 > 0)
				{
					num2 = 7;
					num2 = 2;
					if (PlayerA.Client.Running)
					{
						num2 = 4;
						num2 = 5;
						if (PlayerB.Client.Running)
						{
							goto IL_022f;
						}
						num2 = 6;
					}
				}
				时间2.Enabled = false;
				时间2.Close();
				时间2.Dispose();
				时间6.Enabled = false;
				时间6.Close();
				时间6.Dispose();
				World.Eve90进程 = 4;
				时间3 = new System.Timers.Timer(10000.0);
				时间3.Elapsed += 时间结束事件3;
				时间3.Enabled = true;
				时间3.AutoReset = false;
				num2 = 0;
				goto IL_022f;
				IL_022f:
				num2 = 8;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP 时间结束事件2 出错：" + ex);
			}
		}

		public void 时间结束事件3(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 19;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				IEnumerator<Players> enumerator2;
				enumerator2 = null;
				IEnumerator<Players> enumerator3;
				enumerator3 = null;
				Players players;
				players = null;
				Players players2;
				players2 = null;
				IEnumerator<Players> enumerator4;
				enumerator4 = null;
				IEnumerator<Players> enumerator5;
				enumerator5 = null;
				IEnumerator<Players> enumerator6;
				enumerator6 = null;
				Players players3;
				players3 = null;
				Players players4;
				players4 = null;
				IEnumerator<Players> enumerator7;
				enumerator7 = null;
				Players players5;
				players5 = null;
				IEnumerator<Players> enumerator8;
				enumerator8 = null;
				Players players6;
				players6 = null;
				IEnumerator<Players> enumerator9;
				enumerator9 = null;
				Players players7;
				players7 = null;
				Players players8;
				players8 = null;
				Players players9;
				players9 = null;
				int num4;
				num4 = (int)((double)(World.进场最低费用 * 2) * (1.0 - World.场地佣金百分比));
				num2 = 9;
				if (!PlayerA.Client.Running)
				{
					num2 = 25;
					num2 = 11;
					if (!PlayerB.Client.Running)
					{
						num2 = 1;
						enumerator8 = World.allConnectedChars.Values.GetEnumerator();
						num2 = 15;
						try
						{
							num2 = 2;
							while (true)
							{
								num2 = 0;
								if (!enumerator8.MoveNext())
								{
									break;
								}
								players5 = enumerator8.Current;
								num2 = 3;
								if (!players5.Client.挂机)
								{
									num2 = 1;
									players5.GameMessage("Không may! Trò chơi kết thúc do sự rút lui của cả hai bên ở hàng tiền vệ !", 7, "Báo cáo trận chiến PVP");
									num2 = 5;
								}
							}
							num2 = 4;
							num2 = 6;
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 1:
									break;
								case 0:
									enumerator8.Dispose();
									num2 = 1;
									continue;
								default:
									if (enumerator8 != null)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVP分数, PlayerB.PVP分数, PlayerA.PVP逃跑次数, PlayerB.PVP逃跑次数, 0, 0, "双方弃权"));
						num2 = 4;
						goto IL_155c;
					}
				}
				num2 = 13;
				if (!PlayerA.Client.Running)
				{
					num2 = 16;
					PlayerB.查百宝阁元宝数();
					PlayerB.检察元宝数据(num4, 1);
					RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "90PVP胜利", 1, num4);
					PlayerB.保存元宝数据();
					enumerator7 = World.allConnectedChars.Values.GetEnumerator();
					num2 = 12;
					try
					{
						num2 = 2;
						while (true)
						{
							num2 = 4;
							if (!enumerator7.MoveNext())
							{
								break;
							}
							players6 = enumerator7.Current;
							num2 = 5;
							if (!players6.Client.挂机)
							{
								num2 = 3;
								players6.GameMessage("Không may! do [" + PlayerA.UserName + "]Tiền vệ thoát ,[" + PlayerB.UserName + "]Chiến thắng, cuộc thi nâng cao kết thúc !", 2, "Báo cáo trận chiến PVP ");
								num2 = 0;
							}
						}
						num2 = 6;
						num2 = 1;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								break;
							case 0:
								enumerator7.Dispose();
								num2 = 2;
								continue;
							default:
								if (enumerator7 != null)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVP分数, PlayerB.PVP分数, PlayerA.PVP逃跑次数, PlayerB.PVP逃跑次数, 0, num4, PlayerA.UserName + " 退出比赛"));
					RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(2, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TEN_BANG_DANG, string.Empty, PlayerB.PVP分数);
					num2 = 27;
				}
				else
				{
					num2 = 20;
					if (!PlayerB.Client.Running)
					{
						num2 = 28;
						PlayerA.查百宝阁元宝数();
						PlayerA.检察元宝数据(num4, 1);
						RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "PVP胜利", 1, num4);
						PlayerA.保存元宝数据();
						enumerator2 = World.allConnectedChars.Values.GetEnumerator();
						num2 = 24;
						try
						{
							num2 = 6;
							while (true)
							{
								num2 = 1;
								if (!enumerator2.MoveNext())
								{
									break;
								}
								players = enumerator2.Current;
								num2 = 0;
								if (!players.Client.挂机)
								{
									num2 = 2;
									players.GameMessage("Không may! do [" + PlayerB.UserName + "]Tiền vệ thoát ,[" + PlayerA.UserName + "]Chiến thắng, cuộc thi nâng cao kết thúc !", 2, "Báo cáo trận chiến PVP ");
									num2 = 3;
								}
							}
							num2 = 4;
							num2 = 5;
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 2:
									break;
								case 1:
									enumerator2.Dispose();
									num2 = 2;
									continue;
								default:
									if (enumerator2 != null)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVP分数, PlayerB.PVP分数, PlayerA.PVP逃跑次数, PlayerB.PVP逃跑次数, num4, 0, PlayerB.UserName + " 退出比赛"));
						RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(2, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TEN_BANG_DANG, string.Empty, PlayerA.PVP分数);
						num2 = 18;
					}
					else
					{
						num2 = 30;
						if (PlayerA.PVP分数 > PlayerB.PVP分数)
						{
							num2 = 7;
							PlayerA.查百宝阁元宝数();
							PlayerA.检察元宝数据(num4, 1);
							RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "90PVP胜利", 1, num4);
							PlayerA.保存元宝数据();
							enumerator4 = World.allConnectedChars.Values.GetEnumerator();
							num2 = 22;
							try
							{
								num2 = 1;
								while (true)
								{
									num2 = 5;
									if (!enumerator4.MoveNext())
									{
										break;
									}
									players2 = enumerator4.Current;
									num2 = 6;
									if (!players2.Client.挂机)
									{
										num2 = 4;
										players2.GameMessage("Kết thúc cuộc thi cấp cao ,[" + PlayerA.UserName + "][" + PlayerA.PVP分数 + "] VS [" + PlayerB.UserName + "][" + PlayerB.PVP分数 + "] Người chiến thắng được " + num4 + "Thỏi 。", 2, "Báo cáo trận chiến PVP ");
										num2 = 0;
									}
								}
								num2 = 2;
								num2 = 3;
							}
							finally
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										break;
									default:
										if (enumerator4 != null)
										{
											num2 = 2;
											continue;
										}
										break;
									case 2:
										enumerator4.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							PlayerA.FLD_PVP_Piont++;
							DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVP分数, PlayerB.PVP分数, PlayerA.PVP逃跑次数, PlayerB.PVP逃跑次数, num4, 0, PlayerA.UserName + " 获胜"));
							RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(2, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TEN_BANG_DANG, string.Empty, PlayerA.PVP分数);
							num2 = 23;
						}
						else
						{
							num2 = 8;
							if (PlayerA.PVP分数 == PlayerB.PVP分数)
							{
								num2 = 14;
								num2 = 32;
								if (PlayerA.PVP逃跑次数 > PlayerB.PVP逃跑次数)
								{
									num2 = 26;
									PlayerB.查百宝阁元宝数();
									PlayerB.检察元宝数据(num4, 1);
									RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "90PVP胜利", 1, num4);
									PlayerB.保存元宝数据();
									enumerator3 = World.allConnectedChars.Values.GetEnumerator();
									num2 = 5;
									try
									{
										num2 = 2;
										while (true)
										{
											num2 = 3;
											if (!enumerator3.MoveNext())
											{
												break;
											}
											players8 = enumerator3.Current;
											num2 = 1;
											if (!players8.Client.挂机)
											{
												num2 = 6;
												players8.GameMessage("Kết thúc phần thi nâng cao, điểm số của hai bên bằng nhau. bởi vì" + PlayerA.UserName + "Quá nhiều lần trốn thoát, hệ thống phán xét " + PlayerB.UserName + "Thắng lợi " + num4 + "Thỏi ！", 2, "Báo cáo trận chiến PVP ");
												num2 = 5;
											}
										}
										num2 = 4;
										num2 = 0;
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
												if (enumerator3 != null)
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												enumerator3.Dispose();
												num2 = 0;
												continue;
											}
											break;
										}
									}
									PlayerB.FLD_PVP_Piont++;
									DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVP分数, PlayerB.PVP分数, PlayerA.PVP逃跑次数, PlayerB.PVP逃跑次数, 0, num4, "分数相同," + PlayerB.UserName + " 获胜"));
									RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(2, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TEN_BANG_DANG, string.Empty, PlayerB.PVP分数);
									num2 = 29;
								}
								else
								{
									num2 = 21;
									if (PlayerA.PVP逃跑次数 == PlayerB.PVP逃跑次数)
									{
										num2 = 3;
										PlayerA.查百宝阁元宝数();
										PlayerA.检察元宝数据((int)((double)World.进场最低费用 * (1.0 - World.场地佣金百分比)), 1);
										RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "90PVP返还", 1, (int)((double)World.进场最低费用 * (1.0 - World.场地佣金百分比)));
										PlayerA.保存元宝数据();
										PlayerB.查百宝阁元宝数();
										PlayerB.检察元宝数据((int)((double)World.进场最低费用 * (1.0 - World.场地佣金百分比)), 1);
										RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "90PVP返还", 1, (int)((double)World.进场最低费用 * (1.0 - World.场地佣金百分比)));
										PlayerB.保存元宝数据();
										enumerator6 = World.allConnectedChars.Values.GetEnumerator();
										num2 = 19;
										try
										{
											num2 = 2;
											while (true)
											{
												num2 = 5;
												if (!enumerator6.MoveNext())
												{
													break;
												}
												players3 = enumerator6.Current;
												num2 = 3;
												if (!players3.Client.挂机)
												{
													num2 = 4;
													players3.GameMessage("Cuộc so tài đỉnh cao kết thúc và hai bên hòa nhau. Hãy cạnh tranh lại lần sau ！", 2, "Báo cáo trận chiến PVP ");
													num2 = 6;
												}
											}
											num2 = 1;
											num2 = 0;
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
													if (enumerator6 != null)
													{
														num2 = 2;
														continue;
													}
													break;
												case 2:
													enumerator6.Dispose();
													num2 = 0;
													continue;
												}
												break;
											}
										}
										DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVP分数, PlayerB.PVP分数, PlayerA.PVP逃跑次数, PlayerB.PVP逃跑次数, (int)((double)World.进场最低费用 * (1.0 - World.场地佣金百分比)), (int)((double)World.进场最低费用 * (1.0 - World.场地佣金百分比)), "平局"));
										RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(2, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TEN_BANG_DANG, string.Empty, PlayerA.PVP分数);
										RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(2, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TEN_BANG_DANG, string.Empty, PlayerB.PVP分数);
										num2 = 10;
									}
									else
									{
										PlayerA.查百宝阁元宝数();
										PlayerA.检察元宝数据(num4, 1);
										RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "90PVP获得", 1, num4);
										PlayerA.保存元宝数据();
										enumerator5 = World.allConnectedChars.Values.GetEnumerator();
										num2 = 17;
										try
										{
											num2 = 6;
											while (true)
											{
												num2 = 0;
												if (!enumerator5.MoveNext())
												{
													break;
												}
												players4 = enumerator5.Current;
												num2 = 1;
												if (!players4.Client.挂机)
												{
													num2 = 4;
													players4.GameMessage("Kết thúc phần thi nâng cao, điểm số của hai bên bằng nhau. bởi vì " + PlayerB.UserName + "Quá nhiều lần trốn thoát, hệ thống phán xét " + PlayerA.UserName + "Thắng lợi " + num4 + "Thỏi ！", 2, "Báo cáo trận chiến PVP ");
													num2 = 3;
												}
											}
											num2 = 2;
											num2 = 5;
										}
										finally
										{
											num2 = 2;
											while (true)
											{
												switch (num2)
												{
												case 1:
													break;
												case 0:
													enumerator5.Dispose();
													num2 = 1;
													continue;
												default:
													if (enumerator5 != null)
													{
														num2 = 0;
														continue;
													}
													break;
												}
												break;
											}
										}
										PlayerA.FLD_PVP_Piont++;
										DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVP分数, PlayerB.PVP分数, PlayerA.PVP逃跑次数, PlayerB.PVP逃跑次数, num4, 0, "分数相同," + PlayerA.UserName + " 获胜"));
										RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(2, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TEN_BANG_DANG, string.Empty, PlayerA.PVP分数);
										num2 = 31;
									}
								}
							}
							else
							{
								PlayerB.查百宝阁元宝数();
								PlayerB.检察元宝数据(num4, 1);
								RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "90PVP获得", 1, num4);
								PlayerB.保存元宝数据();
								enumerator9 = World.allConnectedChars.Values.GetEnumerator();
								num2 = 6;
								try
								{
									num2 = 2;
									while (true)
									{
										num2 = 6;
										if (!enumerator9.MoveNext())
										{
											break;
										}
										players7 = enumerator9.Current;
										num2 = 5;
										if (!players7.Client.挂机)
										{
											num2 = 1;
											players7.GameMessage("Kết thúc cuộc thi cấp cao ,[" + PlayerB.UserName + "][" + PlayerB.PVP分数 + "] VS [" + PlayerA.UserName + "][" + PlayerA.PVP分数 + "] Người chiến thắng được " + num4 + "Thỏi 。", 2, "Báo cáo trận chiến PVP ");
											num2 = 4;
										}
									}
									num2 = 3;
									num2 = 0;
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
											if (enumerator9 != null)
											{
												num2 = 2;
												continue;
											}
											break;
										case 2:
											enumerator9.Dispose();
											num2 = 0;
											continue;
										}
										break;
									}
								}
								PlayerB.FLD_PVP_Piont++;
								DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_PVP (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVP分数, PlayerB.PVP分数, PlayerA.PVP逃跑次数, PlayerB.PVP逃跑次数, 0, num4, PlayerB.UserName + " 获胜"));
								RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(2, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TEN_BANG_DANG, string.Empty, PlayerB.PVP分数);
								num2 = 33;
							}
						}
					}
				}
				goto IL_155c;
				IL_155c:
				num3 = World.计算玩家下注结果(PlayerA.PVP分数, PlayerB.PVP分数, 90);
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				num2 = 0;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 3;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players9 = enumerator.Current;
						num2 = 6;
						if (!players9.Client.挂机)
						{
							num2 = 0;
							players9.GameMessage("Cuộc thi thông thường đã kết thúc, con số may mắn trong trò chơi này là : " + num3 + string.Empty, 3, "Thông báo số chẵn và lẻ ");
							num2 = 4;
						}
					}
					num2 = 2;
					num2 = 5;
				}
				finally
				{
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (enumerator != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							enumerator.Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				World.Eve90进程 = 5;
				eval_g = DateTime.Now.AddMinutes(1.0);
				时间3.Enabled = false;
				时间3.Close();
				时间3.Dispose();
				时间4 = new System.Timers.Timer(30000.0);
				时间4.Elapsed += 时间结束事件4;
				时间4.Enabled = true;
				时间4.AutoReset = true;
				时间5 = new System.Timers.Timer(30000.0);
				时间5.Elapsed += 时间结束事件5;
				时间5.Enabled = true;
				时间5.AutoReset = true;
				时间6.Enabled = false;
				时间6.Close();
				时间6.Dispose();
				num2 = 2;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP 时间结束事件3 出错：" + ex);
				Dispose();
			}
		}

		public void 时间结束事件4(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 15;
			try
			{
				if ((World.Eve90时间 = (int)eval_g.Subtract(DateTime.Now).TotalSeconds) <= 0 || !PlayerA.Client.Running || !PlayerB.Client.Running)
				{
					时间4.Enabled = false;
					时间4.Close();
					时间4.Dispose();
					World.Eve90进程 = 6;
					Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP 时间结束事件4 出错：" + ex);
			}
		}

		public void 时间结束事件5(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 17;
			try
			{
				时间5.Enabled = false;
				时间5.Close();
				时间5.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP 时间结束事件5 出错：" + ex);
			}
		}

		public void 时间结束事件6(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 3;
			try
			{
				int num2;
				num2 = 44;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				if (PlayerA.Client != null)
				{
					num2 = 37;
					num2 = 21;
					if (PlayerA.Client.Running)
					{
						num2 = 22;
						num2 = 20;
						if (PlayerB.Client != null)
						{
							num2 = 34;
							num2 = 27;
							if (PlayerB.Client.Running)
							{
								num2 = 0;
								num2 = 14;
								if (PlayerA.检查玩家是否在对练区内(PlayerA))
								{
									num2 = 4;
									num2 = 50;
									if (PlayerA.人物PK模式 != 2)
									{
										num2 = 39;
										PlayerA.切换PK模式(2);
										num2 = 10;
									}
								}
								else
								{
									num2 = 30;
									if (PlayerA.PVP逃跑次数 > World.允许逃跑次数)
									{
										num2 = 16;
										num2 = 40;
										if (PlayerA.PVP分数 > 0)
										{
											num2 = 52;
											PlayerA.PVP分数--;
											PlayerA.GameMessage("Bạn đã chạy trốn " + PlayerA.PVP逃跑次数 + "Lần, vượt quá giới hạn hệ thống " + World.允许逃跑次数 + "Lần, bị trừ một điểm ！", 13, "Cảnh báo hệ thống ");
											num2 = 5;
										}
										else
										{
											num2 = 18;
											if (PlayerA.PVP分数 == 0)
											{
												num2 = 43;
												PlayerA.查百宝阁元宝数();
												num2 = 47;
												if (PlayerA.FLD_RXPIONT >= World.分数扣完扣除元宝)
												{
													num2 = 7;
													PlayerA.检察元宝数据(World.分数扣完扣除元宝, 0);
													RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "90PVP逃跑扣除", 1, World.分数扣完扣除元宝);
													PlayerA.保存元宝数据();
													PlayerA.GameMessage("Điểm hiện tại của bạn là 0 và bạn đã bỏ chạy tích lũy" + PlayerA.PVP逃跑次数 + "Lần, vượt quá giới hạn hệ thống " + World.允许逃跑次数 + "Số lần, đã khấu trừ " + World.分数扣完扣除元宝 + "Thỏi ！", 13, "Cảnh báo hệ thống ");
													num2 = 33;
												}
												else
												{
													num2 = 6;
													if (PlayerA.Player_Money >= World.分数扣完扣除金钱)
													{
														num2 = 48;
														PlayerA.Player_Money -= World.分数扣完扣除金钱;
														PlayerA.Update_Money_Weight();
														PlayerA.GameMessage("Điểm hiện tại của bạn là 0 và bạn đã bỏ chạy tích lũy " + PlayerA.PVP逃跑次数 + "Lần, vượt quá giới hạn hệ thống " + World.允许逃跑次数 + "Số lần, đã khấu trừ " + World.分数扣完扣除金钱 + "tiền bạc ！", 13, "Cảnh báo hệ thống ");
														num2 = 49;
													}
												}
											}
										}
									}
									else
									{
										num2 = 15;
										if (PlayerA.PVP逃跑次数 >= 5)
										{
											num2 = 19;
											PlayerA.GameMessage("Bạn đã chạy trốn " + PlayerA.PVP逃跑次数 + "Lần, nhiều hơn " + World.允许逃跑次数 + "Một điểm sẽ bị trừ cho mỗi lần trốn thoát sau thời gian này. Nếu điểm là 0, thỏi hoặc tiền sẽ bị trừ ！", 13, "Cảnh báo hệ thống ");
											num2 = 29;
										}
									}
									PlayerA.PVP逃跑次数++;
									PlayerA.Move(120f, 0f, 15f, 2301);
									num2 = 3;
								}
								num2 = 9;
								if (PlayerB.检查玩家是否在对练区内(PlayerB))
								{
									num2 = 45;
									num2 = 32;
									if (PlayerB.人物PK模式 != 2)
									{
										num2 = 51;
										PlayerB.切换PK模式(2);
										num2 = 38;
									}
								}
								else
								{
									num2 = 25;
									if (PlayerB.PVP逃跑次数 > World.允许逃跑次数)
									{
										num2 = 41;
										num2 = 11;
										if (PlayerB.PVP分数 > 0)
										{
											num2 = 13;
											PlayerB.PVP分数--;
											PlayerB.GameMessage("Bạn đã chạy trốn " + PlayerB.PVP逃跑次数 + "Lần, vượt quá giới hạn hệ thống " + World.允许逃跑次数 + "Lần, bị trừ một điểm ！", 13, "báo trước ");
											num2 = 28;
										}
										else
										{
											num2 = 46;
											if (PlayerB.PVP分数 == 0)
											{
												num2 = 31;
												PlayerB.查百宝阁元宝数();
												num2 = 26;
												if (PlayerB.FLD_RXPIONT >= World.分数扣完扣除元宝)
												{
													num2 = 17;
													PlayerB.检察元宝数据(World.分数扣完扣除元宝, 0);
													RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "90PVP逃跑扣除", 1, World.分数扣完扣除元宝);
													PlayerB.保存元宝数据();
													PlayerB.GameMessage("Điểm hiện tại của bạn là 0 và bạn đã bỏ chạy tích lũy" + PlayerB.PVP逃跑次数 + "Lần, vượt quá giới hạn hệ thống " + World.允许逃跑次数 + "Số lần, đã khấu trừ " + World.分数扣完扣除元宝 + "Thỏi ！", 13, "báo trước ");
													num2 = 23;
												}
												else
												{
													num2 = 2;
													if (PlayerB.Player_Money >= World.分数扣完扣除金钱)
													{
														num2 = 1;
														PlayerB.Player_Money -= World.分数扣完扣除金钱;
														PlayerB.Update_Money_Weight();
														PlayerB.GameMessage("Điểm hiện tại của bạn là 0 và bạn đã bỏ chạy tích lũy " + PlayerB.PVP逃跑次数 + "Điểm hiện tại của bạn là 0 và bạn đã bỏ chạy tích lũy " + World.允许逃跑次数 + "Số lần, đã khấu trừ " + World.分数扣完扣除金钱 + "tiền bạc ！", 13, "báo trước ");
														num2 = 53;
													}
												}
											}
										}
									}
									else
									{
										num2 = 12;
										if (PlayerB.PVP逃跑次数 >= 5)
										{
											num2 = 8;
											PlayerB.GameMessage("Bạn đã chạy trốn " + PlayerB.PVP逃跑次数 + "Lần, nhiều hơn " + World.允许逃跑次数 + "Một điểm sẽ bị trừ cho mỗi lần trốn thoát sau thời gian này. Nếu điểm là 0, thỏi hoặc tiền sẽ bị trừ ！", 13, "báo trước");
											num2 = 42;
										}
									}
									PlayerB.PVP逃跑次数++;
									PlayerB.Move(120f, 0f, 15f, 2301);
									num2 = 24;
								}
								enumerator = World.allConnectedChars.Values.GetEnumerator();
								num2 = 35;
								try
								{
									num2 = 10;
									while (true)
									{
										num2 = 4;
										if (!enumerator.MoveNext())
										{
											break;
										}
										players = enumerator.Current;
										num2 = 2;
										if (players.Player_FLD_Map != 2301)
										{
											continue;
										}
										num2 = 8;
										num2 = 6;
										if (players.UserSessionID != PlayerA.UserSessionID)
										{
											num2 = 7;
											num2 = 0;
											if (players.UserSessionID != PlayerB.UserSessionID)
											{
												num2 = 1;
												players.Move(529f, 1528f, 15f, 101);
												num2 = 3;
											}
										}
									}
									num2 = 5;
									num2 = 9;
								}
								finally
								{
									num2 = 2;
									while (true)
									{
										switch (num2)
										{
										case 1:
											break;
										case 0:
											enumerator.Dispose();
											num2 = 1;
											continue;
										default:
											if (enumerator != null)
											{
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
							}
						}
					}
				}
				num2 = 36;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "PVP 时间结束事件6 出错：" + ex);
				Dispose();
			}
		}

		public void Dispose()
		{
			IEnumerator<Players> enumerator;
			enumerator = null;
			Players players;
			players = null;
			World.Eve90进程 = 0;
			World.Eve90时间 = 0;
			int num;
			num = 3;
			if (时间1 != null)
			{
				num = 7;
				时间1.Enabled = false;
				时间1.Close();
				时间1.Dispose();
				num = 13;
			}
			num = 8;
			if (时间2 != null)
			{
				num = 0;
				时间2.Enabled = false;
				时间2.Close();
				时间2.Dispose();
				num = 11;
			}
			num = 10;
			if (时间3 != null)
			{
				num = 12;
				时间3.Enabled = false;
				时间3.Close();
				时间3.Dispose();
				num = 6;
			}
			num = 2;
			if (时间4 != null)
			{
				num = 15;
				时间4.Enabled = false;
				时间4.Close();
				时间4.Dispose();
				num = 9;
			}
			num = 14;
			if (时间6 != null)
			{
				num = 1;
				时间6.Enabled = false;
				时间6.Close();
				时间6.Dispose();
				num = 4;
			}
			enumerator = World.allConnectedChars.Values.GetEnumerator();
			num = 5;
			try
			{
				num = 0;
				while (true)
				{
					num = 3;
					if (!enumerator.MoveNext())
					{
						break;
					}
					players = enumerator.Current;
					num = 2;
					if (players.Player_FLD_Map == 2301)
					{
						num = 5;
						players.Move(529f, 1528f, 15f, 101);
						players.切换PK模式(0);
						num = 4;
					}
				}
				num = 1;
				num = 6;
			}
			finally
			{
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						break;
					case 0:
						enumerator.Dispose();
						num = 2;
						continue;
					default:
						if (enumerator != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			PlayerA = null;
			PlayerB = null;
			World.evePlayers.Clear();
			World.evePlayers = null;
			World.EVEPVP = null;
		}
	}
}
