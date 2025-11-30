using System;
using System.Collections.Generic;

namespace RxjhServer
{
	public class 武功类 : IDisposable
	{
		private int _武功_等级;

		private int _FLD_PID;

		private string _FLD_NAME;

		private string _FLD_每级危害;

		private int _FLD_ZX;

		private int _FLD_JOB;

		private int _FLD_JOBLEVEL;

		private int _FLD_LEVEL;

		private int _FLD_MP;

		private int _FLD_NEEDEXP;

		private int _FLD_AT;

		public int FLD_TYPE;

		private int _FLD_EFFERT;

		private int _FLD_INDEX;

		private int _FLD_攻击数量;

		private int _FLD_武功类型;

		private int _FLD_TIME;

		private int _FLD_DEATHTIME;

		private int _FLD_CDTIME;

		private int _FLD_武功最高级别;

		private int _FLD_每级加MP;

		private int _FLD_每级加历练;

		private int _FLD_每级加危害;

		private int _FLD_每级武功点数;

		private int _FLD_每级加修炼等级;

		public int 武功_等级
		{
			get
			{
				return _武功_等级;
			}
			set
			{
				_武功_等级 = value;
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

		public string FLD_NAME
		{
			get
			{
				return _FLD_NAME;
			}
			set
			{
				_FLD_NAME = value;
			}
		}

		public string FLD_每级危害
		{
			get
			{
				return _FLD_每级危害;
			}
			set
			{
				_FLD_每级危害 = value;
			}
		}

		public int FLD_ZX
		{
			get
			{
				return _FLD_ZX;
			}
			set
			{
				_FLD_ZX = value;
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

		public int FLD_JOBLEVEL
		{
			get
			{
				return _FLD_JOBLEVEL;
			}
			set
			{
				_FLD_JOBLEVEL = value;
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

		public int FLD_NEEDEXP
		{
			get
			{
				return _FLD_NEEDEXP;
			}
			set
			{
				_FLD_NEEDEXP = value;
			}
		}

		public int FLD_AT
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

		public int FLD_EFFERT
		{
			get
			{
				return _FLD_EFFERT;
			}
			set
			{
				_FLD_EFFERT = value;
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

		public int FLD_攻击数量
		{
			get
			{
				return _FLD_攻击数量;
			}
			set
			{
				_FLD_攻击数量 = value;
			}
		}

		public int FLD_武功类型
		{
			get
			{
				return _FLD_武功类型;
			}
			set
			{
				_FLD_武功类型 = value;
			}
		}

		public int FLD_TIME
		{
			get
			{
				return _FLD_TIME;
			}
			set
			{
				_FLD_TIME = value;
			}
		}

		public int FLD_DEATHTIME
		{
			get
			{
				return _FLD_DEATHTIME;
			}
			set
			{
				_FLD_DEATHTIME = value;
			}
		}

		public int FLD_CDTIME
		{
			get
			{
				return _FLD_CDTIME;
			}
			set
			{
				_FLD_CDTIME = value;
			}
		}

		public int FLD_武功最高级别
		{
			get
			{
				return _FLD_武功最高级别;
			}
			set
			{
				_FLD_武功最高级别 = value;
			}
		}

		public int FLD_每级加MP
		{
			get
			{
				return _FLD_每级加MP;
			}
			set
			{
				_FLD_每级加MP = value;
			}
		}

		public int FLD_每级加历练
		{
			get
			{
				return _FLD_每级加历练;
			}
			set
			{
				_FLD_每级加历练 = value;
			}
		}

		public int FLD_每级加危害
		{
			get
			{
				return _FLD_每级加危害;
			}
			set
			{
				_FLD_每级加危害 = value;
			}
		}

		public int FLD_每级武功点数
		{
			get
			{
				return _FLD_每级武功点数;
			}
			set
			{
				_FLD_每级武功点数 = value;
			}
		}

		public int FLD_每级加修炼等级
		{
			get
			{
				return _FLD_每级加修炼等级;
			}
			set
			{
				_FLD_每级加修炼等级 = value;
			}
		}

		public byte[] 武功ID_byte => Buffer.GetBytes(FLD_PID);

		public 武功类()
		{
		}

		public 武功类(int FLD_PID_)
		{
			FLD_PID = FLD_PID_;
			初始化武功(FLD_PID);
		}

		public void Dispose()
		{
		}

		public void 初始化武功(int int_0)
		{
			int num;
			num = 0;
			武功类 value;
			value = null;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					if (World.TBL_KONGFU.TryGetValue(int_0, out value))
					{
						num = 2;
						break;
					}
					return;
				case 2:
					FLD_NAME = value.FLD_NAME;
					FLD_AT = value.FLD_AT;
					FLD_EFFERT = value.FLD_EFFERT;
					FLD_INDEX = value.FLD_INDEX;
					FLD_JOB = value.FLD_JOB;
					FLD_JOBLEVEL = value.FLD_JOBLEVEL;
					FLD_LEVEL = value.FLD_LEVEL;
					FLD_MP = value.FLD_MP;
					FLD_NEEDEXP = value.FLD_NEEDEXP;
					FLD_PID = value.FLD_PID;
					FLD_TYPE = value.FLD_TYPE;
					FLD_ZX = value.FLD_ZX;
					FLD_攻击数量 = value.FLD_攻击数量;
					FLD_武功类型 = value.FLD_武功类型;
					FLD_每级加MP = value.FLD_每级加MP;
					FLD_每级加历练 = value.FLD_每级加历练;
					FLD_每级加危害 = value.FLD_每级加危害;
					FLD_每级武功点数 = value.FLD_每级武功点数;
					FLD_DEATHTIME = value.FLD_DEATHTIME;
					FLD_CDTIME = value.FLD_CDTIME;
					FLD_武功最高级别 = value.FLD_武功最高级别;
					FLD_每级加修炼等级 = value.FLD_每级加修炼等级;
					FLD_每级危害 = value.FLD_每级危害;
					num = 1;
					break;
				}
			}
		}

		public int GetAt(int int_0, int Level)
		{
			try
			{
				int num;
				num = 1;
				int result;
				result = 0;
				武功类 value;
				value = null;
				int num2;
				num2 = 1;
				while (true)
				{
					switch (World.TBL_KONGFU.TryGetValue(int_0, out value) ? 2 : 0)
					{
					case 0:
						goto end_IL_0001;
					case 2:
						result = int.Parse(value.FLD_每级危害.Split(';')[Level - 1]);
						num = 3;
						num2 = 3;
						break;
					case 3:
						break;
					default:
						continue;
					}
					return result;
				}
				end_IL_0001:;
			}
			catch
			{
			}
			return 0;
		}

		public static 武功类 GetWg(int 人物正邪, int 人物职业, int FLD_武功类型, int FLD_INDEX)
		{
			using (Dictionary<int, 武功类>.ValueCollection.Enumerator enumerator = World.TBL_KONGFU.Values.GetEnumerator())
			{
				int num;
				num = 2;
				武功类 武功类;
				武功类 = null;
				武功类 result;
				result = null;
				int num2;
				num2 = 2;
				bool flag;
				flag = true;
				bool flag3;
				flag3 = true;
				while (true)
				{
					IL_0024:
					num = 7;
					num2 = 7;
					bool flag2;
					flag2 = true;
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_0033:
						if (enumerator.MoveNext())
						{
							武功类 = enumerator.Current;
							num = 4;
							num2 = 4;
							while (true)
							{
								switch ((武功类.FLD_ZX == 0) ? 1 : 9)
								{
								case 13:
									break;
								default:
									goto IL_0024;
								case 7:
									goto IL_0033;
								case 1:
									num = 16;
									num2 = 16;
									goto case 16;
								case 9:
									if (武功类.FLD_ZX != 人物正邪)
									{
										goto IL_0024;
									}
									num = 14;
									num2 = 14;
									goto case 14;
								case 14:
									num = 10;
									num2 = 10;
									goto case 10;
								case 10:
									if (武功类.FLD_JOB != 人物职业)
									{
										goto IL_0024;
									}
									num = 0;
									num2 = 0;
									goto case 0;
								case 0:
									num = 18;
									num2 = 18;
									goto case 18;
								case 16:
									if (武功类.FLD_JOB != 人物职业)
									{
										goto IL_0024;
									}
									num = 3;
									num2 = 3;
									goto case 3;
								case 3:
									num = 20;
									num2 = 20;
									goto case 20;
								case 18:
									if (武功类.FLD_INDEX != FLD_INDEX)
									{
										goto IL_0024;
									}
									num = 6;
									num2 = 6;
									goto case 6;
								case 6:
									num = 19;
									num2 = 19;
									goto case 19;
								case 19:
									if (武功类.FLD_武功类型 != FLD_武功类型)
									{
										goto IL_0024;
									}
									num = 11;
									num2 = 11;
									goto case 11;
								case 20:
									if (武功类.FLD_INDEX != FLD_INDEX)
									{
										goto IL_0024;
									}
									num = 5;
									num2 = 5;
									goto case 5;
								case 5:
									num = 17;
									num2 = 17;
									goto case 17;
								case 17:
									if (武功类.FLD_武功类型 != FLD_武功类型)
									{
										goto IL_0024;
									}
									num = 15;
									num2 = 15;
									goto case 15;
								case 11:
									result = 武功类;
									num = 21;
									num2 = 21;
									goto case 21;
								case 15:
									result = 武功类;
									num = 12;
									num2 = 12;
									goto case 12;
								case 12:
									return result;
								case 21:
									return result;
								case 4:
									continue;
								case 8:
									goto IL_0227;
								}
								break;
							}
							break;
						}
						num = 8;
						num2 = 8;
						goto IL_0227;
						IL_0227:
						num = 13;
						num2 = 13;
						break;
					}
					break;
				}
			}
			return null;
		}

		public static 武功类 GetWg(int 武功ID)
		{
			using (Dictionary<int, 武功类>.ValueCollection.Enumerator enumerator = World.TBL_KONGFU.Values.GetEnumerator())
			{
				武功类 武功类;
				武功类 = null;
				武功类 武功类2;
				武功类2 = null;
				while (enumerator.MoveNext())
				{
					武功类 = enumerator.Current;
					if (武功类.FLD_PID == 武功ID)
					{
						return 武功类;
					}
				}
			}
			return null;
		}

		public static 武功类 Getsfewg(Players Playe, int wgid)
		{
			武功类 value;
			value = null;
			if (World.TBL_KONGFU.TryGetValue(wgid, out value) && value != null && Playe.武功新[value.FLD_武功类型, value.FLD_INDEX] != null && Playe.武功新[value.FLD_武功类型, value.FLD_INDEX].FLD_PID == wgid)
			{
				return Playe.武功新[value.FLD_武功类型, value.FLD_INDEX];
			}
			return null;
		}

		public static bool GetsfeWg(Players Playe, int wgid)
		{
			武功类 value;
			value = null;
			if (World.TBL_KONGFU.TryGetValue(wgid, out value) && value != null)
			{
				return Playe.武功新[value.FLD_武功类型, value.FLD_INDEX].FLD_PID == wgid;
			}
			return false;
		}

		public static 武功类 GetWg2(Players Playe, int FLD_武功类型, int FLD_INDEX)
		{
			using (Dictionary<int, 武功类>.ValueCollection.Enumerator enumerator = World.TBL_KONGFU.Values.GetEnumerator())
			{
				武功类 武功类;
				武功类 = null;
				武功类 武功类2;
				武功类2 = null;
				while (enumerator.MoveNext())
				{
					武功类 = enumerator.Current;
					if (武功类.FLD_JOB == Playe.Player_Job && 武功类.FLD_INDEX == FLD_INDEX && 武功类.FLD_武功类型 == FLD_武功类型)
					{
						return 武功类;
					}
				}
			}
			return null;
		}

		public static bool 检查修炼条件(Players Playe, int FLD_武功类型, int FLD_INDEX)
		{
			int num;
			num = 2;
			武功类 wg;
			wg = GetWg(Playe.Player_Zx, Playe.Player_Job, FLD_武功类型, FLD_INDEX);
			if (wg != null)
			{
				if ((wg.FLD_ZX != 0 && Playe.Player_Zx != wg.FLD_ZX) || (wg.FLD_JOB != 0 && Playe.Player_Job != wg.FLD_JOB) || (wg.FLD_JOBLEVEL != 0 && Playe.Player_Job_leve < wg.FLD_JOBLEVEL) || (wg.FLD_LEVEL != 0 && Playe.Player_Level < wg.FLD_LEVEL))
				{
					return false;
				}
				if (Playe.武功新[FLD_武功类型, FLD_INDEX] != null)
				{
					Playe.GameMessage("Võ thuật  " + wg.FLD_NAME + " Không thể luyện tập lặp đi lặp lại 。");
					return false;
				}
			}
			return true;
		}

		public static void 学习武功书(Players Playe, int FLD_武功类型, int FLD_INDEX)
		{
			武功类 wg;
			wg = GetWg(Playe.Player_Zx, Playe.Player_Job, FLD_武功类型, FLD_INDEX);
			if (wg != null)
			{
				Playe.武功新[wg.FLD_武功类型, wg.FLD_INDEX] = new 武功类(wg.FLD_PID);
				if (wg.FLD_武功类型 == 3)
				{
					Playe.武功新[wg.FLD_武功类型, wg.FLD_INDEX].武功_等级 = 1;
				}
				if ((Playe.Player_Job == 8 || Playe.Player_Job == 9) && (wg.FLD_武功类型 == 0 || wg.FLD_武功类型 == 3))
				{
					Playe.武功新[wg.FLD_武功类型, wg.FLD_INDEX].武功_等级 = 1;
				}
			}
		}
	}
}
