using RxjhServer.HelperTools;
using RxjhServer.Network;
using System;
using System.Collections.Generic;

namespace RxjhServer
{
	public class 物品类 : IDisposable
	{
		public bool 锁定;

		private bool _物品绑定;

		private string _物品string;

		private int _物品位置;

		private byte[] _Byte_Item;

		private Itimesx _属性1;

		private Itimesx _属性2;

		private Itimesx _属性3;

		private Itimesx _属性4;

		private int _物品防御力;

		private int _物品对怪防御力;

		private int _物品对怪攻击力;

		private int _物品_中级附魂_追加_觉醒;

		private int _物品攻击力;

		private int _物品攻击力MAX;

		private int _物品属性_障力增加;

		private int _物品属性强类型;

		private int _物品属性强;

		private int _物品属性阶段类型;

		private int _物品属性阶段数;

		private int _物品属性_攻击力增加;

		private int _物品攻击力New;

		private int _物品攻击力MaxNew;

		private int _物品属性_防御力增加;

		private int _物品防御力New;

		private int _物品属性_生命力增加;

		private int _物品属性_障力恢复量增加;

		private int _物品属性_内功力增加;

		private int _物品属性_命中率增加;

		private int _物品属性_回避率增加;

		private int _物品属性_武功攻击力;

		private int _物品属性_武功攻击力New;

		private double _物品属性_降低百分比攻击;

		private double _物品属性_降低百分比防御;

		private double _物品属性_增加百分比命中;

		private double _物品属性_增加百分比回避;

		private double _物品属性_初始化愤怒概率百分比;

		private int _物品属性_愤怒值增加;

		private int _物品属性_全部气功等级增加;

		private int _物品属性_追加刀力劈华山;

		private int _物品属性_追加刀摄魂一击;

		private int _物品属性_追加刀连环飞舞;

		private int _物品属性_追加升天三火龙之火;

		private int _物品属性_追加刀狂风万破;

		private int _物品属性_追加刀四两千斤;

		private int _物品属性_追加刀霸气破甲;

		private int _物品属性_追加刀真武绝击;

		private int _物品属性_追加刀暗影绝杀;

		private int _物品属性_追加刀稳如泰山;

		private int _物品属性_追加刀流光乱舞;

		private int _物品属性_追加刀梵音破镜;

		private int _物品属性_追加剑长虹贯日;

		private int _物品属性_追加剑百变神行;

		private int _物品属性_追加剑连环飞舞;

		private int _物品属性_追加剑破天一剑;

		private int _物品属性_追加剑狂风万破;

		private int _物品属性_追加升天一护身罡气;

		private int _物品属性_追加剑移花接木;

		private int _物品属性_追加剑回柳身法;

		private int _物品属性_追加剑怒海狂澜;

		private int _物品属性_追加剑冲冠一怒;

		private int _物品属性_追加剑无坚不摧;

		private int _物品属性_追加剑乘胜追击;

		private int _物品属性_追加枪金钟罩气;

		private int _物品属性_追加枪运气疗伤;

		private int _物品属性_追加枪连环飞舞;

		private int _物品属性_追加升天三怒意之火;

		private int _物品属性_追加枪狂风万破;

		private int _物品属性_追加枪横练太保;

		private int _物品属性_追加枪乾坤挪移;

		private int _物品属性_追加枪灵甲护身;

		private int _物品属性_追加枪狂神降世;

		private int _物品属性_追加枪转守为攻;

		private int _物品属性_追加枪末日狂舞;

		private int _物品属性_追加枪怒意之吼;

		private int _物品属性_追加弓百步穿杨;

		private int _物品属性_追加弓猎鹰之眼;

		private int _物品属性_追加弓凝神聚气;

		private int _物品属性_追加弓回流真气;

		private int _物品属性_追加弓狂风万破;

		private int _物品属性_追加弓正本培元;

		private int _物品属性_追加弓心神凝聚;

		private int _物品属性_追加弓流星三矢;

		private int _物品属性_追加弓锐利之箭;

		private int _物品属性_追加弓无明暗矢;

		private int _物品属性_追加弓致命绝杀;

		private int _物品属性_追加医运气行心;

		private int _物品属性_追加医太极心法;

		private int _物品属性_追加医体血倍增;

		private int _物品属性_追加医洗髓易经;

		private int _物品属性_追加医妙手回春;

		private int _物品属性_追加医长功攻击;

		private int _物品属性_追加医吸星大法;

		private int _物品属性_追加医真武绝击;

		private int _物品属性_追加升天一护身气甲;

		private int _物品属性_追加医九天真气;

		private int _物品属性_追加医狂意护体;

		private int _物品属性_追加医无中生有;

		private int _物品属性_追加刺荆轲之怒;

		private int _物品属性_追加刺三花聚顶;

		private int _物品属性_追加刺连环飞舞;

		private int _物品属性_追加刺一招残杀;

		private int _物品属性_追加刺心神凝聚;

		private int _物品属性_追加刺致手绝命;

		private int _物品属性_追加刺先发制人;

		private int _物品属性_追加刺千株万手;

		private int _物品属性_追加刺连消带打;

		private int _物品属性_追加刺剑刃乱舞;

		private int _物品属性_追加刺以怒还怒;

		private int _物品属性_追加琴战马奔腾;

		private int _物品属性_追加琴秋江夜泊;

		private int _物品属性_追加琴清心普善;

		private int _物品属性_追加琴阳关三叠;

		private int _物品属性_追加琴汉宫秋月;

		private int _物品属性_追加琴高山流水;

		private int _物品属性_追加琴岳阳三醉;

		private int _物品属性_追加琴梅花三弄;

		private int _物品属性_追加琴鸾凤和鸣;

		private int _物品属性_追加琴阳明春晓;

		private int _物品属性_追加琴潇湘雨夜;

		private int _物品属性_追加韩力劈华山;

		private int _物品属性_追加韩摄魂一击;

		private int _物品属性_追加韩天魔狂血;

		private int _物品属性_追加韩百变神行;

		private int _物品属性_追加韩狂风万破;

		private int _物品属性_追加韩追骨吸元;

		private int _物品属性_追加韩霸气破甲;

		private int _物品属性_追加韩真武绝击;

		private int _物品属性_追加韩暗影绝杀;

		private int _物品属性_追加韩火龙问鼎;

		private int _物品属性_追加韩流光乱舞;

		private int _物品属性_追加谭长虹贯日;

		private int _物品属性_追加谭百变神行;

		private int _物品属性_追加谭新_连环飞舞;

		private int _物品属性_追加谭招式新法;

		private int _物品属性_追加谭狂风万破;

		private int _物品属性_追加谭护身罡气;

		private int _物品属性_追加谭移花接木;

		private int _物品属性_追加谭纵横无双;

		private int _物品属性_追加谭回柳身法;

		private int _物品属性_追加谭怒海狂澜;

		private int _物品属性_追加谭冲冠一怒;

		private int _物品属性_追加升天一遁出逆境;

		private int _物品属性_追加升天二穷途末路;

		private int _物品属性_追加升天四红月狂风;

		private int _物品属性_追加升天四毒蛇出洞;

		private int _物品属性_追加升天四满月狂风;

		private int _物品属性_追加升天四烈日炎炎;

		private int _物品属性_追加升天四长虹贯天;

		private int _物品属性_追加升天四哀鸿遍野;

		private int _物品属性_追加升天夺命连环;

		private int _物品属性_追加升天电光石火;

		private int _物品属性_追加升天精益求精;

		private int _物品属性_追加升天二天地同寿;

		private int _物品属性_追加升天三火凤临朝;

		private int _物品属性_追加升天一破甲刺魂;

		private int _物品属性_追加升天二以退为进;

		private int _物品属性_追加升天一绝影射魂;

		private int _物品属性_追加升天二千钧压驼;

		private int _物品属性_追加升天二万物回春;

		private int _物品属性_追加升天三天外三矢;

		private int _物品属性_追加升天三明镜止水;

		private int _物品属性_追加升天四望梅添花;

		private int _物品属性_追加升天一夜魔缠身;

		private int _物品属性_追加升天二顺水推舟;

		private int _物品属性_追加升天三无情打击;

		private int _物品属性_追加升天三以柔克刚;

		private int _物品属性_追加升天三内息行心;

		private int _物品属性_追加升天二天魔护体;

		private int _物品属性_追加升天一行风弄舞;

		private int _物品属性_追加升天四悬丝诊脉;

		private int _物品属性_追加升天三子夜秋歌;

		private int _物品属性_追加升天二三潭映月;

		private int _物品属性_追加升天一力劈华山;

		private int _物品属性_追加升天一长虹贯日;

		private int _物品属性_追加升天一金钟罡气;

		private int _物品属性_追加升天一运气行心;

		private int _物品属性_追加升天一正本培源;

		private int _物品属性_追加升天一运气疗伤;

		private int _物品属性_追加升天一百变神行;

		private int _物品属性_追加升天一狂风天意;

		private int _物品属性_追加升天一飞花点翠;

		private int _物品属性_升级成功率;

		private int _物品属性_追加伤害值;

		private int _物品属性_降低伤害值;

		private double _物品属性_追加中毒几率百分比;

		private double _物品属性_追加强化;

		private int _物品属性_武功防御力增加;

		private int _物品属性_武功防御力增加New;

		private int _物品属性_获得金钱增加;

		private int _物品属性_死亡损失经验减少;

		private int _物品属性_经验获得增加;

		private int _FLD_RESIDE2;

		public int _FLD_LEVEL;

		public bool 物品绑定
		{
			get
			{
				try
				{
					byte[] array;
					array = new byte[2];
					System.Buffer.BlockCopy(Byte_Item, 76, array, 0, 1);
					return Buffer.ToInt16(array, 0) != 0;
				}
				catch (Exception)
				{
					return false;
				}
			}
			set
			{
				_物品绑定 = value;
			}
		}

		public long Get物品全局ID => BitConverter.ToInt64(Byte_Item, 0);

		public long Get物品ID => Buffer.ToInt32(Byte_Item, 8);

		public int FLD_Intrgration
		{
			get
			{
				try
				{
					int num;
					num = 2;
					int result;
					result = 0;
					int num2;
					num2 = 2;
					while (true)
					{
						switch ((Get物品ID != 0L) ? 1 : 3)
						{
						case 3:
							goto end_IL_0001;
						case 1:
							result = World.Itme[(int)Get物品ID].FLD_INTEGRATION;
							num = 0;
							num2 = 0;
							break;
						case 0:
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
		}

		public int FLD_SERIES
		{
			get
			{
				try
				{
					int num;
					num = 2;
					int result;
					result = 0;
					int num2;
					num2 = 2;
					while (true)
					{
						switch ((Get物品ID != 0L) ? 1 : 3)
						{
						case 3:
							goto end_IL_0001;
						case 1:
							result = World.Itme[(int)Get物品ID].FLD_SERIES;
							num = 0;
							num2 = 0;
							break;
						case 0:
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
		}

		public int Get物品数量 => Buffer.ToInt32(Byte_Item, 12);

		public string 物品string
		{
			get
			{
				return 得到物品string();
			}
			set
			{
				_物品string = value;
			}
		}

		public int 物品位置
		{
			get
			{
				return _物品位置;
			}
			set
			{
				_物品位置 = value;
			}
		}

		public int 物品类型 => 得到物品类型();

		public int 物品单个重量 => 得到物品单个重量();

		public int 物品总重量 => 得到物品重量();

		public byte[] Byte_Item
		{
			get
			{
				return _Byte_Item;
			}
			set
			{
				锁定 = false;
				_Byte_Item = value;
			}
		}

		public byte[] 物品数量
		{
			get
			{
				return 得到物品数量();
			}
			set
			{
				设置物品数量(value);
			}
		}

		public byte[] 物品ID => 得到物品ID();

		public byte[] 物品全局ID => 得到全局ID();

		public byte[] 物品属性 => 得到物品属性();

		public Itimesx 属性1
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 20, array, 0, 4);
				属性1 = new Itimesx(array);
				return _属性1;
			}
			set
			{
				_属性1 = value;
			}
		}

		public Itimesx 属性2
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 24, array, 0, 4);
				属性2 = new Itimesx(array);
				return _属性2;
			}
			set
			{
				_属性2 = value;
			}
		}

		public Itimesx 属性3
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 28, array, 0, 4);
				属性3 = new Itimesx(array);
				return _属性3;
			}
			set
			{
				_属性3 = value;
			}
		}

		public Itimesx 属性4
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 32, array, 0, 4);
				属性4 = new Itimesx(array);
				return _属性4;
			}
			set
			{
				_属性4 = value;
			}
		}

		public int 物品防御力
		{
			get
			{
				return _物品防御力;
			}
			set
			{
				_物品防御力 = value;
			}
		}

		public int 物品对怪防御力
		{
			get
			{
				return _物品对怪防御力;
			}
			set
			{
				_物品对怪防御力 = value;
			}
		}

		public int 物品对怪攻击力
		{
			get
			{
				return _物品对怪攻击力;
			}
			set
			{
				_物品对怪攻击力 = value;
			}
		}

		public int 物品_中级附魂_追加_觉醒
		{
			get
			{
				return _物品_中级附魂_追加_觉醒;
			}
			set
			{
				_物品_中级附魂_追加_觉醒 = value;
			}
		}

		public int 物品攻击力
		{
			get
			{
				return _物品攻击力;
			}
			set
			{
				_物品攻击力 = value;
			}
		}

		public int 物品攻击力MAX
		{
			get
			{
				return _物品攻击力MAX;
			}
			set
			{
				_物品攻击力MAX = value;
			}
		}

		public int 物品属性_障力增加
		{
			get
			{
				return _物品属性_障力增加;
			}
			set
			{
				_物品属性_障力增加 = value;
			}
		}

		public int 物品属性强类型
		{
			get
			{
				return _物品属性强类型;
			}
			set
			{
				_物品属性强类型 = value;
			}
		}

		public int 物品属性强
		{
			get
			{
				return _物品属性强;
			}
			set
			{
				_物品属性强 = value;
			}
		}

		public int 物品属性阶段类型
		{
			get
			{
				return _物品属性阶段类型;
			}
			set
			{
				_物品属性阶段类型 = value;
			}
		}

		public int 物品属性阶段数
		{
			get
			{
				return _物品属性阶段数;
			}
			set
			{
				_物品属性阶段数 = value;
			}
		}

		public int 物品属性_攻击力增加
		{
			get
			{
				return _物品属性_攻击力增加;
			}
			set
			{
				_物品属性_攻击力增加 = value;
			}
		}

		public int 物品攻击力New
		{
			get
			{
				return _物品攻击力New;
			}
			set
			{
				_物品攻击力New = value;
			}
		}

		public int 物品攻击力MaxNew
		{
			get
			{
				return _物品攻击力MaxNew;
			}
			set
			{
				_物品攻击力MaxNew = value;
			}
		}

		public int 物品属性_防御力增加
		{
			get
			{
				return _物品属性_防御力增加;
			}
			set
			{
				_物品属性_防御力增加 = value;
			}
		}

		public int 物品防御力New
		{
			get
			{
				return _物品防御力New;
			}
			set
			{
				_物品防御力New = value;
			}
		}

		public int 物品属性_生命力增加
		{
			get
			{
				return _物品属性_生命力增加;
			}
			set
			{
				_物品属性_生命力增加 = value;
			}
		}

		public int 物品属性_障力恢复量增加
		{
			get
			{
				return _物品属性_障力恢复量增加;
			}
			set
			{
				_物品属性_障力恢复量增加 = value;
			}
		}

		public int 物品属性_内功力增加
		{
			get
			{
				return _物品属性_内功力增加;
			}
			set
			{
				_物品属性_内功力增加 = value;
			}
		}

		public int 物品属性_命中率增加
		{
			get
			{
				return _物品属性_命中率增加;
			}
			set
			{
				_物品属性_命中率增加 = value;
			}
		}

		public int 物品属性_回避率增加
		{
			get
			{
				return _物品属性_回避率增加;
			}
			set
			{
				_物品属性_回避率增加 = value;
			}
		}

		public int 物品属性_武功攻击力
		{
			get
			{
				return _物品属性_武功攻击力;
			}
			set
			{
				_物品属性_武功攻击力 = value;
			}
		}

		public int 物品属性_武功攻击力New
		{
			get
			{
				return _物品属性_武功攻击力New;
			}
			set
			{
				_物品属性_武功攻击力New = value;
			}
		}

		public double 物品属性_降低百分比攻击
		{
			get
			{
				return _物品属性_降低百分比攻击;
			}
			set
			{
				_物品属性_降低百分比攻击 = value;
			}
		}

		public double 物品属性_降低百分比防御
		{
			get
			{
				return _物品属性_降低百分比防御;
			}
			set
			{
				_物品属性_降低百分比防御 = value;
			}
		}

		public double 物品属性_增加百分比命中
		{
			get
			{
				return _物品属性_增加百分比命中;
			}
			set
			{
				_物品属性_增加百分比命中 = value;
			}
		}

		public double 物品属性_增加百分比回避
		{
			get
			{
				return _物品属性_增加百分比回避;
			}
			set
			{
				_物品属性_增加百分比回避 = value;
			}
		}

		public double 物品属性_初始化愤怒概率百分比
		{
			get
			{
				return _物品属性_初始化愤怒概率百分比;
			}
			set
			{
				_物品属性_初始化愤怒概率百分比 = value;
			}
		}

		public int 物品属性_愤怒值增加
		{
			get
			{
				return _物品属性_愤怒值增加;
			}
			set
			{
				_物品属性_愤怒值增加 = value;
			}
		}

		public int 物品属性_全部气功等级增加
		{
			get
			{
				return _物品属性_全部气功等级增加;
			}
			set
			{
				_物品属性_全部气功等级增加 = value;
			}
		}

		public int 物品属性_追加刀力劈华山
		{
			get
			{
				return _物品属性_追加刀力劈华山;
			}
			set
			{
				_物品属性_追加刀力劈华山 = value;
			}
		}

		public int 物品属性_追加刀摄魂一击
		{
			get
			{
				return _物品属性_追加刀摄魂一击;
			}
			set
			{
				_物品属性_追加刀摄魂一击 = value;
			}
		}

		public int 物品属性_追加刀连环飞舞
		{
			get
			{
				return _物品属性_追加刀连环飞舞;
			}
			set
			{
				_物品属性_追加刀连环飞舞 = value;
			}
		}

		public int 物品属性_追加升天三火龙之火
		{
			get
			{
				return _物品属性_追加升天三火龙之火;
			}
			set
			{
				_物品属性_追加升天三火龙之火 = value;
			}
		}

		public int 物品属性_追加刀狂风万破
		{
			get
			{
				return _物品属性_追加刀狂风万破;
			}
			set
			{
				_物品属性_追加刀狂风万破 = value;
			}
		}

		public int 物品属性_追加刀四两千斤
		{
			get
			{
				return _物品属性_追加刀四两千斤;
			}
			set
			{
				_物品属性_追加刀四两千斤 = value;
			}
		}

		public int 物品属性_追加刀霸气破甲
		{
			get
			{
				return _物品属性_追加刀霸气破甲;
			}
			set
			{
				_物品属性_追加刀霸气破甲 = value;
			}
		}

		public int 物品属性_追加刀真武绝击
		{
			get
			{
				return _物品属性_追加刀真武绝击;
			}
			set
			{
				_物品属性_追加刀真武绝击 = value;
			}
		}

		public int 物品属性_追加刀暗影绝杀
		{
			get
			{
				return _物品属性_追加刀暗影绝杀;
			}
			set
			{
				_物品属性_追加刀暗影绝杀 = value;
			}
		}

		public int 物品属性_追加刀稳如泰山
		{
			get
			{
				return _物品属性_追加刀稳如泰山;
			}
			set
			{
				_物品属性_追加刀稳如泰山 = value;
			}
		}

		public int 物品属性_追加刀流光乱舞
		{
			get
			{
				return _物品属性_追加刀流光乱舞;
			}
			set
			{
				_物品属性_追加刀流光乱舞 = value;
			}
		}

		public int 物品属性_追加刀梵音破镜
		{
			get
			{
				return _物品属性_追加刀梵音破镜;
			}
			set
			{
				_物品属性_追加刀梵音破镜 = value;
			}
		}

		public int 物品属性_追加剑长虹贯日
		{
			get
			{
				return _物品属性_追加剑长虹贯日;
			}
			set
			{
				_物品属性_追加剑长虹贯日 = value;
			}
		}

		public int 物品属性_追加剑百变神行
		{
			get
			{
				return _物品属性_追加剑百变神行;
			}
			set
			{
				_物品属性_追加剑百变神行 = value;
			}
		}

		public int 物品属性_追加剑连环飞舞
		{
			get
			{
				return _物品属性_追加剑连环飞舞;
			}
			set
			{
				_物品属性_追加剑连环飞舞 = value;
			}
		}

		public int 物品属性_追加剑破天一剑
		{
			get
			{
				return _物品属性_追加剑破天一剑;
			}
			set
			{
				_物品属性_追加剑破天一剑 = value;
			}
		}

		public int 物品属性_追加剑狂风万破
		{
			get
			{
				return _物品属性_追加剑狂风万破;
			}
			set
			{
				_物品属性_追加剑狂风万破 = value;
			}
		}

		public int 物品属性_追加升天一护身罡气
		{
			get
			{
				return _物品属性_追加升天一护身罡气;
			}
			set
			{
				_物品属性_追加升天一护身罡气 = value;
			}
		}

		public int 物品属性_追加剑移花接木
		{
			get
			{
				return _物品属性_追加剑移花接木;
			}
			set
			{
				_物品属性_追加剑移花接木 = value;
			}
		}

		public int 物品属性_追加剑回柳身法
		{
			get
			{
				return _物品属性_追加剑回柳身法;
			}
			set
			{
				_物品属性_追加剑回柳身法 = value;
			}
		}

		public int 物品属性_追加剑怒海狂澜
		{
			get
			{
				return _物品属性_追加剑怒海狂澜;
			}
			set
			{
				_物品属性_追加剑怒海狂澜 = value;
			}
		}

		public int 物品属性_追加剑冲冠一怒
		{
			get
			{
				return _物品属性_追加剑冲冠一怒;
			}
			set
			{
				_物品属性_追加剑冲冠一怒 = value;
			}
		}

		public int 物品属性_追加剑无坚不摧
		{
			get
			{
				return _物品属性_追加剑无坚不摧;
			}
			set
			{
				_物品属性_追加剑无坚不摧 = value;
			}
		}

		public int 物品属性_追加剑乘胜追击
		{
			get
			{
				return _物品属性_追加剑乘胜追击;
			}
			set
			{
				_物品属性_追加剑乘胜追击 = value;
			}
		}

		public int 物品属性_追加枪金钟罩气
		{
			get
			{
				return _物品属性_追加枪金钟罩气;
			}
			set
			{
				_物品属性_追加枪金钟罩气 = value;
			}
		}

		public int 物品属性_追加枪运气疗伤
		{
			get
			{
				return _物品属性_追加枪运气疗伤;
			}
			set
			{
				_物品属性_追加枪运气疗伤 = value;
			}
		}

		public int 物品属性_追加枪连环飞舞
		{
			get
			{
				return _物品属性_追加枪连环飞舞;
			}
			set
			{
				_物品属性_追加枪连环飞舞 = value;
			}
		}

		public int 物品属性_追加升天三怒意之火
		{
			get
			{
				return _物品属性_追加升天三怒意之火;
			}
			set
			{
				_物品属性_追加升天三怒意之火 = value;
			}
		}

		public int 物品属性_追加枪狂风万破
		{
			get
			{
				return _物品属性_追加枪狂风万破;
			}
			set
			{
				_物品属性_追加枪狂风万破 = value;
			}
		}

		public int 物品属性_追加枪横练太保
		{
			get
			{
				return _物品属性_追加枪横练太保;
			}
			set
			{
				_物品属性_追加枪横练太保 = value;
			}
		}

		public int 物品属性_追加枪乾坤挪移
		{
			get
			{
				return _物品属性_追加枪乾坤挪移;
			}
			set
			{
				_物品属性_追加枪乾坤挪移 = value;
			}
		}

		public int 物品属性_追加枪灵甲护身
		{
			get
			{
				return _物品属性_追加枪灵甲护身;
			}
			set
			{
				_物品属性_追加枪灵甲护身 = value;
			}
		}

		public int 物品属性_追加枪狂神降世
		{
			get
			{
				return _物品属性_追加枪狂神降世;
			}
			set
			{
				_物品属性_追加枪狂神降世 = value;
			}
		}

		public int 物品属性_追加枪转守为攻
		{
			get
			{
				return _物品属性_追加枪转守为攻;
			}
			set
			{
				_物品属性_追加枪转守为攻 = value;
			}
		}

		public int 物品属性_追加枪末日狂舞
		{
			get
			{
				return _物品属性_追加枪末日狂舞;
			}
			set
			{
				_物品属性_追加枪末日狂舞 = value;
			}
		}

		public int 物品属性_追加枪怒意之吼
		{
			get
			{
				return _物品属性_追加枪怒意之吼;
			}
			set
			{
				_物品属性_追加枪怒意之吼 = value;
			}
		}

		public int 物品属性_追加弓百步穿杨
		{
			get
			{
				return _物品属性_追加弓百步穿杨;
			}
			set
			{
				_物品属性_追加弓百步穿杨 = value;
			}
		}

		public int 物品属性_追加弓猎鹰之眼
		{
			get
			{
				return _物品属性_追加弓猎鹰之眼;
			}
			set
			{
				_物品属性_追加弓猎鹰之眼 = value;
			}
		}

		public int 物品属性_追加弓凝神聚气
		{
			get
			{
				return _物品属性_追加弓凝神聚气;
			}
			set
			{
				_物品属性_追加弓凝神聚气 = value;
			}
		}

		public int 物品属性_追加弓回流真气
		{
			get
			{
				return _物品属性_追加弓回流真气;
			}
			set
			{
				_物品属性_追加弓回流真气 = value;
			}
		}

		public int 物品属性_追加弓狂风万破
		{
			get
			{
				return _物品属性_追加弓狂风万破;
			}
			set
			{
				_物品属性_追加弓狂风万破 = value;
			}
		}

		public int 物品属性_追加弓正本培元
		{
			get
			{
				return _物品属性_追加弓正本培元;
			}
			set
			{
				_物品属性_追加弓正本培元 = value;
			}
		}

		public int 物品属性_追加弓心神凝聚
		{
			get
			{
				return _物品属性_追加弓心神凝聚;
			}
			set
			{
				_物品属性_追加弓心神凝聚 = value;
			}
		}

		public int 物品属性_追加弓流星三矢
		{
			get
			{
				return _物品属性_追加弓流星三矢;
			}
			set
			{
				_物品属性_追加弓流星三矢 = value;
			}
		}

		public int 物品属性_追加弓锐利之箭
		{
			get
			{
				return _物品属性_追加弓锐利之箭;
			}
			set
			{
				_物品属性_追加弓锐利之箭 = value;
			}
		}

		public int 物品属性_追加弓无明暗矢
		{
			get
			{
				return _物品属性_追加弓无明暗矢;
			}
			set
			{
				_物品属性_追加弓无明暗矢 = value;
			}
		}

		public int 物品属性_追加弓致命绝杀
		{
			get
			{
				return _物品属性_追加弓致命绝杀;
			}
			set
			{
				_物品属性_追加弓致命绝杀 = value;
			}
		}

		public int 物品属性_追加医运气行心
		{
			get
			{
				return _物品属性_追加医运气行心;
			}
			set
			{
				_物品属性_追加医运气行心 = value;
			}
		}

		public int 物品属性_追加医太极心法
		{
			get
			{
				return _物品属性_追加医太极心法;
			}
			set
			{
				_物品属性_追加医太极心法 = value;
			}
		}

		public int 物品属性_追加医体血倍增
		{
			get
			{
				return _物品属性_追加医体血倍增;
			}
			set
			{
				_物品属性_追加医体血倍增 = value;
			}
		}

		public int 物品属性_追加医洗髓易经
		{
			get
			{
				return _物品属性_追加医洗髓易经;
			}
			set
			{
				_物品属性_追加医洗髓易经 = value;
			}
		}

		public int 物品属性_追加医妙手回春
		{
			get
			{
				return _物品属性_追加医妙手回春;
			}
			set
			{
				_物品属性_追加医妙手回春 = value;
			}
		}

		public int 物品属性_追加医长功攻击
		{
			get
			{
				return _物品属性_追加医长功攻击;
			}
			set
			{
				_物品属性_追加医长功攻击 = value;
			}
		}

		public int 物品属性_追加医吸星大法
		{
			get
			{
				return _物品属性_追加医吸星大法;
			}
			set
			{
				_物品属性_追加医吸星大法 = value;
			}
		}

		public int 物品属性_追加医真武绝击
		{
			get
			{
				return _物品属性_追加医真武绝击;
			}
			set
			{
				_物品属性_追加医真武绝击 = value;
			}
		}

		public int 物品属性_追加升天一护身气甲
		{
			get
			{
				return _物品属性_追加升天一护身气甲;
			}
			set
			{
				_物品属性_追加升天一护身气甲 = value;
			}
		}

		public int 物品属性_追加医九天真气
		{
			get
			{
				return _物品属性_追加医九天真气;
			}
			set
			{
				_物品属性_追加医九天真气 = value;
			}
		}

		public int 物品属性_追加医狂意护体
		{
			get
			{
				return _物品属性_追加医狂意护体;
			}
			set
			{
				_物品属性_追加医狂意护体 = value;
			}
		}

		public int 物品属性_追加医无中生有
		{
			get
			{
				return _物品属性_追加医无中生有;
			}
			set
			{
				_物品属性_追加医无中生有 = value;
			}
		}

		public int 物品属性_追加刺荆轲之怒
		{
			get
			{
				return _物品属性_追加刺荆轲之怒;
			}
			set
			{
				_物品属性_追加刺荆轲之怒 = value;
			}
		}

		public int 物品属性_追加刺三花聚顶
		{
			get
			{
				return _物品属性_追加刺三花聚顶;
			}
			set
			{
				_物品属性_追加刺三花聚顶 = value;
			}
		}

		public int 物品属性_追加刺连环飞舞
		{
			get
			{
				return _物品属性_追加刺连环飞舞;
			}
			set
			{
				_物品属性_追加刺连环飞舞 = value;
			}
		}

		public int 物品属性_追加刺一招残杀
		{
			get
			{
				return _物品属性_追加刺一招残杀;
			}
			set
			{
				_物品属性_追加刺一招残杀 = value;
			}
		}

		public int 物品属性_追加刺心神凝聚
		{
			get
			{
				return _物品属性_追加刺心神凝聚;
			}
			set
			{
				_物品属性_追加刺心神凝聚 = value;
			}
		}

		public int 物品属性_追加刺致手绝命
		{
			get
			{
				return _物品属性_追加刺致手绝命;
			}
			set
			{
				_物品属性_追加刺致手绝命 = value;
			}
		}

		public int 物品属性_追加刺先发制人
		{
			get
			{
				return _物品属性_追加刺先发制人;
			}
			set
			{
				_物品属性_追加刺先发制人 = value;
			}
		}

		public int 物品属性_追加刺千株万手
		{
			get
			{
				return _物品属性_追加刺千株万手;
			}
			set
			{
				_物品属性_追加刺千株万手 = value;
			}
		}

		public int 物品属性_追加刺连消带打
		{
			get
			{
				return _物品属性_追加刺连消带打;
			}
			set
			{
				_物品属性_追加刺连消带打 = value;
			}
		}

		public int 物品属性_追加刺剑刃乱舞
		{
			get
			{
				return _物品属性_追加刺剑刃乱舞;
			}
			set
			{
				_物品属性_追加刺剑刃乱舞 = value;
			}
		}

		public int 物品属性_追加刺以怒还怒
		{
			get
			{
				return _物品属性_追加刺以怒还怒;
			}
			set
			{
				_物品属性_追加刺以怒还怒 = value;
			}
		}

		public int 物品属性_追加琴战马奔腾
		{
			get
			{
				return _物品属性_追加琴战马奔腾;
			}
			set
			{
				_物品属性_追加琴战马奔腾 = value;
			}
		}

		public int 物品属性_追加琴秋江夜泊
		{
			get
			{
				return _物品属性_追加琴秋江夜泊;
			}
			set
			{
				_物品属性_追加琴秋江夜泊 = value;
			}
		}

		public int 物品属性_追加琴清心普善
		{
			get
			{
				return _物品属性_追加琴清心普善;
			}
			set
			{
				_物品属性_追加琴清心普善 = value;
			}
		}

		public int 物品属性_追加琴阳关三叠
		{
			get
			{
				return _物品属性_追加琴阳关三叠;
			}
			set
			{
				_物品属性_追加琴阳关三叠 = value;
			}
		}

		public int 物品属性_追加琴汉宫秋月
		{
			get
			{
				return _物品属性_追加琴汉宫秋月;
			}
			set
			{
				_物品属性_追加琴汉宫秋月 = value;
			}
		}

		public int 物品属性_追加琴高山流水
		{
			get
			{
				return _物品属性_追加琴高山流水;
			}
			set
			{
				_物品属性_追加琴高山流水 = value;
			}
		}

		public int 物品属性_追加琴岳阳三醉
		{
			get
			{
				return _物品属性_追加琴岳阳三醉;
			}
			set
			{
				_物品属性_追加琴岳阳三醉 = value;
			}
		}

		public int 物品属性_追加琴梅花三弄
		{
			get
			{
				return _物品属性_追加琴梅花三弄;
			}
			set
			{
				_物品属性_追加琴梅花三弄 = value;
			}
		}

		public int 物品属性_追加琴鸾凤和鸣
		{
			get
			{
				return _物品属性_追加琴鸾凤和鸣;
			}
			set
			{
				_物品属性_追加琴鸾凤和鸣 = value;
			}
		}

		public int 物品属性_追加琴阳明春晓
		{
			get
			{
				return _物品属性_追加琴阳明春晓;
			}
			set
			{
				_物品属性_追加琴阳明春晓 = value;
			}
		}

		public int 物品属性_追加琴潇湘雨夜
		{
			get
			{
				return _物品属性_追加琴潇湘雨夜;
			}
			set
			{
				_物品属性_追加琴潇湘雨夜 = value;
			}
		}

		public int 物品属性_追加韩力劈华山
		{
			get
			{
				return _物品属性_追加韩力劈华山;
			}
			set
			{
				_物品属性_追加韩力劈华山 = value;
			}
		}

		public int 物品属性_追加韩摄魂一击
		{
			get
			{
				return _物品属性_追加韩摄魂一击;
			}
			set
			{
				_物品属性_追加韩摄魂一击 = value;
			}
		}

		public int 物品属性_追加韩天魔狂血
		{
			get
			{
				return _物品属性_追加韩天魔狂血;
			}
			set
			{
				_物品属性_追加韩天魔狂血 = value;
			}
		}

		public int 物品属性_追加韩百变神行
		{
			get
			{
				return _物品属性_追加韩百变神行;
			}
			set
			{
				_物品属性_追加韩百变神行 = value;
			}
		}

		public int 物品属性_追加韩狂风万破
		{
			get
			{
				return _物品属性_追加韩狂风万破;
			}
			set
			{
				_物品属性_追加韩狂风万破 = value;
			}
		}

		public int 物品属性_追加韩追骨吸元
		{
			get
			{
				return _物品属性_追加韩追骨吸元;
			}
			set
			{
				_物品属性_追加韩追骨吸元 = value;
			}
		}

		public int 物品属性_追加韩霸气破甲
		{
			get
			{
				return _物品属性_追加韩霸气破甲;
			}
			set
			{
				_物品属性_追加韩霸气破甲 = value;
			}
		}

		public int 物品属性_追加韩真武绝击
		{
			get
			{
				return _物品属性_追加韩真武绝击;
			}
			set
			{
				_物品属性_追加韩真武绝击 = value;
			}
		}

		public int 物品属性_追加韩暗影绝杀
		{
			get
			{
				return _物品属性_追加韩暗影绝杀;
			}
			set
			{
				_物品属性_追加韩暗影绝杀 = value;
			}
		}

		public int 物品属性_追加韩火龙问鼎
		{
			get
			{
				return _物品属性_追加韩火龙问鼎;
			}
			set
			{
				_物品属性_追加韩火龙问鼎 = value;
			}
		}

		public int 物品属性_追加韩流光乱舞
		{
			get
			{
				return _物品属性_追加韩流光乱舞;
			}
			set
			{
				_物品属性_追加韩流光乱舞 = value;
			}
		}

		public int 物品属性_追加谭长虹贯日
		{
			get
			{
				return _物品属性_追加谭长虹贯日;
			}
			set
			{
				_物品属性_追加谭长虹贯日 = value;
			}
		}

		public int 物品属性_追加谭百变神行
		{
			get
			{
				return _物品属性_追加谭百变神行;
			}
			set
			{
				_物品属性_追加谭百变神行 = value;
			}
		}

		public int 物品属性_追加谭新_连环飞舞
		{
			get
			{
				return _物品属性_追加谭新_连环飞舞;
			}
			set
			{
				_物品属性_追加谭新_连环飞舞 = value;
			}
		}

		public int 物品属性_追加谭招式新法
		{
			get
			{
				return _物品属性_追加谭招式新法;
			}
			set
			{
				_物品属性_追加谭招式新法 = value;
			}
		}

		public int 物品属性_追加谭狂风万破
		{
			get
			{
				return _物品属性_追加谭狂风万破;
			}
			set
			{
				_物品属性_追加谭狂风万破 = value;
			}
		}

		public int 物品属性_追加谭护身罡气
		{
			get
			{
				return _物品属性_追加谭护身罡气;
			}
			set
			{
				_物品属性_追加谭护身罡气 = value;
			}
		}

		public int 物品属性_追加谭移花接木
		{
			get
			{
				return _物品属性_追加谭移花接木;
			}
			set
			{
				_物品属性_追加谭移花接木 = value;
			}
		}

		public int 物品属性_追加谭纵横无双
		{
			get
			{
				return _物品属性_追加谭纵横无双;
			}
			set
			{
				_物品属性_追加谭纵横无双 = value;
			}
		}

		public int 物品属性_追加谭回柳身法
		{
			get
			{
				return _物品属性_追加谭回柳身法;
			}
			set
			{
				_物品属性_追加谭回柳身法 = value;
			}
		}

		public int 物品属性_追加谭怒海狂澜
		{
			get
			{
				return _物品属性_追加谭怒海狂澜;
			}
			set
			{
				_物品属性_追加谭怒海狂澜 = value;
			}
		}

		public int 物品属性_追加谭冲冠一怒
		{
			get
			{
				return _物品属性_追加谭冲冠一怒;
			}
			set
			{
				_物品属性_追加谭冲冠一怒 = value;
			}
		}

		public int 物品属性_追加升天一遁出逆境
		{
			get
			{
				return _物品属性_追加升天一遁出逆境;
			}
			set
			{
				_物品属性_追加升天一遁出逆境 = value;
			}
		}

		public int 物品属性_追加升天二穷途末路
		{
			get
			{
				return _物品属性_追加升天二穷途末路;
			}
			set
			{
				_物品属性_追加升天二穷途末路 = value;
			}
		}

		public int 物品属性_追加升天四红月狂风
		{
			get
			{
				return _物品属性_追加升天四红月狂风;
			}
			set
			{
				_物品属性_追加升天四红月狂风 = value;
			}
		}

		public int 物品属性_追加升天四毒蛇出洞
		{
			get
			{
				return _物品属性_追加升天四毒蛇出洞;
			}
			set
			{
				_物品属性_追加升天四毒蛇出洞 = value;
			}
		}

		public int 物品属性_追加升天四满月狂风
		{
			get
			{
				return _物品属性_追加升天四满月狂风;
			}
			set
			{
				_物品属性_追加升天四满月狂风 = value;
			}
		}

		public int 物品属性_追加升天四烈日炎炎
		{
			get
			{
				return _物品属性_追加升天四烈日炎炎;
			}
			set
			{
				_物品属性_追加升天四烈日炎炎 = value;
			}
		}

		public int 物品属性_追加升天四长虹贯天
		{
			get
			{
				return _物品属性_追加升天四长虹贯天;
			}
			set
			{
				_物品属性_追加升天四长虹贯天 = value;
			}
		}

		public int 物品属性_追加升天四哀鸿遍野
		{
			get
			{
				return _物品属性_追加升天四哀鸿遍野;
			}
			set
			{
				_物品属性_追加升天四哀鸿遍野 = value;
			}
		}

		public int 物品属性_追加升天夺命连环
		{
			get
			{
				return _物品属性_追加升天夺命连环;
			}
			set
			{
				_物品属性_追加升天夺命连环 = value;
			}
		}

		public int 物品属性_追加升天电光石火
		{
			get
			{
				return _物品属性_追加升天电光石火;
			}
			set
			{
				_物品属性_追加升天电光石火 = value;
			}
		}

		public int 物品属性_追加升天精益求精
		{
			get
			{
				return _物品属性_追加升天精益求精;
			}
			set
			{
				_物品属性_追加升天精益求精 = value;
			}
		}

		public int 物品属性_追加升天二天地同寿
		{
			get
			{
				return _物品属性_追加升天二天地同寿;
			}
			set
			{
				_物品属性_追加升天二天地同寿 = value;
			}
		}

		public int 物品属性_追加升天三火凤临朝
		{
			get
			{
				return _物品属性_追加升天三火凤临朝;
			}
			set
			{
				_物品属性_追加升天三火凤临朝 = value;
			}
		}

		public int 物品属性_追加升天一破甲刺魂
		{
			get
			{
				return _物品属性_追加升天一破甲刺魂;
			}
			set
			{
				_物品属性_追加升天一破甲刺魂 = value;
			}
		}

		public int 物品属性_追加升天二以退为进
		{
			get
			{
				return _物品属性_追加升天二以退为进;
			}
			set
			{
				_物品属性_追加升天二以退为进 = value;
			}
		}

		public int 物品属性_追加升天一绝影射魂
		{
			get
			{
				return _物品属性_追加升天一绝影射魂;
			}
			set
			{
				_物品属性_追加升天一绝影射魂 = value;
			}
		}

		public int 物品属性_追加升天二千钧压驼
		{
			get
			{
				return _物品属性_追加升天二千钧压驼;
			}
			set
			{
				_物品属性_追加升天二千钧压驼 = value;
			}
		}

		public int 物品属性_追加升天二万物回春
		{
			get
			{
				return _物品属性_追加升天二万物回春;
			}
			set
			{
				_物品属性_追加升天二万物回春 = value;
			}
		}

		public int 物品属性_追加升天三天外三矢
		{
			get
			{
				return _物品属性_追加升天三天外三矢;
			}
			set
			{
				_物品属性_追加升天三天外三矢 = value;
			}
		}

		public int 物品属性_追加升天三明镜止水
		{
			get
			{
				return _物品属性_追加升天三明镜止水;
			}
			set
			{
				_物品属性_追加升天三明镜止水 = value;
			}
		}

		public int 物品属性_追加升天四望梅添花
		{
			get
			{
				return _物品属性_追加升天四望梅添花;
			}
			set
			{
				_物品属性_追加升天四望梅添花 = value;
			}
		}

		public int 物品属性_追加升天一夜魔缠身
		{
			get
			{
				return _物品属性_追加升天一夜魔缠身;
			}
			set
			{
				_物品属性_追加升天一夜魔缠身 = value;
			}
		}

		public int 物品属性_追加升天二顺水推舟
		{
			get
			{
				return _物品属性_追加升天二顺水推舟;
			}
			set
			{
				_物品属性_追加升天二顺水推舟 = value;
			}
		}

		public int 物品属性_追加升天三无情打击
		{
			get
			{
				return _物品属性_追加升天三无情打击;
			}
			set
			{
				_物品属性_追加升天三无情打击 = value;
			}
		}

		public int 物品属性_追加升天三以柔克刚
		{
			get
			{
				return _物品属性_追加升天三以柔克刚;
			}
			set
			{
				_物品属性_追加升天三以柔克刚 = value;
			}
		}

		public int 物品属性_追加升天三内息行心
		{
			get
			{
				return _物品属性_追加升天三内息行心;
			}
			set
			{
				_物品属性_追加升天三内息行心 = value;
			}
		}

		public int 物品属性_追加升天二天魔护体
		{
			get
			{
				return _物品属性_追加升天二天魔护体;
			}
			set
			{
				_物品属性_追加升天二天魔护体 = value;
			}
		}

		public int 物品属性_追加升天一行风弄舞
		{
			get
			{
				return _物品属性_追加升天一行风弄舞;
			}
			set
			{
				_物品属性_追加升天一行风弄舞 = value;
			}
		}

		public int 物品属性_追加升天四悬丝诊脉
		{
			get
			{
				return _物品属性_追加升天四悬丝诊脉;
			}
			set
			{
				_物品属性_追加升天四悬丝诊脉 = value;
			}
		}

		public int 物品属性_追加升天三子夜秋歌
		{
			get
			{
				return _物品属性_追加升天三子夜秋歌;
			}
			set
			{
				_物品属性_追加升天三子夜秋歌 = value;
			}
		}

		public int 物品属性_追加升天二三潭映月
		{
			get
			{
				return _物品属性_追加升天二三潭映月;
			}
			set
			{
				_物品属性_追加升天二三潭映月 = value;
			}
		}

		public int 物品属性_追加升天一力劈华山
		{
			get
			{
				return _物品属性_追加升天一力劈华山;
			}
			set
			{
				_物品属性_追加升天一力劈华山 = value;
			}
		}

		public int 物品属性_追加升天一长虹贯日
		{
			get
			{
				return _物品属性_追加升天一长虹贯日;
			}
			set
			{
				_物品属性_追加升天一长虹贯日 = value;
			}
		}

		public int 物品属性_追加升天一金钟罡气
		{
			get
			{
				return _物品属性_追加升天一金钟罡气;
			}
			set
			{
				_物品属性_追加升天一金钟罡气 = value;
			}
		}

		public int 物品属性_追加升天一运气行心
		{
			get
			{
				return _物品属性_追加升天一运气行心;
			}
			set
			{
				_物品属性_追加升天一运气行心 = value;
			}
		}

		public int 物品属性_追加升天一正本培源
		{
			get
			{
				return _物品属性_追加升天一正本培源;
			}
			set
			{
				_物品属性_追加升天一正本培源 = value;
			}
		}

		public int 物品属性_追加升天一运气疗伤
		{
			get
			{
				return _物品属性_追加升天一运气疗伤;
			}
			set
			{
				_物品属性_追加升天一运气疗伤 = value;
			}
		}

		public int 物品属性_追加升天一百变神行
		{
			get
			{
				return _物品属性_追加升天一百变神行;
			}
			set
			{
				_物品属性_追加升天一百变神行 = value;
			}
		}

		public int 物品属性_追加升天一狂风天意
		{
			get
			{
				return _物品属性_追加升天一狂风天意;
			}
			set
			{
				_物品属性_追加升天一狂风天意 = value;
			}
		}

		public int 物品属性_追加升天一飞花点翠
		{
			get
			{
				return _物品属性_追加升天一飞花点翠;
			}
			set
			{
				_物品属性_追加升天一飞花点翠 = value;
			}
		}

		public int 物品属性_升级成功率
		{
			get
			{
				return _物品属性_升级成功率;
			}
			set
			{
				_物品属性_升级成功率 = value;
			}
		}

		public int 物品属性_追加伤害值
		{
			get
			{
				return _物品属性_追加伤害值;
			}
			set
			{
				_物品属性_追加伤害值 = value;
			}
		}

		public int 物品属性_降低伤害值
		{
			get
			{
				return _物品属性_降低伤害值;
			}
			set
			{
				_物品属性_降低伤害值 = value;
			}
		}

		public double 物品属性_追加中毒几率百分比
		{
			get
			{
				return _物品属性_追加中毒几率百分比;
			}
			set
			{
				_物品属性_追加中毒几率百分比 = value;
			}
		}

		public double 物品属性_追加强化
		{
			get
			{
				return _物品属性_追加强化;
			}
			set
			{
				_物品属性_追加强化 = value;
			}
		}

		public int 物品属性_武功防御力增加
		{
			get
			{
				return _物品属性_武功防御力增加;
			}
			set
			{
				_物品属性_武功防御力增加 = value;
			}
		}

		public int 物品属性_武功防御力增加New
		{
			get
			{
				return _物品属性_武功防御力增加New;
			}
			set
			{
				_物品属性_武功防御力增加New = value;
			}
		}

		public int 物品属性_获得金钱增加
		{
			get
			{
				return _物品属性_获得金钱增加;
			}
			set
			{
				_物品属性_获得金钱增加 = value;
			}
		}

		public int 物品属性_死亡损失经验减少
		{
			get
			{
				return _物品属性_死亡损失经验减少;
			}
			set
			{
				_物品属性_死亡损失经验减少 = value;
			}
		}

		public int 物品属性_经验获得增加
		{
			get
			{
				return _物品属性_经验获得增加;
			}
			set
			{
				_物品属性_经验获得增加 = value;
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

		public int FLD_RESIDE2
		{
			get
			{
				return _FLD_RESIDE2;
			}
			set
			{
				_FLD_RESIDE2 = value;
			}
		}

		public int FLD_MAGIC0
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 16, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 16, 2);
			}
		}

		public int FLD_强化类型
		{
			get
			{
				int fLD_MAGIC;
				fLD_MAGIC = FLD_MAGIC0;
				if (fLD_MAGIC <= 0)
				{
					return 0;
				}
				string text;
				text = fLD_MAGIC.ToString();
				return int.Parse(text.Substring(text.Length - 8, 1));
			}
		}

		public int FLD_强化数量
		{
			get
			{
				int fLD_MAGIC;
				fLD_MAGIC = FLD_MAGIC0;
				if (fLD_MAGIC <= 0)
				{
					return 0;
				}
				string text;
				text = fLD_MAGIC.ToString();
				return int.Parse(text.Substring(text.Length - 2, 2));
			}
		}

		public int FLD_属性类型
		{
			get
			{
				int fLD_MAGIC;
				fLD_MAGIC = FLD_MAGIC0;
				if (fLD_MAGIC > 0 && fLD_MAGIC > 1000000000)
				{
					string text;
					text = fLD_MAGIC.ToString();
					return int.Parse(text.Substring(text.Length - 4, 1));
				}
				return 0;
			}
		}

		public int FLD_属性数量
		{
			get
			{
				int fLD_MAGIC;
				fLD_MAGIC = FLD_MAGIC0;
				if (fLD_MAGIC > 0 && fLD_MAGIC > 1000000000)
				{
					string text;
					text = fLD_MAGIC.ToString();
					return int.Parse(text.Substring(text.Length - 3, 1));
				}
				return 0;
			}
		}

		public int FLD_MAGIC1
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 20, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 20, 2);
			}
		}

		public int FLD_MAGIC2
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 24, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 24, 2);
			}
		}

		public int FLD_MAGIC3
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 28, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 28, 2);
			}
		}

		public int FLD_MAGIC4
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 32, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 32, 2);
			}
		}

		public int FLD_FJ_MAGIC0
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(Byte_Item, 36, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 36, 2);
			}
		}

		public int FLD_FJ_MAGIC1
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(Byte_Item, 38, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 38, 2);
			}
		}

		public int FLD_FJ_中级附魂
		{
			get
			{
				try
				{
					byte[] array;
					array = new byte[2];
					System.Buffer.BlockCopy(Byte_Item, 40, array, 0, 2);
					return Buffer.ToInt16(array, 0);
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "FLD_FJ_中级附魂   Get出错：   [" + 得到物品string() + "]" + ex);
					return 0;
				}
			}
			set
			{
				try
				{
					int num2;
					num2 = 4;
					int num3;
					num3 = 4;
					while (true)
					{
						switch ((value <= 0) ? 1 : 6)
						{
						case 0:
							return;
						case 1:
							if (value != 0)
							{
								break;
							}
							num2 = 2;
							num3 = 2;
							goto case 2;
						case 2:
							System.Buffer.BlockCopy(Buffer.GetBytes(0), 0, Byte_Item, 38, 2);
							num2 = 5;
							num3 = 5;
							break;
						case 6:
							System.Buffer.BlockCopy(Buffer.GetBytes(1), 0, Byte_Item, 38, 2);
							num2 = 3;
							num3 = 3;
							break;
						default:
							continue;
						case 3:
						case 5:
							break;
						}
						break;
					}
					System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 40, 2);
					num2 = 0;
					num3 = 0;
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "FLD_FJ_中级附魂   Set出错：   [" + 得到物品string() + "]" + ex);
				}
			}
		}

		public int FLD_FJ_MAGIC2
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(Byte_Item, 42, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 42, 2);
			}
		}

		public int FLD_FJ_MAGIC3
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(Byte_Item, 44, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 44, 2);
			}
		}

		public int FLD_FJ_MAGIC4
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(Byte_Item, 46, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 46, 2);
			}
		}

		public int FLD_FJ_MAGIC5
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(Byte_Item, 48, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 48, 2);
			}
		}

		public int FLD_JSSJ
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 56, array, 0, 4);
				new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(BitConverter.ToInt32(array, 0));
				return BitConverter.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(BitConverter.GetBytes(value), 0, Byte_Item, 56, 4);
			}
		}

		public int FLD_KSSJ
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 52, array, 0, 4);
				return BitConverter.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(BitConverter.GetBytes(value), 0, Byte_Item, 52, 4);
			}
		}

		public int FLD_FJ_觉醒
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 62, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 62, 4);
			}
		}

		public int FLD_FJ_NJ
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(Byte_Item, 60, array, 0, 2);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 60, 2);
			}
		}

		public int FLD_FJ_进化
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 68, array, 0, 2);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 68, 2);
			}
		}

		public int FLD_FJ_四神之力
		{
			get
			{
				byte[] array;
				array = new byte[2];
				System.Buffer.BlockCopy(Byte_Item, 71, array, 0, 1);
				return Buffer.ToInt16(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 71, 1);
			}
		}

		public byte[] GetByte()
		{
			发包类 发包类;
			发包类 = new 发包类();
			发包类.Write(Get物品全局ID);
			if (物品绑定)
			{
				发包类.Write(Get物品ID + 20000);
			}
			else
			{
				发包类.Write(Get物品ID);
			}
			发包类.Write4(Get物品数量);
			发包类.Write4(FLD_MAGIC0);
			发包类.Write4(FLD_MAGIC1);
			发包类.Write4(FLD_MAGIC2);
			发包类.Write4(FLD_MAGIC3);
			发包类.Write4(FLD_MAGIC4);
			发包类.Write2(FLD_FJ_MAGIC0);
			发包类.Write2(FLD_FJ_MAGIC1);
			发包类.Write2(FLD_FJ_中级附魂);
			发包类.Write2(FLD_FJ_MAGIC2);
			发包类.Write2(FLD_FJ_MAGIC3);
			发包类.Write2(FLD_FJ_MAGIC4);
			发包类.Write2(FLD_FJ_MAGIC5);
			发包类.Write2(0);
			发包类.Write4(FLD_KSSJ);
			发包类.Write4(FLD_JSSJ);
			发包类.Write2(FLD_FJ_NJ);
			发包类.Write4(FLD_FJ_觉醒 + 物品_中级附魂_追加_觉醒);
			发包类.Write2(0);
			发包类.Write2(FLD_FJ_进化);
			发包类.Write2(0);
			发包类.Write4(FLD_FJ_四神之力);
			发包类.Write4(0);
			发包类.Write4(0);
			发包类.Write4(0);
			发包类.Write4(0);
			return 发包类.ToArray3();
		}

		public 物品类()
		{
		}

		public 物品类(byte[] Byte_Item_)
		{
			Byte_Item = Byte_Item_;
		}

		public 物品类(byte[] Byte_Item_, int 位置)
		{
			Byte_Item = Byte_Item_;
			物品位置 = 位置;
		}

		public void Dispose()
		{
		}

		public string 得到物品string()
		{
			try
			{
				return Converter.ToString(Byte_Item);
			}
			catch
			{
				return string.Empty;
			}
		}

		public int GetGender()
		{
			ItmeClass gender;
			if (World.Itme.TryGetValue(BitConverter.ToInt32(this.物品ID, 0), out gender))
			{
				if (gender.FLD_SEX != 0)
				{
					return gender.FLD_SEX;
				}
				else
				{
					return 0;
				}
			}
			return 0;
		}

		public int 得到物品单个重量()
		{
			try
			{
				int num;
				num = 1;
				ItmeClass value;
				value = null;
				int result;
				result = 0;
				while (true)
				{
					int num3;
					switch (World.Itme.TryGetValue(Buffer.ToInt32(物品ID, 0), out value) ? 4 : 0)
					{
					case 0:
						num = 2;
						goto case 2;
					case 2:
						num3 = 0;
						goto IL_0067;
					case 4:
						num3 = value.FLD_WEIGHT;
						goto IL_0067;
					default:
						continue;
					case 3:
						break;
						IL_0067:
						result = num3;
						num = 3;
						break;
					}
					break;
				}
				return result;
			}
			catch
			{
				return 0;
			}
		}

		public int 得到物品重量()
		{
			try
			{
				int num;
				num = 1;
				ItmeClass value;
				value = null;
				int result;
				result = 0;
				int num2;
				num2 = 1;
				while (true)
				{
					int num3;
					switch (World.Itme.TryGetValue(Buffer.ToInt32(物品ID, 0), out value) ? 4 : 0)
					{
					case 0:
						num = 2;
						num2 = 2;
						goto case 2;
					case 2:
						num3 = 0;
						goto IL_0074;
					case 4:
						num3 = value.FLD_WEIGHT * Buffer.ToInt32(物品数量, 0);
						goto IL_0074;
					default:
						continue;
					case 3:
						break;
						IL_0074:
						result = num3;
						num = 3;
						num2 = 3;
						break;
					}
					break;
				}
				return result;
			}
			catch
			{
				return 0;
			}
		}

		public byte[] 得到物品属性()
		{
			byte[] array;
			array = new byte[56];
			System.Buffer.BlockCopy(Byte_Item, 16, array, 0, 56);
			return array;
		}

		public byte[] 得到全局ID()
		{
			byte[] array;
			array = new byte[8];
			System.Buffer.BlockCopy(Byte_Item, 0, array, 0, 8);
			return array;
		}

		public byte[] 得到物品ID()
		{
			byte[] array;
			array = new byte[4];
			System.Buffer.BlockCopy(Byte_Item, 8, array, 0, 4);
			return array;
		}

		public byte[] 得到物品数量()
		{
			byte[] array;
			array = new byte[4];
			System.Buffer.BlockCopy(Byte_Item, 12, array, 0, 4);
			return array;
		}

		public void 设置物品数量(byte[] 数量)
		{
			System.Buffer.BlockCopy(数量, 0, Byte_Item, 12, 4);
		}

		public int 得到物品类型()
		{
			int key;
			key = Buffer.ToInt32(得到物品ID(), 0);
			return World.Itme[key].FLD_SIDE;
		}

		public int 得到物品位置类型()
		{
			byte[] byte_;
			byte_ = 得到物品ID();
			ItmeClass value;
			if (!World.Itme.TryGetValue(Buffer.ToInt32(byte_, 0), out value))
			{
				return 0;
			}
			return value.FLD_RESIDE2;
		}

		public string 得到物品名称()
		{
			ItmeClass value;
			if (!World.Itme.TryGetValue(Buffer.ToInt32(物品ID, 0), out value))
			{
				return string.Empty;
			}
			return value.ItmeNAME;
		}

		private void 清空物品属性方法()
		{
			物品攻击力 = 0;
			物品攻击力New = 0;
			物品攻击力MAX = 0;
			物品攻击力MaxNew = 0;
			物品属性_攻击力增加 = 0;
			物品属性_障力增加 = 0;
			物品防御力 = 0;
			物品属性_防御力增加 = 0;
			物品防御力New = 0;
			物品属性_生命力增加 = 0;
			物品属性_障力恢复量增加 = 0;
			物品属性_内功力增加 = 0;
			物品属性_命中率增加 = 0;
			物品属性_回避率增加 = 0;
			物品属性_武功攻击力 = 0;
			物品属性_武功攻击力New = 0;
			物品属性_降低百分比防御 = 0.0;
			物品属性_降低百分比攻击 = 0.0;
			物品属性_增加百分比命中 = 0.0;
			物品属性_增加百分比回避 = 0.0;
			物品属性_初始化愤怒概率百分比 = 0.0;
			物品属性_愤怒值增加 = 0;
			物品属性_追加中毒几率百分比 = 0.0;
			物品属性_降低伤害值 = 0;
			物品属性_全部气功等级增加 = 0;
			物品属性_升级成功率 = 0;
			物品属性_追加伤害值 = 0;
			物品属性_武功防御力增加 = 0;
			物品属性_武功防御力增加New = 0;
			物品属性_获得金钱增加 = 0;
			物品属性_死亡损失经验减少 = 0;
			物品属性_经验获得增加 = 0;
			物品_中级附魂_追加_觉醒 = 0;
			FLD_RESIDE2 = 0;
			FLD_LEVEL = 0;
			物品属性_追加医长功攻击 = 0;
			物品属性_追加医运气行心 = 0;
			物品属性_追加医洗髓易经 = 0;
			物品属性_追加医吸星大法 = 0;
			物品属性_追加升天一护身气甲 = 0;
			物品属性_追加医体血倍增 = 0;
			物品属性_追加医太极心法 = 0;
			物品属性_追加医真武绝击 = 0;
			物品属性_追加医妙手回春 = 0;
			物品属性_追加医九天真气 = 0;
			物品属性_追加医狂意护体 = 0;
			物品属性_追加医无中生有 = 0;
			物品属性_追加琴战马奔腾 = 0;
			物品属性_追加琴岳阳三醉 = 0;
			物品属性_追加琴阳明春晓 = 0;
			物品属性_追加琴阳关三叠 = 0;
			物品属性_追加琴秋江夜泊 = 0;
			物品属性_追加琴清心普善 = 0;
			物品属性_追加琴梅花三弄 = 0;
			物品属性_追加琴鸾凤和鸣 = 0;
			物品属性_追加琴汉宫秋月 = 0;
			物品属性_追加琴高山流水 = 0;
			物品属性_追加琴潇湘雨夜 = 0;
			物品属性_追加枪转守为攻 = 0;
			物品属性_追加枪运气疗伤 = 0;
			物品属性_追加枪乾坤挪移 = 0;
			物品属性_追加枪灵甲护身 = 0;
			物品属性_追加枪连环飞舞 = 0;
			物品属性_追加枪狂神降世 = 0;
			物品属性_追加枪狂风万破 = 0;
			物品属性_追加枪金钟罩气 = 0;
			物品属性_追加枪横练太保 = 0;
			物品属性_追加升天三怒意之火 = 0;
			物品属性_追加枪末日狂舞 = 0;
			物品属性_追加枪怒意之吼 = 0;
			物品属性_追加剑长虹贯日 = 0;
			物品属性_追加剑移花接木 = 0;
			物品属性_追加剑怒海狂澜 = 0;
			物品属性_追加剑连环飞舞 = 0;
			物品属性_追加剑狂风万破 = 0;
			物品属性_追加剑回柳身法 = 0;
			物品属性_追加升天一护身罡气 = 0;
			物品属性_追加剑冲冠一怒 = 0;
			物品属性_追加剑破天一剑 = 0;
			物品属性_追加剑百变神行 = 0;
			物品属性_追加剑无坚不摧 = 0;
			物品属性_追加剑乘胜追击 = 0;
			物品属性_追加弓正本培元 = 0;
			物品属性_追加弓心神凝聚 = 0;
			物品属性_追加弓无明暗矢 = 0;
			物品属性_追加弓锐利之箭 = 0;
			物品属性_追加弓凝神聚气 = 0;
			物品属性_追加弓流星三矢 = 0;
			物品属性_追加弓猎鹰之眼 = 0;
			物品属性_追加弓狂风万破 = 0;
			物品属性_追加弓回流真气 = 0;
			物品属性_追加弓百步穿杨 = 0;
			物品属性_追加弓致命绝杀 = 0;
			物品属性_追加刀真武绝击 = 0;
			物品属性_追加刀稳如泰山 = 0;
			物品属性_追加刀四两千斤 = 0;
			物品属性_追加刀摄魂一击 = 0;
			物品属性_追加刀连环飞舞 = 0;
			物品属性_追加刀力劈华山 = 0;
			物品属性_追加刀狂风万破 = 0;
			物品属性_追加升天三火龙之火 = 0;
			物品属性_追加刀霸气破甲 = 0;
			物品属性_追加刀暗影绝杀 = 0;
			物品属性_追加刀流光乱舞 = 0;
			物品属性_追加刀梵音破镜 = 0;
			物品属性_追加刺以怒还怒 = 0;
			物品属性_追加刺致手绝命 = 0;
			物品属性_追加刺心神凝聚 = 0;
			物品属性_追加刺先发制人 = 0;
			物品属性_追加刺三花聚顶 = 0;
			物品属性_追加刺千株万手 = 0;
			物品属性_追加刺连消带打 = 0;
			物品属性_追加刺连环飞舞 = 0;
			物品属性_追加刺荆轲之怒 = 0;
			物品属性_追加刺剑刃乱舞 = 0;
			物品属性_追加刺一招残杀 = 0;
			物品属性_追加韩暗影绝杀 = 0;
			物品属性_追加韩霸气破甲 = 0;
			物品属性_追加韩百变神行 = 0;
			物品属性_追加韩火龙问鼎 = 0;
			物品属性_追加韩狂风万破 = 0;
			物品属性_追加韩力劈华山 = 0;
			物品属性_追加韩流光乱舞 = 0;
			物品属性_追加韩摄魂一击 = 0;
			物品属性_追加韩天魔狂血 = 0;
			物品属性_追加韩真武绝击 = 0;
			物品属性_追加韩追骨吸元 = 0;
			物品属性_追加谭百变神行 = 0;
			物品属性_追加谭冲冠一怒 = 0;
			物品属性_追加谭护身罡气 = 0;
			物品属性_追加谭回柳身法 = 0;
			物品属性_追加谭狂风万破 = 0;
			物品属性_追加谭怒海狂澜 = 0;
			物品属性_追加谭新_连环飞舞 = 0;
			物品属性_追加谭移花接木 = 0;
			物品属性_追加谭长虹贯日 = 0;
			物品属性_追加谭招式新法 = 0;
			物品属性_追加谭纵横无双 = 0;
			物品属性_追加升天夺命连环 = 0;
			物品属性_追加升天电光石火 = 0;
			物品属性_追加升天精益求精 = 0;
			物品属性_追加升天四长虹贯天 = 0;
			物品属性_追加升天四悬丝诊脉 = 0;
			物品属性_追加升天四望梅添花 = 0;
			物品属性_追加升天四哀鸿遍野 = 0;
			物品属性_追加升天四毒蛇出洞 = 0;
			物品属性_追加升天四红月狂风 = 0;
			物品属性_追加升天四烈日炎炎 = 0;
			物品属性_追加升天四满月狂风 = 0;
			物品属性_追加升天三天外三矢 = 0;
			物品属性_追加升天三以柔克刚 = 0;
			物品属性_追加升天三子夜秋歌 = 0;
			物品属性_追加升天三火凤临朝 = 0;
			物品属性_追加升天三明镜止水 = 0;
			物品属性_追加升天三内息行心 = 0;
			物品属性_追加升天三无情打击 = 0;
			物品属性_追加升天二天魔护体 = 0;
			物品属性_追加升天二天地同寿 = 0;
			物品属性_追加升天二顺水推舟 = 0;
			物品属性_追加升天二以退为进 = 0;
			物品属性_追加升天二千钧压驼 = 0;
			物品属性_追加升天二穷途末路 = 0;
			物品属性_追加升天二三潭映月 = 0;
			物品属性_追加升天二万物回春 = 0;
			物品属性_追加升天一夜魔缠身 = 0;
			物品属性_追加升天一正本培源 = 0;
			物品属性_追加升天一长虹贯日 = 0;
			物品属性_追加升天一运气疗伤 = 0;
			物品属性_追加升天一运气行心 = 0;
			物品属性_追加升天一力劈华山 = 0;
			物品属性_追加升天一狂风天意 = 0;
			物品属性_追加升天一金钟罡气 = 0;
			物品属性_追加升天一飞花点翠 = 0;
			物品属性_追加升天一百变神行 = 0;
			物品属性_追加升天一遁出逆境 = 0;
			物品属性_追加升天一行风弄舞 = 0;
			物品属性_追加升天一绝影射魂 = 0;
			物品属性_追加升天一破甲刺魂 = 0;
			物品属性_追加强化 = 0.0;
			物品对怪防御力 = 0;
			物品对怪攻击力 = 0;
		}

		public void 得到物品属性方法()
		{
			try
			{
				int num2;
				num2 = 0;
				清空物品属性方法();
				if (BitConverter.ToInt32(物品ID, 0) != 0)
				{
					得到物品基本攻击力();
					byte[] array;
					array = new byte[4];
					System.Buffer.BlockCopy(Byte_Item, 16, array, 0, 4);
					得到强化(BitConverter.ToInt32(array, 0).ToString());
					for (num2 = 0; num2 < 4; num2++)
					{
						byte[] array2;
						array2 = new byte[4];
						System.Buffer.BlockCopy(Byte_Item, 20 + num2 * 4, array2, 0, 4);
						得到基本属性(BitConverter.ToInt32(array2, 0).ToString());
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到物品属性方法 出错：" + ex);
			}
		}

		private void 得到强化(string 强化数)
		{
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				string text;
				text = null;
				if (强化数.Length != 9)
				{
					return;
				}
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 20, array, 0, 4);
				text = BitConverter.ToInt32(array, 0).ToString();
				num4 = 0;
				if (text != "0")
				{
					num4 = int.Parse(text.Substring(text.Length - 2, 2));
				}
				物品属性强类型 = int.Parse(强化数.Substring(强化数.Length - 9, 2));
				物品属性强 = int.Parse(强化数.Substring(强化数.Length - 2, 2));
				ItmeClass value;
				if (物品属性强类型 != 19 || FLD_RESIDE2 != 16 || !World.Itme.TryGetValue(BitConverter.ToInt32(物品ID, 0), out value))
				{
					return;
				}
				num2 = 0;
				num3 = 0;
				if (物品属性强 >= 0 && 物品属性强 <= 99)
				{
					switch (num4)
					{
					default:
						if (物品属性强 % 2 == 0)
						{
							num3 = (int)((double)物品属性强 * 0.5) + 4;
							num2 = (int)((double)物品属性强 * 0.5) + 4;
						}
						else
						{
							num2 = (int)((double)物品属性强 * 0.5) + 8;
							num3 = (int)((double)物品属性强 * 0.5) + 8;
						}
						break;
					case 1:
						if (物品属性强 % 2 == 0)
						{
							num2 = (int)((double)物品属性强 * 0.6) + 5;
							num3 = 物品属性强 * 2 + 16;
						}
						else
						{
							num2 = (int)((double)物品属性强 * 0.6) + 6;
							num3 = 物品属性强 * 2 + 18;
						}
						break;
					case 2:
						if (物品属性强 % 2 == 0)
						{
							num2 = (int)((double)物品属性强 * 0.7) + 8;
							num3 = 物品属性强 * 4 + 32;
						}
						else
						{
							num2 = (int)((double)物品属性强 * 0.7) + 9;
							num3 = 物品属性强 * 4 + 32 + 4;
						}
						break;
					case 3:
						if (物品属性强 % 2 == 0)
						{
							num2 = 物品属性强 + 8;
							num3 = 物品属性强 * 8 + 64;
						}
						else
						{
							num2 = 物品属性强 + 9;
							num3 = 物品属性强 * 8 + 64 + 8;
						}
						break;
					}
				}
				物品攻击力 += num2;
				物品攻击力MAX += num2;
				物品防御力 += num2;
				物品对怪攻击力 += num3;
				物品对怪防御力 += num3;
				if (物品属性强 >= 2)
				{
					if (物品属性强 % 2 == 0)
					{
						物品属性_生命力增加 += 物品属性强 * 10 - ((物品属性强 - 1) * 5 - 5);
					}
					else
					{
						物品属性_生命力增加 += 物品属性强 * 10 - (物品属性强 - 1) * 5;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到强化 出错：" + ex);
			}
		}

		public void 得到物品属性方法(int 追加强化, int 触发属性提升)
		{
			int num;
			num = 5;
			try
			{
				int num2;
				num2 = 0;
				清空物品属性方法();
				if (Buffer.ToInt32(物品ID, 0) != 0)
				{
					得到物品基本攻击力();
					物品属性_追加强化 = 追加强化;
					byte[] array;
					array = new byte[4];
					System.Buffer.BlockCopy(Byte_Item, 16, array, 0, 4);
					得到强化(Buffer.ToInt32(array, 0).ToString(), 触发属性提升);
					for (num2 = 0; num2 < 4; num2++)
					{
						byte[] array2;
						array2 = new byte[4];
						System.Buffer.BlockCopy(Byte_Item, 20 + num2 * 4, array2, 0, 4);
						得到基本属性(Buffer.ToInt32(array2, 0).ToString());
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到物品属性方法   出错：" + ex);
			}
		}

		public void 得到物品基本攻击力()
		{
			int num;
			num = 4;
			try
			{
				ItmeClass itmeClass;
				itmeClass = null;
				if (Buffer.ToInt32(物品ID, 0) == 0)
				{
					return;
				}
				itmeClass = World.Itme[Buffer.ToInt32(物品ID, 0)];
				FLD_RESIDE2 = itmeClass.FLD_RESIDE2;
				FLD_LEVEL = itmeClass.FLD_LEVEL;
				if (FLD_RESIDE2 == 4)
				{
					if (FLD_FJ_进化 == 0)
					{
						物品攻击力 = itmeClass.FLD_AT;
						物品攻击力MAX = itmeClass.FLD_AT_Max;
						物品攻击力New = itmeClass.FLD_AT;
						物品攻击力MaxNew = itmeClass.FLD_AT_Max;
						物品防御力 = itmeClass.FLD_DF;
						物品防御力New = itmeClass.FLD_DF;
					}
					else if (FLD_FJ_进化 == 1)
					{
						物品攻击力 = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.05);
						物品攻击力MAX = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.05);
						物品攻击力New = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.05);
						物品攻击力MaxNew = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.05);
						物品防御力 = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.1);
						物品防御力New = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.1);
					}
					else if (FLD_FJ_进化 == 2)
					{
						物品攻击力 = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.08);
						物品攻击力MAX = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.08);
						物品攻击力New = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.08);
						物品攻击力MaxNew = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.08);
						物品防御力 = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.153);
						物品防御力New = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.153);
					}
				}
				else if (FLD_RESIDE2 != 13 && FLD_RESIDE2 != 12 && FLD_RESIDE2 != 15 && FLD_RESIDE2 != 16 && FLD_RESIDE2 != 8 && FLD_RESIDE2 != 9 && FLD_RESIDE2 != 10 && FLD_RESIDE2 != 14)
				{
					物品属性_障力增加 = itmeClass.FLD_LEVEL;
					if (FLD_FJ_进化 == 0)
					{
						物品攻击力 = itmeClass.FLD_AT;
						物品攻击力MAX = itmeClass.FLD_AT_Max;
						物品攻击力New = itmeClass.FLD_AT;
						物品攻击力MaxNew = itmeClass.FLD_AT_Max;
						物品防御力 = itmeClass.FLD_DF;
						物品防御力New = itmeClass.FLD_DF;
					}
					else if (FLD_FJ_进化 == 1)
					{
						物品攻击力 = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.05);
						物品攻击力MAX = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.05);
						物品攻击力New = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.05);
						物品攻击力MaxNew = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.05);
						物品防御力 = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.1);
						物品防御力New = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.1);
					}
					else if (FLD_FJ_进化 == 2)
					{
						物品攻击力 = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.08);
						物品攻击力MAX = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.08);
						物品攻击力New = (int)((double)itmeClass.FLD_AT + (double)itmeClass.FLD_AT * 0.08);
						物品攻击力MaxNew = (int)((double)itmeClass.FLD_AT_Max + (double)itmeClass.FLD_AT_Max * 0.08);
						物品防御力 = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.153);
						物品防御力New = (int)((double)itmeClass.FLD_DF + (double)itmeClass.FLD_DF * 0.153);
					}
				}
				else
				{
					物品攻击力 = itmeClass.FLD_AT;
					物品攻击力MAX = itmeClass.FLD_AT_Max;
					物品攻击力New = itmeClass.FLD_AT;
					物品攻击力MaxNew = itmeClass.FLD_AT_Max;
					物品防御力 = itmeClass.FLD_DF;
					物品防御力New = itmeClass.FLD_DF;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到物品基本攻击力   出错：" + ex);
			}
		}

		private void 得到基本属性(string ysqh)
		{
			try
			{
				int num7;
				num7 = 0;
				uint num8;
				num8 = 0u;
				string text;
				text = null;
				int num9;
				num9 = 0;
				string text2;
				text2 = null;
				int num10;
				num10 = 0;
				int num11;
				num11 = 0;
				int num12;
				num12 = 0;
				int num13;
				num13 = 0;
				int length;
				length = ysqh.Length;
				num7 = 36;
				int num14;
				num14 = 36;
				bool flag;
				flag = true;
				while (true)
				{
					IL_1039f:
					if (length == 8)
					{
						text2 = ysqh.Substring(0, 1);
						num7 = 282;
						num14 = 282;
						goto IL_1037b;
					}
					num7 = 162;
					num14 = 162;
					goto IL_10389;
					IL_006c:
					if (length == 9)
					{
						text2 = ysqh.Substring(0, 2);
						num7 = 492;
						num14 = 492;
						goto IL_1037b;
					}
					num7 = 1175;
					num14 = 1175;
					break;
					IL_1037b:
					while (true)
					{
						//IL_1037b:
						num7 = 799;
						num14 = 799;
						bool flag47;
						flag47 = true;
						while (true)
						{
							IL_00c2:
							if (World.是否支持扩展物品属性位数 != 0)
							{
								num7 = 1578;
								num14 = 1578;
								goto IL_1032a;
							}
							num7 = 1511;
							num14 = 1511;
							goto IL_011f;
							IL_00f3:
							num7 = 1618;
							num14 = 1618;
							goto IL_015b;
							IL_015b:
							int num2;
							num2 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
							goto IL_01a0;
							IL_011f:
							num7 = 1189;
							num14 = 1189;
							goto IL_012f;
							IL_012f:
							if (Buffer.IsEquals(text2, "8"))
							{
								num7 = 17;
								num14 = 17;
								goto IL_0174;
							}
							num7 = 1318;
							num14 = 1318;
							goto IL_0187;
							IL_0174:
							num7 = 608;
							num14 = 608;
							goto IL_1030e;
							IL_1030e:
							num2 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
							goto IL_01a0;
							IL_0187:
							num2 = int.Parse(ysqh.Substring(ysqh.Length - 3, 3));
							goto IL_01a0;
							IL_01a0:
							num9 = num2;
							num11 = int.Parse(text2);
							num7 = 1344;
							num14 = 1344;
							while (true)
							{
								switch (num11)
								{
								case 3:
									物品属性_生命力增加 += num9;
									num7 = 324;
									num14 = 324;
									goto IL_ceda;
								case 4:
									物品属性_内功力增加 += num9;
									num7 = 1410;
									num14 = 1410;
									goto IL_ceda;
								case 5:
									物品属性_命中率增加 += num9;
									num7 = 696;
									num14 = 696;
									goto IL_ceda;
								case 6:
									物品属性_回避率增加 += num9;
									num7 = 934;
									num14 = 934;
									goto IL_ceda;
								case 9:
									物品属性_升级成功率 += num9;
									num7 = 1724;
									num14 = 1724;
									goto IL_ceda;
								case 10:
									物品属性_追加伤害值 += num9;
									num7 = 1636;
									num14 = 1636;
									goto IL_ceda;
								case 12:
									物品属性_获得金钱增加 += num9;
									num7 = 875;
									num14 = 875;
									goto IL_ceda;
								case 13:
									物品属性_死亡损失经验减少 += num9;
									num7 = 391;
									num14 = 391;
									goto IL_ceda;
								case 15:
									物品属性_经验获得增加 += num9;
									num7 = 778;
									num14 = 778;
									goto IL_ceda;
								case 7:
									break;
								case 2:
									goto IL_0381;
								case 1:
									goto IL_03b4;
								default:
									goto IL_03f7;
								case 8:
									goto IL_040a;
								case 11:
									goto IL_0420;
								case 14:
									goto IL_ceda;
								}
								物品属性_武功攻击力 += num9;
								num7 = 759;
								num14 = 759;
								goto IL_0470;
								IL_0420:
								物品属性_武功防御力增加 += num9;
								num7 = 783;
								num14 = 783;
								goto IL_6855;
								IL_040a:
								text = ysqh.Substring(3, 3);
								num7 = 31;
								num14 = 31;
								goto IL_3f08;
								IL_03f7:
								num7 = 262;
								num14 = 262;
								goto IL_3e4f;
								IL_03b4:
								物品属性_攻击力增加 += num9;
								物品攻击力 += num9;
								物品攻击力MAX += num9;
								num7 = 394;
								num14 = 394;
								goto IL_3dac;
								IL_0381:
								物品属性_防御力增加 += num9;
								物品防御力 += num9;
								num7 = 1020;
								num14 = 1020;
								goto IL_3e62;
								IL_42ab:
								num7 = 1440;
								num14 = 1440;
								goto IL_42fc;
								IL_0470:
								switch (num9)
								{
								case 40:
									num9 += World.wg40;
									num7 = 1441;
									break;
								case 39:
									num9 += World.wg39;
									num7 = 16;
									break;
								case 38:
									num9 += World.wg38;
									num7 = 1596;
									break;
								case 37:
									num9 += World.wg37;
									num7 = 1428;
									break;
								case 36:
									num9 += World.wg36;
									num7 = 1432;
									break;
								case 35:
									num9 += World.wg35;
									num7 = 989;
									break;
								case 34:
									num9 += World.wg34;
									num7 = 1332;
									break;
								case 33:
									num9 += World.wg33;
									num7 = 754;
									break;
								case 32:
									num9 += World.wg32;
									num7 = 679;
									break;
								case 31:
									num9 += World.wg31;
									num7 = 1405;
									break;
								case 30:
									num9 += World.wg30;
									num7 = 1376;
									break;
								case 29:
									num9 += World.wg29;
									num7 = 517;
									break;
								case 28:
									num9 += World.wg28;
									num7 = 1652;
									break;
								case 27:
									num9 += World.wg27;
									num7 = 338;
									break;
								case 26:
									num9 += World.wg26;
									num7 = 1687;
									break;
								case 25:
									num9 += World.wg25;
									num7 = 57;
									break;
								default:
									num7 = 205;
									break;
								}
								goto IL_0607;
								IL_0607:
								switch (num7)
								{
								case 9:
									return;
								case 38:
									return;
								case 40:
									return;
								case 69:
									return;
								case 111:
									return;
								case 121:
									return;
								case 130:
									return;
								case 175:
									return;
								case 182:
									return;
								case 199:
									return;
								case 237:
									return;
								case 272:
									return;
								case 299:
									return;
								case 309:
									return;
								case 321:
									return;
								case 326:
									return;
								case 343:
									return;
								case 360:
									return;
								case 361:
									return;
								case 415:
									return;
								case 425:
									return;
								case 440:
									return;
								case 444:
									return;
								case 476:
									return;
								case 491:
									return;
								case 494:
									return;
								case 505:
									return;
								case 506:
									return;
								case 581:
									return;
								case 584:
									return;
								case 598:
									return;
								case 613:
									return;
								case 638:
									return;
								case 654:
									return;
								case 662:
									return;
								case 737:
									return;
								case 774:
									return;
								case 780:
									return;
								case 806:
									return;
								case 825:
									return;
								case 826:
									return;
								case 887:
									return;
								case 926:
									return;
								case 931:
									return;
								case 935:
									return;
								case 955:
									return;
								case 958:
									return;
								case 966:
									return;
								case 986:
									return;
								case 996:
									return;
								case 1018:
									return;
								case 1043:
									return;
								case 1056:
									return;
								case 1057:
									return;
								case 1059:
									return;
								case 1084:
									return;
								case 1162:
									return;
								case 1165:
									return;
								case 1205:
									return;
								case 1212:
									return;
								case 1251:
									return;
								case 1252:
									return;
								case 1263:
									return;
								case 1268:
									return;
								case 1288:
									return;
								case 1299:
									return;
								case 1314:
									return;
								case 1351:
									return;
								case 1417:
									return;
								case 1490:
									return;
								case 1554:
									return;
								case 1571:
									return;
								case 1584:
									return;
								case 1591:
									return;
								case 1595:
									return;
								case 1627:
									return;
								case 1653:
									return;
								case 1665:
									return;
								case 1670:
									return;
								case 1688:
									return;
								case 1748:
									return;
								case 485:
									break;
								case 799:
									goto IL_00c2;
								case 976:
									goto IL_00f3;
								case 1239:
									goto IL_0103;
								case 1511:
									goto IL_011f;
								case 1189:
									goto IL_012f;
								case 1618:
									goto IL_015b;
								case 17:
									goto IL_0174;
								case 1318:
									goto IL_0187;
								case 1502:
									goto IL_0443;
								case 759:
									goto IL_0470;
								default:
									length = ysqh.Length;
									num7 = 36;
									num14 = 36;
									goto IL_1039f;
								case 176:
									num7 = 252;
									num14 = 252;
									goto case 55;
								case 205:
									num7 = 1474;
									num14 = 1474;
									goto case 16;
								case 833:
									num7 = 446;
									num14 = 446;
									goto case 446;
								case 55:
								case 252:
								case 356:
								case 770:
								case 796:
								case 994:
								case 1031:
									物品攻击力New += num9;
									物品攻击力MaxNew += num9;
									num7 = 1050;
									num14 = 1050;
									goto IL_ceda;
								case 446:
								case 525:
								case 548:
								case 821:
								case 848:
								case 972:
								case 1509:
									物品防御力New += num9;
									num7 = 227;
									num14 = 227;
									goto IL_ceda;
								case 16:
								case 57:
								case 338:
								case 517:
								case 679:
								case 754:
								case 989:
								case 1332:
								case 1376:
								case 1405:
								case 1428:
								case 1432:
								case 1441:
								case 1474:
								case 1596:
								case 1652:
								case 1687:
									物品属性_武功攻击力New += num9;
									num7 = 1736;
									num14 = 1736;
									goto IL_ceda;
								case 394:
									goto IL_3dac;
								case 262:
									goto IL_3e4f;
								case 1020:
									goto IL_3e62;
								case 31:
									goto IL_3f08;
								case 382:
									goto IL_3f28;
								case 813:
									goto IL_3f3b;
								case 1467:
									goto IL_3f4b;
								case 487:
									goto IL_3f6b;
								case 1475:
									goto IL_3f8e;
								case 1296:
									goto IL_3fa5;
								case 1313:
									goto IL_3fd6;
								case 1112:
									goto IL_3ffd;
								case 193:
									goto IL_400d;
								case 594:
									goto IL_4041;
								case 194:
									goto IL_4064;
								case 137:
									goto IL_4074;
								case 387:
									goto IL_40a8;
								case 312:
									goto IL_40cf;
								case 1646:
									goto IL_40df;
								case 962:
									goto IL_4113;
								case 1025:
									goto IL_4136;
								case 173:
									goto IL_4146;
								case 1522:
									goto IL_417a;
								case 389:
									goto IL_41a8;
								case 1435:
									goto IL_41b8;
								case 44:
									goto IL_41ec;
								case 363:
									goto IL_41f9;
								case 822:
									goto IL_4209;
								case 1014:
									goto IL_423d;
								case 586:
									goto IL_4260;
								case 119:
									goto IL_426a;
								case 406:
									goto IL_42ab;
								case 133:
									goto IL_42bb;
								case 607:
									goto IL_42cb;
								case 1440:
									goto IL_42fc;
								case 1144:
									goto IL_4333;
								case 279:
									goto IL_4346;
								case 311:
									goto IL_4379;
								case 625:
									goto IL_439d;
								case 1640:
									goto IL_43d4;
								case 216:
									goto IL_4404;
								case 191:
									goto IL_4417;
								case 243:
									goto IL_4441;
								case 1759:
									goto IL_444e;
								case 1443:
									goto IL_4482;
								case 728:
									goto IL_44a9;
								case 792:
									goto IL_44b9;
								case 416:
									goto IL_44f4;
								case 557:
									goto IL_4517;
								case 423:
									goto IL_452a;
								case 504:
									goto IL_4554;
								case 743:
									goto IL_457b;
								case 1368:
									goto IL_459f;
								case 1633:
									goto IL_45d6;
								case 1564:
									goto IL_45f6;
								case 62:
									goto IL_4609;
								case 1361:
									goto IL_4640;
								case 1632:
									goto IL_4674;
								case 970:
									goto IL_4687;
								case 1187:
									goto IL_4697;
								case 463:
									goto IL_46d8;
								case 1565:
									goto IL_470c;
								case 717:
									goto IL_471c;
								case 1208:
									goto IL_475d;
								case 637:
									goto IL_476d;
								case 1101:
									goto IL_4780;
								case 108:
									goto IL_47b7;
								case 1556:
									goto IL_47ca;
								case 1234:
									goto IL_47dd;
								case 301:
									goto IL_481e;
								case 876:
									goto IL_4855;
								case 767:
									goto IL_4865;
								case 1723:
									goto IL_48a6;
								case 177:
									goto IL_48dd;
								case 740:
									goto IL_48f0;
								case 331:
									goto IL_491a;
								case 1620:
									goto IL_492d;
								case 431:
									goto IL_4964;
								case 1308:
									goto IL_4998;
								case 490:
									goto IL_49ab;
								case 1456:
									goto IL_49bb;
								case 239:
									goto IL_49ef;
								case 1243:
									goto IL_4a02;
								case 929:
									goto IL_4a12;
								case 1574:
									goto IL_4a53;
								case 540:
									goto IL_4a8a;
								case 104:
									goto IL_4a94;
								case 924:
									goto IL_4ad5;
								case 1612:
									goto IL_4b0c;
								case 1294:
									goto IL_4b1f;
								case 899:
									goto IL_4b56;
								case 1244:
									goto IL_4b79;
								case 1347:
									goto IL_4ba0;
								case 1414:
									goto IL_4be1;
								case 502:
									goto IL_4bf4;
								case 562:
									goto IL_4c04;
								case 1216:
									goto IL_4c3f;
								case 745:
									goto IL_4c76;
								case 545:
									goto IL_4c89;
								case 732:
									goto IL_4cc0;
								case 266:
									goto IL_4cd3;
								case 307:
									goto IL_4cf6;
								case 1105:
									goto IL_4d2a;
								case 1420:
									goto IL_4d3d;
								case 1491:
									goto IL_4d4d;
								case 1501:
									goto IL_4d8e;
								case 685:
									goto IL_4db5;
								case 1349:
									goto IL_4dc5;
								case 1254:
									goto IL_4dfc;
								case 1661:
									goto IL_4e6f;
								case 295:
									goto IL_4e82;
								case 694:
									goto IL_4e95;
								case 1138:
									goto IL_4eb9;
								case 1374:
									goto IL_4ee3;
								case 902:
									goto IL_4f03;
								case 896:
									goto IL_4f16;
								case 626:
									goto IL_4f40;
								case 853:
									goto IL_4f67;
								case 1749:
									goto IL_4fa2;
								case 123:
									goto IL_4fc5;
								case 113:
									goto IL_4fcf;
								case 1666:
									goto IL_5010;
								case 132:
									goto IL_5023;
								case 720:
									goto IL_5033;
								case 1573:
									goto IL_5097;
								case 725:
									goto IL_50aa;
								case 1027:
									goto IL_50b5;
								case 1683:
									goto IL_50e9;
								case 308:
									goto IL_513c;
								case 1551:
									goto IL_516f;
								case 2:
									goto IL_519d;
								case 35:
									goto IL_51d1;
								case 329:
									goto IL_51e1;
								case 1102:
									goto IL_5215;
								case 1277:
									goto IL_5228;
								case 1667:
									goto IL_5238;
								case 225:
									goto IL_5266;
								case 94:
									goto IL_5287;
								case 1527:
									goto IL_5297;
								case 15:
									goto IL_52d8;
								case 891:
									goto IL_530c;
								case 373:
									goto IL_531c;
								case 233:
									goto IL_535d;
								case 165:
									goto IL_5370;
								case 591:
									goto IL_5383;
								case 1395:
									goto IL_5396;
								case 362:
									goto IL_53cd;
								case 1424:
									goto IL_53da;
								case 226:
									goto IL_541b;
								case 352:
									goto IL_5442;
								case 963:
									goto IL_5452;
								case 1155:
									goto IL_5493;
								case 1200:
									goto IL_54b6;
								case 1365:
									goto IL_54c9;
								case 190:
									goto IL_5500;
								case 699:
									goto IL_5537;
								case 1628:
									goto IL_5565;
								case 56:
									goto IL_5599;
								case 342:
									goto IL_55c0;
								case 1447:
									goto IL_55d0;
								case 1005:
									goto IL_5611;
								case 1755:
									goto IL_5634;
								case 1412:
									goto IL_5644;
								case 1558:
									goto IL_5685;
								case 1378:
									goto IL_56bc;
								case 1067:
									goto IL_56c9;
								case 65:
									goto IL_56dc;
								case 1689:
									goto IL_570f;
								case 231:
									goto IL_5722;
								case 1481:
									goto IL_5763;
								case 1542:
									goto IL_576e;
								case 1123:
									goto IL_577e;
								case 636:
									goto IL_57bf;
								case 1367:
									goto IL_57e9;
								case 1196:
									goto IL_57fc;
								case 4:
									goto IL_580f;
								case 477:
									goto IL_5843;
								case 1516:
									goto IL_5856;
								case 619:
									goto IL_588a;
								case 1444:
									goto IL_58b4;
								case 1211:
									goto IL_58c4;
								case 1489:
									goto IL_58f8;
								case 357:
									goto IL_5913;
								case 800:
									goto IL_5923;
								case 1085:
									goto IL_595e;
								case 103:
									goto IL_5971;
								case 675:
									goto IL_5981;
								case 1427:
									goto IL_59c2;
								case 1111:
									goto IL_59ef;
								case 1305:
									goto IL_5a02;
								case 1375:
									goto IL_5a25;
								case 1631:
									goto IL_5a4c;
								case 376:
									goto IL_5a5f;
								case 1310:
									goto IL_5aa0;
								case 1504:
									goto IL_5ac4;
								case 550:
									goto IL_5ad4;
								case 1071:
									goto IL_5b05;
								case 499:
									goto IL_5b2f;
								case 22:
									goto IL_5b42;
								case 508:
									goto IL_5b52;
								case 325:
									goto IL_5b76;
								case 1567:
									goto IL_5bad;
								case 52:
									goto IL_5bc7;
								case 1634:
									goto IL_5bda;
								case 1304:
									goto IL_5c0b;
								case 1585:
									goto IL_5c38;
								case 1431:
									goto IL_5c6c;
								case 1747:
									goto IL_5c8f;
								case 1391:
									goto IL_5c9f;
								case 92:
									goto IL_5ce0;
								case 1022:
									goto IL_5d14;
								case 1357:
									goto IL_5d24;
								case 942:
									goto IL_5d65;
								case 519:
									goto IL_5d78;
								case 330:
									goto IL_5d8b;
								case 965:
									goto IL_5dae;
								case 1225:
									goto IL_5de5;
								case 742:
									goto IL_5df2;
								case 1470:
									goto IL_5e26;
								case 776:
									goto IL_5e4d;
								case 422:
									goto IL_5e5d;
								case 511:
									goto IL_5e8b;
								case 95:
									goto IL_5ede;
								case 1390:
									goto IL_5eee;
								case 1321:
									goto IL_5f1f;
								case 59:
								case 146:
								case 256:
								case 433:
								case 716:
								case 730:
								case 739:
								case 857:
								case 971:
								case 974:
								case 1054:
								case 1256:
								case 1461:
								case 1469:
								case 1547:
								case 1601:
									goto IL_5f46;
								case 781:
									goto IL_5f59;
								case 664:
									goto IL_5f84;
								case 840:
									goto IL_5fa8;
								case 777:
									goto IL_5fcb;
								case 886:
									goto IL_5feb;
								case 1257:
									goto IL_5ffe;
								case 535:
									goto IL_602b;
								case 1172:
									goto IL_604f;
								case 895:
									goto IL_6062;
								case 383:
									goto IL_6082;
								case 748:
									goto IL_6095;
								case 658:
									goto IL_60a8;
								case 933:
									goto IL_60cf;
								case 847:
									goto IL_6106;
								case 1119:
									goto IL_613c;
								case 1738:
									goto IL_6170;
								case 932:
									goto IL_619d;
								case 998:
									goto IL_61ad;
								case 1752:
									goto IL_61d8;
								case 96:
									goto IL_6206;
								case 551:
									goto IL_6216;
								case 97:
									goto IL_624a;
								case 1539:
									goto IL_625d;
								case 753:
									goto IL_626d;
								case 409:
									goto IL_62a1;
								case 465:
									goto IL_62ae;
								case 1537:
									goto IL_62be;
								case 169:
									goto IL_62f2;
								case 663:
									goto IL_6305;
								case 1180:
									goto IL_6315;
								case 849:
									goto IL_6349;
								case 1664:
									goto IL_6376;
								case 512:
									goto IL_6389;
								case 1264:
									goto IL_63cc;
								case 949:
									goto IL_63f6;
								case 1520:
									goto IL_6409;
								case 569:
									goto IL_641c;
								case 367:
									goto IL_6446;
								case 866:
									goto IL_646d;
								case 928:
									goto IL_649a;
								case 1603:
									goto IL_64bd;
								case 1760:
									goto IL_64d0;
								case 488:
									goto IL_6504;
								case 1161:
									goto IL_653b;
								case 86:
									goto IL_6545;
								case 80:
									goto IL_6576;
								case 437:
									goto IL_6589;
								case 977:
									goto IL_659c;
								case 751:
									goto IL_65c6;
								case 956:
									goto IL_65ed;
								case 635:
									goto IL_6600;
								case 484:
									goto IL_6633;
								case 765:
									goto IL_6646;
								case 1598:
									goto IL_666d;
								case 1398:
									goto IL_66a0;
								case 1505:
									goto IL_66c3;
								case 1625:
									goto IL_66fa;
								case 882:
									goto IL_6728;
								case 124:
									goto IL_674c;
								case 1457:
									goto IL_675c;
								case 620:
									goto IL_6790;
								case 892:
									goto IL_67c7;
								case 552:
									goto IL_67d7;
								case 878:
									goto IL_680b;
								case 461:
									goto IL_6842;
								case 783:
									goto IL_6855;
								case 514:
									goto IL_6af0;
								case 1140:
									goto IL_6b1a;
								case 351:
									goto IL_6b2a;
								case 1210:
									goto IL_6b3d;
								case 1327:
									goto IL_6b50;
								case 377:
									goto IL_6b77;
								case 964:
									goto IL_6bae;
								case 109:
									goto IL_6bf1;
								case 1137:
									goto IL_6c28;
								case 1109:
									goto IL_6c5c;
								case 523:
									goto IL_6c6f;
								case 1482:
									goto IL_6c7f;
								case 978:
									goto IL_6cb3;
								case 910:
									goto IL_6ce7;
								case 513:
									goto IL_6cf7;
								case 560:
									goto IL_6d28;
								case 1026:
									goto IL_6d32;
								case 81:
									goto IL_6d45;
								case 323:
									goto IL_6d7c;
								case 150:
									goto IL_6da3;
								case 139:
									goto IL_6db6;
								case 578:
									goto IL_6de9;
								case 1051:
									goto IL_6e15;
								case 159:
									goto IL_6e3f;
								case 1493:
									goto IL_6e4f;
								case 952:
									goto IL_6e62;
								case 611:
									goto IL_6e75;
								case 1325:
									goto IL_6e9c;
								case 1322:
									goto IL_6ed3;
								case 223:
									goto IL_6f06;
								case 260:
									goto IL_6f3d;
								case 127:
									goto IL_6f68;
								case 528:
									goto IL_6f9f;
								case 1157:
									goto IL_6faf;
								case 993:
									goto IL_6fe3;
								case 1452:
									goto IL_6ff3;
								case 859:
									goto IL_7003;
								case 592:
									goto IL_7037;
								case 498:
									goto IL_7064;
								case 973:
									goto IL_7074;
								case 1704:
									goto IL_70a5;
								case 1077:
									goto IL_70cc;
								case 775:
									goto IL_70d9;
								case 1011:
									goto IL_7103;
								case 1345:
									goto IL_712a;
								case 1610:
									goto IL_713d;
								case 988:
									goto IL_71b0;
								case 803:
									goto IL_71e3;
								case 1131:
									goto IL_7204;
								case 102:
									goto IL_7227;
								case 883:
									goto IL_724a;
								case 1089:
									goto IL_727c;
								case 1028:
									goto IL_72b8;
								case 160:
									goto IL_72cb;
								case 368:
									goto IL_72db;
								case 1685:
									goto IL_7314;
								case 1222:
									goto IL_7321;
								case 470:
									goto IL_7334;
								case 968:
									goto IL_7344;
								case 396:
									goto IL_7376;
								case 1608:
									goto IL_73b5;
								case 1607:
									goto IL_73c8;
								case 1638:
									goto IL_7407;
								case 3:
									goto IL_7436;
								case 810:
									goto IL_746b;
								case 709:
									goto IL_749e;
								case 87:
									goto IL_74b1;
								case 270:
									goto IL_74ea;
								case 1720:
									goto IL_74fd;
								case 1459:
									goto IL_750d;
								case 711:
									goto IL_7543;
								case 64:
									goto IL_7572;
								case 358:
									goto IL_7582;
								case 316:
									goto IL_75ae;
								case 1458:
									goto IL_75d1;
								case 1283:
									goto IL_75e1;
								case 950:
									goto IL_7610;
								case 189:
									goto IL_764f;
								case 1133:
									goto IL_7682;
								case 1673:
									goto IL_7695;
								case 1316:
									goto IL_76c4;
								case 1353:
									goto IL_76f6;
								case 1039:
									goto IL_7709;
								case 1053:
									goto IL_7748;
								case 1218:
									goto IL_77a1;
								case 925:
									goto IL_77b1;
								case 867:
									goto IL_77ed;
								case 526:
									goto IL_7822;
								case 388:
									goto IL_7832;
								case 364:
									goto IL_7848;
								case 1242:
									goto IL_7887;
								case 1514:
									goto IL_78c0;
								case 1380:
									goto IL_78ff;
								case 507:
									goto IL_790f;
								case 1194:
									goto IL_7915;
								case 1761:
									goto IL_7925;
								case 267:
								case 795:
									goto IL_793f;
								case 332:
									goto IL_794f;
								case 1301:
									goto IL_7978;
								case 335:
									goto IL_79b7;
								case 1581:
									goto IL_79ca;
								case 122:
									goto IL_79ed;
								case 1355:
									goto IL_7a19;
								case 1167:
									goto IL_7a2c;
								case 710:
									goto IL_7a4c;
								case 724:
									goto IL_7a5f;
								case 242:
									goto IL_7a72;
								case 1587:
									goto IL_7aae;
								case 1072:
									goto IL_7ac1;
								case 1046:
									goto IL_7ad1;
								case 747:
									goto IL_7b0d;
								case 839:
									goto IL_7b4c;
								case 454:
									goto IL_7b5c;
								case 496:
									goto IL_7b98;
								case 458:
									goto IL_7bd7;
								case 841:
									goto IL_7be7;
								case 1017:
									goto IL_7c30;
								case 1476:
									goto IL_7c43;
								case 1386:
									goto IL_7c53;
								case 524:
									goto IL_7c8c;
								case 1348:
									goto IL_7c9f;
								case 1171:
									goto IL_7cb2;
								case 261:
									goto IL_7ce4;
								case 1198:
									goto IL_7d10;
								case 218:
									goto IL_7d4f;
								case 1136:
									goto IL_7d6f;
								case 114:
									goto IL_7d82;
								case 230:
									goto IL_7da5;
								case 1691:
									goto IL_7dce;
								case 1083:
									goto IL_7e0a;
								case 1315:
									goto IL_7e2d;
								case 1639:
									goto IL_7e3d;
								case 927:
									goto IL_7e80;
								case 63:
									goto IL_7ebf;
								case 434:
									goto IL_7ed2;
								case 1016:
									goto IL_7ef5;
								case 1226:
									goto IL_7f34;
								case 672:
									goto IL_7f60;
								case 809:
									goto IL_7f73;
								case 1600:
									goto IL_7fa3;
								case 1400:
									goto IL_7fb6;
								case 452:
									goto IL_7fc9;
								case 529:
									goto IL_8005;
								case 412:
									goto IL_8041;
								case 890:
									goto IL_8051;
								case 509:
									goto IL_808d;
								case 1214:
									goto IL_80a0;
								case 116:
									goto IL_80aa;
								case 718:
									goto IL_80f3;
								case 293:
									goto IL_8122;
								case 1230:
									goto IL_812f;
								case 1356:
									goto IL_8165;
								case 1237:
									goto IL_8191;
								case 328:
									goto IL_81b4;
								case 167:
									goto IL_81d4;
								case 791:
									goto IL_81e7;
								case 1496:
									goto IL_8226;
								case 1416:
									goto IL_8262;
								case 1245:
									goto IL_8275;
								case 913:
									goto IL_8285;
								case 398:
									goto IL_82ce;
								case 432:
									goto IL_82fd;
								case 633:
									goto IL_8310;
								case 763:
									goto IL_8363;
								case 254:
									goto IL_8392;
								case 410:
									goto IL_83c4;
								case 1186:
									goto IL_83e7;
								case 464:
									goto IL_83fa;
								case 1401:
									goto IL_8439;
								case 1271:
									goto IL_8475;
								case 660:
									goto IL_84b1;
								case 459:
									goto IL_84c1;
								case 1729:
									goto IL_84fd;
								case 153:
									goto IL_8510;
								case 1644:
									goto IL_8520;
								case 1425:
									goto IL_855c;
								case 1399:
									goto IL_857f;
								case 158:
									goto IL_858f;
								case 691:
									goto IL_85d2;
								case 1460:
									goto IL_8611;
								case 1418:
									goto IL_8624;
								case 788:
									goto IL_8647;
								case 786:
									goto IL_865a;
								case 1548:
									goto IL_8686;
								case 1602:
									goto IL_8699;
								case 1037:
									goto IL_86b9;
								case 802:
									goto IL_86cc;
								case 549:
									goto IL_870b;
								case 291:
									goto IL_8747;
								case 1623:
									goto IL_8783;
								case 1737:
									goto IL_8793;
								case 1617:
									goto IL_87dc;
								case 172:
									goto IL_87ef;
								case 1258:
									goto IL_8802;
								case 29:
									goto IL_8815;
								case 1267:
									goto IL_8828;
								case 288:
									goto IL_8854;
								case 1233:
									goto IL_8880;
								case 21:
									goto IL_889a;
								case 987:
									goto IL_88ad;
								case 185:
									goto IL_88df;
								case 575:
									goto IL_891b;
								case 1259:
									goto IL_894d;
								case 76:
									goto IL_8957;
								case 395:
									goto IL_899a;
								case 19:
									goto IL_89cf;
								case 961:
									goto IL_89df;
								case 1065:
									goto IL_8a28;
								case 1307:
									goto IL_8a67;
								case 947:
									goto IL_8a7a;
								case 793:
									goto IL_8aad;
								case 101:
									goto IL_8adc;
								case 1654:
									goto IL_8b0f;
								case 556:
									goto IL_8b4b;
								case 669:
									goto IL_8b5e;
								case 1626:
									goto IL_8b6e;
								case 837:
									goto IL_8bb7;
								case 600:
									goto IL_8bc4;
								case 188:
									goto IL_8bd4;
								case 1384:
									goto IL_8c10;
								case 23:
								case 149:
								case 276:
								case 402:
								case 911:
								case 1184:
								case 1563:
								case 1566:
									goto IL_8c4f;
								case 1041:
									goto IL_8c62;
								case 850:
									goto IL_8cae;
								case 248:
									goto IL_8cda;
								case 1403:
									goto IL_8ced;
								case 1694:
									goto IL_8d0d;
								case 1725:
									goto IL_8d20;
								case 666:
									goto IL_8d33;
								case 1009:
									goto IL_8d6f;
								case 43:
									goto IL_8d9b;
								case 1220:
									goto IL_8de7;
								case 426:
									goto IL_8e07;
								case 1372:
									goto IL_8e1a;
								case 1492:
									goto IL_8e4c;
								case 1525:
									goto IL_8e85;
								case 721:
									goto IL_8eb4;
								case 1743:
									goto IL_8ec4;
								case 268:
									goto IL_8f00;
								case 1362:
									goto IL_8f33;
								case 413:
									goto IL_8f43;
								case 1284:
									goto IL_8f79;
								case 120:
									goto IL_8fa8;
								case 897:
									goto IL_8fb8;
								case 1593:
									goto IL_8ff4;
								case 1104:
									goto IL_9027;
								case 872:
									goto IL_9037;
								case 1716:
									goto IL_9073;
								case 1285:
									goto IL_90af;
								case 1029:
									goto IL_90bf;
								case 851:
									goto IL_90fb;
								case 397:
									goto IL_910e;
								case 689:
									goto IL_911e;
								case 590:
									goto IL_9157;
								case 215:
									goto IL_9189;
								case 1726:
									goto IL_919c;
								case 349:
									goto IL_91ac;
								case 1662:
									goto IL_91db;
								case 453:
									goto IL_921a;
								case 1132:
									goto IL_923d;
								case 907:
									goto IL_927c;
								case 1032:
									goto IL_92ab;
								case 1569:
									goto IL_92be;
								case 1680:
									goto IL_92e1;
								case 310:
									goto IL_9313;
								case 287:
									goto IL_934f;
								case 703:
									goto IL_9362;
								case 640:
									goto IL_9372;
								case 1081:
									goto IL_93ae;
								case 1506:
									goto IL_93e0;
								case 1597:
									goto IL_93f3;
								case 1449:
									goto IL_9432;
								case 1450:
									goto IL_9464;
								case 1705:
									goto IL_94a7;
								case 131:
									goto IL_94b2;
								case 544:
									goto IL_94c5;
								case 1754:
									goto IL_94f7;
								case 858:
									goto IL_951a;
								case 269:
									goto IL_952d;
								case 1530:
									goto IL_953a;
								case 877:
									goto IL_9576;
								case 1712:
									goto IL_95a5;
								case 589:
									goto IL_95b5;
								case 1649:
									goto IL_95f1;
								case 1098:
									goto IL_9624;
								case 298:
									goto IL_9634;
								case 922:
									goto IL_966d;
								case 1583:
									goto IL_96a9;
								case 457:
									goto IL_96bc;
								case 1003:
									goto IL_96c9;
								case 1278:
									goto IL_96f8;
								case 1582:
									goto IL_9708;
								case 953:
									goto IL_972b;
								case 155:
									goto IL_975d;
								case 1070:
									goto IL_9786;
								case 12:
									goto IL_97c5;
								case 1064:
									goto IL_97e8;
								case 1224:
									goto IL_9824;
								case 1087:
									goto IL_9860;
								case 283:
									goto IL_9873;
								case 456:
									goto IL_9883;
								case 894:
									goto IL_98bf;
								case 1231:
									goto IL_98fe;
								case 1170:
									goto IL_9911;
								case 317:
									goto IL_9950;
								case 1236:
									goto IL_997f;
								case 1699:
									goto IL_9992;
								case 379:
									goto IL_99b5;
								case 475:
									goto IL_99c8;
								case 555:
									goto IL_99f7;
								case 889:
									goto IL_9a0a;
								case 1741:
									goto IL_9a5d;
								case 579:
									goto IL_9ad0;
								case 196:
									goto IL_9b0c;
								case 1147:
									goto IL_9b3e;
								case 443:
									goto IL_9b4e;
								case 1201:
									goto IL_9b8a;
								case 842:
									goto IL_9b9d;
								case 1034:
									goto IL_9bad;
								case 856:
									goto IL_9be9;
								case 722:
									goto IL_9c18;
								case 733:
									goto IL_9c28;
								case 1073:
									goto IL_9c67;
								case 1466:
									goto IL_9cda;
								case 33:
									goto IL_9ced;
								case 197:
									goto IL_9d2c;
								case 1188:
									goto IL_9d5b;
								case 1334:
									goto IL_9d90;
								case 684:
									goto IL_9dc3;
								case 807:
									goto IL_9dd6;
								case 1641:
									goto IL_9e08;
								case 1202:
									goto IL_9e3a;
								case 1100:
									goto IL_9e4d;
								case 1176:
									goto IL_9e60;
								case 741:
									goto IL_9e9c;
								case 140:
									goto IL_9eaf;
								case 677:
									goto IL_9ebf;
								case 629:
									goto IL_9ef5;
								case 918:
									goto IL_9f34;
								case 1060:
									goto IL_9f47;
								case 27:
									goto IL_9f86;
								case 838:
									goto IL_9fb5;
								case 1544:
									goto IL_9fc8;
								case 88:
									goto IL_9feb;
								case 727:
									goto IL_a01d;
								case 1007:
									goto IL_a04f;
								case 1383:
									goto IL_a08e;
								case 1255:
									goto IL_a0a1;
								case 1621:
									goto IL_a0b4;
								case 1149:
									goto IL_a0f0;
								case 538:
									goto IL_a103;
								case 25:
									goto IL_a10d;
								case 251:
									goto IL_a149;
								case 945:
									goto IL_a185;
								case 609:
									goto IL_a195;
								case 1392:
									goto IL_a1c8;
								case 495:
									goto IL_a1d8;
								case 1645:
									goto IL_a1eb;
								case 14:
									goto IL_a22a;
								case 1281:
									goto IL_a25c;
								case 975:
									goto IL_a27f;
								case 646:
									goto IL_a292;
								case 1127:
									goto IL_a2c1;
								case 771:
									goto IL_a2f0;
								case 403:
									goto IL_a2fa;
								case 1727:
									goto IL_a31d;
								case 449:
									goto IL_a330;
								case 72:
									goto IL_a36c;
								case 1204:
									goto IL_a3a8;
								case 420:
									goto IL_a3b8;
								case 577:
									goto IL_a3ec;
								case 1:
									goto IL_a3ff;
								case 1124:
									goto IL_a40f;
								case 450:
									goto IL_a442;
								case 870:
									goto IL_a474;
								case 692:
									goto IL_a487;
								case 67:
									goto IL_a49a;
								case 1480:
									goto IL_a4c9;
								case 1235:
									goto IL_a4dc;
								case 211:
									goto IL_a4ff;
								case 483:
									goto IL_a545;
								case 536:
									goto IL_a574;
								case 967:
									goto IL_a587;
								case 1135:
									goto IL_a5aa;
								case 1397:
									goto IL_a5e9;
								case 693:
									goto IL_a618;
								case 546:
									goto IL_a64a;
								case 448:
									goto IL_a66d;
								case 1145:
									goto IL_a680;
								case 1757:
									goto IL_a6bc;
								case 900:
									goto IL_a6cf;
								case 731:
									goto IL_a6df;
								case 1478:
									goto IL_a71b;
								case 1710:
									goto IL_a750;
								case 1008:
									goto IL_a760;
								case 686:
									goto IL_a79c;
								case 478:
									goto IL_a7e8;
								case 1364:
									goto IL_a7f8;
								case 1592:
									goto IL_a834;
								case 1047:
									goto IL_a870;
								case 8:
									goto IL_a878;
								case 278:
									goto IL_a8b1;
								case 1658:
									goto IL_a8c4;
								case 1262:
									goto IL_a8d7;
								case 1703:
									goto IL_a916;
								case 937:
									goto IL_a945;
								case 1191:
									goto IL_a97a;
								case 521:
									goto IL_a99d;
								case 290:
									goto IL_a9b0;
								case 667:
									goto IL_a9df;
								case 1535:
									goto IL_aa1e;
								case 714:
									goto IL_aa31;
								case 1434:
									goto IL_aa44;
								case 854:
									goto IL_aa80;
								case 161:
									goto IL_aa93;
								case 818:
									goto IL_aaa3;
								case 294:
									goto IL_aadc;
								case 752:
									goto IL_ab0e;
								case 623:
								case 647:
								case 706:
								case 1061:
									goto IL_ab21;
								case 1540:
									goto IL_ab34;
								case 940:
									goto IL_ab66;
								case 1494:
									goto IL_ab79;
								case 1151:
									goto IL_ab8c;
								case 533:
									goto IL_ab9f;
								case 142:
									goto IL_abce;
								case 344:
									goto IL_ac0d;
								case 353:
									goto IL_ac30;
								case 1178:
									goto IL_ac6f;
								case 1377:
									goto IL_acab;
								case 411:
									goto IL_ace7;
								case 1497:
									goto IL_acf7;
								case 327:
									goto IL_ad33;
								case 318:
									goto IL_ad46;
								case 631:
									goto IL_ad56;
								case 471:
									goto IL_ad8f;
								case 688:
									goto IL_ada2;
								case 1734:
									goto IL_adb5;
								case 1508:
									goto IL_adc5;
								case 296:
									goto IL_adf7;
								case 1604:
									goto IL_ae36;
								case 1606:
									goto IL_ae49;
								case 206:
									goto IL_ae88;
								case 1338:
									goto IL_aeb1;
								case 60:
									goto IL_aec4;
								case 1358:
									goto IL_af07;
								case 1430:
									goto IL_af46;
								case 1495:
									goto IL_af82;
								case 1745:
									goto IL_af95;
								case 1740:
									goto IL_afa5;
								case 1203:
									goto IL_afe1;
								case 1042:
									goto IL_b016;
								case 1538:
									goto IL_b029;
								case 1733:
									goto IL_b065;
								case 1130:
									goto IL_b097;
								case 673:
									goto IL_b0aa;
								case 1323:
									goto IL_b0bd;
								case 1275:
									goto IL_b0d0;
								case 1033:
									goto IL_b0ff;
								case 930:
									goto IL_b122;
								case 1533:
									goto IL_b145;
								case 946:
									goto IL_b168;
								case 439:
									goto IL_b1a4;
								case 1589:
									goto IL_b1d0;
								case 1561:
									goto IL_b1e0;
								case 13:
									goto IL_b21c;
								case 984:
									goto IL_b22f;
								case 1614:
									goto IL_b23f;
								case 1023:
									goto IL_b275;
								case 622:
									goto IL_b2b1;
								case 1381:
									goto IL_b2c1;
								case 1708:
									goto IL_b2fa;
								case 1062:
									goto IL_b30a;
								case 1413:
									goto IL_b31d;
								case 1557:
									goto IL_b35c;
								case 1517:
									goto IL_b38b;
								case 1714:
									goto IL_b39e;
								case 1108:
									goto IL_b40b;
								case 100:
									goto IL_b447;
								case 1182:
									goto IL_b476;
								case 1731:
									goto IL_b489;
								case 1185:
									goto IL_b4ac;
								case 1352:
									goto IL_b4de;
								case 170:
									goto IL_b514;
								case 84:
									goto IL_b54d;
								case 957:
									goto IL_b55d;
								case 916:
									goto IL_b596;
								case 1485:
									goto IL_b5d5;
								case 1152:
									goto IL_b5e8;
								case 576:
									goto IL_b5fb;
								case 1758:
									goto IL_b62a;
								case 1404:
									goto IL_b676;
								case 145:
									goto IL_b699;
								case 1166:
									goto IL_b6ce;
								case 365:
									goto IL_b6fd;
								case 1498:
									goto IL_b732;
								case 1058:
									goto IL_b755;
								case 1154:
									goto IL_b768;
								case 319:
									goto IL_b79e;
								case 37:
									goto IL_b7b1;
								case 1164:
									goto IL_b7c1;
								case 566:
									goto IL_b7fd;
								case 1677:
									goto IL_b820;
								case 1657:
									goto IL_b830;
								case 1280:
									goto IL_b869;
								case 1150:
									goto IL_b8a8;
								case 168:
									goto IL_b8bb;
								case 427:
									goto IL_b8cb;
								case 300:
									goto IL_b8fa;
								case 157:
									goto IL_b933;
								case 824:
									goto IL_b956;
								case 861:
									goto IL_b995;
								case 480:
									goto IL_b9c4;
								case 369:
									goto IL_b9d7;
								case 1337:
									goto IL_b9fa;
								case 178:
									goto IL_ba0d;
								case 85:
									goto IL_ba49;
								case 817:
									goto IL_ba5c;
								case 1006:
									goto IL_ba6c;
								case 905:
									goto IL_baa8;
								case 320:
									goto IL_babb;
								case 380:
									goto IL_bacb;
								case 564:
									goto IL_bb07;
								case 370:
									goto IL_bb46;
								case 1453:
									goto IL_bb59;
								case 1013:
									goto IL_bb98;
								case 1622:
									goto IL_bbc7;
								case 1076:
									goto IL_bbda;
								case 1552:
									goto IL_bbfd;
								case 794:
									goto IL_bc10;
								case 726:
									goto IL_bc3f;
								case 687:
									goto IL_bc52;
								case 588:
									goto IL_bc6f;
								case 516:
									goto IL_bca8;
								case 1197:
									goto IL_bcd7;
								case 436:
									goto IL_bd0c;
								case 1148:
									goto IL_bd2f;
								case 980:
									goto IL_bd42;
								case 1629:
									goto IL_bd7b;
								case 612:
									goto IL_bd8e;
								case 921:
									goto IL_bd9e;
								case 1471:
									goto IL_bdd4;
								case 1192:
									goto IL_bde7;
								case 186:
									goto IL_bdf7;
								case 760:
									goto IL_be33;
								case 979:
									goto IL_be72;
								case 1436:
									goto IL_be82;
								case 1588:
									goto IL_beb8;
								case 118:
									goto IL_bef7;
								case 105:
									goto IL_bf01;
								case 736:
									goto IL_bf3d;
								case 790:
									goto IL_bf89;
								case 1545:
									goto IL_bf99;
								case 1534:
									goto IL_bfd2;
								case 1035:
									goto IL_c008;
								case 1446:
									goto IL_c01b;
								case 1421:
									goto IL_c02e;
								case 939:
									goto IL_c05a;
								case 74:
									goto IL_c06d;
								case 1717:
									goto IL_c080;
								case 1681:
									goto IL_c093;
								case 1336:
									goto IL_c0c5;
								case 334:
									goto IL_c0f7;
								case 903:
									goto IL_c10a;
								case 292:
									goto IL_c149;
								case 34:
									goto IL_c17f;
								case 1484:
									goto IL_c1b1;
								case 1575:
									goto IL_c1c1;
								case 1512:
									goto IL_c1fa;
								case 541:
									goto IL_c20d;
								case 1510:
									goto IL_c220;
								case 603:
									goto IL_c233;
								case 801:
									goto IL_c265;
								case 1118:
									goto IL_c29a;
								case 1643:
									goto IL_c2ad;
								case 75:
									goto IL_c2ec;
								case 582:
									goto IL_c31b;
								case 789:
									goto IL_c33e;
								case 920:
									goto IL_c361;
								case 1715:
									goto IL_c374;
								case 701:
									goto IL_c3aa;
								case 66:
									goto IL_c3bd;
								case 1719:
									goto IL_c3cd;
								case 174:
									goto IL_c409;
								case 912:
									goto IL_c445;
								case 750:
									goto IL_c455;
								case 354:
									goto IL_c481;
								case 982:
									goto IL_c491;
								case 1228:
									goto IL_c4a1;
								case 766:
									goto IL_c4d0;
								case 313:
									goto IL_c50f;
								case 515:
									goto IL_c532;
								case 735:
									goto IL_c571;
								case 141:
								case 744:
									goto IL_c5a3;
								case 1402:
									goto IL_c5b6;
								case 466:
									goto IL_c5ec;
								case 1055:
									goto IL_c635;
								case 951:
									goto IL_c648;
								case 674:
									goto IL_c658;
								case 258:
									goto IL_c691;
								case 1141:
									goto IL_c6a4;
								case 797:
									goto IL_c6b4;
								case 1331:
									goto IL_c6ca;
								case 990:
									goto IL_c6dd;
								case 772:
									goto IL_c713;
								case 70:
									goto IL_c752;
								case 1160:
									goto IL_c762;
								case 1350:
									goto IL_c768;
								case 1113:
									goto IL_c79d;
								case 164:
								case 202:
									goto IL_c7b7;
								case 1462:
									goto IL_c7c7;
								case 1044:
									goto IL_c7f0;
								case 408:
									goto IL_c7fd;
								case 827:
									goto IL_c810;
								case 82:
									goto IL_c84f;
								case 106:
									goto IL_c884;
								case 1289:
									goto IL_c8b7;
								case 50:
									goto IL_c8ca;
								case 1553:
									goto IL_c8da;
								case 563:
									goto IL_c916;
								case 1605:
									goto IL_c948;
								case 1052:
									goto IL_c958;
								case 652:
									goto IL_c994;
								case 284:
									goto IL_c9a7;
								case 47:
									goto IL_c9b1;
								case 659:
									goto IL_c9ed;
								case 574:
									goto IL_ca2c;
								case 1036:
									goto IL_ca3f;
								case 486:
									goto IL_ca7e;
								case 605:
									goto IL_caad;
								case 1097:
									goto IL_cac0;
								case 572:
									goto IL_cae3;
								case 1735:
									goto IL_cb18;
								case 1486:
									goto IL_cb47;
								case 1744:
									goto IL_cb80;
								case 472:
									goto IL_cba3;
								case 1326:
									goto IL_cbb6;
								case 749:
									goto IL_cbf2;
								case 503:
									goto IL_cc05;
								case 54:
									goto IL_cc0f;
								case 6:
									goto IL_cc4b;
								case 302:
									goto IL_cc87;
								case 682:
									goto IL_cc97;
								case 235:
									goto IL_ccd0;
								case 134:
									goto IL_cce3;
								case 1541:
									goto IL_ccf6;
								case 192:
									goto IL_cd09;
								case 1546:
									goto IL_cd38;
								case 419:
									goto IL_cd6d;
								case 542:
									goto IL_cd90;
								case 1001:
									goto IL_cdc2;
								case 247:
									goto IL_cdf1;
								case 700:
									goto IL_ce04;
								case 1675:
									goto IL_ce27;
								case 1732:
									goto IL_ce32;
								case 995:
									goto IL_ce5e;
								case 888:
									goto IL_ce6e;
								case 1528:
									goto IL_ce8e;
								case 275:
									goto IL_ce9e;
								case 0:
								case 5:
								case 10:
								case 11:
								case 18:
								case 26:
								case 28:
								case 42:
								case 58:
								case 79:
								case 110:
								case 126:
								case 128:
								case 129:
								case 152:
								case 156:
								case 166:
								case 171:
								case 180:
								case 181:
								case 187:
								case 204:
								case 213:
								case 214:
								case 217:
								case 221:
								case 222:
								case 227:
								case 232:
								case 234:
								case 238:
								case 240:
								case 245:
								case 246:
								case 249:
								case 257:
								case 259:
								case 263:
								case 271:
								case 273:
								case 274:
								case 281:
								case 285:
								case 286:
								case 289:
								case 304:
								case 305:
								case 306:
								case 315:
								case 324:
								case 336:
								case 337:
								case 339:
								case 348:
								case 371:
								case 375:
								case 378:
								case 381:
								case 384:
								case 391:
								case 392:
								case 399:
								case 400:
								case 404:
								case 405:
								case 417:
								case 421:
								case 430:
								case 435:
								case 441:
								case 442:
								case 460:
								case 462:
								case 467:
								case 481:
								case 518:
								case 520:
								case 531:
								case 553:
								case 554:
								case 558:
								case 568:
								case 570:
								case 571:
								case 580:
								case 585:
								case 587:
								case 595:
								case 597:
								case 610:
								case 615:
								case 616:
								case 617:
								case 618:
								case 621:
								case 624:
								case 628:
								case 632:
								case 634:
								case 642:
								case 643:
								case 649:
								case 661:
								case 665:
								case 670:
								case 680:
								case 690:
								case 695:
								case 696:
								case 704:
								case 705:
								case 713:
								case 715:
								case 719:
								case 723:
								case 729:
								case 738:
								case 756:
								case 761:
								case 762:
								case 764:
								case 769:
								case 773:
								case 778:
								case 798:
								case 811:
								case 815:
								case 816:
								case 819:
								case 820:
								case 829:
								case 831:
								case 832:
								case 843:
								case 845:
								case 846:
								case 863:
								case 864:
								case 869:
								case 871:
								case 873:
								case 874:
								case 875:
								case 880:
								case 893:
								case 901:
								case 908:
								case 909:
								case 914:
								case 915:
								case 917:
								case 919:
								case 934:
								case 936:
								case 941:
								case 948:
								case 954:
								case 981:
								case 983:
								case 985:
								case 997:
								case 1002:
								case 1010:
								case 1019:
								case 1024:
								case 1030:
								case 1045:
								case 1049:
								case 1050:
								case 1063:
								case 1066:
								case 1068:
								case 1074:
								case 1075:
								case 1079:
								case 1080:
								case 1088:
								case 1090:
								case 1091:
								case 1092:
								case 1093:
								case 1094:
								case 1103:
								case 1106:
								case 1107:
								case 1110:
								case 1114:
								case 1115:
								case 1116:
								case 1117:
								case 1122:
								case 1125:
								case 1126:
								case 1128:
								case 1129:
								case 1142:
								case 1143:
								case 1153:
								case 1159:
								case 1169:
								case 1177:
								case 1179:
								case 1195:
								case 1206:
								case 1209:
								case 1217:
								case 1229:
								case 1232:
								case 1248:
								case 1249:
								case 1261:
								case 1266:
								case 1269:
								case 1272:
								case 1273:
								case 1274:
								case 1282:
								case 1286:
								case 1292:
								case 1293:
								case 1300:
								case 1303:
								case 1309:
								case 1311:
								case 1317:
								case 1319:
								case 1324:
								case 1329:
								case 1330:
								case 1333:
								case 1342:
								case 1346:
								case 1360:
								case 1363:
								case 1366:
								case 1369:
								case 1370:
								case 1371:
								case 1373:
								case 1379:
								case 1387:
								case 1396:
								case 1406:
								case 1407:
								case 1409:
								case 1410:
								case 1411:
								case 1415:
								case 1422:
								case 1429:
								case 1438:
								case 1442:
								case 1445:
								case 1463:
								case 1464:
								case 1473:
								case 1483:
								case 1488:
								case 1513:
								case 1515:
								case 1519:
								case 1521:
								case 1526:
								case 1531:
								case 1536:
								case 1543:
								case 1549:
								case 1550:
								case 1560:
								case 1562:
								case 1568:
								case 1570:
								case 1572:
								case 1579:
								case 1609:
								case 1611:
								case 1616:
								case 1624:
								case 1630:
								case 1636:
								case 1650:
								case 1651:
								case 1656:
								case 1659:
								case 1672:
								case 1674:
								case 1676:
								case 1679:
								case 1693:
								case 1696:
								case 1697:
								case 1701:
								case 1702:
								case 1706:
								case 1709:
								case 1721:
								case 1724:
								case 1730:
								case 1736:
								case 1742:
								case 1746:
								case 1750:
								case 1756:
									goto IL_ceda;
								case 341:
									goto IL_ceed;
								case 90:
									goto IL_cef7;
								case 1320:
									goto IL_cf33;
								case 593:
									goto IL_cf43;
								case 779:
									goto IL_cf53;
								case 885:
									goto IL_cf7f;
								case 836:
									goto IL_cfb4;
								case 138:
									goto IL_cfc4;
								case 561:
									goto IL_cff3;
								case 1012:
									goto IL_d028;
								case 1660:
									goto IL_d04b;
								case 209:
									goto IL_d05e;
								case 1698:
									goto IL_d08d;
								case 386:
									goto IL_d0c2;
								case 49:
									goto IL_d0e5;
								case 830:
									goto IL_d11a;
								case 184:
									goto IL_d163;
								case 639:
									goto IL_d176;
								case 493:
									goto IL_d186;
								case 1096:
									goto IL_d1bf;
								case 852:
									goto IL_d1fb;
								case 681:
									goto IL_d20b;
								case 1335:
									goto IL_d221;
								case 1246:
									goto IL_d22e;
								case 135:
									goto IL_d267;
								case 828:
									goto IL_d277;
								case 1241:
									goto IL_d287;
								case 1671:
									goto IL_d28d;
								case 1173:
									goto IL_d2cc;
								case 943:
								case 1341:
									goto IL_d2e6;
								case 183:
									goto IL_d2f6;
								case 1728:
									goto IL_d31f;
								case 264:
									goto IL_d354;
								case 489:
									goto IL_d361;
								case 1181:
									goto IL_d374;
								case 530:
									goto IL_d387;
								case 1577:
									goto IL_d3ba;
								case 522:
									goto IL_d3cd;
								case 683:
									goto IL_d3dd;
								case 599:
									goto IL_d416;
								case 1120:
									goto IL_d44b;
								case 1678:
									goto IL_d45b;
								case 1215:
									goto IL_d497;
								case 340:
									goto IL_d4d3;
								case 73:
									goto IL_d4dd;
								case 614:
									goto IL_d50b;
								case 7:
									goto IL_d51e;
								case 1507:
									goto IL_d52e;
								case 1354:
									goto IL_d567;
								case 1163:
									goto IL_d57a;
								case 220:
									goto IL_d58d;
								case 1718:
									goto IL_d59d;
								case 1437:
									goto IL_d5cf;
								case 1158:
									goto IL_d60e;
								case 359:
									goto IL_d621;
								case 98:
									goto IL_d660;
								case 855:
									goto IL_d68c;
								case 20:
									goto IL_d6cb;
								case 881:
									goto IL_d6de;
								case 1040:
									goto IL_d71d;
								case 707:
									goto IL_d759;
								case 151:
									goto IL_d76c;
								case 447:
									goto IL_d77c;
								case 1193:
									goto IL_d7b8;
								case 755:
									goto IL_d7f7;
								case 645:
									goto IL_d807;
								case 429:
									goto IL_d83a;
								case 1287:
									goto IL_d86f;
								case 651:
									goto IL_d882;
								case 45:
									goto IL_d8ae;
								case 428:
									goto IL_d8dd;
								case 678:
									goto IL_d8f0;
								case 418:
									goto IL_d903;
								case 1290:
									goto IL_d916;
								case 53:
									goto IL_d945;
								case 1021:
									goto IL_d978;
								case 1580:
									goto IL_d99b;
								case 782:
									goto IL_d9da;
								case 906:
									goto IL_da0c;
								case 812:
									goto IL_da1f;
								case 834:
									goto IL_da32;
								case 1156:
									goto IL_da45;
								case 1069:
									goto IL_da78;
								case 1227:
									goto IL_daa7;
								case 1328:
									goto IL_dab7;
								case 1586:
									goto IL_daf3;
								case 1291:
									goto IL_db16;
								case 393:
									goto IL_db26;
								case 303:
									goto IL_db52;
								case 401:
									goto IL_db91;
								case 1615:
									goto IL_dba1;
								case 1576:
									goto IL_dbca;
								case 48:
									goto IL_dbdd;
								case 1238:
									goto IL_dc00;
								case 641:
									goto IL_dc3f;
								case 1590:
									goto IL_dc71;
								case 1253:
									goto IL_dc81;
								case 414:
									goto IL_dc94;
								case 89:
									goto IL_dca7;
								case 596:
									goto IL_dce3;
								case 154:
									goto IL_dd1f;
								case 445:
									goto IL_dd2f;
								case 390:
									goto IL_dd78;
								case 650:
									goto IL_dd8b;
								case 1382:
									goto IL_dd9e;
								case 469:
									goto IL_ddb1;
								case 1213:
									goto IL_ddf0;
								case 865:
									goto IL_de22;
								case 179:
									goto IL_de54;
								case 1619:
									goto IL_de67;
								case 39:
									goto IL_de9d;
								case 350:
									goto IL_ded6;
								case 241:
									goto IL_dee9;
								case 746:
									goto IL_def9;
								case 1503:
									goto IL_df35;
								case 814:
									goto IL_df67;
								case 1134:
									goto IL_df77;
								case 1393:
									goto IL_dfad;
								case 46:
									goto IL_dfec;
								case 424:
									goto IL_dffc;
								case 1635:
									goto IL_e035;
								case 1454:
									goto IL_e048;
								case 144:
									goto IL_e05b;
								case 734:
									goto IL_e09a;
								case 1174:
									goto IL_e0cc;
								case 253:
									goto IL_e0df;
								case 1655:
									goto IL_e0f2;
								case 1388:
									goto IL_e135;
								case 1221:
									goto IL_e167;
								case 823:
									goto IL_e17a;
								case 657:
									goto IL_e18d;
								case 1394:
									goto IL_e1bf;
								case 1004:
									goto IL_e1fb;
								case 904:
									goto IL_e237;
								case 1762:
									goto IL_e247;
								case 1700:
									goto IL_e27a;
								case 77:
									goto IL_e28a;
								case 1686:
									goto IL_e29d;
								case 1477:
									goto IL_e2dc;
								case 24:
									goto IL_e30e;
								case 244:
									goto IL_e321;
								case 407:
									goto IL_e334;
								case 163:
									goto IL_e36a;
								case 785:
									goto IL_e39c;
								case 1343:
									goto IL_e3af;
								case 1086:
									goto IL_e3c2;
								case 1707:
									goto IL_e3e5;
								case 862:
									goto IL_e41e;
								case 374:
									goto IL_e431;
								case 1265:
									goto IL_e441;
								case 1408:
									goto IL_e47d;
								case 1455:
									goto IL_e4af;
								case 333:
									goto IL_e4bf;
								case 345:
									goto IL_e4eb;
								case 1532:
									goto IL_e52a;
								case 78:
									goto IL_e534;
								case 1095:
									goto IL_e566;
								case 1250:
									goto IL_e598;
								case 757:
									goto IL_e5ab;
								case 1038:
									goto IL_e5c8;
								case 1276:
									goto IL_e5fa;
								case 207:
									goto IL_e60d;
								case 195:
									goto IL_e620;
								case 1359:
									goto IL_e652;
								case 712:
									goto IL_e68e;
								case 1669:
									goto IL_e6c1;
								case 884:
									goto IL_e6d1;
								case 1183:
									goto IL_e70a;
								case 698:
									goto IL_e740;
								case 758:
									goto IL_e753;
								case 938:
									goto IL_e776;
								case 51:
									goto IL_e7a2;
								case 1199:
									goto IL_e7b2;
								case 1518:
									goto IL_e7d2;
								case 1613:
									goto IL_e7e5;
								case 208:
									goto IL_e7f8;
								case 1099:
									goto IL_e82a;
								case 1448:
									goto IL_e869;
								case 960:
									goto IL_e87c;
								case 1690:
									goto IL_e88f;
								case 805:
									goto IL_e8c2;
								case 125:
									goto IL_e8f7;
								case 99:
									goto IL_e901;
								case 539:
									goto IL_e937;
								case 969:
									goto IL_e94a;
								case 1751:
									goto IL_e95a;
								case 1048:
									goto IL_e996;
								case 1207:
									goto IL_e9a9;
								case 210:
									goto IL_e9b9;
								case 1523:
									goto IL_e9f5;
								case 1385:
									goto IL_ea08;
								case 565:
									goto IL_ea18;
								case 1240:
									goto IL_ea54;
								case 1312:
									goto IL_ea77;
								case 1668:
									goto IL_ea87;
								case 219:
									goto IL_eac3;
								case 1423:
									goto IL_ead6;
								case 999:
									goto IL_eae6;
								case 93:
									goto IL_eb22;
								case 1340:
									goto IL_eb61;
								case 655:
									goto IL_eb71;
								case 1078:
									goto IL_ebaa;
								case 644:
									goto IL_ebe0;
								case 784:
									goto IL_ebf3;
								case 868:
									goto IL_ec06;
								case 1599:
									goto IL_ec35;
								case 676:
									goto IL_ec3f;
								case 879:
									goto IL_ec62;
								case 212:
									goto IL_ec75;
								case 71:
									goto IL_eca4;
								case 604:
									goto IL_ecdd;
								case 112:
									goto IL_ed00;
								case 474:
									goto IL_ed3c;
								case 1559:
									goto IL_ed72;
								case 107:
									goto IL_ed85;
								case 959:
									goto IL_ed95;
								case 602:
									goto IL_edd1;
								case 497:
									goto IL_ee10;
								case 1015:
									goto IL_ee23;
								case 1279:
									goto IL_ee62;
								case 1648:
									goto IL_ee8b;
								case 41:
									goto IL_ee9e;
								case 1223:
									goto IL_eec1;
								case 482:
									goto IL_eed4;
								case 1753:
									goto IL_ef06;
								case 543:
									goto IL_ef3b;
								case 451:
									goto IL_ef4e;
								case 255:
									goto IL_ef71;
								case 385:
									goto IL_efad;
								case 1468:
									goto IL_efd6;
								case 534:
									goto IL_efe6;
								case 115:
									goto IL_f022;
								case 1426:
									goto IL_f045;
								case 1139:
									goto IL_f055;
								case 91:
									goto IL_f091;
								case 898:
									goto IL_f0c3;
								case 147:
									goto IL_f0d6;
								case 500:
									goto IL_f115;
								case 1487:
									goto IL_f144;
								case 656:
									goto IL_f177;
								case 1465:
									goto IL_f19a;
								case 265:
									goto IL_f1ad;
								case 473:
									goto IL_f1dc;
								case 143:
									goto IL_f218;
								case 1711:
									goto IL_f28b;
								case 708:
									goto IL_f29e;
								case 83:
									goto IL_f2da;
								case 1524:
									goto IL_f316;
								case 1146:
									goto IL_f326;
								case 1295:
									goto IL_f35f;
								case 1389:
									goto IL_f36f;
								case 438:
									goto IL_f382;
								case 606:
									goto IL_f3c1;
								case 297:
									goto IL_f3f0;
								case 1419:
									goto IL_f425;
								case 923:
									goto IL_f448;
								case 1713:
									goto IL_f45b;
								case 1647:
									goto IL_f48d;
								case 1594:
									goto IL_f4a0;
								case 198:
									goto IL_f4b3;
								case 787:
									goto IL_f4e5;
								case 346:
									goto IL_f521;
								case 314:
									goto IL_f553;
								case 510:
									goto IL_f563;
								case 479:
									goto IL_f59f;
								case 229:
									goto IL_f5de;
								case 1451:
									goto IL_f5ee;
								case 1695:
									goto IL_f62a;
								case 804:
									goto IL_f63d;
								case 697:
									goto IL_f64d;
								case 148:
									goto IL_f686;
								case 1682:
									goto IL_f6a9;
								case 601:
									goto IL_f6bc;
								case 1270:
									goto IL_f6ff;
								case 944:
									goto IL_f72e;
								case 277:
									goto IL_f763;
								case 537:
									goto IL_f786;
								case 567:
									goto IL_f7b8;
								case 366:
									goto IL_f7e7;
								case 835:
									goto IL_f826;
								case 32:
									goto IL_f849;
								case 768:
									goto IL_f8b6;
								case 1306:
									goto IL_f8f2;
								case 583:
									goto IL_f927;
								case 250:
									goto IL_f937;
								case 648:
									goto IL_f970;
								case 1692:
									goto IL_f9ac;
								case 117:
									goto IL_f9bf;
								case 1247:
									goto IL_f9d2;
								case 702:
									goto IL_fa04;
								case 322:
									goto IL_fa14;
								case 991:
									goto IL_fa27;
								case 501:
									goto IL_fa3a;
								case 455:
									goto IL_fa69;
								case 1479:
									goto IL_faa8;
								case 224:
									goto IL_fadb;
								case 532:
									goto IL_fb07;
								case 1722:
									goto IL_fb43;
								case 559:
									goto IL_fb82;
								case 236:
									goto IL_fb92;
								case 627:
									goto IL_fbce;
								case 630:
									goto IL_fc0d;
								case 1000:
									goto IL_fc1d;
								case 1082:
									goto IL_fc56;
								case 1297:
									goto IL_fc69;
								case 1663:
									goto IL_fc7c;
								case 355:
									goto IL_fc9c;
								case 808:
									goto IL_fccb;
								case 468:
									goto IL_fcde;
								case 1739:
									goto IL_fd11;
								case 1529:
									goto IL_fd40;
								case 347:
									goto IL_fd6f;
								case 1642:
									goto IL_fd82;
								case 228:
									goto IL_fd9f;
								case 1499:
									goto IL_fdb2;
								case 547:
									goto IL_fdee;
								case 136:
									goto IL_fe20;
								case 1472:
									goto IL_fe30;
								case 372:
									goto IL_fe6c;
								case 1555:
									goto IL_fe7f;
								case 1339:
									goto IL_fe8f;
								case 200:
									goto IL_fecb;
								case 860:
									goto IL_ff00;
								case 1439:
									goto IL_ff13;
								case 1168:
									goto IL_ff52;
								case 671:
									goto IL_ff84;
								case 203:
									goto IL_ffc3;
								case 1121:
									goto IL_fff9;
								case 653:
									goto IL_10028;
								case 1302:
									goto IL_10038;
								case 992:
									goto IL_1006b;
								case 1684:
									goto IL_1007e;
								case 1260:
									goto IL_100ad;
								case 1433:
									goto IL_100ec;
								case 30:
									goto IL_1010f;
								case 1190:
									goto IL_10132;
								case 668:
									goto IL_1016e;
								case 527:
									goto IL_10181;
								case 1637:
									goto IL_10191;
								case 1219:
									goto IL_101cd;
								case 1298:
									goto IL_101e0;
								case 61:
									goto IL_101ea;
								case 201:
									goto IL_10226;
								case 280:
									goto IL_10258;
								case 573:
									goto IL_10268;
								case 844:
									goto IL_102a4;
								case 1500:
									goto IL_102b7;
								case 68:
									goto IL_102c1;
								case 1344:
									continue;
								case 608:
									goto IL_1030e;
								case 1578:
									goto IL_1032a;
								case 282:
								case 492:
									goto IL_1037b;
								case 162:
									goto IL_10389;
								case 36:
									goto IL_1039f;
								case 1175:
									goto end_IL_1039f;
								}
								break;
								IL_6855:
								try
								{
									num7 = 22;
									int num3;
									num3 = 22;
									while (true)
									{
										switch ((num9 <= 85) ? 19 : 12)
										{
										case 23:
											goto end_IL_6856;
										case 12:
											if (num9 != 90)
											{
												num7 = 13;
												num3 = 13;
												goto case 13;
											}
											num9 += World.wf90;
											num7 = 15;
											num3 = 15;
											break;
										case 13:
											num7 = 18;
											num3 = 18;
											goto case 18;
										case 18:
											if (num9 != 95)
											{
												num7 = 0;
												num3 = 0;
												goto case 0;
											}
											num9 += World.wf95;
											num7 = 2;
											num3 = 2;
											break;
										case 0:
											num7 = 24;
											num3 = 24;
											goto case 24;
										case 19:
											num7 = 5;
											num3 = 5;
											goto case 5;
										case 5:
											switch (num9)
											{
											case 68:
												num9 += World.wf68;
												num7 = 4;
												num3 = 4;
												goto end_IL_6878;
											case 70:
												num9 += World.wf70;
												num7 = 7;
												num3 = 7;
												goto end_IL_6878;
											case 72:
												num9 += World.wf72;
												num7 = 20;
												num3 = 20;
												goto end_IL_6878;
											case 74:
												num9 += World.wf74;
												num7 = 1;
												num3 = 1;
												goto end_IL_6878;
											case 76:
												num9 += World.wf76;
												num7 = 10;
												num3 = 10;
												goto end_IL_6878;
											case 78:
												num9 += World.wf78;
												num7 = 6;
												num3 = 6;
												goto end_IL_6878;
											case 80:
												num9 += World.wf80;
												num7 = 21;
												num3 = 21;
												goto end_IL_6878;
											case 69:
											case 71:
											case 73:
											case 75:
											case 77:
											case 79:
												goto end_IL_6878;
											}
											num7 = 16;
											num3 = 16;
											goto case 16;
										case 16:
											num7 = 11;
											num3 = 11;
											goto case 11;
										case 11:
											if (num9 != 85)
											{
												num7 = 9;
												num3 = 9;
												goto case 9;
											}
											num9 += World.wf85;
											num7 = 25;
											num3 = 25;
											break;
										case 9:
											num7 = 14;
											num3 = 14;
											break;
										case 24:
											if (num9 != 100)
											{
												num7 = 3;
												num3 = 3;
												goto case 3;
											}
											num9 += World.wf100;
											num7 = 8;
											num3 = 8;
											break;
										case 3:
											num7 = 17;
											num3 = 17;
											break;
										case 1:
										case 2:
										case 4:
										case 6:
										case 7:
										case 8:
										case 10:
										case 14:
										case 15:
										case 17:
										case 20:
										case 21:
										case 25:
											break;
										default:
											continue;
											end_IL_6878:
											break;
										}
										物品属性_武功防御力增加New += num9;
										num7 = 23;
										num3 = 23;
										break;
									}
									end_IL_6856:;
								}
								catch
								{
								}
								goto IL_ceda;
								IL_3f08:
								if (text != null)
								{
									num7 = 813;
									num14 = 813;
									goto IL_3f3b;
								}
								goto IL_ceda;
								IL_3fd6:
								if (text == "049")
								{
									num7 = 594;
									num14 = 594;
									goto IL_4041;
								}
								goto IL_ceda;
								IL_3f3b:
								num7 = 1467;
								num14 = 1467;
								goto IL_3f4b;
								IL_3f4b:
								if (text != null)
								{
									num7 = 1475;
									num14 = 1475;
									goto IL_3f8e;
								}
								goto IL_ceda;
								IL_42fc:
								if (num8 <= 994796614)
								{
									num7 = 1632;
									num14 = 1632;
									goto IL_4674;
								}
								num7 = 965;
								num14 = 965;
								goto IL_5dae;
								IL_3f8e:
								num8 = Class3.smethod_0(text);
								num7 = 1296;
								num14 = 1296;
								goto IL_3fa5;
								IL_3fa5:
								if (num8 > 1815485202)
								{
									num7 = 1112;
									num14 = 1112;
									goto IL_3ffd;
								}
								num7 = 1690;
								num14 = 1690;
								goto IL_e88f;
								IL_4041:
								物品属性_追加弓无明暗矢 += num9;
								num7 = 649;
								num14 = 649;
								goto IL_ceda;
								IL_3ffd:
								num7 = 193;
								num14 = 193;
								goto IL_400d;
								IL_400d:
								if (num8 <= 3411215035u)
								{
									num7 = 194;
									num14 = 194;
									goto IL_4064;
								}
								num7 = 1492;
								num14 = 1492;
								goto IL_8e4c;
								IL_40a8:
								if (text == "081")
								{
									num7 = 962;
									num14 = 962;
									goto IL_4113;
								}
								goto IL_ceda;
								IL_4064:
								num7 = 137;
								num14 = 137;
								goto IL_4074;
								IL_4074:
								if (num8 <= 2275136958u)
								{
									num7 = 312;
									num14 = 312;
									goto IL_40cf;
								}
								num7 = 1119;
								num14 = 1119;
								goto IL_613c;
								IL_4113:
								物品属性_追加琴秋江夜泊 += num9;
								num7 = 642;
								num14 = 642;
								goto IL_ceda;
								IL_40cf:
								num7 = 1646;
								num14 = 1646;
								goto IL_40df;
								IL_40df:
								if (num8 <= 1949853249)
								{
									num7 = 1025;
									num14 = 1025;
									goto IL_4136;
								}
								num7 = 1551;
								num14 = 1551;
								goto IL_516f;
								IL_417a:
								if (num8 != 1422105279)
								{
									num7 = 44;
									num14 = 44;
									goto IL_41ec;
								}
								num7 = 1443;
								num14 = 1443;
								goto IL_4482;
								IL_4136:
								num7 = 173;
								num14 = 173;
								goto IL_4146;
								IL_4146:
								if (num8 <= 1898534654)
								{
									num7 = 389;
									num14 = 389;
									goto IL_41a8;
								}
								num7 = 431;
								num14 = 431;
								goto IL_4964;
								IL_41ec:
								num7 = 62;
								num14 = 62;
								goto IL_4609;
								IL_41a8:
								num7 = 1435;
								num14 = 1435;
								goto IL_41b8;
								IL_41b8:
								if (num8 <= 1865670964)
								{
									num7 = 363;
									num14 = 363;
									goto IL_41f9;
								}
								num7 = 1361;
								num14 = 1361;
								goto IL_4640;
								IL_4c89:
								if (num8 != 1337231446)
								{
									num7 = 477;
									num14 = 477;
									goto IL_5843;
								}
								num7 = 1738;
								num14 = 1738;
								goto IL_6170;
								IL_41f9:
								num7 = 822;
								num14 = 822;
								goto IL_4209;
								IL_4209:
								if (num8 <= 1832262821)
								{
									num7 = 586;
									num14 = 586;
									goto IL_4260;
								}
								num7 = 1759;
								num14 = 1759;
								goto IL_444e;
								IL_49ef:
								num7 = 301;
								num14 = 301;
								goto IL_481e;
								IL_4260:
								num7 = 119;
								num14 = 119;
								goto IL_426a;
								IL_426a:
								if (num8 != 1815632297)
								{
									num7 = 133;
									num14 = 133;
									goto IL_42bb;
								}
								bool flag22;
								flag22 = (text == "129");
								num7 = 272;
								num14 = 272;
								return;
								IL_481e:
								if (num8 != 872124261)
								{
									num7 = 1308;
									num14 = 1308;
									goto IL_4998;
								}
								num7 = 1310;
								num14 = 1310;
								goto IL_5aa0;
								IL_42bb:
								num7 = 607;
								num14 = 607;
								goto IL_42cb;
								IL_42cb:
								if (num8 != 1832262821)
								{
									num7 = 1144;
									num14 = 1144;
									goto IL_4333;
								}
								num7 = 311;
								num14 = 311;
								goto IL_4379;
								IL_4ad5:
								if (num8 <= 961241376)
								{
									num7 = 239;
									num14 = 239;
									goto IL_49ef;
								}
								num7 = 1365;
								num14 = 1365;
								goto IL_54c9;
								IL_4333:
								num7 = 433;
								num14 = 433;
								goto IL_5f46;
								IL_4482:
								if (text == "031")
								{
									num7 = 416;
									num14 = 416;
									goto IL_44f4;
								}
								goto IL_ceda;
								IL_4379:
								if (text == "110")
								{
									num7 = 1640;
									num14 = 1640;
									goto IL_43d4;
								}
								goto IL_4404;
								IL_5843:
								num7 = 1395;
								num14 = 1395;
								goto IL_5396;
								IL_43d4:
								物品属性_追加刀流光乱舞 += num9;
								物品属性_追加韩流光乱舞 += num9;
								num7 = 216;
								num14 = 216;
								goto IL_4404;
								IL_4404:
								num7 = 638;
								num14 = 638;
								return;
								IL_4346:
								物品属性_追加升天一护身罡气 += num9;
								物品属性_追加谭护身罡气 += num9;
								num7 = 430;
								num14 = 430;
								goto IL_ceda;
								IL_4417:
								if (text == "025")
								{
									num7 = 279;
									num14 = 279;
									goto IL_4346;
								}
								goto IL_ceda;
								IL_444e:
								if (num8 != 1864979416)
								{
									num7 = 728;
									num14 = 728;
									goto IL_44a9;
								}
								num7 = 743;
								num14 = 743;
								goto IL_457b;
								IL_44f4:
								物品属性_追加枪运气疗伤 += num9;
								num7 = 873;
								num14 = 873;
								goto IL_ceda;
								IL_44a9:
								num7 = 792;
								num14 = 792;
								goto IL_44b9;
								IL_44b9:
								if (num8 != 1865670964)
								{
									num7 = 557;
									num14 = 557;
									goto IL_4517;
								}
								bool flag33;
								flag33 = (text == "108");
								num7 = 69;
								num14 = 69;
								return;
								IL_459f:
								if (num8 <= 1438735803)
								{
									num7 = 1556;
									num14 = 1556;
									goto IL_47ca;
								}
								num7 = 1294;
								num14 = 1294;
								goto IL_4b1f;
								IL_4517:
								num7 = 1547;
								num14 = 1547;
								goto IL_5f46;
								IL_4998:
								num7 = 1574;
								num14 = 1574;
								goto IL_4a53;
								IL_513c:
								物品属性_追加刀力劈华山 += num9;
								物品属性_追加韩力劈华山 += num9;
								num7 = 844;
								num14 = 844;
								goto IL_102a4;
								IL_457b:
								if (text == "140")
								{
									num7 = 1633;
									num14 = 1633;
									goto IL_45d6;
								}
								goto IL_45f6;
								IL_47ca:
								num7 = 463;
								num14 = 463;
								goto IL_46d8;
								IL_45d6:
								物品属性_追加弓致命绝杀 += num9;
								num7 = 1564;
								num14 = 1564;
								goto IL_45f6;
								IL_45f6:
								num7 = 1212;
								num14 = 1212;
								return;
								IL_4441:
								num7 = 28;
								num14 = 28;
								goto IL_ceda;
								IL_4640:
								if (num8 <= 1882448583)
								{
									num7 = 970;
									num14 = 970;
									goto IL_4687;
								}
								num7 = 1234;
								num14 = 1234;
								goto IL_47dd;
								IL_46d8:
								if (num8 != 1438044255)
								{
									num7 = 1208;
									num14 = 1208;
									goto IL_475d;
								}
								num7 = 1244;
								num14 = 1244;
								goto IL_4b79;
								IL_4687:
								num7 = 1187;
								num14 = 1187;
								goto IL_4697;
								IL_4697:
								if (num8 != 1881757035)
								{
									num7 = 1565;
									num14 = 1565;
									goto IL_470c;
								}
								bool flag42;
								flag42 = (text == "141");
								num7 = 1084;
								num14 = 1084;
								return;
								IL_475d:
								num7 = 1101;
								num14 = 1101;
								goto IL_4780;
								IL_470c:
								num7 = 717;
								num14 = 717;
								goto IL_471c;
								IL_471c:
								if (num8 != 1882448583)
								{
									num7 = 637;
									num14 = 637;
									goto IL_476d;
								}
								bool flag43;
								flag43 = (text == "109");
								num7 = 1351;
								num14 = 1351;
								return;
								IL_570f:
								num7 = 435;
								num14 = 435;
								goto IL_ceda;
								IL_476d:
								num7 = 1256;
								num14 = 1256;
								goto IL_5f46;
								IL_491a:
								num7 = 1371;
								num14 = 1371;
								goto IL_ceda;
								IL_4780:
								if (num8 != 1438735803)
								{
									num7 = 331;
									num14 = 331;
									goto IL_491a;
								}
								num7 = 740;
								num14 = 740;
								goto IL_48f0;
								IL_8bb7:
								num7 = 127;
								num14 = 127;
								goto IL_6f68;
								IL_47dd:
								if (num8 != 1882889868)
								{
									num7 = 876;
									num14 = 876;
									goto IL_4855;
								}
								bool flag44;
								flag44 = (text == "139");
								num7 = 1595;
								num14 = 1595;
								return;
								IL_4f40:
								if (text == "320")
								{
									num7 = 1749;
									num14 = 1749;
									goto IL_4fa2;
								}
								goto IL_ceda;
								IL_4855:
								num7 = 767;
								num14 = 767;
								goto IL_4865;
								IL_4865:
								if (num8 != 1898534654)
								{
									num7 = 177;
									num14 = 177;
									goto IL_48dd;
								}
								bool flag45;
								flag45 = (text == "142");
								num7 = 343;
								num14 = 343;
								return;
								IL_6f68:
								if (num8 <= 1096595161)
								{
									num7 = 1355;
									num14 = 1355;
									goto IL_7a19;
								}
								num7 = 1758;
								num14 = 1758;
								goto IL_b62a;
								IL_48dd:
								num7 = 857;
								num14 = 857;
								goto IL_5f46;
								IL_4cd3:
								物品属性_追加弓锐利之箭 += num9;
								num7 = 1177;
								num14 = 1177;
								goto IL_ceda;
								IL_48f0:
								if (text == "048")
								{
									num7 = 266;
									num14 = 266;
									goto IL_4cd3;
								}
								goto IL_ceda;
								IL_4609:
								if (num8 != 1422252374)
								{
									num7 = 243;
									num14 = 243;
									goto IL_4441;
								}
								num7 = 191;
								num14 = 191;
								goto IL_4417;
								IL_4964:
								if (num8 <= 1916298011)
								{
									num7 = 490;
									num14 = 490;
									goto IL_49ab;
								}
								num7 = 307;
								num14 = 307;
								goto IL_4cf6;
								IL_4e82:
								num7 = 1746;
								num14 = 1746;
								goto IL_ceda;
								IL_49ab:
								num7 = 1456;
								num14 = 1456;
								goto IL_49bb;
								IL_49bb:
								if (num8 <= 1899667487)
								{
									num7 = 1243;
									num14 = 1243;
									goto IL_4a02;
								}
								num7 = 1347;
								num14 = 1347;
								goto IL_4ba0;
								IL_4fa2:
								物品属性_追加剑乘胜追击 += num9;
								num7 = 1513;
								num14 = 1513;
								goto IL_ceda;
								IL_4a02:
								num7 = 929;
								num14 = 929;
								goto IL_4a12;
								IL_4a12:
								if (num8 != 1899520392)
								{
									num7 = 540;
									num14 = 540;
									goto IL_4a8a;
								}
								bool flag46;
								flag46 = (text == "122");
								num7 = 1056;
								num14 = 1056;
								return;
								IL_4a53:
								if (num8 != 961241376)
								{
									num7 = 295;
									num14 = 295;
									goto IL_4e82;
								}
								num7 = 626;
								num14 = 626;
								goto IL_4f40;
								IL_4a8a:
								num7 = 104;
								num14 = 104;
								goto IL_4a94;
								IL_4a94:
								if (num8 != 1899667487)
								{
									num7 = 1612;
									num14 = 1612;
									goto IL_4b0c;
								}
								bool flag2;
								flag2 = (text == "138");
								num7 = 440;
								num14 = 440;
								return;
								IL_5396:
								if (num8 != 1338070089)
								{
									num7 = 1689;
									num14 = 1689;
									goto IL_570f;
								}
								num7 = 619;
								num14 = 619;
								goto IL_588a;
								IL_4b0c:
								num7 = 730;
								num14 = 730;
								goto IL_5f46;
								IL_4cc0:
								num7 = 1216;
								num14 = 1216;
								goto IL_4c3f;
								IL_4b1f:
								if (num8 != 1438882898)
								{
									num7 = 732;
									num14 = 732;
									goto IL_4cc0;
								}
								num7 = 1138;
								num14 = 1138;
								goto IL_4eb9;
								IL_4b56:
								物品属性_追加琴战马奔腾 += num9;
								num7 = 1286;
								num14 = 1286;
								goto IL_ceda;
								IL_4ba0:
								if (num8 != 1915312273)
								{
									num7 = 502;
									num14 = 502;
									goto IL_4bf4;
								}
								bool flag3;
								flag3 = (text == "143");
								num7 = 199;
								num14 = 199;
								return;
								IL_4c3f:
								if (num8 != 1439029993)
								{
									num7 = 1105;
									num14 = 1105;
									goto IL_4d2a;
								}
								num7 = 1501;
								num14 = 1501;
								goto IL_4d8e;
								IL_4bf4:
								num7 = 562;
								num14 = 562;
								goto IL_4c04;
								IL_4c04:
								if (num8 != 1916298011)
								{
									num7 = 745;
									num14 = 745;
									goto IL_4c76;
								}
								bool flag4;
								flag4 = (text == "123");
								num7 = 38;
								num14 = 38;
								return;
								IL_4d2a:
								num7 = 917;
								num14 = 917;
								goto IL_ceda;
								IL_4c76:
								num7 = 146;
								num14 = 146;
								goto IL_5f46;
								IL_56dc:
								物品属性_追加剑冲冠一怒 += num9;
								物品属性_追加谭冲冠一怒 += num9;
								num7 = 981;
								num14 = 981;
								goto IL_ceda;
								IL_588a:
								if (text == "042")
								{
									num7 = 330;
									num14 = 330;
									goto IL_5d8b;
								}
								goto IL_ceda;
								IL_4b79:
								if (text == "080")
								{
									num7 = 899;
									num14 = 899;
									goto IL_4b56;
								}
								goto IL_ceda;
								IL_4cf6:
								if (num8 <= 1933075630)
								{
									num7 = 1420;
									num14 = 1420;
									goto IL_4d3d;
								}
								num7 = 853;
								num14 = 853;
								goto IL_4f67;
								IL_4d8e:
								if (text == "024")
								{
									num7 = 1254;
									num14 = 1254;
									goto IL_4dfc;
								}
								goto IL_ceda;
								IL_4d3d:
								num7 = 1491;
								num14 = 1491;
								goto IL_4d4d;
								IL_4d4d:
								if (num8 != 1932089892)
								{
									num7 = 685;
									num14 = 685;
									goto IL_4db5;
								}
								bool flag5;
								flag5 = (text == "144");
								num7 = 182;
								num14 = 182;
								return;
								IL_4dfc:
								物品属性_追加刀狂风万破 += num9;
								物品属性_追加剑狂风万破 += num9;
								物品属性_追加枪狂风万破 += num9;
								物品属性_追加弓狂风万破 += num9;
								物品属性_追加韩狂风万破 += num9;
								物品属性_追加谭狂风万破 += num9;
								num7 = 762;
								num14 = 762;
								goto IL_ceda;
								IL_4db5:
								num7 = 1349;
								num14 = 1349;
								goto IL_4dc5;
								IL_4dc5:
								if (num8 != 1933075630)
								{
									num7 = 1661;
									num14 = 1661;
									goto IL_4e6f;
								}
								num7 = 694;
								num14 = 694;
								goto IL_4e95;
								IL_4eb9:
								if (text == "032")
								{
									num7 = 1683;
									num14 = 1683;
									goto IL_50e9;
								}
								goto IL_ceda;
								IL_4e6f:
								num7 = 1054;
								num14 = 1054;
								goto IL_5f46;
								IL_54c9:
								if (num8 != 978018995)
								{
									num7 = 591;
									num14 = 591;
									goto IL_5383;
								}
								num7 = 1071;
								num14 = 1071;
								goto IL_5b05;
								IL_4e95:
								if (text == "120")
								{
									num7 = 1374;
									num14 = 1374;
									goto IL_4ee3;
								}
								goto IL_4f03;
								IL_50e9:
								物品属性_追加刀连环飞舞 += num9;
								物品属性_追加剑连环飞舞 += num9;
								物品属性_追加枪连环飞舞 += num9;
								物品属性_追加刺连环飞舞 += num9;
								num7 = 371;
								num14 = 371;
								goto IL_ceda;
								IL_4ee3:
								物品属性_追加剑无坚不摧 += num9;
								num7 = 902;
								num14 = 902;
								goto IL_4f03;
								IL_4f03:
								num7 = 986;
								num14 = 986;
								return;
								IL_5aa0:
								if (text == "280")
								{
									num7 = 65;
									num14 = 65;
									goto IL_56dc;
								}
								goto IL_ceda;
								IL_6790:
								if (num8 <= 1112387042)
								{
									num7 = 837;
									num14 = 837;
									goto IL_8bb7;
								}
								num7 = 1193;
								num14 = 1193;
								goto IL_d7b8;
								IL_4f67:
								if (num8 != 1948867511)
								{
									num7 = 123;
									num14 = 123;
									goto IL_4fc5;
								}
								bool flag6;
								flag6 = (text == "145");
								num7 = 613;
								num14 = 613;
								return;
								IL_452a:
								if (text == "250")
								{
									num7 = 308;
									num14 = 308;
									goto IL_513c;
								}
								goto IL_102a4;
								IL_4fc5:
								num7 = 113;
								num14 = 113;
								goto IL_4fcf;
								IL_4fcf:
								if (num8 != 1949706154)
								{
									num7 = 132;
									num14 = 132;
									goto IL_5023;
								}
								bool flag7;
								flag7 = (text == "119");
								num7 = 1584;
								num14 = 1584;
								return;
								IL_3e62:
								switch (num9)
								{
								default:
									num7 = 833;
									break;
								case 10:
									num9 += World.int_13;
									num7 = 848;
									break;
								case 11:
									num9 += World.int_12;
									num7 = 548;
									break;
								case 12:
									num9 += World.int_11;
									num7 = 821;
									break;
								case 13:
									num9 += World.int_10;
									num7 = 972;
									break;
								case 14:
									num9 += World.int_9;
									num7 = 1509;
									break;
								case 15:
									num9 += World.int_8;
									num7 = 525;
									break;
								}
								goto IL_0607;
								IL_5023:
								num7 = 720;
								num14 = 720;
								goto IL_5033;
								IL_5033:
								if (num8 != 1949853249)
								{
									num7 = 1573;
									num14 = 1573;
									goto IL_5097;
								}
								bool flag8;
								flag8 = (text == "121");
								num7 = 1299;
								num14 = 1299;
								return;
								IL_519d:
								if (num8 <= 1455660517)
								{
									num7 = 1102;
									num14 = 1102;
									goto IL_5215;
								}
								num7 = 1558;
								num14 = 1558;
								goto IL_5685;
								IL_5097:
								num7 = 971;
								num14 = 971;
								goto IL_5f46;
								IL_5500:
								if (num8 != 994796614)
								{
									num7 = 1067;
									num14 = 1067;
									goto IL_56c9;
								}
								num7 = 636;
								num14 = 636;
								goto IL_57bf;
								IL_50aa:
								num7 = 2;
								num14 = 2;
								goto IL_519d;
								IL_50b5:
								if (num8 <= 1471452398)
								{
									num7 = 725;
									num14 = 725;
									goto IL_50aa;
								}
								num7 = 1634;
								num14 = 1634;
								goto IL_5bda;
								IL_4674:
								num7 = 924;
								num14 = 924;
								goto IL_4ad5;
								IL_516f:
								if (num8 <= 2000186106)
								{
									num7 = 35;
									num14 = 35;
									goto IL_51d1;
								}
								num7 = 1516;
								num14 = 1516;
								goto IL_5856;
								IL_5215:
								num7 = 699;
								num14 = 699;
								goto IL_5537;
								IL_51d1:
								num7 = 329;
								num14 = 329;
								goto IL_51e1;
								IL_51e1:
								if (num8 <= 1966630868)
								{
									num7 = 1277;
									num14 = 1277;
									goto IL_5228;
								}
								num7 = 1628;
								num14 = 1628;
								goto IL_5565;
								IL_56c9:
								num7 = 832;
								num14 = 832;
								goto IL_ceda;
								IL_5228:
								num7 = 1667;
								num14 = 1667;
								goto IL_5238;
								IL_5238:
								if (num8 <= 1965645130)
								{
									num7 = 94;
									num14 = 94;
									goto IL_5287;
								}
								num7 = 1424;
								num14 = 1424;
								goto IL_53da;
								IL_52d8:
								if (num8 != 1455660517)
								{
									num7 = 233;
									num14 = 233;
									goto IL_535d;
								}
								num7 = 226;
								num14 = 226;
								goto IL_541b;
								IL_5287:
								num7 = 1527;
								num14 = 1527;
								goto IL_5297;
								IL_5297:
								if (num8 != 1950000344)
								{
									num7 = 891;
									num14 = 891;
									goto IL_530c;
								}
								bool flag9;
								flag9 = (text == "135");
								num7 = 1288;
								num14 = 1288;
								return;
								IL_535d:
								num7 = 375;
								num14 = 375;
								goto IL_ceda;
								IL_530c:
								num7 = 373;
								num14 = 373;
								goto IL_531c;
								IL_531c:
								if (num8 != 1965645130)
								{
									num7 = 165;
									num14 = 165;
									goto IL_5370;
								}
								bool flag10;
								flag10 = (text == "146");
								num7 = 1252;
								num14 = 1252;
								return;
								IL_541b:
								if (text == "033")
								{
									num7 = 1155;
									num14 = 1155;
									goto IL_5493;
								}
								goto IL_ceda;
								IL_5370:
								num7 = 716;
								num14 = 716;
								goto IL_5f46;
								IL_58f8:
								物品属性_追加升天三火凤临朝 += num9;
								num7 = 0;
								num14 = 0;
								goto IL_ceda;
								IL_7a19:
								num7 = 496;
								num14 = 496;
								goto IL_7b98;
								IL_57bf:
								if (text == "322")
								{
									num7 = 1489;
									num14 = 1489;
									goto IL_58f8;
								}
								goto IL_ceda;
								IL_53da:
								if (num8 != 1966483773)
								{
									num7 = 352;
									num14 = 352;
									goto IL_5442;
								}
								bool flag11;
								flag11 = (text == "118");
								num7 = 958;
								num14 = 958;
								return;
								IL_5493:
								物品属性_追加升天三怒意之火 += num9;
								num7 = 1721;
								num14 = 1721;
								goto IL_ceda;
								IL_5442:
								num7 = 963;
								num14 = 963;
								goto IL_5452;
								IL_5452:
								if (num8 != 1966630868)
								{
									num7 = 1200;
									num14 = 1200;
									goto IL_54b6;
								}
								bool flag12;
								flag12 = (text == "126");
								num7 = 1665;
								num14 = 1665;
								return;
								IL_5599:
								if (text == "083")
								{
									num7 = 1005;
									num14 = 1005;
									goto IL_5611;
								}
								goto IL_ceda;
								IL_54b6:
								num7 = 1601;
								num14 = 1601;
								goto IL_5f46;
								IL_5d8b:
								物品属性_追加弓凝神聚气 += num9;
								num7 = 1159;
								num14 = 1159;
								goto IL_ceda;
								IL_6170:
								if (!(text == "090"))
								{
									num7 = 949;
									num14 = 949;
									goto IL_63f6;
								}
								goto IL_ceda;
								IL_53cd:
								num7 = 15;
								num14 = 15;
								goto IL_52d8;
								IL_5565:
								if (num8 <= 1982422749)
								{
									num7 = 342;
									num14 = 342;
									goto IL_55c0;
								}
								num7 = 231;
								num14 = 231;
								goto IL_5722;
								IL_5611:
								物品属性_追加琴阳关三叠 += num9;
								num7 = 1002;
								num14 = 1002;
								goto IL_ceda;
								IL_55c0:
								num7 = 1447;
								num14 = 1447;
								goto IL_55d0;
								IL_55d0:
								if (num8 != 1966777963)
								{
									num7 = 1755;
									num14 = 1755;
									goto IL_5634;
								}
								bool flag13;
								flag13 = (text == "134");
								num7 = 1653;
								num14 = 1653;
								return;
								IL_5685:
								if (num8 != 1455807612)
								{
									num7 = 1481;
									num14 = 1481;
									goto IL_5763;
								}
								num7 = 1375;
								num14 = 1375;
								goto IL_5a25;
								IL_5634:
								num7 = 1412;
								num14 = 1412;
								goto IL_5644;
								IL_5644:
								if (num8 != 1982422749)
								{
									num7 = 1378;
									num14 = 1378;
									goto IL_56bc;
								}
								bool flag14;
								flag14 = (text == "147");
								num7 = 584;
								num14 = 584;
								return;
								IL_5763:
								num7 = 4;
								num14 = 4;
								goto IL_580f;
								IL_56bc:
								num7 = 59;
								num14 = 59;
								goto IL_5f46;
								IL_580f:
								if (num8 != 1471452398)
								{
									num7 = 1196;
									num14 = 1196;
									goto IL_57fc;
								}
								num7 = 1304;
								num14 = 1304;
								goto IL_5c0b;
								IL_5b05:
								if (text == "321")
								{
									num7 = 1431;
									num14 = 1431;
									goto IL_5c6c;
								}
								goto IL_ceda;
								IL_dbca:
								num7 = 1135;
								num14 = 1135;
								goto IL_a5aa;
								IL_5722:
								if (num8 != 1983555582)
								{
									num7 = 1542;
									num14 = 1542;
									goto IL_576e;
								}
								bool flag15;
								flag15 = (text == "137");
								num7 = 1670;
								num14 = 1670;
								return;
								IL_5c6c:
								物品属性_追加升天二天地同寿 += num9;
								num7 = 1422;
								num14 = 1422;
								goto IL_ceda;
								IL_576e:
								num7 = 1123;
								num14 = 1123;
								goto IL_577e;
								IL_577e:
								if (num8 != 2000186106)
								{
									num7 = 1367;
									num14 = 1367;
									goto IL_57e9;
								}
								bool flag16;
								flag16 = (text == "124");
								num7 = 774;
								num14 = 774;
								return;
								IL_4be1:
								num7 = 545;
								num14 = 545;
								goto IL_4c89;
								IL_57e9:
								num7 = 739;
								num14 = 739;
								goto IL_5f46;
								IL_5c0b:
								if (!(text == "098"))
								{
									num7 = 1631;
									num14 = 1631;
									goto IL_5a4c;
								}
								goto IL_ceda;
								IL_57fc:
								num7 = 695;
								num14 = 695;
								goto IL_ceda;
								IL_5537:
								if (num8 != 1454821874)
								{
									num7 = 362;
									num14 = 362;
									goto IL_53cd;
								}
								num7 = 56;
								num14 = 56;
								goto IL_5599;
								IL_5856:
								if (num8 <= 2033888439)
								{
									num7 = 1444;
									num14 = 1444;
									goto IL_58b4;
								}
								num7 = 1585;
								num14 = 1585;
								goto IL_5c38;
								IL_5dae:
								if (num8 <= 1011574233)
								{
									num7 = 748;
									num14 = 748;
									goto IL_6095;
								}
								num7 = 578;
								num14 = 578;
								goto IL_6de9;
								IL_58b4:
								num7 = 1211;
								num14 = 1211;
								goto IL_58c4;
								IL_58c4:
								if (num8 <= 2016963725)
								{
									num7 = 357;
									num14 = 357;
									goto IL_5913;
								}
								num7 = 376;
								num14 = 376;
								goto IL_5a5f;
								IL_63f6:
								num7 = 1311;
								num14 = 1311;
								goto IL_ceda;
								IL_5913:
								num7 = 800;
								num14 = 800;
								goto IL_5923;
								IL_5923:
								if (num8 != 2000333201)
								{
									num7 = 103;
									num14 = 103;
									goto IL_5971;
								}
								bool flag17;
								flag17 = (text == "136");
								num7 = 1554;
								num14 = 1554;
								return;
								IL_ab8c:
								num7 = 1415;
								num14 = 1415;
								goto IL_ceda;
								IL_5971:
								num7 = 675;
								num14 = 675;
								goto IL_5981;
								IL_5981:
								if (num8 != 2016963725)
								{
									num7 = 1111;
									num14 = 1111;
									goto IL_59ef;
								}
								bool flag18;
								flag18 = (text == "125");
								num7 = 996;
								num14 = 996;
								return;
								IL_5383:
								num7 = 190;
								num14 = 190;
								goto IL_5500;
								IL_59ef:
								num7 = 1469;
								num14 = 1469;
								goto IL_5f46;
								IL_5bda:
								if (num8 <= 1472585231)
								{
									num7 = 22;
									num14 = 22;
									goto IL_5b42;
								}
								num7 = 933;
								num14 = 933;
								goto IL_60cf;
								IL_5a02:
								物品属性_追加剑破天一剑 += num9;
								num7 = 571;
								num14 = 571;
								goto IL_ceda;
								IL_5a25:
								if (text == "023")
								{
									num7 = 1305;
									num14 = 1305;
									goto IL_5a02;
								}
								goto IL_ceda;
								IL_5a5f:
								if (num8 != 2017110820)
								{
									num7 = 1504;
									num14 = 1504;
									goto IL_5ac4;
								}
								bool flag19;
								flag19 = (text == "131");
								num7 = 299;
								num14 = 299;
								return;
								IL_6095:
								num7 = 781;
								num14 = 781;
								goto IL_5f59;
								IL_5ac4:
								num7 = 550;
								num14 = 550;
								goto IL_5ad4;
								IL_5ad4:
								if (num8 != 2033888439)
								{
									num7 = 499;
									num14 = 499;
									goto IL_5b2f;
								}
								num7 = 508;
								num14 = 508;
								goto IL_5b52;
								IL_5b76:
								if (num8 != 1471599493)
								{
									num7 = 1225;
									num14 = 1225;
									goto IL_5de5;
								}
								num7 = 1321;
								num14 = 1321;
								goto IL_5f1f;
								IL_5b2f:
								num7 = 1461;
								num14 = 1461;
								goto IL_5f46;
								IL_7b98:
								if (num8 != 1096448066)
								{
									num7 = 269;
									num14 = 269;
									goto IL_952d;
								}
								num7 = 1478;
								num14 = 1478;
								goto IL_a71b;
								IL_5b52:
								if (text == "130")
								{
									num7 = 1567;
									num14 = 1567;
									goto IL_5bad;
								}
								goto IL_5bc7;
								IL_5de5:
								num7 = 92;
								num14 = 92;
								goto IL_5ce0;
								IL_5bad:
								物品属性_追加枪末日狂舞 += num9;
								num7 = 52;
								num14 = 52;
								goto IL_5bc7;
								IL_5bc7:
								num7 = 506;
								num14 = 506;
								return;
								IL_5b42:
								num7 = 325;
								num14 = 325;
								goto IL_5b76;
								IL_5a4c:
								num7 = 1697;
								num14 = 1697;
								goto IL_ceda;
								IL_5c38:
								if (num8 <= 2067443677)
								{
									num7 = 1747;
									num14 = 1747;
									goto IL_5c8f;
								}
								num7 = 742;
								num14 = 742;
								goto IL_5df2;
								IL_5ce0:
								if (num8 != 1472585231)
								{
									num7 = 942;
									num14 = 942;
									goto IL_5d65;
								}
								num7 = 1470;
								num14 = 1470;
								goto IL_5e26;
								IL_5c8f:
								num7 = 1391;
								num14 = 1391;
								goto IL_5c9f;
								IL_5c9f:
								if (num8 != 2050666058)
								{
									num7 = 1022;
									num14 = 1022;
									goto IL_5d14;
								}
								bool flag20;
								flag20 = (text == "133");
								num7 = 1490;
								num14 = 1490;
								return;
								IL_5d65:
								num7 = 1274;
								num14 = 1274;
								goto IL_ceda;
								IL_5d14:
								num7 = 1357;
								num14 = 1357;
								goto IL_5d24;
								IL_5d24:
								if (num8 != 2067443677)
								{
									num7 = 519;
									num14 = 519;
									goto IL_5d78;
								}
								bool flag21;
								flag21 = (text == "132");
								num7 = 966;
								num14 = 966;
								return;
								IL_5e26:
								if (text == "022")
								{
									num7 = 511;
									num14 = 511;
									goto IL_5e8b;
								}
								goto IL_ceda;
								IL_5d78:
								num7 = 974;
								num14 = 974;
								goto IL_5f46;
								IL_62a1:
								num7 = 9;
								num14 = 9;
								return;
								IL_7610:
								if (num8 != 1354009065)
								{
									num7 = 1345;
									num14 = 1345;
									goto IL_712a;
								}
								num7 = 398;
								num14 = 398;
								goto IL_82ce;
								IL_6f06:
								if (num8 != 1011574233)
								{
									num7 = 409;
									num14 = 409;
									goto IL_62a1;
								}
								num7 = 849;
								num14 = 849;
								goto IL_6349;
								IL_5df2:
								if (num8 != 2241581720u)
								{
									num7 = 776;
									num14 = 776;
									goto IL_5e4d;
								}
								num7 = 658;
								num14 = 658;
								goto IL_60a8;
								IL_5e8b:
								物品属性_追加刀连环飞舞 += num9;
								物品属性_追加剑连环飞舞 += num9;
								物品属性_追加枪连环飞舞 += num9;
								物品属性_追加刺连环飞舞 += num9;
								num7 = 880;
								num14 = 880;
								goto IL_ceda;
								IL_5e4d:
								num7 = 422;
								num14 = 422;
								goto IL_5e5d;
								IL_5e5d:
								if (num8 != 2258359339u)
								{
									num7 = 95;
									num14 = 95;
									goto IL_5ede;
								}
								num7 = 535;
								num14 = 535;
								goto IL_602b;
								IL_5f1f:
								if (text == "082")
								{
									num7 = 840;
									num14 = 840;
									goto IL_5fa8;
								}
								goto IL_ceda;
								IL_5ede:
								num7 = 1390;
								num14 = 1390;
								goto IL_5eee;
								IL_5eee:
								if (num8 != 2275136958u)
								{
									num7 = 256;
									num14 = 256;
									goto IL_5f46;
								}
								num7 = 664;
								num14 = 664;
								goto IL_5f84;
								IL_5fa8:
								物品属性_追加琴清心普善 += num9;
								num7 = 1672;
								num14 = 1672;
								goto IL_ceda;
								IL_5f46:
								num7 = 935;
								num14 = 935;
								return;
								IL_5f59:
								if (num8 != 995782352)
								{
									num7 = 80;
									num14 = 80;
									goto IL_6576;
								}
								num7 = 88;
								num14 = 88;
								goto IL_9feb;
								IL_5f84:
								if (text == "601")
								{
									num7 = 777;
									num14 = 777;
									goto IL_5fcb;
								}
								goto IL_5feb;
								IL_60cf:
								if (num8 != 1472732326)
								{
									num7 = 724;
									num14 = 724;
									goto IL_7a5f;
								}
								num7 = 977;
								num14 = 977;
								goto IL_659c;
								IL_5fcb:
								物品属性_追加升天二天魔护体 += num9;
								num7 = 886;
								num14 = 886;
								goto IL_5feb;
								IL_5feb:
								num7 = 505;
								num14 = 505;
								return;
								IL_952d:
								num7 = 43;
								num14 = 43;
								goto IL_8d9b;
								IL_602b:
								if (text == "602")
								{
									num7 = 895;
									num14 = 895;
									goto IL_6062;
								}
								goto IL_6082;
								IL_6349:
								if (!(text == "323"))
								{
									num7 = 956;
									num14 = 956;
									goto IL_65ed;
								}
								goto IL_777e;
								IL_6062:
								物品属性_追加升天三内息行心 += num9;
								num7 = 383;
								num14 = 383;
								goto IL_6082;
								IL_6082:
								num7 = 360;
								num14 = 360;
								return;
								IL_6576:
								num7 = 223;
								num14 = 223;
								goto IL_6f06;
								IL_60a8:
								if (!(text == "603"))
								{
									num7 = 847;
									num14 = 847;
									goto IL_6106;
								}
								goto IL_6119;
								IL_7a5f:
								num7 = 1752;
								num14 = 1752;
								goto IL_61d8;
								IL_6106:
								num7 = 213;
								num14 = 213;
								goto IL_ceda;
								IL_af07:
								if (num8 != 1129164661)
								{
									num7 = 1576;
									num14 = 1576;
									goto IL_dbca;
								}
								num7 = 1306;
								num14 = 1306;
								goto IL_f8f2;
								IL_613c:
								if (num8 <= 3118500826u)
								{
									num7 = 932;
									num14 = 932;
									goto IL_619d;
								}
								num7 = 242;
								num14 = 242;
								goto IL_7a72;
								IL_61d8:
								if (num8 != 1488230017)
								{
									num7 = 97;
									num14 = 97;
									goto IL_624a;
								}
								num7 = 866;
								num14 = 866;
								goto IL_646d;
								IL_619d:
								num7 = 998;
								num14 = 998;
								goto IL_61ad;
								IL_61ad:
								if (num8 > 2934094112u)
								{
									num7 = 96;
									num14 = 96;
									goto IL_6206;
								}
								num7 = 260;
								num14 = 260;
								goto IL_6f3d;
								IL_624a:
								num7 = 1505;
								num14 = 1505;
								goto IL_66c3;
								IL_6206:
								num7 = 551;
								num14 = 551;
								goto IL_6216;
								IL_6216:
								if (num8 <= 2984279874u)
								{
									num7 = 1539;
									num14 = 1539;
									goto IL_625d;
								}
								num7 = 1625;
								num14 = 1625;
								goto IL_66fa;
								IL_9feb:
								if (text == "342")
								{
									num7 = 410;
									num14 = 410;
									goto IL_83c4;
								}
								goto IL_6c5c;
								IL_625d:
								num7 = 753;
								num14 = 753;
								goto IL_626d;
								IL_626d:
								if (num8 <= 2950871731u)
								{
									num7 = 465;
									num14 = 465;
									goto IL_62ae;
								}
								num7 = 1760;
								num14 = 1760;
								goto IL_64d0;
								IL_7709:
								if (num8 != 1354156160)
								{
									num7 = 131;
									num14 = 131;
									goto IL_94b2;
								}
								num7 = 575;
								num14 = 575;
								goto IL_891b;
								IL_62ae:
								num7 = 1537;
								num14 = 1537;
								goto IL_62be;
								IL_62be:
								if (num8 != 2950724636u)
								{
									num7 = 663;
									num14 = 663;
									goto IL_6305;
								}
								num7 = 367;
								num14 = 367;
								goto IL_6446;
								IL_83c4:
								物品属性_追加升天三天外三矢 += num9;
								num7 = 1109;
								num14 = 1109;
								goto IL_6c5c;
								IL_6305:
								num7 = 1180;
								num14 = 1180;
								goto IL_6315;
								IL_6315:
								if (num8 != 2950871731u)
								{
									num7 = 1664;
									num14 = 1664;
									goto IL_6376;
								}
								num7 = 1264;
								num14 = 1264;
								goto IL_63cc;
								IL_72b8:
								num7 = 950;
								num14 = 950;
								goto IL_7610;
								IL_6376:
								num7 = 1110;
								num14 = 1110;
								goto IL_ceda;
								IL_646d:
								if (!(text == "099"))
								{
									num7 = 484;
									num14 = 484;
									goto IL_6633;
								}
								goto IL_ceda;
								IL_63cc:
								if (!(text == "268"))
								{
									num7 = 1520;
									num14 = 1520;
									goto IL_6409;
								}
								goto IL_ceda;
								IL_6c5c:
								num7 = 130;
								num14 = 130;
								return;
								IL_6409:
								num7 = 1063;
								num14 = 1063;
								goto IL_ceda;
								IL_6389:
								物品属性_追加剑百变神行 += num9;
								物品属性_追加谭百变神行 += num9;
								物品属性_追加韩百变神行 += num9;
								num7 = 348;
								num14 = 348;
								goto IL_ceda;
								IL_6446:
								if (text == "272")
								{
									num7 = 928;
									num14 = 928;
									goto IL_649a;
								}
								goto IL_ceda;
								IL_6633:
								num7 = 1019;
								num14 = 1019;
								goto IL_ceda;
								IL_649a:
								物品属性_追加谭新_连环飞舞 += num9;
								num7 = 769;
								num14 = 769;
								goto IL_ceda;
								IL_641c:
								if (text == "021")
								{
									num7 = 512;
									num14 = 512;
									goto IL_6389;
								}
								goto IL_ceda;
								IL_64d0:
								if (num8 != 2967502255u)
								{
									num7 = 1161;
									num14 = 1161;
									goto IL_653b;
								}
								num7 = 765;
								num14 = 765;
								goto IL_6646;
								IL_712a:
								num7 = 1039;
								num14 = 1039;
								goto IL_7709;
								IL_653b:
								num7 = 86;
								num14 = 86;
								goto IL_6545;
								IL_6545:
								if (num8 != 2984279874u)
								{
									num7 = 437;
									num14 = 437;
									goto IL_6589;
								}
								num7 = 751;
								num14 = 751;
								goto IL_65c6;
								IL_6504:
								if (num8 != 1338217184)
								{
									num7 = 1028;
									num14 = 1028;
									goto IL_72b8;
								}
								num7 = 1680;
								num14 = 1680;
								goto IL_92e1;
								IL_6589:
								num7 = 281;
								num14 = 281;
								goto IL_ceda;
								IL_666d:
								物品属性_追加刀暗影绝杀 += num9;
								物品属性_追加韩暗影绝杀 += num9;
								num7 = 1521;
								num14 = 1521;
								goto IL_ceda;
								IL_65c6:
								if (text == "270")
								{
									num7 = 635;
									num14 = 635;
									goto IL_6600;
								}
								goto IL_ceda;
								IL_1010f:
								物品属性_追加升天夺命连环 += num9;
								num7 = 705;
								num14 = 705;
								goto IL_ceda;
								IL_6600:
								物品属性_追加剑长虹贯日 += num9;
								物品属性_追加谭长虹贯日 += num9;
								num7 = 811;
								num14 = 811;
								goto IL_ceda;
								IL_659c:
								if (text == "018")
								{
									num7 = 1598;
									num14 = 1598;
									goto IL_666d;
								}
								goto IL_ceda;
								IL_6646:
								if (text == "273")
								{
									num7 = 1398;
									num14 = 1398;
									goto IL_66a0;
								}
								goto IL_ceda;
								IL_6bf1:
								if (num8 <= 1681117155)
								{
									num7 = 1210;
									num14 = 1210;
									goto IL_6b3d;
								}
								num7 = 629;
								num14 = 629;
								goto IL_9ef5;
								IL_66a0:
								物品属性_追加谭招式新法 += num9;
								num7 = 985;
								num14 = 985;
								goto IL_ceda;
								IL_64bd:
								num7 = 1293;
								num14 = 1293;
								goto IL_ceda;
								IL_66fa:
								if (num8 <= 3068315064u)
								{
									num7 = 124;
									num14 = 124;
									goto IL_674c;
								}
								num7 = 1137;
								num14 = 1137;
								goto IL_6c28;
								IL_6de9:
								if (num8 != 1011721328)
								{
									num7 = 150;
									num14 = 150;
									goto IL_6da3;
								}
								num7 = 3;
								num14 = 3;
								goto IL_7436;
								IL_674c:
								num7 = 1457;
								num14 = 1457;
								goto IL_675c;
								IL_675c:
								if (num8 != 3001057493u)
								{
									num7 = 892;
									num14 = 892;
									goto IL_67c7;
								}
								num7 = 1327;
								num14 = 1327;
								goto IL_6b50;
								IL_680b:
								if (num8 <= 1590175659)
								{
									num7 = 1140;
									num14 = 1140;
									goto IL_6b1a;
								}
								num7 = 1271;
								num14 = 1271;
								goto IL_8475;
								IL_67c7:
								num7 = 552;
								num14 = 552;
								goto IL_67d7;
								IL_67d7:
								if (num8 != 3068315064u)
								{
									num7 = 461;
									num14 = 461;
									goto IL_6842;
								}
								num7 = 514;
								num14 = 514;
								goto IL_6af0;
								IL_6b1a:
								num7 = 377;
								num14 = 377;
								goto IL_6b77;
								IL_6842:
								num7 = 1269;
								num14 = 1269;
								goto IL_ceda;
								IL_6b77:
								if (num8 <= 1555487588)
								{
									num7 = 952;
									num14 = 952;
									goto IL_6e62;
								}
								num7 = 364;
								num14 = 364;
								goto IL_7848;
								IL_6af0:
								if (!(text == "261"))
								{
									num7 = 351;
									num14 = 351;
									goto IL_6b2a;
								}
								goto IL_ceda;
								IL_604f:
								num7 = 141;
								num14 = 141;
								goto IL_c5a3;
								IL_6b2a:
								num7 = 392;
								num14 = 392;
								goto IL_ceda;
								IL_6da3:
								num7 = 1704;
								num14 = 1704;
								goto IL_70a5;
								IL_6b50:
								if (text == "271")
								{
									num7 = 964;
									num14 = 964;
									goto IL_6bae;
								}
								goto IL_ceda;
								IL_6e62:
								num7 = 978;
								num14 = 978;
								goto IL_6cb3;
								IL_6bae:
								物品属性_追加剑百变神行 += num9;
								物品属性_追加谭百变神行 += num9;
								物品属性_追加韩百变神行 += num9;
								num7 = 558;
								num14 = 558;
								goto IL_ceda;
								IL_6b3d:
								num7 = 878;
								num14 = 878;
								goto IL_680b;
								IL_6c28:
								if (num8 != 3085092683u)
								{
									num7 = 523;
									num14 = 523;
									goto IL_6c6f;
								}
								num7 = 611;
								num14 = 611;
								goto IL_6e75;
								IL_6cb3:
								if (num8 <= 1506140469)
								{
									num7 = 560;
									num14 = 560;
									goto IL_6d28;
								}
								num7 = 1607;
								num14 = 1607;
								goto IL_73c8;
								IL_6c6f:
								num7 = 1482;
								num14 = 1482;
								goto IL_6c7f;
								IL_6c7f:
								if (num8 != 3101870302u)
								{
									num7 = 910;
									num14 = 910;
									goto IL_6ce7;
								}
								num7 = 1051;
								num14 = 1051;
								goto IL_6e15;
								IL_6d28:
								num7 = 81;
								num14 = 81;
								goto IL_6d45;
								IL_6ce7:
								num7 = 513;
								num14 = 513;
								goto IL_6cf7;
								IL_6cf7:
								if (num8 != 3118500826u)
								{
									num7 = 1026;
									num14 = 1026;
									goto IL_6d32;
								}
								num7 = 323;
								num14 = 323;
								goto IL_6d7c;
								IL_7314:
								num7 = 79;
								num14 = 79;
								goto IL_ceda;
								IL_6d32:
								num7 = 1674;
								num14 = 1674;
								goto IL_ceda;
								IL_6e3f:
								num7 = 1325;
								num14 = 1325;
								goto IL_6e9c;
								IL_6d7c:
								if (text == "278")
								{
									num7 = 139;
									num14 = 139;
									goto IL_6db6;
								}
								goto IL_ceda;
								IL_6e9c:
								if (num8 != 1506140469)
								{
									num7 = 709;
									num14 = 709;
									goto IL_749e;
								}
								num7 = 883;
								num14 = 883;
								goto IL_724a;
								IL_6db6:
								物品属性_追加剑回柳身法 += num9;
								物品属性_追加谭回柳身法 += num9;
								num7 = 271;
								num14 = 271;
								goto IL_ceda;
								IL_6d45:
								if (num8 != 1489509945)
								{
									num7 = 159;
									num14 = 159;
									goto IL_6e3f;
								}
								num7 = 775;
								num14 = 775;
								goto IL_70d9;
								IL_6e15:
								if (!(text == "263"))
								{
									num7 = 1493;
									num14 = 1493;
									goto IL_6e4f;
								}
								goto IL_ceda;
								IL_7436:
								if (!(text == "333"))
								{
									num7 = 1133;
									num14 = 1133;
									goto IL_7682;
								}
								goto IL_777e;
								IL_6e4f:
								num7 = 1317;
								num14 = 1317;
								goto IL_ceda;
								IL_7037:
								if (!(text == "343"))
								{
									num7 = 1685;
									num14 = 1685;
									goto IL_7314;
								}
								goto IL_5074;
								IL_6e75:
								if (text == "260")
								{
									num7 = 1322;
									num14 = 1322;
									goto IL_6ed3;
								}
								goto IL_ceda;
								IL_749e:
								num7 = 643;
								num14 = 643;
								goto IL_ceda;
								IL_6ed3:
								物品属性_追加刀流光乱舞 += num9;
								物品属性_追加韩流光乱舞 += num9;
								num7 = 257;
								num14 = 257;
								goto IL_ceda;
								IL_66c3:
								if (num8 != 1489362850)
								{
									num7 = 1603;
									num14 = 1603;
									goto IL_64bd;
								}
								num7 = 569;
								num14 = 569;
								goto IL_641c;
								IL_6f3d:
								if (num8 > 2883614160u)
								{
									num7 = 528;
									num14 = 528;
									goto IL_6f9f;
								}
								num7 = 87;
								num14 = 87;
								goto IL_74b1;
								IL_0443:
								if (!(text == "701"))
								{
									num7 = 960;
									num14 = 960;
									goto IL_e87c;
								}
								goto IL_6119;
								IL_6f9f:
								num7 = 1157;
								num14 = 1157;
								goto IL_6faf;
								IL_6faf:
								if (num8 <= 2917169398u)
								{
									num7 = 1452;
									num14 = 1452;
									goto IL_6ff3;
								}
								num7 = 1089;
								num14 = 1089;
								goto IL_727c;
								IL_7682:
								num7 = 1536;
								num14 = 1536;
								goto IL_ceda;
								IL_6ff3:
								num7 = 859;
								num14 = 859;
								goto IL_7003;
								IL_7003:
								if (num8 != 2900391779u)
								{
									num7 = 498;
									num14 = 498;
									goto IL_7064;
								}
								num7 = 803;
								num14 = 803;
								goto IL_71e3;
								IL_94b2:
								num7 = 1066;
								num14 = 1066;
								goto IL_ceda;
								IL_7064:
								num7 = 973;
								num14 = 973;
								goto IL_7074;
								IL_7074:
								if (num8 != 2917169398u)
								{
									num7 = 1077;
									num14 = 1077;
									goto IL_70cc;
								}
								num7 = 1011;
								num14 = 1011;
								goto IL_7103;
								IL_777e:
								物品属性_追加升天四红月狂风 += num9;
								num7 = 1179;
								num14 = 1179;
								goto IL_ceda;
								IL_70cc:
								num7 = 26;
								num14 = 26;
								goto IL_ceda;
								IL_7204:
								物品属性_追加刀稳如泰山 += num9;
								num7 = 259;
								num14 = 259;
								goto IL_ceda;
								IL_7103:
								if (text == "274")
								{
									num7 = 1610;
									num14 = 1610;
									goto IL_713d;
								}
								goto IL_ceda;
								IL_891b:
								if (text == "085")
								{
									num7 = 1418;
									num14 = 1418;
									goto IL_8624;
								}
								goto IL_ceda;
								IL_713d:
								物品属性_追加刀狂风万破 += num9;
								物品属性_追加剑狂风万破 += num9;
								物品属性_追加枪狂风万破 += num9;
								物品属性_追加弓狂风万破 += num9;
								物品属性_追加韩狂风万破 += num9;
								物品属性_追加谭狂风万破 += num9;
								num7 = 580;
								num14 = 580;
								goto IL_ceda;
								IL_70d9:
								if (text == "019")
								{
									num7 = 1131;
									num14 = 1131;
									goto IL_7204;
								}
								goto IL_ceda;
								IL_71e3:
								if (text == "277")
								{
									num7 = 102;
									num14 = 102;
									goto IL_7227;
								}
								goto IL_ceda;
								IL_73c8:
								if (num8 != 1539548612)
								{
									num7 = 470;
									num14 = 470;
									goto IL_7334;
								}
								num7 = 1316;
								num14 = 1316;
								goto IL_76c4;
								IL_7227:
								物品属性_追加谭纵横无双 += num9;
								num7 = 738;
								num14 = 738;
								goto IL_ceda;
								IL_71b0:
								物品属性_追加剑长虹贯日 += num9;
								物品属性_追加谭长虹贯日 += num9;
								num7 = 1088;
								num14 = 1088;
								goto IL_ceda;
								IL_727c:
								if (num8 != 2933947017u)
								{
									num7 = 160;
									num14 = 160;
									goto IL_72cb;
								}
								num7 = 1638;
								num14 = 1638;
								goto IL_7407;
								IL_48a6:
								if (num8 <= 1338070089)
								{
									num7 = 1414;
									num14 = 1414;
									goto IL_4be1;
								}
								num7 = 488;
								num14 = 488;
								goto IL_6504;
								IL_72cb:
								num7 = 368;
								num14 = 368;
								goto IL_72db;
								IL_72db:
								if (num8 != 2934094112u)
								{
									num7 = 1222;
									num14 = 1222;
									goto IL_7321;
								}
								num7 = 968;
								num14 = 968;
								goto IL_7344;
								IL_7376:
								if (num8 != 1555487588)
								{
									num7 = 270;
									num14 = 270;
									goto IL_74ea;
								}
								num7 = 711;
								num14 = 711;
								goto IL_7543;
								IL_7321:
								num7 = 713;
								num14 = 713;
								goto IL_ceda;
								IL_8624:
								物品属性_追加琴高山流水 += num9;
								num7 = 1473;
								num14 = 1473;
								goto IL_ceda;
								IL_7344:
								if (!(text == "269"))
								{
									num7 = 1608;
									num14 = 1608;
									goto IL_73b5;
								}
								goto IL_ceda;
								IL_74ea:
								num7 = 919;
								num14 = 919;
								goto IL_ceda;
								IL_73b5:
								num7 = 1049;
								num14 = 1049;
								goto IL_ceda;
								IL_7334:
								num7 = 396;
								num14 = 396;
								goto IL_7376;
								IL_7407:
								if (text == "275")
								{
									num7 = 810;
									num14 = 810;
									goto IL_746b;
								}
								goto IL_ceda;
								IL_7c8c:
								num7 = 747;
								num14 = 747;
								goto IL_7b0d;
								IL_746b:
								物品属性_追加升天一护身罡气 += num9;
								物品属性_追加谭护身罡气 += num9;
								num7 = 1411;
								num14 = 1411;
								goto IL_ceda;
								IL_724a:
								if (text == "020")
								{
									num7 = 988;
									num14 = 988;
									goto IL_71b0;
								}
								goto IL_ceda;
								IL_74b1:
								if (num8 > 2359025053u)
								{
									num7 = 1720;
									num14 = 1720;
									goto IL_74fd;
								}
								num7 = 1053;
								num14 = 1053;
								goto IL_7748;
								IL_7543:
								if (text == "089")
								{
									num7 = 316;
									num14 = 316;
									goto IL_75ae;
								}
								goto IL_ceda;
								IL_74fd:
								num7 = 1459;
								num14 = 1459;
								goto IL_750d;
								IL_750d:
								if (num8 != 2782040787u)
								{
									num7 = 64;
									num14 = 64;
									goto IL_7572;
								}
								num7 = 1673;
								num14 = 1673;
								goto IL_7695;
								IL_75ae:
								物品属性_追加琴阳明春晓 += num9;
								num7 = 1549;
								num14 = 1549;
								goto IL_ceda;
								IL_7572:
								num7 = 358;
								num14 = 358;
								goto IL_7582;
								IL_7582:
								if (num8 == 2883614160u)
								{
									num7 = 1458;
									num14 = 1458;
									goto IL_75d1;
								}
								goto IL_ceda;
								IL_76c4:
								if (text == "038")
								{
									num7 = 1581;
									num14 = 1581;
									goto IL_79ca;
								}
								goto IL_ceda;
								IL_75d1:
								num7 = 1283;
								num14 = 1283;
								goto IL_75e1;
								IL_75e1:
								if (text == "276")
								{
									num7 = 189;
									num14 = 189;
									goto IL_764f;
								}
								goto IL_ceda;
								IL_82ce:
								if (!(text == "091"))
								{
									num7 = 29;
									num14 = 29;
									goto IL_8815;
								}
								goto IL_ceda;
								IL_764f:
								物品属性_追加剑移花接木 += num9;
								物品属性_追加谭移花接木 += num9;
								num7 = 936;
								num14 = 936;
								goto IL_ceda;
								IL_7ef5:
								if (num8 <= 1045129471)
								{
									num7 = 524;
									num14 = 524;
									goto IL_7c8c;
								}
								num7 = 1597;
								num14 = 1597;
								goto IL_93f3;
								IL_7695:
								if (text == "(int)sbyte.MaxValue")
								{
									num7 = 1353;
									num14 = 1353;
									goto IL_76f6;
								}
								goto IL_ceda;
								IL_79ca:
								物品属性_追加枪狂神降世 += num9;
								num7 = 615;
								num14 = 615;
								goto IL_ceda;
								IL_76f6:
								num7 = 166;
								num14 = 166;
								goto IL_ceda;
								IL_7b0d:
								if (num8 <= 1028498947)
								{
									num7 = 1017;
									num14 = 1017;
									goto IL_7c30;
								}
								num7 = 1065;
								num14 = 1065;
								goto IL_8a28;
								IL_7748:
								if (num8 != 2291914577u)
								{
									num7 = 1218;
									num14 = 1218;
									goto IL_77a1;
								}
								num7 = 122;
								num14 = 122;
								goto IL_79ed;
								IL_6fe3:
								num7 = 592;
								num14 = 592;
								goto IL_7037;
								IL_77a1:
								num7 = 925;
								num14 = 925;
								goto IL_77b1;
								IL_77b1:
								if (num8 != 2359025053u)
								{
									num7 = 526;
									num14 = 526;
									goto IL_7822;
								}
								num7 = 1242;
								num14 = 1242;
								goto IL_7887;
								IL_7c30:
								num7 = 1198;
								num14 = 1198;
								goto IL_7d10;
								IL_7822:
								num7 = 388;
								num14 = 388;
								goto IL_7832;
								IL_7832:
								num13 = 1;
								num7 = 267;
								num14 = 267;
								goto IL_793f;
								IL_7915:
								num7 = 1301;
								num14 = 1301;
								goto IL_7978;
								IL_7887:
								if (text == "604")
								{
									num7 = 1380;
									num14 = 1380;
									goto IL_78ff;
								}
								num7 = 1761;
								num14 = 1761;
								goto IL_7925;
								IL_7978:
								if (num8 != 1556326231)
								{
									num7 = 1587;
									num14 = 1587;
									goto IL_7aae;
								}
								num7 = 1171;
								num14 = 1171;
								goto IL_7cb2;
								IL_78ff:
								num7 = 507;
								num14 = 507;
								goto IL_790f;
								IL_790f:
								int num4;
								num4 = 0;
								goto IL_792b;
								IL_8815:
								num7 = 1266;
								num14 = 1266;
								goto IL_ceda;
								IL_7925:
								num4 = 1;
								goto IL_792b;
								IL_792b:
								num13 = num4;
								num7 = 795;
								num14 = 795;
								goto IL_793f;
								IL_793f:
								num7 = 332;
								num14 = 332;
								goto IL_794f;
								IL_794f:
								if (num13 != 0)
								{
									num7 = 335;
									num14 = 335;
									goto IL_79b7;
								}
								goto IL_ffd6;
								IL_7aae:
								num7 = 464;
								num14 = 464;
								goto IL_83fa;
								IL_79b7:
								num7 = 820;
								num14 = 820;
								goto IL_ceda;
								IL_7848:
								if (num8 <= 1572265207)
								{
									num7 = 1194;
									num14 = 1194;
									goto IL_7915;
								}
								num7 = 927;
								num14 = 927;
								goto IL_7e80;
								IL_79ed:
								if (text == "600")
								{
									num7 = 1167;
									num14 = 1167;
									goto IL_7a2c;
								}
								goto IL_7a4c;
								IL_83fa:
								if (num8 != 1572265207)
								{
									num7 = 1400;
									num14 = 1400;
									goto IL_7fb6;
								}
								num7 = 230;
								num14 = 230;
								goto IL_7da5;
								IL_7a2c:
								物品属性_追加升天一行风弄舞 += num9;
								num7 = 710;
								num14 = 710;
								goto IL_7a4c;
								IL_7a4c:
								num7 = 1205;
								num14 = 1205;
								return;
								IL_65ed:
								num7 = 1303;
								num14 = 1303;
								goto IL_ceda;
								IL_7a72:
								if (num8 <= 3168980778u)
								{
									num7 = 1072;
									num14 = 1072;
									goto IL_7ac1;
								}
								num7 = 1401;
								num14 = 1401;
								goto IL_8439;
								IL_81e7:
								if (num8 != 1028498947)
								{
									num7 = 1230;
									num14 = 1230;
									goto IL_812f;
								}
								num7 = 987;
								num14 = 987;
								goto IL_88ad;
								IL_7ac1:
								num7 = 1046;
								num14 = 1046;
								goto IL_7ad1;
								IL_7ad1:
								if (num8 <= 3135425540u)
								{
									num7 = 839;
									num14 = 839;
									goto IL_7b4c;
								}
								num7 = 452;
								num14 = 452;
								goto IL_7fc9;
								IL_92e1:
								if (text == "034")
								{
									num7 = 1741;
									num14 = 1741;
									goto IL_9a5d;
								}
								goto IL_ceda;
								IL_7b4c:
								num7 = 454;
								num14 = 454;
								goto IL_7b5c;
								IL_7b5c:
								if (num8 <= 3127275440u)
								{
									num7 = 458;
									num14 = 458;
									goto IL_7bd7;
								}
								num7 = 1691;
								num14 = 1691;
								goto IL_7dce;
								IL_812f:
								num7 = 1061;
								num14 = 1061;
								goto IL_ab21;
								IL_7bd7:
								num7 = 841;
								num14 = 841;
								goto IL_7be7;
								IL_7be7:
								if (num8 != 3118647921u)
								{
									num7 = 1476;
									num14 = 1476;
									goto IL_7c43;
								}
								bool flag23;
								flag23 = (text == "262");
								num7 = 361;
								num14 = 361;
								return;
								IL_8262:
								num7 = 791;
								num14 = 791;
								goto IL_81e7;
								IL_7c43:
								num7 = 1386;
								num14 = 1386;
								goto IL_7c53;
								IL_7c53:
								if (num8 != 3127275440u)
								{
									num7 = 1348;
									num14 = 1348;
									goto IL_7c9f;
								}
								num7 = 261;
								num14 = 261;
								goto IL_7ce4;
								IL_a71b:
								if (!(text == "344"))
								{
									num7 = 1151;
									num14 = 1151;
									goto IL_ab8c;
								}
								goto IL_c5c9;
								IL_7c9f:
								num7 = 1563;
								num14 = 1563;
								goto IL_8c4f;
								IL_7e0a:
								物品属性_追加枪转守为攻 += num9;
								num7 = 617;
								num14 = 617;
								goto IL_ceda;
								IL_7ce4:
								if (text == "391")
								{
									num7 = 218;
									num14 = 218;
									goto IL_7d4f;
								}
								goto IL_7d6f;
								IL_7d10:
								if (num8 != 1028351852)
								{
									num7 = 1416;
									num14 = 1416;
									goto IL_8262;
								}
								num7 = 395;
								num14 = 395;
								goto IL_899a;
								IL_7d4f:
								物品属性_追加升天二三潭映月 += num9;
								num7 = 1136;
								num14 = 1136;
								goto IL_7d6f;
								IL_7d6f:
								num7 = 825;
								num14 = 825;
								return;
								IL_7cb2:
								if (text == "039")
								{
									num7 = 1083;
									num14 = 1083;
									goto IL_7e0a;
								}
								goto IL_ceda;
								IL_7d82:
								物品属性_追加琴鸾凤和鸣 += num9;
								num7 = 570;
								num14 = 570;
								goto IL_ceda;
								IL_7dce:
								if (num8 != 3135278445u)
								{
									num7 = 1315;
									num14 = 1315;
									goto IL_7e2d;
								}
								num7 = 1226;
								num14 = 1226;
								goto IL_7f34;
								IL_7e80:
								if (num8 != 1573398040)
								{
									num7 = 672;
									num14 = 672;
									goto IL_7f60;
								}
								num7 = 763;
								num14 = 763;
								goto IL_8363;
								IL_7e2d:
								num7 = 1639;
								num14 = 1639;
								goto IL_7e3d;
								IL_7e3d:
								if (num8 != 3135425540u)
								{
									num7 = 63;
									num14 = 63;
									goto IL_7ebf;
								}
								bool flag24;
								flag24 = (text == "265");
								num7 = 1043;
								num14 = 1043;
								return;
								IL_7f60:
								num7 = 529;
								num14 = 529;
								goto IL_8005;
								IL_7ebf:
								num7 = 1184;
								num14 = 1184;
								goto IL_8c4f;
								IL_8005:
								if (num8 != 1590175659)
								{
									num7 = 509;
									num14 = 509;
									goto IL_808d;
								}
								num7 = 718;
								num14 = 718;
								goto IL_80f3;
								IL_88ad:
								if (text == "332")
								{
									num7 = 1425;
									num14 = 1425;
									goto IL_855c;
								}
								goto IL_8b4b;
								IL_7f34:
								if (text == "279")
								{
									num7 = 809;
									num14 = 809;
									goto IL_7f73;
								}
								goto IL_7fa3;
								IL_855c:
								物品属性_追加枪怒意之吼 += num9;
								num7 = 556;
								num14 = 556;
								goto IL_8b4b;
								IL_7f73:
								物品属性_追加剑怒海狂澜 += num9;
								物品属性_追加谭怒海狂澜 += num9;
								num7 = 1600;
								num14 = 1600;
								goto IL_7fa3;
								IL_7fa3:
								num7 = 1263;
								num14 = 1263;
								return;
								IL_7da5:
								if (text == "088")
								{
									num7 = 114;
									num14 = 114;
									goto IL_7d82;
								}
								goto IL_ceda;
								IL_7fc9:
								if (num8 <= 3152203159u)
								{
									num7 = 412;
									num14 = 412;
									goto IL_8041;
								}
								num7 = 1496;
								num14 = 1496;
								goto IL_8226;
								IL_808d:
								num7 = 1106;
								num14 = 1106;
								goto IL_ceda;
								IL_8041:
								num7 = 890;
								num14 = 890;
								goto IL_8051;
								IL_8051:
								if (num8 != 3144053059u)
								{
									num7 = 1214;
									num14 = 1214;
									goto IL_80a0;
								}
								num7 = 1356;
								num14 = 1356;
								goto IL_8165;
								IL_80f3:
								if (text == "013")
								{
									num7 = 1237;
									num14 = 1237;
									goto IL_8191;
								}
								goto IL_ceda;
								IL_80a0:
								num7 = 116;
								num14 = 116;
								goto IL_80aa;
								IL_80aa:
								if (num8 != 3152203159u)
								{
									num7 = 293;
									num14 = 293;
									goto IL_8122;
								}
								bool flag25;
								flag25 = (text == "264");
								num7 = 1417;
								num14 = 1417;
								return;
								IL_8191:
								物品属性_追加升天三火龙之火 += num9;
								num7 = 274;
								num14 = 274;
								goto IL_ceda;
								IL_8122:
								num7 = 23;
								num14 = 23;
								goto IL_8c4f;
								IL_9a5d:
								物品属性_追加刀狂风万破 += num9;
								物品属性_追加剑狂风万破 += num9;
								物品属性_追加枪狂风万破 += num9;
								物品属性_追加弓狂风万破 += num9;
								物品属性_追加韩狂风万破 += num9;
								物品属性_追加谭狂风万破 += num9;
								num7 = 240;
								num14 = 240;
								goto IL_ceda;
								IL_b596:
								if (num8 != 1146928018)
								{
									num7 = 1335;
									num14 = 1335;
									goto IL_d221;
								}
								num7 = 297;
								num14 = 297;
								goto IL_f3f0;
								IL_8165:
								if (text == "390")
								{
									num7 = 328;
									num14 = 328;
									goto IL_81b4;
								}
								goto IL_81d4;
								IL_8363:
								if (text == "012")
								{
									num7 = 633;
									num14 = 633;
									goto IL_8310;
								}
								goto IL_ceda;
								IL_81b4:
								物品属性_追加升天一飞花点翠 += num9;
								num7 = 167;
								num14 = 167;
								goto IL_81d4;
								IL_81d4:
								num7 = 931;
								num14 = 931;
								return;
								IL_8b4b:
								num7 = 1162;
								num14 = 1162;
								return;
								IL_8226:
								if (num8 != 3160830678u)
								{
									num7 = 1245;
									num14 = 1245;
									goto IL_8275;
								}
								num7 = 254;
								num14 = 254;
								goto IL_8392;
								IL_899a:
								if (!(text == "324"))
								{
									num7 = 1258;
									num14 = 1258;
									goto IL_8802;
								}
								goto IL_8142;
								IL_8275:
								num7 = 913;
								num14 = 913;
								goto IL_8285;
								IL_8285:
								if (num8 != 3168980778u)
								{
									num7 = 432;
									num14 = 432;
									goto IL_82fd;
								}
								bool flag26;
								flag26 = (text == "267");
								num7 = 581;
								num14 = 581;
								return;
								IL_70a5:
								if (num8 == 1012559971)
								{
									num7 = 993;
									num14 = 993;
									goto IL_6fe3;
								}
								goto IL_ceda;
								IL_82fd:
								num7 = 1566;
								num14 = 1566;
								goto IL_8c4f;
								IL_8475:
								if (num8 <= 1640361421)
								{
									num7 = 1729;
									num14 = 1729;
									goto IL_84fd;
								}
								num7 = 1716;
								num14 = 1716;
								goto IL_9073;
								IL_8310:
								物品属性_追加刀连环飞舞 += num9;
								物品属性_追加剑连环飞舞 += num9;
								物品属性_追加枪连环飞舞 += num9;
								物品属性_追加刺连环飞舞 += num9;
								num7 = 417;
								num14 = 417;
								goto IL_ceda;
								IL_8392:
								if (!(text == "393"))
								{
									num7 = 1186;
									num14 = 1186;
									goto IL_83e7;
								}
								goto IL_777e;
								IL_e41e:
								num7 = 941;
								num14 = 941;
								goto IL_ceda;
								IL_83e7:
								num7 = 618;
								num14 = 618;
								goto IL_ceda;
								IL_7fb6:
								num7 = 1442;
								num14 = 1442;
								goto IL_ceda;
								IL_8439:
								if (num8 <= 3260216464u)
								{
									num7 = 660;
									num14 = 660;
									goto IL_84b1;
								}
								num7 = 185;
								num14 = 185;
								goto IL_88df;
								IL_84fd:
								num7 = 802;
								num14 = 802;
								goto IL_86cc;
								IL_84b1:
								num7 = 459;
								num14 = 459;
								goto IL_84c1;
								IL_84c1:
								if (num8 <= 3185758397u)
								{
									num7 = 153;
									num14 = 153;
									goto IL_8510;
								}
								num7 = 549;
								num14 = 549;
								goto IL_870b;
								IL_3dac:
								switch (num9)
								{
								default:
									num7 = 176;
									break;
								case 20:
									num9 += World.int_7;
									num7 = 770;
									break;
								case 21:
									num9 += World.int_6;
									num7 = 55;
									break;
								case 22:
									num9 += World.int_5;
									num7 = 356;
									break;
								case 23:
									num9 += World.int_4;
									num7 = 994;
									break;
								case 24:
									num9 += World.int_3;
									num7 = 1031;
									break;
								case 25:
									num9 += World.int_2;
									num7 = 796;
									break;
								}
								goto IL_0607;
								IL_8510:
								num7 = 1644;
								num14 = 1644;
								goto IL_8520;
								IL_8520:
								if (num8 != 3177608297u)
								{
									num7 = 1399;
									num14 = 1399;
									goto IL_857f;
								}
								num7 = 786;
								num14 = 786;
								goto IL_865a;
								IL_85d2:
								if (num8 != 1606953278)
								{
									num7 = 1548;
									num14 = 1548;
									goto IL_8686;
								}
								num7 = 793;
								num14 = 793;
								goto IL_8aad;
								IL_857f:
								num7 = 158;
								num14 = 158;
								goto IL_858f;
								IL_858f:
								if (num8 != 3185758397u)
								{
									num7 = 1460;
									num14 = 1460;
									goto IL_8611;
								}
								bool flag27;
								flag27 = (text == "266");
								num7 = 121;
								num14 = 121;
								return;
								IL_8686:
								num7 = 291;
								num14 = 291;
								goto IL_8747;
								IL_8611:
								num7 = 911;
								num14 = 911;
								goto IL_8c4f;
								IL_8747:
								if (num8 != 1623583802)
								{
									num7 = 1617;
									num14 = 1617;
									goto IL_87dc;
								}
								num7 = 288;
								num14 = 288;
								goto IL_8854;
								IL_97e8:
								if (num8 <= 1095609423)
								{
									num7 = 1087;
									num14 = 1087;
									goto IL_9860;
								}
								num7 = 620;
								num14 = 620;
								goto IL_6790;
								IL_865a:
								if (text == "392")
								{
									num7 = 1602;
									num14 = 1602;
									goto IL_8699;
								}
								goto IL_86b9;
								IL_8c62:
								if (num8 != 1045129471)
								{
									num7 = 1148;
									num14 = 1148;
									goto IL_bd2f;
								}
								bool flag32;
								flag32 = (text == "325");
								num7 = 326;
								num14 = 326;
								return;
								IL_8699:
								物品属性_追加升天三子夜秋歌 += num9;
								num7 = 1037;
								num14 = 1037;
								goto IL_86b9;
								IL_86b9:
								num7 = 955;
								num14 = 955;
								return;
								IL_8647:
								num7 = 691;
								num14 = 691;
								goto IL_85d2;
								IL_870b:
								if (num8 != 3211163535u)
								{
									num7 = 1623;
									num14 = 1623;
									goto IL_8783;
								}
								num7 = 1267;
								num14 = 1267;
								goto IL_8828;
								IL_87dc:
								num7 = 1030;
								num14 = 1030;
								goto IL_ceda;
								IL_8783:
								num7 = 1737;
								num14 = 1737;
								goto IL_8793;
								IL_8793:
								if (num8 != 3260216464u)
								{
									num7 = 172;
									num14 = 172;
									goto IL_87ef;
								}
								bool flag28;
								flag28 = (text == "319");
								num7 = 1627;
								num14 = 1627;
								return;
								IL_8854:
								if (text == "029")
								{
									num7 = 101;
									num14 = 101;
									goto IL_8adc;
								}
								goto IL_ceda;
								IL_87ef:
								num7 = 149;
								num14 = 149;
								goto IL_8c4f;
								IL_bd2f:
								num7 = 647;
								num14 = 647;
								goto IL_ab21;
								IL_9860:
								num7 = 142;
								num14 = 142;
								goto IL_abce;
								IL_8828:
								if (text == "394")
								{
									num7 = 1233;
									num14 = 1233;
									goto IL_8880;
								}
								goto IL_889a;
								IL_8adc:
								物品属性_追加剑冲冠一怒 += num9;
								物品属性_追加谭冲冠一怒 += num9;
								num7 = 221;
								num14 = 221;
								goto IL_ceda;
								IL_8880:
								物品属性_追加升天四悬丝诊脉 += num9;
								num7 = 21;
								num14 = 21;
								goto IL_889a;
								IL_889a:
								num7 = 780;
								num14 = 780;
								return;
								IL_86cc:
								if (num8 <= 1623583802)
								{
									num7 = 788;
									num14 = 788;
									goto IL_8647;
								}
								num7 = 666;
								num14 = 666;
								goto IL_8d33;
								IL_88df:
								if (num8 <= 3377806892u)
								{
									num7 = 1259;
									num14 = 1259;
									goto IL_894d;
								}
								num7 = 1654;
								num14 = 1654;
								goto IL_8b0f;
								IL_a66d:
								num7 = 1041;
								num14 = 1041;
								goto IL_8c62;
								IL_894d:
								num7 = 76;
								num14 = 76;
								goto IL_8957;
								IL_8957:
								if (num8 != 3276994083u)
								{
									num7 = 19;
									num14 = 19;
									goto IL_89cf;
								}
								bool flag29;
								flag29 = (text == "318");
								num7 = 309;
								num14 = 309;
								return;
								IL_abce:
								if (num8 <= 1078831804)
								{
									num7 = 684;
									num14 = 684;
									goto IL_9dc3;
								}
								num7 = 855;
								num14 = 855;
								goto IL_d68c;
								IL_89cf:
								num7 = 961;
								num14 = 961;
								goto IL_89df;
								IL_89df:
								if (num8 != 3377806892u)
								{
									num7 = 1307;
									num14 = 1307;
									goto IL_8a67;
								}
								bool flag30;
								flag30 = (text == "368");
								num7 = 737;
								num14 = 737;
								return;
								IL_8a28:
								if (num8 != 1029337590)
								{
									num7 = 448;
									num14 = 448;
									goto IL_a66d;
								}
								num7 = 953;
								num14 = 953;
								goto IL_972b;
								IL_8a67:
								num7 = 402;
								num14 = 402;
								goto IL_8c4f;
								IL_8d33:
								if (num8 != 1623730897)
								{
									num7 = 1725;
									num14 = 1725;
									goto IL_8d20;
								}
								num7 = 1284;
								num14 = 1284;
								goto IL_8f79;
								IL_8a7a:
								物品属性_追加刀力劈华山 += num9;
								物品属性_追加韩力劈华山 += num9;
								num7 = 632;
								num14 = 632;
								goto IL_ceda;
								IL_8aad:
								if (text == "010")
								{
									num7 = 947;
									num14 = 947;
									goto IL_8a7a;
								}
								goto IL_ceda;
								IL_8b0f:
								if (num8 != 3394437416u)
								{
									num7 = 669;
									num14 = 669;
									goto IL_8b5e;
								}
								num7 = 1009;
								num14 = 1009;
								goto IL_8d6f;
								IL_f3f0:
								if (!(text == "353"))
								{
									num7 = 862;
									num14 = 862;
									goto IL_e41e;
								}
								goto IL_5074;
								IL_8b5e:
								num7 = 1626;
								num14 = 1626;
								goto IL_8b6e;
								IL_8b6e:
								if (num8 != 3394584511u)
								{
									num7 = 600;
									num14 = 600;
									goto IL_8bc4;
								}
								bool flag31;
								flag31 = (text == "369");
								num7 = 1314;
								num14 = 1314;
								return;
								IL_8c10:
								if (num8 != 1640361421)
								{
									num7 = 248;
									num14 = 248;
									goto IL_8cda;
								}
								num7 = 1525;
								num14 = 1525;
								goto IL_8e85;
								IL_8bc4:
								num7 = 188;
								num14 = 188;
								goto IL_8bd4;
								IL_8bd4:
								if (num8 != 3411215035u)
								{
									num7 = 276;
									num14 = 276;
									goto IL_8c4f;
								}
								num7 = 850;
								num14 = 850;
								goto IL_8cae;
								IL_8cda:
								num7 = 624;
								num14 = 624;
								goto IL_ceda;
								IL_8c4f:
								num7 = 1165;
								num14 = 1165;
								return;
								IL_94f7:
								物品属性_追加升天一绝影射魂 += num9;
								num7 = 1032;
								num14 = 1032;
								goto IL_92ab;
								IL_8cae:
								if (text == "310")
								{
									num7 = 1403;
									num14 = 1403;
									goto IL_8ced;
								}
								goto IL_8d0d;
								IL_8e85:
								if (text == "028")
								{
									num7 = 268;
									num14 = 268;
									goto IL_8f00;
								}
								goto IL_ceda;
								IL_8ced:
								物品属性_追加升天一遁出逆境 += num9;
								num7 = 1694;
								num14 = 1694;
								goto IL_8d0d;
								IL_8d0d:
								num7 = 598;
								num14 = 598;
								return;
								IL_c5c9:
								物品属性_追加升天四烈日炎炎 += num9;
								num7 = 263;
								num14 = 263;
								goto IL_ceda;
								IL_8d20:
								num7 = 1384;
								num14 = 1384;
								goto IL_8c10;
								IL_8d6f:
								if (text == "311")
								{
									num7 = 1220;
									num14 = 1220;
									goto IL_8de7;
								}
								goto IL_8e07;
								IL_92ab:
								num7 = 1059;
								num14 = 1059;
								return;
								IL_8de7:
								物品属性_追加升天二穷途末路 += num9;
								num7 = 426;
								num14 = 426;
								goto IL_8e07;
								IL_8e07:
								num7 = 826;
								num14 = 826;
								return;
								IL_595e:
								num7 = 1624;
								num14 = 1624;
								goto IL_ceda;
								IL_8e4c:
								if (num8 > 3596063034u)
								{
									num7 = 721;
									num14 = 721;
									goto IL_8eb4;
								}
								num7 = 980;
								num14 = 980;
								goto IL_bd42;
								IL_8f00:
								物品属性_追加剑怒海狂澜 += num9;
								物品属性_追加谭怒海狂澜 += num9;
								num7 = 1630;
								num14 = 1630;
								goto IL_ceda;
								IL_8eb4:
								num7 = 1743;
								num14 = 1743;
								goto IL_8ec4;
								IL_8ec4:
								if (num8 <= 3787058010u)
								{
									num7 = 1362;
									num14 = 1362;
									goto IL_8f33;
								}
								num7 = 1145;
								num14 = 1145;
								goto IL_a680;
								IL_8f79:
								if (text == "011")
								{
									num7 = 1593;
									num14 = 1593;
									goto IL_8ff4;
								}
								goto IL_ceda;
								IL_8f33:
								num7 = 413;
								num14 = 413;
								goto IL_8f43;
								IL_8f43:
								if (num8 <= 3736725153u)
								{
									num7 = 120;
									num14 = 120;
									goto IL_8fa8;
								}
								num7 = 579;
								num14 = 579;
								goto IL_9ad0;
								IL_8ff4:
								物品属性_追加刀摄魂一击 += num9;
								物品属性_追加韩摄魂一击 += num9;
								num7 = 1756;
								num14 = 1756;
								goto IL_ceda;
								IL_8fa8:
								num7 = 897;
								num14 = 897;
								goto IL_8fb8;
								IL_8fb8:
								if (num8 <= 3652984153u)
								{
									num7 = 1104;
									num14 = 1104;
									goto IL_9027;
								}
								num7 = 1530;
								num14 = 1530;
								goto IL_953a;
								IL_9073:
								if (num8 <= 1657286135)
								{
									num7 = 851;
									num14 = 851;
									goto IL_90fb;
								}
								num7 = 922;
								num14 = 922;
								goto IL_966d;
								IL_9027:
								num7 = 872;
								num14 = 872;
								goto IL_9037;
								IL_9037:
								if (num8 <= 3612840653u)
								{
									num7 = 1285;
									num14 = 1285;
									goto IL_90af;
								}
								num7 = 310;
								num14 = 310;
								goto IL_9313;
								IL_90fb:
								num7 = 1132;
								num14 = 1132;
								goto IL_923d;
								IL_90af:
								num7 = 1029;
								num14 = 1029;
								goto IL_90bf;
								IL_90bf:
								if (num8 != 3596901677u)
								{
									num7 = 397;
									num14 = 397;
									goto IL_910e;
								}
								num7 = 907;
								num14 = 907;
								goto IL_927c;
								IL_96bc:
								num7 = 33;
								num14 = 33;
								goto IL_9ced;
								IL_910e:
								num7 = 689;
								num14 = 689;
								goto IL_911e;
								IL_911e:
								if (num8 != 3612840653u)
								{
									num7 = 215;
									num14 = 215;
									goto IL_9189;
								}
								num7 = 349;
								num14 = 349;
								goto IL_91ac;
								IL_91db:
								if (num8 != 1657286135)
								{
									num7 = 287;
									num14 = 287;
									goto IL_934f;
								}
								num7 = 1081;
								num14 = 1081;
								goto IL_93ae;
								IL_9189:
								num7 = 729;
								num14 = 729;
								goto IL_ceda;
								IL_b62a:
								if (num8 != 1112239947)
								{
									num7 = 905;
									num14 = 905;
									goto IL_baa8;
								}
								bool flag37;
								flag37 = (text == "329");
								num7 = 806;
								num14 = 806;
								return;
								IL_91ac:
								if (text == "370")
								{
									num7 = 453;
									num14 = 453;
									goto IL_921a;
								}
								goto IL_ceda;
								IL_934f:
								num7 = 1750;
								num14 = 1750;
								goto IL_ceda;
								IL_921a:
								物品属性_追加升天一夜魔缠身 += num9;
								num7 = 531;
								num14 = 531;
								goto IL_ceda;
								IL_919c:
								num7 = 1662;
								num14 = 1662;
								goto IL_91db;
								IL_927c:
								if (text == "381")
								{
									num7 = 1569;
									num14 = 1569;
									goto IL_92be;
								}
								goto IL_ceda;
								IL_9e4d:
								num7 = 1170;
								num14 = 1170;
								goto IL_9911;
								IL_92be:
								物品属性_追加升天一长虹贯日 += num9;
								num7 = 1560;
								num14 = 1560;
								goto IL_ceda;
								IL_923d:
								if (num8 != 1640508516)
								{
									num7 = 1726;
									num14 = 1726;
									goto IL_919c;
								}
								num7 = 877;
								num14 = 877;
								goto IL_9576;
								IL_9313:
								if (num8 != 3636206534u)
								{
									num7 = 703;
									num14 = 703;
									goto IL_9362;
								}
								num7 = 544;
								num14 = 544;
								goto IL_94c5;
								IL_93ae:
								if (text == "017")
								{
									num7 = 1450;
									num14 = 1450;
									goto IL_9464;
								}
								goto IL_ceda;
								IL_9362:
								num7 = 640;
								num14 = 640;
								goto IL_9372;
								IL_9372:
								if (num8 != 3652984153u)
								{
									num7 = 1506;
									num14 = 1506;
									goto IL_93e0;
								}
								num7 = 1449;
								num14 = 1449;
								goto IL_9432;
								IL_9464:
								物品属性_追加刀真武绝击 += num9;
								物品属性_追加韩真武绝击 += num9;
								物品属性_追加医真武绝击 += num9;
								num7 = 661;
								num14 = 661;
								goto IL_ceda;
								IL_93e0:
								num7 = 1709;
								num14 = 1709;
								goto IL_ceda;
								IL_9ced:
								if (num8 != 1045276566)
								{
									num7 = 1100;
									num14 = 1100;
									goto IL_9e4d;
								}
								num7 = 646;
								num14 = 646;
								goto IL_a292;
								IL_9432:
								if (!(text == "068"))
								{
									num7 = 1705;
									num14 = 1705;
									goto IL_94a7;
								}
								goto IL_ceda;
								IL_9576:
								if (text == "016")
								{
									num7 = 1649;
									num14 = 1649;
									goto IL_95f1;
								}
								goto IL_ceda;
								IL_94a7:
								num7 = 5;
								num14 = 5;
								goto IL_ceda;
								IL_9911:
								if (num8 != 1046115209)
								{
									num7 = 1255;
									num14 = 1255;
									goto IL_a0a1;
								}
								num7 = 1641;
								num14 = 1641;
								goto IL_9e08;
								IL_94c5:
								if (!(text == "069"))
								{
									num7 = 858;
									num14 = 858;
									goto IL_951a;
								}
								goto IL_ceda;
								IL_b029:
								if (num8 != 1062892828)
								{
									num7 = 1323;
									num14 = 1323;
									goto IL_b0bd;
								}
								num7 = 1728;
								num14 = 1728;
								goto IL_d31f;
								IL_951a:
								num7 = 1074;
								num14 = 1074;
								goto IL_ceda;
								IL_93f3:
								if (num8 <= 1046115209)
								{
									num7 = 457;
									num14 = 457;
									goto IL_96bc;
								}
								num7 = 211;
								num14 = 211;
								goto IL_a4ff;
								IL_953a:
								if (num8 <= 3703169915u)
								{
									num7 = 1712;
									num14 = 1712;
									goto IL_95a5;
								}
								num7 = 1224;
								num14 = 1224;
								goto IL_9824;
								IL_95f1:
								物品属性_追加刀霸气破甲 += num9;
								物品属性_追加韩霸气破甲 += num9;
								num7 = 1195;
								num14 = 1195;
								goto IL_ceda;
								IL_95a5:
								num7 = 589;
								num14 = 589;
								goto IL_95b5;
								IL_95b5:
								if (num8 != 3686392296u)
								{
									num7 = 1098;
									num14 = 1098;
									goto IL_9624;
								}
								num7 = 155;
								num14 = 155;
								goto IL_975d;
								IL_966d:
								if (num8 != 1664339536)
								{
									num7 = 1278;
									num14 = 1278;
									goto IL_96f8;
								}
								num7 = 1188;
								num14 = 1188;
								goto IL_9d5b;
								IL_9624:
								num7 = 298;
								num14 = 298;
								goto IL_9634;
								IL_9634:
								if (num8 != 3703169915u)
								{
									num7 = 1583;
									num14 = 1583;
									goto IL_96a9;
								}
								num7 = 1003;
								num14 = 1003;
								goto IL_96c9;
								IL_96f8:
								num7 = 1070;
								num14 = 1070;
								goto IL_9786;
								IL_96a9:
								num7 = 1611;
								num14 = 1611;
								goto IL_ceda;
								IL_9786:
								if (num8 != 1674063754)
								{
									num7 = 379;
									num14 = 379;
									goto IL_99b5;
								}
								num7 = 856;
								num14 = 856;
								goto IL_9be9;
								IL_96c9:
								if (text == "071")
								{
									num7 = 1582;
									num14 = 1582;
									goto IL_9708;
								}
								goto IL_ceda;
								IL_9e08:
								if (text == "341")
								{
									num7 = 566;
									num14 = 566;
									goto IL_b7fd;
								}
								goto IL_a0f0;
								IL_9708:
								物品属性_追加刺三花聚顶 += num9;
								num7 = 1363;
								num14 = 1363;
								goto IL_ceda;
								IL_a0a1:
								num7 = 706;
								num14 = 706;
								goto IL_ab21;
								IL_975d:
								if (text == "070")
								{
									num7 = 12;
									num14 = 12;
									goto IL_97c5;
								}
								goto IL_ceda;
								IL_99b5:
								num7 = 894;
								num14 = 894;
								goto IL_98bf;
								IL_97c5:
								物品属性_追加刺荆轲之怒 += num9;
								num7 = 1169;
								num14 = 1169;
								goto IL_ceda;
								IL_9dc3:
								num7 = 1060;
								num14 = 1060;
								goto IL_9f47;
								IL_9824:
								if (num8 != 3719947534u)
								{
									num7 = 283;
									num14 = 283;
									goto IL_9873;
								}
								num7 = 475;
								num14 = 475;
								goto IL_99c8;
								IL_98bf:
								if (num8 != 1681117155)
								{
									num7 = 1236;
									num14 = 1236;
									goto IL_997f;
								}
								num7 = 196;
								num14 = 196;
								goto IL_9b0c;
								IL_9873:
								num7 = 456;
								num14 = 456;
								goto IL_9883;
								IL_9883:
								if (num8 != 3736725153u)
								{
									num7 = 1231;
									num14 = 1231;
									goto IL_98fe;
								}
								num7 = 317;
								num14 = 317;
								goto IL_9950;
								IL_997f:
								num7 = 1090;
								num14 = 1090;
								goto IL_ceda;
								IL_98fe:
								num7 = 1701;
								num14 = 1701;
								goto IL_ceda;
								IL_a0f0:
								num7 = 237;
								num14 = 237;
								return;
								IL_9950:
								if (text == "073")
								{
									num7 = 1699;
									num14 = 1699;
									goto IL_9992;
								}
								goto IL_ceda;
								IL_9b0c:
								if (!(text == "105"))
								{
									num7 = 1201;
									num14 = 1201;
									goto IL_9b8a;
								}
								goto IL_ceda;
								IL_9992:
								物品属性_追加刺一招残杀 += num9;
								num7 = 518;
								num14 = 518;
								goto IL_ceda;
								IL_b7fd:
								物品属性_追加升天二千钧压驼 += num9;
								num7 = 1149;
								num14 = 1149;
								goto IL_a0f0;
								IL_99c8:
								if (text == "072")
								{
									num7 = 889;
									num14 = 889;
									goto IL_9a0a;
								}
								goto IL_ceda;
								IL_a487:
								num7 = 1538;
								num14 = 1538;
								goto IL_b029;
								IL_9a0a:
								物品属性_追加刀连环飞舞 += num9;
								物品属性_追加剑连环飞舞 += num9;
								物品属性_追加枪连环飞舞 += num9;
								物品属性_追加刺连环飞舞 += num9;
								num7 = 909;
								num14 = 909;
								goto IL_ceda;
								IL_8802:
								num7 = 1126;
								num14 = 1126;
								goto IL_ceda;
								IL_9ad0:
								if (num8 <= 3753796962u)
								{
									num7 = 1147;
									num14 = 1147;
									goto IL_9b3e;
								}
								num7 = 1621;
								num14 = 1621;
								goto IL_a0b4;
								IL_9b8a:
								num7 = 915;
								num14 = 915;
								goto IL_ceda;
								IL_9b3e:
								num7 = 443;
								num14 = 443;
								goto IL_9b4e;
								IL_9b4e:
								if (num8 <= 3753502772u)
								{
									num7 = 842;
									num14 = 842;
									goto IL_9b9d;
								}
								num7 = 1176;
								num14 = 1176;
								goto IL_9e60;
								IL_9be9:
								if (text == "014")
								{
									num7 = 1073;
									num14 = 1073;
									goto IL_9c67;
								}
								goto IL_ceda;
								IL_9b9d:
								num7 = 1034;
								num14 = 1034;
								goto IL_9bad;
								IL_9bad:
								if (num8 != 3736872248u)
								{
									num7 = 722;
									num14 = 722;
									goto IL_9c18;
								}
								num7 = 807;
								num14 = 807;
								goto IL_9dd6;
								IL_9c67:
								物品属性_追加刀狂风万破 += num9;
								物品属性_追加剑狂风万破 += num9;
								物品属性_追加枪狂风万破 += num9;
								物品属性_追加弓狂风万破 += num9;
								物品属性_追加韩狂风万破 += num9;
								物品属性_追加谭狂风万破 += num9;
								num7 = 1706;
								num14 = 1706;
								goto IL_ceda;
								IL_9c18:
								num7 = 733;
								num14 = 733;
								goto IL_9c28;
								IL_9c28:
								if (num8 != 3753502772u)
								{
									num7 = 1466;
									num14 = 1466;
									goto IL_9cda;
								}
								num7 = 197;
								num14 = 197;
								goto IL_9d2c;
								IL_9d5b:
								if (!(text == "104"))
								{
									num7 = 741;
									num14 = 741;
									goto IL_9e9c;
								}
								goto IL_ceda;
								IL_9cda:
								num7 = 756;
								num14 = 756;
								goto IL_ceda;
								IL_a9df:
								if (num8 != 1063039923)
								{
									num7 = 471;
									num14 = 471;
									goto IL_ad8f;
								}
								num7 = 590;
								num14 = 590;
								goto IL_9157;
								IL_9d2c:
								if (text == "074")
								{
									num7 = 1334;
									num14 = 1334;
									goto IL_9d90;
								}
								goto IL_ceda;
								IL_9e9c:
								num7 = 181;
								num14 = 181;
								goto IL_ceda;
								IL_9d90:
								物品属性_追加刺心神凝聚 += num9;
								物品属性_追加弓心神凝聚 += num9;
								num7 = 404;
								num14 = 404;
								goto IL_ceda;
								IL_baa8:
								num7 = 736;
								num14 = 736;
								goto IL_bf3d;
								IL_9dd6:
								if (!(text == "063"))
								{
									num7 = 1202;
									num14 = 1202;
									goto IL_9e3a;
								}
								goto IL_ceda;
								IL_d221:
								num7 = 111;
								num14 = 111;
								return;
								IL_9e3a:
								num7 = 723;
								num14 = 723;
								goto IL_ceda;
								IL_a292:
								if (text == "331")
								{
									num7 = 1281;
									num14 = 1281;
									goto IL_a25c;
								}
								goto IL_a574;
								IL_9e60:
								if (num8 != 3753649867u)
								{
									num7 = 140;
									num14 = 140;
									goto IL_9eaf;
								}
								num7 = 727;
								num14 = 727;
								goto IL_a01d;
								IL_9ef5:
								if (num8 <= 1747536083)
								{
									num7 = 838;
									num14 = 838;
									goto IL_9fb5;
								}
								num7 = 824;
								num14 = 824;
								goto IL_b956;
								IL_9eaf:
								num7 = 677;
								num14 = 677;
								goto IL_9ebf;
								IL_9ebf:
								if (num8 != 3753796962u)
								{
									num7 = 918;
									num14 = 918;
									goto IL_9f34;
								}
								num7 = 27;
								num14 = 27;
								goto IL_9f86;
								IL_9fb5:
								num7 = 1007;
								num14 = 1007;
								goto IL_a04f;
								IL_9f34:
								num7 = 1091;
								num14 = 1091;
								goto IL_ceda;
								IL_a04f:
								if (num8 <= 1714819488)
								{
									num7 = 1727;
									num14 = 1727;
									goto IL_a31d;
								}
								num7 = 1377;
								num14 = 1377;
								goto IL_acab;
								IL_9f86:
								if (text == "058")
								{
									num7 = 1544;
									num14 = 1544;
									goto IL_9fc8;
								}
								goto IL_ceda;
								IL_9f47:
								if (num8 <= 1063039923)
								{
									num7 = 692;
									num14 = 692;
									goto IL_a487;
								}
								num7 = 515;
								num14 = 515;
								goto IL_c532;
								IL_9fc8:
								物品属性_追加升天一护身气甲 += num9;
								num7 = 1128;
								num14 = 1128;
								goto IL_ceda;
								IL_a25c:
								物品属性_追加升天二以退为进 += num9;
								num7 = 536;
								num14 = 536;
								goto IL_a574;
								IL_a01d:
								if (!(text == "062"))
								{
									num7 = 1383;
									num14 = 1383;
									goto IL_a08e;
								}
								goto IL_ceda;
								IL_a31d:
								num7 = 251;
								num14 = 251;
								goto IL_a149;
								IL_a08e:
								num7 = 829;
								num14 = 829;
								goto IL_ceda;
								IL_b0bd:
								num7 = 667;
								num14 = 667;
								goto IL_a9df;
								IL_a0b4:
								if (num8 <= 3770427486u)
								{
									num7 = 538;
									num14 = 538;
									goto IL_a103;
								}
								num7 = 449;
								num14 = 449;
								goto IL_a330;
								IL_a149:
								if (num8 <= 1697894774)
								{
									num7 = 1392;
									num14 = 1392;
									goto IL_a1c8;
								}
								num7 = 353;
								num14 = 353;
								goto IL_ac30;
								IL_a103:
								num7 = 25;
								num14 = 25;
								goto IL_a10d;
								IL_a10d:
								if (num8 != 3770280391u)
								{
									num7 = 945;
									num14 = 945;
									goto IL_a185;
								}
								num7 = 1127;
								num14 = 1127;
								goto IL_a2c1;
								IL_a1c8:
								num7 = 1645;
								num14 = 1645;
								goto IL_a1eb;
								IL_a185:
								num7 = 609;
								num14 = 609;
								goto IL_a195;
								IL_a195:
								if (num8 != 3770427486u)
								{
									num7 = 495;
									num14 = 495;
									goto IL_a1d8;
								}
								num7 = 14;
								num14 = 14;
								goto IL_a22a;
								IL_a79c:
								if (num8 != 1061907090)
								{
									num7 = 521;
									num14 = 521;
									goto IL_a99d;
								}
								bool flag36;
								flag36 = (text == "326");
								num7 = 491;
								num14 = 491;
								return;
								IL_a1d8:
								num7 = 273;
								num14 = 273;
								goto IL_ceda;
								IL_a2f0:
								num7 = 72;
								num14 = 72;
								goto IL_a36c;
								IL_a22a:
								if (!(text == "061"))
								{
									num7 = 975;
									num14 = 975;
									goto IL_a27f;
								}
								goto IL_ceda;
								IL_a36c:
								if (num8 != 1697894774)
								{
									num7 = 577;
									num14 = 577;
									goto IL_a3ec;
								}
								num7 = 450;
								num14 = 450;
								goto IL_a442;
								IL_a27f:
								num7 = 1407;
								num14 = 1407;
								goto IL_ceda;
								IL_a1eb:
								if (num8 != 1690841373)
								{
									num7 = 771;
									num14 = 771;
									goto IL_a2f0;
								}
								num7 = 693;
								num14 = 693;
								goto IL_a618;
								IL_a2c1:
								if (text == "075")
								{
									num7 = 403;
									num14 = 403;
									goto IL_a2fa;
								}
								goto IL_ceda;
								IL_a99d:
								num7 = 1262;
								num14 = 1262;
								goto IL_a8d7;
								IL_a2fa:
								物品属性_追加刺致手绝命 += num9;
								num7 = 1330;
								num14 = 1330;
								goto IL_ceda;
								IL_5074:
								物品属性_追加升天四满月狂风 += num9;
								num7 = 129;
								num14 = 129;
								goto IL_ceda;
								IL_a330:
								if (num8 != 3770574581u)
								{
									num7 = 1204;
									num14 = 1204;
									goto IL_a3a8;
								}
								num7 = 1397;
								num14 = 1397;
								goto IL_a5e9;
								IL_a3ec:
								num7 = 587;
								num14 = 587;
								goto IL_ceda;
								IL_a3a8:
								num7 = 420;
								num14 = 420;
								goto IL_a3b8;
								IL_a3b8:
								if (num8 != 3778069267u)
								{
									num7 = 1;
									num14 = 1;
									goto IL_a3ff;
								}
								num7 = 483;
								num14 = 483;
								goto IL_a545;
								IL_a442:
								if (!(text == "106"))
								{
									num7 = 1480;
									num14 = 1480;
									goto IL_a4c9;
								}
								goto IL_ceda;
								IL_a3ff:
								num7 = 1124;
								num14 = 1124;
								goto IL_a40f;
								IL_a40f:
								if (num8 != 3787058010u)
								{
									num7 = 870;
									num14 = 870;
									goto IL_a474;
								}
								num7 = 67;
								num14 = 67;
								goto IL_a49a;
								IL_a4c9:
								num7 = 1282;
								num14 = 1282;
								goto IL_ceda;
								IL_a474:
								num7 = 304;
								num14 = 304;
								goto IL_ceda;
								IL_c5a3:
								num7 = 926;
								num14 = 926;
								return;
								IL_a49a:
								if (text == "076")
								{
									num7 = 1235;
									num14 = 1235;
									goto IL_a4dc;
								}
								goto IL_ceda;
								IL_a618:
								if (text == "015")
								{
									num7 = 1533;
									num14 = 1533;
									goto IL_b145;
								}
								goto IL_ceda;
								IL_a4dc:
								物品属性_追加刺先发制人 += num9;
								num7 = 914;
								num14 = 914;
								goto IL_ceda;
								IL_3e4f:
								num7 = 238;
								num14 = 238;
								goto IL_ceda;
								IL_a545:
								if (text == "170")
								{
									num7 = 967;
									num14 = 967;
									goto IL_a587;
								}
								goto IL_ceda;
								IL_ab21:
								num7 = 476;
								num14 = 476;
								return;
								IL_a587:
								物品属性_追加升天三无情打击 += num9;
								num7 = 1273;
								num14 = 1273;
								goto IL_ceda;
								IL_a8d7:
								if (num8 != 1062054185)
								{
									num7 = 623;
									num14 = 623;
									goto IL_ab21;
								}
								num7 = 1185;
								num14 = 1185;
								goto IL_b4ac;
								IL_a5e9:
								if (text == "059")
								{
									num7 = 546;
									num14 = 546;
									goto IL_a64a;
								}
								goto IL_ceda;
								IL_b145:
								物品属性_追加刀四两千斤 += num9;
								num7 = 399;
								num14 = 399;
								goto IL_ceda;
								IL_a64a:
								物品属性_追加医九天真气 += num9;
								num7 = 670;
								num14 = 670;
								goto IL_ceda;
								IL_8d9b:
								if (num8 != 1096595161)
								{
									num7 = 1172;
									num14 = 1172;
									goto IL_604f;
								}
								bool flag34;
								flag34 = (text == "356");
								num7 = 1251;
								num14 = 1251;
								return;
								IL_a680:
								if (num8 <= 3837537962u)
								{
									num7 = 900;
									num14 = 900;
									goto IL_a6cf;
								}
								num7 = 946;
								num14 = 946;
								goto IL_b168;
								IL_a6bc:
								num7 = 686;
								num14 = 686;
								goto IL_a79c;
								IL_a6cf:
								num7 = 731;
								num14 = 731;
								goto IL_a6df;
								IL_a6df:
								if (num8 <= 3803982724u)
								{
									num7 = 1710;
									num14 = 1710;
									goto IL_a750;
								}
								num7 = 1178;
								num14 = 1178;
								goto IL_ac6f;
								IL_ea54:
								物品属性_追加升天四望梅添花 += num9;
								num7 = 1114;
								num14 = 1114;
								goto IL_ceda;
								IL_a750:
								num7 = 1008;
								num14 = 1008;
								goto IL_a760;
								IL_a760:
								if (num8 <= 3787352200u)
								{
									num7 = 478;
									num14 = 478;
									goto IL_a7e8;
								}
								num7 = 1434;
								num14 = 1434;
								goto IL_aa44;
								IL_a834:
								if (num8 != 1714819488)
								{
									num7 = 278;
									num14 = 278;
									goto IL_a8b1;
								}
								num7 = 937;
								num14 = 937;
								goto IL_a945;
								IL_a7e8:
								num7 = 1364;
								num14 = 1364;
								goto IL_a7f8;
								IL_a7f8:
								if (num8 != 3787205105u)
								{
									num7 = 1047;
									num14 = 1047;
									goto IL_a870;
								}
								num7 = 290;
								num14 = 290;
								goto IL_a9b0;
								IL_a8b1:
								num7 = 1333;
								num14 = 1333;
								goto IL_ceda;
								IL_a870:
								num7 = 8;
								num14 = 8;
								goto IL_a878;
								IL_a878:
								if (num8 != 3787352200u)
								{
									num7 = 1658;
									num14 = 1658;
									goto IL_a8c4;
								}
								num7 = 1703;
								num14 = 1703;
								goto IL_a916;
								IL_a945:
								if (!(text == "117"))
								{
									num7 = 854;
									num14 = 854;
									goto IL_aa80;
								}
								goto IL_ceda;
								IL_a8c4:
								num7 = 286;
								num14 = 286;
								goto IL_ceda;
								IL_aeb1:
								num7 = 175;
								num14 = 175;
								return;
								IL_a916:
								if (text == "056")
								{
									num7 = 1191;
									num14 = 1191;
									goto IL_a97a;
								}
								goto IL_ceda;
								IL_aa80:
								num7 = 983;
								num14 = 983;
								goto IL_ceda;
								IL_a97a:
								物品属性_追加医吸星大法 += num9;
								num7 = 871;
								num14 = 871;
								goto IL_ceda;
								IL_b0ff:
								物品属性_追加升天一破甲刺魂 += num9;
								num7 = 1338;
								num14 = 1338;
								goto IL_aeb1;
								IL_a9b0:
								if (text == "060")
								{
									num7 = 1535;
									num14 = 1535;
									goto IL_aa1e;
								}
								goto IL_ceda;
								IL_b4ac:
								if (text == "330")
								{
									num7 = 1033;
									num14 = 1033;
									goto IL_b0ff;
								}
								goto IL_aeb1;
								IL_aa1e:
								num7 = 1483;
								num14 = 1483;
								goto IL_ceda;
								IL_bf3d:
								if (num8 != 1112387042)
								{
									num7 = 744;
									num14 = 744;
									goto IL_c5a3;
								}
								bool flag38;
								flag38 = (text == "335");
								num7 = 444;
								num14 = 444;
								return;
								IL_aa44:
								if (num8 != 3803835629u)
								{
									num7 = 161;
									num14 = 161;
									goto IL_aa93;
								}
								num7 = 533;
								num14 = 533;
								goto IL_ab9f;
								IL_aadc:
								if (!(text == "107"))
								{
									num7 = 940;
									num14 = 940;
									goto IL_ab66;
								}
								goto IL_ceda;
								IL_aa93:
								num7 = 818;
								num14 = 818;
								goto IL_aaa3;
								IL_aaa3:
								if (num8 != 3803982724u)
								{
									num7 = 752;
									num14 = 752;
									goto IL_ab0e;
								}
								num7 = 1540;
								num14 = 1540;
								goto IL_ab34;
								IL_ab66:
								num7 = 597;
								num14 = 597;
								goto IL_ceda;
								IL_ab0e:
								num7 = 1261;
								num14 = 1261;
								goto IL_ceda;
								IL_a4ff:
								if (num8 != 1046262304)
								{
									num7 = 1757;
									num14 = 1757;
									goto IL_a6bc;
								}
								bool flag35;
								flag35 = (text == "355");
								num7 = 40;
								num14 = 40;
								return;
								IL_ab34:
								if (!(text == "067"))
								{
									num7 = 1494;
									num14 = 1494;
									goto IL_ab79;
								}
								goto IL_ceda;
								IL_acab:
								if (num8 <= 1731450012)
								{
									num7 = 327;
									num14 = 327;
									goto IL_ad33;
								}
								num7 = 1023;
								num14 = 1023;
								goto IL_b275;
								IL_ab79:
								num7 = 1272;
								num14 = 1272;
								goto IL_ceda;
								IL_9157:
								if (text == "354")
								{
									num7 = 1240;
									num14 = 1240;
									goto IL_ea54;
								}
								goto IL_ceda;
								IL_ab9f:
								if (text == "077")
								{
									num7 = 344;
									num14 = 344;
									goto IL_ac0d;
								}
								goto IL_ceda;
								IL_ad8f:
								num7 = 1248;
								num14 = 1248;
								goto IL_ceda;
								IL_ac0d:
								物品属性_追加刺千株万手 += num9;
								num7 = 315;
								num14 = 315;
								goto IL_ceda;
								IL_aa31:
								num7 = 1592;
								num14 = 1592;
								goto IL_a834;
								IL_ac6f:
								if (num8 <= 3820760343u)
								{
									num7 = 411;
									num14 = 411;
									goto IL_ace7;
								}
								num7 = 1430;
								num14 = 1430;
								goto IL_af46;
								IL_ad33:
								num7 = 1606;
								num14 = 1606;
								goto IL_ae49;
								IL_ace7:
								num7 = 1497;
								num14 = 1497;
								goto IL_acf7;
								IL_acf7:
								if (num8 != 3804129819u)
								{
									num7 = 318;
									num14 = 318;
									goto IL_ad46;
								}
								num7 = 206;
								num14 = 206;
								goto IL_ae88;
								IL_b40b:
								if (num8 > 1146928018)
								{
									num7 = 1517;
									num14 = 1517;
									goto IL_b38b;
								}
								num7 = 1064;
								num14 = 1064;
								goto IL_97e8;
								IL_ad46:
								num7 = 631;
								num14 = 631;
								goto IL_ad56;
								IL_ad56:
								if (num8 != 3820760343u)
								{
									num7 = 688;
									num14 = 688;
									goto IL_ada2;
								}
								num7 = 1508;
								num14 = 1508;
								goto IL_adc5;
								IL_adf7:
								if (num8 != 1731450012)
								{
									num7 = 1495;
									num14 = 1495;
									goto IL_af82;
								}
								num7 = 1203;
								num14 = 1203;
								goto IL_afe1;
								IL_ada2:
								num7 = 180;
								num14 = 180;
								goto IL_ceda;
								IL_b38b:
								num7 = 170;
								num14 = 170;
								goto IL_b514;
								IL_adc5:
								if (!(text == "066"))
								{
									num7 = 1604;
									num14 = 1604;
									goto IL_ae36;
								}
								goto IL_ceda;
								IL_af82:
								num7 = 306;
								num14 = 306;
								goto IL_ceda;
								IL_ae36:
								num7 = 1579;
								num14 = 1579;
								goto IL_ceda;
								IL_adb5:
								num7 = 296;
								num14 = 296;
								goto IL_adf7;
								IL_ae88:
								if (text == "057")
								{
									num7 = 60;
									num14 = 60;
									goto IL_aec4;
								}
								goto IL_ceda;
								IL_b514:
								if (num8 <= 1287737232)
								{
									num7 = 319;
									num14 = 319;
									goto IL_b79e;
								}
								num7 = 93;
								num14 = 93;
								goto IL_eb22;
								IL_aec4:
								物品属性_追加刀真武绝击 += num9;
								物品属性_追加韩真武绝击 += num9;
								物品属性_追加医真武绝击 += num9;
								num7 = 1409;
								num14 = 1409;
								goto IL_ceda;
								IL_ae49:
								if (num8 != 1730758464)
								{
									num7 = 1734;
									num14 = 1734;
									goto IL_adb5;
								}
								num7 = 439;
								num14 = 439;
								goto IL_b1a4;
								IL_af46:
								if (num8 != 3820907438u)
								{
									num7 = 1745;
									num14 = 1745;
									goto IL_af95;
								}
								num7 = 1275;
								num14 = 1275;
								goto IL_b0d0;
								IL_afe1:
								if (!(text == "100"))
								{
									num7 = 1130;
									num14 = 1130;
									goto IL_b097;
								}
								goto IL_ceda;
								IL_af95:
								num7 = 1740;
								num14 = 1740;
								goto IL_afa5;
								IL_afa5:
								if (num8 != 3837537962u)
								{
									num7 = 1042;
									num14 = 1042;
									goto IL_b016;
								}
								num7 = 1733;
								num14 = 1733;
								goto IL_b065;
								IL_b097:
								num7 = 1463;
								num14 = 1463;
								goto IL_ceda;
								IL_b016:
								num7 = 585;
								num14 = 585;
								goto IL_ceda;
								IL_d31f:
								if (!(text == "346"))
								{
									num7 = 258;
									num14 = 258;
									goto IL_c691;
								}
								goto IL_ceda;
								IL_b065:
								if (!(text == "065"))
								{
									num7 = 673;
									num14 = 673;
									goto IL_b0aa;
								}
								goto IL_ceda;
								IL_b1a4:
								if (!(text == "148"))
								{
									num7 = 13;
									num14 = 13;
									goto IL_b21c;
								}
								goto IL_ceda;
								IL_b0aa:
								num7 = 1068;
								num14 = 1068;
								goto IL_ceda;
								IL_c691:
								num7 = 1438;
								num14 = 1438;
								goto IL_ceda;
								IL_b0d0:
								if (text == "054")
								{
									num7 = 930;
									num14 = 930;
									goto IL_b122;
								}
								goto IL_ceda;
								IL_b79e:
								num7 = 1280;
								num14 = 1280;
								goto IL_b869;
								IL_b122:
								物品属性_追加医妙手回春 += num9;
								num7 = 1702;
								num14 = 1702;
								goto IL_ceda;
								IL_ac30:
								if (num8 != 1714672393)
								{
									num7 = 714;
									num14 = 714;
									goto IL_aa31;
								}
								num7 = 294;
								num14 = 294;
								goto IL_aadc;
								IL_b168:
								if (num8 <= 3855301319u)
								{
									num7 = 1589;
									num14 = 1589;
									goto IL_b1d0;
								}
								num7 = 1154;
								num14 = 1154;
								goto IL_b768;
								IL_b21c:
								num7 = 1406;
								num14 = 1406;
								goto IL_ceda;
								IL_b1d0:
								num7 = 1561;
								num14 = 1561;
								goto IL_b1e0;
								IL_b1e0:
								if (num8 <= 3854315581u)
								{
									num7 = 984;
									num14 = 984;
									goto IL_b22f;
								}
								num7 = 1352;
								num14 = 1352;
								goto IL_b4de;
								IL_b275:
								if (num8 != 1731597107)
								{
									num7 = 1708;
									num14 = 1708;
									goto IL_b2fa;
								}
								num7 = 365;
								num14 = 365;
								goto IL_b6fd;
								IL_b22f:
								num7 = 1614;
								num14 = 1614;
								goto IL_b23f;
								IL_b23f:
								if (num8 != 3837685057u)
								{
									num7 = 622;
									num14 = 622;
									goto IL_b2b1;
								}
								num7 = 100;
								num14 = 100;
								goto IL_b447;
								IL_b2fa:
								num7 = 1413;
								num14 = 1413;
								goto IL_b31d;
								IL_b2b1:
								num7 = 1381;
								num14 = 1381;
								goto IL_b2c1;
								IL_b2c1:
								if (num8 != 3854315581u)
								{
									num7 = 1062;
									num14 = 1062;
									goto IL_b30a;
								}
								num7 = 1557;
								num14 = 1557;
								goto IL_b35c;
								IL_b9c4:
								num7 = 1588;
								num14 = 1588;
								goto IL_beb8;
								IL_b30a:
								num7 = 1656;
								num14 = 1656;
								goto IL_ceda;
								IL_b476:
								num7 = 845;
								num14 = 845;
								goto IL_ceda;
								IL_b35c:
								if (text == "064")
								{
									num7 = 1714;
									num14 = 1714;
									goto IL_b39e;
								}
								goto IL_ceda;
								IL_beb8:
								if (num8 <= 1163705637)
								{
									num7 = 1471;
									num14 = 1471;
									goto IL_bdd4;
								}
								num7 = 772;
								num14 = 772;
								goto IL_c713;
								IL_b39e:
								物品属性_追加刀狂风万破 += num9;
								物品属性_追加剑狂风万破 += num9;
								物品属性_追加枪狂风万破 += num9;
								物品属性_追加弓狂风万破 += num9;
								物品属性_追加韩狂风万破 += num9;
								物品属性_追加谭狂风万破 += num9;
								num7 = 18;
								num14 = 18;
								goto IL_ceda;
								IL_b31d:
								if (num8 != 1747536083)
								{
									num7 = 1182;
									num14 = 1182;
									goto IL_b476;
								}
								num7 = 145;
								num14 = 145;
								goto IL_b699;
								IL_b447:
								if (text == "055")
								{
									num7 = 1731;
									num14 = 1731;
									goto IL_b489;
								}
								goto IL_ceda;
								IL_b699:
								if (!(text == "149"))
								{
									num7 = 1152;
									num14 = 1152;
									goto IL_b5e8;
								}
								goto IL_ceda;
								IL_b489:
								物品属性_追加医长功攻击 += num9;
								num7 = 1206;
								num14 = 1206;
								goto IL_ceda;
								IL_b869:
								if (num8 <= 1180336161)
								{
									num7 = 480;
									num14 = 480;
									goto IL_b9c4;
								}
								num7 = 1620;
								num14 = 1620;
								goto IL_492d;
								IL_b4de:
								if (num8 != 3854462676u)
								{
									num7 = 84;
									num14 = 84;
									goto IL_b54d;
								}
								num7 = 1166;
								num14 = 1166;
								goto IL_b6ce;
								IL_c01b:
								num7 = 1643;
								num14 = 1643;
								goto IL_c2ad;
								IL_b54d:
								num7 = 957;
								num14 = 957;
								goto IL_b55d;
								IL_b55d:
								if (num8 != 3855301319u)
								{
									num7 = 1485;
									num14 = 1485;
									goto IL_b5d5;
								}
								num7 = 576;
								num14 = 576;
								goto IL_b5fb;
								IL_c532:
								if (num8 != 1078684709)
								{
									num7 = 1446;
									num14 = 1446;
									goto IL_c01b;
								}
								num7 = 599;
								num14 = 599;
								goto IL_d416;
								IL_b5d5:
								num7 = 610;
								num14 = 610;
								goto IL_ceda;
								IL_b6fd:
								if (!(text == "116"))
								{
									num7 = 1337;
									num14 = 1337;
									goto IL_b9fa;
								}
								goto IL_ceda;
								IL_b5fb:
								if (text == "000")
								{
									num7 = 1404;
									num14 = 1404;
									goto IL_b676;
								}
								goto IL_ceda;
								IL_bdd4:
								num7 = 1453;
								num14 = 1453;
								goto IL_bb59;
								IL_b676:
								物品属性_全部气功等级增加 += num9;
								num7 = 222;
								num14 = 222;
								goto IL_ceda;
								IL_b5e8:
								num7 = 1693;
								num14 = 1693;
								goto IL_ceda;
								IL_b6ce:
								if (text == "052")
								{
									num7 = 1498;
									num14 = 1498;
									goto IL_b732;
								}
								goto IL_ceda;
								IL_b9fa:
								num7 = 460;
								num14 = 460;
								goto IL_ceda;
								IL_b732:
								物品属性_追加医体血倍增 += num9;
								num7 = 568;
								num14 = 568;
								goto IL_ceda;
								IL_ddb1:
								if (num8 != 1079670447)
								{
									num7 = 1523;
									num14 = 1523;
									goto IL_e9f5;
								}
								num7 = 1753;
								num14 = 1753;
								goto IL_ef06;
								IL_b768:
								if (num8 <= 3888017914u)
								{
									num7 = 37;
									num14 = 37;
									goto IL_b7b1;
								}
								num7 = 178;
								num14 = 178;
								goto IL_ba0d;
								IL_a574:
								num7 = 1571;
								num14 = 1571;
								return;
								IL_b7b1:
								num7 = 1164;
								num14 = 1164;
								goto IL_b7c1;
								IL_b7c1:
								if (num8 != 3871240295u)
								{
									num7 = 1677;
									num14 = 1677;
									goto IL_b820;
								}
								num7 = 861;
								num14 = 861;
								goto IL_b995;
								IL_bb59:
								if (num8 != 1163558542)
								{
									num7 = 1629;
									num14 = 1629;
									goto IL_bd7b;
								}
								num7 = 572;
								num14 = 572;
								goto IL_cae3;
								IL_b820:
								num7 = 1657;
								num14 = 1657;
								goto IL_b830;
								IL_b830:
								if (num8 != 3888017914u)
								{
									num7 = 1150;
									num14 = 1150;
									goto IL_b8a8;
								}
								num7 = 427;
								num14 = 427;
								goto IL_b8cb;
								IL_b8fa:
								if (num8 <= 1748374726)
								{
									num7 = 85;
									num14 = 85;
									goto IL_ba49;
								}
								num7 = 903;
								num14 = 903;
								goto IL_c10a;
								IL_b8a8:
								num7 = 893;
								num14 = 893;
								goto IL_ceda;
								IL_bd7b:
								num7 = 760;
								num14 = 760;
								goto IL_be33;
								IL_b8cb:
								if (text == "050")
								{
									num7 = 157;
									num14 = 157;
									goto IL_b933;
								}
								goto IL_ceda;
								IL_ba49:
								num7 = 588;
								num14 = 588;
								goto IL_bc6f;
								IL_b933:
								物品属性_追加医运气行心 += num9;
								num7 = 1676;
								num14 = 1676;
								goto IL_ceda;
								IL_b8bb:
								num7 = 300;
								num14 = 300;
								goto IL_b8fa;
								IL_b995:
								if (text == "053")
								{
									num7 = 369;
									num14 = 369;
									goto IL_b9d7;
								}
								goto IL_ceda;
								IL_bc6f:
								if (num8 != 1748227631)
								{
									num7 = 1552;
									num14 = 1552;
									goto IL_bbfd;
								}
								num7 = 82;
								num14 = 82;
								goto IL_c84f;
								IL_b9d7:
								物品属性_追加医洗髓易经 += num9;
								num7 = 187;
								num14 = 187;
								goto IL_ceda;
								IL_b956:
								if (num8 <= 1765152345)
								{
									num7 = 168;
									num14 = 168;
									goto IL_b8bb;
								}
								num7 = 174;
								num14 = 174;
								goto IL_c409;
								IL_ba0d:
								if (num8 != 3904795533u)
								{
									num7 = 817;
									num14 = 817;
									goto IL_ba5c;
								}
								num7 = 516;
								num14 = 516;
								goto IL_bca8;
								IL_e0cc:
								num7 = 1722;
								num14 = 1722;
								goto IL_fb43;
								IL_ba5c:
								num7 = 1006;
								num14 = 1006;
								goto IL_ba6c;
								IL_ba6c:
								if (num8 != 4113327457u)
								{
									num7 = 320;
									num14 = 320;
									goto IL_babb;
								}
								num7 = 794;
								num14 = 794;
								goto IL_bc10;
								IL_bb07:
								if (num8 != 1748374726)
								{
									num7 = 1622;
									num14 = 1622;
									goto IL_bbc7;
								}
								num7 = 1197;
								num14 = 1197;
								goto IL_bcd7;
								IL_babb:
								num7 = 380;
								num14 = 380;
								goto IL_bacb;
								IL_bacb:
								if (num8 != 4146044052u)
								{
									num7 = 370;
									num14 = 370;
									goto IL_bb46;
								}
								num7 = 1013;
								num14 = 1013;
								goto IL_bb98;
								IL_bbc7:
								num7 = 1324;
								num14 = 1324;
								goto IL_ceda;
								IL_bb46:
								num7 = 1550;
								num14 = 1550;
								goto IL_ceda;
								IL_c0c5:
								if (text == "352")
								{
									num7 = 582;
									num14 = 582;
									goto IL_c31b;
								}
								goto IL_ceda;
								IL_bb98:
								if (text == "180")
								{
									num7 = 1076;
									num14 = 1076;
									goto IL_bbda;
								}
								goto IL_ceda;
								IL_bcd7:
								if (!(text == "115"))
								{
									num7 = 1181;
									num14 = 1181;
									goto IL_d374;
								}
								goto IL_ceda;
								IL_bbda:
								物品属性_追加琴潇湘雨夜 += num9;
								num7 = 249;
								num14 = 249;
								goto IL_ceda;
								IL_cf7f:
								if (!(text == "337"))
								{
									num7 = 1541;
									num14 = 1541;
									goto IL_ccf6;
								}
								goto IL_ceda;
								IL_bc10:
								if (text == "150")
								{
									num7 = 687;
									num14 = 687;
									goto IL_bc52;
								}
								goto IL_ceda;
								IL_fb43:
								if (num8 != 1113225685)
								{
									num7 = 539;
									num14 = 539;
									goto IL_e937;
								}
								num7 = 1427;
								num14 = 1427;
								goto IL_59c2;
								IL_bc52:
								物品属性_追加升天二万物回春 += num9;
								num7 = 11;
								num14 = 11;
								goto IL_ceda;
								IL_bbfd:
								num7 = 564;
								num14 = 564;
								goto IL_bb07;
								IL_bca8:
								if (text == "051")
								{
									num7 = 436;
									num14 = 436;
									goto IL_bd0c;
								}
								goto IL_ceda;
								IL_d374:
								num7 = 384;
								num14 = 384;
								goto IL_ceda;
								IL_bd0c:
								物品属性_追加医太极心法 += num9;
								num7 = 1103;
								num14 = 1103;
								goto IL_ceda;
								IL_972b:
								if (text == "340")
								{
									num7 = 1754;
									num14 = 1754;
									goto IL_94f7;
								}
								goto IL_92ab;
								IL_bd42:
								if (num8 > 3511880749u)
								{
									num7 = 612;
									num14 = 612;
									goto IL_bd8e;
								}
								num7 = 530;
								num14 = 530;
								goto IL_d387;
								IL_c220:
								num7 = 1153;
								num14 = 1153;
								goto IL_ceda;
								IL_bd8e:
								num7 = 921;
								num14 = 921;
								goto IL_bd9e;
								IL_bd9e:
								if (num8 <= 3545730177u)
								{
									num7 = 1192;
									num14 = 1192;
									goto IL_bde7;
								}
								num7 = 106;
								num14 = 106;
								goto IL_c884;
								IL_c31b:
								物品属性_追加升天三明镜止水 += num9;
								num7 = 616;
								num14 = 616;
								goto IL_ceda;
								IL_bde7:
								num7 = 186;
								num14 = 186;
								goto IL_bdf7;
								IL_bdf7:
								if (num8 <= 3528805463u)
								{
									num7 = 979;
									num14 = 979;
									goto IL_be72;
								}
								num7 = 1715;
								num14 = 1715;
								goto IL_c374;
								IL_be33:
								if (num8 != 1163705637)
								{
									num7 = 1510;
									num14 = 1510;
									goto IL_c220;
								}
								num7 = 1336;
								num14 = 1336;
								goto IL_c0c5;
								IL_be72:
								num7 = 1436;
								num14 = 1436;
								goto IL_be82;
								IL_be82:
								if (num8 <= 3512174939u)
								{
									num7 = 118;
									num14 = 118;
									goto IL_bef7;
								}
								num7 = 292;
								num14 = 292;
								goto IL_c149;
								IL_c7f0:
								num7 = 126;
								num14 = 126;
								goto IL_ceda;
								IL_bef7:
								num7 = 105;
								num14 = 105;
								goto IL_bf01;
								IL_bf01:
								if (num8 != 3512027844u)
								{
									num7 = 790;
									num14 = 790;
									goto IL_bf89;
								}
								num7 = 1681;
								num14 = 1681;
								goto IL_c093;
								IL_bfd2:
								if (num8 != 1765152345)
								{
									num7 = 939;
									num14 = 939;
									goto IL_c05a;
								}
								num7 = 34;
								num14 = 34;
								goto IL_c17f;
								IL_bf89:
								num7 = 1545;
								num14 = 1545;
								goto IL_bf99;
								IL_bf99:
								if (num8 != 3512174939u)
								{
									num7 = 1035;
									num14 = 1035;
									goto IL_c008;
								}
								num7 = 1421;
								num14 = 1421;
								goto IL_c02e;
								IL_c05a:
								num7 = 234;
								num14 = 234;
								goto IL_ceda;
								IL_c008:
								num7 = 715;
								num14 = 715;
								goto IL_ceda;
								IL_ce8e:
								num7 = 553;
								num14 = 553;
								goto IL_ceda;
								IL_c02e:
								if (!(text == "376"))
								{
									num7 = 74;
									num14 = 74;
									goto IL_c06d;
								}
								goto IL_ceda;
								IL_c17f:
								if (!(text == "114"))
								{
									num7 = 1512;
									num14 = 1512;
									goto IL_c1fa;
								}
								goto IL_ceda;
								IL_c06d:
								num7 = 1122;
								num14 = 1122;
								goto IL_ceda;
								IL_ccf6:
								num7 = 305;
								num14 = 305;
								goto IL_ceda;
								IL_c093:
								if (!(text == "360"))
								{
									num7 = 334;
									num14 = 334;
									goto IL_c0f7;
								}
								goto IL_ceda;
								IL_c2ad:
								if (num8 != 1078831804)
								{
									num7 = 1044;
									num14 = 1044;
									goto IL_c7f0;
								}
								num7 = 885;
								num14 = 885;
								goto IL_cf7f;
								IL_c0f7:
								num7 = 863;
								num14 = 863;
								goto IL_ceda;
								IL_c080:
								num7 = 1534;
								num14 = 1534;
								goto IL_bfd2;
								IL_c149:
								if (num8 != 3513013582u)
								{
									num7 = 1484;
									num14 = 1484;
									goto IL_c1b1;
								}
								num7 = 75;
								num14 = 75;
								goto IL_c2ec;
								IL_c1fa:
								num7 = 217;
								num14 = 217;
								goto IL_ceda;
								IL_c1b1:
								num7 = 1575;
								num14 = 1575;
								goto IL_c1c1;
								IL_c1c1:
								if (num8 != 3528805463u)
								{
									num7 = 541;
									num14 = 541;
									goto IL_c20d;
								}
								num7 = 603;
								num14 = 603;
								goto IL_c233;
								IL_c265:
								if (!(text == "102"))
								{
									num7 = 701;
									num14 = 701;
									goto IL_c3aa;
								}
								goto IL_ceda;
								IL_c20d:
								num7 = 997;
								num14 = 997;
								goto IL_ceda;
								IL_c713:
								if (num8 != 1179497518)
								{
									num7 = 472;
									num14 = 472;
									goto IL_cba3;
								}
								num7 = 1698;
								num14 = 1698;
								goto IL_d08d;
								IL_c233:
								if (!(text == "361"))
								{
									num7 = 1118;
									num14 = 1118;
									goto IL_c29a;
								}
								goto IL_ceda;
								IL_c3aa:
								num7 = 1651;
								num14 = 1651;
								goto IL_ceda;
								IL_c29a:
								num7 = 1429;
								num14 = 1429;
								goto IL_ceda;
								IL_cae3:
								if (!(text == "348"))
								{
									num7 = 1528;
									num14 = 1528;
									goto IL_ce8e;
								}
								goto IL_ceda;
								IL_c2ec:
								if (text == "384")
								{
									num7 = 789;
									num14 = 789;
									goto IL_c33e;
								}
								goto IL_ceda;
								IL_8e1a:
								if (text == "350")
								{
									num7 = 434;
									num14 = 434;
									goto IL_7ed2;
								}
								goto IL_99f7;
								IL_c33e:
								物品属性_追加升天一正本培源 += num9;
								num7 = 214;
								num14 = 214;
								goto IL_ceda;
								IL_c10a:
								if (num8 != 1765005250)
								{
									num7 = 1717;
									num14 = 1717;
									goto IL_c080;
								}
								num7 = 801;
								num14 = 801;
								goto IL_c265;
								IL_c374:
								if (num8 <= 3529791201u)
								{
									num7 = 66;
									num14 = 66;
									goto IL_c3bd;
								}
								num7 = 466;
								num14 = 466;
								goto IL_c5ec;
								IL_c409:
								if (num8 <= 1781929964)
								{
									num7 = 354;
									num14 = 354;
									goto IL_c481;
								}
								num7 = 659;
								num14 = 659;
								goto IL_c9ed;
								IL_c3bd:
								num7 = 1719;
								num14 = 1719;
								goto IL_c3cd;
								IL_c3cd:
								if (num8 != 3528952558u)
								{
									num7 = 912;
									num14 = 912;
									goto IL_c445;
								}
								num7 = 735;
								num14 = 735;
								goto IL_c571;
								IL_c481:
								num7 = 766;
								num14 = 766;
								goto IL_c4d0;
								IL_c445:
								num7 = 750;
								num14 = 750;
								goto IL_c455;
								IL_c455:
								if (num8 == 3529791201u)
								{
									num7 = 982;
									num14 = 982;
									goto IL_c491;
								}
								goto IL_ceda;
								IL_ca3f:
								if (num8 != 1180336161)
								{
									num7 = 749;
									num14 = 749;
									goto IL_cbf2;
								}
								num7 = 542;
								num14 = 542;
								goto IL_cd90;
								IL_c491:
								num7 = 1228;
								num14 = 1228;
								goto IL_c4a1;
								IL_c4a1:
								if (text == "385")
								{
									num7 = 313;
									num14 = 313;
									goto IL_c50f;
								}
								goto IL_ceda;
								IL_c635:
								num7 = 827;
								num14 = 827;
								goto IL_c810;
								IL_c50f:
								物品属性_追加升天一运气疗伤 += num9;
								num7 = 1319;
								num14 = 1319;
								goto IL_ceda;
								IL_c4d0:
								if (num8 != 1781782869)
								{
									num7 = 1055;
									num14 = 1055;
									goto IL_c635;
								}
								num7 = 563;
								num14 = 563;
								goto IL_c916;
								IL_c571:
								if (!(text == "375"))
								{
									num7 = 1402;
									num14 = 1402;
									goto IL_c5b6;
								}
								goto IL_ceda;
								IL_c810:
								if (num8 != 1781929964)
								{
									num7 = 1331;
									num14 = 1331;
									goto IL_c6ca;
								}
								num7 = 1350;
								num14 = 1350;
								goto IL_c768;
								IL_c5b6:
								num7 = 1519;
								num14 = 1519;
								goto IL_ceda;
								IL_d7b8:
								if (num8 <= 1113372780)
								{
									num7 = 1174;
									num14 = 1174;
									goto IL_e0cc;
								}
								num7 = 1358;
								num14 = 1358;
								goto IL_af07;
								IL_c5ec:
								if (num8 != 3545583082u)
								{
									num7 = 951;
									num14 = 951;
									goto IL_c648;
								}
								bool flag39;
								flag39 = (text == "362");
								num7 = 415;
								num14 = 415;
								return;
								IL_cbf2:
								num7 = 156;
								num14 = 156;
								goto IL_ceda;
								IL_c648:
								num7 = 674;
								num14 = 674;
								goto IL_c658;
								IL_c658:
								if (num8 != 3545730177u)
								{
									num7 = 1141;
									num14 = 1141;
									goto IL_c6a4;
								}
								num7 = 990;
								num14 = 990;
								goto IL_c6dd;
								IL_e035:
								num7 = 1526;
								num14 = 1526;
								goto IL_ceda;
								IL_c6a4:
								num7 = 797;
								num14 = 797;
								goto IL_c6b4;
								IL_c6b4:
								num10 = 1;
								num7 = 202;
								num14 = 202;
								goto IL_c7b7;
								IL_c768:
								if (!(text == "113"))
								{
									num7 = 1289;
									num14 = 1289;
									goto IL_c8b7;
								}
								goto IL_ceda;
								IL_c6dd:
								if (text == "374")
								{
									num7 = 70;
									num14 = 70;
									goto IL_c752;
								}
								num7 = 1113;
								num14 = 1113;
								goto IL_c79d;
								IL_cd90:
								if (!(text == "349"))
								{
									num7 = 247;
									num14 = 247;
									goto IL_cdf1;
								}
								goto IL_ceda;
								IL_c752:
								num7 = 1160;
								num14 = 1160;
								goto IL_c762;
								IL_c762:
								int num5;
								num5 = 0;
								goto IL_c7a3;
								IL_c8b7:
								num7 = 1300;
								num14 = 1300;
								goto IL_ceda;
								IL_c79d:
								num5 = 1;
								goto IL_c7a3;
								IL_c7a3:
								num10 = num5;
								num7 = 164;
								num14 = 164;
								goto IL_c7b7;
								IL_c7b7:
								num7 = 1462;
								num14 = 1462;
								goto IL_c7c7;
								IL_c7c7:
								if (num10 != 0)
								{
									num7 = 408;
									num14 = 408;
									goto IL_c7fd;
								}
								goto IL_c5c9;
								IL_7ed2:
								物品属性_追加医狂意护体 += num9;
								num7 = 555;
								num14 = 555;
								goto IL_99f7;
								IL_c7fd:
								num7 = 1543;
								num14 = 1543;
								goto IL_ceda;
								IL_c6ca:
								num7 = 1075;
								num14 = 1075;
								goto IL_ceda;
								IL_c361:
								num7 = 1346;
								num14 = 1346;
								goto IL_ceda;
								IL_c884:
								if (num8 > 3562507796u)
								{
									num7 = 50;
									num14 = 50;
									goto IL_c8ca;
								}
								num7 = 275;
								num14 = 275;
								goto IL_ce9e;
								IL_c916:
								if (!(text == "103"))
								{
									num7 = 652;
									num14 = 652;
									goto IL_c994;
								}
								goto IL_ceda;
								IL_c8ca:
								num7 = 1553;
								num14 = 1553;
								goto IL_c8da;
								IL_c8da:
								if (num8 <= 3568948963u)
								{
									num7 = 1605;
									num14 = 1605;
									goto IL_c948;
								}
								num7 = 1326;
								num14 = 1326;
								goto IL_cbb6;
								IL_c994:
								num7 = 1217;
								num14 = 1217;
								goto IL_ceda;
								IL_c948:
								num7 = 1052;
								num14 = 1052;
								goto IL_c958;
								IL_c958:
								if (num8 != 3563346439u)
								{
									num7 = 284;
									num14 = 284;
									goto IL_c9a7;
								}
								num7 = 1735;
								num14 = 1735;
								goto IL_cb18;
								IL_c9ed:
								if (num8 != 1798707583)
								{
									num7 = 605;
									num14 = 605;
									goto IL_caad;
								}
								num7 = 561;
								num14 = 561;
								goto IL_cff3;
								IL_c9a7:
								num7 = 47;
								num14 = 47;
								goto IL_c9b1;
								IL_c9b1:
								if (num8 != 3568948963u)
								{
									num7 = 574;
									num14 = 574;
									goto IL_ca2c;
								}
								num7 = 486;
								num14 = 486;
								goto IL_ca7e;
								IL_caad:
								num7 = 1486;
								num14 = 1486;
								goto IL_cb47;
								IL_ca2c:
								num7 = 864;
								num14 = 864;
								goto IL_ceda;
								IL_cb47:
								if (num8 != 1798854678)
								{
									num7 = 1675;
									num14 = 1675;
									goto IL_ce27;
								}
								num7 = 49;
								num14 = 49;
								goto IL_d0e5;
								IL_ca7e:
								if (text == "079")
								{
									num7 = 1097;
									num14 = 1097;
									goto IL_cac0;
								}
								goto IL_ceda;
								IL_d08d:
								if (!(text == "339"))
								{
									num7 = 1058;
									num14 = 1058;
									goto IL_b755;
								}
								goto IL_ceda;
								IL_cac0:
								物品属性_追加刺剑刃乱舞 += num9;
								num7 = 152;
								num14 = 152;
								goto IL_ceda;
								IL_cdf1:
								num7 = 405;
								num14 = 405;
								goto IL_ceda;
								IL_cb18:
								if (text == "383")
								{
									num7 = 1744;
									num14 = 1744;
									goto IL_cb80;
								}
								goto IL_ceda;
								IL_ce27:
								num7 = 6;
								num14 = 6;
								goto IL_cc4b;
								IL_cb80:
								物品属性_追加升天一运气行心 += num9;
								num7 = 1045;
								num14 = 1045;
								goto IL_ceda;
								IL_cba3:
								num7 = 1036;
								num14 = 1036;
								goto IL_ca3f;
								IL_cbb6:
								if (num8 != 3579285415u)
								{
									num7 = 503;
									num14 = 503;
									goto IL_cc05;
								}
								num7 = 1732;
								num14 = 1732;
								goto IL_ce32;
								IL_cc4b:
								if (num8 != 1815485202)
								{
									num7 = 235;
									num14 = 235;
									goto IL_ccd0;
								}
								num7 = 1546;
								num14 = 1546;
								goto IL_cd38;
								IL_cc05:
								num7 = 54;
								num14 = 54;
								goto IL_cc0f;
								IL_cc0f:
								if (num8 != 3580124058u)
								{
									num7 = 302;
									num14 = 302;
									goto IL_cc87;
								}
								num7 = 1001;
								num14 = 1001;
								goto IL_cdc2;
								IL_ccd0:
								num7 = 1329;
								num14 = 1329;
								goto IL_ceda;
								IL_cc87:
								num7 = 682;
								num14 = 682;
								goto IL_cc97;
								IL_cc97:
								if (num8 != 3596063034u)
								{
									num7 = 134;
									num14 = 134;
									goto IL_cce3;
								}
								num7 = 192;
								num14 = 192;
								goto IL_cd09;
								IL_cd38:
								if (!(text == "111"))
								{
									num7 = 995;
									num14 = 995;
									goto IL_ce5e;
								}
								goto IL_ceda;
								IL_cce3:
								num7 = 1742;
								num14 = 1742;
								goto IL_ceda;
								IL_492d:
								if (num8 <= 1247593732)
								{
									num7 = 219;
									num14 = 219;
									goto IL_eac3;
								}
								num7 = 1393;
								num14 = 1393;
								goto IL_dfad;
								IL_cd09:
								if (text == "371")
								{
									num7 = 419;
									num14 = 419;
									goto IL_cd6d;
								}
								goto IL_ceda;
								IL_ce5e:
								num7 = 869;
								num14 = 869;
								goto IL_ceda;
								IL_cd6d:
								物品属性_追加升天二顺水推舟 += num9;
								num7 = 1679;
								num14 = 1679;
								goto IL_ceda;
								IL_a5aa:
								if (num8 != 1130150399)
								{
									num7 = 726;
									num14 = 726;
									goto IL_bc3f;
								}
								num7 = 1372;
								num14 = 1372;
								goto IL_8e1a;
								IL_cdc2:
								if (text == "380")
								{
									num7 = 700;
									num14 = 700;
									goto IL_ce04;
								}
								goto IL_ceda;
								IL_d68c:
								if (num8 <= 1079817542)
								{
									num7 = 428;
									num14 = 428;
									goto IL_d8dd;
								}
								num7 = 479;
								num14 = 479;
								goto IL_f59f;
								IL_ce04:
								物品属性_追加升天一力劈华山 += num9;
								num7 = 1125;
								num14 = 1125;
								goto IL_ceda;
								IL_b755:
								num7 = 232;
								num14 = 232;
								goto IL_ceda;
								IL_ce32:
								if (text == "372")
								{
									num7 = 888;
									num14 = 888;
									goto IL_ce6e;
								}
								goto IL_ceda;
								IL_d0e5:
								if (!(text == "128"))
								{
									num7 = 1660;
									num14 = 1660;
									goto IL_d04b;
								}
								goto IL_ceda;
								IL_ce6e:
								物品属性_追加刺以怒还怒 += num9;
								num7 = 339;
								num14 = 339;
								goto IL_ceda;
								IL_bc3f:
								num7 = 916;
								num14 = 916;
								goto IL_b596;
								IL_ce9e:
								if (num8 <= 3552171344u)
								{
									num7 = 341;
									num14 = 341;
									goto IL_ceed;
								}
								num7 = 830;
								num14 = 830;
								goto IL_d11a;
								IL_e937:
								num7 = 225;
								num14 = 225;
								goto IL_5266;
								IL_ceed:
								num7 = 90;
								num14 = 90;
								goto IL_cef7;
								IL_cef7:
								if (num8 != 3546568820u)
								{
									num7 = 593;
									num14 = 593;
									goto IL_cf43;
								}
								num7 = 209;
								num14 = 209;
								goto IL_d05e;
								IL_d416:
								if (!(text == "327"))
								{
									num7 = 1635;
									num14 = 1635;
									goto IL_e035;
								}
								goto IL_ceda;
								IL_cf43:
								num7 = 779;
								num14 = 779;
								goto IL_cf53;
								IL_cf53:
								if (num8 == 3552171344u)
								{
									num7 = 836;
									num14 = 836;
									goto IL_cfb4;
								}
								goto IL_ceda;
								IL_eac3:
								num7 = 881;
								num14 = 881;
								goto IL_d6de;
								IL_cfb4:
								num7 = 138;
								num14 = 138;
								goto IL_cfc4;
								IL_cfc4:
								if (text == "078")
								{
									num7 = 1012;
									num14 = 1012;
									goto IL_d028;
								}
								goto IL_ceda;
								IL_d163:
								num7 = 595;
								num14 = 595;
								goto IL_ceda;
								IL_d028:
								物品属性_追加刺连消带打 += num9;
								num7 = 1562;
								num14 = 1562;
								goto IL_ceda;
								IL_cff3:
								if (!(text == "112"))
								{
									num7 = 184;
									num14 = 184;
									goto IL_d163;
								}
								goto IL_ceda;
								IL_d05e:
								if (text == "382")
								{
									num7 = 386;
									num14 = 386;
									goto IL_d0c2;
								}
								goto IL_ceda;
								IL_6728:
								if (text == "561")
								{
									num7 = 30;
									num14 = 30;
									goto IL_1010f;
								}
								goto IL_ceda;
								IL_d0c2:
								物品属性_追加升天一金钟罡气 += num9;
								num7 = 1730;
								num14 = 1730;
								goto IL_ceda;
								IL_d04b:
								num7 = 1093;
								num14 = 1093;
								goto IL_ceda;
								IL_d11a:
								if (num8 != 3562360701u)
								{
									num7 = 639;
									num14 = 639;
									goto IL_d176;
								}
								bool flag40;
								flag40 = (text == "363");
								num7 = 1057;
								num14 = 1057;
								return;
								IL_d1bf:
								if (num8 <= 1062054185)
								{
									num7 = 135;
									num14 = 135;
									goto IL_d267;
								}
								num7 = 1108;
								num14 = 1108;
								goto IL_b40b;
								IL_d176:
								num7 = 493;
								num14 = 493;
								goto IL_d186;
								IL_d186:
								if (num8 != 3562507796u)
								{
									num7 = 852;
									num14 = 852;
									goto IL_d1fb;
								}
								num7 = 1246;
								num14 = 1246;
								goto IL_d22e;
								IL_d267:
								num7 = 1671;
								num14 = 1671;
								goto IL_d28d;
								IL_d1fb:
								num7 = 681;
								num14 = 681;
								goto IL_d20b;
								IL_d20b:
								num12 = 1;
								num7 = 1341;
								num14 = 1341;
								goto IL_d2e6;
								IL_d28d:
								if (num8 <= 816297241)
								{
									num7 = 1577;
									num14 = 1577;
									goto IL_d3ba;
								}
								num7 = 625;
								num14 = 625;
								goto IL_439d;
								IL_d22e:
								if (text == "373")
								{
									num7 = 828;
									num14 = 828;
									goto IL_d277;
								}
								num7 = 1173;
								num14 = 1173;
								goto IL_d2cc;
								IL_d567:
								num7 = 1238;
								num14 = 1238;
								goto IL_dc00;
								IL_d277:
								num7 = 1241;
								num14 = 1241;
								goto IL_d287;
								IL_d287:
								int num6;
								num6 = 0;
								goto IL_d2d2;
								IL_d3ba:
								num7 = 1619;
								num14 = 1619;
								goto IL_de67;
								IL_d2cc:
								num6 = 1;
								goto IL_d2d2;
								IL_d2d2:
								num12 = num6;
								num7 = 943;
								num14 = 943;
								goto IL_d2e6;
								IL_d2e6:
								num7 = 183;
								num14 = 183;
								goto IL_d2f6;
								IL_d2f6:
								if (num12 != 0)
								{
									num7 = 264;
									num14 = 264;
									goto IL_d354;
								}
								goto IL_5074;
								IL_de67:
								if (num8 > 702229500)
								{
									num7 = 834;
									num14 = 834;
									goto IL_da32;
								}
								num7 = 112;
								num14 = 112;
								goto IL_ed00;
								IL_d354:
								num7 = 10;
								num14 = 10;
								goto IL_ceda;
								IL_d6de:
								if (num8 != 1196275137)
								{
									num7 = 1354;
									num14 = 1354;
									goto IL_d567;
								}
								num7 = 1503;
								num14 = 1503;
								goto IL_df35;
								IL_c84f:
								if (!(text == "101"))
								{
									num7 = 920;
									num14 = 920;
									goto IL_c361;
								}
								goto IL_ceda;
								IL_d387:
								if (num8 > 3462680725u)
								{
									num7 = 522;
									num14 = 522;
									goto IL_d3cd;
								}
								num7 = 39;
								num14 = 39;
								goto IL_de9d;
								IL_e9f5:
								num7 = 345;
								num14 = 345;
								goto IL_e4eb;
								IL_d3cd:
								num7 = 683;
								num14 = 683;
								goto IL_d3dd;
								IL_d3dd:
								if (num8 > 3479458344u)
								{
									num7 = 1120;
									num14 = 1120;
									goto IL_d44b;
								}
								num7 = 1156;
								num14 = 1156;
								goto IL_da45;
								IL_d497:
								if (num8 <= 765964384)
								{
									num7 = 614;
									num14 = 614;
									goto IL_d50b;
								}
								num7 = 144;
								num14 = 144;
								goto IL_e05b;
								IL_d44b:
								num7 = 1678;
								num14 = 1678;
								goto IL_d45b;
								IL_d45b:
								if (num8 <= 3495250225u)
								{
									num7 = 340;
									num14 = 340;
									goto IL_d4d3;
								}
								num7 = 1040;
								num14 = 1040;
								goto IL_d71d;
								IL_d50b:
								num7 = 359;
								num14 = 359;
								goto IL_d621;
								IL_d4d3:
								num7 = 73;
								num14 = 73;
								goto IL_d4dd;
								IL_d4dd:
								if (num8 != 3495103130u)
								{
									num7 = 7;
									num14 = 7;
									goto IL_d51e;
								}
								num7 = 98;
								num14 = 98;
								goto IL_d660;
								IL_4f16:
								if (text == "351")
								{
									num7 = 487;
									num14 = 487;
									goto IL_3f6b;
								}
								goto IL_ceda;
								IL_d51e:
								num7 = 1507;
								num14 = 1507;
								goto IL_d52e;
								IL_d52e:
								if (num8 != 3495250225u)
								{
									num7 = 1163;
									num14 = 1163;
									goto IL_d57a;
								}
								num7 = 1718;
								num14 = 1718;
								goto IL_d59d;
								IL_d5cf:
								if (num8 != 719007119)
								{
									num7 = 707;
									num14 = 707;
									goto IL_d759;
								}
								num7 = 1069;
								num14 = 1069;
								goto IL_da78;
								IL_d57a:
								num7 = 1387;
								num14 = 1387;
								goto IL_ceda;
								IL_8142:
								物品属性_追加升天四毒蛇出洞 += num9;
								num7 = 1010;
								num14 = 1010;
								goto IL_ceda;
								IL_d59d:
								if (!(text == "367"))
								{
									num7 = 1158;
									num14 = 1158;
									goto IL_d60e;
								}
								goto IL_ceda;
								IL_d759:
								num7 = 1580;
								num14 = 1580;
								goto IL_d99b;
								IL_d60e:
								num7 = 1445;
								num14 = 1445;
								goto IL_ceda;
								IL_d58d:
								num7 = 1437;
								num14 = 1437;
								goto IL_d5cf;
								IL_d660:
								if (!(text == "317"))
								{
									num7 = 20;
									num14 = 20;
									goto IL_d6cb;
								}
								goto IL_ceda;
								IL_d99b:
								if (num8 != 735784738)
								{
									num7 = 418;
									num14 = 418;
									goto IL_d903;
								}
								num7 = 651;
								num14 = 651;
								goto IL_d882;
								IL_d6cb:
								num7 = 761;
								num14 = 761;
								goto IL_ceda;
								IL_d621:
								if (num8 <= 735784738)
								{
									num7 = 220;
									num14 = 220;
									goto IL_d58d;
								}
								num7 = 303;
								num14 = 303;
								goto IL_db52;
								IL_d71d:
								if (num8 != 3495397320u)
								{
									num7 = 151;
									num14 = 151;
									goto IL_d76c;
								}
								num7 = 782;
								num14 = 782;
								goto IL_d9da;
								IL_e5fa:
								num7 = 1609;
								num14 = 1609;
								goto IL_ceda;
								IL_d76c:
								num7 = 447;
								num14 = 447;
								goto IL_d77c;
								IL_d77c:
								if (num8 != 3496235963u)
								{
									num7 = 755;
									num14 = 755;
									goto IL_d7f7;
								}
								num7 = 1290;
								num14 = 1290;
								goto IL_d916;
								IL_dd9e:
								num7 = 1572;
								num14 = 1572;
								goto IL_ceda;
								IL_d7f7:
								num7 = 645;
								num14 = 645;
								goto IL_d807;
								IL_d807:
								if (num8 != 3511880749u)
								{
									num7 = 1287;
									num14 = 1287;
									goto IL_d86f;
								}
								num7 = 45;
								num14 = 45;
								goto IL_d8ae;
								IL_d8dd:
								num7 = 469;
								num14 = 469;
								goto IL_ddb1;
								IL_d86f:
								num7 = 378;
								num14 = 378;
								goto IL_ceda;
								IL_d945:
								物品属性_追加刀霸气破甲 += num9;
								物品属性_追加韩霸气破甲 += num9;
								num7 = 289;
								num14 = 289;
								goto IL_ceda;
								IL_d8ae:
								if (text == "316")
								{
									num7 = 678;
									num14 = 678;
									goto IL_d8f0;
								}
								goto IL_ceda;
								IL_df35:
								if (text == "338")
								{
									num7 = 1382;
									num14 = 1382;
									goto IL_dd9e;
								}
								goto IL_ceda;
								IL_d8f0:
								num7 = 1396;
								num14 = 1396;
								goto IL_ceda;
								IL_d882:
								if (text == "256")
								{
									num7 = 53;
									num14 = 53;
									goto IL_d945;
								}
								goto IL_ceda;
								IL_d916:
								if (text == "387")
								{
									num7 = 1021;
									num14 = 1021;
									goto IL_d978;
								}
								goto IL_ceda;
								IL_da78:
								if (text == "255")
								{
									num7 = 1586;
									num14 = 1586;
									goto IL_daf3;
								}
								goto IL_ceda;
								IL_d978:
								物品属性_追加升天一狂风天意 += num9;
								num7 = 1229;
								num14 = 1229;
								goto IL_ceda;
								IL_d903:
								num7 = 462;
								num14 = 462;
								goto IL_ceda;
								IL_d9da:
								if (!(text == "377"))
								{
									num7 = 812;
									num14 = 812;
									goto IL_da1f;
								}
								goto IL_ceda;
								IL_dfad:
								if (num8 != 1264371351)
								{
									num7 = 1613;
									num14 = 1613;
									goto IL_e7e5;
								}
								num7 = 805;
								num14 = 805;
								goto IL_e8c2;
								IL_da1f:
								num7 = 954;
								num14 = 954;
								goto IL_ceda;
								IL_e4eb:
								if (num8 != 1079817542)
								{
									num7 = 1276;
									num14 = 1276;
									goto IL_e5fa;
								}
								num7 = 944;
								num14 = 944;
								goto IL_f72e;
								IL_da45:
								if (num8 > 3478472606u)
								{
									num7 = 1227;
									num14 = 1227;
									goto IL_daa7;
								}
								num7 = 89;
								num14 = 89;
								goto IL_dca7;
								IL_daf3:
								物品属性_追加韩追骨吸元 += num9;
								num7 = 1464;
								num14 = 1464;
								goto IL_ceda;
								IL_daa7:
								num7 = 1328;
								num14 = 1328;
								goto IL_dab7;
								IL_dab7:
								if (num8 != 3478619701u)
								{
									num7 = 1291;
									num14 = 1291;
									goto IL_db16;
								}
								num7 = 641;
								num14 = 641;
								goto IL_dc3f;
								IL_db52:
								if (num8 != 752562357)
								{
									num7 = 1590;
									num14 = 1590;
									goto IL_dc71;
								}
								num7 = 657;
								num14 = 657;
								goto IL_e18d;
								IL_db16:
								num7 = 393;
								num14 = 393;
								goto IL_db26;
								IL_db26:
								if (num8 == 3479458344u)
								{
									num7 = 401;
									num14 = 401;
									goto IL_db91;
								}
								goto IL_ceda;
								IL_dc71:
								num7 = 596;
								num14 = 596;
								goto IL_dce3;
								IL_db91:
								num7 = 1615;
								num14 = 1615;
								goto IL_dba1;
								IL_dba1:
								if (text == "386")
								{
									num7 = 48;
									num14 = 48;
									goto IL_dbdd;
								}
								goto IL_ceda;
								IL_dce3:
								if (num8 != 765964384)
								{
									num7 = 390;
									num14 = 390;
									goto IL_dd78;
								}
								num7 = 865;
								num14 = 865;
								goto IL_de22;
								IL_dbdd:
								物品属性_追加升天一百变神行 += num9;
								num7 = 1342;
								num14 = 1342;
								goto IL_ceda;
								IL_f8f2:
								if (!(text == "334"))
								{
									num7 = 1320;
									num14 = 1320;
									goto IL_cf33;
								}
								goto IL_8142;
								IL_dc3f:
								if (!(text == "378"))
								{
									num7 = 1253;
									num14 = 1253;
									goto IL_dc81;
								}
								goto IL_ceda;
								IL_e334:
								if (num8 != 1287737232)
								{
									num7 = 24;
									num14 = 24;
									goto IL_e30e;
								}
								num7 = 1408;
								num14 = 1408;
								goto IL_e47d;
								IL_dc81:
								num7 = 1129;
								num14 = 1129;
								goto IL_ceda;
								IL_dc94:
								num7 = 1024;
								num14 = 1024;
								goto IL_ceda;
								IL_dca7:
								if (num8 != 3478325511u)
								{
									num7 = 154;
									num14 = 154;
									goto IL_dd1f;
								}
								num7 = 1213;
								num14 = 1213;
								goto IL_ddf0;
								IL_dd78:
								num7 = 1092;
								num14 = 1092;
								goto IL_ceda;
								IL_dd1f:
								num7 = 445;
								num14 = 445;
								goto IL_dd2f;
								IL_dd2f:
								if (num8 != 3478472606u)
								{
									num7 = 650;
									num14 = 650;
									goto IL_dd8b;
								}
								bool flag41;
								flag41 = (text == "366");
								num7 = 1688;
								num14 = 1688;
								return;
								IL_de22:
								if (text == "562")
								{
									num7 = 1086;
									num14 = 1086;
									goto IL_e3c2;
								}
								goto IL_ceda;
								IL_dd8b:
								num7 = 321;
								num14 = 321;
								return;
								IL_e30e:
								num7 = 843;
								num14 = 843;
								goto IL_ceda;
								IL_3f6b:
								物品属性_追加医无中生有 += num9;
								num7 = 520;
								num14 = 520;
								goto IL_ceda;
								IL_ddf0:
								if (!(text == "314"))
								{
									num7 = 179;
									num14 = 179;
									goto IL_de54;
								}
								goto IL_8142;
								IL_e3c2:
								物品属性_追加升天电光石火 += num9;
								num7 = 634;
								num14 = 634;
								goto IL_ceda;
								IL_de54:
								num7 = 690;
								num14 = 690;
								goto IL_ceda;
								IL_da32:
								num7 = 1215;
								num14 = 1215;
								goto IL_d497;
								IL_de9d:
								if (num8 > 3445903106u)
								{
									num7 = 241;
									num14 = 241;
									goto IL_dee9;
								}
								num7 = 1707;
								num14 = 1707;
								goto IL_e3e5;
								IL_e7e5:
								num7 = 407;
								num14 = 407;
								goto IL_e334;
								IL_dee9:
								num7 = 746;
								num14 = 746;
								goto IL_def9;
								IL_def9:
								if (num8 <= 3461694987u)
								{
									num7 = 814;
									num14 = 814;
									goto IL_df67;
								}
								num7 = 1394;
								num14 = 1394;
								goto IL_e1bf;
								IL_ed72:
								num7 = 1616;
								num14 = 1616;
								goto IL_ceda;
								IL_df67:
								num7 = 1134;
								num14 = 1134;
								goto IL_df77;
								IL_df77:
								if (num8 != 3461547892u)
								{
									num7 = 46;
									num14 = 46;
									goto IL_dfec;
								}
								num7 = 1388;
								num14 = 1388;
								goto IL_e135;
								IL_d83a:
								if (!(text == "359"))
								{
									num7 = 414;
									num14 = 414;
									goto IL_dc94;
								}
								goto IL_ceda;
								IL_dfec:
								num7 = 424;
								num14 = 424;
								goto IL_dffc;
								IL_dffc:
								if (num8 != 3461694987u)
								{
									num7 = 1454;
									num14 = 1454;
									goto IL_e048;
								}
								num7 = 734;
								num14 = 734;
								goto IL_e09a;
								IL_e47d:
								if (text == "041")
								{
									num7 = 758;
									num14 = 758;
									goto IL_e753;
								}
								goto IL_ceda;
								IL_e048:
								num7 = 1370;
								num14 = 1370;
								goto IL_ceda;
								IL_e167:
								num7 = 1004;
								num14 = 1004;
								goto IL_e1fb;
								IL_e09a:
								if (!(text == "365"))
								{
									num7 = 253;
									num14 = 253;
									goto IL_e0df;
								}
								goto IL_ceda;
								IL_e1fb:
								if (num8 != 769339976)
								{
									num7 = 1700;
									num14 = 1700;
									goto IL_e27a;
								}
								num7 = 1095;
								num14 = 1095;
								goto IL_e566;
								IL_e0df:
								num7 = 1292;
								num14 = 1292;
								goto IL_ceda;
								IL_e05b:
								if (num8 <= 782742003)
								{
									num7 = 1221;
									num14 = 1221;
									goto IL_e167;
								}
								num7 = 1183;
								num14 = 1183;
								goto IL_e70a;
								IL_e135:
								if (!(text == "315"))
								{
									num7 = 823;
									num14 = 823;
									goto IL_e17a;
								}
								goto IL_ceda;
								IL_e753:
								物品属性_追加弓猎鹰之眼 += num9;
								num7 = 908;
								num14 = 908;
								goto IL_ceda;
								IL_e17a:
								num7 = 1650;
								num14 = 1650;
								goto IL_ceda;
								IL_e0f2:
								物品属性_追加刀真武绝击 += num9;
								物品属性_追加韩真武绝击 += num9;
								物品属性_追加医真武绝击 += num9;
								num7 = 1366;
								num14 = 1366;
								goto IL_ceda;
								IL_e1bf:
								if (num8 != 3461842082u)
								{
									num7 = 904;
									num14 = 904;
									goto IL_e237;
								}
								num7 = 163;
								num14 = 163;
								goto IL_e36a;
								IL_e27a:
								num7 = 1686;
								num14 = 1686;
								goto IL_e29d;
								IL_e237:
								num7 = 1762;
								num14 = 1762;
								goto IL_e247;
								IL_e247:
								if (num8 != 3462680725u)
								{
									num7 = 77;
									num14 = 77;
									goto IL_e28a;
								}
								num7 = 1477;
								num14 = 1477;
								goto IL_e2dc;
								IL_e8c2:
								if (!(text == "358"))
								{
									num7 = 1048;
									num14 = 1048;
									goto IL_e996;
								}
								goto IL_ceda;
								IL_e28a:
								num7 = 846;
								num14 = 846;
								goto IL_ceda;
								IL_e39c:
								num7 = 764;
								num14 = 764;
								goto IL_ceda;
								IL_e2dc:
								if (!(text == "389"))
								{
									num7 = 244;
									num14 = 244;
									goto IL_e321;
								}
								goto IL_ceda;
								IL_ef06:
								if (!(text == "347"))
								{
									num7 = 923;
									num14 = 923;
									goto IL_f448;
								}
								goto IL_ceda;
								IL_e321:
								num7 = 1080;
								num14 = 1080;
								goto IL_ceda;
								IL_e29d:
								if (num8 != 782742003)
								{
									num7 = 785;
									num14 = 785;
									goto IL_e39c;
								}
								num7 = 195;
								num14 = 195;
								goto IL_e620;
								IL_e36a:
								if (!(text == "379"))
								{
									num7 = 1343;
									num14 = 1343;
									goto IL_e3af;
								}
								goto IL_ceda;
								IL_e620:
								if (text == "563")
								{
									num7 = 757;
									num14 = 757;
									goto IL_e5ab;
								}
								goto IL_ceda;
								IL_e3af:
								num7 = 400;
								num14 = 400;
								goto IL_ceda;
								IL_e18d:
								if (text == "257")
								{
									num7 = 1655;
									num14 = 1655;
									goto IL_e0f2;
								}
								goto IL_ceda;
								IL_e3e5:
								if (num8 > 3444770273u)
								{
									num7 = 374;
									num14 = 374;
									goto IL_e431;
								}
								num7 = 1359;
								num14 = 1359;
								goto IL_e652;
								IL_e996:
								num7 = 1142;
								num14 = 1142;
								goto IL_ceda;
								IL_e431:
								num7 = 1265;
								num14 = 1265;
								goto IL_e441;
								IL_e441:
								if (num8 != 3444917368u)
								{
									num7 = 1455;
									num14 = 1455;
									goto IL_e4af;
								}
								num7 = 1038;
								num14 = 1038;
								goto IL_e5c8;
								IL_f72e:
								if (!(text == "357"))
								{
									num7 = 1559;
									num14 = 1559;
									goto IL_ed72;
								}
								goto IL_ceda;
								IL_e4af:
								num7 = 333;
								num14 = 333;
								goto IL_e4bf;
								IL_e4bf:
								if (num8 == 3445903106u)
								{
									num7 = 1532;
									num14 = 1532;
									goto IL_e52a;
								}
								goto IL_ceda;
								IL_ceda:
								num7 = 1268;
								num14 = 1268;
								return;
								IL_e52a:
								num7 = 78;
								num14 = 78;
								goto IL_e534;
								IL_e534:
								if (!(text == "388"))
								{
									num7 = 1250;
									num14 = 1250;
									goto IL_e598;
								}
								goto IL_ceda;
								IL_e68e:
								物品属性_追加刀暗影绝杀 += num9;
								物品属性_追加韩暗影绝杀 += num9;
								num7 = 442;
								num14 = 442;
								goto IL_ceda;
								IL_e598:
								num7 = 1249;
								num14 = 1249;
								goto IL_ceda;
								IL_e566:
								if (text == "258")
								{
									num7 = 712;
									num14 = 712;
									goto IL_e68e;
								}
								goto IL_ceda;
								IL_e5c8:
								if (!(text == "364"))
								{
									num7 = 207;
									num14 = 207;
									goto IL_e60d;
								}
								goto IL_ceda;
								IL_f9bf:
								num7 = 896;
								num14 = 896;
								goto IL_4f16;
								IL_e60d:
								num7 = 831;
								num14 = 831;
								goto IL_ceda;
								IL_e5ab:
								物品属性_追加升天精益求精 += num9;
								num7 = 58;
								num14 = 58;
								goto IL_ceda;
								IL_e652:
								if (num8 != 3427992654u)
								{
									num7 = 1669;
									num14 = 1669;
									goto IL_e6c1;
								}
								num7 = 208;
								num14 = 208;
								goto IL_e7f8;
								IL_e70a:
								if (num8 != 786117595)
								{
									num7 = 51;
									num14 = 51;
									goto IL_e7a2;
								}
								num7 = 198;
								num14 = 198;
								goto IL_f4b3;
								IL_e6c1:
								num7 = 884;
								num14 = 884;
								goto IL_e6d1;
								IL_e6d1:
								if (num8 != 3444770273u)
								{
									num7 = 698;
									num14 = 698;
									goto IL_e740;
								}
								num7 = 938;
								num14 = 938;
								goto IL_e776;
								IL_e7a2:
								num7 = 1099;
								num14 = 1099;
								goto IL_e82a;
								IL_e740:
								num7 = 1018;
								num14 = 1018;
								return;
								IL_e82a:
								if (num8 != 816297241)
								{
									num7 = 489;
									num14 = 489;
									goto IL_d361;
								}
								num7 = 882;
								num14 = 882;
								goto IL_6728;
								IL_e776:
								if (text == "312")
								{
									num7 = 1199;
									num14 = 1199;
									goto IL_e7b2;
								}
								goto IL_e7d2;
								IL_ebf3:
								num7 = 473;
								num14 = 473;
								goto IL_f1dc;
								IL_e7b2:
								物品属性_追加刀梵音破镜 += num9;
								num7 = 1518;
								num14 = 1518;
								goto IL_e7d2;
								IL_e7d2:
								num7 = 1748;
								num14 = 1748;
								return;
								IL_eb22:
								if (num8 <= 1321292470)
								{
									num7 = 784;
									num14 = 784;
									goto IL_ebf3;
								}
								num7 = 1723;
								num14 = 1723;
								goto IL_48a6;
								IL_e7f8:
								if (!(text == "313"))
								{
									num7 = 1448;
									num14 = 1448;
									goto IL_e869;
								}
								goto IL_777e;
								IL_d361:
								num7 = 819;
								num14 = 819;
								goto IL_ceda;
								IL_e869:
								num7 = 381;
								num14 = 381;
								goto IL_ceda;
								IL_439d:
								if (num8 <= 1012559971)
								{
									num7 = 406;
									num14 = 406;
									goto IL_42ab;
								}
								num7 = 1016;
								num14 = 1016;
								goto IL_7ef5;
								IL_e88f:
								if (num8 > 1354156160)
								{
									num7 = 125;
									num14 = 125;
									goto IL_e8f7;
								}
								num7 = 1096;
								num14 = 1096;
								goto IL_d1bf;
								IL_f1dc:
								if (num8 <= 1304514851)
								{
									num7 = 1465;
									num14 = 1465;
									goto IL_f19a;
								}
								num7 = 627;
								num14 = 627;
								goto IL_fbce;
								IL_e8f7:
								num7 = 99;
								num14 = 99;
								goto IL_e901;
								IL_e901:
								if (num8 <= 1489362850)
								{
									num7 = 969;
									num14 = 969;
									goto IL_e94a;
								}
								num7 = 109;
								num14 = 109;
								goto IL_6bf1;
								IL_5266:
								if (num8 == 1113372780)
								{
									num7 = 117;
									num14 = 117;
									goto IL_f9bf;
								}
								goto IL_ceda;
								IL_e94a:
								num7 = 1751;
								num14 = 1751;
								goto IL_e95a;
								IL_e95a:
								if (num8 <= 1421119541)
								{
									num7 = 1207;
									num14 = 1207;
									goto IL_e9a9;
								}
								num7 = 1190;
								num14 = 1190;
								goto IL_10132;
								IL_99f7:
								num7 = 494;
								num14 = 494;
								return;
								IL_e9a9:
								num7 = 210;
								num14 = 210;
								goto IL_e9b9;
								IL_e9b9:
								if (num8 <= 1387711398)
								{
									num7 = 1385;
									num14 = 1385;
									goto IL_ea08;
								}
								num7 = 787;
								num14 = 787;
								goto IL_f4e5;
								IL_f19a:
								num7 = 1015;
								num14 = 1015;
								goto IL_ee23;
								IL_ea08:
								num7 = 565;
								num14 = 565;
								goto IL_ea18;
								IL_ea18:
								if (num8 <= 1370933779)
								{
									num7 = 1312;
									num14 = 1312;
									goto IL_ea77;
								}
								num7 = 255;
								num14 = 255;
								goto IL_ef71;
								IL_da0c:
								num7 = 128;
								num14 = 128;
								goto IL_ceda;
								IL_ea77:
								num7 = 1668;
								num14 = 1668;
								goto IL_ea87;
								IL_ea87:
								if (num8 <= 1354994803)
								{
									num7 = 1423;
									num14 = 1423;
									goto IL_ead6;
								}
								num7 = 474;
								num14 = 474;
								goto IL_ed3c;
								IL_ee23:
								if (num8 != 1303676208)
								{
									num7 = 1711;
									num14 = 1711;
									goto IL_f28b;
								}
								num7 = 200;
								num14 = 200;
								goto IL_fecb;
								IL_ead6:
								num7 = 999;
								num14 = 999;
								goto IL_eae6;
								IL_eae6:
								if (num8 != 1354847708)
								{
									num7 = 1340;
									num14 = 1340;
									goto IL_eb61;
								}
								num7 = 212;
								num14 = 212;
								goto IL_ec75;
								IL_ebaa:
								if (num8 <= 668674262)
								{
									num7 = 1599;
									num14 = 1599;
									goto IL_ec35;
								}
								num7 = 83;
								num14 = 83;
								goto IL_f2da;
								IL_eb61:
								num7 = 655;
								num14 = 655;
								goto IL_eb71;
								IL_eb71:
								if (num8 != 1354994803)
								{
									num7 = 644;
									num14 = 644;
									goto IL_ebe0;
								}
								num7 = 868;
								num14 = 868;
								goto IL_ec06;
								IL_ec35:
								num7 = 71;
								num14 = 71;
								goto IL_eca4;
								IL_ebe0:
								num7 = 816;
								num14 = 816;
								goto IL_ceda;
								IL_eca4:
								if (num8 != 651896643)
								{
									num7 = 1223;
									num14 = 1223;
									goto IL_eec1;
								}
								num7 = 91;
								num14 = 91;
								goto IL_f091;
								IL_ec06:
								if (text == "035")
								{
									num7 = 676;
									num14 = 676;
									goto IL_ec3f;
								}
								goto IL_ceda;
								IL_78c0:
								if (num8 != 1095609423)
								{
									num7 = 1219;
									num14 = 1219;
									goto IL_101cd;
								}
								num7 = 1257;
								num14 = 1257;
								goto IL_5ffe;
								IL_ec3f:
								物品属性_追加枪横练太保 += num9;
								num7 = 815;
								num14 = 815;
								goto IL_ceda;
								IL_f28b:
								num7 = 147;
								num14 = 147;
								goto IL_f0d6;
								IL_ec75:
								if (text == "045")
								{
									num7 = 604;
									num14 = 604;
									goto IL_ecdd;
								}
								goto IL_ceda;
								IL_eec1:
								num7 = 602;
								num14 = 602;
								goto IL_edd1;
								IL_ecdd:
								物品属性_追加弓正本培元 += num9;
								num7 = 1115;
								num14 = 1115;
								goto IL_ceda;
								IL_ec62:
								num7 = 1078;
								num14 = 1078;
								goto IL_ebaa;
								IL_ed3c:
								if (num8 != 1370786684)
								{
									num7 = 107;
									num14 = 107;
									goto IL_ed85;
								}
								num7 = 482;
								num14 = 482;
								goto IL_eed4;
								IL_edd1:
								if (num8 != 668674262)
								{
									num7 = 1648;
									num14 = 1648;
									goto IL_ee8b;
								}
								num7 = 385;
								num14 = 385;
								goto IL_efad;
								IL_ed85:
								num7 = 959;
								num14 = 959;
								goto IL_ed95;
								IL_ed95:
								if (num8 != 1370933779)
								{
									num7 = 497;
									num14 = 497;
									goto IL_ee10;
								}
								num7 = 1279;
								num14 = 1279;
								goto IL_ee62;
								IL_ee8b:
								num7 = 554;
								num14 = 554;
								goto IL_ceda;
								IL_ee10:
								num7 = 481;
								num14 = 481;
								goto IL_ceda;
								IL_f521:
								if (text == "040")
								{
									num7 = 148;
									num14 = 148;
									goto IL_f686;
								}
								goto IL_ceda;
								IL_ee62:
								if (text == "084")
								{
									num7 = 41;
									num14 = 41;
									goto IL_ee9e;
								}
								goto IL_ceda;
								IL_efad:
								if (text == "252")
								{
									num7 = 115;
									num14 = 115;
									goto IL_f022;
								}
								goto IL_ceda;
								IL_ee9e:
								物品属性_追加琴汉宫秋月 += num9;
								num7 = 1488;
								num14 = 1488;
								goto IL_ceda;
								IL_ded6:
								num7 = 1379;
								num14 = 1379;
								goto IL_ceda;
								IL_eed4:
								if (!(text == "096"))
								{
									num7 = 543;
									num14 = 543;
									goto IL_ef3b;
								}
								goto IL_ceda;
								IL_101cd:
								num7 = 171;
								num14 = 171;
								goto IL_ceda;
								IL_ef3b:
								num7 = 467;
								num14 = 467;
								goto IL_ceda;
								IL_ed00:
								if (num8 > 635119024)
								{
									num7 = 879;
									num14 = 879;
									goto IL_ec62;
								}
								num7 = 366;
								num14 = 366;
								goto IL_f7e7;
								IL_ef71:
								if (num8 <= 1371772422)
								{
									num7 = 1468;
									num14 = 1468;
									goto IL_efd6;
								}
								num7 = 708;
								num14 = 708;
								goto IL_f29e;
								IL_f022:
								物品属性_追加韩天魔狂血 += num9;
								num7 = 1116;
								num14 = 1116;
								goto IL_ceda;
								IL_efd6:
								num7 = 534;
								num14 = 534;
								goto IL_efe6;
								IL_efe6:
								if (num8 != 1371625327)
								{
									num7 = 1426;
									num14 = 1426;
									goto IL_f045;
								}
								num7 = 265;
								num14 = 265;
								goto IL_f1ad;
								IL_f091:
								if (text == "251")
								{
									num7 = 1487;
									num14 = 1487;
									goto IL_f144;
								}
								goto IL_ceda;
								IL_f045:
								num7 = 1139;
								num14 = 1139;
								goto IL_f055;
								IL_f055:
								if (num8 != 1371772422)
								{
									num7 = 898;
									num14 = 898;
									goto IL_f0c3;
								}
								num7 = 500;
								num14 = 500;
								goto IL_f115;
								IL_f144:
								物品属性_追加刀摄魂一击 += num9;
								物品属性_追加韩摄魂一击 += num9;
								num7 = 1531;
								num14 = 1531;
								goto IL_ceda;
								IL_f0c3:
								num7 = 621;
								num14 = 621;
								goto IL_ceda;
								IL_f0d6:
								if (num8 != 1304514851)
								{
									num7 = 1695;
									num14 = 1695;
									goto IL_f62a;
								}
								num7 = 346;
								num14 = 346;
								goto IL_f521;
								IL_f115:
								if (text == "036")
								{
									num7 = 656;
									num14 = 656;
									goto IL_f177;
								}
								goto IL_ceda;
								IL_f2da:
								if (num8 != 685451881)
								{
									num7 = 1295;
									num14 = 1295;
									goto IL_f35f;
								}
								num7 = 537;
								num14 = 537;
								goto IL_f786;
								IL_f177:
								物品属性_追加枪乾坤挪移 += num9;
								num7 = 1209;
								num14 = 1209;
								goto IL_ceda;
								IL_f686:
								物品属性_追加弓百步穿杨 += num9;
								num7 = 1373;
								num14 = 1373;
								goto IL_ceda;
								IL_f1ad:
								if (text == "044")
								{
									num7 = 143;
									num14 = 143;
									goto IL_f218;
								}
								goto IL_ceda;
								IL_fc56:
								num7 = 1514;
								num14 = 1514;
								goto IL_78c0;
								IL_f218:
								物品属性_追加刀狂风万破 += num9;
								物品属性_追加剑狂风万破 += num9;
								物品属性_追加枪狂风万破 += num9;
								物品属性_追加弓狂风万破 += num9;
								物品属性_追加韩狂风万破 += num9;
								物品属性_追加谭狂风万破 += num9;
								num7 = 1360;
								num14 = 1360;
								goto IL_ceda;
								IL_f62a:
								num7 = 1570;
								num14 = 1570;
								goto IL_ceda;
								IL_f29e:
								if (num8 != 1387564303)
								{
									num7 = 1524;
									num14 = 1524;
									goto IL_f316;
								}
								num7 = 1713;
								num14 = 1713;
								goto IL_f45b;
								IL_f35f:
								num7 = 438;
								num14 = 438;
								goto IL_f382;
								IL_f316:
								num7 = 1146;
								num14 = 1146;
								goto IL_f326;
								IL_f326:
								if (num8 != 1387711398)
								{
									num7 = 1389;
									num14 = 1389;
									goto IL_f36f;
								}
								num7 = 606;
								num14 = 606;
								goto IL_f3c1;
								IL_e87c:
								num7 = 1369;
								num14 = 1369;
								goto IL_ceda;
								IL_f36f:
								num7 = 336;
								num14 = 336;
								goto IL_ceda;
								IL_f48d:
								num7 = 1696;
								num14 = 1696;
								goto IL_ceda;
								IL_f3c1:
								if (text == "087")
								{
									num7 = 1419;
									num14 = 1419;
									goto IL_f425;
								}
								goto IL_ceda;
								IL_fd6f:
								num7 = 798;
								num14 = 798;
								goto IL_ceda;
								IL_f425:
								物品属性_追加琴梅花三弄 += num9;
								num7 = 246;
								num14 = 246;
								goto IL_ceda;
								IL_f382:
								if (num8 != 702229500)
								{
									num7 = 1647;
									num14 = 1647;
									goto IL_f48d;
								}
								num7 = 224;
								num14 = 224;
								goto IL_fadb;
								IL_f45b:
								if (!(text == "097"))
								{
									num7 = 1594;
									num14 = 1594;
									goto IL_f4a0;
								}
								goto IL_ceda;
								IL_fadb:
								if (text == "254")
								{
									num7 = 32;
									num14 = 32;
									goto IL_f849;
								}
								goto IL_ceda;
								IL_f4a0:
								num7 = 704;
								num14 = 704;
								goto IL_ceda;
								IL_ef4e:
								物品属性_追加韩火龙问鼎 += num9;
								num7 = 901;
								num14 = 901;
								goto IL_ceda;
								IL_f4e5:
								if (num8 <= 1404341922)
								{
									num7 = 314;
									num14 = 314;
									goto IL_f553;
								}
								num7 = 532;
								num14 = 532;
								goto IL_fb07;
								IL_f59f:
								if (num8 != 1095462328)
								{
									num7 = 1082;
									num14 = 1082;
									goto IL_fc56;
								}
								num7 = 867;
								num14 = 867;
								goto IL_77ed;
								IL_f553:
								num7 = 510;
								num14 = 510;
								goto IL_f563;
								IL_f563:
								if (num8 <= 1388550041)
								{
									num7 = 229;
									num14 = 229;
									goto IL_f5de;
								}
								num7 = 768;
								num14 = 768;
								goto IL_f8b6;
								IL_fecb:
								if (!(text == "092"))
								{
									num7 = 347;
									num14 = 347;
									goto IL_fd6f;
								}
								goto IL_ceda;
								IL_f5de:
								num7 = 1451;
								num14 = 1451;
								goto IL_f5ee;
								IL_f5ee:
								if (num8 != 1388402946)
								{
									num7 = 804;
									num14 = 804;
									goto IL_f63d;
								}
								num7 = 567;
								num14 = 567;
								goto IL_f7b8;
								IL_fbce:
								if (num8 != 1320453827)
								{
									num7 = 992;
									num14 = 992;
									goto IL_1006b;
								}
								num7 = 504;
								num14 = 504;
								goto IL_4554;
								IL_f63d:
								num7 = 697;
								num14 = 697;
								goto IL_f64d;
								IL_f64d:
								if (num8 != 1388550041)
								{
									num7 = 1682;
									num14 = 1682;
									goto IL_f6a9;
								}
								num7 = 1270;
								num14 = 1270;
								goto IL_f6ff;
								IL_59c2:
								if (!(text == "345"))
								{
									num7 = 350;
									num14 = 350;
									goto IL_ded6;
								}
								goto IL_ceda;
								IL_f6a9:
								num7 = 1107;
								num14 = 1107;
								goto IL_ceda;
								IL_f7e7:
								if (num8 <= 147274918)
								{
									num7 = 991;
									num14 = 991;
									goto IL_fa27;
								}
								num7 = 1439;
								num14 = 1439;
								goto IL_ff13;
								IL_f6ff:
								if (text == "037")
								{
									num7 = 277;
									num14 = 277;
									goto IL_f763;
								}
								goto IL_ceda;
								IL_5ffe:
								if (!(text == "336"))
								{
									num7 = 169;
									num14 = 169;
									goto IL_62f2;
								}
								goto IL_ceda;
								IL_f763:
								物品属性_追加枪灵甲护身 += num9;
								num7 = 628;
								num14 = 628;
								goto IL_ceda;
								IL_f6bc:
								物品属性_追加剑百变神行 += num9;
								物品属性_追加谭百变神行 += num9;
								物品属性_追加韩百变神行 += num9;
								num7 = 665;
								num14 = 665;
								goto IL_ceda;
								IL_f7b8:
								if (text == "047")
								{
									num7 = 835;
									num14 = 835;
									goto IL_f826;
								}
								goto IL_ceda;
								IL_fa27:
								num7 = 648;
								num14 = 648;
								goto IL_f970;
								IL_f826:
								物品属性_追加弓流星三矢 += num9;
								num7 = 1232;
								num14 = 1232;
								goto IL_ceda;
								IL_f786:
								if (text == "253")
								{
									num7 = 601;
									num14 = 601;
									goto IL_f6bc;
								}
								goto IL_ceda;
								IL_f8b6:
								if (num8 != 1388697136)
								{
									num7 = 583;
									num14 = 583;
									goto IL_f927;
								}
								num7 = 501;
								num14 = 501;
								goto IL_fa3a;
								IL_f970:
								if (num8 != 113719680)
								{
									num7 = 702;
									num14 = 702;
									goto IL_fa04;
								}
								num7 = 547;
								num14 = 547;
								goto IL_fdee;
								IL_f927:
								num7 = 250;
								num14 = 250;
								goto IL_f937;
								IL_f937:
								if (num8 != 1404341922)
								{
									num7 = 1692;
									num14 = 1692;
									goto IL_f9ac;
								}
								num7 = 1247;
								num14 = 1247;
								goto IL_f9d2;
								IL_fa04:
								num7 = 455;
								num14 = 455;
								goto IL_fa69;
								IL_f9ac:
								num7 = 245;
								num14 = 245;
								goto IL_ceda;
								IL_fa69:
								if (num8 != 147274918)
								{
									num7 = 228;
									num14 = 228;
									goto IL_fd9f;
								}
								num7 = 1739;
								num14 = 1739;
								goto IL_fd11;
								IL_f9d2:
								if (!(text == "094"))
								{
									num7 = 322;
									num14 = 322;
									goto IL_fa14;
								}
								goto IL_ceda;
								IL_1016e:
								num7 = 337;
								num14 = 337;
								goto IL_ceda;
								IL_fa14:
								num7 = 1079;
								num14 = 1079;
								goto IL_ceda;
								IL_ff84:
								if (num8 != 1321292470)
								{
									num7 = 668;
									num14 = 668;
									goto IL_1016e;
								}
								num7 = 201;
								num14 = 201;
								goto IL_10226;
								IL_fa3a:
								if (text == "027")
								{
									num7 = 1479;
									num14 = 1479;
									goto IL_faa8;
								}
								goto IL_ceda;
								IL_fd9f:
								num7 = 425;
								num14 = 425;
								return;
								IL_faa8:
								物品属性_追加剑回柳身法 += num9;
								物品属性_追加谭回柳身法 += num9;
								num7 = 874;
								num14 = 874;
								goto IL_ceda;
								IL_f849:
								物品属性_追加刀狂风万破 += num9;
								物品属性_追加剑狂风万破 += num9;
								物品属性_追加枪狂风万破 += num9;
								物品属性_追加弓狂风万破 += num9;
								物品属性_追加韩狂风万破 += num9;
								物品属性_追加谭狂风万破 += num9;
								num7 = 42;
								num14 = 42;
								goto IL_ceda;
								IL_fb07:
								if (num8 <= 1405180565)
								{
									num7 = 559;
									num14 = 559;
									goto IL_fb82;
								}
								num7 = 1499;
								num14 = 1499;
								goto IL_fdb2;
								IL_6119:
								物品属性_追加升天四长虹贯天 += num9;
								num7 = 421;
								num14 = 421;
								goto IL_ceda;
								IL_fb82:
								num7 = 236;
								num14 = 236;
								goto IL_fb92;
								IL_fb92:
								if (num8 != 1404489017)
								{
									num7 = 630;
									num14 = 630;
									goto IL_fc0d;
								}
								num7 = 1529;
								num14 = 1529;
								goto IL_fd40;
								IL_10226:
								if (text == "043")
								{
									num7 = 1014;
									num14 = 1014;
									goto IL_423d;
								}
								goto IL_ceda;
								IL_fc0d:
								num7 = 1000;
								num14 = 1000;
								goto IL_fc1d;
								IL_fc1d:
								if (num8 != 1405180565)
								{
									num7 = 1297;
									num14 = 1297;
									goto IL_fc69;
								}
								num7 = 355;
								num14 = 355;
								goto IL_fc9c;
								IL_fccb:
								num7 = 654;
								num14 = 654;
								return;
								IL_fc69:
								num7 = 441;
								num14 = 441;
								goto IL_ceda;
								IL_62f2:
								num7 = 204;
								num14 = 204;
								goto IL_ceda;
								IL_fc9c:
								if (text == "046")
								{
									num7 = 468;
									num14 = 468;
									goto IL_fcde;
								}
								goto IL_ceda;
								IL_fdee:
								if (!(text == "702"))
								{
									num7 = 372;
									num14 = 372;
									goto IL_fe6c;
								}
								goto IL_ffd6;
								IL_fcde:
								物品属性_追加刺心神凝聚 += num9;
								物品属性_追加弓心神凝聚 += num9;
								num7 = 1659;
								num14 = 1659;
								goto IL_ceda;
								IL_fc7c:
								物品属性_追加升天三以柔克刚 += num9;
								num7 = 808;
								num14 = 808;
								goto IL_fccb;
								IL_fd40:
								if (text == "086")
								{
									num7 = 1642;
									num14 = 1642;
									goto IL_fd82;
								}
								goto IL_ceda;
								IL_77ed:
								if (!(text == "328"))
								{
									num7 = 1085;
									num14 = 1085;
									goto IL_595e;
								}
								goto IL_ceda;
								IL_fd82:
								物品属性_追加琴岳阳三醉 += num9;
								num7 = 110;
								num14 = 110;
								goto IL_ceda;
								IL_fd11:
								if (text == "700")
								{
									num7 = 1663;
									num14 = 1663;
									goto IL_fc7c;
								}
								goto IL_fccb;
								IL_fdb2:
								if (num8 != 1405327660)
								{
									num7 = 136;
									num14 = 136;
									goto IL_fe20;
								}
								num7 = 1684;
								num14 = 1684;
								goto IL_1007e;
								IL_fe6c:
								num7 = 680;
								num14 = 680;
								goto IL_ceda;
								IL_fe20:
								num7 = 1472;
								num14 = 1472;
								goto IL_fe30;
								IL_fe30:
								if (num8 != 1405474755)
								{
									num7 = 1555;
									num14 = 1555;
									goto IL_fe7f;
								}
								num7 = 1121;
								num14 = 1121;
								goto IL_fff9;
								IL_1006b:
								num7 = 671;
								num14 = 671;
								goto IL_ff84;
								IL_fe7f:
								num7 = 1339;
								num14 = 1339;
								goto IL_fe8f;
								IL_fe8f:
								if (num8 != 1421119541)
								{
									num7 = 860;
									num14 = 860;
									goto IL_ff00;
								}
								num7 = 1168;
								num14 = 1168;
								goto IL_ff52;
								IL_423d:
								物品属性_追加弓回流真气 += num9;
								num7 = 1143;
								num14 = 1143;
								goto IL_ceda;
								IL_ff00:
								num7 = 1515;
								num14 = 1515;
								goto IL_ceda;
								IL_10028:
								num7 = 1260;
								num14 = 1260;
								goto IL_100ad;
								IL_ff52:
								if (!(text == "095"))
								{
									num7 = 203;
									num14 = 203;
									goto IL_ffc3;
								}
								goto IL_ceda;
								IL_100ad:
								if (num8 != 635119024)
								{
									num7 = 1666;
									num14 = 1666;
									goto IL_5010;
								}
								num7 = 423;
								num14 = 423;
								goto IL_452a;
								IL_ffc3:
								num7 = 719;
								num14 = 719;
								goto IL_ceda;
								IL_ff13:
								if (num8 != 164052537)
								{
									num7 = 653;
									num14 = 653;
									goto IL_10028;
								}
								num7 = 1502;
								num14 = 1502;
								goto IL_0443;
								IL_fff9:
								if (text == "026")
								{
									num7 = 1302;
									num14 = 1302;
									goto IL_10038;
								}
								goto IL_ceda;
								IL_4554:
								if (!(text == "093"))
								{
									num7 = 108;
									num14 = 108;
									goto IL_47b7;
								}
								goto IL_ceda;
								IL_10038:
								物品属性_追加剑移花接木 += num9;
								物品属性_追加谭移花接木 += num9;
								num7 = 285;
								num14 = 285;
								goto IL_ceda;
								IL_ffd6:
								物品属性_追加升天四哀鸿遍野 += num9;
								num7 = 1117;
								num14 = 1117;
								goto IL_ceda;
								IL_1007e:
								if (text == "030")
								{
									num7 = 1433;
									num14 = 1433;
									goto IL_100ec;
								}
								goto IL_ceda;
								IL_5010:
								num7 = 887;
								num14 = 887;
								return;
								IL_100ec:
								物品属性_追加枪金钟罩气 += num9;
								num7 = 773;
								num14 = 773;
								goto IL_ceda;
								IL_f4b3:
								if (text == "259")
								{
									num7 = 451;
									num14 = 451;
									goto IL_ef4e;
								}
								goto IL_ceda;
								IL_10132:
								if (num8 <= 1439029993)
								{
									num7 = 527;
									num14 = 527;
									goto IL_10181;
								}
								num7 = 1027;
								num14 = 1027;
								goto IL_50b5;
								IL_cf33:
								num7 = 948;
								num14 = 948;
								goto IL_ceda;
								IL_10181:
								num7 = 1637;
								num14 = 1637;
								goto IL_10191;
								IL_10191:
								if (num8 <= 1422252374)
								{
									num7 = 1298;
									num14 = 1298;
									goto IL_101e0;
								}
								num7 = 1368;
								num14 = 1368;
								goto IL_459f;
								IL_47b7:
								num7 = 1568;
								num14 = 1568;
								goto IL_ceda;
								IL_101e0:
								num7 = 61;
								num14 = 61;
								goto IL_101ea;
								IL_101ea:
								if (num8 <= 1421958184)
								{
									num7 = 280;
									num14 = 280;
									goto IL_10258;
								}
								num7 = 1522;
								num14 = 1522;
								goto IL_417a;
								IL_102a4:
								num7 = 662;
								num14 = 662;
								return;
								IL_10258:
								num7 = 573;
								num14 = 573;
								goto IL_10268;
								IL_10268:
								if (num8 != 1421266636)
								{
									num7 = 1500;
									num14 = 1500;
									goto IL_102b7;
								}
								num7 = 387;
								num14 = 387;
								goto IL_40a8;
								IL_dc00:
								if (num8 != 1247593732)
								{
									num7 = 906;
									num14 = 906;
									goto IL_da0c;
								}
								num7 = 429;
								num14 = 429;
								goto IL_d83a;
								IL_102b7:
								num7 = 68;
								num14 = 68;
								goto IL_102c1;
								IL_102c1:
								if (num8 != 1421958184)
								{
									num7 = 382;
									num14 = 382;
									goto IL_3f28;
								}
								num7 = 1313;
								num14 = 1313;
								goto IL_3fd6;
								IL_f448:
								num7 = 1094;
								num14 = 1094;
								goto IL_ceda;
								IL_3f28:
								num7 = 1309;
								num14 = 1309;
								goto IL_ceda;
							}
							break;
							IL_0103:
							num2 = int.Parse(ysqh) - int.Parse(text2) * 10000000;
							goto IL_01a0;
							IL_1032a:
							if (!Buffer.IsEquals(text2, "8"))
							{
								num7 = 1239;
								num14 = 1239;
								goto IL_0103;
							}
							num7 = 976;
							num14 = 976;
							goto IL_00f3;
						}
						break;
					}
					goto IL_006c;
					IL_10389:
					num7 = 485;
					num14 = 485;
					goto IL_006c;
					continue;
					end_IL_1039f:
					break;
				}
				num7 = 1591;
				num14 = 1591;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到基本属性   出错：" + ex);
			}
		}

		private int 得到首饰强化增加障力恢复量(int level, int 强化阶段)
		{
			switch (level)
			{
			case 100:
				switch (强化阶段)
				{
				case 1:
					return 18;
				case 2:
					return 24;
				case 3:
					return 31;
				case 4:
					return 38;
				case 5:
					return 45;
				case 6:
					return 53;
				case 7:
					return 61;
				case 8:
					return 76;
				case 9:
					return 80;
				case 10:
					return 95;
				}
				break;
			case 80:
				switch (强化阶段)
				{
				case 1:
					return 16;
				case 2:
					return 21;
				case 3:
					return 27;
				case 4:
					return 33;
				case 5:
					return 40;
				case 6:
					return 47;
				case 7:
					return 55;
				case 8:
					return 67;
				case 9:
					return 71;
				case 10:
					return 84;
				}
				break;
			case 60:
				switch (强化阶段)
				{
				case 1:
					return 14;
				case 2:
					return 19;
				case 3:
					return 25;
				case 4:
					return 30;
				case 5:
					return 36;
				case 6:
					return 43;
				case 7:
					return 49;
				case 8:
					return 61;
				case 9:
					return 64;
				case 10:
					return 76;
				}
				break;
			case 120:
				switch (强化阶段)
				{
				case 1:
					return 20;
				case 2:
					return 27;
				case 3:
					return 35;
				case 4:
					return 43;
				case 5:
					return 52;
				case 6:
					return 61;
				case 7:
					return 70;
				case 8:
					return 87;
				case 9:
					return 91;
				case 10:
					return 108;
				}
				break;
			case 115:
				switch (强化阶段)
				{
				case 1:
					return 19;
				case 2:
					return 26;
				case 3:
					return 33;
				case 4:
					return 40;
				case 5:
					return 48;
				case 6:
					return 57;
				case 7:
					return 66;
				case 8:
					return 81;
				case 9:
					return 85;
				case 10:
					return 101;
				}
				break;
			case 140:
				switch (强化阶段)
				{
				case 1:
					return 29;
				case 2:
					return 39;
				case 3:
					return 50;
				case 4:
					return 61;
				case 5:
					return 73;
				case 6:
					return 86;
				case 7:
					return 99;
				case 8:
					return 122;
				case 9:
					return 128;
				case 10:
					return 152;
				}
				break;
			case 130:
				switch (强化阶段)
				{
				case 1:
					return 24;
				case 2:
					return 32;
				case 3:
					return 41;
				case 4:
					return 50;
				case 5:
					return 60;
				case 6:
					return 71;
				case 7:
					return 82;
				case 8:
					return 101;
				case 9:
					return 106;
				case 10:
					return 126;
				}
				break;
			}
			return 0;
		}

		private int 得到物品障力(ItmeClass Itme, int 强化阶段)
		{
			int num;
			num = 0;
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
			int fLD_RESIDE;
			fLD_RESIDE = FLD_RESIDE2;
			num = 48;
			int num8;
			num8 = 48;
			while (true)
			{
				switch (fLD_RESIDE)
				{
				case 6:
					num4 = 0;
					num = 116;
					num8 = 116;
					goto IL_00a8;
				case 2:
				case 5:
					num3 = 0;
					num2 = 物品属性强 + (int)物品属性_追加强化;
					num = 9;
					num8 = 9;
					goto IL_061f;
				case 1:
					num6 = 0;
					num5 = 物品属性强 + (int)物品属性_追加强化;
					num = 8;
					num8 = 8;
					goto IL_0877;
				default:
					num = 117;
					num8 = 117;
					goto IL_08e1;
				case 3:
				case 4:
					break;
					IL_00a8:
					if (Itme.FLD_LEVEL > 55)
					{
						num = 16;
						num8 = 16;
						goto IL_0853;
					}
					num = 115;
					num8 = 115;
					goto IL_00fa;
					IL_0b2c:
					num4 = 13;
					num = 111;
					num8 = 111;
					goto IL_0106;
					IL_0c18:
					num3 = 9;
					num = 122;
					num8 = 122;
					goto IL_00dc;
					IL_00fa:
					num4 = 1;
					num = 118;
					num8 = 118;
					goto IL_0106;
					IL_0106:
					物品属性_障力增加 += 物品属性强 * num4;
					num = 71;
					num8 = 71;
					goto IL_0126;
					IL_0126:
					if (物品属性强 <= 5)
					{
						break;
					}
					num = 78;
					num8 = 78;
					goto IL_016e;
					IL_0abb:
					num4 = 11;
					num = 17;
					num8 = 17;
					goto IL_0106;
					IL_016e:
					num7 = 物品属性强;
					num = 43;
					num8 = 43;
					goto IL_0180;
					IL_0180:
					switch (num7)
					{
					case 15:
						物品属性_障力增加 += 814;
						num = 5;
						break;
					case 14:
						物品属性_障力增加 += 611;
						num = 50;
						break;
					case 13:
						物品属性_障力增加 += 443;
						num = 64;
						break;
					case 12:
						物品属性_障力增加 += 305;
						num = 121;
						break;
					case 11:
						物品属性_障力增加 += 207;
						num = 114;
						break;
					case 10:
						物品属性_障力增加 += 124;
						num = 45;
						break;
					case 9:
						物品属性_障力增加 += 55;
						num = 76;
						break;
					case 8:
						物品属性_障力增加 += 33;
						num = 112;
						break;
					case 7:
						物品属性_障力增加 += 15;
						num = 0;
						break;
					case 6:
						物品属性_障力增加 += 5;
						num = 70;
						break;
					default:
						num = 4;
						break;
					}
					goto IL_02af;
					IL_02af:
					switch (num)
					{
					case 116:
						break;
					case 41:
						goto IL_00cf;
					case 65:
					case 69:
					case 74:
					case 95:
					case 96:
					case 103:
					case 110:
					case 122:
						goto IL_00dc;
					case 115:
						goto IL_00fa;
					case 12:
					case 17:
					case 24:
					case 29:
					case 46:
					case 62:
					case 90:
					case 94:
					case 111:
					case 113:
					case 118:
						goto IL_0106;
					case 71:
						goto IL_0126;
					case 106:
						goto IL_0148;
					case 78:
						goto IL_016e;
					case 43:
						goto IL_0180;
					default:
						fLD_RESIDE = FLD_RESIDE2;
						num = 48;
						num8 = 48;
						continue;
					case 4:
						num = 18;
						num8 = 18;
						goto end_IL_0033;
					case 7:
						num = 34;
						num8 = 34;
						goto end_IL_0033;
					case 40:
						num = 83;
						num8 = 83;
						goto end_IL_0033;
					case 9:
						goto IL_061f;
					case 37:
						goto IL_0647;
					case 99:
						goto IL_0657;
					case 3:
						goto IL_0667;
					case 79:
						goto IL_068b;
					case 11:
						goto IL_0699;
					case 1:
					case 2:
					case 30:
					case 55:
					case 63:
					case 104:
					case 119:
						goto IL_06a8;
					case 87:
						goto IL_06c5;
					case 97:
						goto IL_06ef;
					case 16:
						goto IL_0853;
					case 8:
						goto IL_0877;
					case 52:
						goto IL_089e;
					case 53:
						goto IL_08ad;
					case 58:
						goto IL_08bd;
					case 117:
						goto IL_08e1;
					case 101:
						goto IL_08ee;
					case 107:
						goto IL_0912;
					case 33:
						goto IL_0921;
					case 80:
						goto IL_0930;
					case 72:
						goto IL_0954;
					case 51:
						goto IL_0978;
					case 23:
						goto IL_0987;
					case 85:
						goto IL_0998;
					case 59:
						goto IL_09bf;
					case 42:
						goto IL_09e3;
					case 47:
						goto IL_09f2;
					case 92:
						goto IL_0a01;
					case 77:
						goto IL_0a28;
					case 120:
						goto IL_0a4c;
					case 67:
						goto IL_0a5c;
					case 14:
						goto IL_0a6d;
					case 10:
						goto IL_0a94;
					case 68:
						goto IL_0abb;
					case 44:
						goto IL_0acb;
					case 73:
						goto IL_0adc;
					case 56:
						goto IL_0b03;
					case 38:
						goto IL_0b2c;
					case 102:
						goto IL_0b3c;
					case 36:
						goto IL_0b4b;
					case 39:
						goto IL_0b6f;
					case 28:
						goto IL_0b97;
					case 6:
						goto IL_0ba7;
					case 123:
						goto IL_0bb7;
					case 81:
						goto IL_0bdb;
					case 49:
						goto IL_0c08;
					case 26:
						goto IL_0c18;
					case 22:
						goto IL_0c28;
					case 60:
						goto IL_0c52;
					case 100:
						goto IL_0c78;
					case 89:
						goto IL_0c88;
					case 20:
						goto IL_0dda;
					case 15:
						goto IL_0e07;
					case 48:
						continue;
					case 0:
					case 5:
					case 13:
					case 18:
					case 19:
					case 21:
					case 25:
					case 27:
					case 31:
					case 32:
					case 34:
					case 35:
					case 45:
					case 50:
					case 54:
					case 57:
					case 61:
					case 64:
					case 66:
					case 70:
					case 75:
					case 76:
					case 82:
					case 83:
					case 84:
					case 86:
					case 88:
					case 91:
					case 93:
					case 98:
					case 105:
					case 108:
					case 109:
					case 112:
					case 114:
					case 121:
						goto end_IL_0033;
					}
					goto IL_00a8;
					IL_08e1:
					num = 82;
					num8 = 82;
					break;
					IL_0877:
					if (Itme.FLD_LEVEL <= 80)
					{
						num = 53;
						num8 = 53;
						goto IL_08ad;
					}
					num = 101;
					num8 = 101;
					goto IL_08ee;
					IL_06c5:
					if (Itme.FLD_LEVEL == 100)
					{
						num = 26;
						num8 = 26;
						goto IL_0c18;
					}
					num = 36;
					num8 = 36;
					goto IL_0b4b;
					IL_08ad:
					num6 = 5;
					num = 63;
					num8 = 63;
					goto IL_06a8;
					IL_0a4c:
					num4 = 9;
					num = 29;
					num8 = 29;
					goto IL_0106;
					IL_08ee:
					if (Itme.FLD_LEVEL == 90)
					{
						num = 33;
						num8 = 33;
						goto IL_0921;
					}
					num = 72;
					num8 = 72;
					goto IL_0954;
					IL_0699:
					num3 = 7;
					num = 65;
					num8 = 65;
					goto IL_00dc;
					IL_0921:
					num6 = 10;
					num = 1;
					num8 = 1;
					goto IL_06a8;
					IL_09e3:
					num4 = 7;
					num = 113;
					num8 = 113;
					goto IL_0106;
					IL_0954:
					if (Itme.FLD_LEVEL == 100)
					{
						num = 23;
						num8 = 23;
						goto IL_0987;
					}
					num = 59;
					num8 = 59;
					goto IL_09bf;
					IL_0667:
					if (Itme.FLD_LEVEL == 90)
					{
						num = 11;
						num8 = 11;
						goto IL_0699;
					}
					num = 87;
					num8 = 87;
					goto IL_06c5;
					IL_0987:
					num6 = 20;
					num = 119;
					num8 = 119;
					goto IL_06a8;
					IL_0978:
					num4 = 5;
					num = 12;
					num8 = 12;
					goto IL_0106;
					IL_09bf:
					if (Itme.FLD_LEVEL == 110)
					{
						num = 47;
						num8 = 47;
						goto IL_09f2;
					}
					num = 77;
					num8 = 77;
					goto IL_0a28;
					IL_0b3c:
					num3 = 5;
					num = 95;
					num8 = 95;
					goto IL_00dc;
					IL_09f2:
					num6 = 30;
					num = 2;
					num8 = 2;
					goto IL_06a8;
					IL_0912:
					num4 = 3;
					num = 46;
					num8 = 46;
					goto IL_0106;
					IL_0a28:
					if (Itme.FLD_LEVEL == 120)
					{
						num = 67;
						num8 = 67;
						goto IL_0a5c;
					}
					num = 10;
					num8 = 10;
					goto IL_0a94;
					IL_061f:
					if (Itme.FLD_LEVEL <= 80)
					{
						num = 102;
						num8 = 102;
						goto IL_0b3c;
					}
					num = 3;
					num8 = 3;
					goto IL_0667;
					IL_0a5c:
					num6 = 40;
					num = 30;
					num8 = 30;
					goto IL_06a8;
					IL_089e:
					num4 = 2;
					num = 62;
					num8 = 62;
					goto IL_0106;
					IL_0a94:
					if (Itme.FLD_LEVEL == 130)
					{
						num = 44;
						num8 = 44;
						goto IL_0acb;
					}
					num = 56;
					num8 = 56;
					goto IL_0b03;
					IL_068b:
					num6 = 60;
					num = 104;
					num8 = 104;
					goto IL_06a8;
					IL_0acb:
					num6 = 50;
					num = 55;
					num8 = 55;
					goto IL_06a8;
					IL_06a8:
					物品属性_障力增加 += num5 * num6;
					num = 97;
					num8 = 97;
					goto IL_06ef;
					IL_0b03:
					if (Itme.FLD_LEVEL != 140)
					{
						goto IL_06a8;
					}
					num = 79;
					num8 = 79;
					goto IL_068b;
					IL_06ef:
					switch (num5)
					{
					default:
						num = 40;
						break;
					case 6:
						物品属性_障力增加 += 155;
						num = 66;
						break;
					case 7:
						物品属性_障力增加 += 195;
						num = 54;
						break;
					case 8:
						物品属性_障力增加 += 260;
						num = 32;
						break;
					case 9:
						物品属性_障力增加 += 375;
						num = 13;
						break;
					case 10:
						物品属性_障力增加 += 615;
						num = 75;
						break;
					case 11:
						物品属性_障力增加 += 905;
						num = 84;
						break;
					case 12:
						物品属性_障力增加 += 1295;
						num = 98;
						break;
					case 13:
						物品属性_障力增加 += 1685;
						num = 93;
						break;
					case 14:
						物品属性_障力增加 += 2125;
						num = 88;
						break;
					case 15:
						物品属性_障力增加 += 2565;
						num = 31;
						break;
					case 16:
						物品属性_障力增加 += 3115;
						num = 57;
						break;
					}
					goto IL_02af;
					IL_0853:
					if (Itme.FLD_LEVEL > 65)
					{
						num = 58;
						num8 = 58;
						goto IL_08bd;
					}
					num = 52;
					num8 = 52;
					goto IL_089e;
					IL_0647:
					num4 = 17;
					num = 90;
					num8 = 90;
					goto IL_0106;
					IL_08bd:
					if (Itme.FLD_LEVEL > 75)
					{
						num = 80;
						num8 = 80;
						goto IL_0930;
					}
					num = 107;
					num8 = 107;
					goto IL_0912;
					IL_0c08:
					num3 = 13;
					num = 103;
					num8 = 103;
					goto IL_00dc;
					IL_0930:
					if (Itme.FLD_LEVEL > 85)
					{
						num = 85;
						num8 = 85;
						goto IL_0998;
					}
					num = 51;
					num8 = 51;
					goto IL_0978;
					IL_0148:
					if (Itme.FLD_LEVEL == 150)
					{
						num = 99;
						num8 = 99;
						goto IL_0657;
					}
					goto IL_00dc;
					IL_0998:
					if (Itme.FLD_LEVEL != 95)
					{
						num = 92;
						num8 = 92;
						goto IL_0a01;
					}
					num = 42;
					num8 = 42;
					goto IL_09e3;
					IL_0c28:
					if (Itme.FLD_LEVEL == 130)
					{
						num = 100;
						num8 = 100;
						goto IL_0c78;
					}
					num = 20;
					num8 = 20;
					goto IL_0dda;
					IL_0a01:
					if (Itme.FLD_LEVEL != 105)
					{
						num = 14;
						num8 = 14;
						goto IL_0a6d;
					}
					num = 120;
					num8 = 120;
					goto IL_0a4c;
					IL_0c88:
					switch (num2)
					{
					default:
						num = 7;
						break;
					case 6:
						物品属性_障力增加 += 5;
						num = 21;
						break;
					case 7:
						物品属性_障力增加 += 15;
						num = 91;
						break;
					case 8:
						物品属性_障力增加 += 33;
						num = 25;
						break;
					case 9:
						物品属性_障力增加 += 55;
						num = 109;
						break;
					case 10:
						物品属性_障力增加 += 124;
						num = 105;
						break;
					case 11:
						物品属性_障力增加 += 207;
						num = 86;
						break;
					case 12:
						物品属性_障力增加 += 305;
						num = 108;
						break;
					case 13:
						物品属性_障力增加 += 443;
						num = 61;
						break;
					case 14:
						物品属性_障力增加 += 611;
						num = 19;
						break;
					case 15:
						物品属性_障力增加 += 814;
						num = 35;
						break;
					case 16:
						物品属性_障力增加 += 1057;
						num = 27;
						break;
					}
					goto IL_02af;
					IL_0a6d:
					if (Itme.FLD_LEVEL != 115)
					{
						num = 73;
						num8 = 73;
						goto IL_0adc;
					}
					num = 68;
					num8 = 68;
					goto IL_0abb;
					IL_0c78:
					num3 = 15;
					num = 96;
					num8 = 96;
					goto IL_00dc;
					IL_0adc:
					if (Itme.FLD_LEVEL != 125)
					{
						num = 39;
						num8 = 39;
						goto IL_0b6f;
					}
					num = 38;
					num8 = 38;
					goto IL_0b2c;
					IL_0657:
					num3 = 22;
					num = 74;
					num8 = 74;
					goto IL_00dc;
					IL_0b6f:
					if (Itme.FLD_LEVEL != 135)
					{
						num = 81;
						num8 = 81;
						goto IL_0bdb;
					}
					num = 6;
					num8 = 6;
					goto IL_0ba7;
					IL_0dda:
					if (Itme.FLD_LEVEL == 140)
					{
						num = 41;
						num8 = 41;
						goto IL_00cf;
					}
					num = 106;
					num8 = 106;
					goto IL_0148;
					IL_0bdb:
					if (Itme.FLD_LEVEL != 145)
					{
						num = 60;
						num8 = 60;
						goto IL_0c52;
					}
					num = 37;
					num8 = 37;
					goto IL_0647;
					IL_00cf:
					num3 = 17;
					num = 69;
					num8 = 69;
					goto IL_00dc;
					IL_0c52:
					if (Itme.FLD_LEVEL == 155)
					{
						num = 15;
						num8 = 15;
						goto IL_0e07;
					}
					goto IL_0106;
					IL_00dc:
					物品属性_障力增加 += num2 * num3;
					num = 89;
					num8 = 89;
					goto IL_0c88;
					IL_0e07:
					num4 = 22;
					num = 24;
					num8 = 24;
					goto IL_0106;
					IL_0bb7:
					if (Itme.FLD_LEVEL == 120)
					{
						num = 49;
						num8 = 49;
						goto IL_0c08;
					}
					num = 22;
					num8 = 22;
					goto IL_0c28;
					IL_0b97:
					num3 = 11;
					num = 110;
					num8 = 110;
					goto IL_00dc;
					IL_0ba7:
					num4 = 15;
					num = 94;
					num8 = 94;
					goto IL_0106;
					IL_0b4b:
					if (Itme.FLD_LEVEL == 110)
					{
						num = 28;
						num8 = 28;
						goto IL_0b97;
					}
					num = 123;
					num8 = 123;
					goto IL_0bb7;
					end_IL_0033:
					break;
				}
				break;
			}
			return 0;
		}

		private void 计算武器属性(ItmeClass Itme)
		{
			try
			{
				int num;
				num = 0;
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
				Dictionary<int, Itimesx> dictionary;
				dictionary = null;
				int num11;
				num11 = 0;
				物品攻击力 += 物品属性强 * 6;
				物品攻击力MAX += 物品属性强 * 6;
				物品攻击力New += 物品属性强 * 6;
				物品攻击力MaxNew += 物品属性强 * 6;
				num = 79;
				int num12;
				num12 = 79;
				bool flag;
				flag = true;
				while (true)
				{
					IL_190e:
					if (物品属性强 > 5)
					{
						num = 99;
						num12 = 99;
						bool flag2;
						flag2 = true;
						bool flag3;
						flag3 = true;
						while (true)
						{
							num = 87;
							num12 = 87;
							while (true)
							{
								if (Itme.FLD_JOB_LEVEL >= 3)
								{
									num = 6;
									num12 = 6;
									goto IL_0cb8;
								}
								goto IL_00f1;
								IL_13ef:
								物品属性_武功攻击力 += 物品属性强 - 7;
								物品属性_武功攻击力New += 物品属性强 - 7;
								num = 52;
								num12 = 52;
								goto IL_1762;
								IL_00f1:
								物品攻击力 += (物品属性强 - 5) * 2;
								物品攻击力MAX += (物品属性强 - 5) * 2;
								物品攻击力New += (物品属性强 - 5) * 2;
								物品攻击力MaxNew += (物品属性强 - 5) * 2;
								num = 1;
								num12 = 1;
								goto IL_0159;
								IL_0159:
								if (Itme.FLD_LEVEL >= 130)
								{
									num = 129;
									num12 = 129;
									goto IL_1018;
								}
								goto IL_0230;
								IL_0188:
								if (物品属性强 <= 14)
								{
									num = 43;
									num12 = 43;
									goto IL_16c0;
								}
								double num13;
								num13 = Math.Round((double)num8 / 4.0);
								物品攻击力 += 物品属性强 - 8 + (int)num13;
								物品攻击力MAX += 物品属性强 - 8 + (int)num13;
								物品攻击力New += 物品属性强 - 8 + (int)num13;
								物品攻击力MaxNew += 物品属性强 - 8 + (int)num13;
								num = 105;
								num12 = 105;
								goto IL_1762;
								IL_0230:
								num = 9;
								num12 = 9;
								goto IL_023a;
								IL_023a:
								if (物品属性强 >= 10)
								{
									num = 113;
									num12 = 113;
									goto IL_02b3;
								}
								goto IL_1061;
								IL_144b:
								if (物品属性强 <= 14)
								{
									num = 68;
									num12 = 68;
									goto IL_14d1;
								}
								double num2;
								num2 = Math.Round((double)num8 / 4.0);
								物品属性_武功攻击力 += 物品属性强 - 8 + (int)num2;
								物品属性_武功攻击力New += 物品属性强 - 8 + (int)num2;
								num = 77;
								num12 = 77;
								goto IL_1762;
								IL_02b3:
								num = 122;
								num12 = 122;
								goto IL_02bd;
								IL_02bd:
								if (FLD_RESIDE2 == 4)
								{
									num = 131;
									num12 = 131;
									goto IL_02ef;
								}
								goto IL_1061;
								IL_02e2:
								num = 16;
								num12 = 16;
								goto IL_108a;
								IL_02ef:
								num7 = 物品属性强;
								num = 93;
								num12 = 93;
								goto IL_0300;
								IL_0300:
								switch (num7)
								{
								case 15:
									num = 15;
									break;
								case 14:
									num = 33;
									break;
								case 13:
									num = 36;
									break;
								case 12:
									物品属性_全部气功等级增加 += 3;
									num = 114;
									break;
								case 11:
									物品属性_全部气功等级增加 += 2;
									num = 119;
									break;
								case 10:
									物品属性_全部气功等级增加++;
									num = 64;
									break;
								default:
									num = 133;
									break;
								}
								goto IL_0385;
								IL_0385:
								switch (num)
								{
								case 11:
									return;
								case 99:
									break;
								case 97:
									goto IL_00ce;
								case 1:
									goto IL_0159;
								case 13:
									goto IL_0188;
								case 7:
								case 8:
								case 26:
								case 30:
								case 46:
								case 49:
								case 54:
								case 57:
								case 75:
								case 127:
								case 135:
									goto IL_0230;
								case 9:
									goto IL_023a;
								case 130:
									goto IL_025d;
								case 113:
									goto IL_02b3;
								case 122:
									goto IL_02bd;
								case 65:
									goto IL_02e2;
								case 131:
									goto IL_02ef;
								case 93:
									goto IL_0300;
								case 0:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 5;
										num12 = 5;
										goto case 5;
									}
									goto IL_0230;
								case 2:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 84;
										num12 = 84;
										goto case 84;
									}
									goto IL_0230;
								case 5:
									物品攻击力 += 60;
									物品攻击力MAX += 60;
									物品攻击力New += 60;
									物品攻击力MaxNew += 60;
									num = 54;
									num12 = 54;
									goto IL_0230;
								case 23:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 3;
										num12 = 3;
										goto case 3;
									}
									goto IL_0230;
								case 3:
									物品攻击力 += 22;
									物品攻击力MAX += 22;
									物品攻击力New += 22;
									物品攻击力MaxNew += 22;
									num = 46;
									num12 = 46;
									goto IL_0230;
								case 34:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 125;
										num12 = 125;
										goto case 125;
									}
									goto IL_0230;
								case 40:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 76;
										num12 = 76;
										goto case 76;
									}
									goto IL_0230;
								case 76:
									物品攻击力 += 45;
									物品攻击力MAX += 45;
									物品攻击力New += 45;
									物品攻击力MaxNew += 45;
									num = 135;
									num12 = 135;
									goto IL_0230;
								case 83:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 104;
										num12 = 104;
										goto case 104;
									}
									goto IL_0230;
								case 84:
									物品攻击力 += 60;
									物品攻击力MAX += 60;
									物品攻击力New += 60;
									物品攻击力MaxNew += 60;
									num = 26;
									num12 = 26;
									goto IL_0230;
								case 86:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 72;
										num12 = 72;
										goto case 72;
									}
									goto IL_0230;
								case 72:
									物品攻击力 += 55;
									物品攻击力MAX += 55;
									物品攻击力New += 55;
									物品攻击力MaxNew += 55;
									num = 57;
									num12 = 57;
									goto IL_0230;
								case 94:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 12;
										num12 = 12;
										goto case 12;
									}
									goto IL_0230;
								case 12:
									物品攻击力 += 35;
									物品攻击力MAX += 35;
									物品攻击力New += 35;
									物品攻击力MaxNew += 35;
									num = 7;
									num12 = 7;
									goto IL_0230;
								case 103:
									num = 75;
									num12 = 75;
									goto IL_0230;
								case 104:
									物品攻击力 += 17;
									物品攻击力MAX += 17;
									物品攻击力New += 17;
									物品攻击力MaxNew += 17;
									num = 8;
									num12 = 8;
									goto IL_0230;
								case 125:
									物品攻击力 += 32;
									物品攻击力MAX += 32;
									物品攻击力New += 32;
									物品攻击力MaxNew += 32;
									num = 30;
									num12 = 30;
									goto IL_0230;
								case 132:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 117;
										num12 = 117;
										goto case 117;
									}
									goto IL_0230;
								case 117:
									物品攻击力 += 12;
									物品攻击力MAX += 12;
									物品攻击力New += 12;
									物品攻击力MaxNew += 12;
									num = 127;
									num12 = 127;
									goto IL_0230;
								default:
									物品攻击力 += 物品属性强 * 6;
									物品攻击力MAX += 物品属性强 * 6;
									物品攻击力New += 物品属性强 * 6;
									物品攻击力MaxNew += 物品属性强 * 6;
									num = 79;
									num12 = 79;
									goto IL_190e;
								case 15:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 20;
										num12 = 20;
										goto case 20;
									}
									物品属性_全部气功等级增加 += 3;
									num = 78;
									num12 = 78;
									goto IL_1061;
								case 20:
									物品属性_全部气功等级增加 += 4;
									num = 25;
									num12 = 25;
									goto IL_1061;
								case 33:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 53;
										num12 = 53;
										goto case 53;
									}
									物品属性_全部气功等级增加 += 3;
									num = 35;
									num12 = 35;
									goto IL_1061;
								case 36:
									if (Itme.FLD_LEVEL >= 130)
									{
										num = 134;
										num12 = 134;
										goto case 134;
									}
									物品属性_全部气功等级增加 += 3;
									num = 92;
									num12 = 92;
									goto IL_1061;
								case 53:
									物品属性_全部气功等级增加 += 4;
									num = 55;
									num12 = 55;
									goto IL_1061;
								case 133:
									num = 27;
									num12 = 27;
									goto IL_1061;
								case 134:
									物品属性_全部气功等级增加 += 4;
									num = 48;
									num12 = 48;
									goto IL_1061;
								case 6:
									goto IL_0cb8;
								case 39:
									goto IL_0cc2;
								case 32:
									goto IL_0ce4;
								case 107:
									goto IL_0d1a;
								case 45:
									goto IL_0d2c;
								case 129:
									goto IL_1018;
								case 25:
								case 27:
								case 35:
								case 48:
								case 55:
								case 64:
								case 78:
								case 92:
								case 114:
								case 119:
									goto IL_1061;
								case 10:
									goto IL_106b;
								case 16:
									goto IL_108a;
								case 62:
									goto IL_10a7;
								case 73:
								case 121:
									goto IL_10f6;
								case 28:
									goto IL_1100;
								case 71:
									goto IL_1121;
								case 81:
									goto IL_112e;
								case 37:
									goto IL_1154;
								case 61:
									goto IL_1171;
								case 29:
									goto IL_1198;
								case 80:
									goto IL_11bb;
								case 67:
									goto IL_11e1;
								case 47:
									goto IL_11eb;
								case 18:
									goto IL_120d;
								case 24:
									goto IL_121a;
								case 74:
									goto IL_1224;
								case 44:
									goto IL_126f;
								case 42:
									goto IL_129b;
								case 128:
									goto IL_12bb;
								case 63:
									goto IL_12c5;
								case 22:
									goto IL_12df;
								case 58:
									goto IL_130c;
								case 85:
									goto IL_133f;
								case 38:
									goto IL_1398;
								case 106:
									goto IL_13c2;
								case 102:
									goto IL_13ef;
								case 60:
									goto IL_1428;
								case 50:
									goto IL_144b;
								case 56:
									goto IL_14bc;
								case 68:
									goto IL_14d1;
								case 109:
									goto IL_1525;
								case 136:
									goto IL_158b;
								case 89:
									goto IL_15ae;
								case 120:
									goto IL_1613;
								case 17:
									goto IL_163d;
								case 115:
									goto IL_1663;
								case 111:
									goto IL_1699;
								case 70:
									goto IL_16a3;
								case 43:
									goto IL_16c0;
								case 116:
									goto IL_1745;
								case 14:
								case 19:
								case 21:
								case 31:
								case 41:
								case 51:
								case 52:
								case 66:
								case 77:
								case 82:
								case 88:
								case 91:
								case 98:
								case 100:
								case 101:
								case 105:
								case 118:
								case 123:
									goto IL_1762;
								case 59:
									goto IL_1773;
								case 4:
									goto IL_17a6;
								case 87:
									continue;
								case 126:
									goto IL_17e8;
								case 124:
									goto IL_182e;
								case 110:
									goto IL_183b;
								case 108:
									goto IL_1845;
								case 90:
									goto IL_1868;
								case 95:
									goto IL_188a;
								case 96:
									goto IL_1894;
								case 69:
									goto IL_18b6;
								case 79:
									goto IL_190e;
								case 112:
									goto end_IL_190e;
								}
								break;
								IL_1018:
								物品攻击力 += 8;
								物品攻击力MAX += 8;
								物品攻击力New += 8;
								物品攻击力MaxNew += 8;
								num = 49;
								num12 = 49;
								goto IL_0230;
								IL_0cb8:
								num = 39;
								num12 = 39;
								goto IL_0cc2;
								IL_0cc2:
								if (物品属性强 >= 7)
								{
									num = 107;
									num12 = 107;
									goto IL_0d1a;
								}
								goto IL_00f1;
								IL_14d1:
								double num3;
								num3 = Math.Round((double)num8 / 4.0);
								物品属性_武功攻击力 += 物品属性强 - 7 + (int)num3;
								物品属性_武功攻击力New += 物品属性强 - 7 + (int)num3;
								num = 88;
								num12 = 88;
								goto IL_1762;
								IL_0d1a:
								num10 = 物品属性强;
								num = 45;
								num12 = 45;
								goto IL_0d2c;
								IL_0d2c:
								switch (num10)
								{
								default:
									num = 103;
									break;
								case 7:
									物品攻击力 += 10;
									物品攻击力MAX += 10;
									物品攻击力New += 10;
									物品攻击力MaxNew += 10;
									num = 132;
									break;
								case 8:
									物品攻击力 += 24;
									物品攻击力MAX += 24;
									物品攻击力New += 24;
									物品攻击力MaxNew += 24;
									num = 83;
									break;
								case 9:
									物品攻击力 += 48;
									物品攻击力MAX += 48;
									物品攻击力New += 48;
									物品攻击力MaxNew += 48;
									num = 23;
									break;
								case 10:
									物品攻击力 += 102;
									物品攻击力MAX += 102;
									物品攻击力New += 102;
									物品攻击力MaxNew += 102;
									num = 34;
									break;
								case 11:
									物品攻击力 += 111;
									物品攻击力MAX += 111;
									物品攻击力New += 111;
									物品攻击力MaxNew += 111;
									num = 94;
									break;
								case 12:
									物品攻击力 += 125;
									物品攻击力MAX += 125;
									物品攻击力New += 125;
									物品攻击力MaxNew += 125;
									num = 40;
									break;
								case 13:
									物品攻击力 += 144;
									物品攻击力MAX += 144;
									物品攻击力New += 144;
									物品攻击力MaxNew += 144;
									num = 86;
									break;
								case 14:
									物品攻击力 += 168;
									物品攻击力MAX += 168;
									物品攻击力New += 168;
									物品攻击力MaxNew += 168;
									num = 0;
									break;
								case 15:
									物品攻击力 += 197;
									物品攻击力MAX += 197;
									物品攻击力New += 197;
									物品攻击力MaxNew += 197;
									num = 2;
									break;
								}
								goto IL_0385;
								IL_1061:
								num = 10;
								num12 = 10;
								goto IL_106b;
								IL_106b:
								if (物品属性强 < 7)
								{
									goto IL_183b;
								}
								num = 62;
								num12 = 62;
								goto IL_10a7;
								IL_108a:
								if (num6 < 2)
								{
									num = 85;
									num12 = 85;
									goto IL_133f;
								}
								goto IL_1762;
								IL_10a7:
								dictionary = new Dictionary<int, Itimesx>();
								dictionary.Add(0, 属性1);
								dictionary.Add(1, 属性2);
								dictionary.Add(2, 属性3);
								dictionary.Add(3, 属性4);
								num6 = 0;
								num = 73;
								num12 = 73;
								goto IL_10f6;
								IL_10f6:
								num = 28;
								num12 = 28;
								goto IL_1100;
								IL_1100:
								if (num6 < 4)
								{
									num = 81;
									num12 = 81;
									goto IL_112e;
								}
								num = 56;
								num12 = 56;
								goto IL_14bc;
								IL_1121:
								num = 21;
								num12 = 21;
								goto IL_1762;
								IL_112e:
								if (dictionary[num6].属性类型 != 0)
								{
									num = 61;
									num12 = 61;
									goto IL_1171;
								}
								goto IL_1762;
								IL_1154:
								if (num6 < 2)
								{
									num = 42;
									num12 = 42;
									goto IL_129b;
								}
								goto IL_1762;
								IL_1171:
								num8 = dictionary[num6].属性数量;
								num11 = dictionary[num6].属性类型;
								num = 29;
								num12 = 29;
								goto IL_1198;
								IL_1198:
								if (num11 != 1)
								{
									num = 67;
									num12 = 67;
									goto IL_11e1;
								}
								num = 4;
								num12 = 4;
								goto IL_17a6;
								IL_11bb:
								if (物品属性强 == 7)
								{
									num = 18;
									num12 = 18;
									goto IL_120d;
								}
								num = 22;
								num12 = 22;
								goto IL_12df;
								IL_11e1:
								num = 47;
								num12 = 47;
								goto IL_11eb;
								IL_11eb:
								if (num11 != 3)
								{
									num = 24;
									num12 = 24;
									goto IL_121a;
								}
								num = 80;
								num12 = 80;
								goto IL_11bb;
								IL_120d:
								num = 37;
								num12 = 37;
								goto IL_1154;
								IL_121a:
								num = 74;
								num12 = 74;
								goto IL_1224;
								IL_1224:
								switch (num11)
								{
								case 7:
									goto IL_1265;
								case 8:
									goto IL_157b;
								case 10:
									goto IL_1633;
								case 9:
									goto IL_1762;
								}
								num = 71;
								num12 = 71;
								goto IL_1121;
								IL_1633:
								num = 17;
								num12 = 17;
								goto IL_163d;
								IL_163d:
								if (物品属性强 == 7)
								{
									num = 111;
									num12 = 111;
									goto IL_1699;
								}
								num = 59;
								num12 = 59;
								goto IL_1773;
								IL_129b:
								物品属性_生命力增加++;
								num = 41;
								num12 = 41;
								goto IL_1762;
								IL_1699:
								num = 70;
								num12 = 70;
								goto IL_16a3;
								IL_16a3:
								if (num6 < 2)
								{
									num = 116;
									num12 = 116;
									goto IL_1745;
								}
								goto IL_1762;
								IL_12df:
								if (物品属性强 <= 12)
								{
									num = 60;
									num12 = 60;
									goto IL_1428;
								}
								num = 109;
								num12 = 109;
								goto IL_1525;
								IL_1745:
								物品属性_追加伤害值++;
								num = 14;
								num12 = 14;
								goto IL_1762;
								IL_133f:
								物品攻击力++;
								物品攻击力MAX++;
								物品攻击力New++;
								物品攻击力MaxNew++;
								num = 31;
								num12 = 31;
								goto IL_1762;
								IL_1773:
								if (物品属性强 <= 12)
								{
									num = 97;
									num12 = 97;
									goto IL_00ce;
								}
								num = 130;
								num12 = 130;
								goto IL_025d;
								IL_13c2:
								if (物品属性强 <= 12)
								{
									num = 89;
									num12 = 89;
									goto IL_15ae;
								}
								num = 13;
								num12 = 13;
								goto IL_0188;
								IL_00ce:
								物品属性_追加伤害值 += 物品属性强 - 7;
								num = 98;
								num12 = 98;
								goto IL_1762;
								IL_1428:
								物品属性_生命力增加 += 物品属性强 - 7;
								num = 51;
								num12 = 51;
								goto IL_1762;
								IL_025d:
								if (物品属性强 <= 14)
								{
									num = 32;
									num12 = 32;
									goto IL_0ce4;
								}
								物品属性_追加伤害值 += 物品属性强 - 8 + (int)Math.Round((double)num8 / 4.0);
								num = 82;
								num12 = 82;
								goto IL_1762;
								IL_14bc:
								dictionary.Clear();
								num = 110;
								num12 = 110;
								goto IL_183b;
								IL_0ce4:
								物品属性_追加伤害值 += 物品属性强 - 7 + (int)Math.Round((double)num8 / 4.0);
								num = 91;
								num12 = 91;
								goto IL_1762;
								IL_1525:
								if (物品属性强 <= 14)
								{
									num = 115;
									num12 = 115;
									goto IL_1663;
								}
								物品属性_生命力增加 += 物品属性强 - 8 + (int)Math.Round((double)num8 / 4.0);
								num = 66;
								num12 = 66;
								goto IL_1762;
								IL_157b:
								num = 136;
								num12 = 136;
								goto IL_158b;
								IL_158b:
								if (物品属性强 >= 13)
								{
									num = 120;
									num12 = 120;
									goto IL_1613;
								}
								goto IL_1762;
								IL_15ae:
								物品攻击力 += 物品属性强 - 7;
								物品攻击力MAX += 物品属性强 - 7;
								物品攻击力New += 物品属性强 - 7;
								物品攻击力MaxNew += 物品属性强 - 7;
								num = 118;
								num12 = 118;
								goto IL_1762;
								IL_1613:
								物品属性_全部气功等级增加++;
								num = 123;
								num12 = 123;
								goto IL_1762;
								IL_1265:
								num = 44;
								num12 = 44;
								goto IL_126f;
								IL_126f:
								if (物品属性强 == 7)
								{
									num = 128;
									num12 = 128;
									goto IL_12bb;
								}
								num = 38;
								num12 = 38;
								goto IL_1398;
								IL_1663:
								物品属性_生命力增加 += 物品属性强 - 7 + (int)Math.Round((double)num8 / 4.0);
								num = 100;
								num12 = 100;
								goto IL_1762;
								IL_12bb:
								num = 63;
								num12 = 63;
								goto IL_12c5;
								IL_12c5:
								if (num6 < 2)
								{
									num = 58;
									num12 = 58;
									goto IL_130c;
								}
								goto IL_1762;
								IL_16c0:
								double num4;
								num4 = Math.Round((double)num8 / 4.0);
								物品攻击力 += 物品属性强 - 7 + (int)num4;
								物品攻击力MAX += 物品属性强 - 7 + (int)num4;
								物品攻击力New += 物品属性强 - 7 + (int)num4;
								物品攻击力MaxNew += 物品属性强 - 7 + (int)num4;
								num = 19;
								num12 = 19;
								goto IL_1762;
								IL_130c:
								物品属性_武功攻击力++;
								物品属性_武功攻击力New++;
								num = 101;
								num12 = 101;
								goto IL_1762;
								IL_1762:
								num6++;
								num = 121;
								num12 = 121;
								goto IL_10f6;
								IL_1398:
								if (物品属性强 <= 12)
								{
									num = 102;
									num12 = 102;
									goto IL_13ef;
								}
								num = 50;
								num12 = 50;
								goto IL_144b;
								IL_17a6:
								if (物品属性强 == 7)
								{
									num = 65;
									num12 = 65;
									goto IL_02e2;
								}
								num = 106;
								num12 = 106;
								goto IL_13c2;
							}
						}
					}
					goto IL_183b;
					IL_17e8:
					物品攻击力 += 2;
					物品攻击力MAX += 2;
					物品攻击力New += 2;
					物品攻击力MaxNew += 2;
					num = 124;
					num12 = 124;
					goto IL_182e;
					IL_182e:
					num9 = 8;
					num = 90;
					num12 = 90;
					goto IL_1868;
					IL_183b:
					num = 108;
					num12 = 108;
					goto IL_1845;
					IL_1845:
					if (Itme.FLD_LEVEL >= 130)
					{
						num = 95;
						num12 = 95;
						goto IL_188a;
					}
					goto IL_182e;
					IL_1868:
					if (FLD_FJ_觉醒 <= 0)
					{
						break;
					}
					num = 69;
					num12 = 69;
					goto IL_18b6;
					IL_188a:
					num = 96;
					num12 = 96;
					goto IL_1894;
					IL_1894:
					if (物品属性强 == 5)
					{
						num = 126;
						num12 = 126;
						goto IL_17e8;
					}
					goto IL_182e;
					IL_18b6:
					int num5;
					num5 = FLD_FJ_觉醒 * num9;
					物品攻击力 += num5;
					物品攻击力MAX += num5;
					物品攻击力New += num5;
					物品攻击力MaxNew += num5;
					num = 112;
					num12 = 112;
					break;
					continue;
					end_IL_190e:
					break;
				}
				num = 11;
				num12 = 11;
			}
			catch
			{
			}
		}

		private void 计算衣服属性(ItmeClass Itme)
		{
			try
			{
				int num;
				num = 0;
				switch (物品属性强)
				{
				case 1:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 3;
						物品防御力New += 3;
						break;
					}
					物品防御力 += 4;
					物品防御力New += 4;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 2;
						物品防御力New += 2;
					}
					break;
				case 2:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 9;
						物品防御力New += 9;
						break;
					}
					物品防御力 += 12;
					物品防御力New += 12;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 4;
						物品防御力New += 4;
					}
					break;
				case 3:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 18;
						物品防御力New += 18;
						break;
					}
					物品防御力 += 24;
					物品防御力New += 24;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 6;
						物品防御力New += 6;
					}
					break;
				case 4:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 30;
						物品防御力New += 30;
						break;
					}
					物品防御力 += 40;
					物品防御力New += 40;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 8;
						物品防御力New += 8;
					}
					break;
				case 5:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 45;
						物品防御力New += 45;
						break;
					}
					物品防御力 += 60;
					物品防御力New += 60;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 10;
						物品防御力New += 10;
					}
					break;
				case 6:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 63;
						物品防御力New += 63;
						物品属性_生命力增加 += (物品属性强 - 5) * 5;
						break;
					}
					物品防御力 += 84;
					物品防御力New += 84;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 14;
						物品防御力New += 14;
					}
					物品属性_降低伤害值 += (物品属性强 - 5) * 5;
					break;
				case 7:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 84;
						物品防御力New += 84;
						物品属性_生命力增加 += (物品属性强 - 5) * 5;
						break;
					}
					物品防御力 += 112;
					物品防御力New += 112;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 18;
						物品防御力New += 18;
					}
					物品属性_降低伤害值 += (物品属性强 - 5) * 5;
					break;
				case 8:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 108;
						物品防御力New += 108;
						物品属性_生命力增加 += (物品属性强 - 5) * 5;
						break;
					}
					物品防御力 += 144;
					物品防御力New += 144;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 22;
						物品防御力New += 22;
					}
					物品属性_降低伤害值 += (物品属性强 - 5) * 5;
					break;
				case 9:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 135;
						物品防御力New += 135;
						物品属性_生命力增加 += (物品属性强 - 5) * 5;
						break;
					}
					物品防御力 += 180;
					物品防御力New += 180;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 26;
						物品防御力New += 26;
					}
					物品属性_降低伤害值 += 5 + (物品属性强 - 5) * 5;
					break;
				case 10:
					if (Itme.FLD_LEVEL < 60)
					{
						物品防御力 += 165;
						物品防御力New += 165;
						物品属性_生命力增加 += 5 + (物品属性强 - 5) * 5;
						break;
					}
					物品防御力 += 230;
					物品防御力New += 230;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 31;
						物品防御力New += 31;
					}
					物品属性_降低伤害值 += 5 + (物品属性强 - 5) * 5;
					break;
				case 11:
					物品防御力 += 265;
					物品防御力New += 265;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 34;
						物品防御力New += 34;
					}
					物品属性_降低伤害值 += 10 + (物品属性强 - 5) * 5;
					break;
				case 12:
					物品防御力 += 315;
					物品防御力New += 315;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 36;
						物品防御力New += 36;
					}
					物品属性_降低伤害值 += 15 + (物品属性强 - 5) * 5;
					break;
				case 13:
					物品防御力 += 365;
					物品防御力New += 365;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 44;
						物品防御力New += 44;
					}
					物品属性_降低伤害值 += 20 + (物品属性强 - 5) * 5;
					物品属性_生命力增加 += 260;
					break;
				case 14:
					物品防御力 += 415;
					物品防御力New += 415;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 52;
						物品防御力New += 52;
					}
					物品属性_降低伤害值 += 25 + (物品属性强 - 5) * 5;
					物品属性_生命力增加 += 260;
					break;
				case 15:
					物品防御力 += 465;
					物品防御力New += 465;
					if (Itme.FLD_LEVEL >= 130)
					{
						物品防御力 += 60;
						物品防御力New += 60;
					}
					物品属性_降低伤害值 += 30 + (物品属性强 - 5) * 5;
					物品属性_生命力增加 += 260;
					break;
				}
				num = 5;
				if (FLD_FJ_觉醒 > 0)
				{
					int num2;
					num2 = FLD_FJ_觉醒 * num;
					物品防御力 += num2;
					物品防御力New += num2;
				}
			}
			catch
			{
			}
		}

		private void 得到强化(string ysqh, int 触发属性提升)
		{
			int num;
			num = 6;
			try
			{
				int num9;
				num9 = 0;
				num9 = 303;
				int num10;
				num10 = 0;
				int num11;
				num11 = 0;
				int num12;
				num12 = 0;
				ItmeClass value;
				value = null;
				int num13;
				num13 = 0;
				int num14;
				num14 = 0;
				int num15;
				num15 = 0;
				int num16;
				num16 = 0;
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
				int num8;
				num8 = 303;
				while (World.Itme.TryGetValue(Buffer.ToInt32(物品ID, 0), out value))
				{
					num9 = 166;
					num8 = 166;
					bool flag;
					flag = true;
					while (true)
					{
						IL_4258:
						num6 = ysqh.Length;
						num9 = 180;
						num8 = 180;
						bool flag2;
						flag2 = true;
						while (true)
						{
							switch (num6)
							{
							case 10:
								物品属性阶段类型 = int.Parse(ysqh.Substring(ysqh.Length - 4, 1));
								物品属性阶段数 = int.Parse(ysqh.Substring(ysqh.Length - 3, 1)) + 1;
								物品属性强类型 = int.Parse(ysqh.Substring(ysqh.Length - 8, 1));
								物品属性强 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
								num9 = 138;
								break;
							case 9:
								物品属性阶段类型 = 0;
								物品属性阶段数 = 0;
								物品属性强类型 = int.Parse(ysqh.Substring(ysqh.Length - 9, 1));
								物品属性强 = int.Parse(ysqh.Substring(ysqh.Length - 3, 3));
								num9 = 239;
								break;
							case 8:
								物品属性阶段类型 = 0;
								物品属性阶段数 = 0;
								物品属性强类型 = int.Parse(ysqh.Substring(ysqh.Length - 8, 1));
								物品属性强 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
								num10 = 物品属性强类型;
								num9 = 330;
								break;
							default:
								num9 = 278;
								break;
							}
							while (true)
							{
								switch (num9)
								{
								case 262:
									return;
								case 180:
									break;
								case 331:
									if (物品属性阶段数 <= 0)
									{
										goto end_IL_4266;
									}
									num9 = 298;
									num8 = 298;
									goto case 298;
								case 298:
									num13 = 物品属性阶段类型;
									num9 = 189;
									num8 = 189;
									goto case 189;
								case 189:
									switch (num13)
									{
									default:
										num9 = 9;
										break;
									case 1:
										物品属性_降低百分比防御 = (double)物品属性阶段数 * 0.005 * (double)num15;
										num9 = 311;
										break;
									case 2:
										物品属性_初始化愤怒概率百分比 = 物品属性阶段数 * num15;
										num9 = 61;
										break;
									case 3:
										物品属性_增加百分比命中 += (double)物品属性阶段数 * 0.01 * (double)num15;
										num9 = 263;
										break;
									case 4:
										物品属性_武功攻击力 += (int)((double)物品属性阶段数 * 0.5) * num15;
										物品属性_武功攻击力New += (int)((double)物品属性阶段数 * 0.5) * num15;
										num9 = 152;
										break;
									case 5:
										物品属性_追加伤害值 += 物品属性阶段数 * 3 * num15;
										num9 = 72;
										break;
									case 6:
										物品属性_追加中毒几率百分比 += (double)物品属性阶段数 * 0.01 * (double)num15;
										物品攻击力 += 物品属性阶段数 * 3 * num15;
										物品攻击力MAX += 物品属性阶段数 * 3 * num15;
										物品攻击力New += 物品属性阶段数 * 3 * num15;
										物品攻击力MaxNew += 物品属性阶段数 * 3 * num15;
										num9 = 92;
										break;
									}
									continue;
								case 58:
								case 79:
								case 109:
								case 271:
								case 292:
								case 317:
									num9 = 191;
									num8 = 191;
									goto case 191;
								case 191:
									switch (num12)
									{
									default:
										num9 = 326;
										break;
									case 0:
										物品防御力 += (int)Math.Ceiling((double)物品属性强 / 2.0) + 4;
										物品防御力New += (int)Math.Ceiling((double)物品属性强 / 2.0) + 4;
										物品攻击力 += (int)Math.Ceiling((double)物品属性强 / 2.0) + 4;
										物品攻击力New += (int)Math.Ceiling((double)物品属性强 / 2.0) + 4;
										num9 = 24;
										break;
									case 1:
										物品防御力 += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 1.1875) + 5;
										物品防御力New += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 1.1875) + 5;
										物品攻击力 += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 1.1875) + 5;
										物品攻击力New += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 1.1875) + 5;
										物品对怪防御力 *= 2;
										物品对怪攻击力 *= 2;
										num9 = 328;
										break;
									case 2:
										物品防御力 += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 1.5 + 5.5);
										物品防御力New += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 1.5 + 5.5);
										物品攻击力 += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 1.5 + 5.5);
										物品攻击力New += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 1.5 + 5.5);
										物品对怪防御力 *= 4;
										物品对怪攻击力 *= 4;
										num9 = 247;
										break;
									case 3:
										物品防御力 += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 2.0) + 8;
										物品防御力New += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 2.0) + 8;
										物品攻击力 += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 2.0) + 8;
										物品攻击力New += (int)(Math.Ceiling((double)物品属性强 / 2.0) * 2.0) + 8;
										物品对怪防御力 *= 8;
										物品对怪攻击力 *= 8;
										num9 = 158;
										break;
									}
									continue;
								case 309:
									if (物品属性强 != 1)
									{
										goto end_IL_4266;
									}
									num9 = 41;
									num8 = 41;
									goto case 41;
								case 41:
									num3 = 5;
									num4 = 10;
									num9 = 231;
									num8 = 231;
									goto case 231;
								case 231:
									switch (num12)
									{
									default:
										num9 = 197;
										break;
									case 1:
										num3 += 6;
										num4 += 20;
										num9 = 115;
										break;
									case 2:
										num3 += 7;
										num4 += 40;
										num9 = 220;
										break;
									case 3:
										num3 += 10;
										num4 += 80;
										num9 = 44;
										break;
									}
									continue;
								case 305:
									if (value.FLD_PID == 1000001170)
									{
										num9 = 238;
										num8 = 238;
										goto case 238;
									}
									num9 = 142;
									num8 = 142;
									goto case 142;
								case 238:
									物品对怪防御力 += (int)(Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 2 + 10;
									物品对怪攻击力 += (int)(Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 2 + 10;
									物品属性_生命力增加 = (int)Math.Floor((double)物品属性强 / 2.0) * 10 + 10;
									num9 = 271;
									num8 = 271;
									goto case 58;
								case 142:
									if (value.FLD_PID == 1000001171)
									{
										num9 = 52;
										num8 = 52;
										goto case 52;
									}
									num9 = 162;
									num8 = 162;
									goto case 162;
								case 52:
									物品对怪防御力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.785) + 9;
									物品对怪攻击力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.785) + 9;
									物品属性_生命力增加 = (int)Math.Floor((double)物品属性强 / 2.0) * 10 + 8;
									num9 = 58;
									num8 = 58;
									goto case 58;
								case 162:
									if (value.FLD_PID == 1000001172)
									{
										num9 = 73;
										num8 = 73;
										goto case 73;
									}
									num9 = 93;
									num8 = 93;
									goto case 93;
								case 73:
									物品对怪防御力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.089 + 5.5);
									物品对怪攻击力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.089 + 5.5);
									物品属性_生命力增加 = (int)Math.Floor((double)物品属性强 / 2.0) * 10 + 1;
									num9 = 79;
									num8 = 79;
									goto case 58;
								case 93:
									if (value.FLD_PID == 1000001173)
									{
										num9 = 249;
										num8 = 249;
										goto case 249;
									}
									num9 = 77;
									num8 = 77;
									goto case 77;
								case 249:
									物品对怪防御力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.196) + 6;
									物品对怪攻击力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.196) + 6;
									物品属性_生命力增加 = (int)Math.Floor((double)物品属性强 / 2.0) * 10 + 2;
									num9 = 317;
									num8 = 317;
									goto case 58;
								case 77:
									if (value.FLD_PID == 1000001174)
									{
										num9 = 201;
										num8 = 201;
										goto case 201;
									}
									num9 = 54;
									num8 = 54;
									goto case 54;
								case 201:
									物品对怪防御力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.785) + 9;
									物品对怪攻击力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.785) + 9;
									物品属性_生命力增加 = (int)Math.Floor((double)物品属性强 / 2.0) * 10;
									num9 = 292;
									num8 = 292;
									goto case 58;
								case 54:
									if (value.FLD_PID != 1000001175)
									{
										goto case 58;
									}
									num9 = 124;
									num8 = 124;
									goto case 124;
								case 124:
									物品对怪防御力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.0) + 5;
									物品对怪攻击力 += (int)((Math.Ceiling((double)物品属性强 / 2.0) - 1.0) * 1.0) + 5;
									物品属性_生命力增加 = (int)Math.Floor((double)物品属性强 / 2.0) * 10 + 6;
									num9 = 109;
									num8 = 109;
									goto case 58;
								case 304:
									if (物品属性强 >= 100)
									{
										num9 = 153;
										num8 = 153;
										goto case 153;
									}
									goto case 35;
								case 153:
									物品属性强 = 100;
									num9 = 35;
									num8 = 35;
									goto case 35;
								case 35:
									num9 = 160;
									num8 = 160;
									goto case 160;
								case 160:
									if (物品属性强 > 1)
									{
										num9 = 6;
										num8 = 6;
										goto case 6;
									}
									num9 = 309;
									num8 = 309;
									goto case 309;
								case 6:
									num9 = 305;
									num8 = 305;
									goto case 305;
								case 270:
									num15 = 2;
									num9 = 205;
									num8 = 205;
									goto case 205;
								case 205:
									num9 = 75;
									num8 = 75;
									goto case 75;
								case 75:
									if (物品属性阶段类型 == 0)
									{
										goto end_IL_4266;
									}
									num9 = 148;
									num8 = 148;
									goto case 148;
								case 148:
									num9 = 331;
									num8 = 331;
									goto case 331;
								case 268:
									switch (num11)
									{
									case 1:
										计算衣服属性(value);
										得到物品障力(value, 物品属性强);
										num9 = 327;
										num8 = 327;
										goto end_IL_4266;
									case 2:
									case 5:
										break;
									case 6:
										goto IL_3bbd;
									case 14:
										goto IL_3c04;
									default:
										goto IL_3c1f;
									case 7:
										goto IL_3c32;
									case 3:
									case 4:
									case 8:
									case 9:
									case 10:
									case 11:
									case 12:
									case 13:
										goto end_IL_4266;
									}
									num14 = 物品属性强;
									num9 = 287;
									num8 = 287;
									goto IL_402b;
								case 246:
									if (value.FLD_RESIDE2 != 1)
									{
										goto end_IL_4266;
									}
									num9 = 47;
									num8 = 47;
									goto case 47;
								case 47:
									计算衣服属性(value);
									得到物品障力(value, 物品属性强);
									num7 = 1;
									num9 = 8;
									num8 = 8;
									goto case 8;
								case 8:
									if (触发属性提升 == 1)
									{
										num9 = 83;
										num8 = 83;
										goto case 83;
									}
									goto case 183;
								case 83:
									num7 = 2;
									num9 = 183;
									num8 = 183;
									goto case 183;
								case 183:
									num9 = 29;
									num8 = 29;
									goto case 29;
								case 29:
									if (物品属性阶段类型 == 0)
									{
										goto end_IL_4266;
									}
									num9 = 156;
									num8 = 156;
									goto case 156;
								case 156:
									num9 = 11;
									num8 = 11;
									goto case 11;
								case 11:
									if (物品属性阶段数 <= 0)
									{
										goto end_IL_4266;
									}
									num9 = 215;
									num8 = 215;
									goto case 215;
								case 215:
									num5 = 物品属性阶段类型;
									num9 = 76;
									num8 = 76;
									goto case 76;
								case 76:
									switch (num5)
									{
									default:
										num9 = 136;
										break;
									case 1:
										物品属性_降低百分比攻击 = (double)物品属性阶段数 * 0.01 * (double)num7;
										num9 = 177;
										break;
									case 2:
										物品属性_愤怒值增加 = 物品属性阶段数 * num7;
										num9 = 99;
										break;
									case 3:
										物品属性_增加百分比回避 += (double)物品属性阶段数 * 0.01 * (double)num7;
										num9 = 223;
										break;
									case 4:
										物品属性_武功防御力增加 += 物品属性阶段数 * 8 * num7;
										物品属性_武功防御力增加New += 物品属性阶段数 * 4 * num7;
										num9 = 242;
										break;
									case 5:
										物品防御力 += 物品属性阶段数 * 3 * num7;
										物品防御力New += 物品属性阶段数 * 3 * num7;
										num9 = 178;
										break;
									case 6:
										物品属性_追加中毒几率百分比 += (double)物品属性阶段数 * 0.01 * (double)num7;
										num9 = 132;
										break;
									}
									continue;
								case 228:
									物品属性阶段数 += 物品属性强 - 5;
									num9 = 15;
									num8 = 15;
									goto case 15;
								case 15:
									num15 = 1;
									num9 = 145;
									num8 = 145;
									goto case 145;
								case 145:
									if (触发属性提升 == 2)
									{
										num9 = 270;
										num8 = 270;
										goto case 270;
									}
									goto case 205;
								case 211:
									if (物品属性阶段类型 != 0)
									{
										num9 = 228;
										num8 = 228;
										goto case 228;
									}
									goto case 15;
								case 196:
									num9 = 211;
									num8 = 211;
									goto case 211;
								case 169:
									if (物品属性强 <= 5)
									{
										goto case 15;
									}
									num9 = 196;
									num8 = 196;
									goto case 196;
								case 154:
									if (物品属性强类型 != 5)
									{
										goto end_IL_4266;
									}
									num9 = 65;
									num8 = 65;
									goto case 65;
								case 65:
									num9 = 304;
									num8 = 304;
									goto case 304;
								case 138:
									if (物品属性强类型 == 1)
									{
										num9 = 26;
										num8 = 26;
										goto case 26;
									}
									num9 = 5;
									num8 = 5;
									goto case 5;
								case 26:
									num9 = 13;
									num8 = 13;
									goto case 13;
								case 13:
									if (value.FLD_RESIDE2 != 4)
									{
										goto end_IL_4266;
									}
									num9 = 14;
									num8 = 14;
									goto case 14;
								case 14:
									计算武器属性(value);
									num9 = 169;
									num8 = 169;
									goto case 169;
								case 5:
									if (物品属性强类型 != 2)
									{
										goto end_IL_4266;
									}
									num9 = 42;
									num8 = 42;
									goto case 42;
								case 42:
									num9 = 246;
									num8 = 246;
									goto case 246;
								case 0:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 111;
										num8 = 111;
										goto case 111;
									}
									goto case 310;
								case 9:
									num9 = 236;
									num8 = 236;
									goto end_IL_4266;
								case 30:
									if (value.FLD_LEVEL < 60)
									{
										num9 = 82;
										num8 = 82;
										goto case 82;
									}
									物品防御力 += 38;
									物品防御力New += 38;
									num9 = 19;
									num8 = 19;
									goto case 19;
								case 19:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 125;
										num8 = 125;
										goto case 125;
									}
									goto case 122;
								case 39:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 106;
										num8 = 106;
										goto case 106;
									}
									goto case 274;
								case 50:
									if (FLD_RESIDE2 != 8)
									{
										goto end_IL_4266;
									}
									num9 = 60;
									num8 = 60;
									goto case 60;
								case 60:
									num9 = 175;
									num8 = 175;
									goto case 175;
								case 82:
									物品防御力 += 31;
									物品防御力New += 31;
									物品属性_生命力增加 += (物品属性强 - 5) * 5;
									num9 = 301;
									num8 = 301;
									goto case 3;
								case 97:
									num9 = 312;
									num8 = 312;
									goto case 3;
								case 106:
									物品防御力 += 72;
									物品防御力New += 72;
									num9 = 274;
									num8 = 274;
									goto case 274;
								case 107:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 195;
										num8 = 195;
										goto case 195;
									}
									goto case 280;
								case 111:
									物品防御力 += 29;
									物品防御力New += 29;
									num9 = 310;
									num8 = 310;
									goto case 310;
								case 125:
									物品防御力 += 8;
									物品防御力New += 8;
									num9 = 122;
									num8 = 122;
									goto case 122;
								case 122:
									物品属性_降低伤害值 += (物品属性强 - 5) * 5;
									num9 = 127;
									num8 = 127;
									goto case 3;
								case 130:
									if (value.FLD_LEVEL < 60)
									{
										num9 = 81;
										num8 = 81;
										goto case 81;
									}
									物品防御力 += 29;
									物品防御力New += 29;
									num9 = 67;
									num8 = 67;
									goto case 67;
								case 81:
									物品防御力 += 27;
									物品防御力New += 27;
									物品属性_生命力增加 += (物品属性强 - 5) * 5;
									num9 = 62;
									num8 = 62;
									goto case 3;
								case 67:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 336;
										num8 = 336;
										goto case 336;
									}
									goto case 23;
								case 136:
									num9 = 100;
									num8 = 100;
									goto end_IL_4266;
								case 141:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 48;
										num8 = 48;
										goto case 48;
									}
									goto case 53;
								case 48:
									物品防御力 += 58;
									物品防御力New += 58;
									num9 = 53;
									num8 = 53;
									goto case 53;
								case 53:
									物品属性_降低伤害值 += 20 + (物品属性强 - 5) * 5;
									num9 = 243;
									num8 = 243;
									goto case 3;
								case 144:
									if (value.FLD_LEVEL >= 65)
									{
										num9 = 126;
										num8 = 126;
										goto case 126;
									}
									物品属性_生命力增加 += 155;
									num9 = 157;
									num8 = 157;
									goto case 7;
								case 126:
									物品属性_生命力增加 += 140;
									num9 = 118;
									num8 = 118;
									goto case 7;
								case 149:
									if (value.FLD_LEVEL >= 65)
									{
										num9 = 260;
										num8 = 260;
										goto case 260;
									}
									物品属性_生命力增加 += 90;
									num9 = 295;
									num8 = 295;
									goto case 7;
								case 159:
									num9 = 221;
									num8 = 221;
									goto end_IL_4266;
								case 171:
									if (value.FLD_LEVEL < 60)
									{
										num9 = 227;
										num8 = 227;
										goto case 227;
									}
									物品防御力 += 19;
									物品防御力New += 19;
									物品属性_降低伤害值 += (物品属性强 - 5) * 5;
									num9 = 182;
									num8 = 182;
									goto case 3;
								case 175:
									if (value.FLD_LEVEL >= 140)
									{
										num9 = 174;
										num8 = 174;
										goto case 174;
									}
									num9 = 315;
									num8 = 315;
									goto case 315;
								case 174:
									物品属性_生命力增加 += 物品属性强 * 80;
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(140, 物品属性强);
									num9 = 55;
									num8 = 55;
									goto end_IL_4266;
								case 195:
									物品防御力 += 20;
									物品防御力New += 20;
									num9 = 280;
									num8 = 280;
									goto case 280;
								case 197:
									num9 = 112;
									num8 = 112;
									goto case 44;
								case 206:
									if (FLD_RESIDE2 == 10)
									{
										num9 = 308;
										num8 = 308;
										goto case 308;
									}
									计算武器属性(value);
									num9 = 71;
									num8 = 71;
									goto end_IL_4266;
								case 208:
									if (value.FLD_LEVEL < 60)
									{
										num9 = 21;
										num8 = 21;
										goto case 21;
									}
									物品防御力 += 53;
									物品防御力New += 53;
									num9 = 103;
									num8 = 103;
									goto case 103;
								case 21:
									物品防御力 += 37;
									物品防御力New += 37;
									物品属性_生命力增加 += 5 + (物品属性强 - 5) * 5;
									num9 = 229;
									num8 = 229;
									goto case 3;
								case 103:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 68;
										num8 = 68;
										goto case 68;
									}
									goto case 244;
								case 68:
									物品防御力 += 11;
									物品防御力New += 11;
									num9 = 244;
									num8 = 244;
									goto case 244;
								case 209:
									if (物品属性强 >= 100)
									{
										num9 = 300;
										num8 = 300;
										goto case 300;
									}
									goto case 139;
								case 210:
									num9 = 38;
									num8 = 38;
									goto end_IL_4266;
								case 44:
								case 112:
								case 115:
								case 220:
									物品防御力 += num3;
									物品防御力New += num3;
									物品攻击力 += num3;
									物品攻击力New += num3;
									物品对怪防御力 += num4;
									物品对怪攻击力 += num4;
									num9 = 333;
									num8 = 333;
									goto end_IL_4266;
								case 227:
									物品防御力 += 18;
									物品防御力New += 18;
									物品属性_生命力增加 += (物品属性强 - 5) * 5;
									num9 = 64;
									num8 = 64;
									goto case 3;
								case 239:
									if (物品属性强类型 != 4)
									{
										goto end_IL_4266;
									}
									num9 = 266;
									num8 = 266;
									goto case 266;
								case 244:
									物品属性_降低伤害值 += 5 + (物品属性强 - 5) * 5;
									num9 = 18;
									num8 = 18;
									goto case 3;
								case 253:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 217;
										num8 = 217;
										goto case 217;
									}
									goto case 90;
								case 217:
									物品防御力 += 86;
									物品防御力New += 86;
									num9 = 90;
									num8 = 90;
									goto case 90;
								case 90:
									物品属性_降低伤害值 += 30 + (物品属性强 - 5) * 5;
									num9 = 37;
									num8 = 37;
									goto case 3;
								case 260:
									物品属性_生命力增加 += 80;
									num9 = 94;
									num8 = 94;
									goto case 7;
								case 264:
									if (value.FLD_LEVEL < 60)
									{
										num9 = 84;
										num8 = 84;
										goto case 84;
									}
									物品防御力 += 23;
									物品防御力New += 23;
									num9 = 192;
									num8 = 192;
									goto case 192;
								case 84:
									物品防御力 += 21;
									物品防御力New += 21;
									物品属性_生命力增加 += (物品属性强 - 5) * 5;
									num9 = 259;
									num8 = 259;
									goto case 3;
								case 192:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 161;
										num8 = 161;
										goto case 161;
									}
									goto case 319;
								case 161:
									物品防御力 += 2;
									物品防御力New += 2;
									num9 = 319;
									num8 = 319;
									goto case 319;
								case 266:
									num9 = 184;
									num8 = 184;
									goto case 184;
								case 184:
									if (物品属性强 >= 100)
									{
										num9 = 181;
										num8 = 181;
										goto case 181;
									}
									goto case 248;
								case 181:
									物品属性强 = 100;
									num9 = 248;
									num8 = 248;
									goto case 248;
								case 248:
									num9 = 337;
									num8 = 337;
									goto case 337;
								case 267:
									num9 = 56;
									num8 = 56;
									goto case 7;
								case 45:
									if (value.FLD_LEVEL >= 140)
									{
										num9 = 40;
										num8 = 40;
										goto case 40;
									}
									num9 = 165;
									num8 = 165;
									goto case 165;
								case 40:
									num9 = 314;
									num8 = 314;
									goto case 314;
								case 165:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 87;
										num8 = 87;
										goto case 87;
									}
									num9 = 251;
									num8 = 251;
									goto case 251;
								case 87:
									num9 = 66;
									num8 = 66;
									goto case 66;
								case 66:
									if (物品属性强 < 4)
									{
										num9 = 202;
										num8 = 202;
										goto case 202;
									}
									物品防御力 += 21 + (物品属性强 - 3) * 13;
									物品防御力New += 21 + (物品属性强 - 3) * 13;
									num9 = 98;
									num8 = 98;
									goto case 98;
								case 202:
									物品防御力 += 物品属性强 * 7;
									物品防御力New += 物品属性强 * 7;
									num9 = 277;
									num8 = 277;
									goto case 98;
								case 251:
									if (value.FLD_LEVEL >= 120)
									{
										num9 = 135;
										num8 = 135;
										goto case 135;
									}
									num9 = 176;
									num8 = 176;
									goto case 176;
								case 135:
									num9 = 273;
									num8 = 273;
									goto case 273;
								case 176:
									if (value.FLD_LEVEL >= 115)
									{
										num9 = 110;
										num8 = 110;
										goto case 110;
									}
									num9 = 119;
									num8 = 119;
									goto case 119;
								case 110:
									num9 = 104;
									num8 = 104;
									goto case 104;
								case 104:
									if (物品属性强 < 4)
									{
										num9 = 297;
										num8 = 297;
										goto case 297;
									}
									物品防御力 += 15 + (物品属性强 - 3) * 9;
									物品防御力New += 15 + (物品属性强 - 3) * 9;
									num9 = 140;
									num8 = 140;
									goto case 140;
								case 119:
									if (value.FLD_LEVEL >= 100)
									{
										num9 = 234;
										num8 = 234;
										goto case 234;
									}
									num9 = 288;
									num8 = 288;
									goto case 288;
								case 234:
									num9 = 272;
									num8 = 272;
									goto case 272;
								case 272:
									if (物品属性强 < 5)
									{
										num9 = 10;
										num8 = 10;
										goto case 10;
									}
									物品防御力 += 11 + (物品属性强 - 4) * 7;
									物品防御力New += 11 + (物品属性强 - 4) * 7;
									num9 = 187;
									num8 = 187;
									goto case 187;
								case 10:
									物品防御力 += 物品属性强 * 4;
									物品防御力New += 物品属性强 * 4;
									num9 = 334;
									num8 = 334;
									goto case 187;
								case 273:
									if (物品属性强 < 4)
									{
										num9 = 296;
										num8 = 296;
										goto case 296;
									}
									物品防御力 += 19 + (物品属性强 - 3) * 11;
									物品防御力New += 19 + (物品属性强 - 3) * 11;
									num9 = 320;
									num8 = 320;
									goto case 199;
								case 274:
									物品属性_降低伤害值 += 25 + (物品属性强 - 5) * 5;
									num9 = 74;
									num8 = 74;
									goto case 3;
								case 98:
								case 277:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(130, 物品属性强);
									num9 = 63;
									num8 = 63;
									goto end_IL_4266;
								case 278:
									num9 = 252;
									num8 = 252;
									goto end_IL_4266;
								case 280:
									物品属性_降低伤害值 += 10 + (物品属性强 - 5) * 5;
									num9 = 27;
									num8 = 27;
									goto case 3;
								case 288:
									if (value.FLD_LEVEL >= 80)
									{
										num9 = 258;
										num8 = 258;
										goto case 258;
									}
									num9 = 4;
									num8 = 4;
									goto case 4;
								case 258:
									num9 = 291;
									num8 = 291;
									goto case 291;
								case 4:
									if (value.FLD_LEVEL < 60)
									{
										goto end_IL_4266;
									}
									num9 = 36;
									num8 = 36;
									goto case 36;
								case 36:
									num9 = 190;
									num8 = 190;
									goto case 190;
								case 190:
									if (物品属性强 < 4)
									{
										num9 = 294;
										num8 = 294;
										goto case 294;
									}
									物品防御力 += 6 + (物品属性强 - 3) * 3;
									物品防御力New += 6 + (物品属性强 - 3) * 3;
									num9 = 185;
									num8 = 185;
									goto case 185;
								case 291:
									if (物品属性强 < 4)
									{
										num9 = 225;
										num8 = 225;
										goto case 225;
									}
									物品防御力 += 9 + (物品属性强 - 3) * 5;
									物品防御力New += 9 + (物品属性强 - 3) * 5;
									num9 = 78;
									num8 = 78;
									goto case 78;
								case 225:
									物品防御力 += 物品属性强 * 3;
									物品防御力New += 物品属性强 * 3;
									num9 = 80;
									num8 = 80;
									goto case 78;
								case 78:
								case 80:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(80, 物品属性强);
									num9 = 28;
									num8 = 28;
									goto end_IL_4266;
								case 294:
									物品防御力 += 物品属性强 * 2;
									物品防御力New += 物品属性强 * 2;
									num9 = 302;
									num8 = 302;
									goto case 185;
								case 296:
									物品防御力 += 物品属性强 * 6;
									物品防御力New += 物品属性强 * 6;
									num9 = 199;
									num8 = 199;
									goto case 199;
								case 297:
									物品防御力 += 物品属性强 * 5;
									物品防御力New += 物品属性强 * 6;
									num9 = 275;
									num8 = 275;
									goto case 140;
								case 140:
								case 275:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(115, 物品属性强);
									num9 = 276;
									num8 = 276;
									goto end_IL_4266;
								case 300:
									物品属性强 = 100;
									num9 = 139;
									num8 = 139;
									goto case 139;
								case 139:
									num9 = 216;
									num8 = 216;
									goto case 216;
								case 216:
									if (物品属性强 > 1)
									{
										num9 = 101;
										num8 = 101;
										goto case 101;
									}
									物品防御力 += 5;
									物品防御力New += 5;
									num9 = 254;
									num8 = 254;
									goto end_IL_4266;
								case 101:
									num9 = 1;
									num8 = 1;
									goto case 1;
								case 1:
									if ((物品属性强 & 1) == 1)
									{
										num9 = 245;
										num8 = 245;
										goto case 245;
									}
									物品防御力 += 物品属性强 / 2 + 5;
									物品防御力New += 物品属性强 / 2 + 5;
									物品攻击力 += 物品属性强 / 2 + 5;
									物品攻击力MAX += 物品属性强 / 2 + 5;
									物品攻击力New += 物品属性强 / 2 + 5;
									物品攻击力MaxNew += 物品属性强 / 2 + 5;
									物品属性_生命力增加 += 物品属性强 / 2 * 10;
									物品属性_获得金钱增加 += 物品属性强 * 2;
									num9 = 32;
									num8 = 32;
									goto end_IL_4266;
								case 245:
									物品防御力 += (物品属性强 - 1) / 2 + 5;
									物品防御力New += (物品属性强 - 1) / 2 + 5;
									物品攻击力 += (物品属性强 - 1) / 2 + 5;
									物品攻击力MAX += (物品属性强 - 1) / 2 + 5;
									物品攻击力New += (物品属性强 - 1) / 2 + 5;
									物品攻击力MaxNew += (物品属性强 - 1) / 2 + 5;
									物品属性_生命力增加 += (物品属性强 - 1) / 2 * 10;
									物品属性_获得金钱增加 += (物品属性强 - 1) * 2;
									num9 = 134;
									num8 = 134;
									goto end_IL_4266;
								case 185:
								case 302:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(60, 物品属性强);
									num9 = 289;
									num8 = 289;
									goto end_IL_4266;
								case 308:
									num9 = 241;
									num8 = 241;
									goto case 241;
								case 241:
									if (value.FLD_LEVEL >= 140)
									{
										num9 = 284;
										num8 = 284;
										goto case 284;
									}
									num9 = 164;
									num8 = 164;
									goto case 164;
								case 284:
									num9 = 322;
									num8 = 322;
									goto case 322;
								case 164:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 283;
										num8 = 283;
										goto case 283;
									}
									num9 = 96;
									num8 = 96;
									goto case 96;
								case 283:
									num9 = 146;
									num8 = 146;
									goto case 146;
								case 146:
									if (物品属性强 < 4)
									{
										num9 = 25;
										num8 = 25;
										goto case 25;
									}
									物品攻击力 += 21 + (物品属性强 - 3) * 13;
									物品攻击力MAX += 21 + (物品属性强 - 3) * 13;
									物品攻击力New += 21 + (物品属性强 - 3) * 13;
									物品攻击力MaxNew += 21 + (物品属性强 - 3) * 13;
									num9 = 335;
									num8 = 335;
									goto case 102;
								case 25:
									物品攻击力 += 物品属性强 * 7;
									物品攻击力MAX += 物品属性强 * 7;
									物品攻击力New += 物品属性强 * 7;
									物品攻击力MaxNew += 物品属性强 * 7;
									num9 = 102;
									num8 = 102;
									goto case 102;
								case 96:
									if (value.FLD_LEVEL >= 120)
									{
										num9 = 285;
										num8 = 285;
										goto case 285;
									}
									num9 = 105;
									num8 = 105;
									goto case 105;
								case 285:
									num9 = 186;
									num8 = 186;
									goto case 186;
								case 186:
									if (物品属性强 < 4)
									{
										num9 = 43;
										num8 = 43;
										goto case 43;
									}
									物品攻击力 += 19 + (物品属性强 - 3) * 11;
									物品攻击力MAX += 19 + (物品属性强 - 3) * 11;
									物品攻击力New += 19 + (物品属性强 - 3) * 11;
									物品攻击力MaxNew += 19 + (物品属性强 - 3) * 11;
									num9 = 332;
									num8 = 332;
									goto case 193;
								case 43:
									物品攻击力 += 物品属性强 * 6;
									物品攻击力MAX += 物品属性强 * 6;
									物品攻击力New += 物品属性强 * 6;
									物品攻击力MaxNew += 物品属性强 * 6;
									num9 = 193;
									num8 = 193;
									goto case 193;
								case 105:
									if (value.FLD_LEVEL >= 115)
									{
										num9 = 163;
										num8 = 163;
										goto case 163;
									}
									num9 = 51;
									num8 = 51;
									goto case 51;
								case 163:
									num9 = 207;
									num8 = 207;
									goto case 207;
								case 207:
									if (物品属性强 < 4)
									{
										num9 = 173;
										num8 = 173;
										goto case 173;
									}
									物品攻击力 += 15 + (物品属性强 - 3) * 9;
									物品攻击力MAX += 15 + (物品属性强 - 3) * 9;
									物品攻击力New += 15 + (物品属性强 - 3) * 9;
									物品攻击力MaxNew += 15 + (物品属性强 - 3) * 9;
									num9 = 255;
									num8 = 255;
									goto case 255;
								case 173:
									物品攻击力 += 物品属性强 * 5;
									物品攻击力MAX += 物品属性强 * 5;
									物品攻击力New += 物品属性强 * 5;
									物品攻击力MaxNew += 物品属性强 * 5;
									num9 = 257;
									num8 = 257;
									goto case 255;
								case 255:
								case 257:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(115, 物品属性强);
									num9 = 179;
									num8 = 179;
									goto end_IL_4266;
								case 51:
									if (value.FLD_LEVEL >= 100)
									{
										num9 = 69;
										num8 = 69;
										goto case 69;
									}
									num9 = 17;
									num8 = 17;
									goto case 17;
								case 69:
									num9 = 237;
									num8 = 237;
									goto case 237;
								case 237:
									if (物品属性强 < 4)
									{
										num9 = 155;
										num8 = 155;
										goto case 155;
									}
									物品攻击力 += 11 + (物品属性强 - 3) * 7;
									物品攻击力MAX += 11 + (物品属性强 - 3) * 7;
									物品攻击力New += 11 + (物品属性强 - 3) * 7;
									物品攻击力MaxNew += 11 + (物品属性强 - 3) * 7;
									num9 = 168;
									num8 = 168;
									goto case 70;
								case 155:
									物品攻击力 += 物品属性强 * 4;
									物品攻击力MAX += 物品属性强 * 4;
									物品攻击力New += 物品属性强 * 4;
									物品攻击力MaxNew += 物品属性强 * 4;
									num9 = 70;
									num8 = 70;
									goto case 70;
								case 70:
								case 168:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(100, 物品属性强);
									num9 = 203;
									num8 = 203;
									goto end_IL_4266;
								case 17:
									if (value.FLD_LEVEL >= 80)
									{
										num9 = 269;
										num8 = 269;
										goto case 269;
									}
									num9 = 12;
									num8 = 12;
									goto case 12;
								case 269:
									num9 = 200;
									num8 = 200;
									goto case 200;
								case 200:
									if (物品属性强 < 4)
									{
										num9 = 95;
										num8 = 95;
										goto case 95;
									}
									物品攻击力 += 9 + (物品属性强 - 3) * 5;
									物品攻击力MAX += 9 + (物品属性强 - 3) * 5;
									物品攻击力New += 9 + (物品属性强 - 3) * 5;
									物品攻击力MaxNew += 9 + (物品属性强 - 3) * 5;
									num9 = 108;
									num8 = 108;
									goto case 108;
								case 95:
									物品攻击力 += 物品属性强 * 3;
									物品攻击力MAX += 物品属性强 * 3;
									物品攻击力New += 物品属性强 * 3;
									物品攻击力MaxNew += 物品属性强 * 3;
									num9 = 213;
									num8 = 213;
									goto case 108;
								case 108:
								case 213:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(80, 物品属性强);
									num9 = 188;
									num8 = 188;
									goto end_IL_4266;
								case 12:
									if (value.FLD_LEVEL < 60)
									{
										goto end_IL_4266;
									}
									num9 = 114;
									num8 = 114;
									goto case 114;
								case 114:
									num9 = 172;
									num8 = 172;
									goto case 172;
								case 172:
									if (物品属性强 < 4)
									{
										num9 = 222;
										num8 = 222;
										goto case 222;
									}
									物品攻击力 += 6 + (物品属性强 - 3) * 3;
									物品攻击力MAX += 6 + (物品属性强 - 3) * 3;
									物品攻击力New += 6 + (物品属性强 - 3) * 3;
									物品攻击力MaxNew += 6 + (物品属性强 - 3) * 3;
									num9 = 233;
									num8 = 233;
									goto case 2;
								case 222:
									物品攻击力 += 物品属性强 * 2;
									物品攻击力MAX += 物品属性强 * 2;
									物品攻击力New += 物品属性强 * 2;
									物品攻击力MaxNew += 物品属性强 * 2;
									num9 = 2;
									num8 = 2;
									goto case 2;
								case 2:
								case 233:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(60, 物品属性强);
									num9 = 318;
									num8 = 318;
									goto end_IL_4266;
								case 310:
									物品属性_降低伤害值 += 15 + (物品属性强 - 5) * 5;
									num9 = 57;
									num8 = 57;
									goto case 3;
								case 314:
									if (物品属性强 < 4)
									{
										num9 = 329;
										num8 = 329;
										goto case 329;
									}
									物品防御力 += 27 + (物品属性强 - 3) * 16;
									物品防御力New += 27 + (物品属性强 - 3) * 16;
									num9 = 89;
									num8 = 89;
									goto case 89;
								case 315:
									if (value.FLD_LEVEL >= 130)
									{
										num9 = 325;
										num8 = 325;
										goto case 325;
									}
									num9 = 299;
									num8 = 299;
									goto case 299;
								case 299:
									if (value.FLD_LEVEL >= 120)
									{
										num9 = 59;
										num8 = 59;
										goto case 59;
									}
									num9 = 117;
									num8 = 117;
									goto case 117;
								case 59:
									物品属性_生命力增加 += 物品属性强 * 60;
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(120, 物品属性强);
									num9 = 147;
									num8 = 147;
									goto end_IL_4266;
								case 117:
									if (value.FLD_LEVEL >= 115)
									{
										num9 = 240;
										num8 = 240;
										goto case 240;
									}
									num9 = 226;
									num8 = 226;
									goto case 226;
								case 240:
									物品属性_生命力增加 += 物品属性强 * 50;
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(115, 物品属性强);
									num9 = 113;
									num8 = 113;
									goto end_IL_4266;
								case 226:
									if (value.FLD_LEVEL >= 100)
									{
										num9 = 33;
										num8 = 33;
										goto case 33;
									}
									num9 = 306;
									num8 = 306;
									goto case 306;
								case 33:
									物品属性_生命力增加 += 物品属性强 * 40;
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(100, 物品属性强);
									num9 = 91;
									num8 = 91;
									goto end_IL_4266;
								case 306:
									if (value.FLD_LEVEL >= 80)
									{
										num9 = 224;
										num8 = 224;
										goto case 224;
									}
									num9 = 129;
									num8 = 129;
									goto case 129;
								case 224:
									物品属性_生命力增加 += 物品属性强 * 15;
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(80, 物品属性强);
									num9 = 49;
									num8 = 49;
									goto end_IL_4266;
								case 129:
									if (value.FLD_LEVEL < 60)
									{
										goto end_IL_4266;
									}
									num9 = 34;
									num8 = 34;
									goto case 34;
								case 34:
									物品属性_生命力增加 += 物品属性强 * 5;
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(60, 物品属性强);
									num9 = 218;
									num8 = 218;
									goto end_IL_4266;
								case 316:
									if (value.FLD_LEVEL >= 65)
									{
										num9 = 293;
										num8 = 293;
										goto case 293;
									}
									物品属性_生命力增加 += 220;
									num9 = 194;
									num8 = 194;
									goto case 7;
								case 293:
									物品属性_生命力增加 += 200;
									num9 = 85;
									num8 = 85;
									goto case 7;
								case 319:
									物品属性_降低伤害值 += (物品属性强 - 5) * 5;
									num9 = 88;
									num8 = 88;
									goto case 3;
								case 199:
								case 320:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(120, 物品属性强);
									num9 = 230;
									num8 = 230;
									goto end_IL_4266;
								case 322:
									if (物品属性强 < 4)
									{
										num9 = 167;
										num8 = 167;
										goto case 167;
									}
									物品攻击力 += 27 + (物品属性强 - 3) * 16;
									物品攻击力MAX += 27 + (物品属性强 - 3) * 16;
									物品攻击力New += 27 + (物品属性强 - 3) * 16;
									物品攻击力MaxNew += 27 + (物品属性强 - 3) * 16;
									num9 = 204;
									num8 = 204;
									goto case 204;
								case 167:
									物品攻击力 += 物品属性强 * 9;
									物品攻击力MAX += 物品属性强 * 9;
									物品攻击力New += 物品属性强 * 9;
									物品攻击力MaxNew += 物品属性强 * 9;
									num9 = 232;
									num8 = 232;
									goto case 204;
								case 204:
								case 232:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(140, 物品属性强);
									num9 = 307;
									num8 = 307;
									goto end_IL_4266;
								case 324:
									if (value.FLD_LEVEL >= 65)
									{
										num9 = 214;
										num8 = 214;
										goto case 214;
									}
									物品属性_生命力增加 += 45;
									num9 = 133;
									num8 = 133;
									goto case 7;
								case 214:
									物品属性_生命力增加 += 40;
									num9 = 279;
									num8 = 279;
									goto case 7;
								case 7:
								case 56:
								case 85:
								case 94:
								case 118:
								case 131:
								case 133:
								case 143:
								case 151:
								case 157:
								case 194:
								case 256:
								case 279:
								case 281:
								case 295:
									得到物品障力(value, 物品属性强);
									num9 = 20;
									num8 = 20;
									goto end_IL_4266;
								case 325:
									物品属性_生命力增加 += 物品属性强 * 70;
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(130, 物品属性强);
									num9 = 261;
									num8 = 261;
									goto end_IL_4266;
								case 326:
									num9 = 219;
									num8 = 219;
									goto end_IL_4266;
								case 329:
									物品防御力 += 物品属性强 * 9;
									物品防御力New += 物品属性强 * 9;
									num9 = 282;
									num8 = 282;
									goto case 89;
								case 89:
								case 282:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(140, 物品属性强);
									num9 = 137;
									num8 = 137;
									goto end_IL_4266;
								case 193:
								case 332:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(120, 物品属性强);
									num9 = 46;
									num8 = 46;
									goto end_IL_4266;
								case 187:
								case 334:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(100, 物品属性强);
									num9 = 31;
									num8 = 31;
									goto end_IL_4266;
								case 102:
								case 335:
									物品属性_障力恢复量增加 += 得到首饰强化增加障力恢复量(130, 物品属性强);
									num9 = 321;
									num8 = 321;
									goto end_IL_4266;
								case 336:
									物品防御力 += 5;
									物品防御力New += 5;
									num9 = 23;
									num8 = 23;
									goto case 23;
								case 23:
									物品属性_降低伤害值 += (物品属性强 - 5) * 5;
									num9 = 120;
									num8 = 120;
									goto case 3;
								case 3:
								case 18:
								case 27:
								case 37:
								case 57:
								case 62:
								case 64:
								case 74:
								case 88:
								case 120:
								case 123:
								case 127:
								case 128:
								case 182:
								case 198:
								case 229:
								case 235:
								case 243:
								case 259:
								case 301:
								case 312:
									得到物品障力(value, 物品属性强);
									num9 = 323;
									num8 = 323;
									goto end_IL_4266;
								case 337:
									if (物品属性强 > 1)
									{
										num9 = 290;
										num8 = 290;
										goto case 290;
									}
									物品防御力 += 5;
									物品防御力New += 5;
									num9 = 150;
									num8 = 150;
									goto end_IL_4266;
								case 290:
									num9 = 313;
									num8 = 313;
									goto case 313;
								case 313:
									if ((物品属性强 & 1) == 1)
									{
										num9 = 286;
										num8 = 286;
										goto case 286;
									}
									物品防御力 += 物品属性强 / 2 + 5;
									物品防御力New += 物品属性强 / 2 + 5;
									物品攻击力 += 物品属性强 / 2 + 5;
									物品攻击力MAX += 物品属性强 / 2 + 5;
									物品攻击力New += 物品属性强 / 2 + 5;
									物品攻击力MaxNew += 物品属性强 / 2 + 5;
									物品属性_生命力增加 += 物品属性强 / 2 * 10;
									物品属性_获得金钱增加 += 物品属性强 * 2;
									num9 = 86;
									num8 = 86;
									goto end_IL_4266;
								case 286:
									物品防御力 += (物品属性强 - 1) / 2 + 5;
									物品防御力New += (物品属性强 - 1) / 2 + 5;
									物品攻击力 += (物品属性强 - 1) / 2 + 5;
									物品攻击力MAX += (物品属性强 - 1) / 2 + 5;
									物品攻击力New += (物品属性强 - 1) / 2 + 5;
									物品攻击力MaxNew += (物品属性强 - 1) / 2 + 5;
									物品属性_生命力增加 += (物品属性强 - 1) / 2 * 10;
									物品属性_获得金钱增加 += (物品属性强 - 1) * 2;
									num9 = 16;
									num8 = 16;
									goto end_IL_4266;
								case 330:
									goto IL_3c44;
								case 170:
									goto IL_3cac;
								case 250:
									goto IL_3f11;
								case 212:
									goto IL_4018;
								case 287:
									goto IL_402b;
								case 166:
									goto IL_4258;
								default:
									goto IL_4266;
								case 16:
								case 20:
								case 22:
								case 24:
								case 28:
								case 31:
								case 32:
								case 38:
								case 46:
								case 49:
								case 55:
								case 61:
								case 63:
								case 71:
								case 72:
								case 86:
								case 91:
								case 92:
								case 99:
								case 100:
								case 113:
								case 116:
								case 121:
								case 132:
								case 134:
								case 137:
								case 147:
								case 150:
								case 152:
								case 158:
								case 177:
								case 178:
								case 179:
								case 188:
								case 203:
								case 218:
								case 219:
								case 221:
								case 223:
								case 230:
								case 236:
								case 242:
								case 247:
								case 252:
								case 254:
								case 261:
								case 263:
								case 265:
								case 276:
								case 289:
								case 307:
								case 311:
								case 318:
								case 321:
								case 323:
								case 327:
								case 328:
								case 333:
									goto end_IL_4266;
									IL_3c1f:
									num9 = 212;
									num8 = 212;
									goto IL_4018;
									IL_3c04:
									num2 = 物品属性强;
									num9 = 250;
									num8 = 250;
									goto IL_3f11;
									IL_3bbd:
									物品防御力 += 物品属性强 * 3;
									物品防御力New += 物品属性强 * 3;
									num16 = 物品属性强;
									num9 = 170;
									num8 = 170;
									goto IL_3cac;
									IL_3c32:
									num9 = 45;
									num8 = 45;
									goto case 45;
								}
								break;
								IL_3c44:
								switch (num10)
								{
								default:
									num9 = 159;
									break;
								case 1:
									num9 = 206;
									break;
								case 2:
									num11 = FLD_RESIDE2;
									num9 = 268;
									break;
								case 3:
									num9 = 50;
									break;
								case 4:
									num9 = 209;
									break;
								case 5:
									num12 = FLD_MAGIC2;
									num9 = 154;
									break;
								}
								continue;
								IL_4018:
								num9 = 265;
								num8 = 265;
								goto end_IL_4266;
								IL_3f11:
								switch (num2)
								{
								default:
									num9 = 210;
									break;
								case 1:
								case 2:
								case 3:
								case 4:
								case 5:
									物品防御力 += 物品属性强 * 3;
									物品防御力New += 物品属性强 * 3;
									num9 = 121;
									break;
								case 6:
								case 7:
								case 8:
								case 9:
									物品防御力 += 15 + (物品属性强 - 5) * 4;
									物品防御力New += 15 + (物品属性强 - 5) * 4;
									物品属性_生命力增加 += 物品属性强 - 25;
									num9 = 22;
									break;
								case 10:
									物品防御力 += 37;
									物品防御力New += 37;
									物品属性_生命力增加 += 30;
									num9 = 116;
									break;
								}
								continue;
								IL_3cac:
								switch (num16)
								{
								default:
									num9 = 267;
									break;
								case 6:
									物品防御力 += 2;
									物品防御力New += 2;
									num9 = 324;
									break;
								case 7:
									物品防御力 += 4;
									物品防御力New += 4;
									num9 = 149;
									break;
								case 8:
									物品防御力 += 10;
									物品防御力New += 10;
									num9 = 144;
									break;
								case 9:
									物品防御力 += 22;
									物品防御力New += 22;
									num9 = 316;
									break;
								case 10:
								{
									物品防御力 += 46;
									物品防御力New += 46;
									int fLD_LEVEL;
									fLD_LEVEL = value.FLD_LEVEL;
									物品属性_生命力增加 += 300;
									num9 = 7;
									break;
								}
								case 11:
									物品防御力 += 61;
									物品防御力New += 61;
									物品属性_生命力增加 += 300;
									num9 = 281;
									break;
								case 12:
									物品防御力 += 76;
									物品防御力New += 76;
									物品属性_生命力增加 += 300;
									num9 = 131;
									break;
								case 13:
									物品防御力 += 71;
									物品防御力New += 71;
									物品属性_生命力增加 += 610;
									num9 = 151;
									break;
								case 14:
									物品防御力 += 91;
									物品防御力New += 91;
									物品属性_生命力增加 += 610;
									num9 = 256;
									break;
								case 15:
									物品防御力 += 111;
									物品防御力New += 111;
									物品属性_生命力增加 += 610;
									num9 = 143;
									break;
								}
								continue;
								IL_402b:
								switch (num14)
								{
								default:
									num9 = 97;
									break;
								case 1:
									物品防御力 += 3;
									物品防御力New += 3;
									num9 = 123;
									break;
								case 2:
									物品防御力 += 6;
									物品防御力New += 6;
									num9 = 3;
									break;
								case 3:
									物品防御力 += 9;
									物品防御力New += 9;
									num9 = 128;
									break;
								case 4:
									物品防御力 += 12;
									物品防御力New += 12;
									num9 = 235;
									break;
								case 5:
									物品防御力 += 15;
									物品防御力New += 15;
									num9 = 198;
									break;
								case 6:
									num9 = 171;
									break;
								case 7:
									num9 = 264;
									break;
								case 8:
									num9 = 130;
									break;
								case 9:
									num9 = 30;
									break;
								case 10:
									num9 = 208;
									break;
								case 11:
									物品防御力 += 59;
									物品防御力New += 59;
									num9 = 107;
									break;
								case 12:
									物品防御力 += 65;
									物品防御力New += 65;
									num9 = 0;
									break;
								case 13:
									物品防御力 += 51;
									物品防御力New += 51;
									num9 = 141;
									break;
								case 14:
									物品防御力 += 57;
									物品防御力New += 57;
									num9 = 39;
									break;
								case 15:
									物品防御力 += 63;
									物品防御力New += 63;
									num9 = 253;
									break;
								}
							}
						}
					}
					continue;
					end_IL_4266:
					break;
					IL_4266:;
				}
				num9 = 262;
				num8 = 262;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到强化   出错：" + ex);
			}
		}
	}
}
