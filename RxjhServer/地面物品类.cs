using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	public class 地面物品类 : IDisposable
	{
		private System.Timers.Timer npcyd;

		public ThreadSafeDictionary<int, Players> PlayList;

		public long long_0;

		private DateTime _time;

		private 物品类 _物品;

		private byte[] _Byte_Item;

		private float _Rxjh_X;

		private float _Rxjh_Y;

		private float _Rxjh_Z;

		private int _Rxjh_Map;

		private Players _物品优先权;

		private int _物品来源;

		public DateTime time
		{
			get
			{
				return _time;
			}
			set
			{
				_time = value;
			}
		}

		public 物品类 物品
		{
			get
			{
				return _物品;
			}
			set
			{
				_物品 = value;
			}
		}

		public byte[] Byte_Item
		{
			get
			{
				return _Byte_Item;
			}
			set
			{
				_Byte_Item = value;
			}
		}

		public float Rxjh_X
		{
			get
			{
				return _Rxjh_X;
			}
			set
			{
				_Rxjh_X = value;
			}
		}

		public float Rxjh_Y
		{
			get
			{
				return _Rxjh_Y;
			}
			set
			{
				_Rxjh_Y = value;
			}
		}

		public float Rxjh_Z
		{
			get
			{
				return _Rxjh_Z;
			}
			set
			{
				_Rxjh_Z = value;
			}
		}

		public int Rxjh_Map
		{
			get
			{
				return _Rxjh_Map;
			}
			set
			{
				_Rxjh_Map = value;
			}
		}

		public Players 物品优先权
		{
			get
			{
				return _物品优先权;
			}
			set
			{
				_物品优先权 = value;
			}
		}

		public int 物品来源
		{
			get
			{
				return _物品来源;
			}
			set
			{
				_物品来源 = value;
			}
		}

		public 地面物品类()
		{
			PlayList = new ThreadSafeDictionary<int, Players>();
		}

		~地面物品类()
		{
		}

		public void Dispose()
		{
			try
			{
				if (npcyd != null)
				{
					npcyd.Enabled = false;
					npcyd.Close();
					npcyd.Dispose();
					npcyd = null;
				}
				if (PlayList != null)
				{
					PlayList.Clear();
					PlayList.Dispose();
				}
				PlayList = null;
				物品 = null;
				物品优先权 = null;
			}
			catch (Exception)
			{
			}
		}

		public 地面物品类(byte[] Byte_Item_, float float_0, float float_1, float float_2, int int_0, int 物品来源)
		{
			PlayList = new ThreadSafeDictionary<int, Players>();
			time = DateTime.Now;
			物品 = new 物品类(Byte_Item_);
			Byte_Item = Byte_Item_;
			long_0 = BitConverter.ToInt64(物品.得到全局ID(), 0);
			Rxjh_X = float_0;
			Rxjh_Y = float_1;
			Rxjh_Z = float_2;
			Rxjh_Map = int_0;
			this.物品来源 = 物品来源;
			npcyd = new System.Timers.Timer(10000.0);
			npcyd.Elapsed += npcydtheout2;
			npcyd.Enabled = true;
			npcyd.AutoReset = false;
		}

		public 地面物品类(byte[] Byte_Item_, float float_0, float float_1, float float_2, int int_0, Players name, int 物品来源)
		{
			PlayList = new ThreadSafeDictionary<int, Players>();
			物品优先权 = name;
			time = DateTime.Now;
			物品 = new 物品类(Byte_Item_);
			Byte_Item = Byte_Item_;
			long_0 = BitConverter.ToInt64(物品.得到全局ID(), 0);
			Rxjh_X = float_0;
			Rxjh_Y = float_1;
			Rxjh_Z = float_2;
			Rxjh_Map = int_0;
			this.物品来源 = 物品来源;
			npcyd = new System.Timers.Timer(10000.0);
			npcyd.Elapsed += npcydtheout2;
			npcyd.Enabled = true;
			npcyd.AutoReset = false;
		}

		public void npcydtheout()
		{
			int num;
			num = 1;
			try
			{
				if (npcyd != null)
				{
					npcyd.Enabled = false;
					npcyd.Close();
					npcyd.Dispose();
					npcyd = null;
				}
				World.ItmeTeM.Remove(long_0);
				获取范围玩家发送地面消失物品数据包();
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[6]
				{
					"物品消失 出错npcydtheout ：",
					Buffer.ToInt32(物品.得到全局ID(), 0).ToString(),
					" [",
					物品.得到物品名称(),
					"]",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
			finally
			{
				World.ItmeTeM.Remove(long_0);
				Dispose();
			}
		}

		public void npcydtheout2(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 0;
			try
			{
				if (npcyd != null)
				{
					npcyd.Enabled = false;
					npcyd.Close();
					npcyd.Dispose();
					npcyd = null;
				}
				World.ItmeTeM.Remove(long_0);
				获取范围玩家发送地面消失物品数据包();
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[6]
				{
					"物品消失 出错npcydtheout2 ：",
					BitConverter.ToInt64(物品.得到全局ID(), 0).ToString(),
					" [",
					物品.得到物品名称(),
					"]",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
			finally
			{
				World.ItmeTeM.Remove(long_0);
				Dispose();
			}
		}

		public void 获取范围玩家发送地面增加物品数据包()
		{
			int num;
			num = 4;
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						players = enumerator.Current;
						if (Check_Radius_Player(400, players))
						{
							players.获取复查范围地面物品();
						}
					}
				}
				finally
				{
					int num2;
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
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "获取范围玩家发送地面增加物品数据包 出错：" + ex);
			}
		}

		public void 获取范围玩家发送地面消失物品数据包()
		{
			int num;
			num = 17;
			try
			{
				int num2;
				num2 = 0;
				num2 = 1;
				if (PlayList != null)
				{
					num2 = 4;
					try
					{
						IEnumerator<Players> enumerator;
						enumerator = PlayList.Values.GetEnumerator();
						try
						{
							num2 = 2;
							while (true)
							{
								num2 = 3;
								if (!enumerator.MoveNext())
								{
									break;
								}
								Players current;
								current = enumerator.Current;
								current.获取复查范围地面物品();
								num2 = 1;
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
					catch (Exception ex)
					{
						Form1.WriteLine(1, "获取范围玩家发送地面消失物品数据包1 出错：" + ex);
					}
					num2 = 5;
					if (PlayList != null)
					{
						num2 = 0;
						PlayList.Clear();
						num2 = 3;
					}
				}
				num2 = 2;
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "获取范围玩家发送地面消失物品数据包3 出错：" + ex2);
			}
		}

		public bool Check_Radius_Player(int far_, Players Playe)
		{
			if (Playe.Player_FLD_Map != Rxjh_Map)
			{
				return false;
			}
			float num;
			num = Playe.人物坐标_X - Rxjh_X;
			float num2;
			num2 = Playe.人物坐标_Y - Rxjh_Y;
			return (double)(int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= (double)far_;
		}

		public static 地面物品类 GetItme(long long_1)
		{
			地面物品类 value;
			if (World.ItmeTeM.TryGetValue(long_1, out value))
			{
				return value;
			}
			return null;
		}
	}
}
