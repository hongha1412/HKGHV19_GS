using RxjhServer.DbClss;
using RxjhServer.Network;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace RxjhServer
{
	public class 灵兽类 : IDisposable
	{
		private object thisLock;

		public 武功类[,] 武功新;

		private float _人物坐标_X;

		private float _人物坐标_Y;

		private float _人物坐标_Z;

		private int _人物坐标_MAP;

		private long _Id;

		private int _Bs;

		private string _ZrName;

		private string _Name;

		private int _FLD_ZCD;

		private long _FLD_EXP;

		private long _最大经验;

		private long _FLD_EXP_MAX;

		private int _FLD_LEVEL;

		private int _FLD_JOB;

		private int _FLD_JOB_LEVEL;

		private int _FLD_HP;

		private int _FLD_HP_MAX;

		private int _FLD_MP;

		private int _FLD_MP_MAX;

		private int _FLD_物品_追加_HP;

		private int _FLD_物品_追加_MP;

		private int _FLD_负重;

		private int _FLD_负重_MAX;

		private int _FLD_攻击;

		private int _FLD_防御;

		private int _FLD_命中;

		private int _FLD_回避;

		private int _骑;

		private int _FLD_装备_追加_攻击;

		private int _FLD_装备_追加_防御;

		private int _FLD_装备_追加_命中;

		private int _FLD_装备_追加_回避;

		private int _FLD_装备_追加_HP;

		private int _FLD_装备_追加_MP;

		private double _FLD_装备_武功攻击力增加百分比;

		private double _FLD_装备_武功防御力增加百分比;

		private double _FLD_追加百分比_攻击;

		private double _FLD_追加百分比_防御;

		private double _FLD_追加百分比_命中;

		private double _FLD_追加百分比_回避;

		private double _FLD_追加百分比_HP上限;

		private double _FLD_追加百分比_MP上限;

		private double _FLD_灵兽_武功攻击力增加百分比;

		private double _FLD_灵兽_武功防御力增加百分比;

		private double _FLD_灵兽_获得经验增加百分比;

		private int _FLD_MAGIC1;

		private int _FLD_MAGIC2;

		private int _FLD_MAGIC3;

		private int _FLD_MAGIC4;

		private int _FLD_MAGIC5;

		public int 全服ID;

		public 物品类[] 宠物装备栏;

		public 物品类[] 宠物以装备;

		public Players Playe;

		private NetState client;

		public List<攻击类> 攻击列表;

		public bool _死亡;

		public float 人物坐标_X
		{
			get
			{
				return _人物坐标_X;
			}
			set
			{
				_人物坐标_X = value;
			}
		}

		public float 人物坐标_Y
		{
			get
			{
				return _人物坐标_Y;
			}
			set
			{
				_人物坐标_Y = value;
			}
		}

		public float 人物坐标_Z
		{
			get
			{
				return _人物坐标_Z;
			}
			set
			{
				_人物坐标_Z = value;
			}
		}

		public int 人物坐标_MAP
		{
			get
			{
				return _人物坐标_MAP;
			}
			set
			{
				_人物坐标_MAP = value;
			}
		}

		public long Id
		{
			get
			{
				return _Id;
			}
			set
			{
				_Id = value;
			}
		}

		public int Bs
		{
			get
			{
				return _Bs;
			}
			set
			{
				_Bs = value;
			}
		}

		public string ZrName
		{
			get
			{
				return _ZrName;
			}
			set
			{
				_ZrName = value;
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

		public int FLD_ZCD
		{
			get
			{
				return _FLD_ZCD;
			}
			set
			{
				_FLD_ZCD = value;
			}
		}

		public long FLD_EXP
		{
			get
			{
				return _FLD_EXP;
			}
			set
			{
				_FLD_EXP = value;
			}
		}

		public long 最大经验
		{
			get
			{
				return _最大经验;
			}
			set
			{
				_最大经验 = value;
			}
		}

		public long FLD_EXP_MAX
		{
			get
			{
				return _FLD_EXP_MAX;
			}
			set
			{
				_FLD_EXP_MAX = value;
			}
		}

		public int FLD_LEVEL
		{
			get
			{
				return _FLD_LEVEL;
			}
			set
			{
				_FLD_LEVEL = value;
			}
		}

		public int FLD_JOB
		{
			get
			{
				return _FLD_JOB;
			}
			set
			{
				_FLD_JOB = value;
			}
		}

		public int FLD_JOB_LEVEL
		{
			get
			{
				return _FLD_JOB_LEVEL;
			}
			set
			{
				_FLD_JOB_LEVEL = value;
			}
		}

		public int FLD_HP
		{
			get
			{
				return _FLD_HP;
			}
			set
			{
				_FLD_HP = value;
			}
		}

		public int FLD_HP_MAX
		{
			get
			{
				return _FLD_HP_MAX;
			}
			set
			{
				_FLD_HP_MAX = value;
			}
		}

		public int FLD_MP
		{
			get
			{
				return _FLD_MP;
			}
			set
			{
				_FLD_MP = value;
			}
		}

		public int FLD_MP_MAX
		{
			get
			{
				return _FLD_MP_MAX;
			}
			set
			{
				_FLD_MP_MAX = value;
			}
		}

		public int FLD_物品_追加_HP
		{
			get
			{
				return _FLD_物品_追加_HP;
			}
			set
			{
				_FLD_物品_追加_HP = value;
			}
		}

		public int FLD_物品_追加_MP
		{
			get
			{
				return _FLD_物品_追加_MP;
			}
			set
			{
				_FLD_物品_追加_MP = value;
			}
		}

		public int 灵兽基本最大_HP => (int)((double)(FLD_HP_MAX + FLD_物品_追加_HP + FLD_装备_追加_HP) * (1.0 + FLD_追加百分比_HP上限));

		public int 灵兽基本最大_MP => (int)((double)(FLD_MP_MAX + FLD_物品_追加_MP + FLD_装备_追加_MP) * (1.0 + FLD_追加百分比_MP上限));

		public int 灵兽基本攻击 => (int)((double)(FLD_攻击 + FLD_装备_追加_攻击) * (1.0 + FLD_追加百分比_攻击));

		public int 灵兽基本防御 => (int)((double)(FLD_防御 + FLD_装备_追加_防御) * (1.0 + FLD_追加百分比_防御));

		public int 灵兽基本命中 => (int)((double)(FLD_命中 + FLD_装备_追加_命中) * (1.0 + FLD_追加百分比_命中));

		public int 灵兽基本回避 => (int)((double)(FLD_回避 + FLD_装备_追加_回避) * (1.0 + FLD_追加百分比_回避));

		public int FLD_负重
		{
			get
			{
				return _FLD_负重;
			}
			set
			{
				_FLD_负重 = value;
			}
		}

		public int FLD_负重_MAX
		{
			get
			{
				return _FLD_负重_MAX;
			}
			set
			{
				_FLD_负重_MAX = value;
			}
		}

		public int FLD_攻击
		{
			get
			{
				return _FLD_攻击;
			}
			set
			{
				_FLD_攻击 = value;
			}
		}

		public int FLD_防御
		{
			get
			{
				return _FLD_防御;
			}
			set
			{
				_FLD_防御 = value;
			}
		}

		public int FLD_命中
		{
			get
			{
				return _FLD_命中;
			}
			set
			{
				_FLD_命中 = value;
			}
		}

		public int FLD_回避
		{
			get
			{
				return _FLD_回避;
			}
			set
			{
				_FLD_回避 = value;
			}
		}

		public int 骑
		{
			get
			{
				return _骑;
			}
			set
			{
				_骑 = value;
			}
		}

		public int FLD_装备_追加_攻击
		{
			get
			{
				return _FLD_装备_追加_攻击;
			}
			set
			{
				_FLD_装备_追加_攻击 = value;
			}
		}

		public int FLD_装备_追加_防御
		{
			get
			{
				return _FLD_装备_追加_防御;
			}
			set
			{
				_FLD_装备_追加_防御 = value;
			}
		}

		public int FLD_装备_追加_命中
		{
			get
			{
				return _FLD_装备_追加_命中;
			}
			set
			{
				_FLD_装备_追加_命中 = value;
			}
		}

		public int FLD_装备_追加_回避
		{
			get
			{
				return _FLD_装备_追加_回避;
			}
			set
			{
				_FLD_装备_追加_回避 = value;
			}
		}

		public int FLD_装备_追加_HP
		{
			get
			{
				return _FLD_装备_追加_HP;
			}
			set
			{
				_FLD_装备_追加_HP = value;
			}
		}

		public int FLD_装备_追加_MP
		{
			get
			{
				return _FLD_装备_追加_MP;
			}
			set
			{
				_FLD_装备_追加_MP = value;
			}
		}

		public double FLD_装备_武功攻击力增加百分比
		{
			get
			{
				return _FLD_装备_武功攻击力增加百分比;
			}
			set
			{
				_FLD_装备_武功攻击力增加百分比 = value;
			}
		}

		public double FLD_装备_武功防御力增加百分比
		{
			get
			{
				return _FLD_装备_武功防御力增加百分比;
			}
			set
			{
				_FLD_装备_武功防御力增加百分比 = value;
			}
		}

		public double FLD_追加百分比_攻击
		{
			get
			{
				return _FLD_追加百分比_攻击;
			}
			set
			{
				_FLD_追加百分比_攻击 = value;
			}
		}

		public double FLD_追加百分比_防御
		{
			get
			{
				return _FLD_追加百分比_防御;
			}
			set
			{
				_FLD_追加百分比_防御 = value;
			}
		}

		public double FLD_追加百分比_命中
		{
			get
			{
				return _FLD_追加百分比_命中;
			}
			set
			{
				_FLD_追加百分比_命中 = value;
			}
		}

		public double FLD_追加百分比_回避
		{
			get
			{
				return _FLD_追加百分比_回避;
			}
			set
			{
				_FLD_追加百分比_回避 = value;
			}
		}

		public double FLD_追加百分比_HP上限
		{
			get
			{
				return _FLD_追加百分比_HP上限;
			}
			set
			{
				_FLD_追加百分比_HP上限 = value;
			}
		}

		public double FLD_追加百分比_MP上限
		{
			get
			{
				return _FLD_追加百分比_MP上限;
			}
			set
			{
				_FLD_追加百分比_MP上限 = value;
			}
		}

		public double FLD_灵兽_武功攻击力增加百分比
		{
			get
			{
				return _FLD_灵兽_武功攻击力增加百分比;
			}
			set
			{
				_FLD_灵兽_武功攻击力增加百分比 = value;
			}
		}

		public double FLD_灵兽_武功防御力增加百分比
		{
			get
			{
				return _FLD_灵兽_武功防御力增加百分比;
			}
			set
			{
				_FLD_灵兽_武功防御力增加百分比 = value;
			}
		}

		public double FLD_灵兽_获得经验增加百分比
		{
			get
			{
				return _FLD_灵兽_获得经验增加百分比;
			}
			set
			{
				_FLD_灵兽_获得经验增加百分比 = value;
			}
		}

		public int FLD_MAGIC1
		{
			get
			{
				return _FLD_MAGIC1;
			}
			set
			{
				_FLD_MAGIC1 = value;
			}
		}

		public int FLD_MAGIC2
		{
			get
			{
				return _FLD_MAGIC2;
			}
			set
			{
				_FLD_MAGIC2 = value;
			}
		}

		public int FLD_MAGIC3
		{
			get
			{
				return _FLD_MAGIC3;
			}
			set
			{
				_FLD_MAGIC3 = value;
			}
		}

		public int FLD_MAGIC4
		{
			get
			{
				return _FLD_MAGIC4;
			}
			set
			{
				_FLD_MAGIC4 = value;
			}
		}

		public int FLD_MAGIC5
		{
			get
			{
				return _FLD_MAGIC5;
			}
			set
			{
				_FLD_MAGIC5 = value;
			}
		}

		public bool 死亡
		{
			get
			{
				int num;
				num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (FLD_HP <= 0)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						_死亡 = false;
						num = 0;
						continue;
					case 0:
						break;
					}
					break;
				}
				return _死亡;
			}
			set
			{
				_死亡 = value;
			}
		}

		public void addFLD_追加百分比_攻击(double double_0)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "addFLD_追加百分比_攻击");
			try
			{
				FLD_追加百分比_攻击 += double_0;
			}
			finally
			{
				int num;
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void dllFLD_追加百分比_攻击(double double_0)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "dllFLD_追加百分比_攻击");
			try
			{
				FLD_追加百分比_攻击 -= double_0;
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
						((IDisposable)@lock).Dispose();
						num = 2;
						continue;
					default:
						if (@lock != null)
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

		public void addFLD_追加百分比_防御(double double_0)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "addFLD_追加百分比_防御");
			try
			{
				FLD_追加百分比_防御 += double_0;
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
						((IDisposable)@lock).Dispose();
						num = 2;
						continue;
					default:
						if (@lock != null)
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

		public void dllFLD_追加百分比_防御(double double_0)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "dllFLD_追加百分比_防御");
			try
			{
				FLD_追加百分比_防御 -= double_0;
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
						((IDisposable)@lock).Dispose();
						num = 2;
						continue;
					default:
						if (@lock != null)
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

		~灵兽类()
		{
		}

		public void Dispose()
		{
			Playe = null;
			client = null;
		}

		public bool 查找范围Npc(int far_, NpcClass Npc)
		{
			if (Npc.Rxjh_Map != 人物坐标_MAP)
			{
				return false;
			}
			float num;
			num = Npc.Rxjh_X - 人物坐标_X;
			float num2;
			num2 = Npc.Rxjh_Y - 人物坐标_Y;
			return (double)(int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= (double)far_;
		}

		public 灵兽类(long long_0, NetState clien, DataTable table2, Players Playe)
		{
			int num;
			num = 3;
			thisLock = new object();
			武功新 = new 武功类[2, 17];
			this.Playe = Playe;
			client = clien;
			_Id = long_0;
			ZrName = table2.Rows[0]["ZrName"].ToString();
			Name = table2.Rows[0]["Name"].ToString();
			FLD_ZCD = (int)table2.Rows[0]["FLD_ZCD"];
			FLD_EXP = long.Parse(table2.Rows[0]["FLD_EXP"].ToString());
			FLD_LEVEL = (int)table2.Rows[0]["FLD_LEVEL"];
			FLD_JOB = (int)table2.Rows[0]["FLD_JOB"];
			FLD_JOB_LEVEL = (int)table2.Rows[0]["FLD_JOB_LEVEL"];
			FLD_HP = (int)table2.Rows[0]["FLD_HP"];
			FLD_MP = (int)table2.Rows[0]["FLD_MP"];
			Bs = (int)table2.Rows[0]["FLD_BS"];
			FLD_MAGIC1 = (int)table2.Rows[0]["FLD_MAGIC1"];
			FLD_MAGIC2 = (int)table2.Rows[0]["FLD_MAGIC2"];
			FLD_MAGIC3 = (int)table2.Rows[0]["FLD_MAGIC3"];
			FLD_MAGIC4 = (int)table2.Rows[0]["FLD_MAGIC4"];
			FLD_MAGIC5 = (int)table2.Rows[0]["FLD_MAGIC5"];
			FLD_EXP_MAX = 100000L;
			FLD_攻击 = 1000;
			FLD_防御 = 1000;
			FLD_命中 = 1000;
			FLD_回避 = 1000;
			FLD_负重 = 0;
			FLD_负重_MAX = 100;
			FLD_物品_追加_HP = 0;
			FLD_物品_追加_MP = 0;
			FLD_装备_追加_攻击 = 0;
			FLD_装备_追加_防御 = 0;
			FLD_装备_追加_命中 = 0;
			FLD_装备_追加_回避 = 0;
			FLD_装备_追加_HP = 0;
			FLD_装备_追加_MP = 0;
			FLD_装备_武功攻击力增加百分比 = 0.0;
			FLD_装备_武功防御力增加百分比 = 0.0;
			FLD_追加百分比_命中 = 0.0;
			FLD_追加百分比_回避 = 0.0;
			FLD_追加百分比_攻击 = 0.0;
			FLD_追加百分比_防御 = 0.0;
			FLD_追加百分比_HP上限 = 0.0;
			FLD_追加百分比_MP上限 = 0.0;
			FLD_灵兽_武功防御力增加百分比 = 0.0;
			FLD_灵兽_武功攻击力增加百分比 = 0.0;
			FLD_灵兽_获得经验增加百分比 = 0.0;
			宠物装备栏 = new 物品类[16];
			宠物以装备 = new 物品类[5];
			武功新 = new 武功类[2, 16];
			攻击列表 = new List<攻击类>();
			byte[] src;
			src = (byte[])table2.Rows[0]["FLD_ITEM"];
			for (int i = 0; i < 16; i++)
			{
				byte[] array;
				array = new byte[World.数据库单个物品大小];
				try
				{
					System.Buffer.BlockCopy(src, i * World.数据库单个物品大小, array, 0, World.数据库单个物品大小);
				}
				catch (Exception value)
				{
					Console.WriteLine(value);
				}
				宠物装备栏[i] = new 物品类(array, i);
				_FLD_负重 += 宠物装备栏[i].物品总重量;
			}
			byte[] src2;
			src2 = (byte[])table2.Rows[0]["FLD_WEARITEM"];
			for (int j = 0; j < 5; j++)
			{
				byte[] array2;
				array2 = new byte[World.数据库单个物品大小];
				try
				{
					System.Buffer.BlockCopy(src2, j * World.数据库单个物品大小, array2, 0, World.数据库单个物品大小);
				}
				catch (Exception value2)
				{
					Console.WriteLine(value2);
				}
				宠物以装备[j] = new 物品类(array2, j);
				_FLD_负重 += 宠物以装备[j].物品总重量;
			}
			byte[] array3;
			array3 = (byte[])table2.Rows[0]["FLD_KONGFU"];
			for (int k = 0; k < 32; k++)
			{
				byte[] array4;
				array4 = new byte[4];
				try
				{
					if (array3.Length < k * 4 + 4)
					{
						break;
					}
					System.Buffer.BlockCopy(array3, k * 4, array4, 0, 4);
					int num2;
					num2 = Buffer.ToInt32(array4, 0);
					if (num2 == 0)
					{
						continue;
					}
					武功类 武功类;
					武功类 = new 武功类(num2);
					if (武功类.FLD_JOB != 0)
					{
						switch (武功类.FLD_JOB)
						{
						case 7:
							if (FLD_JOB != 1)
							{
								continue;
							}
							break;
						case 8:
							if (FLD_JOB != 2)
							{
								continue;
							}
							break;
						case 9:
							if (FLD_JOB != 3)
							{
								continue;
							}
							break;
						case 10:
							if (FLD_JOB != 4)
							{
								continue;
							}
							break;
						}
					}
					if (FLD_JOB_LEVEL >= 武功类.FLD_JOBLEVEL && FLD_LEVEL >= 武功类.FLD_LEVEL)
					{
						武功新[武功类.FLD_武功类型, 武功类.FLD_INDEX] = 武功类;
					}
					continue;
				}
				catch (Exception value3)
				{
					Console.WriteLine(value3);
					continue;
				}
			}
			计算基本数据();
			计算灵兽装备数据();
		}

		public void 计算基本数据()
		{
			int num;
			num = 0;
			num = 55;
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
			int num8;
			num8 = 0;
			int num9;
			num9 = 0;
			int num10;
			num10 = 0;
			int num2;
			num2 = 55;
			bool flag;
			flag = true;
			while (true)
			{
				IL_0dad:
				if (FLD_LEVEL > 99)
				{
					num = 12;
					num2 = 12;
					goto IL_0044;
				}
				goto IL_0da4;
				IL_0044:
				FLD_LEVEL = 99;
				num = 50;
				num2 = 50;
				goto IL_0da4;
				IL_0da4:
				while (true)
				{
					//IL_0da4:
					最大经验 = (long)World.lever[FLD_LEVEL];
					num10 = FLD_LEVEL;
					num = 9;
					num2 = 9;
					while (true)
					{
						bool flag3;
						flag3 = true;
						while (true)
						{
							IL_0094:
							num = 45;
							num2 = 45;
							bool flag2;
							flag2 = true;
							bool flag4;
							flag4 = true;
							while (true)
							{
								IL_00a5:
								if (FLD_LEVEL < 99)
								{
									num = 26;
									num2 = 26;
									goto IL_0c37;
								}
								num = 62;
								num2 = 62;
								goto IL_0c2a;
								IL_00cc:
								num = 43;
								num2 = 43;
								goto IL_0d0c;
								IL_00d9:
								num = 19;
								num2 = 19;
								goto IL_0c56;
								IL_0c2a:
								while (true)
								{
									//IL_0c2a:
									num = 42;
									num2 = 42;
									bool flag5;
									flag5 = true;
									while (true)
									{
										IL_00fd:
										if (FLD_LEVEL - num10 != 0)
										{
											num = 85;
											num2 = 85;
											goto IL_0b53;
										}
										goto IL_0b46;
										IL_011f:
										num = 66;
										num2 = 66;
										goto IL_0b7d;
										IL_0b46:
										while (true)
										{
											//IL_0b46:
											FLD_负重_MAX = 500 + 20 * FLD_LEVEL;
											num4 = _FLD_JOB;
											num = 78;
											num2 = 78;
											bool flag6;
											flag6 = true;
											while (true)
											{
												IL_015d:
												switch (num4)
												{
												case 5:
													_FLD_HP_MAX = 133 + FLD_LEVEL * 12;
													_FLD_MP_MAX = 114 + FLD_LEVEL * 2;
													FLD_命中 = 8 + FLD_LEVEL;
													FLD_回避 = 8 + FLD_LEVEL;
													FLD_攻击 = 9;
													FLD_防御 = 16;
													num8 = 2;
													num = 48;
													break;
												case 4:
													_FLD_HP_MAX = 133 + FLD_LEVEL * 12;
													_FLD_MP_MAX = 114 + FLD_LEVEL * 2;
													FLD_命中 = 8 + FLD_LEVEL;
													FLD_回避 = 8 + FLD_LEVEL;
													FLD_攻击 = 9;
													FLD_防御 = 16;
													num3 = 2;
													num = 81;
													break;
												case 3:
													_FLD_HP_MAX = 133 + FLD_LEVEL * 12;
													_FLD_MP_MAX = 114 + FLD_LEVEL * 2;
													FLD_命中 = 8 + FLD_LEVEL;
													FLD_回避 = 8 + FLD_LEVEL;
													FLD_攻击 = 9;
													FLD_防御 = 16;
													num7 = 2;
													num = 6;
													break;
												case 2:
													_FLD_HP_MAX = 133 + FLD_LEVEL * 12;
													_FLD_MP_MAX = 114 + FLD_LEVEL * 2;
													FLD_命中 = 8 + FLD_LEVEL;
													FLD_回避 = 8 + FLD_LEVEL;
													FLD_攻击 = 9;
													FLD_防御 = 16;
													num6 = 2;
													num = 84;
													break;
												case 1:
													_FLD_HP_MAX = 133 + FLD_LEVEL * 12;
													_FLD_MP_MAX = 114 + FLD_LEVEL * 2;
													FLD_命中 = 8 + FLD_LEVEL;
													FLD_回避 = 8 + FLD_LEVEL;
													FLD_攻击 = 9;
													FLD_防御 = 16;
													num5 = 2;
													num = 31;
													break;
												default:
													num = 2;
													break;
												}
												while (true)
												{
													switch (num)
													{
													case 83:
														return;
													case 12:
														break;
													case 9:
													case 68:
														goto IL_0094;
													case 45:
														goto IL_00a5;
													case 75:
														goto IL_00cc;
													case 35:
														goto IL_00d9;
													case 42:
														goto IL_00fd;
													case 53:
														goto IL_011f;
													case 78:
														goto IL_015d;
													case 86:
														if (num3 <= FLD_LEVEL)
														{
															num = 57;
															num2 = 57;
															goto case 57;
														}
														num = 77;
														num2 = 77;
														goto case 77;
													case 57:
														if (num3 % 2 == 0)
														{
															num = 15;
															num2 = 15;
															goto case 15;
														}
														FLD_攻击++;
														FLD_防御++;
														num = 46;
														num2 = 46;
														goto case 24;
													case 15:
														FLD_攻击 += 2;
														FLD_防御 += 2;
														num = 24;
														num2 = 24;
														goto case 24;
													case 30:
													case 81:
														num = 86;
														num2 = 86;
														goto case 86;
													case 24:
													case 46:
														num3++;
														num = 30;
														num2 = 30;
														goto case 30;
													case 77:
														num = 39;
														num2 = 39;
														goto case 7;
													case 7:
													case 21:
													case 36:
													case 39:
													case 49:
													case 76:
														num9 = _FLD_JOB_LEVEL;
														num = 33;
														num2 = 33;
														goto case 33;
													case 33:
														switch (num9)
														{
														default:
															num = 59;
															break;
														case 1:
															FLD_攻击 += 5;
															FLD_防御 += 5;
															_FLD_HP_MAX += 85;
															_FLD_MP_MAX += 50;
															num = 82;
															break;
														case 2:
															FLD_攻击 += 15;
															FLD_防御 += 15;
															_FLD_HP_MAX += 200;
															_FLD_MP_MAX += 150;
															num = 16;
															break;
														case 3:
															FLD_攻击 += 35;
															FLD_防御 += 35;
															_FLD_HP_MAX += 400;
															_FLD_MP_MAX += 350;
															num = 87;
															break;
														}
														continue;
													case 40:
														if (num6 <= FLD_LEVEL)
														{
															num = 25;
															num2 = 25;
															goto case 25;
														}
														num = 51;
														num2 = 51;
														goto case 51;
													case 25:
														if (num6 % 2 == 0)
														{
															num = 37;
															num2 = 37;
															goto case 37;
														}
														FLD_攻击++;
														FLD_防御++;
														num = 1;
														num2 = 1;
														goto case 1;
													case 37:
														FLD_攻击 += 2;
														FLD_防御 += 2;
														num = 20;
														num2 = 20;
														goto case 1;
													case 1:
													case 20:
														num6++;
														num = 79;
														num2 = 79;
														goto case 79;
													case 79:
													case 84:
														num = 40;
														num2 = 40;
														goto case 40;
													case 51:
														num = 36;
														num2 = 36;
														goto case 7;
													case 74:
														if (num5 % 2 != 0)
														{
															FLD_攻击++;
															FLD_防御++;
															num = 14;
															num2 = 14;
															goto case 14;
														}
														num = 69;
														num2 = 69;
														goto case 69;
													case 31:
													case 63:
														num = 65;
														num2 = 65;
														goto case 65;
													case 65:
														if (num5 <= FLD_LEVEL)
														{
															num = 74;
															num2 = 74;
															goto case 74;
														}
														num = 17;
														num2 = 17;
														goto case 17;
													case 69:
														FLD_攻击 += 2;
														FLD_防御 += 2;
														num = 70;
														num2 = 70;
														goto case 14;
													case 14:
													case 70:
														num5++;
														num = 63;
														num2 = 63;
														goto case 31;
													case 17:
														num = 76;
														num2 = 76;
														goto case 7;
													case 73:
														FLD_攻击 += 2;
														FLD_防御 += 2;
														num = 56;
														num2 = 56;
														goto case 23;
													case 22:
														if (num7 <= FLD_LEVEL)
														{
															num = 5;
															num2 = 5;
															goto case 5;
														}
														num = 41;
														num2 = 41;
														goto case 41;
													case 5:
														if (num7 % 2 != 0)
														{
															FLD_攻击++;
															FLD_防御++;
															num = 23;
															num2 = 23;
															goto case 23;
														}
														num = 73;
														num2 = 73;
														goto case 73;
													case 23:
													case 56:
														num7++;
														num = 60;
														num2 = 60;
														goto case 6;
													case 6:
													case 60:
														num = 22;
														num2 = 22;
														goto case 22;
													case 41:
														num = 7;
														num2 = 7;
														goto case 7;
													case 61:
														if (num8 <= FLD_LEVEL)
														{
															num = 27;
															num2 = 27;
															goto case 27;
														}
														num = 49;
														num2 = 49;
														goto case 7;
													case 27:
														if (num8 % 2 == 0)
														{
															num = 34;
															num2 = 34;
															goto case 34;
														}
														FLD_攻击++;
														FLD_防御++;
														num = 10;
														num2 = 10;
														goto case 10;
													case 34:
														FLD_攻击 += 2;
														FLD_防御 += 2;
														num = 13;
														num2 = 13;
														goto case 10;
													case 44:
													case 48:
														num = 61;
														num2 = 61;
														goto case 61;
													case 10:
													case 13:
														num8++;
														num = 44;
														num2 = 44;
														goto case 44;
													case 2:
														num = 21;
														num2 = 21;
														goto case 7;
													case 59:
														num = 67;
														num2 = 67;
														goto case 16;
													case 16:
													case 67:
													case 82:
													case 87:
														num = 11;
														num2 = 11;
														goto case 11;
													case 11:
														if (FLD_JOB == 1)
														{
															num = 38;
															num2 = 38;
															goto case 38;
														}
														num = 58;
														num2 = 58;
														goto case 58;
													case 38:
														Playe.FLD_宠物_追加_最大HP = (FLD_LEVEL + 1) * 3;
														num = 52;
														num2 = 52;
														goto case 28;
													case 58:
														if (FLD_JOB == 5)
														{
															num = 72;
															num2 = 72;
															goto case 72;
														}
														Playe.FLD_宠物_追加_最大HP = (FLD_LEVEL + 1) * 2;
														Playe.FLD_宠物_追加_防御 = (int)((double)(FLD_LEVEL + 1) * 0.5);
														num = 28;
														num2 = 28;
														goto case 28;
													case 72:
														Playe.FLD_宠物_追加_最大HP = (FLD_LEVEL + 1) * 2;
														Playe.FLD_宠物_追加_防御 = (int)((double)(FLD_LEVEL + 1) * 0.5);
														Playe.FLD_宠物_追加_攻击 = (int)((double)(FLD_LEVEL + 1) * 0.5);
														num = 71;
														num2 = 71;
														goto case 28;
													case 28:
													case 52:
													case 71:
														Playe.更新HP_MP_SP();
														Playe.更新武功和状态();
														return;
													case 47:
														goto IL_0b46;
													case 85:
														goto IL_0b53;
													case 32:
														goto IL_0b5d;
													case 66:
														goto IL_0b7d;
													case 4:
														goto IL_0ba4;
													case 0:
														goto IL_0bac;
													case 8:
														goto IL_0bd3;
													case 3:
														goto IL_0c02;
													case 54:
													case 62:
														goto IL_0c2a;
													case 26:
														goto IL_0c37;
													case 19:
														goto IL_0c56;
													case 80:
														goto IL_0c7b;
													case 29:
														goto IL_0c85;
													case 64:
														goto IL_0cad;
													case 18:
														goto IL_0ce5;
													case 43:
														goto IL_0d0c;
													case 50:
														goto IL_0da4;
													default:
														goto IL_0dad;
													}
													break;
												}
												break;
											}
											break;
										}
										break;
										IL_0b53:
										num = 32;
										num2 = 32;
										goto IL_0b5d;
										IL_0b5d:
										if (FLD_LEVEL - num10 > 0)
										{
											num = 4;
											num2 = 4;
											goto IL_0ba4;
										}
										goto IL_011f;
										IL_0b7d:
										if (client.Player.人物灵兽 == null)
										{
											goto IL_0b46;
										}
										num = 8;
										num2 = 8;
										goto IL_0bd3;
										IL_0ba4:
										num = 0;
										num2 = 0;
										goto IL_0bac;
										IL_0bac:
										if (client.Player.人物灵兽 != null)
										{
											num = 3;
											num2 = 3;
											goto IL_0c02;
										}
										goto IL_011f;
										IL_0bd3:
										client.Player.更新灵兽HP_MP_SP();
										client.Player.更新灵兽武功和状态();
										num = 47;
										num2 = 47;
										goto IL_0b46;
										IL_0c02:
										client.Player.灵兽升级后的提示();
										num = 53;
										num2 = 53;
										goto IL_011f;
									}
									break;
								}
								break;
								IL_0c37:
								if (client != null)
								{
									num = 80;
									num2 = 80;
									goto IL_0c7b;
								}
								return;
								IL_0c56:
								if (FLD_LEVEL == 1)
								{
									goto IL_0c2a;
								}
								num = 75;
								num2 = 75;
								goto IL_00cc;
								IL_0c7b:
								num = 29;
								num2 = 29;
								goto IL_0c85;
								IL_0c85:
								if (client.Running)
								{
									num = 18;
									num2 = 18;
									goto IL_0ce5;
								}
								num = 83;
								num2 = 83;
								return;
								IL_0cad:
								FLD_LEVEL--;
								最大经验 = (long)World.lever[FLD_LEVEL];
								num = 54;
								num2 = 54;
								goto IL_0c2a;
								IL_0ce5:
								if (FLD_EXP >= 最大经验)
								{
									goto IL_0d66;
								}
								num = 35;
								num2 = 35;
								goto IL_00d9;
								IL_0d0c:
								if (!((double)(FLD_EXP - Convert.ToInt64(World.lever[FLD_LEVEL - 1])) < 1.0))
								{
									goto IL_0c2a;
								}
								num = 64;
								num2 = 64;
								goto IL_0cad;
							}
							break;
						}
						break;
						IL_0d66:
						FLD_LEVEL++;
						最大经验 = (long)World.lever[FLD_LEVEL];
						num = 68;
						num2 = 68;
					}
					break;
				}
				goto IL_0044;
			}
		}

		public void 计算灵兽装备数据()
		{
			int num;
			num = 0;
			Lock @lock;
			@lock = new Lock(thisLock, "计算宠物装备数据");
			try
			{
				bool flag;
				flag = true;
				while (true)
				{
					IL_02d5:
					FLD_装备_追加_攻击 = 0;
					FLD_装备_追加_防御 = 0;
					FLD_装备_追加_命中 = 0;
					FLD_装备_追加_回避 = 0;
					FLD_装备_追加_HP = 0;
					FLD_装备_追加_MP = 0;
					FLD_装备_武功攻击力增加百分比 = 0.0;
					FLD_装备_武功防御力增加百分比 = 0.0;
					FLD_灵兽_获得经验增加百分比 = 0.0;
					int num2;
					num2 = 0;
					num = 4;
					int num3;
					num3 = 4;
					bool flag2;
					flag2 = true;
					while (true)
					{
						num = 0;
						num3 = 0;
						while (true)
						{
							switch ((num2 >= 4) ? 3 : 7)
							{
							case 2:
								return;
							case 4:
							case 5:
								break;
							case 7:
								if (宠物以装备[num2].Get物品ID != 0)
								{
									num = 6;
									num3 = 6;
									goto case 6;
								}
								goto case 1;
							case 6:
							{
								宠物以装备[num2].得到物品属性方法(0, 0);
								FLD_装备_追加_攻击 += (宠物以装备[num2].物品攻击力 + 宠物以装备[num2].物品攻击力MAX) / 2;
								FLD_装备_追加_防御 += 宠物以装备[num2].物品防御力;
								FLD_装备_追加_命中 += 宠物以装备[num2].物品属性_命中率增加;
								FLD_装备_追加_回避 += 宠物以装备[num2].物品属性_回避率增加;
								FLD_装备_追加_HP += 宠物以装备[num2].物品属性_生命力增加;
								FLD_装备_追加_MP += 宠物以装备[num2].物品属性_内功力增加;
								double num4;
								num4 = 宠物以装备[num2].物品属性_武功攻击力;
								double num5;
								num5 = (double)宠物以装备[num2].物品属性_武功防御力增加 * (1.0 - World.武功防降低百分比);
								FLD_装备_武功攻击力增加百分比 += num4 * 0.01;
								FLD_装备_武功防御力增加百分比 += num5 * 0.01;
								int fLD_RESIDE;
								fLD_RESIDE = 宠物以装备[num2].FLD_RESIDE2;
								num = 1;
								num3 = 1;
								goto case 1;
							}
							case 1:
								num2++;
								num = 5;
								num3 = 5;
								break;
							case 3:
								得到兽灵丹属性(FLD_MAGIC1.ToString());
								得到兽灵丹属性(FLD_MAGIC2.ToString());
								得到兽灵丹属性(FLD_MAGIC3.ToString());
								得到兽灵丹属性(FLD_MAGIC4.ToString());
								得到兽灵丹属性(FLD_MAGIC5.ToString());
								num = 2;
								num3 = 2;
								return;
							case 0:
								continue;
							default:
								goto IL_02d5;
							}
							break;
						}
					}
				}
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
						((IDisposable)@lock).Dispose();
						num = 1;
						continue;
					default:
						if (@lock != null)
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

		public void 得到兽灵丹属性(string ysqh)
		{
			int num;
			num = 16;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				string text;
				text = null;
				int num4;
				num4 = 0;
				if (!Buffer.IsEquals(ysqh, "0"))
				{
					switch (ysqh.Length)
					{
					default:
						return;
					case 9:
						text = ysqh.Substring(0, 2);
						break;
					case 8:
						text = ysqh.Substring(0, 1);
						break;
					}
					num2 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
					switch (int.Parse(text))
					{
					case 8:
					case 9:
					case 10:
					case 12:
					case 13:
					case 14:
						break;
					case 1:
						FLD_装备_追加_攻击 += num2;
						break;
					case 2:
						FLD_装备_追加_防御 += num2;
						break;
					case 3:
						FLD_装备_追加_HP += num2;
						break;
					case 4:
						FLD_装备_追加_MP += num2;
						break;
					case 5:
						FLD_装备_追加_命中 += num2;
						break;
					case 6:
						FLD_装备_追加_回避 += num2;
						break;
					case 7:
						FLD_装备_武功攻击力增加百分比 += (double)num2 * 0.01;
						break;
					case 11:
						FLD_装备_武功防御力增加百分比 += (double)num2 * 0.01;
						break;
					case 15:
						FLD_灵兽_获得经验增加百分比 += (double)num2 * 0.01;
						break;
					}
				}
			}
			catch
			{
			}
		}

		public void 保存数据()
		{
			SqlParameter[] prams;
			prams = new SqlParameter[18]
			{
				SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, _Id.ToString()),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, Name),
				SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, FLD_LEVEL),
				SqlDBA.MakeInParam("@zcd", SqlDbType.Int, 10, FLD_ZCD),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, FLD_JOB),
				SqlDBA.MakeInParam("@job_level", SqlDbType.Int, 0, FLD_JOB_LEVEL),
				SqlDBA.MakeInParam("@exp", SqlDbType.VarChar, 50, FLD_EXP.ToString()),
				SqlDBA.MakeInParam("@hp", SqlDbType.Int, 0, FLD_HP),
				SqlDBA.MakeInParam("@mp", SqlDbType.Int, 0, FLD_MP),
				SqlDBA.MakeInParam("@strWearitem", SqlDbType.VarBinary, 385, GetWEARITEMCodes()),
				SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 1232, GetFLD_ITEMCodes()),
				SqlDBA.MakeInParam("@strKongfu", SqlDbType.VarBinary, 128, GetFLD_KONGFUCodes()),
				SqlDBA.MakeInParam("@bs", SqlDbType.Int, 0, Bs),
				SqlDBA.MakeInParam("@MAGIC1", SqlDbType.Int, 0, FLD_MAGIC1),
				SqlDBA.MakeInParam("@MAGIC2", SqlDbType.Int, 0, FLD_MAGIC2),
				SqlDBA.MakeInParam("@MAGIC3", SqlDbType.Int, 0, FLD_MAGIC3),
				SqlDBA.MakeInParam("@MAGIC4", SqlDbType.Int, 0, FLD_MAGIC4),
				SqlDBA.MakeInParam("@MAGIC5", SqlDbType.Int, 0, FLD_MAGIC5)
			};
			Queue sqlPool;
			sqlPool = World.SqlPool;
			DbPoolClass dbPoolClass;
			dbPoolClass = new DbPoolClass();
			dbPoolClass.Conn = DBA.getstrConnection(null);
			dbPoolClass.Prams = prams;
			dbPoolClass.Sql = "XWWL_UPDATE_Cw_DATA";
			sqlPool.Enqueue(dbPoolClass);
		}

		public byte[] GetWEARITEMCodes()
		{
			bool flag2;
			flag2 = true;
			while (true)
			{
				byte[] array;
				array = new byte[World.数据库单个物品大小 * 5];
				int num;
				num = 0;
				int num2;
				num2 = 3;
				int num3;
				num3 = 3;
				bool flag;
				flag = true;
				while (true)
				{
					IL_00b7:
					num2 = 1;
					num3 = 1;
					while (true)
					{
						switch ((num < 5) ? 4 : 0)
						{
						case 4:
						{
							byte[] src;
							try
							{
								src = 宠物以装备[num].Byte_Item;
							}
							catch
							{
								src = new byte[World.数据库单个物品大小];
							}
							System.Buffer.BlockCopy(src, 0, array, num * World.数据库单个物品大小, World.数据库单个物品大小);
							num++;
							num2 = 2;
							num3 = 2;
							goto IL_00b7;
						}
						case 0:
							return array;
						case 1:
							continue;
						case 2:
						case 3:
							goto IL_00b7;
						}
						break;
					}
					break;
				}
			}
		}

		public byte[] GetFLD_ITEMCodes()
		{
			bool flag2;
			flag2 = true;
			while (true)
			{
				byte[] array;
				array = new byte[World.数据库单个物品大小 * 16];
				int num;
				num = 0;
				int num2;
				num2 = 3;
				int num3;
				num3 = 3;
				bool flag;
				flag = true;
				while (true)
				{
					IL_00b9:
					num2 = 1;
					num3 = 1;
					while (true)
					{
						switch ((num < 16) ? 4 : 0)
						{
						case 4:
						{
							byte[] src;
							try
							{
								src = 宠物装备栏[num].Byte_Item;
							}
							catch
							{
								src = new byte[World.数据库单个物品大小];
							}
							System.Buffer.BlockCopy(src, 0, array, num * World.数据库单个物品大小, World.数据库单个物品大小);
							num++;
							num2 = 2;
							num3 = 2;
							goto IL_00b9;
						}
						case 0:
							return array;
						case 1:
							continue;
						case 2:
						case 3:
							goto IL_00b9;
						}
						break;
					}
					break;
				}
			}
		}

		public byte[] GetFLD_KONGFUCodes()
		{
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				int num;
				num = 0;
				bool flag;
				flag = true;
				bool flag5;
				flag5 = true;
				while (true)
				{
					IL_0012:
					int num2;
					num2 = 0;
					int num3;
					num3 = 10;
					int num4;
					num4 = 10;
					bool flag2;
					flag2 = true;
					bool flag6;
					flag6 = true;
					while (true)
					{
						IL_0026:
						num3 = 1;
						num4 = 1;
						bool flag3;
						flag3 = true;
						bool flag7;
						flag7 = true;
						while (true)
						{
							IL_0036:
							if (num2 < 2)
							{
								num = 0;
								num3 = 5;
								num4 = 5;
								bool flag4;
								flag4 = true;
								bool flag8;
								flag8 = true;
								while (true)
								{
									IL_0056:
									num3 = 9;
									num4 = 9;
									while (true)
									{
										switch ((num >= 17) ? 11 : 7)
										{
										case 4:
											break;
										default:
											goto IL_0012;
										case 8:
										case 10:
											goto IL_0026;
										case 1:
											goto IL_0036;
										case 3:
										case 5:
											goto IL_0056;
										case 7:
											if (武功新[num2, num] != null)
											{
												num3 = 6;
												num4 = 6;
												goto case 6;
											}
											goto case 2;
										case 6:
											发包类.Write4(武功新[num2, num].FLD_PID);
											num3 = 2;
											num4 = 2;
											goto case 2;
										case 2:
											num++;
											num3 = 3;
											num4 = 3;
											goto IL_0056;
										case 11:
											num2++;
											num3 = 8;
											num4 = 8;
											goto IL_0026;
										case 9:
											continue;
										case 0:
											goto IL_0143;
										}
										break;
									}
									break;
								}
								break;
							}
							num3 = 0;
							num4 = 0;
							goto IL_0143;
							IL_0143:
							num3 = 4;
							num4 = 4;
							break;
						}
						break;
					}
					break;
				}
			}
			catch
			{
			}
			return 发包类.ToArray3();
		}
	}
}
