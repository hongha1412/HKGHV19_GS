using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Timers;

namespace RxjhServer
{
	public class 帮派战_门战
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class Class0
		{
			public static readonly Class0 class0_0 = new Class0();

			public static Func<KeyValuePair<string, int>, int> func_0;

			internal int method_0(KeyValuePair<string, int> keyValuePair_0)
			{
				return keyValuePair_0.Value;
			}
		}

		private object AsyncLock;

		private Dictionary<string, int> 比分表;

		private System.Timers.Timer timer_0;

		private System.Timers.Timer timer_1;

		private System.Timers.Timer timer_2;

		private System.Timers.Timer timer_3;

		private DateTime dateTime_0;

		private DateTime dateTime_1;

		private DateTime dateTime_2;

		public 帮派战_门战()
		{
			int num;
			num = 5;
			AsyncLock = new object();
			比分表 = new Dictionary<string, int>();
			try
			{
				World.新门战进程 = 1;
				World.帮战list = new Dictionary<int, 帮战Class>();
				dateTime_0 = DateTime.Now.AddMinutes(10.0);
				timer_0 = new System.Timers.Timer(60000.0);
				timer_0.Elapsed += 门主申请记时器结束事件;
				timer_0.Enabled = true;
				timer_0.AutoReset = true;
				foreach (Players value in World.allConnectedChars.Values)
				{
					value.滚动公告(4500);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血帮战 准备记时器结束事件 出错：" + ex);
			}
		}

		public void 门主申请记时器结束事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 14;
			try
			{
				int num2;
				num2 = 0;
				帮战Class 帮战Class;
				帮战Class = null;
				Lock @lock;
				@lock = null;
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				int num3;
				num3 = (int)dateTime_0.Subtract(DateTime.Now).TotalSeconds;
				IEnumerator<Players> enumerator2;
				enumerator2 = World.allConnectedChars.Values.GetEnumerator();
				num2 = 1;
				try
				{
					num2 = 0;
					while (true)
					{
						num2 = 1;
						if (!enumerator2.MoveNext())
						{
							break;
						}
						Players current;
						current = enumerator2.Current;
						current.GameMessage("Để lại ứng dụng chiến tranh cửa vẫn còn " + (num3 + 59) / 60 + "phút. Hãy giúp chúa triệu tập các thành viên băng đảng từ [Wei Dabao] chuyển [Báo bạc ] -> [Shangguanqing ] để ứng tuyển ", 6, "Nhưng mẹo nhỏ co ich");
						num2 = 4;
					}
					num2 = 2;
					num2 = 3;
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
							if (enumerator2 != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							enumerator2.Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 0;
				if (num3 <= 0)
				{
					num2 = 3;
					timer_0.Enabled = false;
					timer_0.Close();
					timer_0.Dispose();
					enumerator = World.帮战list.Values.GetEnumerator();
					num2 = 4;
					try
					{
						num2 = 0;
						while (true)
						{
							num2 = 1;
							if (!enumerator.MoveNext())
							{
								break;
							}
							帮战Class = enumerator.Current;
							@lock = new Lock(帮战Class.申请人物列表, "帮战申请人物列表");
							num2 = 4;
							try
							{
								using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator3 = 帮战Class.申请人物列表.Values.GetEnumerator())
								{
									num2 = 0;
									while (true)
									{
										num2 = 1;
										if (!enumerator3.MoveNext())
										{
											break;
										}
										Players current2;
										current2 = enumerator3.Current;
										current2.THONG_BA0_HE_THONG_Gg("Traòn Chiêìn cýÒa ðýõòc kêìt hôòp thaÌnh công, trâòn chiêìn seÞ bãìt ðâÌy sau 10 giây!");
										num2 = 4;
									}
									num2 = 2;
									num2 = 3;
								}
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
										if (@lock != null)
										{
											num2 = 2;
											continue;
										}
										break;
									case 2:
										((IDisposable)@lock).Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
						}
						num2 = 2;
						num2 = 3;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					dateTime_1 = DateTime.Now.AddSeconds(10.0);
					timer_1 = new System.Timers.Timer(5000.0);
					timer_1.Elapsed += 准备记时器结束事件;
					timer_1.Enabled = true;
					timer_1.AutoReset = true;
					num2 = 5;
				}
				num2 = 2;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帮战 申请记时器结束事件 出错：" + ex);
			}
		}

		public void 准备记时器结束事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 11;
			try
			{
				int num2;
				num2 = 0;
				Players players;
				players = null;
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator2;
				enumerator2 = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator3;
				enumerator3 = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				帮战Class 帮战Class;
				帮战Class = null;
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator4;
				enumerator4 = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				Players players2;
				players2 = null;
				Lock @lock;
				@lock = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator5;
				enumerator5 = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				Lock lock2;
				lock2 = null;
				帮战Class 帮战Class2;
				帮战Class2 = null;
				TimeSpan timeSpan;
				timeSpan = dateTime_1.Subtract(DateTime.Now);
				num2 = 4;
				if ((int)timeSpan.TotalSeconds <= 0)
				{
					num2 = 9;
					enumerator3 = World.帮战list.Values.GetEnumerator();
					num2 = 8;
					try
					{
						num2 = 2;
						while (true)
						{
							num2 = 4;
							if (!enumerator3.MoveNext())
							{
								break;
							}
							帮战Class = enumerator3.Current;
							enumerator4 = 帮战Class.申请人物列表.Values.GetEnumerator();
							num2 = 3;
							try
							{
								num2 = 1;
								while (true)
								{
									num2 = 16;
									if (!enumerator4.MoveNext())
									{
										break;
									}
									players2 = enumerator4.Current;
									num2 = 12;
									if (players2.Player_Level >= 100)
									{
										num2 = 11;
										num2 = 7;
										if (players2.Player_FLD_Map == 1201)
										{
											num2 = 0;
											num2 = 13;
											if (players2.人物_HP > 0)
											{
												num2 = 15;
												num2 = 14;
												if (!players2.Player死亡)
												{
													num2 = 8;
													num2 = 9;
													if (!players2.退出中)
													{
														continue;
													}
													num2 = 4;
												}
											}
										}
									}
									Form1.WriteLine(88, "帮派[" + 帮战Class.申请帮派名称 + "]成员[" + players2.UserName + "]不符合参加门战条件|等级:" + players2.Player_Level + "|地图:" + players2.Player_FLD_Map + "|生命:" + players2.人物_HP + "|退出:" + players2.退出中 + "|进店:" + players2.进店中 + "|死亡:" + players2.Player死亡);
									帮战Class.申请人物列表.Remove(players2.UserSessionID);
									num2 = 2;
									if (帮战Class.申请人物列表.Count >= 5)
									{
										continue;
									}
									num2 = 10;
									Form1.WriteLine(88, "帮派[" + 帮战Class.申请帮派名称 + "]参战人数小于5人被取消参战资格。");
									@lock = new Lock(World.帮战list, "帮战list");
									num2 = 5;
									try
									{
										World.帮战list.Remove(帮战Class.申请帮派ID);
										num2 = 5;
										if (World.帮战Namelist != null)
										{
											num2 = 4;
											num2 = 1;
											if (World.帮战Namelist.Count > 0)
											{
												num2 = 6;
												num2 = 7;
												if (World.帮战Namelist.ContainsKey(帮战Class.申请帮派ID))
												{
													num2 = 2;
													World.帮战Namelist.Remove(帮战Class.申请帮派ID);
													num2 = 0;
												}
											}
										}
										num2 = 3;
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
												if (@lock != null)
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												((IDisposable)@lock).Dispose();
												num2 = 0;
												continue;
											}
											break;
										}
									}
								}
								num2 = 6;
								num2 = 3;
							}
							finally
							{
								((IDisposable)enumerator4).Dispose();
							}
						}
						num2 = 0;
						num2 = 1;
					}
					finally
					{
						((IDisposable)enumerator3).Dispose();
					}
					num2 = 6;
					if (World.帮战list.Count < 2)
					{
						num2 = 5;
						Form1.WriteLine(88, "参加帮战门派数小于2个门派,帮战取消。");
						enumerator2 = World.帮战list.Values.GetEnumerator();
						num2 = 11;
						try
						{
							num2 = 1;
							while (true)
							{
								num2 = 0;
								if (!enumerator2.MoveNext())
								{
									break;
								}
								帮战Class current;
								current = enumerator2.Current;
								enumerator = current.申请人物列表.Values.GetEnumerator();
								num2 = 4;
								try
								{
									num2 = 4;
									while (true)
									{
										num2 = 2;
										if (!enumerator.MoveNext())
										{
											break;
										}
										players = enumerator.Current;
										players.安全模式 = 0;
										num2 = 6;
										if (players.帮派人物等级 == 6)
										{
											num2 = 5;
											players.GameMessage("Vì không có băng nhóm phù hợp không thể chiến đấu, hệ thống sẽ trả về " + World.申请门战需要元宝 + "Thỏi 。", 6, "帮战提示");
											players.查百宝阁元宝数();
											players.检察元宝数据(World.申请门战需要元宝, 1);
											players.保存元宝数据();
											Form1.WriteLine(88, "返回帮派帮主[" + players.UserName + "]" + World.申请门战需要元宝 + "元宝");
											num2 = 3;
										}
										else
										{
											players.GameMessage("Không thể tiến hành trận đánh cửa vì không có băng nhóm phù hợp 。", 6, "Nhưng mẹo nhỏ co ich");
											num2 = 1;
										}
									}
									num2 = 7;
									num2 = 0;
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
							}
							num2 = 3;
							num2 = 2;
						}
						finally
						{
							((IDisposable)enumerator2).Dispose();
						}
						World.胜利帮派ID = 0;
						num2 = 3;
						if (World.帮战Namelist != null)
						{
							num2 = 0;
							num2 = 12;
							if (World.帮战Namelist.Count > 0)
							{
								num2 = 10;
								World.帮战Namelist.Clear();
								num2 = 13;
							}
						}
						Dispose();
						num2 = 1;
					}
					else
					{
						World.新门战进程 = 2;
						World.是否开启门战系统 = 0;
						timer_1.Enabled = false;
						timer_1.Close();
						timer_1.Dispose();
						dateTime_2 = DateTime.Now.AddMinutes(30.0);
						timer_2 = new System.Timers.Timer(60000.0);
						timer_2.Elapsed += 开始对战记时器结束事件;
						timer_2.Enabled = true;
						timer_2.AutoReset = true;
						num3 = 0;
						num4 = 0;
						num5 = 0;
						enumerator5 = World.帮战list.Values.GetEnumerator();
						num2 = 2;
						try
						{
							num2 = 4;
							while (true)
							{
								num2 = 10;
								if (!enumerator5.MoveNext())
								{
									break;
								}
								帮战Class2 = enumerator5.Current;
								num2 = 0;
								switch (num3)
								{
								default:
									num2 = 12;
									num2 = 1;
									break;
								case 0:
									num4 = 0;
									num5 = 300;
									num2 = 11;
									break;
								case 1:
									num4 = -300;
									num5 = 0;
									num2 = 8;
									break;
								case 2:
									num4 = 300;
									num5 = 0;
									num2 = 7;
									break;
								case 3:
									num4 = 0;
									num5 = -300;
									num2 = 3;
									break;
								}
								lock2 = new Lock(帮战Class2.申请人物列表, "帮战申请人物列表");
								num2 = 5;
								try
								{
									using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator6 = 帮战Class2.申请人物列表.Values.GetEnumerator())
									{
										num2 = 0;
										while (true)
										{
											num2 = 2;
											if (!enumerator6.MoveNext())
											{
												break;
											}
											Players current2;
											current2 = enumerator6.Current;
											current2.Move(num4, num5, 15f, 7301);
											current2.帮战开始提示(1, 0);
											current2.THONG_BA0_HE_THONG_Gg("Bãìt ðâÌu cuôòc chiêìn bãng ðaÒng, chiêìn thãìng nâng câìp bãng ðãng！");
											current2.切换PK模式(2);
											current2.安全模式 = 0;
											num2 = 3;
										}
										num2 = 4;
										num2 = 1;
									}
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
											if (lock2 != null)
											{
												num2 = 2;
												continue;
											}
											break;
										case 2:
											((IDisposable)lock2).Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								num3++;
								num2 = 2;
							}
							num2 = 6;
							num2 = 9;
						}
						finally
						{
							((IDisposable)enumerator5).Dispose();
						}
					}
				}
				num2 = 7;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帮战 准备记时器结束事件 出错：" + ex);
			}
		}

		public void 开始对战记时器结束事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 7;
			try
			{
				int num2;
				num2 = 0;
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator2;
				enumerator2 = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator3;
				enumerator3 = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				Players players;
				players = null;
				IEnumerator<KeyValuePair<string, int>> enumerator4;
				enumerator4 = null;
				KeyValuePair<string, int> keyValuePair;
				keyValuePair = default(KeyValuePair<string, int>);
				string text;
				text = null;
				int num3;
				num3 = 0;
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator5;
				enumerator5 = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator6;
				enumerator6 = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				Players players2;
				players2 = null;
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator7;
				enumerator7 = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				Players players3;
				players3 = null;
				比分表.Clear();
				int num4;
				num4 = (int)dateTime_2.Subtract(DateTime.Now).TotalSeconds;
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator8;
				enumerator8 = World.帮战list.Values.GetEnumerator();
				num2 = 1;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 0;
						if (!enumerator8.MoveNext())
						{
							break;
						}
						帮战Class current;
						current = enumerator8.Current;
						比分表.Add(current.申请帮派名称, current.当前分数);
						num2 = 4;
					}
					num2 = 2;
					num2 = 3;
				}
				finally
				{
					((IDisposable)enumerator8).Dispose();
				}
				num3 = 0;
				text = string.Empty;
				num2 = 5;
				enumerator4 = 比分表.OrderByDescending((KeyValuePair<string, int> keyValuePair_0) => keyValuePair_0.Value).GetEnumerator();
				num2 = 7;
				try
				{
					num2 = 3;
					while (true)
					{
						num2 = 6;
						if (enumerator4.MoveNext())
						{
							keyValuePair = enumerator4.Current;
							num2 = 1;
							if (num3 >= 3)
							{
								break;
							}
							num2 = 2;
							text = text + keyValuePair.Key + ":" + keyValuePair.Value + " ";
							num3++;
							num2 = 5;
							continue;
						}
						num2 = 4;
						break;
					}
					num2 = 0;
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
							enumerator4.Dispose();
							num2 = 1;
							continue;
						default:
							if (enumerator4 != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				enumerator5 = World.帮战list.Values.GetEnumerator();
				num2 = 3;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 0;
						if (!enumerator5.MoveNext())
						{
							break;
						}
						帮战Class current2;
						current2 = enumerator5.Current;
						enumerator7 = current2.申请人物列表.Values.GetEnumerator();
						num2 = 4;
						try
						{
							num2 = 4;
							while (true)
							{
								num2 = 5;
								if (!enumerator7.MoveNext())
								{
									break;
								}
								players3 = enumerator7.Current;
								num2 = 0;
								if (players3.Player_FLD_Map == 7301)
								{
									num2 = 1;
									players3.GameMessage(text, 7, "Điểm xếp hạng");
									num2 = 6;
								}
							}
							num2 = 3;
							num2 = 2;
						}
						finally
						{
							((IDisposable)enumerator7).Dispose();
						}
					}
					num2 = 2;
					num2 = 3;
				}
				finally
				{
					((IDisposable)enumerator5).Dispose();
				}
				num2 = 0;
				if (num4 <= 60)
				{
					num2 = 2;
					enumerator2 = World.帮战list.Values.GetEnumerator();
					num2 = 9;
					try
					{
						num2 = 4;
						while (true)
						{
							num2 = 3;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							帮战Class current3;
							current3 = enumerator2.Current;
							enumerator3 = current3.申请人物列表.Values.GetEnumerator();
							num2 = 0;
							try
							{
								num2 = 4;
								while (true)
								{
									num2 = 5;
									if (!enumerator3.MoveNext())
									{
										break;
									}
									players = enumerator3.Current;
									num2 = 0;
									if (players.Player_FLD_Map == 7301)
									{
										num2 = 1;
										players.GameMessage("Thời gian cận chiến cuối cùng còn lạ" + num4 + "Giây, cố lên 。", 6, "Nhưng mẹo nhỏ co ich");
										num2 = 6;
									}
								}
								num2 = 3;
								num2 = 2;
							}
							finally
							{
								((IDisposable)enumerator3).Dispose();
							}
						}
						num2 = 1;
						num2 = 2;
					}
					finally
					{
						((IDisposable)enumerator2).Dispose();
					}
				}
				num2 = 8;
				if (num4 <= 0)
				{
					num2 = 10;
					World.新门战进程 = 3;
					World.是否开启门战系统 = 0;
					enumerator = World.帮战list.Values.GetEnumerator();
					num2 = 6;
					try
					{
						num2 = 1;
						while (true)
						{
							num2 = 4;
							if (!enumerator.MoveNext())
							{
								break;
							}
							帮战Class current4;
							current4 = enumerator.Current;
							enumerator6 = current4.申请人物列表.Values.GetEnumerator();
							num2 = 2;
							try
							{
								num2 = 3;
								while (true)
								{
									num2 = 1;
									if (!enumerator6.MoveNext())
									{
										break;
									}
									players2 = enumerator6.Current;
									num2 = 6;
									if (players2.Player_FLD_Map == 7301)
									{
										num2 = 4;
										players2.安全模式 = 1;
										players2.GameMessage("Thời gian cận chiến kết thúc, vui lòng đợi 10 giây để thông báo kết quả cận chiến !", 6, "Nhưng mẹo nhỏ co ich");
										num2 = 5;
									}
								}
								num2 = 2;
								num2 = 0;
							}
							finally
							{
								((IDisposable)enumerator6).Dispose();
							}
						}
						num2 = 0;
						num2 = 3;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					timer_2.Enabled = false;
					timer_2.Close();
					timer_2.Dispose();
					timer_3 = new System.Timers.Timer(10000.0);
					timer_3.Elapsed += 时间结束事件3;
					timer_3.Enabled = true;
					timer_3.AutoReset = false;
					num2 = 4;
				}
				num2 = 11;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "帮战 开始对战记时器结束事件 出错：" + ex);
			}
		}

		public void 时间结束事件3(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 12;
			try
			{
				int num2;
				num2 = 0;
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator2;
				enumerator2 = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				Players players;
				players = null;
				Players players2;
				players2 = null;
				帮战Class 帮战Class;
				帮战Class = null;
				Players players3;
				players3 = null;
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator3;
				enumerator3 = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				Players players4;
				players4 = null;
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator4;
				enumerator4 = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator5;
				enumerator5 = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				帮战Class 帮战Class2;
				帮战Class2 = null;
				帮战Class 帮战Class3;
				帮战Class3 = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				foreach (帮战Class value in World.帮战list.Values)
				{
					if (value.当前分数 > num5)
					{
						num5 = value.当前分数;
						num4 = value.申请帮派ID;
						num3 = value.当前分数;
					}
				}
				if (num3 > 0)
				{
					num2 = 0;
					foreach (帮战Class value2 in World.帮战list.Values)
					{
						if (value2.当前分数 == num3)
						{
							num2++;
						}
					}
					if (num2 == 1)
					{
						foreach (帮战Class value3 in World.帮战list.Values)
						{
							if (value3.申请帮派ID == num4)
							{
								DBA.ExeSqlCommand($"UPDATE TBL_XWWL_Guild SET 门派武勋=门派武勋+5000,名声=名声+3,胜=胜+1 WHERE ID='{value3.申请帮派ID}'");
								players2 = World.FindPlayerByName(value3.帮派门主);
								if (players2 != null)
								{
									if (players2.Player_FLD_Map == 7301)
									{
										try
										{
											int player_Job;
											player_Job = players2.Player_Job;
											int player_Zx;
											player_Zx = players2.Player_Zx;
											players2.更新门派等级(players2.UserName);
											RxjhClass.Set帮派荣誉数据(value3.申请帮派名称, value3.帮派门主, value3.等级, player_Job, player_Zx, 1);
											players2.GameMessage("Chiến thắng trong trận chiến băng đảng, điểm chiến thắng [+1] võ công của võ lâm [+5000] uy danh [+3] 。", 6, "Nhưng mẹo nhỏ co ich");
											foreach (Players value4 in value3.申请人物列表.Values)
											{
												if (value4.Player_FLD_Map == 7301)
												{
													jlwp(value4, true);
												}
											}
											World.胜利帮派ID = value3.申请帮派ID;
											World.发送公告("[" + value3.申请帮派名称 + "]Ðaòt ðýõc chiêìn thãìng bãng ðaÒn, nhâòn ðýõòc 5000 voÞ týõìng.");
										}
										catch (Exception ex)
										{
											Form1.WriteLine(1, "帮战 Set帮派荣誉数据() 出错：" + ex);
											Form1.WriteLine(100, "帮战 Set帮派荣誉数据()  出错：" + ex);
										}
										continue;
									}
									foreach (Players value5 in value3.申请人物列表.Values)
									{
										if (value5.Player_FLD_Map == 7301)
										{
											value5.GameMessage("Trận chiến băng đảng kết thúc, vì thủ lĩnh băng đảng rời khỏi bản đồ băng đảng, phần thưởng sẽ bị hủy 。", 6, "Nhưng mẹo nhỏ co ich");
										}
									}
									if (World.帮战Namelist != null && World.帮战Namelist.Count > 0 && World.帮战Namelist.ContainsKey(value3.申请帮派ID))
									{
										World.帮战Namelist.Remove(value3.申请帮派ID);
									}
									World.胜利帮派ID = 0;
									continue;
								}
								foreach (Players value6 in value3.申请人物列表.Values)
								{
									if (value6.Player_FLD_Map == 7301)
									{
										value6.GameMessage("Trận chiến băng đảng kết thúc, thủ lĩnh băng đảng bỏ game, phần thưởng sẽ bị hủyTrận chiến băng đảng kết thúc, thủ lĩnh băng đảng bỏ game, phần thưởng sẽ bị hủy。", 6, "Nhưng mẹo nhỏ co ich ");
									}
								}
								if (World.帮战Namelist != null && World.帮战Namelist.Count > 0 && World.帮战Namelist.ContainsKey(value3.申请帮派ID))
								{
									World.帮战Namelist.Remove(value3.申请帮派ID);
								}
								World.胜利帮派ID = 0;
								continue;
							}
							DBA.ExeSqlCommand($"UPDATE TBL_XWWL_Guild SET 门派武勋=门派武勋+500,败=败+1 WHERE ID='{value3.申请帮派ID}'");
							foreach (Players value7 in value3.申请人物列表.Values)
							{
								jlwp(value7, false);
							}
							if (World.帮战Namelist != null && World.帮战Namelist.Count > 0 && World.帮战Namelist.ContainsKey(value3.申请帮派ID))
							{
								World.帮战Namelist.Remove(value3.申请帮派ID);
							}
						}
					}
					else
					{
						World.胜利帮派ID = 0;
						World.发送公告("Cuôòc hôÞn chiêìn bãng ðaÒng kêìt thuìc,, không bãng naÌo chiêìn thãìng!");
						if (World.帮战Namelist != null && World.帮战Namelist.Count > 0)
						{
							World.帮战Namelist.Clear();
						}
					}
				}
				else
				{
					World.胜利帮派ID = 0;
					World.发送公告("Cuôòc hôÞn chiêìn bãng ðaÒng kêìt thuìc,, không bãng naÌo chiêìn thãìng!!");
					if (World.帮战Namelist != null && World.帮战Namelist.Count > 0)
					{
						World.帮战Namelist.Clear();
					}
				}
				if (timer_3 != null)
				{
					timer_3.Enabled = false;
					timer_3.Close();
					timer_3.Dispose();
				}
				Dispose();
			}
			catch
			{
				World.胜利帮派ID = 0;
				if (World.帮战Namelist != null && World.帮战Namelist.Count > 0)
				{
					World.帮战Namelist.Clear();
				}
				if (timer_3 != null)
				{
					timer_3.Enabled = false;
					timer_3.Close();
					timer_3.Dispose();
				}
				Dispose();
			}
			finally
			{
				Dispose();
			}
		}

		public void jlwp(Players players_0, bool bool_0)
		{
			int num;
			num = 19;
			try
			{
				int num2;
				num2 = 0;
				byte[] array;
				array = null;
				int num3;
				num3 = 0;
				byte[] array2;
				array2 = null;
				byte[] array3;
				array3 = null;
				if (players_0 == null)
				{
					return;
				}
				array = Buffer.GetBytes(1008000389);
				if (bool_0)
				{
					array = Buffer.GetBytes(1008000388);
				}
				array2 = Buffer.GetBytes(1);
				array3 = Buffer.GetBytes(RxjhClass.GetDBItmeId());
				num2 = players_0.得到包裹空位(players_0);
				if (num2 != -1)
				{
					players_0.增加物品(array3, array, num2, array2, new byte[56]);
					players_0.GameMessage("Nhận vật phẩm phần thưởng kinh nghiệm 。", 6, "Nhưng mẹo nhỏ co ich");
				}
				if (World.门战奖励物品ID != 0 && bool_0)
				{
					num3 = players_0.得到包裹空位(players_0);
					if (num3 != -1)
					{
						players_0.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(World.门战奖励物品ID), num3, array2, new byte[56]);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "帮战 发放奖励物品 出错：" + ex);
			}
		}

		public void Dispose()
		{
			int num;
			num = 17;
			try
			{
				Dictionary<int, 帮战Class>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, 帮战Class>.ValueCollection.Enumerator);
				Dictionary<int, Players>.ValueCollection.Enumerator enumerator2;
				enumerator2 = default(Dictionary<int, Players>.ValueCollection.Enumerator);
				World.新门战进程 = 0;
				World.是否开启门战系统 = 0;
				if (World.帮战list.Count > 0)
				{
					foreach (帮战Class value in World.帮战list.Values)
					{
						foreach (Players value2 in value.申请人物列表.Values)
						{
							value2.系统倒计时(0, 0);
							value2.Move(value2.人物坐标_X, value2.人物坐标_Y, value2.人物坐标_Z, 1201);
							value2.安全模式 = 0;
						}
					}
				}
				if (timer_0 != null)
				{
					timer_0.Enabled = false;
					timer_0.Close();
					timer_0.Dispose();
				}
				if (timer_1 != null)
				{
					timer_1.Enabled = false;
					timer_1.Close();
					timer_1.Dispose();
				}
				if (timer_2 != null)
				{
					timer_2.Enabled = false;
					timer_2.Close();
					timer_2.Dispose();
				}
				if (timer_3 != null)
				{
					timer_3.Enabled = false;
					timer_3.Close();
					timer_3.Dispose();
				}
				if (World.帮战list.Count > 0)
				{
					World.帮战list.Clear();
				}
				World.帮战 = null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帮战 Dispose() 出错：" + ex);
			}
			finally
			{
				World.新门战进程 = 0;
				World.是否开启门战系统 = 0;
				if (timer_0 != null)
				{
					timer_0.Enabled = false;
					timer_0.Close();
					timer_0.Dispose();
				}
				if (timer_1 != null)
				{
					timer_1.Enabled = false;
					timer_1.Close();
					timer_1.Dispose();
				}
				if (timer_2 != null)
				{
					timer_2.Enabled = false;
					timer_2.Close();
					timer_2.Dispose();
				}
				if (timer_3 != null)
				{
					timer_3.Enabled = false;
					timer_3.Close();
					timer_3.Dispose();
				}
				if (World.帮战list.Count > 0)
				{
					World.帮战list.Clear();
				}
				World.帮战 = null;
			}
		}
	}
}
