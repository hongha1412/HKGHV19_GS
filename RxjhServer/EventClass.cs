using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Timers;

namespace RxjhServer
{
	public class EventClass : IDisposable
	{
		private string THE_LUC_CHINH_TA_TLC;

		private System.Timers.Timer 时间1;

		private System.Timers.Timer 时间2;

		private System.Timers.Timer 时间3;

		private System.Timers.Timer Time_War_Add_Boss;

		private System.Timers.Timer 时间5;

		private DateTime kssj;

		private DateTime eval_g;

		private int kssjint;

		private int eval_h;

		private int EventTop_Winer;
		private int EventTop_Loser;

		public EventClass()
		{
			THE_LUC_CHINH_TA_TLC = string.Empty;
			try
			{
				World.EventTop.Clear();
				kssj = DateTime.Now.AddMinutes(/*World.势力战预备时间*/0.2); // THOI GIAN the luc chien mơ cong 5.0
				World.势力战进程 = 1;
				World.势力战正分数 = 0;
				World.势力战邪分数 = 0;
				World.CHINH_PHAI_DANG_KY_TLC_TRUOC = 0;
				 
				时间1 = new System.Timers.Timer(30000.0); // 30 GIAY LAP LAI LOI MOI VAO TLC
				时间1.Elapsed += 时间结束事件1;
				时间1.Enabled = true;
				时间1.AutoReset = true;
				时间结束事件1(null, null);
				World.conn.发送("势力战进程|" + World.势力战进程);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "势力战 EventClass 出错：" + ex);
			}
		}

		public void 时间结束事件1(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 5;
			try
			{
				int num2;
				num2 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				int num3;
				num3 = 0;
				IEnumerator<Players> enumerator2;
				enumerator2 = null;
				Players players;
				players = null;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				bool flag;
				flag = false;
				Players players2;
				players2 = null;
				int num6;
				num6 = (int)kssj.Subtract(DateTime.Now).TotalSeconds;
				num2 = 10;
				if (num6 <= 0)
				{
					num2 = 11;
					World.势力战进程 = 2;
					World.势力战正分数 = 0;
					World.势力战邪分数 = 0;
					World.conn.发送("势力战进程|" + World.势力战进程);
					num6 = 0;
					num2 = 8;
				}
				kssjint = num6;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				num2 = 5;
				try
				{
					num2 = 10;
					int num7;
					num7 = 10;
					bool flag2;
					flag2 = true;
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_00af:
						num2 = 2;
						num7 = 2;
						bool flag3;
						flag3 = true;
						bool flag5;
						flag5 = true;
						while (true)
						{
							IL_00be:
							if (enumerator.MoveNext())
							{
								players2 = enumerator.Current;
								num2 = 5;
								num7 = 5;
								while (true)
								{
									switch ((players2.Player_FLD_Map == 801) ? 4 : 11)
									{
										case 9:
											break;
										default:
											goto IL_00af;
										case 2:
											goto IL_00be;
										case 4:
											players2.发送势力战快开始消息(kssjint);
											players2.发送势力战开始倒计时(kssjint);
											num2 = 8;
											num7 = 8;
											goto IL_00af;
										case 11:
											if (players2.Player_Job_leve < 2)
											{
												goto IL_00af;
											}
											num2 = 7;
											num7 = 7;
											goto case 7;
										case 7:
											num2 = 6;
											num7 = 6;
											goto case 6;
										case 6:
											if (players2.Player_FLD_Map == 801)
											{
												goto IL_00af;
											}
											num2 = 0;
											num7 = 0;
											goto case 0;
										case 0:
											players2.发送势力战系统封包(1, 1, 2);
											players2.Packet_Start_Time_War_Class_All2();// lời mới tlc doi goc map
											num2 = 3;
											num7 = 3;
											goto IL_00af;
										case 5:
											continue;
										case 1:
											goto IL_01da;
									}
									break;
								}
								break;
							}
							num2 = 1;
							num7 = 1;
							goto IL_01da;
							IL_01da:
							num2 = 9;
							num7 = 9;
							break;
						}
						break;
					}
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
				num2 = 2;
				if (kssjint <= 0)
				{
					num2 = 1;
					num3 = 0;
					num4 = 0;
					num5 = 0;
					flag = true;
					enumerator2 = World.allConnectedChars.Values.GetEnumerator();
					num2 = 7;
					try
					{
						num2 = 5;
						while (true)
						{
							num2 = 13;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							players = enumerator2.Current;
							num2 = 4;
							switch (num3)
							{
								default:
									num2 = 1;
									num2 = 10;
									break;
								case 0:
									num4 = 0;
									num5 = 140;
									num2 = 3;
									break;
								case 1:
									num4 = -140;
									num5 = 0;
									num2 = 12;
									break;
								case 2:
									num4 = 140;
									num5 = 0;
									num2 = 2;
									break;
								case 3:
									num4 = 0;
									num5 = -140;
									num2 = 11;
									break;
							}
							num2 = 8;
							if (players.Player_FLD_Map == 801)
							{
								num2 = 6;
								players.切换PK模式(2);
								flag = false;
								num2 = 7;
							}
							num3++;
							num2 = 16;
							if (num3 >= 4)
							{
								num2 = 14;
								num3 = 0;
								num2 = 0;
							}
						}
						num2 = 9;
						num2 = 15;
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
									if (enumerator2 != null)
									{
										num2 = 2;
										continue;
									}
									break;
								case 2:
									enumerator2.Dispose();
									num2 = 1;
									continue;
							}
							break;
						}
					}
					num2 = 6;
					if (flag)
					{
						num2 = 0;
						Dispose();
						num2 = 4;
					}
					else
					{
						时间1.Enabled = false;
						时间1.Close();
						时间1.Dispose();
						World.势力战进程 = 3;
						World.conn.发送("势力战进程|" + World.势力战进程);
						eval_g = DateTime.Now.AddMinutes(/*World.势力战时长*/4.0);//20.0 thoi gian dien ra giao tranh tlc bao nhiu phut
						时间2 = new System.Timers.Timer(3000.0);
						时间2.Elapsed += 时间结束事件2;
						时间2.Enabled = true;
						时间2.AutoReset = true;
						num2 = 3;
					}
				}
				num2 = 9;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "势力战 时间结束事件1 出错：" + ex);
			}
		}

		public void 时间结束事件1111(object sender, ElapsedEventArgs e)
		{
			try
			{
				int totalSeconds = (int)kssj.Subtract(DateTime.Now).TotalSeconds;
				if (totalSeconds <= 0)
				{
					World.势力战进程 = 2;
					World.势力战正分数 = 0;
					World.势力战邪分数 = 0;
					World.conn.发送("势力战进程|" + World.势力战进程);
					totalSeconds = 0;
				}
				this.eval_h = totalSeconds;
				foreach (Players players in World.allConnectedChars.Values)
				{
					if (players.Player_FLD_Map == 801)
					{
						players.发送势力战快开始消息(this.eval_h); 
						players.切换PK模式(2);
					}
					else if ((players.Player_Job_leve >= 2 && players.Player_FLD_Map != 801)/* && World.势力战是否开启 == 1 /*&& (DateTime.Now.Minute >= World.势力战开启分)*/)
					{
						players.GUI_DI_THE_LUC_CHIEN_NHANH_CHONG_BAT_DAU_TIN_TUC(this.eval_h);// lời mới tlc doi goc map
						players.Packet_Start_Time_War_Class_All2();
						//players.发送势力战系统封包(1, 1, 2); // lời mới tlc gua mang hinh
						//players.发送势力战快开始消息(this.eval_h);
						//players.发送势力战开始倒计时(this.eval_h);
					}
				}
				if (this.eval_h <= 0)
				{
					时间1.Enabled = false;
					时间1.Close();
					时间1.Dispose();
					World.势力战进程 = 3;
					World.conn.发送("势力战进程|" + World.势力战进程);
					eval_g = DateTime.Now.AddMinutes(/*World.势力战时长*/4.0);//20.0 thoi gian dien ra giao tranh tlc bao nhiu phut
					时间2 = new System.Timers.Timer(5000.0);
					时间2.Elapsed += 时间结束事件2;
					时间2.Enabled = true;
					时间2.AutoReset = true;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "势力战 时间结束事件1 出错：" + ex);
			}
		}

		public void 时间结束事件2(object sender, ElapsedEventArgs e)
		{
			try
			{
				int totalSeconds = (int)this.eval_g.Subtract(DateTime.Now).TotalSeconds;
				World.势力战时间 = totalSeconds;
				foreach (Players players in World.allConnectedChars.Values)
				{
					if (players.Player_FLD_Map == 801)
					{
						players.发送势力战消息2();
						players.发送势力战消息();
					}
				}
				if (totalSeconds <= 0)
				{
					时间2.Enabled = false;
					时间2.Close();
					时间2.Dispose();
					World.势力战进程 = 4;
					World.conn.发送("势力战进程|" + World.势力战进程);
					时间3 = new System.Timers.Timer(10000.0);
					时间3.Elapsed += 时间结束事件3;
					时间3.Enabled = true;
					时间3.AutoReset = false;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "势力战 时间结束事件2 出错：" + ex);
			}
		}

		public void 时间结束事件3(object sender, ElapsedEventArgs e) // TLC KET THU TONG KET PHE THANG CUOC
		{
			try
			{
				int num2;
				num2 = 0;
				string text;
				text = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				Players players2;
				players2 = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				IEnumerator<Players> enumerator2;
				enumerator2 = null;
				Players players3;
				players3 = null;
				EventTopClass eventTopClass;
				eventTopClass = null;
				int num5;
				num5 = 0;
				Players players4;
				players4 = null;
				Dictionary<string, EventTopClass>.ValueCollection.Enumerator enumerator3;
				enumerator3 = World.EventTop.Values.GetEnumerator();
				num2 = 0;
				int num6;
				num6 = 0;
				while (true)
				{
					try
					{
						num2 = 1;
						while (true)
						{
							num2 = 2;
							if (!enumerator3.MoveNext())
							{
								break;
							}
							eventTopClass = enumerator3.Current;
							num2 = 0;
							try
							{
								string 人物名;
								人物名 = eventTopClass.人物名;
								DataTable dBToDataTable;
								dBToDataTable = DBA.GetDBToDataTable("SELECT 人物名 from [EventTop] where 人物名 ='" + 人物名 + "'");
								num2 = 4;
								if (dBToDataTable != null)
								{
									num2 = 6;
									num2 = 1;
									if (dBToDataTable.Rows.Count > 0)
									{
										num2 = 3;
										DBA.ExeSqlCommand(string.Format("UPDATE EventTop SET 帮派='{1}',等级={2},杀人数=杀人数+{3},死亡数=死亡数+{4} WHERE 人物名='{0}'", 人物名, eventTopClass.帮派, eventTopClass.等级, eventTopClass.杀人数, eventTopClass.死亡数));
										num2 = 5;
										goto IL_0171;
									}
								}
								DBA.ExeSqlCommand($"INSERT INTO EventTop (人物名,帮派,势力,等级,杀人数,死亡数)values('{人物名}','{eventTopClass.帮派}','{eventTopClass.势力}',{eventTopClass.等级},{eventTopClass.杀人数},{eventTopClass.死亡数})");
								num2 = 0;
								goto IL_0171;
								IL_0171:
								dBToDataTable.Dispose();
								players4 = World.FindPlayerByName(人物名);
								num5 = 1;
								num2 = 2;
								if (players4 != null)
								{
									num2 = 7;
									num5 = players4.Player_Zx;
									num2 = 9;
								}
								RxjhClass.DU_LIEU_DANH_DU_CA_NHAN(1, 人物名, eventTopClass.职业, eventTopClass.等级, num5, eventTopClass.帮派, string.Empty, eventTopClass.杀人数);
								num2 = 8;
							}
							catch (Exception ex)
							{
								Form1.WriteLine(1, "Chiến tranh quyền lực  DU_LIEU_DANH_DU_CA_NHAN() LỖI：" + ex);
								//Form1.WriteLine(100, "Chiến tranh quyền lực  DU_LIEU_DANH_DU_CA_NHAN()   出错：" + ex);
							}
						}
						num2 = 3;
						num2 = 4;
					}
					finally
					{
						((IDisposable)enumerator3).Dispose();
					}
					World.EventTop.Clear();
					num2 = 9;
					num6 = 9;
					while (true)
					{
						switch ((World.势力战正分数 > World.势力战邪分数) ? 5 : 3)
						{
						case 4:
							return;
						default:
							enumerator3 = World.EventTop.Values.GetEnumerator();
							num2 = 0;
							num6 = 0;
							break;
						case 3:
							if (World.势力战正分数 == World.势力战邪分数)
							{
								num2 = 7;
								num6 = 7;
								goto case 7;
							}
							EventTop_Winer = 2;
							THE_LUC_CHINH_TA_TLC = "魔族"; // ta phai
							World.发送公告("kêìt thuìc Thêì Lýòc Chiêìn [TaÌ Phaìi] Chiêìn thãìng");
							num2 = 11;
							num6 = 11;
							goto case 2;
						case 5:
							EventTop_Winer = 1;
							THE_LUC_CHINH_TA_TLC = "仙族"; // chinh phai
							World.发送公告("kêìt thuìc Thêì Lýòc Chiêìn [Chiình Phaìi] Chiêìn thãìng");
							num2 = 2;
							num6 = 2;
							goto case 2;
						case 7:
							EventTop_Winer = 3;
							THE_LUC_CHINH_TA_TLC = string.Empty;
							World.发送公告("Thêì Lýòc Chiêìn kêìt thuìc [Chiình/TaÌ] hoÌa nhau");
							num2 = 6;
							num6 = 6;
							goto case 2;
						case 2:
						case 6:
						case 11:
							num2 = 10;
							num6 = 10;
							goto case 10;
						case 10:
							try
							{
								IEnumerator<Players> enumerator4;
								enumerator4 = World.allConnectedChars.Values.GetEnumerator();
								num2 = 0;
								try
								{
									num2 = 17;
									int num7;
									num7 = 17;
									while (true)
									{
										bool flag4;
										flag4 = true;
										while (true)
										{
											IL_037d:
											num2 = 16;
											num7 = 16;
											bool flag2;
											flag2 = true;
											bool flag5;
											flag5 = true;
											while (true)
											{
												IL_038e:
												if (enumerator4.MoveNext())
												{
													players2 = enumerator4.Current;
													num2 = 9;
													num7 = 9;
													while (players2.Player_FLD_Map == 801)
													{
														num2 = 10;
														num7 = 10;
														//bool flag3;
														//flag3 = true;
														//bool flag6;
														//flag6 = true;
														while (true)
														{
															IL_03c6:
															players2.发送势力战结束消息(EventTop_Winer);
															num2 = 2;
															num7 = 2;
															while (true)
															{
																switch ((players2.PHE_CHIEN_TRANH_QUYEN_LUC == THE_LUC_CHINH_TA_TLC) ? 19 : 14)
																{
																case 11:
																	break;
																default:
																	goto IL_037d;
																case 16:
																	goto IL_038e;
																case 10:
																	goto IL_03c6;
																case 14:
																	if (players2.DIEM_GIET_NGUOI_TRONG_TLC == 0)
																	{
																		goto IL_037d;
																	}
																	num2 = 8;
																	num7 = 8;
																	goto case 8;
																case 8:
																	num3 = players2.得到包裹空位(players2);
																	num2 = 3;
																	num7 = 3;
																	goto case 3;
																case 3:
																	if (num3 != -1)
																	{
																		num2 = 13;
																		num7 = 13;
																		goto case 13;
																	}
																	players2.GameMessage("Ba Lô đã hết hạn!");
																	num2 = 18;
																	num7 = 18;
																	goto IL_037d;
																case 13:
																	players2.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1008000389), num3, Buffer.GetBytes(1), new byte[56]);
																	players2.GameMessage("Nhận được Buff [Rise of Fighting Spirit] [30 phút kinh nghiệm 150%]。");
																	num2 = 6;
																	num7 = 6;
																	goto IL_037d;
																case 19:
																	num2 = 5;
																	num7 = 5;
																	goto case 5;
																case 5:
																	if (players2.DIEM_GIET_NGUOI_TRONG_TLC == 0)
																	{
																		goto IL_037d;
																	}
																	num2 = 12;
																	num7 = 12;
																	goto case 12;
																case 12:
																	players2.赠送系统(4);
																	num4 = players2.得到包裹空位(players2);
																	num2 = 7;
																	num7 = 7;
																	goto case 7;
																case 7:
																	if (num4 != -1)
																	{
																		num2 = 1;
																		num7 = 1;
																		goto case 1;
																	}
																	players2.GameMessage("Ba Lô hết hạn!");
																	num2 = 4;
																	num7 = 4;
																	goto IL_037d;
																case 1:
																	players2.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1008000388), num4, Buffer.GetBytes(1), new byte[56]);
																	players2.GameMessage("Nhận được Buff [Rise of Fighting Spirit] [30 phút kinh nghiệm 150%]。");
																	num2 = 15;
																	num7 = 15;
																	goto IL_037d;
																case 2:
																	continue;
																case 9:
																	goto IL_05e0;
																case 0:
																	goto IL_0600;
																}
																break;
															}
															break;
														}
														goto end_IL_0366;
														IL_05e0:;
													}
													break;
												}
												num2 = 0;
												num7 = 0;
												goto IL_0600;
												IL_0600:
												num2 = 11;
												num7 = 11;
												goto end_IL_0366;
											}
											break;
										}
									}
									end_IL_0366:;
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
											enumerator4.Dispose();
											num2 = 2;
											continue;
										default:
											if (enumerator4 != null)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
								}
								text = string.Empty;
								enumerator = World.allConnectedChars.Values.GetEnumerator();
								num2 = 3;
								try
								{
									num2 = 8;
									while (true)
									{
										num2 = 9;
										if (enumerator.MoveNext())
										{
											players = enumerator.Current;
											num2 = 6;
											if (players.Player_FLD_Map != 801)
											{
												continue;
											}
											num2 = 7;
											num2 = 5;
											if (players.PHE_CHIEN_TRANH_QUYEN_LUC == THE_LUC_CHINH_TA_TLC)
											{
												num2 = 4;
												num2 = 1;
												if (players.DIEM_GIET_NGUOI_TRONG_TLC != 0)
												{
													num2 = 3;
													players.AddItemOptions(World.势力战随机奖励盒子ID, players.得到包裹空位(players), 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
													text = players.UserName;
													num2 = 10;
													break;
												}
											}
											continue;
										}
										num2 = 0;
										break;
									}
									num2 = 2;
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
								num2 = 2;
								if (text.Length != 0)
								{
									num2 = 4;
									World.全局提示("GameMessage", 7, "Xin chúc mừng [" + text + "] có được phần thưởng Thế Lực Chiến！");
									num2 = 1;
								}
								num2 = 5;
							}
							catch (Exception ex3)
							{
								Form1.WriteLine(1, "势力战 Phần thưởng hộp ngẫu nhiên 出错：" + ex3);
								//Form1.WriteLine(100, "势力战 奖励随机盒子   出错：" + ex3);
							}
							num2 = 8;
							num6 = 8;
							goto case 8;
						case 8:
							try
							{
								THUONG_TOP_3_NGUOI_DUNG_DAU_TLC();
							}
							catch (Exception ex2)
							{
								Form1.WriteLine(1, "势力战 THUONG_TOP_3_NGUOI_DUNG_DAU_TLC() 出错：" + ex2);
								//Form1.WriteLine(100, "势力战 THUONG_TOP_3_NGUOI_DUNG_DAU_TLC()   出错：" + ex2);
							}
							World.势力战进程 = 5;
							enumerator2 = World.allConnectedChars.Values.GetEnumerator();
							num2 = 1;
							num6 = 1;
							goto case 1;
						case 1:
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
									players3 = enumerator2.Current;
									num2 = 4;
									if (players3.Player_FLD_Map == 801)
									{
										num2 = 2;
										players3.GameMessage("Chiến thắng [" + THE_LUC_CHINH_TA_TLC + "] 30 Phút, để tiêu diệt các siêu trù");
										num2 = 5;
									}
								}
								num2 = 0;
								num2 = 3;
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
										if (enumerator2 != null)
										{
											num2 = 1;
											continue;
										}
										break;
									case 1:
										enumerator2.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							World.conn.发送("势力战进程|" + World.势力战进程);
							//World.EventTop.Clear();
							World.势力战进程 = 5;
							eval_g = DateTime.Now.AddMinutes(30.0); // 30 phut ket thuc danh boss tlc
							时间3.Enabled = false;
							时间3.Close();
							时间3.Dispose();
							Time_War_Add_Boss = new System.Timers.Timer(6000.0);
							Time_War_Add_Boss.Elapsed += 时间结束事件4;
							Time_War_Add_Boss.Enabled = true;
							Time_War_Add_Boss.AutoReset = true;
							时间5 = new System.Timers.Timer(1000.0);
							时间5.Elapsed += 时间结束事件5;
							时间5.Enabled = true;
							时间5.AutoReset = true;
							num2 = 4;
							num6 = 4;
							return;
						case 9:
							continue;
						case 0:
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex4)
			{
				Form1.WriteLine(1, "势力战 时间结束事件3 出错：" + ex4);
			}
		}

		public void THUONG_TOP_3_NGUOI_DUNG_DAU_TLC()
		{
			Players players;
			players = null;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("Select * from [EventTop] Order By 杀人数 Desc");
			if (dBToDataTable == null)
			{
				return;
			}
			if (dBToDataTable.Rows.Count > 0)
			{
				for (num2 = 0; num2 < dBToDataTable.Rows.Count; num2++)
				{
					players = World.FindPlayerByName(dBToDataTable.Rows[num2]["人物名"].ToString());
					if (players != null)
					{
						switch (num2)
						{
						case 0:
							players.查百宝阁元宝数();
							players.检察元宝数据(World.第一名奖励元宝, 1);
							RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "势力战第一名奖励", 1, World.第一名奖励元宝);
							players.保存元宝数据();
							break;
						case 1:
							players.查百宝阁元宝数();
							players.检察元宝数据(World.第一名奖励元宝 - 100 * num2, 1);
							RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "第二名奖励元宝", 1, World.第一名奖励元宝 - 100 * num2);
							players.保存元宝数据();
							break;
						case 2:
							players.查百宝阁元宝数();
							players.检察元宝数据(World.第一名奖励元宝 - 100 * num2, 1);
							RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "第三名奖励元宝", 1, World.第一名奖励元宝 - 100 * num2);
							players.保存元宝数据();
							break;
						case 3:
							players.查百宝阁元宝数();
							players.检察元宝数据(World.第一名奖励元宝 - 100 * num2, 1);
							RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "第四名奖励元宝", 1, World.第一名奖励元宝 - 100 * num2);
							players.保存元宝数据();
							break;
						case 4:
							players.查百宝阁元宝数();
							players.检察元宝数据(World.第一名奖励元宝 - 100 * num2, 1);
							RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "第五名奖励元宝", 1, World.第一名奖励元宝 - 100 * num2);
							players.保存元宝数据();
							break;
						}
					}
				}
			}
			dBToDataTable.Dispose();
		}

		public void 时间结束事件4(object sender, ElapsedEventArgs e)
		{
			try
			{
				int totalSeconds = (int)this.eval_g.Subtract(DateTime.Now).TotalSeconds;
				World.势力战时间 = totalSeconds;
				foreach (Players players in World.allConnectedChars.Values)
				{
					if (players.Player_FLD_Map == 801)
					{
						players.发送势力战消息();

                        if (players.PHE_CHIEN_TRANH_QUYEN_LUC != THE_LUC_CHINH_TA_TLC) // ok tlc cu
						{
							players.PHE_CHIEN_TRANH_QUYEN_LUC = string.Empty;
							players.DIEM_GIET_NGUOI_TRONG_TLC = 0;
							players.DIEM_BI_GIET_TRONG_TLC = 0;
							players.Move(420f, 1550f, 15f, 101); // NGƯỜI THUA CUỘC ĐÂY RA HBP
						}
      //             //if (players.Player_Zx != this.EventTop_Winer && this.EventTop_Winer != 3) // tlc v17
                    //{
						//	players.GameMessage("111111111222222222222222");
						//	players.Move(420f, 1550f, 15f, 101); // NGƯỜI THUA CUỘC ĐÂY RA HBP
						//}
                    }
				}
				if (totalSeconds <= 0) // ket thuc 30 phut danh boss
				{
					this.Time_War_Add_Boss.Enabled = false;
					this.Time_War_Add_Boss.Close();
					this.Time_War_Add_Boss.Dispose();
					World.势力战进程 = 6;
					foreach (Players players2 in World.allConnectedChars.Values)
					{
						if (players2.Player_FLD_Map == 801)
						{
							players2.Move(420f, 1550f, 15f, 101);
						}
					}
					this.Dispose();
				}
				World.conn.发送("势力战进程|" + World.势力战进程);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "势力战 时间结束事件4 出错：" + ex);
			}
		}

		public void 时间结束事件5(object sender, ElapsedEventArgs e)
		{
			try
			{
				时间5.Enabled = false;
				时间5.Close();
				时间5.Dispose();

       //         foreach (Players players3 in World.allConnectedChars.Values)
       //         {
       //             if (players3.Player_FLD_Map == 801)
       //             {
       //                 if (players3.Player_Zx != this.EventTop_Winer || this.EventTop_Winer == 3)
       //                 {
							//players3.GameMessage("2222222222222222222222222");
							////players3.Move(0, 0, 15f, 801);// NGƯỜI THANG CUỘC ĐI CHUYỂN RA VỊ TRI BOSS
       //                 }
       //             }
       //         }
                Thread.Sleep(3000);
				World.AddNpc(15136, 0f, 0f, 801);
				Thread.Sleep(1000);
				World.AddNpc(15137, 10f, 0f, 801);
				Thread.Sleep(3000);
				World.AddNpc(15136, 0f, 0f, 801);
				Thread.Sleep(1000);
				World.AddNpc(15137, 10f, 0f, 801);
				Thread.Sleep(1000);
				World.AddNpc(15983, -10f, 0f, 801);
				Thread.Sleep(1000);
				World.AddNpc(15412, 15f, -5f, 801);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "势力战 时间结束事件5 出错：" + ex);
			}
		}

		public void Dispose()
		{
			DBA.ExeSqlCommand("DELETE  FROM  仙魔大战");
			try
			{
				Players players;
				players = null;
                foreach (Players players2 in World.allConnectedChars.Values)
                {
                    players2.是否拒绝势力战 = 0;
                }

                IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				int num2;
				num2 = 10;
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
						players = enumerator.Current;
						num2 = 5;
						if (players.Player_FLD_Map == 801)
						{
							num2 = 4;
							players.PHE_CHIEN_TRANH_QUYEN_LUC = string.Empty;
							players.DIEM_GIET_NGUOI_TRONG_TLC = 0;
							players.DIEM_BI_GIET_TRONG_TLC = 0;
							players.Move(-5f, -50f, 15f, 1201);
							num2 = 0;
						}
					}
					num2 = 6;
					num2 = 3;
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
							enumerator.Dispose();
							num2 = 2;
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
				World.势力战进程 = 0;
				World.势力战时间 = 0;
				World.势力战正分数 = 0;
				World.势力战邪分数 = 0;
				World.势力战正人数 = 0;
				World.势力战邪人数 = 0;
				World.CHINH_PHAI_DANG_KY_TLC_TRUOC = 0;
				num2 = 4;
				if (World.势力战掉线玩家.Count > 0)
				{
					num2 = 22;
					World.势力战掉线玩家.Clear();
					num2 = 17;
				}
				num2 = 21;
				if (时间1 != null)
				{
					num2 = 15;
					时间1.Enabled = false;
					时间1.Close();
					时间1.Dispose();
					时间1 = null;
					num2 = 7;
				}
				num2 = 8;
				if (时间2 != null)
				{
					num2 = 20;
					时间2.Enabled = false;
					时间2.Close();
					时间2.Dispose();
					时间2 = null;
					num2 = 16;
				}
				num2 = 1;
				if (时间3 != null)
				{
					num2 = 13;
					时间3.Enabled = false;
					时间3.Close();
					时间3.Dispose();
					时间3 = null;
					num2 = 3;
				}
				num2 = 12;
				if (Time_War_Add_Boss != null)
				{
					num2 = 0;
					Time_War_Add_Boss.Enabled = false;
					Time_War_Add_Boss.Close();
					Time_War_Add_Boss.Dispose();
					Time_War_Add_Boss = null;
					num2 = 9;
				}
				num2 = 6;
				if (时间5 != null)
				{
					num2 = 2;
					时间5.Enabled = false;
					时间5.Close();
					时间5.Dispose();
					时间5 = null;
					num2 = 11;
				}
				num2 = 5;
				//if (World.eventClass_0 != null)
				//{
					num2 = 14;
					World.eventClass_0 = null;
				World.DelNpc(801, 15136);
				World.DelNpc(801, 15137);
				World.DelNpc(801, 15983);
				World.DelNpc(801, 15412);
				num2 = 19;
				//}
				num2 = 18;
			}
			catch
			{
			}
			finally
			{
				World.conn.发送("势力战进程|" + World.势力战进程);
				World.conn.发送("势力战人数|" + World.势力战正人数 + "|" + World.势力战邪人数);
				World.势力战进程 = 0;
				World.势力战时间 = 0;
				World.势力战正分数 = 0;
				World.势力战邪分数 = 0;
				World.势力战正人数 = 0;
				World.势力战邪人数 = 0;
				World.CHINH_PHAI_DANG_KY_TLC_TRUOC = 0;
				if (World.势力战掉线玩家.Count > 0)
				{
					World.势力战掉线玩家.Clear();
				}
				if (时间1 != null)
				{
					时间1.Enabled = false;
					时间1.Close();
					时间1.Dispose();
					时间1 = null;
				}
				if (时间2 != null)
				{
					时间2.Enabled = false;
					时间2.Close();
					时间2.Dispose();
					时间2 = null;
				}
				if (时间3 != null)
				{
					时间3.Enabled = false;
					时间3.Close();
					时间3.Dispose();
					时间3 = null;
				}
				if (Time_War_Add_Boss != null)
				{
					Time_War_Add_Boss.Enabled = false;
					Time_War_Add_Boss.Close();
					Time_War_Add_Boss.Dispose();
					Time_War_Add_Boss = null;
				}
				if (时间5 != null)
				{
					时间5.Enabled = false;
					时间5.Close();
					时间5.Dispose();
					时间5 = null;
				}
				//if (World.eventClass_0 != null)
				//{
					World.eventClass_0 = null;
				World.DelNpc(801, 15136);
				World.DelNpc(801, 15137);
				World.DelNpc(801, 15983);
				World.DelNpc(801, 15412);
				//}
			}
		}
	}
}
