using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	public class 帮派战_血战
	{
		private object AsyncLock;

		private System.Timers.Timer timer_0;

		private System.Timers.Timer timer_1;

		private DateTime dateTime_0;

		private DateTime dateTime_1;

		public 帮战Class 帮战主方;

		public 帮战Class 帮战客方;

		public int 主方分数;

		public int 客方分数;

		public int 结束;

		public int 结束2;

		public 帮派战_血战(帮战Class 帮战Class_0, 帮战Class 帮战Class_1)
		{
			int num;
			num = 19;
			AsyncLock = new object();
			try
			{
				帮战主方 = 帮战Class_0;
				帮战客方 = 帮战Class_1;
				主方分数 = 0;
				客方分数 = 0;
				结束 = 0;
				using (new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表"))
				{
					foreach (Players value in 帮战主方.申请人物列表.Values)
					{
						value.帮战配对成功公告提示(0);
					}
				}
				using (new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表"))
				{
					foreach (Players value2 in 帮战客方.申请人物列表.Values)
					{
						value2.帮战配对成功公告提示(0);
					}
				}
				dateTime_0 = DateTime.Now.AddMinutes(1.0);
				timer_0 = new System.Timers.Timer(60000.0);
				timer_0.Elapsed += 准备记时器结束事件;
				timer_0.Enabled = true;
				timer_0.AutoReset = true;
				准备记时器结束事件(null, null);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血帮战 准备记时器结束事件 出错：" + ex);
			}
		}

		public void 准备记时器结束事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 1;
			try
			{
				int num2;
				num2 = 0;
				Lock @lock;
				@lock = null;
				Lock lock2;
				lock2 = null;
				Lock lock3;
				lock3 = null;
				TimeSpan timeSpan;
				timeSpan = dateTime_0.Subtract(DateTime.Now);
				int num3;
				num3 = (int)timeSpan.TotalSeconds;
				Lock lock4;
				lock4 = new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表");
				num2 = 0;
				try
				{
					using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator = 帮战主方.申请人物列表.Values.GetEnumerator())
					{
						num2 = 4;
						while (true)
						{
							num2 = 3;
							if (!enumerator.MoveNext())
							{
								break;
							}
							Players current;
							current = enumerator.Current;
							current.帮战准备公告提示(timeSpan.Minutes.ToString());
							num2 = 1;
						}
						num2 = 2;
						num2 = 0;
					}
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
							if (lock4 != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)lock4).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				lock3 = new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表");
				num2 = 1;
				try
				{
					using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator2 = 帮战客方.申请人物列表.Values.GetEnumerator())
					{
						num2 = 4;
						while (true)
						{
							num2 = 3;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							Players current2;
							current2 = enumerator2.Current;
							current2.帮战准备公告提示(timeSpan.Minutes.ToString());
							num2 = 1;
						}
						num2 = 2;
						num2 = 0;
					}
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
							if (lock3 != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)lock3).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 2;
				if (num3 <= 0)
				{
					num2 = 6;
					timer_0.Enabled = false;
					timer_0.Close();
					timer_0.Dispose();
					dateTime_1 = DateTime.Now.AddMinutes(10.0);
					timer_1 = new System.Timers.Timer(1000.0);
					timer_1.Elapsed += 开始对战记时器结束事件;
					timer_1.Enabled = true;
					timer_1.AutoReset = true;
					@lock = new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表");
					num2 = 3;
					try
					{
						using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator3 = 帮战主方.申请人物列表.Values.GetEnumerator())
						{
							num2 = 1;
							while (true)
							{
								num2 = 2;
								if (!enumerator3.MoveNext())
								{
									break;
								}
								Players current3;
								current3 = enumerator3.Current;
								current3.Move(787f, -787f, 15f, 7101);
								current3.帮战开始提示(0, 0);
								num2 = 0;
							}
							num2 = 4;
							num2 = 3;
						}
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
								if (@lock != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								((IDisposable)@lock).Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					lock2 = new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表");
					num2 = 4;
					try
					{
						using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator4 = 帮战客方.申请人物列表.Values.GetEnumerator())
						{
							num2 = 1;
							while (true)
							{
								num2 = 2;
								if (!enumerator4.MoveNext())
								{
									break;
								}
								Players current4;
								current4 = enumerator4.Current;
								current4.Move(-787f, 787f, 15f, 7101);
								current4.帮战开始提示(0, 0);
								num2 = 0;
							}
							num2 = 4;
							num2 = 3;
						}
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
								((IDisposable)lock2).Dispose();
								num2 = 2;
								continue;
							default:
								if (lock2 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				num2 = 5;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血帮战 准备记时器结束事件 出错：" + ex);
			}
		}

		public void 开始对战记时器结束事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 13;
			try
			{
				int num2;
				num2 = 0;
				Players players;
				players = null;
				Lock @lock;
				@lock = null;
				Players players2;
				players2 = null;
				TimeSpan timeSpan;
				timeSpan = default(TimeSpan);
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				Lock lock2;
				lock2 = new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表");
				num2 = 4;
				try
				{
					using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator = 帮战主方.申请人物列表.Values.GetEnumerator())
					{
						num2 = 6;
						while (true)
						{
							num2 = 0;
							if (!enumerator.MoveNext())
							{
								break;
							}
							players = enumerator.Current;
							num2 = 2;
							if (players.关起来 == 1)
							{
								num2 = 5;
								num3++;
								num2 = 4;
							}
							players.帮战更新分数(主方分数, 客方分数);
							num2 = 3;
						}
						num2 = 1;
						num2 = 7;
					}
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
							((IDisposable)lock2).Dispose();
							num2 = 2;
							continue;
						default:
							if (lock2 != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				@lock = new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表");
				num2 = 2;
				try
				{
					using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator2 = 帮战客方.申请人物列表.Values.GetEnumerator())
					{
						num2 = 6;
						while (true)
						{
							num2 = 2;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							players2 = enumerator2.Current;
							num2 = 1;
							if (players2.关起来 == 1)
							{
								num2 = 3;
								num4++;
								num2 = 4;
							}
							players2.帮战更新分数(主方分数, 客方分数);
							num2 = 0;
						}
						num2 = 5;
						num2 = 7;
					}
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
							((IDisposable)@lock).Dispose();
							num2 = 2;
							continue;
						default:
							if (@lock != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				timeSpan = dateTime_1.Subtract(DateTime.Now);
				num2 = 0;
				if ((int)timeSpan.TotalSeconds <= 0)
				{
					num2 = 1;
					结束 = 1;
					timer_1.Enabled = false;
					timer_1.Close();
					timer_1.Dispose();
					Dispose();
					num2 = 3;
				}
				num2 = 5;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血帮战 开始对战记时器结束事件 出错：" + ex);
			}
		}

		public void Dispose()
		{
			int num;
			num = 9;
			int num2;
			num2 = 0;
			if (结束2 == 1)
			{
				return;
			}
			try
			{
				num2 = 17;
				Lock @lock;
				@lock = null;
				Players players;
				players = null;
				Lock lock2;
				lock2 = null;
				Lock lock3;
				lock3 = null;
				Players players2;
				players2 = null;
				Lock lock4;
				lock4 = null;
				Players players3;
				players3 = null;
				Players players4;
				players4 = null;
				Lock lock5;
				lock5 = null;
				Players players5;
				players5 = null;
				Lock lock6;
				lock6 = null;
				Players players6;
				players6 = null;
				if (主方分数 > 客方分数)
				{
					num2 = 28;
					@lock = new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表");
					num2 = 10;
					try
					{
						using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator = 帮战主方.申请人物列表.Values.GetEnumerator())
						{
							num2 = 1;
							int num3;
							num3 = 1;
							bool flag;
							flag = true;
							bool flag19;
							flag19 = true;
							while (true)
							{
								IL_009c:
								num2 = 9;
								num3 = 9;
								bool flag11;
								flag11 = true;
								bool flag20;
								flag20 = true;
								while (true)
								{
									IL_00ad:
									if (enumerator.MoveNext())
									{
										players4 = enumerator.Current;
										num2 = 12;
										num3 = 12;
										bool flag12;
										flag12 = true;
										bool flag21;
										flag21 = true;
										while (true)
										{
											IL_00d8:
											if (players4.帮派人物等级 == 6)
											{
												num2 = 2;
												num3 = 2;
												goto IL_00f3;
											}
											goto IL_025e;
											IL_00f3:
											players4.查百宝阁元宝数();
											players4.检察元宝数据(100, 1);
											players4.Player_Money += 90000000L;
											RxjhClass.帮战赌注删除(players4.Userid, players4.UserName, 帮战主方.申请帮派ID, 1);
											players4.保存元宝数据();
											players4.Update_Money_Weight();
											num2 = 11;
											num3 = 11;
											goto IL_025e;
											IL_025e:
											while (true)
											{
												//IL_025e:
												num2 = 5;
												num3 = 5;
												while (true)
												{
													switch ((结束 == 1) ? 8 : 6)
													{
													case 4:
														break;
													default:
														goto IL_009c;
													case 9:
														goto IL_00ad;
													case 12:
														goto IL_00d8;
													case 2:
														goto IL_00f3;
													case 6:
														if (结束 == 2)
														{
															num2 = 3;
															num3 = 3;
															goto case 3;
														}
														goto case 10;
													case 3:
														players4.GameMessage("Thủ lĩnh của một phe thoát khỏi bản đồ, và cuộc chiến băng đảng buộc phải kết thúc。", 9, "GameMessage");
														num2 = 10;
														num3 = 10;
														goto case 10;
													case 8:
														players4.帮战开始提示(13, 1);
														num2 = 13;
														num3 = 13;
														goto case 10;
													case 10:
													case 13:
														players4.帮战开始提示(12, 3);
														players4.Move(0f, 0f, 15f, 1201);
														num2 = 0;
														num3 = 0;
														goto IL_009c;
													case 5:
														continue;
													case 11:
														goto IL_025e;
													case 7:
														goto IL_0279;
													}
													break;
												}
												break;
											}
											break;
										}
										break;
									}
									num2 = 7;
									num3 = 7;
									goto IL_0279;
									IL_0279:
									num2 = 4;
									num3 = 4;
									break;
								}
								break;
							}
						}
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
								((IDisposable)@lock).Dispose();
								num2 = 2;
								continue;
							default:
								if (@lock != null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					lock5 = new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表");
					num2 = 0;
					try
					{
						using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator2 = 帮战客方.申请人物列表.Values.GetEnumerator())
						{
							num2 = 10;
							int num4;
							num4 = 10;
							bool flag13;
							flag13 = true;
							bool flag22;
							flag22 = true;
							while (true)
							{
								IL_032c:
								num2 = 2;
								num4 = 2;
								bool flag14;
								flag14 = true;
								bool flag23;
								flag23 = true;
								while (true)
								{
									IL_033b:
									if (enumerator2.MoveNext())
									{
										players6 = enumerator2.Current;
										num2 = 7;
										num4 = 7;
										bool flag15;
										flag15 = true;
										bool flag24;
										flag24 = true;
										while (true)
										{
											IL_0364:
											if (players6.帮派人物等级 == 6)
											{
												num2 = 4;
												num4 = 4;
												goto IL_037f;
											}
											goto IL_04b5;
											IL_037f:
											RxjhClass.帮战赌注删除(players6.Userid, players6.UserName, 帮战客方.申请帮派ID, -1);
											num2 = 6;
											num4 = 6;
											goto IL_04b5;
											IL_04b5:
											while (true)
											{
												//IL_04b5:
												num2 = 13;
												num4 = 13;
												while (true)
												{
													switch ((结束 == 1) ? 1 : 12)
													{
													case 9:
														break;
													default:
														goto IL_032c;
													case 2:
														goto IL_033b;
													case 7:
														goto IL_0364;
													case 4:
														goto IL_037f;
													case 1:
														players6.帮战开始提示(13, -1);
														num2 = 3;
														num4 = 3;
														goto case 3;
													case 12:
														if (结束 == 2)
														{
															num2 = 0;
															num4 = 0;
															goto case 0;
														}
														goto case 3;
													case 0:
														players6.GameMessage("Thủ lĩnh của một phe thoát khỏi bản đồ, và cuộc chiến băng đảng buộc phải kết thúc。", 9, "GameMessage");
														num2 = 8;
														num4 = 8;
														goto case 3;
													case 3:
													case 8:
														players6.帮战开始提示(12, 3);
														players6.Move(0f, 0f, 15f, 1201);
														num2 = 5;
														num4 = 5;
														goto IL_032c;
													case 13:
														continue;
													case 6:
														goto IL_04b5;
													case 11:
														goto IL_04d2;
													}
													break;
												}
												break;
											}
											break;
										}
										break;
									}
									num2 = 11;
									num4 = 11;
									goto IL_04d2;
									IL_04d2:
									num2 = 9;
									num4 = 9;
									break;
								}
								break;
							}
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
								if (lock5 != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								((IDisposable)lock5).Dispose();
								num2 = 1;
								continue;
							}
							break;
						}
					}
				}
				else
				{
					num2 = 16;
					if (客方分数 > 主方分数)
					{
						num2 = 5;
						lock6 = new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表");
						num2 = 6;
						try
						{
							using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator3 = 帮战主方.申请人物列表.Values.GetEnumerator())
							{
								num2 = 6;
								int num5;
								num5 = 6;
								bool flag16;
								flag16 = true;
								bool flag25;
								flag25 = true;
								while (true)
								{
									IL_05ab:
									num2 = 5;
									num5 = 5;
									bool flag17;
									flag17 = true;
									bool flag26;
									flag26 = true;
									while (true)
									{
										IL_05ba:
										if (enumerator3.MoveNext())
										{
											players5 = enumerator3.Current;
											num2 = 9;
											num5 = 9;
											bool flag18;
											flag18 = true;
											bool flag27;
											flag27 = true;
											while (true)
											{
												IL_05e5:
												if (players5.帮派人物等级 == 6)
												{
													num2 = 12;
													num5 = 12;
													goto IL_0602;
												}
												goto IL_073b;
												IL_0602:
												RxjhClass.帮战赌注删除(players5.Userid, players5.UserName, 帮战主方.申请帮派ID, -1);
												num2 = 10;
												num5 = 10;
												goto IL_073b;
												IL_073b:
												while (true)
												{
													//IL_073b:
													num2 = 2;
													num5 = 2;
													while (true)
													{
														switch ((结束 == 1) ? 4 : 0)
														{
														case 8:
															break;
														default:
															goto IL_05ab;
														case 5:
															goto IL_05ba;
														case 9:
															goto IL_05e5;
														case 12:
															goto IL_0602;
														case 0:
															if (结束 == 2)
															{
																num2 = 13;
																num5 = 13;
																goto case 13;
															}
															goto case 1;
														case 4:
															players5.帮战开始提示(13, -1);
															num2 = 7;
															num5 = 7;
															goto case 1;
														case 13:
															players5.GameMessage("Thủ lĩnh của một phe thoát khỏi bản đồ, và cuộc chiến băng đảng buộc phải kết thúc 。", 9, "GameMessage");
															num2 = 1;
															num5 = 1;
															goto case 1;
														case 1:
														case 7:
															players5.帮战开始提示(12, 3);
															players5.Move(0f, 0f, 15f, 1201);
															num2 = 11;
															num5 = 11;
															goto IL_05ab;
														case 2:
															continue;
														case 10:
															goto IL_073b;
														case 3:
															goto IL_0756;
														}
														break;
													}
													break;
												}
												break;
											}
											break;
										}
										num2 = 3;
										num5 = 3;
										goto IL_0756;
										IL_0756:
										num2 = 8;
										num5 = 8;
										break;
									}
									break;
								}
							}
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
									if (lock6 != null)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									((IDisposable)lock6).Dispose();
									num2 = 0;
									continue;
								}
								break;
							}
						}
						lock2 = new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表");
						num2 = 26;
						try
						{
							using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator4 = 帮战客方.申请人物列表.Values.GetEnumerator())
							{
								num2 = 12;
								int num6;
								num6 = 12;
								bool flag2;
								flag2 = true;
								bool flag28;
								flag28 = true;
								while (true)
								{
									IL_080b:
									num2 = 2;
									num6 = 2;
									bool flag3;
									flag3 = true;
									bool flag29;
									flag29 = true;
									while (true)
									{
										IL_081a:
										if (enumerator4.MoveNext())
										{
											players = enumerator4.Current;
											num2 = 1;
											num6 = 1;
											bool flag4;
											flag4 = true;
											bool flag30;
											flag30 = true;
											while (true)
											{
												IL_0843:
												if (players.帮派人物等级 == 6)
												{
													num2 = 7;
													num6 = 7;
													goto IL_085e;
												}
												goto IL_09d1;
												IL_085e:
												players.查百宝阁元宝数();
												players.检察元宝数据(100, 1);
												players.Player_Money += 90000000L;
												RxjhClass.帮战赌注删除(players.Userid, players.UserName, 帮战客方.申请帮派ID, 1);
												players.保存元宝数据();
												players.Update_Money_Weight();
												num2 = 4;
												num6 = 4;
												goto IL_09d1;
												IL_09d1:
												while (true)
												{
													//IL_09d1:
													num2 = 10;
													num6 = 10;
													while (true)
													{
														switch ((结束 == 1) ? 6 : 5)
														{
														case 0:
															break;
														default:
															goto IL_080b;
														case 2:
															goto IL_081a;
														case 1:
															goto IL_0843;
														case 7:
															goto IL_085e;
														case 5:
															if (结束 == 2)
															{
																num2 = 13;
																num6 = 13;
																goto case 13;
															}
															goto case 9;
														case 6:
															players.帮战开始提示(13, 1);
															num2 = 11;
															num6 = 11;
															goto case 9;
														case 13:
															players.GameMessage("Thủ lĩnh của một phe thoát khỏi bản đồ, và cuộc chiến băng đảng buộc phải kết thúc 。", 9, "GameMessage");
															num2 = 9;
															num6 = 9;
															goto case 9;
														case 9:
														case 11:
															players.帮战开始提示(12, 3);
															players.Move(0f, 0f, 15f, 1201);
															num2 = 8;
															num6 = 8;
															goto IL_080b;
														case 10:
															continue;
														case 4:
															goto IL_09d1;
														case 3:
															goto IL_09ec;
														}
														break;
													}
													break;
												}
												break;
											}
											break;
										}
										num2 = 3;
										num6 = 3;
										goto IL_09ec;
										IL_09ec:
										num2 = 0;
										num6 = 0;
										break;
									}
									break;
								}
							}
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
									if (lock2 != null)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									((IDisposable)lock2).Dispose();
									num2 = 0;
									continue;
								}
								break;
							}
						}
					}
					else
					{
						num2 = 11;
						if (客方分数 == 主方分数)
						{
							num2 = 23;
							lock3 = new Lock(帮战主方.申请人物列表, "帮战客方.申请人物列表");
							num2 = 19;
							try
							{
								using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator5 = 帮战主方.申请人物列表.Values.GetEnumerator())
								{
									num2 = 2;
									int num7;
									num7 = 2;
									bool flag5;
									flag5 = true;
									bool flag31;
									flag31 = true;
									while (true)
									{
										IL_0ac4:
										num2 = 8;
										num7 = 8;
										bool flag6;
										flag6 = true;
										bool flag32;
										flag32 = true;
										while (true)
										{
											IL_0ad3:
											if (enumerator5.MoveNext())
											{
												players2 = enumerator5.Current;
												num2 = 3;
												num7 = 3;
												bool flag7;
												flag7 = true;
												bool flag33;
												flag33 = true;
												while (true)
												{
													IL_0afc:
													if (players2.帮派人物等级 == 6)
													{
														num2 = 13;
														num7 = 13;
														goto IL_0b19;
													}
													goto IL_0c8a;
													IL_0b19:
													players2.查百宝阁元宝数();
													players2.检察元宝数据(50, 1);
													players2.Player_Money += 45000000L;
													RxjhClass.帮战赌注删除(players2.Userid, players2.UserName, 帮战主方.申请帮派ID, 0);
													players2.保存元宝数据();
													players2.Update_Money_Weight();
													num2 = 6;
													num7 = 6;
													goto IL_0c8a;
													IL_0c8a:
													while (true)
													{
														//IL_0c8a:
														num2 = 12;
														num7 = 12;
														while (true)
														{
															switch ((结束 != 1) ? 4 : 0)
															{
															case 7:
																break;
															default:
																goto IL_0ac4;
															case 8:
																goto IL_0ad3;
															case 3:
																goto IL_0afc;
															case 13:
																goto IL_0b19;
															case 0:
																players2.帮战开始提示(13, 0);
																num2 = 10;
																num7 = 10;
																goto case 1;
															case 4:
																if (结束 == 2)
																{
																	num2 = 5;
																	num7 = 5;
																	goto case 5;
																}
																goto case 1;
															case 5:
																players2.GameMessage("Thủ lĩnh của một phe thoát khỏi bản đồ, và cuộc chiến băng đảng buộc phải kết thúc。", 9, "GameMessage");
																num2 = 1;
																num7 = 1;
																goto case 1;
															case 1:
															case 10:
																players2.帮战开始提示(12, 3);
																players2.Move(0f, 0f, 15f, 1201);
																num2 = 11;
																num7 = 11;
																goto IL_0ac4;
															case 12:
																continue;
															case 6:
																goto IL_0c8a;
															case 9:
																goto IL_0ca7;
															}
															break;
														}
														break;
													}
													break;
												}
												break;
											}
											num2 = 9;
											num7 = 9;
											goto IL_0ca7;
											IL_0ca7:
											num2 = 7;
											num7 = 7;
											break;
										}
										break;
									}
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
										if (lock3 != null)
										{
											num2 = 2;
											continue;
										}
										break;
									case 2:
										((IDisposable)lock3).Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							lock4 = new Lock(帮战客方.申请人物列表, "帮战客方.申请人物列表");
							num2 = 14;
							try
							{
								using (Dictionary<int, Players>.ValueCollection.Enumerator enumerator6 = 帮战客方.申请人物列表.Values.GetEnumerator())
								{
									num2 = 5;
									int num8;
									num8 = 5;
									bool flag8;
									flag8 = true;
									bool flag34;
									flag34 = true;
									while (true)
									{
										IL_0d5a:
										num2 = 2;
										num8 = 2;
										bool flag9;
										flag9 = true;
										bool flag35;
										flag35 = true;
										while (true)
										{
											IL_0d69:
											if (enumerator6.MoveNext())
											{
												players3 = enumerator6.Current;
												num2 = 7;
												num8 = 7;
												bool flag10;
												flag10 = true;
												bool flag36;
												flag36 = true;
												while (true)
												{
													IL_0d92:
													if (players3.帮派人物等级 == 6)
													{
														num2 = 4;
														num8 = 4;
														goto IL_0dad;
													}
													goto IL_0f1f;
													IL_0dad:
													players3.查百宝阁元宝数();
													players3.检察元宝数据(50, 1);
													players3.Player_Money += 45000000L;
													RxjhClass.帮战赌注删除(players3.Userid, players3.UserName, 帮战客方.申请帮派ID, 0);
													players3.保存元宝数据();
													players3.Update_Money_Weight();
													num2 = 11;
													num8 = 11;
													goto IL_0f1f;
													IL_0f1f:
													while (true)
													{
														//IL_0f1f:
														num2 = 12;
														num8 = 12;
														while (true)
														{
															switch ((结束 == 1) ? 3 : 10)
															{
															case 1:
																break;
															default:
																goto IL_0d5a;
															case 2:
																goto IL_0d69;
															case 7:
																goto IL_0d92;
															case 4:
																goto IL_0dad;
															case 3:
																players3.帮战开始提示(13, 0);
																num2 = 9;
																num8 = 9;
																goto case 9;
															case 10:
																if (结束 == 2)
																{
																	num2 = 8;
																	num8 = 8;
																	goto case 8;
																}
																goto case 9;
															case 8:
																players3.GameMessage("Thủ lĩnh của một phe thoát khỏi bản đồ, và cuộc chiến băng đảng buộc phải kết thúc。", 9, "GameMessage");
																num2 = 13;
																num8 = 13;
																goto case 9;
															case 9:
															case 13:
																players3.帮战开始提示(12, 3);
																players3.Move(0f, 0f, 15f, 1201);
																num2 = 0;
																num8 = 0;
																goto IL_0d5a;
															case 12:
																continue;
															case 11:
																goto IL_0f1f;
															case 6:
																goto IL_0f3a;
															}
															break;
														}
														break;
													}
													break;
												}
												break;
											}
											num2 = 6;
											num8 = 6;
											goto IL_0f3a;
											IL_0f3a:
											num2 = 1;
											num8 = 1;
											break;
										}
										break;
									}
								}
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
										((IDisposable)lock4).Dispose();
										num2 = 2;
										continue;
									default:
										if (lock4 != null)
										{
											num2 = 1;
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
				Form1.WriteLine(88, "帮战结束 地图ID:7101 结束ID:" + 结束 + " 主帮派ID:" + 帮战主方.申请帮派ID + " 主TEN_BANG_DANG:" + 帮战主方.申请帮派名称 + " 帮主:" + 帮战主方.帮主名称 + " 人数:" + 帮战主方.申请人物列表.Count + " 分数:" + 主方分数 + " ---- 客帮派ID:" + 帮战客方.申请帮派ID + " 客TEN_BANG_DANG:" + 帮战客方.申请帮派名称 + " 帮主:" + 帮战客方.帮主名称 + " 人数:" + 帮战客方.申请人物列表.Count + " 分数:" + 客方分数);
				结束2 = 1;
				num2 = 25;
				if (timer_0 != null)
				{
					num2 = 1;
					timer_0.Enabled = false;
					timer_0.Close();
					timer_0.Dispose();
					num2 = 29;
				}
				num2 = 8;
				if (timer_1 != null)
				{
					num2 = 13;
					timer_1.Enabled = false;
					timer_1.Close();
					timer_1.Dispose();
					num2 = 27;
				}
				num2 = 7;
				if (帮战主方 != null)
				{
					num2 = 4;
					num2 = 21;
					if (帮战主方.申请人物列表 != null)
					{
						num2 = 12;
						帮战主方.申请人物列表.Clear();
						帮战主方.申请人物列表 = null;
						num2 = 30;
					}
					帮战主方 = null;
					num2 = 20;
				}
				num2 = 3;
				if (帮战客方 != null)
				{
					num2 = 9;
					num2 = 18;
					if (帮战客方.申请人物列表 != null)
					{
						num2 = 15;
						帮战客方.申请人物列表.Clear();
						帮战客方.申请人物列表 = null;
						num2 = 2;
					}
					帮战客方 = null;
					num2 = 24;
				}
				World.血战 = null;
				结束2 = 1;
				num2 = 22;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "血帮战 Dispose() 出错：" + ex);
			}
		}
	}
}
