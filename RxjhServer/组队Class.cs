using RxjhServer.HelperTools;
using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	public class 组队Class : IDisposable
	{
		public List<Players> list_0 = new List<Players>();

		public ThreadSafeDictionary<int, Players> 队员列表;

		private ThreadSafeDictionary<string, 离线队员> 已退出队员列表;

		public string 队长Name;

		public int 组队id;

		public Players 邀请人;

		public Players 队长;

		public int 队伍级别;

		public bool 红包;

		public int 红包时间;

		public int 道具分配规则;

		public int 当前分配;

		public System.Timers.Timer 自动Display;

		private int 发送邀请组队计数;

		public 组队Class(Players 队长_)
		{
			自动Display = new System.Timers.Timer(3000.0);
			自动Display.Elapsed += 自动Display事件;
			自动Display.AutoReset = true;
			队长Name = 队长_.UserName;
			队长 = 队长_;
			队员列表 = new ThreadSafeDictionary<int, Players>();
			队员列表.Add(队长_.UserSessionID, 队长_);
			当前分配 = 0;
			道具分配规则 = 2;
			红包 = false;
			红包时间 = 0;
			队伍级别 = 队长_.Player_Level;
			已退出队员列表 = new ThreadSafeDictionary<string, 离线队员>();
		}

		~组队Class()
		{
		}

		public Players 得到对应队员(int int_0)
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
				enumerator = 队员列表.Values.GetEnumerator();
				try
				{
					num2 = 0;
					Players players;
					players = null;
					Players players2;
					players2 = null;
					while (true)
					{
						num2 = 1;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players2 = enumerator.Current;
						num2 = 3;
						if (int_0 != num3)
						{
							num3++;
							num2 = 4;
							continue;
						}
						num2 = 6;
						players = players2;
						num2 = 2;
						return players;
					}
					num2 = 5;
					num2 = 7;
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
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "获取对应队员   出错!" + ex.Message);
			}
			return null;
		}

		public void Dispose()
		{
			int num;
			num = 6;
			try
			{
				int num2;
				num2 = 0;
				num2 = 12;
				IEnumerator<Players> enumerator;
				enumerator = null;
				if (已退出队员列表 != null)
				{
					num2 = 11;
					已退出队员列表.Clear();
					num2 = 6;
				}
				num2 = 4;
				组队Class value;
				if (World.W组队.TryGetValue(组队id, out value))
				{
					num2 = 7;
					World.W组队.Remove(组队id);
					num2 = 1;
				}
				num2 = 9;
				if (队员列表 != null)
				{
					num2 = 8;
					enumerator = 队员列表.Values.GetEnumerator();
					num2 = 15;
					try
					{
						num2 = 2;
						while (true)
						{
							num2 = 1;
							if (!enumerator.MoveNext())
							{
								break;
							}
							Players current;
							current = enumerator.Current;
							current.解散组队提示();
							current.组队id = 0;
							current.组队阶段 = 0;
							current.夫妻组队中 = false;
							num2 = 0;
						}
						num2 = 4;
						num2 = 3;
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
				}
				num2 = 13;
				if (队员列表 != null)
				{
					num2 = 0;
					队员列表.Clear();
					num2 = 2;
				}
				num2 = 3;
				if (自动Display != null)
				{
					num2 = 5;
					自动Display.Enabled = false;
					自动Display.Close();
					自动Display.Dispose();
					自动Display = null;
					num2 = 10;
				}
				邀请人 = null;
				list_0 = null;
				队伍级别 = 0;
				红包 = false;
				红包时间 = 0;
				num2 = 14;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "组队类   Dispose   出错!" + ex.Message);
			}
			finally
			{
				if (list_0 != null)
				{
					list_0.Clear();
					list_0 = null;
				}
				if (队员列表 != null)
				{
					队员列表.Dispose();
					队员列表 = null;
				}
				if (已退出队员列表 != null)
				{
					已退出队员列表.Dispose();
					已退出队员列表 = null;
				}
				if (World.W组队.ContainsKey(组队id))
				{
					World.W组队.Remove(组队id);
				}
				if (自动Display != null)
				{
					自动Display.Enabled = false;
					自动Display.Close();
					自动Display.Dispose();
					自动Display = null;
				}
				邀请人 = null;
				队伍级别 = 0;
				红包 = false;
				红包时间 = 0;
			}
		}

		private void 自动Display事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 7;
			try
			{
				int num2;
				num2 = 0;
				num2 = 9;
				List<string> list;
				list = null;
				IEnumerator<离线队员> enumerator;
				enumerator = null;
				string text;
				text = null;
				List<string>.Enumerator enumerator2;
				enumerator2 = default(List<string>.Enumerator);
				Players players;
				players = null;
				离线队员 离线队员;
				离线队员 = null;
				IEnumerator<Players> enumerator3;
				enumerator3 = null;
				Players players2;
				players2 = null;
				Players players3;
				players3 = null;
				List<Players>.Enumerator enumerator4;
				enumerator4 = default(List<Players>.Enumerator);
				if (队员列表 != null)
				{
					num2 = 15;
					num2 = 28;
					if (队员列表.Count <= 1)
					{
						num2 = 16;
						Dispose();
						num2 = 25;
						goto IL_08a9;
					}
				}
				发送邀请组队计数++;
				num2 = 13;
				if (发送邀请组队计数 >= 15)
				{
					num2 = 6;
					发送邀请组队计数 = 0;
					num2 = 1;
					if (已退出队员列表 != null)
					{
						num2 = 14;
						num2 = 0;
						if (已退出队员列表.Count > 0)
						{
							num2 = 30;
							list = new List<string>();
							enumerator = 已退出队员列表.Values.GetEnumerator();
							num2 = 24;
							try
							{
								num2 = 25;
								while (true)
								{
									num2 = 12;
									if (!enumerator.MoveNext())
									{
										break;
									}
									离线队员 = enumerator.Current;
									players = World.FindPlayerByName(离线队员.UserName);
									num2 = 9;
									if (players == null)
									{
										continue;
									}
									num2 = 10;
									num2 = 24;
									if (离线队员.组队id == 组队id)
									{
										num2 = 4;
										num2 = 26;
										if (!队长.Check_Radius_Player(1000, players))
										{
											continue;
										}
										num2 = 0;
										num2 = 2;
										if (players.组队阶段 == 0)
										{
											num2 = 7;
											num2 = 8;
											if (队员列表.Count < 8)
											{
												num2 = 27;
												num2 = 18;
												if (players.组队id == 0)
												{
													num2 = 11;
													byte[] array;
													array = Converter.hexStringToByte("AA5528002C0130000600010001002D010000000000000000000000000000000000000000000000000000000055AA");
													System.Buffer.BlockCopy(Buffer.GetBytes(队长.UserSessionID), 0, array, 4, 2);
													System.Buffer.BlockCopy(Buffer.GetBytes(players.UserSessionID), 0, array, 14, 2);
													队长.发送组队(array, array.Length);
													num2 = 20;
													continue;
												}
											}
										}
										num2 = 1;
										if (players.组队阶段 == 1)
										{
											num2 = 16;
											byte[] array2;
											array2 = Converter.hexStringToByte("AA5512002C013200040001002C01000000000000000055AA");
											System.Buffer.BlockCopy(Buffer.GetBytes(队长.UserSessionID), 0, array2, 4, 2);
											System.Buffer.BlockCopy(Buffer.GetBytes(队长.UserSessionID), 0, array2, 12, 2);
											队长.本人取消组队(array2, array2.Length);
											num2 = 14;
											continue;
										}
										num2 = 13;
										if (players.组队阶段 == 2)
										{
											num2 = 21;
											num2 = 6;
											if (!list.Contains(players.Userid))
											{
												num2 = 3;
												list.Add(players.Userid);
												num2 = 19;
											}
										}
									}
									else
									{
										num2 = 5;
										if (!list.Contains(players.Userid))
										{
											num2 = 15;
											list.Add(players.Userid);
											num2 = 17;
										}
									}
								}
								num2 = 22;
								num2 = 23;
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
							if (list.Count > 0)
							{
								num2 = 2;
								enumerator2 = list.GetEnumerator();
								num2 = 26;
								try
								{
									num2 = 1;
									while (true)
									{
										num2 = 2;
										if (!enumerator2.MoveNext())
										{
											break;
										}
										text = enumerator2.Current;
										num2 = 6;
										离线队员 value3;
										if (已退出队员列表.TryGetValue(text, out value3))
										{
											num2 = 5;
											已退出队员列表.Remove(text);
											num2 = 0;
										}
									}
									num2 = 3;
									num2 = 4;
								}
								finally
								{
									((IDisposable)enumerator2).Dispose();
								}
							}
							list.Clear();
							num2 = 19;
						}
					}
				}
				num2 = 20;
				if (红包)
				{
					num2 = 27;
					红包时间 -= 3000;
					num2 = 31;
					if (红包时间 <= 0)
					{
						num2 = 5;
						红包 = false;
						红包时间 = 0;
						num2 = 7;
					}
				}
				else
				{
					红包 = false;
					红包时间 = 0;
					num2 = 3;
				}
				num2 = 17;
				Players value2;
				if (队员列表 != null)
				{
					num2 = 21;
					enumerator3 = 队员列表.Values.GetEnumerator();
					num2 = 10;
					try
					{
						num2 = 19;
						int num3;
						num3 = 19;
						bool flag;
						flag = true;
						bool flag3;
						flag3 = true;
						while (true)
						{
							IL_049e:
							num2 = 13;
							num3 = 13;
							bool flag2;
							flag2 = true;
							bool flag4;
							flag4 = true;
							while (true)
							{
								IL_04af:
								if (enumerator3.MoveNext())
								{
									players2 = enumerator3.Current;
									num2 = 8;
									num3 = 8;
									while (true)
									{
										switch (World.allConnectedChars.TryGetValue(players2.UserSessionID, out value2) ? 6 : 0)
										{
										case 10:
											break;
										default:
											goto IL_049e;
										case 13:
											goto IL_04af;
										case 0:
											if (list_0 == null)
											{
												goto IL_049e;
											}
											num2 = 24;
											num3 = 24;
											goto case 24;
										case 6:
											players2.Display队员();
											num2 = 2;
											num3 = 2;
											goto case 2;
										case 2:
											if (红包)
											{
												num2 = 4;
												num3 = 4;
												goto case 4;
											}
											goto IL_0733;
										case 4:
											num2 = 21;
											num3 = 21;
											goto case 21;
										case 21:
											if (红包时间 > 0)
											{
												num2 = 12;
												num3 = 12;
												goto case 12;
											}
											goto IL_0733;
										case 12:
											num2 = 14;
											num3 = 14;
											goto case 14;
										case 14:
											if (players2.追加状态列表 == null)
											{
												goto IL_049e;
											}
											num2 = 9;
											num3 = 9;
											goto case 9;
										case 9:
											num2 = 1;
											num3 = 1;
											goto case 1;
										case 1:
											if (players2.GetAddState(1000000050))
											{
												goto IL_049e;
											}
											num2 = 5;
											num3 = 5;
											goto case 5;
										case 5:
										{
											追加状态类 追加状态类;
											追加状态类 = new 追加状态类(players2, 红包时间, 1000000050, 0);
											players2.追加状态列表.Add(追加状态类.FLD_PID, 追加状态类);
											players2.状态效果(Buffer.GetBytes(1000000050), 1, 红包时间);
											num2 = 18;
											num3 = 18;
											goto IL_049e;
										}
										case 11:
											if (players2.追加状态列表 == null)
											{
												goto IL_049e;
											}
											num2 = 20;
											num3 = 20;
											goto case 20;
										case 20:
											num2 = 3;
											num3 = 3;
											goto case 3;
										case 3:
											if (!players2.GetAddState(1000000050))
											{
												goto IL_049e;
											}
											num2 = 7;
											num3 = 7;
											goto case 7;
										case 7:
											players2.追加状态列表[1000000050].时间结束事件();
											num2 = 23;
											num3 = 23;
											goto IL_049e;
										case 24:
											num2 = 16;
											num3 = 16;
											goto case 16;
										case 16:
											if (list_0.Contains(players2))
											{
												goto IL_049e;
											}
											num2 = 15;
											num3 = 15;
											goto case 15;
										case 15:
											list_0.Add(players2);
											num2 = 17;
											num3 = 17;
											goto IL_049e;
										case 8:
											continue;
										case 22:
											goto IL_0755;
											IL_0733:
											num2 = 11;
											num3 = 11;
											goto case 11;
										}
										break;
									}
									break;
								}
								num2 = 22;
								num3 = 22;
								goto IL_0755;
								IL_0755:
								num2 = 10;
								num3 = 10;
								break;
							}
							break;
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
								enumerator3.Dispose();
								num2 = 2;
								continue;
							default:
								if (enumerator3 != null)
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
				num2 = 11;
				if (list_0 != null)
				{
					num2 = 4;
					enumerator4 = list_0.GetEnumerator();
					num2 = 8;
					try
					{
						num2 = 0;
						while (true)
						{
							num2 = 2;
							if (!enumerator4.MoveNext())
							{
								break;
							}
							players3 = enumerator4.Current;
							num2 = 1;
							if (队员列表 != null)
							{
								num2 = 8;
								num2 = 6;
								if (队员列表.TryGetValue(players3.UserSessionID, out value2))
								{
									num2 = 7;
									队员列表.Remove(players3.UserSessionID);
									players3.组队id = 0;
									players3.组队阶段 = 0;
									num2 = 3;
								}
							}
						}
						num2 = 5;
						num2 = 4;
					}
					finally
					{
						((IDisposable)enumerator4).Dispose();
					}
				}
				num2 = 12;
				if (list_0.Count > 0)
				{
					num2 = 18;
					list_0.Clear();
					num2 = 29;
				}
				goto IL_08a9;
				IL_08a9:
				num2 = 22;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "组队类   自动Display事件   出错!" + ex.Message);
			}
		}

		public void 委任队长(Players 本人, Players 新队长)
		{
			int num;
			num = 1;
			try
			{
				队长Name = 新队长.UserName;
				队长 = 新队长;
				IEnumerator<Players> enumerator;
				enumerator = 队员列表.Values.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Players current;
						current = enumerator.Current;
						current.委任队长提示(本人, 新队长);
						current.Display队员();
					}
				}
				finally
				{
					int num2;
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
			catch (Exception ex)
			{
				Form1.WriteLine(1, "组队类   委任队长   出错!" + ex.Message);
			}
		}

		public void 加入队员提示(Players 队员)
		{
			int num;
			num = 12;
			try
			{
				int num2;
				num2 = 0;
				num2 = 9;
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				IEnumerator<Players> enumerator2;
				enumerator2 = null;
				Players players2;
				players2 = null;
				if (队员.FLD_情侣.Length != 0)
				{
					num2 = 3;
					enumerator2 = 队员列表.Values.GetEnumerator();
					num2 = 6;
					try
					{
						num2 = 5;
						while (true)
						{
							num2 = 6;
							if (enumerator2.MoveNext())
							{
								players2 = enumerator2.Current;
								num2 = 2;
								if (players2.UserName == 队员.FLD_情侣)
								{
									num2 = 1;
									队员.夫妻组队中 = true;
									players2.夫妻组队中 = true;
									num2 = 4;
									break;
								}
								continue;
							}
							num2 = 3;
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
								enumerator2.Dispose();
								num2 = 1;
								continue;
							default:
								if (enumerator2 != null)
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
				enumerator = 队员列表.Values.GetEnumerator();
				num2 = 8;
				try
				{
					num2 = 7;
					while (true)
					{
						num2 = 4;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players = enumerator.Current;
						num2 = 0;
						if (队员 != players)
						{
							num2 = 3;
							players.加入组队提示(队员);
							队员.加入组队提示(players);
							num2 = 6;
						}
						players.Display队员();
						num2 = 1;
					}
					num2 = 5;
					num2 = 2;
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
				if (队员列表.Count >= 2)
				{
					num2 = 0;
					自动Display.Enabled = true;
					num2 = 10;
				}
				num2 = 1;
				离线队员 value;
				if (已退出队员列表.TryGetValue(队员.Userid, out value))
				{
					num2 = 7;
					已退出队员列表.Remove(队员.Userid);
					num2 = 5;
				}
				num2 = 4;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "组队类   加入队员提示   出错!" + ex.Message);
			}
		}

		public void 退出(Players 队员, int 退出ID)
		{
			int num;
			num = 11;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			try
			{
				num2 = 17;
				Players players;
				players = null;
				bool flag;
				flag = false;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players2;
				players2 = null;
				IEnumerator<Players> enumerator2;
				enumerator2 = null;
				IEnumerator<Players> enumerator3;
				enumerator3 = null;
				if (队员列表 != null)
				{
					num2 = 6;
					num2 = 9;
					Players value;
					if (队员列表.TryGetValue(队员.UserSessionID, out value))
					{
						num2 = 18;
						队员列表.Remove(队员.UserSessionID);
						num2 = 21;
						if (退出ID == 1)
						{
							num2 = 19;
							num2 = 27;
							if (队员列表.Count >= 2)
							{
								num2 = 15;
								num2 = 11;
								离线队员 value2;
								if (!已退出队员列表.TryGetValue(队员.Userid, out value2))
								{
									num2 = 4;
									ThreadSafeDictionary<string, 离线队员> threadSafeDictionary;
									threadSafeDictionary = 已退出队员列表;
									string userid;
									userid = 队员.Userid;
									离线队员 离线队员;
									离线队员 = new 离线队员();
									离线队员.组队id = 队员.组队id;
									离线队员.UserName = 队员.UserName;
									threadSafeDictionary.Add(userid, 离线队员);
									num2 = 14;
								}
							}
						}
					}
				}
				num2 = 22;
				if (队员.GetAddState(1000000050))
				{
					num2 = 1;
					队员.追加状态列表[1000000050].时间结束事件();
					num2 = 10;
				}
				num3 = 1;
				num2 = 24;
				if (队员.FLD_情侣.Length != 0)
				{
					num2 = 26;
					队员.夫妻组队中 = false;
					num3 = 3;
					num2 = 2;
					if (队员列表 != null)
					{
						num2 = 8;
						enumerator2 = 队员列表.Values.GetEnumerator();
						num2 = 20;
						try
						{
							num2 = 5;
							while (true)
							{
								num2 = 1;
								if (enumerator2.MoveNext())
								{
									players2 = enumerator2.Current;
									num3 = 4;
									num2 = 0;
									if (players2.UserName == 队员.FLD_情侣)
									{
										num2 = 6;
										num3 = 5;
										players2.夫妻组队中 = false;
										num3 = 6;
										num2 = 4;
										break;
									}
									continue;
								}
								num2 = 3;
								break;
							}
							num2 = 2;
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
					}
				}
				num3 = 7;
				num2 = 7;
				if (队员列表 != null)
				{
					num2 = 12;
					num2 = 0;
					if (队员列表.Count >= 2)
					{
						num2 = 23;
						num3 = 8;
						num2 = 3;
						if (!Buffer.IsEquals(队长Name, 队员.UserName))
						{
							num2 = 5;
							enumerator3 = 队员列表.Values.GetEnumerator();
							num2 = 16;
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
									Players current;
									current = enumerator3.Current;
									num3 = 9;
									current.退出组队提示(队员);
									num3 = 10;
									current.Display队员();
									num3 = 11;
									num2 = 1;
								}
								num2 = 3;
								num2 = 0;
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
										if (enumerator3 != null)
										{
											num2 = 1;
											continue;
										}
										break;
									case 1:
										enumerator3.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
						}
						else
						{
							flag = true;
							enumerator = 队员列表.Values.GetEnumerator();
							num2 = 25;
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
									num2 = 1;
									if (flag)
									{
										num2 = 7;
										num3 = 12;
										委任队长(队员, players);
										flag = false;
										num2 = 6;
									}
									num3 = 15;
									players.退出组队提示(队员);
									num3 = 16;
									num2 = 5;
								}
								num2 = 0;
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
						}
						goto IL_0402;
					}
				}
				num3 = 17;
				Dispose();
				num2 = 28;
				goto IL_0402;
				IL_0402:
				num3 = 18;
				队员.本人退出组队提示();
				num3 = 19;
				队员.组队id = 0;
				num3 = 20;
				队员.组队阶段 = 0;
				num2 = 13;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "组队类   退出   出错!" + num3 + "|" + ex.Message);
				logo.FileBugTxtLog("组队类   退出   出错!" + num3 + "|" + ex.Message);
			}
			finally
			{
				队员.组队id = 0;
				队员.组队阶段 = 0;
			}
		}
	}
}
