using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer
{
	public class NpcClass : IDisposable
	{
		private static PlayGjClass asfd = new PlayGjClass();

		private object AsyncLocksw = new object();

		private ArrayList arrayList_0 = new ArrayList();

		public Reverser<PlayGjClass> reverser = new Reverser<PlayGjClass>(asfd.GetType(), "Gjsl", ReverserInfo.Direction.DESC);

		private List<PlayGjClass> PlayGjList = new List<PlayGjClass>();

		private ThreadSafeDictionary<int, Players> PlayList;

		public System.Timers.Timer 自动Move;

		public System.Timers.Timer 自动攻击;

		public System.Timers.Timer 自动复活;

		private static Random Ran;

		public Dictionary<int, 异常状态类> 异常状态;

		public Dictionary<int, 异常掉血状态类> 异常掉血状态;

		private 灵兽类 _PlayCw;

		private float _FLD_FACE1;

		private float _FLD_FACE2;

		private int _IsNpc;

		private string _Name;

		private int _FLD_INDEX;

		private int _FLD_PID;

		private double _FLD_AT;

		private float _Rxjh_X;

		private float _Rxjh_Y;

		private float _Rxjh_Z;

		private float _Rxjh_cs_X;

		private float _Rxjh_cs_Y;

		private float _Rxjh_cs_Z;

		private int _Rxjh_Map;

		private int _Rxjh_Exp;

		private int _Max_Rxjh_HP;

		private int _Rxjh_HP;

		private int _Level;

		private double _FLD_DF;

		private int _FLD_AUTO;

		private int _FLD_BOSS;

		private int _FLD_NEWTIME;

		private bool _NPC死亡;

		private bool _一次性怪;

		public 灵兽类 PlayCw
		{
			get
			{
				return _PlayCw;
			}
			set
			{
				_PlayCw = value;
			}
		}

		public ThreadSafeDictionary<int, Players> _PlayList => PlayList;

		public List<PlayGjClass> PlayGj
		{
			get
			{
				return PlayGjList;
			}
			set
			{
				PlayGjList = value;
			}
		}

		public int PlayerWid
		{
			get
			{
				int num;
				num = 12;
				int num2;
				num2 = 0;
				while (true)
				{
					int num5;
					switch (num2)
					{
					default:
						num5 = ((PlayGjList.Count > 0) ? 1 : 2);
						break;
					case 2:
						return 0;
					case 1:
						try
						{
							PlayGjList.Sort(new Reverser<PlayGjClass>(new PlayGjClass().GetType(), "Gjsl", ReverserInfo.Direction.DESC));
							return PlayGjList[0].PlayID;
						}
						catch (Exception)
						{
							return 0;
						}
					}
					int num3;
					num3 = num5;
					int num4;
					num4 = num3;
					num2 = num4;
				}
			}
		}

		public int BossPlayerWid
		{
			get
			{
				int num;
				num = 14;
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				while (true)
				{
					int num8;
					switch (num2)
					{
					default:
						num8 = ((PlayGjList.Count > 0) ? 1 : 2);
						break;
					case 2:
						return 0;
					case 1:
						try
						{
							int num5;
							num5 = 0;
							num2 = 4;
							while (true)
							{
								num3 = RNG.Next(0, PlayGjList.Count - 1);
								num2 = 3;
								if (PlayGjList[num3].Gjxl >= 100000)
								{
									break;
								}
								num2 = 6;
								num5++;
								num2 = 0;
								if (num5 >= PlayGjList.Count)
								{
									num2 = 1;
									PlayGjList.Sort(new Reverser<PlayGjClass>(new PlayGjClass().GetType(), "Gjsl", ReverserInfo.Direction.DESC));
									num4 = PlayGjList[0].PlayID;
									num2 = 5;
									return num4;
								}
							}
							num4 = PlayGjList[num3].PlayID;
							num2 = 2;
							return num4;
						}
						catch (Exception)
						{
							return 0;
						}
					}
					int num6;
					num6 = num8;
					int num7;
					num7 = num6;
					num2 = num7;
				}
			}
		}

		public float FLD_FACE1
		{
			get
			{
				return _FLD_FACE1;
			}
			set
			{
				_FLD_FACE1 = value;
			}
		}

		public float FLD_FACE2
		{
			get
			{
				return _FLD_FACE2;
			}
			set
			{
				_FLD_FACE2 = value;
			}
		}

		public int IsNpc
		{
			get
			{
				return _IsNpc;
			}
			set
			{
				_IsNpc = value;
			}
		}

		public string Name
		{
			get
			{
				return _Name;
			}
			set
			{
				_Name = value;
			}
		}

		public int FLD_INDEX
		{
			get
			{
				return _FLD_INDEX;
			}
			set
			{
				_FLD_INDEX = value;
			}
		}

		public int FLD_PID
		{
			get
			{
				return _FLD_PID;
			}
			set
			{
				_FLD_PID = value;
			}
		}

		public double FLD_AT
		{
			get
			{
				return _FLD_AT;
			}
			set
			{
				_FLD_AT = value;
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

		public float Rxjh_cs_X
		{
			get
			{
				return _Rxjh_cs_X;
			}
			set
			{
				_Rxjh_cs_X = value;
			}
		}

		public float Rxjh_cs_Y
		{
			get
			{
				return _Rxjh_cs_Y;
			}
			set
			{
				_Rxjh_cs_Y = value;
			}
		}

		public float Rxjh_cs_Z
		{
			get
			{
				return _Rxjh_cs_Z;
			}
			set
			{
				_Rxjh_cs_Z = value;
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

		public int Rxjh_Exp
		{
			get
			{
				return _Rxjh_Exp;
			}
			set
			{
				_Rxjh_Exp = value;
			}
		}

		public int Max_Rxjh_HP
		{
			get
			{
				return _Max_Rxjh_HP;
			}
			set
			{
				_Max_Rxjh_HP = value;
			}
		}

		public int Rxjh_HP
		{
			get
			{
				return _Rxjh_HP;
			}
			set
			{
				_Rxjh_HP = value;
			}
		}

		public int Level
		{
			get
			{
				return _Level;
			}
			set
			{
				_Level = value;
			}
		}

		public double FLD_DF
		{
			get
			{
				return _FLD_DF;
			}
			set
			{
				_FLD_DF = value;
			}
		}

		public int FLD_AUTO
		{
			get
			{
				return _FLD_AUTO;
			}
			set
			{
				_FLD_AUTO = value;
			}
		}

		public int FLD_BOSS
		{
			get
			{
				return _FLD_BOSS;
			}
			set
			{
				_FLD_BOSS = value;
			}
		}

		public int FLD_NEWTIME
		{
			get
			{
				return _FLD_NEWTIME;
			}
			set
			{
				_FLD_NEWTIME = value;
			}
		}

		public bool NPC死亡
		{
			get
			{
				return _NPC死亡;
			}
			set
			{
				_NPC死亡 = value;
			}
		}

		public bool 一次性怪
		{
			get
			{
				return _一次性怪;
			}
			set
			{
				_一次性怪 = value;
			}
		}

		public NpcClass()
		{
			Ran = new Random(DateTime.Now.Millisecond);
			PlayList = new ThreadSafeDictionary<int, Players>();
			double interval;
			interval = Ran.Next(3000, 15000);
			自动Move = new System.Timers.Timer(interval);
			自动Move.Elapsed += 自动Move事件;
			自动Move.AutoReset = true;
			自动Move.Enabled = true;
			自动攻击 = new System.Timers.Timer(1000.0);
			自动攻击.Elapsed += 自动攻击事件;
			自动攻击.AutoReset = true;
			异常状态 = new Dictionary<int, 异常状态类>();
			异常掉血状态 = new Dictionary<int, 异常掉血状态类>();
		}

		public void Cw_Add(灵兽类 灵兽)
		{
			using (List<PlayGjClass>.Enumerator enumerator = PlayGjList.GetEnumerator())
			{
				PlayGjClass playGjClass;
				playGjClass = null;
				while (enumerator.MoveNext())
				{
					playGjClass = enumerator.Current;
					if (playGjClass.PlayID == 灵兽.全服ID)
					{
						playGjClass.Gjsl++;
						return;
					}
				}
			}
			List<PlayGjClass> playGjList;
			playGjList = PlayGjList;
			PlayGjClass playGjClass2;
			playGjClass2 = new PlayGjClass();
			playGjClass2.Gjsl = 1;
			playGjClass2.PlayID = 灵兽.全服ID;
			playGjList.Add(playGjClass2);
			PlayCw = 灵兽;
		}

		public void PlayList_Add(Players Play)
		{
			if (!Play.Client.挂机 && !Contains(Play))
			{
				PlayList.Add(Play.UserSessionID, Play);
			}
		}

		public void PlayList_Remove(Players payer)
		{
			int num;
			num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					PlayList.Remove(payer.UserSessionID);
					num = 2;
					continue;
				}
				if (Contains(payer))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public bool Contains(Players payer)
		{
			Players value;
			if (PlayList != null && PlayList.Count != 0)
			{
				return PlayList.TryGetValue(payer.UserSessionID, out value);
			}
			return false;
		}

		public void Play_dell(Players payer)
		{
		}

		public void Play_Add(Players payer, int 血量)
		{
			int num;
			num = 15;
			int num2;
			num2 = 0;
			num2 = 1;
			Lock @lock;
			@lock = null;
			PlayGjClass playGjClass;
			playGjClass = null;
			PlayGjClass playGjClass2;
			playGjClass2 = null;
			if (血量 < 0)
			{
				return;
			}
			num2 = 3;
			num2 = 0;
			if (IsNpc == 1)
			{
				return;
			}
			num2 = 4;
			@lock = new Lock(AsyncLocksw, "Play_Add");
			num2 = 2;
			try
			{
				List<PlayGjClass>.Enumerator enumerator;
				enumerator = PlayGjList.GetEnumerator();
				num2 = 1;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 7;
						if (!enumerator.MoveNext())
						{
							break;
						}
						playGjClass2 = enumerator.Current;
						num2 = 2;
						if (playGjClass2.PlayID == payer.UserSessionID)
						{
							num2 = 8;
							playGjClass2.Gjsl++;
							playGjClass2.Gjxl += 血量;
							num2 = 0;
							if (playGjClass2.Gjxl >= Max_Rxjh_HP)
							{
								num2 = 5;
								playGjClass2.Gjxl = Max_Rxjh_HP;
								num2 = 3;
							}
							num2 = 4;
							return;
						}
					}
					num2 = 6;
					num2 = 9;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				playGjClass = new PlayGjClass();
				playGjClass.Gjsl = 1;
				playGjClass.Gjxl = 血量;
				num2 = 7;
				if (playGjClass.Gjxl >= Max_Rxjh_HP)
				{
					num2 = 6;
					playGjClass.Gjxl = Max_Rxjh_HP;
					num2 = 0;
				}
				playGjClass.PlayID = payer.UserSessionID;
				PlayGjList.Add(playGjClass);
				num2 = 5;
				if (PlayGjList[0].PlayID == payer.UserSessionID)
				{
					num2 = 4;
					num2 = 3;
					if (playGjClass.Gjxl > 0)
					{
						num2 = 2;
						发送Move数据(payer.人物坐标_X, payer.人物坐标_Y, 10, 2);
						num2 = 8;
					}
				}
				num2 = 9;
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
		}

		public void Play_null()
		{
			if (PlayGjList != null && PlayGjList.Count > 0)
			{
				PlayGjList.Clear();
			}
		}

		public void 获取范围玩家发送增加数据包()
		{
			int num;
			num = 12;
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
							players.获取复查范围Npc();
						}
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
				Form1.WriteLine(1, "获取范围玩家发送地面增加Npc数据包   出错：" + ex);
			}
		}

		public void Dispose()
		{
			int num;
			num = 2;
			try
			{
				MapClass.delnpc(Rxjh_Map, FLD_INDEX);
				if (自动攻击 != null)
				{
					自动攻击.Enabled = false;
					自动攻击.Close();
					自动攻击.Dispose();
				}
				if (自动Move != null)
				{
					自动Move.Enabled = false;
					自动Move.Close();
					自动Move.Dispose();
				}
				if (自动复活 != null)
				{
					自动复活.Enabled = false;
					自动复活.Close();
					自动复活.Dispose();
					自动复活 = null;
				}
				Play_null();
				if (PlayCw != null)
				{
					PlayCw = null;
				}
				获取范围玩家发送消失数据包();
				if (arrayList_0 != null)
				{
					arrayList_0.Clear();
				}
				if (PlayList != null)
				{
					PlayList.Dispose();
					PlayList = null;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "NPC   关闭数据Dispose()   出错：" + ex);
			}
		}

		public void 获取范围玩家发送消失数据包()
		{
			int num;
			num = 14;
			try
			{
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = PlayList.Values.GetEnumerator();
				int num2;
				num2 = 4;
				try
				{
					num2 = 3;
					while (true)
					{
						num2 = 4;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players = enumerator.Current;
						num2 = 6;
						if (players.Client != null)
						{
							num2 = 5;
							players.获取复查范围Npc();
							num2 = 2;
						}
					}
					num2 = 0;
					num2 = 1;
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
				num2 = 3;
				if (PlayList != null)
				{
					num2 = 0;
					PlayList.Clear();
					num2 = 2;
				}
				num2 = 1;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "NPC   获取范围玩家发送消失数据包3   出错：" + ex);
			}
		}

		~NpcClass()
		{
		}

		public bool ContainsKeyInAbnormalState(int Key)
		{
			异常状态类 value;
			if (异常状态 != null && 异常状态.Count != 0)
			{
				return 异常状态.TryGetValue(Key, out value);
			}
			return false;
		}

		public void getbl()
		{
			int num;
			num = 2;
			if (PlayList.Count > 0)
			{
				Form1.WriteLine(2, _Name + "   人物：" + PlayList.Count);
				if (自动Move != null)
				{
					Form1.WriteLine(2, _Name + "   人物_自动Move：" + 自动Move.Enabled);
				}
				if (自动攻击 != null)
				{
					Form1.WriteLine(2, _Name + "   人物_自动攻击：" + 自动攻击.Enabled);
				}
				if (自动复活 != null)
				{
					Form1.WriteLine(2, _Name + "   人物_自动复活：" + 自动复活.Enabled);
				}
			}
			if (PlayGjList.Count > 0)
			{
				Form1.WriteLine(2, _Name + "   攻击：" + PlayGjList.Count);
			}
			if (PlayCw != null)
			{
				Form1.WriteLine(2, _Name + "   灵兽：" + PlayCw.Name + "主人名：" + PlayCw.ZrName);
			}
		}

		public int 获得经验()
		{
			int num;
			num = Rxjh_Exp * World.经验倍数;
			int num2;
			num2 = num / 3;
			return new Random(DateTime.Now.Millisecond).Next(num - num2, num + num2);
		}

		public int 获得钱()
		{
			int num;
			num = Rxjh_Exp * World.钱倍数 / 10;
			int num2;
			num2 = num / 3;
			return new Random(DateTime.Now.Millisecond).Next(num - num2, num + num2);
		}

		public int 获得历练()
		{
			int num;
			num = 11;
			try
			{
				int num2;
				num2 = Rxjh_Exp * World.历练倍数 / Level / 2;
				int num3;
				num3 = num2 / 3;
				return (int)((double)new Random().Next(num2 - num3, num2 + num3) * (1.0 - World.历练获得降低百分比));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "获得历练()错误" + ex.Message);
				return 0;
			}
		}

		public int 获得升天历练()
		{
			int num;
			num = 4;
			try
			{
				int num2;
				num2 = (int)((double)Rxjh_Exp * World.升天历练倍数);
				int num3;
				num3 = num2 / 3;
				return new Random().Next(num2 - num3, num2 + num3);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "获得升天历练()   错误" + ex.Message);
				return 0;
			}
		}

		private void 自动Move事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 8;
			int num2;
			num2 = 0;
			num2 = 1;
			Players players;
			players = null;
			IEnumerator<Players> enumerator;
			enumerator = null;
			IEnumerator enumerator2;
			enumerator2 = null;
			Players players2;
			players2 = null;
			if (World.jlMsg == 1)
			{
				num2 = 3;
				Form1.WriteLine(0, "自动Move事件");
				num2 = 2;
			}
			num2 = 0;
			try
			{
				num2 = 22;
				int num3;
				num3 = 22;
				while (true)
				{
					switch ((IsNpc != 0) ? 10 : 15)
					{
					case 3:
						return;
					case 10:
						自动Move.Enabled = false;
						num2 = 13;
						num3 = 13;
						break;
					case 15:
						if (PlayList.Count < 1)
						{
							break;
						}
						num2 = 9;
						num3 = 9;
						goto case 9;
					case 9:
						num2 = 25;
						num3 = 25;
						goto case 25;
					case 25:
						if (NPC死亡)
						{
							break;
						}
						num2 = 17;
						num3 = 17;
						goto case 17;
					case 17:
						num2 = 28;
						num3 = 28;
						goto case 28;
					case 28:
						if (IsNpc != 1)
						{
							num2 = 1;
							num3 = 1;
							goto case 1;
						}
						goto IL_04b8;
					case 1:
						num2 = 27;
						num3 = 27;
						goto case 27;
					case 27:
						if (FLD_AT > 0.0)
						{
							num2 = 11;
							num3 = 11;
							goto case 11;
						}
						goto IL_04b8;
					case 11:
						自动Move.Interval = new Random(DateTime.Now.Millisecond).Next(3000, 15000);
						num2 = 14;
						num3 = 14;
						goto case 14;
					case 14:
						if (FLD_AUTO == 1)
						{
							num2 = 18;
							num3 = 18;
							goto case 18;
						}
						goto IL_04eb;
					case 18:
						num2 = 5;
						num3 = 5;
						goto case 5;
					case 5:
						if (获取范围玩家())
						{
							num2 = 2;
							num3 = 2;
							goto case 2;
						}
						goto IL_04eb;
					case 2:
						自动Move.Enabled = false;
						自动攻击.Enabled = true;
						num2 = 16;
						num3 = 16;
						break;
					case 12:
						if (FLD_PID != 16431)
						{
							num2 = 26;
							num3 = 26;
							goto case 26;
						}
						goto IL_04f8;
					case 26:
						num2 = 8;
						num3 = 8;
						goto case 8;
					case 8:
						if (FLD_PID != 16430)
						{
							num2 = 7;
							num3 = 7;
							goto case 7;
						}
						goto IL_04f8;
					case 7:
						num2 = 0;
						num3 = 0;
						goto case 0;
					case 0:
						if (FLD_PID != 16435)
						{
							num2 = 19;
							num3 = 19;
							goto case 19;
						}
						goto IL_04f8;
					case 19:
						num2 = 20;
						num3 = 20;
						goto case 20;
					case 20:
						发送Move数据(Rxjh_cs_X, Rxjh_cs_Y, (FLD_PID != 5) ? 50 : 20, 1);
						num2 = 4;
						num3 = 4;
						break;
					case 24:
						try
						{
							num2 = 6;
							while (true)
							{
								num2 = 4;
								if (!enumerator.MoveNext())
								{
									break;
								}
								players = enumerator.Current;
								num2 = 0;
								if (players.Client != null)
								{
									num2 = 9;
									num2 = 8;
									if (!World.allConnectedChars.ContainsKey(players.Client.WorldId))
									{
										num2 = 2;
										arrayList_0.Add(players);
										num2 = 5;
									}
								}
								else
								{
									arrayList_0.Add(players);
									num2 = 7;
								}
							}
							num2 = 1;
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
						enumerator2 = arrayList_0.GetEnumerator();
						num2 = 21;
						num3 = 21;
						goto case 21;
					case 21:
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
								players2 = (Players)enumerator2.Current;
								Form1.WriteLine(2, "NPC广播数据 删除卡号人物：[" + players2.Userid + "] [" + players2.UserName + "]");
								num2 = 6;
								if (players2.Client != null)
								{
									num2 = 3;
									players2.Client.Dispose();
									num2 = 5;
								}
								PlayList.Remove(players2.UserSessionID);
								num2 = 7;
							}
							num2 = 4;
							num2 = 2;
						}
						finally
						{
							IDisposable disposable;
							disposable = (enumerator2 as IDisposable);
							num2 = 1;
							if (disposable != null)
							{
								num2 = 0;
								disposable.Dispose();
								num2 = 2;
							}
						}
						arrayList_0.Clear();
						num2 = 23;
						num3 = 23;
						break;
					default:
						continue;
					case 4:
					case 6:
					case 13:
					case 16:
					case 23:
						break;
						IL_04b8:
						自动Move.Interval = 20000.0;
						enumerator = PlayList.Values.GetEnumerator();
						num2 = 24;
						num3 = 24;
						goto case 24;
						IL_04eb:
						num2 = 12;
						num3 = 12;
						goto case 12;
						IL_04f8:
						自动Move.Enabled = false;
						自动攻击.Enabled = false;
						num2 = 6;
						num3 = 6;
						break;
					}
					break;
				}
				num2 = 3;
				num3 = 3;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "自动Move事件 出错：" + ex);
			}
		}

		private void 自动复活事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 13;
			try
			{
				if (IsNpc == 1)
				{
					自动复活.Enabled = false;
					return;
				}
				自动Move.Enabled = true;
				if (NPC死亡)
				{
					更新NPC复活数据();
				}
			}
			catch (Exception ex)
			{
				if (自动复活 != null)
				{
					自动复活.Enabled = false;
					自动复活.Close();
					自动复活.Dispose();
					自动复活 = null;
				}
				Form1.WriteLine(1, "自动复活事件1   出错：" + ex);
			}
			finally
			{
				int num2;
				num2 = 2;
				while (true)
				{
					switch (num2)
					{
					case 0:
						break;
					default:
						if (自动复活 != null)
						{
							num2 = 1;
							continue;
						}
						break;
					case 1:
						自动复活.Enabled = false;
						自动复活.Close();
						自动复活.Dispose();
						自动复活 = null;
						num2 = 0;
						continue;
					}
					break;
				}
			}
		}

		private void 自动攻击事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 4;
			try
			{
				Players value;
				value = null;
				double num12;
				num12 = 0.0;
				bool flag;
				flag = false;
				long num17;
				num17 = 0L;
				int num18;
				num18 = 0;
				double num19;
				num19 = 0.0;
				int num20;
				num20 = 0;
				double num21;
				num21 = 0.0;
				double num22;
				num22 = 0.0;
				double num23;
				num23 = 0.0;
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				double num4;
				num4 = 0.0;
				int num5;
				num5 = 0;
				int num6;
				num6 = 0;
				int num7;
				num7 = 0;
				int num8;
				num8 = 0;
				double num9;
				num9 = 0.0;
				double num10;
				num10 = 0.0;
				double num11;
				num11 = 0.0;
				double num13;
				num13 = 0.0;
				if (IsNpc != 0)
				{
					自动攻击.Enabled = false;
				}
				else if (Rxjh_HP < 0)
				{
					自动攻击.Enabled = false;
				}
				else
				{
					if (FLD_AT <= 0.0)
					{
						return;
					}
					int num14;
					num14 = (int)(FLD_AT * 0.8);
					Random random;
					random = new Random(DateTime.Now.Millisecond);
					自动攻击.Interval = random.Next(1000, 3000);
					num3 = random.Next(num14 - 8, num14 + 8);
					if (PlayList.TryGetValue(PlayerWid, out value))
					{
						if (value.人物_HP > 0 && !value.Player死亡 && value.GM模式 != 8)
						{
							num8 = 28;
							if (!value.检查毒蛇出洞状态() && value.Player_Job == 12)
							{
								value.触发属性提升 = 0;
								if (value.牢不可破 >= (double)RNG.Next(0, 100))
								{
									value.触发属性提升 = 1;
									value.计算人物装备数据();
									value.Display大字(value.UserSessionID, 1010);
								}
							}
							num12 = (double)(value.FLD_人物基本_防御New + value.装备追加对怪防御 + value.药品追加对怪攻击) + value.升天五式_魔魂之力;
							flag = false;
							if (value.FLD_装备_追加_降低百分比攻击 > 0.0)
							{
								num3 = (int)((double)num3 * (1.0 - value.FLD_装备_追加_降低百分比攻击));
							}
							if (Level >= 60)
							{
								switch (RNG.Next(0, 10))
								{
								case 1:
									num8 = 28;
									break;
								case 2:
									num8 = 29;
									break;
								case 4:
									num8 = 29;
									break;
								}
								if (num8 == 29)
								{
									num3 = (int)((double)num3 * 1.2);
								}
							}
							if (value.中级附魂_移星 != 0 && (double)RNG.Next(1, 79) <= (double)value.中级附魂_移星)
							{
								value.Display大字(value.UserSessionID, 405);
							}
							if (value.Player_Job == 3 && (double)RNG.Next(0, 100) <= value.枪_转攻为守)
							{
								value.Display大字(value.UserSessionID, 130);
								num12 += (double)value.FLD_攻击;
							}
							if (value.Player_Job == 12 && (double)RNG.Next(0, 100) <= value.卢_转攻为守)
							{
								value.Display大字(value.UserSessionID, 130);
								num12 += (double)value.FLD_攻击 / 2.0;
							}
							if (value.Player_Job == 10)
							{
								if ((double)RNG.Next(0, 100) <= value.拳师_转攻为守)
								{
									value.Display大字(value.UserSessionID, 130);
									num12 += (double)value.FLD_攻击;
								}
								if (num8 == 29 && (double)RNG.Next(1, 100) <= value.拳师_金刚不坏)
								{
									value.Display大字(value.UserSessionID, 554);
									num3 = (int)((double)num3 * 0.1);
								}
								if ((double)RNG.Next(1, 100) <= value.升天五式_不死之躯)
								{
									value.Display大字(value.UserSessionID, 1021);
									num3 = 0;
								}
							}
							if (value.中级附魂_护体 != 0 && RNG.Next(1, 50) <= value.中级附魂_护体)
							{
								value.Display大字(value.UserSessionID, 406);
								value.人物_MP += num3;
								value.更新HP_MP_SP();
								num3 = 0;
							}
							int num15;
							num15 = ((!((double)num3 > num12)) ? 1 : (num3 - (int)num12));
							num5 = num15;
							if (Check_Radius_Player(20, value))
							{
								if (value.中级附魂_混元 != 0 && RNG.Next(1, 50) <= value.中级附魂_混元)
								{
									value.Display大字(value.UserSessionID, 407);
									num5 = (int)((double)num5 * 0.5);
								}
								if (value.FLD_装备_降低_伤害值 > 0.0)
								{
									num5 -= (int)value.FLD_装备_降低_伤害值;
								}
								if (value.Player_Job == 2)
								{
									num4 = num5;
									if ((double)RNG.Next(1, 110) <= value.剑_升天三气功_护身罡气)
									{
										value.Display大字(value.UserSessionID, 25);
										num5 = (int)(num4 * 0.5);
									}
									if ((double)RNG.Next(1, 100) <= value.剑_回柳身法)
									{
										num5 = 0;
									}
								}
								else if (value.Player_Job == 6)
								{
									if ((double)RNG.Next(1, 110) <= value.刺_三花聚顶)
									{
										value.刺_连消带打数量 = (double)num5 * value.刺_连消带打;
										num5 = 0;
									}
									if ((double)RNG.Next(1, 110) <= value.刺_升天一气功_夜魔缠身)
									{
										num5 = (int)((double)num5 * 0.7);
										value.Display大字(value.UserSessionID, 370);
									}
									if ((double)RNG.Next(1, 100) <= value.刺_升天二气功_顺水推舟)
									{
										value.加血((int)((double)num5 * 0.2));
										value.Display大字(value.UserSessionID, 371);
									}
								}
								else if (value.Player_Job == 9)
								{
									num13 = num5;
									if ((double)RNG.Next(1, 100) <= value.谭_护身罡气)
									{
										value.Display大字(value.UserSessionID, 25);
										num5 = (int)(num13 * 0.5);
									}
									if ((double)RNG.Next(1, 100) <= value.谭_回柳身法)
									{
										num5 = 0;
									}
								}
								if (num5 <= 0)
								{
									num5 = RNG.Next(0, 5);
								}
								num7 = 0;
								if (value.Player_Job == 11 && value.梅_障力激活 > 0.0)
								{
									num7 = (int)((double)num5 * (value.梅_障力激活 * 2.0 * 0.01));
									if (num7 > value.人物_AP)
									{
										num7 = value.人物_AP;
									}
									value.人物_AP -= num7;
								}
								num20 = num5 - num7;
								发送攻击数据(num20, num8, value.UserSessionID, num7);
								value.人物_HP -= num20;
								if (value.Player_Job != 1 && value.Player_Job != 7)
								{
									if (value.Player_Job == 2)
									{
										if ((double)RNG.Next(1, 100) <= value.剑_升天三气功_火凤临朝 && value.人物_HP <= 0)
										{
											value.人物_HP = 10;
											value.Display大字(value.UserSessionID, 322);
										}
										if ((double)num20 <= num12)
										{
											if (!value.怒)
											{
												value.人物_SP++;
											}
										}
										else if (!value.怒)
										{
											value.人物_SP += 2;
										}
									}
									else if (value.Player_Job == 3)
									{
										if (value.枪_狂神降世 != 0.0)
										{
											if (!value.怒)
											{
												value.人物_SP += (int)(3.0 + (double)(value.Player_Level * 2) * value.枪_狂神降世);
											}
										}
										else if ((double)num20 <= num12)
										{
											if (!value.怒)
											{
												value.人物_SP++;
											}
										}
										else if (!value.怒)
										{
											value.人物_SP += 2;
										}
									}
									else if (value.Player_Job == 6)
									{
										if (value.刺_荆轲之怒 != 0.0)
										{
											value.人物_SP += (int)(3.0 + (double)value.Player_Level * 0.5 * 0.01 * value.刺_荆轲之怒);
										}
										else if ((double)num20 <= num12)
										{
											value.人物_SP++;
										}
										else
										{
											value.人物_SP += 2;
										}
									}
									else if (value.Player_Job == 8)
									{
										if ((double)num20 <= num12)
										{
											if (!value.怒)
											{
												value.人物_SP++;
											}
										}
										else if (!value.怒)
										{
											value.人物_SP += 2;
										}
										try
										{
											if ((double)RNG.Next(1, 100) <= value.韩_追骨吸元)
											{
												num19 = (double)num20 * value.韩_追骨吸元 * 0.01;
												if (num19 <= 0.0)
												{
													num19 = 1.0;
												}
												value.加血((int)num19);
												if (Rxjh_HP > (int)num19)
												{
													Play_Add(value, (int)num19);
													Rxjh_HP -= (int)num19;
												}
												else
												{
													Play_Add(value, Rxjh_HP);
													Rxjh_HP = 0;
												}
												if (Rxjh_HP <= 0)
												{
													num21 = (uint)获得钱();
													num22 = 获得经验();
													num23 = 获得历练();
													if (value.中级附魂_奇缘 != 0 && RNG.Next(1, 100) <= value.中级附魂_奇缘)
													{
														num22 *= 2.0;
														value.Display大字(value.UserSessionID, 403);
													}
													value.分配经验历练金钱(this, num22, num23, num21, 0.0);
													flag = true;
												}
											}
										}
										catch (Exception ex)
										{
											Form1.WriteLine(1, "自动攻击事件   韩飞官追骨吸元反伤   出错：" + ex);
										}
									}
									else if (value.Player_Job == 9)
									{
										if ((double)RNG.Next(1, 100) <= value.谭_升天三气功_火凤临朝 && value.人物_HP <= 0)
										{
											value.人物_HP = 10;
											value.Display大字(value.UserSessionID, 322);
										}
										if ((double)num20 <= num12)
										{
											if (!value.怒)
											{
												value.人物_SP++;
											}
										}
										else if (!value.怒)
										{
											value.人物_SP += 2;
										}
									}
									else if (value.Player_Job == 10)
									{
										if (value.拳师_狂神降世 != 0.0)
										{
											if (!value.怒)
											{
												value.人物_SP += (int)(3.0 + (double)(value.Player_Level * 2) * value.拳师_狂神降世);
											}
										}
										else if ((double)num20 <= num12)
										{
											if (!value.怒)
											{
												value.人物_SP++;
											}
										}
										else if (!value.怒)
										{
											value.人物_SP += 2;
										}
									}
									else if (value.Player_Job == 11)
									{
										if ((double)num20 <= num12)
										{
											if (!value.怒)
											{
												value.人物_SP++;
											}
										}
										else if (!value.怒)
										{
											value.人物_SP += 2;
										}
										if (value.梅_障力恢复 > 0.0 && value.人物_AP * 2 < value.人物最大_AP && (double)RNG.Next(1, 100) <= value.梅_障力恢复)
										{
											value.人物_AP = value.人物最大_AP;
											value.Display大字(value.UserSessionID, 801);
										}
										if (value.梅_愤怒爆发 > 0.0 && RNG.Next(1, 100) <= 40 && value.怒点 < 3)
										{
											Players players;
											players = value;
											players.怒点++;
										}
									}
									else if ((double)num20 <= num12)
									{
										if (!value.怒)
										{
											value.人物_SP++;
										}
									}
									else if (!value.怒)
									{
										value.人物_SP += 2;
									}
								}
								else
								{
									if ((double)num20 <= num12)
									{
										if (!value.怒)
										{
											value.人物_SP++;
										}
									}
									else if (!value.怒)
									{
										value.人物_SP += 2;
									}
									try
									{
										if ((double)RNG.Next(1, 120) <= ((value.Player_Job != 1) ? (value.琴师_升天二气功_三潭映月 + 10.0) : (value.怪反伤几率 + 10.0)) && num20 > 0)
										{
											if (value.Player_Job == 7)
											{
												value.Display大字(value.UserSessionID, 391);
											}
											else
											{
												发送反伤攻击数据(num20, value.UserSessionID);
											}
											if (num20 <= 0)
											{
												num20 = 1;
											}
											if (Rxjh_HP > num20)
											{
												Play_Add(value, num20);
												Rxjh_HP -= num20;
											}
											else
											{
												Play_Add(value, Rxjh_HP);
												Rxjh_HP = 0;
											}
											if (Rxjh_HP <= 0 && !NPC死亡)
											{
												flag = true;
												num9 = (uint)获得钱();
												num10 = 获得经验();
												num11 = 获得历练();
												if (value.中级附魂_奇缘 != 0 && RNG.Next(1, 100) <= value.中级附魂_奇缘)
												{
													num10 *= 2.0;
													value.Display大字(value.UserSessionID, 403);
												}
												value.分配经验历练金钱(this, num10, num11, num9, 0.0);
											}
										}
									}
									catch (Exception ex2)
									{
										Form1.WriteLine(1, "自动攻击事件   琴师/刀客反伤   出错：" + ex2);
									}
								}
								if (value.FLD_装备_追加_愤怒 > 0 && !value.怒)
								{
									value.人物_SP += value.FLD_装备_追加_愤怒;
								}
								if (value.FLD_装备_追加_中毒概率百分比 > 0.0 && (double)RNG.Next(1, 100) <= value.FLD_装备_追加_中毒概率百分比 && !ContainsKeyInAbnormalState(3))
								{
									异常状态.Add(3, new 异常状态类(this, PlayerWid, 60000, 3, 0.0));
								}
								if (value.人物_HP <= 0)
								{
									if (World.是否开启死亡掉经验 == 1 && value.Player_FLD_Map != 801 && value.Player_Level >= 65)
									{
										num17 = ((long)World.lever[value.Player_Level + 1] - (long)World.lever[value.Player_Level]) / 1000;
										if (value.公有药品 != null)
										{
											if (value.检查符() || value.检查符2())
											{
												num17 = num17;
											}
										}
										else
										{
											num2 = RNG.Next(1, 100);
											long num16;
											num16 = ((num2 >= 1 && num2 <= 10) ? num17 : ((num2 >= 11 && num2 <= 20) ? (num17 * 2) : ((num2 >= 21 && num2 <= 30) ? (num17 * 3) : ((num2 >= 31 && num2 <= 40) ? (num17 * 4) : ((num2 >= 41 && num2 <= 50) ? (num17 * 5) : ((num2 >= 51 && num2 <= 60) ? (num17 * 6) : ((num2 >= 61 && num2 <= 70) ? (num17 * 7) : ((num2 >= 71 && num2 <= 80) ? (num17 * 8) : ((num2 < 81 || num2 > 90) ? (num17 * 10) : (num17 * 9))))))))));
											num17 = num16;
										}
										if (value.FLD_装备_追加_死亡损失经验减少 > 0.0)
										{
											num17 = (long)((double)num17 * (1.0 - value.FLD_装备_追加_死亡损失经验减少));
											if (num17 < 0)
											{
												num17 = 0L;
											}
										}
										for (num18 = 0; num18 < 15; num18++)
										{
											if (Buffer.ToInt32(value.Item_Wear[num18].物品ID, 0) == 700004)
											{
												num17 = 0L;
												value.Item_Wear[num18].Byte_Item = new byte[World.数据库单个物品大小];
												value.Initialize_Equip_Item();
												break;
											}
										}
										if (value.GetAddState(1008000160) || value.GetAddState(1008000159))
										{
											num17 = 0L;
										}
										value.人物经验 -= num17;
										value.计算人物基本数据3();
										value.更新经验和历练();
									}
									自动攻击.Enabled = false;
									自动Move.Enabled = true;
									Rxjh_X = Rxjh_cs_X;
									Rxjh_Y = Rxjh_cs_Y;
									Rxjh_Z = Rxjh_cs_Z;
									发送Move数据(Rxjh_cs_X, Rxjh_cs_Y, 50, 1);
									value.人物_HP = 0;
									value.死亡();
									PlayCw = null;
									Play_null();
								}
								if (flag)
								{
									发送死亡数据(value.UserSessionID);
								}
								value.更新HP_MP_SP();
							}
							else if (Check_Radius_Player(80, value))
							{
								发送Move数据(value.人物坐标_X, value.人物坐标_Y, 10, 2);
							}
							else
							{
								PlayCw = null;
								Play_null();
								自动攻击.Enabled = false;
								自动Move.Enabled = true;
								Rxjh_X = Rxjh_cs_X;
								Rxjh_Y = Rxjh_cs_Y;
								Rxjh_Z = Rxjh_cs_Z;
								发送Move数据(Rxjh_cs_X, Rxjh_cs_Y, 50, 1);
							}
						}
						else
						{
							if (value.自动攻击 != null)
							{
								value.自动攻击.Enabled = false;
								value.自动攻击.Close();
								value.自动攻击.Dispose();
								value.自动攻击 = null;
							}
							if (value.自动恢复 != null)
							{
								value.自动恢复.Enabled = false;
								value.自动恢复.Close();
								value.自动恢复.Dispose();
								value.自动恢复 = null;
							}
							if (value.无敌时间计数器 != null)
							{
								value.无敌时间计数器.Enabled = false;
								value.无敌时间计数器.Close();
								value.无敌时间计数器.Dispose();
							}
							PlayCw = null;
							Play_null();
							自动攻击.Enabled = false;
							自动Move.Enabled = true;
							Rxjh_X = Rxjh_cs_X;
							Rxjh_Y = Rxjh_cs_Y;
							Rxjh_Z = Rxjh_cs_Z;
							发送Move数据(Rxjh_cs_X, Rxjh_cs_Y, 50, 1);
						}
					}
					else
					{
						PlayCw = null;
						Play_null();
						自动攻击.Enabled = false;
						自动Move.Enabled = true;
						Rxjh_X = Rxjh_cs_X;
						Rxjh_Y = Rxjh_cs_Y;
						Rxjh_Z = Rxjh_cs_Z;
						发送Move数据(Rxjh_cs_X, Rxjh_cs_Y, 50, 1);
					}
					return;
				}
			}
			catch (Exception)
			{
				PlayCw = null;
				Play_null();
				自动攻击.Enabled = false;
				自动Move.Enabled = true;
				Rxjh_X = Rxjh_cs_X;
				Rxjh_Y = Rxjh_cs_Y;
				Rxjh_Z = Rxjh_cs_Z;
				发送Move数据(Rxjh_cs_X, Rxjh_cs_Y, 50, 1);
			}
		}

		public List<NpcClass> 群攻查找范围Npc2(Players player, int 数量)
		{
			int num;
			num = 10;
			try
			{
				int num2;
				num2 = 0;
				List<NpcClass> list;
				list = new List<NpcClass>();
				int num3;
				num3 = 0;
				IEnumerator<NpcClass> enumerator;
				enumerator = player.NpcList.Values.GetEnumerator();
				try
				{
					num2 = 6;
					NpcClass npcClass;
					npcClass = null;
					while (true)
					{
						num2 = 7;
						if (enumerator.MoveNext())
						{
							npcClass = enumerator.Current;
							num2 = 4;
							if (npcClass.NPC死亡)
							{
								continue;
							}
							num2 = 14;
							num2 = 5;
							if (npcClass.IsNpc != 0)
							{
								continue;
							}
							num2 = 10;
							num2 = 3;
							if (!查找范围Npc(25, npcClass))
							{
								continue;
							}
							num2 = 0;
							num2 = 13;
							if (npcClass._FLD_INDEX != _FLD_INDEX)
							{
								num2 = 8;
								list.Add(npcClass);
								num2 = 12;
								if (num3 >= 数量)
								{
									break;
								}
								num2 = 1;
								num3++;
								num2 = 9;
							}
							continue;
						}
						num2 = 11;
						break;
					}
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
				return list;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "群攻查找范围Npc   出错：" + ex);
				return null;
			}
		}

		public static void 更新NPC数据(Dictionary<int, NpcClass> NpcList, Players Playe)
		{
			int num;
			num = 0;
			发包类 发包类;
			发包类 = null;
			NpcClass npcClass;
			npcClass = null;
			if (NpcList == null)
			{
				return;
			}
			num = 4;
			num = 3;
			if (NpcList.Count <= 0)
			{
				return;
			}
			num = 2;
			发包类 = new 发包类();
			num = 1;
			try
			{
				发包类.Write4(NpcList.Count);
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator;
				enumerator = NpcList.Values.GetEnumerator();
				num = 0;
				try
				{
					num = 2;
					while (true)
					{
						num = 3;
						if (!enumerator.MoveNext())
						{
							break;
						}
						npcClass = enumerator.Current;
						发包类.Write2(npcClass.FLD_INDEX);
						发包类.Write2(npcClass.FLD_INDEX);
						发包类.Write2(npcClass.FLD_PID);
						发包类.Write4(1);
						发包类.Write4(npcClass.Rxjh_HP);
						发包类.Write4(npcClass.Max_Rxjh_HP);
						发包类.Write(npcClass.Rxjh_X);
						发包类.Write(npcClass.Rxjh_Z);
						发包类.Write(npcClass.Rxjh_Y);
						发包类.Write4(1082130432);
						发包类.Write(npcClass.FLD_FACE1);
						发包类.Write(npcClass.FLD_FACE2);
						发包类.Write(npcClass.Rxjh_X);
						发包类.Write(npcClass.Rxjh_Z);
						发包类.Write(npcClass.Rxjh_Y);
						发包类.Write4(0);
						发包类.Write4(0);
						发包类.Write4(10);
						发包类.Write4(0);
						发包类.Write4(2359296);
						发包类.Write4(uint.MaxValue);
						num = 0;
						if (npcClass.NPC死亡)
						{
							num = 6;
							npcClass.更新NPC删除数据(Playe);
							npcClass.更新NPC死亡数据(Playe);
							num = 1;
						}
					}
					num = 5;
					num = 4;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				num = 1;
				if (Playe.Client != null)
				{
					num = 3;
					Playe.Client.SendPak(发包类, 26368, Playe.UserSessionID);
					num = 4;
				}
				num = 2;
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
						((IDisposable)发包类).Dispose();
						num = 2;
						continue;
					default:
						if (发包类 != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public static void 更新NPC删除数据(Dictionary<int, NpcClass> NpcList, Players Playe)
		{
			int num;
			num = 1;
			发包类 发包类;
			发包类 = null;
			if (NpcList == null)
			{
				return;
			}
			num = 3;
			num = 4;
			if (NpcList.Count <= 0)
			{
				return;
			}
			num = 2;
			发包类 = new 发包类();
			num = 0;
			try
			{
				发包类.Write4(NpcList.Count);
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator;
				enumerator = NpcList.Values.GetEnumerator();
				num = 1;
				try
				{
					num = 1;
					while (true)
					{
						num = 0;
						if (!enumerator.MoveNext())
						{
							break;
						}
						NpcClass current;
						current = enumerator.Current;
						发包类.Write2(current.FLD_INDEX);
						发包类.Write2(current.FLD_INDEX);
						发包类.Write2(current.FLD_PID);
						发包类.Write4(1);
						发包类.Write4(current.Rxjh_HP);
						发包类.Write4(current.Max_Rxjh_HP);
						发包类.Write(current.Rxjh_X);
						发包类.Write(current.Rxjh_Z);
						发包类.Write(current.Rxjh_Y);
						发包类.Write4(1082130432);
						发包类.Write(current.FLD_FACE1);
						发包类.Write(current.FLD_FACE2);
						发包类.Write(current.Rxjh_X);
						发包类.Write(current.Rxjh_Z);
						发包类.Write(current.Rxjh_Y);
						发包类.Write4(0);
						发包类.Write4(0);
						发包类.Write4(10);
						发包类.Write4(0);
						发包类.Write4(2359296);
						发包类.Write4(uint.MaxValue);
						num = 3;
					}
					num = 4;
					num = 2;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				num = 0;
				if (Playe.Client != null)
				{
					num = 4;
					Playe.Client.SendPak(发包类, 26624, Playe.UserSessionID);
					num = 3;
				}
				num = 2;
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
						((IDisposable)发包类).Dispose();
						num = 2;
						continue;
					default:
						if (发包类 != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public void 更新NPC数据(Players Playe)
		{
			发包类 发包类;
			发包类 = new 发包类();
			int num;
			num = 0;
			try
			{
				发包类.Write4(1);
				发包类.Write2(FLD_INDEX);
				发包类.Write2(FLD_INDEX);
				发包类.Write2(FLD_PID);
				发包类.Write4(1);
				发包类.Write4(Rxjh_HP);
				发包类.Write4(Max_Rxjh_HP);
				发包类.Write(Rxjh_X);
				发包类.Write(Rxjh_Z);
				发包类.Write(Rxjh_Y);
				发包类.Write4(1082130432);
				发包类.Write(FLD_FACE1);
				发包类.Write(FLD_FACE2);
				发包类.Write(Rxjh_X);
				发包类.Write(Rxjh_Z);
				发包类.Write(Rxjh_Y);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(10);
				发包类.Write4(0);
				发包类.Write4(2359296);
				发包类.Write4(uint.MaxValue);
				num = 0;
				if (Playe.Client != null)
				{
					num = 2;
					Playe.Client.SendPak(发包类, 26368, FLD_INDEX);
					num = 3;
				}
				num = 1;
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
						if (发包类 != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)发包类).Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
			num = 2;
			if (NPC死亡)
			{
				num = 3;
				更新NPC删除数据(Playe);
				更新NPC死亡数据(Playe);
				num = 1;
			}
		}

		public void 更新NPC删除数据(Players Playe)
		{
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				发包类.Write4(1);
				发包类.Write2(FLD_INDEX);
				发包类.Write2(FLD_INDEX);
				发包类.Write2(FLD_PID);
				发包类.Write4(1);
				发包类.Write4(Rxjh_HP);
				发包类.Write4(Max_Rxjh_HP);
				发包类.Write(Rxjh_X);
				发包类.Write(Rxjh_Z);
				发包类.Write(Rxjh_Y);
				发包类.Write4(1082130432);
				发包类.Write(FLD_FACE1);
				发包类.Write(FLD_FACE2);
				发包类.Write(Rxjh_X);
				发包类.Write(Rxjh_Z);
				发包类.Write(Rxjh_Y);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(10);
				发包类.Write4(0);
				发包类.Write4(2359296);
				发包类.Write4(uint.MaxValue);
				if (Playe.Client != null)
				{
					Playe.Client.SendPak(发包类, 26624, Playe.UserSessionID);
				}
			}
			finally
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					default:
						if (发包类 != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)发包类).Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
		}

		private void 更新NPC复活数据()
		{
			int num;
			num = 9;
			try
			{
				int num2;
				num2 = 0;
				发包类 发包类;
				发包类 = null;
				double num3;
				num3 = 0.0;
				double num4;
				num4 = 0.0;
				int num5;
				num5 = 0;
				NPC死亡 = false;
				Rxjh_HP = Max_Rxjh_HP;
				num2 = 11;
				if (_FLD_PID != 15349)
				{
					num2 = 1;
					num2 = 12;
					if (_FLD_PID != 15350)
					{
						num2 = 13;
						num2 = 5;
						if (_FLD_PID != 15121)
						{
							num2 = 3;
							num2 = 4;
							if (_FLD_PID != 15122)
							{
								num2 = 6;
								Random random;
								random = new Random();
								num5 = random.Next(0, 2);
								num3 = random.NextDouble() * 50.0;
								num4 = random.NextDouble() * 50.0;
								num2 = 8;
								if (num5 == 0)
								{
									num2 = 15;
									Rxjh_X = Rxjh_cs_X + (float)num3;
									Rxjh_Y = Rxjh_cs_Y + (float)num4;
									num2 = 18;
								}
								else
								{
									Rxjh_X = Rxjh_cs_X - (float)num3;
									Rxjh_Y = Rxjh_cs_Y - (float)num4;
									num2 = 2;
								}
								goto IL_0186;
							}
						}
						Rxjh_X = Rxjh_cs_X;
						Rxjh_Y = Rxjh_cs_Y;
						num2 = 0;
						goto IL_0186;
					}
				}
				Rxjh_X = Rxjh_cs_X;
				Rxjh_Y = Rxjh_cs_Y;
				num2 = 9;
				goto IL_0186;
				IL_0186:
				Rxjh_Z = Rxjh_cs_Z;
				发包类 = new 发包类();
				num2 = 17;
				try
				{
					发包类.Write4(1);
					发包类.Write2(FLD_INDEX);
					发包类.Write2(FLD_INDEX);
					发包类.Write2(FLD_PID);
					发包类.Write4(1);
					发包类.Write4(Rxjh_HP);
					发包类.Write4(Max_Rxjh_HP);
					发包类.Write(Rxjh_X);
					发包类.Write(Rxjh_Z);
					发包类.Write(Rxjh_Y);
					发包类.Write4(0);
					发包类.Write(FLD_FACE1);
					发包类.Write(FLD_FACE2);
					发包类.Write(Rxjh_X);
					发包类.Write(Rxjh_Z);
					发包类.Write(Rxjh_Y);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(10);
					发包类.Write4(0);
					发包类.Write4(2359296);
					发包类.Write4(uint.MaxValue);
					发送当前范围广播数据(发包类, 31488, FLD_INDEX);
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
							((IDisposable)发包类).Dispose();
							num2 = 2;
							continue;
						default:
							if (发包类 != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 16;
				if (自动复活 != null)
				{
					num2 = 14;
					自动复活.Enabled = false;
					自动复活.Close();
					自动复活.Dispose();
					自动复活 = null;
					num2 = 7;
				}
				num2 = 10;
			}
			catch (Exception ex)
			{
				if (自动复活 != null)
				{
					自动复活.Close();
					自动复活.Dispose();
					自动复活 = null;
				}
				Form1.WriteLine(1, "更新NPC复活数据   出错" + FLD_PID + "|" + Name + "   " + ex.Message);
			}
			finally
			{
				int num6;
				num6 = 0;
				while (true)
				{
					switch (num6)
					{
					case 2:
						break;
					case 1:
						自动复活.Close();
						自动复活.Dispose();
						自动复活 = null;
						num6 = 2;
						continue;
					default:
						if (自动复活 != null)
						{
							num6 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		private void 更新NPC死亡数据(Players Playe)
		{
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				if (Playe.Client != null)
				{
					Playe.Client.SendPak(发包类, 34816, FLD_INDEX);
				}
			}
			finally
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						break;
					case 1:
						((IDisposable)发包类).Dispose();
						num = 2;
						continue;
					default:
						if (发包类 != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		private void 广播NPC死亡数据()
		{
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				发送当前范围广播数据(发包类, 34816, FLD_INDEX);
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					case 0:
						((IDisposable)发包类).Dispose();
						num = 1;
						continue;
					default:
						if (发包类 != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public void 发送Move数据(float X, float Y, int int_0, int Move方式)
		{
			int num;
			num = 5;
			try
			{
				int num2;
				num2 = 0;
				发包类 发包类;
				发包类 = new 发包类();
				try
				{
					Random random;
					random = new Random(DateTime.Now.Millisecond);
					int num3;
					num3 = RNG.Next(0, 1);
					double num4;
					num4 = random.NextDouble() * (double)int_0;
					double num5;
					num5 = random.NextDouble() * (double)int_0;
					num2 = 1;
					if (num3 == 0)
					{
						num2 = 7;
						Rxjh_X = X + (float)num4;
						Rxjh_Y = Y + (float)num5;
						num2 = 2;
					}
					else
					{
						Rxjh_X = X - (float)num4;
						Rxjh_Y = Y - (float)num5;
						num2 = 8;
					}
					发包类.Write(Rxjh_X);
					发包类.Write(Rxjh_Y);
					发包类.Write(Rxjh_Z);
					发包类.Write4(-1);
					num2 = 4;
					if (FLD_PID == 5)
					{
						num2 = 5;
						发包类.Write4(0);
						num2 = 3;
					}
					else
					{
						发包类.Write4(RNG.Next(0, 2));
						num2 = 6;
					}
					发包类.Write((float)num4);
					发包类.Write4(Rxjh_HP);
					发包类.Write(Rxjh_X);
					发包类.Write(Rxjh_Z);
					发包类.Write(Rxjh_Y);
					发包类.Write4(0);
					发包类.Write2(0);
					发送当前范围广播数据(发包类, 29696, FLD_INDEX);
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
							((IDisposable)发包类).Dispose();
							num2 = 1;
							continue;
						default:
							if (发包类 != null)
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
				Form1.WriteLine(1, "发送Move数据   出错" + FLD_PID + "|" + Name + "   " + ex.Message);
			}
		}

		public void 发送攻击数据(int 攻击力, int 攻击类型, int UserSessionID, int 恢复障力)
		{
			int num;
			num = 19;
			try
			{
				int num2;
				num2 = 0;
				发包类 发包类;
				发包类 = new 发包类();
				try
				{
					发包类.Write2(UserSessionID);
					发包类.Write2(1);
					发包类.Write4(0);
					发包类.Write4(攻击力);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(恢复障力);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(攻击类型);
					发包类.Write(Rxjh_X);
					发包类.Write(15f);
					发包类.Write(Rxjh_Y);
					发包类.Write(0);
					发包类.Write(1);
					发包类.Write2(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(-1);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发送当前范围广播数据(发包类, 3072, FLD_INDEX);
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
							((IDisposable)发包类).Dispose();
							num2 = 1;
							continue;
						default:
							if (发包类 != null)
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
				string[] array;
				array = new string[6]
				{
					"发送攻击数据   出错",
					FLD_PID.ToString(),
					"|",
					Name,
					"   ",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
		}

		public void 发送当前范围广播数据(发包类 发包类_0, int int_0, int wordid)
		{
			int num;
			num = 15;
			try
			{
				int num2;
				num2 = 0;
				num2 = 3;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				IEnumerator<NpcClass> enumerator2;
				enumerator2 = null;
				NpcClass npcClass;
				npcClass = null;
				if (PlayList != null)
				{
					num2 = 2;
					enumerator = PlayList.Values.GetEnumerator();
					num2 = 1;
					try
					{
						num2 = 12;
						while (true)
						{
							num2 = 13;
							if (!enumerator.MoveNext())
							{
								break;
							}
							players = enumerator.Current;
							num2 = 20;
							if (players.Client != null)
							{
								num2 = 1;
								num2 = 7;
								if (players.Client.Running)
								{
									num2 = 11;
									num2 = 4;
									if (!players.Client.挂机)
									{
										num2 = 14;
										players.Client.SendPak(发包类_0, int_0, wordid);
										num2 = 18;
									}
									continue;
								}
							}
							num2 = 3;
							if (Contains(players))
							{
								num2 = 5;
								PlayList.Remove(players.UserSessionID);
								num2 = 8;
							}
							num2 = 2;
							if (players.NpcList != null)
							{
								num2 = 17;
								num2 = 16;
								if (players.NpcList.Count > 0)
								{
									num2 = 19;
									enumerator2 = players.NpcList.Values.GetEnumerator();
									num2 = 9;
									try
									{
										num2 = 6;
										while (true)
										{
											num2 = 3;
											if (!enumerator2.MoveNext())
											{
												break;
											}
											npcClass = enumerator2.Current;
											num2 = 5;
											if (npcClass.Contains(players))
											{
												num2 = 4;
												npcClass.PlayList.Remove(players.UserSessionID);
												num2 = 2;
											}
										}
										num2 = 1;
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
								}
							}
							num2 = 0;
							if (players.Client != null)
							{
								num2 = 21;
								Form1.WriteLine(2, "NPC发送当前范围广播数据   删除卡号人物：[" + players.Userid + "]   [" + players.UserName + "]");
								players.Client.Dispose();
								num2 = 15;
							}
						}
						num2 = 10;
						num2 = 6;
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
				}
				num2 = 0;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "NPC广播数据   出错3：" + ex);
			}
		}

		public void 更新死亡数据()
		{
			int num;
			num = 9;
			try
			{
				int num2;
				num2 = 5;
				int num3;
				num3 = 5;
				while (!NPC死亡)
				{
					num2 = 9;
					num3 = 9;
					bool flag;
					flag = true;
					while (true)
					{
						IL_024e:
						NPC死亡 = true;
						num2 = 16;
						num3 = 16;
						while (true)
						{
							switch ((!_一次性怪) ? 19 : 0)
							{
							case 8:
								return;
							case 0:
								num2 = 21;
								num3 = 21;
								goto case 21;
							case 19:
								if (自动攻击 != null)
								{
									num2 = 7;
									num3 = 7;
									goto case 7;
								}
								goto case 4;
							case 7:
								自动攻击.Enabled = false;
								num2 = 4;
								num3 = 4;
								goto case 4;
							case 4:
								num2 = 22;
								num3 = 22;
								goto case 22;
							case 21:
								if (PlayCw != null)
								{
									num2 = 17;
									num3 = 17;
									goto case 17;
								}
								goto case 1;
							case 17:
								PlayCw = null;
								num2 = 1;
								num3 = 1;
								goto case 1;
							case 1:
								Play_null();
								广播NPC死亡数据();
								Dispose();
								num2 = 13;
								num3 = 13;
								goto end_IL_025c;
							case 22:
								if (自动Move != null)
								{
									num2 = 18;
									num3 = 18;
									goto case 18;
								}
								goto case 20;
							case 18:
								自动Move.Enabled = false;
								num2 = 20;
								num3 = 20;
								goto case 20;
							case 20:
								num2 = 14;
								num3 = 14;
								goto case 14;
							case 14:
								if (自动复活 != null)
								{
									num2 = 3;
									num3 = 3;
									goto case 3;
								}
								自动复活 = new System.Timers.Timer(FLD_NEWTIME * 1000);
								自动复活.Elapsed += 自动复活事件;
								自动复活.Enabled = true;
								num2 = 15;
								num3 = 15;
								goto case 12;
							case 3:
								自动复活.Interval = FLD_NEWTIME * 1000;
								自动复活.Enabled = true;
								num2 = 12;
								num3 = 12;
								goto case 12;
							case 12:
							case 15:
								num2 = 11;
								num3 = 11;
								goto case 11;
							case 11:
								if (PlayCw != null)
								{
									num2 = 6;
									num3 = 6;
									goto case 6;
								}
								goto case 2;
							case 6:
								PlayCw = null;
								num2 = 2;
								num3 = 2;
								goto case 2;
							case 2:
								Play_null();
								广播NPC死亡数据();
								num2 = 10;
								num3 = 10;
								goto end_IL_025c;
							case 16:
								break;
							case 9:
								goto IL_024e;
							default:
								goto IL_025c;
							case 10:
							case 13:
								goto end_IL_025c;
							}
						}
					}
					continue;
					end_IL_025c:
					break;
					IL_025c:;
				}
				num2 = 8;
				num3 = 8;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "更新死亡数据   出错" + FLD_PID + "|" + Name + "   " + ex.Message);
			}
		}

		public void 发送采药数据()
		{
			if (IsNpc == 2)
			{
				if (自动复活 != null)
				{
					自动复活.Interval = FLD_NEWTIME * 1000;
					自动复活.Enabled = true;
				}
				else
				{
					自动复活 = new System.Timers.Timer(FLD_NEWTIME * 1000);
					自动复活.Elapsed += 自动复活事件;
					自动复活.Enabled = true;
				}
				PlayCw = null;
				Play_null();
				广播NPC死亡数据();
			}
		}

		public void 发送怪物一次性死亡数据()
		{
			int num;
			num = 1;
			try
			{
				异常状态列表();
				结束异常掉血状态列表();
				if (IsNpc != 1 && !NPC死亡)
				{
					if (PlayCw != null)
					{
						PlayCw = null;
					}
					Play_null();
					广播NPC死亡数据();
					Dispose();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "发送死亡数据   出错" + FLD_PID + "|" + Name + "   " + ex.Message);
			}
		}

		public void 发送死亡数据(int UserWorldId)
		{
			int num;
			num = 17;
			int num2;
			num2 = 0;
			Players value;
			value = null;
			任务类 任务类;
			任务类 = null;
			List<任务阶段类>.Enumerator enumerator;
			enumerator = default(List<任务阶段类>.Enumerator);
			Dictionary<int, 阶段需要物品类>.ValueCollection.Enumerator enumerator3;
			enumerator3 = default(Dictionary<int, 阶段需要物品类>.ValueCollection.Enumerator);
			任务阶段类 任务阶段类;
			任务阶段类 = null;
			int num3;
			num3 = 0;
			Players players;
			players = null;
			Dictionary<int, 任务类>.ValueCollection.Enumerator enumerator4;
			enumerator4 = default(Dictionary<int, 任务类>.ValueCollection.Enumerator);
			List<任务阶段类>.Enumerator enumerator5;
			enumerator5 = default(List<任务阶段类>.Enumerator);
			任务阶段类 任务阶段类2;
			任务阶段类2 = null;
			Dictionary<int, 阶段需要物品类>.ValueCollection.Enumerator enumerator6;
			enumerator6 = default(Dictionary<int, 阶段需要物品类>.ValueCollection.Enumerator);
			阶段需要物品类 阶段需要物品类;
			阶段需要物品类 = null;
			任务阶段类 任务阶段类3;
			任务阶段类3 = null;
			List<任务阶段类>.Enumerator enumerator7;
			enumerator7 = default(List<任务阶段类>.Enumerator);
			任务类 任务类2;
			任务类2 = null;
			IEnumerator<Players> enumerator8;
			enumerator8 = null;
			阶段需要物品类 阶段需要物品类2;
			阶段需要物品类2 = null;
			组队Class value2;
			value2 = null;
			List<任务阶段类>.Enumerator enumerator9;
			enumerator9 = default(List<任务阶段类>.Enumerator);
			任务阶段类 任务阶段类4;
			任务阶段类4 = null;
			Players value3;
			value3 = null;
			IEnumerator<Players> enumerator10;
			enumerator10 = null;
			Players players2;
			players2 = null;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			int num6;
			num6 = 0;
			num2 = 1;
			if (!PlayList.TryGetValue(UserWorldId, out value))
			{
				return;
			}
			num2 = 0;
			try
			{
				using (Dictionary<int, 任务类>.ValueCollection.Enumerator enumerator2 = value.任务.Values.GetEnumerator())
				{
					num2 = 1;
					while (true)
					{
						num2 = 3;
						if (!enumerator2.MoveNext())
						{
							break;
						}
						任务类 = enumerator2.Current;
						enumerator = 任务类.任务阶段.GetEnumerator();
						num2 = 2;
						try
						{
							num2 = 18;
							while (true)
							{
								num2 = 16;
								if (!enumerator.MoveNext())
								{
									break;
								}
								任务阶段类 = enumerator.Current;
								num2 = 4;
								if (任务阶段类.阶段状态 != 1)
								{
									continue;
								}
								num2 = 13;
								num2 = 12;
								if (任务阶段类.阶段需要物品_.Count <= 0)
								{
									continue;
								}
								num2 = 3;
								num3 = 15;
								任务类2 = new 任务类().GetRW(任务类.RwID);
								enumerator9 = 任务类2.任务阶段.GetEnumerator();
								num2 = 0;
								try
								{
									num2 = 4;
									while (true)
									{
										num2 = 2;
										if (enumerator9.MoveNext())
										{
											任务阶段类4 = enumerator9.Current;
											num2 = 1;
											if (任务阶段类4.阶段ID == 任务阶段类.阶段ID)
											{
												num2 = 5;
												num3 = 任务阶段类4.难度系数;
												任务阶段类.阶段需要物品_ = 任务阶段类4.阶段需要物品_;
												num2 = 3;
												break;
											}
											continue;
										}
										num2 = 6;
										break;
									}
									num2 = 0;
								}
								finally
								{
									((IDisposable)enumerator9).Dispose();
								}
								num6 = 任务类.RwID;
								num2 = 5;
								if (num6 == 45)
								{
									num2 = 17;
									num2 = 7;
									if (15062 == FLD_PID)
									{
										num2 = 8;
										value.设置任务物品(900000099, 1);
										num2 = 9;
									}
								}
								num2 = 14;
								if (num6 == 46)
								{
									num2 = 6;
									num2 = 19;
									if (15072 == FLD_PID)
									{
										num2 = 1;
										value.设置任务物品(900000101, 1);
										num2 = 2;
									}
								}
								enumerator3 = 任务阶段类.阶段需要物品_.Values.GetEnumerator();
								num2 = 15;
								try
								{
									num2 = 12;
									while (true)
									{
										num2 = 6;
										if (!enumerator3.MoveNext())
										{
											break;
										}
										阶段需要物品类2 = enumerator3.Current;
										num2 = 3;
										if (阶段需要物品类2.怪物ID != FLD_PID)
										{
											continue;
										}
										num2 = 8;
										num2 = 1;
										if (value.CheckItem(阶段需要物品类2.物品ID, 阶段需要物品类2.物品总数))
										{
											continue;
										}
										num2 = 9;
										num2 = 14;
										if (RNG.Next(1, 100) < num3)
										{
											continue;
										}
										num2 = 10;
										value.设置任务物品(阶段需要物品类2.物品ID, 1);
										num2 = 15;
										if (value.组队id == 0)
										{
											continue;
										}
										num2 = 13;
										num2 = 7;
										if (value.组队阶段 != 2)
										{
											continue;
										}
										num2 = 5;
										num2 = 4;
										if (!World.W组队.TryGetValue(value.组队id, out value2))
										{
											continue;
										}
										num2 = 0;
										enumerator8 = value2.队员列表.Values.GetEnumerator();
										num2 = 11;
										try
										{
											num2 = 8;
											while (true)
											{
												num2 = 1;
												if (!enumerator8.MoveNext())
												{
													break;
												}
												players = enumerator8.Current;
												num2 = 7;
												if (!Check_Radius_Player(1000, players))
												{
													continue;
												}
												num2 = 5;
												num2 = 12;
												if (players.人物_HP <= 0)
												{
													continue;
												}
												num2 = 4;
												num2 = 3;
												if (players.Player死亡)
												{
													continue;
												}
												num2 = 2;
												num2 = 0;
												if (value.UserSessionID == players.UserSessionID)
												{
													continue;
												}
												num2 = 9;
												enumerator4 = players.任务.Values.GetEnumerator();
												num2 = 6;
												try
												{
													num2 = 2;
													while (true)
													{
														num2 = 0;
														if (!enumerator4.MoveNext())
														{
															break;
														}
														任务类 current;
														current = enumerator4.Current;
														enumerator5 = current.任务阶段.GetEnumerator();
														num2 = 3;
														try
														{
															num2 = 5;
															while (true)
															{
																num2 = 9;
																if (!enumerator5.MoveNext())
																{
																	break;
																}
																任务阶段类2 = enumerator5.Current;
																num2 = 1;
																if (任务阶段类2.阶段需要物品_.Count <= 0)
																{
																	continue;
																}
																num2 = 8;
																num2 = 2;
																if (任务阶段类2.阶段状态 != 1)
																{
																	continue;
																}
																num2 = 3;
																enumerator7 = 任务类2.任务阶段.GetEnumerator();
																num2 = 4;
																try
																{
																	num2 = 2;
																	while (true)
																	{
																		num2 = 0;
																		if (enumerator7.MoveNext())
																		{
																			任务阶段类3 = enumerator7.Current;
																			num2 = 3;
																			if (任务阶段类3.阶段ID == 任务阶段类2.阶段ID)
																			{
																				num2 = 6;
																				任务阶段类2.阶段需要物品_ = 任务阶段类3.阶段需要物品_;
																				num2 = 1;
																				break;
																			}
																			continue;
																		}
																		num2 = 4;
																		break;
																	}
																	num2 = 5;
																}
																finally
																{
																	((IDisposable)enumerator7).Dispose();
																}
																enumerator6 = 任务阶段类2.阶段需要物品_.Values.GetEnumerator();
																num2 = 6;
																try
																{
																	num2 = 7;
																	while (true)
																	{
																		num2 = 5;
																		if (!enumerator6.MoveNext())
																		{
																			break;
																		}
																		阶段需要物品类 = enumerator6.Current;
																		num2 = 4;
																		if (阶段需要物品类.怪物ID == FLD_PID)
																		{
																			num2 = 6;
																			num2 = 2;
																			if (!players.CheckItem(阶段需要物品类.物品ID, 阶段需要物品类.物品总数))
																			{
																				num2 = 1;
																				players.设置任务物品(阶段需要物品类.物品ID, 1);
																				num2 = 0;
																			}
																		}
																	}
																	num2 = 3;
																	num2 = 8;
																}
																finally
																{
																	((IDisposable)enumerator6).Dispose();
																}
															}
															num2 = 7;
															num2 = 0;
														}
														finally
														{
															((IDisposable)enumerator5).Dispose();
														}
													}
													num2 = 4;
													num2 = 1;
												}
												finally
												{
													((IDisposable)enumerator4).Dispose();
												}
											}
											num2 = 10;
											num2 = 11;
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
													if (enumerator8 != null)
													{
														num2 = 1;
														continue;
													}
													break;
												case 1:
													enumerator8.Dispose();
													num2 = 0;
													continue;
												}
												break;
											}
										}
									}
									num2 = 2;
									num2 = 16;
								}
								finally
								{
									((IDisposable)enumerator3).Dispose();
								}
							}
							num2 = 10;
							num2 = 11;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
					}
					num2 = 4;
					num2 = 0;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "掉落任务物品出错   怪物ID-" + FLD_PID + "|任务ID-" + num6 + "|" + ex.Message);
			}
			num2 = 2;
			try
			{
				异常状态列表();
				结束异常掉血状态列表();
				num2 = 17;
				if (IsNpc != 1)
				{
					num2 = 56;
					num2 = 49;
					if (!NPC死亡)
					{
						num2 = 18;
						num2 = 14;
						if (FLD_BOSS == 1)
						{
							num2 = 40;
							num2 = 13;
							if (Rxjh_Map == 101)
							{
								num2 = 38;
								num5 = RNG.Next(6, 10);
								num4 = 0;
								num2 = 3;
								while (true)
								{
									num2 = 65;
									if (num4 >= num5)
									{
										break;
									}
									num2 = 26;
									if (World.allConnectedChars.TryGetValue(BossPlayerWid, out value))
									{
										num2 = 0;
										num2 = 64;
										if (Check_Radius_Player(1000, value))
										{
											num2 = 29;
											Boss暴物品(value);
											num2 = 9;
										}
									}
									num4++;
									num2 = 24;
								}
								num2 = 21;
								num2 = 10;
								goto IL_0981;
							}
						}
						num2 = 11;
						if (PlayList.TryGetValue(UserWorldId, out value))
						{
							num2 = 6;
							num2 = 54;
							if (value.Player_Level - Level >= World.获得经验等级差)
							{
								num2 = 16;
								num2 = 44;
								if (FLD_BOSS == 0)
								{
									goto IL_0981;
								}
								num2 = 51;
							}
							暴物品(value);
							num2 = 7;
						}
						else
						{
							Math.Abs(PlayCw.Playe.Player_Level - Level);
							num2 = 61;
							if (UserWorldId > 40000)
							{
								num2 = 19;
								num2 = 52;
								if (PlayCw != null)
								{
									num2 = 53;
									num2 = 25;
									if (PlayCw.Playe != null)
									{
										num2 = 60;
										num2 = 20;
										if (PlayCw.Playe.Player_Level - Level < World.获得经验等级差)
										{
											num2 = 33;
											暴物品(PlayCw.Playe);
											num2 = 46;
											goto IL_0981;
										}
									}
								}
							}
							暴物品(null);
							num2 = 39;
						}
						goto IL_0981;
					}
				}
				goto IL_0d31;
				IL_0981:
				enumerator10 = World.allConnectedChars.Values.GetEnumerator();
				num2 = 66;
				try
				{
					num2 = 5;
					while (true)
					{
						num2 = 15;
						if (!enumerator10.MoveNext())
						{
							break;
						}
						players2 = enumerator10.Current;
						num2 = 0;
						if (players2.Player_FLD_Map != 42001)
						{
							continue;
						}
						num2 = 12;
						num2 = 16;
						if (World.allConnectedChars.TryGetValue(UserWorldId, out value3))
						{
							num2 = 14;
							num2 = 11;
							if (FLD_PID == 16430)
							{
								num2 = 9;
								发包类 发包类_;
								发包类_ = new 发包类();
								players2.Client.SendPak(发包类_, 34816, FLD_INDEX);
								players2.天魔神宫正城门已开启();
								World.天魔神宫大门是否死亡 = 1;
								num2 = 6;
							}
							num2 = 3;
							if (FLD_PID == 16431)
							{
								num2 = 7;
								发包类 发包类_2;
								发包类_2 = new 发包类();
								players2.Client.SendPak(发包类_2, 34816, FLD_INDEX);
								players2.天魔神宫东城门已开启();
								World.天魔神宫大门是否死亡 = 1;
								num2 = 2;
							}
							num2 = 1;
							if (FLD_PID == 16435)
							{
								num2 = 4;
								DBA.ExeSqlCommand("DELETE FROM 攻城城主");
								value3.天魔神宫雕像击杀();
								players2.天魔神宫攻城胜利包(value3);
								players2.天魔神宫雕像击杀Move(players2);
								World.天魔神宫雕像是否死亡 = 1;
								num2 = 13;
							}
						}
					}
					num2 = 8;
					num2 = 10;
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
							if (enumerator10 != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							enumerator10.Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				NPC死亡 = true;
				num2 = 55;
				if (_一次性怪)
				{
					num2 = 62;
					num2 = 35;
					if (PlayCw != null)
					{
						num2 = 2;
						PlayCw = null;
						num2 = 12;
					}
					Play_null();
					广播NPC死亡数据();
					Dispose();
					num2 = 28;
					goto IL_0d31;
				}
				num2 = 15;
				if (自动攻击 != null)
				{
					num2 = 27;
					自动攻击.Enabled = false;
					num2 = 58;
				}
				num2 = 42;
				if (自动Move != null)
				{
					num2 = 43;
					自动Move.Enabled = true;
					num2 = 30;
				}
				num2 = 41;
				if (World.势力战进程 == 3)
				{
					num2 = 4;
					num2 = 23;
					if (_FLD_PID != 15121)
					{
						num2 = 57;
						num2 = 34;
						if (_FLD_PID != 15122)
						{
							goto IL_0c79;
						}
						num2 = 36;
					}
					num2 = 63;
					if (_FLD_PID != 15122)
					{
						num2 = 32;
						World.势力战正分数 += 500;
						num2 = 5;
					}
					else
					{
						World.势力战邪分数 += 500;
						num2 = 59;
					}
				}
				goto IL_0c79;
				IL_0c79:
				num2 = 45;
				if (自动复活 != null)
				{
					num2 = 8;
					自动复活.Interval = FLD_NEWTIME * 1000;
					自动复活.Enabled = true;
					num2 = 1;
				}
				else
				{
					自动复活 = new System.Timers.Timer(FLD_NEWTIME * 1000);
					自动复活.Elapsed += 自动复活事件;
					自动复活.Enabled = true;
					num2 = 22;
				}
				num2 = 37;
				if (PlayCw != null)
				{
					num2 = 48;
					PlayCw = null;
					num2 = 47;
				}
				Play_null();
				广播NPC死亡数据();
				num2 = 31;
				goto IL_0d31;
				IL_0d31:
				num2 = 50;
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "发送死亡数据   出错" + FLD_PID + "|" + Name + "   " + ex2.Message);
			}
		}

		public void 发送反伤攻击数据(int 攻击力, int 人物ID)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA551C0000A42789000C002C0100000F0000000100000000000000000000000055AA");
			System.Buffer.BlockCopy(Buffer.GetBytes(FLD_INDEX), 0, array, 5, 2);
			System.Buffer.BlockCopy(Buffer.GetBytes(人物ID), 0, array, 11, 2);
			System.Buffer.BlockCopy(Buffer.GetBytes(攻击力), 0, array, 19, 2);
			广播数据(array, array.Length);
		}

		public byte[] 掉出物品(DropClass drop, Players yxqname)
		{
			int num;
			num = 0;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				double num4;
				num4 = 0.0;
				double num5;
				num5 = 0.0;
				byte[] array;
				array = null;
				地面物品类 地面物品类;
				地面物品类 = null;
				ItmeClass value;
				value = null;
				long dBItmeId;
				dBItmeId = RxjhClass.GetDBItmeId();
				byte[] array2;
				array2 = new byte[World.数据库单个物品大小];
				byte[] bytes;
				bytes = Buffer.GetBytes(dBItmeId);
				byte[] array3;
				array3 = new byte[56];
				if (!World.Itme.TryGetValue(drop.FLD_PID, out value))
				{
					return null;
				}
				if (value.FLD_QUESTITEM != 1)
				{
					try
					{
						if (World.Droplog)
						{
							Form1.WriteLine(4, "物品掉落--物品名:" + drop.FLD_NAME + "   属性1[" + drop.FLD_MAGIC0 + "]属性2[" + drop.FLD_MAGIC1 + "]属性3[" + drop.FLD_MAGIC2 + "]属性4[" + drop.FLD_MAGIC3 + "]属性5[" + drop.FLD_MAGIC4 + "]");
						}
						//if (drop.是否开启公告 == 1) // thong bao drop item từ boss
						//{
						//	string text;
						//	text = "恭喜玩家[" + yxqname.UserName + "]在->" + 坐标Class.getmapname(yxqname.Player_FLD_Map) + "<-" + Name + "获得->" + drop.FLD_NAME + "<-";
						//	World.conn.发送("刷怪掉宝|" + 22 + "|" + text + "|" + World.服务器ID);
						//}
						System.Buffer.BlockCopy(Buffer.GetBytes(drop.FLD_MAGIC0), 0, array3, 0, 4);
						System.Buffer.BlockCopy(Buffer.GetBytes(drop.FLD_MAGIC1), 0, array3, 4, 4);
						System.Buffer.BlockCopy(Buffer.GetBytes(drop.FLD_MAGIC2), 0, array3, 8, 4);
						System.Buffer.BlockCopy(Buffer.GetBytes(drop.FLD_MAGIC3), 0, array3, 12, 4);
						System.Buffer.BlockCopy(Buffer.GetBytes(drop.FLD_MAGIC4), 0, array3, 16, 4);
						System.Buffer.BlockCopy(bytes, 0, array2, 0, 4);
						System.Buffer.BlockCopy(array3, 0, array2, 16, 20);
						System.Buffer.BlockCopy(Buffer.GetBytes(drop.FLD_PID), 0, array2, 8, 4);
						System.Buffer.BlockCopy(Buffer.GetBytes(1), 0, array2, 12, 4);
						if (value.FLD_NJ > 0 && (value.FLD_RESIDE2 == 1 || value.FLD_RESIDE2 == 2 || value.FLD_RESIDE2 == 5 || value.FLD_RESIDE2 == 4 || value.FLD_RESIDE2 == 6))
						{
							System.Buffer.BlockCopy(Buffer.GetBytes(1000), 0, array2, 60, 2);
						}
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "掉出物品1   出错   " + FLD_PID + "|" + Name + "   " + ex.Message);
						return null;
					}
					地面物品类 value2;
					try
					{
						if (FLD_BOSS == 0)
						{
							地面物品类 = new 地面物品类(array2, Rxjh_X, Rxjh_Y, Rxjh_Z, Rxjh_Map, yxqname, 0);
						}
						else
						{
							Random random;
							random = new Random();
							num3 = random.Next(0, 2);
							num4 = random.NextDouble() * 25.0;
							num5 = random.NextDouble() * 25.0;
							地面物品类 地面物品类2;
							地面物品类2 = ((num3 != 0) ? new 地面物品类(array2, Rxjh_X - (float)num4, Rxjh_Y - (float)num5, Rxjh_Z, Rxjh_Map, yxqname, 0) : new 地面物品类(array2, Rxjh_X + (float)num4, Rxjh_Y + (float)num5, Rxjh_Z, Rxjh_Map, yxqname, 0));
							地面物品类 = 地面物品类2;
						}
						if (地面物品类 == null)
						{
							Form1.WriteLine(1, "掉出物品2   出错   " + FLD_PID + "|" + Name);
							return null;
						}
						if (!World.ItmeTeM.TryGetValue(dBItmeId, out value2))
						{
							World.ItmeTeM.Add(dBItmeId, 地面物品类);
						}
					}
					catch (Exception ex2)
					{
						Form1.WriteLine(1, "掉出物品3   出错   " + FLD_PID + "|" + Name + "   " + ex2.Message);
						return null;
					}
					try
					{
						if (World.ItmeTeM.TryGetValue(dBItmeId, out value2))
						{
							地面物品类.获取范围玩家发送地面增加物品数据包();
						}
						return array2;
					}
					catch (Exception ex3)
					{
						Form1.WriteLine(1, "掉出物品4   出错   " + FLD_PID + "|" + Name + "   " + ex3.Message);
						return null;
					}
				}
				if (yxqname != null)
				{
					num2 = yxqname.得到包裹空位(yxqname);
					if (num2 != -1)
					{
						yxqname.增加物品(bytes, Buffer.GetBytes(drop.FLD_PID), num2, Buffer.GetBytes(1), new byte[56]);
					}
				}
				return null;
			}
			catch (Exception ex4)
			{
				Form1.WriteLine(1, "掉出物品5   出错   " + FLD_PID + "|" + Name + "   " + ex4.Message);
				return null;
			}
			finally
			{
				drop.FLD_PID = drop.FLD_PIDNew;
				drop.FLD_MAGIC0 = drop.FLD_MAGICNew0;
				drop.FLD_MAGIC1 = drop.FLD_MAGICNew1;
				drop.FLD_MAGIC2 = drop.FLD_MAGICNew2;
				drop.FLD_MAGIC3 = drop.FLD_MAGICNew3;
				drop.FLD_MAGIC4 = drop.FLD_MAGICNew4;
			}
		}

		public void 暴物品(Players yxqname)
		{
			int num;
			num = 14;
			try
			{
				int num2;
				num2 = 0;
				if (Rxjh_Map == 801)
				{
					yxqname = null;
				}
				switch (FLD_BOSS)
				{
				case 0:
					暴物品2(yxqname);
					break;
				case 1:
					Boss暴物品(yxqname);
					break;
				case 2:
					GS暴物品(1, 9, yxqname);
					break;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "暴物品   出错：" + ex);
			}
		}

		public void GS暴物品(int int_0, int maxsl, Players yxqname)
		{
			int num;
			num = 16;
			try
			{
				List<DropClass> list;
				list = null;
				List<DropClass>.Enumerator enumerator;
				enumerator = default(List<DropClass>.Enumerator);
				List<DropShuXClass>.Enumerator enumerator5;
				enumerator5 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass;
				dropShuXClass = null;
				int num12;
				num12 = 0;
				int num18;
				num18 = 0;
				DropClass dropClass;
				dropClass = null;
				int num19;
				num19 = 0;
				DropShuXClass dropShuXClass4;
				dropShuXClass4 = null;
				List<DropShuXClass>.Enumerator enumerator6;
				enumerator6 = default(List<DropShuXClass>.Enumerator);
				int num20;
				num20 = 0;
				int num21;
				num21 = 0;
				List<DropShuXClass>.Enumerator enumerator7;
				enumerator7 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass5;
				dropShuXClass5 = null;
				int num22;
				num22 = 0;
				int num23;
				num23 = 0;
				int num24;
				num24 = 0;
				int num2;
				num2 = 0;
				List<DropShuXClass>.Enumerator enumerator8;
				enumerator8 = default(List<DropShuXClass>.Enumerator);
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				List<DropShuXClass>.Enumerator enumerator9;
				enumerator9 = default(List<DropShuXClass>.Enumerator);
				List<DropShuXClass>.Enumerator enumerator10;
				enumerator10 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass6;
				dropShuXClass6 = null;
				int num5;
				num5 = 0;
				int num6;
				num6 = 0;
				int num7;
				num7 = 0;
				DropShuXClass dropShuXClass7;
				dropShuXClass7 = null;
				int num8;
				num8 = 0;
				List<DropShuXClass>.Enumerator enumerator11;
				enumerator11 = default(List<DropShuXClass>.Enumerator);
				int num9;
				num9 = 0;
				int num10;
				num10 = 0;
				List<DropShuXClass>.Enumerator enumerator12;
				enumerator12 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass8;
				dropShuXClass8 = null;
				int num11;
				num11 = 0;
				int num13;
				num13 = 0;
				List<DropShuXClass>.Enumerator enumerator2;
				enumerator2 = default(List<DropShuXClass>.Enumerator);
				int num14;
				num14 = 0;
				int num15;
				num15 = 0;
				List<DropShuXClass>.Enumerator enumerator3;
				enumerator3 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass9;
				dropShuXClass9 = null;
				List<DropShuXClass>.Enumerator enumerator4;
				enumerator4 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass10;
				dropShuXClass10 = null;
				int num16;
				num16 = 0;
				int num17;
				num17 = 0;
				DropShuXClass dropShuXClass11;
				dropShuXClass11 = null;
				DropShuXClass dropShuXClass2;
				dropShuXClass2 = null;
				DropShuXClass dropShuXClass3;
				dropShuXClass3 = null;
				if (Rxjh_Exp <= 0)
				{
					return;
				}
				list = DropClass.GetGSDrop(Level, int_0, maxsl);
				if (list == null)
				{
					return;
				}
				foreach (DropClass item in list)
				{
					if (item == null)
					{
						continue;
					}
					switch (item.FLD_PID)
					{
					case 800000002:
						if (item.FLD_MAGIC0 == 10)
						{
							num8 = 0;
							num7 = RNG.Next(1, 100);
							foreach (DropShuXClass item5 in item.DropShuX)
							{
								if (num7 <= item5.Max)
								{
									num8 = RNG.Next(item5.ShuXMin, item5.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num8;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 800000001:
						if (item.FLD_MAGIC0 == 10)
						{
							num24 = 0;
							num2 = RNG.Next(1, 100);
							foreach (DropShuXClass item6 in item.DropShuX)
							{
								if (num2 <= item6.Max)
								{
									num24 = RNG.Next(item6.ShuXMin, item6.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num24;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 800000023:
						if (item.FLD_MAGIC0 == 10)
						{
							num3 = 0;
							num4 = RNG.Next(1, 100);
							foreach (DropShuXClass item7 in item.DropShuX)
							{
								if (num4 <= item7.Max)
								{
									num3 = RNG.Next(item7.ShuXMin, item7.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num3;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 800000013:
						if (item.FLD_MAGIC0 == 10)
						{
							num23 = 0;
							num22 = RNG.Next(1, 100);
							foreach (DropShuXClass item8 in item.DropShuX)
							{
								if (num22 <= item8.Max)
								{
									num23 = RNG.Next(item8.ShuXMin, item8.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num23;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 800000047:
						if (item.FLD_MAGIC0 == 10)
						{
							num11 = 0;
							num13 = RNG.Next(1, 100);
							foreach (DropShuXClass item9 in item.DropShuX)
							{
								if (num13 <= item9.Max)
								{
									num11 = RNG.Next(item9.ShuXMin, item9.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num11;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = RNG.Next(23, 51);
						}
						break;
					case 800000046:
						if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = RNG.Next(1, 22);
						}
						break;
					case 1000000321:
						item.FLD_MAGIC0 = RNG.Next(1001, 2999);
						item.FLD_MAGIC1 = RNG.Next(10, 50);
						break;
					case 800000062:
						if (item.FLD_MAGIC0 == 10)
						{
							num19 = 0;
							num20 = RNG.Next(1, 100);
							foreach (DropShuXClass item10 in item.DropShuX)
							{
								if (num20 <= item10.Max)
								{
									num19 = RNG.Next(item10.ShuXMin, item10.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num19;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 800000061:
						if (item.FLD_MAGIC0 == 10)
						{
							num5 = 0;
							num6 = RNG.Next(1, 100);
							foreach (DropShuXClass item11 in item.DropShuX)
							{
								if (num6 <= item11.Max)
								{
									num5 = RNG.Next(item11.ShuXMin, item11.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num5;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 800000025:
						if (item.FLD_MAGIC0 == 10)
						{
							num18 = 0;
							num12 = RNG.Next(1, 100);
							foreach (DropShuXClass item12 in item.DropShuX)
							{
								if (num12 <= item12.Max)
								{
									num18 = RNG.Next(item12.ShuXMin, item12.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num18;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 1000000325:
						item.FLD_MAGIC0 = RNG.Next(1001, 2999);
						item.FLD_MAGIC1 = RNG.Next(400, 699);
						break;
					case 800000032:
						item.FLD_MAGIC0 = World.GetValue(800000032, 5);
						break;
					case 800000033:
						item.FLD_MAGIC0 = World.GetValue(800000033, 5);
						break;
					case 800000031:
						item.FLD_MAGIC0 = World.GetValue(800000031, 5);
						break;
					case 800000028:
						item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						break;
					case 800000026:
						if (item.FLD_MAGIC0 == 10)
						{
							num9 = 0;
							num10 = RNG.Next(1, 100);
							foreach (DropShuXClass item2 in item.DropShuX)
							{
								if (num10 <= item2.Max)
								{
									num9 = RNG.Next(item2.ShuXMin, item2.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num9;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 1000000327:
						item.FLD_MAGIC0 = RNG.Next(1001, 2999);
						item.FLD_MAGIC1 = RNG.Next(2000, 2499);
						break;
					case 800000024:
						if (item.FLD_MAGIC0 == 10)
						{
							num16 = 0;
							num17 = RNG.Next(1, 100);
							foreach (DropShuXClass item3 in item.DropShuX)
							{
								if (num17 <= item3.Max)
								{
									num16 = RNG.Next(item3.ShuXMin, item3.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num16;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					default:
						if (item.FLD_MAGIC0 != 10)
						{
							break;
						}
						num14 = 0;
						num15 = RNG.Next(1, 100);
						foreach (DropShuXClass item4 in item.DropShuX)
						{
							if (num15 <= item4.Max)
							{
								num14 = RNG.Next(item4.ShuXMin, item4.ShuXMax - 1);
								break;
							}
						}
						item.FLD_MAGIC0 = num14;
						break;
					case 800000030:
						item.FLD_MAGIC0 = World.GetValue(800000030, 5);
						break;
					case 1000000323:
						item.FLD_MAGIC0 = RNG.Next(1001, 2999);
						item.FLD_MAGIC1 = RNG.Next(100, 150);
						break;
					}
					掉出物品(item, yxqname);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "暴物品   出错：" + ex);
			}
		}

		public void Boss暴物品(Players yxqname)
		{
			int num;
			num = 13;
			try
			{
				int num12;
				num12 = 0;
				DropShuXClass dropShuXClass;
				dropShuXClass = null;
				List<DropShuXClass>.Enumerator enumerator;
				enumerator = default(List<DropShuXClass>.Enumerator);
				int num20;
				num20 = 0;
				DropClass dropClass;
				dropClass = null;
				int num21;
				num21 = 0;
				DropShuXClass dropShuXClass4;
				dropShuXClass4 = null;
				List<DropShuXClass>.Enumerator enumerator5;
				enumerator5 = default(List<DropShuXClass>.Enumerator);
				int num22;
				num22 = 0;
				int num23;
				num23 = 0;
				DropShuXClass dropShuXClass5;
				dropShuXClass5 = null;
				int num24;
				num24 = 0;
				List<DropShuXClass>.Enumerator enumerator6;
				enumerator6 = default(List<DropShuXClass>.Enumerator);
				int num25;
				num25 = 0;
				int num26;
				num26 = 0;
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				List<DropShuXClass>.Enumerator enumerator7;
				enumerator7 = default(List<DropShuXClass>.Enumerator);
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				List<DropShuXClass>.Enumerator enumerator8;
				enumerator8 = default(List<DropShuXClass>.Enumerator);
				List<DropShuXClass>.Enumerator enumerator9;
				enumerator9 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass6;
				dropShuXClass6 = null;
				int num6;
				num6 = 0;
				int num7;
				num7 = 0;
				int num8;
				num8 = 0;
				int num9;
				num9 = 0;
				List<DropShuXClass>.Enumerator enumerator10;
				enumerator10 = default(List<DropShuXClass>.Enumerator);
				int num10;
				num10 = 0;
				int num11;
				num11 = 0;
				List<DropShuXClass>.Enumerator enumerator11;
				enumerator11 = default(List<DropShuXClass>.Enumerator);
				List<DropClass>.Enumerator enumerator12;
				enumerator12 = default(List<DropClass>.Enumerator);
				DropShuXClass dropShuXClass7;
				dropShuXClass7 = null;
				DropShuXClass dropShuXClass8;
				dropShuXClass8 = null;
				List<DropShuXClass>.Enumerator enumerator2;
				enumerator2 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass9;
				dropShuXClass9 = null;
				int num13;
				num13 = 0;
				int num14;
				num14 = 0;
				int num15;
				num15 = 0;
				int num16;
				num16 = 0;
				List<DropShuXClass>.Enumerator enumerator3;
				enumerator3 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass10;
				dropShuXClass10 = null;
				int num17;
				num17 = 0;
				int num18;
				num18 = 0;
				List<DropShuXClass>.Enumerator enumerator4;
				enumerator4 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass11;
				dropShuXClass11 = null;
				DropShuXClass dropShuXClass2;
				dropShuXClass2 = null;
				DropShuXClass dropShuXClass3;
				dropShuXClass3 = null;
				List<DropClass> list;
				list = null;
				int num19;
				num19 = 0;
				if (Rxjh_Exp <= 0)
				{
					Form1.WriteLine(1, "Boss暴物品   出错：this.Rxjh_Exp   <=   0");
					return;
				}
				num19 = World.暴率;
				if (yxqname != null)
				{
					if (yxqname.FLD_人物_追加_物品掉落概率百分比 > 0.0)
					{
						num19 += (int)((double)num19 * yxqname.FLD_人物_追加_物品掉落概率百分比);
					}
					if (yxqname.查询天关地图(yxqname.Player_FLD_Map))
					{
						yxqname.得到天关福利加成(1, yxqname.Player_FLD_Map);
					}
				}
				list = DropClass.GetBossDrop(Level);
				if (list == null)
				{
					Form1.WriteLine(1, "Boss暴物品   出错：bossdrop   ==   null");
					return;
				}
				foreach (DropClass item in list)
				{
					if (item == null)
					{
						continue;
					}
					switch (item.FLD_PID)
					{
					case 800000002:
						if (item.FLD_MAGIC0 == 10)
						{
							num15 = 0;
							num16 = RNG.Next(1, 100);
							foreach (DropShuXClass item5 in item.DropShuX)
							{
								if (num16 <= item5.Max)
								{
									num15 = RNG.Next(item5.ShuXMin, item5.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num15;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						}
						break;
					case 800000001:
						if (item.FLD_MAGIC0 == 10)
						{
							num12 = 0;
							num20 = RNG.Next(1, 100);
							foreach (DropShuXClass item6 in item.DropShuX)
							{
								if (num20 <= item6.Max)
								{
									num12 = RNG.Next(item6.ShuXMin, item6.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num12;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						}
						break;
					case 800000023:
						if (item.FLD_MAGIC0 == 10)
						{
							num7 = 0;
							num6 = RNG.Next(1, 100);
							foreach (DropShuXClass item7 in item.DropShuX)
							{
								if (num6 <= item7.Max)
								{
									num7 = RNG.Next(item7.ShuXMin, item7.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num7;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						}
						break;
					case 800000013:
						if (item.FLD_MAGIC0 == 10)
						{
							num13 = 0;
							num14 = RNG.Next(1, 100);
							foreach (DropShuXClass item8 in item.DropShuX)
							{
								if (num14 <= item8.Max)
								{
									num13 = RNG.Next(item8.ShuXMin, item8.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num13;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 5);
						}
						break;
					case 800000047:
						if (item.FLD_MAGIC0 == 10)
						{
							num22 = 0;
							num21 = RNG.Next(1, 100);
							foreach (DropShuXClass item9 in item.DropShuX)
							{
								if (num21 <= item9.Max)
								{
									num22 = RNG.Next(item9.ShuXMin, item9.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num22;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = RNG.Next(23, 51);
						}
						break;
					case 800000046:
						if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = RNG.Next(1, 22);
						}
						break;
					case 1000000321:
						item.FLD_MAGIC0 = RNG.Next(1001, 2999);
						item.FLD_MAGIC1 = RNG.Next(10, 50);
						break;
					case 800000062:
						if (item.FLD_MAGIC0 == 10)
						{
							num17 = 0;
							num18 = RNG.Next(1, 100);
							foreach (DropShuXClass item10 in item.DropShuX)
							{
								if (num18 <= item10.Max)
								{
									num17 = RNG.Next(item10.ShuXMin, item10.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num17;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						}
						break;
					case 800000061:
						if (item.FLD_MAGIC0 == 10)
						{
							num10 = 0;
							num11 = RNG.Next(1, 100);
							foreach (DropShuXClass item11 in item.DropShuX)
							{
								if (num11 <= item11.Max)
								{
									num10 = RNG.Next(item11.ShuXMin, item11.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num10;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						}
						break;
					case 800000025:
						if (item.FLD_MAGIC0 == 10)
						{
							num2 = 0;
							num3 = RNG.Next(1, 100);
							foreach (DropShuXClass item12 in item.DropShuX)
							{
								if (num3 <= item12.Max)
								{
									num2 = RNG.Next(item12.ShuXMin, item12.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num2;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						}
						break;
					case 1000000325:
						item.FLD_MAGIC0 = RNG.Next(1001, 2999);
						item.FLD_MAGIC1 = RNG.Next(400, 699);
						break;
					case 800000032:
						item.FLD_MAGIC0 = World.GetValue(800000032, 4);
						break;
					case 800000033:
						item.FLD_MAGIC0 = World.GetValue(800000033, 4);
						break;
					case 800000031:
						item.FLD_MAGIC0 = World.GetValue(800000031, 4);
						break;
					case 800000028:
						item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						break;
					case 800000026:
						if (item.FLD_MAGIC0 == 10)
						{
							num4 = 0;
							num5 = RNG.Next(1, 100);
							foreach (DropShuXClass item2 in item.DropShuX)
							{
								if (num5 <= item2.Max)
								{
									num4 = RNG.Next(item2.ShuXMin, item2.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num4;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						}
						break;
					case 1000000327:
						item.FLD_MAGIC0 = RNG.Next(1001, 2999);
						item.FLD_MAGIC1 = RNG.Next(2000, 2499);
						break;
					case 800000024:
						if (item.FLD_MAGIC0 == 10)
						{
							num8 = 0;
							num9 = RNG.Next(1, 100);
							foreach (DropShuXClass item3 in item.DropShuX)
							{
								if (num9 <= item3.Max)
								{
									num8 = RNG.Next(item3.ShuXMin, item3.ShuXMax - 1);
									break;
								}
							}
							item.FLD_MAGIC0 = num8;
						}
						else if (item.FLD_MAGIC0 == 0)
						{
							item.FLD_MAGIC0 = World.GetValue(item.FLD_PID, 4);
						}
						break;
					default:
						if (item.FLD_MAGIC0 != 10)
						{
							break;
						}
						num24 = 0;
						num23 = RNG.Next(1, 100);
						foreach (DropShuXClass item4 in item.DropShuX)
						{
							if (num23 <= item4.Max)
							{
								num24 = RNG.Next(item4.ShuXMin, item4.ShuXMax - 1);
								break;
							}
						}
						item.FLD_MAGIC0 = num24;
						break;
					case 800000030:
						item.FLD_MAGIC0 = World.GetValue(800000030, 4);
						break;
					case 1000000323:
						item.FLD_MAGIC0 = RNG.Next(1001, 2999);
						item.FLD_MAGIC1 = RNG.Next(100, 150);
						break;
					}
					if (yxqname != null)
					{
						num26 = yxqname.得到包裹空位(yxqname);
						if (num26 != -1)
						{
							yxqname.AddItemOptions(item.FLD_PID, num26, 1, item.FLD_MAGIC0, item.FLD_MAGIC1, item.FLD_MAGIC2, item.FLD_MAGIC3, item.FLD_MAGIC4, item.FLD_初级附魂, item.FLD_中级附魂, item.FLD_进化, item.FLD_绑定, 0);
							World.全局提示("GameMessage", 7, "Xin chúc mừng [" + yxqname.UserName + "]Nhận chiến lợi phẩm trong trận chiến quyết định với ông chủ [" + item.FLD_NAME + "]");
						}
						else
						{
							Form1.WriteLine(1, "Boss暴物品   出错：Ba lo Hêìt ô trống");
							yxqname.GameMessage("Ba lo Hết ô trống");
						}
					}
					else
					{
						掉出物品(item, yxqname);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "暴物品   出错：" + ex);
			}
		}

		public void 暴物品2(Players yxqname)
		{
			int num;
			num = 4;
			try
			{
				int num12;
				num12 = 0;
				DropClass dropClass;
				dropClass = null;
				int num20;
				num20 = 0;
				DropShuXClass dropShuXClass;
				dropShuXClass = null;
				List<DropShuXClass>.Enumerator enumerator;
				enumerator = default(List<DropShuXClass>.Enumerator);
				int num21;
				num21 = 0;
				int num22;
				num22 = 0;
				int num23;
				num23 = 0;
				List<DropShuXClass>.Enumerator enumerator4;
				enumerator4 = default(List<DropShuXClass>.Enumerator);
				int num24;
				num24 = 0;
				int num25;
				num25 = 0;
				int num26;
				num26 = 0;
				int num2;
				num2 = 0;
				List<DropShuXClass>.Enumerator enumerator5;
				enumerator5 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass4;
				dropShuXClass4 = null;
				DropShuXClass dropShuXClass5;
				dropShuXClass5 = null;
				Players value;
				value = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				List<DropShuXClass>.Enumerator enumerator6;
				enumerator6 = default(List<DropShuXClass>.Enumerator);
				int num5;
				num5 = 0;
				int num6;
				num6 = 0;
				List<DropShuXClass>.Enumerator enumerator7;
				enumerator7 = default(List<DropShuXClass>.Enumerator);
				int num7;
				num7 = 0;
				int num8;
				num8 = 0;
				List<DropShuXClass>.Enumerator enumerator8;
				enumerator8 = default(List<DropShuXClass>.Enumerator);
				int num9;
				num9 = 0;
				DropShuXClass dropShuXClass6;
				dropShuXClass6 = null;
				List<DropShuXClass>.Enumerator enumerator9;
				enumerator9 = default(List<DropShuXClass>.Enumerator);
				int num10;
				num10 = 0;
				int num11;
				num11 = 0;
				int num13;
				num13 = 0;
				List<DropShuXClass>.Enumerator enumerator10;
				enumerator10 = default(List<DropShuXClass>.Enumerator);
				List<DropShuXClass>.Enumerator enumerator11;
				enumerator11 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass7;
				dropShuXClass7 = null;
				int num14;
				num14 = 0;
				int num15;
				num15 = 0;
				DropShuXClass dropShuXClass8;
				dropShuXClass8 = null;
				int num16;
				num16 = 0;
				DropShuXClass dropShuXClass9;
				dropShuXClass9 = null;
				int num17;
				num17 = 0;
				List<DropShuXClass>.Enumerator enumerator2;
				enumerator2 = default(List<DropShuXClass>.Enumerator);
				List<DropShuXClass>.Enumerator enumerator3;
				enumerator3 = default(List<DropShuXClass>.Enumerator);
				DropShuXClass dropShuXClass10;
				dropShuXClass10 = null;
				int num18;
				num18 = 0;
				int num19;
				num19 = 0;
				DropShuXClass dropShuXClass11;
				dropShuXClass11 = null;
				DropShuXClass dropShuXClass2;
				dropShuXClass2 = null;
				DropShuXClass dropShuXClass3;
				dropShuXClass3 = null;
				if (Rxjh_Exp <= 0)
				{
					return;
				}
				num24 = RNG.Next(1, 8000);
				num25 = World.暴率;
				if (yxqname != null)
				{
					if (yxqname.Player_Level <= World.双倍暴率等级上限)
					{
						num25 *= (int)World.双倍等级上限倍数;
					}
					if (yxqname.FLD_人物_追加_物品掉落概率百分比 > 0.0)
					{
						num25 += (int)((double)num25 * yxqname.FLD_人物_追加_物品掉落概率百分比);
					}
					if (yxqname.查询天关地图(yxqname.Player_FLD_Map))
					{
						num25 += (int)yxqname.得到天关福利加成(1, yxqname.Player_FLD_Map);
					}
				}
				if (num24 > num25)
				{
					return;
				}
				if (World.allConnectedChars.TryGetValue(yxqname.UserSessionID, out value))
				{
					if (value.FLD_VIP == 0)
					{
						dropClass = DropClass.GetDrop(Level);
						if (dropClass != null)
						{
							goto IL_020c;
						}
					}
					else
					{
						dropClass = DropClass.GetVipDrop(Level);
						if (dropClass != null)
						{
							goto IL_020c;
						}
					}
				}
				else
				{
					dropClass = DropClass.GetDrop(Level);
					if (dropClass != null)
					{
						goto IL_020c;
					}
				}
				goto end_IL_0003;
				IL_020c:
				switch (dropClass.FLD_PID)
				{
				case 800000032:
					dropClass.FLD_MAGIC0 = World.GetValue(800000032, 3);
					break;
				case 800000031:
					dropClass.FLD_MAGIC0 = World.GetValue(800000031, 3);
					break;
				case 800000026:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num21 = 0;
						num20 = RNG.Next(1, 100);
						foreach (DropShuXClass item in dropClass.DropShuX)
						{
							if (num20 <= item.Max)
							{
								num21 = RNG.Next(item.ShuXMin, item.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num21;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					}
					break;
				case 800000028:
					dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					break;
				case 800000024:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num19 = 0;
						num18 = RNG.Next(1, 100);
						foreach (DropShuXClass item4 in dropClass.DropShuX)
						{
							if (num18 <= item4.Max)
							{
								num19 = RNG.Next(item4.ShuXMin, item4.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num19;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					}
					break;
				case 1000000327:
					dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
					dropClass.FLD_MAGIC1 = RNG.Next(2000, 2499);
					break;
				case 1000000325:
					dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
					dropClass.FLD_MAGIC1 = RNG.Next(400, 699);
					break;
				case 800000033:
					dropClass.FLD_MAGIC0 = World.GetValue(800000033, 3);
					break;
				case 800000030:
					dropClass.FLD_MAGIC0 = World.GetValue(800000030, 3);
					break;
				default:
					if (dropClass.FLD_MAGIC0 != 10)
					{
						break;
					}
					num22 = 0;
					num23 = RNG.Next(1, 100);
					foreach (DropShuXClass item5 in dropClass.DropShuX)
					{
						if (num23 <= item5.Max)
						{
							num22 = RNG.Next(item5.ShuXMin, item5.ShuXMax - 1);
							break;
						}
					}
					dropClass.FLD_MAGIC0 = num22;
					break;
				case 800000025:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num26 = 0;
						num2 = RNG.Next(1, 100);
						foreach (DropShuXClass item6 in dropClass.DropShuX)
						{
							if (num2 <= item6.Max)
							{
								num26 = RNG.Next(item6.ShuXMin, item6.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num26;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					}
					break;
				case 1000000323:
					dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
					dropClass.FLD_MAGIC1 = RNG.Next(100, 150);
					break;
				case 800000002:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num5 = 0;
						num6 = RNG.Next(1, 100);
						foreach (DropShuXClass item7 in dropClass.DropShuX)
						{
							if (num6 <= item7.Max)
							{
								num5 = RNG.Next(item7.ShuXMin, item7.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num5;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					}
					break;
				case 800000001:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num3 = 0;
						num4 = RNG.Next(1, 100);
						foreach (DropShuXClass item8 in dropClass.DropShuX)
						{
							if (num4 <= item8.Max)
							{
								num3 = RNG.Next(item8.ShuXMin, item8.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num3;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					}
					break;
				case 800000023:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num16 = 0;
						num17 = RNG.Next(1, 100);
						foreach (DropShuXClass item9 in dropClass.DropShuX)
						{
							if (num17 <= item9.Max)
							{
								num16 = RNG.Next(item9.ShuXMin, item9.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num16;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					}
					break;
				case 800000013:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num7 = 0;
						num8 = RNG.Next(1, 100);
						foreach (DropShuXClass item10 in dropClass.DropShuX)
						{
							if (num8 <= item10.Max)
							{
								num7 = RNG.Next(item10.ShuXMin, item10.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num7;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 5);
					}
					break;
				case 800000047:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num11 = 0;
						num13 = RNG.Next(1, 100);
						foreach (DropShuXClass item11 in dropClass.DropShuX)
						{
							if (num13 <= item11.Max)
							{
								num11 = RNG.Next(item11.ShuXMin, item11.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num11;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = RNG.Next(23, 51);
					}
					break;
				case 800000046:
					if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = RNG.Next(1, 22);
					}
					break;
				case 1000000321:
					dropClass.FLD_MAGIC0 = RNG.Next(1001, 2999);
					dropClass.FLD_MAGIC1 = RNG.Next(10, 50);
					break;
				case 800000062:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num14 = 0;
						num15 = RNG.Next(1, 100);
						foreach (DropShuXClass item2 in dropClass.DropShuX)
						{
							if (num15 <= item2.Max)
							{
								num14 = RNG.Next(item2.ShuXMin, item2.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num14;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					}
					break;
				case 800000061:
					if (dropClass.FLD_MAGIC0 == 10)
					{
						num10 = 0;
						num9 = RNG.Next(1, 100);
						foreach (DropShuXClass item3 in dropClass.DropShuX)
						{
							if (num9 <= item3.Max)
							{
								num10 = RNG.Next(item3.ShuXMin, item3.ShuXMax - 1);
								break;
							}
						}
						dropClass.FLD_MAGIC0 = num10;
					}
					else if (dropClass.FLD_MAGIC0 == 0)
					{
						dropClass.FLD_MAGIC0 = World.GetValue(dropClass.FLD_PID, 3);
					}
					break;
				}
				掉出物品(dropClass, yxqname);
				end_IL_0003:;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "暴物品   出错：" + ex);
			}
		}

		public void 异常状态列表()
		{
			int num;
			num = 4;
			Queue queue;
			queue = null;
			异常状态类 异常状态类;
			异常状态类 = null;
			if (异常状态 == null || 异常状态.Count == 0)
			{
				return;
			}
			queue = Queue.Synchronized(new Queue());
			try
			{
				foreach (异常状态类 value in 异常状态.Values)
				{
					queue.Enqueue(value);
				}
				while (queue.Count > 0)
				{
					异常状态类 = (异常状态类)queue.Dequeue();
					异常状态类.时间结束事件();
					if (异常状态 != null)
					{
						异常状态.Remove(异常状态类.FLD_PID);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "MPC异常状态列表出错![" + FLD_INDEX + "]-[" + Name + "]" + ex.Message);
			}
		}

		public void 结束异常掉血状态列表()
		{
			int num;
			num = 6;
			int num2;
			num2 = 0;
			num2 = 2;
			异常掉血状态类 异常掉血状态类;
			异常掉血状态类 = null;
			Queue queue;
			queue = null;
			while (true)
			{
				switch (num2)
				{
				case 0:
					queue = Queue.Synchronized(new Queue());
					num2 = 1;
					break;
				default:
					if (异常掉血状态 != null)
					{
						num2 = 0;
						break;
					}
					return;
				case 1:
					try
					{
						bool flag;
						flag = true;
						while (true)
						{
							IL_01da:
							Dictionary<int, 异常掉血状态类>.ValueCollection.Enumerator enumerator;
							enumerator = 异常掉血状态.Values.GetEnumerator();
							num2 = 7;
							int num3;
							num3 = 7;
							bool flag3;
							flag3 = true;
							while (true)
							{
								try
								{
									num2 = 2;
									while (true)
									{
										num2 = 4;
										if (!enumerator.MoveNext())
										{
											break;
										}
										异常掉血状态类 current;
										current = enumerator.Current;
										queue.Enqueue(current);
										num2 = 0;
									}
									num2 = 1;
									num2 = 3;
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								bool flag2;
								flag2 = true;
								bool flag4;
								flag4 = true;
								while (true)
								{
									IL_00d1:
									num2 = 8;
									num3 = 8;
									while (true)
									{
										switch ((queue.Count <= 0) ? 4 : 3)
										{
										case 0:
											return;
										case 7:
											break;
										case 1:
											goto IL_00d1;
										case 3:
											if (World.jlMsg == 1)
											{
												num2 = 6;
												num3 = 6;
												goto case 6;
											}
											goto case 5;
										case 6:
											Form1.WriteLine(0, "异常掉血状态列表");
											num2 = 5;
											num3 = 5;
											goto case 5;
										case 5:
											异常掉血状态类 = (异常掉血状态类)queue.Dequeue();
											异常掉血状态类.时间结束事件();
											num2 = 2;
											num3 = 2;
											goto case 2;
										case 2:
											if (异常掉血状态 == null)
											{
												goto IL_00d1;
											}
											num2 = 9;
											num3 = 9;
											goto case 9;
										case 9:
											异常掉血状态.Remove(异常掉血状态类.FLD_PID);
											num2 = 1;
											num3 = 1;
											goto IL_00d1;
										case 4:
											num2 = 0;
											num3 = 0;
											return;
										case 8:
											continue;
										default:
											goto IL_01da;
										}
										break;
									}
									break;
								}
							}
						}
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "MPC异常掉血状态列表列表出错![" + FLD_INDEX + "]-[" + Name + "]" + ex.Message);
					}
					finally
					{
						queue = null;
					}
					return;
				}
			}
		}

		public bool 查找范围Npc(int far_, NpcClass Npc)
		{
			if (Npc.Rxjh_Map != Rxjh_Map)
			{
				return false;
			}
			float num;
			num = Npc.Rxjh_X - Rxjh_X;
			float num2;
			num2 = Npc.Rxjh_Y - Rxjh_Y;
			return (double)(int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= (double)far_;
		}

		public bool Check_Radius_Player(int far_, Players Playe)
		{
			int num;
			num = 2;
			int num2;
			num2 = 2;
			while (true)
			{
				switch ((Playe.Player_FLD_Map != Rxjh_Map) ? 4 : 0)
				{
				case 0:
					if (Playe.Player_FLD_Map == 7101)
					{
						num = 3;
						num2 = 3;
						goto case 3;
					}
					goto case 1;
				case 3:
					far_ = 1000;
					num = 1;
					num2 = 1;
					goto case 1;
				case 1:
				{
					float num3;
					num3 = Playe.人物坐标_X - Rxjh_X;
					float num4;
					num4 = Playe.人物坐标_Y - Rxjh_Y;
					return (double)(int)Math.Sqrt((double)num3 * (double)num3 + (double)num4 * (double)num4) <= (double)far_;
				}
				case 4:
					return false;
				}
			}
		}

		public bool Check_Radius_Player(int far_, 灵兽类 Playe)
		{
			if (Playe.人物坐标_MAP != Rxjh_Map)
			{
				return false;
			}
			float num;
			num = Playe.人物坐标_X - Rxjh_X;
			float num2;
			num2 = Playe.人物坐标_Y - Rxjh_Y;
			return (double)(int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= (double)far_;
		}

		public bool 获取范围玩家()
		{
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = PlayList.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						players = enumerator.Current;
						if (players.人物_HP > 0 && Check_Radius_Player(80, players))
						{
							Play_Add(players, 0);
							return true;
						}
					}
				}
				finally
				{
					int num;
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
			}
			catch (Exception)
			{
				return false;
			}
			return false;
		}

		public void 广播数据(byte[] data, int length)
		{
			int num;
			num = 17;
			try
			{
				int num2;
				num2 = 0;
				IEnumerator<Players> enumerator;
				enumerator = PlayList.Values.GetEnumerator();
				try
				{
					num2 = 1;
					Players players;
					players = null;
					while (true)
					{
						num2 = 4;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players = enumerator.Current;
						num2 = 6;
						if (players.Client != null)
						{
							num2 = 12;
							num2 = 5;
							if (players.Client.Running)
							{
								num2 = 14;
								players.Client.Send(data, length);
								num2 = 11;
							}
							else
							{
								players.Client.Dispose();
								PlayList.Remove(players.UserSessionID);
								num2 = 3;
							}
						}
						num2 = 10;
						Players value;
						if (!World.allConnectedChars.TryGetValue(players.Client.WorldId, out value))
						{
							num2 = 15;
							Form1.WriteLine(2, "NPC   广播数据   删除卡号人物：[" + players.Userid + "]   [" + players.UserName + "]");
							num2 = 0;
							if (players.Client != null)
							{
								num2 = 9;
								players.Client.Dispose();
								num2 = 8;
							}
							PlayList.Remove(players.UserSessionID);
							num2 = 13;
						}
					}
					num2 = 2;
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
				Form1.WriteLine(1, "NPC广播数据2   出错2：" + ex);
			}
		}
	}
}
