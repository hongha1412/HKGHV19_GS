using System;
using System.Collections.Generic;

namespace RxjhServer
{
	public class DropClass
	{
		public List<DropShuXClass> DropShuX = new List<DropShuXClass>();

		private int int_0;

		private int int_1;

		private int int_2;

		private int int_3;

		public int FLD_PIDNew;

		public int FLD_MAGICNew0;

		public int FLD_MAGICNew1;

		public int FLD_MAGICNew2;

		public int FLD_MAGICNew3;

		public int FLD_MAGICNew4;

		private int int_4;

		private int int_5;

		private int int_6;

		private int int_7;

		private int int_8;

		private string string_0;

		private int int_9;

		private int int_10;

		private int int_11;

		private int int_12;

		private int int_13;

		public int _是否开启公告;

		public int FLD_LEVEL1
		{
			get
			{
				return int_0;
			}
			set
			{
				int_0 = value;
			}
		}

		public int FLD_LEVEL2
		{
			get
			{
				return int_1;
			}
			set
			{
				int_1 = value;
			}
		}

		public int FLD_PID
		{
			get
			{
				return int_2;
			}
			set
			{
				int_2 = value;
			}
		}

		public int FLD_PP
		{
			get
			{
				return int_3;
			}
			set
			{
				int_3 = value;
			}
		}

		public int FLD_MAGIC0
		{
			get
			{
				return int_4;
			}
			set
			{
				int_4 = value;
			}
		}

		public int FLD_MAGIC1
		{
			get
			{
				return int_5;
			}
			set
			{
				int_5 = value;
			}
		}

		public int FLD_MAGIC2
		{
			get
			{
				return int_6;
			}
			set
			{
				int_6 = value;
			}
		}

		public int FLD_MAGIC3
		{
			get
			{
				return int_7;
			}
			set
			{
				int_7 = value;
			}
		}

		public int FLD_MAGIC4
		{
			get
			{
				return int_8;
			}
			set
			{
				int_8 = value;
			}
		}

		public string FLD_NAME
		{
			get
			{
				return string_0;
			}
			set
			{
				string_0 = value;
			}
		}

		public int FLD_NJ
		{
			get
			{
				return int_9;
			}
			set
			{
				int_9 = value;
			}
		}

		public int FLD_初级附魂
		{
			get
			{
				return int_10;
			}
			set
			{
				int_10 = value;
			}
		}

		public int FLD_中级附魂
		{
			get
			{
				return int_11;
			}
			set
			{
				int_11 = value;
			}
		}

		public int 是否开启公告
		{
			get
			{
				return _是否开启公告;
			}
			set
			{
				_是否开启公告 = value;
			}
		}

		public int FLD_进化
		{
			get
			{
				return int_12;
			}
			set
			{
				int_12 = value;
			}
		}

		public int FLD_绑定
		{
			get
			{
				return int_13;
			}
			set
			{
				int_13 = value;
			}
		}

		public static List<DropClass> GetBossDrop(int int_14)
		{
			int num;
			num = 14;
			try
			{
				int num2;
				num2 = 0;
				DropClass dropClass;
				dropClass = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				List<DropClass>.Enumerator enumerator;
				enumerator = default(List<DropClass>.Enumerator);
				List<DropClass> result;
				result = null;
				List<DropClass> list;
				list = new List<DropClass>();
				List<DropClass> list2;
				list2 = new List<DropClass>();
				Random random;
				random = new Random(DateTime.Now.Millisecond);
				RNG.Next(1, 8000);
				List<DropClass>.Enumerator enumerator2;
				enumerator2 = World.BossDrop.GetEnumerator();
				num2 = 9;
				int num6;
				num6 = 9;
				bool flag3;
				flag3 = true;
				while (true)
				{
					try
					{
						num2 = 10;
						while (true)
						{
							num2 = 9;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							dropClass = enumerator2.Current;
							num3 = RNG.Next(1, 8000);
							num2 = 0;
							if (dropClass.FLD_PP == 0)
							{
								continue;
							}
							num2 = 8;
							num2 = 12;
							if (dropClass.FLD_LEVEL1 > int_14)
							{
								continue;
							}
							num2 = 3;
							num2 = 7;
							if (dropClass.FLD_LEVEL2 >= int_14)
							{
								num2 = 11;
								num2 = 6;
								if (dropClass.FLD_PP >= num3)
								{
									num2 = 1;
									list.Add(dropClass);
									num2 = 5;
								}
							}
						}
						num2 = 2;
						num2 = 4;
					}
					finally
					{
						((IDisposable)enumerator2).Dispose();
					}
					num2 = 2;
					num6 = 2;
					bool flag;
					flag = true;
					while (true)
					{
						IL_02ee:
						if (list.Count != 0)
						{
							num5 = random.Next(1, 2);
							num4 = 0;
							enumerator = list.GetEnumerator();
							num2 = 6;
							num6 = 6;
							bool flag2;
							flag2 = true;
							bool flag4;
							flag4 = true;
							while (true)
							{
								IL_016c:
								try
								{
									num2 = 6;
									while (true)
									{
										num2 = 2;
										if (enumerator.MoveNext())
										{
											DropClass current;
											current = enumerator.Current;
											num2 = 5;
											if (num4 >= num5)
											{
												break;
											}
											num2 = 0;
											list2.Add(list[RNG.Next(0, list.Count - 1)]);
											num4++;
											num2 = 3;
											continue;
										}
										num2 = 1;
										break;
									}
									num2 = 4;
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								num2 = 0;
								num6 = 0;
								while (true)
								{
									object obj;
									switch ((list2.Count == 0) ? 1 : 5)
									{
									case 9:
										break;
									case 6:
										goto IL_016c;
									default:
										list = new List<DropClass>();
										list2 = new List<DropClass>();
										random = new Random(DateTime.Now.Millisecond);
										RNG.Next(1, 8000);
										enumerator2 = World.BossDrop.GetEnumerator();
										num2 = 9;
										num6 = 9;
										break;
									case 1:
										obj = null;
										goto IL_02ae;
									case 5:
										num2 = 4;
										num6 = 4;
										goto case 4;
									case 4:
										obj = list2;
										goto IL_02ae;
									case 7:
										return result;
									case 0:
										continue;
									case 3:
										goto IL_02dc;
									case 8:
										goto IL_02e7;
									case 2:
										goto IL_02ee;
										IL_02ae:
										result = (List<DropClass>)obj;
										num2 = 7;
										num6 = 7;
										goto case 7;
									}
									break;
								}
								break;
							}
							break;
						}
						num2 = 3;
						num6 = 3;
						goto IL_02dc;
						IL_02dc:
						result = null;
						num2 = 8;
						num6 = 8;
						goto IL_02e7;
						IL_02e7:
						return result;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "BOSS掉落出错leve[" + int_14 + "]" + ex.Message);
				return null;
			}
		}

		public static List<DropClass> GetGSDrop(int int_14, int int_15, int int_16)
		{
			int num;
			num = 5;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				List<DropClass>.Enumerator enumerator;
				enumerator = default(List<DropClass>.Enumerator);
				DropClass dropClass;
				dropClass = null;
				List<DropClass> result;
				result = null;
				List<DropClass> list;
				list = new List<DropClass>();
				List<DropClass> list2;
				list2 = new List<DropClass>();
				Random random;
				random = new Random(DateTime.Now.Millisecond);
				int num5;
				num5 = RNG.Next(1, 8000);
				List<DropClass>.Enumerator enumerator2;
				enumerator2 = World.Drop_GS.GetEnumerator();
				num2 = 1;
				int num6;
				num6 = 1;
				bool flag3;
				flag3 = true;
				while (true)
				{
					try
					{
						num2 = 4;
						while (true)
						{
							num2 = 1;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							dropClass = enumerator2.Current;
							num2 = 0;
							if (dropClass.FLD_PP == 0)
							{
								continue;
							}
							num2 = 3;
							num2 = 2;
							if (dropClass.FLD_LEVEL1 > int_14)
							{
								continue;
							}
							num2 = 8;
							num2 = 10;
							if (dropClass.FLD_LEVEL2 >= int_14)
							{
								num2 = 7;
								num2 = 6;
								if (dropClass.FLD_PP >= num5)
								{
									num2 = 12;
									list.Add(dropClass);
									num2 = 9;
								}
							}
						}
						num2 = 5;
						num2 = 11;
					}
					finally
					{
						((IDisposable)enumerator2).Dispose();
					}
					num2 = 6;
					num6 = 6;
					bool flag;
					flag = true;
					while (true)
					{
						IL_02df:
						if (list.Count != 0)
						{
							num4 = random.Next(1, 2);
							num3 = 0;
							enumerator = list.GetEnumerator();
							num2 = 8;
							num6 = 8;
							bool flag2;
							flag2 = true;
							bool flag4;
							flag4 = true;
							while (true)
							{
								IL_0160:
								try
								{
									num2 = 2;
									while (true)
									{
										num2 = 1;
										if (enumerator.MoveNext())
										{
											DropClass current;
											current = enumerator.Current;
											num2 = 3;
											if (num3 >= num4)
											{
												break;
											}
											num2 = 0;
											list2.Add(list[RNG.Next(0, list.Count - 1)]);
											num3++;
											num2 = 5;
											continue;
										}
										num2 = 4;
										break;
									}
									num2 = 6;
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								num2 = 5;
								num6 = 5;
								while (true)
								{
									object obj;
									switch ((list2.Count != 0) ? 3 : 7)
									{
									case 1:
										break;
									case 8:
										goto IL_0160;
									default:
										list = new List<DropClass>();
										list2 = new List<DropClass>();
										random = new Random(DateTime.Now.Millisecond);
										num5 = RNG.Next(1, 8000);
										enumerator2 = World.Drop_GS.GetEnumerator();
										num2 = 1;
										num6 = 1;
										break;
									case 3:
										num2 = 4;
										num6 = 4;
										goto case 4;
									case 4:
										obj = list2;
										goto IL_029d;
									case 7:
										obj = null;
										goto IL_029d;
									case 9:
										return result;
									case 5:
										continue;
									case 0:
										goto IL_02cd;
									case 2:
										goto IL_02d8;
									case 6:
										goto IL_02df;
										IL_029d:
										result = (List<DropClass>)obj;
										num2 = 9;
										num6 = 9;
										goto case 9;
									}
									break;
								}
								break;
							}
							break;
						}
						num2 = 0;
						num6 = 0;
						goto IL_02cd;
						IL_02cd:
						result = null;
						num2 = 2;
						num6 = 2;
						goto IL_02d8;
						IL_02d8:
						return result;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "高手怪掉落出错leve[" + int_14 + "]" + ex.Message);
				return null;
			}
		}

		public static DropClass GetDrop(int int_14)
		{
			int num;
			num = 7;
			try
			{
				int num2;
				num2 = 0;
				DropClass dropClass;
				dropClass = null;
				DropClass result;
				result = null;
				List<DropClass> list;
				list = new List<DropClass>();
				int num3;
				num3 = RNG.Next(1, 8000);
				List<DropClass>.Enumerator enumerator;
				enumerator = World.Drop.GetEnumerator();
				num2 = 1;
				int num4;
				num4 = 1;
				while (true)
				{
					try
					{
						num2 = 4;
						while (true)
						{
							num2 = 5;
							if (!enumerator.MoveNext())
							{
								break;
							}
							dropClass = enumerator.Current;
							num2 = 7;
							if (dropClass.FLD_PP == 0)
							{
								continue;
							}
							num2 = 11;
							num2 = 6;
							if (dropClass.FLD_LEVEL1 > int_14)
							{
								continue;
							}
							num2 = 10;
							num2 = 8;
							if (dropClass.FLD_LEVEL2 >= int_14)
							{
								num2 = 0;
								num2 = 3;
								if (dropClass.FLD_PP >= num3)
								{
									num2 = 1;
									list.Add(dropClass);
									num2 = 2;
								}
							}
						}
						num2 = 12;
						num2 = 9;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					num2 = 3;
					num4 = 3;
					while (true)
					{
						object obj;
						switch ((list.Count != 0) ? 4 : 0)
						{
						default:
							list = new List<DropClass>();
							num3 = RNG.Next(1, 8000);
							enumerator = World.Drop.GetEnumerator();
							num2 = 1;
							num4 = 1;
							break;
						case 0:
							obj = null;
							goto IL_017c;
						case 4:
							num2 = 5;
							num4 = 5;
							goto case 5;
						case 5:
							obj = list[RNG.Next(0, list.Count - 1)];
							goto IL_017c;
						case 2:
							return result;
						case 3:
							continue;
						case 1:
							break;
							IL_017c:
							result = (DropClass)obj;
							num2 = 2;
							num4 = 2;
							goto case 2;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "普通怪掉落出错leve[" + int_14 + "]" + ex.Message);
				return null;
			}
		}

		public static DropClass GetVipDrop(int int_14)
		{
			int num;
			num = 3;
			try
			{
				int num2;
				num2 = 0;
				DropClass dropClass;
				dropClass = null;
				DropClass result;
				result = null;
				List<DropClass> list;
				list = new List<DropClass>();
				new Random(DateTime.Now.Millisecond);
				int num3;
				num3 = RNG.Next(1, 8000);
				List<DropClass>.Enumerator enumerator;
				enumerator = World.Drop.GetEnumerator();
				num2 = 1;
				int num4;
				num4 = 1;
				while (true)
				{
					try
					{
						num2 = 4;
						while (true)
						{
							num2 = 5;
							if (!enumerator.MoveNext())
							{
								break;
							}
							dropClass = enumerator.Current;
							num2 = 7;
							if (dropClass.FLD_PP == 0)
							{
								continue;
							}
							num2 = 11;
							num2 = 6;
							if (dropClass.FLD_LEVEL1 > int_14)
							{
								continue;
							}
							num2 = 10;
							num2 = 8;
							if (dropClass.FLD_LEVEL2 >= int_14)
							{
								num2 = 0;
								num2 = 3;
								if (dropClass.FLD_PP >= num3)
								{
									num2 = 1;
									list.Add(dropClass);
									num2 = 2;
								}
							}
						}
						num2 = 12;
						num2 = 9;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					num2 = 3;
					num4 = 3;
					while (true)
					{
						object obj;
						switch ((list.Count != 0) ? 4 : 0)
						{
						default:
							list = new List<DropClass>();
							new Random(DateTime.Now.Millisecond);
							num3 = RNG.Next(1, 8000);
							enumerator = World.Drop.GetEnumerator();
							num2 = 1;
							num4 = 1;
							break;
						case 0:
							obj = null;
							goto IL_01a4;
						case 4:
							num2 = 5;
							num4 = 5;
							goto case 5;
						case 5:
							obj = list[RNG.Next(0, list.Count - 1)];
							goto IL_01a4;
						case 2:
							return result;
						case 3:
							continue;
						case 1:
							break;
							IL_01a4:
							result = (DropClass)obj;
							num2 = 2;
							num4 = 2;
							goto case 2;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "VIP掉落出错leve[" + int_14 + "]" + ex.Message);
				return null;
			}
		}
	}
}
