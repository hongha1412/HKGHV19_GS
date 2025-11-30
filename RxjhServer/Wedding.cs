using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	public class Wedding : IDisposable
	{
		private string 婚宴厅名;

		private Players 新郎;

		private Players 新娘;

		private DateTime kssj;

		private DateTime eval_g;

		private DateTime 整场结束时间;

		private int kssjint;

		public int FLD_MAP;

		public int 婚礼模式;

		public int 婚礼进程;

		private System.Timers.Timer 准备计时器;

		private System.Timers.Timer 开始计时器;

		private System.Timers.Timer 新娘入场计时器;

		private System.Timers.Timer 致辞计时器;

		private System.Timers.Timer 提问新娘计时器;

		private System.Timers.Timer 提问新郎计时器;

		private System.Timers.Timer 回答结果计时器;

		private System.Timers.Timer 交换戒指计时器;

		private System.Timers.Timer 酬谢嘉宾计时器;

		private System.Timers.Timer 结束计时器1;

		private System.Timers.Timer 结束计时器2;

		private System.Timers.Timer 结束计时器3;

		private System.Timers.Timer 结束计时器4;

		public Wedding(Players 新郎, Players 新娘, int 地图, int 模式)
		{
			int num;
			num = 16;
			婚宴厅名 = string.Empty;
			this.新郎 = 新郎;
			this.新娘 = 新娘;
			FLD_MAP = 地图;
			婚礼模式 = 模式;
			婚礼进程 = 0;
			switch (地图)
			{
			case 9201:
				婚宴厅名 = "圣礼殿";
				break;
			case 9101:
				婚宴厅名 = "龙赡殿";
				break;
			case 9001:
				婚宴厅名 = "华婚殿";
				break;
			}
			kssj = DateTime.Now.AddMinutes(10.0);
			准备计时器 = new System.Timers.Timer(60000.0);
			准备计时器.Elapsed += 准备时间结束事件;
			准备计时器.Enabled = true;
			准备计时器.AutoReset = true;
			准备时间结束事件(null, null);
			整场结束时间 = DateTime.Now.AddMinutes(30.0);
			结束计时器4 = new System.Timers.Timer(60000.0);
			结束计时器4.Elapsed += 整场时间结束事件;
			结束计时器4.Enabled = true;
			结束计时器4.AutoReset = true;
			if (this.新郎.预备申请仪式计时器 != null)
			{
				this.新郎.预备申请仪式计时器.Enabled = false;
				this.新郎.预备申请仪式计时器.Close();
				this.新郎.预备申请仪式计时器.Dispose();
			}
		}

		public bool 是否在线()
		{
			if (新郎.Client != null && 新郎.Client.Running && 新娘.Client != null)
			{
				return 新娘.Client.Running;
			}
			return false;
		}

		public void 整场时间结束事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 10;
			if ((int)整场结束时间.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			Wedding value;
			try
			{
				if (FLD_MAP == 9101)
				{
					World.龙赡殿是否在使用中 = false;
				}
				else if (FLD_MAP == 9001)
				{
					World.华婚殿是否在使用中 = false;
				}
				else if (FLD_MAP == 9201)
				{
					World.圣礼殿是否在使用中 = false;
				}
				if (结束计时器4 != null)
				{
					结束计时器4.Enabled = false;
					结束计时器4.Close();
					结束计时器4.Dispose();
				}
				if (World.婚礼list.TryGetValue(FLD_MAP, out value))
				{
					World.婚礼list.Remove(FLD_MAP);
				}
				Form1.WriteLine(1, "[" + 婚宴厅名 + "]婚礼全部结束[" + 新郎.UserName + "][ " + 新娘.UserName + "]");
				Dispose();
			}
			catch
			{
				if (FLD_MAP == 9101)
				{
					World.龙赡殿是否在使用中 = false;
				}
				else if (FLD_MAP == 9001)
				{
					World.华婚殿是否在使用中 = false;
				}
				else if (FLD_MAP == 9201)
				{
					World.圣礼殿是否在使用中 = false;
				}
				if (结束计时器4 != null)
				{
					结束计时器4.Enabled = false;
					结束计时器4.Close();
					结束计时器4.Dispose();
				}
				if (World.婚礼list.TryGetValue(FLD_MAP, out value))
				{
					World.婚礼list.Remove(FLD_MAP);
				}
				Dispose();
			}
			finally
			{
				if (FLD_MAP == 9101)
				{
					World.龙赡殿是否在使用中 = false;
				}
				else if (FLD_MAP == 9001)
				{
					World.华婚殿是否在使用中 = false;
				}
				else if (FLD_MAP == 9201)
				{
					World.圣礼殿是否在使用中 = false;
				}
				if (结束计时器4 != null)
				{
					结束计时器4.Enabled = false;
					结束计时器4.Close();
					结束计时器4.Dispose();
				}
				if (World.婚礼list.TryGetValue(FLD_MAP, out value))
				{
					World.婚礼list.Remove(FLD_MAP);
				}
				Dispose();
			}
		}

		private void 清空行走状态(Players play)
		{
			try
			{
				if (play.GetAddState(601101))
				{
					play.追加状态列表[601101].时间结束事件();
				}
				if (play.GetAddState(601102))
				{
					play.追加状态列表[601102].时间结束事件();
				}
				if (play.GetAddState(601103))
				{
					play.追加状态列表[601103].时间结束事件();
				}
				if (play.GetAddState(1001101))
				{
					play.追加状态列表[1001101].时间结束事件();
				}
				if (play.GetAddState(1001102))
				{
					play.追加状态列表[1001102].时间结束事件();
				}
				if (play.GetAddState(1001201))
				{
					play.追加状态列表[1001201].时间结束事件();
				}
				if (play.GetAddState(1001202))
				{
					play.追加状态列表[1001202].时间结束事件();
				}
				if (play.GetAddState(1001202))
				{
					play.追加状态列表[1001202].时间结束事件();
				}
				play.行走状态id = 1;
			}
			catch
			{
			}
		}

		public void 准备时间结束事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 6;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				int num4;
				num4 = (int)kssj.Subtract(DateTime.Now).TotalSeconds;
				num2 = 0;
				if (num4 <= 0)
				{
					num2 = 16;
					婚礼进程 = 1;
					num2 = 13;
				}
				kssjint = num4;
				World.发送公告((num4 + 59) / 60 + "NhýÞng phuìt sau," + 新郎.UserName + "võìi" + 新娘.UserName + "LêÒ cýõi ðýõòc tôÒ chýìc taòi !move tuyetcuoi " + 婚宴厅名);
				num2 = 15;
				if (kssjint <= 0)
				{
					num2 = 11;
					num2 = 14;
					if (是否在线())
					{
						enumerator = World.allConnectedChars.Values.GetEnumerator();
						num2 = 9;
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
								if (players.Player_FLD_Map == FLD_MAP)
								{
									num2 = 3;
									清空行走状态(players);
									players.情侣提示(74, 新郎.UserName, 新娘.UserName);
									num2 = 0;
								}
							}
							num2 = 6;
							num2 = 4;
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
						num2 = 23;
						if (FLD_MAP == 9201)
						{
							num2 = 18;
							新郎.Move(-59f, 53f, 15f, 9201);
							新娘.Move(-48f, -104f, 15f, 9201);
							num2 = 5;
						}
						else
						{
							num2 = 4;
							if (FLD_MAP == 9101)
							{
								num2 = 19;
								新郎.Move(5f, -170f, 15f, 9101);
								新娘.Move(-5f, 137f, 15f, 9101);
								num2 = 21;
							}
							else
							{
								num2 = 8;
								if (FLD_MAP == 9001)
								{
									num2 = 7;
									新郎.Move(-10f, 33f, 15f, 9001);
									新娘.Move(10f, -101f, 15f, 9001);
									num2 = 22;
								}
							}
						}
						num3 = 100;
						num2 = 12;
						if (FLD_MAP != 9001)
						{
							num2 = 1;
							num2 = 24;
							if (FLD_MAP != 9101)
							{
								goto IL_03ab;
							}
							num2 = 20;
						}
						num3 = 80;
						num2 = 17;
						goto IL_03ab;
					}
					num2 = 6;
					准备计时器.Enabled = false;
					准备计时器.Close();
					准备计时器.Dispose();
					eval_g = DateTime.Now.AddSeconds(9.0);
					结束计时器1 = new System.Timers.Timer(3000.0);
					结束计时器1.Elapsed += 时间结束事件1;
					结束计时器1.Enabled = true;
					结束计时器1.AutoReset = true;
					num2 = 10;
				}
				goto IL_0466;
				IL_03ab:
				新郎.GameMessage("Buổi lễ chính thức bắt đầu. Vui lòng dừng plug-in trong lễ cưới và không sử dụng chuột và bàn phím 。", 6, "Ông già dưới trăng ");
				新娘.GameMessage("Buổi lễ chính thức bắt đầu. Vui lòng dừng plug-in trong lễ cưới và không sử dụng chuột và bàn phím 。", 6, "Ông già dưới trăng ");
				婚礼进程 = 1;
				准备计时器.Enabled = false;
				准备计时器.Close();
				准备计时器.Dispose();
				eval_g = DateTime.Now.AddSeconds(num3);
				开始计时器 = new System.Timers.Timer(5000.0);
				开始计时器.Elapsed += 开始时间结束事件;
				开始计时器.Enabled = true;
				开始计时器.AutoReset = true;
				num2 = 3;
				goto IL_0466;
				IL_0466:
				num2 = 2;
			}
			catch
			{
			}
		}

		public void 开始时间结束事件(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				int num2;
				num2 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				TimeSpan timeSpan;
				timeSpan = eval_g.Subtract(DateTime.Now);
				num = 10;
				int num3;
				num3 = 10;
				while ((int)timeSpan.TotalSeconds <= 0)
				{
					num = 3;
					num3 = 3;
					bool flag;
					flag = true;
					while (true)
					{
						IL_034e:
						num = 11;
						num3 = 11;
						bool flag2;
						flag2 = true;
						while (true)
						{
							if (是否在线())
							{
								婚礼进程 = 2;
								enumerator = World.allConnectedChars.Values.GetEnumerator();
								num = 0;
								num3 = 0;
								bool flag3;
								flag3 = true;
								while (true)
								{
									IL_007a:
									try
									{
										num = 3;
										while (true)
										{
											num = 5;
											if (!enumerator.MoveNext())
											{
												break;
											}
											players = enumerator.Current;
											num = 4;
											if (players.Player_FLD_Map == FLD_MAP)
											{
												num = 6;
												清空行走状态(players);
												players.情侣提示(75, 新郎.UserName, 新娘.UserName);
												num = 2;
											}
										}
										num = 0;
										num = 1;
									}
									finally
									{
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 0:
												break;
											default:
												if (enumerator != null)
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												enumerator.Dispose();
												num = 0;
												continue;
											}
											break;
										}
									}
									num2 = 30;
									num = 2;
									num3 = 2;
									while (true)
									{
										switch ((FLD_MAP == 9101) ? 6 : 8)
										{
										case 1:
											return;
										case 11:
											break;
										case 0:
											goto IL_007a;
										default:
											timeSpan = eval_g.Subtract(DateTime.Now);
											num = 10;
											num3 = 10;
											goto IL_035c;
										case 6:
											num2 = 35;
											num = 5;
											num3 = 5;
											goto case 5;
										case 8:
											if (FLD_MAP == 9001)
											{
												num = 12;
												num3 = 12;
												goto case 12;
											}
											goto case 5;
										case 12:
											num2 = 30;
											num = 7;
											num3 = 7;
											goto case 5;
										case 5:
										case 7:
											开始计时器.Enabled = false;
											开始计时器.Close();
											开始计时器.Dispose();
											eval_g = DateTime.Now.AddSeconds(num2);
											新娘入场计时器 = new System.Timers.Timer(3000.0);
											新娘入场计时器.Elapsed += 新娘入场时间结束事件;
											新娘入场计时器.Enabled = true;
											新娘入场计时器.AutoReset = true;
											num = 4;
											num3 = 4;
											goto end_IL_035c;
										case 2:
											continue;
										case 13:
											goto IL_02b3;
										case 3:
											goto IL_034e;
										case 10:
											goto IL_035c;
										case 4:
										case 9:
											goto end_IL_035c;
										}
										break;
									}
									break;
								}
								continue;
							}
							num = 13;
							num3 = 13;
							goto IL_02b3;
							IL_02b3:
							开始计时器.Enabled = false;
							开始计时器.Close();
							开始计时器.Dispose();
							eval_g = DateTime.Now.AddSeconds(9.0);
							结束计时器1 = new System.Timers.Timer(3000.0);
							结束计时器1.Elapsed += 时间结束事件1;
							结束计时器1.Enabled = true;
							结束计时器1.AutoReset = true;
							num = 9;
							num3 = 9;
							break;
						}
						break;
					}
					break;
					continue;
					end_IL_035c:
					break;
					IL_035c:;
				}
				num = 1;
				num3 = 1;
			}
			catch
			{
			}
		}

		public void 新娘入场时间结束事件(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				TimeSpan timeSpan;
				timeSpan = eval_g.Subtract(DateTime.Now);
				num = 7;
				if ((int)timeSpan.TotalSeconds <= 0)
				{
					num = 0;
					num = 3;
					if (!是否在线())
					{
						num = 1;
						新娘入场计时器.Enabled = false;
						新娘入场计时器.Close();
						新娘入场计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(9.0);
						结束计时器1 = new System.Timers.Timer(3000.0);
						结束计时器1.Elapsed += 时间结束事件1;
						结束计时器1.Enabled = true;
						结束计时器1.AutoReset = true;
						num = 6;
					}
					else
					{
						婚礼进程 = 3;
						enumerator = World.allConnectedChars.Values.GetEnumerator();
						num = 4;
						try
						{
							num = 6;
							while (true)
							{
								num = 3;
								if (!enumerator.MoveNext())
								{
									break;
								}
								players = enumerator.Current;
								num = 4;
								if (players.Player_FLD_Map == FLD_MAP)
								{
									num = 5;
									清空行走状态(players);
									players.情侣提示(76, 新郎.UserName, 新娘.UserName);
									num = 0;
								}
							}
							num = 2;
							num = 1;
						}
						finally
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								default:
									if (enumerator != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									enumerator.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						新娘入场计时器.Enabled = false;
						新娘入场计时器.Close();
						新娘入场计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(60.0);
						致辞计时器 = new System.Timers.Timer(3000.0);
						致辞计时器.Elapsed += 致辞时间结束事件;
						致辞计时器.Enabled = true;
						致辞计时器.AutoReset = true;
						num = 5;
					}
				}
				num = 2;
			}
			catch
			{
			}
		}

		public void 致辞时间结束事件(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				TimeSpan timeSpan;
				timeSpan = eval_g.Subtract(DateTime.Now);
				num = 7;
				if ((int)timeSpan.TotalSeconds <= 0)
				{
					num = 0;
					num = 3;
					if (!是否在线())
					{
						num = 1;
						致辞计时器.Enabled = false;
						致辞计时器.Close();
						致辞计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(9.0);
						结束计时器1 = new System.Timers.Timer(3000.0);
						结束计时器1.Elapsed += 时间结束事件1;
						结束计时器1.Enabled = true;
						结束计时器1.AutoReset = true;
						num = 6;
					}
					else
					{
						婚礼进程 = 4;
						enumerator = World.allConnectedChars.Values.GetEnumerator();
						num = 4;
						try
						{
							num = 6;
							while (true)
							{
								num = 3;
								if (!enumerator.MoveNext())
								{
									break;
								}
								players = enumerator.Current;
								num = 4;
								if (players.Player_FLD_Map == FLD_MAP)
								{
									num = 5;
									清空行走状态(players);
									players.情侣提示(77, 新郎.UserName, 新娘.UserName, 1);
									num = 0;
								}
							}
							num = 2;
							num = 1;
						}
						finally
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								default:
									if (enumerator != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									enumerator.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						致辞计时器.Enabled = false;
						致辞计时器.Close();
						致辞计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(60.0);
						提问新郎计时器 = new System.Timers.Timer(1000.0);
						提问新郎计时器.Elapsed += 提问新郎时间结束事件;
						提问新郎计时器.Enabled = true;
						提问新郎计时器.AutoReset = true;
						num = 5;
					}
				}
				num = 2;
			}
			catch
			{
			}
		}

		public void 提问新郎时间结束事件(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				num = 8;
				IEnumerator<Players> enumerator;
				enumerator = null;
				IEnumerator<Players> enumerator2;
				enumerator2 = null;
				TimeSpan timeSpan;
				timeSpan = default(TimeSpan);
				Players players;
				players = null;
				IEnumerator<Players> enumerator3;
				enumerator3 = null;
				Players players2;
				players2 = null;
				IEnumerator<Players> enumerator4;
				enumerator4 = null;
				Players players3;
				players3 = null;
				Players players4;
				players4 = null;
				if (!是否在线())
				{
					num = 9;
					提问新郎计时器.Enabled = false;
					提问新郎计时器.Close();
					提问新郎计时器.Dispose();
					eval_g = DateTime.Now.AddSeconds(9.0);
					结束计时器1 = new System.Timers.Timer(3000.0);
					结束计时器1.Elapsed += 时间结束事件1;
					结束计时器1.Enabled = true;
					结束计时器1.AutoReset = true;
					num = 11;
				}
				else
				{
					num = 10;
					if (新郎.证婚人提问答案 == 1)
					{
						num = 19;
						婚礼进程 = 5;
						enumerator = World.allConnectedChars.Values.GetEnumerator();
						num = 14;
						try
						{
							num = 5;
							while (true)
							{
								num = 2;
								if (!enumerator.MoveNext())
								{
									break;
								}
								players2 = enumerator.Current;
								num = 4;
								if (players2.Player_FLD_Map == FLD_MAP)
								{
									num = 1;
									清空行走状态(players2);
									players2.情侣提示(77, 新郎.UserName, 新娘.UserName, 2);
									num = 6;
								}
							}
							num = 3;
							num = 0;
						}
						finally
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									break;
								case 0:
									enumerator.Dispose();
									num = 1;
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
						提问新郎计时器.Enabled = false;
						提问新郎计时器.Close();
						提问新郎计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(60.0);
						提问新娘计时器 = new System.Timers.Timer(1000.0);
						提问新娘计时器.Elapsed += 提问新娘时间结束事件;
						提问新娘计时器.Enabled = true;
						提问新娘计时器.AutoReset = true;
						num = 1;
					}
					else
					{
						num = 16;
						if (新郎.证婚人提问答案 == 0)
						{
							num = 7;
							婚礼进程 = 11;
							enumerator3 = World.allConnectedChars.Values.GetEnumerator();
							num = 15;
							try
							{
								num = 5;
								while (true)
								{
									num = 1;
									if (!enumerator3.MoveNext())
									{
										break;
									}
									players = enumerator3.Current;
									num = 6;
									if (players.Player_FLD_Map == FLD_MAP)
									{
										num = 4;
										清空行走状态(players);
										players.情侣提示(83, 新郎.UserName, 新娘.UserName);
										num = 3;
									}
								}
								num = 2;
								num = 0;
							}
							finally
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										break;
									case 0:
										enumerator3.Dispose();
										num = 1;
										continue;
									default:
										if (enumerator3 != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									break;
								}
							}
							提问新郎计时器.Enabled = false;
							提问新郎计时器.Close();
							提问新郎计时器.Dispose();
							eval_g = DateTime.Now.AddSeconds(60.0);
							结束计时器3 = new System.Timers.Timer(3000.0);
							结束计时器3.Elapsed += 时间结束事件3;
							结束计时器3.Enabled = true;
							结束计时器3.AutoReset = true;
							num = 18;
						}
						else
						{
							timeSpan = eval_g.Subtract(DateTime.Now);
							num = 6;
							if ((int)timeSpan.TotalSeconds <= 0)
							{
								num = 12;
								num = 5;
								if (新郎.证婚人提问答案 == 2)
								{
									num = 17;
									enumerator2 = World.allConnectedChars.Values.GetEnumerator();
									num = 0;
									try
									{
										num = 1;
										while (true)
										{
											num = 2;
											if (!enumerator2.MoveNext())
											{
												break;
											}
											players4 = enumerator2.Current;
											num = 4;
											if (players4.Player_FLD_Map == FLD_MAP)
											{
												num = 5;
												清空行走状态(players4);
												players4.情侣提示(77, 新郎.UserName, 新娘.UserName, 2);
												num = 0;
											}
										}
										num = 6;
										num = 3;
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
												enumerator2.Dispose();
												num = 2;
												continue;
											default:
												if (enumerator2 != null)
												{
													num = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
									提问新郎计时器.Enabled = false;
									提问新郎计时器.Close();
									提问新郎计时器.Dispose();
									eval_g = DateTime.Now.AddSeconds(60.0);
									提问新娘计时器 = new System.Timers.Timer(1000.0);
									提问新娘计时器.Elapsed += 提问新娘时间结束事件;
									提问新娘计时器.Enabled = true;
									提问新娘计时器.AutoReset = true;
									num = 4;
								}
								else
								{
									婚礼进程 = 11;
									enumerator4 = World.allConnectedChars.Values.GetEnumerator();
									num = 2;
									try
									{
										num = 1;
										while (true)
										{
											num = 2;
											if (!enumerator4.MoveNext())
											{
												break;
											}
											players3 = enumerator4.Current;
											num = 4;
											if (players3.Player_FLD_Map == FLD_MAP)
											{
												num = 5;
												清空行走状态(players3);
												players3.情侣提示(83, 新郎.UserName, 新娘.UserName);
												num = 0;
											}
										}
										num = 6;
										num = 3;
									}
									finally
									{
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 1:
												break;
											case 0:
												enumerator4.Dispose();
												num = 1;
												continue;
											default:
												if (enumerator4 != null)
												{
													num = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
									提问新娘计时器.Enabled = false;
									提问新娘计时器.Close();
									提问新娘计时器.Dispose();
									eval_g = DateTime.Now.AddSeconds(60.0);
									结束计时器3 = new System.Timers.Timer(3000.0);
									结束计时器3.Elapsed += 时间结束事件3;
									结束计时器3.Enabled = true;
									结束计时器3.AutoReset = true;
									num = 3;
								}
							}
						}
					}
				}
				num = 13;
			}
			catch
			{
			}
		}

		public void 提问新娘时间结束事件(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				num = 19;
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				IEnumerator<Players> enumerator2;
				enumerator2 = null;
				Players players2;
				players2 = null;
				TimeSpan timeSpan;
				timeSpan = default(TimeSpan);
				IEnumerator<Players> enumerator3;
				enumerator3 = null;
				Players players3;
				players3 = null;
				IEnumerator<Players> enumerator4;
				enumerator4 = null;
				Players players4;
				players4 = null;
				if (!是否在线())
				{
					num = 1;
					提问新娘计时器.Enabled = false;
					提问新娘计时器.Close();
					提问新娘计时器.Dispose();
					eval_g = DateTime.Now.AddSeconds(9.0);
					结束计时器1 = new System.Timers.Timer(3000.0);
					结束计时器1.Elapsed += 时间结束事件1;
					结束计时器1.Enabled = true;
					结束计时器1.AutoReset = true;
					num = 4;
				}
				else
				{
					num = 13;
					if (新娘.证婚人提问答案 == 1)
					{
						num = 0;
						婚礼进程 = 6;
						enumerator4 = World.allConnectedChars.Values.GetEnumerator();
						num = 7;
						try
						{
							num = 0;
							while (true)
							{
								num = 1;
								if (!enumerator4.MoveNext())
								{
									break;
								}
								players3 = enumerator4.Current;
								num = 4;
								if (players3.Player_FLD_Map == FLD_MAP)
								{
									num = 9;
									清空行走状态(players3);
									players3.情侣提示(78, 新郎.UserName, 新娘.UserName);
									num = 5;
									if (players3.GetAddState(242))
									{
										num = 2;
										players3.追加状态列表[242].时间结束事件();
										num = 8;
									}
									追加状态类 value;
									value = new 追加状态类(players3, 3600000, 242, 0);
									players3.追加状态列表.Add(242, value);
									players3.状态效果(242, 1, 1, 3600000);
									players3.FLD_人物_追加_攻击 += 15;
									players3.FLD_人物_追加_防御 += 15;
									players3.人物追加最大_HP += 300;
									players3.人物追加最大_MP += 300;
									players3.FLD_人物_追加_经验百分比 += 0.2;
									players3.FLD_结婚礼物_追加_属性石 = 1;
									players3.更新武功和状态();
									players3.更新HP_MP_SP();
									num = 6;
								}
							}
							num = 7;
							num = 3;
						}
						finally
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								default:
									if (enumerator4 != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									enumerator4.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						颁发婚礼奖励();
						新郎.更新人物数据(新郎);
						新娘.更新人物数据(新娘);
						新娘.更新广播人物数据();
						新郎.更新广播人物数据();
						提问新娘计时器.Enabled = false;
						提问新娘计时器.Close();
						提问新娘计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(25.0);
						回答结果计时器 = new System.Timers.Timer(3000.0);
						回答结果计时器.Elapsed += 回答时间结束事件;
						回答结果计时器.Enabled = true;
						回答结果计时器.AutoReset = true;
						num = 3;
					}
					else
					{
						num = 12;
						if (新娘.证婚人提问答案 == 0)
						{
							num = 6;
							婚礼进程 = 11;
							enumerator2 = World.allConnectedChars.Values.GetEnumerator();
							num = 15;
							try
							{
								num = 5;
								while (true)
								{
									num = 6;
									if (!enumerator2.MoveNext())
									{
										break;
									}
									players2 = enumerator2.Current;
									num = 0;
									if (players2.Player_FLD_Map == FLD_MAP)
									{
										num = 1;
										清空行走状态(players2);
										players2.情侣提示(83, 新郎.UserName, 新娘.UserName);
										num = 4;
									}
								}
								num = 2;
								num = 3;
							}
							finally
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										break;
									case 1:
										enumerator2.Dispose();
										num = 2;
										continue;
									default:
										if (enumerator2 != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									break;
								}
							}
							提问新娘计时器.Enabled = false;
							提问新娘计时器.Close();
							提问新娘计时器.Dispose();
							eval_g = DateTime.Now.AddSeconds(60.0);
							结束计时器3 = new System.Timers.Timer(3000.0);
							结束计时器3.Elapsed += 时间结束事件3;
							结束计时器3.Enabled = true;
							结束计时器3.AutoReset = true;
							num = 14;
						}
						else
						{
							timeSpan = eval_g.Subtract(DateTime.Now);
							num = 8;
							if ((int)timeSpan.TotalSeconds <= 0)
							{
								num = 10;
								num = 9;
								if (新娘.证婚人提问答案 == 2)
								{
									num = 11;
									enumerator3 = World.allConnectedChars.Values.GetEnumerator();
									num = 2;
									try
									{
										num = 5;
										while (true)
										{
											num = 0;
											if (!enumerator3.MoveNext())
											{
												break;
											}
											players4 = enumerator3.Current;
											num = 4;
											if (players4.Player_FLD_Map == FLD_MAP)
											{
												num = 6;
												清空行走状态(players4);
												players4.情侣提示(78, 新郎.UserName, 新娘.UserName);
												num = 2;
											}
										}
										num = 1;
										num = 3;
									}
									finally
									{
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 0:
												break;
											default:
												if (enumerator3 != null)
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												enumerator3.Dispose();
												num = 0;
												continue;
											}
											break;
										}
									}
									颁发婚礼奖励();
									提问新娘计时器.Enabled = false;
									提问新娘计时器.Close();
									提问新娘计时器.Dispose();
									eval_g = DateTime.Now.AddSeconds(25.0);
									回答结果计时器 = new System.Timers.Timer(3000.0);
									回答结果计时器.Elapsed += 回答时间结束事件;
									回答结果计时器.Enabled = true;
									回答结果计时器.AutoReset = true;
									num = 5;
								}
								else
								{
									婚礼进程 = 11;
									enumerator = World.allConnectedChars.Values.GetEnumerator();
									num = 16;
									try
									{
										num = 5;
										while (true)
										{
											num = 0;
											if (!enumerator.MoveNext())
											{
												break;
											}
											players = enumerator.Current;
											num = 4;
											if (players.Player_FLD_Map == FLD_MAP)
											{
												num = 6;
												清空行走状态(players);
												players.情侣提示(83, 新郎.UserName, 新娘.UserName);
												num = 2;
											}
										}
										num = 1;
										num = 3;
									}
									finally
									{
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 0:
												break;
											default:
												if (enumerator != null)
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												enumerator.Dispose();
												num = 0;
												continue;
											}
											break;
										}
									}
									提问新娘计时器.Enabled = false;
									提问新娘计时器.Close();
									提问新娘计时器.Dispose();
									eval_g = DateTime.Now.AddSeconds(60.0);
									结束计时器3 = new System.Timers.Timer(3000.0);
									结束计时器3.Elapsed += 时间结束事件3;
									结束计时器3.Enabled = true;
									结束计时器3.AutoReset = true;
									num = 18;
								}
							}
						}
					}
				}
				num = 17;
			}
			catch
			{
			}
		}

		public void 回答时间结束事件(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				TimeSpan timeSpan;
				timeSpan = eval_g.Subtract(DateTime.Now);
				num = 0;
				if ((int)timeSpan.TotalSeconds <= 0)
				{
					num = 6;
					num = 3;
					if (!是否在线())
					{
						num = 7;
						回答结果计时器.Enabled = false;
						回答结果计时器.Close();
						回答结果计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(9.0);
						结束计时器1 = new System.Timers.Timer(3000.0);
						结束计时器1.Elapsed += 时间结束事件1;
						结束计时器1.Enabled = true;
						结束计时器1.AutoReset = true;
						num = 4;
					}
					else
					{
						婚礼进程 = 7;
						enumerator = World.allConnectedChars.Values.GetEnumerator();
						num = 1;
						try
						{
							num = 1;
							while (true)
							{
								num = 5;
								if (!enumerator.MoveNext())
								{
									break;
								}
								players = enumerator.Current;
								num = 6;
								if (players.Player_FLD_Map == FLD_MAP)
								{
									num = 3;
									清空行走状态(players);
									players.情侣提示(79, 新郎.UserName, 新娘.UserName);
									num = 0;
								}
							}
							num = 2;
							num = 4;
						}
						finally
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								default:
									if (enumerator != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									enumerator.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						回答结果计时器.Enabled = false;
						回答结果计时器.Close();
						回答结果计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(10.0);
						交换戒指计时器 = new System.Timers.Timer(1000.0);
						交换戒指计时器.Elapsed += 交换戒指时间结束事件;
						交换戒指计时器.Enabled = true;
						交换戒指计时器.AutoReset = true;
						num = 5;
					}
				}
				num = 2;
			}
			catch
			{
			}
		}

		public void 交换戒指时间结束事件(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				TimeSpan timeSpan;
				timeSpan = eval_g.Subtract(DateTime.Now);
				num = 0;
				if ((int)timeSpan.TotalSeconds <= 0)
				{
					num = 6;
					num = 3;
					if (!是否在线())
					{
						num = 7;
						交换戒指计时器.Enabled = false;
						交换戒指计时器.Close();
						交换戒指计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(9.0);
						结束计时器1 = new System.Timers.Timer(3000.0);
						结束计时器1.Elapsed += 时间结束事件1;
						结束计时器1.Enabled = true;
						结束计时器1.AutoReset = true;
						num = 4;
					}
					else
					{
						婚礼进程 = 8;
						enumerator = World.allConnectedChars.Values.GetEnumerator();
						num = 1;
						try
						{
							num = 1;
							while (true)
							{
								num = 5;
								if (!enumerator.MoveNext())
								{
									break;
								}
								players = enumerator.Current;
								num = 6;
								if (players.Player_FLD_Map == FLD_MAP)
								{
									num = 3;
									清空行走状态(players);
									players.情侣提示(80, 新郎.UserName, 新娘.UserName);
									num = 0;
								}
							}
							num = 2;
							num = 4;
						}
						finally
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								default:
									if (enumerator != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									enumerator.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						交换戒指计时器.Enabled = false;
						交换戒指计时器.Close();
						交换戒指计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(10.0);
						酬谢嘉宾计时器 = new System.Timers.Timer(1000.0);
						酬谢嘉宾计时器.Elapsed += 酬谢嘉宾时间结束事件;
						酬谢嘉宾计时器.Enabled = true;
						酬谢嘉宾计时器.AutoReset = true;
						num = 5;
					}
				}
				num = 2;
			}
			catch
			{
			}
		}

		public void 酬谢嘉宾时间结束事件(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				int num2;
				num2 = 0;
				TimeSpan timeSpan;
				timeSpan = eval_g.Subtract(DateTime.Now);
				num = 8;
				if ((int)timeSpan.TotalSeconds <= 0)
				{
					num = 3;
					num = 0;
					if (!是否在线())
					{
						num = 1;
						酬谢嘉宾计时器.Enabled = false;
						酬谢嘉宾计时器.Close();
						酬谢嘉宾计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(9.0);
						结束计时器1 = new System.Timers.Timer(3000.0);
						结束计时器1.Elapsed += 时间结束事件1;
						结束计时器1.Enabled = true;
						结束计时器1.AutoReset = true;
						num = 4;
					}
					else
					{
						婚礼进程 = 9;
						enumerator = World.allConnectedChars.Values.GetEnumerator();
						num = 9;
						try
						{
							num = 4;
							while (true)
							{
								num = 1;
								if (!enumerator.MoveNext())
								{
									break;
								}
								players = enumerator.Current;
								num = 0;
								if (players.Player_FLD_Map == FLD_MAP)
								{
									num = 3;
									清空行走状态(players);
									players.情侣提示(81, 新郎.UserName, 新娘.UserName);
									num = 5;
								}
							}
							num = 2;
							num = 6;
						}
						finally
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									break;
								case 1:
									enumerator.Dispose();
									num = 2;
									continue;
								default:
									if (enumerator != null)
									{
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 30;
						num = 5;
						if (FLD_MAP == 9101)
						{
							num = 2;
							num2 = 35;
							num = 6;
						}
						酬谢嘉宾计时器.Enabled = false;
						酬谢嘉宾计时器.Close();
						酬谢嘉宾计时器.Dispose();
						eval_g = DateTime.Now.AddSeconds(num2);
						结束计时器1 = new System.Timers.Timer(3000.0);
						结束计时器1.Elapsed += 时间结束事件1;
						结束计时器1.Enabled = true;
						结束计时器1.AutoReset = true;
						num = 7;
					}
				}
				num = 10;
			}
			catch
			{
			}
		}

		public void 时间结束事件1(object sender, ElapsedEventArgs e)
		{
			try
			{
				int num;
				num = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				TimeSpan timeSpan;
				timeSpan = eval_g.Subtract(DateTime.Now);
				num = 2;
				if ((int)timeSpan.TotalSeconds <= 0)
				{
					num = 1;
					婚礼进程 = 10;
					enumerator = World.allConnectedChars.Values.GetEnumerator();
					num = 0;
					try
					{
						num = 4;
						while (true)
						{
							num = 1;
							if (!enumerator.MoveNext())
							{
								break;
							}
							players = enumerator.Current;
							num = 0;
							if (players.Player_FLD_Map == FLD_MAP)
							{
								num = 3;
								清空行走状态(players);
								players.情侣提示(82, 新郎.UserName, 新娘.UserName);
								num = 5;
							}
						}
						num = 2;
						num = 6;
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							case 1:
								enumerator.Dispose();
								num = 2;
								continue;
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					结束计时器1.Enabled = false;
					结束计时器1.Close();
					结束计时器1.Dispose();
					eval_g = DateTime.Now.AddMinutes(2.0);
					结束计时器2 = new System.Timers.Timer(5000.0);
					结束计时器2.Elapsed += 时间结束事件2;
					结束计时器2.Enabled = true;
					结束计时器2.AutoReset = true;
					num = 3;
				}
				num = 4;
			}
			catch
			{
			}
		}

		public void 时间结束事件2(object sender, ElapsedEventArgs e)
		{
			try
			{
				if ((int)eval_g.Subtract(DateTime.Now).TotalSeconds <= 0)
				{
					婚礼进程 = 11;
					结束计时器2.Enabled = false;
					结束计时器2.Close();
					结束计时器2.Dispose();
					Dispose();
				}
			}
			catch
			{
			}
		}

		public void 时间结束事件3(object sender, ElapsedEventArgs e)
		{
			try
			{
				结束计时器3.Enabled = false;
				结束计时器3.Close();
				结束计时器3.Dispose();
				Dispose();
			}
			catch
			{
			}
		}

		public void 颁发婚礼奖励()
		{
			int num;
			num = 15;
			try
			{
				物品类 物品类;
				物品类 = null;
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
				物品类 物品类2;
				物品类2 = 新郎.得到包裹物品(1000000416);
				if (物品类2 != null)
				{
					新郎.减去物品(物品类2.物品位置, 1);
				}
				物品类 = 新娘.得到包裹物品(1000000416);
				if (物品类 != null)
				{
					新娘.减去物品(物品类.物品位置, 1);
				}
				num2 = 新郎.得到包裹空位(新郎);
				if (num2 != -1)
				{
					新郎.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000415), num2, Buffer.GetBytes(1), new byte[56]);
				}
				num3 = 新郎.得到包裹空位(新郎);
				if (num3 != -1)
				{
					新郎.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000200), num3, Buffer.GetBytes(1), new byte[56]);
				}
				num4 = 新郎.得到包裹空位(新郎);
				if (num4 != -1)
				{
					新郎.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000213), num4, Buffer.GetBytes(1), new byte[56]);
				}
				num6 = 新娘.得到包裹空位(新娘);
				if (num6 != -1)
				{
					新娘.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000415), num6, Buffer.GetBytes(1), new byte[56]);
				}
				num5 = 新娘.得到包裹空位(新娘);
				if (num5 != -1)
				{
					新娘.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000200), num5, Buffer.GetBytes(1), new byte[56]);
				}
				num7 = 新娘.得到包裹空位(新娘);
				if (num7 != -1)
				{
					新娘.增加物品(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000213), num7, Buffer.GetBytes(1), new byte[56]);
				}
				DateTime now;
				now = DateTime.Now;
				新郎.FLD_结婚纪念日 = now;
				新娘.FLD_结婚纪念日 = now;
				新郎.是否已婚 = 1;
				新娘.是否已婚 = 1;
				新郎.婚戒刻字 = 新娘.UserName + ",我爱你一生一世!!!";
				新娘.婚戒刻字 = 新郎.UserName + ",我爱你一生一世!!!";
			}
			catch
			{
			}
		}

		public void Dispose()
		{
			try
			{
				int num;
				num = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				int num2;
				num2 = 0;
				婚礼进程 = 0;
				新郎.婚礼地图 = 0;
				新郎.婚礼入场券 = 0;
				新郎.婚礼模式 = 0;
				新娘.婚礼地图 = 0;
				新娘.婚礼入场券 = 0;
				新娘.婚礼模式 = 0;
				num = 39;
				if (准备计时器 != null)
				{
					num = 2;
					准备计时器.Enabled = false;
					准备计时器.Close();
					准备计时器.Dispose();
					num = 1;
				}
				num = 18;
				if (开始计时器 != null)
				{
					num = 23;
					开始计时器.Enabled = false;
					开始计时器.Close();
					开始计时器.Dispose();
					num = 22;
				}
				num = 28;
				if (新娘入场计时器 != null)
				{
					num = 32;
					新娘入场计时器.Enabled = false;
					新娘入场计时器.Close();
					新娘入场计时器.Dispose();
					num = 29;
				}
				num = 11;
				if (致辞计时器 != null)
				{
					num = 14;
					致辞计时器.Enabled = false;
					致辞计时器.Close();
					致辞计时器.Dispose();
					num = 4;
				}
				num = 35;
				if (提问新娘计时器 != null)
				{
					num = 3;
					提问新娘计时器.Enabled = false;
					提问新娘计时器.Close();
					提问新娘计时器.Dispose();
					num = 13;
				}
				num = 25;
				if (提问新郎计时器 != null)
				{
					num = 31;
					提问新郎计时器.Enabled = false;
					提问新郎计时器.Close();
					提问新郎计时器.Dispose();
					num = 15;
				}
				num = 26;
				if (回答结果计时器 != null)
				{
					num = 7;
					回答结果计时器.Enabled = false;
					回答结果计时器.Close();
					回答结果计时器.Dispose();
					num = 21;
				}
				num = 16;
				if (交换戒指计时器 != null)
				{
					num = 17;
					交换戒指计时器.Enabled = false;
					交换戒指计时器.Close();
					交换戒指计时器.Dispose();
					num = 19;
				}
				num = 6;
				if (酬谢嘉宾计时器 != null)
				{
					num = 40;
					酬谢嘉宾计时器.Enabled = false;
					酬谢嘉宾计时器.Close();
					酬谢嘉宾计时器.Dispose();
					num = 8;
				}
				num = 38;
				if (结束计时器1 != null)
				{
					num = 10;
					结束计时器1.Enabled = false;
					结束计时器1.Close();
					结束计时器1.Dispose();
					num = 37;
				}
				num = 36;
				if (结束计时器2 != null)
				{
					num = 0;
					结束计时器2.Enabled = false;
					结束计时器2.Close();
					结束计时器2.Dispose();
					num = 12;
				}
				num = 34;
				if (结束计时器3 != null)
				{
					num = 33;
					结束计时器3.Enabled = false;
					结束计时器3.Close();
					结束计时器3.Dispose();
					num = 9;
				}
				num = 30;
				Wedding value;
				if (World.婚礼list.TryGetValue(FLD_MAP, out value))
				{
					num = 27;
					World.婚礼list.Remove(FLD_MAP);
					num = 20;
				}
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				num = 24;
				try
				{
					num = 2;
					while (true)
					{
						num = 5;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players = enumerator.Current;
						num2 = RNG.Next(1, 30);
						num = 1;
						if (players.Player_FLD_Map == FLD_MAP)
						{
							num = 0;
							int num3;
							num3 = RNG.Next(1, 30);
							players.Move(num2, num3, 15f, 101);
							num = 6;
						}
					}
					num = 4;
					num = 3;
				}
				finally
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						default:
							if (enumerator != null)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							enumerator.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				num = 5;
			}
			catch
			{
			}
		}
	}
}
