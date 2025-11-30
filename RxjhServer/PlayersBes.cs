using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Timers;
using YulgangServer.RxjhServer;

namespace RxjhServer
{
	public class PlayersBes : 气功属性
	{
		private object thisLock = new object();

		public List<Players> list_0 = new List<Players>();

		public List<int> 快捷栏 = new List<int>();

		public List<int> 得到门徽ID = new List<int>();

		public float Speed = 127f;

		public 武功类[,] 武功新 = new 武功类[4, 32];

		public int 行走状态id = 1;

		public System.Timers.Timer 查坐标 = new System.Timers.Timer(6000.0);

		private byte[] 样式 = Converter.hexStringToByte("00000000030000000000FFFF0000FFFF");

		public double 拳师会心一击威力 = 0.3;

		public string 婚戒刻字 = string.Empty;

		public float 最大Move速度 = 100f;

		public int 证婚人提问答案 = 2;

		public string Temp游戏安全码 = string.Empty;

		public string 游戏安全码 = string.Empty;

		public string 商店名 = string.Empty;

		private string string_0 = string.Empty;

		private string string_1 = string.Empty;

		private string string_2 = string.Empty;

		private string string_3 = string.Empty;

		private string string_4 = string.Empty;

		private string string_5 = string.Empty;

		private string string_6 = string.Empty;

		private bool bool_0 = true;

		public int 是否拒绝势力战;

		public string _PHE_CHIEN_TRANH_QUYEN_LUC = string.Empty;

		public string 客户端设置 = string.Empty;

		public byte[] Move封包 = new byte[52];

		public Dictionary<int, ServerList> SerList;

		public System.Timers.Timer 无敌时间计数器;

		public System.Timers.Timer Move地图计时器;

		public System.Timers.Timer 障力恢复时间计数器;

		public bool 刺客发起技能加成;

		public double 刺客物理攻击加成;

		public double 刺客魔法攻击加成;

		public double 升天气功武功等级;

		public bool 是否更新配置;

		public bool 上线;

		public bool 存档时间;

		public ConfigClass Config;

		public bool PK死亡;

		public bool Player无敌;

		public bool 打开商店中;

		public bool 打开交易;

		public bool 打开个人商店;

		public bool 退出中;

		public bool 进店中;

		public bool 妖花青草;

		public float 目标坐标X;

		public float 目标坐标Y;

		public int 进店中ID;

		public bool 打开仓库中;

		public int 卡技能触发;

		public int 卡技能阶段;

		public int 卡技能血;

		public int 卡技能对方全服ID;

		public Dictionary<int, 个人传书类> 传书列表;

		private NetState netState_0;

		public bool FLD_是否可以送花;

		public int _当前操作NPC;

		public int 凝神宝珠位置;

		public int 心跳次数阀值;

		public bool 打坐;

		public int PVP分数;

		public int PVP逃跑次数;

		public Dictionary<int, 公有药品类> 符列表;

		public int _当前操作类型;

		public Dictionary<int, string> allChars;

		public 坐标Class 新坐标;

		public 灵兽类 人物灵兽;

		public ThreadSafeDictionary<int, NpcClass> NpcList;

		public ThreadSafeDictionary<double, 地面物品类> 地面物品列表;

		public Hashtable 土灵符坐标;

		public ThreadSafeDictionary<int, 追加状态类> 追加状态列表;

		public ThreadSafeDictionary<int, 追加状态New类> 追加状态New列表;

		public ThreadSafeDictionary<int, 异常状态类> 异常状态;

		public ThreadSafeDictionary<int, 异常状态攻击类> 异常攻击状态;

		public ThreadSafeDictionary<int, 异常状态防御类> 异常防御状态;

		public ThreadSafeDictionary<int, 异常掉蓝状态类> 异常掉蓝状态;

		public ThreadSafeDictionary<int, 异常掉血状态类> 异常掉血状态;

		public ThreadSafeDictionary<int, NpcClass> 怪物攻击列表 = new ThreadSafeDictionary<int, NpcClass>();

		public int 称号积分;

		public ThreadSafeDictionary<int, 神女异常状态类> 神女异常状态;

		public Dictionary<int, 时间药品类> 时间药品;

		public bool 怒;

		public List<攻击类> 攻击列表;

		public List<int> 玉连环;

		public List<武功类> 新武功连击;

		public SortedDictionary<int, 升天气功类> 升天气功;

		public 个人商店类 个人商店;

		public int 武功连击记数器;

		public int 装备数据版本;

		public int 综合仓库装备数据版本;

		public 物品类[] Item_NTC;

		public 物品类[] WareHouse;

		public 物品类[] Public_WareHouse;

		public 物品类[] Item_In_Bag;

		public 物品类[] 披风行囊;

		public 物品类[] Item_Wear;

		public 物品类[] 辅助装备栏装备;

		public 气功类[] 气功;

		public 任务物品类[] 任务物品;

		public Dictionary<int, 任务类> 任务;

		public Dictionary<int, int> 已完成任务;

		public 师徒类 师傅数据;

		public 师徒类[] 徒弟数据;

		public double 当前Move距离;

		public double 人物距离计算;

		public bool 触发杀星义气虎;

		public bool 触发杀星义气杀;

		public float destX;

		public float destY;

		public float destZ;

		public float fromX;

		public float fromY;

		public float fromZ;

		public float reach;

		public 交易类 交易;

		public int GM模式;

		public int 组队id;

		public int 组队阶段;

		public int 潜行模式;

		public double 刺_连消带打数量;

		public double 韩飞官_天魔狂血攻击力;

		public int 韩飞官_天魔狂血叠加次数;

		public byte[] 个人药品;

		public byte[] 追加状态物品New;

		public double 爆毒状态;

		public int 隐身状态id;

		public int 关起来;

		public int 安全模式;

		public int 升天历练当前获得数;

		public int 升天历练数;

		public int 升天武功点数;

		public int 神女武功点数;

		public bool 跑走;

		public int 修炼地图剩余时间;

		public int 活动地图剩余时间;

		public int 天地同寿回避次数;

		public int 天地同寿回避累积攻击力;

		public DateTime FBtime;

		public DateTime PKhmtime;

		public DateTime SThmtime;

		public DateTime XThmtime;

		public DateTime CWhmtime;

		public DateTime TMJCtime;

		public int 丢失武勋;

		public int 装备追加对怪攻击;

		public int 装备追加对怪防御;

		public int 药品追加对怪攻击;

		public int 药品追加对怪防御;

		public int FLD_药品_追加_气功;

		public int 每日获得武勋;

		public int 武皇通币;

		public int 拳师连击控制;

		public int 锁定人物几率;

		public bool 人物锁定;

		public float AttackX;

		public float AttackY;

		public int 攻击次数;

		public float lastX;

		public float lastY;

		public int lastMAP;

		public bool 中毒;

		public bool 是否携带披风行囊;

		public int 解除关系倒计时;

		public int 是否已婚;

		public int 安全码操作ID;

		public bool 安全码是否通过验证;

		public int 交易人物ID;

		public int 交易操作ID;

		public bool 触发地图Move事件;

		public bool 触发鸾凤和鸣;

		public int 触发属性提升;

		public bool 触发流星漫天;

		public bool 万毒不侵;

		public bool 夫妻组队中;

		public int 玫瑰称号积分;

		public int 行走状态id1;

		public int 门派称号类型;

		public int 称号排名;

		public string _人物分区ID;

		private int int_0;

		public int _夫妻武功攻击力MP;

		public int _人物封包ID;

		private string string_7;

		private int int_1;

		private int int_2;

		private int int_3;

		private string string_8;

		private int int_4;

		private int int_5;

		private int int_6;

		private int int_7;

		private int int_8;

		private bool bool_1;

		private int int_9;

		private int int_10;

		private int int_11;

		private int int_12;

		private int int_13;

		private int int_14;

		private byte[] _帮派门徽;

		private int int_15;

		private int int_16;

		private long long_0;

		private long long_1;

		private long long_2;

		private int int_17;

		private int int_18;

		private int int_19;

		private int int_20;

		private int int_21;

		private int int_22;

		private int int_23;

		private int int_24;

		private int int_25;

		private int int_26;

		private int int_27;

		private int int_28;

		private int int_29;

		private int int_30;

		private int int_31;

		private int int_32;

		private int int_33;

		private int int_34;

		private int int_35;

		private int int_36;

		private int int_37;

		private int int_38;

		private int int_39;

		private int int_40;

		private int int_41;

		private int int_42;

		private int int_43;

		private int int_44;

		private int int_45;

		private int int_46;

		private int int_47;

		public 人物模板类 New人物模版;

		private byte[] _人物名字模版;

		private int int_48;

		private float float_0;

		private float float_1;

		private float float_2;

		private int int_49;

		private int int_50;

		private int int_51;

		private int int_52;

		private long long_3;

		private long long_4;

		private int int_53;

		private int int_54;

		private int int_55;

		public Dictionary<int, 公有药品类> 公有药品;

		public Dictionary<int, 称号药品类> 称号药品;

		private int int_56;

		private int int_57;

		private DateTime dateTime_0;

		private int int_58;

		private int int_59;

		private int int_60;

		private int int_61;

		private string string_9;

		private int int_62;

		private DateTime dateTime_1;

		public int 中级附魂_复仇;

		public int 中级附魂_吸魂;

		public int 中级附魂_奇缘;

		public int 中级附魂_愤怒;

		public int 中级附魂_移星;

		public int 中级附魂_护体;

		public int 中级附魂_混元;

		public int _FLD_荣誉ID;

		public int _武林荣誉ID_;

		public bool _Player死亡;

		private int int_63;

		private bool bool_2;

		private bool bool_3;

		private int int_64;

		private string string_10;

		private double double_173;

		private double double_174;

		private double double_175;

		private double double_176;

		private double double_177;

		private double double_178;

		private int int_65;

		private int int_66;

		private int int_67;

		private int int_68;

		private int int_69;

		private double double_179;

		private int int_70;

		private int int_71;

		private int int_72;

		private int int_73;

		private DateTime dateTime_2;

		private double double_180;

		private int int_74;

		private int int_75;

		private int int_76;

		private int int_77;

		private double double_181;

		private double double_182;

		private double double_183;

		private double double_184;

		private int int_78;

		private int int_79;

		private int int_80;

		private int int_81;

		private int int_82;

		private double double_185;

		private double double_186;

		private double double_187;

		private double double_188;

		private int int_83;

		private int int_84;

		private int int_85;

		private int int_86;

		private int int_87;

		private int int_88;

		private int int_109;

		private int int_110;

		private int int_111;

		private int int_112;

		private int int_113;

		private int int_114;

		private int int_115;

		private double double_189;

		private double double_190;

		private double double_191;

		private double double_192;

		private double double_193;

		private double double_194;

		private double double_195;

		private double double_196;

		private double double_197;

		private double double_198;

		private int int_89;

		private int int_90;

		private int int_91;

		private int int_92;

		private int int_93;

		private int int_94;

		private double double_199;

		private double double_200;

		private double double_201;

		private int int_95;

		private double double_202;

		private double double_203;

		private int int_96;

		private double double_204;

		private double double_205;

		private int int_97;

		private int int_98;

		private double double_206;

		private double double_207;

		private double double_208;

		private double double_209;

		private double double_210;

		private double double_211;

		private double double_212;

		private double double_213;

		private double double_214;

		private double double_215;

		private double double_216;

		private double double_217;

		private double double_218;

		private double double_219;

		private int int_99;

		private int int_100;

		private int int_101;

		private int int_102;

		private double double_220;

		private double double_221;

		private double double_222;

		private double double_223;

		private double double_224;

		private double double_225;

		private double double_226;

		private double double_227;

		private double double_228;

		private double double_229;

		private double double_230;

		private double double_231;

		private double double_232;

		private double double_233;

		private double double_234;

		private double double_235;

		private double double_236;

		private double double_237;

		private double double_238;

		private double double_239;

		private double double_240;

		private double double_241;

		private double double_242;

		private double double_243;

		private double double_244;

		private double double_245;

		private double double_246;

		private double double_247;

		private double double_248;

		private double double_249;

		private double double_250;

		private double double_251;

		private double double_252;

		private double double_253;

		private double double_254;

		private double double_255;

		private double double_256;

		private double double_257;

		private double double_258;

		private double double_259;

		private double double_260;

		private double double_261;

		private double double_262;

		private double double_263;

		private int int_103;

		private int int_104;

		private int int_105;

		private int int_106;

		private int int_107;

		public int 武器攻击力;

		public double 武器武功攻击力百分比;

		public int 衣服防御力;

		public double 衣服武功防御力百分比;

		public int FLD_爱情度等级;

		public int _门派贡献度;

		private int int_108;

		public string _FLD_情侣戒指;

		public double _FLD_药品_减少攻击;

		public double _FLD_药品_减少防御;

		public int _玫瑰称号追加HP;

		public int _玫瑰称号追加防御;

		public int _玫瑰称号追加攻击;

		public int _门派称号追加HP;

		public int _门派称号追加防御;

		public int _门派称号追加攻击;

		public int _称号追加HP;

		public int _称号追加防御;

		public int _称号追加攻击;

		public int _人物追加战力;

		public int _人物追加武勋战力;

		public double _FLD_追加哀鸿片野_HP上限;

		public int _FLD_最小攻击;

		public double _FLD_人物_追加_武功防御力;

		public double _FLD_灵宠_追加_经验百分比;

		public double _FLD_灵宠_追加_历练百分比;

		public int _FLD_装备_追加_武功命中;

		public int _FLD_装备_追加_武功回避;

		public int _减免对方伤害;

		public int _FLD_装备_增加异常;

		public int _FLD_装备_增加对方异常;

		public int _FLD_神女_追加_攻击;

		public int _FLD_神女_追加_防御;

		public string 人物分区ID
		{
			get
			{
				return _人物分区ID;
			}
			set
			{
				_人物分区ID = value;
			}
		}

		public int 门派贡献度
		{
			get
			{
				return _门派贡献度;
			}
			set
			{
				_门派贡献度 = value;
			}
		}

		public int Player_Whtb
		{
			get
			{
				return int_108;
			}
			set
			{
				if (value < 0)
				{
					int_108 = 0;
				}
				else
				{
					int_108 = value;
				}
			}
		}

		public int 当前操作NPC
		{
			get
			{
				return _当前操作NPC;
			}
			set
			{
				_当前操作NPC = value;
			}
		}

		public int 当前操作类型
		{
			get
			{
				return _当前操作类型;
			}
			set
			{
				_当前操作类型 = value;
			}
		}

		public NetState Client
		{
			get
			{
				return netState_0;
			}
			set
			{
				netState_0 = value;
			}
		}

		public int 夫妻武功攻击力
		{
			get
			{
				if (夫妻组队中)
				{
					return (int)((double)int_0 + (double)int_0 * 0.1);
				}
				return int_0;
			}
			set
			{
				int_0 = value;
			}
		}

		public int 夫妻武功攻击力MP
		{
			get
			{
				if (夫妻组队中)
				{
					return (int)((double)_夫妻武功攻击力MP + (double)_夫妻武功攻击力MP * 0.1);
				}
				return _夫妻武功攻击力MP;
			}
			set
			{
				_夫妻武功攻击力MP = value;
			}
		}

		public int 人物灵兽全服ID => UserSessionID * 2 + 40000;

		public int 人物位置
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

		public int 人物轻功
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

		public int 琴师状态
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

		public int 当前激活技能ID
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

		public bool 弓群攻触发心神
		{
			get
			{
				return bool_1;
			}
			set
			{
				bool_1 = value;
			}
		}

		public string Userid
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

		public string Password
		{
			get
			{
				return string_1;
			}
			set
			{
				string_1 = value;
			}
		}

		public string lastloginip
		{
			get
			{
				return string_2;
			}
			set
			{
				string_2 = value;
			}
		}

		public string 绑定帐号
		{
			get
			{
				return string_3;
			}
			set
			{
				string_3 = value;
			}
		}

		public int DIEM_GIET_NGUOI_TRONG_TLC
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

		public int DIEM_BI_GIET_TRONG_TLC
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

		public string UserName
		{
			get
			{
				return string_4;
			}
			set
			{
				string_4 = value;
			}
		}

		public int 帮派Id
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

		public string TEN_BANG_DANG
		{
			get
			{
				return string_5;
			}
			set
			{
				string_5 = value;
			}
		}

		public int 帮派等级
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

		public int 帮派人物等级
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

		public int 帮派门服字
		{
			get
			{
				return int_14;
			}
			set
			{
				int_14 = value;
			}
		}

		public byte[] 帮派门徽
		{
			get
			{
				return _帮派门徽;
			}
			set
			{
				_帮派门徽 = value;
			}
		}

		public int 帮派门服颜色
		{
			get
			{
				return int_15;
			}
			set
			{
				int_15 = value;
			}
		}

		public int Player_ExpErience
		{
			get
			{
				return int_16;
			}
			set
			{
				int_16 = value;
			}
		}

		public long 人物经验
		{
			get
			{
				return long_0;
			}
			set
			{
				long_0 = value;
			}
		}

		public long 人物最大经验
		{
			get
			{
				return long_1;
			}
			set
			{
				long_1 = value;
			}
		}

		public long Player_Money
		{
			get
			{
				return long_2;
			}
			set
			{
				if (value < 0)
				{
					long_2 = 0L;
				}
				else
				{
					long_2 = value;
				}
			}
		}

		public int 上河调计数
		{
			get
			{
				return int_17;
			}
			set
			{
				int_17 = value;
			}
		}

		public int 下河调计数
		{
			get
			{
				return int_18;
			}
			set
			{
				int_18 = value;
			}
		}

		public int 玉连环计数
		{
			get
			{
				return int_19;
			}
			set
			{
				int_19 = value;
			}
		}

		public int 人物_HP
		{
			get
			{
				return int_20;
			}
			set
			{
				int_20 = value;
			}
		}

		public int 人物_WX_BUFF_生命
		{
			get
			{
				return int_21;
			}
			set
			{
				int_21 = value;
			}
		}

		public int 人物_WX_BUFF_攻击
		{
			get
			{
				return int_22;
			}
			set
			{
				int_22 = value;
			}
		}

		public int 人物_WX_BUFF_防御
		{
			get
			{
				return int_23;
			}
			set
			{
				int_23 = value;
			}
		}

		public int 人物_WX_BUFF_回避
		{
			get
			{
				return int_24;
			}
			set
			{
				int_24 = value;
			}
		}

		public int 人物_WX_BUFF_内功
		{
			get
			{
				return int_25;
			}
			set
			{
				int_25 = value;
			}
		}

		public int 人物_WX_BUFF_命中
		{
			get
			{
				return int_26;
			}
			set
			{
				int_26 = value;
			}
		}

		public int 人物_WX_BUFF_气功
		{
			get
			{
				return int_27;
			}
			set
			{
				int_27 = value;
			}
		}

		public int FLD_人物基本_攻击
		{
			get
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						FLD_追加百分比_攻击 = 0.0;
						num = 2;
						continue;
					default:
						if (FLD_追加百分比_攻击 < 1E-05)
						{
							num = 1;
							continue;
						}
						break;
					case 2:
						break;
					}
					break;
				}
				return (int)(((double)(FLD_攻击 + FLD_神女_追加_攻击 + FLD_装备_追加_攻击 + FLD_人物_追加_攻击) + FLD_人物_气功_攻击) * (1.0 + FLD_追加百分比_攻击 + FLD_药品_减少攻击)) + 人物_WX_BUFF_攻击 + FLD_宠物_追加_攻击 + 称号追加攻击 + 玫瑰称号追加攻击 + 门派称号追加攻击 + 奖励_追加_攻击;
			}
		}

		public int FLD_人物基本_命中
		{
			get
			{
				if (FLD_追加百分比_命中 < 0.0001)
				{
					FLD_追加百分比_命中 = 0.0;
				}
				if (FLD_装备_追加_命中百分比 < 0.0001)
				{
					FLD_装备_追加_命中百分比 = 0.0;
				}
				return (int)((double)(FLD_命中 + FLD_装备_追加_命中 + FLD_人物_追加_命中 + FLD_人物_气功_命中) * (1.0 + FLD_追加百分比_命中 + FLD_装备_追加_命中百分比)) + 人物_WX_BUFF_命中 + 奖励_追加_命中;
			}
		}

		public int FLD_人物基本_防御
		{
			get
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						FLD_追加百分比_防御 = 0.0;
						num = 2;
						continue;
					default:
						if (FLD_追加百分比_防御 < 0.0001)
						{
							num = 1;
							continue;
						}
						break;
					case 2:
						break;
					}
					break;
				}
				return (int)((double)(FLD_防御 + FLD_神女_追加_防御 + FLD_装备_追加_防御 + FLD_人物_追加_防御) * (1.0 + FLD_追加百分比_防御 + FLD_药品_减少防御)) + 人物_WX_BUFF_防御 + FLD_宠物_追加_防御 + FLD_人物_气功_防御 + 称号追加防御 + 玫瑰称号追加防御 + 门派称号追加防御 + 奖励_追加_防御;
			}
		}

		public int FLD_人物基本_防御New
		{
			get
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						FLD_追加百分比_防御 = 0.0;
						num = 2;
						continue;
					default:
						if (FLD_追加百分比_防御 < 0.0001)
						{
							num = 1;
							continue;
						}
						break;
					case 2:
						break;
					}
					break;
				}
				return (int)((double)(FLD_防御 + FLD_装备_追加_防御New + FLD_人物_追加_防御) * (1.0 + FLD_追加百分比_防御 + FLD_药品_减少防御)) + 人物_WX_BUFF_防御 + FLD_宠物_追加_防御 + FLD_人物_气功_防御 + 称号追加防御 + 玫瑰称号追加防御 + 门派称号追加防御 + 奖励_追加_防御;
			}
		}

		public int FLD_人物基本_回避
		{
			get
			{
				if (FLD_人物_追加百分比_回避 < 0.0001)
				{
					FLD_人物_追加百分比_回避 = 0.0;
				}
				if (FLD_装备_追加_回避百分比 < 0.0001)
				{
					FLD_装备_追加_回避百分比 = 0.0;
				}
				return (int)((double)(FLD_回避 + FLD_装备_追加_回避 + FLD_人物_追加_回避 + FLD_人物_气功_回避) * (1.0 + FLD_人物_追加百分比_回避 + FLD_装备_追加_回避百分比)) + 人物_WX_BUFF_回避 + 奖励_追加_回避;
			}
		}

		public int 人物最大_HP
		{
			get
			{
				int num;
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						FLD_追加百分比_HP上限 = 0.0;
						num = 2;
						continue;
					default:
						if (FLD_追加百分比_HP上限 < 0.0001)
						{
							num = 0;
							continue;
						}
						break;
					case 2:
						break;
					}
					break;
				}
				return (int)((double)(人物基本最大_HP + FLD_装备_追加_HP + 人物_气功_追加_HP + 人物追加最大_HP) * (1.0 + FLD_追加百分比_HP上限 + FLD_追加哀鸿片野_HP上限)) + 人物_WX_BUFF_生命 + FLD_宠物_追加_最大HP + 称号追加HP + 玫瑰称号追加HP + 门派称号追加HP + 奖励_追加_生命;
			}
		}

		public int 人物最大_MP
		{
			get
			{
				int num;
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						FLD_追加百分比_MP上限 = 0.0;
						num = 2;
						continue;
					default:
						if (FLD_追加百分比_MP上限 < 0.0001)
						{
							num = 0;
							continue;
						}
						break;
					case 2:
						break;
					}
					break;
				}
				return (int)((double)(人物基本最大_MP + FLD_装备_追加_MP + 人物_气功_追加_MP + 人物追加最大_MP) * (1.0 + FLD_追加百分比_MP上限)) + 人物_WX_BUFF_内功 + 奖励_追加_内功;
			}
		}

		public int 人物最大_AP => 人物基本最大_障力 + FLD_装备_追加_障力;

		public double 人物_追加_经验百分比 => FLD_人物_追加_经验百分比;

		public int 人物_气功_追加_HP
		{
			get
			{
				return int_28;
			}
			set
			{
				int_28 = value;
			}
		}

		public int 人物_气功_追加_武功防御力
		{
			get
			{
				return int_29;
			}
			set
			{
				int_29 = value;
			}
		}

		public int 人物基本最大_HP
		{
			get
			{
				return int_30;
			}
			set
			{
				int_30 = value;
			}
		}

		public int 人物追加最大_HP
		{
			get
			{
				return int_31;
			}
			set
			{
				int_31 = value;
			}
		}

		public int 人物_MP
		{
			get
			{
				return int_32;
			}
			set
			{
				int_32 = value;
			}
		}

		public int 人物_AP
		{
			get
			{
				return int_33;
			}
			set
			{
				int_33 = value;
			}
		}

		public int 人物基本最大_MP
		{
			get
			{
				return int_34;
			}
			set
			{
				int_34 = value;
			}
		}

		public int 人物追加最大_MP
		{
			get
			{
				return int_35;
			}
			set
			{
				int_35 = value;
			}
		}

		public int 人物_气功_追加_MP
		{
			get
			{
				return int_36;
			}
			set
			{
				int_36 = value;
			}
		}

		public int 人物基本最大_障力
		{
			get
			{
				return int_37;
			}
			set
			{
				int_37 = value;
			}
		}

		public int 人物_SP
		{
			get
			{
				return int_38;
			}
			set
			{
				int_38 = value;
			}
		}

		public int 人物最大_SP
		{
			get
			{
				return int_39;
			}
			set
			{
				int_39 = value;
			}
		}

		public int Player_Qigong_point
		{
			get
			{
				return int_40;
			}
			set
			{
				int_40 = value;
			}
		}

		public int Player_Zx
		{
			get
			{
				return int_41;
			}
			set
			{
				int_41 = value;
			}
		}

		public int Player_Level
		{
			get
			{
				return int_42;
			}
			set
			{
				int_42 = value;
			}
		}

		public int Player_WuXun
		{
			get
			{
				return int_43;
			}
			set
			{
				int_43 = value;
			}
		}

		public int 武勋阶段
		{
			get
			{
				return int_44;
			}
			set
			{
				int_44 = value;
			}
		}

		public int 人物善恶
		{
			get
			{
				return int_45;
			}
			set
			{
				int num;
				num = 1;
				int num2;
				num2 = 1;
				while (true)
				{
					switch ((int_45 + value > 0) ? 3 : 0)
					{
					case 0:
						if (int_45 - value < -30000)
						{
							num = 2;
							num2 = 2;
							goto case 2;
						}
						int_45 = value;
						return;
					case 2:
						int_45 = -30000;
						return;
					case 3:
						int_45 = 0;
						return;
					}
				}
			}
		}

		public int Player_Job
		{
			get
			{
				return int_46;
			}
			set
			{
				int_46 = value;
			}
		}

		public int Player_Job_leve
		{
			get
			{
				return int_47;
			}
			set
			{
				int_47 = value;
			}
		}

		public byte[] 人物名字模版
		{
			get
			{
				return _人物名字模版;
			}
			set
			{
				_人物名字模版 = value;
			}
		}

		public int Player_Sex
		{
			get
			{
				return int_48;
			}
			set
			{
				int_48 = value;
			}
		}

		public float 人物坐标_X
		{
			get
			{
				return float_0;
			}
			set
			{
				float_0 = value;
			}
		}

		public int 奖励_追加_防御
		{
			get
			{
				return int_111;
			}
			set
			{
				int_111 = value;
			}
		}

		public int 奖励_追加_攻击
		{
			get
			{
				return int_110;
			}
			set
			{
				int_110 = value;
			}
		}

		public int 奖励_追加_回避
		{
			get
			{
				return int_112;
			}
			set
			{
				int_112 = value;
			}
		}

		public int 奖励_追加_命中
		{
			get
			{
				return int_114;
			}
			set
			{
				int_114 = value;
			}
		}

		public int 奖励_追加_内功
		{
			get
			{
				return int_113;
			}
			set
			{
				int_113 = value;
			}
		}

		public int 奖励_追加_生命
		{
			get
			{
				return int_109;
			}
			set
			{
				int_109 = value;
			}
		}

		public int 转生次数
		{
			get
			{
				return int_115;
			}
			set
			{
				int_115 = value;
			}
		}

		public float 人物坐标_Y
		{
			get
			{
				return float_1;
			}
			set
			{
				float_1 = value;
			}
		}

		public float 人物坐标_Z
		{
			get
			{
				return float_2;
			}
			set
			{
				float_2 = value;
			}
		}

		public int Player_FLD_Map
		{
			get
			{
				return int_49;
			}
			set
			{
				int_49 = value;
			}
		}

		public int 人物当前负重
		{
			get
			{
				return int_50;
			}
			set
			{
				int_50 = value;
			}
		}

		public int 人物负重总
		{
			get
			{
				return int_51 + FLD_人物_气功_负重;
			}
			set
			{
				int_51 = value;
			}
		}

		public int 人物封包ID
		{
			get
			{
				return _人物封包ID;
			}
			set
			{
				_人物封包ID = value;
			}
		}

		public string 原服务器IP
		{
			get
			{
				return string_7;
			}
			set
			{
				string_7 = value;
			}
		}

		public int 原服务器端口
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

		public int 原服务器序号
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

		public int 原服务器ID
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

		public string 银币广场服务器IP
		{
			get
			{
				return string_8;
			}
			set
			{
				string_8 = value;
			}
		}

		public int 银币广场服务器端口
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

		public int UserSessionID => Client.WorldId;

		public int 人物PK模式
		{
			get
			{
				return int_52;
			}
			set
			{
				int_52 = value;
			}
		}

		public long WareHouse_Money
		{
			get
			{
				return long_3;
			}
			set
			{
				long_3 = value;
			}
		}

		public long WareHouse_chung_Money
		{
			get
			{
				return long_4;
			}
			set
			{
				long_4 = value;
			}
		}

		public int FLD_RXPIONT
		{
			get
			{
				return int_53;
			}
			set
			{
				int_53 = value;
			}
		}

		public int FLD_RXPIONTX
		{
			get
			{
				return int_54;
			}
			set
			{
				int_54 = value;
			}
		}

		public int FLD_Coin
		{
			get
			{
				return int_55;
			}
			set
			{
				int_55 = value;
			}
		}

		public int Rxjh_WX
		{
			get
			{
				return int_56;
			}
			set
			{
				int_56 = value;
			}
		}

		public int FLD_VIP
		{
			get
			{
				return int_57;
			}
			set
			{
				int_57 = value;
			}
		}

		public DateTime FLD_VIPTIM
		{
			get
			{
				return dateTime_0;
			}
			set
			{
				dateTime_0 = value;
			}
		}

		public int FLD_攻击速度
		{
			get
			{
				return int_58;
			}
			set
			{
				int_58 = value;
			}
		}

		public int FLD_制作类型
		{
			get
			{
				return int_59;
			}
			set
			{
				int_59 = value;
			}
		}

		public int FLD_制作等级
		{
			get
			{
				return int_60;
			}
			set
			{
				int_60 = value;
			}
		}

		public int FLD_制作熟练度
		{
			get
			{
				return int_61;
			}
			set
			{
				if (value >= 1500)
				{
					int_61 = 1500;
				}
				else
				{
					int_61 = value;
				}
			}
		}

		public string FLD_情侣
		{
			get
			{
				return string_9;
			}
			set
			{
				string_9 = value;
			}
		}

		public string FLD_情侣戒指
		{
			get
			{
				return _FLD_情侣戒指;
			}
			set
			{
				_FLD_情侣戒指 = value;
			}
		}

		public int FLD_情侣_爱情度
		{
			get
			{
				return int_62;
			}
			set
			{
				int_62 = value;
			}
		}

		public string FLD_临时师徒
		{
			get
			{
				return string_6;
			}
			set
			{
				string_6 = value;
			}
		}

		public bool 可结成师徒关系状态
		{
			get
			{
				return bool_0;
			}
			set
			{
				bool_0 = value;
			}
		}

		public DateTime 解除师徒关系时间
		{
			get
			{
				return dateTime_1;
			}
			set
			{
				dateTime_1 = value;
			}
		}

		public int FLD_荣誉ID
		{
			get
			{
				return _FLD_荣誉ID;
			}
			set
			{
				_FLD_荣誉ID = value;
			}
		}

		public int 荣誉ID_
		{
			get
			{
				return _武林荣誉ID_;
			}
			set
			{
				_武林荣誉ID_ = value;
			}
		}

		public bool Player死亡
		{
			get
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						_Player死亡 = true;
						num = 1;
						continue;
					default:
						if (人物_HP <= 0)
						{
							num = 0;
							continue;
						}
						break;
					case 1:
						break;
					}
					break;
				}
				return _Player死亡;
			}
			set
			{
				_Player死亡 = value;
			}
		}

		public string PHE_CHIEN_TRANH_QUYEN_LUC
		{
			get
			{
				return _PHE_CHIEN_TRANH_QUYEN_LUC;
			}
			set
			{
				_PHE_CHIEN_TRANH_QUYEN_LUC = value;
			}
		}

		public int FLD_PVP_Piont
		{
			get
			{
				return int_63;
			}
			set
			{
				int_63 = value;
			}
		}

		public bool 元宝账户状态
		{
			get
			{
				return bool_2;
			}
			set
			{
				bool_2 = value;
			}
		}

		public bool 是否押注
		{
			get
			{
				return bool_3;
			}
			set
			{
				bool_3 = value;
			}
		}

		public int 押注专场代码
		{
			get
			{
				return int_64;
			}
			set
			{
				int_64 = value;
			}
		}

		public string 押注单双
		{
			get
			{
				return string_10;
			}
			set
			{
				string_10 = value;
			}
		}

		public int FLD_QCVIP
		{
			get
			{
				return int_22;
			}
			set
			{
				int_22 = value;
			}
		}

		public DateTime FLD_QCVIPTIM
		{
			get
			{
				return dateTime_2;
			}
			set
			{
				dateTime_2 = value;
			}
		}

		public double FLD_药品_减少攻击
		{
			get
			{
				return _FLD_药品_减少攻击;
			}
			set
			{
				_FLD_药品_减少攻击 = value;
			}
		}

		public double FLD_药品_减少防御
		{
			get
			{
				return _FLD_药品_减少防御;
			}
			set
			{
				_FLD_药品_减少防御 = value;
			}
		}

		public int 玫瑰称号追加HP
		{
			get
			{
				return _玫瑰称号追加HP;
			}
			set
			{
				_玫瑰称号追加HP = value;
			}
		}

		public int 玫瑰称号追加防御
		{
			get
			{
				return _玫瑰称号追加防御;
			}
			set
			{
				_玫瑰称号追加防御 = value;
			}
		}

		public int 玫瑰称号追加攻击
		{
			get
			{
				return _玫瑰称号追加攻击;
			}
			set
			{
				_玫瑰称号追加攻击 = value;
			}
		}

		public int 门派称号追加HP
		{
			get
			{
				return _门派称号追加HP;
			}
			set
			{
				_门派称号追加HP = value;
			}
		}

		public int 门派称号追加防御
		{
			get
			{
				return _门派称号追加防御;
			}
			set
			{
				_门派称号追加防御 = value;
			}
		}

		public int 门派称号追加攻击
		{
			get
			{
				return _门派称号追加攻击;
			}
			set
			{
				_门派称号追加攻击 = value;
			}
		}

		public int 称号追加HP
		{
			get
			{
				return _称号追加HP;
			}
			set
			{
				_称号追加HP = value;
			}
		}

		public int 称号追加防御
		{
			get
			{
				return _称号追加防御;
			}
			set
			{
				_称号追加防御 = value;
			}
		}

		public int 称号追加攻击
		{
			get
			{
				return _称号追加攻击;
			}
			set
			{
				_称号追加攻击 = value;
			}
		}

		public int 人物追加战力
		{
			get
			{
				return _人物追加战力;
			}
			set
			{
				_人物追加战力 = value;
			}
		}

		public int 人物追加武勋战力
		{
			get
			{
				return _人物追加武勋战力;
			}
			set
			{
				_人物追加武勋战力 = value;
			}
		}

		public int 人物_追加_PVP战力 => 人物追加战力 + 人物追加武勋战力;

		public double FLD_追加百分比_攻击
		{
			get
			{
				return double_173;
			}
			set
			{
				double_173 = value;
			}
		}

		public double FLD_追加百分比_防御
		{
			get
			{
				return double_174;
			}
			set
			{
				double_174 = value;
			}
		}

		public double FLD_追加百分比_命中
		{
			get
			{
				return double_175;
			}
			set
			{
				double_175 = value;
			}
		}

		public double FLD_人物_追加百分比_回避
		{
			get
			{
				return double_176;
			}
			set
			{
				double_176 = value;
			}
		}

		public double FLD_追加哀鸿片野_HP上限
		{
			get
			{
				return _FLD_追加哀鸿片野_HP上限;
			}
			set
			{
				_FLD_追加哀鸿片野_HP上限 = value;
			}
		}

		public double FLD_追加百分比_HP上限
		{
			get
			{
				return double_177;
			}
			set
			{
				double_177 = value;
			}
		}

		public double FLD_追加百分比_MP上限
		{
			get
			{
				return double_178;
			}
			set
			{
				double_178 = value;
			}
		}

		public int FLD_心
		{
			get
			{
				return int_65;
			}
			set
			{
				int_65 = value;
			}
		}

		public int FLD_体
		{
			get
			{
				return int_66;
			}
			set
			{
				int_66 = value;
			}
		}

		public int FLD_力
		{
			get
			{
				return int_67;
			}
			set
			{
				int_67 = value;
			}
		}

		public int FLD_身
		{
			get
			{
				return int_68;
			}
			set
			{
				int_68 = value;
			}
		}

		public int FLD_攻击
		{
			get
			{
				return int_69;
			}
			set
			{
				int_69 = value;
			}
		}

		public double 最小攻击
		{
			get
			{
				return double_179;
			}
			set
			{
				double_179 = value;
			}
		}

		public int FLD_最小攻击
		{
			get
			{
				return _FLD_最小攻击;
			}
			set
			{
				_FLD_最小攻击 = value;
			}
		}

		public int FLD_最大攻击
		{
			get
			{
				return int_70;
			}
			set
			{
				int_70 = value;
			}
		}

		public int FLD_命中
		{
			get
			{
				return int_71;
			}
			set
			{
				int_71 = value;
			}
		}

		public int FLD_防御
		{
			get
			{
				return int_72;
			}
			set
			{
				int_72 = value;
			}
		}

		public int FLD_回避
		{
			get
			{
				return int_73;
			}
			set
			{
				int_73 = value;
			}
		}

		public DateTime FLD_结婚纪念日
		{
			get
			{
				return dateTime_2;
			}
			set
			{
				dateTime_2 = value;
			}
		}

		public double FLD_人物_气功_攻击
		{
			get
			{
				return double_180;
			}
			set
			{
				double_180 = value;
			}
		}

		public int FLD_人物_气功_命中
		{
			get
			{
				return int_74;
			}
			set
			{
				int_74 = value;
			}
		}

		public int FLD_人物_气功_防御
		{
			get
			{
				return int_75;
			}
			set
			{
				int_75 = value;
			}
		}

		public int FLD_人物_气功_负重
		{
			get
			{
				return int_76;
			}
			set
			{
				int_76 = value;
			}
		}

		public int FLD_人物_气功_回避
		{
			get
			{
				return int_77;
			}
			set
			{
				int_77 = value;
			}
		}

		public double FLD_人物_武功攻击力增加百分比
		{
			get
			{
				return double_181;
			}
			set
			{
				double_181 = value;
			}
		}

		public double FLD_人物_武功防御力增加百分比
		{
			get
			{
				return double_182;
			}
			set
			{
				double_182 = value;
			}
		}

		public double FLD_人物_气功_武功攻击力增加百分比
		{
			get
			{
				return double_183;
			}
			set
			{
				double_183 = value;
			}
		}

		public double FLD_人物_气功_武功防御力增加百分比
		{
			get
			{
				return double_184;
			}
			set
			{
				double_184 = value;
			}
		}

		public double FLD_人物_追加_武功防御力
		{
			get
			{
				return _FLD_人物_追加_武功防御力;
			}
			set
			{
				_FLD_人物_追加_武功防御力 = value;
			}
		}

		public int FLD_人物_追加_攻击
		{
			get
			{
				return int_78;
			}
			set
			{
				int_78 = value;
			}
		}

		public int FLD_神女_追加_攻击
		{
			get
			{
				return _FLD_神女_追加_攻击;
			}
			set
			{
				_FLD_神女_追加_攻击 = value;
			}
		}

		public int FLD_人物_追加_防御
		{
			get
			{
				return int_79;
			}
			set
			{
				int_79 = value;
			}
		}

		public int FLD_神女_追加_防御
		{
			get
			{
				return _FLD_神女_追加_防御;
			}
			set
			{
				_FLD_神女_追加_防御 = value;
			}
		}

		public int FLD_人物_追加_命中
		{
			get
			{
				return int_80;
			}
			set
			{
				int_80 = value;
			}
		}

		public int FLD_人物_追加_回避
		{
			get
			{
				return int_81;
			}
			set
			{
				int_81 = value;
			}
		}

		public int FLD_人物_追加_气功
		{
			get
			{
				return int_82;
			}
			set
			{
				int_82 = value;
			}
		}

		public double FLD_人物_追加_经验百分比
		{
			get
			{
				return double_185;
			}
			set
			{
				double_185 = value;
			}
		}

		public double FLD_宠物_追加_经验百分比
		{
			get
			{
				return double_186;
			}
			set
			{
				double_186 = value;
			}
		}

		public double FLD_灵宠_追加_经验百分比
		{
			get
			{
				return _FLD_灵宠_追加_经验百分比;
			}
			set
			{
				_FLD_灵宠_追加_经验百分比 = value;
			}
		}

		public double FLD_灵宠_追加_历练百分比
		{
			get
			{
				return _FLD_灵宠_追加_历练百分比;
			}
			set
			{
				_FLD_灵宠_追加_历练百分比 = value;
			}
		}

		public double FLD_人物_追加_历练百分比
		{
			get
			{
				return double_187;
			}
			set
			{
				double_187 = value;
			}
		}

		public double FLD_人物_追加_合成成功率百分比
		{
			get
			{
				return double_188;
			}
			set
			{
				double_188 = value;
			}
		}

		public int FLD_夫妻辅助_追加_防具_属性
		{
			get
			{
				return int_83;
			}
			set
			{
				int_83 = value;
			}
		}

		public int FLD_夫妻辅助_追加_武器_属性
		{
			get
			{
				return int_84;
			}
			set
			{
				int_84 = value;
			}
		}

		public int FLD_结婚礼物_追加_属性石
		{
			get
			{
				return int_85;
			}
			set
			{
				int_85 = value;
			}
		}

		public int FLD_宠物_追加_最大HP
		{
			get
			{
				return int_86;
			}
			set
			{
				int_86 = value;
			}
		}

		public int FLD_宠物_追加_攻击
		{
			get
			{
				return int_87;
			}
			set
			{
				int_87 = value;
			}
		}

		public int FLD_宠物_追加_防御
		{
			get
			{
				return int_88;
			}
			set
			{
				int_88 = value;
			}
		}

		public double FLD_人物_追加_贩卖价格百分比
		{
			get
			{
				return double_189;
			}
			set
			{
				double_189 = value;
			}
		}

		public double FLD_人物_追加_武勋获得量百分比
		{
			get
			{
				return double_190;
			}
			set
			{
				double_190 = value;
			}
		}

		public double FLD_人物_追加_吸魂几率百分比
		{
			get
			{
				return double_191;
			}
			set
			{
				double_191 = value;
			}
		}

		public double FLD_人物_追加_获得游戏币百分比
		{
			get
			{
				return double_192;
			}
			set
			{
				double_192 = value;
			}
		}

		public double FLD_人物_追加_物品掉落概率百分比
		{
			get
			{
				return double_193;
			}
			set
			{
				double_193 = value;
			}
		}

		public double FLD_装备_追加_合成成功率百分比
		{
			get
			{
				return double_194;
			}
			set
			{
				double_194 = value;
			}
		}

		public double FLD_装备_追加_获得游戏币百分比
		{
			get
			{
				return double_195;
			}
			set
			{
				double_195 = value;
			}
		}

		public double FLD_装备_武功攻击力增加百分比
		{
			get
			{
				return double_196;
			}
			set
			{
				double_196 = value;
			}
		}

		public int FLD_装备_追加_武功命中
		{
			get
			{
				return _FLD_装备_追加_武功命中;
			}
			set
			{
				_FLD_装备_追加_武功命中 = value;
			}
		}

		public int FLD_装备_追加_武功回避
		{
			get
			{
				return _FLD_装备_追加_武功回避;
			}
			set
			{
				_FLD_装备_追加_武功回避 = value;
			}
		}

		public int 减免对方伤害
		{
			get
			{
				return _减免对方伤害;
			}
			set
			{
				_减免对方伤害 = value;
			}
		}

		public int FLD_装备_增加异常
		{
			get
			{
				return _FLD_装备_增加异常;
			}
			set
			{
				_FLD_装备_增加异常 = value;
			}
		}

		public int FLD_装备_增加对方异常
		{
			get
			{
				return _FLD_装备_增加对方异常;
			}
			set
			{
				_FLD_装备_增加对方异常 = value;
			}
		}

		public double FLD_装备_武功防御力
		{
			get
			{
				return double_197;
			}
			set
			{
				double_197 = value;
			}
		}

		public double FLD_装备_武功防御力增加百分比
		{
			get
			{
				return double_198;
			}
			set
			{
				double_198 = value;
			}
		}

		public int FLD_装备_追加_攻击
		{
			get
			{
				return int_89;
			}
			set
			{
				int_89 = value;
			}
		}

		public int FLD_装备_追加_防御
		{
			get
			{
				return int_90;
			}
			set
			{
				int_90 = value;
			}
		}

		public int FLD_装备_追加_防御New
		{
			get
			{
				return int_91;
			}
			set
			{
				int_91 = value;
			}
		}

		public int FLD_装备_追加_武器_强化
		{
			get
			{
				return int_92;
			}
			set
			{
				int_92 = value;
			}
		}

		public int FLD_装备_追加_防具_强化
		{
			get
			{
				return int_93;
			}
			set
			{
				int_93 = value;
			}
		}

		public int FLD_装备_追加_命中
		{
			get
			{
				return int_94;
			}
			set
			{
				int_94 = value;
			}
		}

		public double FLD_装备_追加_降低百分比攻击
		{
			get
			{
				return double_199;
			}
			set
			{
				double_199 = value;
			}
		}

		public double FLD_装备_追加_降低百分比防御
		{
			get
			{
				return double_200;
			}
			set
			{
				double_200 = value;
			}
		}

		public double FLD_装备_追加_命中百分比
		{
			get
			{
				return double_201;
			}
			set
			{
				double_201 = value;
			}
		}

		public int FLD_装备_追加_愤怒
		{
			get
			{
				return int_95;
			}
			set
			{
				int_95 = value;
			}
		}

		public double FLD_装备_追加_回避百分比
		{
			get
			{
				return double_202;
			}
			set
			{
				double_202 = value;
			}
		}

		public double FLD_装备_降低_伤害值
		{
			get
			{
				return double_203;
			}
			set
			{
				double_203 = value;
			}
		}

		public int FLD_装备_追加_伤害值
		{
			get
			{
				return int_96;
			}
			set
			{
				int_96 = value;
			}
		}

		public double FLD_装备_追加_初始化愤怒概率百分比
		{
			get
			{
				return double_204;
			}
			set
			{
				double_204 = value;
			}
		}

		public double FLD_装备_追加_中毒概率百分比
		{
			get
			{
				return double_205;
			}
			set
			{
				double_205 = value;
			}
		}

		public int FLD_装备_追加_回避
		{
			get
			{
				return int_97;
			}
			set
			{
				int_97 = value;
			}
		}

		public int FLD_装备_追加_气功
		{
			get
			{
				return int_98;
			}
			set
			{
				int_98 = value;
			}
		}

		public double FLD_装备_追加_经验百分比
		{
			get
			{
				return double_206;
			}
			set
			{
				double_206 = value;
			}
		}

		public double FLD_装备_追加_死亡损失经验减少
		{
			get
			{
				return double_207;
			}
			set
			{
				double_207 = value;
			}
		}

		public double FLD_装备_追加_气功_0
		{
			get
			{
				return double_208;
			}
			set
			{
				double_208 = value;
			}
		}

		public double FLD_装备_追加_气功_1
		{
			get
			{
				return double_209;
			}
			set
			{
				double_209 = value;
			}
		}

		public double FLD_装备_追加_气功_2
		{
			get
			{
				return double_210;
			}
			set
			{
				double_210 = value;
			}
		}

		public double FLD_装备_追加_气功_3
		{
			get
			{
				return double_211;
			}
			set
			{
				double_211 = value;
			}
		}

		public double FLD_装备_追加_气功_4
		{
			get
			{
				return double_212;
			}
			set
			{
				double_212 = value;
			}
		}

		public double FLD_装备_追加_气功_5
		{
			get
			{
				return double_213;
			}
			set
			{
				double_213 = value;
			}
		}

		public double FLD_装备_追加_气功_6
		{
			get
			{
				return double_214;
			}
			set
			{
				double_214 = value;
			}
		}

		public double FLD_装备_追加_气功_7
		{
			get
			{
				return double_215;
			}
			set
			{
				double_215 = value;
			}
		}

		public double FLD_装备_追加_气功_8
		{
			get
			{
				return double_216;
			}
			set
			{
				double_216 = value;
			}
		}

		public double FLD_装备_追加_气功_9
		{
			get
			{
				return double_217;
			}
			set
			{
				double_217 = value;
			}
		}

		public double FLD_装备_追加_气功_11
		{
			get
			{
				return double_219;
			}
			set
			{
				double_219 = value;
			}
		}

		public double FLD_装备_追加_气功_10
		{
			get
			{
				return double_218;
			}
			set
			{
				double_218 = value;
			}
		}

		public int FLD_装备_追加_HP
		{
			get
			{
				return int_99;
			}
			set
			{
				int_99 = value;
			}
		}

		public int FLD_装备_追加_障力恢复量
		{
			get
			{
				return int_100;
			}
			set
			{
				int_100 = value;
			}
		}

		public int FLD_装备_追加_MP
		{
			get
			{
				return int_101;
			}
			set
			{
				int_101 = value;
			}
		}

		public int FLD_装备_追加_障力
		{
			get
			{
				return int_102;
			}
			set
			{
				int_102 = value;
			}
		}

		public double FLD_装备_追加_升天一遁出逆境
		{
			get
			{
				return double_220;
			}
			set
			{
				double_220 = value;
			}
		}

		public double FLD_装备_追加_升天一破甲刺魂
		{
			get
			{
				return double_221;
			}
			set
			{
				double_221 = value;
			}
		}

		public double FLD_装备_追加_升天一绝影射魂
		{
			get
			{
				return double_222;
			}
			set
			{
				double_222 = value;
			}
		}

		public double FLD_装备_追加_升天三怒意之火
		{
			get
			{
				return double_223;
			}
			set
			{
				double_223 = value;
			}
		}

		public double FLD_装备_追加_升天一夜魔缠身
		{
			get
			{
				return double_224;
			}
			set
			{
				double_224 = value;
			}
		}

		public double FLD_装备_追加_升天一力劈华山
		{
			get
			{
				return double_225;
			}
			set
			{
				double_225 = value;
			}
		}

		public double FLD_装备_追加_升天一长虹贯日
		{
			get
			{
				return double_226;
			}
			set
			{
				double_226 = value;
			}
		}

		public double FLD_装备_追加_升天一金钟罡气
		{
			get
			{
				return double_227;
			}
			set
			{
				double_227 = value;
			}
		}

		public double FLD_装备_追加_升天一运气行心
		{
			get
			{
				return double_228;
			}
			set
			{
				double_228 = value;
			}
		}

		public double FLD_装备_追加_升天一正本培源
		{
			get
			{
				return double_229;
			}
			set
			{
				double_229 = value;
			}
		}

		public double FLD_装备_追加_升天一运气疗伤
		{
			get
			{
				return double_230;
			}
			set
			{
				double_230 = value;
			}
		}

		public double FLD_装备_追加_升天一百变神行
		{
			get
			{
				return double_231;
			}
			set
			{
				double_231 = value;
			}
		}

		public double FLD_装备_追加_升天一狂风天意
		{
			get
			{
				return double_232;
			}
			set
			{
				double_232 = value;
			}
		}

		public double FLD_装备_追加_升天一飞花点翠
		{
			get
			{
				return double_233;
			}
			set
			{
				double_233 = value;
			}
		}

		public double FLD_装备_追加_升天一行风弄舞
		{
			get
			{
				return double_234;
			}
			set
			{
				double_234 = value;
			}
		}

		public double FLD_装备_追加_升天二穷途末路
		{
			get
			{
				return double_235;
			}
			set
			{
				double_235 = value;
			}
		}

		public double FLD_装备_追加_升天三火龙之火
		{
			get
			{
				return double_236;
			}
			set
			{
				double_236 = value;
			}
		}

		public double FLD_装备_追加_升天二天地同寿
		{
			get
			{
				return double_237;
			}
			set
			{
				double_237 = value;
			}
		}

		public double FLD_装备_追加_升天一护身罡气
		{
			get
			{
				return double_238;
			}
			set
			{
				double_238 = value;
			}
		}

		public double FLD_装备_追加_升天二以退为进
		{
			get
			{
				return double_239;
			}
			set
			{
				double_239 = value;
			}
		}

		public double FLD_装备_追加_升天二千钧压驼
		{
			get
			{
				return double_240;
			}
			set
			{
				double_240 = value;
			}
		}

		public double FLD_装备_追加_升天二顺水推舟
		{
			get
			{
				return double_241;
			}
			set
			{
				double_241 = value;
			}
		}

		public double FLD_装备_追加_升天二三潭映月
		{
			get
			{
				return double_242;
			}
			set
			{
				double_242 = value;
			}
		}

		public double FLD_装备_追加_升天二天魔护体
		{
			get
			{
				return double_243;
			}
			set
			{
				double_243 = value;
			}
		}

		public double FLD_装备_追加_升天二万物回春
		{
			get
			{
				return double_244;
			}
			set
			{
				double_244 = value;
			}
		}

		public double FLD_装备_追加_升天一护身气甲
		{
			get
			{
				return double_245;
			}
			set
			{
				double_245 = value;
			}
		}

		public double FLD_装备_追加_升天三火凤临朝
		{
			get
			{
				return double_246;
			}
			set
			{
				double_246 = value;
			}
		}

		public double FLD_装备_追加_升天三天外三矢
		{
			get
			{
				return double_247;
			}
			set
			{
				double_247 = value;
			}
		}

		public double FLD_装备_追加_升天三无情打击
		{
			get
			{
				return double_248;
			}
			set
			{
				double_248 = value;
			}
		}

		public double FLD_装备_追加_升天三明镜止水
		{
			get
			{
				return double_249;
			}
			set
			{
				double_249 = value;
			}
		}

		public double FLD_装备_追加_升天三子夜秋歌
		{
			get
			{
				return double_250;
			}
			set
			{
				double_250 = value;
			}
		}

		public double FLD_装备_追加_升天三内息行心
		{
			get
			{
				return double_251;
			}
			set
			{
				double_251 = value;
			}
		}

		public double FLD_装备_追加_升天三以柔克刚
		{
			get
			{
				return double_252;
			}
			set
			{
				double_252 = value;
			}
		}

		public double FLD_装备_追加_升天四红月狂风
		{
			get
			{
				return double_253;
			}
			set
			{
				double_253 = value;
			}
		}

		public double FLD_装备_追加_升天四毒蛇出洞
		{
			get
			{
				return double_254;
			}
			set
			{
				double_254 = value;
			}
		}

		public double FLD_装备_追加_升天四满月狂风
		{
			get
			{
				return double_255;
			}
			set
			{
				double_255 = value;
			}
		}

		public double FLD_装备_追加_升天四烈日炎炎
		{
			get
			{
				return double_256;
			}
			set
			{
				double_256 = value;
			}
		}

		public double FLD_装备_追加_升天四长虹贯天
		{
			get
			{
				return double_257;
			}
			set
			{
				double_257 = value;
			}
		}

		public double FLD_装备_追加_升天四哀鸿遍野
		{
			get
			{
				return double_258;
			}
			set
			{
				double_258 = value;
			}
		}

		public double FLD_装备_追加_升天一夺命连环
		{
			get
			{
				return double_259;
			}
			set
			{
				double_259 = value;
			}
		}

		public double FLD_装备_追加_升天一电光石火
		{
			get
			{
				return double_260;
			}
			set
			{
				double_260 = value;
			}
		}

		public double FLD_装备_追加_升天一精益求精
		{
			get
			{
				return double_261;
			}
			set
			{
				double_261 = value;
			}
		}

		public double FLD_装备_追加_升天四望梅添花
		{
			get
			{
				return double_262;
			}
			set
			{
				double_262 = value;
			}
		}

		public double FLD_装备_追加_升天四悬丝诊脉
		{
			get
			{
				return double_263;
			}
			set
			{
				double_263 = value;
			}
		}

		public int FLD_装备_追加_心
		{
			get
			{
				return int_103;
			}
			set
			{
				int_103 = value;
			}
		}

		public int FLD_装备_追加_体
		{
			get
			{
				return int_104;
			}
			set
			{
				int_104 = value;
			}
		}

		public int FLD_装备_追加_力
		{
			get
			{
				return int_105;
			}
			set
			{
				int_105 = value;
			}
		}

		public int FLD_装备_追加_身
		{
			get
			{
				return int_106;
			}
			set
			{
				int_106 = value;
			}
		}

		public int FLD_装备_追加_觉醒
		{
			get
			{
				return int_107;
			}
			set
			{
				int_107 = value;
			}
		}

		public int get_荣誉ID(string string_11, int int_109)
		{
			try
			{
				int num;
				num = 0;
				num = 125;
				int num2;
				num2 = 0;
				int result;
				result = 0;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				while (true)
				{
					switch (num)
					{
					case 205:
					case 211:
						num = 173;
						break;
					case 197:
						switch (num2)
						{
						default:
							num = 145;
							break;
						case 0:
							result = 1008001300;
							num = 67;
							break;
						case 1:
							result = 1008001301;
							num = 80;
							break;
						case 2:
							result = 1008001302;
							num = 82;
							break;
						case 3:
							result = 1008001303;
							num = 27;
							break;
						case 4:
							result = 1008001304;
							num = 97;
							break;
						case 5:
							result = 1008001305;
							num = 43;
							break;
						case 6:
							result = 1008001306;
							num = 144;
							break;
						case 7:
							result = 1008001307;
							num = 209;
							break;
						case 8:
							result = 1008001308;
							num = 100;
							break;
						case 9:
							result = 1008001309;
							num = 139;
							break;
						case 10:
							result = 1008001240;
							num = 32;
							break;
						case 11:
							result = 1008001241;
							num = 161;
							break;
						case 12:
							result = 1008001242;
							num = 70;
							break;
						case 13:
							result = 1008001243;
							num = 89;
							break;
						case 14:
							result = 1008001244;
							num = 147;
							break;
						case 15:
							result = 1008001245;
							num = 112;
							break;
						case 16:
							result = 1008001246;
							num = 71;
							break;
						case 17:
							result = 1008001247;
							num = 28;
							break;
						case 18:
							result = 1008001248;
							num = 8;
							break;
						case 19:
							result = 1008001249;
							num = 172;
							break;
						case 20:
							result = 1008001230;
							num = 198;
							break;
						case 21:
							result = 1008001231;
							num = 15;
							break;
						case 22:
							result = 1008001232;
							num = 195;
							break;
						case 23:
							result = 1008001233;
							num = 148;
							break;
						case 24:
							result = 1008001234;
							num = 133;
							break;
						case 25:
							result = 1008001235;
							num = 81;
							break;
						case 26:
							result = 1008001236;
							num = 54;
							break;
						case 27:
							result = 1008001237;
							num = 3;
							break;
						case 28:
							result = 1008001238;
							num = 204;
							break;
						case 29:
							result = 1008001239;
							num = 127;
							break;
						case 30:
							result = 1008001220;
							num = 64;
							break;
						case 31:
							result = 1008001221;
							num = 120;
							break;
						case 32:
							result = 1008001222;
							num = 36;
							break;
						case 33:
							result = 1008001223;
							num = 26;
							break;
						case 34:
							result = 1008001224;
							num = 13;
							break;
						case 35:
							result = 1008001225;
							num = 115;
							break;
						case 36:
							result = 1008001226;
							num = 52;
							break;
						case 37:
							result = 1008001227;
							num = 108;
							break;
						case 38:
							result = 1008001228;
							num = 76;
							break;
						case 39:
							result = 1008001229;
							num = 102;
							break;
						case 40:
							result = 1008001210;
							num = 207;
							break;
						case 41:
							result = 1008001211;
							num = 88;
							break;
						case 42:
							result = 1008001212;
							num = 141;
							break;
						case 43:
							result = 1008001213;
							num = 213;
							break;
						case 44:
							result = 1008001214;
							num = 23;
							break;
						case 45:
							result = 1008001215;
							num = 214;
							break;
						case 46:
							result = 1008001216;
							num = 79;
							break;
						case 47:
							result = 1008001217;
							num = 49;
							break;
						case 48:
							result = 1008001218;
							num = 215;
							break;
						case 49:
							result = 1008001219;
							num = 92;
							break;
						case 50:
							result = 1008001200;
							num = 131;
							break;
						case 51:
							result = 1008001201;
							num = 117;
							break;
						case 52:
							result = 1008001202;
							num = 18;
							break;
						case 53:
							result = 1008001203;
							num = 11;
							break;
						case 54:
							result = 1008001204;
							num = 19;
							break;
						case 55:
							result = 1008001205;
							num = 72;
							break;
						case 56:
							result = 1008001206;
							num = 166;
							break;
						case 57:
							result = 1008001207;
							num = 140;
							break;
						case 58:
							result = 1008001208;
							num = 35;
							break;
						case 59:
							result = 1008001209;
							num = 37;
							break;
						}
						break;
					case 196:
						result = 0;
						num = 135;
						break;
					case 173:
						num = ((num3 < World.帮派排行数据.Count) ? 45 : 128);
						break;
					case 167:
						num = 47;
						break;
					case 165:
						num = ((num2 < World.势力战排行数据.Count) ? 44 : 136);
						break;
					case 47:
					case 94:
					case 128:
					case 164:
						result = 0;
						num = 63;
						break;
					case 145:
						num = 99;
						break;
					case 136:
						num = 94;
						break;
					default:
						switch (int_109)
						{
						default:
							num = 167;
							break;
						case 1:
							num2 = 0;
							num = 16;
							break;
						case 2:
							num4 = 0;
							num = 111;
							break;
						case 3:
							num3 = 0;
							num = 211;
							break;
						}
						break;
					case 124:
						num = 7;
						break;
					case 123:
						num = 59;
						break;
					case 24:
					case 111:
						num = 62;
						break;
					case 107:
						switch (num3)
						{
						default:
							num = 65;
							break;
						case 0:
							result = 1008001310;
							num = 33;
							break;
						case 1:
							result = 1008001311;
							num = 113;
							break;
						case 2:
							result = 1008001312;
							num = 93;
							break;
						case 3:
							result = 1008001313;
							num = 96;
							break;
						case 4:
							result = 1008001314;
							num = 56;
							break;
						case 5:
							result = 1008001315;
							num = 0;
							break;
						case 6:
							result = 1008001316;
							num = 30;
							break;
						case 7:
							result = 1008001317;
							num = 119;
							break;
						case 8:
							result = 1008001318;
							num = 187;
							break;
						case 9:
							result = 1008001319;
							num = 114;
							break;
						case 10:
							result = 1008001290;
							num = 83;
							break;
						case 11:
							result = 1008001291;
							num = 69;
							break;
						case 12:
							result = 1008001292;
							num = 129;
							break;
						case 13:
							result = 1008001293;
							num = 39;
							break;
						case 14:
							result = 1008001294;
							num = 48;
							break;
						case 15:
							result = 1008001295;
							num = 86;
							break;
						case 16:
							result = 1008001296;
							num = 193;
							break;
						case 17:
							result = 1008001297;
							num = 175;
							break;
						case 18:
							result = 1008001298;
							num = 29;
							break;
						case 19:
							result = 1008001299;
							num = 156;
							break;
						case 20:
							result = 1008001280;
							num = 68;
							break;
						case 21:
							result = 1008001281;
							num = 155;
							break;
						case 22:
							result = 1008001282;
							num = 122;
							break;
						case 23:
							result = 1008001283;
							num = 179;
							break;
						case 24:
							result = 1008001284;
							num = 77;
							break;
						case 25:
							result = 1008001285;
							num = 169;
							break;
						case 26:
							result = 1008001286;
							num = 105;
							break;
						case 27:
							result = 1008001287;
							num = 40;
							break;
						case 28:
							result = 1008001288;
							num = 200;
							break;
						case 29:
							result = 1008001289;
							num = 78;
							break;
						case 30:
							result = 1008001270;
							num = 170;
							break;
						case 31:
							result = 1008001271;
							num = 10;
							break;
						case 32:
							result = 1008001272;
							num = 168;
							break;
						case 33:
							result = 1008001273;
							num = 201;
							break;
						case 34:
							result = 1008001274;
							num = 110;
							break;
						case 35:
							result = 1008001275;
							num = 55;
							break;
						case 36:
							result = 1008001276;
							num = 57;
							break;
						case 37:
							result = 1008001277;
							num = 191;
							break;
						case 38:
							result = 1008001278;
							num = 75;
							break;
						case 39:
							result = 1008001279;
							num = 126;
							break;
						case 40:
							result = 1008001260;
							num = 154;
							break;
						case 41:
							result = 1008001261;
							num = 66;
							break;
						case 42:
							result = 1008001262;
							num = 137;
							break;
						case 43:
							result = 1008001263;
							num = 101;
							break;
						case 44:
							result = 1008001264;
							num = 212;
							break;
						case 45:
							result = 1008001265;
							num = 183;
							break;
						case 46:
							result = 1008001266;
							num = 87;
							break;
						case 47:
							result = 1008001267;
							num = 192;
							break;
						case 48:
							result = 1008001268;
							num = 109;
							break;
						case 49:
							result = 1008001269;
							num = 12;
							break;
						case 50:
							result = 1008001250;
							num = 104;
							break;
						case 51:
							result = 1008001251;
							num = 34;
							break;
						case 52:
							result = 1008001252;
							num = 142;
							break;
						case 53:
							result = 1008001253;
							num = 177;
							break;
						case 54:
							result = 1008001254;
							num = 14;
							break;
						case 55:
							result = 1008001255;
							num = 106;
							break;
						case 56:
							result = 1008001256;
							num = 157;
							break;
						case 57:
							result = 1008001257;
							num = 160;
							break;
						case 58:
							result = 1008001258;
							num = 1;
							break;
						case 59:
							result = 1008001259;
							num = 163;
							break;
						}
						break;
					case 99:
						result = 0;
						num = 90;
						break;
					case 74:
						if (World.武林血战排行数据[num4].人物名 == string_11)
						{
							num = 123;
							break;
						}
						num4++;
						num = 24;
						break;
					case 65:
						num = 196;
						break;
					case 62:
						num = ((num4 < World.武林血战排行数据.Count) ? 74 : 51);
						break;
					case 59:
						switch (num4)
						{
						default:
							num = 124;
							break;
						case 0:
							result = 1008001310;
							num = 91;
							break;
						case 1:
							result = 1008001311;
							num = 149;
							break;
						case 2:
							result = 1008001312;
							num = 182;
							break;
						case 3:
							result = 1008001313;
							num = 46;
							break;
						case 4:
							result = 1008001314;
							num = 4;
							break;
						case 5:
							result = 1008001315;
							num = 206;
							break;
						case 6:
							result = 1008001316;
							num = 58;
							break;
						case 7:
							result = 1008001317;
							num = 181;
							break;
						case 8:
							result = 1008001318;
							num = 31;
							break;
						case 9:
							result = 1008001319;
							num = 152;
							break;
						case 10:
							result = 1008001290;
							num = 20;
							break;
						case 11:
							result = 1008001291;
							num = 134;
							break;
						case 12:
							result = 1008001292;
							num = 159;
							break;
						case 13:
							result = 1008001293;
							num = 188;
							break;
						case 14:
							result = 1008001294;
							num = 9;
							break;
						case 15:
							result = 1008001295;
							num = 186;
							break;
						case 16:
							result = 1008001296;
							num = 95;
							break;
						case 17:
							result = 1008001297;
							num = 151;
							break;
						case 18:
							result = 1008001298;
							num = 190;
							break;
						case 19:
							result = 1008001299;
							num = 178;
							break;
						case 20:
							result = 1008001280;
							num = 158;
							break;
						case 21:
							result = 1008001281;
							num = 73;
							break;
						case 22:
							result = 1008001282;
							num = 199;
							break;
						case 23:
							result = 1008001283;
							num = 130;
							break;
						case 24:
							result = 1008001284;
							num = 5;
							break;
						case 25:
							result = 1008001285;
							num = 202;
							break;
						case 26:
							result = 1008001286;
							num = 98;
							break;
						case 27:
							result = 1008001287;
							num = 185;
							break;
						case 28:
							result = 1008001288;
							num = 153;
							break;
						case 29:
							result = 1008001289;
							num = 103;
							break;
						case 30:
							result = 1008001270;
							num = 84;
							break;
						case 31:
							result = 1008001271;
							num = 116;
							break;
						case 32:
							result = 1008001272;
							num = 143;
							break;
						case 33:
							result = 1008001273;
							num = 210;
							break;
						case 34:
							result = 1008001274;
							num = 150;
							break;
						case 35:
							result = 1008001275;
							num = 132;
							break;
						case 36:
							result = 1008001276;
							num = 85;
							break;
						case 37:
							result = 1008001277;
							num = 25;
							break;
						case 38:
							result = 1008001278;
							num = 118;
							break;
						case 39:
							result = 1008001279;
							num = 203;
							break;
						case 40:
							result = 1008001260;
							num = 208;
							break;
						case 41:
							result = 1008001261;
							num = 180;
							break;
						case 42:
							result = 1008001262;
							num = 174;
							break;
						case 43:
							result = 1008001263;
							num = 184;
							break;
						case 44:
							result = 1008001264;
							num = 146;
							break;
						case 45:
							result = 1008001265;
							num = 42;
							break;
						case 46:
							result = 1008001266;
							num = 60;
							break;
						case 47:
							result = 1008001267;
							num = 6;
							break;
						case 48:
							result = 1008001268;
							num = 2;
							break;
						case 49:
							result = 1008001269;
							num = 176;
							break;
						case 50:
							result = 1008001250;
							num = 138;
							break;
						case 51:
							result = 1008001251;
							num = 171;
							break;
						case 52:
							result = 1008001252;
							num = 38;
							break;
						case 53:
							result = 1008001253;
							num = 61;
							break;
						case 54:
							result = 1008001254;
							num = 194;
							break;
						case 55:
							result = 1008001255;
							num = 50;
							break;
						case 56:
							result = 1008001256;
							num = 121;
							break;
						case 57:
							result = 1008001257;
							num = 189;
							break;
						case 58:
							result = 1008001258;
							num = 53;
							break;
						case 59:
							result = 1008001259;
							num = 17;
							break;
						}
						break;
					case 51:
						num = 164;
						break;
					case 45:
						if (World.帮派排行数据[num3].人物名 == string_11)
						{
							num = 21;
							break;
						}
						num3++;
						num = 205;
						break;
					case 44:
						if (World.势力战排行数据[num2].人物名 == string_11)
						{
							num = 41;
							break;
						}
						num2++;
						num = 22;
						break;
					case 41:
						num = 197;
						break;
					case 16:
					case 22:
						num = 165;
						break;
					case 21:
						num = 107;
						break;
					case 7:
						result = 0;
						num = 162;
						break;
					case 0:
						return result;
					case 1:
						return result;
					case 2:
						return result;
					case 3:
						return result;
					case 4:
						return result;
					case 5:
						return result;
					case 6:
						return result;
					case 8:
						return result;
					case 9:
						return result;
					case 10:
						return result;
					case 11:
						return result;
					case 12:
						return result;
					case 13:
						return result;
					case 14:
						return result;
					case 15:
						return result;
					case 17:
						return result;
					case 18:
						return result;
					case 19:
						return result;
					case 20:
						return result;
					case 23:
						return result;
					case 25:
						return result;
					case 26:
						return result;
					case 27:
						return result;
					case 28:
						return result;
					case 29:
						return result;
					case 30:
						return result;
					case 31:
						return result;
					case 32:
						return result;
					case 33:
						return result;
					case 34:
						return result;
					case 35:
						return result;
					case 36:
						return result;
					case 37:
						return result;
					case 38:
						return result;
					case 39:
						return result;
					case 40:
						return result;
					case 42:
						return result;
					case 43:
						return result;
					case 46:
						return result;
					case 48:
						return result;
					case 49:
						return result;
					case 50:
						return result;
					case 52:
						return result;
					case 53:
						return result;
					case 54:
						return result;
					case 55:
						return result;
					case 56:
						return result;
					case 57:
						return result;
					case 58:
						return result;
					case 60:
						return result;
					case 61:
						return result;
					case 63:
						return result;
					case 64:
						return result;
					case 66:
						return result;
					case 67:
						return result;
					case 68:
						return result;
					case 69:
						return result;
					case 70:
						return result;
					case 71:
						return result;
					case 72:
						return result;
					case 73:
						return result;
					case 75:
						return result;
					case 76:
						return result;
					case 77:
						return result;
					case 78:
						return result;
					case 79:
						return result;
					case 80:
						return result;
					case 81:
						return result;
					case 82:
						return result;
					case 83:
						return result;
					case 84:
						return result;
					case 85:
						return result;
					case 86:
						return result;
					case 87:
						return result;
					case 88:
						return result;
					case 89:
						return result;
					case 90:
						return result;
					case 91:
						return result;
					case 92:
						return result;
					case 93:
						return result;
					case 95:
						return result;
					case 96:
						return result;
					case 97:
						return result;
					case 98:
						return result;
					case 100:
						return result;
					case 101:
						return result;
					case 102:
						return result;
					case 103:
						return result;
					case 104:
						return result;
					case 105:
						return result;
					case 106:
						return result;
					case 108:
						return result;
					case 109:
						return result;
					case 110:
						return result;
					case 112:
						return result;
					case 113:
						return result;
					case 114:
						return result;
					case 115:
						return result;
					case 116:
						return result;
					case 117:
						return result;
					case 118:
						return result;
					case 119:
						return result;
					case 120:
						return result;
					case 121:
						return result;
					case 122:
						return result;
					case 126:
						return result;
					case 127:
						return result;
					case 129:
						return result;
					case 130:
						return result;
					case 131:
						return result;
					case 132:
						return result;
					case 133:
						return result;
					case 134:
						return result;
					case 135:
						return result;
					case 137:
						return result;
					case 138:
						return result;
					case 139:
						return result;
					case 140:
						return result;
					case 141:
						return result;
					case 142:
						return result;
					case 143:
						return result;
					case 144:
						return result;
					case 146:
						return result;
					case 147:
						return result;
					case 148:
						return result;
					case 149:
						return result;
					case 150:
						return result;
					case 151:
						return result;
					case 152:
						return result;
					case 153:
						return result;
					case 154:
						return result;
					case 155:
						return result;
					case 156:
						return result;
					case 157:
						return result;
					case 158:
						return result;
					case 159:
						return result;
					case 160:
						return result;
					case 161:
						return result;
					case 162:
						return result;
					case 163:
						return result;
					case 166:
						return result;
					case 168:
						return result;
					case 169:
						return result;
					case 170:
						return result;
					case 171:
						return result;
					case 172:
						return result;
					case 174:
						return result;
					case 175:
						return result;
					case 176:
						return result;
					case 177:
						return result;
					case 178:
						return result;
					case 179:
						return result;
					case 180:
						return result;
					case 181:
						return result;
					case 182:
						return result;
					case 183:
						return result;
					case 184:
						return result;
					case 185:
						return result;
					case 186:
						return result;
					case 187:
						return result;
					case 188:
						return result;
					case 189:
						return result;
					case 190:
						return result;
					case 191:
						return result;
					case 192:
						return result;
					case 193:
						return result;
					case 194:
						return result;
					case 195:
						return result;
					case 198:
						return result;
					case 199:
						return result;
					case 200:
						return result;
					case 201:
						return result;
					case 202:
						return result;
					case 203:
						return result;
					case 204:
						return result;
					case 206:
						return result;
					case 207:
						return result;
					case 208:
						return result;
					case 209:
						return result;
					case 210:
						return result;
					case 212:
						return result;
					case 213:
						return result;
					case 214:
						return result;
					case 215:
						return result;
					}
				}
			}
			catch
			{
				return 0;
			}
		}

		public void Clear()
		{
			触发属性提升 = 0;
			触发鸾凤和鸣 = false;
			Player无敌 = false;
			PK死亡 = false;
			跑走 = false;
			是否更新配置 = false;
			上线 = false;
			触发地图Move事件 = false;
			装备追加对怪防御 = 0;
			装备追加对怪攻击 = 0;
			药品追加对怪防御 = 0;
			药品追加对怪攻击 = 0;
			FLD_药品_追加_气功 = 0;
			武器攻击力 = 0;
			武器武功攻击力百分比 = 0.0;
			衣服防御力 = 0;
			衣服武功防御力百分比 = 0.0;
			交易人物ID = 0;
			交易操作ID = 0;
			Temp游戏安全码 = string.Empty;
			商店名 = string.Empty;
			安全码操作ID = -1;
			安全码是否通过验证 = false;
			是否已婚 = 0;
			证婚人提问答案 = 2;
			解除关系倒计时 = 0;
			婚戒刻字 = string.Empty;
			荣誉ID_ = 0;
			是否携带披风行囊 = false;
			怒 = false;
			中毒 = false;
			新武功连击 = new List<武功类>();
			SerList = new Dictionary<int, ServerList>(10);
			时间药品 = new Dictionary<int, 时间药品类>();
			刺客发起技能加成 = false;
			刺客物理攻击加成 = 0.0;
			刺客魔法攻击加成 = 0.0;
			升天气功武功等级 = 0.0;
			每日获得武勋 = 0;
			丢失武勋 = 0;
			PVP分数 = 0;
			PVP逃跑次数 = 0;
			lastX = 0f;
			lastY = 0f;
			lastMAP = 101;
			AttackX = 0f;
			AttackY = 0f;
			攻击次数 = 0;
			心跳次数阀值 = 3;
			修炼地图剩余时间 = 0;
			活动地图剩余时间 = 0;
			FBtime = DateTime.Now;
			PKhmtime = DateTime.Now;
			XThmtime = DateTime.Now;
			TMJCtime = DateTime.Now;
			CWhmtime = DateTime.Now;
			SThmtime = DateTime.Now;
			凝神宝珠位置 = -1;
			FLD_宠物_追加_攻击 = 0;
			FLD_宠物_追加_防御 = 0;
			FLD_宠物_追加_最大HP = 0;
			弓群攻触发心神 = false;
			韩飞官_天魔狂血攻击力 = 0.0;
			韩飞官_天魔狂血叠加次数 = 0;
			FLD_爱情度等级 = 0;
			FLD_是否可以送花 = true;
			当前操作类型 = 0;
			人物锁定 = false;
			锁定人物几率 = 0;
			FLD_夫妻辅助_追加_防具_属性 = 0;
			FLD_夫妻辅助_追加_武器_属性 = 0;
			FLD_结婚礼物_追加_属性石 = 0;
			拳师连击控制 = 0;
			拳师会心一击威力 = 0.3;
			解除师徒关系时间 = DateTime.Parse("2012/12/12 12:12:12");
			丢失武勋 = 0;
			武皇通币 = 0;
			当前操作NPC = 0;
			天地同寿回避次数 = 0;
			天地同寿回避累积攻击力 = 0;
			FLD_荣誉ID = 0;
			DIEM_GIET_NGUOI_TRONG_TLC = 0;
			DIEM_BI_GIET_TRONG_TLC = 0;
			琴师状态 = 0;
			元宝账户状态 = false;
			FLD_PVP_Piont = 0;
			当前激活技能ID = 0;
			玉连环 = new List<int>();
			装备数据版本 = 1;
			综合仓库装备数据版本 = 1;
			退出中 = false;
			存档时间 = false;
			妖花青草 = false;
			武功新 = new 武功类[4, 32];
			夫妻武功攻击力 = 0;
			夫妻武功攻击力MP = 0;
			追加状态列表 = new ThreadSafeDictionary<int, 追加状态类>();
			追加状态New列表 = new ThreadSafeDictionary<int, 追加状态New类>();
			公有药品 = new Dictionary<int, 公有药品类>();
			称号药品 = new Dictionary<int, 称号药品类>();
			任务 = new Dictionary<int, 任务类>();
			已完成任务 = new Dictionary<int, int>();
			客户端设置 = string.Empty;
			师傅数据 = new 师徒类();
			徒弟数据 = new 师徒类[3];
			武功新 = new 武功类[4, 32];
			异常状态 = new ThreadSafeDictionary<int, 异常状态类>();
			异常防御状态 = new ThreadSafeDictionary<int, 异常状态防御类>();
			异常攻击状态 = new ThreadSafeDictionary<int, 异常状态攻击类>();
			异常掉血状态 = new ThreadSafeDictionary<int, 异常掉血状态类>();
			异常掉蓝状态 = new ThreadSafeDictionary<int, 异常掉蓝状态类>();
			神女异常状态 = new ThreadSafeDictionary<int, 神女异常状态类>();
			Item_In_Bag = new 物品类[66];
			披风行囊 = new 物品类[66];
			Item_Wear = new 物品类[16];
			辅助装备栏装备 = new 物品类[15];
			气功 = new 气功类[15];
			WareHouse = new 物品类[60];
			Public_WareHouse = new 物品类[60];
			任务物品 = new 任务物品类[36];
			Item_NTC = new 物品类[6];
			升天气功 = new SortedDictionary<int, 升天气功类>();
			FLD_追加哀鸿片野_HP上限 = 0.0;
			人物追加最大_HP = 0;
			人物追加最大_MP = 0;
			人物_气功_追加_武功防御力 = 0;
			人物基本最大_HP = 0;
			FLD_装备_追加_HP = 0;
			FLD_装备_追加_障力恢复量 = 0;
			人物_气功_追加_HP = 0;
			人物基本最大_MP = 0;
			人物基本最大_障力 = 0;
			FLD_装备_追加_MP = 0;
			人物_气功_追加_MP = 0;
			人物_AP = 0;
			帮派门徽 = null;
			追加状态物品New = null;
			帮派人物等级 = 0;
			TEN_BANG_DANG = string.Empty;
			帮派Id = 0;
			帮派等级 = 0;
			FLD_追加百分比_攻击 = 0.0;
			FLD_追加百分比_防御 = 0.0;
			FLD_追加百分比_命中 = 0.0;
			FLD_人物_追加百分比_回避 = 0.0;
			FLD_追加百分比_HP上限 = 0.0;
			FLD_追加百分比_MP上限 = 0.0;
			FLD_人物_武功攻击力增加百分比 = 0.0;
			FLD_人物_武功防御力增加百分比 = 0.0;
			最小攻击 = 0.0;
			FLD_药品_减少攻击 = 0.0;
			FLD_药品_减少防御 = 0.0;
			人物追加战力 = 0;
			人物追加武勋战力 = 0;
			称号追加HP = 0;
			称号追加攻击 = 0;
			称号追加防御 = 0;
			门派称号追加HP = 0;
			门派称号追加攻击 = 0;
			门派称号追加防御 = 0;
			玫瑰称号追加HP = 0;
			玫瑰称号追加攻击 = 0;
			玫瑰称号追加防御 = 0;
			FLD_人物_追加_攻击 = 0;
			FLD_人物_追加_防御 = 0;
			FLD_神女_追加_防御 = 0;
			FLD_神女_追加_攻击 = 0;
			FLD_人物_追加_命中 = 0;
			FLD_人物_追加_回避 = 0;
			FLD_人物_追加_气功 = 0;
			FLD_人物_追加_贩卖价格百分比 = 0.0;
			FLD_人物_追加_武勋获得量百分比 = 0.0;
			FLD_人物_追加_吸魂几率百分比 = 0.0;
			FLD_人物_追加_合成成功率百分比 = 0.0;
			FLD_人物_追加_获得游戏币百分比 = 0.0;
			FLD_人物_追加_经验百分比 = 0.0;
			FLD_宠物_追加_经验百分比 = 0.0;
			FLD_人物_追加_物品掉落概率百分比 = 0.0;
			FLD_人物_追加_历练百分比 = 0.0;
			FLD_人物_追加_武功防御力 = 0.0;
			FLD_装备_追加_升天二万物回春 = 0.0;
			FLD_装备_追加_升天二千钧压驼 = 0.0;
			FLD_装备_追加_升天二穷途末路 = 0.0;
			FLD_装备_追加_升天三火龙之火 = 0.0;
			FLD_装备_追加_升天一护身罡气 = 0.0;
			FLD_装备_追加_升天一护身气甲 = 0.0;
			FLD_装备_追加_升天三怒意之火 = 0.0;
			FLD_装备_追加_升天二三潭映月 = 0.0;
			FLD_装备_追加_升天二顺水推舟 = 0.0;
			FLD_装备_追加_升天二天地同寿 = 0.0;
			FLD_装备_追加_升天二天魔护体 = 0.0;
			FLD_装备_追加_升天二以退为进 = 0.0;
			FLD_装备_追加_升天三火凤临朝 = 0.0;
			FLD_装备_追加_升天三明镜止水 = 0.0;
			FLD_装备_追加_升天三内息行心 = 0.0;
			FLD_装备_追加_升天三无情打击 = 0.0;
			FLD_装备_追加_升天三天外三矢 = 0.0;
			FLD_装备_追加_升天三以柔克刚 = 0.0;
			FLD_装备_追加_升天三子夜秋歌 = 0.0;
			FLD_装备_追加_升天四哀鸿遍野 = 0.0;
			FLD_装备_追加_升天四毒蛇出洞 = 0.0;
			FLD_装备_追加_升天四红月狂风 = 0.0;
			FLD_装备_追加_升天四烈日炎炎 = 0.0;
			FLD_装备_追加_升天四满月狂风 = 0.0;
			FLD_装备_追加_升天四望梅添花 = 0.0;
			FLD_装备_追加_升天四悬丝诊脉 = 0.0;
			FLD_装备_追加_升天四长虹贯天 = 0.0;
			FLD_装备_追加_升天一百变神行 = 0.0;
			FLD_装备_追加_升天一遁出逆境 = 0.0;
			FLD_装备_追加_升天一飞花点翠 = 0.0;
			FLD_装备_追加_升天一行风弄舞 = 0.0;
			FLD_装备_追加_升天一金钟罡气 = 0.0;
			FLD_装备_追加_升天一绝影射魂 = 0.0;
			FLD_装备_追加_升天一狂风天意 = 0.0;
			FLD_装备_追加_升天一力劈华山 = 0.0;
			FLD_装备_追加_升天一破甲刺魂 = 0.0;
			FLD_装备_追加_升天一夜魔缠身 = 0.0;
			FLD_装备_追加_升天一运气行心 = 0.0;
			FLD_装备_追加_升天一运气疗伤 = 0.0;
			FLD_装备_追加_升天一长虹贯日 = 0.0;
			FLD_装备_追加_升天一正本培源 = 0.0;
			FLD_装备_追加_升天一夺命连环 = 0.0;
			FLD_装备_追加_升天一电光石火 = 0.0;
			FLD_装备_追加_升天一精益求精 = 0.0;
			FLD_装备_追加_合成成功率百分比 = 0.0;
			FLD_装备_追加_获得游戏币百分比 = 0.0;
			FLD_装备_武功攻击力增加百分比 = 0.0;
			FLD_装备_武功防御力 = 0.0;
			FLD_装备_武功防御力增加百分比 = 0.0;
			FLD_装备_追加_降低百分比攻击 = 0.0;
			FLD_装备_追加_降低百分比防御 = 0.0;
			FLD_装备_追加_命中百分比 = 0.0;
			FLD_装备_追加_回避百分比 = 0.0;
			FLD_装备_追加_愤怒 = 0;
			FLD_装备_追加_初始化愤怒概率百分比 = 0.0;
			FLD_装备_追加_中毒概率百分比 = 0.0;
			FLD_装备_降低_伤害值 = 0.0;
			FLD_装备_追加_伤害值 = 0;
			FLD_装备_追加_攻击 = 0;
			FLD_装备_追加_障力 = 0;
			FLD_装备_追加_防御 = 0;
			FLD_装备_追加_防御New = 0;
			FLD_装备_追加_命中 = 0;
			FLD_装备_追加_回避 = 0;
			FLD_装备_追加_气功 = 0;
			FLD_装备_追加_防具_强化 = 0;
			FLD_装备_追加_武器_强化 = 0;
			FLD_装备_追加_经验百分比 = 0.0;
			FLD_装备_追加_死亡损失经验减少 = 0.0;
			FLD_装备_追加_心 = 0;
			FLD_装备_追加_体 = 0;
			FLD_装备_追加_力 = 0;
			FLD_装备_追加_身 = 0;
			FLD_装备_追加_觉醒 = 0;
			FLD_装备_追加_气功_0 = 0.0;
			FLD_装备_追加_气功_1 = 0.0;
			FLD_装备_追加_气功_2 = 0.0;
			FLD_装备_追加_气功_3 = 0.0;
			FLD_装备_追加_气功_4 = 0.0;
			FLD_装备_追加_气功_5 = 0.0;
			FLD_装备_追加_气功_6 = 0.0;
			FLD_装备_追加_气功_7 = 0.0;
			FLD_装备_追加_气功_8 = 0.0;
			FLD_装备_追加_气功_9 = 0.0;
			FLD_装备_追加_气功_10 = 0.0;
			FLD_装备_追加_气功_11 = 0.0;
			FLD_结婚纪念日 = DateTime.Now;
			base.韩_天魔狂血 = 0.0;
			base.韩_追骨吸元 = 0.0;
			base.韩_火龙问鼎 = 0.0;
			base.刀_连环飞舞 = 0.0;
			base.刀_升天三气功_火龙之火 = 0.0;
			base.剑_破天一剑 = 0.0;
			base.枪_升天三气功_怒意之火 = 0.0;
			base.致命一击几率 = 0.0;
			base.谭_招式新法 = 0.0;
			base.怪反伤几率 = 0.0;
			base.人反伤几率 = 0.0;
			base.破甲几率 = 0.0;
			base.气沉丹田 = 0.0;
			base.真武绝击 = 0.0;
			base.暗影绝杀 = 0.0;
			base.流光乱舞 = 0.0;
			base.剑_升天三气功_护身罡气 = 0.0;
			base.剑_移花接木 = 0.0;
			base.剑_回柳身法 = 0.0;
			base.剑_怒海狂澜 = 0.0;
			base.剑_冲冠一怒 = 0.0;
			base.剑_无坚不摧 = 0.0;
			base.枪_运气疗伤 = 0.0;
			base.枪_灵甲护身 = 0.0;
			base.枪_乾坤挪移 = 0.0;
			base.枪_狂神降世 = 0.0;
			base.枪_转攻为守 = 0.0;
			base.卢_转攻为守 = 0.0;
			base.枪_末日狂舞 = 0.0;
			base.弓_锐利之箭 = 0.0;
			base.弓_猎鹰之眼 = 0.0;
			base.弓_无明暗矢 = 0.0;
			base.弓_回流真气 = 0.0;
			base.弓_流星三矢 = 0.0;
			base.弓_致命绝杀 = 0.0;
			base.弓_心神凝聚 = 0.0;
			base.医_运气疗心 = 0.0;
			base.医_长攻击力 = 0.0;
			base.医_太极心法 = 0.0;
			base.医_妙手回春 = 0.0;
			base.医_神农仙术 = 0.0;
			base.医_九天真气 = 0.0;
			base.医_升天二气功_万物回春 = 0.0;
			base.医_吸星大法 = 0.0;
			base.刺_荆轲之怒 = 0.0;
			base.刺_三花聚顶 = 0.0;
			base.刺_连环飞舞 = 0.0;
			base.刺_必杀一击 = 0.0;
			base.刺_心神凝聚 = 0.0;
			base.刺_致手绝命 = 0.0;
			base.刺_先发制人 = 0.0;
			base.刺_千蛛万手 = 0.0;
			base.刺_连消带打 = 0.0;
			base.刺_剑刃乱舞 = 0.0;
			base.刺_一招残杀 = 0.0;
			base.刺_升天三气功_无情打击 = 0.0;
			base.琴师_高山流水 = 0.0;
			base.琴师_汉宫秋月 = 0.0;
			base.琴师_鸾凤和鸣 = 0.0;
			base.琴师_梅花三弄 = 0.0;
			base.琴师_清心普善 = 0.0;
			base.琴师_秋江夜泊 = 0.0;
			base.琴师_潇湘雨夜 = 0.0;
			base.琴师_阳关三叠 = 0.0;
			base.琴师_阳明春晓 = 0.0;
			base.琴师_岳阳三醉 = 0.0;
			base.琴师_战马奔腾 = 0.0;
			base.琴师_三和弦_发动概率 = 0.0;
			base.谭_冲冠一怒 = 0.0;
			base.谭_怒海狂澜 = 0.0;
			base.谭_回柳身法 = 0.0;
			base.谭_纵横无双 = 0.0;
			base.谭_移花接木 = 0.0;
			base.谭_护身罡气 = 0.0;
			base.谭_连环飞舞 = 0.0;
			base.韩_升天一气功_行风弄舞 = 0.0;
			base.韩_升天二气功_天魔护体 = 0.0;
			base.韩_升天二气功_内息行心 = 0.0;
			base.刀_升天一气功_遁出逆境 = 0.0;
			base.剑_乘胜追击 = 0.0;
			base.枪_升天一气功_破甲刺魂 = 0.0;
			base.弓_升天一气功_绝影射魂 = 0.0;
			base.医_狂意护体 = 0.0;
			base.医_升天一气功_护身气甲 = 0.0;
			base.刺_升天一气功_夜魔缠身 = 0.0;
			base.升天一气功_力劈华山 = 0.0;
			base.升天一气功_长虹贯日 = 0.0;
			base.升天一气功_金钟罡气 = 0.0;
			base.升天一气功_运气行心 = 0.0;
			base.升天一气功_正本培源 = 0.0;
			base.升天一气功_运气疗伤 = 0.0;
			base.升天一气功_百变神行 = 0.0;
			base.升天一气功_狂风天意 = 0.0;
			base.刀_升天二气功_穷途末路 = 0.0;
			base.剑_升天二气功_天地同寿 = 0.0;
			base.枪_升天二气功_以退为进 = 0.0;
			base.弓_升天二气功_千钧压驼 = 0.0;
			base.医_无中生有 = 0.0;
			base.刺_升天二气功_顺水推舟 = 0.0;
			base.琴师_升天一气功_飞花点翠 = 0.0;
			base.琴师_升天二气功_三潭映月 = 0.0;
			base.琴师_升天三气功_子夜秋歌 = 0.0;
			base.刺_以怒还怒 = 0.0;
			base.刀_梵音破镜 = 0.0;
			base.剑_升天三气功_火凤临朝 = 0.0;
			base.枪_怒意之吼 = 0.0;
			base.弓_升天三气功_天外三矢 = 0.0;
			base.医_升天三气功_明镜止水 = 0.0;
			base.谭_升天三气功_以柔克刚 = 0.0;
			base.谭_升天三气功_火凤临朝 = 0.0;
			base.谭_升天二气功_天地同寿 = 0.0;
			base.谭_升天二气功_纵横无双 = 0.0;
			base.谭_升天一气功_怒海狂澜 = 0.0;
			base.升天四式_红月狂风 = 0.0;
			base.升天四式_毒蛇出洞 = 0.0;
			base.升天四式_满月狂风 = 0.0;
			base.升天四式_烈日炎炎 = 0.0;
			base.升天四式_望梅添花 = 0.0;
			base.升天四式_悬丝诊脉 = 0.0;
			base.升天四式_长虹贯天 = 0.0;
			base.升天四式_哀鸿遍野 = 0.0;
			base.升天五式_致残 = 0.0;
			base.升天五式_破空坠星 = 0.0;
			base.升天五式_魔魂之力 = 0.0;
			base.升天五式_不死之躯 = 0.0;
			base.升天五式_惊涛骇浪 = 0.0;
			base.升天五式_天魔之力 = 0.0;
			base.升天五式_龙爪纤指手 = 0.0;
			base.升天五式_一招杀神 = 0.0;
			base.升天五式_形移妖相 = 0.0;
			base.升天五式_千里一击 = 0.0;
			base.升天五式_灭世狂舞 = 0.0;
			base.升天五式_惊天动地 = 0.0;
			base.升天五式_龙魂附体 = 0.0;
			base.升天一式_陵劲淬砺 = 0.0;
			base.升天二式_杀星光符 = 0.0;
			base.升天三式_技冠群雄 = 0.0;
			人物_WX_BUFF_生命 = 0;
			人物_WX_BUFF_攻击 = 0;
			人物_WX_BUFF_防御 = 0;
			人物_WX_BUFF_回避 = 0;
			人物_WX_BUFF_内功 = 0;
			人物_WX_BUFF_命中 = 0;
			人物_WX_BUFF_气功 = 0;
			base.狂风万破 = 0.0;
			上河调计数 = 0;
			下河调计数 = 0;
			玉连环计数 = 0;
			FLD_攻击速度 = 100;
			潜行模式 = 0;
			爆毒状态 = 0.0;
			刺_连消带打数量 = 0.0;
			关起来 = 0;
			升天武功点数 = 0;
			升天历练数 = 0;
			升天历练当前获得数 = 0;
			base.流星漫天 = 0.0;
			base.弱点攻破 = 0.0;
			base.牢不可破 = 0.0;
			base.陵劲淬砺 = 0.0;
			base.卢_破血狂风 = 0.0;
			base.技冠群雄 = 0.0;
			base.神女杀星义虎 = 10.0;
			base.神女杀星义杀 = 10.0;
			base.神女运气行心 = 0.0;
			base.神女太极心法 = 0.0;
			base.神女神力激发 = 0.0;
			base.神女杀星义气 = 0.0;
			base.神女洗髓易筋 = 0.0;
			base.神女黑花漫开 = 0.0;
			base.神女长功击力 = 0.0;
			base.神女黑花集中 = 0.0;
			base.神女真武绝击 = 0.0;
			base.神女万毒不侵 = 0.0;
			base.神女愤怒调节 = 0.0;
			base.神女蛊毒解除 = 0.0;
			base.神女神力保护 = 0.0;
			base.神女尸毒爆发 = 0.0;
		}

		~PlayersBes()
		{
		}

		public PlayersBes(NetState netState_1)
		{
			触发鸾凤和鸣 = false;
			Player无敌 = false;
			PK死亡 = false;
			跑走 = false;
			触发地图Move事件 = false;
			是否更新配置 = false;
			上线 = false;
			装备追加对怪防御 = 0;
			装备追加对怪攻击 = 0;
			武器攻击力 = 0;
			武器武功攻击力百分比 = 0.0;
			衣服防御力 = 0;
			衣服武功防御力百分比 = 0.0;
			交易人物ID = 0;
			交易操作ID = 0;
			Temp游戏安全码 = string.Empty;
			商店名 = string.Empty;
			安全码操作ID = 0;
			安全码是否通过验证 = false;
			是否已婚 = 0;
			证婚人提问答案 = 2;
			解除关系倒计时 = 0;
			婚戒刻字 = string.Empty;
			客户端设置 = string.Empty;
			荣誉ID_ = 0;
			是否携带披风行囊 = false;
			怒 = false;
			中毒 = false;
			新武功连击 = new List<武功类>();
			SerList = new Dictionary<int, ServerList>(10);
			刺客发起技能加成 = false;
			刺客物理攻击加成 = 0.0;
			刺客魔法攻击加成 = 0.0;
			每日获得武勋 = 0;
			丢失武勋 = 0;
			lastX = 0f;
			lastY = 0f;
			lastMAP = 101;
			AttackX = 0f;
			AttackY = 0f;
			攻击次数 = 0;
			当前激活技能ID = 0;
			心跳次数阀值 = 3;
			修炼地图剩余时间 = 0;
			活动地图剩余时间 = 0;
			凝神宝珠位置 = -1;
			FLD_宠物_追加_攻击 = 0;
			FLD_宠物_追加_防御 = 0;
			FLD_宠物_追加_最大HP = 0;
			弓群攻触发心神 = false;
			韩飞官_天魔狂血攻击力 = 0.0;
			韩飞官_天魔狂血叠加次数 = 0;
			升天气功武功等级 = 0.0;
			FLD_爱情度等级 = 0;
			FLD_是否可以送花 = true;
			当前操作类型 = 0;
			人物锁定 = false;
			锁定人物几率 = 0;
			人物追加战力 = 0;
			FLD_夫妻辅助_追加_防具_属性 = 0;
			FLD_夫妻辅助_追加_武器_属性 = 0;
			FLD_结婚礼物_追加_属性石 = 0;
			解除师徒关系时间 = DateTime.Parse("2012/12/12      12:12:12");
			丢失武勋 = 0;
			武皇通币 = 0;
			拳师连击控制 = 0;
			拳师会心一击威力 = 0.3;
			传书列表 = new Dictionary<int, 个人传书类>();
			天地同寿回避次数 = 0;
			天地同寿回避累积攻击力 = 0;
			FLD_荣誉ID = 0;
			夫妻武功攻击力MP = 0;
			夫妻武功攻击力 = 0;
			潜行模式 = 0;
			装备数据版本 = 1;
			综合仓库装备数据版本 = 1;
			PKhmtime = DateTime.Now;
			TMJCtime = DateTime.Now;
			XThmtime = DateTime.Now;
			FBtime = DateTime.Now;
			CWhmtime = DateTime.Now;
			SThmtime = DateTime.Now;
			Config = new ConfigClass();
			交易 = new 交易类();
			Client = netState_1;
			妖花青草 = false;
			NpcList = new ThreadSafeDictionary<int, NpcClass>();
			地面物品列表 = new ThreadSafeDictionary<double, 地面物品类>();
			土灵符坐标 = new Hashtable();
			攻击列表 = new List<攻击类>();
			玉连环 = new List<int>();
			FLD_追加哀鸿片野_HP上限 = 0.0;
			人物追加最大_HP = 0;
			人物追加最大_MP = 0;
			人物基本最大_HP = 0;
			FLD_装备_追加_障力恢复量 = 0;
			FLD_装备_追加_HP = 0;
			人物_气功_追加_HP = 0;
			人物基本最大_MP = 0;
			人物基本最大_障力 = 0;
			FLD_装备_追加_MP = 0;
			人物_气功_追加_MP = 0;
			FLD_攻击速度 = 100;
			人物_AP = 0;
			爆毒状态 = 0.0;
			刺_连消带打数量 = 0.0;
			升天武功点数 = 0;
			组队阶段 = 0;
			安全模式 = 0;
			当前操作NPC = 0;
			称号排名 = 0;
			行走状态id1 = 0;
			门派称号类型 = 0;
		}

		public bool GetSTQG(int int_109)
		{
			升天气功类 value;
			if (升天气功 != null && 升天气功.Count != 0)
			{
				return 升天气功.TryGetValue(int_109, out value);
			}
			return false;
		}

		public bool GetAddState(int int_109)
		{
			追加状态类 value;
			if (追加状态列表 != null && 追加状态列表.Count != 0)
			{
				return 追加状态列表.TryGetValue(int_109, out value);
			}
			return false;
		}

		public bool GetAddStateNew(int int_109)
		{
			追加状态New类 value;
			if (追加状态New列表 != null && 追加状态New列表.Count != 0)
			{
				return 追加状态New列表.TryGetValue(int_109, out value);
			}
			return false;
		}

		public bool GetAbnormalState(int int_109)
		{
			异常状态类 value;
			if (异常状态 != null && 异常状态.Count != 0)
			{
				return 异常状态.TryGetValue(int_109, out value);
			}
			return false;
		}

		public void 气功Clear()
		{
			for (int i = 0; i < 12; i++)
			{
				气功[i] = new 气功类(new byte[4]);
			}
		}

		public void 任务Clear()
		{
			任务 = new Dictionary<int, 任务类>();
		}

		public void addFLD_追加百分比_攻击(double double_264)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "addFLD_追加百分比_攻击");
			try
			{
				FLD_追加百分比_攻击 += double_264;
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
						((IDisposable)@lock).Dispose();
						num = 2;
						continue;
					default:
						if (@lock != null)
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

		public void delFLD_追加百分比_攻击(double double_264)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "dllFLD_追加百分比_攻击");
			try
			{
				FLD_追加百分比_攻击 -= double_264;
				if (!(FLD_追加百分比_攻击 >= 0.0))
				{
					FLD_追加百分比_攻击 = 0.0;
				}
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void addFLD_追加百分比_防御(double double_264)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "addFLD_追加百分比_防御");
			try
			{
				FLD_追加百分比_防御 += double_264;
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void delFLD_追加百分比_防御(double double_264)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "dllFLD_追加百分比_防御");
			try
			{
				FLD_追加百分比_防御 -= double_264;
				if (!(FLD_追加百分比_防御 >= 0.0))
				{
					FLD_追加百分比_防御 = 0.0;
				}
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void addFLD_装备_追加_武器_强化(int int_109)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "addFLD_装备_追加_武器_强化");
			try
			{
				FLD_装备_追加_武器_强化 += int_109;
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void delFLD_装备_追加_武器_强化(int int_109)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "dllFLD_装备_追加_武器_强化");
			try
			{
				FLD_装备_追加_武器_强化 -= int_109;
				if (FLD_装备_追加_武器_强化 < 0)
				{
					FLD_装备_追加_武器_强化 = 0;
				}
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void addFLD_装备_追加_防具_强化(int int_109)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "addFLD_装备_追加_防具_强化");
			try
			{
				FLD_装备_追加_防具_强化 += int_109;
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void delFLD_装备_追加_防具_强化(int int_109)
		{
			Lock @lock;
			@lock = new Lock(thisLock, "dllFLD_装备_追加_防具_强化");
			try
			{
				FLD_装备_追加_防具_强化 -= int_109;
				if (FLD_装备_追加_防具_强化 < 0)
				{
					FLD_装备_追加_防具_强化 = 0;
				}
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public bool 检查物品系统(Itimesx itimesx_0)
		{
			if (itimesx_0.属性类型 != 0)
			{
				if (itimesx_0.属性类型 == 1)
				{
					if (World.物品最高攻击值 != 0 && itimesx_0.属性数量 >= World.物品最高攻击值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 2)
				{
					if (World.物品最高防御值 != 0 && itimesx_0.属性数量 >= World.物品最高防御值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 3)
				{
					if (World.物品最高生命值 != 0 && itimesx_0.属性数量 >= World.物品最高生命值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 4)
				{
					if (World.物品最高内功值 != 0 && itimesx_0.属性数量 >= World.物品最高内功值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 5)
				{
					if (World.物品最高命中值 != 0 && itimesx_0.属性数量 >= World.物品最高命中值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 6)
				{
					if (World.物品最高回避值 != 0 && itimesx_0.属性数量 >= World.物品最高回避值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 7)
				{
					if (World.物品最高武功值 != 0 && itimesx_0.属性数量 >= World.物品最高武功值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 8)
				{
					if (World.物品最高气功值 != 0 && itimesx_0.属性数量 >= World.物品最高气功值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 9)
				{
					if (World.物品最高合成值 != 0 && itimesx_0.属性数量 >= World.物品最高合成值)
					{
						return true;
					}
				}
				else if (itimesx_0.属性类型 == 11 && World.物品最高合成值 != 0 && itimesx_0.属性数量 >= World.物品最高武防值)
				{
					return true;
				}
			}
			return false;
		}

		public void 封号(int int_109, string string_11, string string_12)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE      TBL_ACCOUNT      SET      FLD_ZT={1},FLD_NAME='{2}'      WHERE      FLD_ID='{0}'", Userid, int_109, string_12), "rxjhaccount");
			Client.Dispose();
		}

		public void 检查物品系统(string string_11, ref 物品类 物品类_0)
		{
			装备检测类 value;
			value = null;
			int num3;
			num3 = 0;
			string text;
			text = null;
			TimeSpan timeSpan;
			timeSpan = default(TimeSpan);
			DateTime value2;
			value2 = new DateTime(1970, 1, 1, 8, 0, 0);
			if (物品类_0.FLD_JSSJ > 物品类_0.FLD_KSSJ && DateTime.Now.Subtract(value2).TotalSeconds > (double)物品类_0.FLD_JSSJ)
			{
				GameMessage("Bạn có các mặt hàng đã hết hạn [" + 物品类_0.得到物品名称() + "],Hệ thống đã bị xóa ！", 9, "Nhắc nhở hết hạn thiết bị");
				物品类_0.Byte_Item = new byte[73];
				return;
			}
			switch (World.查非法物品)
			{
			case 2:
				物品类_0.得到物品属性方法(0, 0);
				if (!World.装备检测list.TryGetValue(物品类_0.FLD_RESIDE2, out value) || !检查物品系统2(物品类_0, value))
				{
					break;
				}
				text = $"SELECT  count(*)  FROM  Itme_Log  WHERE  ItmeId={BitConverter.ToInt32(物品类_0.物品全局ID, 0)}";
				try
				{
					num3 = (int)DBA.GetDBValue_3(text, "WebDb");
				}
				catch
				{
					num3 = -1;
				}
				if (num3 == 0)
				{
					Form1.WriteLine(77, "非法物品  " + string_11 + "  [" + Userid + "]-[" + UserName + "]  位置[" + 物品类_0.物品位置 + "]  编号[" + BitConverter.ToInt32(物品类_0.物品全局ID, 0) + "]  物品名称[" + 物品类_0.得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(物品类_0.物品数量, 0) + "]  属性:[" + 物品类_0.FLD_MAGIC0 + "," + 物品类_0.FLD_MAGIC1 + "," + 物品类_0.FLD_MAGIC2 + "," + 物品类_0.FLD_MAGIC3 + "," + 物品类_0.FLD_MAGIC4 + "]  绑定[" + 物品类_0.物品绑定 + "]  魂[" + 物品类_0.FLD_FJ_觉醒 + "]  进化[" + 物品类_0.FLD_FJ_进化 + "]");
					if (World.查非法物品操作 == 1)
					{
						物品类_0.Byte_Item = new byte[World.数据库单个物品大小];
					}
					else if (World.查非法物品操作 == 2)
					{
						封号(72, Userid, "查非法物品操作2-6");
					}
				}
				break;
			case 1:
				if (!World.查绑定非法物品 && 物品类_0.物品绑定)
				{
					break;
				}
				if (物品类_0.属性1.属性类型 != 0 && 检查物品系统(物品类_0.属性1))
				{
					Form1.WriteLine(77, "非法物品  " + string_11 + "  [" + Userid + "]-[" + UserName + "]  位置[" + 物品类_0.物品位置 + "]  编号[" + BitConverter.ToInt32(物品类_0.物品全局ID, 0) + "]  物品名称[" + 物品类_0.得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(物品类_0.物品数量, 0) + "]  属性:[" + 物品类_0.FLD_MAGIC0 + "," + 物品类_0.FLD_MAGIC1 + "," + 物品类_0.FLD_MAGIC2 + "," + 物品类_0.FLD_MAGIC3 + "," + 物品类_0.FLD_MAGIC4 + "]");
					if (World.查非法物品操作 == 1)
					{
						物品类_0.Byte_Item = new byte[World.数据库单个物品大小];
					}
					else if (World.查非法物品操作 == 2)
					{
						封号(72, Userid, "查非法物品操作2-1");
					}
				}
				else if (物品类_0.属性2.属性类型 != 0 && 检查物品系统(物品类_0.属性2))
				{
					Form1.WriteLine(77, "非法物品  " + string_11 + "  [" + Userid + "]-[" + UserName + "]  位置[" + 物品类_0.物品位置 + "]  编号[" + BitConverter.ToInt32(物品类_0.物品全局ID, 0) + "]  物品名称[" + 物品类_0.得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(物品类_0.物品数量, 0) + "]  属性:[" + 物品类_0.FLD_MAGIC0 + "," + 物品类_0.FLD_MAGIC1 + "," + 物品类_0.FLD_MAGIC2 + "," + 物品类_0.FLD_MAGIC3 + "," + 物品类_0.FLD_MAGIC4 + "]");
					if (World.查非法物品操作 == 1)
					{
						物品类_0.Byte_Item = new byte[World.数据库单个物品大小];
					}
					else if (World.查非法物品操作 == 2)
					{
						封号(72, Userid, "查非法物品操作2-2");
					}
				}
				else if (物品类_0.属性3.属性类型 != 0 && 检查物品系统(物品类_0.属性3))
				{
					Form1.WriteLine(77, "非法物品  " + string_11 + "  [" + Userid + "]-[" + UserName + "]  位置[" + 物品类_0.物品位置 + "]  编号[" + BitConverter.ToInt32(物品类_0.物品全局ID, 0) + "]  物品名称[" + 物品类_0.得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(物品类_0.物品数量, 0) + "]  属性:[" + 物品类_0.FLD_MAGIC0 + "," + 物品类_0.FLD_MAGIC1 + "," + 物品类_0.FLD_MAGIC2 + "," + 物品类_0.FLD_MAGIC3 + "," + 物品类_0.FLD_MAGIC4 + "]");
					if (World.查非法物品操作 == 1)
					{
						物品类_0.Byte_Item = new byte[World.数据库单个物品大小];
					}
					else if (World.查非法物品操作 == 2)
					{
						封号(72, Userid, "查非法物品操作2-3");
					}
				}
				else if (物品类_0.属性4.属性类型 != 0 && 检查物品系统(物品类_0.属性4))
				{
					Form1.WriteLine(77, "非法物品  " + string_11 + "  [" + Userid + "]-[" + UserName + "]  位置[" + 物品类_0.物品位置 + "]  编号[" + BitConverter.ToInt32(物品类_0.物品全局ID, 0) + "]  物品名称[" + 物品类_0.得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(物品类_0.物品数量, 0) + "]  属性:[" + 物品类_0.FLD_MAGIC0 + "," + 物品类_0.FLD_MAGIC1 + "," + 物品类_0.FLD_MAGIC2 + "," + 物品类_0.FLD_MAGIC3 + "," + 物品类_0.FLD_MAGIC4 + "]");
					if (World.查非法物品操作 == 1)
					{
						物品类_0.Byte_Item = new byte[World.数据库单个物品大小];
					}
					else if (World.查非法物品操作 == 2)
					{
						封号(72, Userid, "查非法物品操作2-4");
					}
				}
				else if ((物品类_0.FLD_RESIDE2 == 1 || 物品类_0.FLD_RESIDE2 == 4) && 物品类_0.FLD_FJ_觉醒 >= World.物品最高附魂值)
				{
					Form1.WriteLine(77, "非法物品  " + string_11 + "  [" + Userid + "]-[" + UserName + "]  位置[" + 物品类_0.物品位置 + "]  编号[" + BitConverter.ToInt32(物品类_0.物品全局ID, 0) + "]  物品名称[" + 物品类_0.得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(物品类_0.物品数量, 0) + "]  属性:[" + 物品类_0.FLD_MAGIC0 + "," + 物品类_0.FLD_MAGIC1 + "," + 物品类_0.FLD_MAGIC2 + "," + 物品类_0.FLD_MAGIC3 + "," + 物品类_0.FLD_MAGIC4 + "]");
					if (World.查非法物品操作 == 1)
					{
						物品类_0.Byte_Item = new byte[World.数据库单个物品大小];
					}
					else if (World.查非法物品操作 == 2)
					{
						封号(72, Userid, "查非法物品操作2-5");
					}
				}
				break;
			}
		}

		public bool 检查物品系统2(物品类 物品类_0, 装备检测类 装备检测类_0)
		{
			if ((装备检测类_0.物品最高攻击值 != 0 && 物品类_0.物品属性_攻击力增加 >= 装备检测类_0.物品最高攻击值) || (装备检测类_0.物品最高防御值 != 0 && 物品类_0.物品属性_防御力增加 >= 装备检测类_0.物品最高防御值) || (装备检测类_0.物品最高生命值 != 0 && 物品类_0.物品属性_生命力增加 >= 装备检测类_0.物品最高生命值) || (装备检测类_0.物品最高内功值 != 0 && 物品类_0.物品属性_内功力增加 >= 装备检测类_0.物品最高内功值) || (装备检测类_0.物品最高命中值 != 0 && 物品类_0.物品属性_命中率增加 >= 装备检测类_0.物品最高命中值) || (装备检测类_0.物品最高回避值 != 0 && 物品类_0.物品属性_回避率增加 >= 装备检测类_0.物品最高回避值) || (装备检测类_0.物品最高武功值 != 0 && 物品类_0.物品属性_武功攻击力 >= 装备检测类_0.物品最高武功值) || (装备检测类_0.物品最高气功值 != 0 && 物品类_0.物品属性_全部气功等级增加 >= 装备检测类_0.物品最高气功值))
			{
				return true;
			}
			if (装备检测类_0.物品最高附魂值 != 0)
			{
				return 物品类_0.FLD_FJ_觉醒 >= 装备检测类_0.物品最高附魂值;
			}
			return false;
		}

		public void 读出灵兽数据(long long_5, Players players_0)
		{
			int num;
			num = 11;
			try
			{
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable($"SELECT      *      FROM      TBL_XWWL_Cw      WHERE      ItmeId      ={long_5}");
				if (dBToDataTable.Rows.Count > 0)
				{
					人物灵兽 = new 灵兽类(long_5, Client, dBToDataTable, players_0);
					if (人物灵兽 != null)
					{
						人物灵兽.全服ID = 人物灵兽全服ID;
					}
					else
					{
						GameMessage("Lỗi triệu hồi linh thú, vui lòng liên hệ quản trị viên");
					}
				}
				dBToDataTable.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "读出灵兽数据出错      [" + Userid + "][" + UserName + "][" + long_5 + "]      " + ex.Message);
			}
		}

		public double 得到气功加成值(int int_109, int int_110, int int_111)
		{
			int num;
			num = 14;
			try
			{
				int num2;
				num2 = 0;
				using (Dictionary<int, 气功加成属性>.ValueCollection.Enumerator enumerator = World.气功加成.Values.GetEnumerator())
				{
					num2 = 0;
					气功加成属性 气功加成属性;
					气功加成属性 = null;
					double result;
					result = 0.0;
					int num3;
					num3 = 0;
					while (true)
					{
						bool flag5;
						flag5 = true;
						while (true)
						{
							IL_0039:
							num2 = 12;
							num3 = 12;
							bool flag2;
							flag2 = true;
							bool flag6;
							flag6 = true;
							while (true)
							{
								IL_004a:
								if (enumerator.MoveNext())
								{
									气功加成属性 = enumerator.Current;
									num2 = 10;
									num3 = 10;
									while (气功加成属性.FLD_JOB == int_109)
									{
										num2 = 6;
										num3 = 6;
										bool flag3;
										flag3 = true;
										bool flag7;
										flag7 = true;
										while (true)
										{
											IL_007f:
											num2 = 7;
											num3 = 7;
											while (气功加成属性.FLD_INDEX == int_110)
											{
												num2 = 9;
												num3 = 9;
												bool flag4;
												flag4 = true;
												bool flag8;
												flag8 = true;
												while (true)
												{
													IL_009b:
													num2 = 4;
													num3 = 4;
													while (true)
													{
														double num4;
														switch ((int_111 == 0) ? 1 : 3)
														{
														case 11:
															break;
														default:
															goto IL_0039;
														case 12:
															goto IL_004a;
														case 6:
															goto IL_007f;
														case 9:
															goto IL_009b;
														case 1:
															num4 = 气功加成属性.FLD_每点加成比率值1;
															goto IL_012b;
														case 3:
															num2 = 5;
															num3 = 5;
															goto case 5;
														case 5:
															num4 = 气功加成属性.FLD_每点加成比率值2;
															goto IL_012b;
														case 8:
															return result;
														case 4:
															continue;
														case 7:
															goto IL_0150;
														case 10:
															goto IL_0171;
														case 2:
															goto IL_018c;
															IL_012b:
															result = num4;
															num2 = 8;
															num3 = 8;
															goto case 8;
														}
														break;
													}
													break;
												}
												goto end_IL_0017;
												IL_0150:;
											}
											break;
										}
										break;
										IL_0171:;
									}
									break;
								}
								num2 = 2;
								num3 = 2;
								goto IL_018c;
								IL_018c:
								num2 = 11;
								num3 = 11;
								goto end_IL_0017;
							}
							break;
						}
					}
					end_IL_0017:;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到气功加成比率值出错      [" + Userid + "][" + UserName + "]" + ex.Message);
			}
			return 0.0;
		}

		public double 得到升天气功加成值(int int_109)
		{
			int num;
			num = 0;
			try
			{
				int num2;
				num2 = 1;
				升天气功总类 value;
				value = null;
				double result;
				result = 0.0;
				int num3;
				num3 = 1;
				while (true)
				{
					switch ((!World.升天气功List.TryGetValue(int_109, out value)) ? 3 : 0)
					{
					case 3:
						goto end_IL_0003;
					case 0:
						result = value.FLD_每点加成比率值;
						num2 = 2;
						num3 = 2;
						break;
					case 2:
						break;
					default:
						continue;
					}
					return result;
				}
				end_IL_0003:;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到升天气功加成比率值出错      [" + Userid + "][" + UserName + "]" + ex.Message);
			}
			return 0.0;
		}

		public double 得到单项气功增加值(int int_109)
		{
			if (int_109 <= 324)
			{
				if (int_109 <= 58)
				{
					switch (int_109)
					{
					case 58:
						return FLD_装备_追加_升天一护身气甲;
					case 33:
						return FLD_装备_追加_升天三怒意之火;
					case 0:
						return FLD_装备_追加_气功_0;
					case 1:
						return FLD_装备_追加_气功_1;
					case 2:
						return FLD_装备_追加_气功_2;
					case 3:
						return FLD_装备_追加_气功_3;
					case 4:
						return FLD_装备_追加_气功_4;
					case 5:
						return FLD_装备_追加_气功_5;
					case 6:
						return FLD_装备_追加_气功_6;
					case 7:
						return FLD_装备_追加_气功_7;
					case 8:
						return FLD_装备_追加_气功_8;
					case 9:
						return FLD_装备_追加_气功_9;
					case 10:
						return FLD_装备_追加_气功_10;
					case 11:
						return FLD_装备_追加_气功_11;
					case 13:
						return FLD_装备_追加_升天三火龙之火;
					case 25:
						return FLD_装备_追加_升天一护身罡气;
					}
				}
				else
				{
					switch (int_109)
					{
					case 170:
						return FLD_装备_追加_升天三无情打击;
					case 150:
						return FLD_装备_追加_升天二万物回春;
					}
					switch (int_109)
					{
					case 310:
						return FLD_装备_追加_升天一遁出逆境;
					case 311:
						return FLD_装备_追加_升天二穷途末路;
					case 313:
						return FLD_装备_追加_升天四红月狂风;
					case 314:
						return FLD_装备_追加_升天四毒蛇出洞;
					case 321:
						return FLD_装备_追加_升天二天地同寿;
					case 322:
						return FLD_装备_追加_升天三火凤临朝;
					case 323:
						return FLD_装备_追加_升天四红月狂风;
					case 324:
						return FLD_装备_追加_升天四毒蛇出洞;
					}
				}
			}
			else
			{
				switch (int_109)
				{
				case 352:
					return FLD_装备_追加_升天三明镜止水;
				case 353:
					return FLD_装备_追加_升天四满月狂风;
				case 354:
					return FLD_装备_追加_升天四望梅添花;
				case 370:
					return FLD_装备_追加_升天一夜魔缠身;
				case 371:
					return FLD_装备_追加_升天二顺水推舟;
				case 373:
					return FLD_装备_追加_升天四满月狂风;
				case 374:
					return FLD_装备_追加_升天四烈日炎炎;
				case 380:
					return FLD_装备_追加_升天一力劈华山;
				case 381:
					return FLD_装备_追加_升天一长虹贯日;
				case 382:
					return FLD_装备_追加_升天一金钟罡气;
				case 383:
					return FLD_装备_追加_升天一运气行心;
				case 384:
					return FLD_装备_追加_升天一正本培源;
				case 385:
					return FLD_装备_追加_升天一运气疗伤;
				case 386:
					return FLD_装备_追加_升天一百变神行;
				case 387:
					return FLD_装备_追加_升天一狂风天意;
				case 390:
					return FLD_装备_追加_升天一飞花点翠;
				case 391:
					return FLD_装备_追加_升天二三潭映月;
				case 392:
					return FLD_装备_追加_升天三子夜秋歌;
				case 393:
					return FLD_装备_追加_升天四红月狂风;
				case 394:
					return FLD_装备_追加_升天四悬丝诊脉;
				case 330:
					return FLD_装备_追加_升天一破甲刺魂;
				case 331:
					return FLD_装备_追加_升天二以退为进;
				case 333:
					return FLD_装备_追加_升天四红月狂风;
				case 334:
					return FLD_装备_追加_升天四毒蛇出洞;
				case 340:
					return FLD_装备_追加_升天一绝影射魂;
				case 341:
					return FLD_装备_追加_升天二千钧压驼;
				case 342:
					return FLD_装备_追加_升天三天外三矢;
				case 343:
					return FLD_装备_追加_升天四满月狂风;
				case 344:
					return FLD_装备_追加_升天四烈日炎炎;
				case 561:
					return FLD_装备_追加_升天一夺命连环;
				case 562:
					return FLD_装备_追加_升天一电光石火;
				case 563:
					return FLD_装备_追加_升天一精益求精;
				case 564:
					return FLD_装备_追加_升天四红月狂风;
				case 565:
					return FLD_装备_追加_升天四毒蛇出洞;
				case 600:
					return FLD_装备_追加_升天一行风弄舞;
				case 601:
					return FLD_装备_追加_升天二天魔护体;
				case 602:
					return FLD_装备_追加_升天三内息行心;
				case 603:
					return FLD_装备_追加_升天四长虹贯天;
				case 604:
					return FLD_装备_追加_升天四哀鸿遍野;
				case 700:
					return FLD_装备_追加_升天三以柔克刚;
				case 701:
					return FLD_装备_追加_升天四长虹贯天;
				case 702:
					return FLD_装备_追加_升天四哀鸿遍野;
				}
			}
			return 0.0;
		}

		public void 更新气功()
		{
			int num;
			num = 5;
			int num12;
			num12 = 0;
			Lock @lock;
			@lock = new Lock(thisLock, "更新气功");
			try
			{
				double num15;
				num15 = 0.0;
				byte[] array;
				array = null;
				double num16;
				num16 = 0.0;
				double num17;
				num17 = 0.0;
				double num18;
				num18 = 0.0;
				int num19;
				num19 = 0;
				double num20;
				num20 = 0.0;
				double num21;
				num21 = 0.0;
				double num2;
				num2 = 0.0;
				double num3;
				num3 = 0.0;
				double num4;
				num4 = 0.0;
				double num5;
				num5 = 0.0;
				double num6;
				num6 = 0.0;
				SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator enumerator;
				enumerator = default(SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator);
				int num7;
				num7 = 0;
				double num8;
				num8 = 0.0;
				double num9;
				num9 = 0.0;
				double num10;
				num10 = 0.0;
				升天气功类 升天气功类;
				升天气功类 = null;
				bool flag;
				flag = true;
				bool flag8;
				flag8 = true;
				while (true)
				{
					IL_00cd:
					人物_气功_追加_HP = 0;
					人物_气功_追加_MP = 0;
					FLD_人物_气功_攻击 = 0.0;
					FLD_人物_气功_防御 = 0;
					FLD_人物_气功_命中 = 0;
					FLD_人物_气功_回避 = 0;
					FLD_人物_追加百分比_回避 = 0.0;
					FLD_追加百分比_命中 = 0.0;
					FLD_人物_气功_负重 = 0;
					FLD_人物_气功_武功攻击力增加百分比 = 0.0;
					FLD_人物_气功_武功防御力增加百分比 = 0.0;
					人物_气功_追加_武功防御力 = 0;
					int num11;
					num11 = 0;
					num12 = 98;
					int num13;
					num13 = 98;
					while (true)
					{
						bool flag9;
						flag9 = true;
						while (true)
						{
							IL_016f:
							num12 = 200;
							num13 = 200;
							bool flag2;
							flag2 = true;
							bool flag10;
							flag10 = true;
							while (true)
							{
								IL_0186:
								if (num11 < 12)
								{
									array = 气功[num11].气功_byte;
									num12 = 120;
									num13 = 120;
									bool flag3;
									flag3 = true;
									while (array[0] != byte.MaxValue)
									{
										num12 = 69;
										num13 = 69;
										bool flag4;
										flag4 = true;
										bool flag11;
										flag11 = true;
										while (true)
										{
											IL_01c7:
											num12 = 3;
											num13 = 3;
											while (BitConverter.ToInt16(array, 0) > 0)
											{
												num12 = 237;
												num13 = 237;
												bool flag5;
												flag5 = true;
												bool flag12;
												flag12 = true;
												while (true)
												{
													IL_01e9:
													num15 = BitConverter.ToInt16(array, 0);
													num12 = 246;
													num13 = 246;
													while (num15 > 0.0)
													{
														num12 = 227;
														num13 = 227;
														bool flag6;
														flag6 = true;
														bool flag13;
														flag13 = true;
														while (true)
														{
															IL_021d:
															num17 = num15 + (double)FLD_装备_追加_气功 + (double)FLD_人物_追加_气功 + (double)人物_WX_BUFF_气功 + 得到单项气功增加值(num11) + (double)FLD_药品_追加_气功;
															num18 = 得到气功加成值(Player_Job, num11, 0);
															num19 = Player_Job;
															num12 = 189;
															num13 = 189;
															bool flag7;
															flag7 = true;
															bool flag14;
															flag14 = true;
															while (true)
															{
																IL_0279:
																switch (num19)
																{
																case 13:
																	num12 = 117;
																	break;
																case 12:
																	num12 = 208;
																	break;
																case 11:
																	num12 = 109;
																	break;
																case 10:
																	num12 = 191;
																	break;
																case 9:
																	num12 = 195;
																	break;
																case 8:
																	num12 = 111;
																	break;
																case 7:
																	num12 = 30;
																	break;
																case 6:
																	num12 = 138;
																	break;
																case 5:
																	num12 = 14;
																	break;
																case 4:
																	num12 = 24;
																	break;
																case 3:
																	num12 = 50;
																	break;
																case 2:
																	num12 = 121;
																	break;
																case 1:
																	num12 = 211;
																	break;
																default:
																	num12 = 67;
																	break;
																}
																while (true)
																{
																	switch (num12)
																	{
																	case 98:
																	case 125:
																		goto IL_016f;
																	case 200:
																		goto IL_0186;
																	case 69:
																		goto IL_01c7;
																	case 237:
																		goto IL_01e9;
																	case 227:
																		goto IL_021d;
																	case 189:
																		goto IL_0279;
																	case 10:
																		if (num21 < 1.0)
																		{
																			num12 = 210;
																			num13 = 210;
																			goto case 210;
																		}
																		goto case 70;
																	case 12:
																		if (num5 < 1.0)
																		{
																			num12 = 86;
																			num13 = 86;
																			goto case 86;
																		}
																		goto case 5;
																	case 21:
																		if (Player_Job_leve == 3)
																		{
																			num12 = 131;
																			num13 = 131;
																			goto case 131;
																		}
																		num12 = 82;
																		num13 = 82;
																		goto case 82;
																	case 42:
																		num12 = 140;
																		num13 = 140;
																		goto IL_3660;
																	case 59:
																		num12 = 162;
																		num13 = 162;
																		goto IL_3660;
																	case 67:
																		num12 = 172;
																		num13 = 172;
																		goto IL_3660;
																	case 82:
																		if (Player_Job_leve == 4)
																		{
																			num12 = 11;
																			num13 = 11;
																			goto case 11;
																		}
																		num12 = 186;
																		num13 = 186;
																		goto case 186;
																	case 11:
																		base.流星漫天 += 10.0;
																		num12 = 150;
																		num13 = 150;
																		goto IL_3660;
																	case 85:
																		num12 = 128;
																		num13 = 128;
																		goto IL_3660;
																	case 86:
																		num5 = 1.0;
																		num12 = 5;
																		num13 = 5;
																		goto case 5;
																	case 5:
																		FLD_人物_气功_攻击 = (int)(num5 + 0.5);
																		num12 = 178;
																		num13 = 178;
																		goto IL_3660;
																	case 96:
																		if (num6 < 1.0)
																		{
																			num12 = 108;
																			num13 = 108;
																			goto case 108;
																		}
																		goto case 64;
																	case 100:
																		num12 = 174;
																		num13 = 174;
																		goto IL_3660;
																	case 105:
																		num12 = 103;
																		num13 = 103;
																		goto IL_3660;
																	case 108:
																		num6 = 1.0;
																		num12 = 64;
																		num13 = 64;
																		goto case 64;
																	case 64:
																		FLD_人物_气功_攻击 = (int)(num6 + 0.5);
																		num12 = 102;
																		num13 = 102;
																		goto IL_3660;
																	case 110:
																		num12 = 224;
																		num13 = 224;
																		goto IL_3660;
																	case 119:
																		num12 = 37;
																		num13 = 37;
																		goto IL_3660;
																	case 131:
																		base.流星漫天 += 5.0;
																		num12 = 73;
																		num13 = 73;
																		goto IL_3660;
																	case 133:
																		if (num3 < 1.0)
																		{
																			num12 = 197;
																			num13 = 197;
																			goto case 197;
																		}
																		goto case 173;
																	case 137:
																		num12 = 6;
																		num13 = 6;
																		goto IL_3660;
																	case 148:
																		if (num16 < 1.0)
																		{
																			num12 = 228;
																			num13 = 228;
																			goto case 228;
																		}
																		goto case 176;
																	case 156:
																		num12 = 243;
																		num13 = 243;
																		goto IL_3660;
																	case 161:
																		num12 = 182;
																		num13 = 182;
																		goto IL_3660;
																	case 164:
																		num12 = 18;
																		num13 = 18;
																		goto IL_3660;
																	case 184:
																		if (num4 < 1.0)
																		{
																			num12 = 38;
																			num13 = 38;
																			goto case 38;
																		}
																		goto case 35;
																	case 38:
																		num4 = 1.0;
																		num12 = 35;
																		num13 = 35;
																		goto case 35;
																	case 35:
																		FLD_人物_气功_攻击 = (int)(num4 + 0.5);
																		num12 = 43;
																		num13 = 43;
																		goto IL_3660;
																	case 186:
																		if (Player_Job_leve == 5)
																		{
																			num12 = 58;
																			num13 = 58;
																			goto case 58;
																		}
																		num12 = 167;
																		num13 = 167;
																		goto case 167;
																	case 58:
																		base.流星漫天 += 15.0;
																		num12 = 65;
																		num13 = 65;
																		goto IL_3660;
																	case 167:
																		if (Player_Job_leve >= 6)
																		{
																			num12 = 163;
																			num13 = 163;
																			goto case 163;
																		}
																		goto IL_3660;
																	case 163:
																		base.流星漫天 += 20.0;
																		num12 = 71;
																		num13 = 71;
																		goto IL_3660;
																	case 197:
																		num3 = 1.0;
																		num12 = 173;
																		num13 = 173;
																		goto case 173;
																	case 173:
																		FLD_人物_气功_攻击 = (int)(num3 + 0.5);
																		num12 = 144;
																		num13 = 144;
																		goto IL_3660;
																	case 207:
																		if (num2 < 1.0)
																		{
																			num12 = 77;
																			num13 = 77;
																			goto case 77;
																		}
																		goto case 122;
																	case 77:
																		num2 = 1.0;
																		num12 = 122;
																		num13 = 122;
																		goto case 122;
																	case 122:
																		FLD_人物_气功_攻击 = (int)(num2 + 0.5);
																		num12 = 51;
																		num13 = 51;
																		goto IL_3660;
																	case 209:
																		num12 = 91;
																		num13 = 91;
																		goto IL_3660;
																	case 210:
																		num21 = 1.0;
																		num12 = 70;
																		num13 = 70;
																		goto case 70;
																	case 70:
																		FLD_人物_气功_攻击 = (int)(num21 + 0.5);
																		base.刺_荆轲之怒 = num17 * 得到气功加成值(Player_Job, num11, 1);
																		num12 = 25;
																		num13 = 25;
																		goto IL_3660;
																	case 214:
																		num12 = 66;
																		num13 = 66;
																		goto IL_3660;
																	case 222:
																		if (num20 < 1.0)
																		{
																			num12 = 79;
																			num13 = 79;
																			goto case 79;
																		}
																		goto case 115;
																	case 79:
																		num20 = 1.0;
																		num12 = 115;
																		num13 = 115;
																		goto case 115;
																	case 115:
																		FLD_人物_气功_攻击 = (int)(num20 + 0.5);
																		num12 = 171;
																		num13 = 171;
																		goto IL_3660;
																	case 228:
																		num16 = 1.0;
																		num12 = 176;
																		num13 = 176;
																		goto case 176;
																	case 176:
																		FLD_人物_气功_攻击 = (int)(num16 + 0.5);
																		num12 = 194;
																		num13 = 194;
																		goto IL_3660;
																	case 208:
																		goto KHI_CONG_PHU_SU;
																	case 195:
																		goto KHI_CONG_TU_HAO;
																	case 191:
																		goto KHI_CONG_DIEU_YEN;
																	case 138:
																		goto KHI_CONG_QUYEN_SU;
																	case 121:
																		goto KHI_CONG_DHL;
																	case 117:
																		goto KHI_CONG_HBQ;
																	case 111:
																		goto KHI_CONG_CAM_SU;
																	case 109:
																		goto KHI_CONG_NINJA;
																	case 50:
																		goto KHI_CONG_DAI_PHU;
																	case 30:
																		goto KHI_CONG_CUNG_THU;
																	case 24:
																		goto KHI_CONG_THUONG_HAO;
																	case 14:
																		goto KHI_CONG_KIEM_KHACH;
																	case 211:
																		goto KHI_CONG_DAO_KHACH;
																	case 246:
																		goto IL_20a5;
																	case 3:
																		goto IL_20c9;
																	case 120:
																		goto IL_20ec;
																	case 49:
																		goto IL_211a;
																	case 216:
																		goto IL_3588;
																	case 187:
																		goto IL_3595;
																	case 149:
																		goto IL_3612;
																	case 112:
																		goto IL_361c;
																	case 0:
																	case 1:
																	case 2:
																	case 4:
																	case 6:
																	case 7:
																	case 8:
																	case 9:
																	case 13:
																	case 15:
																	case 16:
																	case 17:
																	case 18:
																	case 19:
																	case 20:
																	case 22:
																	case 23:
																	case 25:
																	case 26:
																	case 27:
																	case 28:
																	case 29:
																	case 31:
																	case 32:
																	case 33:
																	case 34:
																	case 36:
																	case 37:
																	case 39:
																	case 40:
																	case 41:
																	case 43:
																	case 44:
																	case 45:
																	case 46:
																	case 47:
																	case 48:
																	case 51:
																	case 52:
																	case 53:
																	case 54:
																	case 55:
																	case 56:
																	case 57:
																	case 60:
																	case 61:
																	case 62:
																	case 63:
																	case 65:
																	case 66:
																	case 68:
																	case 71:
																	case 72:
																	case 73:
																	case 74:
																	case 75:
																	case 76:
																	case 78:
																	case 80:
																	case 81:
																	case 83:
																	case 84:
																	case 87:
																	case 88:
																	case 89:
																	case 90:
																	case 91:
																	case 92:
																	case 93:
																	case 94:
																	case 95:
																	case 97:
																	case 99:
																	case 101:
																	case 102:
																	case 103:
																	case 104:
																	case 106:
																	case 107:
																	case 113:
																	case 114:
																	case 116:
																	case 118:
																	case 123:
																	case 124:
																	case 126:
																	case 127:
																	case 128:
																	case 129:
																	case 130:
																	case 132:
																	case 134:
																	case 135:
																	case 136:
																	case 139:
																	case 140:
																	case 141:
																	case 142:
																	case 143:
																	case 144:
																	case 145:
																	case 146:
																	case 147:
																	case 150:
																	case 151:
																	case 152:
																	case 153:
																	case 154:
																	case 155:
																	case 157:
																	case 158:
																	case 159:
																	case 160:
																	case 162:
																	case 165:
																	case 166:
																	case 168:
																	case 169:
																	case 170:
																	case 171:
																	case 172:
																	case 174:
																	case 175:
																	case 177:
																	case 178:
																	case 179:
																	case 180:
																	case 181:
																	case 182:
																	case 183:
																	case 185:
																	case 188:
																	case 190:
																	case 192:
																	case 193:
																	case 194:
																	case 196:
																	case 198:
																	case 199:
																	case 201:
																	case 202:
																	case 203:
																	case 204:
																	case 205:
																	case 206:
																	case 212:
																	case 213:
																	case 215:
																	case 217:
																	case 218:
																	case 219:
																	case 220:
																	case 221:
																	case 223:
																	case 224:
																	case 225:
																	case 226:
																	case 229:
																	case 230:
																	case 231:
																	case 232:
																	case 233:
																	case 234:
																	case 235:
																	case 236:
																	case 238:
																	case 239:
																	case 240:
																	case 241:
																	case 242:
																	case 243:
																	case 244:
																	case 245:
																		goto IL_3660;
																	}
																	break;
																	KHI_CONG_DAO_KHACH: // khi cong dao
																	#region JOB 1
																	switch (num11) 
																	{
																	default:
																		num12 = 161;
																		break;
																	case 0:
																		num20 = (double)FLD_最小攻击 * num17 * num18 / 100.0 / 2.0;
																		num12 = 222;
																		break;
																	case 1:
																		FLD_人物_气功_命中 = (int)((double)FLD_命中 * (0.1 + num17 * num18));
																		num12 = 39;
																		break;
																	case 2:
																		base.刀_连环飞舞 = 10.0 + num17 * num18;
																		num12 = 217;
																		break;
																	case 3:
																		base.狂风万破 = num17 * num18;
																		num12 = 183;
																		break;
																	case 4:
																		FLD_人物_气功_防御 = (int)((double)FLD_防御 * num17 * num18);
																		人物_气功_追加_HP = (int)(num17 * 得到气功加成值(Player_Job, num11, 1));
																		num12 = 17;
																		break;
																	case 5:
																		base.破甲几率 = 5.0 + num17 * num18;
																		num12 = 46;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 23;
																		break;
																	case 7:
																		base.真武绝击 = num17 * num18;
																		num12 = 7;
																		break;
																	case 8:
																		base.怪反伤几率 = 10.0 + num17 * num18;
																		base.人反伤几率 = 3.0 + num17 * 得到气功加成值(Player_Job, num11, 1);
																		num12 = 32;
																		break;
																	case 9:
																		base.暗影绝杀 = 5.0 + num17 * num18;
																		num12 = 221;
																		break;
																	case 10:
																		base.刀_梵音破镜 = num17 * num18;
																		num12 = 238;
																		break;
																	case 11:
																		base.流光乱舞 = num17 * num18;
																		num12 = 218;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_KIEM_KHACH: // khi cong kiem
																	#region JOB 2
																	switch (num11)
																	{
																	default:
																		num12 = 137;
																		break;
																	case 0:
																		base.医_运气疗心 = num17 * num18;
																		num12 = 235;
																		break;
																	case 1:
																		base.医_太极心法 = num17 * num18;
																		num12 = 196;
																		break;
																	case 2:
																		人物_气功_追加_HP = (int)(num17 * num18);
																		num12 = 104;
																		break;
																	case 3:
																		人物_气功_追加_MP = (int)(num17 * num18);
																		num12 = 213;
																		break;
																	case 4:
																		base.医_妙手回春 = 10.0 + num17 * num18;
																		num12 = 175;
																		break;
																	case 5:
																		base.医_长攻击力 = num17 * num18;
																		num12 = 180;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 142;
																		break;
																	case 7:
																		base.真武绝击 = num17 * num18;
																		num12 = 154;
																		break;
																	case 8:
																		base.医_吸星大法 = num17 * num18;
																		num12 = 193;
																		break;
																	case 9:
																		base.医_狂意护体 = num17 * num18;
																		num12 = 159;
																		break;
																	case 10:
																		base.医_无中生有 = num17 * num18;
																		num12 = 72;
																		break;
																	case 11:
																		base.医_九天真气 = num17 * num18;
																		num12 = 215;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_THUONG_HAO:// khi cong thuong
																	#region JOB 3
																	switch (num11)
																	{
																	default:
																		num12 = 209;
																		break;
																	case 0:
																		FLD_追加百分比_命中 = num17 * num18;
																		num12 = 9;
																		break;
																	case 1:
																		base.弓_猎鹰之眼 = (int)(num17 * num18);
																		num12 = 245;
																		break;
																	case 2:
																		num6 = (double)FLD_最小攻击 * num17 * num18 / 100.0 / 2.0;
																		num12 = 96;
																		break;
																	case 3:
																		base.狂风万破 = num17 * num18;
																		num12 = 230;
																		break;
																	case 4:
																		人物_气功_追加_HP = (int)(num17 * num18);
																		num12 = 54;
																		break;
																	case 5:
																		base.弓_锐利之箭 = 5.0 + num17 * num18;
																		num12 = 166;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 201;
																		break;
																	case 7:
																		base.弓_心神凝聚 = 10.0 + num17 * num18;
																		num12 = 62;
																		break;
																	case 8:
																		base.弓_流星三矢 = 10.0 + num17 * num18;
																		num12 = 146;
																		break;
																	case 9:
																		base.弓_回流真气 = num17 * num18;
																		num12 = 107;
																		break;
																	case 10:
																		base.弓_无明暗矢 = num17 * num18;
																		num12 = 52;
																		break;
																	case 11:
																		base.弓_致命绝杀 = 10.0 + num17 * num18;
																		num12 = 188;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_CUNG_THU:// khi cong cung
																	#region JOB 4
																	switch (num11) 
																	{
																	default:
																		num12 = 156;
																		break;
																	case 0:
																		num3 = (double)FLD_最大攻击 * num17 * num18 / 100.0 / 5.0;
																		num12 = 133;
																		break;
																	case 1:
																		人物_气功_追加_HP = (int)(num17 * num18);
																		num12 = 143;
																		break;
																	case 2:
																		人物_气功_追加_MP = (int)(num17 * num18);
																		num12 = 31;
																		break;
																	case 3:
																		FLD_人物_气功_防御 = (int)(num17 * num18);
																		人物_气功_追加_武功防御力 = (int)(num17 * 得到气功加成值(Player_Job, num11, 1));
																		FLD_人物_气功_武功防御力增加百分比 = (double)人物_气功_追加_武功防御力 * (1.0 - World.武功防降低百分比) * 0.01;
																		num12 = 225;
																		break;
																	case 4:
																		FLD_人物_气功_武功攻击力增加百分比 = num17 * num18;
																		num12 = 93;
																		break;
																	case 5:
																		base.琴师_高山流水 = num17 * num18;
																		num12 = 240;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 2;
																		break;
																	case 7:
																		base.琴师_岳阳三醉 = num17 * num18;
																		num12 = 114;
																		break;
																	case 8:
																		base.琴师_梅花三弄 = num17 * num18;
																		num12 = 126;
																		break;
																	case 9:
																		base.琴师_鸾凤和鸣 = num17 * num18;
																		num12 = 141;
																		break;
																	case 10:
																		base.琴师_阳明春晓 = num17 * num18;
																		num12 = 88;
																		break;
																	case 11:
																		base.琴师_潇湘雨夜 = num17 * num18;
																		num12 = 47;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_DAI_PHU:// khi cong dai phu
																	#region JOB 5
																	switch (num11) 
																	{
																	default:
																		num12 = 42;
																		break;
																	case 0:
																		FLD_人物_气功_防御 = (int)(num17 * num18);
																		num12 = 0;
																		break;
																	case 1:
																		base.枪_运气疗伤 = num17 * num18 + 0.1;
																		num12 = 27;
																		break;
																	case 2:
																		base.枪_连环飞舞 = 10.0 + num17 * num18;
																		num12 = 78;
																		break;
																	case 3:
																		base.狂风万破 = num17 * num18;
																		num12 = 1;
																		break;
																	case 4:
																		人物_气功_追加_HP = (int)(num17 * num18);
																		num12 = 83;
																		break;
																	case 5:
																		base.枪_转攻为守 = 5.0 + num17 * num18;
																		num12 = 60;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 205;
																		break;
																	case 7:
																		base.枪_狂神降世 = num17 * num18;
																		num12 = 36;
																		break;
																	case 8:
																		FLD_人物_气功_武功攻击力增加百分比 = num17 * num18;
																		base.枪_连环飞舞 *= 1.0 + num17 * 得到气功加成值(Player_Job, num11, 1);
																		num12 = 136;
																		break;
																	case 9:
																		base.枪_末日狂舞 = num17 * num18;
																		num12 = 53;
																		break;
																	case 10:
																		base.枪_怒意之吼 = num17 * num18;
																		num12 = 134;
																		break;
																	case 11:
																		FLD_人物_气功_武功防御力增加百分比 = num17 * num18;
																		num12 = 135;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_NINJA:// khi cong ninja
																	#region JOB 6
																	switch (num11)
																	{
																	default:
																		num12 = 119;
																		break;
																	case 0:
																		base.梅_障力激活 = 5.0 + num17;
																		num12 = 68;
																		break;
																	case 1:
																		base.梅_障力运用 = 10.0 + num17 * num18;
																		num12 = 233;
																		break;
																	case 2:
																		FLD_人物_追加百分比_回避 = 0.1 + num17 * num18;
																		num12 = 206;
																		break;
																	case 3:
																		base.梅_玄武神功 = num17 * num18;
																		num12 = 89;
																		break;
																	case 4:
																		base.梅_玄武的指点 = 8.0 + num17 * num18;
																		FLD_人物_气功_攻击 = (double)FLD_最大攻击 * num17 * 得到气功加成值(Player_Job, num11, 1) / 2.0;
																		num12 = 48;
																		break;
																	case 5:
																		base.梅_玄武强击 = num17;
																		num12 = 155;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 170;
																		break;
																	case 7:
																		base.梅_玄武危化 = num17 * num18;
																		num12 = 13;
																		break;
																	case 8:
																		base.梅_障力恢复 = num17 * num18;
																		num12 = 33;
																		break;
																	case 9:
																		base.梅_嫉妒的化身 = num17 * num18;
																		num12 = 127;
																		break;
																	case 10:
																		base.梅_愤怒爆发 = num17 * num18;
																		num12 = 169;
																		break;
																	case 11:
																		base.梅_吸血进击 = num17 * num18;
																		num12 = 123;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_CAM_SU:// khi cong cam su
																	#region JOB 7
																	switch (num11) 
																	{
																	default:
																		num12 = 214;
																		break;
																	case 0:
																		num2 = (double)FLD_最小攻击 * num17 * num18 / 100.0 / 2.0;
																		num12 = 207;
																		break;
																	case 1:
																		FLD_人物_气功_命中 = (int)((double)FLD_命中 * (0.1 + num17 * num18));
																		num12 = 80;
																		break;
																	case 2:
																		FLD_人物_追加百分比_回避 = 0.1 + num17 * num18;
																		num12 = 97;
																		break;
																	case 3:
																		base.狂风万破 = num17 * num18;
																		num12 = 226;
																		break;
																	case 4:
																		base.韩_天魔狂血 = num17 * num18;
																		num12 = 75;
																		break;
																	case 5:
																		base.韩_追骨吸元 = num17 * num18;
																		num12 = 145;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 40;
																		break;
																	case 7:
																		base.破甲几率 = 5.0 + num17 * num18;
																		num12 = 158;
																		break;
																	case 8:
																		base.真武绝击 = num17 * num18;
																		num12 = 157;
																		break;
																	case 9:
																		base.韩_火龙问鼎 = num17 * num18;
																		num12 = 204;
																		break;
																	case 10:
																		base.流光乱舞 = num17 * num18;
																		num12 = 63;
																		break;
																	case 11:
																		base.暗影绝杀 = 5.0 + num17 * num18;
																		num12 = 41;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_HBQ:// khi cong HBQ
																	#region JOB 8
																	switch (num11) 
																	{
																	default:
																		num12 = 100;
																		break;
																	case 0:
																		base.神女运气行心 = num17 * num18;
																		num12 = 76;
																		break;
																	case 1:
																		base.神女太极心法 = num17 * num18;
																		num12 = 152;
																		break;
																	case 2:
																		base.神女神力激发 = num17 * num18;
																		num12 = 229;
																		break;
																	case 3:
																		base.神女杀星义气 = num17 * num18;
																		num12 = 199;
																		break;
																	case 4:
																		人物_气功_追加_MP = (int)(num17 * num18);
																		num12 = 124;
																		break;
																	case 5:
																		base.气沉丹田 = num17 * num18;
																		num12 = 81;
																		break;
																	case 6:
																		base.神女黑花漫开 = num17 * num18;
																		num12 = 192;
																		break;
																	case 7:
																		base.神女妙手回春 = num17 * num18;
																		num12 = 57;
																		break;
																	case 8:
																		base.神女长功击力 = num17 * num18;
																		num12 = 147;
																		break;
																	case 9:
																		base.神女黑花集中 = num17 * num18;
																		num12 = 160;
																		break;
																	case 10:
																		base.神女真武绝击 = num17 * num18;
																		num12 = 74;
																		break;
																	case 11:
																		base.神女万毒不侵 = num17 * num18;
																		num12 = 239;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_DHL:// khi cong DHL
																	#region JOB 9
																	switch (num11) 
																	{
																	default:
																		num12 = 59;
																		break;
																	case 0:
																		num16 = (double)FLD_最大攻击 * num17 * num18 / 100.0 / 5.0;
																		num12 = 148;
																		break;
																	case 1:
																		FLD_人物_追加百分比_回避 = 0.1 + num17 * num18;
																		num12 = 202;
																		break;
																	case 2:
																		base.剑_连环飞舞 = 10.0 + num17 * num18;
																		num12 = 130;
																		break;
																	case 3:
																		base.剑_破天一剑 = num17 * num18 * 0.01;
																		num12 = 244;
																		break;
																	case 4:
																		base.狂风万破 = num17 * num18;
																		num12 = 92;
																		break;
																	case 5:
																		base.剑_移花接木 = num17 * num18;
																		num12 = 139;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 101;
																		break;
																	case 7:
																		base.剑_怒海狂澜 = num17 * num18;
																		num12 = 113;
																		break;
																	case 8:
																		base.剑_回柳身法 = num17 * num18;
																		FLD_人物_气功_武功攻击力增加百分比 = num17 * 得到气功加成值(Player_Job, num11, 1);
																		num12 = 56;
																		break;
																	case 9:
																		base.剑_无坚不摧 = num17 * num18;
																		num12 = 236;
																		break;
																	case 10:
																		base.剑_乘胜追击 = num17 * num18;
																		num12 = 232;
																		break;
																	case 11:
																		base.剑_冲冠一怒 = 5.0 + num17 * num18;
																		num12 = 90;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_QUYEN_SU:// khi cong quyn su
																	#region JOB 10
																	switch (num11) 
																	{
																	default:
																		num12 = 85;
																		break;
																	case 0:
																		num21 = (double)FLD_最小攻击 * num17 * num18 / 100.0 / 2.0;
																		num12 = 10;
																		break;
																	case 1:
																		base.刺_三花聚顶 = 10.0 + num17 * num18;
																		num12 = 116;
																		break;
																	case 2:
																		base.刺_连环飞舞 = 10.0 + num17 * num18;
																		num12 = 153;
																		break;
																	case 3:
																		base.刺_心神凝聚 = 10.0 + num17 * num18;
																		num12 = 223;
																		break;
																	case 4:
																		base.刺_致手绝命 = num17 * num18;
																		num12 = 231;
																		break;
																	case 5:
																		base.刺_以怒还怒 = num17 * num18;
																		num12 = 177;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 15;
																		break;
																	case 7:
																		base.刺_先发制人 = num17 * num18;
																		num12 = 219;
																		break;
																	case 8:
																		base.刺_千蛛万手 = num17 * num18;
																		num12 = 20;
																		break;
																	case 9:
																		base.刺_连消带打 = num17 * num18;
																		num12 = 185;
																		break;
																	case 10:
																		base.刺_剑刃乱舞 = num17 * num18;
																		num12 = 95;
																		break;
																	case 11:
																		base.刺_一招残杀 = num17 * num18;
																		num12 = 220;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_DIEU_YEN:// khi cong dieu yen
																	#region JOB 11
																	switch (num11) 
																	{
																	default:
																		num12 = 164;
																		break;
																	case 0:
																		base.拳师_狂神降世 = num18 * num17;
																		num12 = 99;
																		break;
																	case 1:
																		base.枪_运气疗伤 = num18 * num17;
																		num12 = 241;
																		break;
																	case 2:
																		num5 = (double)FLD_最小攻击 * num17 * num18 / 100.0 / 2.0;
																		num12 = 12;
																		break;
																	case 3:
																		base.狂风万破 = num17 * num18;
																		num12 = 87;
																		break;
																	case 4:
																		FLD_人物_气功_武功防御力增加百分比 = num17 * num18;
																		num12 = 61;
																		break;
																	case 5:
																		base.拳师_磨杵成针 = 10.0 + num17 * num18;
																		num12 = 234;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 198;
																		break;
																	case 7:
																		base.拳师_水火一体 = num17 * num18;
																		num12 = 165;
																		break;
																	case 8:
																		base.拳师_金刚不坏 = 10.0 + num18 * num17;
																		num12 = 55;
																		break;
																	case 9:
																		base.拳师_转攻为守 = 5.0 + num17 * num18;
																		num12 = 118;
																		break;
																	case 10:
																		base.拳师_会心一击 = num17 * num18;
																		num12 = 168;
																		break;
																	case 11:
																		base.拳师_末日狂舞 = num17 * num18;
																		num12 = 16;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_TU_HAO:// khi cong tu hao
																	#region JOB 12
																	switch (num11) 
																	{
																	default:
																		num12 = 105;
																		break;
																	case 0:
																		num4 = (double)FLD_最大攻击 * num17 * num18 / 100.0 / 5.0;
																		num12 = 184;
																		break;
																	case 1:
																		FLD_人物_追加百分比_回避 = 0.1 + num17 * num18;
																		num12 = 190;
																		break;
																	case 2:
																		base.谭_连环飞舞 = 20.0 + num17 * num18;
																		num12 = 242;
																		break;
																	case 3:
																		base.谭_招式新法 = 1000.0 * num18;
																		num12 = 94;
																		break;
																	case 4:
																		base.狂风万破 = num17 * num18;
																		num12 = 84;
																		break;
																	case 5:
																		base.谭_护身罡气 = 10.0 + num17 * num18;
																		num12 = 44;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 28;
																		break;
																	case 7:
																		base.谭_移花接木 = num17 * num18;
																		num12 = 29;
																		break;
																	case 8:
																		base.谭_纵横无双 = 5.0 + num17 * num18;
																		num12 = 106;
																		break;
																	case 9:
																		base.谭_回柳身法 = num17 * num18;
																		FLD_人物_气功_武功攻击力增加百分比 = num17 * 得到气功加成值(Player_Job, num11, 1);
																		num12 = 4;
																		break;
																	case 10:
																		base.谭_怒海狂澜 = 5.0 + num17 * num18;
																		num12 = 45;
																		break;
																	case 11:
																		base.谭_冲冠一怒 = 5.0 + num17 * num18;
																		num12 = 34;
																		break;
																	}
																	continue;
																	#endregion
																	KHI_CONG_PHU_SU:// khi cong than nu
																	#region JOB 13
																	switch (num11) 
																	{
																	default:
																		num12 = 110;
																		break;
																	case 0:
																		FLD_人物_气功_防御 = (int)(num17 * num18);
																		num12 = 181;
																		break;
																	case 1:
																		base.枪_运气疗伤 = num17 * num18 + 0.1;
																		num12 = 129;
																		break;
																	case 2:
																		base.枪_连环飞舞 = 10.0 + num17 * num18;
																		num12 = 8;
																		break;
																	case 3:
																		人物_气功_追加_HP = (int)(num17 * num18);
																		num12 = 212;
																		break;
																	case 4:
																		base.狂风万破 = num17 * num18;
																		num12 = 203;
																		break;
																	case 5:
																		base.真武绝击 = num17 * num18;
																		num12 = 151;
																		break;
																	case 6:
																		base.气沉丹田 = num17 * num18;
																		num12 = 22;
																		break;
																	case 7:
																		base.流星漫天 = num17 * num18;
																		num12 = 21;
																		break;
																	case 8:
																		FLD_人物_气功_武功攻击力增加百分比 = num17 * num18;
																		base.枪_连环飞舞 *= 1.0 + num17 * 得到气功加成值(Player_Job, num11, 1);
																		num12 = 26;
																		break;
																	case 9:
																		base.卢_转攻为守 = num17 * num18;
																		num12 = 132;
																		break;
																	case 10:
																		base.弱点攻破 = 10.0 + num17 * num18;
																		num12 = 179;
																		break;
																	case 11:
																		base.牢不可破 = num17 * num18;
																		num12 = 19;
																		break;
																	}
																}
																#endregion
																break;
															}
															break;
														}
														goto IL_00cd;
														IL_20a5:;
													}
													break;
												}
												break;
												IL_20c9:;
											}
											break;
										}
										break;
										IL_20ec:;
									}
									break;
								}
								num12 = 149;
								num13 = 149;
								goto IL_3612;
								IL_211a:
								try
								{
									num12 = 2;
									if (Player_Job_leve >= 6) // khi cong thang thien
									{
										num12 = 4;
										num12 = 0;
										if (升天气功 != null)
										{
											num12 = 5;
											enumerator = 升天气功.Values.GetEnumerator();
											num12 = 3;
											try
											{
												num12 = 42;
												while (true)
												{
													switch (num12)
													{
													case 62:
														goto end_IL_2161;
													case 136:
														num12 = 93;
														continue;
													case 139:
														if (Player_Job == 5)
														{
															num12 = 41;
															continue;
														}
														break;
													case 140:
														num12 = 58;
														continue;
													case 142:
														num12 = ((Player_Job != 2) ? 125 : 39);
														continue;
													case 144:
														FLD_人物_气功_攻击 += (int)((double)FLD_最小攻击 * num8 * num9 * 0.01 / 2.0);
														num12 = 26;
														continue;
													case 149:
														if (Player_Job == 9)
														{
															num12 = 31;
															continue;
														}
														break;
													case 150:
														if (Player_Job != 3)
														{
															num12 = 151;
															continue;
														}
														break;
													case 151:
														num12 = 161;
														continue;
													case 154:
														num12 = 82;
														continue;
													case 156:
														num12 = ((Player_Job != 2) ? 149 : 19);
														continue;
													case 157:
														switch (num7)
														{
														case 662:
															goto IL_335f;
														case 663:
															goto IL_3374;
														case 666:
															goto IL_3393;
														case 664:
															goto IL_33a8;
														case 665:
															goto IL_33c7;
														case 667:
														case 668:
														case 669:
														case 670:
														case 671:
														case 672:
														case 673:
														case 674:
														case 675:
														case 676:
														case 677:
														case 678:
															goto IL_33dc;
														case 679:
															goto IL_33fe;
														case 680:
															goto IL_3413;
														case 681:
															goto IL_3428;
														case 682:
															goto IL_343d;
														case 683:
															goto IL_3452;
														case 684:
															goto IL_3467;
														case 685:
															goto IL_347f;
														case 686:
															goto IL_3494;
														case 687:
															goto IL_34a9;
														case 689:
															goto IL_34be;
														case 690:
															goto IL_34d3;
														case 688:
															goto IL_34ef;
														case 700:
															goto IL_3501;
														case 701:
															goto IL_3516;
														case 702:
															goto IL_3528;
														case 691:
														case 692:
														case 693:
														case 694:
														case 695:
														case 696:
														case 697:
														case 698:
														case 699:
															goto end_IL_2176;
														}
														num12 = 74;
														continue;
													case 160:
														if (num7 != 33)
														{
															num12 = 166;
															continue;
														}
														base.枪_升天三气功_怒意之火 = num8 * num9;
														num12 = 38;
														continue;
													case 161:
														if (Player_Job != 10)
														{
															num12 = 33;
															continue;
														}
														break;
													case 164:
														num12 = 127;
														continue;
													case 166:
														num12 = 23;
														continue;
													case 167:
														num12 = 157;
														continue;
													case 168:
														if (Player_Job != 1)
														{
															num12 = 0;
															continue;
														}
														break;
													case 169:
														if (Player_Job != 9)
														{
															num12 = 106;
															continue;
														}
														break;
													case 170:
														if (Player_Job != 4)
														{
															num12 = 126;
															continue;
														}
														break;
													case 104:
														num12 = ((num7 > 25) ? 160 : 6);
														continue;
													case 106:
														num10 = (double)FLD_最大攻击 * num8 * num9 / 100.0 / 5.0;
														num12 = 98;
														continue;
													case 108:
														num12 = 61;
														continue;
													case 114:
														num12 = 83;
														continue;
													case 115:
														if (Player_Job != 3)
														{
															num12 = 86;
															continue;
														}
														break;
													case 116:
														if (Player_Job != 8)
														{
															num12 = 30;
															continue;
														}
														break;
													case 117:
														if (!enumerator.MoveNext())
														{
															num12 = 76;
															continue;
														}
														升天气功类 = enumerator.Current;
														num12 = 54;
														continue;
													case 119:
														num10 = 1.0;
														num12 = 71;
														continue;
													case 120:
														num12 = ((num7 > 394) ? 46 : 53);
														continue;
													case 123:
														num12 = 104;
														continue;
													case 125:
														if (Player_Job == 9)
														{
															num12 = 24;
															continue;
														}
														break;
													case 126:
														num12 = 40;
														continue;
													case 127:
														if (num7 != 150)
														{
															num12 = 78;
															continue;
														}
														base.医_升天二气功_万物回春 = num8 * num9;
														num12 = 4;
														continue;
													case 98:
														if (num10 < 1.0)
														{
															num12 = 119;
															continue;
														}
														goto case 71;
													case 71:
														FLD_人物_气功_攻击 += (int)(num10 + 0.5);
														num12 = 55;
														continue;
													case 93:
														if (Player_Job != 7)
														{
															num12 = 28;
															continue;
														}
														break;
													case 0:
														num12 = 170;
														continue;
													case 1:
														if (num7 != 25)
														{
															num12 = 32;
															continue;
														}
														base.剑_升天三气功_护身罡气 = 10.0 + num8 * num9;
														num12 = 103;
														continue;
													case 6:
														num12 = 51;
														continue;
													case 10:
														num8 = (double)(升天气功类.气功量 + FLD_装备_追加_气功 + FLD_人物_追加_气功 + 人物_WX_BUFF_气功) + 得到单项气功增加值(升天气功类.气功ID) + (double)FLD_药品_追加_气功;
														num9 = 得到升天气功加成值(升天气功类.气功ID);
														num7 = 升天气功类.气功ID;
														num12 = 68;
														continue;
													case 12:
														if (Player_Job != 2)
														{
															num12 = 64;
															continue;
														}
														break;
													case 15:
														if (num7 != 170)
														{
															num12 = 114;
															continue;
														}
														base.刺_升天三气功_无情打击 = 0.1 + num8 * num9;
														num12 = 121;
														continue;
													case 18:
														num12 = 1;
														continue;
													case 19:
														base.剑_升天三气功_火凤临朝 = num8 * num9;
														num12 = 141;
														continue;
													case 22:
														if (Player_Job != 6)
														{
															num12 = 56;
															continue;
														}
														break;
													case 23:
														if (num7 != 58)
														{
															num12 = 164;
															continue;
														}
														FLD_人物_气功_防御 += (int)(num8 * num9 * (double)FLD_人物基本_攻击);
														num12 = 148;
														continue;
													case 24:
														base.谭_升天二气功_天地同寿 = num8 * num9;
														num12 = 155;
														continue;
													case 25:
														if (Player_Job != 9)
														{
															num12 = 36;
															continue;
														}
														break;
													case 28:
														人物_气功_追加_HP += (int)(num8 * num9);
														num12 = 92;
														continue;
													case 30:
														num12 = 25;
														continue;
													case 31:
														base.谭_升天三气功_火凤临朝 = num8 * num9;
														num12 = 134;
														continue;
													case 32:
														num12 = 2;
														continue;
													case 33:
														base.升天一气功_运气疗伤 = 10.0 + num8 * num9;
														num12 = 94;
														continue;
													case 35:
														num12 = 169;
														continue;
													case 36:
														FLD_人物_追加百分比_回避 += 0.1 + num8 * num9;
														num12 = 112;
														continue;
													case 39:
														base.剑_升天二气功_天地同寿 = num8 * num9;
														num12 = 162;
														continue;
													case 40:
														if (Player_Job != 8)
														{
															num12 = 89;
															continue;
														}
														break;
													case 41:
														base.升天一气功_狂风天意 = num8 * num9;
														num12 = 5;
														continue;
													case 46:
														switch (num7)
														{
														default:
															num12 = 108;
															break;
														case 561:
															base.拳_升天一气功_夺命连环 = num8 * num9;
															num12 = 138;
															break;
														case 562:
															base.拳_升天二气功_电光石火 = 10.0 + num8 * num9;
															num12 = 43;
															break;
														case 563:
															base.拳_升天三气功_精益求精 = num8 * num9;
															num12 = 113;
															break;
														case 564:
															base.升天四式_红月狂风 = num8 * num9;
															num12 = 21;
															break;
														case 565:
															base.升天四式_毒蛇出洞 = num8 * num9;
															num12 = 73;
															break;
														}
														continue;
													case 47:
														if (Player_Job != 4)
														{
															num12 = 136;
															continue;
														}
														break;
													case 50:
														base.升天一气功_运气行心 = num8 * num9;
														num12 = 137;
														continue;
													case 51:
														if (num7 != 13)
														{
															num12 = 18;
															continue;
														}
														base.刀_升天三气功_火龙之火 = num8 * num9;
														num12 = 133;
														continue;
													case 53:
														num12 = 15;
														continue;
													case 54:
														if (升天气功类.气功量 > 0)
														{
															num12 = 10;
															continue;
														}
														break;
													case 56:
														num12 = 116;
														continue;
													case 61:
														switch (num7)
														{
														case 616:
															break;
														default:
															goto IL_327c;
														case 600:
															goto IL_3288;
														case 601:
															goto IL_329d;
														case 602:
															goto IL_32b2;
														case 603:
															goto IL_32ca;
														case 604:
															goto IL_32df;
														case 610:
															goto IL_32f4;
														case 611:
															goto IL_3309;
														case 612:
															goto IL_3321;
														case 613:
															goto IL_3336;
														case 614:
															goto IL_334b;
														case 615:
															goto IL_33dc;
														case 605:
														case 606:
														case 607:
														case 608:
														case 609:
															goto end_IL_2176;
														}
														base.神女尸毒爆发 = num8 * num9;
														num12 = 67;
														continue;
													case 64:
														num12 = 22;
														continue;
													case 68:
														num12 = ((num7 > 150) ? 120 : 123);
														continue;
													case 69:
														FLD_人物_气功_防御 += (int)(num8 * num9);
														num12 = 152;
														continue;
													case 70:
														if (Player_Job != 5)
														{
															num12 = 50;
															continue;
														}
														break;
													case 74:
														num12 = 132;
														continue;
													case 75:
														if (Player_Job != 10)
														{
															num12 = 144;
															continue;
														}
														break;
													case 76:
														num12 = 62;
														continue;
													case 78:
														num12 = 131;
														continue;
													case 81:
														if (Player_Job != 7)
														{
															num12 = 69;
															continue;
														}
														break;
													case 82:
														switch (num7)
														{
														default:
															num12 = 140;
															continue;
														case 370:
															base.刺_升天一气功_夜魔缠身 = num8 * num9;
															num12 = 130;
															continue;
														case 371:
															base.刺_升天二气功_顺水推舟 = num8 * num9;
															num12 = 16;
															continue;
														case 373:
															base.升天四式_满月狂风 = num8 * num9;
															num12 = 128;
															continue;
														case 374:
															base.升天四式_烈日炎炎 = num8 * num9;
															num12 = 8;
															continue;
														case 380:
															num12 = 168;
															continue;
														case 381:
															num12 = 90;
															continue;
														case 382:
															num12 = 115;
															continue;
														case 383:
															num12 = 70;
															continue;
														case 384:
															num12 = 47;
															continue;
														case 385:
															num12 = 150;
															continue;
														case 386:
															num12 = 12;
															continue;
														case 387:
															num12 = 139;
															continue;
														case 390:
															base.琴师_升天一气功_飞花点翠 = num8 * num9;
															num12 = 91;
															continue;
														case 391:
															base.琴师_升天二气功_三潭映月 = num8 * num9;
															num12 = 11;
															continue;
														case 392:
															base.琴师_升天三气功_子夜秋歌 = num8 * num9;
															num12 = 163;
															continue;
														case 393:
															base.升天四式_红月狂风 = num8 * num9;
															num12 = 95;
															continue;
														case 394:
															base.升天四式_悬丝诊脉 = num8 * num9;
															num12 = 100;
															continue;
														case 372:
														case 375:
														case 376:
														case 377:
														case 378:
														case 379:
														case 388:
														case 389:
															break;
														}
														break;
													case 83:
														switch (num7)
														{
														default:
															num12 = 154;
															continue;
														case 310:
															base.刀_升天一气功_遁出逆境 = num8 * num9;
															num12 = 45;
															continue;
														case 311:
															base.刀_升天二气功_穷途末路 = num8 * num9;
															num12 = 84;
															continue;
														case 313:
															base.升天四式_红月狂风 = num8 * num9;
															num12 = 87;
															continue;
														case 314:
															base.升天四式_毒蛇出洞 = num8 * num9;
															num12 = 3;
															continue;
														case 315:
															base.梅_升天三气功_杀人鬼 = num8 * num9;
															num12 = 158;
															continue;
														case 316:
															base.梅_升天一气功_玄武雷电 = num8 * num9;
															num12 = 63;
															continue;
														case 321:
															num12 = 142;
															continue;
														case 322:
															num12 = 156;
															continue;
														case 323:
															base.升天四式_红月狂风 = num8 * num9;
															num12 = 147;
															continue;
														case 324:
															base.升天四式_毒蛇出洞 = num8 * num9;
															num12 = 129;
															continue;
														case 325:
															base.梅_升天二气功_玄武诅咒 = num8 * num9;
															num12 = 107;
															continue;
														case 326:
															base.升天四式_烈日炎炎 = num8 * num9;
															num12 = 159;
															continue;
														case 327:
															base.升天四式_满月狂风 = num8 * num9;
															num12 = 124;
															continue;
														case 330:
															base.枪_升天一气功_破甲刺魂 = num8 * num9;
															num12 = 143;
															continue;
														case 331:
															base.枪_升天二气功_以退为进 = num8 * num9;
															num12 = 66;
															continue;
														case 333:
															base.升天四式_红月狂风 = num8 * num9;
															num12 = 48;
															continue;
														case 334:
															base.升天四式_毒蛇出洞 = num8 * num9;
															num12 = 72;
															continue;
														case 340:
															base.弓_升天一气功_绝影射魂 = num8 * num9;
															num12 = 109;
															continue;
														case 341:
															FLD_人物_气功_负重 += (int)((double)人物负重总 * num8 * 0.003);
															FLD_人物_气功_防御 += (int)(num8 * num9);
															num12 = 52;
															continue;
														case 342:
															base.弓_升天三气功_天外三矢 = num8 * num9;
															num12 = 99;
															continue;
														case 343:
															base.升天四式_满月狂风 = num8 * num9;
															num12 = 96;
															continue;
														case 344:
															base.升天四式_烈日炎炎 = num8 * num9;
															num12 = 44;
															continue;
														case 352:
															base.医_升天三气功_明镜止水 = num8 * num9;
															num12 = 85;
															continue;
														case 353:
															base.升天四式_满月狂风 = num8 * num9;
															num12 = 49;
															continue;
														case 354:
															base.升天四式_望梅添花 = num8 * num9;
															num12 = 59;
															continue;
														case 312:
														case 317:
														case 318:
														case 319:
														case 320:
														case 328:
														case 329:
														case 332:
														case 335:
														case 336:
														case 337:
														case 338:
														case 339:
														case 345:
														case 346:
														case 347:
														case 348:
														case 349:
														case 350:
														case 351:
															break;
														}
														break;
													case 86:
														num12 = 81;
														continue;
													case 89:
														num12 = 75;
														continue;
													case 90:
														{
															if (Player_Job != 2)
															{
																num12 = 35;
																continue;
															}
															break;
														}
														IL_334b:
														base.升天四式_望梅添花 = num8 * num9;
														num12 = 7;
														continue;
														IL_3336:
														base.升天四式_满月狂风 = num8 * num9;
														num12 = 37;
														continue;
														IL_3321:
														base.神女神力保护 = num8 * num9;
														num12 = 102;
														continue;
														IL_3309:
														base.神女蛊毒解除 = num8 * num9;
														num12 = 171;
														continue;
														IL_32f4:
														base.神女愤怒调节 = num8 * num9;
														num12 = 65;
														continue;
														IL_32df:
														base.升天四式_哀鸿遍野 = num8 * num9;
														num12 = 97;
														continue;
														IL_32ca:
														base.升天四式_长虹贯天 = num8 * num9;
														num12 = 110;
														continue;
														IL_32b2:
														base.韩_升天二气功_内息行心 = num8 * num9;
														num12 = 135;
														continue;
														IL_329d:
														base.韩_升天二气功_天魔护体 = num8 * num9;
														num12 = 14;
														continue;
														IL_3288:
														base.韩_升天一气功_行风弄舞 = num8 * num9;
														num12 = 27;
														continue;
														IL_327c:
														num12 = 167;
														continue;
														IL_3528:
														base.升天四式_哀鸿遍野 = num8 * num9;
														num12 = 77;
														continue;
														IL_3516:
														base.升天四式_长虹贯天 = num8 * num9;
														num12 = 60;
														continue;
														IL_3501:
														base.谭_升天三气功_以柔克刚 = num8 * num9;
														num12 = 145;
														continue;
														IL_34ef:
														base.升天五式_不死之躯 = num8 * num9;
														num12 = 122;
														continue;
														IL_34d3:
														base.升天五式_破空坠星 = 1.0 + num8 * num9;
														num12 = 79;
														continue;
														IL_34be:
														base.升天五式_魔魂之力 = num8 * num9;
														num12 = 165;
														continue;
														IL_34a9:
														base.升天五式_惊涛骇浪 = num8 * num9;
														num12 = 80;
														continue;
														IL_3494:
														base.升天五式_天魔之力 = num8 * num9;
														num12 = 111;
														continue;
														IL_347f:
														base.升天五式_龙爪纤指手 = num8 * num9;
														num12 = 105;
														continue;
														IL_3467:
														base.升天五式_一招杀神 = num8 * num9;
														num12 = 153;
														continue;
														IL_3452:
														base.升天五式_形移妖相 = num8 * num9;
														num12 = 57;
														continue;
														IL_343d:
														base.升天五式_千里一击 = num8 * num9;
														num12 = 88;
														continue;
														IL_3428:
														base.升天五式_灭世狂舞 = num8 * num9;
														num12 = 34;
														continue;
														IL_3413:
														base.升天五式_惊天动地 = num8 * num9;
														num12 = 101;
														continue;
														IL_33fe:
														base.升天五式_龙魂附体 = num8 * num9;
														num12 = 20;
														continue;
														IL_33c7:
														base.升天四式_毒蛇出洞 = num8 * num9;
														num12 = 17;
														continue;
														IL_33a8:
														base.技冠群雄 = 10.0 + num8 * num9;
														num12 = 118;
														continue;
														IL_33dc:
														base.升天五式_致残 = 3.0 + num8 * num9;
														num12 = 146;
														continue;
														IL_3393:
														base.升天四式_红月狂风 = num8 * num9;
														num12 = 9;
														continue;
														IL_3374:
														base.卢_破血狂风 = 10.0 + num8 * num9;
														num12 = 13;
														continue;
														IL_335f:
														base.陵劲淬砺 = num8 * num9;
														num12 = 29;
														continue;
														end_IL_2176:
														break;
													}
													num12 = 117;
												}
												end_IL_2161:;
											}
											finally
											{
												((IDisposable)enumerator).Dispose();
											}
										}
									}
									num12 = 1;
								}
								catch (Exception ex)
								{
									Form1.WriteLine(1, "计算升天气功出错" + ex.ToString());
								}
								return;
								IL_3588:
								num12 = 49;
								num13 = 49;
								goto IL_211a;
								IL_3595:
								int num14;
								num14 = (int)((double)FLD_防御 * base.气沉丹田 / 100.0);
								人物_气功_追加_HP += num14;
								人物_气功_追加_武功防御力 += num14;
								FLD_人物_气功_武功防御力增加百分比 += (double)人物_气功_追加_武功防御力 * (1.0 - World.武功防降低百分比) * 0.01;
								num12 = 216;
								num13 = 216;
								goto IL_3588;
								IL_3612:
								num12 = 112;
								num13 = 112;
								goto IL_361c;
								IL_361c:
								if (base.气沉丹田 > 0.0)
								{
									num12 = 187;
									num13 = 187;
									goto IL_3595;
								}
								goto IL_3588;
							}
							break;
						}
						goto IL_3660;
						IL_3660:
						num11++;
						num12 = 125;
						num13 = 125;
					}
				}
			}
			finally
			{
				num12 = 0;
				while (true)
				{
					switch (num12)
					{
					case 2:
						break;
					case 1:
						((IDisposable)@lock).Dispose();
						num12 = 2;
						continue;
					default:
						if (@lock != null)
						{
							num12 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public int 得到气功ID(int int_109, int int_110)
		{
			int result;
			result = 0;
			using (Dictionary<int, 气功加成属性>.ValueCollection.Enumerator enumerator = World.气功加成.Values.GetEnumerator())
			{
				气功加成属性 气功加成属性;
				气功加成属性 = null;
				while (enumerator.MoveNext())
				{
					气功加成属性 = enumerator.Current;
					if (气功加成属性.FLD_JOB == int_110 && 气功加成属性.FLD_INDEX == int_109)
					{
						result = 气功加成属性.FLD_PID;
					}
				}
				return result;
			}
		}

		public void 读出人物数据()
		{
			int num;
			num = 16;
			int num12;
			num12 = 0;
			int num23;
			num23 = 0;
			try
			{
				TimeSpan timeSpan;
				timeSpan = default(TimeSpan);
				int num34;
				num34 = 0;
				int num42;
				num42 = 0;
				byte[] array;
				array = null;
				int num43;
				num43 = 0;
				int num44;
				num44 = 0;
				DataTable dataTable;
				dataTable = null;
				byte[] array12;
				array12 = null;
				byte[] array23;
				array23 = null;
				int num45;
				num45 = 0;
				int num46;
				num46 = 0;
				int num2;
				num2 = 0;
				武功类 武功类;
				武功类 = null;
				byte[] array34;
				array34 = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				byte[] array45;
				array45 = null;
				byte[] array52;
				array52 = null;
				int num5;
				num5 = 0;
				int num6;
				num6 = 0;
				byte[] array53;
				array53 = null;
				DataTable dataTable2;
				dataTable2 = null;
				byte[] array54;
				array54 = null;
				int num7;
				num7 = 0;
				int num8;
				num8 = 0;
				int num9;
				num9 = 0;
				DataTable dataTable3;
				dataTable3 = null;
				DataTable dataTable4;
				dataTable4 = null;
				int num10;
				num10 = 0;
				int num11;
				num11 = 0;
				byte[] array55;
				array55 = null;
				DataTable dataTable5;
				dataTable5 = null;
				byte[] array2;
				array2 = null;
				byte[] array3;
				array3 = null;
				int num13;
				num13 = 0;
				byte[] array4;
				array4 = null;
				任务类 任务类;
				任务类 = null;
				byte[] array5;
				array5 = null;
				int num14;
				num14 = 0;
				byte[] array6;
				array6 = null;
				武功类 武功类2;
				武功类2 = null;
				int num15;
				num15 = 0;
				byte[] array7;
				array7 = null;
				int num16;
				num16 = 0;
				byte[] array8;
				array8 = null;
				int num17;
				num17 = 0;
				byte[] array9;
				array9 = null;
				byte[] array10;
				array10 = null;
				DataTable dataTable6;
				dataTable6 = null;
				byte[] array11;
				array11 = null;
				int num18;
				num18 = 0;
				int num19;
				num19 = 0;
				byte[] array13;
				array13 = null;
				int num20;
				num20 = 0;
				坐标Class 坐标Class;
				坐标Class = null;
				byte[] array14;
				array14 = null;
				int num21;
				num21 = 0;
				byte[] array15;
				array15 = null;
				int num22;
				num22 = 0;
				int num24;
				num24 = 0;
				int num25;
				num25 = 0;
				byte[] array16;
				array16 = null;
				int num26;
				num26 = 0;
				byte[] array17;
				array17 = null;
				int num27;
				num27 = 0;
				byte[] array18;
				array18 = null;
				int num28;
				num28 = 0;
				byte[] array19;
				array19 = null;
				int num29;
				num29 = 0;
				SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator enumerator;
				enumerator = default(SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator);
				DataTable dataTable7;
				dataTable7 = null;
				byte[] array20;
				array20 = null;
				int num30;
				num30 = 0;
				byte[] array21;
				array21 = null;
				int num31;
				num31 = 0;
				byte[] array22;
				array22 = null;
				byte[] array24;
				array24 = null;
				升天气功类 升天气功类;
				升天气功类 = null;
				升天气功总类 value;
				value = null;
				int num32;
				num32 = 0;
				int num33;
				num33 = 0;
				byte[] array25;
				array25 = null;
				int num35;
				num35 = 0;
				byte[] array26;
				array26 = null;
				Clear();
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable("select  *  from  [TBL_XWWL_Char]  where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new SqlParameter[2]
				{
					SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid),
					SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, UserName)
				});
				num12 = 266;
				if (dBToDataTable.Rows.Count == 0)
				{
					num12 = 173;
					num12 = 90;
					if (Client != null)
					{
						num12 = 209;
						Client.Dispose();
						num12 = 106;
					}
				}
				num23 = 2;
				GM模式 = (int)dBToDataTable.Rows[0]["FLD_J9"];
				num23 = 3;
				人物位置 = (int)dBToDataTable.Rows[0]["FLD_INDEX"];
				num23 = 4;
				int_16 = (int)dBToDataTable.Rows[0]["FLD_FIGHT_EXP"];
				num23 = 5;
				long_0 = long.Parse(dBToDataTable.Rows[0]["FLD_EXP"].ToString());
				num12 = 341;
				try
				{
					long_2 = long.Parse(dBToDataTable.Rows[0]["FLD_MONEY"].ToString());
					int_108 = (int)dBToDataTable.Rows[0]["FLD_WHTB"];
				}
				catch
				{
					long_2 = 0L;
					int_108 = 0;
				}
				num23 = 6;
				int_40 = (int)dBToDataTable.Rows[0]["FLD_POINT"];
				num23 = 7;
				int_41 = (int)dBToDataTable.Rows[0]["FLD_ZX"];
				num23 = 8;
				int_42 = (int)dBToDataTable.Rows[0]["FLD_LEVEL"];
				num23 = 9;
				int_46 = (int)dBToDataTable.Rows[0]["FLD_JOB"];
				num23 = 10;
				int_47 = (int)dBToDataTable.Rows[0]["FLD_JOB_LEVEL"];
				num23 = 11;
				New人物模版 = new 人物模板类((byte[])dBToDataTable.Rows[0]["FLD_FACE"]);
				num23 = 12;
				_人物名字模版 = (byte[])dBToDataTable.Rows[0]["FLD_NAMETYPE"];
				num23 = 13;
				int_48 = New人物模版.性别;
				num23 = 14;
				int_20 = (int)dBToDataTable.Rows[0]["FLD_HP"];
				num23 = 15;
				int_32 = (int)dBToDataTable.Rows[0]["FLD_MP"];
				num23 = 16;
				int_38 = (int)dBToDataTable.Rows[0]["FLD_SP"];
				num23 = 17;
				FLD_PVP_Piont = (int)dBToDataTable.Rows[0]["FLD_PVP_Piont"];
				num23 = 18;
				FLD_制作类型 = (int)dBToDataTable.Rows[0]["FLD_ZzType"];
				num23 = 19;
				FLD_制作熟练度 = (int)dBToDataTable.Rows[0]["FLD_ZzSl"];
				num23 = 20;
				float_0 = float.Parse(dBToDataTable.Rows[0]["FLD_X"].ToString());
				num23 = 21;
				float_1 = float.Parse(dBToDataTable.Rows[0]["FLD_Y"].ToString());
				num23 = 22;
				float_2 = float.Parse(dBToDataTable.Rows[0]["FLD_Z"].ToString());
				num23 = 23;
				装备数据版本 = (int)dBToDataTable.Rows[0]["FLD_ZBVER"];
				num23 = 24;
				int_49 = (int)dBToDataTable.Rows[0]["FLD_MENOW"];
				num12 = 49;
				if (int_48 >= 1)
				{
					num12 = 67;
					num12 = 63;
					if (int_48 <= 2)
					{
						goto IL_05c7;
					}
					num12 = 186;
				}
				num12 = 136;
				if (Client != null)
				{
					num12 = 217;
					Client.Dispose();
					num12 = 15;
				}
				goto IL_05c7;
				IL_05c7:
				新坐标 = new 坐标Class(人物坐标_X, 人物坐标_Y, 人物坐标_Z, Player_FLD_Map);
				num23 = 25;
				Player_WuXun = (int)dBToDataTable.Rows[0]["FLD_WX"];
				num23 = 26;
				人物善恶 = (int)dBToDataTable.Rows[0]["FLD_SE"];
				num23 = 27;
				人物轻功 = (int)dBToDataTable.Rows[0]["FLD_JQ"];
				num23 = 28;
				FLD_情侣 = dBToDataTable.Rows[0]["FLD_QlNAME"].ToString();
				num23 = 29;
				FLD_情侣戒指 = dBToDataTable.Rows[0]["FLD_QlJZNAME"].ToString();
				num23 = 30;
				FLD_情侣_爱情度 = (int)dBToDataTable.Rows[0]["FLD_QlDu"];
				num23 = 31;
				婚戒刻字 = dBToDataTable.Rows[0]["FLD_LOVE_WORD"].ToString();
				num23 = 32;
				解除关系倒计时 = (int)dBToDataTable.Rows[0]["FLD_MARITAL_STATUS"];
				num23 = 33;
				是否已婚 = (int)dBToDataTable.Rows[0]["FLD_MARRIED"];
				num23 = 34;
				升天武功点数 = (int)dBToDataTable.Rows[0]["FLD_升天武功点"];
				num23 = 35;
				升天历练数 = (int)dBToDataTable.Rows[0]["FLD_升天历练"];
				称号积分 = (int)dBToDataTable.Rows[0]["FLD_称号积分"];
				num23 = 36;
				dateTime_2 = (DateTime)dBToDataTable.Rows[0]["FLD_JH_DATE"];
				num23 = 37;
				修炼地图剩余时间 = (int)dBToDataTable.Rows[0]["FLD_FB_TIME"];
				num23 = 38;
				活动地图剩余时间 = (int)dBToDataTable.Rows[0]["FLD_HD_TIME"];
				num23 = 39;
				丢失武勋 = (int)dBToDataTable.Rows[0]["FLD_LOST_WX"];
				num23 = 40;
				每日获得武勋 = (int)dBToDataTable.Rows[0]["FLD_GET_WX"];
				num23 = 41;
				_人物分区ID = dBToDataTable.Rows[0]["FLD_FQID"].ToString();
				num23 = 42;
				玫瑰称号积分 = (int)dBToDataTable.Rows[0]["FLD_玫瑰称号积分"];
				num23 = 43;
				_门派贡献度 = (int)dBToDataTable.Rows[0]["门派贡献度"];
				num23 = 44;
				客户端设置 = dBToDataTable.Rows[0]["FLD_CONFIG"].ToString();
				num23 = 45;
				神女武功点数 = (int)dBToDataTable.Rows[0]["FLD_神女武功点"];
				int_109 = (int)dBToDataTable.Rows[0]["FLD_ADD_HP"];
				int_110 = Convert.ToInt32(dBToDataTable.Rows[0]["FLD_ADD_AT"].ToString());
				int_111 = Convert.ToInt32(dBToDataTable.Rows[0]["FLD_ADD_DF"].ToString());
				int_112 = (int)dBToDataTable.Rows[0]["FLD_ADD_HB"];
				int_113 = (int)dBToDataTable.Rows[0]["FLD_ADD_MP"];
				int_114 = (int)dBToDataTable.Rows[0]["FLD_ADD_MZ"];
				int_115 = (int)dBToDataTable.Rows[0]["FLD_ZS"];
				num12 = 247;
				if (人物分区ID != World.分区编号)
				{
					num12 = 99;
					_人物分区ID = World.分区编号;
					DBA.ExeSqlCommand("UPDATE    [TBL_XWWL_Char]  SET  FLD_FQID='" + World.分区编号 + "'  WHERE  FLD_ID='" + Userid + "'", "GameServer");
					num12 = 164;
				}
				num12 = 292;
				if (Player_ExpErience < 0)
				{
					num12 = 373;
					Player_ExpErience = 0;
					num12 = 73;
				}
				num12 = 170;
				if (Player_Qigong_point < 0)
				{
					num12 = 113;
					Player_Qigong_point = 0;
					num12 = 299;
				}
				num23 = 1;
				师傅数据.TID = -1;
				num16 = 0;
				num12 = 133;
				while (true)
				{
					num12 = 101;
					if (num16 >= 3)
					{
						break;
					}
					徒弟数据[num16] = new 师徒类();
					徒弟数据[num16].TID = -1;
					num16++;
					num12 = 19;
				}
				num12 = 55;
				dataTable3 = RxjhClass.得到师傅数据(UserName);
				num12 = 336;
				if (dataTable3 != null)
				{
					num12 = 260;
					师傅数据.TID = (int)dataTable3.Rows[0]["FLD_INDEX"];
					师傅数据.STNAME = dataTable3.Rows[0]["FLD_SNAME"].ToString();
					师傅数据.TLEVEL = (int)dataTable3.Rows[0]["FLD_TLEVEL"];
					师傅数据.STLEVEL = (int)dataTable3.Rows[0]["FLD_STLEVEL"];
					师傅数据.STYHD = (int)dataTable3.Rows[0]["FLD_STYHD"];
					师傅数据.STWG1 = (int)dataTable3.Rows[0]["FLD_STWG1"];
					师傅数据.STWG2 = (int)dataTable3.Rows[0]["FLD_STWG2"];
					师傅数据.STWG3 = (int)dataTable3.Rows[0]["FLD_STWG3"];
					dataTable3.Dispose();
					num12 = 190;
				}
				else
				{
					dataTable4 = RxjhClass.得到徒弟数据(UserName);
					num12 = 107;
					if (dataTable4 != null)
					{
						num12 = 358;
						num2 = 0;
						num12 = 366;
						while (true)
						{
							num12 = 251;
							if (num2 >= dataTable4.Rows.Count)
							{
								break;
							}
							num25 = (int)dataTable4.Rows[num2]["FLD_INDEX"];
							num12 = 52;
							if (num25 <= 2)
							{
								num12 = 224;
								徒弟数据[num25].TID = (int)dataTable4.Rows[num2]["FLD_INDEX"];
								徒弟数据[num25].STNAME = dataTable4.Rows[num2]["FLD_TNAME"].ToString();
								徒弟数据[num25].TLEVEL = (int)dataTable4.Rows[num2]["FLD_TLEVEL"];
								徒弟数据[num25].STLEVEL = (int)dataTable4.Rows[num2]["FLD_STLEVEL"];
								徒弟数据[num25].STYHD = (int)dataTable4.Rows[num2]["FLD_STYHD"];
								徒弟数据[num25].STWG1 = (int)dataTable4.Rows[num2]["FLD_STWG1"];
								徒弟数据[num25].STWG2 = (int)dataTable4.Rows[num2]["FLD_STWG2"];
								徒弟数据[num25].STWG3 = (int)dataTable4.Rows[num2]["FLD_STWG3"];
								num12 = 85;
							}
							num2++;
							num12 = 183;
						}
						num12 = 201;
						dataTable4.Dispose();
						num12 = 384;
					}
				}
				num42 = 0;
				num12 = 250;
				if (dBToDataTable.Rows[0]["FLD_升天气功"] != DBNull.Value)
				{
					num12 = 117;
					array21 = (byte[])dBToDataTable.Rows[0]["FLD_升天气功"];
					num12 = 219;
					if (Player_Job_leve >= 6)
					{
						num12 = 58;
						num31 = 0;
						num12 = 281;
						while (true)
						{
							num12 = 102;
							if (num31 < 15)
							{
								array22 = new byte[4];
								num12 = 71;
								try
								{
									num12 = 55;
									if (array21.Length < num31 * 4 + 4)
									{
										num12 = 22;
										break;
									}
									num12 = 29;
									System.Buffer.BlockCopy(array21, num31 * 4, array22, 0, 4);
									升天气功类 = new 升天气功类(array22);
									num12 = 36;
									if (World.升天气功List.TryGetValue(升天气功类.气功ID, out value))
									{
										num12 = 6;
										num32 = Player_Job;
										num12 = 11;
										switch (num32)
										{
										default:
											num12 = 61;
											num12 = 38;
											break;
										case 1:
											num12 = 2;
											if (value.人物职业1 == 1)
											{
												num12 = 14;
												num12 = 26;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 43;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 47;
												}
											}
											break;
										case 2:
											num12 = 44;
											if (value.人物职业2 == 1)
											{
												num12 = 20;
												num12 = 28;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 53;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 37;
												}
											}
											break;
										case 3:
											num12 = 41;
											if (value.人物职业3 == 1)
											{
												num12 = 32;
												num12 = 27;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 40;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 25;
												}
											}
											break;
										case 4:
											num12 = 52;
											if (value.人物职业4 == 1)
											{
												num12 = 10;
												num12 = 9;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 68;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 73;
												}
											}
											break;
										case 5:
											num12 = 8;
											if (value.人物职业5 == 1)
											{
												num12 = 69;
												num12 = 39;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 48;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 62;
												}
											}
											break;
										case 6:
											num12 = 49;
											if (value.人物职业6 == 1)
											{
												num12 = 3;
												num12 = 24;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 58;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 30;
												}
											}
											break;
										case 7:
											num12 = 15;
											if (value.人物职业7 == 1)
											{
												num12 = 66;
												num12 = 21;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 12;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 54;
												}
											}
											break;
										case 8:
											num12 = 67;
											if (value.人物职业8 == 1)
											{
												num12 = 0;
												num12 = 4;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 70;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 33;
												}
											}
											break;
										case 9:
											num12 = 35;
											if (value.人物职业9 == 1)
											{
												num12 = 59;
												num12 = 7;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 5;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 71;
												}
											}
											break;
										case 10:
											num12 = 13;
											if (value.人物职业10 == 1)
											{
												num12 = 42;
												num12 = 16;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 18;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 65;
												}
											}
											break;
										case 11:
											num12 = 57;
											if (value.人物职业11 == 1)
											{
												num12 = 51;
												num12 = 23;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 64;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 72;
												}
											}
											break;
										case 12:
											num12 = 17;
											if (value.人物职业12 == 1)
											{
												num12 = 34;
												num12 = 31;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 56;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 1;
												}
											}
											break;
										case 13:
											num12 = 45;
											if (value.人物职业13 == 1)
											{
												num12 = 60;
												num12 = 46;
												if (!GetSTQG(升天气功类.气功ID))
												{
													num12 = 50;
													升天气功.Add(升天气功类.气功ID, 升天气功类);
													num42 += 升天气功类.气功量;
													num12 = 19;
												}
											}
											break;
										}
									}
									num12 = 63;
									goto IL_150d;
								}
								catch
								{
									goto IL_150d;
								}
							}
							num12 = 246;
							break;
							IL_150d:
							num31++;
							num12 = 33;
						}
					}
				}
				num23 = 5;
				array16 = new byte[20];
				byte[] array27;
				array27 = (byte[])dBToDataTable.Rows[0]["FLD_SKILLS"];
				System.Buffer.BlockCopy(array27, 0, array16, 0, array27.Length);
				num34 = 0;
				num12 = 83;
				while (true)
				{
					num12 = 314;
					if (num34 >= 15)
					{
						break;
					}
					array5 = new byte[2];
					num12 = 172;
					try
					{
						num12 = 0;
						if (array16.Length > num34 + 1)
						{
							num12 = 3;
							System.Buffer.BlockCopy(array16, num34, array5, 0, 1);
							num12 = 2;
						}
						num12 = 1;
					}
					catch
					{
					}
					气功[num34] = new 气功类(array5);
					num12 = 152;
					switch (num34)
					{
					default:
						num12 = 361;
						num12 = 340;
						if (num34 < 12)
						{
							num12 = 93;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 364;
						}
						break;
					case 0:
						num12 = 65;
						if (Player_Level >= 1)
						{
							num12 = 131;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 264;
							if (气功[num34].气功量 == 255)
							{
								num12 = 4;
								气功[num34].气功量 = 0;
								num12 = 37;
							}
						}
						break;
					case 1:
						num12 = 96;
						if (Player_Level >= 1)
						{
							num12 = 203;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 78;
							if (气功[num34].气功量 == 255)
							{
								num12 = 42;
								气功[num34].气功量 = 0;
								num12 = 211;
							}
						}
						break;
					case 2:
						num12 = 385;
						if (Player_Level >= 1)
						{
							num12 = 259;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 202;
							if (气功[num34].气功量 == 255)
							{
								num12 = 362;
								气功[num34].气功量 = 0;
								num12 = 23;
							}
						}
						break;
					case 3:
						num12 = 324;
						if (Player_Level >= 1)
						{
							num12 = 108;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 139;
							if (气功[num34].气功量 == 255)
							{
								num12 = 127;
								气功[num34].气功量 = 0;
								num12 = 285;
							}
						}
						break;
					case 4:
						num12 = 298;
						if (Player_Level >= 1)
						{
							num12 = 94;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 237;
							if (气功[num34].气功量 == 255)
							{
								num12 = 44;
								气功[num34].气功量 = 0;
								num12 = 2;
							}
						}
						break;
					case 5:
						num12 = 288;
						if (Player_Level < 10)
						{
							break;
						}
						num12 = 312;
						num12 = 294;
						if (Player_Job_leve >= 1)
						{
							num12 = 214;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 220;
							if (气功[num34].气功量 == 255)
							{
								num12 = 148;
								气功[num34].气功量 = 0;
								num12 = 308;
							}
						}
						break;
					case 6:
						num12 = 178;
						if (Player_Level < 10)
						{
							break;
						}
						num12 = 149;
						num12 = 269;
						if (Player_Job_leve >= 1)
						{
							num12 = 82;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 115;
							if (气功[num34].气功量 == 255)
							{
								num12 = 295;
								气功[num34].气功量 = 0;
								num12 = 256;
							}
						}
						break;
					case 7:
						num12 = 248;
						if (Player_Level < 35)
						{
							break;
						}
						num12 = 380;
						num12 = 345;
						if (Player_Job_leve >= 2)
						{
							num12 = 206;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 381;
							if (气功[num34].气功量 == 255)
							{
								num12 = 368;
								气功[num34].气功量 = 0;
								num12 = 379;
							}
						}
						break;
					case 8:
						num12 = 69;
						if (Player_Level < 60)
						{
							break;
						}
						num12 = 29;
						num12 = 31;
						if (Player_Job_leve >= 3)
						{
							num12 = 357;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 218;
							if (气功[num34].气功量 == 255)
							{
								num12 = 112;
								气功[num34].气功量 = 0;
								num12 = 333;
							}
						}
						break;
					case 9:
						num12 = 252;
						if (Player_Level < 80)
						{
							break;
						}
						num12 = 120;
						num12 = 47;
						if (Player_Job_leve >= 4)
						{
							num12 = 116;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 296;
							if (气功[num34].气功量 == 255)
							{
								num12 = 144;
								气功[num34].气功量 = 0;
								num12 = 332;
							}
						}
						break;
					case 10:
						num12 = 16;
						if (Player_Level < 90)
						{
							break;
						}
						num12 = 14;
						num12 = 161;
						if (Player_Job_leve >= 4)
						{
							num12 = 277;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 62;
							if (气功[num34].气功量 == 255)
							{
								num12 = 88;
								气功[num34].气功量 = 0;
								num12 = 313;
							}
						}
						break;
					case 11:
						num12 = 92;
						if (Player_Level < 100)
						{
							break;
						}
						num12 = 140;
						num12 = 287;
						if (Player_Job_leve >= 5)
						{
							num12 = 123;
							气功[num34].气功ID = 得到气功ID(num34, Player_Job);
							num12 = 348;
							if (气功[num34].气功量 == 255)
							{
								num12 = 41;
								气功[num34].气功量 = 0;
								num12 = 231;
							}
						}
						break;
					}
					num34++;
					num12 = 25;
				}
				num12 = 155;
				num18 = 0;
				num28 = 0;
				num12 = 374;
				while (true)
				{
					num12 = 216;
					if (num28 >= 12)
					{
						break;
					}
					array19 = 气功[num28].气功_byte;
					num29 = BitConverter.ToInt16(array19, 0);
					num12 = 154;
					if (array19[0] != byte.MaxValue)
					{
						num12 = 57;
						num18 += num29;
						num12 = 156;
					}
					num28++;
					num12 = 375;
				}
				num12 = 204;
				num12 = 290;
				int num36;
				if (Player_Level > 34)
				{
					num12 = 315;
					num12 = 27;
					num36 = 34 + (Player_Level - 35) * 2;
				}
				else
				{
					num12 = 103;
					num36 = Player_Level - 1;
				}
				num19 = num36;
				num12 = 249;
				if (num18 + Player_Qigong_point + num42 != num19)
				{
					num12 = 9;
					num12 = 267;
					if (num18 + num42 > num19 - Player_Qigong_point)
					{
						num12 = 221;
						Player_Qigong_point = num19;
						num44 = 0;
						num12 = 346;
						while (true)
						{
							num12 = 363;
							if (num44 >= 12)
							{
								break;
							}
							num12 = 372;
							if (BitConverter.ToInt16(气功[num44].气功_byte, 0) != 255)
							{
								num12 = 197;
								气功[num44].气功_byte = new byte[2];
								num12 = 322;
							}
							num44++;
							num12 = 230;
						}
						num12 = 207;
						enumerator = 升天气功.Values.GetEnumerator();
						num12 = 18;
						try
						{
							num12 = 2;
							while (true)
							{
								num12 = 1;
								if (!enumerator.MoveNext())
								{
									break;
								}
								升天气功类 current;
								current = enumerator.Current;
								current.气功量 = 0;
								num12 = 4;
							}
							num12 = 0;
							num12 = 3;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
					}
					else
					{
						Player_Qigong_point = num19 - num18 - num42;
						num12 = 306;
					}
				}
				num23 = 6;
				array34 = (byte[])dBToDataTable.Rows[0]["FLD_KONGFU"];
				num3 = 0;
				num12 = 0;
				while (true)
				{
					num12 = 174;
					if (num3 < 78)
					{
						array45 = new byte[4];
						array52 = new byte[4];
						num12 = 356;
						try
						{
							num12 = 25;
							if (array34.Length >= num3 * 8 + 8)
							{
								num12 = 22;
								System.Buffer.BlockCopy(array34, num3 * 8, array45, 0, 4);
								System.Buffer.BlockCopy(array34, num3 * 8 + 4, array52, 0, 4);
								num4 = BitConverter.ToInt32(array45, 0);
								num12 = 10;
								if (num4 != 0)
								{
									num12 = 18;
									num5 = BitConverter.ToInt32(array52, 0);
									num12 = 7;
									if (num4 == 1000701)
									{
										num12 = 9;
										num12 = 21;
										int num37;
										if (Player_Zx == 1)
										{
											num12 = 4;
											num12 = 28;
											num37 = 1010701;
										}
										else
										{
											num12 = 11;
											num37 = 1020701;
										}
										num4 = num37;
										num12 = 19;
									}
									num12 = 23;
									if (num4 != 0)
									{
										num12 = 1;
										武功类 = new 武功类(num4);
										num12 = 8;
										if (武功类.FLD_JOB != 0)
										{
											num12 = 27;
											num12 = 13;
											if (Player_Job != 武功类.FLD_JOB)
											{
												goto IL_215f;
											}
											num12 = 0;
										}
										num12 = 5;
										if (武功类.FLD_ZX != 0)
										{
											num12 = 15;
											num12 = 26;
											if (Player_Zx != 武功类.FLD_ZX)
											{
												goto IL_215f;
											}
											num12 = 20;
										}
										num12 = 16;
										if (Player_Job_leve >= 武功类.FLD_JOBLEVEL)
										{
											num12 = 6;
											num12 = 14;
											if (Player_Level >= 武功类.FLD_LEVEL)
											{
												num12 = 12;
												num12 = 2;
												武功类.武功_等级 = ((num5 < 武功类.FLD_武功最高级别) ? num5 : 武功类.FLD_武功最高级别);
												武功新[武功类.FLD_武功类型, 武功类.FLD_INDEX] = 武功类;
												num12 = 17;
											}
										}
									}
								}
								goto IL_215f;
							}
							num12 = 3;
							break;
							IL_215f:
							num12 = 24;
						}
						catch
						{
						}
						num3++;
						num12 = 20;
						continue;
					}
					num12 = 26;
					break;
				}
				num12 = 212;
				if (Player_Job_leve >= 5)
				{
					num12 = 130;
					num12 = 61;
					if ((Player_Job != 8) & (Player_Job != 13))
					{
						num12 = 234;
						num12 = 330;
						if (武功新[0, 25] == null)
						{
							num12 = 181;
							Client.Player.学习技能(0, 25);
							num12 = 326;
						}
						num12 = 75;
						if (武功新[0, 26] == null)
						{
							num12 = 350;
							Client.Player.学习技能(0, 26);
							num12 = 321;
						}
						num12 = 180;
						if (武功新[0, 27] == null)
						{
							num12 = 291;
							Client.Player.学习技能(0, 27);
							num12 = 262;
						}
					}
				}
				num12 = 297;
				if (武功新[1, 2] != null)
				{
					num12 = 165;
					人物轻功 = 2;
					num12 = 114;
				}
				else
				{
					num12 = 337;
					if (武功新[1, 1] != null)
					{
						num12 = 40;
						人物轻功 = 1;
						num12 = 338;
					}
				}
				num12 = 179;
				if (dBToDataTable.Rows[0]["FLD_升天武功"] != DBNull.Value)
				{
					num12 = 95;
					array24 = (byte[])dBToDataTable.Rows[0]["FLD_升天武功"];
					num26 = 0;
					num12 = 128;
					while (true)
					{
						num12 = 21;
						if (num26 >= 32)
						{
							break;
						}
						num12 = 184;
						num12 = 66;
						if (array24.Length >= num26 * 8 + 8)
						{
							int fLD_PID_;
							fLD_PID_ = BitConverter.ToInt32(array24, num26 * 8);
							num15 = BitConverter.ToInt32(array24, num26 * 8 + 4);
							武功类2 = new 武功类(fLD_PID_);
							num12 = 309;
							武功类2.武功_等级 = ((num15 < 武功类2.FLD_武功最高级别) ? num15 : 武功类2.FLD_武功最高级别);
							num12 = 189;
							if (武功类2.FLD_JOB != 0)
							{
								num12 = 111;
								num12 = 5;
								if (Player_Job != 武功类2.FLD_JOB)
								{
									goto IL_24cf;
								}
								num12 = 382;
							}
							num12 = 222;
							if (武功类2.FLD_ZX != 0)
							{
								num12 = 145;
								num12 = 10;
								if (Player_Zx != 武功类2.FLD_ZX)
								{
									goto IL_24cf;
								}
								num12 = 236;
							}
							num12 = 146;
							if (Player_Job_leve >= 武功类2.FLD_JOBLEVEL)
							{
								num12 = 243;
								num12 = 245;
								if (Player_Level >= 武功类2.FLD_LEVEL)
								{
									num12 = 278;
									武功新[武功类2.FLD_武功类型, 武功类2.FLD_INDEX] = 武功类2;
									num12 = 232;
								}
							}
							goto IL_24cf;
						}
						num12 = 79;
						break;
						IL_24cf:
						num26++;
						num12 = 84;
					}
				}
				num12 = 188;
				if (Player_Job_leve >= 6)
				{
					num12 = 305;
					num12 = 74;
					if (Player_Job == 8)
					{
						num12 = 215;
						num12 = 301;
						if (武功新[3, 9] == null)
						{
							num12 = 151;
							Client.Player.学习技能(3, 9);
							num12 = 185;
						}
						num12 = 283;
						if (武功新[3, 10] == null)
						{
							num12 = 335;
							Client.Player.学习技能(3, 10);
							num12 = 319;
						}
						num12 = 7;
						if (武功新[3, 11] == null)
						{
							num12 = 54;
							Client.Player.学习技能(3, 11);
							num12 = 307;
						}
					}
				}
				num23 = 7;
				array6 = (byte[])dBToDataTable.Rows[0]["FLD_QITEM"];
				num11 = 0;
				num12 = 76;
				while (true)
				{
					num12 = 328;
					if (num11 >= 36)
					{
						break;
					}
					array55 = new byte[8];
					num12 = 226;
					if (array6.Length >= num11 * 8 + 8)
					{
						num12 = 310;
						try
						{
							System.Buffer.BlockCopy(array6, num11 * 8, array55, 0, 8);
						}
						catch (Exception ex17)
						{
							Console.WriteLine(num11 + "  " + ex17);
						}
					}
					任务物品[num11] = new 任务物品类(array55);
					num11++;
					num12 = 354;
				}
				num12 = 176;
				num23 = 8;
				array15 = (byte[])dBToDataTable.Rows[0]["FLD_ITEM"];
				num46 = 0;
				num12 = 119;
				while (true)
				{
					num12 = 289;
					if (num46 >= 66)
					{
						break;
					}
					array8 = new byte[World.数据库单个物品大小];
					num12 = 255;
					if (array15.Length >= num46 * World.数据库单个物品大小 + World.数据库单个物品大小)
					{
						num12 = 132;
						try
						{
							System.Buffer.BlockCopy(array15, num46 * World.数据库单个物品大小, array8, 0, World.数据库单个物品大小);
						}
						catch (Exception ex18)
						{
							Form1.WriteLine(num46, "  " + ex18);
						}
					}
					Item_In_Bag[num46] = new 物品类(array8, num46);
					num12 = 365;
					if (Item_In_Bag[num46].Get物品ID == 1008001507)
					{
						num12 = 377;
						是否携带披风行囊 = true;
						num12 = 166;
					}
					num12 = 169;
					if (num46 < 36)
					{
						num12 = 125;
						int_50 += Item_In_Bag[num46].物品总重量;
						num12 = 22;
					}
					byte[] array28;
					array28 = new byte[4];
					System.Buffer.BlockCopy(Item_In_Bag[num46].Byte_Item, World.物品属性大小, array28, 0, 4);
					num10 = BitConverter.ToInt32(array28, 0);
					num12 = 122;
					if (num10 > 0)
					{
						num12 = 329;
						timeSpan = DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num10));
						num12 = 46;
						if (timeSpan.TotalSeconds >= 0.0)
						{
							num12 = 43;
							GameMessage("Ba lô đã hết hạn sử dụng [" + Item_In_Bag[num46].得到物品名称() + "],Hệ thống đã bị xóa！", 9, "GameMessage");
							Item_In_Bag[num46].Byte_Item = new byte[World.数据库单个物品大小];
							num12 = 109;
						}
					}
					num12 = 352;
					if (World.AllItmelog == 1)
					{
						num12 = 187;
						try
						{
							num12 = 12;
							if (Item_In_Bag[num46].得到物品位置类型() != 1)
							{
								num12 = 13;
								num12 = 14;
								if (Item_In_Bag[num46].得到物品位置类型() != 2)
								{
									num12 = 4;
									num12 = 3;
									if (Item_In_Bag[num46].得到物品位置类型() != 5)
									{
										num12 = 21;
										num12 = 1;
										if (Item_In_Bag[num46].得到物品位置类型() != 6)
										{
											num12 = 16;
											num12 = 15;
											if (Item_In_Bag[num46].得到物品位置类型() != 4)
											{
												num12 = 6;
												num12 = 2;
												if (Item_In_Bag[num46].得到物品位置类型() == 12)
												{
													num12 = 22;
													num12 = 25;
													if (Item_In_Bag[num46].属性1.属性类型 != 7)
													{
														num12 = 8;
														num12 = 24;
														if (Item_In_Bag[num46].属性2.属性类型 != 7)
														{
															num12 = 26;
															num12 = 0;
															if (Item_In_Bag[num46].属性3.属性类型 != 7)
															{
																num12 = 9;
																num12 = 30;
																if (Item_In_Bag[num46].属性4.属性类型 != 7)
																{
																	goto IL_2e27;
																}
																num12 = 20;
															}
														}
													}
													Form1.WriteLine(6, "发现WG防物品  Item_In_Bag  [" + Userid + "]-[" + UserName + "]  位置[" + num46 + "]  编号[" + BitConverter.ToInt32(Item_In_Bag[num46].物品全局ID, 0) + "]  物品名称[" + Item_In_Bag[num46].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(Item_In_Bag[num46].物品数量, 0) + "]  属性:[" + Item_In_Bag[num46].FLD_MAGIC0 + "," + Item_In_Bag[num46].FLD_MAGIC1 + "," + Item_In_Bag[num46].FLD_MAGIC2 + "," + Item_In_Bag[num46].FLD_MAGIC3 + "," + Item_In_Bag[num46].FLD_MAGIC4 + "]");
													Item_In_Bag[num46].Byte_Item = new byte[World.数据库单个物品大小];
													num12 = 17;
												}
											}
											goto IL_2e27;
										}
									}
								}
							}
							num12 = 29;
							if (Item_In_Bag[num46].属性1.属性类型 != 7)
							{
								num12 = 19;
								num12 = 23;
								if (Item_In_Bag[num46].属性2.属性类型 != 7)
								{
									num12 = 28;
									num12 = 11;
									if (Item_In_Bag[num46].属性3.属性类型 != 7)
									{
										num12 = 10;
										num12 = 7;
										if (Item_In_Bag[num46].属性4.属性类型 != 7)
										{
											goto IL_2e27;
										}
										num12 = 27;
									}
								}
							}
							Form1.WriteLine(6, "发现WG防物品  Item_In_Bag  [" + Userid + "]-[" + UserName + "]  位置[" + num46 + "]  编号[" + BitConverter.ToInt32(Item_In_Bag[num46].物品全局ID, 0) + "]  物品名称[" + Item_In_Bag[num46].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(Item_In_Bag[num46].物品数量, 0) + "]  属性:[" + Item_In_Bag[num46].FLD_MAGIC0 + "," + Item_In_Bag[num46].FLD_MAGIC1 + "," + Item_In_Bag[num46].FLD_MAGIC2 + "," + Item_In_Bag[num46].FLD_MAGIC3 + "," + Item_In_Bag[num46].FLD_MAGIC4 + "]");
							Item_In_Bag[num46].Byte_Item = new byte[World.数据库单个物品大小];
							num12 = 5;
							goto IL_2e27;
							IL_2e27:
							num12 = 18;
						}
						catch (Exception ex13)
						{
							string[] array29;
							array29 = new string[24]
							{
								"查物品错误        Item_In_Bag  错误[",
								Userid,
								"]-[",
								UserName,
								"]  位置[",
								num46.ToString(),
								"]  编号[",
								BitConverter.ToInt32(Item_In_Bag[num46].物品全局ID, 0).ToString(),
								"]  物品名称[",
								Item_In_Bag[num46].得到物品名称(),
								"]  物品数量[",
								BitConverter.ToInt32(Item_In_Bag[num46].物品数量, 0).ToString(),
								"]  属性:[",
								Item_In_Bag[num46].FLD_MAGIC0.ToString(),
								",",
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null
							};
							array29[15] = Item_In_Bag[num46].FLD_MAGIC1.ToString();
							array29[16] = ",";
							array29[17] = Item_In_Bag[num46].FLD_MAGIC2.ToString();
							array29[18] = ",";
							array29[19] = Item_In_Bag[num46].FLD_MAGIC3.ToString();
							array29[20] = ",";
							array29[21] = Item_In_Bag[num46].FLD_MAGIC4.ToString();
							array29[22] = "]";
							array29[23] = ex13?.ToString();
							Form1.WriteLine(1, string.Concat(array29));
						}
					}
					num46++;
					num12 = 343;
				}
				num12 = 376;
				num23 = 9;
				array = (byte[])dBToDataTable.Rows[0]["FLD_FASHION_ITEM"];
				num43 = 0;
				num12 = 6;
				while (true)
				{
					num12 = 240;
					if (num43 >= 66)
					{
						break;
					}
					array17 = new byte[World.数据库单个物品大小];
					num12 = 193;
					if (array.Length >= num43 * World.数据库单个物品大小 + World.数据库单个物品大小)
					{
						num12 = 157;
						try
						{
							System.Buffer.BlockCopy(array, num43 * World.数据库单个物品大小, array17, 0, World.数据库单个物品大小);
						}
						catch (Exception ex19)
						{
							Form1.WriteLine(num43, "  " + ex19);
						}
					}
					披风行囊[num43] = new 物品类(array17, num43);
					byte[] array30;
					array30 = new byte[4];
					System.Buffer.BlockCopy(披风行囊[num43].Byte_Item, World.物品属性大小, array30, 0, 4);
					num6 = BitConverter.ToInt32(array30, 0);
					num12 = 355;
					if (num6 > 0)
					{
						num12 = 195;
						timeSpan = DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num6));
						num12 = 233;
						if (timeSpan.TotalSeconds >= 0.0)
						{
							num12 = 191;
							GameMessage("Túi áo choàng có mặt hàng hết hạn[" + 披风行囊[num43].得到物品名称() + "],Hệ thống đã bị xóa！", 9, "GameMessage");
							披风行囊[num43].Byte_Item = new byte[World.数据库单个物品大小];
							num12 = 282;
						}
					}
					num43++;
					num12 = 241;
				}
				num12 = 344;
				num23 = 10;
				array54 = (byte[])dBToDataTable.Rows[0]["FLD_WEARITEM"];
				num7 = 0;
				num12 = 360;
				while (true)
				{
					num12 = 194;
					if (num7 >= 31)
					{
						break;
					}
					array11 = new byte[World.数据库单个物品大小];
					num12 = 45;
					if (num7 >= 16)
					{
						num12 = 284;
						num12 = 239;
						if (array54.Length >= num7 * World.数据库单个物品大小 + World.数据库单个物品大小)
						{
							num12 = 64;
							try
							{
								System.Buffer.BlockCopy(array54, num7 * World.数据库单个物品大小, array11, 0, World.数据库单个物品大小);
							}
							catch (Exception ex20)
							{
								Form1.WriteLine(num7, "  " + ex20);
							}
						}
						辅助装备栏装备[num7 - 16] = new 物品类(array11, num7 - 16);
						byte[] array31;
						array31 = new byte[4];
						System.Buffer.BlockCopy(辅助装备栏装备[num7 - 16].Byte_Item, World.物品属性大小, array31, 0, 4);
						num30 = BitConverter.ToInt32(array31, 0);
						num12 = 147;
						if (num30 > 0)
						{
							num12 = 32;
							timeSpan = DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num30));
							num12 = 265;
							if (timeSpan.TotalSeconds >= 0.0)
							{
								num12 = 160;
								GameMessage("Các vật phẩm trong khe thiết bị mòn đã hết hạn sử dụng[" + 辅助装备栏装备[num7 - 16].得到物品名称() + "],Hệ thống đã xóa！", 9, "GameMessage");
								辅助装备栏装备[num7 - 16].Byte_Item = new byte[World.数据库单个物品大小];
								num12 = 137;
							}
						}
						num12 = 11;
						if (World.AllItmelog == 1)
						{
							num12 = 274;
							try
							{
								num12 = 9;
								if (辅助装备栏装备[num7 - 16].得到物品位置类型() != 1)
								{
									num12 = 18;
									num12 = 26;
									if (辅助装备栏装备[num7 - 16].得到物品位置类型() != 2)
									{
										num12 = 25;
										num12 = 3;
										if (辅助装备栏装备[num7 - 16].得到物品位置类型() != 5)
										{
											num12 = 29;
											num12 = 23;
											if (辅助装备栏装备[num7 - 16].得到物品位置类型() != 6)
											{
												num12 = 0;
												num12 = 6;
												if (辅助装备栏装备[num7 - 16].得到物品位置类型() != 4)
												{
													num12 = 2;
													num12 = 4;
													if (辅助装备栏装备[num7 - 16].得到物品位置类型() == 12)
													{
														num12 = 20;
														num12 = 14;
														if (辅助装备栏装备[num7 - 16].属性1.属性类型 != 7)
														{
															num12 = 19;
															num12 = 5;
															if (辅助装备栏装备[num7 - 16].属性2.属性类型 != 7)
															{
																num12 = 10;
																num12 = 24;
																if (辅助装备栏装备[num7 - 16].属性3.属性类型 != 7)
																{
																	num12 = 7;
																	num12 = 8;
																	if (辅助装备栏装备[num7 - 16].属性4.属性类型 != 7)
																	{
																		goto IL_3a8b;
																	}
																	num12 = 17;
																}
															}
														}
														Form1.WriteLine(6, "发现WG防物品  辅助装备栏装备  [" + Userid + "]-[" + UserName + "]  位置[" + (num7 - 16) + "]  编号[" + BitConverter.ToInt32(辅助装备栏装备[num7 - 16].物品全局ID, 0) + "]  物品名称[" + 辅助装备栏装备[num7 - 16].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(辅助装备栏装备[num7 - 16].物品数量, 0) + "]  属性:[" + 辅助装备栏装备[num7 - 16].FLD_MAGIC0 + "," + 辅助装备栏装备[num7 - 16].FLD_MAGIC1 + "," + 辅助装备栏装备[num7 - 16].FLD_MAGIC2 + "," + 辅助装备栏装备[num7 - 16].FLD_MAGIC3 + "," + 辅助装备栏装备[num7 - 16].FLD_MAGIC4 + "]");
														辅助装备栏装备[num7 - 16].Byte_Item = new byte[World.数据库单个物品大小];
														num12 = 22;
													}
												}
												goto IL_3a8b;
											}
										}
									}
								}
								num12 = 15;
								if (辅助装备栏装备[num7 - 16].属性1.属性类型 != 7)
								{
									num12 = 21;
									num12 = 27;
									if (辅助装备栏装备[num7 - 16].属性2.属性类型 != 7)
									{
										num12 = 28;
										num12 = 13;
										if (辅助装备栏装备[num7 - 16].属性3.属性类型 != 7)
										{
											num12 = 1;
											num12 = 12;
											if (辅助装备栏装备[num7 - 16].属性4.属性类型 != 7)
											{
												goto IL_3a8b;
											}
											num12 = 30;
										}
									}
								}
								Form1.WriteLine(6, "发现WG防物品  辅助装备栏装备  [" + Userid + "]-[" + UserName + "]  位置[" + (num7 - 16) + "]  编号[" + BitConverter.ToInt32(辅助装备栏装备[num7 - 16].物品全局ID, 0) + "]  物品名称[" + 辅助装备栏装备[num7 - 16].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(辅助装备栏装备[num7 - 16].物品数量, 0) + "]  属性:[" + 辅助装备栏装备[num7 - 16].FLD_MAGIC0 + "," + 辅助装备栏装备[num7 - 16].FLD_MAGIC1 + "," + 辅助装备栏装备[num7 - 16].FLD_MAGIC2 + "," + 辅助装备栏装备[num7 - 16].FLD_MAGIC3 + "," + 辅助装备栏装备[num7 - 16].FLD_MAGIC4 + "]");
								辅助装备栏装备[num7 - 16].Byte_Item = new byte[World.数据库单个物品大小];
								num12 = 16;
								goto IL_3a8b;
								IL_3a8b:
								num12 = 11;
							}
							catch (Exception ex14)
							{
								string[] array32;
								array32 = new string[24]
								{
									"查物品错误        Item_In_Bag  错误  [",
									Userid,
									"]-[",
									UserName,
									"]  位置[",
									(num7 - 16).ToString(),
									"]  编号[",
									BitConverter.ToInt32(辅助装备栏装备[num7 - 16].物品全局ID, 0).ToString(),
									"]  物品名称[",
									辅助装备栏装备[num7 - 16].得到物品名称(),
									"]  物品数量[",
									BitConverter.ToInt32(辅助装备栏装备[num7 - 16].物品数量, 0).ToString(),
									"]  属性:[",
									null,
									null,
									null,
									null,
									null,
									null,
									null,
									null,
									null,
									null,
									null
								};
								array32[13] = 辅助装备栏装备[num7 - 16].FLD_MAGIC0.ToString();
								array32[14] = ",";
								array32[15] = 辅助装备栏装备[num7 - 16].FLD_MAGIC1.ToString();
								array32[16] = ",";
								array32[17] = 辅助装备栏装备[num7 - 16].FLD_MAGIC2.ToString();
								array32[18] = ",";
								array32[19] = 辅助装备栏装备[num7 - 16].FLD_MAGIC3.ToString();
								array32[20] = ",";
								array32[21] = 辅助装备栏装备[num7 - 16].FLD_MAGIC4.ToString();
								array32[22] = "]";
								array32[23] = ex14?.ToString();
								Form1.WriteLine(1, string.Concat(array32));
							}
						}
					}
					else
					{
						num12 = 118;
						if (array54.Length >= num7 * World.数据库单个物品大小 + World.数据库单个物品大小)
						{
							num12 = 270;
							try
							{
								System.Buffer.BlockCopy(array54, num7 * World.数据库单个物品大小, array11, 0, World.数据库单个物品大小);
							}
							catch (Exception ex21)
							{
								Form1.WriteLine(num7, "  " + ex21);
							}
						}
						Item_Wear[num7] = new 物品类(array11, num7);
						byte[] array33;
						array33 = new byte[4];
						System.Buffer.BlockCopy(Item_Wear[num7].Byte_Item, World.物品属性大小, array33, 0, 4);
						num22 = BitConverter.ToInt32(array33, 0);
						num12 = 153;
						if (num22 > 0)
						{
							num12 = 254;
							timeSpan = DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num22));
							num12 = 359;
							if (timeSpan.TotalSeconds >= 0.0)
							{
								num12 = 141;
								GameMessage("Các vật phẩm trong khe thiết bị mòn đã hết hạn sử dụng [" + Item_Wear[num7].得到物品名称() + "],Hệ thống đã bị xóa！", 9, "GameMessage");
								Item_Wear[num7].Byte_Item = new byte[World.数据库单个物品大小];
								num12 = 223;
							}
						}
						num12 = 48;
						if (World.AllItmelog == 1)
						{
							num12 = 325;
							try
							{
								num12 = 2;
								if (Item_Wear[num7].得到物品位置类型() != 1)
								{
									num12 = 17;
									num12 = 28;
									if (Item_Wear[num7].得到物品位置类型() != 2)
									{
										num12 = 30;
										num12 = 8;
										if (Item_Wear[num7].得到物品位置类型() != 5)
										{
											num12 = 5;
											num12 = 10;
											if (Item_Wear[num7].得到物品位置类型() != 6)
											{
												num12 = 7;
												num12 = 0;
												if (Item_Wear[num7].得到物品位置类型() != 4)
												{
													num12 = 24;
													num12 = 13;
													if (Item_Wear[num7].得到物品位置类型() == 12)
													{
														num12 = 21;
														num12 = 6;
														if (Item_Wear[num7].属性1.属性类型 != 7)
														{
															num12 = 3;
															num12 = 9;
															if (Item_Wear[num7].属性2.属性类型 != 7)
															{
																num12 = 29;
																num12 = 26;
																if (Item_Wear[num7].属性3.属性类型 != 7)
																{
																	num12 = 16;
																	num12 = 1;
																	if (Item_Wear[num7].属性4.属性类型 != 7)
																	{
																		goto IL_43ee;
																	}
																	num12 = 19;
																}
															}
														}
														Form1.WriteLine(6, "发现WG防物品  Item_Wear  [" + Userid + "]-[" + UserName + "]  位置[" + num7 + "]  编号[" + BitConverter.ToInt32(Item_Wear[num7].物品全局ID, 0) + "]  物品名称[" + Item_Wear[num7].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(Item_Wear[num7].物品数量, 0) + "]  属性:[" + Item_Wear[num7].FLD_MAGIC0 + "," + Item_Wear[num7].FLD_MAGIC1 + "," + Item_Wear[num7].FLD_MAGIC2 + "," + Item_Wear[num7].FLD_MAGIC3 + "," + Item_Wear[num7].FLD_MAGIC4 + "]");
														Item_Wear[num7].Byte_Item = new byte[World.数据库单个物品大小];
														num12 = 22;
													}
												}
												goto IL_43ee;
											}
										}
									}
								}
								num12 = 20;
								if (Item_Wear[num7].属性1.属性类型 != 7)
								{
									num12 = 18;
									num12 = 23;
									if (Item_Wear[num7].属性2.属性类型 != 7)
									{
										num12 = 15;
										num12 = 25;
										if (Item_Wear[num7].属性3.属性类型 != 7)
										{
											num12 = 4;
											num12 = 11;
											if (Item_Wear[num7].属性4.属性类型 != 7)
											{
												goto IL_43ee;
											}
											num12 = 27;
										}
									}
								}
								Form1.WriteLine(6, "发现WG防物品  Item_Wear  [" + Userid + "]-[" + UserName + "]  位置[" + num7 + "]  编号[" + BitConverter.ToInt32(Item_Wear[num7].物品全局ID, 0) + "]  物品名称[" + Item_Wear[num7].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(Item_Wear[num7].物品数量, 0) + "]  属性:[" + Item_Wear[num7].FLD_MAGIC0 + "," + Item_Wear[num7].FLD_MAGIC1 + "," + Item_Wear[num7].FLD_MAGIC2 + "," + Item_Wear[num7].FLD_MAGIC3 + "," + Item_Wear[num7].FLD_MAGIC4 + "]");
								Item_Wear[num7].Byte_Item = new byte[World.数据库单个物品大小];
								num12 = 12;
								goto IL_43ee;
								IL_43ee:
								num12 = 14;
							}
							catch (Exception ex15)
							{
								string[] array35;
								array35 = new string[24]
								{
									"查物品错误        Item_In_Bag  错误  [",
									Userid,
									"]-[",
									UserName,
									"]  位置[",
									num7.ToString(),
									"]  编号[",
									BitConverter.ToInt32(Item_Wear[num7].物品全局ID, 0).ToString(),
									"]  物品名称[",
									Item_Wear[num7].得到物品名称(),
									"]  物品数量[",
									BitConverter.ToInt32(Item_Wear[num7].物品数量, 0).ToString(),
									"]  属性:[",
									Item_Wear[num7].FLD_MAGIC0.ToString(),
									",",
									null,
									null,
									null,
									null,
									null,
									null,
									null,
									null,
									null
								};
								array35[15] = Item_Wear[num7].FLD_MAGIC1.ToString();
								array35[16] = ",";
								array35[17] = Item_Wear[num7].FLD_MAGIC2.ToString();
								array35[18] = ",";
								array35[19] = Item_Wear[num7].FLD_MAGIC3.ToString();
								array35[20] = ",";
								array35[21] = Item_Wear[num7].FLD_MAGIC4.ToString();
								array35[22] = "]";
								array35[23] = ex15?.ToString();
								Form1.WriteLine(1, string.Concat(array35));
							}
						}
					}
					num7++;
					num12 = 242;
				}
				num12 = 175;
				num23 = 11;
				array3 = (byte[])dBToDataTable.Rows[0]["FLD_QUEST"];
				num13 = 0;
				num12 = 347;
				while (true)
				{
					num12 = 225;
					if (num13 < 100)
					{
						array4 = new byte[4];
						num12 = 317;
						try
						{
							num12 = 3;
							int num38;
							num38 = 3;
							while (true)
							{
								switch ((array3.Length >= num13 * 4 + 4) ? 8 : 7)
								{
								case 7:
									goto end_IL_4646;
								case 8:
									System.Buffer.BlockCopy(array3, num13 * 4, array4, 0, 4);
									任务类 = new 任务类(array4);
									num12 = 4;
									num38 = 4;
									goto case 4;
								case 4:
									if (任务类.任务ID == 0)
									{
										break;
									}
									num12 = 2;
									num38 = 2;
									goto case 2;
								case 2:
									num12 = 1;
									num38 = 1;
									goto case 1;
								case 1:
									if (任务.ContainsKey(任务类.任务ID))
									{
										break;
									}
									num12 = 0;
									num38 = 0;
									goto case 0;
								case 0:
									任务.Add(任务类.任务ID, 任务类);
									num12 = 5;
									num38 = 5;
									break;
								case 5:
									break;
								default:
									continue;
								case 6:
									goto IL_479a;
								}
								num12 = 6;
								num38 = 6;
								break;
							}
							goto IL_479a;
							end_IL_4646:;
						}
						catch (Exception value2)
						{
							Console.WriteLine(value2);
							goto IL_479a;
						}
					}
					else
					{
						num12 = 138;
					}
					break;
					IL_479a:
					num13++;
					num12 = 268;
				}
				num23 = 12;
				array26 = (byte[])dBToDataTable.Rows[0]["FLD_QUEST_FINISH"];
				num27 = 0;
				num12 = 143;
				while (true)
				{
					num12 = 229;
					if (num27 < 500)
					{
						array18 = new byte[2];
						num12 = 13;
						try
						{
							num12 = 5;
							int num39;
							num39 = 5;
							while (true)
							{
								switch ((array26.Length >= num27 * 2 + 2) ? 2 : 6)
								{
								case 6:
									goto end_IL_4814;
								case 2:
									System.Buffer.BlockCopy(array26, num27 * 2, array18, 0, 2);
									num35 = BitConverter.ToInt16(array18, 0);
									num12 = 4;
									num39 = 4;
									goto case 4;
								case 4:
									if (num35 == 0)
									{
										break;
									}
									num12 = 0;
									num39 = 0;
									goto case 0;
								case 0:
									num12 = 7;
									num39 = 7;
									goto case 7;
								case 7:
									if (已完成任务.ContainsValue(num35))
									{
										break;
									}
									num12 = 1;
									num39 = 1;
									goto case 1;
								case 1:
									已完成任务.Add(num35, num35);
									num12 = 3;
									num39 = 3;
									break;
								case 3:
									break;
								default:
									continue;
								case 8:
									goto IL_4949;
								}
								num12 = 8;
								num39 = 8;
								break;
							}
							goto IL_4949;
							end_IL_4814:;
						}
						catch
						{
							goto IL_4949;
						}
					}
					else
					{
						num12 = 171;
					}
					break;
					IL_4949:
					num27++;
					num12 = 70;
				}
				num23 = 13;
				传书列表.Clear();
				dataTable5 = RxjhClass.得到传书列表(UserName);
				num12 = 80;
				if (dataTable5 != null)
				{
					num12 = 367;
					num45 = 0;
					num12 = 272;
					while (true)
					{
						num12 = 320;
						if (num45 >= dataTable5.Rows.Count)
						{
							break;
						}
						个人传书类 个人传书类;
						个人传书类 = new 个人传书类();
						个人传书类.传书ID = (int)dataTable5.Rows[num45]["ID"];
						个人传书类.是否NPC = (int)dataTable5.Rows[num45]["发送NPC"];
						个人传书类.传书发送人 = dataTable5.Rows[num45]["发送人物名"].ToString();
						个人传书类.传书内容 = dataTable5.Rows[num45]["传书内容"].ToString();
						个人传书类.传书时间 = DateTime.Parse(dataTable5.Rows[num45]["传书时间"].ToString());
						个人传书类.是否已读 = (int)dataTable5.Rows[num45]["阅读标识"];
						传书列表.Add(个人传书类.传书ID, 个人传书类);
						num45++;
						num12 = 168;
					}
					num12 = 59;
					dataTable5.Dispose();
					num12 = 36;
				}
				num23 = 14;
				dataTable2 = RxjhClass.GetUserWarehouse(Userid, UserName);
				num12 = 293;
				if (dataTable2 == null)
				{
					num12 = 371;
					num12 = 39;
					if (Client != null)
					{
						num12 = 199;
						Client.Dispose();
						num12 = 378;
					}
				}
				num12 = 228;
				if (dataTable2.Rows[0] == null)
				{
					num12 = 134;
					num12 = 353;
					if (Client != null)
					{
						num12 = 8;
						Client.Dispose();
						num12 = 142;
					}
				}
				array53 = (byte[])dataTable2.Rows[0]["FLD_ITEM"];
				num12 = 303;
				try
				{
					WareHouse_Money = long.Parse(dataTable2.Rows[0]["FLD_MONEY"].ToString());
				}
				catch
				{
					WareHouse_Money = 0L;
				}
				num14 = 0;
				num12 = 327;
				while (true)
				{
					num12 = 162;
					if (num14 >= 60)
					{
						break;
					}
					array20 = new byte[World.数据库单个物品大小];
					num12 = 311;
					if (array53.Length >= num14 * World.数据库单个物品大小 + World.数据库单个物品大小)
					{
						num12 = 50;
						try
						{
							System.Buffer.BlockCopy(array53, num14 * World.数据库单个物品大小, array20, 0, World.数据库单个物品大小);
						}
						catch (Exception value3)
						{
							Console.WriteLine(value3);
						}
					}
					WareHouse[num14] = new 物品类(array20, num14);
					num12 = 38;
					if (WareHouse[num14].Get物品ID == 1008001507)
					{
						num12 = 126;
						是否携带披风行囊 = true;
						num12 = 253;
					}
					byte[] array36;
					array36 = new byte[4];
					System.Buffer.BlockCopy(WareHouse[num14].Byte_Item, World.物品属性大小, array36, 0, 4);
					num24 = BitConverter.ToInt32(array36, 0);
					num12 = 213;
					if (num24 > 0)
					{
						num12 = 30;
						timeSpan = DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num24));
						num12 = 68;
						if (timeSpan.TotalSeconds >= 0.0)
						{
							num12 = 129;
							GameMessage("Các mặt hàng trong kho cá nhân đã hết hạn sử dụng[" + WareHouse[num14].得到物品名称() + "],Hệ thống đã bị xóa ！", 9, "GameMessage");
							WareHouse[num14].Byte_Item = new byte[World.数据库单个物品大小];
							num12 = 3;
						}
					}
					num12 = 323;
					if (World.AllItmelog == 1)
					{
						num12 = 121;
						try
						{
							num12 = 21;
							if (WareHouse[num14].得到物品位置类型() != 1)
							{
								num12 = 19;
								num12 = 10;
								if (WareHouse[num14].得到物品位置类型() != 2)
								{
									num12 = 5;
									num12 = 18;
									if (WareHouse[num14].得到物品位置类型() != 5)
									{
										num12 = 15;
										num12 = 9;
										if (WareHouse[num14].得到物品位置类型() != 6)
										{
											num12 = 23;
											num12 = 20;
											if (WareHouse[num14].得到物品位置类型() != 4)
											{
												num12 = 8;
												num12 = 16;
												if (WareHouse[num14].得到物品位置类型() == 12)
												{
													num12 = 28;
													num12 = 14;
													if (WareHouse[num14].属性1.属性类型 != 7)
													{
														num12 = 11;
														num12 = 2;
														if (WareHouse[num14].属性2.属性类型 != 7)
														{
															num12 = 25;
															num12 = 29;
															if (WareHouse[num14].属性3.属性类型 != 7)
															{
																num12 = 26;
																num12 = 4;
																if (WareHouse[num14].属性4.属性类型 != 7)
																{
																	goto IL_5403;
																}
																num12 = 17;
															}
														}
													}
													Form1.WriteLine(6, "发现WG防物品  WareHouse  [" + Userid + "]-[" + UserName + "]  位置[" + num14 + "]  编号[" + BitConverter.ToInt32(WareHouse[num14].物品全局ID, 0) + "]  物品名称[" + WareHouse[num14].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(WareHouse[num14].物品数量, 0) + "]  属性:[" + WareHouse[num14].FLD_MAGIC0 + "," + WareHouse[num14].FLD_MAGIC1 + "," + WareHouse[num14].FLD_MAGIC2 + "," + WareHouse[num14].FLD_MAGIC3 + "," + WareHouse[num14].FLD_MAGIC4 + "]");
													WareHouse[num14].Byte_Item = new byte[World.数据库单个物品大小];
													num12 = 24;
												}
											}
											goto IL_5403;
										}
									}
								}
							}
							num12 = 1;
							if (WareHouse[num14].属性1.属性类型 != 7)
							{
								num12 = 0;
								num12 = 27;
								if (WareHouse[num14].属性2.属性类型 != 7)
								{
									num12 = 22;
									num12 = 7;
									if (WareHouse[num14].属性3.属性类型 != 7)
									{
										num12 = 3;
										num12 = 30;
										if (WareHouse[num14].属性4.属性类型 != 7)
										{
											goto IL_5403;
										}
										num12 = 13;
									}
								}
							}
							Form1.WriteLine(6, "发现WG防物品  WareHouse  [" + Userid + "]-[" + UserName + "]  位置[" + num14 + "]  编号[" + BitConverter.ToInt32(WareHouse[num14].物品全局ID, 0) + "]  物品名称[" + WareHouse[num14].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(WareHouse[num14].物品数量, 0) + "]  属性:[" + WareHouse[num14].FLD_MAGIC0 + "," + WareHouse[num14].FLD_MAGIC1 + "," + WareHouse[num14].FLD_MAGIC2 + "," + WareHouse[num14].FLD_MAGIC3 + "," + WareHouse[num14].FLD_MAGIC4 + "]");
							WareHouse[num14].Byte_Item = new byte[World.数据库单个物品大小];
							num12 = 6;
							goto IL_5403;
							IL_5403:
							num12 = 12;
						}
						catch (Exception ex16)
						{
							string[] array37;
							array37 = new string[24]
							{
								"查物品错误                WareHouse  错误    [",
								Userid,
								"]-[",
								UserName,
								"]  位置[",
								num14.ToString(),
								"]  编号[",
								BitConverter.ToInt32(WareHouse[num14].物品全局ID, 0).ToString(),
								"]  物品名称[",
								WareHouse[num14].得到物品名称(),
								"]  物品数量[",
								BitConverter.ToInt32(WareHouse[num14].物品数量, 0).ToString(),
								"]  属性:[",
								WareHouse[num14].FLD_MAGIC0.ToString(),
								",",
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null
							};
							array37[15] = WareHouse[num14].FLD_MAGIC1.ToString();
							array37[16] = ",";
							array37[17] = WareHouse[num14].FLD_MAGIC2.ToString();
							array37[18] = ",";
							array37[19] = WareHouse[num14].FLD_MAGIC3.ToString();
							array37[20] = ",";
							array37[21] = WareHouse[num14].FLD_MAGIC4.ToString();
							array37[22] = "]";
							array37[23] = ex16?.ToString();
							Form1.WriteLine(1, string.Concat(array37));
						}
					}
					num14++;
					num12 = 271;
				}
				num12 = 72;
				dataTable2.Dispose();
				num23 = 15;
				dataTable = RxjhClass.GetUserPublicWarehouse(Userid);
				num12 = 370;
				if (dataTable == null)
				{
					num12 = 339;
					num12 = 91;
					if (Client != null)
					{
						num12 = 244;
						Client.Dispose();
						num12 = 56;
					}
				}
				array12 = (byte[])dataTable.Rows[0]["FLD_ITEM"];
				综合仓库装备数据版本 = (int)dataTable.Rows[0]["FLD_ZBVER"];
				array23 = (byte[])dataTable.Rows[0]["FLD_ITIME"];
				num12 = 100;
				try
				{
					WareHouse_chung_Money = long.Parse(dataTable.Rows[0]["FLD_MONEY"].ToString());
				}
				catch
				{
					WareHouse_chung_Money = 0L;
				}
				num8 = 0;
				num12 = 331;
				while (true)
				{
					num12 = 302;
					if (num8 >= 60)
					{
						break;
					}
					array2 = new byte[World.数据库单个物品大小];
					num12 = 28;
					if (array12.Length >= num8 * World.数据库单个物品大小 + World.数据库单个物品大小)
					{
						num12 = 318;
						try
						{
							System.Buffer.BlockCopy(array12, num8 * World.数据库单个物品大小, array2, 0, World.数据库单个物品大小);
						}
						catch (Exception value4)
						{
							Console.WriteLine(value4);
						}
					}
					Public_WareHouse[num8] = new 物品类(array2, num8);
					num12 = 342;
					if (Public_WareHouse[num8].Get物品ID == 1008001507)
					{
						num12 = 34;
						是否携带披风行囊 = true;
						num12 = 280;
					}
					byte[] array38;
					array38 = new byte[4];
					System.Buffer.BlockCopy(Public_WareHouse[num8].Byte_Item, World.物品属性大小, array38, 0, 4);
					num9 = BitConverter.ToInt32(array38, 0);
					num12 = 158;
					if (num9 > 0)
					{
						num12 = 304;
						timeSpan = DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num9));
						num12 = 386;
						if (timeSpan.TotalSeconds >= 0.0)
						{
							num12 = 87;
							GameMessage("Các mặt hàng trong kho công cộng đã hết hạn sử dụng [" + Public_WareHouse[num8].得到物品名称() + "],Hệ thống đã bị xóa！", 9, "GameMessage");
							Public_WareHouse[num8].Byte_Item = new byte[World.数据库单个物品大小];
							num12 = 159;
						}
					}
					num12 = 200;
					if (World.AllItmelog == 1)
					{
						num12 = 98;
						try
						{
							num12 = 3;
							if (Public_WareHouse[num8].得到物品位置类型() != 1)
							{
								num12 = 26;
								num12 = 15;
								if (Public_WareHouse[num8].得到物品位置类型() != 2)
								{
									num12 = 5;
									num12 = 9;
									if (Public_WareHouse[num8].得到物品位置类型() != 5)
									{
										num12 = 20;
										num12 = 18;
										if (Public_WareHouse[num8].得到物品位置类型() != 6)
										{
											num12 = 23;
											num12 = 16;
											if (Public_WareHouse[num8].得到物品位置类型() != 4)
											{
												num12 = 21;
												num12 = 0;
												if (Public_WareHouse[num8].得到物品位置类型() == 12)
												{
													num12 = 17;
													num12 = 24;
													if (Public_WareHouse[num8].属性1.属性类型 != 7)
													{
														num12 = 27;
														num12 = 2;
														if (Public_WareHouse[num8].属性2.属性类型 != 7)
														{
															num12 = 6;
															num12 = 1;
															if (Public_WareHouse[num8].属性3.属性类型 != 7)
															{
																num12 = 19;
																num12 = 25;
																if (Public_WareHouse[num8].属性4.属性类型 != 7)
																{
																	goto IL_5ebb;
																}
																num12 = 12;
															}
														}
													}
													Form1.WriteLine(6, "发现WG防物品  Public_WareHouse  [" + Userid + "]-[" + UserName + "]  位置[" + num8 + "]  编号[" + BitConverter.ToInt32(Public_WareHouse[num8].物品全局ID, 0) + "]  物品名称[" + Public_WareHouse[num8].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(Public_WareHouse[num8].物品数量, 0) + "]  属性:[" + Public_WareHouse[num8].FLD_MAGIC0 + "," + Public_WareHouse[num8].FLD_MAGIC1 + "," + Public_WareHouse[num8].FLD_MAGIC2 + "," + Public_WareHouse[num8].FLD_MAGIC3 + "," + Public_WareHouse[num8].FLD_MAGIC4 + "]");
													Public_WareHouse[num8].Byte_Item = new byte[World.数据库单个物品大小];
													num12 = 7;
												}
											}
											goto IL_5ebb;
										}
									}
								}
							}
							num12 = 13;
							if (Public_WareHouse[num8].属性1.属性类型 != 7)
							{
								num12 = 29;
								num12 = 14;
								if (Public_WareHouse[num8].属性2.属性类型 != 7)
								{
									num12 = 22;
									num12 = 11;
									if (Public_WareHouse[num8].属性3.属性类型 != 7)
									{
										num12 = 30;
										num12 = 10;
										if (Public_WareHouse[num8].属性4.属性类型 != 7)
										{
											goto IL_5ebb;
										}
										num12 = 28;
									}
								}
							}
							Form1.WriteLine(6, "发现WG防物品  Public_WareHouse  [" + Userid + "]-[" + UserName + "]  位置[" + num8 + "]  编号[" + BitConverter.ToInt32(Public_WareHouse[num8].物品全局ID, 0) + "]  物品名称[" + Public_WareHouse[num8].得到物品名称() + "]  物品数量[" + BitConverter.ToInt32(Public_WareHouse[num8].物品数量, 0) + "]  属性:[" + Public_WareHouse[num8].FLD_MAGIC0 + "," + Public_WareHouse[num8].FLD_MAGIC1 + "," + Public_WareHouse[num8].FLD_MAGIC2 + "," + Public_WareHouse[num8].FLD_MAGIC3 + "," + Public_WareHouse[num8].FLD_MAGIC4 + "]");
							Public_WareHouse[num8].Byte_Item = new byte[World.数据库单个物品大小];
							num12 = 4;
							goto IL_5ebb;
							IL_5ebb:
							num12 = 8;
						}
						catch (Exception ex10)
						{
							string[] array39;
							array39 = new string[24]
							{
								"查物品错误                WareHouse  错误  [",
								Userid,
								"]-[",
								UserName,
								"]  位置[",
								num8.ToString(),
								"]  编号[",
								BitConverter.ToInt32(Public_WareHouse[num8].物品全局ID, 0).ToString(),
								"]  物品名称[",
								Public_WareHouse[num8].得到物品名称(),
								"]  物品数量[",
								BitConverter.ToInt32(Public_WareHouse[num8].物品数量, 0).ToString(),
								"]  属性:[",
								Public_WareHouse[num8].FLD_MAGIC0.ToString(),
								",",
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null
							};
							array39[15] = Public_WareHouse[num8].FLD_MAGIC1.ToString();
							array39[16] = ",";
							array39[17] = Public_WareHouse[num8].FLD_MAGIC2.ToString();
							array39[18] = ",";
							array39[19] = Public_WareHouse[num8].FLD_MAGIC3.ToString();
							array39[20] = ",";
							array39[21] = Public_WareHouse[num8].FLD_MAGIC4.ToString();
							array39[22] = "]";
							array39[23] = ex10?.ToString();
							Form1.WriteLine(1, string.Concat(array39));
						}
					}
					num8++;
					num12 = 81;
				}
				num12 = 279;
				dataTable.Dispose();
				array9 = (byte[])dBToDataTable.Rows[0]["FLD_STIME"];
				num12 = 275;
				if (array9 != null)
				{
					num12 = 177;
					num12 = 205;
					if (array9.Length > 1)
					{
						num12 = 17;
						array25 = new byte[16];
						System.Buffer.BlockCopy(array9, 0, array25, 0, 16);
						num33 = 0;
						num12 = 12;
						while (true)
						{
							num12 = 35;
							if (num33 < 40)
							{
								num12 = 24;
								try
								{
									while (true)
									{
										byte[] array40;
										array40 = new byte[4];
										byte[] array41;
										array41 = new byte[4];
										System.Buffer.BlockCopy(array25, num33 * 8, array40, 0, 4);
										System.Buffer.BlockCopy(array25, num33 * 8 + 4, array41, 0, 4);
										num12 = 6;
										int num40;
										num40 = 6;
										while (true)
										{
											switch ((BitConverter.ToInt32(array40, 0) > 0) ? 3 : 5)
											{
											case 1:
												goto end_IL_615e;
											case 3:
												num12 = 4;
												num40 = 4;
												goto case 4;
											case 4:
												if (!时间药品.ContainsKey(BitConverter.ToInt32(array40, 0)))
												{
													num12 = 2;
													num40 = 2;
													goto case 2;
												}
												goto case 0;
											case 2:
											{
												时间药品类 时间药品类;
												时间药品类 = new 时间药品类();
												时间药品类.药品ID = BitConverter.ToInt32(array40, 0);
												时间药品类.时间 = BitConverter.ToInt32(array41, 0);
												时间药品.Add(时间药品类.药品ID, 时间药品类);
												num12 = 0;
												num40 = 0;
												goto case 0;
											}
											case 0:
												num12 = 1;
												num40 = 1;
												goto end_IL_615e;
											case 6:
												continue;
											case 5:
												goto IL_6320;
											}
											break;
										}
									}
									end_IL_615e:;
								}
								catch (Exception value5)
								{
									Console.WriteLine(value5);
								}
								num33++;
								num12 = 227;
								continue;
							}
							num12 = 167;
							break;
						}
					}
				}
				goto IL_6320;
				IL_6320:
				array13 = (byte[])dBToDataTable.Rows[0]["FLD_CHTIME"];
				num12 = 263;
				if (array13 != null)
				{
					num12 = 334;
					num12 = 235;
					if (array13.Length > 1)
					{
						num12 = 257;
						array14 = new byte[16];
						System.Buffer.BlockCopy(array13, 0, array14, 0, 16);
						num21 = 0;
						num12 = 351;
						while (true)
						{
							num12 = 150;
							if (num21 < 40)
							{
								num12 = 135;
								try
								{
									while (true)
									{
										byte[] array42;
										array42 = new byte[4];
										byte[] array43;
										array43 = new byte[4];
										System.Buffer.BlockCopy(array14, num21 * 8, array42, 0, 4);
										System.Buffer.BlockCopy(array14, num21 * 8 + 4, array43, 0, 4);
										num12 = 4;
										int num41;
										num41 = 4;
										while (true)
										{
											switch ((BitConverter.ToInt32(array42, 0) > 0) ? 1 : 2)
											{
											case 2:
												goto end_IL_63d1;
											case 1:
												num12 = 3;
												num41 = 3;
												goto case 3;
											case 3:
												if (!称号药品.ContainsKey(BitConverter.ToInt32(array42, 0)))
												{
													num12 = 6;
													num41 = 6;
													goto case 6;
												}
												goto case 5;
											case 6:
											{
												称号药品类 称号药品类;
												称号药品类 = new 称号药品类();
												称号药品类.药品ID = BitConverter.ToInt32(array42, 0);
												称号药品类.时间 = BitConverter.ToInt32(array43, 0);
												称号药品.Add(称号药品类.药品ID, 称号药品类);
												num12 = 5;
												num41 = 5;
												goto case 5;
											}
											case 5:
												num12 = 0;
												num41 = 0;
												goto IL_6572;
											case 4:
												continue;
											case 0:
												goto IL_6572;
											}
											break;
										}
									}
									end_IL_63d1:;
								}
								catch (Exception value6)
								{
									Console.WriteLine(value6);
									goto IL_6572;
								}
							}
							else
							{
								num12 = 89;
							}
							break;
							IL_6572:
							num21++;
							num12 = 349;
						}
					}
				}
				num23 = 16;
				个人药品 = null;
				num12 = 86;
				if (!dBToDataTable.Rows[0]["FLD_CTIME"].Equals(null))
				{
					num12 = 387;
					个人药品 = (byte[])dBToDataTable.Rows[0]["FLD_CTIME"];
					num12 = 238;
				}
				num12 = 105;
				if (!dBToDataTable.Rows[0]["FLD_CTIMENEW"].Equals(null))
				{
					num12 = 369;
					追加状态物品New = (byte[])dBToDataTable.Rows[0]["FLD_CTIMENEW"];
					num12 = 276;
				}
				array10 = new byte[16];
				System.Buffer.BlockCopy(array23, 0, array10, 0, 16);
				num17 = 0;
				num12 = 104;
				while (true)
				{
					num12 = 286;
					if (num17 >= 2)
					{
						break;
					}
					num12 = 182;
					try
					{
						byte[] array44;
						array44 = new byte[4];
						byte[] array46;
						array46 = new byte[4];
						System.Buffer.BlockCopy(array10, num17 * 8, array44, 0, 4);
						System.Buffer.BlockCopy(array10, num17 * 8 + 4, array46, 0, 4);
						DateTime t;
						t = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(BitConverter.ToInt32(array46, 0));
						num12 = 1;
						if (!(t < DateTime.Now))
						{
							num12 = 7;
							num12 = 3;
							if (BitConverter.ToInt32(array44, 0) > 0)
							{
								num12 = 6;
								num12 = 2;
								if (!公有药品.ContainsKey(BitConverter.ToInt32(array44, 0)))
								{
									num12 = 0;
									公有药品类 公有药品类;
									公有药品类 = new 公有药品类();
									公有药品类.药品ID = BitConverter.ToInt32(array44, 0);
									公有药品类.时间 = BitConverter.ToInt32(array46, 0);
									公有药品.Add(公有药品类.药品ID, 公有药品类);
									num12 = 5;
								}
							}
						}
						num12 = 4;
					}
					catch (Exception value7)
					{
						Console.WriteLine(value7);
					}
					num17++;
					num12 = 383;
				}
				num12 = 163;
				num23 = 17;
				array7 = null;
				num12 = 77;
				if (dBToDataTable.Rows[0]["FLD_DOORS"] != null)
				{
					num12 = 300;
					array7 = (byte[])dBToDataTable.Rows[0]["FLD_DOORS"];
					num12 = 316;
				}
				土灵符坐标.Clear();
				num12 = 196;
				if (array7.Length >= 128)
				{
					num12 = 208;
					num20 = 0;
					num12 = 210;
					while (true)
					{
						num12 = 1;
						if (num20 >= 30)
						{
							break;
						}
						num12 = 261;
						try
						{
							byte[] array47;
							array47 = new byte[4];
							byte[] array48;
							array48 = new byte[4];
							byte[] array49;
							array49 = new byte[4];
							byte[] array50;
							array50 = new byte[4];
							byte[] array51;
							array51 = new byte[14];
							System.Buffer.BlockCopy(array7, num20 * 32 + 15, array50, 0, 4);
							System.Buffer.BlockCopy(array7, num20 * 32 + 19, array47, 0, 4);
							System.Buffer.BlockCopy(array7, num20 * 32 + 23, array48, 0, 4);
							System.Buffer.BlockCopy(array7, num20 * 32 + 27, array49, 0, 4);
							System.Buffer.BlockCopy(array7, num20 * 32, array51, 0, 14);
							string rxjh_name;
							rxjh_name = Encoding.Default.GetString(array51).Trim();
							num12 = 0;
							if ((double)BitConverter.ToSingle(array47, 0) == 0.0)
							{
								num12 = 3;
								num12 = 8;
								if ((double)BitConverter.ToSingle(array48, 0) == 0.0)
								{
									num12 = 10;
									num12 = 9;
									if (BitConverter.ToInt32(array50, 0) == 0)
									{
										goto IL_6ae8;
									}
									num12 = 4;
								}
							}
							坐标Class = new 坐标Class(BitConverter.ToSingle(array47, 0), BitConverter.ToSingle(array48, 0), BitConverter.ToSingle(array49, 0), BitConverter.ToInt32(array50, 0));
							坐标Class.Rxjh_name = rxjh_name;
							num12 = 7;
							if (土灵符坐标.ContainsKey(10 + num20))
							{
								num12 = 2;
								土灵符坐标.Remove(10 + num20);
								num12 = 6;
							}
							土灵符坐标.Add(10 + num20, 坐标Class);
							num12 = 5;
							goto IL_6ae8;
							IL_6ae8:
							num12 = 1;
						}
						catch
						{
						}
						num20++;
						num12 = 53;
					}
					num12 = 97;
				}
				num23 = 18;
				dataTable6 = RxjhClass.GetUserNameBp(UserName);
				num12 = 192;
				if (dataTable6 != null)
				{
					num12 = 110;
					帮派Id = (int)dataTable6.Rows[0]["Id"];
					TEN_BANG_DANG = dataTable6.Rows[0]["G_Name"].ToString();
					帮派人物等级 = (int)dataTable6.Rows[0]["leve"];
					dataTable7 = DBA.GetDBToDataTable($"SELECT  leve  FROM  TBL_XWWL_Guild  WHERE  ID  ={帮派Id}");
					num12 = 198;
					if (dataTable7 != null)
					{
						num12 = 60;
						帮派等级 = (int)dataTable7.Rows[0]["leve"];
						dataTable7.Dispose();
						num12 = 273;
					}
					帮派门服字 = (int)dataTable6.Rows[0]["门服字"];
					帮派门服颜色 = (int)dataTable6.Rows[0]["门服颜色"];
					num12 = 258;
					try
					{
						num12 = 0;
						if (dataTable6.Rows[0]["Mh"] != DBNull.Value)
						{
							num12 = 1;
							帮派门徽 = (byte[])dataTable6.Rows[0]["Mh"];
							num12 = 3;
						}
						num12 = 2;
					}
					catch (Exception ex11)
					{
						Form1.WriteLine(2, "读帮派数据出错  " + Userid + "    " + ex11.Message);
					}
					dataTable6.Dispose();
					num12 = 124;
				}
				num23 = 19;
				num23 = 20;
				计算人物基本数据();
				dBToDataTable.Dispose();
				num23 = 21;
				装备数据版本 = 1;
				综合仓库装备数据版本 = 1;
				num12 = 51;
			}
			catch (Exception ex12)
			{
				Form1.WriteLine(1, num23 + "|读出人物数据出错  " + Userid + "    " + ex12.Message);
				Client.Dispose();
			}
		}

		public void 记算夫妻武功攻击力数据()
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int[] array;
			array = null;
			List<int> list;
			list = null;
			List<int> list2;
			list2 = null;
			int[] array2;
			array2 = null;
			int num4;
			num4 = 0;
			if (武功新[2, 16] == null)
			{
				return;
			}
			list = new List<int>();
			list2 = new List<int>();
			for (num2 = 0; num2 < 32; num2++)
			{
				if (武功新[3, num2] != null)
				{
					num = 武功新[3, num2].FLD_AT + (武功新[3, num2].武功_等级 - 1) * 武功新[3, num2].FLD_每级加危害 / World.升天技能等级加成;
					if (num > 0)
					{
						升天气功武功等级 = 武功新[3, num2].武功_等级;
						list.Add(num);
						int item;
						item = 武功新[3, num2].FLD_MP + (武功新[3, num2].武功_等级 - 1) * 武功新[3, num2].FLD_每级加MP;
						list2.Add(item);
					}
				}
			}
			for (num3 = 0; num3 < 32; num3++)
			{
				if (武功新[0, num3] != null)
				{
					num4 = 武功新[0, num3].FLD_AT + (武功新[0, num3].武功_等级 - 1) * 武功新[0, num3].FLD_每级加危害 / World.升天技能等级加成;
					if (num4 > 0)
					{
						list.Add(num4);
						list2.Add(武功新[0, num3].FLD_MP);
					}
				}
			}
			array = list.ToArray();
			array2 = list2.ToArray();
			Array.Sort(array, array2);
			if (array.Length != 0)
			{
				夫妻武功攻击力 = array[array.Length - 1];
				夫妻武功攻击力MP = array2[array2.Length - 1];
			}
		}

		public void 读帮派数据()
		{
			int num;
			num = 0;
			DataTable dataTable;
			dataTable = null;
			DataTable userNameBp;
			userNameBp = RxjhClass.GetUserNameBp(UserName);
			if (userNameBp != null)
			{
				帮派Id = (int)userNameBp.Rows[0]["Id"];
				TEN_BANG_DANG = userNameBp.Rows[0]["G_Name"].ToString();
				帮派人物等级 = (int)userNameBp.Rows[0]["leve"];
				dataTable = DBA.GetDBToDataTable($"SELECT  leve  FROM  TBL_XWWL_Guild  WHERE  ID  ={帮派Id}");
				if (dataTable != null)
				{
					帮派等级 = (int)dataTable.Rows[0]["leve"];
					dataTable.Dispose();
				}
				帮派门服字 = (int)userNameBp.Rows[0]["门服字"];
				帮派门服颜色 = (int)userNameBp.Rows[0]["门服颜色"];
				try
				{
					if (userNameBp.Rows[0]["Mh"] != DBNull.Value)
					{
						帮派门徽 = (byte[])userNameBp.Rows[0]["Mh"];
					}
				}
				catch (Exception ex)
				{
					Form1.WriteLine(2, "读出帮派数据出错      " + Userid + "            " + ex.Message);
				}
				userNameBp.Dispose();
			}
			else
			{
				帮派Id = 0;
				TEN_BANG_DANG = string.Empty;
				帮派等级 = 0;
				帮派人物等级 = 0;
				帮派门服颜色 = 0;
				帮派门服字 = 0;
				帮派门徽 = null;
			}
		}

		public void 更新门派等级(string string_11)
		{
			int num;
			num = 7;
			try
			{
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
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Guild  WHERE  G_Master  ='" + string_11 + "'");
				if (dBToDataTable == null)
				{
					return;
				}
				num2 = (int)dBToDataTable.Rows[0]["胜"];
				num3 = (int)dBToDataTable.Rows[0]["ID"];
				num4 = (int)dBToDataTable.Rows[0]["leve"];
				num5 = 5;
				if (num2 >= 3 && num2 < 8)
				{
					num5 = 6;
				}
				else if (num2 >= 8)
				{
					num5 = 7;
				}
				num6 = num5;
				if (num4 != num6)
				{
					try
					{
						DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  leve={1}  WHERE  ID={0}", num3, num5));
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "帮战  更新门派等级()  出错：" + ex);
						Form1.WriteLine(100, "帮战  更新门派等级()  出错：" + ex);
					}
				}
				dBToDataTable.Dispose();
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "帮战  更新门派等级()  出错：" + ex2);
				Form1.WriteLine(100, "帮战  更新门派等级    出错：" + ex2);
			}
		}

		public bool 判断星装(long long_5, int int_109)
		{
			switch (int_109)
			{
			case 1:
				if (long_5 != 115301001 && long_5 != 115302001 && long_5 != 125301001 && long_5 != 125302001 && long_5 != 215301001 && long_5 != 215302001 && long_5 != 225301001 && long_5 != 225302001 && long_5 != 315301001 && long_5 != 315302001 && long_5 != 325301001 && long_5 != 325302001 && long_5 != 415301001 && long_5 != 415302001 && long_5 != 425301001 && long_5 != 425302001 && long_5 != 515301001 && long_5 != 515302001 && long_5 != 525301001 && long_5 != 525302001 && long_5 != 715301001 && long_5 != 715302001 && long_5 != 725301001 && long_5 != 725302001 && long_5 != 815301001 && long_5 != 815302001 && long_5 != 825301001)
				{
					return long_5 == 825302001;
				}
				return true;
			case 2:
				if (long_5 != 725502001 && long_5 != 725501001 && long_5 != 715502001 && long_5 != 715501001 && long_5 != 525502001 && long_5 != 525501001 && long_5 != 515502001 && long_5 != 515501001 && long_5 != 425502001 && long_5 != 425501001 && long_5 != 415502001 && long_5 != 415501001 && long_5 != 325502001 && long_5 != 325501001 && long_5 != 315502001 && long_5 != 315501001 && long_5 != 225502001 && long_5 != 225501001 && long_5 != 215502001 && long_5 != 215501001 && long_5 != 125502001 && long_5 != 125501001 && long_5 != 115502001 && long_5 != 115501001 && long_5 != 815501001 && long_5 != 815502001 && long_5 != 825501001)
				{
					return long_5 == 825502001;
				}
				return true;
			default:
				return false;
			case 5:
				if (long_5 != 115801001 && long_5 != 115802001 && long_5 != 125801001 && long_5 != 125802001 && long_5 != 215801001 && long_5 != 215802001 && long_5 != 225801001 && long_5 != 225802001 && long_5 != 315801001 && long_5 != 315802001 && long_5 != 325801001 && long_5 != 325802001 && long_5 != 415801001 && long_5 != 415802001 && long_5 != 425801001 && long_5 != 425802001 && long_5 != 515801001 && long_5 != 515802001 && long_5 != 525801001 && long_5 != 525802001 && long_5 != 715801001 && long_5 != 715802001 && long_5 != 725801001 && long_5 != 725802001 && long_5 != 815801001 && long_5 != 815802001 && long_5 != 825801001)
				{
					return long_5 == 825802001;
				}
				return true;
			case 6:
				if (long_5 != 115401001 && long_5 != 115402001 && long_5 != 125401001 && long_5 != 125402001 && long_5 != 215401001 && long_5 != 215402001 && long_5 != 225401001 && long_5 != 225402001 && long_5 != 315401001 && long_5 != 315402001 && long_5 != 325401001 && long_5 != 325402001 && long_5 != 415401001 && long_5 != 415402001 && long_5 != 425401001 && long_5 != 425402001 && long_5 != 515401001 && long_5 != 515402001 && long_5 != 525401001 && long_5 != 525402001 && long_5 != 715401001 && long_5 != 715402001 && long_5 != 725401001 && long_5 != 725402001 && long_5 != 815401001 && long_5 != 815402001 && long_5 != 825401001)
				{
					return long_5 == 825402001;
				}
				return true;
			}
		}

		public bool 判断PVP装备(int int_109, int int_110)
		{
			PVP类 value;
			if (World.PVP装备.TryGetValue(int_109, out value))
			{
				return value.物品等级 == int_110;
			}
			return false;
		}

		public bool 判断PVP装备强化(int int_109)
		{
			PVP类 value;
			return World.PVP装备.TryGetValue(int_109, out value);
		}

		public void PVP装备加成()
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
			int num11;
			num11 = 0;
			int num12;
			num12 = 0;
			int num13;
			num13 = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			num = 250;
			int num5;
			num5 = 250;
			bool flag4;
			flag4 = true;
			while (true)
			{
				bool flag;
				flag = true;
				while (true)
				{
					IL_548e:
					num = 177;
					num5 = 177;
					bool flag5;
					flag5 = true;
					while (true)
					{
						if (num4 >= 6)
						{
							num = 170;
							num5 = 170;
							bool flag2;
							flag2 = true;
							bool flag6;
							flag6 = true;
							while (true)
							{
								IL_007d:
								num = 138;
								num5 = 138;
								bool flag3;
								flag3 = true;
								bool flag7;
								flag7 = true;
								while (true)
								{
									IL_0094:
									if (num11 > 0)
									{
										num = 192;
										num5 = 192;
										goto IL_38e0;
									}
									goto IL_014f;
									IL_035d:
									switch (num9)
									{
									default:
										num = 286;
										break;
									case 1:
										num = 133;
										break;
									case 2:
										num = 289;
										break;
									case 3:
										num = 163;
										break;
									case 4:
										num = 118;
										break;
									case 5:
										num = 324;
										break;
									case 6:
										num = 4;
										break;
									case 7:
										num = 245;
										break;
									case 8:
										num = 255;
										break;
									case 9:
										num = 239;
										break;
									case 10:
										num = 337;
										break;
									case 11:
										num = 333;
										break;
									case 12:
										num = 326;
										break;
									}
									goto IL_38d6;
									IL_014f:
									num = 39;
									num5 = 39;
									goto IL_0159;
									IL_0159:
									if (num12 > 0)
									{
										num = 101;
										num5 = 101;
										goto IL_38fb;
									}
									goto IL_018b;
									IL_0283:
									switch (num8)
									{
									default:
										num = 278;
										break;
									case 1:
										num = 171;
										break;
									case 2:
									case 3:
										num = 256;
										break;
									case 5:
										num = 237;
										break;
									case 4:
									case 6:
										num = 318;
										break;
									case 7:
										num = 308;
										break;
									case 8:
										num = 23;
										break;
									case 9:
										num = 207;
										break;
									case 10:
										num = 199;
										break;
									case 11:
										num = 128;
										break;
									case 12:
										num = 232;
										break;
									}
									goto IL_38d6;
									IL_018b:
									num = 291;
									num5 = 291;
									goto IL_019b;
									IL_019b:
									if (num13 > 0)
									{
										num = 238;
										num5 = 238;
										goto IL_0174;
									}
									goto IL_024f;
									IL_0174:
									num7 = Player_Job;
									num = 164;
									num5 = 164;
									goto IL_01bc;
									IL_024f:
									num = 257;
									num5 = 257;
									goto IL_025f;
									IL_025f:
									if (num2 > 0)
									{
										num = 314;
										num5 = 314;
										goto IL_3915;
									}
									goto IL_0320;
									IL_01bc:
									switch (num7)
									{
									default:
										num = 282;
										break;
									case 1:
										num = 178;
										break;
									case 2:
									case 3:
										num = 184;
										break;
									case 5:
										num = 146;
										break;
									case 4:
									case 6:
										num = 40;
										break;
									case 7:
										num = 274;
										break;
									case 8:
										num = 3;
										break;
									case 9:
										num = 135;
										break;
									case 10:
										num = 122;
										break;
									case 11:
										num = 30;
										break;
									case 12:
										num = 224;
										break;
									}
									goto IL_38d6;
									IL_0320:
									num = 37;
									num5 = 37;
									goto IL_032a;
									IL_032a:
									if (num3 > 0)
									{
										num10 = Player_Job;
										num = 117;
										num5 = 117;
										goto IL_0407;
									}
									num = 187;
									num5 = 187;
									return;
									IL_00b8:
									switch (num6)
									{
									default:
										num = 279;
										break;
									case 1:
										num = 306;
										break;
									case 2:
									case 3:
										num = 235;
										break;
									case 5:
										num = 107;
										break;
									case 4:
									case 6:
										num = 95;
										break;
									case 7:
										num = 137;
										break;
									case 8:
										num = 285;
										break;
									case 9:
										num = 275;
										break;
									case 10:
										num = 277;
										break;
									case 11:
										num = 189;
										break;
									case 12:
										num = 103;
										break;
									}
									goto IL_38d6;
									IL_0407:
									switch (num10)
									{
									case 12:
										num = 115;
										break;
									case 11:
										num = 68;
										break;
									case 10:
										num = 93;
										break;
									case 9:
										num = 50;
										break;
									case 8:
										num = 27;
										break;
									case 7:
										num = 229;
										break;
									case 4:
									case 6:
										num = 139;
										break;
									case 5:
										num = 111;
										break;
									case 2:
									case 3:
										num = 59;
										break;
									case 1:
										num = 54;
										break;
									default:
										num = 310;
										break;
									}
									goto IL_38d6;
									IL_38d6:
									while (true)
									{
										switch (num)
										{
										case 9:
										case 10:
										case 24:
										case 43:
										case 53:
										case 55:
										case 64:
										case 73:
										case 105:
										case 110:
										case 148:
										case 168:
										case 176:
										case 187:
										case 200:
										case 214:
										case 225:
										case 253:
										case 310:
										case 319:
										case 321:
										case 329:
											return;
										case 177:
											break;
										case 170:
											goto IL_007d;
										case 138:
											goto IL_0094;
										case 78:
											goto IL_00b8;
										case 2:
										case 7:
										case 11:
										case 16:
										case 19:
										case 25:
										case 31:
										case 62:
										case 63:
										case 65:
										case 67:
										case 74:
										case 76:
										case 77:
										case 81:
										case 82:
										case 83:
										case 88:
										case 92:
										case 94:
										case 96:
										case 97:
										case 98:
										case 100:
										case 113:
										case 114:
										case 119:
										case 126:
										case 127:
										case 134:
										case 136:
										case 141:
										case 145:
										case 173:
										case 175:
										case 182:
										case 185:
										case 188:
										case 194:
										case 197:
										case 204:
										case 206:
										case 209:
										case 212:
										case 219:
										case 220:
										case 221:
										case 223:
										case 226:
										case 234:
										case 240:
										case 243:
										case 244:
										case 251:
										case 252:
										case 265:
										case 267:
										case 269:
										case 273:
										case 281:
										case 290:
										case 293:
										case 297:
										case 298:
										case 312:
										case 315:
										case 316:
										case 320:
										case 322:
										case 323:
										case 328:
										case 331:
										case 335:
											goto IL_014f;
										case 39:
											goto IL_0159;
										case 238:
											goto IL_0174;
										case 1:
										case 20:
										case 22:
										case 28:
										case 35:
										case 41:
										case 44:
										case 47:
										case 48:
										case 49:
										case 56:
										case 57:
										case 58:
										case 69:
										case 71:
										case 75:
										case 80:
										case 84:
										case 87:
										case 89:
										case 102:
										case 104:
										case 108:
										case 109:
										case 116:
										case 120:
										case 123:
										case 151:
										case 158:
										case 159:
										case 160:
										case 161:
										case 165:
										case 172:
										case 174:
										case 180:
										case 181:
										case 195:
										case 196:
										case 201:
										case 215:
										case 216:
										case 228:
										case 242:
										case 247:
										case 248:
										case 260:
										case 262:
										case 268:
										case 280:
										case 283:
										case 287:
										case 294:
										case 295:
										case 296:
										case 299:
										case 302:
										case 311:
										case 325:
										case 327:
										case 332:
											goto IL_018b;
										case 291:
											goto IL_019b;
										case 164:
											goto IL_01bc;
										case 0:
										case 6:
										case 8:
										case 12:
										case 14:
										case 17:
										case 18:
										case 26:
										case 33:
										case 36:
										case 51:
										case 52:
										case 61:
										case 66:
										case 72:
										case 85:
										case 90:
										case 91:
										case 106:
										case 112:
										case 125:
										case 140:
										case 147:
										case 149:
										case 150:
										case 153:
										case 155:
										case 162:
										case 166:
										case 167:
										case 169:
										case 190:
										case 193:
										case 205:
										case 208:
										case 210:
										case 217:
										case 218:
										case 227:
										case 231:
										case 233:
										case 241:
										case 246:
										case 249:
										case 254:
										case 258:
										case 261:
										case 263:
										case 264:
										case 266:
										case 270:
										case 271:
										case 272:
										case 288:
										case 301:
										case 303:
										case 304:
										case 309:
										case 317:
										case 334:
										case 338:
											goto IL_024f;
										case 257:
											goto IL_025f;
										case 236:
											goto IL_0283;
										case 143:
											goto IL_0320;
										case 37:
											goto IL_032a;
										case 186:
											goto IL_035d;
										case 117:
											goto IL_0407;
										case 279:
											num = 143;
											num5 = 143;
											goto IL_0320;
										case 5:
											num = 263;
											num5 = 263;
											goto IL_024f;
										case 21:
											num = 18;
											num5 = 18;
											goto IL_024f;
										case 38:
											num = 36;
											num5 = 36;
											goto IL_024f;
										case 42:
											num = 33;
											num5 = 33;
											goto IL_024f;
										case 129:
											num = 17;
											num5 = 17;
											goto IL_024f;
										case 157:
											num = 266;
											num5 = 266;
											goto IL_024f;
										case 183:
											num = 309;
											num5 = 309;
											goto IL_024f;
										case 282:
											num = 231;
											num5 = 231;
											goto IL_024f;
										case 284:
											num = 210;
											num5 = 210;
											goto IL_024f;
										case 292:
											num = 14;
											num5 = 14;
											goto IL_024f;
										case 313:
											num = 338;
											num5 = 338;
											goto IL_024f;
										case 13:
											num = 41;
											num5 = 41;
											goto IL_018b;
										case 70:
											num = 69;
											num5 = 69;
											goto IL_018b;
										case 79:
											num = 296;
											num5 = 296;
											goto IL_018b;
										case 124:
											num = 242;
											num5 = 242;
											goto IL_018b;
										case 132:
											num = 295;
											num5 = 295;
											goto IL_018b;
										case 142:
											num = 327;
											num5 = 327;
											goto IL_018b;
										case 230:
											num = 161;
											num5 = 161;
											goto IL_018b;
										case 259:
											num = 215;
											num5 = 215;
											goto IL_018b;
										case 278:
											num = 201;
											num5 = 201;
											goto IL_018b;
										case 300:
											num = 196;
											num5 = 196;
											goto IL_018b;
										case 336:
											num = 84;
											num5 = 84;
											goto IL_018b;
										case 15:
											num = 97;
											num5 = 97;
											goto IL_014f;
										case 29:
											num = 316;
											num5 = 316;
											goto IL_014f;
										case 34:
											num = 220;
											num5 = 220;
											goto IL_014f;
										case 45:
											num = 234;
											num5 = 234;
											goto IL_014f;
										case 86:
											num = 126;
											num5 = 126;
											goto IL_014f;
										case 130:
											num = 293;
											num5 = 293;
											goto IL_014f;
										case 144:
											num = 31;
											num5 = 31;
											goto IL_014f;
										case 156:
											num = 88;
											num5 = 88;
											goto IL_014f;
										case 198:
											num = 240;
											num5 = 240;
											goto IL_014f;
										case 202:
											num = 265;
											num5 = 265;
											goto IL_014f;
										case 213:
											num = 67;
											num5 = 67;
											goto IL_014f;
										case 286:
											num = 145;
											num5 = 145;
											goto IL_014f;
										case 307:
											num = 76;
											num5 = 76;
											goto IL_014f;
										default:
											num11 = 0;
											num12 = 0;
											num13 = 0;
											num2 = 0;
											num3 = 0;
											num4 = 0;
											num = 250;
											num5 = 250;
											goto IL_548e;
										case 333:
											goto IL_0df9;
										case 326:
											goto IL_0f43;
										case 324:
											goto IL_1093;
										case 318:
											goto IL_1215;
										case 308:
											goto IL_136a;
										case 289:
											goto IL_14d3;
										case 274:
											goto IL_1617;
										case 256:
											goto IL_1789;
										case 255:
											goto IL_18ca;
										case 245:
											goto IL_1a27;
										case 239:
											goto IL_1b94;
										case 237:
											goto IL_1ced;
										case 232:
											goto IL_1e6d;
										case 224:
											goto IL_1fb0;
										case 207:
											goto IL_20f9;
										case 199:
											goto IL_2243;
										case 184:
											goto IL_238a;
										case 178:
											goto IL_24d7;
										case 171:
											goto IL_2630;
										case 163:
											goto IL_278d;
										case 146:
											goto IL_28dd;
										case 135:
											goto IL_2a63;
										case 133:
											goto IL_2bb3;
										case 128:
											goto IL_2d13;
										case 122:
											goto IL_2e56;
										case 118:
											goto IL_2fa0;
										case 40:
											goto IL_30ef;
										case 30:
											goto IL_3240;
										case 23:
											goto IL_338d;
										case 4:
											goto IL_34e1;
										case 3:
											goto IL_3630;
										case 337:
											goto IL_378d;
										case 192:
											goto IL_38e0;
										case 101:
											goto IL_38fb;
										case 314:
											goto IL_3915;
										case 330:
											goto IL_394f;
										case 191:
											goto IL_3992;
										case 152:
											goto IL_39a9;
										case 211:
											goto IL_39c6;
										case 46:
											goto IL_3a00;
										case 276:
											goto IL_3a39;
										case 179:
											goto IL_3a4d;
										case 60:
											goto IL_3a87;
										case 32:
										case 121:
										case 131:
										case 154:
										case 305:
											goto IL_3ac7;
										case 203:
											goto IL_3ae4;
										case 99:
											goto IL_3afe;
										case 306:
											goto IL_3b25;
										case 27:
											goto IL_3c71;
										case 50:
											goto IL_3dbd;
										case 54:
											goto IL_3ef3;
										case 59:
											goto IL_4039;
										case 68:
											goto IL_4175;
										case 93:
											goto IL_42b1;
										case 95:
											goto IL_43ed;
										case 103:
											goto IL_4523;
										case 107:
											goto IL_465f;
										case 111:
											goto IL_47cb;
										case 115:
											goto IL_4937;
										case 137:
											goto IL_4a6d;
										case 139:
											goto IL_4bcf;
										case 189:
											goto IL_4d0b;
										case 229:
											goto IL_4e47;
										case 235:
											goto IL_4fa3;
										case 275:
											goto IL_50d9;
										case 277:
											goto IL_5215;
										case 285:
											goto IL_534b;
										case 222:
										case 250:
											goto IL_548e;
										}
										break;
										IL_378d:
										switch (num11)
										{
										default:
											num = 130;
											break;
										case 2:
											人物追加战力 += 5;
											num = 114;
											break;
										case 3:
											人物追加战力 += 10;
											num = 136;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 244;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 77;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 90;
											num = 197;
											break;
										}
										continue;
										IL_3630:
										switch (num13)
										{
										default:
											num = 21;
											break;
										case 2:
											人物追加战力 += 5;
											num = 153;
											break;
										case 3:
											人物追加战力 += 10;
											num = 227;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 193;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 150;
											num = 12;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 150;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 50;
											num = 261;
											break;
										}
										continue;
										IL_34e1:
										switch (num11)
										{
										default:
											num = 307;
											break;
										case 2:
											人物追加战力 += 5;
											num = 290;
											break;
										case 3:
											人物追加战力 += 10;
											num = 297;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 20;
											num = 16;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_攻击 += 20;
											num = 206;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.2;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 20;
											num = 119;
											break;
										}
										continue;
										IL_338d:
										switch (num12)
										{
										default:
											num = 336;
											break;
										case 2:
											人物追加战力 += 5;
											num = 87;
											break;
										case 3:
											人物追加战力 += 10;
											num = 57;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 247;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 100;
											num = 116;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 100;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_攻击 += 50;
											num = 287;
											break;
										}
										continue;
										IL_3240:
										switch (num13)
										{
										default:
											num = 284;
											break;
										case 2:
											人物追加战力 += 5;
											num = 66;
											break;
										case 3:
											人物追加战力 += 12;
											num = 205;
											break;
										case 4:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 91;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 150;
											num = 190;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 150;
											FLD_装备_追加_防御 += 90;
											num = 246;
											break;
										}
										continue;
										IL_30ef:
										switch (num13)
										{
										default:
											num = 292;
											break;
										case 2:
											人物追加战力 += 5;
											num = 217;
											break;
										case 3:
											人物追加战力 += 10;
											num = 233;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 20;
											num = 0;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_攻击 += 20;
											num = 272;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.2;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 20;
											num = 303;
											break;
										}
										continue;
										IL_2fa0:
										switch (num11)
										{
										default:
											num = 29;
											break;
										case 2:
											人物追加战力 += 5;
											num = 94;
											break;
										case 3:
											人物追加战力 += 10;
											num = 134;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 20;
											num = 315;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_攻击 += 20;
											num = 328;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.2;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 20;
											num = 141;
											break;
										}
										continue;
										IL_2e56:
										switch (num13)
										{
										default:
											num = 183;
											break;
										case 2:
											人物追加战力 += 5;
											num = 106;
											break;
										case 3:
											人物追加战力 += 12;
											num = 51;
											break;
										case 4:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 304;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 150;
											num = 270;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 150;
											FLD_装备_追加_防御 += 90;
											num = 112;
											break;
										}
										continue;
										IL_2d13:
										switch (num12)
										{
										default:
											num = 79;
											break;
										case 2:
											人物追加战力 += 5;
											num = 325;
											break;
										case 3:
											人物追加战力 += 7;
											num = 20;
											break;
										case 4:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 160;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 100;
											num = 22;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 100;
											FLD_装备_追加_防御 += 80;
											num = 151;
											break;
										}
										continue;
										IL_2bb3:
										switch (num11)
										{
										default:
											num = 34;
											break;
										case 2:
											人物追加战力 += 5;
											num = 251;
											break;
										case 3:
											人物追加战力 += 10;
											num = 226;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 209;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 298;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 50;
											num = 194;
											break;
										}
										continue;
										IL_2a63:
										switch (num13)
										{
										default:
											num = 313;
											break;
										case 2:
											人物追加战力 += 5;
											num = 208;
											break;
										case 3:
											人物追加战力 += 10;
											num = 85;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 155;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 150;
											num = 317;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 150;
											FLD_装备_追加_防御 += 90;
											num = 166;
											break;
										}
										continue;
										IL_28dd:
										switch (num13)
										{
										default:
											num = 129;
											break;
										case 2:
											人物追加战力 += 5;
											num = 258;
											break;
										case 3:
											人物追加战力 += 10;
											num = 264;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 26;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_MP += 1000;
											num = 241;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 50;
											FLD_装备_追加_MP += 1000;
											num = 147;
											break;
										}
										continue;
										IL_278d:
										switch (num11)
										{
										default:
											num = 202;
											break;
										case 2:
											人物追加战力 += 5;
											num = 185;
											break;
										case 3:
											人物追加战力 += 10;
											num = 212;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 252;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 100;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 90;
											num = 281;
											break;
										}
										continue;
										IL_2630:
										switch (num12)
										{
										default:
											num = 70;
											break;
										case 2:
											人物追加战力 += 5;
											num = 283;
											break;
										case 3:
											人物追加战力 += 10;
											num = 181;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 262;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 400;
											num = 268;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_攻击 += 50;
											num = 108;
											break;
										}
										continue;
										IL_24d7:
										switch (num13)
										{
										default:
											num = 157;
											break;
										case 2:
											人物追加战力 += 5;
											num = 167;
											break;
										case 3:
											人物追加战力 += 10;
											num = 90;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 254;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 125;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 50;
											num = 6;
											break;
										}
										continue;
										IL_238a:
										switch (num13)
										{
										default:
											num = 38;
											break;
										case 2:
											人物追加战力 += 5;
											num = 150;
											break;
										case 3:
											人物追加战力 += 10;
											num = 149;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 271;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 249;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 90;
											num = 72;
											break;
										}
										continue;
										IL_2243:
										switch (num12)
										{
										default:
											num = 132;
											break;
										case 2:
											人物追加战力 += 5;
											num = 228;
											break;
										case 3:
											人物追加战力 += 12;
											num = 120;
											break;
										case 4:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 332;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 100;
											num = 58;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 100;
											FLD_装备_追加_防御 += 80;
											num = 172;
											break;
										}
										continue;
										IL_20f9:
										switch (num12)
										{
										default:
											num = 259;
											break;
										case 2:
											人物追加战力 += 5;
											num = 195;
											break;
										case 3:
											人物追加战力 += 10;
											num = 311;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 216;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 100;
											num = 260;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 100;
											FLD_装备_追加_防御 += 80;
											num = 89;
											break;
										}
										continue;
										IL_1fb0:
										switch (num13)
										{
										default:
											num = 42;
											break;
										case 2:
											人物追加战力 += 5;
											num = 8;
											break;
										case 3:
											人物追加战力 += 12;
											num = 61;
											break;
										case 4:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 140;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 150;
											num = 288;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 150;
											FLD_装备_追加_防御 += 90;
											num = 162;
											break;
										}
										continue;
										IL_1e6d:
										switch (num12)
										{
										default:
											num = 230;
											break;
										case 2:
											人物追加战力 += 5;
											num = 123;
											break;
										case 3:
											人物追加战力 += 7;
											num = 35;
											break;
										case 4:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 47;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 100;
											num = 248;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 100;
											FLD_装备_追加_防御 += 80;
											num = 299;
											break;
										}
										continue;
										IL_1ced:
										switch (num12)
										{
										default:
											num = 142;
											break;
										case 2:
											人物追加战力 += 5;
											num = 28;
											break;
										case 3:
											人物追加战力 += 10;
											num = 158;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 104;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 300;
											FLD_装备_追加_MP += 1000;
											num = 174;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 300;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_攻击 += 50;
											FLD_装备_追加_MP += 1000;
											num = 44;
											break;
										}
										continue;
										IL_1b94:
										switch (num11)
										{
										default:
											num = 86;
											break;
										case 2:
											人物追加战力 += 5;
											num = 204;
											break;
										case 3:
											人物追加战力 += 12;
											num = 96;
											break;
										case 4:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 243;
											break;
										case 5:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 2;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 50;
											num = 173;
											break;
										}
										continue;
										IL_1a27:
										switch (num11)
										{
										default:
											num = 213;
											break;
										case 2:
											人物追加战力 += 5;
											num = 62;
											break;
										case 3:
											人物追加战力 += 10;
											num = 92;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 11;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_MP += 1000;
											num = 82;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_防御 += 90;
											FLD_装备_追加_MP += 1000;
											num = 267;
											break;
										}
										continue;
										IL_18ca:
										switch (num11)
										{
										default:
											num = 198;
											break;
										case 2:
											人物追加战力 += 5;
											num = 273;
											break;
										case 3:
											人物追加战力 += 12;
											num = 269;
											break;
										case 4:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 320;
											break;
										case 5:
											人物追加战力 += 12;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 74;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 50;
											num = 127;
											break;
										}
										continue;
										IL_1789:
										switch (num12)
										{
										default:
											num = 124;
											break;
										case 2:
											人物追加战力 += 5;
											num = 71;
											break;
										case 3:
											人物追加战力 += 10;
											num = 48;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 56;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 400;
											num = 80;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_防御 += 80;
											num = 109;
											break;
										}
										continue;
										IL_1617:
										switch (num13)
										{
										default:
											num = 5;
											break;
										case 2:
											人物追加战力 += 5;
											num = 52;
											break;
										case 3:
											人物追加战力 += 10;
											num = 301;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 334;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_MP += 1000;
											num = 169;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_防御 += 90;
											FLD_装备_追加_MP += 1000;
											num = 218;
											break;
										}
										continue;
										IL_14d3:
										switch (num11)
										{
										default:
											num = 15;
											break;
										case 2:
											人物追加战力 += 5;
											num = 83;
											break;
										case 3:
											人物追加战力 += 10;
											num = 25;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 63;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 312;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 90;
											num = 98;
											break;
										}
										continue;
										IL_136a:
										switch (num12)
										{
										default:
											num = 13;
											break;
										case 2:
											人物追加战力 += 5;
											num = 102;
											break;
										case 3:
											人物追加战力 += 10;
											num = 75;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											num = 49;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 300;
											FLD_装备_追加_MP += 1000;
											num = 1;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 300;
											FLD_装备_追加_防御 += 80;
											FLD_装备_追加_MP += 1000;
											num = 294;
											break;
										}
										continue;
										IL_1215:
										switch (num12)
										{
										default:
											num = 300;
											break;
										case 2:
											人物追加战力 += 5;
											num = 159;
											break;
										case 3:
											人物追加战力 += 10;
											num = 280;
											break;
										case 4:
											人物追加战力 += 10;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_攻击 += 20;
											num = 302;
											break;
										case 5:
											人物追加战力 += 10;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_攻击 += 20;
											num = 165;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.2;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_防御 += 30;
											FLD_装备_追加_攻击 += 20;
											num = 180;
											break;
										}
										continue;
										IL_1093:
										switch (num11)
										{
										default:
											num = 45;
											break;
										case 2:
											人物追加战力 += 5;
											num = 322;
											break;
										case 3:
											人物追加战力 += 10;
											num = 219;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 175;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_MP += 1000;
											num = 188;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 400;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_攻击 += 50;
											FLD_装备_追加_MP += 1000;
											num = 7;
											break;
										}
										continue;
										IL_0f43:
										switch (num11)
										{
										default:
											num = 144;
											break;
										case 2:
											人物追加战力 += 5;
											num = 323;
											break;
										case 3:
											人物追加战力 += 10;
											num = 221;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 335;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 182;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 90;
											num = 65;
											break;
										}
										continue;
										IL_0df9:
										switch (num11)
										{
										default:
											num = 156;
											break;
										case 2:
											人物追加战力 += 5;
											num = 331;
											break;
										case 3:
											人物追加战力 += 10;
											num = 81;
											break;
										case 4:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											num = 19;
											break;
										case 5:
											人物追加战力 += 15;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_防御 += 40;
											FLD_装备_追加_HP += 500;
											num = 223;
											break;
										case 6:
											人物追加战力 += 25;
											FLD_装备_武功攻击力增加百分比 += 0.1;
											FLD_装备_追加_HP += 500;
											FLD_装备_追加_防御 += 90;
											num = 113;
											break;
										}
									}
									break;
									IL_3915:
									num6 = Player_Job;
									num = 78;
									num5 = 78;
									goto IL_00b8;
									IL_38fb:
									num8 = Player_Job;
									num = 236;
									num5 = 236;
									goto IL_0283;
									IL_38e0:
									num9 = Player_Job;
									num = 186;
									num5 = 186;
									goto IL_035d;
								}
								break;
							}
							continue;
						}
						num = 211;
						num5 = 211;
						goto IL_39c6;
						IL_394f:
						if (判断PVP装备((int)Item_Wear[num4].Get物品ID, 130))
						{
							num = 191;
							num5 = 191;
							goto IL_3992;
						}
						num = 179;
						num5 = 179;
						goto IL_3a4d;
						IL_3992:
						num13++;
						num = 32;
						num5 = 32;
						goto IL_3ac7;
						IL_39a9:
						num3++;
						num = 131;
						num5 = 131;
						goto IL_3ac7;
						IL_39c6:
						if (判断PVP装备((int)Item_Wear[num4].Get物品ID, 110))
						{
							num = 276;
							num5 = 276;
							goto IL_3a39;
						}
						num = 60;
						num5 = 60;
						goto IL_3a87;
						IL_3a00:
						if (判断PVP装备((int)Item_Wear[num4].Get物品ID, 150))
						{
							num = 152;
							num5 = 152;
							goto IL_39a9;
						}
						goto IL_3ac7;
						IL_3a39:
						num11++;
						num = 121;
						num5 = 121;
						goto IL_3ac7;
						IL_3a4d:
						if (判断PVP装备((int)Item_Wear[num4].Get物品ID, 140))
						{
							num = 99;
							num5 = 99;
							goto IL_3afe;
						}
						num = 46;
						num5 = 46;
						goto IL_3a00;
						IL_3a87:
						if (判断PVP装备((int)Item_Wear[num4].Get物品ID, 120))
						{
							num = 203;
							num5 = 203;
							goto IL_3ae4;
						}
						num = 330;
						num5 = 330;
						goto IL_394f;
						IL_3ac7:
						num4++;
						num = 222;
						num5 = 222;
						break;
						IL_3ae4:
						num12++;
						num = 305;
						num5 = 305;
						goto IL_3ac7;
						IL_3afe:
						num2++;
						num = 154;
						num5 = 154;
						goto IL_3ac7;
					}
					break;
					IL_3b25:
					switch (num2)
					{
					default:
						num = 168;
						num5 = 168;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 10;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 600;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 600;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_攻击 += 50;
						break;
					}
					return;
					IL_534b:
					switch (num2)
					{
					default:
						num = 43;
						num5 = 43;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 10;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_攻击 += 50;
						break;
					}
					return;
					IL_5215:
					switch (num2)
					{
					default:
						num = 64;
						num5 = 64;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_50d9:
					switch (num2)
					{
					default:
						num = 148;
						num5 = 148;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_4fa3:
					switch (num2)
					{
					default:
						num = 55;
						num5 = 55;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 10;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 600;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 600;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_4e47:
					switch (num3)
					{
					default:
						num = 53;
						num5 = 53;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 10;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 500;
						FLD_装备_追加_MP += 1000;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 500;
						FLD_装备_追加_防御 += 100;
						FLD_装备_追加_MP += 1000;
						break;
					}
					return;
					IL_4d0b:
					switch (num2)
					{
					default:
						num = 200;
						num5 = 200;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_4bcf:
					switch (num3)
					{
					default:
						num = 214;
						num5 = 214;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.2;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.2;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 600;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.4;
						FLD_装备_追加_HP += 600;
						FLD_装备_追加_防御 += 50;
						break;
					}
					return;
					IL_4a6d:
					switch (num2)
					{
					default:
						num = 225;
						num5 = 225;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 10;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 500;
						FLD_装备_追加_MP += 1000;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 500;
						FLD_装备_追加_防御 += 100;
						FLD_装备_追加_MP += 1000;
						break;
					}
					return;
					IL_4937:
					switch (num3)
					{
					default:
						num = 73;
						num5 = 73;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_47cb:
					switch (num3)
					{
					default:
						num = 10;
						num5 = 10;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						FLD_装备_追加_HP += 500;
						FLD_装备_追加_MP += 1000;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 500;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_攻击 += 50;
						FLD_装备_追加_MP += 1000;
						break;
					}
					return;
					IL_465f:
					switch (num2)
					{
					default:
						num = 105;
						num5 = 105;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						FLD_装备_追加_HP += 500;
						FLD_装备_追加_MP += 1000;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 500;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_攻击 += 50;
						FLD_装备_追加_MP += 1000;
						break;
					}
					return;
					IL_4523:
					switch (num2)
					{
					default:
						num = 319;
						num5 = 319;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_43ed:
					switch (num2)
					{
					default:
						num = 110;
						num5 = 110;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.2;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.2;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 600;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.4;
						FLD_装备_追加_HP += 600;
						FLD_装备_追加_防御 += 50;
						break;
					}
					return;
					IL_42b1:
					switch (num3)
					{
					default:
						num = 176;
						num5 = 176;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_4175:
					switch (num3)
					{
					default:
						num = 253;
						num5 = 253;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						break;
					case 5:
						人物追加战力 += 12;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 40;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_4039:
					switch (num3)
					{
					default:
						num = 329;
						num5 = 329;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 10;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 600;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 600;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_3ef3:
					switch (num3)
					{
					default:
						num = 24;
						num5 = 24;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 10;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 600;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 600;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_攻击 += 50;
						break;
					}
					return;
					IL_3dbd:
					switch (num3)
					{
					default:
						num = 9;
						num5 = 9;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 12;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 100;
						break;
					}
					return;
					IL_3c71:
					switch (num3)
					{
					default:
						num = 321;
						num5 = 321;
						break;
					case 2:
						人物追加战力 += 5;
						break;
					case 3:
						人物追加战力 += 10;
						break;
					case 4:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						break;
					case 5:
						人物追加战力 += 10;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_HP += 200;
						break;
					case 6:
						人物追加战力 += 25;
						FLD_装备_武功攻击力增加百分比 += 0.1;
						FLD_装备_追加_HP += 200;
						FLD_装备_追加_防御 += 50;
						FLD_装备_追加_攻击 += 50;
						break;
					}
					return;
				}
			}
		}

		public int 计算四神相克(int int_109, int int_110)
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_031b:
				int result;
				result = 0;
				int num;
				num = 30;
				int num2;
				num2 = 30;
				bool flag2;
				flag2 = true;
				while (true)
				{
					switch (int_109)
					{
					case 4:
						num = 41;
						break;
					case 3:
						num = 19;
						break;
					case 2:
						num = 12;
						break;
					case 1:
						num = 33;
						break;
					case 0:
						num = 6;
						break;
					default:
						num = 38;
						break;
					}
					while (true)
					{
						switch (num)
						{
						case 30:
							break;
						case 5:
							num = 0;
							num2 = 0;
							goto case 0;
						case 9:
							num = 11;
							num2 = 11;
							goto case 0;
						case 20:
							num = 16;
							num2 = 16;
							goto case 0;
						case 25:
							num = 39;
							num2 = 39;
							goto case 0;
						case 31:
							num = 3;
							num2 = 3;
							goto case 0;
						case 38:
							num = 13;
							num2 = 13;
							goto case 0;
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 7:
						case 8:
						case 10:
						case 11:
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
						case 18:
						case 21:
						case 22:
						case 23:
						case 24:
						case 26:
						case 27:
						case 28:
						case 29:
						case 32:
						case 34:
						case 35:
						case 36:
						case 37:
						case 39:
						case 40:
						case 42:
							return result;
						case 33:
							goto IL_016f;
						case 19:
							goto IL_01c3;
						case 12:
							goto IL_0216;
						case 6:
							goto IL_0268;
						case 41:
							goto IL_02bb;
						default:
							goto IL_031b;
						}
						break;
						IL_02bb:
						switch (int_110)
						{
						default:
							num = 5;
							break;
						case 0:
							result = 5;
							num = 28;
							break;
						case 1:
							result = 15;
							num = 2;
							break;
						case 2:
							result = 5;
							num = 29;
							break;
						case 3:
							result = -15;
							num = 4;
							break;
						case 4:
							result = 0;
							num = 21;
							break;
						}
						continue;
						IL_0268:
						switch (int_110)
						{
						default:
							num = 20;
							break;
						case 0:
							result = 0;
							num = 18;
							break;
						case 1:
							result = -5;
							num = 14;
							break;
						case 2:
							result = -5;
							num = 32;
							break;
						case 3:
							result = -5;
							num = 36;
							break;
						case 4:
							result = -5;
							num = 17;
							break;
						}
						continue;
						IL_0216:
						switch (int_110)
						{
						default:
							num = 25;
							break;
						case 0:
							result = 5;
							num = 23;
							break;
						case 1:
							result = -15;
							num = 37;
							break;
						case 2:
							result = 0;
							num = 1;
							break;
						case 3:
							result = 15;
							num = 7;
							break;
						case 4:
							result = 5;
							num = 40;
							break;
						}
						continue;
						IL_01c3:
						switch (int_110)
						{
						default:
							num = 9;
							break;
						case 0:
							result = 5;
							num = 42;
							break;
						case 1:
							result = 5;
							num = 34;
							break;
						case 2:
							result = -15;
							num = 35;
							break;
						case 3:
							result = 0;
							num = 10;
							break;
						case 4:
							result = 15;
							num = 8;
							break;
						}
						continue;
						IL_016f:
						switch (int_110)
						{
						default:
							num = 31;
							break;
						case 0:
							result = 5;
							num = 22;
							break;
						case 1:
							result = 0;
							num = 24;
							break;
						case 2:
							result = 15;
							num = 15;
							break;
						case 3:
							result = 5;
							num = 27;
							break;
						case 4:
							result = -15;
							num = 26;
							break;
						}
					}
				}
			}
		}

		public void 计算人物装备数据()
		{
			int num;
			num = 0;
			Lock @lock;
			@lock = new Lock(thisLock, "计算人物装备数据");
			try
			{
				ItmeClass value;
				value = null;
				int num12;
				num12 = 0;
				long num23;
				num23 = 0L;
				double num26;
				num26 = 0.0;
				int num27;
				num27 = 0;
				int num28;
				num28 = 0;
				Dictionary<int, Itimesx> dictionary;
				dictionary = null;
				double num29;
				num29 = 0.0;
				int num30;
				num30 = 0;
				int num31;
				num31 = 0;
				double num2;
				num2 = 0.0;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				int num6;
				num6 = 0;
				double num7;
				num7 = 0.0;
				int num8;
				num8 = 0;
				int num9;
				num9 = 0;
				int num10;
				num10 = 0;
				int num11;
				num11 = 0;
				int num13;
				num13 = 0;
				SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator enumerator;
				enumerator = default(SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator);
				int num14;
				num14 = 0;
				int num15;
				num15 = 0;
				int num16;
				num16 = 0;
				升天气功类 升天气功类;
				升天气功类 = null;
				bool flag;
				flag = true;
				bool flag4;
				flag4 = true;
				while (true)
				{
					IL_0090:
					int num17;
					num17 = 0;
					int num18;
					num18 = 0;
					int num19;
					num19 = 0;
					装备追加对怪防御 = 0;
					装备追加对怪攻击 = 0;
					武器攻击力 = 0;
					武器武功攻击力百分比 = 0.0;
					衣服防御力 = 0;
					衣服武功防御力百分比 = 0.0;
					FLD_装备_追加_降低百分比攻击 = 0.0;
					FLD_装备_追加_降低百分比防御 = 0.0;
					FLD_装备_追加_命中百分比 = 0.0;
					FLD_装备_追加_初始化愤怒概率百分比 = 0.0;
					FLD_装备_追加_中毒概率百分比 = 0.0;
					FLD_装备_降低_伤害值 = 0.0;
					FLD_装备_追加_回避百分比 = 0.0;
					FLD_装备_追加_愤怒 = 0;
					FLD_装备_追加_伤害值 = 0;
					FLD_装备_追加_升天三火龙之火 = 0.0;
					FLD_装备_追加_升天一护身罡气 = 0.0;
					FLD_装备_追加_升天一护身气甲 = 0.0;
					FLD_装备_追加_升天三怒意之火 = 0.0;
					FLD_装备_追加_升天二万物回春 = 0.0;
					FLD_装备_追加_升天二千钧压驼 = 0.0;
					FLD_装备_追加_升天二穷途末路 = 0.0;
					FLD_装备_追加_升天二三潭映月 = 0.0;
					FLD_装备_追加_升天二顺水推舟 = 0.0;
					FLD_装备_追加_升天二天地同寿 = 0.0;
					FLD_装备_追加_升天二天魔护体 = 0.0;
					FLD_装备_追加_升天二以退为进 = 0.0;
					FLD_装备_追加_升天三火凤临朝 = 0.0;
					FLD_装备_追加_升天三明镜止水 = 0.0;
					FLD_装备_追加_升天三无情打击 = 0.0;
					FLD_装备_追加_升天三内息行心 = 0.0;
					FLD_装备_追加_升天三天外三矢 = 0.0;
					FLD_装备_追加_升天三以柔克刚 = 0.0;
					FLD_装备_追加_升天三子夜秋歌 = 0.0;
					FLD_装备_追加_升天四哀鸿遍野 = 0.0;
					FLD_装备_追加_升天四毒蛇出洞 = 0.0;
					FLD_装备_追加_升天四红月狂风 = 0.0;
					FLD_装备_追加_升天四烈日炎炎 = 0.0;
					FLD_装备_追加_升天四满月狂风 = 0.0;
					FLD_装备_追加_升天四望梅添花 = 0.0;
					FLD_装备_追加_升天四悬丝诊脉 = 0.0;
					FLD_装备_追加_升天四长虹贯天 = 0.0;
					FLD_装备_追加_升天一百变神行 = 0.0;
					FLD_装备_追加_升天一遁出逆境 = 0.0;
					FLD_装备_追加_升天一飞花点翠 = 0.0;
					FLD_装备_追加_升天一行风弄舞 = 0.0;
					FLD_装备_追加_升天一金钟罡气 = 0.0;
					FLD_装备_追加_升天一绝影射魂 = 0.0;
					FLD_装备_追加_升天一狂风天意 = 0.0;
					FLD_装备_追加_升天一力劈华山 = 0.0;
					FLD_装备_追加_升天一破甲刺魂 = 0.0;
					FLD_装备_追加_升天一夜魔缠身 = 0.0;
					FLD_装备_追加_升天一运气行心 = 0.0;
					FLD_装备_追加_升天一运气疗伤 = 0.0;
					FLD_装备_追加_升天一长虹贯日 = 0.0;
					FLD_装备_追加_升天一正本培源 = 0.0;
					FLD_装备_追加_升天一夺命连环 = 0.0;
					FLD_装备_追加_升天一电光石火 = 0.0;
					FLD_装备_追加_升天一精益求精 = 0.0;
					FLD_装备_追加_合成成功率百分比 = 0.0;
					FLD_装备_追加_获得游戏币百分比 = 0.0;
					FLD_装备_武功攻击力增加百分比 = 0.0;
					FLD_装备_武功防御力增加百分比 = 0.0;
					FLD_装备_追加_障力 = 0;
					FLD_装备_武功防御力 = 0.0;
					FLD_装备_追加_攻击 = 0;
					FLD_装备_追加_防御 = 0;
					FLD_装备_追加_防御New = 0;
					FLD_装备_追加_命中 = 0;
					FLD_装备_追加_回避 = 0;
					FLD_装备_追加_气功 = 0;
					FLD_装备_追加_经验百分比 = 0.0;
					FLD_装备_追加_死亡损失经验减少 = 0.0;
					FLD_装备_追加_气功_0 = 0.0;
					FLD_装备_追加_气功_1 = 0.0;
					FLD_装备_追加_气功_2 = 0.0;
					FLD_装备_追加_气功_3 = 0.0;
					FLD_装备_追加_气功_4 = 0.0;
					FLD_装备_追加_气功_5 = 0.0;
					FLD_装备_追加_气功_6 = 0.0;
					FLD_装备_追加_气功_7 = 0.0;
					FLD_装备_追加_气功_8 = 0.0;
					FLD_装备_追加_气功_9 = 0.0;
					FLD_装备_追加_气功_10 = 0.0;
					FLD_装备_追加_气功_11 = 0.0;
					中级附魂_复仇 = 0;
					中级附魂_吸魂 = 0;
					中级附魂_奇缘 = 0;
					中级附魂_愤怒 = 0;
					中级附魂_移星 = 0;
					中级附魂_护体 = 0;
					中级附魂_混元 = 0;
					FLD_装备_追加_心 = 0;
					FLD_装备_追加_体 = 0;
					FLD_装备_追加_力 = 0;
					FLD_装备_追加_身 = 0;
					FLD_装备_追加_觉醒 = 0;
					FLD_装备_追加_HP = 0;
					FLD_装备_追加_障力恢复量 = 0;
					FLD_装备_追加_MP = 0;
					锁定人物几率 = 0;
					人物追加战力 = 0;
					FLD_装备_追加_武功回避 = 0;
					FLD_装备_追加_武功命中 = 0;
					FLD_装备_增加对方异常 = 0;
					FLD_装备_增加异常 = 0;
					减免对方伤害 = 0;
					num = 1084;
					int num20;
					num20 = 1084;
					bool flag2;
					flag2 = true;
					bool flag5;
					flag5 = true;
					while (true)
					{
						IL_063a:
						if (Item_Wear[15].Get物品ID != 1000001184)
						{
							num = 866;
							num20 = 866;
							goto IL_c5ea;
						}
						num = 353;
						num20 = 353;
						goto IL_06ec;
						IL_c56a:
						FLD_灵宠_追加_经验百分比 = 1.0;
						num = 358;
						num20 = 358;
						goto IL_c3ed;
						IL_0728:
						if (Player_Job_leve != 6)
						{
							num = 121;
							num20 = 121;
							goto IL_07a6;
						}
						goto IL_0747;
						IL_06ec:
						num = 1016;
						num20 = 1016;
						goto IL_06fc;
						IL_06fc:
						if (Player_Job_leve < 6)
						{
							num = 1036;
							num20 = 1036;
							goto IL_c5b0;
						}
						num = 103;
						num20 = 103;
						goto IL_077e;
						IL_067c:
						FLD_灵宠_追加_经验百分比 = 3.0;
						FLD_灵宠_追加_历练百分比 += 3.0;
						num = 695;
						num20 = 695;
						goto IL_c3ed;
						IL_07a6:
						num = 69;
						num20 = 69;
						goto IL_c43e;
						IL_077e:
						if (Player_Job_leve != 6)
						{
							num = 623;
							num20 = 623;
							goto IL_c3fe;
						}
						goto IL_07b3;
						IL_c43e:
						if (Player_Job_leve == 7)
						{
							goto IL_0747;
						}
						num = 759;
						num20 = 759;
						goto IL_c4f2;
						IL_07b3:
						FLD_灵宠_追加_经验百分比 = 2.0;
						num = 802;
						num20 = 802;
						goto IL_c3ed;
						IL_c3ed:
						while (true)
						{
							//IL_c3ed:
							num = 644;
							num20 = 644;
							bool flag6;
							flag6 = true;
							while (true)
							{
								IL_07f0:
								if (Item_Wear[15].Get物品ID != 1000001184)
								{
									num = 60;
									num20 = 60;
									goto IL_c26f;
								}
								num = 825;
								num20 = 825;
								goto IL_0869;
								IL_082c:
								num = 126;
								num20 = 126;
								goto IL_0836;
								IL_0836:
								if (Player_Job_leve == 9)
								{
									num = 214;
									num20 = 214;
									goto IL_c377;
								}
								num = 1034;
								num20 = 1034;
								goto IL_089f;
								IL_0869:
								num = 1089;
								num20 = 1089;
								goto IL_0879;
								IL_0879:
								if (Player_Job_leve == 9)
								{
									num = 829;
									num20 = 829;
									goto IL_c24d;
								}
								goto IL_c23c;
								IL_089f:
								if (Player_Job_leve == 10)
								{
									num = 279;
									num20 = 279;
									goto IL_c3a8;
								}
								goto IL_c23c;
								IL_c23c:
								while (true)
								{
									//IL_c23c:
									num12 = 0;
									num = 88;
									num20 = 88;
									bool flag7;
									flag7 = true;
									while (true)
									{
										IL_08de:
										num = 534;
										num20 = 534;
										bool flag3;
										flag3 = true;
										bool flag8;
										flag8 = true;
										while (true)
										{
											IL_08f5:
											if (num12 <= 15)
											{
												num = 828;
												num20 = 828;
												goto IL_6ee5;
											}
											num = 798;
											num20 = 798;
											goto IL_0992;
											IL_09c3:
											if (Item_Wear[num12].FLD_强化数量 <= 9)
											{
												num = 142;
												num20 = 142;
												goto IL_6e11;
											}
											num = 600;
											num20 = 600;
											goto IL_719c;
											IL_aa18:
											num = 11;
											num20 = 11;
											goto IL_aa64;
											IL_0992:
											num = 950;
											num20 = 950;
											goto IL_09a2;
											IL_09a2:
											if (num17 == 3)
											{
												num = 472;
												num20 = 472;
												goto IL_6d93;
											}
											goto IL_0a03;
											IL_6e11:
											if (Item_Wear[num12].FLD_强化数量 > 5)
											{
												num = 957;
												num20 = 957;
												goto IL_6fea;
											}
											goto IL_7336;
											IL_0a03:
											num = 42;
											num20 = 42;
											goto IL_0a0d;
											IL_0a0d:
											if (num18 < 2)
											{
												goto IL_6ddd;
											}
											num = 516;
											num20 = 516;
											goto IL_0a62;
											IL_a578:
											if (value.FLD_RESIDE2 == 1)
											{
												num = 741;
												num20 = 741;
												goto IL_8145;
											}
											goto IL_9683;
											IL_0a62:
											num11 = Player_Job;
											num = 793;
											num20 = 793;
											goto IL_0a7a;
											IL_0a7a:
											switch (num11)
											{
											default:
												num = 916;
												break;
											case 1:
												num = 124;
												break;
											case 2:
												num = 847;
												break;
											case 3:
												num = 999;
												break;
											case 4:
												num = 1003;
												break;
											case 5:
												num = 222;
												break;
											case 6:
												num = 975;
												break;
											case 7:
												num = 197;
												break;
											case 8:
												num = 757;
												break;
											case 9:
												num = 138;
												break;
											}
											goto IL_6d86;
											IL_6d86:
											while (true)
											{
												switch (num)
												{
												case 92:
													break;
												default:
													goto IL_0090;
												case 1084:
													goto IL_063a;
												case 374:
													goto IL_067c;
												case 862:
													goto IL_06b6;
												case 353:
													goto IL_06ec;
												case 1016:
													goto IL_06fc;
												case 550:
													goto IL_0728;
												case 103:
													goto IL_077e;
												case 121:
													goto IL_07a6;
												case 644:
													goto IL_07f0;
												case 839:
													goto IL_082c;
												case 126:
													goto IL_0836;
												case 825:
													goto IL_0869;
												case 1089:
													goto IL_0879;
												case 1034:
													goto IL_089f;
												case 88:
												case 1038:
													goto IL_08de;
												case 534:
													goto IL_08f5;
												case 661:
													goto IL_0926;
												case 378:
													goto IL_096d;
												case 798:
													goto IL_0992;
												case 950:
													goto IL_09a2;
												case 1075:
													goto IL_09c3;
												case 837:
													goto IL_0a03;
												case 42:
													goto IL_0a0d;
												case 964:
													goto IL_0a2e;
												case 516:
													goto IL_0a62;
												case 793:
													goto IL_0a7a;
												case 5:
												case 223:
												case 348:
												case 363:
												case 632:
												case 642:
												case 659:
												case 841:
												case 1026:
												case 1094:
													FLD_装备_追加_伤害值 += (int)num26;
													num = 298;
													num20 = 298;
													goto IL_9b4d;
												case 1091:
													num = 621;
													num20 = 621;
													goto IL_6ddd;
												case 321:
												case 326:
												case 522:
												case 561:
												case 660:
												case 800:
												case 812:
												case 902:
												case 930:
												case 1006:
													FLD_装备_追加_HP += (int)num29;
													num = 762;
													num20 = 762;
													goto IL_9b4d;
												case 993:
													num2 = 1.0;
													num = 559;
													num20 = 559;
													goto case 171;
												case 171:
												case 361:
												case 470:
												case 474:
												case 523:
												case 559:
												case 779:
												case 871:
												case 891:
												case 939:
													FLD_装备_武功攻击力增加百分比 += num2 * World.武功攻击力百分比;
													num = 853;
													num20 = 853;
													goto IL_9b4d;
												case 981:
													if (num3 >= 3)
													{
														goto IL_9b4d;
													}
													num = 112;
													num20 = 112;
													goto case 112;
												case 112:
													num7 = 2.0;
													num = 852;
													num20 = 852;
													goto case 179;
												case 179:
												case 265:
												case 288:
												case 457:
												case 749:
												case 787:
												case 818:
												case 852:
												case 918:
												case 952:
													FLD_装备_追加_攻击 += (int)num7;
													num = 396;
													num20 = 396;
													goto IL_9b4d;
												case 931:
													num = 642;
													num20 = 642;
													goto case 5;
												case 919:
													num26 = 2.0;
													num = 659;
													num20 = 659;
													goto case 5;
												case 916:
													num = 394;
													num20 = 394;
													goto IL_6ddd;
												case 778:
													num = 560;
													num20 = 560;
													goto IL_6ddd;
												case 751:
													num = 920;
													num20 = 920;
													goto IL_6ddd;
												case 670:
													if (num3 >= 2)
													{
														goto IL_9b4d;
													}
													num = 292;
													num20 = 292;
													goto case 292;
												case 292:
													num29 = 1.0;
													num = 930;
													num20 = 930;
													goto case 321;
												case 650:
													num7 = 1.0;
													num = 179;
													num20 = 179;
													goto case 179;
												case 619:
													num = 952;
													num20 = 952;
													goto case 179;
												case 599:
													if (num3 >= 3)
													{
														goto IL_9b4d;
													}
													num = 919;
													num20 = 919;
													goto case 919;
												case 541:
													num = 939;
													num20 = 939;
													goto case 171;
												case 525:
													num26 = 1.0;
													num = 632;
													num20 = 632;
													goto case 5;
												case 482:
													num = 258;
													num20 = 258;
													goto IL_6ddd;
												case 387:
													if (num3 >= 2)
													{
														goto IL_9b4d;
													}
													num = 993;
													num20 = 993;
													goto case 993;
												case 373:
													num2 = 2.0;
													num = 474;
													num20 = 474;
													goto case 171;
												case 349:
													if (num3 >= 3)
													{
														goto IL_9b4d;
													}
													num = 182;
													num20 = 182;
													goto case 182;
												case 182:
													num29 = 2.0;
													num = 812;
													num20 = 812;
													goto case 321;
												case 314:
													if (num3 >= 3)
													{
														goto IL_9b4d;
													}
													num = 373;
													num20 = 373;
													goto case 373;
												case 307:
													num = 345;
													num20 = 345;
													goto IL_8633;
												case 277:
													num = 522;
													num20 = 522;
													goto case 321;
												case 262:
													num = 170;
													num20 = 170;
													goto IL_6ddd;
												case 233:
													num = 733;
													num20 = 733;
													goto IL_6ddd;
												case 220:
													num = 253;
													num20 = 253;
													goto IL_6ddd;
												case 196:
													if (num3 >= 2)
													{
														goto IL_9b4d;
													}
													num = 650;
													num20 = 650;
													goto case 650;
												case 87:
													num = 236;
													num20 = 236;
													goto IL_6ddd;
												case 59:
													num = 161;
													num20 = 161;
													goto IL_6ddd;
												case 27:
													if (num3 >= 2)
													{
														goto IL_9b4d;
													}
													num = 525;
													num20 = 525;
													goto case 525;
												case 478:
													num = 244;
													num20 = 244;
													goto IL_7336;
												case 75:
													if (Item_Wear[num12].物品属性_追加医运气行心 != 0)
													{
														num = 697;
														num20 = 697;
														goto case 697;
													}
													goto case 136;
												case 152:
													if (Item_Wear[num12].物品属性_追加谭长虹贯日 != 0)
													{
														num = 231;
														num20 = 231;
														goto case 231;
													}
													goto case 173;
												case 231:
													FLD_装备_追加_气功_0 += Item_Wear[num12].物品属性_追加谭长虹贯日;
													num = 173;
													num20 = 173;
													goto case 173;
												case 173:
													num = 166;
													num20 = 166;
													goto case 166;
												case 166:
													if (Item_Wear[num12].物品属性_追加谭百变神行 != 0)
													{
														num = 241;
														num20 = 241;
														goto case 241;
													}
													goto case 327;
												case 241:
													FLD_装备_追加_气功_1 += Item_Wear[num12].物品属性_追加谭百变神行;
													num = 327;
													num20 = 327;
													goto case 327;
												case 327:
													num = 976;
													num20 = 976;
													goto case 976;
												case 362:
													if (Item_Wear[num12].物品属性_追加韩力劈华山 != 0)
													{
														num = 653;
														num20 = 653;
														goto case 653;
													}
													goto case 692;
												case 371:
													if (Item_Wear[num12].物品属性_追加琴战马奔腾 != 0)
													{
														num = 810;
														num20 = 810;
														goto case 810;
													}
													goto case 64;
												case 555:
													if (Item_Wear[num12].物品属性_追加剑长虹贯日 != 0)
													{
														num = 184;
														num20 = 184;
														goto case 184;
													}
													goto case 291;
												case 184:
													FLD_装备_追加_气功_0 += Item_Wear[num12].物品属性_追加剑长虹贯日;
													num = 291;
													num20 = 291;
													goto case 291;
												case 291:
													num = 633;
													num20 = 633;
													goto case 633;
												case 601:
													num = 1048;
													num20 = 1048;
													goto case 79;
												case 633:
													if (Item_Wear[num12].物品属性_追加剑百变神行 != 0)
													{
														num = 551;
														num20 = 551;
														goto case 551;
													}
													goto case 682;
												case 551:
													FLD_装备_追加_气功_1 += Item_Wear[num12].物品属性_追加剑百变神行;
													num = 682;
													num20 = 682;
													goto case 682;
												case 637:
													if (Item_Wear[num12].物品属性_追加弓百步穿杨 != 0)
													{
														num = 665;
														num20 = 665;
														goto case 665;
													}
													goto case 593;
												case 653:
													FLD_装备_追加_气功_0 += Item_Wear[num12].物品属性_追加韩力劈华山;
													num = 692;
													num20 = 692;
													goto case 692;
												case 665:
													FLD_装备_追加_气功_0 = Item_Wear[num12].物品属性_追加弓百步穿杨;
													num = 593;
													num20 = 593;
													goto case 593;
												case 593:
													num = 8;
													num20 = 8;
													goto case 8;
												case 8:
													if (Item_Wear[num12].物品属性_追加弓猎鹰之眼 != 0)
													{
														num = 86;
														num20 = 86;
														goto case 86;
													}
													goto case 814;
												case 86:
													FLD_装备_追加_气功_1 = Item_Wear[num12].物品属性_追加弓猎鹰之眼;
													num = 814;
													num20 = 814;
													goto case 814;
												case 682:
													num = 114;
													num20 = 114;
													goto case 114;
												case 114:
													if (Item_Wear[num12].物品属性_追加剑连环飞舞 != 0)
													{
														num = 107;
														num20 = 107;
														goto case 107;
													}
													goto case 606;
												case 107:
													FLD_装备_追加_气功_2 += Item_Wear[num12].物品属性_追加剑连环飞舞;
													num = 606;
													num20 = 606;
													goto case 606;
												case 606:
													num = 973;
													num20 = 973;
													goto case 973;
												case 692:
													num = 428;
													num20 = 428;
													goto case 428;
												case 428:
													if (Item_Wear[num12].物品属性_追加韩摄魂一击 != 0)
													{
														num = 418;
														num20 = 418;
														goto case 418;
													}
													goto case 591;
												case 418:
													FLD_装备_追加_气功_1 += Item_Wear[num12].物品属性_追加韩摄魂一击;
													num = 591;
													num20 = 591;
													goto case 591;
												case 591:
													num = 514;
													num20 = 514;
													goto case 514;
												case 514:
													if (Item_Wear[num12].物品属性_追加韩百变神行 != 0)
													{
														num = 186;
														num20 = 186;
														goto case 186;
													}
													goto case 831;
												case 186:
													FLD_装备_追加_气功_2 += Item_Wear[num12].物品属性_追加韩百变神行;
													num = 831;
													num20 = 831;
													goto case 831;
												case 697:
													FLD_装备_追加_气功_0 += Item_Wear[num12].物品属性_追加医运气行心;
													num = 136;
													num20 = 136;
													goto case 136;
												case 136:
													num = 1032;
													num20 = 1032;
													goto case 1032;
												case 792:
													if (Item_Wear[num12].物品属性_追加枪金钟罩气 != 0)
													{
														num = 342;
														num20 = 342;
														goto case 342;
													}
													goto case 724;
												case 342:
													FLD_装备_追加_气功_0 += Item_Wear[num12].物品属性_追加枪金钟罩气;
													num = 724;
													num20 = 724;
													goto case 724;
												case 724:
													num = 581;
													num20 = 581;
													goto case 581;
												case 581:
													if (Item_Wear[num12].物品属性_追加枪运气疗伤 != 0)
													{
														num = 823;
														num20 = 823;
														goto case 823;
													}
													goto case 44;
												case 810:
													FLD_装备_追加_气功_0 += Item_Wear[num12].物品属性_追加琴战马奔腾;
													num = 64;
													num20 = 64;
													goto case 64;
												case 64:
													num = 324;
													num20 = 324;
													goto case 324;
												case 324:
													if (Item_Wear[num12].物品属性_追加琴秋江夜泊 != 0)
													{
														num = 966;
														num20 = 966;
														goto case 966;
													}
													goto case 189;
												case 814:
													num = 895;
													num20 = 895;
													goto case 895;
												case 823:
													FLD_装备_追加_气功_1 += Item_Wear[num12].物品属性_追加枪运气疗伤;
													num = 44;
													num20 = 44;
													goto case 44;
												case 44:
													num = 629;
													num20 = 629;
													goto case 629;
												case 629:
													if (Item_Wear[num12].物品属性_追加枪连环飞舞 != 0)
													{
														num = 1042;
														num20 = 1042;
														goto case 1042;
													}
													goto case 460;
												case 831:
													num = 248;
													num20 = 248;
													goto case 248;
												case 248:
													if (Item_Wear[num12].物品属性_追加韩狂风万破 != 0)
													{
														num = 694;
														num20 = 694;
														goto case 694;
													}
													goto case 674;
												case 694:
													FLD_装备_追加_气功_3 += Item_Wear[num12].物品属性_追加韩狂风万破;
													num = 674;
													num20 = 674;
													goto case 674;
												case 674:
													num = 732;
													num20 = 732;
													goto case 732;
												case 732:
													if (Item_Wear[num12].物品属性_追加韩天魔狂血 != 0)
													{
														num = 943;
														num20 = 943;
														goto case 943;
													}
													goto case 256;
												case 864:
													if (Item_Wear[num12].物品属性_追加刺荆轲之怒 != 0)
													{
														num = 145;
														num20 = 145;
														goto case 145;
													}
													goto case 153;
												case 145:
													FLD_装备_追加_气功_0 += Item_Wear[num12].物品属性_追加刺荆轲之怒;
													num = 153;
													num20 = 153;
													goto case 153;
												case 153:
													num = 1043;
													num20 = 1043;
													goto case 1043;
												case 879:
													if (Item_Wear[num12].物品属性_追加刀力劈华山 != 0)
													{
														num = 14;
														num20 = 14;
														goto case 14;
													}
													goto case 721;
												case 14:
													FLD_装备_追加_气功_0 += Item_Wear[num12].物品属性_追加刀力劈华山;
													num = 721;
													num20 = 721;
													goto case 721;
												case 721:
													num = 429;
													num20 = 429;
													goto case 429;
												case 429:
													if (Item_Wear[num12].物品属性_追加刀摄魂一击 != 0)
													{
														num = 739;
														num20 = 739;
														goto case 739;
													}
													goto case 1079;
												case 739:
													FLD_装备_追加_气功_1 += Item_Wear[num12].物品属性_追加刀摄魂一击;
													num = 1079;
													num20 = 1079;
													goto case 1079;
												case 895:
													if (Item_Wear[num12].物品属性_追加弓凝神聚气 != 0)
													{
														num = 1027;
														num20 = 1027;
														goto case 1027;
													}
													goto case 718;
												case 943:
													FLD_装备_追加_气功_4 += Item_Wear[num12].物品属性_追加韩天魔狂血;
													num = 256;
													num20 = 256;
													goto case 256;
												case 256:
													num = 849;
													num20 = 849;
													goto case 849;
												case 849:
													if (Item_Wear[num12].物品属性_追加韩追骨吸元 != 0)
													{
														num = 191;
														num20 = 191;
														goto case 191;
													}
													goto case 805;
												case 191:
													FLD_装备_追加_气功_5 += Item_Wear[num12].物品属性_追加韩追骨吸元;
													num = 805;
													num20 = 805;
													goto case 805;
												case 805:
													num = 366;
													num20 = 366;
													goto case 366;
												case 366:
													if (Item_Wear[num12].物品属性_追加韩霸气破甲 != 0)
													{
														num = 301;
														num20 = 301;
														goto case 301;
													}
													goto case 563;
												case 301:
													FLD_装备_追加_气功_7 += Item_Wear[num12].物品属性_追加韩霸气破甲;
													num = 563;
													num20 = 563;
													goto case 563;
												case 563:
													num = 369;
													num20 = 369;
													goto case 369;
												case 369:
													if (Item_Wear[num12].物品属性_追加韩真武绝击 != 0)
													{
														num = 58;
														num20 = 58;
														goto case 58;
													}
													goto case 505;
												case 58:
													FLD_装备_追加_气功_8 += Item_Wear[num12].物品属性_追加韩真武绝击;
													num = 505;
													num20 = 505;
													goto case 505;
												case 505:
													num = 239;
													num20 = 239;
													goto case 239;
												case 239:
													if (Item_Wear[num12].物品属性_追加韩火龙问鼎 != 0)
													{
														num = 6;
														num20 = 6;
														goto case 6;
													}
													goto case 753;
												case 6:
													FLD_装备_追加_气功_9 += Item_Wear[num12].物品属性_追加韩火龙问鼎;
													num = 753;
													num20 = 753;
													goto case 753;
												case 753:
													num = 329;
													num20 = 329;
													goto case 329;
												case 329:
													if (Item_Wear[num12].物品属性_追加韩流光乱舞 != 0)
													{
														num = 1097;
														num20 = 1097;
														goto case 1097;
													}
													goto case 159;
												case 966:
													FLD_装备_追加_气功_1 += Item_Wear[num12].物品属性_追加琴秋江夜泊;
													num = 189;
													num20 = 189;
													goto case 189;
												case 189:
													num = 148;
													num20 = 148;
													goto case 148;
												case 148:
													if (Item_Wear[num12].物品属性_追加琴清心普善 != 0)
													{
														num = 799;
														num20 = 799;
														goto case 799;
													}
													goto case 271;
												case 799:
													FLD_装备_追加_气功_2 += Item_Wear[num12].物品属性_追加琴清心普善;
													num = 271;
													num20 = 271;
													goto case 271;
												case 271:
													num = 1037;
													num20 = 1037;
													goto case 1037;
												case 973:
													if (Item_Wear[num12].物品属性_追加剑破天一剑 != 0)
													{
														num = 417;
														num20 = 417;
														goto case 417;
													}
													goto case 433;
												case 417:
													FLD_装备_追加_气功_3 += Item_Wear[num12].物品属性_追加剑破天一剑;
													num = 433;
													num20 = 433;
													goto case 433;
												case 433:
													num = 172;
													num20 = 172;
													goto case 172;
												case 172:
													if (Item_Wear[num12].物品属性_追加剑狂风万破 != 0)
													{
														num = 758;
														num20 = 758;
														goto case 758;
													}
													goto case 365;
												case 758:
													FLD_装备_追加_气功_4 += Item_Wear[num12].物品属性_追加剑狂风万破;
													num = 365;
													num20 = 365;
													goto case 365;
												case 365:
													num = 47;
													num20 = 47;
													goto case 47;
												case 47:
													if (Item_Wear[num12].物品属性_追加剑移花接木 != 0)
													{
														num = 1077;
														num20 = 1077;
														goto case 1077;
													}
													goto case 311;
												case 976:
													if (Item_Wear[num12].物品属性_追加谭新_连环飞舞 != 0)
													{
														num = 468;
														num20 = 468;
														goto case 468;
													}
													goto case 675;
												case 468:
													FLD_装备_追加_气功_2 += Item_Wear[num12].物品属性_追加谭新_连环飞舞;
													num = 675;
													num20 = 675;
													goto case 675;
												case 675:
													num = 649;
													num20 = 649;
													goto case 649;
												case 649:
													if (Item_Wear[num12].物品属性_追加谭招式新法 != 0)
													{
														num = 300;
														num20 = 300;
														goto case 300;
													}
													goto case 351;
												case 300:
													FLD_装备_追加_气功_3 += Item_Wear[num12].物品属性_追加谭招式新法;
													num = 351;
													num20 = 351;
													goto case 351;
												case 351:
													num = 548;
													num20 = 548;
													goto case 548;
												case 548:
													if (Item_Wear[num12].物品属性_追加韩狂风万破 != 0)
													{
														num = 526;
														num20 = 526;
														goto case 526;
													}
													goto case 346;
												case 526:
													FLD_装备_追加_气功_4 += Item_Wear[num12].物品属性_追加韩狂风万破;
													num = 346;
													num20 = 346;
													goto case 346;
												case 346:
													num = 280;
													num20 = 280;
													goto case 280;
												case 280:
													if (Item_Wear[num12].物品属性_追加谭护身罡气 != 0)
													{
														num = 635;
														num20 = 635;
														goto case 635;
													}
													goto case 270;
												case 635:
													FLD_装备_追加_气功_5 += Item_Wear[num12].物品属性_追加谭护身罡气;
													num = 270;
													num20 = 270;
													goto case 270;
												case 270:
													num = 1088;
													num20 = 1088;
													goto case 1088;
												case 1027:
													FLD_装备_追加_气功_2 = Item_Wear[num12].物品属性_追加弓凝神聚气;
													num = 718;
													num20 = 718;
													goto case 718;
												case 718:
													num = 582;
													num20 = 582;
													goto case 582;
												case 582:
													if (Item_Wear[num12].物品属性_追加弓狂风万破 != 0)
													{
														num = 612;
														num20 = 612;
														goto case 612;
													}
													goto case 240;
												case 612:
													FLD_装备_追加_气功_3 = Item_Wear[num12].物品属性_追加弓狂风万破;
													num = 240;
													num20 = 240;
													goto case 240;
												case 240:
													num = 413;
													num20 = 413;
													goto case 413;
												case 413:
													if (Item_Wear[num12].物品属性_追加弓正本培元 != 0)
													{
														num = 553;
														num20 = 553;
														goto case 553;
													}
													goto case 48;
												case 553:
													FLD_装备_追加_气功_4 = Item_Wear[num12].物品属性_追加弓正本培元;
													num = 48;
													num20 = 48;
													goto case 48;
												case 48:
													num = 947;
													num20 = 947;
													goto case 947;
												case 947:
													if (Item_Wear[num12].物品属性_追加弓锐利之箭 != 0)
													{
														num = 1005;
														num20 = 1005;
														goto case 1005;
													}
													goto case 465;
												case 1005:
													FLD_装备_追加_气功_5 = Item_Wear[num12].物品属性_追加弓锐利之箭;
													num = 465;
													num20 = 465;
													goto case 465;
												case 465:
													num = 219;
													num20 = 219;
													goto case 219;
												case 219:
													if (Item_Wear[num12].物品属性_追加弓心神凝聚 != 0)
													{
														num = 915;
														num20 = 915;
														goto case 915;
													}
													goto case 699;
												case 915:
													FLD_装备_追加_气功_7 = Item_Wear[num12].物品属性_追加弓心神凝聚;
													num = 699;
													num20 = 699;
													goto case 699;
												case 699:
													num = 33;
													num20 = 33;
													goto case 33;
												case 33:
													if (Item_Wear[num12].物品属性_追加弓流星三矢 != 0)
													{
														num = 834;
														num20 = 834;
														goto case 834;
													}
													goto case 886;
												case 834:
													FLD_装备_追加_气功_8 = Item_Wear[num12].物品属性_追加弓流星三矢;
													num = 886;
													num20 = 886;
													goto case 886;
												case 886:
													num = 1092;
													num20 = 1092;
													goto case 1092;
												case 1032:
													if (Item_Wear[num12].物品属性_追加医太极心法 != 0)
													{
														num = 82;
														num20 = 82;
														goto case 82;
													}
													goto case 137;
												case 82:
													FLD_装备_追加_气功_1 += Item_Wear[num12].物品属性_追加医太极心法;
													num = 137;
													num20 = 137;
													goto case 137;
												case 137:
													num = 990;
													num20 = 990;
													goto case 990;
												case 990:
													if (Item_Wear[num12].物品属性_追加医体血倍增 != 0)
													{
														num = 143;
														num20 = 143;
														goto case 143;
													}
													goto case 306;
												case 143:
													FLD_装备_追加_气功_2 += Item_Wear[num12].物品属性_追加医体血倍增;
													num = 306;
													num20 = 306;
													goto case 306;
												case 306:
													num = 215;
													num20 = 215;
													goto case 215;
												case 215:
													if (Item_Wear[num12].物品属性_追加医洗髓易经 != 0)
													{
														num = 285;
														num20 = 285;
														goto case 285;
													}
													goto case 282;
												case 285:
													FLD_装备_追加_气功_3 += Item_Wear[num12].物品属性_追加医洗髓易经;
													num = 282;
													num20 = 282;
													goto case 282;
												case 282:
													num = 1090;
													num20 = 1090;
													goto case 1090;
												case 1037:
													if (Item_Wear[num12].物品属性_追加琴阳关三叠 != 0)
													{
														num = 453;
														num20 = 453;
														goto case 453;
													}
													goto case 268;
												case 453:
													FLD_装备_追加_气功_3 += Item_Wear[num12].物品属性_追加琴阳关三叠;
													num = 268;
													num20 = 268;
													goto case 268;
												case 268:
													num = 210;
													num20 = 210;
													goto case 210;
												case 210:
													if (Item_Wear[num12].物品属性_追加琴汉宫秋月 != 0)
													{
														num = 407;
														num20 = 407;
														goto case 407;
													}
													goto case 808;
												case 407:
													FLD_装备_追加_气功_4 += Item_Wear[num12].物品属性_追加琴汉宫秋月;
													num = 808;
													num20 = 808;
													goto case 808;
												case 808:
													num = 1053;
													num20 = 1053;
													goto case 1053;
												case 1042:
													FLD_装备_追加_气功_2 += Item_Wear[num12].物品属性_追加枪连环飞舞;
													num = 460;
													num20 = 460;
													goto case 460;
												case 460:
													num = 125;
													num20 = 125;
													goto case 125;
												case 125:
													if (Item_Wear[num12].物品属性_追加枪狂风万破 != 0)
													{
														num = 204;
														num20 = 204;
														goto case 204;
													}
													goto case 567;
												case 204:
													FLD_装备_追加_气功_3 += Item_Wear[num12].物品属性_追加枪狂风万破;
													num = 567;
													num20 = 567;
													goto case 567;
												case 567:
													num = 386;
													num20 = 386;
													goto case 386;
												case 386:
													if (Item_Wear[num12].物品属性_追加枪横练太保 != 0)
													{
														num = 578;
														num20 = 578;
														goto case 578;
													}
													goto case 639;
												case 578:
													FLD_装备_追加_气功_4 += Item_Wear[num12].物品属性_追加枪横练太保;
													num = 639;
													num20 = 639;
													goto case 639;
												case 639:
													num = 1069;
													num20 = 1069;
													goto case 1069;
												case 1043:
													if (Item_Wear[num12].物品属性_追加刺三花聚顶 != 0)
													{
														num = 22;
														num20 = 22;
														goto case 22;
													}
													goto case 842;
												case 22:
													FLD_装备_追加_气功_1 += Item_Wear[num12].物品属性_追加刺三花聚顶;
													num = 842;
													num20 = 842;
													goto case 842;
												case 842:
													num = 788;
													num20 = 788;
													goto case 788;
												case 788:
													if (Item_Wear[num12].物品属性_追加刺连环飞舞 != 0)
													{
														num = 488;
														num20 = 488;
														goto case 488;
													}
													goto case 596;
												case 488:
													FLD_装备_追加_气功_2 += Item_Wear[num12].物品属性_追加刺连环飞舞;
													num = 596;
													num20 = 596;
													goto case 596;
												case 596:
													num = 35;
													num20 = 35;
													goto case 35;
												case 35:
													if (Item_Wear[num12].物品属性_追加刺心神凝聚 != 0)
													{
														num = 302;
														num20 = 302;
														goto case 302;
													}
													goto case 620;
												case 302:
													FLD_装备_追加_气功_3 += Item_Wear[num12].物品属性_追加刺心神凝聚;
													num = 620;
													num20 = 620;
													goto case 620;
												case 620:
													num = 566;
													num20 = 566;
													goto case 566;
												case 566:
													if (Item_Wear[num12].物品属性_追加刺致手绝命 != 0)
													{
														num = 83;
														num20 = 83;
														goto case 83;
													}
													goto case 570;
												case 83:
													FLD_装备_追加_气功_4 += Item_Wear[num12].物品属性_追加刺致手绝命;
													num = 570;
													num20 = 570;
													goto case 570;
												case 570:
													num = 875;
													num20 = 875;
													goto case 875;
												case 875:
													if (Item_Wear[num12].物品属性_追加刺以怒还怒 != 0)
													{
														num = 194;
														num20 = 194;
														goto case 194;
													}
													goto case 861;
												case 194:
													FLD_装备_追加_气功_5 += Item_Wear[num12].物品属性_追加刺以怒还怒;
													num = 861;
													num20 = 861;
													goto case 861;
												case 861:
													num = 577;
													num20 = 577;
													goto case 577;
												case 577:
													if (Item_Wear[num12].物品属性_追加刺先发制人 != 0)
													{
														num = 438;
														num20 = 438;
														goto case 438;
													}
													goto case 617;
												case 438:
													FLD_装备_追加_气功_7 += Item_Wear[num12].物品属性_追加刺先发制人;
													num = 617;
													num20 = 617;
													goto case 617;
												case 617:
													num = 409;
													num20 = 409;
													goto case 409;
												case 409:
													if (Item_Wear[num12].物品属性_追加刺千株万手 != 0)
													{
														num = 856;
														num20 = 856;
														goto case 856;
													}
													goto case 383;
												case 856:
													FLD_装备_追加_气功_8 += Item_Wear[num12].物品属性_追加刺千株万手;
													num = 383;
													num20 = 383;
													goto case 383;
												case 383:
													num = 131;
													num20 = 131;
													goto case 131;
												case 131:
													if (Item_Wear[num12].物品属性_追加刺连消带打 != 0)
													{
														num = 190;
														num20 = 190;
														goto case 190;
													}
													goto case 576;
												case 190:
													FLD_装备_追加_气功_9 += Item_Wear[num12].物品属性_追加刺连消带打;
													num = 576;
													num20 = 576;
													goto case 576;
												case 576:
													num = 101;
													num20 = 101;
													goto case 101;
												case 101:
													if (Item_Wear[num12].物品属性_追加刺剑刃乱舞 != 0)
													{
														num = 77;
														num20 = 77;
														goto case 77;
													}
													goto case 380;
												case 77:
													FLD_装备_追加_气功_10 += Item_Wear[num12].物品属性_追加刺剑刃乱舞;
													num = 380;
													num20 = 380;
													goto case 380;
												case 380:
													num = 738;
													num20 = 738;
													goto case 738;
												case 738:
													if (Item_Wear[num12].物品属性_追加刺一招残杀 != 0)
													{
														num = 72;
														num20 = 72;
														goto case 72;
													}
													goto case 34;
												case 72:
													FLD_装备_追加_气功_11 += Item_Wear[num12].物品属性_追加刺一招残杀;
													num = 34;
													num20 = 34;
													goto case 34;
												case 79:
												case 293:
												case 624:
												case 817:
												case 843:
												case 1048:
													dictionary.Clear();
													num = 1029;
													num20 = 1029;
													goto IL_9fe3;
												case 1053:
													if (Item_Wear[num12].物品属性_追加琴高山流水 != 0)
													{
														num = 985;
														num20 = 985;
														goto case 985;
													}
													goto case 740;
												case 985:
													FLD_装备_追加_气功_5 += Item_Wear[num12].物品属性_追加琴高山流水;
													num = 740;
													num20 = 740;
													goto case 740;
												case 740:
													num = 224;
													num20 = 224;
													goto case 224;
												case 224:
													if (Item_Wear[num12].物品属性_追加琴岳阳三醉 != 0)
													{
														num = 458;
														num20 = 458;
														goto case 458;
													}
													goto case 611;
												case 458:
													FLD_装备_追加_气功_7 += Item_Wear[num12].物品属性_追加琴岳阳三醉;
													num = 611;
													num20 = 611;
													goto case 611;
												case 611:
													num = 16;
													num20 = 16;
													goto case 16;
												case 16:
													if (Item_Wear[num12].物品属性_追加琴梅花三弄 != 0)
													{
														num = 463;
														num20 = 463;
														goto case 463;
													}
													goto case 603;
												case 463:
													FLD_装备_追加_气功_8 += Item_Wear[num12].物品属性_追加琴梅花三弄;
													num = 603;
													num20 = 603;
													goto case 603;
												case 603:
													num = 90;
													num20 = 90;
													goto case 90;
												case 90:
													if (Item_Wear[num12].物品属性_追加琴鸾凤和鸣 != 0)
													{
														num = 385;
														num20 = 385;
														goto case 385;
													}
													goto case 451;
												case 385:
													FLD_装备_追加_气功_9 += Item_Wear[num12].物品属性_追加琴鸾凤和鸣;
													num = 451;
													num20 = 451;
													goto case 451;
												case 451:
													num = 404;
													num20 = 404;
													goto case 404;
												case 404:
													if (Item_Wear[num12].物品属性_追加琴阳明春晓 != 0)
													{
														num = 782;
														num20 = 782;
														goto case 782;
													}
													goto case 565;
												case 782:
													FLD_装备_追加_气功_10 += Item_Wear[num12].物品属性_追加琴阳明春晓;
													num = 565;
													num20 = 565;
													goto case 565;
												case 565:
													num = 1082;
													num20 = 1082;
													goto case 1082;
												case 1069:
													if (Item_Wear[num12].物品属性_追加枪转守为攻 != 0)
													{
														num = 128;
														num20 = 128;
														goto case 128;
													}
													goto case 967;
												case 128:
													FLD_装备_追加_气功_5 += Item_Wear[num12].物品属性_追加枪转守为攻;
													num = 967;
													num20 = 967;
													goto case 967;
												case 967:
													num = 1009;
													num20 = 1009;
													goto case 1009;
												case 1009:
													if (Item_Wear[num12].物品属性_追加枪狂神降世 != 0)
													{
														num = 971;
														num20 = 971;
														goto case 971;
													}
													goto case 854;
												case 971:
													FLD_装备_追加_气功_7 += Item_Wear[num12].物品属性_追加枪狂神降世;
													num = 854;
													num20 = 854;
													goto case 854;
												case 854:
													num = 487;
													num20 = 487;
													goto case 487;
												case 487:
													if (Item_Wear[num12].物品属性_追加枪乾坤挪移 != 0)
													{
														num = 330;
														num20 = 330;
														goto case 330;
													}
													goto case 696;
												case 330:
													FLD_装备_追加_气功_8 += Item_Wear[num12].物品属性_追加枪乾坤挪移;
													num = 696;
													num20 = 696;
													goto case 696;
												case 696:
													num = 78;
													num20 = 78;
													goto case 78;
												case 78:
													if (Item_Wear[num12].物品属性_追加枪末日狂舞 != 0)
													{
														num = 393;
														num20 = 393;
														goto case 393;
													}
													goto case 333;
												case 393:
													FLD_装备_追加_气功_9 += Item_Wear[num12].物品属性_追加枪末日狂舞;
													num = 333;
													num20 = 333;
													goto case 333;
												case 333:
													num = 972;
													num20 = 972;
													goto case 972;
												case 972:
													if (Item_Wear[num12].物品属性_追加枪怒意之吼 != 0)
													{
														num = 780;
														num20 = 780;
														goto case 780;
													}
													goto case 209;
												case 780:
													FLD_装备_追加_气功_10 += Item_Wear[num12].物品属性_追加枪怒意之吼;
													num = 209;
													num20 = 209;
													goto case 209;
												case 209:
													num = 493;
													num20 = 493;
													goto case 493;
												case 493:
													if (Item_Wear[num12].物品属性_追加枪灵甲护身 != 0)
													{
														num = 510;
														num20 = 510;
														goto case 510;
													}
													goto case 34;
												case 510:
													FLD_装备_追加_气功_11 += Item_Wear[num12].物品属性_追加枪灵甲护身;
													num = 389;
													num20 = 389;
													goto case 34;
												case 1072:
													num = 978;
													num20 = 978;
													goto case 34;
												case 1077:
													FLD_装备_追加_气功_5 += Item_Wear[num12].物品属性_追加剑移花接木;
													num = 311;
													num20 = 311;
													goto case 311;
												case 311:
													num = 860;
													num20 = 860;
													goto case 860;
												case 860:
													if (Item_Wear[num12].物品属性_追加剑怒海狂澜 != 0)
													{
														num = 100;
														num20 = 100;
														goto case 100;
													}
													goto case 693;
												case 100:
													FLD_装备_追加_气功_7 += Item_Wear[num12].物品属性_追加剑怒海狂澜;
													num = 693;
													num20 = 693;
													goto case 693;
												case 693:
													num = 139;
													num20 = 139;
													goto case 139;
												case 139:
													if (Item_Wear[num12].物品属性_追加剑回柳身法 != 0)
													{
														num = 320;
														num20 = 320;
														goto case 320;
													}
													goto case 257;
												case 320:
													FLD_装备_追加_气功_8 += Item_Wear[num12].物品属性_追加剑回柳身法;
													num = 257;
													num20 = 257;
													goto case 257;
												case 257:
													num = 423;
													num20 = 423;
													goto case 423;
												case 423:
													if (Item_Wear[num12].物品属性_追加剑无坚不摧 != 0)
													{
														num = 397;
														num20 = 397;
														goto case 397;
													}
													goto case 892;
												case 397:
													FLD_装备_追加_气功_9 += Item_Wear[num12].物品属性_追加剑无坚不摧;
													num = 892;
													num20 = 892;
													goto case 892;
												case 892:
													num = 36;
													num20 = 36;
													goto case 36;
												case 36:
													if (Item_Wear[num12].物品属性_追加剑乘胜追击 != 0)
													{
														num = 278;
														num20 = 278;
														goto case 278;
													}
													goto case 1064;
												case 278:
													FLD_装备_追加_气功_10 += Item_Wear[num12].物品属性_追加剑乘胜追击;
													num = 1064;
													num20 = 1064;
													goto case 1064;
												case 1064:
													num = 527;
													num20 = 527;
													goto case 527;
												case 527:
													if (Item_Wear[num12].物品属性_追加剑冲冠一怒 != 0)
													{
														num = 558;
														num20 = 558;
														goto case 558;
													}
													goto case 34;
												case 558:
													FLD_装备_追加_气功_11 += Item_Wear[num12].物品属性_追加剑冲冠一怒;
													num = 583;
													num20 = 583;
													goto case 34;
												case 1079:
													num = 388;
													num20 = 388;
													goto case 388;
												case 388:
													if (Item_Wear[num12].物品属性_追加刀连环飞舞 != 0)
													{
														num = 71;
														num20 = 71;
														goto case 71;
													}
													goto case 235;
												case 71:
													FLD_装备_追加_气功_2 += Item_Wear[num12].物品属性_追加刀连环飞舞;
													num = 235;
													num20 = 235;
													goto case 235;
												case 235:
													num = 968;
													num20 = 968;
													goto case 968;
												case 968:
													if (Item_Wear[num12].物品属性_追加刀狂风万破 != 0)
													{
														num = 299;
														num20 = 299;
														goto case 299;
													}
													goto case 187;
												case 299:
													FLD_装备_追加_气功_3 += Item_Wear[num12].物品属性_追加刀狂风万破;
													num = 187;
													num20 = 187;
													goto case 187;
												case 187:
													num = 590;
													num20 = 590;
													goto case 590;
												case 590:
													if (Item_Wear[num12].物品属性_追加刀稳如泰山 != 0)
													{
														num = 116;
														num20 = 116;
														goto case 116;
													}
													goto case 323;
												case 116:
													FLD_装备_追加_气功_4 += Item_Wear[num12].物品属性_追加刀稳如泰山;
													num = 323;
													num20 = 323;
													goto case 323;
												case 323:
													num = 18;
													num20 = 18;
													goto case 18;
												case 18:
													if (Item_Wear[num12].物品属性_追加刀霸气破甲 != 0)
													{
														num = 772;
														num20 = 772;
														goto case 772;
													}
													goto case 820;
												case 772:
													FLD_装备_追加_气功_5 += Item_Wear[num12].物品属性_追加刀霸气破甲;
													num = 820;
													num20 = 820;
													goto case 820;
												case 820:
													num = 719;
													num20 = 719;
													goto case 719;
												case 719:
													if (Item_Wear[num12].物品属性_追加刀真武绝击 != 0)
													{
														num = 813;
														num20 = 813;
														goto case 813;
													}
													goto case 54;
												case 813:
													FLD_装备_追加_气功_7 += Item_Wear[num12].物品属性_追加刀真武绝击;
													num = 54;
													num20 = 54;
													goto case 54;
												case 54:
													num = 979;
													num20 = 979;
													goto case 979;
												case 979:
													if (Item_Wear[num12].物品属性_追加刀四两千斤 != 0)
													{
														num = 881;
														num20 = 881;
														goto case 881;
													}
													goto case 1063;
												case 881:
													FLD_装备_追加_气功_8 += Item_Wear[num12].物品属性_追加刀四两千斤;
													num = 1063;
													num20 = 1063;
													goto case 1063;
												case 1063:
													num = 317;
													num20 = 317;
													goto case 317;
												case 317:
													if (Item_Wear[num12].物品属性_追加刀暗影绝杀 != 0)
													{
														num = 729;
														num20 = 729;
														goto case 729;
													}
													goto case 315;
												case 729:
													FLD_装备_追加_气功_9 += Item_Wear[num12].物品属性_追加刀暗影绝杀;
													num = 315;
													num20 = 315;
													goto case 315;
												case 315:
													num = 1031;
													num20 = 1031;
													goto case 1031;
												case 1031:
													if (Item_Wear[num12].物品属性_追加刀梵音破镜 != 0)
													{
														num = 218;
														num20 = 218;
														goto case 218;
													}
													goto case 70;
												case 218:
													FLD_装备_追加_气功_10 += Item_Wear[num12].物品属性_追加刀梵音破镜;
													num = 70;
													num20 = 70;
													goto case 70;
												case 70:
													num = 923;
													num20 = 923;
													goto case 923;
												case 923:
													if (Item_Wear[num12].物品属性_追加刀流光乱舞 != 0)
													{
														num = 134;
														num20 = 134;
														goto case 134;
													}
													goto case 34;
												case 134:
													FLD_装备_追加_气功_11 += Item_Wear[num12].物品属性_追加刀流光乱舞;
													num = 272;
													num20 = 272;
													goto case 34;
												case 1082:
													if (Item_Wear[num12].物品属性_追加琴潇湘雨夜 != 0)
													{
														num = 370;
														num20 = 370;
														goto case 370;
													}
													goto case 34;
												case 370:
													FLD_装备_追加_气功_11 += Item_Wear[num12].物品属性_追加琴潇湘雨夜;
													num = 587;
													num20 = 587;
													goto case 34;
												case 1088:
													if (Item_Wear[num12].物品属性_追加谭移花接木 != 0)
													{
														num = 201;
														num20 = 201;
														goto case 201;
													}
													goto case 533;
												case 201:
													FLD_装备_追加_气功_7 += Item_Wear[num12].物品属性_追加谭移花接木;
													num = 533;
													num20 = 533;
													goto case 533;
												case 533:
													num = 30;
													num20 = 30;
													goto case 30;
												case 30:
													if (Item_Wear[num12].物品属性_追加谭纵横无双 != 0)
													{
														num = 801;
														num20 = 801;
														goto case 801;
													}
													goto case 948;
												case 801:
													FLD_装备_追加_气功_8 += Item_Wear[num12].物品属性_追加谭纵横无双;
													num = 948;
													num20 = 948;
													goto case 948;
												case 948:
													num = 844;
													num20 = 844;
													goto case 844;
												case 844:
													if (Item_Wear[num12].物品属性_追加谭回柳身法 != 0)
													{
														num = 936;
														num20 = 936;
														goto case 936;
													}
													goto case 398;
												case 936:
													FLD_装备_追加_气功_9 += Item_Wear[num12].物品属性_追加谭回柳身法;
													num = 398;
													num20 = 398;
													goto case 398;
												case 398:
													num = 81;
													num20 = 81;
													goto case 81;
												case 81:
													if (Item_Wear[num12].物品属性_追加谭怒海狂澜 != 0)
													{
														num = 1102;
														num20 = 1102;
														goto case 1102;
													}
													goto case 67;
												case 1090:
													if (Item_Wear[num12].物品属性_追加医妙手回春 != 0)
													{
														num = 1054;
														num20 = 1054;
														goto case 1054;
													}
													goto case 1081;
												case 1054:
													FLD_装备_追加_气功_4 += Item_Wear[num12].物品属性_追加医妙手回春;
													num = 1081;
													num20 = 1081;
													goto case 1081;
												case 1081:
													num = 498;
													num20 = 498;
													goto case 498;
												case 498:
													if (Item_Wear[num12].物品属性_追加医长功攻击 != 0)
													{
														num = 657;
														num20 = 657;
														goto case 657;
													}
													goto case 877;
												case 657:
													FLD_装备_追加_气功_5 += Item_Wear[num12].物品属性_追加医长功攻击;
													num = 877;
													num20 = 877;
													goto case 877;
												case 877:
													num = 986;
													num20 = 986;
													goto case 986;
												case 986:
													if (Item_Wear[num12].物品属性_追加医真武绝击 != 0)
													{
														num = 953;
														num20 = 953;
														goto case 953;
													}
													goto case 815;
												case 953:
													FLD_装备_追加_气功_7 += Item_Wear[num12].物品属性_追加医真武绝击;
													num = 815;
													num20 = 815;
													goto case 815;
												case 815:
													num = 574;
													num20 = 574;
													goto case 574;
												case 574:
													if (Item_Wear[num12].物品属性_追加医吸星大法 != 0)
													{
														num = 93;
														num20 = 93;
														goto case 93;
													}
													goto case 745;
												case 93:
													FLD_装备_追加_气功_8 += Item_Wear[num12].物品属性_追加医吸星大法;
													num = 745;
													num20 = 745;
													goto case 745;
												case 745:
													num = 227;
													num20 = 227;
													goto case 227;
												case 227:
													if (Item_Wear[num12].物品属性_追加医狂意护体 != 0)
													{
														num = 711;
														num20 = 711;
														goto case 711;
													}
													goto case 266;
												case 711:
													FLD_装备_追加_气功_9 += Item_Wear[num12].物品属性_追加医狂意护体;
													num = 266;
													num20 = 266;
													goto case 266;
												case 266:
													num = 50;
													num20 = 50;
													goto case 50;
												case 50:
													if (Item_Wear[num12].物品属性_追加医无中生有 != 0)
													{
														num = 356;
														num20 = 356;
														goto case 356;
													}
													goto case 29;
												case 356:
													FLD_装备_追加_气功_10 += Item_Wear[num12].物品属性_追加医无中生有;
													num = 29;
													num20 = 29;
													goto case 29;
												case 29:
													num = 56;
													num20 = 56;
													goto case 56;
												case 56:
													if (Item_Wear[num12].物品属性_追加医九天真气 != 0)
													{
														num = 246;
														num20 = 246;
														goto case 246;
													}
													goto case 34;
												case 246:
													FLD_装备_追加_气功_11 += Item_Wear[num12].物品属性_追加医九天真气;
													num = 111;
													num20 = 111;
													goto case 34;
												case 1092:
													if (Item_Wear[num12].物品属性_追加弓回流真气 != 0)
													{
														num = 932;
														num20 = 932;
														goto case 932;
													}
													goto case 672;
												case 932:
													FLD_装备_追加_气功_9 = Item_Wear[num12].物品属性_追加弓回流真气;
													num = 672;
													num20 = 672;
													goto case 672;
												case 672:
													num = 998;
													num20 = 998;
													goto case 998;
												case 998:
													if (Item_Wear[num12].物品属性_追加弓无明暗矢 != 0)
													{
														num = 403;
														num20 = 403;
														goto case 403;
													}
													goto case 26;
												case 403:
													FLD_装备_追加_气功_10 = Item_Wear[num12].物品属性_追加弓无明暗矢;
													num = 26;
													num20 = 26;
													goto case 26;
												case 26:
													num = 638;
													num20 = 638;
													goto case 638;
												case 638:
													if (Item_Wear[num12].物品属性_追加弓致命绝杀 != 0)
													{
														num = 1018;
														num20 = 1018;
														goto case 1018;
													}
													goto case 34;
												case 1018:
													FLD_装备_追加_气功_11 = Item_Wear[num12].物品属性_追加弓致命绝杀;
													num = 658;
													num20 = 658;
													goto case 34;
												case 1097:
													FLD_装备_追加_气功_10 += Item_Wear[num12].物品属性_追加韩流光乱舞;
													num = 159;
													num20 = 159;
													goto case 159;
												case 159:
													num = 568;
													num20 = 568;
													goto case 568;
												case 568:
													if (Item_Wear[num12].物品属性_追加韩暗影绝杀 != 0)
													{
														num = 689;
														num20 = 689;
														goto case 689;
													}
													goto case 34;
												case 689:
													FLD_装备_追加_气功_11 += Item_Wear[num12].物品属性_追加韩暗影绝杀;
													num = 328;
													num20 = 328;
													goto case 34;
												case 1102:
													FLD_装备_追加_气功_10 += Item_Wear[num12].物品属性_追加谭怒海狂澜;
													num = 67;
													num20 = 67;
													goto case 67;
												case 67:
													num = 497;
													num20 = 497;
													goto case 497;
												case 497:
													if (Item_Wear[num12].物品属性_追加谭冲冠一怒 != 0)
													{
														num = 546;
														num20 = 546;
														goto case 546;
													}
													goto case 34;
												case 546:
													FLD_装备_追加_气功_11 += Item_Wear[num12].物品属性_追加谭冲冠一怒;
													num = 851;
													num20 = 851;
													goto case 34;
												case 34:
												case 111:
												case 272:
												case 328:
												case 389:
												case 583:
												case 587:
												case 658:
												case 851:
												case 978:
													num = 748;
													num20 = 748;
													goto case 748;
												case 748:
													if (Player_Job_leve >= 6)
													{
														num = 662;
														num20 = 662;
														goto case 662;
													}
													goto IL_785d;
												case 662:
													enumerator = 升天气功.Values.GetEnumerator();
													num = 384;
													num20 = 384;
													goto case 384;
												case 384:
													try
													{
														num = 75;
														while (true)
														{
															num = 64;
															if (!enumerator.MoveNext())
															{
																break;
															}
															升天气功类 = enumerator.Current;
															num = 51;
															if (升天气功类.气功量 <= 0)
															{
																continue;
															}
															num = 85;
															num16 = 升天气功类.气功ID;
															num = 22;
															if (num16 <= 170)
															{
																num = 79;
																num = 76;
																if (num16 <= 33)
																{
																	num = 67;
																	num = 4;
																	if (num16 != 13)
																	{
																		num = 58;
																		num = 77;
																		if (num16 != 25)
																		{
																			num = 11;
																			num = 46;
																			if (num16 != 33)
																			{
																				num = 29;
																				num = 66;
																			}
																			else
																			{
																				FLD_装备_追加_升天三怒意之火 += Item_Wear[num12].物品属性_追加升天三怒意之火;
																				num = 38;
																			}
																		}
																		else
																		{
																			FLD_装备_追加_升天一护身罡气 += Item_Wear[num12].物品属性_追加升天一护身罡气;
																			num = 30;
																		}
																	}
																	else
																	{
																		FLD_装备_追加_升天三火龙之火 += Item_Wear[num12].物品属性_追加升天三火龙之火;
																		num = 57;
																	}
																	continue;
																}
																num = 87;
																if (num16 != 58)
																{
																	num = 19;
																	num = 16;
																	if (num16 != 150)
																	{
																		num = 3;
																		num = 26;
																		if (num16 != 170)
																		{
																			num = 48;
																			num = 73;
																		}
																		else
																		{
																			FLD_装备_追加_升天三无情打击 += Item_Wear[num12].物品属性_追加升天三无情打击;
																			num = 42;
																		}
																	}
																	else
																	{
																		FLD_装备_追加_升天二万物回春 += Item_Wear[num12].物品属性_追加升天二万物回春;
																		num = 88;
																	}
																}
																else
																{
																	FLD_装备_追加_升天一护身气甲 += Item_Wear[num12].物品属性_追加升天一护身气甲;
																	num = 7;
																}
																continue;
															}
															num = 50;
															if (num16 <= 354)
															{
																num = 53;
																num = 8;
																switch (num16)
																{
																case 310:
																	FLD_装备_追加_升天一遁出逆境 += Item_Wear[num12].物品属性_追加升天一遁出逆境;
																	num = 71;
																	continue;
																case 311:
																	FLD_装备_追加_升天二穷途末路 += Item_Wear[num12].物品属性_追加升天二穷途末路;
																	num = 15;
																	continue;
																case 321:
																	FLD_装备_追加_升天二天地同寿 += Item_Wear[num12].物品属性_追加升天二天地同寿;
																	num = 32;
																	continue;
																case 322:
																	FLD_装备_追加_升天三火凤临朝 += Item_Wear[num12].物品属性_追加升天三火凤临朝;
																	num = 54;
																	continue;
																case 314:
																case 324:
																	goto IL_533a;
																case 313:
																case 323:
																	goto IL_53e9;
																case 312:
																case 315:
																case 316:
																case 317:
																case 318:
																case 319:
																case 320:
																	continue;
																}
																num = 23;
																num = 12;
																switch (num16)
																{
																case 330:
																	FLD_装备_追加_升天一破甲刺魂 += Item_Wear[num12].物品属性_追加升天一破甲刺魂;
																	num = 60;
																	continue;
																case 331:
																	FLD_装备_追加_升天二以退为进 += Item_Wear[num12].物品属性_追加升天二以退为进;
																	num = 74;
																	continue;
																case 340:
																	FLD_装备_追加_升天一绝影射魂 += Item_Wear[num12].物品属性_追加升天一绝影射魂;
																	num = 47;
																	continue;
																case 341:
																	FLD_装备_追加_升天二千钧压驼 += Item_Wear[num12].物品属性_追加升天二千钧压驼;
																	num = 44;
																	continue;
																case 342:
																	FLD_装备_追加_升天三天外三矢 += Item_Wear[num12].物品属性_追加升天三天外三矢;
																	num = 68;
																	continue;
																case 334:
																	goto IL_533a;
																case 343:
																	goto IL_535f;
																case 344:
																	goto IL_53a5;
																case 333:
																	goto IL_53e9;
																case 332:
																case 335:
																case 336:
																case 337:
																case 338:
																case 339:
																	continue;
																}
																num = 62;
																num = 5;
																switch (num16)
																{
																default:
																	num = 45;
																	num = 61;
																	continue;
																case 352:
																	FLD_装备_追加_升天三明镜止水 += Item_Wear[num12].物品属性_追加升天三明镜止水;
																	num = 9;
																	continue;
																case 354:
																	FLD_装备_追加_升天四望梅添花 += Item_Wear[num12].物品属性_追加升天四望梅添花;
																	num = 70;
																	continue;
																case 353:
																	break;
																}
																goto IL_535f;
															}
															num = 25;
															if (num16 <= 565)
															{
																num = 40;
																num = 55;
																switch (num16)
																{
																case 370:
																	FLD_装备_追加_升天一夜魔缠身 += Item_Wear[num12].物品属性_追加升天一夜魔缠身;
																	num = 35;
																	continue;
																case 371:
																	FLD_装备_追加_升天二顺水推舟 += Item_Wear[num12].物品属性_追加升天二顺水推舟;
																	num = 43;
																	continue;
																case 380:
																	FLD_装备_追加_升天一力劈华山 += Item_Wear[num12].物品属性_追加升天一力劈华山;
																	num = 28;
																	continue;
																case 381:
																	FLD_装备_追加_升天一长虹贯日 += Item_Wear[num12].物品属性_追加升天一长虹贯日;
																	num = 86;
																	continue;
																case 382:
																	FLD_装备_追加_升天一金钟罡气 += Item_Wear[num12].物品属性_追加升天一金钟罡气;
																	num = 17;
																	continue;
																case 383:
																	FLD_装备_追加_升天一运气行心 += Item_Wear[num12].物品属性_追加升天一运气行心;
																	num = 14;
																	continue;
																case 384:
																	FLD_装备_追加_升天一正本培源 += Item_Wear[num12].物品属性_追加升天一正本培源;
																	num = 36;
																	continue;
																case 385:
																	FLD_装备_追加_升天一运气疗伤 += Item_Wear[num12].物品属性_追加升天一运气疗伤;
																	num = 41;
																	continue;
																case 386:
																	FLD_装备_追加_升天一百变神行 += Item_Wear[num12].物品属性_追加升天一百变神行;
																	num = 83;
																	continue;
																case 387:
																	FLD_装备_追加_升天一狂风天意 += Item_Wear[num12].物品属性_追加升天一狂风天意;
																	num = 24;
																	continue;
																case 390:
																	FLD_装备_追加_升天一飞花点翠 += Item_Wear[num12].物品属性_追加升天一飞花点翠;
																	num = 34;
																	continue;
																case 391:
																	FLD_装备_追加_升天二三潭映月 += Item_Wear[num12].物品属性_追加升天二三潭映月;
																	num = 0;
																	continue;
																case 392:
																	FLD_装备_追加_升天三子夜秋歌 += Item_Wear[num12].物品属性_追加升天三子夜秋歌;
																	num = 56;
																	continue;
																case 394:
																	FLD_装备_追加_升天四悬丝诊脉 += Item_Wear[num12].物品属性_追加升天四悬丝诊脉;
																	num = 13;
																	continue;
																case 373:
																	goto IL_535f;
																case 374:
																	goto IL_53a5;
																case 393:
																	goto IL_53e9;
																case 372:
																case 375:
																case 376:
																case 377:
																case 378:
																case 379:
																case 388:
																case 389:
																	continue;
																}
																num = 84;
																num = 20;
																switch (num16)
																{
																case 561:
																	goto IL_5315;
																case 565:
																	goto IL_533a;
																case 562:
																	goto IL_5383;
																case 563:
																	goto IL_53c7;
																case 564:
																	goto IL_53e9;
																}
																num = 63;
																num = 39;
																continue;
															}
															num = 18;
															switch (num16)
															{
															default:
																num = 10;
																num = 49;
																switch (num16)
																{
																case 700:
																	goto IL_52a4;
																case 701:
																	goto IL_52c9;
																case 702:
																	goto end_IL_51da;
																}
																num = 21;
																num = 52;
																continue;
															case 600:
																FLD_装备_追加_升天一行风弄舞 += Item_Wear[num12].物品属性_追加升天一行风弄舞;
																num = 1;
																continue;
															case 601:
																FLD_装备_追加_升天二天魔护体 += Item_Wear[num12].物品属性_追加升天二天魔护体;
																num = 31;
																continue;
															case 602:
																FLD_装备_追加_升天三内息行心 += Item_Wear[num12].物品属性_追加升天三内息行心;
																num = 80;
																continue;
															case 603:
																goto IL_52c9;
															case 604:
																break;
																IL_52c9:
																FLD_装备_追加_升天四长虹贯天 += Item_Wear[num12].物品属性_追加升天四长虹贯天;
																num = 59;
																continue;
																IL_52a4:
																FLD_装备_追加_升天三以柔克刚 += Item_Wear[num12].物品属性_追加升天三以柔克刚;
																num = 82;
																continue;
																end_IL_51da:
																break;
															}
															FLD_装备_追加_升天四哀鸿遍野 += Item_Wear[num12].物品属性_追加升天四哀鸿遍野;
															num = 81;
															continue;
															IL_5315:
															FLD_装备_追加_升天一夺命连环 += Item_Wear[num12].物品属性_追加升天夺命连环;
															num = 72;
															continue;
															IL_5383:
															FLD_装备_追加_升天一电光石火 += Item_Wear[num12].物品属性_追加升天电光石火;
															num = 33;
															continue;
															IL_535f:
															FLD_装备_追加_升天四满月狂风 += Item_Wear[num12].物品属性_追加升天四满月狂风;
															num = 2;
															continue;
															IL_53c7:
															FLD_装备_追加_升天一精益求精 += Item_Wear[num12].物品属性_追加升天精益求精;
															num = 65;
															continue;
															IL_53a5:
															FLD_装备_追加_升天四烈日炎炎 += Item_Wear[num12].物品属性_追加升天四烈日炎炎;
															num = 69;
															continue;
															IL_533a:
															FLD_装备_追加_升天四毒蛇出洞 += Item_Wear[num12].物品属性_追加升天四毒蛇出洞;
															num = 37;
															continue;
															IL_53e9:
															FLD_装备_追加_升天四红月狂风 += Item_Wear[num12].物品属性_追加升天四红月狂风;
															num = 78;
														}
														num = 6;
														num = 27;
													}
													finally
													{
														((IDisposable)enumerator).Dispose();
													}
													goto IL_785d;
												case 250:
													num = 705;
													num20 = 705;
													goto IL_6ed1;
												case 440:
													num = 1008;
													num20 = 1008;
													goto IL_6ed1;
												case 602:
													num = 626;
													num20 = 626;
													goto IL_6ed1;
												case 640:
													num = 399;
													num20 = 399;
													goto IL_6ed1;
												case 712:
													num = 1047;
													num20 = 1047;
													goto IL_6ed1;
												case 941:
													num = 183;
													num20 = 183;
													goto IL_6ed1;
												case 987:
													num = 199;
													num20 = 199;
													goto IL_6ed1;
												case 1014:
													num = 641;
													num20 = 641;
													goto IL_6ed1;
												case 1003:
													goto IL_5b5e;
												case 999:
													goto IL_5cb7;
												case 975:
													goto IL_5e13;
												case 969:
													goto IL_5f6c;
												case 847:
													goto IL_6051;
												case 786:
													goto IL_61ad;
												case 757:
													goto IL_62a1;
												case 742:
													goto IL_63bd;
												case 671:
													goto IL_64b0;
												case 664:
													goto IL_65a6;
												case 622:
													goto IL_668c;
												case 325:
													goto IL_6774;
												case 222:
													goto IL_686b;
												case 197:
													goto IL_69b0;
												case 138:
													goto IL_6b18;
												case 124:
													goto IL_6c74;
												case 472:
													goto IL_6d93;
												case 23:
												case 80:
												case 129:
												case 149:
												case 161:
												case 164:
												case 170:
												case 207:
												case 212:
												case 236:
												case 253:
												case 258:
												case 312:
												case 335:
												case 344:
												case 360:
												case 377:
												case 394:
												case 402:
												case 430:
												case 431:
												case 445:
												case 475:
												case 495:
												case 502:
												case 560:
												case 575:
												case 588:
												case 608:
												case 621:
												case 668:
												case 686:
												case 701:
												case 717:
												case 723:
												case 733:
												case 744:
												case 746:
												case 774:
												case 775:
												case 811:
												case 822:
												case 824:
												case 906:
												case 920:
												case 1010:
													goto IL_6ddd;
												case 181:
													goto IL_6ded;
												case 142:
													goto IL_6e11;
												case 347:
													goto IL_6e40;
												case 907:
													goto IL_6e58;
												case 20:
												case 31:
												case 91:
												case 150:
												case 178:
												case 183:
												case 192:
												case 199:
												case 229:
												case 276:
												case 305:
												case 331:
												case 399:
												case 400:
												case 424:
												case 480:
												case 500:
												case 529:
												case 626:
												case 641:
												case 643:
												case 700:
												case 705:
												case 707:
												case 826:
												case 858:
												case 888:
												case 1008:
												case 1047:
													goto IL_6ed1;
												case 828:
													goto IL_6ee5;
												case 631:
													goto IL_6f15;
												case 367:
													goto IL_6f9f;
												case 382:
													goto IL_6faf;
												case 957:
													goto IL_6fea;
												case 416:
													goto IL_7026;
												case 234:
													goto IL_7036;
												case 795:
													goto IL_705e;
												case 1073:
													goto IL_710b;
												case 73:
													goto IL_7115;
												case 883:
													goto IL_713d;
												case 679:
													goto IL_7166;
												case 666:
													goto IL_7176;
												case 600:
													goto IL_719c;
												case 827:
													goto IL_71d9;
												case 589:
													goto IL_71e9;
												case 469:
													goto IL_7206;
												case 3:
													goto IL_722e;
												case 870:
													goto IL_723e;
												case 994:
													goto IL_7261;
												case 43:
													goto IL_727c;
												case 743:
													goto IL_72a6;
												case 426:
													goto IL_72c8;
												case 213:
													goto IL_72ef;
												case 1083:
													goto IL_7309;
												case 512:
													goto IL_7319;
												case 244:
												case 274:
												case 296:
												case 395:
												case 544:
												case 586:
												case 995:
													goto IL_7336;
												case 9:
													goto IL_7346;
												case 97:
													goto IL_7350;
												case 669:
													goto IL_7380;
												case 604:
													goto IL_73af;
												case 162:
													goto IL_73bf;
												case 1103:
													goto IL_73ec;
												case 226:
													goto IL_7447;
												case 76:
													goto IL_7451;
												case 648:
													goto IL_747e;
												case 1040:
													goto IL_74a5;
												case 880:
													goto IL_74b5;
												case 13:
													goto IL_74da;
												case 714:
													goto IL_74ea;
												case 521:
													goto IL_74fa;
												case 736:
													goto IL_7527;
												case 459:
													goto IL_7553;
												case 924:
													goto IL_7563;
												case 927:
													goto IL_759e;
												case 507:
													goto IL_75cf;
												case 98:
													goto IL_75d9;
												case 450:
													goto IL_760d;
												case 1007:
													goto IL_7645;
												case 876:
													goto IL_7655;
												case 96:
													goto IL_7689;
												case 984:
													goto IL_76d3;
												case 483:
													goto IL_76e3;
												case 926:
													goto IL_7717;
												case 676:
													goto IL_7744;
												case 636:
													goto IL_7754;
												case 185:
													goto IL_7788;
												case 158:
													goto IL_7798;
												case 725:
													goto IL_77ab;
												case 728:
													goto IL_77be;
												case 667:
													goto IL_77e5;
												case 113:
													goto IL_781c;
												case 913:
													goto IL_782c;
												case 7:
												case 122:
												case 132:
												case 225:
												case 316:
												case 359:
												case 411:
												case 499:
												case 531:
												case 625:
												case 935:
												case 989:
													goto IL_785d;
												case 872:
													goto IL_7878;
												case 921:
													goto IL_7888;
												case 573:
													goto IL_78b9;
												case 766:
													goto IL_78c9;
												case 1087:
													goto IL_78d9;
												case 595:
													goto IL_790d;
												case 797:
													goto IL_7947;
												case 579:
													goto IL_7957;
												case 501:
												case 803:
													goto IL_798b;
												case 444:
													goto IL_799e;
												case 980:
													goto IL_79ae;
												case 157:
													goto IL_79e2;
												case 160:
													goto IL_7a08;
												case 929:
													goto IL_7a1b;
												case 40:
													goto IL_7a38;
												case 691:
													goto IL_7a6a;
												case 261:
													goto IL_7ac3;
												case 167:
													goto IL_7ad3;
												case 710:
													goto IL_7b00;
												case 425:
													goto IL_7b56;
												case 289:
													goto IL_7b66;
												case 391:
													goto IL_7b98;
												case 238:
													goto IL_7bbf;
												case 630:
													goto IL_7bf1;
												case 598:
													goto IL_7c1f;
												case 357:
													goto IL_7c49;
												case 983:
													goto IL_7c7f;
												case 1035:
													goto IL_7cf0;
												case 545:
												case 1078:
													goto IL_7d15;
												case 146:
													goto IL_7d3c;
												case 448:
													goto IL_7d76;
												case 634:
													goto IL_7d86;
												case 1065:
													goto IL_7db1;
												case 264:
													goto IL_7ee1;
												case 954:
													goto IL_7f0b;
												case 951:
													goto IL_8045;
												case 341:
													goto IL_8096;
												case 269:
													goto IL_80a6;
												case 12:
													goto IL_80ef;
												case 422:
													goto IL_811f;
												case 741:
													goto IL_8145;
												case 1012:
													goto IL_8158;
												case 925:
													goto IL_81a4;
												case 455:
													goto IL_81de;
												case 571:
													goto IL_8204;
												case 515:
													goto IL_823b;
												case 882:
													goto IL_8284;
												case 580:
													goto IL_82bb;
												case 960:
													goto IL_82e1;
												case 992:
													goto IL_82f1;
												case 206:
													goto IL_833a;
												case 456:
													goto IL_836e;
												case 899:
													goto IL_8394;
												case 513:
													goto IL_83a7;
												case 955:
													goto IL_83e3;
												case 850:
													goto IL_8418;
												case 442:
												case 687:
												case 1023:
												case 1056:
												case 1057:
													goto IL_843b;
												case 32:
													goto IL_8445;
												case 809:
													goto IL_847c;
												case 198:
													goto IL_85a9;
												case 168:
													goto IL_860b;
												case 144:
												case 345:
												case 618:
												case 690:
												case 855:
												case 859:
												case 914:
													goto IL_8633;
												case 1052:
													goto IL_86a5;
												case 249:
													goto IL_86c8;
												case 1066:
													goto IL_86d8;
												case 610:
												case 790:
													goto IL_870c;
												case 379:
													goto IL_871c;
												case 1044:
													goto IL_874e;
												case 807:
													goto IL_8773;
												case 549:
													goto IL_87ac;
												case 294:
													goto IL_87cf;
												case 958:
													goto IL_887f;
												case 655:
													goto IL_88c2;
												case 673:
													goto IL_88cf;
												case 518:
													goto IL_8907;
												case 683:
												case 1030:
													goto IL_8932;
												case 917:
													goto IL_8942;
												case 572:
													goto IL_897a;
												case 949:
													goto IL_89b9;
												case 205:
													goto IL_89c9;
												case 375:
													goto IL_8a01;
												case 154:
													goto IL_8a21;
												case 84:
													goto IL_8a2b;
												case 539:
													goto IL_8a59;
												case 89:
													goto IL_8a95;
												case 540:
													goto IL_8acf;
												case 890:
													goto IL_8b07;
												case 140:
													goto IL_8b38;
												case 557:
													goto IL_8b48;
												case 1061:
													goto IL_8b7d;
												case 928:
													goto IL_8b90;
												case 420:
													goto IL_8bf2;
												case 846:
													goto IL_8c24;
												case 110:
													goto IL_8c6b;
												case 467:
													goto IL_8c7b;
												case 85:
												case 313:
												case 439:
												case 688:
													goto IL_8cb0;
												case 896:
													goto IL_8cc3;
												case 607:
													goto IL_8d1f;
												case 597:
													goto IL_8d57;
												case 768:
													goto IL_8d67;
												case 155:
													goto IL_8d77;
												case 1001:
													goto IL_8dae;
												case 937:
													goto IL_8df5;
												case 804:
													goto IL_8e56;
												case 17:
												case 118:
												case 538:
												case 656:
												case 731:
												case 1051:
													goto IL_8e8d;
												case 845:
													goto IL_8ea0;
												case 242:
													goto IL_8eb0;
												case 1055:
													goto IL_8ede;
												case 37:
													goto IL_8ef1;
												case 52:
												case 419:
												case 491:
												case 765:
												case 821:
													goto IL_8f3d;
												case 506:
													goto IL_8f4d;
												case 1041:
													goto IL_8f85;
												case 651:
													goto IL_8fb5;
												case 39:
													goto IL_8fbf;
												case 180:
													goto IL_8ffa;
												case 243:
													goto IL_90ea;
												case 376:
													goto IL_911d;
												case 287:
													goto IL_9155;
												case 684:
													goto IL_9168;
												case 652:
													goto IL_9178;
												case 911:
													goto IL_91b3;
												case 486:
													goto IL_92a3;
												case 750:
													goto IL_92dc;
												case 147:
													goto IL_9311;
												case 63:
													goto IL_943a;
												case 477:
													goto IL_944a;
												case 434:
													goto IL_947f;
												case 702:
													goto IL_94c6;
												case 10:
													goto IL_94f9;
												case 471:
													goto IL_9531;
												case 237:
													goto IL_953e;
												case 427:
													goto IL_954e;
												case 704:
													goto IL_9583;
												case 528:
													goto IL_9593;
												case 479:
													goto IL_95cc;
												case 838:
													goto IL_9604;
												case 905:
													goto IL_9644;
												case 848:
													goto IL_9654;
												case 789:
													goto IL_9683;
												case 51:
													goto IL_9696;
												case 175:
													goto IL_96cf;
												case 254:
													goto IL_9707;
												case 835:
													goto IL_971a;
												case 878:
													goto IL_972a;
												case 605:
													goto IL_975f;
												case 519:
													goto IL_97a6;
												case 791:
													goto IL_97df;
												case 0:
													goto IL_981a;
												case 747:
													goto IL_9903;
												case 865:
													goto IL_9913;
												case 489:
													goto IL_9948;
												case 552:
													goto IL_9994;
												case 117:
												case 169:
												case 290:
												case 405:
												case 520:
												case 734:
												case 784:
													goto IL_99ba;
												case 997:
													goto IL_99ca;
												case 504:
													goto IL_9a02;
												case 449:
													goto IL_9af2;
												case 1067:
													goto IL_9b11;
												case 298:
												case 334:
												case 396:
												case 762:
												case 853:
												case 908:
													goto IL_9b4d;
												case 443:
													goto IL_9b6a;
												case 135:
													goto IL_9b7a;
												case 127:
													goto IL_9bb0;
												case 319:
													goto IL_9be7;
												case 1086:
													goto IL_9c01;
												case 945:
													goto IL_9c47;
												case 773:
													goto IL_9c57;
												case 1045:
													goto IL_9c8b;
												case 259:
													goto IL_9c9b;
												case 304:
													goto IL_9cab;
												case 594:
													goto IL_9cdc;
												case 977:
													goto IL_9d06;
												case 764:
													goto IL_9d29;
												case 857:
													goto IL_9d39;
												case 65:
													goto IL_9d6d;
												case 893:
													goto IL_9dac;
												case 1071:
													goto IL_9dbc;
												case 102:
													goto IL_9dee;
												case 193:
													goto IL_9e06;
												case 1050:
													goto IL_9e29;
												case 19:
													goto IL_9e33;
												case 922:
													goto IL_9e67;
												case 959:
													goto IL_9e77;
												case 894:
													goto IL_9e87;
												case 492:
													goto IL_9ebf;
												case 1019:
													goto IL_9f7c;
												case 211:
													goto IL_9f9f;
												case 794:
													goto IL_9faf;
												case 1029:
													goto IL_9fe3;
												case 484:
													goto IL_a003;
												case 709:
													goto IL_a013;
												case 654:
													goto IL_a045;
												case 615:
													goto IL_a06f;
												case 816:
													goto IL_a092;
												case 889:
													goto IL_a0a2;
												case 1095:
													goto IL_a0d6;
												case 569:
													goto IL_a0f3;
												case 970:
													goto IL_a103;
												case 74:
													goto IL_a135;
												case 756:
													goto IL_a16e;
												case 364:
													goto IL_a191;
												case 988:
													goto IL_a1a1;
												case 263:
													goto IL_a1d5;
												case 217:
													goto IL_a1e5;
												case 614:
													goto IL_a1f5;
												case 585:
													goto IL_a221;
												case 57:
													goto IL_a255;
												case 4:
													goto IL_a270;
												case 536:
													goto IL_a280;
												case 956:
													goto IL_a2c7;
												case 1068:
													goto IL_a2d7;
												case 785:
													goto IL_a303;
												case 46:
													goto IL_a313;
												case 509:
													goto IL_a336;
												case 310:
													goto IL_a346;
												case 1100:
													goto IL_a37a;
												case 208:
													goto IL_a3ae;
												case 1024:
													goto IL_a3be;
												case 647:
													goto IL_a3f0;
												case 1011:
													goto IL_a431;
												case 776:
													goto IL_a454;
												case 49:
													goto IL_a45e;
												case 230:
													goto IL_a492;
												case 1039:
													goto IL_a4a2;
												case 1049:
													goto IL_a4b2;
												case 1013:
													goto IL_a4e3;
												case 874:
													goto IL_a517;
												case 123:
													goto IL_a534;
												case 447:
													goto IL_a544;
												case 446:
													goto IL_a578;
												case 381:
													goto IL_a5a8;
												case 133:
													goto IL_a5b8;
												case 177:
													goto IL_a5ea;
												case 836:
													goto IL_a5fa;
												case 295:
													goto IL_a61d;
												case 38:
													goto IL_a627;
												case 151:
													goto IL_a65b;
												case 933:
													goto IL_a68f;
												case 991:
													goto IL_a69f;
												case 109:
													goto IL_a6d1;
												case 1060:
													goto IL_a6ee;
												case 863:
													goto IL_a711;
												case 130:
													goto IL_a721;
												case 421:
													goto IL_a755;
												case 414:
													goto IL_a765;
												case 464:
													goto IL_a775;
												case 1004:
													goto IL_a7a1;
												case 15:
													goto IL_a7d5;
												case 781:
													goto IL_a7f8;
												case 584:
													goto IL_a808;
												case 461:
													goto IL_a84f;
												case 833:
													goto IL_a85f;
												case 663:
													goto IL_a891;
												case 910:
													goto IL_a8a1;
												case 494:
													goto IL_a8c4;
												case 554:
													goto IL_a8d4;
												case 245:
													goto IL_a908;
												case 974:
													goto IL_a93c;
												case 685:
													goto IL_a94c;
												case 232:
													goto IL_a97e;
												case 869:
													goto IL_a9b1;
												case 770:
													goto IL_a9d4;
												case 530:
													goto IL_a9e4;
												case 436:
													goto IL_aa18;
												case 368:
													goto IL_aa22;
												case 752:
													goto IL_aa32;
												case 11:
													goto IL_aa64;
												case 496:
													goto IL_aa98;
												case 406:
													goto IL_aabb;
												case 286:
													goto IL_aacb;
												case 535:
													goto IL_aaf4;
												case 1:
													goto IL_ab01;
												case 106:
													goto IL_ab0b;
												case 1098:
													goto IL_ab3d;
												case 1059:
													goto IL_ab4d;
												case 28:
													goto IL_ab6a;
												case 769:
													goto IL_ab7a;
												case 511:
													goto IL_abae;
												case 616:
													goto IL_abe2;
												case 202:
													goto IL_abf2;
												case 21:
													goto IL_ac23;
												case 903:
													goto IL_ac36;
												case 156:
													goto IL_ac59;
												case 203:
													goto IL_ac69;
												case 898:
													goto IL_ac9d;
												case 283:
													goto IL_acad;
												case 476:
													goto IL_acbd;
												case 1021:
													goto IL_acef;
												case 485:
													goto IL_ad23;
												case 410:
													goto IL_ad46;
												case 337:
													goto IL_ad56;
												case 1080:
													goto IL_ad84;
												case 68:
													goto IL_adbf;
												case 713:
													goto IL_adcf;
												case 200:
													goto IL_ae01;
												case 609:
													goto IL_ae11;
												case 297:
													goto IL_ae34;
												case 715:
													goto IL_ae44;
												case 163:
													goto IL_ae78;
												case 681:
													goto IL_aeac;
												case 708:
													goto IL_aebc;
												case 53:
													goto IL_aeee;
												case 392:
													goto IL_af2d;
												case 281:
													goto IL_af50;
												case 730:
													goto IL_af60;
												case 188:
													goto IL_af94;
												case 1002:
													goto IL_afa4;
												case 115:
													goto IL_afae;
												case 216:
													goto IL_afda;
												case 120:
													goto IL_b00e;
												case 897:
													goto IL_b031;
												case 783:
													goto IL_b041;
												case 819:
													goto IL_b075;
												case 435:
													goto IL_b0a0;
												case 62:
													goto IL_b0aa;
												case 1000:
													goto IL_b0dc;
												case 228:
													goto IL_b0ec;
												case 1020:
													goto IL_b10f;
												case 613:
													goto IL_b11f;
												case 900:
													goto IL_b153;
												case 796:
													goto IL_b187;
												case 912:
													goto IL_b197;
												case 104:
													goto IL_b1d6;
												case 532:
													goto IL_b1f9;
												case 517:
													goto IL_b209;
												case 885:
													goto IL_b23d;
												case 961:
													goto IL_b24d;
												case 338:
													goto IL_b25d;
												case 767:
													goto IL_b28f;
												case 503:
													goto IL_b2c3;
												case 195:
													goto IL_b2e6;
												case 1028:
													goto IL_b2f6;
												case 441:
													goto IL_b32a;
												case 462:
													goto IL_b369;
												case 942:
													goto IL_b379;
												case 1070:
													goto IL_b3a4;
												case 55:
													goto IL_b3b4;
												case 680:
													goto IL_b3d7;
												case 962:
													goto IL_b3e7;
												case 547:
													goto IL_b41b;
												case 355:
													goto IL_b44f;
												case 61:
													goto IL_b459;
												case 432:
													goto IL_b485;
												case 119:
													goto IL_b4c4;
												case 901:
													goto IL_b4e7;
												case 339:
													goto IL_b4f7;
												case 1017:
													goto IL_b525;
												case 105:
													goto IL_b535;
												case 722:
													goto IL_b545;
												case 735:
													goto IL_b577;
												case 934:
													goto IL_b5a7;
												case 1093:
													goto IL_b5ca;
												case 174:
													goto IL_b5da;
												case 754:
													goto IL_b60e;
												case 309:
													goto IL_b621;
												case 698:
													goto IL_b631;
												case 564:
													goto IL_b663;
												case 965:
													goto IL_b673;
												case 678:
													goto IL_b696;
												case 251:
													goto IL_b6a6;
												case 303:
													goto IL_b6da;
												case 141:
													goto IL_b719;
												case 408:
													goto IL_b729;
												case 537:
													goto IL_b75b;
												case 412:
													goto IL_b797;
												case 66:
													goto IL_b7b4;
												case 904:
													goto IL_b7c4;
												case 645:
													goto IL_b7f2;
												case 95:
													goto IL_b81d;
												case 944:
													goto IL_b82d;
												case 332:
													goto IL_b898;
												case 252:
													goto IL_b8bb;
												case 343:
													goto IL_b8cb;
												case 350:
													goto IL_b90f;
												case 2:
													goto IL_b917;
												case 832:
													goto IL_b949;
												case 760:
													goto IL_b95c;
												case 267:
													goto IL_b97f;
												case 508:
													goto IL_b98f;
												case 996:
													goto IL_b9d3;
												case 372:
													goto IL_b9e3;
												case 1025:
													goto IL_ba15;
												case 556:
													goto IL_ba45;
												case 275:
													goto IL_ba68;
												case 25:
													goto IL_ba72;
												case 437:
													goto IL_baa6;
												case 830:
													goto IL_bac3;
												case 1022:
													goto IL_bad3;
												case 761:
													goto IL_bafe;
												case 99:
													goto IL_bb0e;
												case 401:
													goto IL_bb31;
												case 909:
													goto IL_bb41;
												case 318:
													goto IL_bb75;
												case 352:
													goto IL_bbb4;
												case 1033:
													goto IL_bbc4;
												case 354:
													goto IL_bbf6;
												case 840:
													goto IL_bc13;
												case 867:
													goto IL_bc36;
												case 777:
													goto IL_bc46;
												case 1058:
													goto IL_bc7a;
												case 543:
													goto IL_bcab;
												case 703:
													goto IL_bcbb;
												case 452:
													goto IL_bcfd;
												case 41:
													goto IL_bd1a;
												case 165:
													goto IL_bd2a;
												case 340:
													goto IL_bd5e;
												case 940:
													goto IL_bd8e;
												case 466:
													goto IL_bd9e;
												case 720:
													goto IL_bde3;
												case 868:
													goto IL_be06;
												case 806:
													goto IL_be16;
												case 1096:
													goto IL_be44;
												case 24:
													goto IL_be54;
												case 1076:
													goto IL_be64;
												case 260:
													goto IL_be96;
												case 1085:
													goto IL_bed2;
												case 1101:
													goto IL_bef5;
												case 873:
													goto IL_bf05;
												case 255:
													goto IL_bf39;
												case 737:
													goto IL_bf78;
												case 982:
													goto IL_bf88;
												case 628:
													goto IL_bfba;
												case 884:
													goto IL_bff4;
												case 322:
													goto IL_c017;
												case 562:
													goto IL_c027;
												case 592:
													goto IL_c05b;
												case 336:
													goto IL_c085;
												case 771:
													goto IL_c095;
												case 473:
													goto IL_c0c7;
												case 390:
													goto IL_c0da;
												case 1046:
													goto IL_c0fd;
												case 1015:
													goto IL_c10d;
												case 94:
													goto IL_c141;
												case 1074:
													goto IL_c160;
												case 727:
													goto IL_c170;
												case 524:
													goto IL_c1a2;
												case 726:
													goto IL_c1b5;
												case 481:
													goto IL_c1d8;
												case 221:
													goto IL_c1e8;
												case 677:
												case 706:
												case 887:
												case 946:
													goto IL_c23c;
												case 829:
													goto IL_c24d;
												case 60:
													goto IL_c26f;
												case 214:
													goto IL_c377;
												case 279:
													goto IL_c3a8;
												case 176:
												case 284:
												case 358:
												case 454:
												case 490:
												case 695:
												case 755:
												case 763:
												case 802:
												case 963:
													goto IL_c3ed;
												case 623:
													goto IL_c3fe;
												case 542:
													goto IL_c40e;
												case 69:
													goto IL_c43e;
												case 308:
													goto IL_c46e;
												case 247:
													goto IL_c47e;
												case 1099:
													goto IL_c4b8;
												case 759:
													goto IL_c4f2;
												case 1062:
													goto IL_c502;
												case 415:
													goto IL_c533;
												case 627:
													goto IL_c56a;
												case 938:
													goto IL_c58d;
												case 1036:
													goto IL_c5b0;
												case 866:
													goto IL_c5ea;
												case 108:
													goto IL_c654;
												case 45:
													goto IL_c68e;
												case 716:
													goto IL_c6c8;
												case 646:
													goto IL_c6d8;
												case 273:
													goto IL_c715;
												}
												break;
												IL_6c74:
												switch (num18)
												{
												default:
													num = 87;
													break;
												case 2:
													FLD_装备_追加_防御 += 20;
													num = 149;
													break;
												case 3:
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													num = 23;
													break;
												case 4:
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													num = 475;
													break;
												case 5:
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													FLD_装备_追加_气功_8 += 2.0;
													num = 608;
													break;
												}
												continue;
												IL_6b18:
												switch (num18)
												{
												default:
													num = 220;
													break;
												case 2:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_回避 += 20;
													num = 588;
													break;
												case 3:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													num = 775;
													break;
												case 4:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													num = 701;
													break;
												case 5:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													FLD_装备_追加_气功_9 += 2.0;
													num = 335;
													break;
												}
												continue;
												IL_69b0:
												switch (num18)
												{
												default:
													num = 482;
													break;
												case 2:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_MP += 200;
													num = 495;
													break;
												case 3:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_MP += 200;
													FLD_装备_追加_气功_6 += 2.0;
													num = 207;
													break;
												case 4:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_MP += 200;
													FLD_装备_追加_气功_6 += 2.0;
													FLD_装备_追加_气功++;
													num = 668;
													break;
												case 5:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_MP += 200;
													FLD_装备_追加_气功_6 += 2.0;
													FLD_装备_追加_气功++;
													FLD_装备_追加_气功_8 += 2.0;
													num = 744;
													break;
												}
												continue;
												IL_686b:
												switch (num18)
												{
												default:
													num = 262;
													break;
												case 2:
													FLD_装备_追加_HP += 100;
													FLD_装备_追加_防御 += 10;
													num = 312;
													break;
												case 3:
													FLD_装备_追加_HP += 100;
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_气功_2 += 2.0;
													num = 445;
													break;
												case 4:
													FLD_装备_追加_HP += 100;
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_气功_2 += 2.0;
													FLD_装备_追加_气功++;
													num = 502;
													break;
												case 5:
													FLD_装备_追加_HP += 100;
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_气功_2 += 2.0;
													FLD_装备_追加_气功++;
													num = 212;
													break;
												}
												continue;
												IL_6774:
												switch (num19)
												{
												default:
													num = 712;
													break;
												case 4:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													num = 480;
													break;
												case 5:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_HP += 500;
													FLD_装备_追加_MP += 1000;
													num = 150;
													break;
												case 6:
													FLD_装备_追加_防御 += 90;
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_HP += 500;
													FLD_装备_追加_MP += 1000;
													num = 400;
													break;
												}
												continue;
												IL_668c:
												switch (num19)
												{
												default:
													num = 250;
													break;
												case 4:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													num = 826;
													break;
												case 5:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_HP += 500;
													num = 700;
													break;
												case 6:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_HP += 500;
													FLD_装备_武功攻击力增加百分比 += 0.2;
													num = 424;
													break;
												}
												continue;
												IL_65a6:
												switch (num19)
												{
												default:
													num = 440;
													break;
												case 4:
													FLD_装备_追加_防御 += 40;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													num = 529;
													break;
												case 5:
													FLD_装备_追加_防御 += 40;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													FLD_装备_追加_HP += 500;
													num = 178;
													break;
												case 6:
													FLD_装备_追加_防御 += 90;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													FLD_装备_追加_HP += 500;
													num = 888;
													break;
												}
												continue;
												IL_64b0:
												switch (num19)
												{
												default:
													num = 1014;
													break;
												case 4:
													FLD_装备_追加_防御 += 40;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													num = 305;
													break;
												case 5:
													FLD_装备_追加_防御 += 40;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													FLD_装备_追加_HP += 500;
													num = 229;
													break;
												case 6:
													FLD_装备_追加_防御 += 40;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													FLD_装备_追加_HP += 500;
													FLD_装备_追加_攻击 += 50;
													num = 858;
													break;
												}
												continue;
												IL_63bd:
												switch (num19)
												{
												default:
													num = 602;
													break;
												case 4:
													FLD_装备_追加_防御 += 40;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													num = 91;
													break;
												case 5:
													FLD_装备_追加_防御 += 40;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													FLD_装备_追加_HP += 500;
													num = 643;
													break;
												case 6:
													FLD_装备_追加_防御 += 40;
													FLD_装备_武功攻击力增加百分比 += 0.1;
													FLD_装备_追加_HP += 500;
													FLD_装备_追加_攻击 += 50;
													num = 192;
													break;
												}
												continue;
												IL_62a1:
												switch (num18)
												{
												default:
													num = 778;
													break;
												case 2:
													FLD_装备_追加_防御 += 20;
													num = 360;
													break;
												case 3:
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													num = 822;
													break;
												case 4:
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													num = 129;
													break;
												case 5:
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													FLD_装备_追加_气功_10 += 2.0;
													num = 774;
													break;
												}
												continue;
												IL_61ad:
												switch (num19)
												{
												default:
													num = 941;
													break;
												case 4:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													num = 276;
													break;
												case 5:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_HP += 500;
													FLD_装备_追加_MP += 1000;
													num = 31;
													break;
												case 6:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_HP += 500;
													FLD_装备_追加_MP += 1000;
													FLD_装备_追加_攻击 += 60;
													num = 500;
													break;
												}
												continue;
												IL_6051:
												switch (num18)
												{
												default:
													num = 1091;
													break;
												case 2:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_回避 += 20;
													num = 686;
													break;
												case 3:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													num = 746;
													break;
												case 4:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													num = 344;
													break;
												case 5:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													FLD_装备_追加_气功_6 += 2.0;
													num = 717;
													break;
												}
												continue;
												IL_5f6c:
												switch (num19)
												{
												default:
													num = 987;
													break;
												case 4:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													num = 707;
													break;
												case 5:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_HP += 500;
													num = 331;
													break;
												case 6:
													FLD_装备_追加_防御 += 40;
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_HP += 500;
													FLD_装备_武功攻击力增加百分比 += 0.2;
													num = 20;
													break;
												}
												continue;
												IL_5e13:
												switch (num18)
												{
												default:
													num = 233;
													break;
												case 2:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_回避 += 20;
													num = 431;
													break;
												case 3:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													num = 80;
													break;
												case 4:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													num = 430;
													break;
												case 5:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_回避 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													FLD_装备_追加_气功_8 += 2.0;
													num = 377;
													break;
												}
												continue;
												IL_5cb7:
												switch (num18)
												{
												default:
													num = 751;
													break;
												case 2:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_防御 += 20;
													num = 723;
													break;
												case 3:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													num = 402;
													break;
												case 4:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													num = 1010;
													break;
												case 5:
													FLD_装备_追加_攻击 += 10;
													FLD_装备_追加_防御 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													FLD_装备_追加_气功_6 += 2.0;
													num = 824;
													break;
												}
												continue;
												IL_5b5e:
												switch (num18)
												{
												default:
													num = 59;
													break;
												case 2:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_命中 += 20;
													num = 575;
													break;
												case 3:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_命中 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													num = 811;
													break;
												case 4:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_命中 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													num = 164;
													break;
												case 5:
													FLD_装备_追加_防御 += 10;
													FLD_装备_追加_命中 += 20;
													FLD_装备_追加_气功_0 += 2.0;
													FLD_装备_追加_气功++;
													FLD_装备_追加_气功_5 += 2.0;
													num = 906;
													break;
												}
											}
											break;
											IL_6ee5:
											if (Item_Wear[num12].Get物品ID != 0)
											{
												num = 367;
												num20 = 367;
												goto IL_6f9f;
											}
											goto IL_785d;
											IL_6fea:
											人物追加战力 += Item_Wear[num12].FLD_强化数量 * 2;
											num4 = Item_Wear[num12].FLD_强化数量;
											num = 795;
											num20 = 795;
											goto IL_705e;
											IL_6f9f:
											num = 382;
											num20 = 382;
											goto IL_6faf;
											IL_6faf:
											if (World.Itme.TryGetValue(Buffer.ToInt32(Item_Wear[num12].物品ID, 0), out value))
											{
												num = 416;
												num20 = 416;
												goto IL_7026;
											}
											goto IL_785d;
											IL_705e:
											switch (num4)
											{
											default:
												num = 478;
												break;
											case 6:
												FLD_装备_追加_HP += 10;
												num = 995;
												break;
											case 7:
												FLD_装备_追加_HP += 20;
												num = 274;
												break;
											case 8:
												FLD_装备_追加_HP += 30;
												num = 586;
												break;
											case 9:
												FLD_装备_追加_HP += 40;
												num = 395;
												break;
											case 10:
												FLD_装备_追加_HP += 60;
												num = 296;
												break;
											}
											goto IL_6d86;
											IL_7026:
											num = 234;
											num20 = 234;
											goto IL_7036;
											IL_7036:
											if (value.FLD_RESIDE2 == 0)
											{
												num = 1073;
												num20 = 1073;
												goto IL_710b;
											}
											goto IL_71d9;
											IL_aa64:
											if (num23 != 801200001)
											{
												num = 1098;
												num20 = 1098;
												goto IL_ab3d;
											}
											goto IL_b85f;
											IL_710b:
											num = 73;
											num20 = 73;
											goto IL_7115;
											IL_7115:
											if (Player_Job != 4)
											{
												num = 679;
												num20 = 679;
												goto IL_7166;
											}
											goto IL_71d9;
											IL_719c:
											人物追加战力 += Item_Wear[num12].FLD_强化数量 * 3;
											FLD_装备_追加_HP += 60;
											num = 469;
											num20 = 469;
											goto IL_7206;
											IL_7166:
											num = 666;
											num20 = 666;
											goto IL_7176;
											IL_7176:
											if (Player_Job == 11)
											{
												num = 827;
												num20 = 827;
												goto IL_71d9;
											}
											goto IL_785d;
											IL_7206:
											if (num15 > 900104)
											{
												num = 426;
												num20 = 426;
												goto IL_72c8;
											}
											goto IL_7336;
											IL_71d9:
											num = 589;
											num20 = 589;
											goto IL_71e9;
											IL_71e9:
											if (value.FLD_NJ > 0)
											{
												num = 3;
												num20 = 3;
												goto IL_722e;
											}
											goto IL_7296;
											IL_ab3d:
											num = 511;
											num20 = 511;
											goto IL_abae;
											IL_722e:
											num = 870;
											num20 = 870;
											goto IL_723e;
											IL_723e:
											if (Item_Wear[num12].FLD_FJ_NJ > 0)
											{
												goto IL_7296;
											}
											num = 43;
											num20 = 43;
											goto IL_727c;
											IL_72c8:
											FLD_装备_武功攻击力增加百分比 += 0.1;
											num = 544;
											num20 = 544;
											goto IL_7336;
											IL_727c:
											Item_Wear[num12].FLD_FJ_NJ = 0;
											num = 7;
											num20 = 7;
											goto IL_785d;
											IL_7296:
											num = 743;
											num20 = 743;
											goto IL_72a6;
											IL_72a6:
											if (value.FLD_NJ > 0)
											{
												num = 213;
												num20 = 213;
												goto IL_72ef;
											}
											goto IL_7309;
											IL_7336:
											num = 669;
											num20 = 669;
											goto IL_7380;
											IL_72ef:
											num19++;
											num = 1083;
											num20 = 1083;
											goto IL_7309;
											IL_7309:
											num = 512;
											num20 = 512;
											goto IL_7319;
											IL_7319:
											if (value.FLD_RESIDE2 == 14)
											{
												num = 9;
												num20 = 9;
												goto IL_7346;
											}
											goto IL_73af;
											IL_7380:
											if (Item_Wear[num12].FLD_RESIDE2 == 7)
											{
												num = 648;
												num20 = 648;
												goto IL_747e;
											}
											goto IL_74da;
											IL_7346:
											num = 97;
											num20 = 97;
											goto IL_7350;
											IL_7350:
											if (检查门甲条件((int)Item_Wear[num12].Get物品ID))
											{
												num = 604;
												num20 = 604;
												goto IL_73af;
											}
											goto IL_785d;
											IL_abae:
											if (num23 != 101220001)
											{
												num = 898;
												num20 = 898;
												goto IL_ac9d;
											}
											goto IL_b85f;
											IL_73af:
											num = 162;
											num20 = 162;
											goto IL_73bf;
											IL_73bf:
											if (Player_Level >= value.FLD_LEVEL)
											{
												num = 226;
												num20 = 226;
												goto IL_7447;
											}
											goto IL_785d;
											IL_747e:
											FLD_装备_追加_防御 += Item_Wear[num12].FLD_强化数量 * 3;
											num = 13;
											num20 = 13;
											goto IL_74da;
											IL_7447:
											num = 76;
											num20 = 76;
											goto IL_7451;
											IL_7451:
											if (Player_Job_leve >= value.FLD_JOB_LEVEL)
											{
												num = 1040;
												num20 = 1040;
												goto IL_74a5;
											}
											goto IL_785d;
											IL_74da:
											num = 736;
											num20 = 736;
											goto IL_7527;
											IL_74a5:
											num = 880;
											num20 = 880;
											goto IL_74b5;
											IL_74b5:
											if (value.FLD_RESIDE1 != 0)
											{
												num = 714;
												num20 = 714;
												goto IL_74ea;
											}
											goto IL_7ac3;
											IL_7527:
											if (Item_Wear[num12].FLD_RESIDE2 == 8)
											{
												num = 927;
												num20 = 927;
												goto IL_759e;
											}
											goto IL_77ab;
											IL_74ea:
											num = 521;
											num20 = 521;
											goto IL_74fa;
											IL_74fa:
											if (value.FLD_RESIDE2 == 13)
											{
												num = 459;
												num20 = 459;
												goto IL_7553;
											}
											num = 40;
											num20 = 40;
											goto IL_7a38;
											IL_9683:
											num = 605;
											num20 = 605;
											goto IL_975f;
											IL_7553:
											num = 924;
											num20 = 924;
											goto IL_7563;
											IL_7563:
											if (Player_Job == 11)
											{
												num = 507;
												num20 = 507;
												goto IL_75cf;
											}
											num = 728;
											num20 = 728;
											goto IL_77be;
											IL_77ab:
											num = 450;
											num20 = 450;
											goto IL_760d;
											IL_75cf:
											num = 98;
											num20 = 98;
											goto IL_75d9;
											IL_75d9:
											if (value.FLD_PID != 1000000992)
											{
												num = 1007;
												num20 = 1007;
												goto IL_7645;
											}
											goto IL_785d;
											IL_ac9d:
											num = 1021;
											num20 = 1021;
											goto IL_acef;
											IL_7645:
											num = 876;
											num20 = 876;
											goto IL_7655;
											IL_7655:
											if (value.FLD_PID != 1000000993)
											{
												num = 984;
												num20 = 984;
												goto IL_76d3;
											}
											goto IL_785d;
											IL_7717:
											FLD_装备_追加_攻击 += Item_Wear[num12].FLD_强化数量 * 5;
											num = 185;
											num20 = 185;
											goto IL_7788;
											IL_76d3:
											num = 483;
											num20 = 483;
											goto IL_76e3;
											IL_76e3:
											if (value.FLD_PID != 1000000994)
											{
												num = 676;
												num20 = 676;
												goto IL_7744;
											}
											goto IL_785d;
											IL_7788:
											num = 667;
											num20 = 667;
											goto IL_77e5;
											IL_7744:
											num = 636;
											num20 = 636;
											goto IL_7754;
											IL_7754:
											if (value.FLD_PID != 1000000995)
											{
												goto IL_7ac3;
											}
											num = 158;
											num20 = 158;
											goto IL_7798;
											IL_77e5:
											if (Item_Wear[num12].FLD_强化数量 > 5)
											{
												num = 573;
												num20 = 573;
												goto IL_78b9;
											}
											goto IL_7d15;
											IL_7798:
											num = 316;
											num20 = 316;
											goto IL_785d;
											IL_760d:
											if (Item_Wear[num12].FLD_RESIDE2 == 10)
											{
												num = 926;
												num20 = 926;
												goto IL_7717;
											}
											goto IL_7788;
											IL_77be:
											if (Player_Job == 4)
											{
												num = 113;
												num20 = 113;
												goto IL_781c;
											}
											goto IL_7ac3;
											IL_acef:
											if (num23 != 201220001)
											{
												num = 200;
												num20 = 200;
												goto IL_ae01;
											}
											goto IL_b85f;
											IL_781c:
											num = 913;
											num20 = 913;
											goto IL_782c;
											IL_782c:
											if (value.FLD_PID != 1000001536)
											{
												num = 872;
												num20 = 872;
												goto IL_7878;
											}
											goto IL_785d;
											IL_78b9:
											num = 595;
											num20 = 595;
											goto IL_790d;
											IL_7878:
											num = 921;
											num20 = 921;
											goto IL_7888;
											IL_7888:
											if (value.FLD_PID != 1000001537)
											{
												num = 766;
												num20 = 766;
												goto IL_78c9;
											}
											goto IL_785d;
											IL_790d:
											if (Item_Wear[num12].FLD_RESIDE2 != 6)
											{
												num = 157;
												num20 = 157;
												goto IL_79e2;
											}
											goto IL_7d15;
											IL_78c9:
											num = 1087;
											num20 = 1087;
											goto IL_78d9;
											IL_78d9:
											if (value.FLD_PID != 1000001538)
											{
												num = 797;
												num20 = 797;
												goto IL_7947;
											}
											goto IL_785d;
											IL_8145:
											num = 882;
											num20 = 882;
											goto IL_8284;
											IL_7947:
											num = 579;
											num20 = 579;
											goto IL_7957;
											IL_7957:
											if (value.FLD_PID != 1000001539)
											{
												num = 444;
												num20 = 444;
												goto IL_799e;
											}
											goto IL_785d;
											IL_79e2:
											num13 = Item_Wear[num12].FLD_强化数量 + FLD_装备_追加_防具_强化;
											num = 691;
											num20 = 691;
											goto IL_7a6a;
											IL_799e:
											num = 980;
											num20 = 980;
											goto IL_79ae;
											IL_79ae:
											if (value.FLD_PID != 1000001540)
											{
												goto IL_7ac3;
											}
											num = 160;
											num20 = 160;
											goto IL_7a08;
											IL_7a6a:
											if (Item_Wear[num12].FLD_LEVEL < 60)
											{
												num = 391;
												num20 = 391;
												goto IL_7b98;
											}
											减免对方伤害 += (num13 - 5) * 5;
											num = 1078;
											num20 = 1078;
											goto IL_7d15;
											IL_7a08:
											num = 989;
											num20 = 989;
											goto IL_785d;
											IL_759e:
											FLD_装备_追加_HP += Item_Wear[num12].FLD_强化数量 * 10;
											num = 725;
											num20 = 725;
											goto IL_77ab;
											IL_7a38:
											if (value.FLD_RESIDE1 == Player_Job)
											{
												num = 261;
												num20 = 261;
												goto IL_7ac3;
											}
											goto IL_785d;
											IL_ae01:
											num = 163;
											num20 = 163;
											goto IL_ae78;
											IL_7ac3:
											num = 167;
											num20 = 167;
											goto IL_7ad3;
											IL_7ad3:
											if (value.FLD_SEX != 0)
											{
												num = 425;
												num20 = 425;
												goto IL_7b56;
											}
											goto IL_7bbf;
											IL_7b98:
											FLD_装备_追加_HP += (num13 - 5) * 5;
											num = 545;
											num20 = 545;
											goto IL_7d15;
											IL_7b56:
											num = 289;
											num20 = 289;
											goto IL_7b66;
											IL_7b66:
											if (Player_Sex == value.FLD_SEX)
											{
												num = 238;
												num20 = 238;
												goto IL_7bbf;
											}
											goto IL_785d;
											IL_ae78:
											if (num23 != 301220001)
											{
												num = 188;
												num20 = 188;
												goto IL_af94;
											}
											goto IL_b85f;
											IL_7bbf:
											FLD_装备_追加_觉醒 = 0;
											Item_Wear[num12].得到物品属性方法(FLD_装备_追加_防具_强化, 触发属性提升);
											num = 630;
											num20 = 630;
											goto IL_7bf1;
											IL_7bf1:
											if (value.FLD_PID == 700022)
											{
												num = 357;
												num20 = 357;
												goto IL_7c49;
											}
											goto IL_7c7f;
											IL_7d15:
											num27 = Item_Wear[num12].FLD_强化数量;
											num28 = value.FLD_RESIDE2;
											num = 1065;
											num20 = 1065;
											goto IL_7db1;
											IL_7c49:
											Item_Wear[num12].FLD_MAGIC1 = 70000013;
											Item_Wear[num12].FLD_MAGIC2 = 10000040;
											num = 983;
											num20 = 983;
											goto IL_7c7f;
											IL_7c7f:
											FLD_装备_追加_攻击 += (Item_Wear[num12].物品攻击力 + Item_Wear[num12].物品攻击力MAX) / 2;
											FLD_装备_追加_防御 += Item_Wear[num12].物品防御力;
											FLD_装备_追加_防御New += Item_Wear[num12].物品防御力New;
											num = 1035;
											num20 = 1035;
											goto IL_7cf0;
											IL_7cf0:
											if (num12 == 3)
											{
												num = 146;
												num20 = 146;
												goto IL_7d3c;
											}
											goto IL_7d76;
											IL_7db1:
											switch (num28)
											{
											case 3:
											case 7:
											case 9:
											case 11:
											case 13:
												break;
											case 12:
											case 14:
												goto IL_7e37;
											case 4:
												goto IL_807d;
											case 6:
												goto IL_a2b4;
											case 8:
												goto IL_a83c;
											default:
												goto IL_b8ff;
											case 1:
												goto IL_b9c3;
											case 2:
											case 5:
												goto IL_bced;
											case 10:
												goto IL_bdd0;
											}
											goto IL_785d;
											IL_7d3c:
											武器攻击力 += (Item_Wear[num12].物品攻击力New + Item_Wear[num12].物品攻击力MaxNew) / 2;
											num = 448;
											num20 = 448;
											goto IL_7d76;
											IL_7d76:
											num = 634;
											num20 = 634;
											goto IL_7d86;
											IL_7d86:
											if (num12 == 0)
											{
												num = 264;
												num20 = 264;
												goto IL_7ee1;
											}
											goto IL_7f0b;
											IL_bdd0:
											num = 255;
											num20 = 255;
											goto IL_bf39;
											IL_7ee1:
											衣服防御力 += Item_Wear[num12].物品防御力New;
											num = 954;
											num20 = 954;
											goto IL_7f0b;
											IL_7f0b:
											FLD_装备_追加_降低百分比攻击 += Item_Wear[num12].物品属性_降低百分比攻击;
											FLD_装备_追加_降低百分比防御 += Item_Wear[num12].物品属性_降低百分比防御;
											FLD_装备_追加_愤怒 += Item_Wear[num12].物品属性_愤怒值增加;
											FLD_装备_追加_初始化愤怒概率百分比 += Item_Wear[num12].物品属性_初始化愤怒概率百分比;
											FLD_装备_追加_中毒概率百分比 += Item_Wear[num12].物品属性_追加中毒几率百分比;
											FLD_装备_追加_命中 += Item_Wear[num12].物品属性_命中率增加;
											FLD_装备_追加_命中百分比 += Item_Wear[num12].物品属性_增加百分比命中;
											FLD_装备_追加_回避 += Item_Wear[num12].物品属性_回避率增加;
											FLD_装备_追加_回避百分比 += Item_Wear[num12].物品属性_增加百分比回避;
											FLD_装备_追加_伤害值 += Item_Wear[num12].物品属性_追加伤害值;
											FLD_装备_降低_伤害值 += Item_Wear[num12].物品属性_降低伤害值;
											num = 951;
											num20 = 951;
											goto IL_8045;
											IL_8045:
											if (判断PVP装备强化((int)Item_Wear[num12].Get物品ID))
											{
												num = 341;
												num20 = 341;
												goto IL_8096;
											}
											goto IL_843b;
											IL_bf39:
											if (Item_Wear[num12].Get物品ID != 1700500)
											{
												num = 473;
												num20 = 473;
												goto IL_c0c7;
											}
											goto IL_7a1b;
											IL_8096:
											num = 269;
											num20 = 269;
											goto IL_80a6;
											IL_80a6:
											if (Item_Wear[0].物品属性强 + FLD_装备_追加_防具_强化 >= 13)
											{
												num = 422;
												num20 = 422;
												goto IL_811f;
											}
											num = 1012;
											num20 = 1012;
											goto IL_8158;
											IL_8284:
											if (Item_Wear[num12].物品属性阶段类型 != 0)
											{
												num = 655;
												num20 = 655;
												goto IL_88c2;
											}
											goto IL_8e8d;
											IL_811f:
											FLD_装备_追加_HP += 260;
											num = 1023;
											num20 = 1023;
											goto IL_843b;
											IL_c0c7:
											num = 964;
											num20 = 964;
											goto IL_0a2e;
											IL_8158:
											if (Item_Wear[4].物品属性强 + FLD_装备_追加_防具_强化 >= 13)
											{
												num = 455;
												num20 = 455;
												goto IL_81de;
											}
											num = 515;
											num20 = 515;
											goto IL_823b;
											IL_0a2e:
											if (Item_Wear[num12].Get物品ID == 1720500)
											{
												num = 929;
												num20 = 929;
												goto IL_7a1b;
											}
											goto IL_785d;
											IL_81de:
											FLD_装备_追加_HP += 260;
											num = 442;
											num20 = 442;
											goto IL_843b;
											IL_af94:
											num = 216;
											num20 = 216;
											goto IL_afda;
											IL_823b:
											if (Item_Wear[1].物品属性强 + FLD_装备_追加_防具_强化 >= 13)
											{
												num = 580;
												num20 = 580;
												goto IL_82bb;
											}
											num = 992;
											num20 = 992;
											goto IL_82f1;
											IL_7a1b:
											num17++;
											num = 359;
											num20 = 359;
											goto IL_785d;
											IL_82bb:
											FLD_装备_追加_HP += 260;
											num = 1056;
											num20 = 1056;
											goto IL_843b;
											IL_bced:
											num = 340;
											num20 = 340;
											goto IL_bd5e;
											IL_82f1:
											if (Item_Wear[2].物品属性强 + FLD_装备_追加_防具_强化 >= 13)
											{
												num = 456;
												num20 = 456;
												goto IL_836e;
											}
											num = 513;
											num20 = 513;
											goto IL_83a7;
											IL_bd5e:
											if (FLD_装备_追加_防具_强化 > 0)
											{
												num = 1096;
												num20 = 1096;
												goto IL_be44;
											}
											goto IL_8cb0;
											IL_836e:
											FLD_装备_追加_HP += 260;
											num = 687;
											num20 = 687;
											goto IL_843b;
											IL_afda:
											if (num23 != 401220001)
											{
												num = 1000;
												num20 = 1000;
												goto IL_b0dc;
											}
											goto IL_b85f;
											IL_83a7:
											if (Item_Wear[5].物品属性强 + FLD_装备_追加_防具_强化 >= 13)
											{
												num = 850;
												num20 = 850;
												goto IL_8418;
											}
											goto IL_843b;
											IL_be44:
											num = 260;
											num20 = 260;
											goto IL_be96;
											IL_8418:
											FLD_装备_追加_HP += 260;
											num = 1057;
											num20 = 1057;
											goto IL_843b;
											IL_843b:
											num = 32;
											num20 = 32;
											goto IL_8445;
											IL_8445:
											if (Item_Wear[num12].物品属性_武功防御力增加 > 0)
											{
												num = 198;
												num20 = 198;
												goto IL_85a9;
											}
											goto IL_86c8;
											IL_be96:
											if (num27 <= 6)
											{
												num = 628;
												num20 = 628;
												goto IL_bfba;
											}
											num = 1103;
											num20 = 1103;
											goto IL_73ec;
											IL_85a9:
											FLD_装备_武功防御力 += Item_Wear[num12].物品属性_武功防御力增加;
											FLD_装备_武功防御力增加百分比 += (double)Item_Wear[num12].物品属性_武功防御力增加New * (1.0 - World.武功防降低百分比) * 0.01;
											num = 168;
											num20 = 168;
											goto IL_860b;
											IL_860b:
											if (num12 == 0)
											{
												num = 1052;
												num20 = 1052;
												goto IL_86a5;
											}
											goto IL_86c8;
											IL_975f:
											if (判断星装(Item_Wear[num12].Get物品ID, Item_Wear[num12].FLD_RESIDE2))
											{
												num = 1095;
												num20 = 1095;
												goto IL_a0d6;
											}
											goto IL_785d;
											IL_86a5:
											衣服武功防御力百分比 += FLD_装备_武功防御力增加百分比;
											num = 249;
											num20 = 249;
											goto IL_86c8;
											IL_86c8:
											num = 1066;
											num20 = 1066;
											goto IL_86d8;
											IL_86d8:
											if (Item_Wear[num12].物品属性_武功攻击力 > 0)
											{
												num = 379;
												num20 = 379;
												goto IL_871c;
											}
											goto IL_87cf;
											IL_bfba:
											num14 = FLD_装备_追加_防具_强化 * 3;
											FLD_装备_追加_防御 += num14;
											FLD_装备_追加_防御New += num14;
											num = 592;
											num20 = 592;
											goto IL_c05b;
											IL_871c:
											FLD_装备_武功攻击力增加百分比 += (double)Item_Wear[num12].物品属性_武功攻击力New * World.武功攻击力百分比;
											num = 1044;
											num20 = 1044;
											goto IL_874e;
											IL_874e:
											if (num12 == 3)
											{
												num = 549;
												num20 = 549;
												goto IL_87ac;
											}
											goto IL_87cf;
											IL_c05b:
											if (value.FLD_RESIDE2 == 1)
											{
												num = 94;
												num20 = 94;
												goto IL_c141;
											}
											goto IL_c1a2;
											IL_87ac:
											武器武功攻击力百分比 += FLD_装备_武功攻击力增加百分比;
											num = 294;
											num20 = 294;
											goto IL_87cf;
											IL_87cf:
											FLD_装备_追加_气功 += Item_Wear[num12].物品属性_全部气功等级增加;
											FLD_装备_追加_HP += Item_Wear[num12].物品属性_生命力增加;
											FLD_装备_追加_MP += Item_Wear[num12].物品属性_内功力增加;
											FLD_装备_追加_障力恢复量 += Item_Wear[num12].物品属性_障力恢复量增加;
											装备追加对怪防御 += Item_Wear[num12].物品对怪防御力;
											装备追加对怪攻击 += Item_Wear[num12].物品对怪攻击力;
											num = 958;
											num20 = 958;
											goto IL_887f;
											IL_887f:
											if (Player_Job != 11)
											{
												FLD_装备_追加_障力 = 0;
												num = 683;
												num20 = 683;
												goto IL_8932;
											}
											num = 518;
											num20 = 518;
											goto IL_8907;
											IL_b153:
											if (num23 != 501220001)
											{
												num = 885;
												num20 = 885;
												goto IL_b23d;
											}
											goto IL_b85f;
											IL_c141:
											衣服防御力 += num14;
											num = 524;
											num20 = 524;
											goto IL_c1a2;
											IL_8907:
											FLD_装备_追加_障力 += Item_Wear[num12].物品属性_障力增加;
											num = 1030;
											num20 = 1030;
											goto IL_8932;
											IL_8932:
											num = 917;
											num20 = 917;
											goto IL_8942;
											IL_8942:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 22)
											{
												num = 949;
												num20 = 949;
												goto IL_89b9;
											}
											goto IL_8abf;
											IL_c1a2:
											num = 661;
											num20 = 661;
											goto IL_0926;
											IL_89b9:
											num = 205;
											num20 = 205;
											goto IL_89c9;
											IL_89c9:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 21)
											{
												num = 154;
												num20 = 154;
												goto IL_8a21;
											}
											goto IL_8abf;
											IL_b0dc:
											num = 900;
											num20 = 900;
											goto IL_b153;
											IL_8a21:
											num = 84;
											num20 = 84;
											goto IL_8a2b;
											IL_8a2b:
											if (Item_Wear[num12].FLD_FJ_觉醒 > 0)
											{
												num = 89;
												num20 = 89;
												goto IL_8a95;
											}
											goto IL_8f3d;
											IL_73ec:
											if (value.FLD_RESIDE2 == 1)
											{
												num = 96;
												num20 = 96;
												goto IL_7689;
											}
											FLD_装备_追加_防御 += FLD_装备_追加_防具_强化 * 6;
											FLD_装备_追加_防御New += FLD_装备_追加_防具_强化 * 6;
											num = 501;
											num20 = 501;
											goto IL_798b;
											IL_8a95:
											FLD_装备_追加_觉醒 = Item_Wear[num12].FLD_FJ_中级附魂 - 20;
											num = 821;
											num20 = 821;
											goto IL_8f3d;
											IL_8abf:
											num = 540;
											num20 = 540;
											goto IL_8acf;
											IL_8acf:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 20)
											{
												num = 140;
												num20 = 140;
												goto IL_8b38;
											}
											goto IL_8be2;
											IL_88c2:
											num = 127;
											num20 = 127;
											goto IL_9bb0;
											IL_8b38:
											num = 557;
											num20 = 557;
											goto IL_8b48;
											IL_8b48:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 16)
											{
												num = 928;
												num20 = 928;
												goto IL_8b90;
											}
											goto IL_8be2;
											IL_7689:
											int num21;
											num21 = (num27 - 6) * 6;
											FLD_装备_追加_防御 += num21;
											FLD_装备_追加_防御New += num21;
											衣服防御力 += num21;
											num = 803;
											num20 = 803;
											goto IL_798b;
											IL_8b90:
											FLD_装备_追加_身 = (int)((double)(Item_Wear[num12].FLD_FJ_中级附魂 - 15) * 0.01 * (double)FLD_身);
											FLD_装备_追加_命中 += FLD_装备_追加_身;
											num = 491;
											num20 = 491;
											goto IL_8f3d;
											IL_8be2:
											num = 420;
											num20 = 420;
											goto IL_8bf2;
											IL_8bf2:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 15)
											{
												num = 110;
												num20 = 110;
												goto IL_8c6b;
											}
											goto IL_8d0f;
											IL_b23d:
											num = 767;
											num20 = 767;
											goto IL_b28f;
											IL_8c6b:
											num = 467;
											num20 = 467;
											goto IL_8c7b;
											IL_8c7b:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 11)
											{
												num = 896;
												num20 = 896;
												goto IL_8cc3;
											}
											goto IL_8d0f;
											IL_798b:
											num = 710;
											num20 = 710;
											goto IL_7b00;
											IL_8cc3:
											FLD_装备_追加_力 = (int)((double)(Item_Wear[num12].FLD_FJ_中级附魂 - 10) * 0.01 * (double)FLD_力);
											FLD_装备_追加_防御 += FLD_装备_追加_力;
											num = 52;
											num20 = 52;
											goto IL_8f3d;
											IL_8d0f:
											num = 607;
											num20 = 607;
											goto IL_8d1f;
											IL_8d1f:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 10)
											{
												num = 768;
												num20 = 768;
												goto IL_8d67;
											}
											goto IL_8e46;
											IL_7b00:
											if (value.FLD_LEVEL < 60)
											{
												num = 598;
												num20 = 598;
												goto IL_7c1f;
											}
											FLD_装备_降低_伤害值 += FLD_装备_追加_防具_强化 * 10;
											num = 439;
											num20 = 439;
											goto IL_8cb0;
											IL_8d67:
											num = 155;
											num20 = 155;
											goto IL_8d77;
											IL_8d77:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 6)
											{
												num = 937;
												num20 = 937;
												goto IL_8df5;
											}
											goto IL_8e46;
											IL_b28f:
											if (num23 != 701220001)
											{
												num = 1070;
												num20 = 1070;
												goto IL_b3a4;
											}
											goto IL_b85f;
											IL_8df5:
											FLD_装备_追加_体 = (int)((double)(Item_Wear[num12].FLD_FJ_中级附魂 - 5) * 0.01 * (double)FLD_体);
											FLD_装备_追加_攻击 += FLD_装备_追加_体;
											num = 419;
											num20 = 419;
											goto IL_8f3d;
											IL_8e46:
											num = 804;
											num20 = 804;
											goto IL_8e56;
											IL_8e56:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 5)
											{
												num = 845;
												num20 = 845;
												goto IL_8ea0;
											}
											goto IL_8f3d;
											IL_7c1f:
											FLD_装备_追加_HP += FLD_装备_追加_防具_强化 * 10;
											num = 313;
											num20 = 313;
											goto IL_8cb0;
											IL_8ea0:
											num = 242;
											num20 = 242;
											goto IL_8eb0;
											IL_8eb0:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 1)
											{
												num = 37;
												num20 = 37;
												goto IL_8ef1;
											}
											goto IL_8f3d;
											IL_9bb0:
											if (Item_Wear[num12].物品属性阶段数 > 0)
											{
												num = 890;
												num20 = 890;
												goto IL_8b07;
											}
											goto IL_8e8d;
											IL_8ef1:
											FLD_装备_追加_心 = (int)((double)Item_Wear[num12].FLD_FJ_中级附魂 * 0.01 * (double)FLD_心);
											FLD_装备_追加_回避 += FLD_装备_追加_心;
											num = 765;
											num20 = 765;
											goto IL_8f3d;
											IL_8f3d:
											num = 506;
											num20 = 506;
											goto IL_8f4d;
											IL_8f4d:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 51)
											{
												num = 651;
												num20 = 651;
												goto IL_8fb5;
											}
											goto IL_910d;
											IL_b9c3:
											num = 1025;
											num20 = 1025;
											goto IL_ba15;
											IL_8fb5:
											num = 39;
											num20 = 39;
											goto IL_8fbf;
											IL_8fbf:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 47)
											{
												num = 243;
												num20 = 243;
												goto IL_90ea;
											}
											goto IL_910d;
											IL_ba15:
											if (FLD_装备_追加_武器_强化 > 0)
											{
												num = 761;
												num20 = 761;
												goto IL_bafe;
											}
											goto IL_785d;
											IL_90ea:
											中级附魂_混元 = Item_Wear[num12].FLD_FJ_中级附魂 - 46;
											num = 117;
											num20 = 117;
											goto IL_99ba;
											IL_910d:
											num = 376;
											num20 = 376;
											goto IL_911d;
											IL_911d:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 46)
											{
												num = 684;
												num20 = 684;
												goto IL_9168;
											}
											goto IL_92cc;
											IL_b3a4:
											num = 547;
											num20 = 547;
											goto IL_b41b;
											IL_9168:
											num = 652;
											num20 = 652;
											goto IL_9178;
											IL_9178:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 42)
											{
												num = 486;
												num20 = 486;
												goto IL_92a3;
											}
											goto IL_92cc;
											IL_bafe:
											num = 318;
											num20 = 318;
											goto IL_bb75;
											IL_92a3:
											中级附魂_护体 = Item_Wear[num12].FLD_FJ_中级附魂 - 41;
											num = 169;
											num20 = 169;
											goto IL_99ba;
											IL_92cc:
											num = 750;
											num20 = 750;
											goto IL_92dc;
											IL_92dc:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 41)
											{
												num = 63;
												num20 = 63;
												goto IL_943a;
											}
											goto IL_94ef;
											IL_bb75:
											if (Item_Wear[num12].物品属性强 + FLD_装备_追加_武器_强化 > 15)
											{
												num = 1058;
												num20 = 1058;
												goto IL_bc7a;
											}
											goto IL_785d;
											IL_943a:
											num = 477;
											num20 = 477;
											goto IL_944a;
											IL_944a:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 37)
											{
												num = 702;
												num20 = 702;
												goto IL_94c6;
											}
											goto IL_94ef;
											IL_b41b:
											if (num23 != 801220001)
											{
												num = 1017;
												num20 = 1017;
												goto IL_b525;
											}
											goto IL_b85f;
											IL_94c6:
											中级附魂_移星 = Item_Wear[num12].FLD_FJ_中级附魂 - 36;
											num = 290;
											num20 = 290;
											goto IL_99ba;
											IL_94ef:
											num = 10;
											num20 = 10;
											goto IL_94f9;
											IL_94f9:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 36)
											{
												num = 237;
												num20 = 237;
												goto IL_953e;
											}
											goto IL_95bc;
											IL_bc7a:
											FLD_装备_增加对方异常 = Item_Wear[num12].物品属性强 + FLD_装备_追加_武器_强化 - 10;
											num = 225;
											num20 = 225;
											goto IL_785d;
											IL_953e:
											num = 427;
											num20 = 427;
											goto IL_954e;
											IL_954e:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 34)
											{
												num = 528;
												num20 = 528;
												goto IL_9593;
											}
											goto IL_95bc;
											IL_b8ff:
											num = 832;
											num20 = 832;
											goto IL_b949;
											IL_9593:
											中级附魂_愤怒 = Item_Wear[num12].FLD_FJ_中级附魂 - 33;
											num = 784;
											num20 = 784;
											goto IL_99ba;
											IL_95bc:
											num = 479;
											num20 = 479;
											goto IL_95cc;
											IL_95cc:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 33)
											{
												num = 905;
												num20 = 905;
												goto IL_9644;
											}
											goto IL_96bf;
											IL_b949:
											num = 411;
											num20 = 411;
											goto IL_785d;
											IL_9644:
											num = 848;
											num20 = 848;
											goto IL_9654;
											IL_9654:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 31)
											{
												num = 51;
												num20 = 51;
												goto IL_9696;
											}
											goto IL_96bf;
											IL_a83c:
											num = 232;
											num20 = 232;
											goto IL_a97e;
											IL_9696:
											中级附魂_奇缘 = Item_Wear[num12].FLD_FJ_中级附魂 - 30;
											num = 405;
											num20 = 405;
											goto IL_99ba;
											IL_96bf:
											num = 175;
											num20 = 175;
											goto IL_96cf;
											IL_96cf:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 30)
											{
												num = 835;
												num20 = 835;
												goto IL_971a;
											}
											goto IL_97cf;
											IL_a97e:
											if (Item_Wear[num12].Get物品ID == 15)
											{
												num = 21;
												num20 = 21;
												goto IL_ac23;
											}
											goto IL_b1c3;
											IL_971a:
											num = 878;
											num20 = 878;
											goto IL_972a;
											IL_972a:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 28)
											{
												num = 519;
												num20 = 519;
												goto IL_97a6;
											}
											goto IL_97cf;
											IL_785d:
											num12++;
											num = 1038;
											num20 = 1038;
											goto IL_08de;
											IL_97a6:
											中级附魂_吸魂 = Item_Wear[num12].FLD_FJ_中级附魂 - 27;
											num = 734;
											num20 = 734;
											goto IL_99ba;
											IL_97cf:
											num = 791;
											num20 = 791;
											goto IL_97df;
											IL_97df:
											if (Item_Wear[num12].FLD_FJ_中级附魂 <= 27)
											{
												num = 747;
												num20 = 747;
												goto IL_9903;
											}
											goto IL_99ba;
											IL_ac23:
											num = 1080;
											num20 = 1080;
											goto IL_ad84;
											IL_9903:
											num = 865;
											num20 = 865;
											goto IL_9913;
											IL_9913:
											if (Item_Wear[num12].FLD_FJ_中级附魂 >= 23)
											{
												num = 552;
												num20 = 552;
												goto IL_9994;
											}
											goto IL_99ba;
											IL_ad84:
											if (Item_Wear[num12].FLD_MAGIC2 == 70000020)
											{
												num = 819;
												num20 = 819;
												goto IL_b075;
											}
											goto IL_b1c3;
											IL_9994:
											中级附魂_复仇 = Item_Wear[num12].FLD_FJ_中级附魂 - 22;
											num = 520;
											num20 = 520;
											goto IL_99ba;
											IL_99ba:
											num = 997;
											num20 = 997;
											goto IL_99ca;
											IL_99ca:
											if (Item_Wear[num12].FLD_RESIDE2 == 12)
											{
												num = 449;
												num20 = 449;
												goto IL_9af2;
											}
											goto IL_9c47;
											IL_b525:
											num = 735;
											num20 = 735;
											goto IL_b577;
											IL_9af2:
											检查五行披风属性符(Item_Wear[num12]);
											num = 1067;
											num20 = 1067;
											goto IL_9b11;
											IL_9b11:
											if (Item_Wear[num12].Get物品ID != 26900772)
											{
												num = 443;
												num20 = 443;
												goto IL_9b6a;
											}
											goto IL_9be7;
											IL_b075:
											Item_Wear[num12].Byte_Item = new byte[World.数据库单个物品大小];
											num = 531;
											num20 = 531;
											goto IL_785d;
											IL_9b6a:
											num = 135;
											num20 = 135;
											goto IL_9b7a;
											IL_9b7a:
											if (Item_Wear[num12].Get物品ID == 16900772)
											{
												num = 319;
												num20 = 319;
												goto IL_9be7;
											}
											goto IL_9c01;
											IL_b1c3:
											num = 441;
											num20 = 441;
											goto IL_b32a;
											IL_9be7:
											num19++;
											num = 1086;
											num20 = 1086;
											goto IL_9c01;
											IL_9c01:
											FLD_装备_追加_命中百分比 += Item_Wear[num12].物品属性_增加百分比命中;
											FLD_装备_追加_回避 += Item_Wear[num12].物品属性_回避率增加;
											num = 945;
											num20 = 945;
											goto IL_9c47;
											IL_9c47:
											num = 773;
											num20 = 773;
											goto IL_9c57;
											IL_9c57:
											if (Item_Wear[num12].FLD_RESIDE2 == 4)
											{
												num = 259;
												num20 = 259;
												goto IL_9c9b;
											}
											goto IL_9d29;
											IL_b32a:
											if (Item_Wear[num12].Get物品ID != 1000500)
											{
												num = 754;
												num20 = 754;
												goto IL_b60e;
											}
											goto IL_bbf6;
											IL_9c9b:
											num = 304;
											num20 = 304;
											goto IL_9cab;
											IL_9cab:
											if (Item_Wear[num12].物品属性强 == 8)
											{
												num = 977;
												num20 = 977;
												goto IL_9d06;
											}
											goto IL_9d29;
											IL_b577:
											if (FLD_装备_追加_武器_强化 > 0)
											{
												num = 564;
												num20 = 564;
												goto IL_b663;
											}
											goto IL_785d;
											IL_9d06:
											FLD_装备_追加_攻击 += World.武器8阶段添加攻击;
											num = 764;
											num20 = 764;
											goto IL_9d29;
											IL_9d29:
											num = 857;
											num20 = 857;
											goto IL_9d39;
											IL_9d39:
											if (Item_Wear[num12].FLD_RESIDE2 == 4)
											{
												num = 893;
												num20 = 893;
												goto IL_9dac;
											}
											goto IL_9e29;
											IL_b60e:
											num = 537;
											num20 = 537;
											goto IL_b75b;
											IL_9dac:
											num = 1071;
											num20 = 1071;
											goto IL_9dbc;
											IL_9dbc:
											if (Item_Wear[num12].物品属性强 == 9)
											{
												num = 193;
												num20 = 193;
												goto IL_9e06;
											}
											goto IL_9e29;
											IL_b75b:
											if (Item_Wear[num12].Get物品ID == 1020500)
											{
												num = 354;
												num20 = 354;
												goto IL_bbf6;
											}
											goto IL_785d;
											IL_9e06:
											FLD_装备_追加_攻击 += World.武器9阶段添加攻击;
											num = 1050;
											num20 = 1050;
											goto IL_9e29;
											IL_9e29:
											num = 19;
											num20 = 19;
											goto IL_9e33;
											IL_9e33:
											if (Item_Wear[num12].FLD_RESIDE2 == 4)
											{
												num = 959;
												num20 = 959;
												goto IL_9e77;
											}
											goto IL_9f9f;
											IL_8b07:
											num9 = FLD_夫妻辅助_追加_防具_属性 + FLD_结婚礼物_追加_属性石;
											num10 = Item_Wear[num12].物品属性阶段类型;
											num = 147;
											num20 = 147;
											goto IL_9311;
											IL_9e77:
											num = 894;
											num20 = 894;
											goto IL_9e87;
											IL_9e87:
											if (Item_Wear[num12].物品属性强 == 10)
											{
												num = 1019;
												num20 = 1019;
												goto IL_9f7c;
											}
											goto IL_9f9f;
											IL_bbf6:
											num17++;
											num = 132;
											num20 = 132;
											goto IL_785d;
											IL_9f7c:
											FLD_装备_追加_攻击 += World.武器10阶段添加攻击;
											num = 211;
											num20 = 211;
											goto IL_9f9f;
											IL_9f9f:
											num = 794;
											num20 = 794;
											goto IL_9faf;
											IL_9faf:
											if (Item_Wear[num12].FLD_RESIDE2 == 4)
											{
												num = 484;
												num20 = 484;
												goto IL_a003;
											}
											goto IL_a092;
											IL_a2b4:
											num = 647;
											num20 = 647;
											goto IL_a3f0;
											IL_a003:
											num = 709;
											num20 = 709;
											goto IL_a013;
											IL_a013:
											if (Item_Wear[num12].物品属性强 == 11)
											{
												num = 615;
												num20 = 615;
												goto IL_a06f;
											}
											goto IL_a092;
											IL_a3f0:
											if (判断星装(Item_Wear[num12].Get物品ID, Item_Wear[num12].FLD_RESIDE2))
											{
												num = 109;
												num20 = 109;
												goto IL_a6d1;
											}
											goto IL_785d;
											IL_a06f:
											FLD_装备_追加_攻击 += World.武器11阶段添加攻击;
											num = 816;
											num20 = 816;
											goto IL_a092;
											IL_a092:
											num = 889;
											num20 = 889;
											goto IL_a0a2;
											IL_a0a2:
											if (Item_Wear[num12].FLD_RESIDE2 == 4)
											{
												num = 569;
												num20 = 569;
												goto IL_a0f3;
											}
											goto IL_a191;
											IL_b663:
											num = 303;
											num20 = 303;
											goto IL_b6da;
											IL_a0f3:
											num = 970;
											num20 = 970;
											goto IL_a103;
											IL_a103:
											if (Item_Wear[num12].物品属性强 == 12)
											{
												num = 756;
												num20 = 756;
												goto IL_a16e;
											}
											goto IL_a191;
											IL_a6d1:
											num18++;
											num = 935;
											num20 = 935;
											goto IL_785d;
											IL_a16e:
											FLD_装备_追加_攻击 += World.武器12阶段添加攻击;
											num = 364;
											num20 = 364;
											goto IL_a191;
											IL_a191:
											num = 988;
											num20 = 988;
											goto IL_a1a1;
											IL_a1a1:
											if (Item_Wear[num12].FLD_RESIDE2 == 4)
											{
												num = 217;
												num20 = 217;
												goto IL_a1e5;
											}
											goto IL_a270;
											IL_807d:
											num23 = Item_Wear[num12].Get物品ID;
											num = 12;
											num20 = 12;
											goto IL_80ef;
											IL_a1e5:
											num = 614;
											num20 = 614;
											goto IL_a1f5;
											IL_a1f5:
											if (Item_Wear[num12].物品属性强 == 13)
											{
												num = 57;
												num20 = 57;
												goto IL_a255;
											}
											goto IL_a270;
											IL_80ef:
											if (FLD_装备_追加_武器_强化 > 0)
											{
												num = 925;
												num20 = 925;
												goto IL_81a4;
											}
											goto IL_9fe3;
											IL_a255:
											FLD_装备_追加_攻击 += World.武器13阶段添加攻击;
											num = 4;
											num20 = 4;
											goto IL_a270;
											IL_a270:
											num = 536;
											num20 = 536;
											goto IL_a280;
											IL_a280:
											if (Item_Wear[num12].FLD_RESIDE2 == 4)
											{
												num = 956;
												num20 = 956;
												goto IL_a2c7;
											}
											goto IL_a336;
											IL_b6da:
											if (Item_Wear[num12].物品属性强 + FLD_装备_追加_武器_强化 > 15)
											{
												num = 645;
												num20 = 645;
												goto IL_b7f2;
											}
											goto IL_785d;
											IL_a2c7:
											num = 1068;
											num20 = 1068;
											goto IL_a2d7;
											IL_a2d7:
											if (Item_Wear[num12].物品属性强 == 14)
											{
												num = 46;
												num20 = 46;
												goto IL_a313;
											}
											goto IL_a336;
											IL_81a4:
											int num22;
											num22 = FLD_装备_追加_武器_强化 * 25;
											FLD_装备_追加_攻击 += num22;
											武器攻击力 += num22;
											num = 571;
											num20 = 571;
											goto IL_8204;
											IL_a313:
											FLD_装备_追加_攻击 += World.武器14阶段添加攻击;
											num = 509;
											num20 = 509;
											goto IL_a336;
											IL_a336:
											num = 310;
											num20 = 310;
											goto IL_a346;
											IL_a346:
											if (Item_Wear[num12].FLD_RESIDE2 == 4)
											{
												num = 208;
												num20 = 208;
												goto IL_a3ae;
											}
											goto IL_a454;
											IL_8204:
											if (Item_Wear[num12].物品属性阶段类型 != 0)
											{
												num = 960;
												num20 = 960;
												goto IL_82e1;
											}
											goto IL_8633;
											IL_a3ae:
											num = 1024;
											num20 = 1024;
											goto IL_a3be;
											IL_a3be:
											if (Item_Wear[num12].物品属性强 == 15)
											{
												num = 1011;
												num20 = 1011;
												goto IL_a431;
											}
											goto IL_a454;
											IL_9311:
											switch (num10)
											{
											case 4:
												break;
											case 1:
												FLD_装备_追加_降低百分比攻击 += (double)num9 * 0.01;
												num = 17;
												num20 = 17;
												break;
											case 2:
												FLD_装备_追加_愤怒 += num9;
												num = 1051;
												num20 = 1051;
												break;
											case 3:
												FLD_装备_追加_回避百分比 += (double)num9 * 0.01;
												num = 731;
												num20 = 731;
												break;
											case 5:
												FLD_装备_追加_防御 += num9 * 3;
												FLD_装备_追加_防御New += num9 * 3;
												num = 538;
												num20 = 538;
												break;
											case 6:
												FLD_装备_追加_中毒概率百分比 += (double)num9 * 0.01;
												num = 118;
												num20 = 118;
												break;
											default:
												goto IL_9428;
											}
											goto IL_8e8d;
											IL_a431:
											FLD_装备_追加_攻击 += World.武器15阶段添加攻击;
											num = 776;
											num20 = 776;
											goto IL_a454;
											IL_a454:
											num = 49;
											num20 = 49;
											goto IL_a45e;
											IL_a45e:
											if (Item_Wear[num12].FLD_RESIDE2 == 1)
											{
												num = 1039;
												num20 = 1039;
												goto IL_a4a2;
											}
											goto IL_a534;
											IL_82e1:
											num = 206;
											num20 = 206;
											goto IL_833a;
											IL_a4a2:
											num = 1049;
											num20 = 1049;
											goto IL_a4b2;
											IL_a4b2:
											if (Item_Wear[num12].物品属性强 == 8)
											{
												num = 874;
												num20 = 874;
												goto IL_a517;
											}
											goto IL_a534;
											IL_833a:
											if (Item_Wear[num12].物品属性阶段数 > 0)
											{
												num = 955;
												num20 = 955;
												goto IL_83e3;
											}
											goto IL_8633;
											IL_a517:
											FLD_装备_追加_防御 += World.衣服8阶段添加防御;
											num = 123;
											num20 = 123;
											goto IL_a534;
											IL_a534:
											num = 447;
											num20 = 447;
											goto IL_a544;
											IL_a544:
											if (Item_Wear[num12].FLD_RESIDE2 == 1)
											{
												num = 381;
												num20 = 381;
												goto IL_a5a8;
											}
											goto IL_a61d;
											IL_b7f2:
											FLD_装备_增加异常 = Item_Wear[num12].物品属性强 + FLD_装备_追加_武器_强化 - 10;
											num = 122;
											num20 = 122;
											goto IL_785d;
											IL_a5a8:
											num = 133;
											num20 = 133;
											goto IL_a5b8;
											IL_a5b8:
											if (Item_Wear[num12].物品属性强 == 9)
											{
												num = 836;
												num20 = 836;
												goto IL_a5fa;
											}
											goto IL_a61d;
											IL_83e3:
											num5 = FLD_装备_追加_武器_强化 + FLD_夫妻辅助_追加_武器_属性 + FLD_结婚礼物_追加_属性石;
											num6 = Item_Wear[num12].物品属性阶段类型;
											num = 809;
											num20 = 809;
											goto IL_847c;
											IL_a5fa:
											FLD_装备_追加_防御 += World.衣服9阶段添加防御;
											num = 295;
											num20 = 295;
											goto IL_a61d;
											IL_a61d:
											num = 38;
											num20 = 38;
											goto IL_a627;
											IL_a627:
											if (Item_Wear[num12].FLD_RESIDE2 == 1)
											{
												num = 933;
												num20 = 933;
												goto IL_a68f;
											}
											goto IL_a711;
											IL_847c:
											switch (num6)
											{
											default:
												num = 307;
												break;
											case 1:
												FLD_装备_追加_降低百分比防御 += (double)num5 * 0.005;
												num = 618;
												break;
											case 2:
												FLD_装备_追加_初始化愤怒概率百分比 += num5;
												num = 859;
												break;
											case 3:
												FLD_装备_追加_命中百分比 += (double)num5 * 0.01;
												num = 144;
												break;
											case 4:
												FLD_装备_武功攻击力增加百分比 += (double)num5 * 0.5 * 0.01;
												num = 914;
												break;
											case 5:
												FLD_装备_追加_伤害值 += num5 * 3;
												num = 855;
												break;
											case 6:
												FLD_装备_追加_中毒概率百分比 += (double)num5 * 0.01;
												FLD_装备_追加_攻击 += num5 * 3;
												num = 690;
												break;
											}
											goto IL_6d86;
											IL_a68f:
											num = 991;
											num20 = 991;
											goto IL_a69f;
											IL_a69f:
											if (Item_Wear[num12].物品属性强 == 10)
											{
												num = 1060;
												num20 = 1060;
												goto IL_a6ee;
											}
											goto IL_a711;
											IL_8633:
											dictionary = new Dictionary<int, Itimesx>();
											dictionary.Add(0, Item_Wear[num12].属性1);
											dictionary.Add(1, Item_Wear[num12].属性2);
											dictionary.Add(2, Item_Wear[num12].属性3);
											dictionary.Add(3, Item_Wear[num12].属性4);
											num3 = 0;
											num = 790;
											num20 = 790;
											goto IL_870c;
											IL_a6ee:
											FLD_装备_追加_防御 += World.衣服10阶段添加防御;
											num = 863;
											num20 = 863;
											goto IL_a711;
											IL_a711:
											num = 130;
											num20 = 130;
											goto IL_a721;
											IL_a721:
											if (Item_Wear[num12].FLD_RESIDE2 == 1)
											{
												num = 414;
												num20 = 414;
												goto IL_a765;
											}
											goto IL_a7f8;
											IL_870c:
											num = 807;
											num20 = 807;
											goto IL_8773;
											IL_a765:
											num = 464;
											num20 = 464;
											goto IL_a775;
											IL_a775:
											if (Item_Wear[num12].物品属性强 == 11)
											{
												num = 15;
												num20 = 15;
												goto IL_a7d5;
											}
											goto IL_a7f8;
											IL_8773:
											if (num3 < 4)
											{
												num = 673;
												num20 = 673;
												goto IL_88cf;
											}
											num = 1045;
											num20 = 1045;
											goto IL_9c8b;
											IL_a7d5:
											FLD_装备_追加_防御 += World.衣服11阶段添加防御;
											num = 781;
											num20 = 781;
											goto IL_a7f8;
											IL_a7f8:
											num = 584;
											num20 = 584;
											goto IL_a808;
											IL_a808:
											if (Item_Wear[num12].FLD_RESIDE2 == 1)
											{
												num = 461;
												num20 = 461;
												goto IL_a84f;
											}
											goto IL_a8c4;
											IL_b85f:
											FLD_装备_追加_气功 += 3;
											FLD_装备_追加_经验百分比 += 0.5;
											num = 625;
											num20 = 625;
											goto IL_785d;
											IL_a84f:
											num = 833;
											num20 = 833;
											goto IL_a85f;
											IL_a85f:
											if (Item_Wear[num12].物品属性强 == 12)
											{
												num = 910;
												num20 = 910;
												goto IL_a8a1;
											}
											goto IL_a8c4;
											IL_88cf:
											if (dictionary[num3].属性类型 != 0)
											{
												num = 375;
												num20 = 375;
												goto IL_8a01;
											}
											goto IL_9b4d;
											IL_a8a1:
											FLD_装备_追加_防御 += World.衣服12阶段添加防御;
											num = 494;
											num20 = 494;
											goto IL_a8c4;
											IL_a8c4:
											num = 554;
											num20 = 554;
											goto IL_a8d4;
											IL_a8d4:
											if (Item_Wear[num12].FLD_RESIDE2 == 1)
											{
												num = 974;
												num20 = 974;
												goto IL_a93c;
											}
											goto IL_a9d4;
											IL_b485:
											if (Item_Wear[num12].Get物品ID != 26900772)
											{
												num = 899;
												num20 = 899;
												goto IL_8394;
											}
											goto IL_baa6;
											IL_a93c:
											num = 685;
											num20 = 685;
											goto IL_a94c;
											IL_a94c:
											if (Item_Wear[num12].物品属性强 == 13)
											{
												num = 869;
												num20 = 869;
												goto IL_a9b1;
											}
											goto IL_a9d4;
											IL_8a01:
											num30 = dictionary[num3].属性类型;
											num = 539;
											num20 = 539;
											goto IL_8a59;
											IL_a9b1:
											FLD_装备_追加_防御 += World.衣服13阶段添加防御;
											num = 770;
											num20 = 770;
											goto IL_a9d4;
											IL_a9d4:
											num = 530;
											num20 = 530;
											goto IL_a9e4;
											IL_a9e4:
											if (Item_Wear[num12].FLD_RESIDE2 == 1)
											{
												num = 368;
												num20 = 368;
												goto IL_aa22;
											}
											goto IL_aabb;
											IL_8a59:
											if (num30 <= 3)
											{
												num = 1061;
												num20 = 1061;
												goto IL_8b7d;
											}
											num = 434;
											num20 = 434;
											goto IL_947f;
											IL_aa22:
											num = 752;
											num20 = 752;
											goto IL_aa32;
											IL_aa32:
											if (Item_Wear[num12].物品属性强 == 14)
											{
												num = 496;
												num20 = 496;
												goto IL_aa98;
											}
											goto IL_aabb;
											IL_9428:
											num = 287;
											num20 = 287;
											goto IL_9155;
											IL_aa98:
											FLD_装备_追加_防御 += World.衣服14阶段添加防御;
											num = 406;
											num20 = 406;
											goto IL_aabb;
											IL_aabb:
											num = 286;
											num20 = 286;
											goto IL_aacb;
											IL_aacb:
											if (Item_Wear[num12].FLD_RESIDE2 == 1)
											{
												num = 1;
												num20 = 1;
												goto IL_ab01;
											}
											goto IL_ab6a;
											IL_8b7d:
											num = 846;
											num20 = 846;
											goto IL_8c24;
											IL_ab01:
											num = 106;
											num20 = 106;
											goto IL_ab0b;
											IL_ab0b:
											if (Item_Wear[num12].物品属性强 == 15)
											{
												num = 1059;
												num20 = 1059;
												goto IL_ab4d;
											}
											goto IL_ab6a;
											IL_8c24:
											if (num30 != 1)
											{
												num = 597;
												num20 = 597;
												goto IL_8d57;
											}
											num7 = 0.0;
											num = 911;
											num20 = 911;
											goto IL_91b3;
											IL_ab4d:
											FLD_装备_追加_防御 += World.衣服15阶段添加防御;
											num = 28;
											num20 = 28;
											goto IL_ab6a;
											IL_ab6a:
											num = 769;
											num20 = 769;
											goto IL_ab7a;
											IL_ab7a:
											if (Item_Wear[num12].FLD_RESIDE2 == 5)
											{
												num = 616;
												num20 = 616;
												goto IL_abe2;
											}
											goto IL_ac59;
											IL_897a:
											if (Item_Wear[num12].Get物品ID != 16900772)
											{
												num = 471;
												num20 = 471;
												goto IL_9531;
											}
											goto IL_baa6;
											IL_abe2:
											num = 202;
											num20 = 202;
											goto IL_abf2;
											IL_abf2:
											if (Item_Wear[num12].物品属性强 == 8)
											{
												num = 903;
												num20 = 903;
												goto IL_ac36;
											}
											goto IL_ac59;
											IL_8d57:
											num = 1001;
											num20 = 1001;
											goto IL_8dae;
											IL_ac36:
											FLD_装备_追加_防御 += World.鞋子8阶段添加防御;
											num = 156;
											num20 = 156;
											goto IL_ac59;
											IL_ac59:
											num = 203;
											num20 = 203;
											goto IL_ac69;
											IL_ac69:
											if (Item_Wear[num12].FLD_RESIDE2 == 5)
											{
												num = 283;
												num20 = 283;
												goto IL_acad;
											}
											goto IL_ad46;
											IL_8dae:
											if (num30 != 3)
											{
												num = 1055;
												num20 = 1055;
												goto IL_8ede;
											}
											num29 = 0.0;
											num = 180;
											num20 = 180;
											goto IL_8ffa;
											IL_acad:
											num = 476;
											num20 = 476;
											goto IL_acbd;
											IL_acbd:
											if (Item_Wear[num12].物品属性强 == 9)
											{
												num = 485;
												num20 = 485;
												goto IL_ad23;
											}
											goto IL_ad46;
											IL_9531:
											num = 65;
											num20 = 65;
											goto IL_9d6d;
											IL_ad23:
											FLD_装备_追加_防御 += World.鞋子9阶段添加防御;
											num = 410;
											num20 = 410;
											goto IL_ad46;
											IL_ad46:
											num = 337;
											num20 = 337;
											goto IL_ad56;
											IL_ad56:
											if (Item_Wear[num12].FLD_RESIDE2 == 5)
											{
												num = 68;
												num20 = 68;
												goto IL_adbf;
											}
											goto IL_ae34;
											IL_8ede:
											num = 908;
											num20 = 908;
											goto IL_9b4d;
											IL_adbf:
											num = 713;
											num20 = 713;
											goto IL_adcf;
											IL_adcf:
											if (Item_Wear[num12].物品属性强 == 10)
											{
												num = 609;
												num20 = 609;
												goto IL_ae11;
											}
											goto IL_ae34;
											IL_9d6d:
											if (Item_Wear[num12].Get物品ID != 26920772)
											{
												num = 535;
												num20 = 535;
												goto IL_aaf4;
											}
											goto IL_baa6;
											IL_ae11:
											FLD_装备_追加_防御 += World.鞋子10阶段添加防御;
											num = 297;
											num20 = 297;
											goto IL_ae34;
											IL_ae34:
											num = 715;
											num20 = 715;
											goto IL_ae44;
											IL_ae44:
											if (Item_Wear[num12].FLD_RESIDE2 == 5)
											{
												num = 681;
												num20 = 681;
												goto IL_aeac;
											}
											goto IL_af50;
											IL_8ffa:
											switch (num27)
											{
											default:
												num = 277;
												break;
											case 5:
												num = 670;
												break;
											case 6:
												num29 = 1.0;
												num = 800;
												break;
											case 7:
												num = 349;
												break;
											case 8:
												num29 = 2.0;
												num = 1006;
												break;
											case 9:
												num29 = 2.0;
												num = 321;
												break;
											case 10:
												num29 = 2.0;
												num = 326;
												break;
											case 11:
												num29 = 15.0;
												num = 660;
												break;
											case 12:
												num29 = 15.0;
												num = 561;
												break;
											case 13:
												num29 = 1.0;
												num = 902;
												break;
											}
											goto IL_6d86;
											IL_aeac:
											num = 708;
											num20 = 708;
											goto IL_aebc;
											IL_aebc:
											if (Item_Wear[num12].物品属性强 == 11)
											{
												num = 392;
												num20 = 392;
												goto IL_af2d;
											}
											goto IL_af50;
											IL_9155:
											num = 656;
											num20 = 656;
											goto IL_8e8d;
											IL_af2d:
											FLD_装备_追加_防御 += World.鞋子11阶段添加防御;
											num = 281;
											num20 = 281;
											goto IL_af50;
											IL_af50:
											num = 730;
											num20 = 730;
											goto IL_af60;
											IL_af60:
											if (Item_Wear[num12].FLD_RESIDE2 == 5)
											{
												num = 1002;
												num20 = 1002;
												goto IL_afa4;
											}
											goto IL_b031;
											IL_91b3:
											switch (num27)
											{
											default:
												num = 619;
												break;
											case 5:
												num = 196;
												break;
											case 6:
												num7 = 1.0;
												num = 457;
												break;
											case 7:
												num = 981;
												break;
											case 8:
												num7 = 2.0;
												num = 918;
												break;
											case 9:
												num7 = 2.0;
												num = 288;
												break;
											case 10:
												num7 = 2.0;
												num = 787;
												break;
											case 11:
												num7 = 8.0;
												num = 818;
												break;
											case 12:
												num7 = 8.0;
												num = 265;
												break;
											case 13:
												num7 = 1.0;
												num = 749;
												break;
											}
											goto IL_6d86;
											IL_afa4:
											num = 115;
											num20 = 115;
											goto IL_afae;
											IL_afae:
											if (Item_Wear[num12].物品属性强 == 12)
											{
												num = 120;
												num20 = 120;
												goto IL_b00e;
											}
											goto IL_b031;
											IL_8394:
											num = 572;
											num20 = 572;
											goto IL_897a;
											IL_b00e:
											FLD_装备_追加_防御 += World.鞋子12阶段添加防御;
											num = 897;
											num20 = 897;
											goto IL_b031;
											IL_b031:
											num = 783;
											num20 = 783;
											goto IL_b041;
											IL_b041:
											if (Item_Wear[num12].FLD_RESIDE2 == 5)
											{
												num = 435;
												num20 = 435;
												goto IL_b0a0;
											}
											goto IL_b10f;
											IL_947f:
											if (num30 != 7)
											{
												num = 704;
												num20 = 704;
												goto IL_9583;
											}
											num2 = 0.0;
											num = 504;
											num20 = 504;
											goto IL_9a02;
											IL_b0a0:
											num = 62;
											num20 = 62;
											goto IL_b0aa;
											IL_b0aa:
											if (Item_Wear[num12].物品属性强 == 13)
											{
												num = 228;
												num20 = 228;
												goto IL_b0ec;
											}
											goto IL_b10f;
											IL_8e8d:
											num = 1041;
											num20 = 1041;
											goto IL_8f85;
											IL_b0ec:
											FLD_装备_追加_防御 += World.鞋子13阶段添加防御;
											num = 1020;
											num20 = 1020;
											goto IL_b10f;
											IL_b10f:
											num = 613;
											num20 = 613;
											goto IL_b11f;
											IL_b11f:
											if (Item_Wear[num12].FLD_RESIDE2 == 5)
											{
												num = 796;
												num20 = 796;
												goto IL_b187;
											}
											goto IL_b1f9;
											IL_9583:
											num = 838;
											num20 = 838;
											goto IL_9604;
											IL_b187:
											num = 912;
											num20 = 912;
											goto IL_b197;
											IL_b197:
											if (Item_Wear[num12].物品属性强 == 14)
											{
												num = 104;
												num20 = 104;
												goto IL_b1d6;
											}
											goto IL_b1f9;
											IL_9604:
											if (num30 != 10)
											{
												num = 254;
												num20 = 254;
												goto IL_9707;
											}
											num26 = 0.0;
											num = 0;
											num20 = 0;
											goto IL_981a;
											IL_b1d6:
											FLD_装备_追加_防御 += World.鞋子14阶段添加防御;
											num = 532;
											num20 = 532;
											goto IL_b1f9;
											IL_b1f9:
											num = 517;
											num20 = 517;
											goto IL_b209;
											IL_b209:
											if (Item_Wear[num12].FLD_RESIDE2 == 5)
											{
												num = 961;
												num20 = 961;
												goto IL_b24d;
											}
											goto IL_b2e6;
											IL_aeee:
											if (Item_Wear[num12].Get物品ID != 16920772)
											{
												goto IL_7261;
											}
											num = 437;
											num20 = 437;
											goto IL_baa6;
											IL_b24d:
											num = 338;
											num20 = 338;
											goto IL_b25d;
											IL_b25d:
											if (Item_Wear[num12].物品属性强 == 15)
											{
												num = 503;
												num20 = 503;
												goto IL_b2c3;
											}
											goto IL_b2e6;
											IL_9707:
											num = 334;
											num20 = 334;
											goto IL_9b4d;
											IL_b2c3:
											FLD_装备_追加_防御 += World.鞋子15阶段添加防御;
											num = 195;
											num20 = 195;
											goto IL_b2e6;
											IL_b2e6:
											num = 1028;
											num20 = 1028;
											goto IL_b2f6;
											IL_b2f6:
											if (Item_Wear[num12].FLD_RESIDE2 == 2)
											{
												num = 462;
												num20 = 462;
												goto IL_b369;
											}
											goto IL_b3d7;
											IL_8f85:
											if (FLD_装备_追加_觉醒 > 0)
											{
												num = 489;
												num20 = 489;
												goto IL_9948;
											}
											goto IL_9683;
											IL_b369:
											num = 942;
											num20 = 942;
											goto IL_b379;
											IL_b379:
											if (Item_Wear[num12].物品属性强 == 8)
											{
												num = 55;
												num20 = 55;
												goto IL_b3b4;
											}
											goto IL_b3d7;
											IL_981a:
											switch (num27)
											{
											default:
												num = 931;
												break;
											case 5:
												num = 27;
												break;
											case 6:
												num26 = 1.0;
												num = 5;
												break;
											case 7:
												num = 599;
												break;
											case 8:
												num26 = 2.0;
												num = 223;
												break;
											case 9:
												num26 = 2.0;
												num = 363;
												break;
											case 10:
												num26 = 2.0;
												num = 1094;
												break;
											case 11:
												num26 = 15.0;
												num = 841;
												break;
											case 12:
												num26 = 15.0;
												num = 1026;
												break;
											case 13:
												num26 = 1.0;
												num = 348;
												break;
											}
											goto IL_6d86;
											IL_b3b4:
											FLD_装备_追加_防御 += World.护手8阶段添加防御;
											num = 680;
											num20 = 680;
											goto IL_b3d7;
											IL_b3d7:
											num = 962;
											num20 = 962;
											goto IL_b3e7;
											IL_b3e7:
											if (Item_Wear[num12].FLD_RESIDE2 == 2)
											{
												num = 355;
												num20 = 355;
												goto IL_b44f;
											}
											goto IL_b4e7;
											IL_aaf4:
											num = 53;
											num20 = 53;
											goto IL_aeee;
											IL_b44f:
											num = 61;
											num20 = 61;
											goto IL_b459;
											IL_b459:
											if (Item_Wear[num12].物品属性强 == 9)
											{
												num = 119;
												num20 = 119;
												goto IL_b4c4;
											}
											goto IL_b4e7;
											IL_9a02:
											switch (num27)
											{
											default:
												num = 541;
												break;
											case 5:
												num = 387;
												break;
											case 6:
												num2 = 1.0;
												num = 871;
												break;
											case 7:
												num = 314;
												break;
											case 8:
												num2 = 2.0;
												num = 891;
												break;
											case 9:
												num2 = 2.0;
												num = 523;
												break;
											case 10:
												num2 = 2.0;
												num = 470;
												break;
											case 11:
												num2 = 11.0;
												num = 361;
												break;
											case 12:
												num2 = 11.0;
												num = 779;
												break;
											case 13:
												num2 = 1.0;
												num = 171;
												break;
											}
											goto IL_6d86;
											IL_b4c4:
											FLD_装备_追加_防御 += World.护手9阶段添加防御;
											num = 901;
											num20 = 901;
											goto IL_b4e7;
											IL_b4e7:
											num = 339;
											num20 = 339;
											goto IL_b4f7;
											IL_b4f7:
											if (Item_Wear[num12].FLD_RESIDE2 == 2)
											{
												num = 105;
												num20 = 105;
												goto IL_b535;
											}
											goto IL_b5ca;
											IL_9b4d:
											num3++;
											num = 610;
											num20 = 610;
											goto IL_870c;
											IL_b535:
											num = 722;
											num20 = 722;
											goto IL_b545;
											IL_b545:
											if (Item_Wear[num12].物品属性强 == 10)
											{
												num = 934;
												num20 = 934;
												goto IL_b5a7;
											}
											goto IL_b5ca;
											IL_7e37:
											FLD_装备_追加_合成成功率百分比 += (double)Item_Wear[num12].物品属性_升级成功率 * 0.01;
											FLD_装备_追加_获得游戏币百分比 += (double)Item_Wear[num12].物品属性_获得金钱增加 * 0.01;
											FLD_装备_追加_经验百分比 += (double)Item_Wear[num12].物品属性_经验获得增加 * 0.01;
											FLD_装备_追加_死亡损失经验减少 += (double)Item_Wear[num12].物品属性_死亡损失经验减少 * 0.01;
											num = 432;
											num20 = 432;
											goto IL_b485;
											IL_b5a7:
											FLD_装备_追加_防御 += World.护手10阶段添加防御;
											num = 1093;
											num20 = 1093;
											goto IL_b5ca;
											IL_b5ca:
											num = 174;
											num20 = 174;
											goto IL_b5da;
											IL_b5da:
											if (Item_Wear[num12].FLD_RESIDE2 == 2)
											{
												num = 309;
												num20 = 309;
												goto IL_b621;
											}
											goto IL_b696;
											IL_9c8b:
											num = 594;
											num20 = 594;
											goto IL_9cdc;
											IL_b621:
											num = 698;
											num20 = 698;
											goto IL_b631;
											IL_b631:
											if (Item_Wear[num12].物品属性强 == 11)
											{
												num = 965;
												num20 = 965;
												goto IL_b673;
											}
											goto IL_b696;
											IL_9cdc:
											if (num27 >= 14)
											{
												num = 102;
												num20 = 102;
												goto IL_9dee;
											}
											goto IL_9e67;
											IL_b673:
											FLD_装备_追加_防御 += World.护手11阶段添加防御;
											num = 678;
											num20 = 678;
											goto IL_b696;
											IL_b696:
											num = 251;
											num20 = 251;
											goto IL_b6a6;
											IL_b6a6:
											if (Item_Wear[num12].FLD_RESIDE2 == 2)
											{
												num = 141;
												num20 = 141;
												goto IL_b719;
											}
											goto IL_b7b4;
											IL_baa6:
											num17++;
											num = 994;
											num20 = 994;
											goto IL_7261;
											IL_b719:
											num = 408;
											num20 = 408;
											goto IL_b729;
											IL_b729:
											if (Item_Wear[num12].物品属性强 == 12)
											{
												num = 412;
												num20 = 412;
												goto IL_b797;
											}
											goto IL_b7b4;
											IL_9dee:
											锁定人物几率 = 10;
											num = 922;
											num20 = 922;
											goto IL_9e67;
											IL_b797:
											FLD_装备_追加_防御 += World.护手10阶段添加防御;
											num = 66;
											num20 = 66;
											goto IL_b7b4;
											IL_b7b4:
											num = 904;
											num20 = 904;
											goto IL_b7c4;
											IL_b7c4:
											if (Item_Wear[num12].FLD_RESIDE2 == 2)
											{
												num = 95;
												num20 = 95;
												goto IL_b81d;
											}
											goto IL_b8bb;
											IL_9e67:
											num = 492;
											num20 = 492;
											goto IL_9ebf;
											IL_b81d:
											num = 944;
											num20 = 944;
											goto IL_b82d;
											IL_b82d:
											if (Item_Wear[num12].物品属性强 == 13)
											{
												num = 332;
												num20 = 332;
												goto IL_b898;
											}
											goto IL_b8bb;
											IL_9ebf:
											switch (num27)
											{
											default:
												num = 601;
												break;
											case 8:
												FLD_装备_追加_气功++;
												num = 79;
												break;
											case 9:
												FLD_装备_追加_气功 += 2;
												num = 817;
												break;
											case 10:
												FLD_装备_追加_气功 += 2;
												num = 624;
												break;
											case 11:
												FLD_装备_追加_气功 += 2;
												num = 293;
												break;
											case 12:
												FLD_装备_追加_气功++;
												num = 843;
												break;
											}
											goto IL_6d86;
											IL_b898:
											FLD_装备_追加_防御 += World.护手13阶段添加防御;
											num = 252;
											num20 = 252;
											goto IL_b8bb;
											IL_b8bb:
											num = 343;
											num20 = 343;
											goto IL_b8cb;
											IL_b8cb:
											if (Item_Wear[num12].FLD_RESIDE2 == 2)
											{
												num = 350;
												num20 = 350;
												goto IL_b90f;
											}
											goto IL_b97f;
											IL_9fe3:
											FLD_装备_追加_命中 += 50;
											num = 654;
											num20 = 654;
											goto IL_a045;
											IL_b90f:
											num = 2;
											num20 = 2;
											goto IL_b917;
											IL_b917:
											if (Item_Wear[num12].物品属性强 == 14)
											{
												num = 760;
												num20 = 760;
												goto IL_b95c;
											}
											goto IL_b97f;
											IL_a045:
											if (FLD_装备_追加_觉醒 > 0)
											{
												num = 74;
												num20 = 74;
												goto IL_a135;
											}
											goto IL_a1d5;
											IL_b95c:
											FLD_装备_追加_防御 += World.护手14阶段添加防御;
											num = 267;
											num20 = 267;
											goto IL_b97f;
											IL_b97f:
											num = 508;
											num20 = 508;
											goto IL_b98f;
											IL_b98f:
											if (Item_Wear[num12].FLD_RESIDE2 == 2)
											{
												num = 996;
												num20 = 996;
												goto IL_b9d3;
											}
											goto IL_ba68;
											IL_7261:
											num31 = Player_Job;
											num = 631;
											num20 = 631;
											goto IL_6f15;
											IL_b9d3:
											num = 372;
											num20 = 372;
											goto IL_b9e3;
											IL_b9e3:
											if (Item_Wear[num12].物品属性强 == 15)
											{
												num = 556;
												num20 = 556;
												goto IL_ba45;
											}
											goto IL_ba68;
											IL_a135:
											int num25;
											num25 = FLD_装备_追加_觉醒 * 8;
											FLD_装备_追加_攻击 += num25;
											武器攻击力 += num25;
											num = 263;
											num20 = 263;
											goto IL_a1d5;
											IL_ba45:
											FLD_装备_追加_防御 += World.护手15阶段添加防御;
											num = 275;
											num20 = 275;
											goto IL_ba68;
											IL_ba68:
											num = 25;
											num20 = 25;
											goto IL_ba72;
											IL_ba72:
											if (Item_Wear[num12].FLD_RESIDE2 == 6)
											{
												num = 830;
												num20 = 830;
												goto IL_bac3;
											}
											goto IL_bb31;
											IL_a1d5:
											num = 585;
											num20 = 585;
											goto IL_a221;
											IL_bac3:
											num = 1022;
											num20 = 1022;
											goto IL_bad3;
											IL_bad3:
											if (Item_Wear[num12].物品属性强 == 8)
											{
												num = 99;
												num20 = 99;
												goto IL_bb0e;
											}
											goto IL_bb31;
											IL_a221:
											if (num23 != 101200001)
											{
												num = 785;
												num20 = 785;
												goto IL_a303;
											}
											goto IL_b85f;
											IL_bb0e:
											FLD_装备_追加_防御 += World.内甲8阶段添加防御;
											num = 401;
											num20 = 401;
											goto IL_bb31;
											IL_bb31:
											num = 909;
											num20 = 909;
											goto IL_bb41;
											IL_bb41:
											if (Item_Wear[num12].FLD_RESIDE2 == 6)
											{
												num = 352;
												num20 = 352;
												goto IL_bbb4;
											}
											goto IL_bc36;
											IL_6f15:
											switch (num31)
											{
											case 9:
												num = 152;
												break;
											case 8:
												num = 362;
												break;
											case 7:
												num = 371;
												break;
											case 6:
												num = 864;
												break;
											case 5:
												num = 75;
												break;
											case 4:
												num = 637;
												break;
											case 3:
												num = 792;
												break;
											case 2:
												num = 555;
												break;
											case 1:
												num = 879;
												break;
											default:
												num = 1072;
												break;
											}
											goto IL_6d86;
											IL_bbb4:
											num = 1033;
											num20 = 1033;
											goto IL_bbc4;
											IL_bbc4:
											if (Item_Wear[num12].物品属性强 == 9)
											{
												num = 840;
												num20 = 840;
												goto IL_bc13;
											}
											goto IL_bc36;
											IL_a303:
											num = 1100;
											num20 = 1100;
											goto IL_a37a;
											IL_bc13:
											FLD_装备_追加_防御 += World.内甲9阶段添加防御;
											num = 867;
											num20 = 867;
											goto IL_bc36;
											IL_bc36:
											num = 777;
											num20 = 777;
											goto IL_bc46;
											IL_bc46:
											if (Item_Wear[num12].FLD_RESIDE2 == 6)
											{
												num = 543;
												num20 = 543;
												goto IL_bcab;
											}
											goto IL_bd1a;
											IL_a37a:
											if (num23 != 201200001)
											{
												num = 230;
												num20 = 230;
												goto IL_a492;
											}
											goto IL_b85f;
											IL_bcab:
											num = 703;
											num20 = 703;
											goto IL_bcbb;
											IL_bcbb:
											if (Item_Wear[num12].物品属性强 == 10)
											{
												num = 452;
												num20 = 452;
												goto IL_bcfd;
											}
											goto IL_bd1a;
											IL_0926:
											if (value.FLD_LEVEL < 60)
											{
												num = 883;
												num20 = 883;
												goto IL_713d;
											}
											FLD_装备_降低_伤害值 += FLD_装备_追加_防具_强化 * 5;
											num = 85;
											num20 = 85;
											goto IL_8cb0;
											IL_bcfd:
											FLD_装备_追加_防御 += World.内甲10阶段添加防御;
											num = 41;
											num20 = 41;
											goto IL_bd1a;
											IL_bd1a:
											num = 165;
											num20 = 165;
											goto IL_bd2a;
											IL_bd2a:
											if (Item_Wear[num12].FLD_RESIDE2 == 6)
											{
												num = 940;
												num20 = 940;
												goto IL_bd8e;
											}
											goto IL_be06;
											IL_a492:
											num = 1013;
											num20 = 1013;
											goto IL_a4e3;
											IL_bd8e:
											num = 466;
											num20 = 466;
											goto IL_bd9e;
											IL_bd9e:
											if (Item_Wear[num12].物品属性强 == 11)
											{
												num = 720;
												num20 = 720;
												goto IL_bde3;
											}
											goto IL_be06;
											IL_a4e3:
											if (num23 != 301200001)
											{
												num = 177;
												num20 = 177;
												goto IL_a5ea;
											}
											goto IL_b85f;
											IL_bde3:
											FLD_装备_追加_防御 += World.内甲11阶段添加防御;
											num = 868;
											num20 = 868;
											goto IL_be06;
											IL_be06:
											num = 806;
											num20 = 806;
											goto IL_be16;
											IL_be16:
											if (Item_Wear[num12].FLD_RESIDE2 == 6)
											{
												num = 24;
												num20 = 24;
												goto IL_be54;
											}
											goto IL_bef5;
											IL_a0d6:
											num18++;
											num = 499;
											num20 = 499;
											goto IL_785d;
											IL_be54:
											num = 1076;
											num20 = 1076;
											goto IL_be64;
											IL_be64:
											if (Item_Wear[num12].物品属性强 == 12)
											{
												num = 1085;
												num20 = 1085;
												goto IL_bed2;
											}
											goto IL_bef5;
											IL_a5ea:
											num = 151;
											num20 = 151;
											goto IL_a65b;
											IL_bed2:
											FLD_装备_追加_防御 += World.内甲12阶段添加防御;
											num = 1101;
											num20 = 1101;
											goto IL_bef5;
											IL_bef5:
											num = 873;
											num20 = 873;
											goto IL_bf05;
											IL_bf05:
											if (Item_Wear[num12].FLD_RESIDE2 == 6)
											{
												num = 737;
												num20 = 737;
												goto IL_bf78;
											}
											goto IL_c017;
											IL_a65b:
											if (num23 != 401200001)
											{
												num = 421;
												num20 = 421;
												goto IL_a755;
											}
											goto IL_b85f;
											IL_bf78:
											num = 982;
											num20 = 982;
											goto IL_bf88;
											IL_bf88:
											if (Item_Wear[num12].物品属性强 == 13)
											{
												num = 884;
												num20 = 884;
												goto IL_bff4;
											}
											goto IL_c017;
											IL_713d:
											FLD_装备_追加_HP += FLD_装备_追加_防具_强化 * 5;
											num = 688;
											num20 = 688;
											goto IL_8cb0;
											IL_bff4:
											FLD_装备_追加_防御 += World.内甲13阶段添加防御;
											num = 322;
											num20 = 322;
											goto IL_c017;
											IL_c017:
											num = 562;
											num20 = 562;
											goto IL_c027;
											IL_c027:
											if (Item_Wear[num12].FLD_RESIDE2 == 6)
											{
												num = 336;
												num20 = 336;
												goto IL_c085;
											}
											goto IL_c0fd;
											IL_a755:
											num = 1004;
											num20 = 1004;
											goto IL_a7a1;
											IL_c085:
											num = 771;
											num20 = 771;
											goto IL_c095;
											IL_c095:
											if (Item_Wear[num12].物品属性强 == 14)
											{
												num = 390;
												num20 = 390;
												goto IL_c0da;
											}
											goto IL_c0fd;
											IL_a7a1:
											if (num23 != 501200001)
											{
												num = 663;
												num20 = 663;
												goto IL_a891;
											}
											goto IL_b85f;
											IL_c0da:
											FLD_装备_追加_防御 += World.内甲14阶段添加防御;
											num = 1046;
											num20 = 1046;
											goto IL_c0fd;
											IL_c0fd:
											num = 1015;
											num20 = 1015;
											goto IL_c10d;
											IL_c10d:
											if (Item_Wear[num12].FLD_RESIDE2 == 6)
											{
												num = 1074;
												num20 = 1074;
												goto IL_c160;
											}
											goto IL_c1d8;
											IL_9948:
											int num24;
											num24 = FLD_装备_追加_觉醒 * 5;
											FLD_装备_追加_防御 += num24;
											FLD_装备_追加_防御New += num24;
											衣服防御力 += num24;
											num = 789;
											num20 = 789;
											goto IL_9683;
											IL_c160:
											num = 727;
											num20 = 727;
											goto IL_c170;
											IL_c170:
											if (Item_Wear[num12].物品属性强 == 15)
											{
												num = 726;
												num20 = 726;
												goto IL_c1b5;
											}
											goto IL_c1d8;
											IL_a891:
											num = 245;
											num20 = 245;
											goto IL_a908;
											IL_c1b5:
											FLD_装备_追加_防御 += World.内甲15阶段添加防御;
											num = 481;
											num20 = 481;
											goto IL_c1d8;
											IL_c1d8:
											num = 221;
											num20 = 221;
											goto IL_c1e8;
											IL_c1e8:
											if (Item_Wear[num12].FLD_RESIDE2 == 14)
											{
												num = 378;
												num20 = 378;
												goto IL_096d;
											}
											goto IL_7336;
											IL_a908:
											if (num23 != 701200001)
											{
												num = 436;
												num20 = 436;
												goto IL_aa18;
											}
											goto IL_b85f;
											IL_6d93:
											FLD_装备_追加_HP += 80;
											FLD_装备_追加_攻击 += 10;
											FLD_装备_武功攻击力增加百分比 += 0.09;
											num = 837;
											num20 = 837;
											goto IL_0a03;
											IL_6ddd:
											num = 181;
											num20 = 181;
											goto IL_6ded;
											IL_6ded:
											if (num19 >= 2)
											{
												num = 347;
												num20 = 347;
												goto IL_6e40;
											}
											goto IL_6ed1;
											IL_8cb0:
											num = 446;
											num20 = 446;
											goto IL_a578;
											IL_6e40:
											num8 = Player_Job;
											num = 907;
											num20 = 907;
											goto IL_6e58;
											IL_6e58:
											switch (num8)
											{
											default:
												num = 640;
												break;
											case 1:
												num = 671;
												break;
											case 2:
											case 3:
												num = 664;
												break;
											case 4:
												num = 969;
												break;
											case 5:
												num = 786;
												break;
											case 6:
												num = 622;
												break;
											case 7:
												num = 325;
												break;
											case 8:
												num = 742;
												break;
											}
											goto IL_6d86;
											IL_6ed1:
											PVP装备加成();
											num = 92;
											num20 = 92;
											break;
											IL_096d:
											num15 = BitConverter.ToInt32(Item_Wear[num12].物品ID, 0);
											num = 1075;
											num20 = 1075;
											goto IL_09c3;
										}
										break;
									}
									break;
								}
								break;
								IL_c26f:
								if (Item_Wear[15].Get物品ID != 1000001276)
								{
									Item_Wear[15].得到物品属性方法();
									FLD_装备_追加_攻击 += (Item_Wear[15].物品攻击力 + Item_Wear[15].物品攻击力MAX) / 2;
									FLD_装备_追加_防御 += Item_Wear[15].物品防御力;
									FLD_装备_追加_防御New += Item_Wear[15].物品防御力New;
									FLD_装备_追加_HP += Item_Wear[15].物品属性_生命力增加;
									装备追加对怪攻击 = Item_Wear[15].物品对怪攻击力;
									装备追加对怪防御 = Item_Wear[15].物品对怪防御力;
									num = 887;
									num20 = 887;
									goto IL_c23c;
								}
								num = 839;
								num20 = 839;
								goto IL_082c;
								IL_c377:
								装备追加对怪防御 += 100;
								装备追加对怪攻击 += 100;
								num = 677;
								num20 = 677;
								goto IL_c23c;
								IL_c3a8:
								装备追加对怪防御 += 200;
								装备追加对怪攻击 += 200;
								num = 706;
								num20 = 706;
								goto IL_c23c;
								IL_c24d:
								装备追加对怪防御 += 50;
								num = 946;
								num20 = 946;
								goto IL_c23c;
							}
							break;
						}
						break;
						IL_c5ea:
						if (Item_Wear[15].Get物品ID != 1000001276)
						{
							FLD_灵宠_追加_经验百分比 = 0.0;
							FLD_灵宠_追加_历练百分比 = 0.0;
							num = 763;
							num20 = 763;
							goto IL_c3ed;
						}
						num = 716;
						num20 = 716;
						goto IL_c6c8;
						IL_c4b8:
						FLD_灵宠_追加_经验百分比 = 1.0;
						FLD_灵宠_追加_历练百分比 += 1.0;
						num = 284;
						num20 = 284;
						goto IL_c3ed;
						IL_c4f2:
						num = 415;
						num20 = 415;
						goto IL_c533;
						IL_c6c8:
						num = 646;
						num20 = 646;
						goto IL_c6d8;
						IL_c6d8:
						if (Player_Job_leve < 6)
						{
							num = 374;
							num20 = 374;
							goto IL_067c;
						}
						num = 550;
						num20 = 550;
						goto IL_0728;
						IL_c533:
						if (Player_Job_leve == 8)
						{
							num = 45;
							num20 = 45;
							goto IL_c68e;
						}
						num = 862;
						num20 = 862;
						goto IL_06b6;
						IL_c654:
						FLD_灵宠_追加_经验百分比 = 0.5;
						FLD_灵宠_追加_历练百分比 += 0.5;
						num = 755;
						num20 = 755;
						goto IL_c3ed;
						IL_c5b0:
						FLD_灵宠_追加_经验百分比 = 3.0;
						FLD_灵宠_追加_历练百分比 += 3.0;
						num = 176;
						num20 = 176;
						goto IL_c3ed;
						IL_c3fe:
						num = 542;
						num20 = 542;
						goto IL_c40e;
						IL_c40e:
						if (Player_Job_leve != 7)
						{
							num = 308;
							num20 = 308;
							goto IL_c46e;
						}
						goto IL_07b3;
						IL_c68e:
						FLD_灵宠_追加_历练百分比 += 1.5;
						FLD_灵宠_追加_经验百分比 = 1.5;
						num = 490;
						num20 = 490;
						goto IL_c3ed;
						IL_c46e:
						num = 247;
						num20 = 247;
						goto IL_c47e;
						IL_c47e:
						if (Player_Job_leve == 8)
						{
							num = 938;
							num20 = 938;
							goto IL_c58d;
						}
						num = 1062;
						num20 = 1062;
						goto IL_c502;
						IL_c715:
						if (Player_Job_leve != 10)
						{
							goto IL_c3ed;
						}
						num = 108;
						num20 = 108;
						goto IL_c654;
						IL_c58d:
						FLD_灵宠_追加_经验百分比 = 1.5;
						num = 963;
						num20 = 963;
						goto IL_c3ed;
						IL_0747:
						FLD_灵宠_追加_经验百分比 = 2.0;
						FLD_灵宠_追加_历练百分比 += 2.0;
						num = 454;
						num20 = 454;
						goto IL_c3ed;
						IL_c502:
						if (Player_Job_leve != 9)
						{
							goto IL_c3ed;
						}
						num = 627;
						num20 = 627;
						goto IL_c56a;
						IL_06b6:
						if (Player_Job_leve == 9)
						{
							num = 1099;
							num20 = 1099;
							goto IL_c4b8;
						}
						num = 273;
						num20 = 273;
						goto IL_c715;
					}
					break;
				}
			}
			finally
			{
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
			更新气功();
		}

		public void 计算人物制作等级()
		{
			int fLD_制作等级;
			fLD_制作等级 = FLD_制作等级;
			FLD_制作等级 = ((FLD_制作熟练度 >= 800) ? 8 : ((FLD_制作熟练度 >= 700) ? 7 : ((FLD_制作熟练度 >= 600) ? 6 : ((FLD_制作熟练度 >= 500) ? 5 : ((FLD_制作熟练度 >= 400) ? 4 : ((FLD_制作熟练度 >= 300) ? 3 : ((FLD_制作熟练度 < 100) ? 1 : 2)))))));
			if (FLD_制作等级 > fLD_制作等级)
			{
				更新制作系统();
			}
		}

		public void 计算人物基本数据3()
		{
			Players players;
			players = null;
			int player_Level;
			player_Level = Player_Level;
			int num;
			num = Player_Level;
			long 人物经验;
			人物经验 = this.人物经验;
			long num2;
			num2 = 人物最大经验;
			人物最大经验 = (long)World.lever[Player_Level];
			int num3;
			num3 = 0;
			while (Player_Level < World.限制最高级别)
			{
				if (人物经验 >= num2)
				{
					if (num3 <= 270 && Client.Running)
					{
						num++;
						num2 = (long)World.lever[num];
						num3++;
						continue;
					}
					return;
				}
				if ((double)(this.人物经验 - Convert.ToInt64(World.lever[Player_Level - 1])) < 1.0)
				{
					this.人物经验 = Convert.ToInt64(World.lever[Player_Level - 1]);
					num--;
					double num4;
					num4 = World.lever[num];
				}
				break;
			}
			if (num - player_Level != 0)
			{
				计算人物基本数据();
				players = World.检查玩家世界ID(UserSessionID);
				if (players != null)
				{
					players.更新HP_MP_SP();
					players.更新武功和状态();
				}
				保存帮派数据();
			}
		}

		public void 计算人物基本数据()
		{
			int num;
			num = 5;
			int num12;
			num12 = 0;
			num12 = 73;
			int num23;
			num23 = 0;
			int num34;
			num34 = 0;
			int num36;
			num36 = 0;
			int num37;
			num37 = 0;
			int num38;
			num38 = 0;
			int num39;
			num39 = 0;
			int num40;
			num40 = 0;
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
			num8 = 0;
			int num9;
			num9 = 0;
			int num10;
			num10 = 0;
			int num11;
			num11 = 0;
			int num13;
			num13 = 0;
			int num14;
			num14 = 0;
			int num15;
			num15 = 0;
			int num16;
			num16 = 0;
			int num17;
			num17 = 0;
			int num18;
			num18 = 0;
			int num19;
			num19 = 0;
			int num20;
			num20 = 0;
			int num21;
			num21 = 0;
			int num22;
			num22 = 0;
			int num24;
			num24 = 0;
			int num25;
			num25 = 0;
			int num26;
			num26 = 0;
			int num27;
			num27 = 0;
			int num28;
			num28 = 0;
			int num29;
			num29 = 0;
			int num30;
			num30 = 0;
			int num31;
			num31 = 0;
			Players players;
			players = null;
			Dictionary<int, 等级奖励类>.ValueCollection.Enumerator enumerator;
			enumerator = default(Dictionary<int, 等级奖励类>.ValueCollection.Enumerator);
			等级奖励类 等级奖励类;
			等级奖励类 = null;
			int num32;
			num32 = 0;
			int num33;
			num33 = 73;
			bool flag;
			flag = true;
			while (true)
			{
				IL_5f38:
				if (Player_Level > World.限制最高级别)
				{
					num12 = 93;
					num33 = 93;
					goto IL_00ac;
				}
				goto IL_5f2f;
				IL_00ac:
				Player_Level = World.限制最高级别;
				num12 = 28;
				num33 = 28;
				goto IL_5f2f;
				IL_5f2f:
				while (true)
				{
					//IL_5f2f:
					人物最大经验 = (long)World.lever[Player_Level];
					num21 = Player_Level;
					num12 = 203;
					num33 = 203;
					bool flag6;
					flag6 = true;
					while (true)
					{
						IL_00fc:
						bool flag2;
						flag2 = true;
						bool flag7;
						flag7 = true;
						while (true)
						{
							IL_0106:
							num12 = 94;
							num33 = 94;
							bool flag3;
							flag3 = true;
							bool flag8;
							flag8 = true;
							while (true)
							{
								IL_0117:
								if (Player_Level < World.限制最高级别)
								{
									num12 = 444;
									num33 = 444;
									goto IL_5c05;
								}
								num12 = 31;
								num33 = 31;
								goto IL_5bf8;
								IL_5ebe:
								if (!((double)(人物经验 - Convert.ToInt64(World.lever[Player_Level - 1])) < 1.0))
								{
									goto IL_5bf8;
								}
								num12 = 176;
								num33 = 176;
								goto IL_0166;
								IL_5c80:
								try
								{
									num12 = 6;
									int num35;
									num35 = 6;
									while (true)
									{
										bool flag9;
										flag9 = true;
										while (true)
										{
											IL_5c96:
											num12 = 5;
											num35 = 5;
											bool flag4;
											flag4 = true;
											bool flag10;
											flag10 = true;
											while (true)
											{
												IL_5ca5:
												if (enumerator.MoveNext())
												{
													等级奖励类 = enumerator.Current;
													num12 = 4;
													num35 = 4;
													while (Player_Level == 等级奖励类.等级)
													{
														num12 = 0;
														num35 = 0;
														bool flag5;
														flag5 = true;
														bool flag11;
														flag11 = true;
														while (true)
														{
															IL_5cd9:
															players = World.检查玩家世界ID(UserSessionID);
															num12 = 7;
															num35 = 7;
															while (true)
															{
																switch ((转生次数 >= World.转生次数领奖控制) ? 1 : 11)
																{
																case 2:
																	break;
																default:
																	goto IL_5c96;
																case 5:
																	goto IL_5ca5;
																case 0:
																	goto IL_5cd9;
																case 1:
																	GameMessage(World.转生次数领奖控制 + "Không thể nhận phần thưởng cấp sau lần tái sinh thứ hai", 20, "友情提示");
																	num12 = 3;
																	num35 = 3;
																	goto IL_5c96;
																case 11:
																	if (players == null)
																	{
																		goto IL_5c96;
																	}
																	num12 = 8;
																	num35 = 8;
																	goto case 8;
																case 8:
																	players.冲级奖励();
																	num12 = 9;
																	num35 = 9;
																	goto IL_5c96;
																case 7:
																	continue;
																case 4:
																	goto IL_5dc8;
																case 10:
																	goto IL_5deb;
																}
																break;
															}
															break;
														}
														goto end_IL_5c81;
														IL_5dc8:;
													}
													break;
												}
												num12 = 10;
												num35 = 10;
												goto IL_5deb;
												IL_5deb:
												num12 = 2;
												num35 = 2;
												goto end_IL_5c81;
											}
											break;
										}
									}
									end_IL_5c81:;
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								goto IL_5e61;
								IL_5bf8:
								while (true)
								{
									//IL_5bf8:
									num12 = 245;
									num33 = 245;
									bool flag12;
									flag12 = true;
									while (true)
									{
										IL_01be:
										if (Player_Level - num21 <= 0)
										{
											num12 = 265;
											num33 = 265;
											goto IL_5877;
										}
										num12 = 202;
										num33 = 202;
										goto IL_0232;
										IL_5a82:
										num12 = 68;
										num33 = 68;
										goto IL_5a8c;
										IL_5a8c:
										if (num3 < num20)
										{
											num12 = 346;
											num33 = 346;
											goto IL_5af3;
										}
										num12 = 375;
										num33 = 375;
										goto IL_5854;
										IL_0232:
										升级后的提示(1);
										num31 = Player_Level - num21;
										num12 = 147;
										num33 = 147;
										goto IL_0255;
										IL_0255:
										if (num31 <= 0)
										{
											goto IL_5854;
										}
										num12 = 384;
										num33 = 384;
										goto IL_5861;
										IL_5a31:
										气功[num17].气功量--;
										初始化气功();
										num12 = 421;
										num33 = 421;
										goto IL_5a68;
										IL_5861:
										num9 = 0;
										num12 = 263;
										num33 = 263;
										goto IL_021f;
										IL_021f:
										num12 = 212;
										num33 = 212;
										goto IL_59ae;
										IL_59ae:
										if (num9 < num31)
										{
											num12 = 250;
											num33 = 250;
											goto IL_58f1;
										}
										num12 = 140;
										num33 = 140;
										goto IL_589f;
										IL_5af3:
										if (Player_Level >= 34)
										{
											num12 = 278;
											num33 = 278;
											goto IL_5b4c;
										}
										num12 = 330;
										num33 = 330;
										goto IL_5abb;
										IL_59e0:
										if (气功[num17].气功量 >= 1)
										{
											num12 = 46;
											num33 = 46;
											goto IL_5a31;
										}
										num17++;
										num12 = 285;
										num33 = 285;
										goto IL_5943;
										IL_589f:
										num12 = 422;
										num33 = 422;
										goto IL_5854;
										IL_5854:
										while (true)
										{
											//IL_5854:
											人物最大_SP = 100 + Player_Level * 10;
											int_51 = 500 + 20 * Player_Level;
											人物基本最大_HP = 0;
											人物基本最大_MP = 0;
											人物基本最大_障力 = 0;
											FLD_心 = 0;
											FLD_身 = 0;
											FLD_命中 = 0;
											FLD_回避 = 0;
											FLD_力 = 0;
											FLD_体 = 0;
											FLD_最小攻击 = 0;
											FLD_最大攻击 = 0;
											FLD_攻击 = 0;
											FLD_防御 = 0;
											num2 = Player_Job;
											num12 = 109;
											num33 = 109;
											bool flag13;
											flag13 = true;
											while (true)
											{
												IL_0369:
												switch (num2)
												{
												case 13:
													num16 = Player_Level;
													num12 = 366;
													break;
												case 12:
													num8 = Player_Level;
													num12 = 390;
													break;
												case 11:
													num39 = Player_Level;
													num12 = 24;
													break;
												case 10:
													num25 = Player_Level;
													num12 = 82;
													break;
												case 9:
													num34 = Player_Level;
													num12 = 157;
													break;
												case 8:
													num10 = Player_Level;
													num12 = 383;
													break;
												case 7:
													num14 = Player_Level;
													num12 = 412;
													break;
												case 6:
													num37 = Player_Level;
													num12 = 342;
													break;
												case 5:
													num7 = Player_Level;
													num12 = 382;
													break;
												case 4:
													num27 = Player_Level;
													num12 = 276;
													break;
												case 3:
													num19 = Player_Level;
													num12 = 91;
													break;
												case 2:
													num26 = Player_Level;
													num12 = 185;
													break;
												case 1:
													num28 = Player_Level;
													num12 = 190;
													break;
												default:
													num12 = 113;
													break;
												}
												while (true)
												{
													switch (num12)
													{
													case 57:
														return;
													case 93:
														break;
													case 71:
													case 203:
														goto IL_0106;
													case 94:
														goto IL_0117;
													case 43:
														goto IL_0147;
													case 176:
														goto IL_0166;
													case 245:
														goto IL_01be;
													case 110:
														goto IL_01f6;
													case 240:
													case 263:
														goto IL_021f;
													case 202:
														goto IL_0232;
													case 147:
														goto IL_0255;
													case 210:
														goto IL_0279;
													case 109:
														goto IL_0369;
													case 301:
														if (num24 <= num25)
														{
															num12 = 132;
															num33 = 132;
															goto case 132;
														}
														num12 = 338;
														num33 = 338;
														goto case 338;
													case 132:
														if (num24 % 2 == 0)
														{
															num12 = 286;
															num33 = 286;
															goto case 286;
														}
														FLD_力 += 2;
														FLD_身 += 2;
														FLD_攻击 += 2;
														num12 = 41;
														num33 = 41;
														goto case 41;
													case 286:
														FLD_力++;
														FLD_身++;
														FLD_攻击++;
														num12 = 115;
														num33 = 115;
														goto case 41;
													case 41:
													case 115:
														num24++;
														num12 = 291;
														num33 = 291;
														goto case 291;
													case 291:
													case 456:
														num12 = 301;
														num33 = 301;
														goto case 301;
													case 338:
														num12 = 179;
														num33 = 179;
														goto case 179;
													case 179:
														if (Player_Level >= 115)
														{
															num12 = 425;
															num33 = 425;
															goto case 425;
														}
														goto case 22;
													case 425:
														num12 = 277;
														num33 = 277;
														goto case 277;
													case 277:
														if (Player_Job_leve >= 6)
														{
															num12 = 226;
															num33 = 226;
															goto case 226;
														}
														goto case 22;
													case 226:
														FLD_命中 += 37;
														FLD_回避 += 67;
														FLD_心 += 50;
														FLD_力 += 75;
														FLD_身 += 74;
														num12 = 112;
														num33 = 112;
														goto case 22;
													case 22:
													case 112:
													case 122:
													case 167:
													case 169:
													case 187:
													case 197:
													case 282:
													case 287:
													case 296:
													case 325:
													case 344:
													case 359:
													case 411:
														FLD_最小攻击 = FLD_攻击;
														num4 = Player_Job_leve;
														num12 = 38;
														num33 = 38;
														goto case 38;
													case 38:
														switch (num4)
														{
														default:
															num12 = 166;
															break;
														case 1:
															num12 = 423;
															break;
														case 2:
															num12 = 220;
															break;
														case 3:
															num12 = 374;
															break;
														case 4:
															num12 = 219;
															break;
														case 5:
															num12 = 32;
															break;
														case 6:
															num12 = 318;
															break;
														case 7:
															num5 = Player_Job;
															num12 = 409;
															break;
														case 8:
															num15 = Player_Job;
															num12 = 368;
															break;
														case 9:
															num30 = Player_Job;
															num12 = 252;
															break;
														case 10:
															num32 = Player_Job;
															num12 = 3;
															break;
														}
														continue;
													case 454:
														if (num23 <= num34)
														{
															num12 = 386;
															num33 = 386;
															goto case 386;
														}
														num12 = 101;
														num33 = 101;
														goto case 101;
													case 386:
														if (num23 % 2 == 0)
														{
															num12 = 242;
															num33 = 242;
															goto case 242;
														}
														FLD_心 += 2;
														人物基本最大_MP += 4;
														num12 = 232;
														num33 = 232;
														goto case 162;
													case 242:
														人物基本最大_MP += 2;
														FLD_命中++;
														FLD_心++;
														num12 = 162;
														num33 = 162;
														goto case 162;
													case 162:
													case 232:
														num23++;
														num12 = 20;
														num33 = 20;
														goto case 20;
													case 20:
													case 218:
														num12 = 454;
														num33 = 454;
														goto case 454;
													case 101:
														num12 = 269;
														num33 = 269;
														goto case 269;
													case 269:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 416;
														num33 = 416;
														goto case 416;
													case 416:
														num12 = 18;
														num33 = 18;
														goto case 18;
													case 18:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 357;
														num33 = 357;
														goto case 357;
													case 357:
														FLD_命中 += 41;
														FLD_回避 += 67;
														FLD_心 += 75;
														FLD_力 += 100;
														FLD_体 += 52;
														FLD_身 += 99;
														num12 = 187;
														num33 = 187;
														goto case 22;
													case 449:
														num12 = 371;
														num33 = 371;
														goto case 371;
													case 371:
														人物基本最大_HP = ((Player_Level > 2) ? (124 + (num14 - 2) * 6) : 124);
														人物基本最大_MP = 136 + (num14 - 1) * 8;
														FLD_攻击 = 7 + num14 * 2;
														num12 = 70;
														num33 = 70;
														goto case 70;
													case 70:
														FLD_防御 = ((num14 != 1) ? (7 + (num14 - 2)) : 8);
														FLD_命中 = 2 + (int)((double)(num14 - 1) / 3.5 + 0.5);
														FLD_回避 = 4 + (int)((double)(num14 - 1) / 2.0 + 0.5);
														FLD_心 = 18 + (num14 - 1) * 4;
														FLD_力 = 7 + (num14 - 1) * 2;
														num12 = 66;
														num33 = 66;
														goto case 66;
													case 66:
														if (num14 != 1)
														{
															num12 = 183;
															num33 = 183;
															goto case 183;
														}
														FLD_体 = 8;
														num12 = 299;
														num33 = 299;
														goto case 100;
													case 183:
														num12 = 228;
														num33 = 228;
														goto case 228;
													case 228:
														if (num14 != 2)
														{
															num12 = 328;
															num33 = 328;
															goto case 328;
														}
														FLD_体 = 7;
														num12 = 100;
														num33 = 100;
														goto case 100;
													case 328:
														FLD_体 = 8 + (num14 - 3);
														num12 = 221;
														num33 = 221;
														goto case 100;
													case 100:
													case 221:
													case 299:
														FLD_身 = 7 + (num14 - 1);
														num12 = 356;
														num33 = 356;
														goto case 356;
													case 356:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 231;
														num33 = 231;
														goto case 231;
													case 231:
														num12 = 143;
														num33 = 143;
														goto case 143;
													case 143:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 6;
														num33 = 6;
														goto case 6;
													case 6:
														FLD_命中 += 22;
														FLD_回避 += 46;
														FLD_心 += 191;
														FLD_力 += 101;
														FLD_体 += 50;
														FLD_身 += 53;
														num12 = 197;
														num33 = 197;
														goto case 22;
													case 62:
													case 445:
														num36++;
														num12 = 292;
														num33 = 292;
														goto case 154;
													case 362:
														if (num36 <= num16)
														{
															num12 = 61;
															num33 = 61;
															goto case 61;
														}
														num12 = 303;
														num33 = 303;
														goto case 303;
													case 61:
														if (num36 % 2 == 0)
														{
															num12 = 72;
															num33 = 72;
															goto case 72;
														}
														人物基本最大_MP += 8;
														FLD_心 += 4;
														num12 = 445;
														num33 = 445;
														goto case 62;
													case 72:
														人物基本最大_MP += 6;
														FLD_心 += 3;
														num12 = 62;
														num33 = 62;
														goto case 62;
													case 154:
													case 292:
														num12 = 362;
														num33 = 362;
														goto case 362;
													case 303:
														num12 = 114;
														num33 = 114;
														goto case 114;
													case 114:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 428;
														num33 = 428;
														goto case 428;
													case 428:
														num12 = 204;
														num33 = 204;
														goto case 204;
													case 204:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 188;
														num33 = 188;
														goto case 188;
													case 188:
														FLD_命中 += 21;
														FLD_回避 += 46;
														FLD_心 += 169;
														FLD_力 += 96;
														FLD_体 += 48;
														FLD_身 += 53;
														num12 = 344;
														num33 = 344;
														goto case 22;
													case 442:
														人物基本最大_HP = 133 + (num37 - 1) * 9;
														人物基本最大_MP = 114;
														FLD_攻击 = 10 + (int)((double)(num37 - 1) * 2.1);
														FLD_防御 = 9 + (num37 - 1);
														FLD_命中 = 4 + (num37 - 1);
														FLD_回避 = 7 + (num37 - 1) * 2;
														FLD_心 = 7 + (num37 - 1) * 2;
														FLD_力 = 10 + (num37 - 1) * 2;
														FLD_体 = 9 + (num37 - 1);
														FLD_身 = 14;
														num38 = 2;
														num12 = 126;
														num33 = 126;
														goto case 126;
													case 376:
														if (num38 <= num37)
														{
															num12 = 145;
															num33 = 145;
															goto case 145;
														}
														num12 = 84;
														num33 = 84;
														goto case 84;
													case 145:
														if (num38 % 2 == 0)
														{
															num12 = 7;
															num33 = 7;
															goto case 7;
														}
														人物基本最大_MP += 4;
														FLD_身 += 4;
														num12 = 436;
														num33 = 436;
														goto case 354;
													case 7:
														人物基本最大_MP += 2;
														FLD_身 += 3;
														num12 = 354;
														num33 = 354;
														goto case 354;
													case 354:
													case 436:
														num38++;
														num12 = 336;
														num33 = 336;
														goto case 126;
													case 126:
													case 336:
														num12 = 376;
														num33 = 376;
														goto case 376;
													case 84:
														num12 = 103;
														num33 = 103;
														goto case 103;
													case 103:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 87;
														num33 = 87;
														goto case 87;
													case 87:
														num12 = 80;
														num33 = 80;
														goto case 80;
													case 80:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 199;
														num33 = 199;
														goto case 199;
													case 199:
														FLD_命中 += 56;
														FLD_回避 += 83;
														FLD_心 += 99;
														FLD_力 += 102;
														FLD_体 += 51;
														FLD_身 += 168;
														num12 = 411;
														num33 = 411;
														goto case 22;
													case 427:
														FLD_命中 += 12;
														FLD_回避 += 36;
														FLD_心 += 52;
														FLD_力 += 190;
														FLD_体 += 47;
														FLD_身 += 133;
														num12 = 287;
														num33 = 287;
														goto case 22;
													case 424:
														人物基本最大_HP = 133 + (num39 - 1) * 4;
														人物基本最大_MP = 118 + (num39 - 1) * 3;
														人物基本最大_障力 = 145 + (int)((double)(num39 - 1) * 14.07563 + 0.5);
														FLD_攻击 = 11;
														FLD_防御 = 9 + (num39 - 1);
														FLD_命中 = 3 + (int)((double)(num39 - 1) / 3.0 + 0.5);
														FLD_回避 = 5 + (int)((double)(num39 - 1) / 2.0 + 0.5);
														FLD_心 = 9 + (num39 - 1);
														FLD_力 = 11 + (int)((double)(num39 - 1) / 2.0 + 0.5);
														FLD_体 = 9 + (num39 - 1);
														FLD_身 = 11 + (int)((double)(num39 - 1) / 3.0 + 0.5);
														num40 = 2;
														num12 = 198;
														num33 = 198;
														goto case 198;
													case 161:
														if (num40 <= num39)
														{
															num12 = 334;
															num33 = 334;
															goto case 334;
														}
														num12 = 361;
														num33 = 361;
														goto case 361;
													case 334:
														if (num40 % 2 == 0)
														{
															num12 = 186;
															num33 = 186;
															goto case 186;
														}
														FLD_攻击 += 2;
														num12 = 333;
														num33 = 333;
														goto case 333;
													case 186:
														FLD_攻击++;
														num12 = 402;
														num33 = 402;
														goto case 333;
													case 333:
													case 402:
														num40++;
														num12 = 348;
														num33 = 348;
														goto case 198;
													case 198:
													case 348:
														num12 = 161;
														num33 = 161;
														goto case 161;
													case 361:
														num12 = 107;
														num33 = 107;
														goto case 107;
													case 107:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 353;
														num33 = 353;
														goto case 353;
													case 353:
														num12 = 83;
														num33 = 83;
														goto case 83;
													case 83:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 427;
														num33 = 427;
														goto case 427;
													case 289:
														if (num22 <= num26)
														{
															num12 = 305;
															num33 = 305;
															goto case 305;
														}
														num12 = 153;
														num33 = 153;
														goto case 153;
													case 305:
														if (num22 % 2 == 0)
														{
															num12 = 125;
															num33 = 125;
															goto case 125;
														}
														FLD_心 += 2;
														人物基本最大_MP += 4;
														num12 = 239;
														num33 = 239;
														goto case 239;
													case 125:
														FLD_心++;
														人物基本最大_MP += 2;
														num12 = 309;
														num33 = 309;
														goto case 239;
													case 239:
													case 309:
														num22++;
														num12 = 254;
														num33 = 254;
														goto case 254;
													case 254:
													case 420:
														num12 = 289;
														num33 = 289;
														goto case 289;
													case 153:
														num12 = 234;
														num33 = 234;
														goto case 234;
													case 234:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 248;
														num33 = 248;
														goto case 248;
													case 248:
														num12 = 253;
														num33 = 253;
														goto case 253;
													case 253:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 16;
														num33 = 16;
														goto case 16;
													case 16:
														FLD_命中 += 41;
														FLD_回避 += 67;
														FLD_心 += 75;
														FLD_力 += 100;
														FLD_体 += 52;
														FLD_身 += 99;
														num12 = 122;
														num33 = 122;
														goto case 22;
													case 412:
														if (Player_Level < 130)
														{
															goto case 449;
														}
														num12 = 111;
														num33 = 111;
														goto case 111;
													case 111:
														num14 += 5;
														num12 = 449;
														num33 = 449;
														goto case 449;
													case 405:
														FLD_命中 += 12;
														FLD_回避 += 27;
														FLD_心 += 51;
														FLD_力 += 147;
														FLD_体 += 52;
														FLD_身 += 53;
														num12 = 282;
														num33 = 282;
														goto case 22;
													case 401:
														if (num6 <= num7)
														{
															num12 = 137;
															num33 = 137;
															goto case 137;
														}
														num12 = 48;
														num33 = 48;
														goto case 48;
													case 137:
														if (num6 % 2 == 0)
														{
															num12 = 23;
															num33 = 23;
															goto case 23;
														}
														人物基本最大_MP += 8;
														FLD_心 += 4;
														num12 = 36;
														num33 = 36;
														goto case 27;
													case 23:
														人物基本最大_MP += 6;
														FLD_心 += 3;
														num12 = 27;
														num33 = 27;
														goto case 27;
													case 27:
													case 36:
														num6++;
														num12 = 60;
														num33 = 60;
														goto case 60;
													case 60:
													case 393:
														num12 = 401;
														num33 = 401;
														goto case 401;
													case 48:
														num12 = 40;
														num33 = 40;
														goto case 40;
													case 40:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 304;
														num33 = 304;
														goto case 304;
													case 304:
														num12 = 196;
														num33 = 196;
														goto case 196;
													case 196:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 9;
														num33 = 9;
														goto case 9;
													case 9:
														FLD_命中 += 21;
														FLD_回避 += 46;
														FLD_心 += 169;
														FLD_力 += 96;
														FLD_体 += 48;
														FLD_身 += 53;
														num12 = 169;
														num33 = 169;
														goto case 22;
													case 397:
														num12 = 151;
														num33 = 151;
														goto case 151;
													case 151:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 405;
														num33 = 405;
														goto case 405;
													case 395:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 294;
														num33 = 294;
														goto case 294;
													case 294:
														FLD_命中 += 12;
														FLD_回避 += 27;
														FLD_心 += 51;
														FLD_力 += 147;
														FLD_体 += 52;
														FLD_身 += 53;
														num12 = 22;
														num33 = 22;
														goto case 22;
													case 390:
														if (Player_Level >= 130)
														{
															num12 = 86;
															num33 = 86;
															goto case 86;
														}
														goto case 216;
													case 86:
														num8 += 5;
														num12 = 216;
														num33 = 216;
														goto case 216;
													case 216:
														人物基本最大_HP = 133 + (num8 - 1) * 7;
														人物基本最大_MP = 118 + (num8 - 1) * 2;
														FLD_攻击 = 13 + (int)((double)(num8 - 1) * 1.5);
														FLD_防御 = 11 + (num8 - 1);
														FLD_命中 = 2 + (int)((double)(num8 - 1) / 3.4 + 0.5);
														FLD_回避 = 3 + (int)((double)(num8 - 1) / 2.0 + 0.5);
														FLD_心 = 9 + (num8 - 1);
														FLD_力 = 13 + (num8 - 1) * 3;
														FLD_体 = 11 + (num8 - 1);
														FLD_身 = 7 + (num8 - 1);
														num12 = 173;
														num33 = 173;
														goto case 173;
													case 173:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 331;
														num33 = 331;
														goto case 331;
													case 331:
														num12 = 395;
														num33 = 395;
														goto case 395;
													case 383:
														if (Player_Level >= 130)
														{
															num12 = 360;
															num33 = 360;
															goto case 360;
														}
														goto case 222;
													case 360:
														num10 += 5;
														num12 = 222;
														num33 = 222;
														goto case 222;
													case 222:
														人物基本最大_HP = 145 + (num10 - 1) * 12;
														人物基本最大_MP = 116 + (num10 - 1) * 2;
														FLD_攻击 = 8;
														FLD_防御 = 15;
														FLD_命中 = 2 + (int)((double)(num10 - 1) / 3.0 + 0.5);
														FLD_回避 = 4 + (int)((double)(num10 - 1) / 3.0 + 0.5);
														FLD_心 = 8 + (num10 - 1);
														FLD_力 = 8;
														FLD_体 = 15;
														FLD_身 = 9 + (num10 - 1);
														num11 = 2;
														num12 = 225;
														num33 = 225;
														goto case 170;
													case 30:
														if (num11 <= num10)
														{
															num12 = 117;
															num33 = 117;
															goto case 117;
														}
														num12 = 63;
														num33 = 63;
														goto case 63;
													case 117:
														if (num11 % 2 == 0)
														{
															num12 = 314;
															num33 = 314;
															goto case 314;
														}
														FLD_力 += 2;
														FLD_体 += 2;
														FLD_攻击 += 2;
														FLD_防御 += 2;
														num12 = 108;
														num33 = 108;
														goto case 108;
													case 314:
														FLD_力++;
														FLD_体++;
														FLD_攻击++;
														FLD_防御++;
														num12 = 208;
														num33 = 208;
														goto case 108;
													case 108:
													case 208:
														num11++;
														num12 = 170;
														num33 = 170;
														goto case 170;
													case 170:
													case 225:
														num12 = 30;
														num33 = 30;
														goto case 30;
													case 63:
														num12 = 52;
														num33 = 52;
														goto case 52;
													case 52:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 99;
														num33 = 99;
														goto case 99;
													case 99:
														num12 = 367;
														num33 = 367;
														goto case 367;
													case 367:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 159;
														num33 = 159;
														goto case 159;
													case 159:
														FLD_命中 += 18;
														FLD_回避 += 57;
														FLD_心 += 50;
														FLD_力 += 76;
														FLD_体 += 77;
														FLD_身 += 54;
														num12 = 325;
														num33 = 325;
														goto case 22;
													case 382:
														if (Player_Level >= 130)
														{
															num12 = 211;
															num33 = 211;
															goto case 211;
														}
														goto case 54;
													case 211:
														num7 += 5;
														num12 = 54;
														num33 = 54;
														goto case 54;
													case 54:
														人物基本最大_HP = 124 + (num7 - 1) * 7;
														人物基本最大_MP = 136;
														FLD_攻击 = 7 + (int)((double)(num7 - 1) * 2.1);
														FLD_防御 = 8 + (num7 - 1);
														FLD_命中 = 2 + (int)((double)num7 / 4.0 + 0.5);
														FLD_回避 = 3 + (int)((double)num7 / 3.0 + 0.5);
														FLD_心 = 18;
														FLD_力 = 7 + (num7 - 1) * 2;
														FLD_体 = 8 + (num7 - 1);
														FLD_身 = 7 + (num7 - 1);
														num6 = 2;
														num12 = 393;
														num33 = 393;
														goto case 60;
													case 13:
													case 381:
														num13++;
														num12 = 337;
														num33 = 337;
														goto case 88;
													case 10:
														if (num13 <= num27)
														{
															num12 = 351;
															num33 = 351;
															goto case 351;
														}
														num12 = 189;
														num33 = 189;
														goto case 189;
													case 351:
														if (num13 % 2 == 0)
														{
															num12 = 2;
															num33 = 2;
															goto case 2;
														}
														FLD_回避++;
														FLD_力 += 3;
														FLD_攻击 += 3;
														num12 = 381;
														num33 = 381;
														goto case 13;
													case 2:
														FLD_回避 += 2;
														FLD_力 += 2;
														FLD_攻击 += 2;
														num12 = 13;
														num33 = 13;
														goto case 13;
													case 88:
													case 337:
														num12 = 10;
														num33 = 10;
														goto case 10;
													case 189:
														num12 = 255;
														num33 = 255;
														goto case 255;
													case 255:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 350;
														num33 = 350;
														goto case 350;
													case 350:
														num12 = 142;
														num33 = 142;
														goto case 142;
													case 142:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 358;
														num33 = 358;
														goto case 358;
													case 358:
														FLD_命中 += 31;
														FLD_回避 += 71;
														FLD_心 += 99;
														FLD_力 += 118;
														FLD_体 += 49;
														FLD_身 += 143;
														num12 = 359;
														num33 = 359;
														goto case 22;
													case 366:
														if (Player_Level >= 130)
														{
															num12 = 120;
															num33 = 120;
															goto case 120;
														}
														goto case 246;
													case 120:
														num16 += 5;
														num12 = 246;
														num33 = 246;
														goto case 246;
													case 246:
														人物基本最大_HP = 124 + (num16 - 1) * 7;
														人物基本最大_MP = 136;
														FLD_攻击 = 7 + (int)((double)(num16 - 1) * 1.5);
														FLD_防御 = 8 + (num16 - 1);
														FLD_命中 = 2 + (int)((double)num16 / 4.0 + 0.5);
														FLD_回避 = 3 + (int)((double)num16 / 3.0 + 0.5);
														FLD_心 = 18;
														FLD_力 = 7 + (num16 - 1) * 2;
														FLD_体 = 8 + (num16 - 1);
														FLD_身 = 7 + (num16 - 1);
														num36 = 2;
														num12 = 154;
														num33 = 154;
														goto case 154;
													case 342:
														if (Player_Level < 130)
														{
															goto case 442;
														}
														num12 = 260;
														num33 = 260;
														goto case 260;
													case 260:
														num37 += 5;
														num12 = 442;
														num33 = 442;
														goto case 442;
													case 96:
													case 327:
														num18++;
														num12 = 92;
														num33 = 92;
														goto case 92;
													case 267:
														if (num18 <= num28)
														{
															num12 = 201;
															num33 = 201;
															goto case 201;
														}
														num12 = 138;
														num33 = 138;
														goto case 138;
													case 201:
														if (num18 % 2 == 0)
														{
															num12 = 311;
															num33 = 311;
															goto case 311;
														}
														FLD_力 += 2;
														FLD_体 += 2;
														FLD_攻击 += 2;
														FLD_防御 += 2;
														num12 = 96;
														num33 = 96;
														goto case 96;
													case 311:
														FLD_力++;
														FLD_体++;
														FLD_攻击++;
														FLD_防御++;
														num12 = 327;
														num33 = 327;
														goto case 96;
													case 92:
													case 116:
														num12 = 267;
														num33 = 267;
														goto case 267;
													case 138:
														num12 = 85;
														num33 = 85;
														goto case 85;
													case 85:
														if (Player_Job_leve < 6)
														{
															goto case 22;
														}
														num12 = 78;
														num33 = 78;
														goto case 78;
													case 78:
														num12 = 152;
														num33 = 152;
														goto case 152;
													case 152:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 97;
														num33 = 97;
														goto case 97;
													case 97:
														FLD_命中 += 17;
														FLD_回避 += 27;
														FLD_心 += 50;
														FLD_力 += 76;
														FLD_体 += 77;
														FLD_身 += 54;
														num12 = 296;
														num33 = 296;
														goto case 22;
													case 326:
														num19 += 5;
														num12 = 207;
														num33 = 207;
														goto case 207;
													case 207:
														人物基本最大_HP = 133 + (num19 - 1) * 7;
														人物基本最大_MP = 118 + (num19 - 1) * 2;
														FLD_攻击 = 13 + (num19 - 1) * 3;
														FLD_防御 = 11 + (num19 - 1);
														FLD_命中 = 2 + (int)((double)(num19 - 1) / 3.4 + 0.5);
														FLD_回避 = 3 + (int)((double)(num19 - 1) / 2.0 + 0.5);
														FLD_心 = 9 + (num19 - 1);
														FLD_力 = 13 + (num19 - 1) * 3;
														FLD_体 = 11 + (num19 - 1);
														FLD_身 = 7 + (num19 - 1);
														num12 = 217;
														num33 = 217;
														goto case 217;
													case 217:
														if (Player_Level < 115)
														{
															goto case 22;
														}
														num12 = 397;
														num33 = 397;
														goto case 397;
													case 276:
														if (Player_Level >= 130)
														{
															num12 = 241;
															num33 = 241;
															goto case 241;
														}
														goto case 35;
													case 241:
														num27 += 5;
														num12 = 35;
														num33 = 35;
														goto case 35;
													case 35:
														人物基本最大_HP = 133 + (num27 - 1) * 6;
														人物基本最大_MP = 118 + (num27 - 1) * 4;
														FLD_攻击 = 11;
														FLD_防御 = 9 + (num27 - 1);
														FLD_命中 = 3 + (num27 - 1);
														FLD_回避 = 5;
														FLD_心 = 9 + (num27 - 1) * 2;
														FLD_力 = 11;
														FLD_体 = 9 + (num27 - 1);
														FLD_身 = 11 + (num27 - 1) * 3;
														num13 = 2;
														num12 = 88;
														num33 = 88;
														goto case 88;
													case 262:
														num26 += 5;
														num12 = 67;
														num33 = 67;
														goto case 67;
													case 67:
														人物基本最大_HP = 133 + (num26 - 1) * 9;
														人物基本最大_MP = 118;
														FLD_攻击 = 11 + (num26 - 1) * 2;
														FLD_防御 = 11 + num26 - 1;
														FLD_命中 = 2 + (num26 - 1);
														FLD_回避 = 4 + (num26 - 1);
														FLD_心 = 9;
														FLD_力 = 11 + (num26 - 1) * 2;
														FLD_体 = 11 + (num26 - 1);
														FLD_身 = 9 + (num26 - 1) * 2;
														num22 = 2;
														num12 = 420;
														num33 = 420;
														goto case 254;
													case 236:
														人物基本最大_HP = 145 + (num28 - 1) * 12;
														人物基本最大_MP = 116 + (num28 - 1) * 2;
														FLD_攻击 = 8;
														FLD_防御 = 15;
														FLD_命中 = 2 + (int)((double)(num28 - 1) / 2.9 + 0.5);
														FLD_回避 = 4 + (int)((double)(num28 - 1) / 1.9 + 0.5);
														FLD_心 = 8 + (num28 - 1);
														FLD_力 = 8;
														FLD_体 = 15;
														FLD_身 = 9 + (num28 - 1);
														num18 = 2;
														num12 = 116;
														num33 = 116;
														goto case 92;
													case 209:
														num28 += 5;
														num12 = 236;
														num33 = 236;
														goto case 236;
													case 190:
														if (Player_Level < 130)
														{
															goto case 236;
														}
														num12 = 209;
														num33 = 209;
														goto case 209;
													case 185:
														if (Player_Level >= 130)
														{
															num12 = 262;
															num33 = 262;
															goto case 262;
														}
														goto case 67;
													case 180:
														num25 += 5;
														num12 = 171;
														num33 = 171;
														goto case 171;
													case 171:
														人物基本最大_HP = 145 + (num25 - 1) * 12;
														人物基本最大_MP = 114 + (num25 - 1) * 2;
														FLD_攻击 = 9;
														FLD_防御 = 16 + (num25 - 1) * 2;
														FLD_命中 = 2 + (int)((double)(num25 - 1) / 3.0 + 0.5);
														FLD_回避 = 4 + (int)((double)(num25 - 1) / 2.0 + 0.5);
														FLD_心 = 7 + (num25 - 1);
														FLD_力 = 9;
														FLD_体 = 16 + (num25 - 1) * 2;
														FLD_身 = 8;
														num24 = 2;
														num12 = 456;
														num33 = 456;
														goto case 291;
													case 157:
														if (Player_Level >= 130)
														{
															num12 = 64;
															num33 = 64;
															goto case 64;
														}
														goto case 136;
													case 64:
														num34 += 5;
														num12 = 136;
														num33 = 136;
														goto case 136;
													case 136:
														人物基本最大_HP = 133 + (num34 - 1) * 9;
														人物基本最大_MP = 118;
														FLD_攻击 = 11 + (num34 - 1) * 2;
														FLD_防御 = 11 + (num34 - 1);
														FLD_命中 = 2;
														FLD_回避 = 4 + (num34 - 1);
														FLD_心 = 9;
														FLD_力 = 11 + (num34 - 1) * 2;
														FLD_体 = 11 + (num34 - 1);
														FLD_身 = 9 + (num34 - 1) * 2;
														num23 = 2;
														num12 = 218;
														num33 = 218;
														goto case 20;
													case 113:
														num12 = 167;
														num33 = 167;
														goto case 22;
													case 91:
														if (Player_Level >= 130)
														{
															num12 = 326;
															num33 = 326;
															goto case 326;
														}
														goto case 207;
													case 89:
														num39 += 5;
														num12 = 424;
														num33 = 424;
														goto case 424;
													case 82:
														if (Player_Level >= 130)
														{
															num12 = 180;
															num33 = 180;
															goto case 180;
														}
														goto case 171;
													case 24:
														if (Player_Level < 130)
														{
															goto case 424;
														}
														num12 = 89;
														num33 = 89;
														goto case 89;
													case 32:
														if (Player_Job == 1)
														{
															num12 = 50;
															num33 = 50;
															goto case 50;
														}
														num12 = 45;
														num33 = 45;
														goto case 45;
													case 45:
														if (Player_Job == 2)
														{
															num12 = 172;
															num33 = 172;
															goto case 172;
														}
														num12 = 398;
														num33 = 398;
														goto case 398;
													case 50:
														FLD_攻击 += 70;
														FLD_防御 += 97;
														人物基本最大_HP += 1223;
														人物基本最大_MP += 1177;
														num12 = 441;
														num33 = 441;
														goto case 1;
													case 124:
														num12 = 297;
														num33 = 297;
														goto case 1;
													case 166:
														num12 = 75;
														num33 = 75;
														goto case 1;
													case 172:
														FLD_攻击 += 76;
														FLD_防御 += 84;
														人物基本最大_HP += 1223;
														人物基本最大_MP += 1130;
														num12 = 446;
														num33 = 446;
														goto case 1;
													case 219:
														if (Player_Job == 1)
														{
															num12 = 258;
															num33 = 258;
															goto case 258;
														}
														num12 = 158;
														num33 = 158;
														goto case 158;
													case 158:
														if (Player_Job == 2)
														{
															num12 = 414;
															num33 = 414;
															goto case 414;
														}
														num12 = 365;
														num33 = 365;
														goto case 365;
													case 220:
														if (Player_Job == 11)
														{
															num12 = 438;
															num33 = 438;
															goto case 438;
														}
														FLD_攻击 += 15;
														FLD_防御 += 15;
														人物基本最大_HP += 150;
														人物基本最大_MP += 150;
														num12 = 308;
														num33 = 308;
														goto case 1;
													case 233:
														num12 = 206;
														num33 = 206;
														goto case 1;
													case 258:
														FLD_攻击 += 37;
														FLD_防御 += 54;
														人物基本最大_HP += 613;
														人物基本最大_MP += 649;
														num12 = 15;
														num33 = 15;
														goto case 1;
													case 283:
														num12 = 293;
														num33 = 293;
														goto case 1;
													case 318:
														if (Player_Job == 1)
														{
															num12 = 406;
															num33 = 406;
															goto case 406;
														}
														num12 = 200;
														num33 = 200;
														goto case 200;
													case 200:
														if (Player_Job == 2)
														{
															num12 = 130;
															num33 = 130;
															goto case 130;
														}
														num12 = 0;
														num33 = 0;
														goto case 0;
													case 130:
														FLD_攻击 += 223;
														FLD_防御 += 169;
														人物基本最大_HP += 2280;
														人物基本最大_MP += 2314;
														num12 = 430;
														num33 = 430;
														goto case 1;
													case 0:
														if (Player_Job == 3)
														{
															num12 = 123;
															num33 = 123;
															goto case 123;
														}
														num12 = 141;
														num33 = 141;
														goto case 141;
													case 123:
														FLD_攻击 += 235;
														FLD_防御 += 180;
														人物基本最大_HP += 2417;
														人物基本最大_MP += 2413;
														num12 = 379;
														num33 = 379;
														goto case 1;
													case 141:
														if (Player_Job == 4)
														{
															num12 = 19;
															num33 = 19;
															goto case 19;
														}
														num12 = 385;
														num33 = 385;
														goto case 385;
													case 19:
														FLD_攻击 += 238;
														FLD_防御 += 163;
														人物基本最大_HP += 2417;
														人物基本最大_MP += 2361;
														num12 = 432;
														num33 = 432;
														goto case 1;
													case 365:
														if (Player_Job == 3)
														{
															num12 = 419;
															num33 = 419;
															goto case 419;
														}
														num12 = 363;
														num33 = 363;
														goto case 363;
													case 363:
														if (Player_Job == 4)
														{
															num12 = 413;
															num33 = 413;
															goto case 413;
														}
														num12 = 257;
														num33 = 257;
														goto case 257;
													case 257:
														if (Player_Job == 5)
														{
															num12 = 230;
															num33 = 230;
															goto case 230;
														}
														num12 = 77;
														num33 = 77;
														goto case 77;
													case 230:
														FLD_攻击 += 35;
														FLD_防御 += 41;
														人物基本最大_HP += 577;
														人物基本最大_MP += 750;
														num12 = 177;
														num33 = 177;
														goto case 1;
													case 77:
														if (Player_Job == 6)
														{
															num12 = 235;
															num33 = 235;
															goto case 235;
														}
														num12 = 439;
														num33 = 439;
														goto case 439;
													case 235:
														FLD_攻击 += 40;
														FLD_防御 += 42;
														人物基本最大_HP += 577;
														人物基本最大_MP += 745;
														num12 = 129;
														num33 = 129;
														goto case 1;
													case 374:
														if (Player_Job == 11)
														{
															num12 = 266;
															num33 = 266;
															goto case 266;
														}
														FLD_攻击 += 30;
														FLD_防御 += 30;
														人物基本最大_HP += 350;
														人物基本最大_MP += 350;
														num12 = 426;
														num33 = 426;
														goto case 1;
													case 266:
														FLD_攻击 += 30;
														FLD_防御 += 30;
														人物基本最大_HP += 175;
														人物基本最大_MP += 175;
														num12 = 447;
														num33 = 447;
														goto case 1;
													case 385:
														if (Player_Job == 5)
														{
															num12 = 273;
															num33 = 273;
															goto case 273;
														}
														num12 = 150;
														num33 = 150;
														goto case 150;
													case 273:
														FLD_攻击 += 194;
														FLD_防御 += 148;
														人物基本最大_HP += 2144;
														人物基本最大_MP += 2785;
														num12 = 59;
														num33 = 59;
														goto case 1;
													case 150:
														if (Player_Job == 6)
														{
															num12 = 155;
															num33 = 155;
															goto case 155;
														}
														num12 = 307;
														num33 = 307;
														goto case 307;
													case 155:
														FLD_攻击 += 220;
														FLD_防御 += 150;
														人物基本最大_HP += 2144;
														人物基本最大_MP += 2766;
														num12 = 391;
														num33 = 391;
														goto case 1;
													case 307:
														if (Player_Job == 7)
														{
															num12 = 274;
															num33 = 274;
															goto case 274;
														}
														num12 = 340;
														num33 = 340;
														goto case 340;
													case 274:
														FLD_攻击 += 222;
														FLD_防御 += 153;
														人物基本最大_HP += 2225;
														人物基本最大_MP += 2827;
														num12 = 175;
														num33 = 175;
														goto case 1;
													case 340:
														if (Player_Job == 8)
														{
															num12 = 191;
															num33 = 191;
															goto case 191;
														}
														num12 = 119;
														num33 = 119;
														goto case 119;
													case 191:
														FLD_攻击 += 207;
														FLD_防御 += 195;
														人物基本最大_HP += 2280;
														人物基本最大_MP += 2411;
														num12 = 341;
														num33 = 341;
														goto case 1;
													case 119:
														if (Player_Job == 9)
														{
															num12 = 435;
															num33 = 435;
															goto case 435;
														}
														num12 = 295;
														num33 = 295;
														goto case 295;
													case 295:
														if (Player_Job == 10)
														{
															num12 = 144;
															num33 = 144;
															goto case 144;
														}
														num12 = 163;
														num33 = 163;
														goto case 163;
													case 144:
														FLD_攻击 += 223;
														FLD_防御 += 211;
														人物基本最大_HP += 2371;
														人物基本最大_MP += 2411;
														num12 = 12;
														num33 = 12;
														goto case 1;
													case 163:
														if (Player_Job == 11)
														{
															num12 = 47;
															num33 = 47;
															goto case 47;
														}
														num12 = 279;
														num33 = 279;
														goto case 279;
													case 47:
														FLD_攻击 += 202;
														FLD_防御 += 114;
														人物基本最大_HP += 1234;
														人物基本最大_MP += 2204;
														num12 = 322;
														num33 = 322;
														goto case 1;
													case 279:
														if (Player_Job == 12)
														{
															num12 = 377;
															num33 = 377;
															goto case 377;
														}
														num12 = 104;
														num33 = 104;
														goto case 104;
													case 377:
														FLD_攻击 += 235;
														FLD_防御 += 180;
														人物基本最大_HP += 2417;
														人物基本最大_MP += 2413;
														num12 = 339;
														num33 = 339;
														goto case 1;
													case 104:
														if (Player_Job == 13)
														{
															num12 = 11;
															num33 = 11;
															goto case 11;
														}
														goto case 1;
													case 11:
														FLD_攻击 += 194;
														FLD_防御 += 148;
														人物基本最大_HP += 2144;
														人物基本最大_MP += 2785;
														num12 = 302;
														num33 = 302;
														goto case 1;
													case 398:
														if (Player_Job == 3)
														{
															num12 = 284;
															num33 = 284;
															goto case 284;
														}
														num12 = 193;
														num33 = 193;
														goto case 193;
													case 284:
														FLD_攻击 += 94;
														FLD_防御 += 90;
														人物基本最大_HP += 1296;
														人物基本最大_MP += 1178;
														num12 = 156;
														num33 = 156;
														goto case 1;
													case 193:
														if (Player_Job == 4)
														{
															num12 = 315;
															num33 = 315;
															goto case 315;
														}
														num12 = 399;
														num33 = 399;
														goto case 399;
													case 315:
														FLD_攻击 += 81;
														FLD_防御 += 82;
														人物基本最大_HP += 1296;
														人物基本最大_MP += 1152;
														num12 = 455;
														num33 = 455;
														goto case 1;
													case 399:
														if (Player_Job == 5)
														{
															num12 = 26;
															num33 = 26;
															goto case 26;
														}
														num12 = 407;
														num33 = 407;
														goto case 407;
													case 26:
														FLD_攻击 += 66;
														FLD_防御 += 74;
														人物基本最大_HP += 1150;
														人物基本最大_MP += 1359;
														num12 = 429;
														num33 = 429;
														goto case 1;
													case 406:
														FLD_攻击 += 207;
														FLD_防御 += 195;
														人物基本最大_HP += 2280;
														人物基本最大_MP += 2411;
														num12 = 243;
														num33 = 243;
														goto case 1;
													case 407:
														if (Player_Job == 6)
														{
															num12 = 364;
															num33 = 364;
															goto case 364;
														}
														num12 = 174;
														num33 = 174;
														goto case 174;
													case 364:
														FLD_攻击 += 75;
														FLD_防御 += 75;
														人物基本最大_HP += 1150;
														人物基本最大_MP += 1350;
														num12 = 134;
														num33 = 134;
														goto case 1;
													case 174:
														if (Player_Job == 7)
														{
															num12 = 440;
															num33 = 440;
															goto case 440;
														}
														num12 = 272;
														num33 = 272;
														goto case 272;
													case 272:
														if (Player_Job == 8)
														{
															num12 = 227;
															num33 = 227;
															goto case 227;
														}
														num12 = 394;
														num33 = 394;
														goto case 394;
													case 227:
														FLD_攻击 += 70;
														FLD_防御 += 97;
														人物基本最大_HP += 1223;
														人物基本最大_MP += 1176;
														num12 = 345;
														num33 = 345;
														goto case 1;
													case 394:
														if (Player_Job == 9)
														{
															num12 = 76;
															num33 = 76;
															goto case 76;
														}
														num12 = 56;
														num33 = 56;
														goto case 56;
													case 76:
														FLD_攻击 += 76;
														FLD_防御 += 84;
														人物基本最大_HP += 1223;
														人物基本最大_MP += 1130;
														num12 = 396;
														num33 = 396;
														goto case 1;
													case 56:
														if (Player_Job == 10)
														{
															num12 = 408;
															num33 = 408;
															goto case 408;
														}
														num12 = 290;
														num33 = 290;
														goto case 290;
													case 290:
														if (Player_Job == 11)
														{
															num12 = 418;
															num33 = 418;
															goto case 418;
														}
														num12 = 415;
														num33 = 415;
														goto case 415;
													case 408:
														FLD_攻击 += 76;
														FLD_防御 += 105;
														人物基本最大_HP += 1272;
														人物基本最大_MP += 1177;
														num12 = 37;
														num33 = 37;
														goto case 1;
													case 413:
														FLD_攻击 += 43;
														FLD_防御 += 45;
														人物基本最大_HP += 650;
														人物基本最大_MP += 636;
														num12 = 335;
														num33 = 335;
														goto case 1;
													case 414:
														FLD_攻击 += 40;
														FLD_防御 += 47;
														人物基本最大_HP += 613;
														人物基本最大_MP += 624;
														num12 = 448;
														num33 = 448;
														goto case 1;
													case 415:
														if (Player_Job == 12)
														{
															num12 = 65;
															num33 = 65;
															goto case 65;
														}
														num12 = 261;
														num33 = 261;
														goto case 261;
													case 65:
														FLD_攻击 += 94;
														FLD_防御 += 90;
														人物基本最大_HP += 1296;
														人物基本最大_MP += 1178;
														num12 = 215;
														num33 = 215;
														goto case 1;
													case 261:
														if (Player_Job == 13)
														{
															num12 = 34;
															num33 = 34;
															goto case 34;
														}
														goto case 1;
													case 34:
														FLD_攻击 += 66;
														FLD_防御 += 74;
														人物基本最大_HP += 1150;
														人物基本最大_MP += 1359;
														num12 = 224;
														num33 = 224;
														goto case 1;
													case 418:
														FLD_攻击 += 69;
														FLD_防御 += 57;
														人物基本最大_HP += 662;
														人物基本最大_MP += 1076;
														num12 = 192;
														num33 = 192;
														goto case 1;
													case 419:
														FLD_攻击 += 50;
														FLD_防御 += 50;
														人物基本最大_HP += 650;
														人物基本最大_MP += 650;
														num12 = 160;
														num33 = 160;
														goto case 1;
													case 423:
														if (Player_Job == 11)
														{
															num12 = 247;
															num33 = 247;
															goto case 247;
														}
														FLD_攻击 += 5;
														FLD_防御 += 5;
														人物基本最大_HP += 50;
														人物基本最大_MP += 50;
														num12 = 128;
														num33 = 128;
														goto case 1;
													case 247:
														FLD_攻击 += 5;
														FLD_防御 += 5;
														人物基本最大_HP += 25;
														人物基本最大_MP += 25;
														num12 = 131;
														num33 = 131;
														goto case 1;
													case 435:
														FLD_攻击 += 223;
														FLD_防御 += 169;
														人物基本最大_HP += 2280;
														人物基本最大_MP += 2314;
														num12 = 98;
														num33 = 98;
														goto case 1;
													case 438:
														FLD_攻击 += 15;
														FLD_防御 += 15;
														人物基本最大_HP += 75;
														人物基本最大_MP += 75;
														num12 = 352;
														num33 = 352;
														goto case 1;
													case 439:
														if (Player_Job == 7)
														{
															num12 = 369;
															num33 = 369;
															goto case 369;
														}
														num12 = 102;
														num33 = 102;
														goto case 102;
													case 369:
														FLD_攻击 += 40;
														FLD_防御 += 43;
														人物基本最大_HP += 598;
														人物基本最大_MP += 762;
														num12 = 347;
														num33 = 347;
														goto case 1;
													case 102:
														if (Player_Job == 8)
														{
															num12 = 223;
															num33 = 223;
															goto case 223;
														}
														num12 = 146;
														num33 = 146;
														goto case 146;
													case 223:
														FLD_攻击 += 37;
														FLD_防御 += 54;
														人物基本最大_HP += 613;
														人物基本最大_MP += 649;
														num12 = 370;
														num33 = 370;
														goto case 1;
													case 146:
														if (Player_Job == 9)
														{
															num12 = 58;
															num33 = 58;
															goto case 58;
														}
														num12 = 14;
														num33 = 14;
														goto case 14;
													case 58:
														FLD_攻击 += 40;
														FLD_防御 += 47;
														人物基本最大_HP += 613;
														人物基本最大_MP += 624;
														num12 = 453;
														num33 = 453;
														goto case 1;
													case 14:
														if (Player_Job == 10)
														{
															num12 = 90;
															num33 = 90;
															goto case 90;
														}
														num12 = 324;
														num33 = 324;
														goto case 324;
													case 90:
														FLD_攻击 += 40;
														FLD_防御 += 59;
														人物基本最大_HP += 638;
														人物基本最大_MP += 649;
														num12 = 316;
														num33 = 316;
														goto case 1;
													case 324:
														if (Player_Job == 11)
														{
															num12 = 251;
															num33 = 251;
															goto case 251;
														}
														num12 = 182;
														num33 = 182;
														goto case 182;
													case 251:
														FLD_攻击 += 37;
														FLD_防御 += 32;
														人物基本最大_HP += 332;
														人物基本最大_MP += 594;
														num12 = 74;
														num33 = 74;
														goto case 1;
													case 182:
														if (Player_Job == 12)
														{
															num12 = 264;
															num33 = 264;
															goto case 264;
														}
														num12 = 319;
														num33 = 319;
														goto case 319;
													case 264:
														FLD_攻击 += 50;
														FLD_防御 += 50;
														人物基本最大_HP += 650;
														人物基本最大_MP += 650;
														num12 = 164;
														num33 = 164;
														goto case 1;
													case 319:
														if (Player_Job == 13)
														{
															num12 = 256;
															num33 = 256;
															goto case 256;
														}
														goto case 1;
													case 256:
														FLD_攻击 += 35;
														FLD_防御 += 41;
														人物基本最大_HP += 577;
														人物基本最大_MP += 750;
														num12 = 321;
														num33 = 321;
														goto case 1;
													case 440:
														FLD_攻击 += 76;
														FLD_防御 += 76;
														人物基本最大_HP += 1193;
														人物基本最大_MP += 1380;
														num12 = 1;
														num33 = 1;
														goto case 1;
													case 451:
														num12 = 417;
														num33 = 417;
														goto case 1;
													case 1:
													case 4:
													case 12:
													case 15:
													case 21:
													case 37:
													case 39:
													case 42:
													case 44:
													case 55:
													case 59:
													case 74:
													case 75:
													case 81:
													case 98:
													case 106:
													case 121:
													case 127:
													case 128:
													case 129:
													case 131:
													case 133:
													case 134:
													case 135:
													case 149:
													case 156:
													case 160:
													case 164:
													case 165:
													case 175:
													case 177:
													case 178:
													case 181:
													case 184:
													case 192:
													case 194:
													case 195:
													case 205:
													case 206:
													case 213:
													case 214:
													case 215:
													case 224:
													case 238:
													case 243:
													case 249:
													case 270:
													case 280:
													case 281:
													case 288:
													case 293:
													case 297:
													case 298:
													case 300:
													case 302:
													case 308:
													case 310:
													case 313:
													case 316:
													case 320:
													case 321:
													case 322:
													case 323:
													case 332:
													case 335:
													case 339:
													case 341:
													case 343:
													case 345:
													case 347:
													case 349:
													case 352:
													case 370:
													case 378:
													case 379:
													case 380:
													case 388:
													case 389:
													case 391:
													case 392:
													case 396:
													case 400:
													case 403:
													case 404:
													case 410:
													case 417:
													case 426:
													case 429:
													case 430:
													case 431:
													case 432:
													case 433:
													case 434:
													case 441:
													case 443:
													case 446:
													case 447:
													case 448:
													case 450:
													case 452:
													case 453:
													case 455:
														FLD_最大攻击 = FLD_攻击;
														计算人物装备数据();
														计算人物制作等级();
														return;
													case 368:
														goto IL_4572;
													case 252:
														goto IL_4a28;
													case 3:
														goto IL_4edc;
													case 409:
														goto IL_5393;
													case 375:
													case 422:
														goto IL_5854;
													case 384:
														goto IL_5861;
													case 265:
														goto IL_5877;
													case 140:
														goto IL_589f;
													case 317:
														goto IL_58b2;
													case 148:
														goto IL_58cd;
													case 250:
														goto IL_58f1;
													case 312:
														goto IL_5933;
													case 285:
													case 437:
														goto IL_5943;
													case 69:
														goto IL_594d;
													case 259:
														goto IL_5978;
													case 212:
														goto IL_59ae;
													case 79:
														goto IL_59e0;
													case 29:
														goto IL_5a21;
													case 46:
														goto IL_5a31;
													case 229:
													case 268:
													case 306:
													case 329:
													case 372:
													case 421:
														goto IL_5a68;
													case 51:
													case 139:
														goto IL_5a82;
													case 68:
														goto IL_5a8c;
													case 330:
														goto IL_5abb;
													case 346:
														goto IL_5af3;
													case 355:
														goto IL_5b26;
													case 278:
														goto IL_5b4c;
													case 53:
														goto IL_5b56;
													case 49:
													case 168:
														goto IL_5b85;
													case 373:
														goto IL_5ba2;
													case 17:
														goto IL_5bc4;
													case 25:
													case 105:
														goto IL_5be1;
													case 31:
													case 271:
														goto IL_5bf8;
													case 444:
														goto IL_5c05;
													case 8:
														goto IL_5c2a;
													case 237:
														goto IL_5c45;
													case 33:
														goto IL_5c4f;
													case 118:
														goto IL_5c80;
													case 275:
														goto IL_5e25;
													case 5:
														goto IL_5e86;
													case 244:
														goto IL_5e96;
													case 95:
														goto IL_5ebe;
													case 387:
														goto IL_5f07;
													case 28:
														goto IL_5f2f;
													default:
														goto IL_5f38;
													}
													break;
													IL_5393:
													switch (num5)
													{
													default:
														num12 = 124;
														break;
													case 1:
														人物基本最大_HP += 2510;
														人物基本最大_MP += 2500;
														FLD_攻击 += 246;
														FLD_防御 += 267;
														num12 = 44;
														break;
													case 2:
														FLD_攻击 += 265;
														FLD_防御 += 232;
														人物基本最大_HP += 2510;
														人物基本最大_MP += 2400;
														num12 = 300;
														break;
													case 3:
														人物基本最大_HP += 2660;
														人物基本最大_MP += 2502;
														FLD_攻击 += 275;
														FLD_防御 += 247;
														num12 = 392;
														break;
													case 4:
														人物基本最大_HP += 2660;
														人物基本最大_MP += 2448;
														FLD_攻击 += 283;
														FLD_防御 += 224;
														num12 = 450;
														break;
													case 5:
														人物基本最大_HP += 2360;
														人物基本最大_MP += 2888;
														FLD_攻击 += 231;
														FLD_防御 += 203;
														num12 = 270;
														break;
													case 6:
														人物基本最大_HP += 2360;
														人物基本最大_MP += 2868;
														FLD_攻击 += 262;
														FLD_防御 += 206;
														num12 = 288;
														break;
													case 7:
														人物基本最大_HP += 2449;
														人物基本最大_MP += 2932;
														FLD_攻击 += 264;
														FLD_防御 += 210;
														num12 = 332;
														break;
													case 8:
														人物基本最大_HP += 2510;
														人物基本最大_MP += 2500;
														FLD_攻击 += 246;
														FLD_防御 += 267;
														num12 = 127;
														break;
													case 9:
														人物基本最大_HP += 2510;
														人物基本最大_MP += 2400;
														FLD_攻击 += 265;
														FLD_防御 += 232;
														num12 = 195;
														break;
													case 10:
														人物基本最大_HP += 2610;
														人物基本最大_MP += 2500;
														FLD_攻击 += 265;
														FLD_防御 += 289;
														num12 = 55;
														break;
													case 11:
														人物基本最大_HP += 1358;
														人物基本最大_MP += 2285;
														FLD_攻击 += 241;
														FLD_防御 += 157;
														num12 = 205;
														break;
													case 12:
														人物基本最大_HP += 2660;
														人物基本最大_MP += 2502;
														FLD_攻击 += 275;
														FLD_防御 += 247;
														num12 = 165;
														break;
													case 13:
														人物基本最大_HP += 2360;
														人物基本最大_MP += 2888;
														FLD_攻击 += 231;
														FLD_防御 += 203;
														num12 = 434;
														break;
													}
													continue;
													IL_4edc:
													switch (num32)
													{
													default:
														num12 = 451;
														break;
													case 1:
														人物基本最大_HP += 9488;
														人物基本最大_MP += 6860;
														FLD_攻击 += 684;
														FLD_防御 += 782;
														num12 = 388;
														break;
													case 2:
														人物基本最大_HP += 9488;
														人物基本最大_MP += 6586;
														FLD_攻击 += 737;
														FLD_防御 += 679;
														num12 = 431;
														break;
													case 3:
														人物基本最大_HP += 10055;
														人物基本最大_MP += 6865;
														FLD_攻击 += 750;
														FLD_防御 += 723;
														num12 = 410;
														break;
													case 4:
														人物基本最大_HP += 10055;
														人物基本最大_MP += 6717;
														FLD_攻击 += 787;
														FLD_防御 += 656;
														num12 = 121;
														break;
													case 5:
														人物基本最大_HP += 8921;
														人物基本最大_MP += 7925;
														FLD_攻击 += 643;
														FLD_防御 += 594;
														num12 = 81;
														break;
													case 6:
														人物基本最大_HP += 8921;
														人物基本最大_MP += 7870;
														FLD_攻击 += 729;
														FLD_防御 += 603;
														num12 = 323;
														break;
													case 7:
														人物基本最大_HP += 9258;
														人物基本最大_MP += 8045;
														FLD_攻击 += 735;
														FLD_防御 += 615;
														num12 = 452;
														break;
													case 8:
														人物基本最大_HP += 9488;
														人物基本最大_MP += 6860;
														FLD_攻击 += 684;
														FLD_防御 += 782;
														num12 = 184;
														break;
													case 9:
														人物基本最大_HP += 9488;
														人物基本最大_MP += 6586;
														FLD_攻击 += 737;
														FLD_防御 += 679;
														num12 = 181;
														break;
													case 10:
														人物基本最大_HP += 9866;
														人物基本最大_MP += 6860;
														FLD_攻击 += 737;
														FLD_防御 += 846;
														num12 = 281;
														break;
													case 11:
														人物基本最大_HP += 5133;
														人物基本最大_MP += 6270;
														FLD_攻击 += 780;
														FLD_防御 += 460;
														num12 = 343;
														break;
													case 12:
														人物基本最大_HP += 10055;
														人物基本最大_MP += 6865;
														FLD_攻击 += 750;
														FLD_防御 += 723;
														num12 = 389;
														break;
													case 13:
														人物基本最大_HP += 8921;
														人物基本最大_MP += 7925;
														FLD_攻击 += 643;
														FLD_防御 += 594;
														num12 = 214;
														break;
													}
													continue;
													IL_4a28:
													switch (num30)
													{
													default:
														num12 = 283;
														break;
													case 1:
														人物基本最大_HP += 6091;
														人物基本最大_MP += 4900;
														FLD_攻击 += 487;
														FLD_防御 += 547;
														num12 = 313;
														break;
													case 2:
														人物基本最大_HP += 6091;
														人物基本最大_MP += 4704;
														FLD_攻击 += 524;
														FLD_防御 += 475;
														num12 = 213;
														break;
													case 3:
														人物基本最大_HP += 6455;
														人物基本最大_MP += 4904;
														FLD_攻击 += 550;
														FLD_防御 += 506;
														num12 = 380;
														break;
													case 4:
														人物基本最大_HP += 6455;
														人物基本最大_MP += 4798;
														FLD_攻击 += 560;
														FLD_防御 += 459;
														num12 = 249;
														break;
													case 5:
														人物基本最大_HP += 5727;
														人物基本最大_MP += 5660;
														FLD_攻击 += 457;
														FLD_防御 += 416;
														num12 = 298;
														break;
													case 6:
														人物基本最大_HP += 5727;
														人物基本最大_MP += 5621;
														FLD_攻击 += 518;
														FLD_防御 += 422;
														num12 = 349;
														break;
													case 7:
														人物基本最大_HP += 5943;
														人物基本最大_MP += 5747;
														FLD_攻击 += 522;
														FLD_防御 += 430;
														num12 = 42;
														break;
													case 8:
														人物基本最大_HP += 6091;
														人物基本最大_MP += 4900;
														FLD_攻击 += 487;
														FLD_防御 += 547;
														num12 = 21;
														break;
													case 9:
														人物基本最大_HP += 6091;
														人物基本最大_MP += 4704;
														FLD_攻击 += 524;
														FLD_防御 += 475;
														num12 = 39;
														break;
													case 10:
														人物基本最大_HP += 6334;
														人物基本最大_MP += 4900;
														FLD_攻击 += 524;
														FLD_防御 += 592;
														num12 = 238;
														break;
													case 11:
														人物基本最大_HP += 3295;
														人物基本最大_MP += 4479;
														FLD_攻击 += 560;
														FLD_防御 += 321;
														num12 = 310;
														break;
													case 12:
														人物基本最大_HP += 6455;
														人物基本最大_MP += 4904;
														FLD_攻击 += 550;
														FLD_防御 += 506;
														num12 = 135;
														break;
													case 13:
														人物基本最大_HP += 5727;
														人物基本最大_MP += 5660;
														FLD_攻击 += 457;
														FLD_防御 += 416;
														num12 = 194;
														break;
													}
													continue;
													IL_4572:
													switch (num15)
													{
													default:
														num12 = 233;
														break;
													case 1:
														人物基本最大_HP += 3910;
														人物基本最大_MP += 3500;
														FLD_攻击 += 346;
														FLD_防御 += 382;
														num12 = 149;
														break;
													case 2:
														人物基本最大_HP += 3910;
														人物基本最大_MP += 3360;
														FLD_攻击 += 373;
														FLD_防御 += 332;
														num12 = 106;
														break;
													case 3:
														人物基本最大_HP += 4144;
														人物基本最大_MP += 3503;
														FLD_攻击 += 383;
														FLD_防御 += 353;
														num12 = 4;
														break;
													case 4:
														人物基本最大_HP += 4144;
														人物基本最大_MP += 3427;
														FLD_攻击 += 398;
														FLD_防御 += 320;
														num12 = 443;
														break;
													case 5:
														人物基本最大_HP += 3676;
														人物基本最大_MP += 4043;
														FLD_攻击 += 325;
														FLD_防御 += 290;
														num12 = 320;
														break;
													case 6:
														人物基本最大_HP += 3676;
														人物基本最大_MP += 4015;
														FLD_攻击 += 369;
														FLD_防御 += 295;
														num12 = 400;
														break;
													case 7:
														人物基本最大_HP += 3815;
														人物基本最大_MP += 4105;
														FLD_攻击 += 371;
														FLD_防御 += 300;
														num12 = 133;
														break;
													case 8:
														人物基本最大_HP += 3910;
														人物基本最大_MP += 3500;
														FLD_攻击 += 346;
														FLD_防御 += 382;
														num12 = 178;
														break;
													case 9:
														人物基本最大_HP += 3910;
														人物基本最大_MP += 3360;
														FLD_攻击 += 373;
														FLD_防御 += 332;
														num12 = 378;
														break;
													case 10:
														人物基本最大_HP += 4066;
														人物基本最大_MP += 3500;
														FLD_攻击 += 373;
														FLD_防御 += 413;
														num12 = 280;
														break;
													case 11:
														人物基本最大_HP += 2115;
														人物基本最大_MP += 3199;
														FLD_攻击 += 398;
														FLD_防御 += 225;
														num12 = 403;
														break;
													case 12:
														人物基本最大_HP += 4144;
														人物基本最大_MP += 3503;
														FLD_攻击 += 383;
														FLD_防御 += 353;
														num12 = 404;
														break;
													case 13:
														人物基本最大_HP += 3676;
														人物基本最大_MP += 4043;
														FLD_攻击 += 325;
														FLD_防御 += 290;
														num12 = 433;
														break;
													}
												}
												break;
											}
											break;
										}
										break;
										IL_58f1:
										if (Player_Level <= 34)
										{
											num12 = 17;
											num33 = 17;
											goto IL_5bc4;
										}
										Player_Qigong_point += 2;
										num12 = 168;
										num33 = 168;
										goto IL_5b85;
										IL_5b4c:
										num12 = 53;
										num33 = 53;
										goto IL_5b56;
										IL_5bc4:
										Player_Qigong_point++;
										num12 = 49;
										num33 = 49;
										goto IL_5b85;
										IL_5b56:
										if (Player_Qigong_point >= 2)
										{
											num12 = 373;
											num33 = 373;
											goto IL_5ba2;
										}
										num29 = 0;
										num12 = 25;
										num33 = 25;
										goto IL_5be1;
										IL_5b85:
										num9++;
										num12 = 240;
										num33 = 240;
										goto IL_021f;
										IL_5877:
										if (Player_Level - num21 >= 0)
										{
											goto IL_5854;
										}
										num12 = 317;
										num33 = 317;
										goto IL_58b2;
										IL_594d:
										if (num17 >= 5)
										{
											num12 = 229;
											num33 = 229;
											goto IL_5a68;
										}
										num12 = 79;
										num33 = 79;
										goto IL_59e0;
										IL_58b2:
										num20 = num21 - Player_Level;
										num12 = 148;
										num33 = 148;
										goto IL_58cd;
										IL_58cd:
										if (num20 <= 0)
										{
											goto IL_5854;
										}
										num12 = 312;
										num33 = 312;
										goto IL_5933;
										IL_5ba2:
										Player_Qigong_point -= 2;
										num12 = 372;
										num33 = 372;
										goto IL_5a68;
										IL_5933:
										num3 = 0;
										num12 = 51;
										num33 = 51;
										goto IL_5a82;
										IL_01f6:
										if (num29 < 12)
										{
											num12 = 210;
											num33 = 210;
											goto IL_0279;
										}
										num12 = 29;
										num33 = 29;
										goto IL_5a21;
										IL_5b26:
										Player_Qigong_point--;
										num12 = 306;
										num33 = 306;
										goto IL_5a68;
										IL_0279:
										if (气功[num29].气功量 < 2)
										{
											num29++;
											num12 = 105;
											num33 = 105;
											goto IL_5be1;
										}
										num12 = 259;
										num33 = 259;
										goto IL_5978;
										IL_5943:
										num12 = 69;
										num33 = 69;
										goto IL_594d;
										IL_5abb:
										if (Player_Qigong_point >= 1)
										{
											num12 = 355;
											num33 = 355;
											goto IL_5b26;
										}
										num17 = 0;
										num12 = 437;
										num33 = 437;
										goto IL_5943;
										IL_5978:
										气功[num29].气功量 -= 2;
										初始化气功();
										num12 = 329;
										num33 = 329;
										goto IL_5a68;
										IL_5be1:
										num12 = 110;
										num33 = 110;
										goto IL_01f6;
										IL_5a21:
										num12 = 268;
										num33 = 268;
										goto IL_5a68;
										IL_5a68:
										num3++;
										num12 = 139;
										num33 = 139;
										goto IL_5a82;
									}
									break;
								}
								break;
								IL_5c05:
								if (Client != null)
								{
									num12 = 237;
									num33 = 237;
									goto IL_5c45;
								}
								return;
								IL_5e61:
								人物最大经验 = (long)World.lever[Player_Level];
								num12 = 71;
								num33 = 71;
								goto IL_00fc;
								IL_5c45:
								num12 = 33;
								num33 = 33;
								goto IL_5c4f;
								IL_5c4f:
								if (Client.Running)
								{
									num12 = 275;
									num33 = 275;
									goto IL_5e25;
								}
								num12 = 57;
								num33 = 57;
								return;
								IL_0166:
								Player_Level--;
								人物最大经验 = (long)World.lever[Player_Level];
								num12 = 271;
								num33 = 271;
								goto IL_5bf8;
								IL_5e25:
								if (人物经验 < 人物最大经验)
								{
									num12 = 5;
									num33 = 5;
									goto IL_5e86;
								}
								Player_Level++;
								num12 = 43;
								num33 = 43;
								goto IL_0147;
								IL_0147:
								if (World.是否开启等级奖励 == 1)
								{
									num12 = 8;
									num33 = 8;
									goto IL_5c2a;
								}
								goto IL_5e61;
								IL_5e86:
								num12 = 244;
								num33 = 244;
								goto IL_5e96;
								IL_5e96:
								if (Player_Level == 1)
								{
									goto IL_5bf8;
								}
								num12 = 387;
								num33 = 387;
								goto IL_5f07;
								IL_5c2a:
								enumerator = World.等级奖励.Values.GetEnumerator();
								num12 = 118;
								num33 = 118;
								goto IL_5c80;
								IL_5f07:
								num12 = 95;
								num33 = 95;
								goto IL_5ebe;
							}
							break;
						}
						break;
					}
					break;
				}
				goto IL_00ac;
			}
		}

		public void 更新经验和历练()
		{
			int num;
			num = 8;
			int num2;
			num2 = 0;
			发包类 发包类;
			发包类 = null;
			int num3;
			num3 = 0;
			double num4;
			num4 = Convert.ToInt64(World.lever[Player_Level]) - Convert.ToInt64(World.lever[Player_Level - 1]);
			double num5;
			num5 = 人物经验 - Convert.ToInt64(World.lever[Player_Level - 1]);
			num2 = 14;
			int num6;
			num6 = 14;
			bool flag;
			flag = true;
			while (true)
			{
				IL_03d9:
				if (num5 < 1.0)
				{
					num2 = 10;
					num6 = 10;
					goto IL_0089;
				}
				goto IL_03d0;
				IL_0089:
				人物经验 = Convert.ToInt64(World.lever[Player_Level - 1]);
				num5 = 0.0;
				num2 = 18;
				num6 = 18;
				goto IL_03d0;
				IL_03d0:
				while (true)
				{
					//IL_03d0:
					发包类 = new 发包类();
					发包类.Write8((long)num5);
					发包类.Write8((long)num4);
					发包类.Write4(0);
					num2 = 17;
					num6 = 17;
					while (true)
					{
						switch ((Player_ExpErience >= 2000000000) ? 15 : 6)
						{
						case 16:
							return;
						case 10:
							break;
						default:
							num4 = Convert.ToInt64(World.lever[Player_Level]) - Convert.ToInt64(World.lever[Player_Level - 1]);
							num5 = 人物经验 - Convert.ToInt64(World.lever[Player_Level - 1]);
							num2 = 14;
							num6 = 14;
							goto IL_03d9;
						case 6:
							if (Player_ExpErience <= 0)
							{
								num2 = 2;
								num6 = 2;
								goto case 2;
							}
							goto case 1;
						case 2:
							Player_ExpErience = 0;
							num2 = 1;
							num6 = 1;
							goto case 1;
						case 15:
							Player_ExpErience = 2000000000;
							num2 = 8;
							num6 = 8;
							goto case 1;
						case 1:
						case 8:
							发包类.Write4(Player_ExpErience);
							发包类.Write2(FLD_制作类型);
							发包类.Write2(FLD_制作等级);
							发包类.Write4(FLD_制作熟练度);
							num2 = 19;
							num6 = 19;
							goto case 19;
						case 19:
							if (Player_Job_leve >= 6)
							{
								num2 = 21;
								num6 = 21;
								goto case 21;
							}
							发包类.Write4(0);
							发包类.Write4(0);
							num2 = 20;
							num6 = 20;
							goto case 5;
						case 21:
							升天历练数 += 升天历练当前获得数;
							num2 = 11;
							num6 = 11;
							goto case 11;
						case 11:
							if (升天历练数 >= 50000000)
							{
								num2 = 3;
								num6 = 3;
								goto case 3;
							}
							goto case 0;
						case 3:
							num3 = 得到包裹空位位置();
							num2 = 13;
							num6 = 13;
							goto case 13;
						case 13:
							if (num3 != -1)
							{
								num2 = 7;
								num6 = 7;
								goto case 7;
							}
							GameMessage("Không còn chỗ trống trong ba lô nhân vật 。");
							num2 = 0;
							num6 = 0;
							goto case 0;
						case 7:
							升天历练数 -= 50000000;
							增加物品3(Buffer.GetBytes(RxjhClass.GetDBItmeId()), Buffer.GetBytes(1000000714), num3, Buffer.GetBytes(1), new byte[56]);
							num2 = 12;
							num6 = 12;
							goto case 0;
						case 0:
						case 12:
							发包类.Write4(升天历练数);
							发包类.Write4(升天历练当前获得数);
							num2 = 5;
							num6 = 5;
							goto case 5;
						case 5:
						case 20:
							发包类.Write4(0);
							发包类.Write4(0);
							升天历练当前获得数 = 0;
							num2 = 9;
							num6 = 9;
							goto case 9;
						case 9:
							if (Client != null)
							{
								num2 = 4;
								num6 = 4;
								goto case 4;
							}
							return;
						case 4:
							Client.SendPak(发包类, 27136, UserSessionID);
							num2 = 16;
							num6 = 16;
							return;
						case 17:
							continue;
						case 18:
							goto IL_03d0;
						case 14:
							goto IL_03d9;
						}
						break;
					}
					break;
				}
				goto IL_0089;
			}
		}

		public void Update_Money_Weight()
		{
			发包类 发包类;
			发包类 = null;
			int num;
			num = 0;
			if (Player_Money < 0)
			{
				Player_Money = 0L;
			}
			int_50 = 0;
			for (num = 0; num < 36; num++)
			{
				int_50 += Item_In_Bag[num].物品总重量;
			}
			发包类 = new 发包类();
			发包类.Write8(Player_Money);
			发包类.Write4(人物当前负重);
			发包类.Write4(人物负重总);
			if (Client != null)
			{
				Client.SendPak(发包类, 31744, UserSessionID);
			}
		}

		public void 初始化气功()
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_0236:
				发包类 发包类;
				发包类 = new 发包类();
				发包类.Write2(43940);
				发包类.Write2(10);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write2(0);
				int num;
				num = 0;
				int num2;
				num2 = 9;
				int num3;
				num3 = 9;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num2 = 5;
					num3 = 5;
					while (true)
					{
						switch ((num >= 15) ? 1 : 11)
						{
						case 4:
							return;
						case 8:
						case 9:
							break;
						case 11:
							if (num < 12)
							{
								num2 = 2;
								num3 = 2;
								goto case 2;
							}
							发包类.Write4(0);
							num2 = 12;
							num3 = 12;
							goto case 3;
						case 2:
							发包类.Write2(气功[num].气功ID);
							num2 = 0;
							num3 = 0;
							goto case 0;
						case 0:
							if (气功[num].气功ID != 0)
							{
								num2 = 14;
								num3 = 14;
								goto case 14;
							}
							发包类.Write2(0);
							num2 = 3;
							num3 = 3;
							goto case 3;
						case 14:
							num2 = 7;
							num3 = 7;
							goto case 7;
						case 7:
							if (气功[num].气功量 != 0)
							{
								num2 = 13;
								num3 = 13;
								goto case 13;
							}
							发包类.Write2(0);
							num2 = 10;
							num3 = 10;
							goto case 3;
						case 13:
							发包类.Write2(气功[num].气功量 + FLD_装备_追加_气功 + FLD_人物_追加_气功 + 人物_WX_BUFF_气功 + (int)得到单项气功增加值(num) + FLD_药品_追加_气功);
							num2 = 16;
							num3 = 16;
							goto case 3;
						case 3:
						case 10:
						case 12:
						case 16:
							num++;
							num2 = 8;
							num3 = 8;
							break;
						case 1:
							发包类.Write2(0);
							发包类.Write2(65520);
							发包类.Write2(7);
							发包类.Write4(0);
							num2 = 15;
							num3 = 15;
							goto case 15;
						case 15:
							if (Client != null)
							{
								num2 = 6;
								num3 = 6;
								goto case 6;
							}
							return;
						case 6:
							Client.SendPak(发包类, 27648, UserSessionID);
							num2 = 4;
							num3 = 4;
							return;
						case 5:
							continue;
						default:
							goto IL_0236;
						}
						break;
					}
				}
			}
		}

		public void 更新武勋效果()
		{
			int num;
			num = 0;
			人物_WX_BUFF_生命 = 0;
			人物_WX_BUFF_攻击 = 0;
			人物_WX_BUFF_防御 = 0;
			人物_WX_BUFF_回避 = 0;
			人物_WX_BUFF_内功 = 0;
			人物_WX_BUFF_命中 = 0;
			人物_WX_BUFF_气功 = 0;
			人物追加武勋战力 = 0;
			if (Config.武勋开关 != 0)
			{
				switch (武勋阶段)
				{
				case 2:
					人物_WX_BUFF_攻击 = 5;
					人物_WX_BUFF_防御 = 5;
					break;
				case 3:
					人物_WX_BUFF_攻击 = 10;
					人物_WX_BUFF_防御 = 10;
					break;
				case 4:
					人物_WX_BUFF_生命 = 250;
					人物_WX_BUFF_内功 = 250;
					人物_WX_BUFF_攻击 = 20;
					人物_WX_BUFF_防御 = 20;
					break;
				case 5:
					人物_WX_BUFF_生命 = 500;
					人物_WX_BUFF_内功 = 500;
					人物_WX_BUFF_攻击 = 30;
					人物_WX_BUFF_防御 = 30;
					break;
				case 6:
					人物_WX_BUFF_生命 = 750;
					人物_WX_BUFF_内功 = 750;
					人物_WX_BUFF_攻击 = 70;
					人物_WX_BUFF_防御 = 70;
					break;
				case 7:
					人物_WX_BUFF_生命 = 1000;
					人物_WX_BUFF_内功 = 1000;
					人物_WX_BUFF_攻击 = 120;
					人物_WX_BUFF_防御 = 120;
					break;
				case 8:
					人物_WX_BUFF_生命 = 1200;
					人物_WX_BUFF_内功 = 1200;
					人物_WX_BUFF_攻击 = 140;
					人物_WX_BUFF_防御 = 140;
					人物_WX_BUFF_气功 = 2;
					if (称号药品.ContainsKey(1008001042) || !称号药品.ContainsKey(1008001043))
					{
						人物追加武勋战力 += FLD_攻击 / 50;
					}
					break;
				case 9:
					人物_WX_BUFF_生命 = 1800;
					人物_WX_BUFF_内功 = 2100;
					人物_WX_BUFF_攻击 = 210;
					人物_WX_BUFF_防御 = 210;
					人物_WX_BUFF_气功 = 2;
					if (称号药品.ContainsKey(1008002376) || 称号药品.ContainsKey(1008002377))
					{
						人物追加武勋战力 += FLD_攻击 / 40;
					}
					break;
				}
			}
			World.检查玩家世界ID(UserSessionID)?.更新HP_MP_SP();
		}

		public void 计算人物武勋阶段和荣誉()
		{
			try
			{
				Players players;
				players = null;
				int num;
				num = 0;
				if (荣誉ID_ == 0)
				{
					return;
				}
				更新荣誉();
				if (荣誉ID_ != 0)
				{
					if (追加状态列表 != null && !GetAddState(荣誉ID_))
					{
						players = 得到人物数据(UserSessionID);
						if (players != null)
						{
							追加状态类 追加状态类;
							追加状态类 = new 追加状态类(players, 604800000, 荣誉ID_, 0);
							players.追加状态列表.Add(追加状态类.FLD_PID, 追加状态类);
							players.状态效果(Buffer.GetBytes(荣誉ID_), 1, 604800000);
						}
					}
				}
				else
				{
					num = 当前荣誉称号();
					if (num != 0)
					{
						追加状态列表[num].时间结束事件();
						荣誉ID_ = 0;
						FLD_荣誉ID = 0;
					}
				}
			}
			catch
			{
			}
		}

		public int 当前荣誉称号()
		{
			try
			{
				int num;
				num = 0;
				if (追加状态列表 != null && 追加状态列表.Count != 0)
				{
					if (GetAddState(1008001300))
					{
						num = 1008001300;
						return 1008001300;
					}
					if (GetAddState(1008001301))
					{
						num = 1008001301;
						return 1008001301;
					}
					if (GetAddState(1008001302))
					{
						num = 1008001302;
						return 1008001302;
					}
					if (GetAddState(1008001303))
					{
						num = 1008001303;
						return 1008001303;
					}
					if (GetAddState(1008001304))
					{
						num = 1008001304;
						return 1008001304;
					}
					if (GetAddState(1008001305))
					{
						num = 1008001305;
						return 1008001305;
					}
					if (GetAddState(1008001306))
					{
						num = 1008001306;
						return 1008001306;
					}
					if (GetAddState(1008001307))
					{
						num = 1008001307;
						return 1008001307;
					}
					if (GetAddState(1008001308))
					{
						num = 1008001308;
						return 1008001308;
					}
					if (GetAddState(1008001309))
					{
						num = 1008001309;
						return 1008001309;
					}
					if (GetAddState(1008001310))
					{
						num = 1008001310;
						return 1008001310;
					}
					if (GetAddState(1008001311))
					{
						num = 1008001311;
						return 1008001311;
					}
					if (GetAddState(1008001312))
					{
						num = 1008001312;
						return 1008001312;
					}
					if (GetAddState(1008001313))
					{
						num = 1008001313;
						return 1008001313;
					}
					if (GetAddState(1008001314))
					{
						num = 1008001314;
						return 1008001314;
					}
					if (GetAddState(1008001315))
					{
						num = 1008001315;
						return 1008001315;
					}
					if (GetAddState(1008001316))
					{
						num = 1008001316;
						return 1008001316;
					}
					if (GetAddState(1008001317))
					{
						num = 1008001317;
						return 1008001317;
					}
					if (GetAddState(1008001318))
					{
						num = 1008001318;
						return 1008001318;
					}
					if (GetAddState(1008001319))
					{
						num = 1008001319;
						return 1008001319;
					}
					if (GetAddState(1008001200))
					{
						num = 1008001200;
						return 1008001200;
					}
					if (GetAddState(1008001201))
					{
						num = 1008001201;
						return 1008001201;
					}
					if (GetAddState(1008001202))
					{
						num = 1008001202;
						return 1008001202;
					}
					if (GetAddState(1008001203))
					{
						num = 1008001203;
						return 1008001203;
					}
					if (GetAddState(1008001204))
					{
						num = 1008001204;
						return 1008001204;
					}
					if (GetAddState(1008001205))
					{
						num = 1008001205;
						return 1008001205;
					}
					if (GetAddState(1008001206))
					{
						num = 1008001206;
						return 1008001206;
					}
					if (GetAddState(1008001207))
					{
						num = 1008001207;
						return 1008001207;
					}
					if (GetAddState(1008001208))
					{
						num = 1008001208;
						return 1008001208;
					}
					if (GetAddState(1008001209))
					{
						num = 1008001209;
						return 1008001209;
					}
					if (GetAddState(1008001210))
					{
						num = 1008001210;
						return 1008001210;
					}
					if (GetAddState(1008001211))
					{
						num = 1008001211;
						return 1008001211;
					}
					if (GetAddState(1008001212))
					{
						num = 1008001212;
						return 1008001212;
					}
					if (GetAddState(1008001213))
					{
						num = 1008001213;
						return 1008001213;
					}
					if (GetAddState(1008001214))
					{
						num = 1008001214;
						return 1008001214;
					}
					if (GetAddState(1008001215))
					{
						num = 1008001215;
						return 1008001215;
					}
					if (GetAddState(1008001216))
					{
						num = 1008001216;
						return 1008001216;
					}
					if (GetAddState(1008001217))
					{
						num = 1008001217;
						return 1008001217;
					}
					if (GetAddState(1008001218))
					{
						num = 1008001218;
						return 1008001218;
					}
					if (GetAddState(1008001219))
					{
						num = 1008001219;
						return 1008001219;
					}
					if (GetAddState(1008001220))
					{
						num = 1008001220;
						return 1008001220;
					}
					if (GetAddState(1008001221))
					{
						num = 1008001221;
						return 1008001221;
					}
					if (GetAddState(1008001222))
					{
						num = 1008001222;
						return 1008001222;
					}
					if (GetAddState(1008001223))
					{
						num = 1008001223;
						return 1008001223;
					}
					if (GetAddState(1008001224))
					{
						num = 1008001224;
						return 1008001224;
					}
					if (GetAddState(1008001225))
					{
						num = 1008001225;
						return 1008001225;
					}
					if (GetAddState(1008001226))
					{
						num = 1008001226;
						return 1008001226;
					}
					if (GetAddState(1008001227))
					{
						num = 1008001227;
						return 1008001227;
					}
					if (GetAddState(1008001228))
					{
						num = 1008001228;
						return 1008001228;
					}
					if (GetAddState(1008001229))
					{
						num = 1008001229;
						return 1008001229;
					}
					if (GetAddState(1008001230))
					{
						num = 1008001230;
						return 1008001230;
					}
					if (GetAddState(1008001231))
					{
						num = 1008001231;
						return 1008001231;
					}
					if (GetAddState(1008001232))
					{
						num = 1008001232;
						return 1008001232;
					}
					if (GetAddState(1008001233))
					{
						num = 1008001233;
						return 1008001233;
					}
					if (GetAddState(1008001234))
					{
						num = 1008001234;
						return 1008001234;
					}
					if (GetAddState(1008001235))
					{
						num = 1008001235;
						return 1008001235;
					}
					if (GetAddState(1008001236))
					{
						num = 1008001236;
						return 1008001236;
					}
					if (GetAddState(1008001237))
					{
						num = 1008001237;
						return 1008001237;
					}
					if (GetAddState(1008001238))
					{
						num = 1008001238;
						return 1008001238;
					}
					if (GetAddState(1008001239))
					{
						num = 1008001239;
						return 1008001239;
					}
					if (GetAddState(1008001240))
					{
						num = 1008001240;
						return 1008001240;
					}
					if (GetAddState(1008001241))
					{
						num = 1008001241;
						return 1008001241;
					}
					if (GetAddState(1008001242))
					{
						num = 1008001242;
						return 1008001242;
					}
					if (GetAddState(1008001243))
					{
						num = 1008001243;
						return 1008001243;
					}
					if (GetAddState(1008001244))
					{
						num = 1008001244;
						return 1008001244;
					}
					if (GetAddState(1008001245))
					{
						num = 1008001245;
						return 1008001245;
					}
					if (GetAddState(1008001246))
					{
						num = 1008001246;
						return 1008001246;
					}
					if (GetAddState(1008001247))
					{
						num = 1008001247;
						return 1008001247;
					}
					if (GetAddState(1008001248))
					{
						num = 1008001248;
						return 1008001248;
					}
					if (GetAddState(1008001249))
					{
						num = 1008001249;
						return 1008001249;
					}
					if (GetAddState(1008001250))
					{
						num = 1008001250;
						return 1008001250;
					}
					if (GetAddState(1008001251))
					{
						num = 1008001251;
						return 1008001251;
					}
					if (GetAddState(1008001252))
					{
						num = 1008001252;
						return 1008001252;
					}
					if (GetAddState(1008001253))
					{
						num = 1008001253;
						return 1008001253;
					}
					if (GetAddState(1008001254))
					{
						num = 1008001254;
						return 1008001254;
					}
					if (GetAddState(1008001255))
					{
						num = 1008001255;
						return 1008001255;
					}
					if (GetAddState(1008001256))
					{
						num = 1008001256;
						return 1008001256;
					}
					if (GetAddState(1008001257))
					{
						num = 1008001257;
						return 1008001257;
					}
					if (GetAddState(1008001258))
					{
						num = 1008001258;
						return 1008001258;
					}
					if (GetAddState(1008001259))
					{
						num = 1008001259;
						return 1008001259;
					}
					if (GetAddState(1008001260))
					{
						num = 1008001260;
						return 1008001260;
					}
					if (GetAddState(1008001261))
					{
						num = 1008001261;
						return 1008001261;
					}
					if (GetAddState(1008001262))
					{
						num = 1008001262;
						return 1008001262;
					}
					if (GetAddState(1008001263))
					{
						num = 1008001263;
						return 1008001263;
					}
					if (GetAddState(1008001264))
					{
						num = 1008001264;
						return 1008001264;
					}
					if (GetAddState(1008001265))
					{
						num = 1008001265;
						return 1008001265;
					}
					if (GetAddState(1008001266))
					{
						num = 1008001266;
						return 1008001266;
					}
					if (GetAddState(1008001267))
					{
						num = 1008001267;
						return 1008001267;
					}
					if (GetAddState(1008001268))
					{
						num = 1008001268;
						return 1008001268;
					}
					if (GetAddState(1008001269))
					{
						num = 1008001269;
						return 1008001269;
					}
					if (GetAddState(1008001270))
					{
						num = 1008001270;
						return 1008001270;
					}
					if (GetAddState(1008001271))
					{
						num = 1008001271;
						return 1008001271;
					}
					if (GetAddState(1008001272))
					{
						num = 1008001272;
						return 1008001272;
					}
					if (GetAddState(1008001273))
					{
						num = 1008001273;
						return 1008001273;
					}
					if (GetAddState(1008001274))
					{
						num = 1008001274;
						return 1008001274;
					}
					if (GetAddState(1008001275))
					{
						num = 1008001275;
						return 1008001275;
					}
					if (GetAddState(1008001276))
					{
						num = 1008001276;
						return 1008001276;
					}
					if (GetAddState(1008001277))
					{
						num = 1008001277;
						return 1008001277;
					}
					if (GetAddState(1008001278))
					{
						num = 1008001278;
						return 1008001278;
					}
					if (GetAddState(1008001279))
					{
						num = 1008001279;
						return 1008001279;
					}
					if (GetAddState(1008001280))
					{
						num = 1008001280;
						return 1008001280;
					}
					if (GetAddState(1008001281))
					{
						num = 1008001281;
						return 1008001281;
					}
					if (GetAddState(1008001282))
					{
						num = 1008001282;
						return 1008001282;
					}
					if (GetAddState(1008001283))
					{
						num = 1008001283;
						return 1008001283;
					}
					if (GetAddState(1008001284))
					{
						num = 1008001284;
						return 1008001284;
					}
					if (GetAddState(1008001285))
					{
						num = 1008001285;
						return 1008001285;
					}
					if (GetAddState(1008001286))
					{
						num = 1008001286;
						return 1008001286;
					}
					if (GetAddState(1008001287))
					{
						num = 1008001287;
						return 1008001287;
					}
					if (GetAddState(1008001288))
					{
						num = 1008001288;
						return 1008001288;
					}
					if (GetAddState(1008001289))
					{
						num = 1008001289;
						return 1008001289;
					}
					if (GetAddState(1008001290))
					{
						num = 1008001290;
						return 1008001290;
					}
					if (GetAddState(1008001291))
					{
						num = 1008001291;
						return 1008001291;
					}
					if (GetAddState(1008001292))
					{
						num = 1008001292;
						return 1008001292;
					}
					if (GetAddState(1008001293))
					{
						num = 1008001293;
						return 1008001293;
					}
					if (GetAddState(1008001294))
					{
						num = 1008001294;
						return 1008001294;
					}
					if (GetAddState(1008001295))
					{
						num = 1008001295;
						return 1008001295;
					}
					if (GetAddState(1008001296))
					{
						num = 1008001296;
						return 1008001296;
					}
					if (GetAddState(1008001297))
					{
						num = 1008001297;
						return 1008001297;
					}
					if (!GetAddState(1008001298))
					{
						if (!GetAddState(1008001299))
						{
							return 0;
						}
						return 1008001299;
					}
					return 1008001298;
				}
				num = 0;
				return 0;
			}
			catch
			{
				return 0;
			}
		}

		public bool 荣誉前十名()
		{
			try
			{
				int num;
				num = ((追加状态列表 != null && 追加状态列表.Count != 0) ? ((GetAddState(1008001300) || GetAddState(1008001301) || GetAddState(1008001302) || GetAddState(1008001303) || GetAddState(1008001304) || GetAddState(1008001305) || GetAddState(1008001306) || GetAddState(1008001307) || GetAddState(1008001308) || GetAddState(1008001309) || GetAddState(1008001310) || GetAddState(1008001311) || GetAddState(1008001312) || GetAddState(1008001313) || GetAddState(1008001314) || GetAddState(1008001315) || GetAddState(1008001316) || GetAddState(1008001317) || GetAddState(1008001318)) ? 1 : (GetAddState(1008001319) ? 1 : 0)) : 0);
				return (byte)num != 0;
			}
			catch
			{
				return false;
			}
		}

		public void 更新荣誉()
		{
			try
			{
				int num;
				num = get_荣誉ID(UserName, 3);
				if (num == 0)
				{
					num = get_荣誉ID(UserName, 2);
					if (num == 0)
					{
						num = get_荣誉ID(UserName, 1);
					}
				}
				if (num == 0)
				{
					FLD_荣誉ID = 0;
					荣誉ID_ = 0;
					return;
				}
				荣誉ID_ = num;
				if (num < 1008001250)
				{
					FLD_荣誉ID = num - 1008001099;
				}
				else
				{
					FLD_荣誉ID = num - 1008001049;
				}
			}
			catch
			{
			}
		}

		public void 更新武功和状态()
		{
			int num;
			num = 0;
			int num12;
			num12 = 0;
			int num13;
			num13 = 0;
			SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator enumerator;
			enumerator = default(SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator);
			int num14;
			num14 = 0;
			int num15;
			num15 = 0;
			升天气功类 升天气功类;
			升天气功类 = null;
			SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator enumerator2;
			enumerator2 = default(SortedDictionary<int, 升天气功类>.ValueCollection.Enumerator);
			int num16;
			num16 = 0;
			int num17;
			num17 = 0;
			int num18;
			num18 = 0;
			int num19;
			num19 = 0;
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
			num8 = 0;
			int num9;
			num9 = 0;
			int num10;
			num10 = 0;
			int num11;
			num11 = 0;
			bool flag;
			flag = false;
			bool flag2;
			flag2 = false;
			if ((Player_Zx == 1 && 称号药品.ContainsKey(1008001042)) || (Player_Zx == 2 && 称号药品.ContainsKey(1008001043)))
			{
				flag = true;
			}
			if ((Player_Zx == 1 && 称号药品.ContainsKey(1008002376)) || (Player_Zx == 2 && 称号药品.ContainsKey(1008002377)))
			{
				flag2 = true;
			}
			if ((double)Player_WuXun > World.Wxlever[8] && flag2)
			{
				武勋阶段 = 9;
			}
			else if ((double)Player_WuXun > World.Wxlever[7] && flag)
			{
				武勋阶段 = 8;
			}
			else if ((double)Player_WuXun > World.Wxlever[6])
			{
				武勋阶段 = 7;
			}
			else if ((double)Player_WuXun > World.Wxlever[5])
			{
				武勋阶段 = 6;
			}
			else if ((double)Player_WuXun > World.Wxlever[4])
			{
				武勋阶段 = 5;
			}
			else if ((double)Player_WuXun > World.Wxlever[3])
			{
				武勋阶段 = 4;
			}
			else if ((double)Player_WuXun > World.Wxlever[2])
			{
				武勋阶段 = 3;
			}
			else if ((double)Player_WuXun > World.Wxlever[1])
			{
				武勋阶段 = 2;
			}
			else if ((double)Player_WuXun > World.Wxlever[0])
			{
				武勋阶段 = 1;
			}
			try
			{
				更新武勋效果();
				计算人物武勋阶段和荣誉();
				num11 = 1;
				发包类 发包类;
				发包类 = new 发包类();
				发包类.Write2(Player_Level);
				发包类.Write2(FLD_心 + FLD_装备_追加_心);
				发包类.Write2(FLD_力 + FLD_装备_追加_力);
				发包类.Write2(FLD_体 + FLD_装备_追加_体);
				发包类.Write2(FLD_身 + FLD_装备_追加_身);
				发包类.Write2(0);
				发包类.Write2(FLD_人物基本_攻击);
				发包类.Write2(FLD_人物基本_防御);
				发包类.Write2(FLD_人物基本_命中);
				发包类.Write2(FLD_人物基本_回避);
				发包类.Write2(Player_Qigong_point);
				num11 = 2;
				for (int i = 0; i < 15; i++)
				{
					if (i < 12)
					{
						发包类.Write2(气功[i].气功ID);
						if (气功[i].气功ID != 0)
						{
							if (气功[i].气功量 != 0)
							{
								发包类.Write2(气功[i].气功量 + FLD_装备_追加_气功 + FLD_人物_追加_气功 + 人物_WX_BUFF_气功 + (int)得到单项气功增加值(i) + FLD_药品_追加_气功);
							}
							else
							{
								发包类.Write2(0);
							}
						}
						else
						{
							发包类.Write2(0);
						}
					}
					else
					{
						发包类.Write4(0);
					}
				}
				num11 = 3;
				发包类.Write2(0);
				for (num6 = 0; num6 < 32; num6++)
				{
					if (武功新[0, num6] != null)
					{
						发包类.Write4(武功新[0, num6].FLD_PID);
					}
					else
					{
						发包类.Write4(0);
					}
				}
				for (num18 = 0; num18 < 28; num18++)
				{
					if (武功新[1, num18] != null)
					{
						发包类.Write4(武功新[1, num18].FLD_PID);
					}
					else
					{
						发包类.Write4(0);
					}
				}
				发包类.Write4(0);
				for (num2 = 0; num2 < 15; num2++)
				{
					if (武功新[2, num2] != null)
					{
						发包类.Write4(武功新[2, num2].FLD_PID);
					}
					else
					{
						发包类.Write4(0);
					}
				}
				num11 = 4;
				for (num7 = 0; num7 < 32; num7++)
				{
					if (武功新[0, num7] != null)
					{
						发包类.Write2(武功新[0, num7].武功_等级);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				for (num9 = 0; num9 < 28; num9++)
				{
					if (武功新[1, num9] != null)
					{
						发包类.Write2(武功新[1, num9].武功_等级);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				for (num4 = 0; num4 < 16; num4++)
				{
					if (武功新[2, num4] != null)
					{
						发包类.Write2(武功新[2, num4].武功_等级);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				num11 = 5;
				for (num3 = 0; num3 < 32; num3++)
				{
					if (武功新[0, num3] != null)
					{
						发包类.Write2(武功新[0, num3].FLD_武功最高级别);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				for (num13 = 0; num13 < 28; num13++)
				{
					if (武功新[1, num13] != null)
					{
						发包类.Write2(武功新[1, num13].FLD_武功最高级别);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				for (num10 = 0; num10 < 16; num10++)
				{
					if (武功新[2, num10] != null)
					{
						发包类.Write2(武功新[2, num10].FLD_武功最高级别);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				num11 = 6;
				if (武功新[2, 16] != null)
				{
					发包类.Write4(武功新[2, 16].FLD_PID);
				}
				else
				{
					发包类.Write4(0);
				}
				if (武功新[2, 17] != null)
				{
					发包类.Write4(武功新[2, 17].FLD_PID);
				}
				else
				{
					发包类.Write4(1);
				}
				num11 = 7;
				发包类.Write4((int)((FLD_装备_武功防御力 + (double)人物_气功_追加_武功防御力) * (1.0 + FLD_人物_武功防御力增加百分比 + FLD_人物_气功_武功防御力增加百分比)));
				if (Player_WuXun < 1500000)
				{
					if (GetAddState(1008001042))
					{
						追加状态列表[1008001042].时间结束事件();
					}
					if (GetAddState(1008001043))
					{
						追加状态列表[1008001043].时间结束事件();
					}
				}
				发包类.Write4(Player_WuXun);
				发包类.Write4(人物善恶);
				发包类.Write4(Player_Job);
				发包类.Write4(100);
				发包类.Write2(1);
				num11 = 8;
				if (升天气功 != null && 升天气功.Count > 0)
				{
					foreach (升天气功类 value2 in 升天气功.Values)
					{
						发包类.Write2(value2.气功ID);
						if (value2.气功量 != 0)
						{
							发包类.Write2(value2.气功量 + FLD_装备_追加_气功 + FLD_人物_追加_气功 + 人物_WX_BUFF_气功 + (int)得到单项气功增加值(value2.气功ID) + FLD_药品_追加_气功);
						}
						else
						{
							发包类.Write2(0);
						}
					}
					for (num16 = 0; num16 < 17 - 升天气功.Count; num16++)
					{
						发包类.Write4(0);
					}
				}
				else
				{
					for (num19 = 0; num19 < 17; num19++)
					{
						发包类.Write4(0);
					}
				}
				发包类.Write2(0);
				num11 = 9;
				for (num17 = 1; num17 < 28; num17++)
				{
					if (武功新[3, num17] != null)
					{
						发包类.Write4(武功新[3, num17].FLD_PID);
						发包类.Write4(武功新[3, num17].武功_等级);
					}
					else
					{
						发包类.Write4(0);
						发包类.Write4(0);
					}
				}
				num11 = 10;
				发包类.Write4(升天武功点数);
				for (num12 = 0; num12 < 15; num12++)
				{
					if (num12 < 12)
					{
						if (气功[num12].气功ID != 0)
						{
							发包类.Write((byte)气功[num12].气功量);
						}
						else
						{
							发包类.Write(0);
						}
					}
					else
					{
						发包类.Write(0);
					}
				}
				num11 = 11;
				if (升天气功 != null && 升天气功.Count > 0)
				{
					foreach (升天气功类 value3 in 升天气功.Values)
					{
						发包类.Write((byte)value3.气功量);
					}
					for (num14 = 0; num14 < 15 - 升天气功.Count; num14++)
					{
						发包类.Write(0);
					}
				}
				else
				{
					for (num5 = 0; num5 < 15; num5++)
					{
						发包类.Write(0);
					}
				}
				num11 = 12;
				发包类.Write2(0);
				int value;
				value = (int)((double)(FLD_心 + FLD_装备_追加_心 + FLD_力 + FLD_装备_追加_力 + FLD_体 + FLD_装备_追加_体 + FLD_身 + FLD_装备_追加_身) * 0.5);
				发包类.Write4(value);
				发包类.Write4(value);
				发包类.Write4((int)((double)FLD_人物基本_命中 * 0.7));
				发包类.Write4(Player_Whtb);
				发包类.Write2(人物_追加_PVP战力);
				num8 = 计算每日武勋量(Player_Job_leve);
				if (num8 > 30000)
				{
					发包类.Write2(0);
				}
				else
				{
					发包类.Write2(num8);
				}
				发包类.Write2(丢失武勋);
				发包类.Write2(装备追加对怪攻击 + 药品追加对怪攻击);
				发包类.Write2(装备追加对怪防御 + (int)base.升天五式_魔魂之力 + 药品追加对怪防御);
				发包类.Write2(0);
				if (Player_Job == 13)
				{
					for (num15 = 5; num15 < 23; num15++)
					{
						if (武功新[1, num15] != null)
						{
							发包类.Write4(武功新[1, num15].FLD_PID);
							发包类.Write4(武功新[1, num15].武功_等级);
							发包类.Write4(武功新[1, num15].FLD_武功最高级别);
						}
						else
						{
							发包类.Write4(0);
							发包类.Write4(0);
							发包类.Write4(0);
						}
					}
					发包类.Write2(神女武功点数);
				}
				num11 = 13;
				if (Client != null)
				{
					Client.SendPak(发包类, 27392, UserSessionID);
				}
			}
			catch (Exception ex)
			{
				logo.FileTxtLog("更新武功和状态出错[" + Userid + "]-[" + UserName + "][" + num11 + "]" + ex.Message);
				Form1.WriteLine(1, "更新武功和状态出错[" + Userid + "]-[" + UserName + "] " + ex.Message);
			}
		}

		public int 计算每日武勋量(int int_109)
		{
			int num;
			num = 4;
			int num2;
			num2 = 4;
			while (Player_FLD_Map != 101)
			{
				num = 14;
				num2 = 14;
				bool flag;
				flag = true;
				bool flag9;
				flag9 = true;
				while (true)
				{
					IL_0019:
					num = 6;
					num2 = 6;
					while (Player_FLD_Map != 201)
					{
						num = 1;
						num2 = 1;
						bool flag2;
						flag2 = true;
						bool flag10;
						flag10 = true;
						while (true)
						{
							IL_0030:
							num = 0;
							num2 = 0;
							while (Player_FLD_Map != 301)
							{
								num = 15;
								num2 = 15;
								bool flag3;
								flag3 = true;
								bool flag11;
								flag11 = true;
								while (true)
								{
									IL_004a:
									num = 5;
									num2 = 5;
									while (Player_FLD_Map != 1001)
									{
										num = 17;
										num2 = 17;
										bool flag4;
										flag4 = true;
										bool flag12;
										flag12 = true;
										while (true)
										{
											IL_0064:
											num = 2;
											num2 = 2;
											while (Player_FLD_Map != 1101)
											{
												num = 16;
												num2 = 16;
												bool flag5;
												flag5 = true;
												bool flag13;
												flag13 = true;
												while (true)
												{
													IL_007e:
													num = 8;
													num2 = 8;
													bool flag6;
													flag6 = true;
													bool flag14;
													flag14 = true;
													while (true)
													{
														IL_008c:
														if (World.week != 0)
														{
															num = 3;
															num2 = 3;
															bool flag7;
															flag7 = true;
															bool flag15;
															flag15 = true;
															while (true)
															{
																IL_00ac:
																num = 11;
																num2 = 11;
																while (World.week != 6)
																{
																	num = 7;
																	num2 = 7;
																	bool flag8;
																	flag8 = true;
																	bool flag16;
																	flag16 = true;
																	while (true)
																	{
																		IL_00c6:
																		num = 12;
																		num2 = 12;
																		while (true)
																		{
																			switch ((int_109 < 2) ? 9 : 13)
																			{
																			case 14:
																				break;
																			case 1:
																				goto IL_0030;
																			case 15:
																				goto IL_004a;
																			case 17:
																				goto IL_0064;
																			case 16:
																				goto IL_007e;
																			case 8:
																				goto IL_008c;
																			case 3:
																				goto IL_00ac;
																			case 7:
																				goto IL_00c6;
																			case 9:
																				return 0;
																			case 12:
																				continue;
																			case 11:
																				goto IL_01a1;
																			case 2:
																				goto IL_01df;
																			case 5:
																				goto IL_0207;
																			case 0:
																				goto IL_022f;
																			case 6:
																				goto IL_0257;
																			case 13:
																				goto IL_027f;
																			case 10:
																				goto IL_030f;
																			default:
																				goto IL_0318;
																			}
																			break;
																		}
																		break;
																	}
																	goto IL_0019;
																	IL_01a1:;
																}
																break;
															}
														}
														return World.周末武勋量;
													}
												}
												IL_01df:;
											}
											break;
										}
										break;
										IL_0207:;
									}
									break;
								}
								break;
								IL_022f:;
							}
							break;
						}
						break;
						IL_0257:;
					}
					break;
				}
				break;
				IL_027f:
				switch (int_109)
				{
				case 2:
					return World.二转每日武勋上限;
				case 3:
					return World.三转每日武勋上限;
				case 4:
					return World.四转每日武勋上限;
				case 5:
					return World.五转每日武勋上限;
				case 6:
					return World.六转每日武勋上限;
				case 7:
					return World.七转每日武勋上限;
				case 8:
					return World.八转每日武勋上限;
				case 9:
					return World.九转每日武勋上限;
				case 10:
					return World.十转每日武勋上限;
				}
				num = 10;
				num2 = 10;
				goto IL_030f;
				IL_030f:
				return 0;
				IL_0318:;
			}
			return 1000000;
		}

		public void 发送任务物品列表()
		{
			int num;
			num = 4;
			try
			{
				发包类 发包类;
				发包类 = new 发包类();
				try
				{
					发包类.Write4(36);
					for (int i = 0; i < 36; i++)
					{
						发包类.Write4(i);
						发包类.Write4(0);
						发包类.Write4(任务物品[i].物品ID);
						发包类.Write4(0);
						发包类.Write4(任务物品[i].物品数量);
					}
					if (Client != null)
					{
						Client.SendPak(发包类, 33024, UserSessionID);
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
						case 0:
							break;
						default:
							if (发包类 != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)发包类).Dispose();
							num2 = 0;
							continue;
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
					"发送任务物品列表出错![",
					Userid,
					"]-[",
					UserName,
					"]",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
		}

		public void 初始化行囊凝神珠包裹()
		{
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			stringBuilder.Append("AA5522022C0171001402ABFB010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] array;
			array = Converter.hexStringToByte(stringBuilder.ToString());
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 初始化披风行囊()
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_016f:
				发包类 发包类;
				发包类 = new 发包类();
				发包类.Write4(169);
				发包类.Write4(1);
				int num;
				num = 0;
				int num2;
				num2 = 1;
				int num3;
				num3 = 1;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num2 = 10;
					num3 = 10;
					while (true)
					{
						switch ((num >= 66) ? 8 : 9)
						{
						case 4:
							return;
						case 0:
						case 1:
							break;
						case 9:
							if (Buffer.ToInt32(披风行囊[num].物品数量, 0) == 0)
							{
								num2 = 5;
								num3 = 5;
								goto case 5;
							}
							发包类.Write(披风行囊[num].GetByte(), 0, World.发包单个物品大小);
							num2 = 2;
							num3 = 2;
							goto case 2;
						case 5:
							披风行囊[num].Byte_Item = new byte[World.数据库单个物品大小];
							发包类.Write(new byte[World.发包单个物品大小], 0, World.发包单个物品大小);
							num2 = 3;
							num3 = 3;
							goto case 2;
						case 2:
						case 3:
							num++;
							num2 = 0;
							num3 = 0;
							break;
						case 8:
							num2 = 7;
							num3 = 7;
							goto case 7;
						case 7:
							if (Client != null)
							{
								num2 = 6;
								num3 = 6;
								goto case 6;
							}
							return;
						case 6:
							Client.SendPak(发包类, 40448, UserSessionID);
							num2 = 4;
							num3 = 4;
							return;
						case 10:
							continue;
						default:
							goto IL_016f;
						}
						break;
					}
				}
			}
		}

		public void Update_Item_In_Bag()
		{
			int num;
			num = 10;
			try
			{
				bool flag;
				flag = true;
				while (true)
				{
					IL_0272:
					发包类 发包类;
					发包类 = new 发包类();
					发包类.Write1(1);
					发包类.Write1(251);
					发包类.Write1(1);
					发包类.Write1(0);
					发包类.Write4(2);
					int num2;
					num2 = 0;
					int num3;
					num3 = 6;
					int num4;
					num4 = 6;
					bool flag2;
					flag2 = true;
					while (true)
					{
						num3 = 8;
						num4 = 8;
						while (true)
						{
							switch ((num2 >= 66) ? 17 : 12)
							{
							case 9:
								return;
							case 2:
							case 6:
								break;
							case 12:
								if (BitConverter.ToInt32(Item_In_Bag[num2].物品数量, 0) == 0)
								{
									num3 = 11;
									num4 = 11;
									goto case 11;
								}
								检查物品系统("Item_In_Bag", ref Item_In_Bag[num2]);
								num3 = 5;
								num4 = 5;
								goto case 4;
							case 11:
								Item_In_Bag[num2].Byte_Item = new byte[73];
								num3 = 4;
								num4 = 4;
								goto case 4;
							case 4:
							case 5:
								num3 = 15;
								num4 = 15;
								goto case 15;
							case 15:
								if (Item_In_Bag[num2].FLD_FJ_中级附魂 <= 22)
								{
									num3 = 7;
									num4 = 7;
									goto case 7;
								}
								goto case 13;
							case 7:
								num3 = 14;
								num4 = 14;
								goto case 14;
							case 14:
								if (Item_In_Bag[num2].FLD_FJ_中级附魂 >= 21)
								{
									num3 = 10;
									num4 = 10;
									goto case 10;
								}
								goto case 13;
							case 10:
								num3 = 18;
								num4 = 18;
								goto case 18;
							case 18:
								if (Item_In_Bag[num2].FLD_FJ_觉醒 > 0)
								{
									num3 = 1;
									num4 = 1;
									goto case 1;
								}
								goto case 13;
							case 1:
								Item_In_Bag[num2].物品_中级附魂_追加_觉醒 = Item_In_Bag[num2].FLD_FJ_中级附魂 - 20;
								num3 = 13;
								num4 = 13;
								goto case 13;
							case 13:
								发包类.Write(Item_In_Bag[num2].GetByte(), 0, 96);
								num2++;
								num3 = 2;
								num4 = 2;
								break;
							case 17:
								num3 = 16;
								num4 = 16;
								goto case 16;
							case 16:
								if (Client != null)
								{
									num3 = 3;
									num4 = 3;
									goto case 3;
								}
								goto case 0;
							case 3:
								Client.SendPak(发包类, 28928, UserSessionID);
								num3 = 0;
								num4 = 0;
								goto case 0;
							case 0:
								num3 = 9;
								num4 = 9;
								return;
							case 8:
								continue;
							default:
								goto IL_0272;
							}
							break;
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public void Initialize_Equip_Item()
		{
			int num;
			num = 13;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				StringBuilder stringBuilder;
				stringBuilder = new StringBuilder();
				stringBuilder.Append("AA55920C3905A0008C0C01000000390500008157D2B9C9EEC8CBBEB2ECE100000000000000000000000000000000000000000000000600000100780007000201FEFFD307D10701010000000000C100007041000092C2B10400000000000001000100000000000000000000000000FFFFFFFFFFFFFFFF0100000001000000FF9666FFFF9666FF0200000006000000FFFFFFFFFF5000FF000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000ADF496F42464411749CFEE0B000000000100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000269369A8AE48411741CFEE0B00000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				byte[] array;
				array = Converter.hexStringToByte(stringBuilder.ToString());
				byte[] bytes;
				bytes = Encoding.Default.GetBytes(UserName);
				System.Buffer.BlockCopy(bytes, 0, array, 18, bytes.Length);
				System.Buffer.BlockCopy(BitConverter.GetBytes(人物坐标_X), 0, array, 74, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(人物坐标_Z), 0, array, 78, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(人物坐标_Y), 0, array, 82, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(Player_FLD_Map), 0, array, 86, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 14, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(Player_Zx), 0, array, 56, 1);
				System.Buffer.BlockCopy(BitConverter.GetBytes(Player_Level), 0, array, 59, 1);
				System.Buffer.BlockCopy(BitConverter.GetBytes(Player_Job_leve), 0, array, 60, 1);
				System.Buffer.BlockCopy(BitConverter.GetBytes(Player_Job), 0, array, 62, 1);
				if (帮派Id != 0)
				{
					byte[] bytes2;
					bytes2 = BitConverter.GetBytes(帮派Id);
					System.Buffer.BlockCopy(bytes2, 0, array, 34, bytes2.Length);
					byte[] bytes3;
					bytes3 = Encoding.Default.GetBytes(TEN_BANG_DANG);
					System.Buffer.BlockCopy(bytes3, 0, array, 38, bytes3.Length);
					System.Buffer.BlockCopy(BitConverter.GetBytes(帮派人物等级), 0, array, 53, 1);
					if (帮派门徽 != null)
					{
						System.Buffer.BlockCopy(BitConverter.GetBytes(World.服务器组ID), 0, array, 54, 1);
					}
				}
				System.Buffer.BlockCopy(BitConverter.GetBytes(New人物模版.发色), 0, array, 64, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(New人物模版.发型), 0, array, 66, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(New人物模版.性别), 0, array, 71, 1);
				System.Buffer.BlockCopy(人物名字模版, 0, array, 102, 48);
				for (num2 = 0; num2 < 15; num2++)
				{
					if (BitConverter.ToInt32(Item_Wear[num2].物品数量, 0) == 0)
					{
						Item_Wear[num2].Byte_Item = new byte[73];
					}
					if (Item_Wear[num2].FLD_FJ_中级附魂 <= 22 && Item_Wear[num2].FLD_FJ_中级附魂 >= 21 && Item_Wear[num2].FLD_FJ_觉醒 > 0)
					{
						Item_Wear[num2].物品_中级附魂_追加_觉醒 = Item_Wear[num2].FLD_FJ_中级附魂 - 20;
					}
					System.Buffer.BlockCopy(Item_Wear[num2].GetByte(), 0, array, 150 + num2 * World.发包单个物品大小, World.发包单个物品大小);
				}
				for (num3 = 0; num3 < 15; num3++)
				{
					if (BitConverter.ToInt32(辅助装备栏装备[num3].物品数量, 0) == 0)
					{
						辅助装备栏装备[num3].Byte_Item = new byte[73];
					}
					System.Buffer.BlockCopy(辅助装备栏装备[num3].GetByte(), 0, array, 1590 + num3 * World.发包单个物品大小, World.发包单个物品大小);
				}
				if (BitConverter.ToInt32(Item_Wear[15].物品数量, 0) != 0)
				{
					System.Buffer.BlockCopy(Item_Wear[15].GetByte(), 0, array, 3030, World.发包单个物品大小);
				}
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send多包(array, array.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "初始话已装备物品出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
		}

		public void 更新制作系统()
		{
			发包类 发包类;
			发包类 = null;
			List<int>.Enumerator enumerator;
			enumerator = default(List<int>.Enumerator);
			List<int> list;
			list = 制作物品类.Get制作物品类列表(FLD_制作类型, FLD_制作等级);
			if (list == null || list.Count <= 0)
			{
				return;
			}
			发包类 = new 发包类();
			发包类.Write2(list.Count);
			foreach (int item in list)
			{
				发包类.Write8(item);
				发包类.Write4(1);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write2(0);
				if (FLD_制作类型 == 3)
				{
					发包类.Write2(FLD_制作类型);
					发包类.Write2(16);
				}
				else
				{
					发包类.Write2(FLD_制作类型);
					发包类.Write2(1);
				}
				发包类.Write2(0);
			}
			if (Client != null)
			{
				Client.SendPak(发包类, 13079, UserSessionID);
			}
		}

		public void 更新情侣系统(int int_109, string string_11, string string_12, int int_110, DateTime dateTime_3)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA558E00A6007C17800001000000714C7E0000000000C4687E0000000000BDD600000000000000000000000000B7709C000000000000AC89014D00000000AC89014D040000002330000002D0A9B77406000000000000A59D0300CB1C0A4D00000000010000000000000000000000000000000000000000000000000000000000000000000000001F86A3000000000000568055AA");
			DateTime value;
			value = new DateTime(1970, 1, 1, 8, 0, 0);
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 2);
			byte[] bytes;
			bytes = Encoding.Default.GetBytes(string_11);
			System.Buffer.BlockCopy(bytes, 0, array, 30, bytes.Length);
			if (int_110 == 0)
			{
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 58, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 62, 4);
			}
			else
			{
				System.Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 58, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes((int)DateTime.Now.AddMinutes(int_110 - 4320 - 5760).Subtract(value).TotalSeconds), 0, array, 62, 4);
			}
			System.Buffer.BlockCopy(BitConverter.GetBytes(FLD_爱情度等级), 0, array, 66, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(FLD_情侣_爱情度), 0, array, 70, 4);
			if (是否已婚 == 1)
			{
				System.Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 74, 1);
			}
			else
			{
				System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 74, 1);
			}
			System.Buffer.BlockCopy(BitConverter.GetBytes((int)FLD_结婚纪念日.Subtract(value).TotalSeconds), 0, array, 90, 4);
			if (string_12.Length != 0)
			{
				byte[] bytes2;
				bytes2 = Encoding.Default.GetBytes(string_12);
				System.Buffer.BlockCopy(bytes2, 0, array, 102, bytes2.Length);
			}
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send多包(array, array.Length);
			}
		}

		public void 保存人物数据存储过程()
		{
			int num;
			num = 12;
			if (UserName.Length == 0)
			{
				return;
			}
			try
			{
				SqlParameter[] prams;
				prams = new SqlParameter[66]
				{
					SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, Userid),
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, UserName),
					SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, Player_Level),
					SqlDBA.MakeInParam("@strFace", SqlDbType.VarBinary, 20, New人物模版.人物模板_byte),
					SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, Player_Job),
					SqlDBA.MakeInParam("@exp", SqlDbType.VarChar, 50, 人物经验),
					SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, Player_Zx),
					SqlDBA.MakeInParam("@job_level", SqlDbType.Int, 0, Player_Job_leve),
					SqlDBA.MakeInParam("@x", SqlDbType.Float, 0, 人物坐标_X),
					SqlDBA.MakeInParam("@y", SqlDbType.Float, 0, 人物坐标_Y),
					SqlDBA.MakeInParam("@z", SqlDbType.Float, 0, 人物坐标_Z),
					SqlDBA.MakeInParam("@menow", SqlDbType.Int, 0, Player_FLD_Map),
					SqlDBA.MakeInParam("@money", SqlDbType.VarChar, 0, Player_Money),
					SqlDBA.MakeInParam("@hp", SqlDbType.Int, 0, 人物_HP),
					SqlDBA.MakeInParam("@mp", SqlDbType.Int, 0, 人物_MP),
					SqlDBA.MakeInParam("@sp", SqlDbType.Int, 0, 人物_SP),
					SqlDBA.MakeInParam("@wx", SqlDbType.Int, 0, Player_WuXun),
					SqlDBA.MakeInParam("@se", SqlDbType.Int, 0, 人物善恶),
					SqlDBA.MakeInParam("@point", SqlDbType.Int, 0, Player_Qigong_point),
					SqlDBA.MakeInParam("@strSkills", SqlDbType.VarBinary, 20, GetWgCodesbyte()),
					SqlDBA.MakeInParam("@strWearitem", SqlDbType.VarBinary, 2464, GetWEARITEMCodesbyte()),
					SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 5082, GetFLD_ITEMCodesbyte()),
					SqlDBA.MakeInParam("@strFaskion", SqlDbType.VarBinary, 5082, GetFLD_FASHION_ITEMCodesbyte()),
					SqlDBA.MakeInParam("@strQusetItem", SqlDbType.VarBinary, 300, GetQuestITEMCodesbyte()),
					SqlDBA.MakeInParam("@strKongfu", SqlDbType.VarBinary, 768, GetFLD_KONGFUCodesbyte()),
					SqlDBA.MakeInParam("@strCtime", SqlDbType.VarBinary, 320, Get个人药品byte()),
					SqlDBA.MakeInParam("@strDoors", SqlDbType.VarBinary, 1200, Get土灵符byte()),
					SqlDBA.MakeInParam("@strQuest", SqlDbType.VarBinary, 400, Get任务byte()),
					SqlDBA.MakeInParam("@fight_exp", SqlDbType.Int, 0, Player_ExpErience),
					SqlDBA.MakeInParam("@rwqg", SqlDbType.Int, 0, 人物轻功),
					SqlDBA.MakeInParam("@NameType", SqlDbType.VarBinary, 48, 人物名字模版),
					SqlDBA.MakeInParam("@zbver", SqlDbType.Int, 0, 装备数据版本),
					SqlDBA.MakeInParam("@zzlx", SqlDbType.Int, 0, FLD_制作类型),
					SqlDBA.MakeInParam("@zzsld", SqlDbType.Int, 0, FLD_制作熟练度),
					SqlDBA.MakeInParam("@strCtimeNew", SqlDbType.VarBinary, 240, Get个人药品Newbyte()),
					SqlDBA.MakeInParam("@qlname", SqlDbType.VarChar, 20, FLD_情侣),
					SqlDBA.MakeInParam("@qlaqd", SqlDbType.Int, 0, FLD_情侣_爱情度),
					SqlDBA.MakeInParam("@qljzname", SqlDbType.VarChar, 0, FLD_情侣戒指),
					SqlDBA.MakeInParam("@maritalstatus", SqlDbType.Int, 0, 解除关系倒计时),
					SqlDBA.MakeInParam("@maried", SqlDbType.Int, 0, 是否已婚),
					SqlDBA.MakeInParam("@loveword", SqlDbType.VarChar, 50, 婚戒刻字),
					SqlDBA.MakeInParam("@strStSkills", SqlDbType.VarBinary, 64, Get升天气功Codesbyte()),
					SqlDBA.MakeInParam("@strStKongfu", SqlDbType.VarBinary, 256, Get升天武功Codesbyte()),
					SqlDBA.MakeInParam("@stlilian", SqlDbType.Int, 0, 升天历练数),
					SqlDBA.MakeInParam("@stwugongdian", SqlDbType.Int, 0, 升天武功点数),
					SqlDBA.MakeInParam("@chjh", SqlDbType.Int, 0, 称号积分),
					SqlDBA.MakeInParam("@jhdate", SqlDbType.DateTime, 0, FLD_结婚纪念日),
					SqlDBA.MakeInParam("@pvpiont", SqlDbType.Int, 0, FLD_PVP_Piont),
					SqlDBA.MakeInParam("@fbtime", SqlDbType.Int, 0, 修炼地图剩余时间),
					SqlDBA.MakeInParam("@hdtime", SqlDbType.Int, 0, 活动地图剩余时间),
					SqlDBA.MakeInParam("@lostwx", SqlDbType.Int, 0, 丢失武勋),
					SqlDBA.MakeInParam("@getwx", SqlDbType.Int, 0, 每日获得武勋),
					SqlDBA.MakeInParam("@mgchjh", SqlDbType.Int, 0, 玫瑰称号积分),
					SqlDBA.MakeInParam("@addhp", SqlDbType.Int, 0, 奖励_追加_生命),
					SqlDBA.MakeInParam("@addat", SqlDbType.VarChar, 500, 奖励_追加_攻击),
					SqlDBA.MakeInParam("@adddf", SqlDbType.VarChar, 500, 奖励_追加_防御),
					SqlDBA.MakeInParam("@addhb", SqlDbType.Int, 0, 奖励_追加_回避),
					SqlDBA.MakeInParam("@addmp", SqlDbType.Int, 0, 奖励_追加_内功),
					SqlDBA.MakeInParam("@addmz", SqlDbType.Int, 0, 奖励_追加_命中),
					SqlDBA.MakeInParam("@zs", SqlDbType.Int, 0, 转生次数),
					SqlDBA.MakeInParam("@mpgxd", SqlDbType.Int, 0, 门派贡献度),
					SqlDBA.MakeInParam("@whtb", SqlDbType.Int, 0, Player_Whtb),
					SqlDBA.MakeInParam("@strCHtime", SqlDbType.VarBinary, 320, Get称号药品byte()),
					SqlDBA.MakeInParam("@strStime", SqlDbType.VarBinary, 320, Get时间药品byte()),
					SqlDBA.MakeInParam("@snwugongdian", SqlDbType.Int, 0, 神女武功点数),
					SqlDBA.MakeInParam("@config", SqlDbType.VarChar, 100, 客户端设置)
				};
				Queue sqlPool;
				sqlPool = World.SqlPool;
				DbPoolClass dbPoolClass;
				dbPoolClass = new DbPoolClass();
				dbPoolClass.Conn = DBA.getstrConnection(null);
				dbPoolClass.Prams = prams;
				dbPoolClass.Sql = "XWWL_UPDATE_USER_DATA_NEW";
				sqlPool.Enqueue(dbPoolClass);
				if (师傅数据.TID != -1)
				{
					保存师徒数据存储过程();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存人物数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
		}

		public void 保存师徒数据存储过程()
		{
			int num;
			num = 15;
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "PlayersBes_保存师徒数据存储过程()");
			}
			try
			{
				SqlParameter[] prams;
				prams = new SqlParameter[7]
				{
					SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, UserName),
					SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, 师傅数据.TLEVEL),
					SqlDBA.MakeInParam("@stlevel", SqlDbType.Int, 0, 师傅数据.STLEVEL),
					SqlDBA.MakeInParam("@styhd", SqlDbType.Int, 0, 师傅数据.STYHD),
					SqlDBA.MakeInParam("@stwg1", SqlDbType.Int, 0, 师傅数据.STWG1),
					SqlDBA.MakeInParam("@stwg2", SqlDbType.Int, 0, 师傅数据.STWG2),
					SqlDBA.MakeInParam("@stwg3", SqlDbType.Int, 0, 师傅数据.STWG3)
				};
				Queue sqlPool;
				sqlPool = World.SqlPool;
				DbPoolClass dbPoolClass;
				dbPoolClass = new DbPoolClass();
				dbPoolClass.Conn = DBA.getstrConnection(null);
				dbPoolClass.Prams = prams;
				dbPoolClass.Sql = "UPDATE_St_DATA";
				sqlPool.Enqueue(dbPoolClass);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存师徒数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
		}

		public void 保存WareHouse存储过程()
		{
			int num;
			num = 13;
			if (UserName.Length != 0 && !Client.挂机)
			{
				try
				{
					SqlParameter[] prams;
					prams = new SqlParameter[4]
					{
						SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, Userid),
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, UserName),
						SqlDBA.MakeInParam("@money", SqlDbType.VarChar, 0, WareHouse_Money),
						SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 4620, GetWareHousebyte())
					};
					Queue sqlPool;
					sqlPool = World.SqlPool;
					DbPoolClass dbPoolClass;
					dbPoolClass = new DbPoolClass();
					dbPoolClass.Conn = DBA.getstrConnection(null);
					dbPoolClass.Prams = prams;
					dbPoolClass.Sql = "XWWL_UPDATE_USER_Warehouse";
					sqlPool.Enqueue(dbPoolClass);
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "保存WareHouse数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
				}
			}
		}

		public void 保存综合仓库存储过程()
		{
			int num;
			num = 13;
			if (UserName.Length != 0 && !Client.挂机)
			{
				try
				{
					SqlParameter[] prams;
					prams = new SqlParameter[5]
					{
						SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, Userid),
						SqlDBA.MakeInParam("@money", SqlDbType.VarChar, 0, WareHouse_chung_Money),
						SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 4620, Get综合仓库byte()),
						SqlDBA.MakeInParam("@strItime", SqlDbType.VarBinary, 50, Get综合仓库品byte()),
						SqlDBA.MakeInParam("@zbver", SqlDbType.Int, 0, 综合仓库装备数据版本)
					};
					Queue sqlPool;
					sqlPool = World.SqlPool;
					DbPoolClass dbPoolClass;
					dbPoolClass = new DbPoolClass();
					dbPoolClass.Conn = DBA.getstrConnection(null);
					dbPoolClass.Prams = prams;
					dbPoolClass.Sql = "XWWL_UPDATE_ID_Warehouse";
					sqlPool.Enqueue(dbPoolClass);
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "保存综合仓库数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
				}
			}
		}

		public void 检察元宝数据(int int_109, int int_110)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			num2 = 2;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 2;
			while (true)
			{
				switch ((int_109 <= 0) ? 16 : 19)
				{
				case 16:
					return;
				case 19:
					if (World.元宝检测 == 1)
					{
						num2 = 14;
						num5 = 14;
						goto case 14;
					}
					goto case 4;
				case 14:
					num2 = 17;
					num5 = 17;
					goto case 17;
				case 17:
					if (int_109 >= World.单次交易元宝数量上限)
					{
						num2 = 5;
						num5 = 5;
						goto case 5;
					}
					goto case 7;
				case 5:
					Form1.WriteLine(77, "元宝交易数量超出系统允许上限[" + Userid + "]-[" + UserName + "]            [交易数量：" + int_109 + "]      [系统允许上限数量：" + World.单次交易元宝数量上限 + "]");
					num3 = World.元宝检测操作;
					num2 = 9;
					num5 = 9;
					goto case 9;
				case 9:
					if (num3 != 1)
					{
						num2 = 12;
						num5 = 12;
						goto case 12;
					}
					return;
				case 12:
					num2 = 15;
					num5 = 15;
					goto case 15;
				case 15:
					if (num3 != 2)
					{
						num2 = 13;
						num5 = 13;
						goto case 13;
					}
					封号(999999, Userid, "元宝检测操作2-1");
					num2 = 10;
					num5 = 10;
					goto case 7;
				case 13:
					num2 = 7;
					num5 = 7;
					goto case 7;
				case 7:
				case 10:
					num2 = 6;
					num5 = 6;
					goto case 6;
				case 6:
					if (FLD_RXPIONT >= World.帐号总元宝上限)
					{
						num2 = 0;
						num5 = 0;
						goto case 0;
					}
					goto case 4;
				case 0:
				{
					string[] array;
					array = new string[9]
					{
						"玩家元宝总数超出系统允许上限[",
						Userid,
						"]-[",
						UserName,
						"]            [元宝总数：",
						null,
						null,
						null,
						null
					};
					array[5] = FLD_RXPIONT.ToString();
					array[6] = "]      [系统允许上限数量：";
					array[7] = World.帐号总元宝上限.ToString();
					array[8] = "]";
					Form1.WriteLine(77, string.Concat(array));
					num4 = World.元宝检测操作;
					num2 = 8;
					num5 = 8;
					goto case 8;
				}
				case 8:
					if (num4 != 1)
					{
						num2 = 3;
						num5 = 3;
						goto case 3;
					}
					FLD_RXPIONT = 0;
					保存元宝数据();
					return;
				case 3:
					num2 = 1;
					num5 = 1;
					goto case 1;
				case 1:
					if (num4 == 2)
					{
						num2 = 18;
						num5 = 18;
						goto case 18;
					}
					goto case 4;
				case 18:
					封号(999999, Userid, "元宝检测操作2-2");
					num2 = 4;
					num5 = 4;
					goto case 4;
				case 4:
					num2 = 20;
					num5 = 20;
					goto case 20;
				case 20:
					if (int_110 == 0)
					{
						num2 = 11;
						num5 = 11;
						break;
					}
					FLD_RXPIONT += int_109;
					GameMessage("đạt được " + int_109 + " Thỏi [" + DateTime.Now.ToString() + "]", 22, "GameMessage");
					return;
				default:
					continue;
				case 11:
					break;
				}
				break;
			}
			FLD_RXPIONT -= int_109;
			GameMessage("Tiêu dùng " + int_109 + " Thỏi [" + DateTime.Now.ToString() + "]", 22, "GameMessage");
		}

		public void 检察元宝积分数据(int int_109, int int_110)
		{
			if (int_109 > 0)
			{
				if (int_110 == 0)
				{
					FLD_RXPIONTX -= int_109;
				}
				else
				{
					FLD_RXPIONTX += int_109;
				}
			}
		}

		public void 保存元宝数据()
		{
			int num;
			num = 2;
			try
			{
				SqlParameter[] prams;
				prams = new SqlParameter[5]
				{
					SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, Userid),
					SqlDBA.MakeInParam("@rxpiont", SqlDbType.Int, 0, FLD_RXPIONT),
					SqlDBA.MakeInParam("@rxpiontx", SqlDbType.Int, 0, FLD_RXPIONTX),
					SqlDBA.MakeInParam("@coin", SqlDbType.Int, 0, FLD_Coin),
					SqlDBA.MakeInParam("@safeword", SqlDbType.VarChar, 20, 游戏安全码)
				};
				Queue sqlPool;
				sqlPool = World.SqlPool;
				DbPoolClass dbPoolClass;
				dbPoolClass = new DbPoolClass();
				dbPoolClass.Conn = DBA.getstrConnection("rxjhaccount");
				dbPoolClass.Prams = prams;
				dbPoolClass.Sql = "XWWL_UPDATE_RXPIONT";
				sqlPool.Enqueue(dbPoolClass);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存ID      元宝      数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
		}

		public void 保存会员数据()
		{
			int num;
			num = 6;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("UPDATE  TBL_ACCOUNT  SET      FLD_VIP={1},FLD_VIPTIM='{2}'      WHERE      FLD_ID='{0}'", Userid, 1, FLD_VIPTIM);
			if (DBA.ExeSqlCommand(stringBuilder.ToString(), "rxjhaccount") == -1)
			{
				Form1.WriteLine(1, "保存ID      会员      数据出错[" + Userid + "]-[" + UserName + "]");
			}
		}

		public void 保存八彩会员数据()
		{
			int num;
			num = 5;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("UPDATE TBL_ACCOUNT SET FLD_QCVIP={1},FLD_QCVIPTIM='{2}' WHERE FLD_ID='{0}'", Userid, 1, FLD_QCVIPTIM);
			if (DBA.ExeSqlCommand(stringBuilder.ToString(), "rxjhaccount") == -1)
			{
				Form1.WriteLine(1, "保存ID 八彩会员 数据出错[" + Userid + "]-[" + UserName + "]");
			}
		}

		public void 保存人物的数据()
		{
			int num;
			num = 13;
			try
			{
				if (UserName.Length != 0)
				{
					保存人物数据存储过程();
					保存WareHouse存储过程();
					保存综合仓库存储过程();
					if (人物灵兽 != null)
					{
						人物灵兽.保存数据();
					}
					存档时间 = true;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
		}

		public void 保存帮派数据()
		{
			int num;
			num = 16;
			try
			{
				StringBuilder stringBuilder;
				stringBuilder = null;
				SqlParameter[] array;
				array = null;
				if (UserName.Length != 0 && 帮派Id != 0)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("UPDATE  TBL_XWWL_GuildMember  SET  FLD_LEVEL   =  @zw   WHERE  FLD_NAME  =   @Username");
					array = new SqlParameter[2]
					{
						SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, Player_Level),
						SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, UserName)
					};
					if (DBA.ExeSqlCommand(stringBuilder.ToString(), array) == -1)
					{
						Form1.WriteLine(3, "保存人物帮派等级数据出错1[" + Userid + "]-[" + UserName + "]");
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存人物帮派等级数据出错2[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
		}

		public byte[] Get时间药品byte()
		{
			int num;
			num = 4;
			byte[] array;
			array = new byte[320];
			try
			{
				int num2;
				num2 = 0;
				foreach (时间药品类 value in 时间药品.Values)
				{
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.药品ID), 0, array, num2 * 8, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.时间), 0, array, num2 * 8 + 4, 4);
					num2++;
				}
				return array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get时间药品byte[" + Userid + "]-[" + UserName + "][" + 时间药品.Count + "]" + ex.Message);
				return array;
			}
		}

		public byte[] Get称号药品byte()
		{
			int num;
			num = 13;
			byte[] array;
			array = new byte[320];
			try
			{
				int num2;
				num2 = 0;
				foreach (称号药品类 value in 称号药品.Values)
				{
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.药品ID), 0, array, num2 * 8, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.时间), 0, array, num2 * 8 + 4, 4);
					num2++;
				}
				return array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get称号药品byte[" + Userid + "]-[" + UserName + "][" + 称号药品.Count + "]" + ex.Message);
				return array;
			}
		}

		public byte[] Get任务byte()
		{
			int num;
			num = 12;
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				byte[] array;
				array = null;
				Dictionary<int, 任务类>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, 任务类>.ValueCollection.Enumerator);
				if (任务 == null)
				{
					return new byte[400];
				}
				foreach (任务类 value in 任务.Values)
				{
					发包类.Write2(value.任务ID);
					发包类.Write2(value.任务阶段ID);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get任务byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
			return 发包类.ToArray3();
		}

		public byte[] Get土灵符byte()
		{
			int num;
			num = 13;
			byte[] array;
			array = new byte[990];
			try
			{
				IDictionaryEnumerator dictionaryEnumerator;
				dictionaryEnumerator = 土灵符坐标.GetEnumerator();
				try
				{
					int num2;
					num2 = 0;
					坐标Class 坐标Class;
					坐标Class = null;
					while (dictionaryEnumerator.MoveNext())
					{
						DictionaryEntry dictionaryEntry;
						dictionaryEntry = (DictionaryEntry)dictionaryEnumerator.Current;
						坐标Class = (坐标Class)dictionaryEntry.Value;
						num2 = (int)dictionaryEntry.Key;
						if (num2 >= 10)
						{
							System.Buffer.BlockCopy(Encoding.Default.GetBytes(坐标Class.Rxjh_name), 0, array, (num2 - 10) * 32, Encoding.Default.GetBytes(坐标Class.Rxjh_name).Length);
							System.Buffer.BlockCopy(Buffer.GetBytes(坐标Class.Rxjh_Map), 0, array, (num2 - 10) * 32 + 15, 4);
							System.Buffer.BlockCopy(BitConverter.GetBytes(坐标Class.Rxjh_X), 0, array, (num2 - 10) * 32 + 19, 4);
							System.Buffer.BlockCopy(BitConverter.GetBytes(坐标Class.Rxjh_Y), 0, array, (num2 - 10) * 32 + 23, 4);
							System.Buffer.BlockCopy(BitConverter.GetBytes(坐标Class.Rxjh_Z), 0, array, (num2 - 10) * 32 + 27, 4);
						}
					}
				}
				finally
				{
					IDisposable disposable;
					disposable = (dictionaryEnumerator as IDisposable);
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				return array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get土灵符byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] Get个人药品byte()
		{
			int num;
			num = 10;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			byte[] array;
			array = new byte[320];
			try
			{
				num2 = 3;
				IEnumerator<追加状态类> enumerator;
				enumerator = null;
				byte[] array2;
				array2 = null;
				追加状态类 追加状态类;
				追加状态类 = null;
				if (追加状态列表 != null)
				{
					num2 = 4;
					enumerator = 追加状态列表.Values.GetEnumerator();
					num2 = 1;
					try
					{
						num2 = 4;
						while (true)
						{
							num2 = 6;
							if (!enumerator.MoveNext())
							{
								break;
							}
							追加状态类 = enumerator.Current;
							num2 = 2;
							if (追加状态类.FLD_RESIDE1 == 1)
							{
								num2 = 3;
								System.Buffer.BlockCopy(Buffer.GetBytes(追加状态类.FLD_PID), 0, array, num3 * 8, 4);
								System.Buffer.BlockCopy(Buffer.GetBytes(追加状态类.FLD_sj), 0, array, num3 * 8 + 4, 4);
								num3++;
								num2 = 1;
							}
						}
						num2 = 0;
						num2 = 5;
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
					array2 = array;
					num2 = 2;
					return array2;
				}
				array2 = array;
				num2 = 0;
				return array2;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get个人药品byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] Get个人药品Newbyte()
		{
			int num;
			num = 12;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			byte[] array;
			array = new byte[240];
			try
			{
				num2 = 4;
				byte[] array2;
				array2 = null;
				IEnumerator<追加状态New类> enumerator;
				enumerator = null;
				if (追加状态New列表 != null)
				{
					num2 = 2;
					enumerator = 追加状态New列表.Values.GetEnumerator();
					num2 = 3;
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
							追加状态New类 current;
							current = enumerator.Current;
							System.Buffer.BlockCopy(Buffer.GetBytes(current.FLD_PID), 0, array, num3 * 16, 4);
							System.Buffer.BlockCopy(Buffer.GetBytes(current.FLD_sj), 0, array, num3 * 16 + 4, 4);
							System.Buffer.BlockCopy(Buffer.GetBytes(current.数量), 0, array, num3 * 16 + 8, 4);
							System.Buffer.BlockCopy(Buffer.GetBytes(current.数量类型), 0, array, num3 * 16 + 12, 4);
							num3++;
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
					array2 = array;
					num2 = 1;
					return array2;
				}
				array2 = array;
				num2 = 0;
				return array2;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get个人药品Newbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] GetWareHousebyte()
		{
			int num;
			num = 14;
			int num2;
			num2 = 0;
			byte[] array;
			array = new byte[4620];
			try
			{
				byte[] result;
				result = null;
				bool flag2;
				flag2 = true;
				while (true)
				{
					int num3;
					num3 = 0;
					num2 = 5;
					int num4;
					num4 = 5;
					bool flag;
					flag = true;
					while (true)
					{
						IL_00e3:
						num2 = 2;
						num4 = 2;
						while (true)
						{
							switch ((num3 >= 60) ? 4 : 0)
							{
							case 0:
								try
								{
									System.Buffer.BlockCopy(WareHouse[num3].Byte_Item, 0, array, num3 * World.数据库单个物品大小, World.数据库单个物品大小);
								}
								catch
								{
									System.Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, num3 * World.数据库单个物品大小, World.数据库单个物品大小);
								}
								num3++;
								num2 = 3;
								num4 = 3;
								goto IL_00e3;
							case 4:
								result = array;
								num2 = 1;
								num4 = 1;
								goto case 1;
							case 1:
								return result;
							case 2:
								continue;
							case 3:
							case 5:
								goto IL_00e3;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_GetWareHousebyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] Get综合仓库byte()
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			byte[] array;
			array = new byte[4620];
			try
			{
				byte[] result;
				result = null;
				bool flag2;
				flag2 = true;
				while (true)
				{
					int num3;
					num3 = 0;
					num2 = 5;
					int num4;
					num4 = 5;
					bool flag;
					flag = true;
					while (true)
					{
						IL_00e2:
						num2 = 2;
						num4 = 2;
						while (true)
						{
							switch ((num3 >= 60) ? 4 : 0)
							{
							case 0:
								try
								{
									System.Buffer.BlockCopy(Public_WareHouse[num3].Byte_Item, 0, array, num3 * World.数据库单个物品大小, World.数据库单个物品大小);
								}
								catch
								{
									System.Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, num3 * World.数据库单个物品大小, World.数据库单个物品大小);
								}
								num3++;
								num2 = 3;
								num4 = 3;
								goto IL_00e2;
							case 4:
								result = array;
								num2 = 1;
								num4 = 1;
								goto case 1;
							case 1:
								return result;
							case 2:
								continue;
							case 3:
							case 5:
								goto IL_00e2;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get综合仓库byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] Get综合仓库品byte()
		{
			int num;
			num = 19;
			byte[] array;
			array = new byte[16];
			try
			{
				Dictionary<int, 公有药品类>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, 公有药品类>.ValueCollection.Enumerator);
				int num2;
				num2 = 0;
				byte[] array2;
				array2 = null;
				if (公有药品 != null)
				{
					num2 = 0;
					foreach (公有药品类 value in 公有药品.Values)
					{
						System.Buffer.BlockCopy(Buffer.GetBytes(value.药品ID), 0, array, num2 * 8, 4);
						System.Buffer.BlockCopy(Buffer.GetBytes(value.时间), 0, array, num2 * 8 + 4, 4);
						num2++;
					}
					return array;
				}
				return array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get综合仓库品byte[" + Userid + "]-[" + UserName + "][" + 公有药品.Count + "]" + ex.Message);
				return array;
			}
		}

		public byte[] GetWgCodesbyte()
		{
			int num;
			num = 12;
			int num2;
			num2 = 0;
			byte[] array;
			array = new byte[20];
			try
			{
				byte[] result;
				result = null;
				bool flag2;
				flag2 = true;
				while (true)
				{
					int num3;
					num3 = 0;
					num2 = 1;
					int num4;
					num4 = 1;
					bool flag;
					flag = true;
					while (true)
					{
						IL_00c3:
						num2 = 4;
						num4 = 4;
						while (true)
						{
							switch ((num3 >= 12) ? 5 : 2)
							{
							case 2:
							{
								byte[] src;
								try
								{
									src = 气功[num3].气功_byte;
								}
								catch
								{
									src = new byte[2];
								}
								System.Buffer.BlockCopy(src, 0, array, num3, 1);
								num3++;
								num2 = 0;
								num4 = 0;
								goto IL_00c3;
							}
							case 5:
								result = array;
								num2 = 3;
								num4 = 3;
								goto case 3;
							case 3:
								return result;
							case 4:
								continue;
							case 0:
							case 1:
								goto IL_00c3;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_GetWgCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] GetWEARITEMCodesbyte()
		{
			int num;
			num = 5;
			byte[] array;
			array = new byte[2464];
			try
			{
				int num2;
				num2 = 0;
				byte[] array2;
				array2 = null;
				for (int i = 0; i < 16; i++)
				{
					try
					{
						System.Buffer.BlockCopy(Item_Wear[i].Byte_Item, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
					}
					catch
					{
						System.Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
					}
				}
				for (num2 = 0; num2 < 15; num2++)
				{
					try
					{
						System.Buffer.BlockCopy(辅助装备栏装备[num2].Byte_Item, 0, array, (num2 + 16) * World.数据库单个物品大小, World.数据库单个物品大小);
					}
					catch
					{
						System.Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, (num2 + 16) * World.数据库单个物品大小, World.数据库单个物品大小);
					}
				}
				return array;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_GetWEARITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] GetFLD_ITEMCodesbyte()
		{
			int num;
			num = 7;
			int num2;
			num2 = 0;
			byte[] array;
			array = new byte[5082];
			try
			{
				byte[] result;
				result = null;
				bool flag2;
				flag2 = true;
				while (true)
				{
					int num3;
					num3 = 0;
					num2 = 1;
					int num4;
					num4 = 1;
					bool flag;
					flag = true;
					while (true)
					{
						IL_00e2:
						num2 = 4;
						num4 = 4;
						while (true)
						{
							switch ((num3 >= 66) ? 5 : 2)
							{
							case 2:
								try
								{
									System.Buffer.BlockCopy(Item_In_Bag[num3].Byte_Item, 0, array, num3 * World.数据库单个物品大小, World.数据库单个物品大小);
								}
								catch
								{
									System.Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, num3 * World.数据库单个物品大小, World.数据库单个物品大小);
								}
								num3++;
								num2 = 0;
								num4 = 0;
								goto IL_00e2;
							case 5:
								result = array;
								num2 = 3;
								num4 = 3;
								goto case 3;
							case 3:
								return result;
							case 4:
								continue;
							case 0:
							case 1:
								goto IL_00e2;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_GetFLD_ITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] GetFLD_FASHION_ITEMCodesbyte()
		{
			int num;
			num = 4;
			int num2;
			num2 = 0;
			byte[] array;
			array = new byte[4620];
			try
			{
				byte[] result;
				result = null;
				bool flag2;
				flag2 = true;
				while (true)
				{
					int num3;
					num3 = 0;
					num2 = 0;
					int num4;
					num4 = 0;
					bool flag;
					flag = true;
					while (true)
					{
						IL_00e2:
						num2 = 2;
						num4 = 2;
						while (true)
						{
							switch ((num3 >= 60) ? 1 : 3)
							{
							case 3:
								try
								{
									System.Buffer.BlockCopy(披风行囊[num3].Byte_Item, 0, array, num3 * World.数据库单个物品大小, World.数据库单个物品大小);
								}
								catch
								{
									System.Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, num3 * World.数据库单个物品大小, World.数据库单个物品大小);
								}
								num3++;
								num2 = 5;
								num4 = 5;
								goto IL_00e2;
							case 1:
								result = array;
								num2 = 4;
								num4 = 4;
								goto case 4;
							case 4:
								return result;
							case 2:
								continue;
							case 0:
							case 5:
								goto IL_00e2;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_GetFLD_FASHION_ITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] GetQuestITEMCodesbyte()
		{
			int num;
			num = 9;
			int num2;
			num2 = 0;
			byte[] array;
			array = new byte[288];
			try
			{
				byte[] result;
				result = null;
				bool flag2;
				flag2 = true;
				while (true)
				{
					int num3;
					num3 = 0;
					num2 = 0;
					int num4;
					num4 = 0;
					bool flag;
					flag = true;
					while (true)
					{
						IL_00cf:
						num2 = 2;
						num4 = 2;
						while (true)
						{
							switch ((num3 >= 36) ? 1 : 3)
							{
							case 3:
								try
								{
									System.Buffer.BlockCopy(任务物品[num3].Byte_Item, 0, array, num3 * 8, 8);
								}
								catch
								{
									System.Buffer.BlockCopy(new byte[8], 0, array, num3 * 8, 8);
								}
								num3++;
								num2 = 5;
								num4 = 5;
								goto IL_00cf;
							case 1:
								result = array;
								num2 = 4;
								num4 = 4;
								goto case 4;
							case 4:
								return result;
							case 2:
								continue;
							case 0:
							case 5:
								goto IL_00cf;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错GetQuestITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
				return array;
			}
		}

		public byte[] GetFLD_KONGFUCodesbyte()
		{
			int num;
			num = 10;
			int num2;
			num2 = 0;
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				int num3;
				num3 = 0;
				bool flag;
				flag = true;
				bool flag5;
				flag5 = true;
				while (true)
				{
					IL_0018:
					int num4;
					num4 = 0;
					num2 = 2;
					int num5;
					num5 = 2;
					bool flag2;
					flag2 = true;
					bool flag6;
					flag6 = true;
					while (true)
					{
						IL_002a:
						num2 = 6;
						num5 = 6;
						bool flag3;
						flag3 = true;
						bool flag7;
						flag7 = true;
						while (true)
						{
							IL_0039:
							if (num4 < 3)
							{
								num3 = 0;
								num2 = 7;
								num5 = 7;
								bool flag4;
								flag4 = true;
								bool flag8;
								flag8 = true;
								while (true)
								{
									IL_0059:
									num2 = 1;
									num5 = 1;
									while (true)
									{
										switch ((num3 >= 32) ? 5 : 0)
										{
										case 3:
											break;
										default:
											goto IL_0018;
										case 2:
										case 8:
											goto IL_002a;
										case 6:
											goto IL_0039;
										case 7:
										case 11:
											goto IL_0059;
										case 0:
											if (武功新[num4, num3] != null)
											{
												num2 = 4;
												num5 = 4;
												goto case 4;
											}
											goto case 10;
										case 4:
											发包类.Write4(武功新[num4, num3].FLD_PID);
											发包类.Write4(武功新[num4, num3].武功_等级);
											num2 = 10;
											num5 = 10;
											goto case 10;
										case 10:
											num3++;
											num2 = 11;
											num5 = 11;
											goto IL_0059;
										case 5:
											num4++;
											num2 = 8;
											num5 = 8;
											goto IL_002a;
										case 1:
											continue;
										case 9:
											goto IL_0164;
										}
										break;
									}
									break;
								}
								break;
							}
							num2 = 9;
							num5 = 9;
							goto IL_0164;
							IL_0164:
							num2 = 3;
							num5 = 3;
							break;
						}
						break;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_GetFLD_KONGFUCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
			return 发包类.ToArray3();
		}

		public byte[] Get升天武功Codesbyte()
		{
			int num;
			num = 9;
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				bool flag;
				flag = true;
				bool flag3;
				flag3 = true;
				while (true)
				{
					IL_0013:
					int num2;
					num2 = 0;
					int num3;
					num3 = 1;
					int num4;
					num4 = 1;
					bool flag2;
					flag2 = true;
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_0025:
						num3 = 4;
						num4 = 4;
						while (true)
						{
							switch ((num2 < 32) ? 3 : 0)
							{
							case 2:
								break;
							default:
								goto IL_0013;
							case 1:
							case 5:
								goto IL_0025;
							case 3:
								if (武功新[3, num2] != null)
								{
									num3 = 6;
									num4 = 6;
									goto case 6;
								}
								goto case 7;
							case 6:
								发包类.Write4(武功新[3, num2].FLD_PID);
								发包类.Write4(武功新[3, num2].武功_等级);
								num3 = 7;
								num4 = 7;
								goto case 7;
							case 7:
								num2++;
								num3 = 5;
								num4 = 5;
								goto IL_0025;
							case 0:
								num3 = 2;
								num4 = 2;
								break;
							case 4:
								continue;
							}
							break;
						}
						break;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get升天武功Codesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
			return 发包类.ToArray3();
		}

		public byte[] Get升天气功Codesbyte()
		{
			int num;
			num = 5;
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				foreach (升天气功类 value in 升天气功.Values)
				{
					发包类.Write2(value.气功ID);
					发包类.Write2(value.气功量);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存的数据出错_Get升天气功odesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
			}
			return 发包类.ToArray3();
		}

		public void 地面物品增加(byte[] byte_0, float float_3, float float_4, float float_5)
		{
			int num;
			num = 3;
			try
			{
				发包类 发包类;
				发包类 = new 发包类();
				发包类.Write4(1);
				发包类.Write(byte_0, 0, 16);
				发包类.Write(float_3);
				发包类.Write(15f);
				发包类.Write(float_4);
				发包类.Write(byte_0, 16, 60);
				if (Client != null)
				{
					Client.SendPak(发包类, 29184, 9999);
				}
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[6]
				{
					"地面物品增加数据113      出错",
					Client.WorldId.ToString(),
					"|",
					Client.ToString(),
					"      ",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
		}

		public void 地面物品增加(Dictionary<long, 地面物品类> dictionary_0)
		{
			int num;
			num = 1;
			try
			{
				int num2;
				num2 = 0;
				num2 = 1;
				发包类 发包类;
				发包类 = null;
				if (dictionary_0 != null)
				{
					num2 = 4;
					num2 = 5;
					if (dictionary_0.Count > 0)
					{
						num2 = 3;
						发包类 = new 发包类();
						num2 = 0;
						try
						{
							发包类.Write4(dictionary_0.Count);
							Dictionary<long, 地面物品类>.ValueCollection.Enumerator enumerator;
							enumerator = dictionary_0.Values.GetEnumerator();
							num2 = 0;
							try
							{
								num2 = 4;
								while (true)
								{
									num2 = 0;
									if (!enumerator.MoveNext())
									{
										break;
									}
									地面物品类 current;
									current = enumerator.Current;
									发包类.Write(current.Byte_Item, 0, 12);
									发包类.Write4(0);
									发包类.Write(current.Byte_Item, 12, 4);
									发包类.Write(current.Rxjh_X);
									发包类.Write(15f);
									发包类.Write(current.Rxjh_Y);
									发包类.Write(current.Byte_Item, 16, 56);
									发包类.Write4(0);
									发包类.Write4(0);
									num2 = 2;
								}
								num2 = 1;
								num2 = 3;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							num2 = 1;
							if (Client != null)
							{
								num2 = 4;
								Client.SendPak(发包类, 29184, UserSessionID);
								num2 = 3;
							}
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
				}
				num2 = 2;
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[6]
				{
					"地面物品增加数据 出错",
					Client.WorldId.ToString(),
					"|",
					Client.ToString(),
					" ",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
		}

		public void 地面物品消失(long long_5)
		{
			int num;
			num = 10;
			try
			{
				发包类 发包类;
				发包类 = new 发包类();
				发包类.Write8(long_5);
				if (Client != null)
				{
					Client.SendPak(发包类, 29440, UserSessionID);
				}
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[6]
				{
					"地面物品消失数据      出错",
					Client.WorldId.ToString(),
					"|",
					Client.ToString(),
					"      ",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
		}

		public 发包类 得到更新人物数据(Players players_0)
		{
			int num;
			num = 0;
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				发包类 发包类2;
				发包类2 = null;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				if (players_0 == null)
				{
					return null;
				}
				if (players_0.Client == null)
				{
					return null;
				}
				发包类.Write4(1);
				发包类.Write4(players_0.UserSessionID);
				发包类.WriteName(players_0.UserName);
				发包类.Write(0);
				发包类.Write4(players_0.帮派Id);
				发包类.WriteName(players_0.TEN_BANG_DANG);
				发包类.Write(players_0.帮派人物等级);
				if (players_0.帮派门徽 != null)
				{
					发包类.Write2(World.服务器组ID);
				}
				else
				{
					发包类.Write2(0);
				}
				发包类.Write(players_0.Player_Zx);
				发包类.Write(players_0.Player_Level);
				发包类.Write(players_0.Player_Job_leve);
				发包类.Write(players_0.Player_Job);
				发包类.Write2(0);
				发包类.Write2(players_0.New人物模版.发色);
				发包类.Write2(players_0.New人物模版.发型);
				发包类.Write2(players_0.New人物模版.脸型);
				发包类.Write(players_0.New人物模版.声音);
				发包类.Write(players_0.New人物模版.性别);
				发包类.Write(players_0.人物坐标_X);
				发包类.Write(players_0.人物坐标_Z);
				发包类.Write(players_0.人物坐标_Y);
				发包类.Write4(players_0.Player_FLD_Map);
				发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[0].物品ID, 0));
				发包类.Write4(0);
				发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[1].物品ID, 0));
				发包类.Write4(0);
				发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[2].物品ID, 0));
				发包类.Write4(0);
				发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[4].物品ID, 0));
				发包类.Write4(0);
				发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[3].物品ID, 0));
				发包类.Write4(0);
				发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[5].物品ID, 0));
				发包类.Write4(0);
				发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[9].物品ID, 0));
				发包类.Write4(0);
				发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[10].物品ID, 0));
				发包类.Write4(0);
				if (players_0.Player_FLD_Map != 9001 && players_0.Player_FLD_Map != 9101 && players_0.Player_FLD_Map != 9201)
				{
					发包类.Write4(players_0.Item_Wear[3].FLD_强化数量);
				}
				else
				{
					发包类.Write4(0);
				}
				if (players_0.Player_FLD_Map == 801)
				{
					if (players_0.PHE_CHIEN_TRANH_QUYEN_LUC == "仙族")
					{
						if (players_0.Player_Sex == 1)
						{
							发包类.Write4(16900001);
						}
						else
						{
							发包类.Write4(26900075);
						}
					}
					else if (players_0.Player_Sex == 1)
					{
						发包类.Write4(16900672);
					}
					else
					{
						发包类.Write4(26900672);
					}
				}
				else
				{
					发包类.Write4(BitConverter.ToInt32(players_0.Item_Wear[11].物品ID, 0));
				}
				发包类.Write4(0);
				num3 = ConfigClass.GetConfig(players_0.Config, players_0.Player_FLD_Map);
				if (players_0.追加状态列表 != null && players_0.追加状态列表.ContainsKey(700014))
				{
					num3 += 8;
				}
				if (players_0.行走状态id1 == 1)
				{
					发包类.Write(num3 + 1);
				}
				else if (players_0.行走状态id1 == 0)
				{
					发包类.Write(num3);
				}
				if (players_0.Player_Job == 7)
				{
					if (players_0.追加状态列表 != null)
					{
						if (players_0.追加状态列表.ContainsKey(900401))
						{
							发包类.Write(18);
						}
						else if (players_0.追加状态列表.ContainsKey(900402))
						{
							发包类.Write(34);
						}
						else if (players_0.追加状态列表.ContainsKey(900403))
						{
							发包类.Write(66);
						}
						else if (players_0.Config.武勋开关 == 90 && players_0.称号药品.ContainsKey(1008001478))
						{
							发包类.Write(8);
						}
						else if (players_0.Config.武勋开关 != 0)
						{
							发包类.Write(1);
						}
						else
						{
							发包类.Write(0);
						}
					}
					else if (players_0.Config.武勋开关 == 90 && players_0.称号药品.ContainsKey(1008001478))
					{
						if (players_0.Config.头发开关 != 1 && players_0.Config.头发开关 != 0)
						{
							发包类.Write(136);
						}
						else
						{
							发包类.Write(8);
						}
					}
					else if (players_0.Config.武勋开关 != 0)
					{
						if (players_0.Config.头发开关 != 1 && players_0.Config.头发开关 != 0)
						{
							发包类.Write(129);
						}
						else
						{
							发包类.Write(1);
						}
					}
					else if (players_0.Config.武勋开关 == 0)
					{
						if (players_0.Config.头发开关 != 1 && players_0.Config.头发开关 != 0)
						{
							发包类.Write(128);
						}
						else
						{
							发包类.Write(0);
						}
					}
					else
					{
						发包类.Write(0);
					}
				}
				else if (players_0.Config.武勋开关 == 90 && players_0.称号药品.ContainsKey(1008001478))
				{
					if (players_0.Config.头发开关 != 1 && players_0.Config.头发开关 != 0)
					{
						发包类.Write(136);
					}
					else
					{
						发包类.Write(8);
					}
				}
				else if (players_0.Config.武勋开关 != 0)
				{
					if (players_0.Config.头发开关 != 1 && players_0.Config.头发开关 != 0)
					{
						发包类.Write(129);
					}
					else
					{
						发包类.Write(1);
					}
				}
				else if (players_0.Config.武勋开关 == 0)
				{
					if (players_0.Config.头发开关 != 1 && players_0.Config.头发开关 != 0)
					{
						发包类.Write(128);
					}
					else
					{
						发包类.Write(0);
					}
				}
				else
				{
					发包类.Write(0);
				}
				发包类.Write2(琴师状态);
				发包类.Write(players_0.人物坐标_X);
				发包类.Write(players_0.人物坐标_Z);
				发包类.Write(players_0.人物坐标_Y);
				发包类.Write4(0);
				发包类.Write4(0);
				if (players_0.人物灵兽 != null)
				{
					if (players_0.人物灵兽.骑 == 1)
					{
						发包类.Write4(3);
					}
					else
					{
						发包类.Write4(0);
					}
				}
				else
				{
					发包类.Write4(255);
				}
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write4(players_0.Player_WuXun);
				if (players_0.Player_FLD_Map == 801)
				{
					发包类.Write4(0);
				}
				else
				{
					发包类.Write4(players_0.人物善恶);
				}
				发包类.Write2(0);
				if (players_0.人物PK模式 != 0)
				{
					发包类.Write2(1);
				}
				else
				{
					发包类.Write2(0);
				}
				if (players_0.追加状态列表 != null)
				{
					if (players_0.追加状态列表.ContainsKey(1008000183))
					{
						发包类.Write4(2);
					}
					else if (players_0.追加状态列表.ContainsKey(1008000156))
					{
						发包类.Write4(1);
					}
					else if (players_0.追加状态列表.ContainsKey(1008000195))
					{
						发包类.Write4(4);
					}
					else if (players_0.追加状态列表.ContainsKey(1008000187))
					{
						发包类.Write4(3);
					}
					else
					{
						发包类.Write4(0);
					}
				}
				else
				{
					发包类.Write4(0);
				}
				发包类.Write4(players_0.潜行模式);
				if (players_0.追加状态列表 != null)
				{
					if (players_0.追加状态列表.ContainsKey(1008000188))
					{
						发包类.Write4(1);
					}
					else if (players_0.追加状态列表.ContainsKey(1008000252))
					{
						发包类.Write4(20);
					}
					else if (players_0.追加状态列表.ContainsKey(1008000245))
					{
						发包类.Write4(8);
					}
					else if (players_0.追加状态列表.ContainsKey(1008000232))
					{
						发包类.Write4(6);
					}
					else
					{
						发包类.Write4(0);
					}
				}
				else
				{
					发包类.Write4(0);
				}
				发包类.Write(players_0.人物名字模版, 0, 16);
				发包类.Write(players_0.人物名字模版, 16, 16);
				发包类.Write(players_0.人物名字模版, 32, 16);
				发包类.Write4(0);
				if (players_0.Config.蔬菜武器开关 == 1)
				{
					if (players_0.追加状态列表 != null)
					{
						if (!players_0.追加状态列表.ContainsKey(1008000240) && !players_0.追加状态列表.ContainsKey(1008000241) && !players_0.追加状态列表.ContainsKey(1008000242))
						{
							if (!players_0.追加状态列表.ContainsKey(1008000250) && !players_0.追加状态列表.ContainsKey(1008000251))
							{
								if (!players_0.追加状态列表.ContainsKey(1008000304) && !players_0.追加状态列表.ContainsKey(1008000305))
								{
									if (!players_0.追加状态列表.ContainsKey(1008000306) && !players_0.追加状态列表.ContainsKey(1008000307))
									{
										if (!players_0.追加状态列表.ContainsKey(1008000325) && !players_0.追加状态列表.ContainsKey(1008000326))
										{
											if (!players_0.追加状态列表.ContainsKey(1008001111) && !players_0.追加状态列表.ContainsKey(1008001112))
											{
												发包类.Write4(0);
											}
											else
											{
												发包类.Write4(5);
											}
										}
										else
										{
											发包类.Write4(4);
										}
									}
									else
									{
										发包类.Write4(3);
									}
								}
								else
								{
									发包类.Write4(3);
								}
							}
							else
							{
								发包类.Write4(2);
							}
						}
						else
						{
							发包类.Write4(1);
						}
					}
					else
					{
						发包类.Write4(0);
					}
				}
				else
				{
					发包类.Write4(0);
				}
				if (players_0.FLD_情侣.Length != 0)
				{
					发包类.Write(1);
					发包类.WriteName(players_0.FLD_情侣);
					if (players_0.是否已婚 == 1)
					{
						发包类.Write2(players_0.FLD_爱情度等级);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				else
				{
					发包类.Write(0);
					发包类.WriteName(string.Empty);
					发包类.Write2(0);
				}
				发包类.Write2(0);
				发包类.Write(1);
				if (players_0.Player_FLD_Map != 9001 && players_0.Player_FLD_Map != 9101 && players_0.Player_FLD_Map != 9201)
				{
					发包类.Write(players_0.Item_Wear[3].FLD_FJ_进化);
					发包类.Write(players_0.Item_Wear[3].FLD_属性类型);
					发包类.Write(players_0.Item_Wear[3].FLD_属性数量);
				}
				else
				{
					发包类.Write(0);
					发包类.Write(0);
					发包类.Write(0);
				}
				if (players_0.Player_FLD_Map == 801)
				{
					if (players_0.PHE_CHIEN_TRANH_QUYEN_LUC == "仙族")
					{
						发包类.Write2(1);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				else
				{
					发包类.Write2(0);
				}
				发包类.Write2(0);
				if (players_0.Player_FLD_Map != 9001 && players_0.Player_FLD_Map != 9101 && players_0.Player_FLD_Map != 9201)
				{
					发包类.Write4(players_0.武勋阶段);
					发包类.Write2(players_0.FLD_荣誉ID);
				}
				else
				{
					发包类.Write4(0);
					发包类.Write2(0);
				}
				if (players_0.Player_FLD_Map == 801)
				{
					发包类.Write2(0);
				}
				else if (players_0.Player_FLD_Map != 9001 && players_0.Player_FLD_Map != 9101 && players_0.Player_FLD_Map != 9201)
				{
					if (players_0.Player_FLD_Map == 7301)
					{
						if (players_0.帮派人物等级 == 6)
						{
							发包类.Write2(1);
						}
						else
						{
							发包类.Write2(0);
						}
					}
					else
					{
						发包类.Write2(称号排名);
					}
				}
				else
				{
					发包类.Write2(0);
				}
				发包类.Write2(players_0.门派称号类型);
				if (players_0.人物灵兽 != null)
				{
					if (players_0.Player_FLD_Map != 9001 && players_0.Player_FLD_Map != 9101 && players_0.Player_FLD_Map != 9201)
					{
						发包类.Write2(1);
						发包类.Write2(players_0.人物灵兽全服ID);
						发包类.WriteString(players_0.人物灵兽.Name, 16);
						发包类.Write4(0);
						发包类.Write1(players_0.人物灵兽.FLD_LEVEL);
						发包类.Write1(players_0.人物灵兽.FLD_JOB_LEVEL);
						发包类.Write1(players_0.人物灵兽.FLD_JOB);
						发包类.Write1(0);
						发包类.Write1(players_0.人物灵兽.Bs);
						发包类.Write1(0);
						if (players_0.人物灵兽.武功新[0, 3] != null)
						{
							发包类.Write4(players_0.人物灵兽.武功新[0, 3].FLD_PID);
						}
						else if (players_0.人物灵兽.武功新[0, 2] != null)
						{
							发包类.Write4(players_0.人物灵兽.武功新[0, 2].FLD_PID);
						}
						else if (players_0.人物灵兽.武功新[0, 1] != null)
						{
							发包类.Write4(players_0.人物灵兽.武功新[0, 1].FLD_PID);
						}
						else
						{
							发包类.Write4(0);
						}
						发包类.Write4(3);
						for (num2 = 0; num2 < 4; num2++)
						{
							发包类.Write4((int)players_0.人物灵兽.宠物以装备[num2].Get物品ID);
						}
						发包类.Write4(256);
					}
					else
					{
						发包类.Write2(0);
						for (num4 = 0; num4 < 14; num4++)
						{
							发包类.Write4(0);
						}
					}
				}
				else
				{
					发包类.Write2(0);
					for (num5 = 0; num5 < 14; num5++)
					{
						发包类.Write4(0);
					}
				}
				发包类.Write4(0);
				发包类.Write4(0);
				if (players_0.检查烈日炎炎状态() && players_0.检查毒蛇出洞状态() && players_0.检查哀鸿遍野状态() && 检查致残状态())
				{
					发包类.Write2(71);
				}
				else if (players_0.检查毒蛇出洞状态() && players_0.检查哀鸿遍野状态() && 检查致残状态())
				{
					发包类.Write2(69);
				}
				else if (players_0.检查烈日炎炎状态() && players_0.检查毒蛇出洞状态() && players_0.检查哀鸿遍野状态())
				{
					发包类.Write2(7);
				}
				else if (players_0.检查毒蛇出洞状态() && 检查致残状态())
				{
					发包类.Write2(66);
				}
				else if (players_0.检查哀鸿遍野状态() && 检查致残状态())
				{
					发包类.Write2(68);
				}
				else if (players_0.检查烈日炎炎状态() && 检查致残状态())
				{
					发包类.Write2(65);
				}
				else if (players_0.检查烈日炎炎状态() && players_0.检查毒蛇出洞状态())
				{
					发包类.Write2(3);
				}
				else if (players_0.检查烈日炎炎状态() && players_0.检查哀鸿遍野状态())
				{
					发包类.Write2(5);
				}
				else if (players_0.检查毒蛇出洞状态() && players_0.检查哀鸿遍野状态())
				{
					发包类.Write2(6);
				}
				else if (players_0.检查致残状态())
				{
					发包类.Write2(64);
				}
				else if (players_0.检查烈日炎炎状态())
				{
					发包类.Write2(1);
				}
				else if (players_0.检查毒蛇出洞状态())
				{
					发包类.Write2(2);
				}
				else if (players_0.检查哀鸿遍野状态())
				{
					发包类.Write2(4);
				}
				else
				{
					发包类.Write2(0);
				}
				发包类.Write2(0);
				if (players_0.Item_Wear[0].FLD_强化数量 == 15 && players_0.Item_Wear[1].FLD_强化数量 == 15 && players_0.Item_Wear[2].FLD_强化数量 == 15 && players_0.Item_Wear[4].FLD_强化数量 == 15 && players_0.Item_Wear[5].FLD_强化数量 == 15)
				{
					发包类.Write2(1);
				}
				else
				{
					发包类.Write2(0);
				}
				if (players_0.Player_FLD_Map != 9001 && players_0.Player_FLD_Map != 9101 && players_0.Player_FLD_Map != 9201)
				{
					if (players_0.Item_Wear[3].FLD_强化数量 == 15)
					{
						发包类.Write2(1);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				else
				{
					发包类.Write2(0);
				}
				发包类.Write4(uint.MaxValue);
				if (players_0.Item_Wear[3].FLD_FJ_四神之力 != 0)
				{
					发包类.Write2(players_0.Item_Wear[3].FLD_FJ_四神之力);
				}
				else
				{
					发包类.Write2(0);
				}
				发包类.Write2(1);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4((int)players_0.Item_Wear[15].Get物品ID);
				发包类.Write4(0);
				发包类.Write4(players_0.Item_Wear[15].FLD_MAGIC1);
				发包类.Write4(players_0.Item_Wear[15].FLD_MAGIC2);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				return 发包类;
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[8]
				{
					"得到更新人物数据  出错",
					Client.WorldId.ToString(),
					"|",
					Client.ToString(),
					"  ",
					Converter.ToString(发包类.ToArray3()),
					"  ",
					null
				};
				array[7] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
				return null;
			}
		}

		public void 更新广播人物数据()
		{
			int num;
			num = 7;
			try
			{
				发包类 发包类;
				发包类 = 得到更新人物数据(Client.Player);
				if (发包类 != null)
				{
					发送当前范围广播数据(发包类, 25600, UserSessionID);
				}
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[6]
				{
					"更新广播人物数据      出错",
					Client.WorldId.ToString(),
					"|",
					Client.ToString(),
					"      ",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
		}

		public void 头顶发光()
		{
			int num;
			num = 2;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA551E00DC0102311000DC0100000000000001000000FFEF0100000000000000000055AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 10, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
				发送当前范围广播数据(array, array.Length);
			}
			catch (Exception)
			{
			}
		}

		public void 头顶发光(Players players_0)
		{
			int num;
			num = 12;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA551E00DC0102311000DC0100000000000001000000FFEF0100000000000000000055AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(players_0.UserSessionID), 0, array, 4, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(players_0.UserSessionID), 0, array, 10, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
				发送当前范围广播数据(array, array.Length);
			}
			catch (Exception)
			{
			}
		}

		public void 更新人物数据(Players players_0)
		{
			int num;
			num = 0;
			try
			{
				发包类 发包类;
				发包类 = 得到更新人物数据(players_0);
				if (发包类 != null)
				{
					Client.SendPak(发包类, 25600, players_0.UserSessionID);
				}
				if (发包类.Length < 224)
				{
					string str;
					str = Converter.ToString(发包类.ToArray3());
					Form1.WriteLine(100, "更新人物数据" + 发包类.Length + "      " + str);
				}
				if (players_0.个人商店 != null)
				{
					更新个人商店数据(players_0);
				}
			}
			catch (Exception ex)
			{
				string[] array;
				array = new string[6]
				{
					"更新人物数据      出错",
					Client.WorldId.ToString(),
					"|",
					Client.ToString(),
					"      ",
					null
				};
				array[5] = ex?.ToString();
				Form1.WriteLine(1, string.Concat(array));
			}
		}

		public void 更新个人商店数据(Players players_0)
		{
			发包类 发包类;
			发包类 = null;
			if (players_0.个人商店.个人商店是否开启)
			{
				发包类 = new 发包类();
				发包类.Write4(1);
				发包类.Write4(players_0.UserSessionID);
				发包类.Write4(players_0.UserSessionID);
				发包类.Write2((byte)players_0.个人商店.商店名.Length);
				发包类.Write(players_0.个人商店.商店名, 0, players_0.个人商店.商店名.Length);
				if (Client != null)
				{
					Client.SendPak(发包类, 51712, UserSessionID);
				}
			}
		}

		public bool 检查红月狂风状态()
		{
			return GetAddState(1008001172);
		}

		public bool 检查哀鸿遍野状态()
		{
			return GetAddState(1008001176);
		}

		public bool 检查满月狂风状态()
		{
			if (!GetAddState(1008001171))
			{
				return 怒;
			}
			return true;
		}

		public bool 检查毒蛇出洞状态()
		{
			return GetAddState(1008001170);
		}

		public bool 检查致残状态()
		{
			return GetAddState(1008002012);
		}

		public bool 检查烈日炎炎状态()
		{
			return GetAddState(1008001169);
		}

		public bool 检查长虹贯天状态()
		{
			return GetAddState(1008001173);
		}

		public bool 检查和弦状态()
		{
			if (!追加状态列表.ContainsKey(900401) && !追加状态列表.ContainsKey(900402))
			{
				return 追加状态列表.ContainsKey(900403);
			}
			return true;
		}

		public void 更换装备位置(int int_109, int int_110, int int_111, int int_112, byte[] byte_0, int int_113)
		{
			int num;
			num = 5;
			try
			{
				byte[] array;
				array = null;
				int num2;
				num2 = BitConverter.ToInt32(byte_0, 8);
				if (int_109 == 1 && int_111 == 0)
				{
					num2 = (int)Item_Wear[int_112].Get物品ID;
					if (Item_Wear[int_112].FLD_Intrgration == 1)
					{
						num2 -= 5000;
					}
				}
				array = Converter.hexStringToByte("AA55820098011B0074000100000001000003010000002F2724060000000042EEF80500000000010000000000000000030100640100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000E8030000000000000000000000000000000000000000000000000000000000000000000055AA");
				byte[] bytes;
				bytes = BitConverter.GetBytes(int_109);
				byte[] bytes2;
				bytes2 = BitConverter.GetBytes(int_110);
				byte[] bytes3;
				bytes3 = BitConverter.GetBytes(int_111);
				byte[] bytes4;
				bytes4 = BitConverter.GetBytes(int_112);
				System.Buffer.BlockCopy(bytes, 0, array, 14, 1);
				System.Buffer.BlockCopy(bytes2, 0, array, 15, 1);
				System.Buffer.BlockCopy(bytes3, 0, array, 16, 1);
				System.Buffer.BlockCopy(bytes4, 0, array, 17, 1);
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_113), 0, array, 18, 4);
				System.Buffer.BlockCopy(byte_0, 0, array, 22, 8);
				System.Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, array, 30, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_113), 0, array, 38, 4);
				System.Buffer.BlockCopy(bytes, 0, array, 48, 1);
				System.Buffer.BlockCopy(bytes2, 0, array, 49, 1);
				System.Buffer.BlockCopy(bytes3, 0, array, 46, 1);
				System.Buffer.BlockCopy(bytes4, 0, array, 47, 1);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void 增加物品3(byte[] byte_0, byte[] byte_1, int int_109, byte[] byte_2, byte[] byte_3)
		{
			int num;
			num = 15;
			try
			{
				byte[] array;
				array = null;
				byte[] array2;
				array2 = null;
				ItmeClass value;
				value = null;
				物品类 物品类;
				物品类 = null;
				if (!World.Itme.TryGetValue(BitConverter.ToInt32(byte_1, 0), out value))
				{
					return;
				}
				array2 = Converter.hexStringToByte("AA557200940223006400010000008716E567818320060208AF2F000000000100000000000000010F020F00020000470D0300000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000C3E755AA");
				array = new byte[World.数据库单个物品大小];
				if (value.FLD_SIDE != 0)
				{
					byte[] array3;
					array3 = new byte[4];
					System.Buffer.BlockCopy(byte_3, 0, array3, 0, 4);
					物品类 = 得到人物物品类型(BitConverter.ToInt32(byte_1, 0), BitConverter.ToInt32(array3, 0));
					if (BitConverter.ToInt32(byte_1, 0) != 1008000044 && BitConverter.ToInt32(byte_1, 0) != 1008000045)
					{
						if (物品类 != null)
						{
							int_109 = 物品类.物品位置;
							byte_0 = 物品类.物品全局ID;
							byte_2 = BitConverter.GetBytes(BitConverter.ToInt32(物品类.物品数量, 0) + BitConverter.ToInt32(byte_2, 0));
						}
					}
					else
					{
						byte_0 = BitConverter.GetBytes(RxjhClass.GetDBItmeId());
						byte_2 = BitConverter.GetBytes(BitConverter.ToInt32(byte_2, 0));
					}
				}
				else
				{
					byte_2 = BitConverter.GetBytes(1);
				}
				System.Buffer.BlockCopy(byte_0, 0, array, 0, 8);
				System.Buffer.BlockCopy(byte_1, 0, array, 8, 4);
				System.Buffer.BlockCopy(byte_2, 0, array, 12, 4);
				System.Buffer.BlockCopy(byte_3, 0, array, 16, byte_3.Length);
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array2, 39, 2);
				System.Buffer.BlockCopy(array, 0, array2, 14, 12);
				System.Buffer.BlockCopy(array, 12, array2, 30, 4);
				System.Buffer.BlockCopy(array, 16, array2, 46, byte_3.Length);
				Item_In_Bag[int_109].Byte_Item = array;
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array2, 4, 2);
				if (Client != null)
				{
					Client.Send(array2, array2.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "增加物品出错66  [" + Userid + "][" + UserName + "]  位置[" + int_109 + "]  数量[" + BitConverter.ToInt32(byte_2, 0) + "]" + ex.Message);
			}
		}

		public void Display大字(int int_109, int int_110)
		{
			int num;
			num = 1;
			try
			{
				发包类 发包类;
				发包类 = new 发包类();
				try
				{
					发包类.Write4(int_109);
					发包类.Write4(int_110);
					发包类.Write4(0);
					if (Client != null)
					{
						Client.SendPak(发包类, 35072, UserSessionID);
						发送当前范围广播数据(发包类, 35072, UserSessionID);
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
							if (发包类 != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							((IDisposable)发包类).Dispose();
							num2 = 1;
							continue;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "xsz出错!" + ex.Message);
			}
		}

		public void 物品使用(int int_109, int int_110, int int_111)
		{
			发包类 发包类;
			发包类 = null;
			int num;
			num = 0;
			Buffer.GetBytes(int_110);
			Buffer.GetBytes(int_111);
			byte[] byte_;
			byte_ = ((int_109 != 1) ? 人物灵兽.宠物装备栏[int_110].物品ID : Item_In_Bag[int_110].物品ID);
			num = Buffer.ToInt32(byte_, 0);
			if (int_109 == 1)
			{
				if (Buffer.ToInt32(Item_In_Bag[int_110].物品数量, 0) <= int_111)
				{
					Item_In_Bag[int_110].Byte_Item = new byte[World.数据库单个物品大小];
					Buffer.GetBytes(0);
				}
				else
				{
					byte[] bytes;
					bytes = Buffer.GetBytes(Buffer.ToInt32(Item_In_Bag[int_110].物品数量, 0) - int_111);
					Item_In_Bag[int_110].物品数量 = bytes;
				}
			}
			else if (Buffer.ToInt32(人物灵兽.宠物装备栏[int_110].物品数量, 0) <= int_111)
			{
				人物灵兽.宠物装备栏[int_110].Byte_Item = new byte[World.数据库单个物品大小];
				Buffer.GetBytes(0);
			}
			else
			{
				byte[] bytes2;
				bytes2 = Buffer.GetBytes(Buffer.ToInt32(人物灵兽.宠物装备栏[int_110].物品数量, 0) - int_111);
				人物灵兽.宠物装备栏[int_110].物品数量 = bytes2;
			}
			发包类 = new 发包类();
			发包类.Write1(int_109);
			发包类.Write1(int_110);
			发包类.Write2(0);
			发包类.Write8(Item_In_Bag[int_110].Get物品ID);
			if (int_111 == 0)
			{
				if (int_109 == 1)
				{
					发包类.Write4(Item_In_Bag[int_110].Get物品数量);
				}
				else
				{
					发包类.Write4(人物灵兽.宠物装备栏[int_110].Get物品数量);
				}
			}
			else
			{
				发包类.Write4(int_111);
			}
			if (int_109 == 1)
			{
				发包类.Write4(Item_In_Bag[int_110].Get物品数量);
			}
			else
			{
				发包类.Write4(人物灵兽.宠物装备栏[int_110].Get物品数量);
			}
			if (int_109 == 1 && num == 1700101)
			{
				发包类.Write4(111);
			}
			else
			{
				发包类.Write4(0);
			}
			发包类.Write4(0);
			if (Client != null)
			{
				Client.SendPak(发包类, 15104, UserSessionID);
			}
		}

		public void 物品使用戒指(int int_109, int int_110, int int_111)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA55220000003B001400010A000065CA9A3B010000006100000000000000000000000000000055AAA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 2);
			System.Buffer.BlockCopy(Item_In_Bag[int_109].物品ID, 0, array, 14, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_111), 0, array, 18, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 22, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 物品使用千年雪参(int int_109, int int_110)
		{
			int num;
			num = 9;
			try
			{
				byte[] array;
				array = null;
				int num2;
				num2 = 0;
				if (中毒)
				{
					int_110 *= 2;
				}
				array = Converter.hexStringToByte("AA552B002C013B001C000105000065CA9A3B000000000100000009000000000000000000000000000000000000000055AA");
				byte[] array2;
				array2 = new byte[4];
				System.Buffer.BlockCopy(Item_In_Bag[int_109].Byte_Item, 20, array2, 0, 4);
				num2 = BitConverter.ToInt32(array2, 0) - 2010000000 - int_110;
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 2);
				System.Buffer.BlockCopy(Item_In_Bag[int_109].物品ID, 0, array, 14, 4);
				if (num2 <= 0)
				{
					if (BitConverter.ToInt32(Item_In_Bag[int_109].物品数量, 0) <= 1)
					{
						System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 26, 4);
						System.Buffer.BlockCopy(BitConverter.GetBytes(2010000000), 0, array, 30, 4);
						Item_In_Bag[int_109].Byte_Item = new byte[World.数据库单个物品大小];
					}
					else
					{
						int value;
						value = BitConverter.ToInt32(Item_In_Bag[int_109].物品数量, 0) - 1;
						Item_In_Bag[int_109].物品数量 = BitConverter.GetBytes(value);
						if (Item_In_Bag[int_109].Get物品ID != 1008000044 && Item_In_Bag[int_109].Get物品ID != 1008000045)
						{
							if (Item_In_Bag[int_109].Get物品ID != 1008000003 && Item_In_Bag[int_109].Get物品ID != 1008000006)
							{
								if (Item_In_Bag[int_109].Get物品ID != 1008000007 && Item_In_Bag[int_109].Get物品ID != 1008000008)
								{
									if (Item_In_Bag[int_109].Get物品ID != 1008000068 && Item_In_Bag[int_109].Get物品ID != 1008000069)
									{
										System.Buffer.BlockCopy(BitConverter.GetBytes(2010600000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
									}
									else
									{
										System.Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
									}
								}
								else
								{
									System.Buffer.BlockCopy(BitConverter.GetBytes(2010400000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
								}
							}
							else
							{
								System.Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
							}
						}
						else
						{
							System.Buffer.BlockCopy(BitConverter.GetBytes(2019999999), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
						}
						System.Buffer.BlockCopy(Item_In_Bag[int_109].物品数量, 0, array, 26, 4);
						if (Item_In_Bag[int_109].Get物品ID != 1008000044 && Item_In_Bag[int_109].Get物品ID != 1008000045)
						{
							if (Item_In_Bag[int_109].Get物品ID != 1008000003 && Item_In_Bag[int_109].Get物品ID != 1008000006)
							{
								if (Item_In_Bag[int_109].Get物品ID != 1008000007 && Item_In_Bag[int_109].Get物品ID != 1008000008)
								{
									if (Item_In_Bag[int_109].Get物品ID != 1008000068 && Item_In_Bag[int_109].Get物品ID != 1008000069)
									{
										System.Buffer.BlockCopy(BitConverter.GetBytes(2010600000), 0, array, 30, 4);
									}
									else
									{
										System.Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, array, 30, 4);
									}
								}
								else
								{
									System.Buffer.BlockCopy(BitConverter.GetBytes(2010400000), 0, array, 30, 4);
								}
							}
							else
							{
								System.Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, array, 30, 4);
							}
						}
						else
						{
							System.Buffer.BlockCopy(BitConverter.GetBytes(2019999999), 0, array, 30, 4);
						}
					}
				}
				else
				{
					System.Buffer.BlockCopy(BitConverter.GetBytes(num2 + 2010000000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
					System.Buffer.BlockCopy(Item_In_Bag[int_109].物品数量, 0, array, 26, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(num2 + 2010000000), 0, array, 30, 4);
				}
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void 物品使用无双九转丹(int int_109, int int_110)
		{
			int num;
			num = 8;
			try
			{
				int num2;
				num2 = 0;
				num2 = 9;
				byte[] array;
				array = null;
				byte[] array2;
				array2 = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 9;
				bool flag;
				flag = true;
				while (true)
				{
					IL_038d:
					if (中毒)
					{
						num2 = 14;
						num4 = 14;
						goto IL_0035;
					}
					goto IL_0384;
					IL_0035:
					int_110 *= 2;
					num2 = 13;
					num4 = 13;
					goto IL_0384;
					IL_0384:
					while (true)
					{
						//IL_0384:
						array = Converter.hexStringToByte("AA552200FF033B001C00010000004DDC143C000000000100000001000000923192410000000055AA");
						array2 = new byte[4];
						System.Buffer.BlockCopy(Item_In_Bag[int_109].Byte_Item, 20, array2, 0, 4);
						num2 = 15;
						num4 = 15;
						while (true)
						{
							double num5;
							switch ((Item_In_Bag[int_109].Get物品ID == 1008000077) ? 12 : 7)
							{
							case 17:
								return;
							case 14:
								break;
							case 7:
								num5 = ((double)((BitConverter.ToInt32(array2, 0) - 1100000000) / 100 * 人物最大_HP) - (double)int_110) / (double)(1000 * 人物最大_HP);
								goto IL_0335;
							case 12:
								num2 = 6;
								num4 = 6;
								goto case 6;
							case 6:
								num5 = ((double)((BitConverter.ToInt32(array2, 0) - 1100000000) / 100 * 人物最大_HP) - (double)int_110) / (double)(1000 * 人物最大_HP);
								goto IL_0335;
							case 2:
								if (num3 <= 0)
								{
									num2 = 4;
									num4 = 4;
									goto case 4;
								}
								System.Buffer.BlockCopy(BitConverter.GetBytes(num3 + 1100000000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
								System.Buffer.BlockCopy(Item_In_Bag[int_109].物品数量, 0, array, 26, 4);
								System.Buffer.BlockCopy(BitConverter.GetBytes(num3 + 1100000000), 0, array, 30, 4);
								num2 = 0;
								num4 = 0;
								goto case 0;
							case 4:
								num2 = 10;
								num4 = 10;
								goto case 10;
							case 10:
							{
								if (BitConverter.ToInt32(Item_In_Bag[int_109].物品数量, 0) <= 1)
								{
									num2 = 1;
									num4 = 1;
									goto case 1;
								}
								int value;
								value = BitConverter.ToInt32(Item_In_Bag[int_109].物品数量, 0) - 1;
								Item_In_Bag[int_109].物品数量 = BitConverter.GetBytes(value);
								System.Buffer.BlockCopy(BitConverter.GetBytes(1100100000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
								System.Buffer.BlockCopy(Item_In_Bag[int_109].物品数量, 0, array, 26, 4);
								System.Buffer.BlockCopy(BitConverter.GetBytes(1100100000), 0, array, 30, 4);
								num2 = 5;
								num4 = 5;
								goto case 0;
							}
							case 1:
								System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 26, 4);
								System.Buffer.BlockCopy(BitConverter.GetBytes(1100000000), 0, array, 30, 4);
								Item_In_Bag[int_109].Byte_Item = new byte[World.数据库单个物品大小];
								num2 = 3;
								num4 = 3;
								goto case 0;
							case 0:
							case 3:
							case 5:
								System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
								num2 = 11;
								num4 = 11;
								goto case 11;
							case 11:
								if (Client != null)
								{
									num2 = 16;
									num4 = 16;
									goto case 16;
								}
								goto case 8;
							case 16:
								Client.Send(array, array.Length);
								num2 = 8;
								num4 = 8;
								goto case 8;
							case 8:
								num2 = 17;
								num4 = 17;
								return;
							case 15:
								continue;
							case 13:
								goto IL_0384;
							default:
								goto IL_038d;
								IL_0335:
								num3 = (int)(num5 * 100000.0);
								System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 2);
								System.Buffer.BlockCopy(Item_In_Bag[int_109].物品ID, 0, array, 14, 4);
								num2 = 2;
								num4 = 2;
								goto case 2;
							}
							break;
						}
						break;
					}
					goto IL_0035;
				}
			}
			catch
			{
			}
		}

		public void 物品使用无双千年雪参(int int_109, int int_110)
		{
			int num;
			num = 14;
			try
			{
				int num2;
				num2 = 0;
				num2 = 11;
				byte[] array;
				array = null;
				byte[] array2;
				array2 = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 11;
				bool flag;
				flag = true;
				while (true)
				{
					IL_038e:
					if (中毒)
					{
						num2 = 1;
						num4 = 1;
						goto IL_0034;
					}
					goto IL_0385;
					IL_0034:
					int_110 *= 2;
					num2 = 5;
					num4 = 5;
					goto IL_0385;
					IL_0385:
					while (true)
					{
						//IL_0385:
						array2 = Converter.hexStringToByte("AA552200FF033B001C00010000004DDC143C000000000100000001000000923192410000000055AA");
						array = new byte[4];
						System.Buffer.BlockCopy(Item_In_Bag[int_109].Byte_Item, 20, array, 0, 4);
						num2 = 6;
						num4 = 6;
						while (true)
						{
							double num5;
							switch ((Item_In_Bag[int_109].Get物品ID == 1008000078) ? 4 : 16)
							{
							case 7:
								return;
							case 1:
								break;
							case 4:
								num2 = 17;
								num4 = 17;
								goto case 17;
							case 16:
								num5 = ((double)((BitConverter.ToInt32(array, 0) - 1110000000) / 100 * 人物最大_MP) - (double)int_110) / (double)(1000 * 人物最大_MP);
								goto IL_0334;
							case 17:
								num5 = ((double)((BitConverter.ToInt32(array, 0) - 1110000000) / 100 * 人物最大_MP) - (double)int_110) / (double)(1000 * 人物最大_MP);
								goto IL_0334;
							case 14:
								if (num3 <= 0)
								{
									num2 = 8;
									num4 = 8;
									goto case 8;
								}
								System.Buffer.BlockCopy(BitConverter.GetBytes(num3 + 1110000000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
								System.Buffer.BlockCopy(Item_In_Bag[int_109].物品数量, 0, array2, 26, 4);
								System.Buffer.BlockCopy(BitConverter.GetBytes(num3 + 1110000000), 0, array2, 30, 4);
								num2 = 13;
								num4 = 13;
								goto case 0;
							case 8:
								num2 = 15;
								num4 = 15;
								goto case 15;
							case 15:
							{
								if (BitConverter.ToInt32(Item_In_Bag[int_109].物品数量, 0) <= 1)
								{
									num2 = 10;
									num4 = 10;
									goto case 10;
								}
								int value;
								value = BitConverter.ToInt32(Item_In_Bag[int_109].物品数量, 0) - 1;
								Item_In_Bag[int_109].物品数量 = BitConverter.GetBytes(value);
								System.Buffer.BlockCopy(BitConverter.GetBytes(1110100000), 0, Item_In_Bag[int_109].Byte_Item, 20, 4);
								System.Buffer.BlockCopy(Item_In_Bag[int_109].物品数量, 0, array2, 26, 4);
								System.Buffer.BlockCopy(BitConverter.GetBytes(1110100000), 0, array2, 30, 4);
								num2 = 0;
								num4 = 0;
								goto case 0;
							}
							case 10:
								System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 26, 4);
								System.Buffer.BlockCopy(BitConverter.GetBytes(1110000000), 0, array2, 30, 4);
								Item_In_Bag[int_109].Byte_Item = new byte[World.数据库单个物品大小];
								num2 = 2;
								num4 = 2;
								goto case 0;
							case 0:
							case 2:
							case 13:
								System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array2, 4, 2);
								num2 = 3;
								num4 = 3;
								goto case 3;
							case 3:
								if (Client != null)
								{
									num2 = 12;
									num4 = 12;
									goto case 12;
								}
								goto case 9;
							case 12:
								Client.Send(array2, array2.Length);
								num2 = 9;
								num4 = 9;
								goto case 9;
							case 9:
								num2 = 7;
								num4 = 7;
								return;
							case 6:
								continue;
							case 5:
								goto IL_0385;
							default:
								goto IL_038e;
								IL_0334:
								num3 = (int)(num5 * 100000.0);
								System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array2, 11, 2);
								System.Buffer.BlockCopy(Item_In_Bag[int_109].物品ID, 0, array2, 14, 4);
								num2 = 14;
								num4 = 14;
								goto case 14;
							}
							break;
						}
						break;
					}
					goto IL_0034;
				}
			}
			catch
			{
			}
		}

		public void 发送门徽2(byte[] byte_0, int int_109)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA5518030A00EB000A036A42020001000100FF00FFFF00FF0000FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFF00FF0000FF0000FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFF00FF0000FFFF00FF0000FFFF00FF0000FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FF00FFFFFF80FF00FFFF00FF0000FFFF00FF0000FFFF00FF0000FFFF00FFFF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFFFF80FFFF80FF00FFFF00FF0000FFFF00FF0000FF0000FF0000FFFF00FFFF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFFFF80FFFF80FF00FFFF00FF0000FFFF00FFFF00FF0000FF0000FF0000FFFFFF80FFFF80FFFF80FFFF80FFFF80FFFF80FFFF80FF00FFFF00FFFF00FF0000FFFF00FFFF00FF0000FFFF00FF0000FFFFFF80FFFF80FF0000FFFF80FFFF80FFFF80FFFF80FF0000FF00FFFF0000FF0000FF0000FF0000FF0000FF0000FFFF80FFFF80FF0000FF0000FFFF80FFFF80FFFF80FF00FFFF00FFFF00FFFF00FFFF0000FF0000FF0000FF0000FFFF80FF0000FFFF80FF0000FF0000FFFF80FFFF80FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF0000FFFF80FF0000FF0000FFFF80FF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF00FFFF00FF0000FFFF00FFFFFF80FF00FFFF00FF0000FFFFFF80FF00FFFFFF80FFFF80FF0000FF0000FF00FFFF00FFFF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF00FFFF00FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFF0000FF0000FF0000FF0000FF0000FF00FFFF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF00FFFF00FFFF00FFFF00FFFF00FFFF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF00000000000000000000BC6F55AA");
			System.Buffer.BlockCopy(byte_0, 0, array, 18, byte_0.Length);
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(World.服务器组ID), 0, array, 16, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 更新攻击速度()
		{
			byte[] array;
			array = Converter.hexStringToByte("AA551A00B20206200C00060000008801580064000000000000000000000055AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(FLD_攻击速度), 0, array, 18, 4);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
			发送当前范围广播数据(array, array.Length);
		}

		public void 发送激活技能数据(int int_109, int int_110)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA552E00A2013D00200026B706000100000000000000000000000000000000000000E803000001000000000000000000000055AA");
			System.Buffer.BlockCopy(Buffer.GetBytes(int_109), 0, array, 10, 4);
			System.Buffer.BlockCopy(Buffer.GetBytes(int_110), 0, array, 14, 1);
			System.Buffer.BlockCopy(Buffer.GetBytes(UserSessionID), 0, array, 4, 2);
			if (当前激活技能ID == 0)
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(0), 0, array, 38, 2);
			}
			else
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(1), 0, array, 38, 2);
			}
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 解除召唤(Players players_0, Players players_1)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA551600549C6300080001000000549C0001000000000000A37B55AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(players_1.人物灵兽.全服ID), 0, array, 14, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(players_0.UserSessionID), 0, array, 4, 2);
			if (players_0.Client != null)
			{
				players_0.Client.Send多包(array, array.Length);
			}
			发送当前范围广播数据(array, array.Length);
		}

		public void 解除召唤2(Players players_0, Players players_1)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA551600549C6300080001000000549C0001000000000000A37B55AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(players_1.人物灵兽.全服ID), 0, array, 14, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(players_0.UserSessionID), 0, array, 4, 2);
			if (players_0.Client != null)
			{
				players_0.Client.Send多包(array, array.Length);
			}
		}

		public void 离开当前地图(Players players_0, Players players_1)
		{
			int num;
			num = 11;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA5513000300630008000100000003000000000000000000000055AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(players_1.UserSessionID), 0, array, 14, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(players_0.UserSessionID), 0, array, 4, 2);
				if (players_0.Client != null)
				{
					players_0.Client.Send多包(array, array.Length);
				}
				if (players_1.人物灵兽 != null)
				{
					解除召唤2(players_0, players_1);
				}
			}
			catch
			{
			}
		}

		public void 发送组队消息广播数据(byte[] byte_0, int int_109, ThreadSafeDictionary<int, Players> threadSafeDictionary_0)
		{
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = threadSafeDictionary_0.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						players = enumerator.Current;
						if (players.Client != null)
						{
							players.Client.Send(byte_0, int_109);
						}
					}
				}
				finally
				{
					int num;
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						default:
							if (enumerator != null)
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							enumerator.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		public void 发送传音消息数据(byte[] byte_0, int int_109, string string_11, string string_12, int int_110)
		{
			int num;
			num = 18;
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				try
				{
					int num2;
					num2 = 1;
					Players players;
					players = null;
					int num3;
					num3 = 1;
					while (true)
					{
						bool flag4;
						flag4 = true;
						while (true)
						{
							IL_002c:
							num2 = 10;
							num3 = 10;
							bool flag2;
							flag2 = true;
							bool flag5;
							flag5 = true;
							while (true)
							{
								IL_003d:
								if (enumerator.MoveNext())
								{
									players = enumerator.Current;
									num2 = 5;
									num3 = 5;
									while (Buffer.IsEquals(players.UserName, string_11))
									{
										num2 = 6;
										num3 = 6;
										bool flag3;
										flag3 = true;
										bool flag6;
										flag6 = true;
										while (true)
										{
											IL_006e:
											num2 = 12;
											num3 = 12;
											while (true)
											{
												switch ((players.Config.传音 == 0) ? 8 : 11)
												{
												case 3:
													return;
												case 10:
													goto IL_003d;
												case 6:
													goto IL_006e;
												case 8:
													GameMessage("Cài đặt của bên kia không cho phép truyền giọng nói。");
													num2 = 4;
													num3 = 4;
													goto IL_0176;
												case 11:
													if (Client != null)
													{
														num2 = 7;
														num3 = 7;
														goto case 7;
													}
													goto case 9;
												case 7:
													Client.Send(byte_0, int_109);
													num2 = 9;
													num3 = 9;
													goto case 9;
												case 9:
													发送传音消息(players, string_12, int_110);
													num2 = 0;
													num3 = 0;
													goto IL_0176;
												case 12:
													continue;
												case 5:
													goto IL_0158;
												case 0:
												case 2:
												case 4:
													goto IL_0176;
												}
												break;
											}
											break;
										}
										goto IL_002c;
										IL_0158:;
									}
									break;
								}
								num2 = 2;
								num3 = 2;
								goto IL_0176;
								IL_0176:
								num2 = 3;
								num3 = 3;
								return;
							}
							break;
						}
					}
				}
				finally
				{
					int num4;
					num4 = 2;
					while (true)
					{
						switch (num4)
						{
						case 0:
							break;
						default:
							if (enumerator != null)
							{
								num4 = 1;
								continue;
							}
							break;
						case 1:
							enumerator.Dispose();
							num4 = 0;
							continue;
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		public void 发送传音消息(Players players_0, string string_11, int int_109)
		{
			int num;
			num = 7;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				array[10] = (byte)int_109;
				byte[] bytes;
				bytes = Encoding.Default.GetBytes(UserName);
				byte[] bytes2;
				bytes2 = Encoding.Default.GetBytes(string_11);
				System.Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				System.Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (players_0.Client != null)
				{
					players_0.Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void 发送传音消息(string string_11, int int_109, Players players_0, string string_12, int int_110)
		{
			int num;
			num = 9;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				array[10] = (byte)int_110;
				byte[] bytes;
				bytes = Encoding.Default.GetBytes(string_11);
				byte[] bytes2;
				bytes2 = Encoding.Default.GetBytes(string_12);
				System.Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				System.Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				System.Buffer.BlockCopy(Buffer.GetBytes(int_109), 0, array, 4, 2);
				if (players_0.Client != null)
				{
					players_0.Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void Packet_Start_Time_War_Class_All()
		{
			byte[] array;
			//v17 coppy qua
			array = Converter.hexStringToByte("AA552F00010F2713222000010001000B00000001000000020000000500000005000000340E000000000000000000000000BD8455AA");
			//v19 cu
			//array = Converter.hexStringToByte("AA552E000F2713222000010001000B00000001000000020000000500000005000000340E000000000000000000000000BD8455AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 23, 1); //22 v19 23/ v17
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void Packet_Start_Time_War_Class_All2()
		{
			byte[] array;
			array = Converter.hexStringToByte("AA552E000F2713222000010001000B00000001000000030000000500000005000000620F000000000000000000000000BD8455AA");
			System.Buffer.BlockCopy(Buffer.GetBytes(World.势力战正人数), 0, array, 34, 4);
			System.Buffer.BlockCopy(Buffer.GetBytes(World.势力战邪人数), 0, array, 38, 4);
			System.Buffer.BlockCopy(Buffer.GetBytes(3), 0, array, 22, 1);
			System.Buffer.BlockCopy(Buffer.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 势力战复活选择()
		{
			byte[] array;
			array = Converter.hexStringToByte("AA552E000F2713222000010001000A000000010000000400000005000000050000000000000000000000000000000000153555AA");
			System.Buffer.BlockCopy(Buffer.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 势力战英雄复活提示(int int_109)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA552E000F2713222000080001000100000001000000360E0000000000000000000000000000000000000000000000007D5C55AA");
			System.Buffer.BlockCopy(Buffer.GetBytes(UserSessionID), 0, array, 4, 2);
			System.Buffer.BlockCopy(Buffer.GetBytes(int_109), 0, array, 22, 1);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 发送势力战系统封包(int int_109, int int_110, int int_111)
		{
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				while (true)
				{
					发包类.Write4(int_110);
					发包类.Write2(1);
					int num;
					num = 7;
					int num2;
					num2 = 7;
					while (true)
					{
						switch ((int_109 == 14) ? 25 : 20)
						{
						case 21:
							return;
						case 20:
							if (int_109 == 3)
							{
								num = 31;
								num2 = 31;
								goto case 31;
							}
							goto IL_03b4;
						case 25:
							发包类.Write2(70);
							num = 19;
							num2 = 19;
							goto case 0;
						case 31:
							num = 28;
							num2 = 28;
							goto case 28;
						case 28:
							if (int_111 == 11)
							{
								num = 6;
								num2 = 6;
								goto case 6;
							}
							goto IL_03b4;
						case 6:
							发包类.Write2(int_111);
							num = 33;
							num2 = 33;
							goto case 0;
						case 0:
						case 19:
						case 33:
							发包类.Write4(0);
							num = 34;
							num2 = 34;
							goto case 34;
						case 34:
							if (int_109 == 1)
							{
								num = 8;
								num2 = 8;
								goto case 8;
							}
							goto IL_03c7;
						case 8:
							num = 4;
							num2 = 4;
							goto case 4;
						case 4:
							if (int_111 == 2)
							{
								num = 29;
								num2 = 29;
								goto case 29;
							}
							goto IL_03c7;
						case 29:
							发包类.Write4(2);
							num = 9;
							num2 = 9;
							goto case 9;
						case 13:
							if (int_109 == 1)
							{
								num = 24;
								num2 = 24;
								goto case 24;
							}
							goto IL_03d3;
						case 24:
							num = 14;
							num2 = 14;
							goto case 14;
						case 14:
							if (int_111 != 2)
							{
								num = 5;
								num2 = 5;
								goto case 5;
							}
							goto IL_03d3;
						case 5:
							发包类.Write4(1);
							num = 10;
							num2 = 10;
							goto case 9;
						case 9:
						case 10:
						case 22:
							num = 32;
							num2 = 32;
							goto case 32;
						case 32:
							if (int_109 == 3)
							{
								num = 35;
								num2 = 35;
								goto case 35;
							}
							goto IL_0413;
						case 35:
							num = 37;
							num2 = 37;
							goto case 37;
						case 37:
							if (int_111 != 11)
							{
								goto IL_0413;
							}
							num = 39;
							num2 = 39;
							goto case 39;
						case 11:
							if (int_109 == 1)
							{
								num = 23;
								num2 = 23;
								goto case 23;
							}
							goto IL_03a8;
						case 23:
							num = 2;
							num2 = 2;
							goto case 2;
						case 2:
							if (int_111 == 2)
							{
								num = 27;
								num2 = 27;
								goto case 27;
							}
							goto IL_03a8;
						case 27:
							发包类.Write4(8);
							发包类.Write4(8);
							发包类.Write4(3636);
							发包类.Write4(0);
							num = 16;
							num2 = 16;
							goto case 16;
						case 15:
							if (int_109 == 1)
							{
								num = 30;
								num2 = 30;
								goto case 30;
							}
							goto IL_03e7;
						case 30:
							num = 1;
							num2 = 1;
							goto case 1;
						case 1:
							if (int_111 != 2)
							{
								num = 3;
								num2 = 3;
								goto case 3;
							}
							goto IL_03e7;
						case 3:
							发包类.Write4(8);
							发包类.Write4(8);
							发包类.Write4(3635);
							发包类.Write4(0);
							num = 18;
							num2 = 18;
							goto case 16;
						case 39:
							发包类.Write4(World.势力战正分数);
							发包类.Write4(World.势力战邪分数);
							发包类.Write4(World.势力战正人数);
							发包类.Write4(World.势力战邪人数);
							num = 17;
							num2 = 17;
							goto case 16;
						case 16:
						case 17:
						case 18:
						case 38:
							发包类.Write4(0);
							发包类.Write2(0);
							num = 26;
							num2 = 26;
							goto case 26;
						case 26:
							if (Client != null)
							{
								num = 36;
								num2 = 36;
								goto case 36;
							}
							goto case 12;
						case 36:
							Client.SendPak(发包类, 4898, UserSessionID);
							num = 12;
							num2 = 12;
							goto case 12;
						case 12:
						{
							byte[] byte_;
							byte_ = 发包类.ToArray2(4898, UserSessionID);
							string value;
							value = Converter.ToString(byte_);
							Console.WriteLine(value);
							num = 21;
							num2 = 21;
							return;
						}
						case 7:
							continue;
							IL_03a8:
							num = 15;
							num2 = 15;
							goto case 15;
							IL_03b4:
							发包类.Write2(70);
							num = 0;
							num2 = 0;
							goto case 0;
							IL_03c7:
							num = 13;
							num2 = 13;
							goto case 13;
							IL_03d3:
							发包类.Write4(int_109);
							num = 22;
							num2 = 22;
							goto case 9;
							IL_03e7:
							发包类.Write4(int_111);
							发包类.Write4(0);
							发包类.Write4(0);
							发包类.Write4(0);
							num = 38;
							num2 = 38;
							goto case 16;
							IL_0413:
							num = 11;
							num2 = 11;
							goto case 11;
						}
						break;
					}
				}
			}
			finally
			{
				int num3;
				num3 = 0;
				while (true)
				{
					switch (num3)
					{
					case 1:
						break;
					default:
						if (发包类 != null)
						{
							num3 = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)发包类).Dispose();
						num3 = 1;
						continue;
					}
					break;
				}
			}
		}

		public void 发送势力战开始倒计时(int int_109)
		{
			int num;
			num = 4;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA552E000F2713222000090001000B000000010000000C0000002101000000000000000000000000000000000000000002EE55AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 26, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void GUI_DI_THE_LUC_CHIEN_NHANH_CHONG_BAT_DAU_TIN_TUC(int kssjint)
		{
			try
			{
				string str = "AA552F00012C0113222000010001000B000000010000000300000005000000050000000000000000000000000000000000BD8455AA";
				byte[] dst = Converter.hexStringToByte(str);
				Buffer.BlockCopy(BitConverter.GetBytes(kssjint), 0, dst, 13, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(this.UserSessionID), 0, dst, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(World.势力战时间), 0, dst, 10, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正分数), 0, dst, 15, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪分数), 0, dst, 19, 4);
				if (this.Client != null)
				{
					this.Client.Send(dst, dst.Length);
				}
			}
			catch
			{
			}
		}

		public void 发送势力战快开始消息(int int_109)
		{
			int num;
			num = 10;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA551B00A205BA000D00020000100E0000000000000000000000000000AC4155AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 13, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战进程), 0, array, 10, 1);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正分数), 0, array, 15, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪分数), 0, array, 19, 4);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void 发送势力战消息2()
		{
			int num;
			num = 3;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA551B00A205BA000D000303271806FFFF0000FFFF000000000000000059DF55AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 10, 1);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战时间), 0, array, 13, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正分数), 0, array, 15, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪分数), 0, array, 19, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void 发送势力战消息()
		{
			int num;
			num = 3;
			try
			{
				BANG_XIEP_HANG_TLC();
				byte[] array;
				array = Converter.hexStringToByte("AA551B00A205BA000D000303271806FFFF0000FFFF000000000000000059DF55AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战进程), 0, array, 10, 1);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战时间), 0, array, 13, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战正分数), 0, array, 15, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(World.势力战邪分数), 0, array, 19, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void BANG_XIEP_HANG_TLC()
		{
			int num;
			num = 11;
			try
			{
				EventTopClass eventTopClass;
				eventTopClass = null;
				发包类 发包类;
				发包类 = new 发包类();
				发包类.Write2(World.EventTop.Count);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write2(0);
				Dictionary<string, EventTopClass>.ValueCollection.Enumerator enumerator;
				enumerator = World.EventTop.Values.GetEnumerator();
				int num2;
				num2 = 4;
				try
				{
					num2 = 10;
					int num3;
					num3 = 10;
					bool flag;
					flag = true;
					bool flag3;
					flag3 = true;
					while (true)
					{
						IL_005b:
						num2 = 4;
						num3 = 4;
						bool flag2;
						flag2 = true;
						bool flag4;
						flag4 = true;
						while (true)
						{
							IL_006b:
							if (enumerator.MoveNext())
							{
								eventTopClass = enumerator.Current;
								while (true)
								{
									switch ((eventTopClass.势力 == "仙族") ? 9 : 8)
									{
										case 5:
											break;
										default:
											goto IL_005b;
										case 4:
											goto IL_006b;
										case 8:
											if (eventTopClass.势力 == "魔族")
											{
												goto case 3;
											}
											goto case 0;
										case 3:
											发包类.Write1(2); 
											goto case 0;
										case 9:
											发包类.Write1(1);
											goto case 0;
										case 0:
										case 1:
											发包类.WriteString(eventTopClass.人物名, 15);
											发包类.Write1(eventTopClass.等级); // lelvel
											发包类.Write1(eventTopClass.等级); // lelvel
											发包类.Write2(eventTopClass.杀人数); // điểm thắng
											发包类.Write2(eventTopClass.死亡数); // điểm thua
											发包类.Write2(1); // điểm NPC
											发包类.Write2((int)((double)(eventTopClass.杀人数 - eventTopClass.死亡数) * 1.5));// tich điểm

										发包类.Write4(0);
											发包类.Write2(0);
											发包类.Write1(0);
											发包类.Write1(0);
											发包类.Write1(0);
											发包类.Write1(0);// fix
											num2 = 2;
											num3 = 2;
											goto IL_005b;
										case 7:
											continue;
										case 6:
											goto IL_01dd;
									}
									break;
								}
								break;
							}
							num2 = 6;
							num3 = 6;
							goto IL_01dd;
							IL_01dd:
							num2 = 5;
							num3 = 5;
							break;
						}
						break;
					}
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				num2 = 3;
				if (Client != null)
				{
					num2 = 2;
					Client.SendPak(发包类, 5410, UserSessionID);
					num2 = 0;
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public void 发送势力战消息1()
		{
			int num;
			num = 16;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA551D005400B7000F000212270300000064000000640002000000000000008E1B55AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void 发送势力战结束消息(int int_109)
		{
			int num;
			num = 3;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA551A00B902BA000C00041127031200000018000000000000000000822255AA");
				switch (int_109)
				{
				case 1:
					if (Player_Zx != 1 && !Buffer.IsEquals(PHE_CHIEN_TRANH_QUYEN_LUC, "仙族"))
					{
						System.Buffer.BlockCopy(Buffer.GetBytes(2), 0, array, 13, 1);
					}
					else
					{
						System.Buffer.BlockCopy(Buffer.GetBytes(1), 0, array, 13, 1);
					}
					break;
				case 2:
					if (Player_Zx != 1 && !Buffer.IsEquals(PHE_CHIEN_TRANH_QUYEN_LUC, "仙族"))
					{
						System.Buffer.BlockCopy(Buffer.GetBytes(1), 0, array, 13, 1);
					}
					else
					{
						System.Buffer.BlockCopy(Buffer.GetBytes(2), 0, array, 13, 1);
					}
					break;
				case 3:
					System.Buffer.BlockCopy(Buffer.GetBytes(3), 0, array, 13, 1);
					break;
				}
				System.Buffer.BlockCopy(Buffer.GetBytes(UserSessionID), 0, array, 4, 2);
				System.Buffer.BlockCopy(Buffer.GetBytes(World.势力战进程), 0, array, 10, 1);
				System.Buffer.BlockCopy(Buffer.GetBytes(World.势力战正分数), 0, array, 14, 4);
				System.Buffer.BlockCopy(Buffer.GetBytes(World.势力战邪分数), 0, array, 18, 4);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void 发送势力战关闭消息()
		{
			int num;
			num = 3;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA551B00A205BA000D0006132700000000000000000000000000000000AC4155AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
			}
			catch
			{
			}
		}

		public void 发送安全码消息(int int_109)
		{
			int num;
			num = 2;
			try
			{
				byte[] array;
				array = Converter.hexStringToByte("AA552B002C0138151C000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send(array, array.Length);
				}
				安全码操作ID = int_109;
			}
			catch
			{
			}
		}

		public void 发送帮派消息(string string_11, byte[] byte_0, int int_109)
		{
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
						if (Buffer.IsEquals(players.TEN_BANG_DANG, string_11) && players.Client != null)
						{
							players.Client.Send(byte_0, int_109);
						}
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
							enumerator.Dispose();
							num = 2;
							continue;
						default:
							if (enumerator != null)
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
			catch
			{
			}
		}

		public Players 得到人物数据(int int_109)
		{
			Players value;
			if (World.allConnectedChars.TryGetValue(int_109, out value))
			{
				return value;
			}
			return null;
		}

		public Players 得到人物数据(string string_11)
		{
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					Players players2;
					players2 = null;
					while (enumerator.MoveNext())
					{
						players = enumerator.Current;
						if (Buffer.IsEquals(players.UserName, string_11))
						{
							return players;
						}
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
							enumerator.Dispose();
							num = 2;
							continue;
						default:
							if (enumerator != null)
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				return null;
			}
			catch
			{
				return null;
			}
		}

		public 物品类 得到包裹物品(int int_109)
		{
			for (int i = 0; i < 66; i++)
			{
				if (Buffer.ToInt32(Item_In_Bag[i].物品ID, 0) == int_109)
				{
					return Item_In_Bag[i];
				}
			}
			return null;
		}

		public 任务物品类 得到任务包裹栏物品(int int_109)
		{
			for (int i = 0; i < 36; i++)
			{
				if (任务物品[i].物品ID == int_109)
				{
					return 任务物品[i];
				}
			}
			return null;
		}

		public int 得到包裹空位(Players players_0)
		{
			for (int i = 0; i < 66; i++)
			{
				if (Buffer.ToInt32(players_0.Item_In_Bag[i].物品ID, 0) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		public int 得到包裹空位位置()
		{
			for (int i = 0; i < 66; i++)
			{
				if (Buffer.ToInt32(Item_In_Bag[i].物品ID, 0) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		public List<int> 得到包裹空位位置组(int int_109)
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_00e4:
				int num;
				num = 0;
				List<int> list;
				list = new List<int>();
				int num2;
				num2 = 0;
				int num3;
				num3 = 2;
				int num4;
				num4 = 2;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num3 = 5;
					num4 = 5;
					while (true)
					{
						switch ((num2 >= 66) ? 1 : 3)
						{
						case 2:
						case 7:
							break;
						case 3:
							if (Buffer.ToInt32(Item_In_Bag[num2].物品ID, 0) == 0)
							{
								num3 = 0;
								num4 = 0;
								goto case 0;
							}
							goto case 4;
						case 0:
							num++;
							list.Add(num2);
							num3 = 6;
							num4 = 6;
							goto case 6;
						case 6:
							if (num < int_109)
							{
								num3 = 4;
								num4 = 4;
								goto case 4;
							}
							goto case 1;
						case 4:
							num2++;
							num3 = 7;
							num4 = 7;
							break;
						case 1:
							return list;
						case 5:
							continue;
						default:
							goto IL_00e4;
						}
						break;
					}
				}
			}
		}

		public int 得到包裹空位数()
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_00b2:
				int num;
				num = 0;
				int num2;
				num2 = 0;
				int num3;
				num3 = 1;
				int num4;
				num4 = 1;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num3 = 2;
					num4 = 2;
					while (true)
					{
						switch ((num2 >= 66) ? 4 : 3)
						{
						case 1:
						case 6:
							break;
						case 3:
							if (Buffer.ToInt32(Item_In_Bag[num2].物品ID, 0) == 0)
							{
								num3 = 0;
								num4 = 0;
								goto case 0;
							}
							goto case 5;
						case 0:
							num++;
							num3 = 5;
							num4 = 5;
							goto case 5;
						case 5:
							num2++;
							num3 = 6;
							num4 = 6;
							break;
						case 4:
							return num;
						case 2:
							continue;
						default:
							goto IL_00b2;
						}
						break;
					}
				}
			}
		}

		public 物品类 得到人物Public_WareHouse类型(int int_109, int int_110)
		{
			物品类 物品类;
			物品类 = null;
			int num;
			num = 0;
			int num2;
			num2 = 0;
			物品类[] array;
			array = null;
			物品类 物品类2;
			物品类2 = null;
			物品类[] array2;
			array2 = null;
			if (int_110 == 3)
			{
				物品类[] array3;
				array3 = WareHouse;
				物品类[] array4;
				array4 = array3;
				array2 = array4;
				for (num = 0; num < array2.Length; num++)
				{
					物品类 = array2[num];
					if (Buffer.ToInt32(物品类.物品ID, 0) == int_109)
					{
						return 物品类;
					}
				}
			}
			else
			{
				物品类[] array5;
				array5 = Public_WareHouse;
				物品类[] array6;
				array6 = array5;
				array = array6;
				for (num2 = 0; num2 < array.Length; num2++)
				{
					物品类2 = array[num2];
					if (Buffer.ToInt32(物品类2.物品ID, 0) == int_109)
					{
						return 物品类2;
					}
				}
			}
			return null;
		}

		public 物品类 得到人物物品物品全局ID(Players players_0, long long_5)
		{
			物品类 物品类;
			物品类 = null;
			物品类[] array;
			array = players_0.Item_In_Bag;
			for (int i = 0; i < array.Length; i++)
			{
				物品类 = array[i];
				if (物品类.Get物品全局ID == long_5)
				{
					return 物品类;
				}
			}
			return null;
		}

		public 物品类 得到人物物品类型(int int_109)
		{
			物品类 物品类;
			物品类 = null;
			物品类[] array;
			array = Item_In_Bag;
			for (int i = 0; i < array.Length; i++)
			{
				物品类 = array[i];
				if (物品类.Get物品ID == int_109)
				{
					return 物品类;
				}
			}
			return null;
		}

		public 物品类 得到人物物品类型(int int_109, int int_110)
		{
			物品类 物品类;
			物品类 = null;
			物品类[] array;
			array = Item_In_Bag;
			for (int i = 0; i < array.Length; i++)
			{
				物品类 = array[i];
				if (物品类.Get物品ID == int_109 && 物品类.FLD_MAGIC0 == int_110)
				{
					return 物品类;
				}
			}
			return null;
		}

		public 物品类 得到人物Public_WareHouse类型(int int_109, int int_110, int int_111)
		{
			物品类[] array;
			array = null;
			int num;
			num = 0;
			物品类 物品类;
			物品类 = null;
			物品类 物品类2;
			物品类2 = null;
			int num2;
			num2 = 0;
			物品类[] array2;
			array2 = null;
			if (int_110 == 3)
			{
				物品类[] array3;
				array3 = WareHouse;
				物品类[] array4;
				array4 = array3;
				array = array4;
				for (num = 0; num < array.Length; num++)
				{
					物品类 = array[num];
					if (Buffer.ToInt32(物品类.物品ID, 0) == int_109 && 物品类.FLD_MAGIC0 == int_111)
					{
						return 物品类;
					}
				}
			}
			else
			{
				物品类[] array5;
				array5 = Public_WareHouse;
				物品类[] array6;
				array6 = array5;
				array2 = array6;
				for (num2 = 0; num2 < array2.Length; num2++)
				{
					物品类2 = array2[num2];
					if (Buffer.ToInt32(物品类2.物品ID, 0) == int_109 && 物品类2.FLD_MAGIC0 == int_111)
					{
						return 物品类2;
					}
				}
			}
			return null;
		}

		public void 加血(int int_109)
		{
			if (中毒)
			{
				int_109 -= (int)((double)int_109 * 0.2);
			}
			if (Player_Job == 3)
			{
				int_109 = (int)((double)int_109 * (1.0 + base.枪_运气疗伤));
			}
			if (Player_Job != 3 && Player_Job_leve >= 6)
			{
				int_109 += (int)base.升天一气功_运气疗伤;
			}
			if (人物_HP + int_109 < 人物最大_HP)
			{
				人物_HP += int_109;
			}
			else
			{
				人物_HP = 人物最大_HP;
			}
		}

		public void 加魔(int int_109)
		{
			if (中毒)
			{
				int_109 -= (int)((double)int_109 * 0.2);
			}
			if (Player_Job == 5)
			{
				int_109 = (int)((double)int_109 * (1.0 + base.医_运气疗心));
			}
			if (Player_Job == 13)
			{
				int_109 = (int)((double)int_109 * (1.0 + base.神女运气行心));
			}
			if (Player_Job != 5 && Player_Job_leve >= 6)
			{
				int_109 = (int)((double)int_109 * (1.0 + base.升天一气功_运气行心));
			}
			if (人物_MP + int_109 < 人物最大_MP)
			{
				人物_MP += int_109;
			}
			else
			{
				人物_MP = 人物最大_MP;
			}
		}

		public void 加血灵兽(int int_109)
		{
			if (人物灵兽.FLD_HP + int_109 < 人物灵兽.灵兽基本最大_HP)
			{
				人物灵兽.FLD_HP += int_109;
			}
			else
			{
				人物灵兽.FLD_HP = 人物灵兽.灵兽基本最大_HP;
			}
		}

		public void 加魔灵兽(int int_109)
		{
			if (人物灵兽.FLD_MP + int_109 < 人物灵兽.灵兽基本最大_MP)
			{
				人物灵兽.FLD_MP += int_109;
			}
			else
			{
				人物灵兽.FLD_MP = 人物灵兽.灵兽基本最大_MP;
			}
		}

		public void 新吃药提示()
		{
			发包类 发包类;
			发包类 = new 发包类();
			发包类.Write4(1025);
			发包类.Write8(1008000093L);
			发包类.Write4(3);
			发包类.Write4(1);
			发包类.Write4(2000000012);
			发包类.Write4(0);
			if (Client != null)
			{
				Client.SendPak(发包类, 15104, UserSessionID);
			}
		}

		public void 得到钱的提示(uint uint_0)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA554200EA010D0034000100000000000000000000000094357700000000A701000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes;
			bytes = BitConverter.GetBytes(uint_0);
			System.Buffer.BlockCopy(bytes, 0, array, 30, bytes.Length);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 升级后的提示(int int_109)
		{
			发包类 发包类;
			发包类 = new 发包类();
			发包类.Write(Player_Level);
			发包类.Write(int_109);
			发包类.Write4(0);
			发包类.Write4(0);
			if (Client != null)
			{
				Client.SendPak(发包类, 30464, UserSessionID);
				发送当前范围广播数据(发包类, 30464, UserSessionID);
			}
		}

		public void 分解物品提示(int int_109)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA5512003B0231170400FEFFFFFF000000000000B0EB55AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 购买物品提示(int int_109)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA551300000093000800050000000E000000000000000000000055AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 14, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 捡物品提示(int int_109, long long_5)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA551A0000000D000C00030000006843030000000000000000000000000055AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 1);
			System.Buffer.BlockCopy(BitConverter.GetBytes(long_5), 0, array, 14, 8);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 商店提示(int int_109)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA5512000000CF000700010D0000000000000000000000000055AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 11, 1);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 组队传送符提示(int int_109, int int_110, int int_111)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA552200D001121614000106000078DC143C010000000100000009943577000000000000A65455AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 11, 1);
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_111), 0, array, 14, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 18, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 倒计时提示(int int_109)
		{
			发包类 发包类;
			发包类 = new 发包类();
			发包类.Write4(int_109);
			发包类.Write4(0);
			发包类.Write4(0);
			if (Client != null)
			{
				Client.SendPak(发包类, 5911, UserSessionID);
			}
		}

		public void 帮派传送符提示(int int_109, int int_110, int int_111)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA552000D001311614000106000078DC143C010000000100000009943577000000000000A65455AA");
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 11, 1);
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_111), 0, array, 14, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 18, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void 滚动公告(int int_109)
		{
			int num;
			num = 13;
			byte[] array;
			array = null;
			if (!Client.挂机)
			{
				array = Converter.hexStringToByte("AA554D000F27B018480001000000941100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 14, 4);
				System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
				if (Client != null)
				{
					Client.Send多包(array, array.Length);
				}
			}
		}

		public void GameMessage(string msg, int msgType, string name)
		{
			msg = msg.Substring(0, Math.Min(msg.Length, 110));
            FontVietName 文本兑换类 = new FontVietName();

            msg = FontVietName.Convert(msg);
            name = FontVietName.Convert(name);
			string hex = "AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA";
			byte[] dst = Converter.hexStringToByte(hex);
            dst[10] = (byte)msgType;
            byte[] bytes = Encoding.GetEncoding("Windows-1252").GetBytes(name);
            byte[] src = Encoding.GetEncoding("Windows-1252").GetBytes(msg);
            System.Buffer.BlockCopy(bytes, 0, dst, 12, bytes.Length);
            System.Buffer.BlockCopy(src, 0, dst, 35, src.Length);
            System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, dst, 4, 2);
            if (this.Client != null)
            {
                this.Client.Send(dst, dst.Length);
            }
        }

		public void GameMessage(string msg)
		{
			byte[] array;
			array = null;
   //         文本兑换类 value;
   //         value = null;
   //         if (World.文本兑换.TryGetValue(msg, out value))
   //         {
   //             msg = value.英文;
   //         }
            msg = msg.Substring(0, Math.Min(msg.Length, 100));
			FontVietName 文本兑换类 = new FontVietName();
			msg = FontVietName.Convert(msg);
			////
			array = Converter.hexStringToByte("AA55A5000000660097000F000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes;
			bytes = Encoding.GetEncoding("Windows-1252").GetBytes(msg);
			System.Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
			System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void THONG_BA0_HE_THONG_Gg(string msg)
		{
			byte[] array;
			array = null;
            文本兑换类 value;
            value = null;
            if (World.文本兑换.TryGetValue(msg, out value))
            {
                msg = value.英文;
            }

			array = Converter.hexStringToByte("AA55A50000006600970008000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes;
			bytes = Encoding.GetEncoding(1252).GetBytes(msg);
			System.Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public void THONG_BA0_CHUYEN_KHAI_HE_THONG(string msg)
		{
			byte[] array;
			array = null;
			文本兑换类 value;
			value = null;
			//if (World.文本兑换.TryGetValue(msg, out value))
			//{
			//	msg = value.英文;
			//}

			msg = msg.Substring(0, Math.Min(msg.Length, 100));
			FontVietName 文本兑换类 = new FontVietName();
			msg = FontVietName.Convert(msg);

			array = Converter.hexStringToByte("AA55A50000006600970008000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] bytes;
			bytes = Encoding.GetEncoding("Windows-1252").GetBytes(msg);
			System.Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}

		public virtual void 发送当前范围广播数据(byte[] data, int length)
		{
		}

		public virtual void 发送当前范围广播数据(发包类 发包类_0, int int_116, int wordid)
		{
		}

		public void 有新传书提示(int int_109, int int_110)
		{
			using (Dictionary<int, 个人传书类>.ValueCollection.Enumerator enumerator = 传书列表.Values.GetEnumerator())
			{
				byte[] array;
				array = null;
				个人传书类 个人传书类;
				个人传书类 = null;
				while (enumerator.MoveNext())
				{
					个人传书类 = enumerator.Current;
					if (个人传书类.是否已读 == 0)
					{
						array = Converter.hexStringToByte("AA550F000000B200010002000000000000F1A755AA");
						System.Buffer.BlockCopy(BitConverter.GetBytes(int_109), 0, array, 10, 1);
						if (int_109 == 3)
						{
							System.Buffer.BlockCopy(BitConverter.GetBytes(int_110), 0, array, 11, 4);
						}
						Client.Send(array, array.Length);
					}
				}
			}
		}

		public void 查看传书()
		{
			int num;
			num = 4;
			try
			{
				byte[] array;
				array = null;
				int num2;
				num2 = 0;
				Dictionary<int, 个人传书类>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, 个人传书类>.ValueCollection.Enumerator);
				if (传书列表 == null)
				{
					return;
				}
				byte[] array2;
				array2 = Converter.hexStringToByte("AA55D1010000B20023020000");
				byte[] array3;
				array3 = Converter.hexStringToByte("00000000000000000055AA");
				array = new byte[array2.Length + array3.Length + 传书列表.Count * 36];
				System.Buffer.BlockCopy(array2, 0, array, 0, array2.Length);
				System.Buffer.BlockCopy(array3, 0, array, array.Length - array3.Length, array3.Length);
				System.Buffer.BlockCopy(BitConverter.GetBytes(传书列表.Count * 36 + 17), 0, array, 2, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(传书列表.Count * 36 + 9), 0, array, 8, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(传书列表.Count), 0, array, 11, 2);
				num2 = 0;
				foreach (个人传书类 value in 传书列表.Values)
				{
					byte[] array4;
					array4 = new byte[32];
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.传书ID), 0, array4, 0, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.是否NPC), 0, array4, 4, 1);
					byte[] bytes;
					bytes = Encoding.Default.GetBytes(value.传书发送人);
					System.Buffer.BlockCopy(bytes, 0, array4, 5, bytes.Length);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Year - 2000), 0, array4, 25, 1);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Month), 0, array4, 26, 1);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Day), 0, array4, 27, 1);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Hour), 0, array4, 28, 1);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Minute), 0, array4, 29, 1);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value.是否已读), 0, array4, 30, 2);
					System.Buffer.BlockCopy(array4, 0, array, num2 * 36 + 13, array4.Length);
					num2++;
				}
				Client.Send(array, array.Length);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "查看传书出错()出错" + UserSessionID + "|  " + ex.Message);
			}
		}

		public void NPC发送传书(string string_11, string string_12, int int_109)
		{
			个人传书类 个人传书类;
			个人传书类 = new 个人传书类();
			个人传书类.传书ID = (int)RxjhClass.GetDBItmeId();
			个人传书类.传书发送人 = string_11;
			个人传书类.传书内容 = string_12;
			个人传书类.传书时间 = DateTime.Now;
			个人传书类.是否NPC = 0;
			个人传书类.是否已读 = 0;
			传书列表.Add(个人传书类.传书ID, 个人传书类);
			查看传书();
			有新传书提示(2, 0);
			if (int_109 == 1)
			{
				RxjhClass.创建传书(string_11, UserName, 0, string_12, 2);
			}
		}

		public bool 检查五行披风属性符(物品类 物品类_0)
		{
			if (!追加状态列表.ContainsKey(1008001021) && !追加状态列表.ContainsKey(1008001026))
			{
				if (!追加状态列表.ContainsKey(1008001022) && !追加状态列表.ContainsKey(1008001027))
				{
					if (!追加状态列表.ContainsKey(1008001023) && !追加状态列表.ContainsKey(1008001028))
					{
						if (!追加状态列表.ContainsKey(1008001024) && !追加状态列表.ContainsKey(1008001134))
						{
							if (!追加状态列表.ContainsKey(1008001025) && !追加状态列表.ContainsKey(1008001030))
							{
								return false;
							}
							FLD_装备_追加_攻击 += (Item_Wear[3].物品攻击力 + Item_Wear[3].物品攻击力MAX) * 5 / 200;
							FLD_装备_武功攻击力增加百分比 += 0.1;
							FLD_装备_追加_防御 += FLD_装备_追加_防御 / 10;
							FLD_装备_追加_HP += 500;
							FLD_装备_追加_MP += 500;
							return true;
						}
						FLD_装备_追加_气功 += 3;
						FLD_装备_追加_经验百分比 += 0.2;
						return true;
					}
					FLD_装备_追加_气功 += 3;
					FLD_装备_追加_经验百分比 += 0.2;
					FLD_装备_追加_攻击 += (Item_Wear[3].物品攻击力 + Item_Wear[3].物品攻击力MAX) * 5 / 200;
					FLD_装备_武功攻击力增加百分比 += 0.1;
					FLD_装备_追加_防御 += FLD_装备_追加_防御 / 10;
					FLD_装备_追加_HP += 500;
					FLD_装备_追加_MP += 500;
					return true;
				}
				FLD_装备_追加_气功 += 3;
				FLD_装备_追加_经验百分比 += 0.4;
				FLD_装备_追加_攻击 += (Item_Wear[3].物品攻击力 + Item_Wear[3].物品攻击力MAX) * 5 / 200;
				FLD_装备_武功攻击力增加百分比 += 0.1;
				FLD_装备_追加_防御 += FLD_装备_追加_防御 / 10;
				FLD_装备_追加_HP += 500;
				FLD_装备_追加_MP += 300;
				return true;
			}
			FLD_装备_追加_气功 += 3;
			FLD_装备_追加_经验百分比 += 0.4;
			FLD_装备_追加_攻击 += (Item_Wear[3].物品攻击力 + Item_Wear[3].物品攻击力MAX) * 7 / 200;
			FLD_装备_武功攻击力增加百分比 += 0.12;
			FLD_装备_追加_防御 += FLD_装备_追加_防御 / 8;
			FLD_装备_追加_HP += 600;
			FLD_装备_追加_MP += 400;
			return true;
		}

		public bool 检查门甲条件(int int_109)
		{
			int num;
			num = 13;
			int num2;
			num2 = 14;
			int num3;
			num3 = 14;
			bool flag;
			flag = true;
			bool flag7;
			flag7 = true;
			while (true)
			{
				IL_0012:
				if (int_109 == 900102)
				{
					num2 = 5;
					num3 = 5;
					goto IL_002a;
				}
				goto IL_0034;
				IL_002a:
				num2 = 3;
				num3 = 3;
				goto IL_0372;
				IL_0034:
				num2 = 4;
				num3 = 4;
				bool flag2;
				flag2 = true;
				bool flag8;
				flag8 = true;
				while (true)
				{
					IL_0042:
					if (int_109 == 900103)
					{
						num2 = 25;
						num3 = 25;
						goto IL_035e;
					}
					goto IL_0080;
					IL_005f:
					if (帮派等级 >= 5)
					{
						goto IL_0080;
					}
					num2 = 15;
					num3 = 15;
					goto IL_034c;
					IL_0080:
					num2 = 6;
					num3 = 6;
					bool flag3;
					flag3 = true;
					bool flag9;
					flag9 = true;
					while (true)
					{
						IL_008e:
						if (int_109 == 900104)
						{
							num2 = 20;
							num3 = 20;
							goto IL_0338;
						}
						goto IL_00cc;
						IL_00ab:
						if (帮派等级 >= 6)
						{
							goto IL_00cc;
						}
						num2 = 17;
						num3 = 17;
						goto IL_0326;
						IL_00cc:
						num2 = 9;
						num3 = 9;
						bool flag4;
						flag4 = true;
						bool flag10;
						flag10 = true;
						while (true)
						{
							IL_00dc:
							if (int_109 >= 900105)
							{
								num2 = 22;
								num3 = 22;
								bool flag5;
								flag5 = true;
								bool flag11;
								flag11 = true;
								while (true)
								{
									IL_0101:
									num2 = 10;
									num3 = 10;
									while (int_109 <= 900108)
									{
										num2 = 0;
										num3 = 0;
										bool flag6;
										flag6 = true;
										bool flag12;
										flag12 = true;
										while (true)
										{
											IL_011b:
											num2 = 21;
											num3 = 21;
											while (true)
											{
												switch ((帮派等级 >= 7) ? 1 : 12)
												{
												case 5:
													goto IL_002a;
												case 4:
													goto IL_0042;
												case 16:
													goto IL_005f;
												case 6:
													goto IL_008e;
												case 24:
													goto IL_00ab;
												case 9:
													goto IL_00dc;
												case 22:
													goto IL_0101;
												case 0:
													goto IL_011b;
												case 1:
													if (帮派人物等级 < 2)
													{
														num2 = 11;
														num3 = 11;
														goto case 11;
													}
													goto IL_02b8;
												case 11:
													GameMessage("Bạn phải trên cấp võ sư mới có thể mặc được 。");
													return false;
												case 12:
													GameMessage("Phải tham gia võ học, và cấp độ võ công lớn hơn 7 mới có thể mặc 。");
													return false;
												case 21:
													continue;
												case 10:
													goto IL_0273;
												case 7:
													goto IL_0294;
												case 19:
													goto IL_029d;
												case 8:
													goto IL_02bf;
												case 13:
													goto IL_02e5;
												case 23:
													goto IL_02ee;
												case 18:
													goto IL_0309;
												case 17:
													goto IL_0326;
												case 20:
													goto IL_0338;
												case 15:
													goto IL_034c;
												case 25:
													goto IL_035e;
												case 3:
													goto IL_0372;
												case 2:
													goto end_IL_0012;
												}
												break;
											}
											break;
										}
										goto IL_0012;
										IL_0273:;
									}
									break;
								}
							}
							goto IL_02b8;
							IL_0294:
							num2 = 19;
							num3 = 19;
							goto IL_029d;
							IL_029d:
							if (帮派等级 < 7)
							{
								num2 = 18;
								num3 = 18;
								goto IL_0309;
							}
							goto IL_02dc;
							IL_02b8:
							num2 = 8;
							num3 = 8;
							goto IL_02bf;
							IL_02bf:
							if (int_109 >= 900109)
							{
								num2 = 13;
								num3 = 13;
								goto IL_02e5;
							}
							goto IL_02dc;
							IL_02dc:
							return true;
							IL_02e5:
							num2 = 23;
							num3 = 23;
							goto IL_02ee;
							IL_02ee:
							if (int_109 <= 900112)
							{
								num2 = 7;
								num3 = 7;
								goto IL_0294;
							}
							goto IL_02dc;
							IL_0309:
							GameMessage("Phải tham gia võ học, và cấp độ võ công lớn hơn 7 mới có thể mặc 。");
							return false;
						}
						IL_0326:
						GameMessage("Phải tham gia võ học, và cấp độ võ công lớn hơn 6 mới có thể mặc 。");
						return false;
						IL_0338:
						num2 = 24;
						num3 = 24;
						goto IL_00ab;
					}
					IL_034c:
					GameMessage("Phải tham gia võ học, và cấp độ võ công lớn hơn 5 mới có thể mặc。");
					return false;
					IL_035e:
					num2 = 16;
					num3 = 16;
					goto IL_005f;
				}
				IL_0372:
				if (帮派等级 < 4)
				{
					num2 = 2;
					num3 = 2;
					break;
				}
				goto IL_0034;
				continue;
				end_IL_0012:
				break;
			}
			GameMessage("Bạn phải tham gia võ học, và cấp độ võ công lớn hơn 4 mới có thể mặc được 。");
			return false;
		}

		public bool 查询天关地图(int int_109)
		{
			if (int_109 != 3101 && int_109 != 3001 && int_109 != 7001 && int_109 != 2311 && int_109 != 25210 && int_109 != 25209 && int_109 != 25208)
			{
				return int_109 == 32002;
			}
			return true;
		}

		public bool 查询天关条件(int int_109)
		{
			try
			{
				if (追加状态列表 != null)
				{
					if (int_109 <= 3001)
					{
						switch (int_109)
						{
						case 3001:
							if (GetAddState(999000164))
							{
								return true;
							}
							break;
						case 2311:
							if (GetAddState(900000072))
							{
								return true;
							}
							break;
						}
					}
					else
					{
						switch (int_109)
						{
						default:
							switch (int_109)
							{
							case 25208:
								if (GetAddState(900000258))
								{
									return true;
								}
								break;
							case 25209:
								if (GetAddState(900000074))
								{
									return true;
								}
								break;
							case 25210:
								if (GetAddState(900000073))
								{
									return true;
								}
								break;
							}
							break;
						case 7001:
							if (GetAddState(999000165))
							{
								return true;
							}
							break;
						case 3101:
							if (GetAddState(999000163))
							{
								return true;
							}
							break;
						}
					}
				}
			}
			catch
			{
				return false;
			}
			return false;
		}

		public double 得到天关福利加成(int int_109, int int_110)
		{
			try
			{
				double num;
				num = 0.0;
				if (int_110 <= 3101)
				{
					switch (int_110)
					{
					case 3101:
						if (int_109 != 0)
						{
							return World.天关物品爆率提高基数;
						}
						return World.天关经验提高百分比基数;
					case 3001:
						if (int_109 != 0)
						{
							return World.天关物品爆率提高基数 + World.天关物品爆率提高递增;
						}
						return World.天关经验提高百分比基数 + World.天关经验提高百分比递增;
					case 2311:
						if (int_109 != 0)
						{
							return World.天关物品爆率提高基数 + World.天关物品爆率提高递增 * 3;
						}
						return World.天关经验提高百分比基数 + World.天关经验提高百分比递增 * 3.0;
					}
				}
				else
				{
					switch (int_110)
					{
					case 7001:
						if (int_109 != 0)
						{
							return World.天关物品爆率提高基数 + World.天关物品爆率提高递增 * 2;
						}
						return World.天关经验提高百分比基数 + World.天关经验提高百分比递增 * 2.0;
					case 32002:
						if (int_109 != 0)
						{
							return (double)World.暴率 * 1.2;
						}
						return 0.2;
					case 25208:
						if (int_109 != 0)
						{
							return World.天关物品爆率提高基数 + World.天关物品爆率提高递增 * 6;
						}
						return World.天关经验提高百分比基数 + World.天关经验提高百分比递增 * 6.0;
					case 25209:
						if (int_109 != 0)
						{
							return World.天关物品爆率提高基数 + World.天关物品爆率提高递增 * 5;
						}
						return World.天关经验提高百分比基数 + World.天关经验提高百分比递增 * 5.0;
					case 25210:
						if (int_109 != 0)
						{
							return World.天关物品爆率提高基数 + World.天关物品爆率提高递增 * 4;
						}
						return World.天关经验提高百分比基数 + World.天关经验提高百分比递增 * 4.0;
					}
				}
			}
			catch
			{
				return 0.0;
			}
			return 0.0;
		}

		public bool 检查符()
		{
			int num;
			num = 14;
			int num2;
			num2 = 14;
			while (true)
			{
				switch ((公有药品 == null) ? 6 : 15)
				{
				case 6:
					return false;
				case 15:
					if (公有药品.ContainsKey(1008000027))
					{
						break;
					}
					num = 9;
					num2 = 9;
					goto case 9;
				case 9:
					num = 1;
					num2 = 1;
					goto case 1;
				case 1:
					if (公有药品.ContainsKey(1008000058))
					{
						break;
					}
					num = 7;
					num2 = 7;
					goto case 7;
				case 7:
					num = 8;
					num2 = 8;
					goto case 8;
				case 8:
					if (公有药品.ContainsKey(1008000061))
					{
						break;
					}
					num = 17;
					num2 = 17;
					goto case 17;
				case 17:
					num = 13;
					num2 = 13;
					goto case 13;
				case 13:
					if (公有药品.ContainsKey(1008000028))
					{
						break;
					}
					num = 10;
					num2 = 10;
					goto case 10;
				case 10:
					num = 3;
					num2 = 3;
					goto case 3;
				case 3:
					if (公有药品.ContainsKey(1008000059))
					{
						break;
					}
					num = 12;
					num2 = 12;
					goto case 12;
				case 12:
					num = 2;
					num2 = 2;
					goto case 2;
				case 2:
					if (公有药品.ContainsKey(1008000062))
					{
						break;
					}
					num = 4;
					num2 = 4;
					goto case 4;
				case 4:
					num = 16;
					num2 = 16;
					goto case 16;
				case 16:
					if (公有药品.ContainsKey(1008000029))
					{
						break;
					}
					num = 0;
					num2 = 0;
					goto case 0;
				case 0:
					num = 5;
					num2 = 5;
					goto case 5;
				case 5:
					if (公有药品.ContainsKey(1008000060))
					{
						break;
					}
					num = 11;
					num2 = 11;
					goto case 11;
				case 11:
					return 公有药品.ContainsKey(1008000063);
				default:
					continue;
				}
				break;
			}
			return true;
		}

		public bool 检查符2()
		{
			if (!公有药品.ContainsKey(1008000124) && !公有药品.ContainsKey(1008000141) && !公有药品.ContainsKey(1008000140) && !公有药品.ContainsKey(1008000311) && !公有药品.ContainsKey(1008000877) && !公有药品.ContainsKey(1008000312) && !公有药品.ContainsKey(1008000320))
			{
				return 公有药品.ContainsKey(1008000318);
			}
			return true;
		}

		public int 首饰升级取首饰(int int_109, int int_110, int int_111)
		{
			if (int_111 == 0)
			{
				switch (int_109)
				{
				case 7:
					switch (int_110)
					{
					case 100018:
						return 100020;
					case 100015:
						return 100018;
					default:
						int_110++;
						return int_110;
					case 100026:
						return 0;
					case 100021:
						return 100026;
					}
				case 8:
					switch (int_110)
					{
					default:
						int_110++;
						return int_110;
					case 18:
						return 0;
					case 16:
						return 18;
					case 11:
						return 14;
					}
				default:
					return 0;
				case 10:
					switch (int_110)
					{
					default:
						int_110++;
						return int_110;
					case 700911:
						return 0;
					case 700022:
						return 700911;
					case 700017:
						return 700020;
					}
				}
			}
			switch (int_109)
			{
			case 7:
				switch (int_110)
				{
				case 100018:
					return 100015;
				case 100001:
					return 0;
				default:
					int_110--;
					return int_110;
				case 100026:
					return 100021;
				case 100020:
					return 100018;
				}
			case 8:
				switch (int_110)
				{
				default:
					int_110--;
					return int_110;
				case 18:
					return 16;
				case 14:
					return 11;
				case 1:
					return 0;
				}
			default:
				return 0;
			case 10:
				switch (int_110)
				{
				default:
					int_110--;
					return int_110;
				case 700911:
					return 700022;
				case 700020:
					return 700017;
				case 700001:
					return 0;
				}
			}
		}

		public bool 是否灵兽(int int_109)
		{
			if (int_109 != 1000000065 && int_109 != 1000000066 && int_109 != 1000000067 && int_109 != 1000000068 && int_109 != 1000000083 && int_109 != 1000000084 && int_109 != 1000000085 && int_109 != 1000000086 && int_109 != 1000001011 && int_109 != 1000001377 && int_109 != 1000001378)
			{
				return int_109 == 1000001379;
			}
			return true;
		}

		public void 发送灵兽数据(long long_5, 灵兽类 灵兽类_0)
		{
			byte[] array;
			array = Converter.hexStringToByte("AA555A002D0159104C000B00000001000000000000000000000000000000000000000000000002036300000000000000000000000000000000000000000000000000000000000000000000000000DE071600000000000000000000000000000055AA");
			byte[] bytes;
			bytes = Encoding.Default.GetBytes(灵兽类_0.Name);
			System.Buffer.BlockCopy(bytes, 0, array, 18, bytes.Length);
			System.Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_JOB), 0, array, 38, 1);
			System.Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_JOB_LEVEL), 0, array, 39, 1);
			System.Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_LEVEL), 0, array, 40, 2);
			System.Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC1), 0, array, 42, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC2), 0, array, 46, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC3), 0, array, 50, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC4), 0, array, 54, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC5), 0, array, 58, 4);
			double num;
			num = Convert.ToInt64(World.lever[人物灵兽.FLD_LEVEL]) - Convert.ToInt64(World.lever[人物灵兽.FLD_LEVEL - 1]);
			double num2;
			num2 = 人物灵兽.FLD_EXP - Convert.ToInt64(World.lever[人物灵兽.FLD_LEVEL - 1]);
			if (num2 < 1.0)
			{
				人物灵兽.FLD_EXP = Convert.ToInt64(World.lever[人物灵兽.FLD_LEVEL - 1]);
				num2 = 0.0;
			}
			System.Buffer.BlockCopy(BitConverter.GetBytes((int)num2), 0, array, 62, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes((int)num), 0, array, 70, 4);
			System.Buffer.BlockCopy(BitConverter.GetBytes(long_5), 0, array, 78, 8);
			System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send多包(array, array.Length);
			}
		}

		public void 发送灵兽数据(long long_5)
		{
			int num;
			num = 11;
			try
			{
				double num2;
				num2 = 0.0;
				byte[] array;
				array = null;
				double num3;
				num3 = 0.0;
				int num4;
				num4 = 0;
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable($"SELECT  *  FROM  TBL_XWWL_Cw  WHERE  ItmeId  ={long_5}");
				if (dBToDataTable == null)
				{
					return;
				}
				if (dBToDataTable.Rows.Count > 0)
				{
					array = Converter.hexStringToByte("AA555A002D0159104C000B00000001000000000000000000000000000000000000000000000002036300000000000000000000000000000000000000000000000000000000000000000000000000DE071600000000000000000000000000000055AA");
					System.Buffer.BlockCopy(BitConverter.GetBytes(UserSessionID), 0, array, 4, 2);
					string s;
					s = dBToDataTable.Rows[0]["Name"].ToString();
					long num5;
					num5 = long.Parse(dBToDataTable.Rows[0]["FLD_EXP"].ToString());
					num4 = (int)dBToDataTable.Rows[0]["FLD_LEVEL"];
					int value;
					value = (int)dBToDataTable.Rows[0]["FLD_JOB"];
					int value2;
					value2 = (int)dBToDataTable.Rows[0]["FLD_JOB_LEVEL"];
					int num6;
					num6 = (int)dBToDataTable.Rows[0]["FLD_HP"];
					int value3;
					value3 = (int)dBToDataTable.Rows[0]["FLD_MAGIC1"];
					int value4;
					value4 = (int)dBToDataTable.Rows[0]["FLD_MAGIC2"];
					int value5;
					value5 = (int)dBToDataTable.Rows[0]["FLD_MAGIC3"];
					int value6;
					value6 = (int)dBToDataTable.Rows[0]["FLD_MAGIC4"];
					int value7;
					value7 = (int)dBToDataTable.Rows[0]["FLD_MAGIC5"];
					byte[] bytes;
					bytes = Encoding.Default.GetBytes(s);
					System.Buffer.BlockCopy(bytes, 0, array, 18, bytes.Length);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value), 0, array, 38, 1);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value2), 0, array, 39, 1);
					System.Buffer.BlockCopy(BitConverter.GetBytes(num4), 0, array, 40, 2);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value3), 0, array, 42, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value4), 0, array, 46, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value5), 0, array, 50, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value6), 0, array, 54, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(value7), 0, array, 58, 4);
					num3 = Convert.ToInt64(World.lever[num4]) - Convert.ToInt64(World.lever[num4 - 1]);
					num2 = num5 - Convert.ToInt64(World.lever[num4 - 1]);
					if (num2 < 1.0)
					{
						Convert.ToInt64(World.lever[num4 - 1]);
						num2 = 0.0;
					}
					System.Buffer.BlockCopy(BitConverter.GetBytes((int)num2), 0, array, 62, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes((int)num3), 0, array, 70, 4);
					System.Buffer.BlockCopy(BitConverter.GetBytes(long_5), 0, array, 78, 8);
					if (Client != null)
					{
						Client.Send多包(array, array.Length);
					}
				}
				dBToDataTable.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "发送灵兽数据(long  qjid)出错  [" + Userid + "][" + UserName + "][" + long_5 + "]  " + ex.Message);
			}
		}

		public void 更新玫瑰排行(Players players_0, Players players_1, int int_109)
		{
			int num;
			num = 13;
			try
			{
				DataTable dataTable;
				dataTable = null;
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable("SELECT      *      FROM      TBL_XWWL_RoseTop      WHERE      FLD_NAME      =      '" + players_0.UserName + "'");
				if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
				{
					DBA.ExeSqlCommand(string.Format("UPDATE      TBL_XWWL_RoseTop      SET      FLD_OUTNUM=FLD_OUTNUM+{1}      WHERE      FLD_NAME='{0}'", players_0.UserName, int_109));
				}
				else
				{
					DBA.ExeSqlCommand($"INSERT      INTO      TBL_XWWL_RoseTop      (FLD_NAME,FLD_SEX,FLD_ZX,FLD_INNUM,FLD_OUTNUM)      VALUES      ('{players_0.UserName}',{players_0.Player_Sex},{players_0.Player_Zx},{0},{int_109})");
				}
				dataTable = DBA.GetDBToDataTable("SELECT      *      FROM      TBL_XWWL_RoseTop      WHERE      FLD_NAME      =      '" + players_1.UserName + "'");
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					DBA.ExeSqlCommand(string.Format("UPDATE      TBL_XWWL_RoseTop      SET      FLD_INNUM=FLD_INNUM+{1}      WHERE      FLD_NAME='{0}'", players_1.UserName, int_109));
				}
				else
				{
					DBA.ExeSqlCommand($"INSERT      INTO      TBL_XWWL_RoseTop      (FLD_NAME,FLD_SEX,FLD_ZX,FLD_INNUM,FLD_OUTNUM)      VALUES      ('{players_1.UserName}',{players_1.Player_Sex},{players_1.Player_Zx},{int_109},{0})");
				}
				dataTable?.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "更新玫瑰排行()出错      [" + Userid + "][" + UserName + "][赠送数量:" + int_109 + "]      " + ex.Message);
			}
		}

		public void 打开玫瑰排行(byte[] byte_0, int int_109)
		{
			int num;
			num = 5;
			try
			{
				DataTable dataTable;
				dataTable = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				DataTable dataTable2;
				dataTable2 = null;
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
				num10 = 1;
				int num2;
				num2 = 1;
				发包类 发包类;
				发包类 = new 发包类();
				for (int i = 0; i < 4; i++)
				{
					switch (i)
					{
					case 1:
						num10 = 2;
						num2 = 1;
						break;
					case 2:
						num10 = 1;
						num2 = 2;
						break;
					case 3:
						num10 = 2;
						num2 = 2;
						break;
					}
					dataTable = DBA.GetDBToDataTable($"SELECT  top  5  *  FROM  TBL_XWWL_RoseTop  where  FLD_SEX  =  {num2}  and  FLD_ZX={num10}  Order  By  FLD_INNUM  Desc");
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						for (num3 = 0; num3 < dataTable.Rows.Count; num3++)
						{
							int value;
							value = num3 + 1;
							发包类.Write1(value);
							发包类.WriteString(dataTable.Rows[num3]["FLD_NAME"].ToString(), 15);
							发包类.Write4((int)dataTable.Rows[num3]["FLD_INNUM"]);
							发包类.Write4(0);
						}
						if (dataTable.Rows.Count < 5)
						{
							for (num9 = 0; num9 < 5 - dataTable.Rows.Count; num9++)
							{
								发包类.Write8(0L);
								发包类.Write8(0L);
								发包类.Write8(0L);
							}
						}
						dataTable.Dispose();
					}
					else
					{
						dataTable?.Dispose();
						for (num4 = 0; num4 < 5; num4++)
						{
							发包类.Write8(0L);
							发包类.Write8(0L);
							发包类.Write8(0L);
						}
					}
				}
				num5 = 0;
				num6 = 0;
				num7 = 0;
				dataTable2 = DBA.GetDBToDataTable("SELECT  FLD_NAME,FLD_INNUM,FLD_OUTNUM  FROM  TBL_XWWL_RoseTop  Order  By  FLD_INNUM  Desc");
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					for (num8 = 0; num8 < dataTable2.Rows.Count; num8++)
					{
						if (dataTable2.Rows[num8]["FLD_NAME"].ToString() == UserName)
						{
							num5 = num8 + 1;
							num6 = (int)dataTable2.Rows[num8]["FLD_OUTNUM"];
							num7 = (int)dataTable2.Rows[num8]["FLD_INNUM"];
							break;
						}
					}
				}
				dataTable2?.Dispose();
				发包类.Write8(num5);
				发包类.Write8(num6);
				发包类.Write8(num7);
				发包类.Write4(0);
				if (Client != null)
				{
					Client.SendPak(发包类, 1795, UserSessionID);
				}
			}
			catch
			{
			}
		}

		public 发包类 得到更新人物排名数据(string string_11, string string_12, int int_109, int int_110, int int_111, int int_112, int int_113)
		{
			int num;
			num = 13;
			发包类 发包类;
			发包类 = new 发包类();
			try
			{
				发包类 发包类2;
				发包类2 = null;
				byte[] array;
				array = null;
				int num2;
				num2 = 0;
				人物模板类 人物模板类;
				人物模板类 = null;
				int num3;
				num3 = 0;
				物品类[] array2;
				array2 = null;
				byte[] array3;
				array3 = null;
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable("SELECT  FLD_FACE,FLD_WEARITEM,FLD_JOB_LEVEL    FROM  TBL_XWWL_Char    where  FLD_NAME='" + string_11 + "'", "GameServer");
				if (dBToDataTable != null && dBToDataTable.Rows.Count != 0)
				{
					人物模板类 = new 人物模板类((byte[])dBToDataTable.Rows[0]["FLD_FACE"]);
					num3 = (int)dBToDataTable.Rows[0]["FLD_JOB_LEVEL"];
					array = (byte[])dBToDataTable.Rows[0]["FLD_WEARITEM"];
					array2 = new 物品类[15];
					for (num2 = 0; num2 < 15; num2++)
					{
						array3 = new byte[World.数据库单个物品大小];
						if (array.Length >= num2 * World.数据库单个物品大小 + World.数据库单个物品大小)
						{
							try
							{
								System.Buffer.BlockCopy(array, num2 * World.数据库单个物品大小, array3, 0, World.数据库单个物品大小);
							}
							catch (Exception ex3)
							{
								Form1.WriteLine(num2, "  " + ex3);
							}
						}
						array2[num2] = new 物品类(array3, num2);
					}
					int value;
					value = BitConverter.ToInt32(array2[0].物品ID, 0);
					int value3;
					value3 = BitConverter.ToInt32(array2[1].物品ID, 0);
					int value4;
					value4 = BitConverter.ToInt32(array2[2].物品ID, 0);
					int value5;
					value5 = BitConverter.ToInt32(array2[4].物品ID, 0);
					int value6;
					value6 = BitConverter.ToInt32(array2[3].物品ID, 0);
					int value7;
					value7 = BitConverter.ToInt32(array2[5].物品ID, 0);
					int value8;
					value8 = BitConverter.ToInt32(array2[6].物品ID, 0);
					int value9;
					value9 = BitConverter.ToInt32(array2[7].物品ID, 0);
					int value10;
					value10 = BitConverter.ToInt32(array2[11].物品ID, 0);
					int value2;
					value2 = BitConverter.ToInt32(array2[13].物品ID, 0);
					int fLD_强化数量;
					fLD_强化数量 = array2[3].FLD_强化数量;
					dBToDataTable.Dispose();
					发包类.WriteString(string_11, 14);
					发包类.Write4(0);
					发包类.Write2(0);
					发包类.WriteString(string_12, 14);
					发包类.Write4(0);
					发包类.Write(int_109);
					发包类.Write(int_110);
					发包类.Write(num3);
					发包类.Write(int_111);
					发包类.Write2(0);
					发包类.Write2(人物模板类.发色);
					发包类.Write2(人物模板类.发型);
					发包类.Write2(人物模板类.脸型);
					发包类.Write(0);
					发包类.Write(人物模板类.性别);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(value);
					发包类.Write4(0);
					发包类.Write4(value3);
					发包类.Write4(0);
					发包类.Write4(value4);
					发包类.Write4(0);
					发包类.Write4(value5);
					发包类.Write4(0);
					发包类.Write4(value6);
					发包类.Write4(0);
					发包类.Write4(value7);
					发包类.Write4(0);
					发包类.Write4(value8);
					发包类.Write4(0);
					发包类.Write4(value9);
					发包类.Write4(0);
					发包类.Write4(fLD_强化数量);
					发包类.Write4(value10);
					发包类.Write4(0);
					发包类.Write8(0L);
					发包类.Write8(0L);
					发包类.Write8(0L);
					发包类.Write8(0L);
					发包类.Write4(value2);
					发包类.Write4(0);
					发包类.Write2(0);
					发包类.Write2(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write2(0);
					发包类.Write2(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write(new byte[48], 0, 48);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write(0);
					发包类.WriteName("");
					发包类.Write(0);
					发包类.Write(0);
					发包类.Write(0);
					发包类.Write(0);
					发包类.Write(0);
					发包类.Write(0);
					发包类.Write(0);
					发包类.Write(0);
					发包类.Write2(0);
					发包类.Write2(0);
					发包类.Write2(0);
					发包类.Write2(0);
					发包类.Write2(0);
					发包类.Write2(0);
					发包类.Write2(0);
					发包类.Write(new byte[74]);
					发包类.Write4(int_113);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write2(0);
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write2(0);
				}
				dBToDataTable.Dispose();
				return 发包类;
			}
			catch (Exception ex2)
			{
				string[] array4;
				array4 = new string[8]
				{
					"得到更新人物数据  出错",
					Client.WorldId.ToString(),
					"|",
					Client.ToString(),
					"  ",
					Converter.ToString(发包类.ToArray3()),
					"  ",
					null
				};
				array4[7] = ex2?.ToString();
				Form1.WriteLine(1, string.Concat(array4));
				return null;
			}
		}

		public void 进入游戏发送传书(string string_11, string string_12, string string_13)
		{
			if (RxjhClass.GetUserName(string_12) != 1 && 得到人物数据(string_12) != null)
			{
				个人传书类 个人传书类;
				个人传书类 = new 个人传书类();
				个人传书类.传书ID = (int)RxjhClass.GetDBItmeId();
				个人传书类.传书发送人 = string_13;
				个人传书类.传书内容 = string_11;
				个人传书类.传书时间 = DateTime.Now;
				个人传书类.是否NPC = 1;
				个人传书类.是否已读 = 0;
				传书列表.Add(个人传书类.传书ID, 个人传书类);
				查看传书();
				有新传书提示(2, 0);
			}
		}

		public int 计算升天武功威力(武功类 武功类_0)
		{
			int num;
			num = 4;
			int num2;
			num2 = 4;
			while (武功新[武功类_0.FLD_武功类型, 武功类_0.FLD_INDEX] != null)
			{
				num = 0;
				num2 = 0;
				bool flag;
				flag = true;
				while (true)
				{
					IL_0109:
					num = 1;
					num2 = 1;
					while (true)
					{
						switch ((武功类_0.FLD_武功类型 == 3) ? 2 : 5)
						{
						case 2:
							return 武功类_0.FLD_AT + (武功新[武功类_0.FLD_武功类型, 武功类_0.FLD_INDEX].武功_等级 - 1) * 武功类_0.FLD_每级加危害 / World.升天技能等级加成;
						case 5:
							if (武功新[武功类_0.FLD_武功类型, 武功类_0.FLD_INDEX].武功_等级 > 1)
							{
								num = 3;
								num2 = 3;
								goto case 3;
							}
							return 武功类_0.FLD_AT;
						case 3:
							return 武功类_0.FLD_AT + (武功新[武功类_0.FLD_武功类型, 武功类_0.FLD_INDEX].武功_等级 - 1) * 武功类_0.FLD_每级加危害;
						case 1:
							break;
						case 0:
							goto IL_0109;
						default:
							goto IL_0114;
						}
					}
				}
				IL_0114:;
			}
			return 0;
		}

		public void 更新服务器列表(string string_11)
		{
			int num;
			num = 0;
			try
			{
				string[] array;
				array = string_11.Split(',');
				ServerList serverList;
				serverList = new ServerList();
				serverList.服务器IP = array[1];
				serverList.服务器端口 = int.Parse(array[2]);
				serverList.服务器ID = int.Parse(array[3]);
				int key;
				key = int.Parse(array[0]);
				ServerList value;
				if (!SerList.TryGetValue(key, out value))
				{
					SerList.Add(key, serverList);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "换线      获取服务器列表      出错      [" + Userid + "][" + UserName + "]      " + ex.Message);
			}
		}

		public void kickidlog(string string_11)
		{
			logo.kickid(Userid + "|" + UserName + "|" + Client.ToString() + "|" + string_11);
		}
		public int Find_Package_Empty(Players Playe)
		{
			for (int i = 0; i < 66 ; ++i)
			{
				if (Playe.Item_In_Bag[i].Get物品ID == 0)
				{
					return i;
				}
			}
			return -1;
		}
	}
}
