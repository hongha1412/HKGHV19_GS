using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	public class 仙魔战循环公告 : IDisposable
	{
		private System.Timers.Timer 时间1;

		private DateTime kssj;

		private int kssjint;

		public 仙魔战循环公告()
		{
			int num;
			num = 3;
			try
			{
				kssj = DateTime.Now.AddMinutes(3.0);
				时间1 = new System.Timers.Timer(20000.0);
				时间1.Elapsed += 时间结束事件1;
				时间1.Enabled = true;
				时间1.AutoReset = true;
				时间结束事件1(null, null);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "仙魔战循环公告 出错：" + ex);
			}
		}

		public void 时间结束事件1(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 19;
			try
			{
				int num2;
				num2 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				int num3;
				num3 = (int)kssj.Subtract(DateTime.Now).TotalSeconds;
				num2 = 2;
				if (num3 <= 0)
				{
					num2 = 5;
					num3 = 0;
					num2 = 3;
				}
				kssjint = num3;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				num2 = 0;
				try
				{
					num2 = 8;
					int num4;
					num4 = 8;
					bool flag;
					flag = true;
					bool flag3;
					flag3 = true;
					while (true)
					{
						IL_0069:
						num2 = 1;
						num4 = 1;
						bool flag2;
						flag2 = true;
						bool flag4;
						flag4 = true;
						while (true)
						{
							IL_0078:
							if (enumerator.MoveNext())
							{
								players = enumerator.Current;
								num2 = 3;
								num4 = 3;
								while (true)
								{
									switch ((players.Player_FLD_Map == 801) ? 5 : 4)
									{
									case 13:
										break;
									default:
										goto IL_0069;
									case 1:
										goto IL_0078;
									case 4:
										if (players.Player_Job_leve < 2)
										{
											goto IL_0069;
										}
										num2 = 9;
										num4 = 9;
										goto case 9;
									case 5:
										players.发送势力战快开始消息(kssjint);
										players.发送势力战开始倒计时(kssjint);
										num2 = 7;
										num4 = 7;
										goto IL_0069;
									case 9:
										num2 = 11;
										num4 = 11;
										goto case 11;
									case 11:
										if (players.Player_FLD_Map == 801)
										{
											goto IL_0069;
										}
										num2 = 10;
										num4 = 10;
										goto case 10;
									case 10:
										num2 = 0;
										num4 = 0;
										goto case 0;
									case 0:
										if (players.是否拒绝势力战 != 0)
										{
											goto IL_0069;
										}
										num2 = 2;
										num4 = 2;
										goto case 2;
									case 2:
										players.发送势力战系统封包(1, 1, 2);
										num2 = 12;
										num4 = 12;
										goto IL_0069;
									case 3:
										continue;
									case 6:
										goto IL_01bf;
									}
									break;
								}
								break;
							}
							num2 = 6;
							num4 = 6;
							goto IL_01bf;
							IL_01bf:
							num2 = 13;
							num4 = 13;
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
				num2 = 4;
				if (kssjint <= 0)
				{
					num2 = 6;
					Dispose();
					num2 = 1;
				}
				num2 = 7;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "仙魔战循环公告 时间结束事件1 出错：" + ex);
			}
		}

		public void Dispose()
		{
			try
			{
				if (时间1 != null)
				{
					时间1.Enabled = false;
					时间1.Close();
					时间1.Dispose();
					时间1 = null;
				}
				if (World.仙魔战公告 != null)
				{
					World.仙魔战公告 = null;
				}
			}
			catch
			{
			}
		}
	}
}
