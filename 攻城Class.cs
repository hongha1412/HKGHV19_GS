using RxjhServer;
using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Timers;

public class Class_TLC : IDisposable
{
	private System.Timers.Timer 时间1;

	private System.Timers.Timer 攻城中每分钟执行;

	private System.Timers.Timer 时间2;

	private DateTime 天魔攻城准备时间;

	private DateTime 天魔攻城总时间;

	private int 开始倒计时;

	private int 申请人物数量;

	private int 申请人物数量2;

	public Class_TLC()
	{
		int num;
		num = 13;
		try
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "EventClass-");
			}
			World.攻城战list.Clear();
			天魔攻城准备时间 = DateTime.Now.AddMinutes(1.0);
			World.攻城战进程 = 1;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.Player_FLD_Map == 42001)
				{
					value.发送势力战开始倒计时(开始倒计时);
					value.天魔神宫Display图标(value, World.申请攻城人物列表.Count);
				}
				else if (value.TEN_BANG_DANG != string.Empty && value.Player_FLD_Map != 42001)
				{
					value.发送天魔神宫邀请();
				}
			}
			时间1 = new System.Timers.Timer(4000.0);
			时间1.Elapsed += 时间结束事件1;
			时间1.Enabled = true;
			时间1.AutoReset = true;
			时间结束事件1(null, null);
			World.天魔神宫大门是否死亡 = 0;
			World.添加天魔怪物(16431, 57f, 470f, 42001, 0);
			Thread.Sleep(1000);
			World.添加天魔怪物(16430, -430f, -393f, 42001, 0);
			Thread.Sleep(1000);
			World.添加天魔怪物(16435, -435f, 523f, 42001, 0);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "攻城战      EventClass      出错：" + ex);
		}
	}

	public void 时间结束事件1(object sender, ElapsedEventArgs e)
	{
		int num;
		num = 11;
		int num2;
		num2 = 0;
		num2 = 0;
		IEnumerator<Players> enumerator;
		enumerator = null;
		IEnumerator<Players> enumerator2;
		enumerator2 = null;
		Players players;
		players = null;
		Players players2;
		players2 = null;
		if (World.jlMsg == 1)
		{
			num2 = 2;
			Form1.WriteLine(0, "EventClass_时间结束事件1");
			num2 = 3;
		}
		num2 = 1;
		try
		{
			TimeSpan timeSpan;
			timeSpan = 天魔攻城准备时间.Subtract(DateTime.Now);
			int num3;
			num3 = (int)timeSpan.TotalSeconds;
			int minutes;
			minutes = timeSpan.Minutes;
			num2 = 5;
			if (num3 <= 0)
			{
				num2 = 0;
				World.攻城战进程 = 2;
				num3 = 0;
				num2 = 8;
			}
			开始倒计时 = num3;
			enumerator = World.allConnectedChars.Values.GetEnumerator();
			num2 = 2;
			try
			{
				num2 = 3;
				while (true)
				{
					num2 = 1;
					if (!enumerator.MoveNext())
					{
						break;
					}
					players = enumerator.Current;
					num2 = 0;
					if (players.Player_FLD_Map == 42001)
					{
						num2 = 4;
						players.发送势力战开始倒计时(开始倒计时);
						players.天魔神宫Display图标(players, World.申请攻城人物列表.Count);
						num2 = 5;
					}
				}
				num2 = 2;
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
			num2 = 7;
			if (开始倒计时 <= 0)
			{
				num2 = 6;
				时间1.Enabled = false;
				时间1.Close();
				时间1.Dispose();
				World.攻城战进程 = 3;
				enumerator2 = World.allConnectedChars.Values.GetEnumerator();
				num2 = 1;
				try
				{
					num2 = 3;
					while (true)
					{
						num2 = 0;
						if (!enumerator2.MoveNext())
						{
							break;
						}
						players2 = enumerator2.Current;
						num2 = 1;
						if (players2.Player_FLD_Map == 42001)
						{
							num2 = 2;
							players2.切换PK模式(2);
							players2.天魔神宫开始消息();
							num2 = 5;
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
				天魔攻城总时间 = DateTime.Now.AddMinutes(10.0);
				攻城中每分钟执行 = new System.Timers.Timer(4000.0);
				攻城中每分钟执行.Elapsed += 时间结束事件2;
				攻城中每分钟执行.Enabled = true;
				攻城中每分钟执行.AutoReset = true;
				时间结束事件2(null, null);
				num2 = 3;
			}
			num2 = 4;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "攻城战      时间结束事件1      出错：" + ex);
		}
	}

	public void 时间结束事件2(object sender, ElapsedEventArgs e)
	{
		int num;
		num = 5;
		int num2;
		num2 = 0;
		num2 = 1;
		int num3;
		num3 = 0;
		IEnumerator<Players> enumerator;
		enumerator = null;
		Players players;
		players = null;
		Players players2;
		players2 = null;
		if (World.jlMsg == 1)
		{
			num2 = 0;
			Form1.WriteLine(0, "EventClass_时间结束事件2");
			num2 = 2;
		}
		num2 = 3;
		try
		{
			TimeSpan timeSpan;
			timeSpan = 天魔攻城总时间.Subtract(DateTime.Now);
			int minutes;
			minutes = timeSpan.Minutes;
			int num4;
			num4 = (int)timeSpan.TotalSeconds;
			IEnumerator<Players> enumerator2;
			enumerator2 = World.allConnectedChars.Values.GetEnumerator();
			num2 = 2;
			try
			{
				num2 = 3;
				while (true)
				{
					num2 = 8;
					if (!enumerator2.MoveNext())
					{
						break;
					}
					players = enumerator2.Current;
					num2 = 4;
					if (players.Player_FLD_Map == 42101)
					{
						num2 = 0;
						players.天魔神宫Display图标(players, World.申请攻城人物列表.Count);
						num2 = 6;
						if (World.天魔神宫雕像是否死亡 == 1)
						{
							num2 = 1;
							World.天魔神宫雕像击杀添加怪物();
							World.天魔神宫雕像是否死亡 = 0;
							num2 = 2;
						}
					}
				}
				num2 = 7;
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
			num2 = 1;
			if (num4 <= 0)
			{
				num2 = 5;
				攻城中每分钟执行.Enabled = false;
				攻城中每分钟执行.Close();
				攻城中每分钟执行.Dispose();
				World.攻城战进程 = 4;
				更新城主信息();
				num3 = 0;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				num2 = 0;
				try
				{
					num2 = 8;
					while (true)
					{
						num2 = 6;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players2 = enumerator.Current;
						num2 = 1;
						if (players2.Player_FLD_Map == 42001)
						{
							num2 = 2;
							players2.天魔神宫守城胜利结束包(players2);
							num2 = 0;
							if (num3 == 0)
							{
								num2 = 4;
								players2.加载攻城数据();
								num3 = 1;
								num2 = 7;
							}
						}
					}
					num2 = 5;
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
				攻城结束奖励();
				Dispose();
				num2 = 3;
			}
			num2 = 4;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "攻城战 时间结束事件2  出错：" + ex);
		}
	}

	public void 更新城主信息()
	{
		DateTime now;
		now = DateTime.Now;
		DateTime now2;
		now2 = DateTime.Now;
		DBA.ExeSqlCommand($"UPDATE 攻城城主 SET 攻城奖励时间='{DateTime.Now.AddDays(2.0)}'");
		DBA.ExeSqlCommand($"UPDATE 攻城城主 SET 攻城时间='{now2}' ");
	}

	public void 攻城结束奖励()
	{
		int num;
		num = 2;
		int num2;
		num2 = 0;
		IEnumerator<Players> enumerator;
		enumerator = World.allConnectedChars.Values.GetEnumerator();
		try
		{
			num2 = 3;
			Players players;
			players = null;
			Dictionary<int, 攻城数据>.ValueCollection.Enumerator enumerator2;
			enumerator2 = default(Dictionary<int, 攻城数据>.ValueCollection.Enumerator);
			攻城数据 攻城数据;
			攻城数据 = null;
			while (true)
			{
				num2 = 2;
				if (!enumerator.MoveNext())
				{
					break;
				}
				players = enumerator.Current;
				enumerator2 = World.攻城数据list.Values.GetEnumerator();
				num2 = 1;
				try
				{
					num2 = 11;
					while (true)
					{
						num2 = 7;
						if (!enumerator2.MoveNext())
						{
							break;
						}
						攻城数据 = enumerator2.Current;
						num2 = 9;
						if (players.Player_FLD_Map != 42001)
						{
							continue;
						}
						num2 = 3;
						num2 = 1;
						if (攻城数据.行会名字 == players.TEN_BANG_DANG)
						{
							num2 = 0;
							num2 = 10;
							if (players.追加状态列表.ContainsKey(1008002169))
							{
								num2 = 12;
								players.追加状态列表[1008002169].时间结束事件();
								num2 = 6;
							}
							追加状态类 追加状态类;
							追加状态类 = new 追加状态类(players, 172800000, 1008002169, 1);
							players.追加状态列表.Add(追加状态类.FLD_PID, 追加状态类);
							players.状态效果(BitConverter.GetBytes(1008002169), 1, 172800000);
							players.Player_WuXun += 2000;
							players.查百宝阁元宝数();
							players.检察元宝数据(50, 1);
							players.计算人物基本数据();
							players.更新武功和状态();
							players.更新HP_MP_SP();
							RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "攻城战获得", 1, 50);
							players.保存元宝数据();
							players.GameMessage("Hệ thống thưởng cho mỗi người chiến thắng trong một trận chiến bao vây " + 2000 + "Wuxun ", 10, "Phần thưởng nhắc nhở ");
							players.GameMessage("Hệ thống thưởng cho mỗi người chiến thắng trong một trận chiến bao vây " + 50 + "Thỏi ", 10, "Phần thưởng nhắc nhở ");
							num2 = 4;
						}
						else
						{
							players.Player_WuXun += 500;
							players.查百宝阁元宝数();
							players.检察元宝数据(10, 1);
							players.计算人物基本数据();
							players.更新武功和状态();
							players.更新HP_MP_SP();
							players.保存元宝数据();
							RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "攻城战获得", 1, 50);
							players.GameMessage("Hệ thống thưởng cho mỗi người tham gia trong một cuộc chiến bao vây " + 500 + "Wuxun ", 10, "Phần thưởng nhắc nhở ");
							players.GameMessage("Hệ thống thưởng cho mỗi người chiến thắng trong một trận chiến bao vây " + 10 + "Thỏi ", 10, "Phần thưởng nhắc nhở ");
							num2 = 8;
						}
					}
					num2 = 5;
					num2 = 2;
				}
				finally
				{
					((IDisposable)enumerator2).Dispose();
				}
			}
			num2 = 0;
			num2 = 4;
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

	public void Dispose()
	{
		int num;
		num = 3;
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "EventClass-Dispose");
		}
		World.攻城战进程 = 0;
		申请人物数量2 = 0;
		申请人物数量 = 0;
		World.DelNpc(42001, 16431);
		Thread.Sleep(500);
		World.DelNpc(42001, 16430);
		Thread.Sleep(1000);
		World.DelNpc(42001, 16435);
		if (时间1 != null)
		{
			时间1.Enabled = false;
			时间1.Close();
			时间1.Dispose();
		}
		if (攻城中每分钟执行 != null)
		{
			攻城中每分钟执行.Enabled = false;
			攻城中每分钟执行.Close();
			攻城中每分钟执行.Dispose();
		}
		if (时间2 != null)
		{
			时间2.Enabled = false;
			时间2.Close();
			时间2.Dispose();
		}
		World.申请攻城人物列表.Clear();
		World.攻城战list.Clear();
		World.攻城 = null;
	}
}
