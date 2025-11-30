using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	public class 异口同声 : IDisposable
	{
		private DateTime dateTime_0;

		private DateTime dateTime_1;

		private int int_0;

		private System.Timers.Timer timer_0;

		private System.Timers.Timer timer_1;

		public 异口同声()
		{
			int num;
			num = 15;
			try
			{
				if (World.jlMsg == 1)
				{
					Form1.WriteLine(0, "异口同声-");
				}
				dateTime_0 = DateTime.Now.AddMinutes(5.0);
				timer_0 = new System.Timers.Timer(60000.0);
				timer_0.Elapsed += 时间结束事件1;
				timer_0.Enabled = true;
				timer_0.AutoReset = true;
				时间结束事件1(null, null);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "异口同声 异口同声 出错：" + ex);
			}
		}

		public void Dispose()
		{
			int num;
			num = 18;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "异口同声-Dispose");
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
			World.ykts = null;
			World.异口同声活动是否开启 = 0;
		}

		public void 时间结束事件1(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 14;
			int num2;
			num2 = 0;
			num2 = 0;
			if (World.jlMsg == 1)
			{
				num2 = 3;
				Form1.WriteLine(0, "异口同声时间结束事件1");
				num2 = 1;
			}
			num2 = 2;
			try
			{
				int_0 = (int)dateTime_0.Subtract(DateTime.Now).TotalSeconds;
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				num2 = 1;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 0;
						if (!enumerator.MoveNext())
						{
							break;
						}
						Players current;
						current = enumerator.Current;
						current.GameMessage("Vẫn từ đầu " + int_0 / 60 + "phút 。", 10, "đồng thanh ");
						current.THONG_BA0_HE_THONG_Gg("Vui loÌng vaÌo cýÒa sôÒ troÌ truyêòn [" + World.异口同声内容 + "]。baòn nhâòn ðýõòc buff biì âÒn!");
						num2 = 4;
					}
					num2 = 3;
					num2 = 2;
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
							if (enumerator != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							enumerator.Dispose();
							num2 = 1;
							continue;
						}
						break;
					}
				}
				num2 = 0;
				if (int_0 <= 0)
				{
					num2 = 3;
					World.异口同声活动是否开启 = 1;
					timer_0.Enabled = false;
					timer_0.Close();
					timer_0.Dispose();
					dateTime_1 = DateTime.Now.AddMinutes(World.异口同声结束时间);
					timer_1 = new System.Timers.Timer(World.异口同声结束时间 * 60000);
					timer_1.Elapsed += 时间结束事件2;
					timer_1.Enabled = true;
					timer_1.AutoReset = true;
					num2 = 4;
				}
				num2 = 2;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "异口同声 时间结束事件1 出错：" + ex);
			}
		}

		public void 时间结束事件2(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 5;
			int num2;
			num2 = 0;
			num2 = 0;
			IEnumerator<Players> enumerator;
			enumerator = null;
			if (World.jlMsg == 1)
			{
				num2 = 3;
				Form1.WriteLine(0, "异口同声时间结束事件2");
				num2 = 1;
			}
			num2 = 2;
			try
			{
				int num3;
				num3 = (int)dateTime_1.Subtract(DateTime.Now).TotalSeconds;
				num2 = 1;
				if (num3 <= 0)
				{
					num2 = 4;
					timer_1.Enabled = false;
					timer_1.Close();
					timer_1.Dispose();
					enumerator = World.allConnectedChars.Values.GetEnumerator();
					num2 = 0;
					try
					{
						num2 = 1;
						while (true)
						{
							num2 = 0;
							if (!enumerator.MoveNext())
							{
								break;
							}
							Players current;
							current = enumerator.Current;
							current.THONG_BA0_HE_THONG_Gg("Sýò kiêòn ðôÌng loaòt kêìt thuìc, caìc baòn chuì yì ðoìn xem thông baìo tiêìp theo nheì！");
							num2 = 4;
						}
						num2 = 3;
						num2 = 2;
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
								if (enumerator != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num2 = 1;
								continue;
							}
							break;
						}
					}
					Dispose();
					num2 = 3;
				}
				num2 = 2;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "异口同声 时间结束事件2 出错：" + ex);
			}
		}
	}
}
