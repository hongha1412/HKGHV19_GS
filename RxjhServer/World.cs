using DNGuard;
using Newtonsoft.Json;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RxjhServer
{
	public class World
	{
		public static int Debug;

		public static double ServerVer;

		public static double ServerVerD;

		public static string ServerRegTime;

		public static string[] Move速度;

		public static int MainServer;

		public static bool Droplog;

		public static int ServerIDStart;

		public static int 离线数量;

		public static string Key;

		public static string Key2;

		public static AtapiDevice Keyk;

		public static int AllItmelog;

		public static int 是否开启共用银币市场;

		public static int 当前是否是银币线路;

		public static int 允许开店;

		public static int 允许交易;

		public static int 允许挂机;

		public static int PK开关;

		public static int 是否开启监控说话;

		public static int 连续快速攻击次数;

		public static int 连续攻击有效时间;

		public static int 非法攻击外挂操作;

		public static bool AlWorldlog;

		public static bool Process;

		public static string 升级会员需要属性;

		public static long 人物最大元宝数;

		public static Dictionary<string, 文本兑换类> 文本兑换;

		public static Dictionary<int, 装备检测类> 装备检测list;

		public static ThreadSafeDictionary<int, NetState> list;

		public static List<int> 普通气功ID;

		public static Dictionary<string, EventTopClass> EventTop;

		public static ThreadSafeDictionary<int, Players> allConnectedChars;

		public static Dictionary<string, string> 禁言列表;

		public static Dictionary<int, 升天气功总类> 升天气功List;

		public static Dictionary<int, 任务类> 任务list;

		public static Dictionary<string, DbClass> Db;

		public static Queue m_Disposed;

		public static Queue SqlPool;

		public static Dictionary<int, MapClass> Map;

		public static Dictionary<int, 帮战Class> 帮战list;

		public static Dictionary<int, 帮战Class> 帮战Namelist;

		public static Dictionary<int, string> Maplist;

		public static Dictionary<int, NpcClass> NpcList;

		public static Dictionary<int, Wedding> 婚礼list;

		public static Dictionary<int, 门派成员> 门派成员list;

		public static Dictionary<int, 百宝阁类> 百宝阁属性物品类list;

		public static Dictionary<int, PVP类> PVP装备;

		public static int 新门战进程;

		public static int 攻击时间间隔;

		public static int AtPort;

		public static bool 龙赡殿是否在使用中;

		public static bool 华婚殿是否在使用中;

		public static bool 圣礼殿是否在使用中;

		public static int 最大速度超出次数操作;

		public static int 三十秒内允许超出次数;

		public static int 周末武勋量;

		public static int 二转每日武勋上限;

		public static int 三转每日武勋上限;

		public static int 四转每日武勋上限;

		public static int 五转每日武勋上限;

		public static int 六转每日武勋上限;

		public static int 七转每日武勋上限;

		public static int 八转每日武勋上限;

		public static int 九转每日武勋上限;

		public static int 十转每日武勋上限;

		public static double 一转经验百分比;

		public static double 二转经验百分比;

		public static double 三转经验百分比;

		public static double 四转经验百分比;

		public static double 五转经验百分比;

		public static double 六转经验百分比;

		public static double 七转经验百分比;

		public static double 八转经验百分比;

		public static double 九转经验百分比;

		public static double 十转经验百分比;

		public static List<DropClass> Drop_Jl;

		public static Dictionary<string, string> 势力战掉线玩家;

		public static Dictionary<int, 荣誉Class> 势力战排行数据;

		public static Dictionary<int, 荣誉Class> 武林血战排行数据;

		public static Dictionary<int, 荣誉Class> 帮派排行数据;

		public static List<门派排名> 门派排名数据;

		public static double 武功防御力控制;

		public static double 武功攻击力倍数;

		public static int 开启卡技能;

		public static int 卡技能等级;

		public static int 坐标刷新时间;

		public static int 攻击时间控制;

		public static int 贡献元宝数;

		public static int 贡献元宝荣誉点;

		public static int Script;

		public static int 双倍经验等级上限;

		public static int 双倍金钱等级上限;

		public static int 双倍历练等级上限;

		public static int 双倍暴率等级上限;

		public static double 双倍等级上限倍数;

		public static int 限制最高级别;

		public static int 发包单个物品大小;

		public static int 数据库单个物品大小;

		public static int 物品属性大小;

		public static string 转生命令;

		public static int 限制转生次数;

		public static int 转生需要等级;

		public static int 转生需要几转;

		public static int 转生降落几转;

		public static int 转生奖励类型;

		public static int 转生奖励数量;

		public static int 转生回落等级;

		public static string 转生获得属性;

		public static string 转生奖励物品;

		public static int 转生奖励套装;

		public static int 转生公告;

		public static string 转生公告内容;

		public static string 转生属性上限;

		public static int 是否开启等级奖励;

		public static int 转生次数领奖控制;

		public static int 升天技能等级加成;

		public static int 外挂PK时间;

		public static int 外挂打怪时间;

		public static int AutGC;

		public static double locklist;

		public static double locklist2;

		public static List<object> locklist3;

		public static int 每次狮吼功消耗元宝;

		public static int 允许多开数量;

		public static int 是否开启门战系统;

		public static int 申请门战需要元宝;

		public static int 门战系统开启时;

		public static int 门战系统开启分;

		public static int 门战系统开启秒;

		public static int 胜利帮派ID;

		public static int 每次分解消耗元宝数;

		public static int 游戏登陆端口最大连接数;

		public static int 游戏登陆端口最大连接时间数;

		public static int 查非法物品;

		public static int 查非法物品操作;

		public static bool 查绑定非法物品;

		public static int 物品最高攻击值;

		public static int 物品最高防御值;

		public static int 物品最高生命值;

		public static int 物品最高内功值;

		public static int 物品最高命中值;

		public static int 物品最高回避值;

		public static int 物品最高武功值;

		public static int 物品最高气功值;

		public static int 物品最高合成值;

		public static int 物品最高附魂值;

		public static int 物品最高武防值;

		public static int 组队级别限制;

		public static int 心跳检测开关;

		public static int 心跳检测操作;

		public static int 心跳检测时间阀值;

		public static int 心跳检测时长;

		public static int 安全模式消耗元宝;

		public static int 是否开启新手上线设置;

		public static int 上线等级;

		public static string 离婚命令;

		public static int 银票兑换元宝;

		public static int 是否开启银票兑换元宝;

		public static int 上线送礼包套装;

		public static int 获得经验等级差;

		public static int Move间隔时间;

		public static int 是否开启装备加解锁功能;

		public static int 装备加锁消耗元宝;

		public static int 装备解锁消耗元宝;

		public static int 是否开启挂机奖励;

		public static int 挂机奖励时间周期;

		public static int 挂机奖励元宝;

		public static int VIP挂机奖励元宝;

		public static int 挂机奖励金钱;

		public static int 挂机奖励武勋;

		public static int 挂机消除善恶;

		public static int 挂机消除宠物忠诚度;

		public static int 挂机奖励要求等级;

		public static string 挂机双倍区域BOSS;

		public static bool 双倍区域BOSS是否开启;

		public static string 挂机双倍时间段;

		public static int 购买武勋装备消耗武勋;

		public static int 是否支持扩展物品属性位数;

		public static int 安全挂机时间;

		public static int 挂机奖励赠品元宝;

		public static double 灵宠进化率;

		public static double 灵宠强化率;

		public static double 道具强化概率;

		public static int 武器PK掉耐久度;

		public static int 防具PK掉耐久度;

		public static double 刀PK伤害参数;

		public static double 剑PK伤害参数;

		public static double 枪PK伤害参数;

		public static double 弓PK伤害参数;

		public static double 医PK伤害参数;

		public static double 刺PK伤害参数;

		public static double 乐PK伤害参数;

		public static double 韩PK伤害参数;

		public static double 谭PK伤害参数;

		public static double 拳PK伤害参数;

		public static double 梅PK伤害参数;

		public static double 卢PK伤害参数;

		public static int 单次交易元宝数量上限;

		public static int 帐号总元宝上限;

		public static int 元宝检测操作;

		public static int 是否开启武勋系统;

		public static int PK等级差;

		public static int 武勋保护等级;

		public static 异口同声 ykts;

		public static int 异口同声是否开启;

		public static int 异口同声开启小时;

		public static int 异口同声开启分;

		public static int 异口同声开启秒;

		public static int 异口同声结束时间;

		public static int 异口同声活动是否开启;

		public static string 异口同声内容;

		public static string 死亡减少武勋数量;

		public static string 系统回收数量;

		public static double 武勋回收百分比;

		public static int 物品记录;

		public static int 登陆记录;

		public static int 掉落记录;

		public static int 商店记录;

		public static int 药品记录;

		public static int 合成记录;

		public static int 记录保存天数;

		public static bool 封IP;

		public static List<IPAddress> BipList;

		public static int 自动连接时间;

		public static int VersionVerification时间;

		public static bool 主Socket;

		public static string SocketState;

		public static bool 自动开启连接;

		public static int 允许最大连接数;

		public static bool 断开连接;

		public static bool 加入过滤列表;

		public static bool 关闭连接;

		public static int 世界时间;

		public static int W组队Id;

		public static int int_0;

		public static int int_1;

		public static int jlMsg;

		public static int week;

		public static int CHINH_PHAI_DANG_KY_TLC_TRUOC;

		public static int 是否允许快速攻击;

		public static int 是否开启四神系统;

		public static int 外挂检测操作;

		public static int 势力战进程;

		public static int 势力战时间;

		public static int 势力战正分数;

		public static int 势力战邪分数;

		public static int 势力战正人数;

		public static int 势力战邪人数;

		public static int 势力战是否开启;

		public static int 势力战开启小时;

		public static int 势力战开启分;

		public static int 势力战开启秒;

		public static int 势力战时长;

		public static int 势力战预备时间;

		public static int 第一名奖励元宝;

		public static int 势力战奖励类型;

		public static int 势力战奖励数量;

		public static int 势力战奖励套装;

		public static int 势力战随机奖励盒子ID;

		public static int 是否开启对练场赌元宝;

		public static int 允许玩家押注数量;

		public static float 场地有效范围;

		public static int 进场最低费用;

		public static double 场地佣金百分比;

		public static int 允许逃跑次数;

		public static int 分数扣完扣除元宝;

		public static int 分数扣完扣除金钱;

		public static int Eve90进程;

		public static int Eve90时间;

		public static ThreadSafeDictionary<int, Players> evePlayers;

		public static bool isvip;

		public static int 元宝合成;

		public static long 最大钱数;

		public static double 发送速度;

		public static double 广播发送速度;

		public static double 接收速度;

		public static int 经验倍数;

		public static int 吸魂机率;

		public static int 钱倍数;

		public static int 历练倍数;

		public static double 升天历练倍数;

		public static int 暴率;

		public static double 合成属性一合成率;

		public static double 合成属性二合成率;

		public static double 合成属性三合成率;

		public static double 合成属性四合成率;

		public static double 属性阶段一合成率;

		public static double 属性阶段二合成率;

		public static double 属性阶段三合成率;

		public static double 属性阶段四合成率;

		public static double 属性阶段五合成率;

		public static double 属性阶段六合成率;

		public static double 属性阶段七合成率;

		public static double 属性阶段八合成率;

		public static double 属性阶段九合成率;

		public static double 属性阶段十合成率;

		public static double 合成率;

		public static double 强化率;

		public static double 赋予属性率;

		public static double 附魂率;

		public static double 首饰加工率;

		public static double 披风强化率;

		public static double 装备升级率;

		public static double 首饰升级率;

		public static string 百宝阁地址;

		public static string 百宝阁服务器IP;

		public static int 百宝阁服务器端口;

		public static string 帐号验证服务器IP;

		public static int 帐号验证服务器端口;

		public static int 游戏服务器端口;

		public static int 游戏服务器端口1;

		public static int 游戏服务器端口2;

		public static int 游戏服务器端口3;

		public static int 转发器网关服务端口;

		public static int vip线;

		public static int 最大在线;

		public static int 服务器组ID;

		public static int 服务器ID;

		public static string 服务器名;

		public static string 进入公告;

		public static AtapiDevice KeykF;

		public static int 狮子吼ID;

		public static Queue 狮子吼List;

		public static Dictionary<int, 攻城战> 攻城战list;

		public static List<Players> 申请攻城人物列表;

		public static Dictionary<int, 攻城数据> 攻城数据list;

		public static int 天魔神宫雕像是否死亡;

		public static int 天魔神宫大门是否死亡;

		public static int 攻城战进程;

		public static int 攻城时间;

		public static int 攻城战是否开启;

		public static int 攻城战开启小时;

		public static int 攻城战开启分;

		public static int 攻城战开启秒;

		public static int 狮子吼最大数;

		public static int 是否加密;

		public static string 加密密钥;

		public static byte[] g_cur_key;

		public static int 是否加密2;

		public static int 封包封号;

		public static int 组队等级限制;

		public static int Vip上线公告;

		public static string Vip上线公告内容;

		public static int 普通上线公告;

		public static string 开箱提示内容;

		public static string 普通上线公告内容;

		public static string VIP地图;

		public static string 地图锁定;

		public static string SqlJl;

		public static int 元宝检测;

		public static int 装备最大数;

		public static int 自动存档;

		public static double 至尊强化率;

		public static string 灵宠强化总概率;

		public static double 灵宠强化一阶段概率;

		public static double 灵宠强化二阶段概率;

		public static double 灵宠强化三阶段概率;

		public static double 灵宠强化四阶段概率;

		public static double 灵宠强化五阶段概率;

		public static double 灵宠强化六阶段概率;

		public static double 灵宠强化七阶段概率;

		public static long 王龙的金币;

		public static double 是否开放九泉地图;

		public static double 九泉金币比率;

		public static double 其他地图金币比率;

		public static int 王龙地图ID;

		public static string 文件MD5;

		public static string 再造金刚石攻击;

		public static string 再造金刚石追伤;

		public static string 再造金刚石武功;

		public static string 再造金刚石命中;

		public static string 再造金刚石生命;

		public static string 再造寒玉石防御;

		public static string 再造寒玉石回避;

		public static string 再造寒玉石生命;

		public static string 再造寒玉石内功;

		public static string 再造寒玉石武防;

		public static double 武功防降低百分比;

		public static double 武功攻击力百分比;

		public static double 攻减防加乘;

		public static double 武功减武防加乘;

		public static int 是否开启死亡掉经验;

		public static double VIP经验增加百分比;

		public static double VIP历练增加百分比;

		public static double VIP金钱增加百分比;

		public static double 经验获得降低百分比;

		public static double 金钱获得降低百分比;

		public static double 历练获得降低百分比;

		public static double VIP合成率增加百分比;

		public static double 医生PK距离;

		public static double 弓箭手PK距离;

		public static double 其他职业PK距离;

		public static double 医生打怪距离;

		public static double 弓箭手打怪距离;

		public static double 其他职业打怪距离;

		public static double 经验提高倍数;

		public static int 高倍经验开始时间;

		public static int 高倍经验结束时间;

		public static double 天关经验提高百分比基数;

		public static int 天关物品爆率提高基数;

		public static double 天关经验提高百分比递增;

		public static int 天关物品爆率提高递增;

		public static int wg36;

		public static int wg37;

		public static int wg38;

		public static int wg39;

		public static int wg40;

		public static int wg35;

		public static int wg34;

		public static int wg33;

		public static int wg32;

		public static int wg31;

		public static int wg30;

		public static int wg29;

		public static int wg28;

		public static int wg27;

		public static int wg26;

		public static int wg25;

		public static int wf100;

		public static int wf95;

		public static int wf90;

		public static int wf85;

		public static int wf80;

		public static int wf78;

		public static int wf76;

		public static int wf74;

		public static int wf72;

		public static int wf70;

		public static int wf68;

		public static int int_2;

		public static int int_3;

		public static int int_4;

		public static int int_5;

		public static int int_6;

		public static int int_7;

		public static int int_8;

		public static int int_9;

		public static int int_10;

		public static int int_11;

		public static int int_12;

		public static int int_13;

		public static int 装备提真消耗;

		public static int 装备提真数量;

		public static int 门战奖励物品ID;

		public static int 修炼之地是否开启;

		public static int 修炼之地开启ID;

		public static double 队伍满人经验加成;

		public static string 随机BOSS出现时间表;

		public static int 是否开启锁人攻击检测;

		public static int 锁人攻击次数上限;

		public static int 锁人攻击检测操作;

		public static int 占卜费用;

		public static string ipaddress;

		public static Dictionary<int, 制作物品类> 制作物品列表;

		public static Dictionary<int, 制药物品类> 制药物品列表;

		public static string 进入传书内容;

		public static string 进入传书发送人;

		public static AtServerConnect ycServerConnect;

		public static string 贡献元宝命令;

		public static string[] 门派第一称号奖励;

		public static string[] 门派第二称号奖励;

		public static string[] 门派第三称号奖励;

		public static string[] 玫瑰第一名奖励;

		public static string[] 玫瑰第二名奖励;

		public static string[] 玫瑰第三名奖励;

		public static string[] 玫瑰第四名奖励;

		public static string[] 玫瑰第五名奖励;

		public static string 分区编号;

		public static Class_TLC 攻城;

		public static object 地面物品Lock;

		public static object 开箱Lock;

		public static Dictionary<int, double> lever;

		public static Dictionary<int, double> Wxlever;

		public static Dictionary<int, 公告类> 公告;

		public static Dictionary<int, 等级奖励类> 等级奖励;

		public static Dictionary<int, 气功加成属性> 气功加成;

		public static Dictionary<int, 物品兑换类> 物品兑换;

		public static Dictionary<int, 物品回收类> 物品回收数据;

		public static ThreadSafeDictionary<long, 地面物品类> ItmeTeM;

		public static Dictionary<int, MonSterClss> MonSter;

		public static Dictionary<int, ItmeClass> Itme;

		public static Dictionary<int, 武功类> TBL_KONGFU;

		public static Dictionary<int, 组队Class> W组队;

		public static Dictionary<int, BbgSellClass> 百宝阁数据;

		public static 帮派战_血战 血战;

		public static 帮派战_门战 帮战;

		public static List<ShopClass> Shop;

		public static List<检查物品类> 物品检查;

		public static List<KillClass> Kill;

		public static List<DropClass> Drop;

		public static List<DropClass> Drop_GS;

		public static List<DropClass> BossDrop;

		public static List<OpenClass> Open;

		public static List<MoveClass> Mover;

		public static List<坐标Class> Move;

		public static List<ItemSellClass> 套装数据;

		public static EventClass eventClass_0;

		public static 仙魔战循环公告 仙魔战公告;

		public static string 势力战奖励属性;

		public static string 势力战奖励物品;

		public static ThreadSafeDictionary<int, Players> allPVPChars;

		public static List<坐标Class> 对练区;

		public static List<坐标Class> 势力战区域;

		public static List<坐标Class> 帮战区;

		public static EvePVPClass EVEPVP;

		public static List<int> BOSSListTime;

		public static int Log;

		public static int 验证服务器log;

		public static int jllog;

		public static ScriptClass 脚本;

		public static Connect conn;

		public static int 每次消耗的数量;

		public static int 每次再造消耗设置;

		public static int 平砍间隔时间;

		public static double 强化一合成率;

		public static double 强化二合成率;

		public static double 强化三合成率;

		public static double 强化四合成率;

		public static double 强化五合成率;

		public static double 强化六合成率;

		public static double 强化七合成率;

		public static double 强化八合成率;

		public static double 强化九合成率;

		public static double 强化十合成率;

		public static double 强化十一合成率;

		public static double 强化十二合成率;

		public static double 强化十三合成率;

		public static double 强化十四合成率;

		public static double 强化十五合成率;

		public static double 至尊取玉强11;

		public static double 至尊取玉强12;

		public static double 至尊取玉强13;

		public static double 至尊取玉强14;

		public static double 至尊取玉强15;

		public static string[] 至高无上称号奖励;

		public static string[] 举世无双称号奖励;

		public static string[] 雄霸天下称号奖励;

		public static string[] 孤胆英雄称号奖励;

		public static string[] 英雄豪杰称号奖励;

		public static int 武器8阶段添加攻击;

		public static int 武器9阶段添加攻击;

		public static int 武器10阶段添加攻击;

		public static int 武器11阶段添加攻击;

		public static int 武器12阶段添加攻击;

		public static int 武器13阶段添加攻击;

		public static int 武器14阶段添加攻击;

		public static int 武器15阶段添加攻击;

		public static int 衣服8阶段添加防御;

		public static int 衣服9阶段添加防御;

		public static int 衣服10阶段添加防御;

		public static int 衣服11阶段添加防御;

		public static int 衣服12阶段添加防御;

		public static int 衣服13阶段添加防御;

		public static int 衣服14阶段添加防御;

		public static int 衣服15阶段添加防御;

		public static int 护手8阶段添加防御;

		public static int 护手9阶段添加防御;

		public static int 护手10阶段添加防御;

		public static int 护手11阶段添加防御;

		public static int 护手12阶段添加防御;

		public static int 护手13阶段添加防御;

		public static int 护手14阶段添加防御;

		public static int 护手15阶段添加防御;

		public static int 鞋子8阶段添加防御;

		public static int 鞋子9阶段添加防御;

		public static int 鞋子10阶段添加防御;

		public static int 鞋子11阶段添加防御;

		public static int 鞋子12阶段添加防御;

		public static int 鞋子13阶段添加防御;

		public static int 鞋子14阶段添加防御;

		public static int 鞋子15阶段添加防御;

		public static int 内甲8阶段添加防御;

		public static int 内甲9阶段添加防御;

		public static int 内甲10阶段添加防御;

		public static int 内甲11阶段添加防御;

		public static int 内甲12阶段添加防御;

		public static int 内甲13阶段添加防御;

		public static int 内甲14阶段添加防御;

		public static int 内甲15阶段添加防御;

		public static string 红色提示内容;

		public static string 赤色提示内容;

		public static string 橙色提示内容;

		public static string 绿色提示内容;

		public static string 蓝色提示内容;

		public static string 深蓝提示内容;

		public static string 紫色提示内容;

		public static string 八彩红色提示内容;

		public static string 八彩赤色提示内容;

		public static string 八彩橙色提示内容;

		public static string 八彩绿色提示内容;

		public static string 八彩蓝色提示内容;

		public static string 八彩深蓝提示内容;

		public static string 八彩紫色提示内容;

		public static string 八彩浅紫色提示内容;

		public static int 八彩提示是否开启;

		public static int 上线属性提示开关;

		public static int 是否开启实时坐标Display;

		public static int 实时检测距离;

		public static float 普通走;

		public static float 轻功一;

		public static float 轻功二;

		public static float 轻功三;

		public static int 实时Move时间;

		public static float 宠物普通走;

		public static float 韩轻功一;

		public static float 韩轻功二;

		public static float 韩轻功三;

		public static float 韩轻功四;

		public static bool 停止服务器;

		[SecureCallbackMethod]
		public void clear()
		{
			wg40 = 0;
			wg39 = 0;
			wg38 = 0;
			wg37 = 0;
			wg36 = 0;
			wg35 = 0;
			wg34 = 0;
			wg33 = 0;
			wg32 = 0;
			wg31 = 0;
			wg30 = 0;
			wg29 = 0;
			wg28 = 0;
			wg27 = 0;
			wg26 = 0;
			wg25 = 0;
			wf100 = 0;
			wf95 = 0;
			wf90 = 0;
			wf85 = 0;
			wf80 = 0;
			wf78 = 0;
			wf76 = 0;
			wf74 = 0;
			wf72 = 0;
			wf70 = 0;
			wf68 = 0;
			int_2 = 0;
			int_3 = 0;
			int_4 = 0;
			int_5 = 0;
			int_6 = 0;
			int_7 = 0;
			int_8 = 0;
			int_9 = 0;
			int_10 = 0;
			int_11 = 0;
			int_12 = 0;
			int_13 = 0;
		}

		public static void 更新所有排行数据()
		{
			int num;
			num = 14;
			try
			{
				DataTable dataTable;
				dataTable = null;
				DataTable dataTable2;
				dataTable2 = null;
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				势力战排行数据.Clear();
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable("SELECT  top  20  *  FROM TBL_荣誉系统  where  FLD_类型  =  1  Order  By  FLD_分数  Desc");
				if (dBToDataTable != null && dBToDataTable.Rows.Count != 0)
				{
					for (num2 = 0; num2 < dBToDataTable.Rows.Count; num2++)
					{
						Dictionary<int, 荣誉Class> dictionary;
						dictionary = 势力战排行数据;
						int key;
						key = num2;
						荣誉Class 荣誉Class;
						荣誉Class = new 荣誉Class();
						荣誉Class.人物名 = dBToDataTable.Rows[num2]["FLD_人物名"].ToString();
						荣誉Class.帮派 = dBToDataTable.Rows[num2]["FLD_帮派"].ToString();
						荣誉Class.职业 = (int)dBToDataTable.Rows[num2]["FLD_职业"];
						荣誉Class.势力 = (int)dBToDataTable.Rows[num2]["FLD_势力"];
						荣誉Class.等级 = (int)dBToDataTable.Rows[num2]["FLD_等级"];
						荣誉Class.分数 = (int)dBToDataTable.Rows[num2]["FLD_分数"];
						荣誉Class.类型 = 1;
						dictionary.Add(key, 荣誉Class);
					}
				}
				dBToDataTable.Dispose();
				武林血战排行数据.Clear();
				dataTable = DBA.GetDBToDataTable("SELECT  top  20  *  FROM  TBL_荣誉系统  where  FLD_类型  =  2  Order  By  FLD_分数  Desc");
				if (dataTable != null && dataTable.Rows.Count != 0)
				{
					for (num3 = 0; num3 < dataTable.Rows.Count; num3++)
					{
						Dictionary<int, 荣誉Class> dictionary2;
						dictionary2 = 武林血战排行数据;
						int key2;
						key2 = num3;
						荣誉Class 荣誉Class2;
						荣誉Class2 = new 荣誉Class();
						荣誉Class2.人物名 = dataTable.Rows[num3]["FLD_人物名"].ToString();
						荣誉Class2.帮派 = dataTable.Rows[num3]["FLD_帮派"].ToString();
						荣誉Class2.职业 = (int)dataTable.Rows[num3]["FLD_职业"];
						荣誉Class2.势力 = (int)dataTable.Rows[num3]["FLD_势力"];
						荣誉Class2.等级 = (int)dataTable.Rows[num3]["FLD_等级"];
						荣誉Class2.分数 = (int)dataTable.Rows[num3]["FLD_分数"];
						荣誉Class2.类型 = 2;
						dictionary2.Add(key2, 荣誉Class2);
					}
				}
				dataTable.Dispose();
				帮派排行数据.Clear();
				dataTable2 = DBA.GetDBToDataTable("SELECT  top  20  *  FROM  TBL_荣誉系统  where  FLD_类型  =  3  Order  By  FLD_分数  Desc");
				if (dataTable2 != null && dataTable2.Rows.Count != 0)
				{
					for (num4 = 0; num4 < dataTable2.Rows.Count; num4++)
					{
						Dictionary<int, 荣誉Class> dictionary3;
						dictionary3 = 帮派排行数据;
						int key3;
						key3 = num4;
						荣誉Class 荣誉Class3;
						荣誉Class3 = new 荣誉Class();
						荣誉Class3.帮派 = dataTable2.Rows[num4]["FLD_帮派"].ToString();
						荣誉Class3.帮派门主 = dataTable2.Rows[num4]["FLD_帮派门主"].ToString();
						荣誉Class3.职业 = (int)dataTable2.Rows[num4]["FLD_职业"];
						荣誉Class3.势力 = (int)dataTable2.Rows[num4]["FLD_势力"];
						荣誉Class3.等级 = (int)dataTable2.Rows[num4]["FLD_等级"];
						荣誉Class3.分数 = (int)dataTable2.Rows[num4]["FLD_分数"];
						荣誉Class3.类型 = 3;
						dictionary3.Add(key3, 荣誉Class3);
					}
				}
				dataTable2.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "更新所有排行数据错误" + ex.Message);
			}
		}

		public static void 发送全服大武圣称号获得消息(string string_0, int int_0)
		{
			int num;
			num = 13;
			try
			{
				int num2;
				num2 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players;
				players = null;
				byte[] array;
				array = Converter.hexStringToByte("AA55BA0060000051B400010000000A000000BC17000000000000000000000000000000000000000000000000000033300000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				byte[] bytes;
				bytes = Encoding.Default.GetBytes(string_0);
				System.Buffer.BlockCopy(bytes, 0, array, 46, bytes.Length);
				num2 = 2;
				if (int_0 == 2)
				{
					num2 = 1;
					System.Buffer.BlockCopy(Buffer.GetBytes(6077), 0, array, 18, 2);
					num2 = 3;
				}
				enumerator = allConnectedChars.Values.GetEnumerator();
				num2 = 0;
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
						players = enumerator.Current;
						num2 = 4;
						if (players.Client != null)
						{
							num2 = 0;
							System.Buffer.BlockCopy(Buffer.GetBytes(players.UserSessionID), 0, array, 4, 2);
							players.Client.Send(array, array.Length);
							num2 = 5;
						}
					}
					num2 = 1;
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
				num2 = 4;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "World发送全服武勋称号获得消息数据出错![" + string_0 + "]" + ex.Message);
			}
		}

		public static void 发送全服武勋称号获得消息(string string_0, int int_0)
		{
			int num;
			num = 12;
			try
			{
				int num2;
				num2 = 0;
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				byte[] array;
				array = Converter.hexStringToByte("AA55C200E8040051B400010000000A00000064110000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				byte[] bytes;
				bytes = Encoding.Default.GetBytes(string_0);
				System.Buffer.BlockCopy(bytes, 0, array, 46, bytes.Length);
				num2 = 1;
				if (int_0 == 1)
				{
					num2 = 4;
					System.Buffer.BlockCopy(Buffer.GetBytes(4451), 0, array, 18, 2);
					num2 = 0;
				}
				enumerator = allConnectedChars.Values.GetEnumerator();
				num2 = 3;
				try
				{
					num2 = 0;
					while (true)
					{
						num2 = 5;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players = enumerator.Current;
						num2 = 6;
						if (players.Client != null)
						{
							num2 = 4;
							System.Buffer.BlockCopy(Buffer.GetBytes(players.UserSessionID), 0, array, 4, 2);
							players.Client.Send(array, array.Length);
							num2 = 2;
						}
					}
					num2 = 1;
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
				num2 = 2;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "World发送全服武勋称号获得消息数据出错![" + string_0 + "]" + ex.Message);
			}
		}

		public static double 查队伍职业(组队Class 组队Class_0, Players players_0)
		{
			int num;
			num = 0;
			num = 1;
			IEnumerator<Players> enumerator;
			enumerator = null;
			Players players;
			players = null;
			double num2;
			num2 = 0.0;
			if (组队Class_0.队员列表.Count != 8)
			{
				num = 4;
				return 0.0;
			}
			players = FindPlayerByName(组队Class_0.队长Name);
			num = 0;
			if (players != null)
			{
				num = 2;
				enumerator = 组队Class_0.队员列表.Values.GetEnumerator();
				num = 3;
				try
				{
					num = 0;
					while (true)
					{
						num = 6;
						if (!enumerator.MoveNext())
						{
							break;
						}
						Players current;
						current = enumerator.Current;
						num = 1;
						if (!players_0.Check_Radius_Player(700, players))
						{
							num = 2;
							num2 = 0.0;
							num = 5;
							return num2;
						}
					}
					num = 4;
					num = 3;
				}
				finally
				{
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
			return 队伍满人经验加成;
		}

		public static byte[] 封包转换(byte[] byte_0, int int_0, int int_1)
		{
			if (int_1 == 0)
			{
				byte[] array;
				array = new byte[int_0 + 1];
				System.Buffer.BlockCopy(byte_0, 0, array, 0, 4);
				System.Buffer.BlockCopy(byte_0, 4, array, 5, int_0 - 4);
				System.Buffer.BlockCopy(Buffer.GetBytes(byte_0[2] + 1), 0, array, 2, 2);
				System.Buffer.BlockCopy(Buffer.GetBytes(byte_0[8] + 1), 0, array, 9, 2);
				return array;
			}
			byte[] array2;
			array2 = new byte[int_0 - 1];
			System.Buffer.BlockCopy(byte_0, 0, array2, 0, 4);
			System.Buffer.BlockCopy(byte_0, 5, array2, 4, int_0 - 5);
			System.Buffer.BlockCopy(Buffer.GetBytes(array2.Length - 6), 0, array2, 2, 2);
			System.Buffer.BlockCopy(Buffer.GetBytes(array2.Length - 12), 0, array2, 8, 2);
			return array2;
		}

		public static int 计算玩家下注结果(int int_0, int int_1, int int_2)
		{
			int num;
			num = 14;
			int num2;
			num2 = 0;
			int num3;
			num3 = RNG.Next(0, 9) + int_0 + int_1;
			try
			{
				Players players;
				players = null;
				int num4;
				num4 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				Players players2;
				players2 = null;
				Players players3;
				players3 = null;
				int num5;
				num5 = 0;
				IEnumerator<Players> enumerator2;
				enumerator2 = null;
				Players players4;
				players4 = null;
				IEnumerator<Players> enumerator3;
				enumerator3 = null;
				Players players5;
				players5 = null;
				IEnumerator<Players> enumerator4;
				enumerator4 = null;
				IEnumerator<Players> enumerator5;
				enumerator5 = null;
				Players players6;
				players6 = null;
				Players players7;
				players7 = null;
				IEnumerator<Players> enumerator6;
				enumerator6 = null;
				int num6;
				num6 = 0;
				int num7;
				num7 = 0;
				int num8;
				num8 = 0;
				IEnumerator<Players> enumerator7;
				enumerator7 = allConnectedChars.Values.GetEnumerator();
				num2 = 22;
				try
				{
					num2 = 13;
					while (true)
					{
						num2 = 8;
						if (!enumerator7.MoveNext())
						{
							break;
						}
						players2 = enumerator7.Current;
						num2 = 11;
						if (players2.Client.挂机)
						{
							continue;
						}
						num2 = 4;
						num2 = 0;
						if (!players2.是否押注)
						{
							continue;
						}
						num2 = 12;
						num2 = 5;
						if (players2.押注专场代码 == int_2)
						{
							num2 = 2;
							num2 = 1;
							if (players2.押注单双 == "单")
							{
								num2 = 6;
								num7++;
								num2 = 9;
							}
							else
							{
								num8++;
								num2 = 7;
							}
						}
					}
					num2 = 3;
					num2 = 10;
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
							enumerator7.Dispose();
							num2 = 2;
							continue;
						default:
							if (enumerator7 != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 3;
				if (num3 % 2 == 0)
				{
					num2 = 4;
					num2 = 16;
					if (num8 != 0)
					{
						num2 = 23;
						num2 = 25;
						if (num7 != 0)
						{
							num2 = 10;
							num5 = (int)((double)(num7 * 允许玩家押注数量) * (1.0 - 场地佣金百分比) / (double)num8);
							enumerator2 = allConnectedChars.Values.GetEnumerator();
							num2 = 21;
							try
							{
								num2 = 11;
								while (true)
								{
									num2 = 3;
									if (!enumerator2.MoveNext())
									{
										break;
									}
									players3 = enumerator2.Current;
									num2 = 14;
									if (players3.Client.挂机)
									{
										continue;
									}
									num2 = 8;
									num2 = 9;
									if (!players3.是否押注)
									{
										continue;
									}
									num2 = 13;
									num2 = 1;
									if (players3.押注专场代码 == int_2)
									{
										num2 = 0;
										num2 = 5;
										if (players3.押注单双 == "双")
										{
											num2 = 4;
											players3.查百宝阁元宝数();
											players3.检察元宝数据(num5, 1);
											players3.保存元宝数据();
											players3.GameMessage("Xin chúc mừng, lần này con số là [gấp đôi] 。", 13, "GameMessage");
											RxjhClass.百宝记录(players3.Userid, players3.UserName, 0.0, "押注赢", 1, num5);
											num2 = 6;
										}
										else
										{
											players3.查百宝阁元宝数();
											players3.检察元宝数据(允许玩家押注数量, 0);
											players3.保存元宝数据();
											players3.GameMessage("Tôi thật may mắn, lần này là một con số [kép]。", 13, "GameMessage");
											RxjhClass.百宝记录(players3.Userid, players3.UserName, 0.0, "押注输", 1, 允许玩家押注数量);
											num2 = 12;
										}
										players3.押注单双 = string.Empty;
										players3.押注专场代码 = 0;
										players3.是否押注 = false;
										players3.元宝账户状态 = false;
										num2 = 7;
									}
								}
								num2 = 10;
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
										if (enumerator2 != null)
										{
											num2 = 2;
											continue;
										}
										break;
									case 2:
										enumerator2.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							goto IL_0cad;
						}
					}
					num2 = 0;
					if (num7 == 0)
					{
						num2 = 9;
						enumerator5 = allConnectedChars.Values.GetEnumerator();
						num2 = 18;
						try
						{
							num2 = 3;
							while (true)
							{
								num2 = 13;
								if (!enumerator5.MoveNext())
								{
									break;
								}
								players6 = enumerator5.Current;
								num2 = 4;
								if (players6.Client.挂机)
								{
									continue;
								}
								num2 = 8;
								num2 = 7;
								if (!players6.是否押注)
								{
									continue;
								}
								num2 = 5;
								num2 = 2;
								if (players6.押注专场代码 == int_2)
								{
									num2 = 10;
									num2 = 11;
									if (players6.押注单双 == "双")
									{
										num2 = 1;
										players6.查百宝阁元宝数();
										players6.检察元宝数据((int)((double)允许玩家押注数量 * 场地佣金百分比), 0);
										players6.保存元宝数据();
										players6.GameMessage("Vì không có ai trấn áp số [lẻ] trong trò chơi này, hệ thống sẽ trừ phí xử lý cho người chơi số [kép] " + (int)((double)允许玩家押注数量 * 场地佣金百分比) + "元宝！", 13, "GameMessage");
										RxjhClass.百宝记录(players6.Userid, players6.UserName, 0.0, "押注手续费", 1, (int)((double)允许玩家押注数量 * 场地佣金百分比));
										num2 = 0;
									}
									players6.押注单双 = string.Empty;
									players6.押注专场代码 = 0;
									players6.是否押注 = false;
									players6.元宝账户状态 = false;
									num2 = 9;
								}
							}
							num2 = 6;
							num2 = 12;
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
									if (enumerator5 != null)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									enumerator5.Dispose();
									num2 = 0;
									continue;
								}
								break;
							}
						}
					}
					else
					{
						num2 = 6;
						if (num8 == 0)
						{
							num2 = 2;
							enumerator3 = allConnectedChars.Values.GetEnumerator();
							num2 = 20;
							try
							{
								num2 = 2;
								while (true)
								{
									num2 = 0;
									if (!enumerator3.MoveNext())
									{
										break;
									}
									players4 = enumerator3.Current;
									num2 = 1;
									if (players4.Client.挂机)
									{
										continue;
									}
									num2 = 13;
									num2 = 3;
									if (!players4.是否押注)
									{
										continue;
									}
									num2 = 4;
									num2 = 10;
									if (players4.押注专场代码 == int_2)
									{
										num2 = 11;
										num2 = 6;
										if (players4.押注单双 == "单")
										{
											num2 = 7;
											players4.查百宝阁元宝数();
											players4.检察元宝数据(允许玩家押注数量, 0);
											players4.保存元宝数据();
											players4.GameMessage("Tôi thật may mắn, lần này là một con số [kép] 。", 13, "GameMessage");
											RxjhClass.百宝记录(players4.Userid, players4.UserName, 0.0, "押注输", 1, 允许玩家押注数量);
											num2 = 8;
										}
										players4.押注单双 = string.Empty;
										players4.押注专场代码 = 0;
										players4.是否押注 = false;
										players4.元宝账户状态 = false;
										num2 = 12;
									}
								}
								num2 = 9;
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
										if (enumerator3 != null)
										{
											num2 = 1;
											continue;
										}
										break;
									case 1:
										enumerator3.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
						}
					}
				}
				else
				{
					num2 = 12;
					if (num7 != 0)
					{
						num2 = 11;
						num2 = 5;
						if (num8 != 0)
						{
							num2 = 13;
							num4 = (int)((double)(num8 * 允许玩家押注数量) * (1.0 - 场地佣金百分比) / (double)num7);
							enumerator = allConnectedChars.Values.GetEnumerator();
							num2 = 24;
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
									players = enumerator.Current;
									num2 = 13;
									if (players.Client.挂机)
									{
										continue;
									}
									num2 = 2;
									num2 = 6;
									if (!players.是否押注)
									{
										continue;
									}
									num2 = 10;
									num2 = 11;
									if (players.押注专场代码 == int_2)
									{
										num2 = 9;
										num2 = 14;
										if (players.押注单双 == "单")
										{
											num2 = 12;
											players.查百宝阁元宝数();
											players.检察元宝数据(num4, 1);
											players.保存元宝数据();
											players.GameMessage("Xin chúc mừng, lần này con số là [lẻ] 。", 13, "GameMessage");
											RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "押注赢", 1, num4);
											num2 = 8;
										}
										else
										{
											players.查百宝阁元宝数();
											players.检察元宝数据(允许玩家押注数量, 0);
											players.保存元宝数据();
											players.GameMessage("Tôi thật may mắn, lần này là một số [số ít]。", 13, "GameMessage");
											RxjhClass.百宝记录(players.Userid, players.UserName, 0.0, "押注输", 1, 允许玩家押注数量);
											num2 = 0;
										}
										players.押注单双 = string.Empty;
										players.押注专场代码 = 0;
										players.是否押注 = false;
										players.元宝账户状态 = false;
										num2 = 4;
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
							goto IL_0cad;
						}
					}
					num2 = 17;
					if (num8 == 0)
					{
						num2 = 1;
						enumerator4 = allConnectedChars.Values.GetEnumerator();
						num2 = 19;
						try
						{
							num2 = 0;
							while (true)
							{
								num2 = 2;
								if (!enumerator4.MoveNext())
								{
									break;
								}
								players5 = enumerator4.Current;
								num2 = 10;
								if (players5.Client.挂机)
								{
									continue;
								}
								num2 = 13;
								num2 = 7;
								if (!players5.是否押注)
								{
									continue;
								}
								num2 = 1;
								num2 = 11;
								if (players5.押注专场代码 == int_2)
								{
									num2 = 8;
									num2 = 5;
									if (players5.押注单双 == "单")
									{
										num2 = 6;
										players5.查百宝阁元宝数();
										players5.检察元宝数据((int)((double)允许玩家押注数量 * 场地佣金百分比), 0);
										players5.保存元宝数据();
										players5.GameMessage("Vì không có ai trấn áp số [kép] trong trò chơi này, hệ thống sẽ trừ phí xử lý cho người chơi số [lẻ] " + (int)((double)允许玩家押注数量 * 场地佣金百分比) + "元宝。", 13, "GameMessage");
										RxjhClass.百宝记录(players5.Userid, players5.UserName, 0.0, "押注手续费", 1, (int)((double)允许玩家押注数量 * 场地佣金百分比));
										num2 = 3;
									}
									players5.押注单双 = string.Empty;
									players5.押注专场代码 = 0;
									players5.是否押注 = false;
									players5.元宝账户状态 = false;
									num2 = 12;
								}
							}
							num2 = 9;
							num2 = 4;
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
									enumerator4.Dispose();
									num2 = 1;
									continue;
								default:
									if (enumerator4 != null)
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
					else
					{
						num2 = 15;
						if (num7 == 0)
						{
							num2 = 7;
							enumerator6 = allConnectedChars.Values.GetEnumerator();
							num2 = 14;
							try
							{
								num2 = 8;
								while (true)
								{
									num2 = 10;
									if (!enumerator6.MoveNext())
									{
										break;
									}
									players7 = enumerator6.Current;
									num2 = 2;
									if (players7.Client.挂机)
									{
										continue;
									}
									num2 = 13;
									num2 = 3;
									if (!players7.是否押注)
									{
										continue;
									}
									num2 = 9;
									num2 = 4;
									if (players7.押注专场代码 == int_2)
									{
										num2 = 0;
										num2 = 5;
										if (players7.押注单双 == "双")
										{
											num2 = 6;
											players7.查百宝阁元宝数();
											players7.检察元宝数据(允许玩家押注数量, 0);
											players7.保存元宝数据();
											players7.GameMessage("Tôi thật may mắn, lần này là một số [số ít]。", 13, "GameMessage");
											RxjhClass.百宝记录(players7.Userid, players7.UserName, 0.0, "押注输", 1, 允许玩家押注数量);
											num2 = 12;
										}
										players7.押注单双 = string.Empty;
										players7.押注专场代码 = 0;
										players7.是否押注 = false;
										players7.元宝账户状态 = false;
										num2 = 11;
									}
								}
								num2 = 1;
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
										enumerator6.Dispose();
										num2 = 2;
										continue;
									default:
										if (enumerator6 != null)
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
				}
				goto IL_0cad;
				IL_0cad:
				num6 = num3;
				num2 = 8;
				return num6;
			}
			catch
			{
				return num3;
			}
		}

		public static Players 检查玩家(string string_0)
		{
			IEnumerator<Players> enumerator;
			enumerator = allConnectedChars.Values.GetEnumerator();
			try
			{
				Players players;
				players = null;
				Players players2;
				players2 = null;
				while (enumerator.MoveNext())
				{
					players = enumerator.Current;
					if (Buffer.IsEquals(players.Userid, string_0))
					{
						return players;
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
			return null;
		}

		public static Players 检查玩家世界ID(int int_0)
		{
			Players value;
			if (allConnectedChars.TryGetValue(int_0, out value))
			{
				return value;
			}
			return null;
		}

		public static Players FindPlayerByName(string string_0)
		{
			IEnumerator<Players> enumerator;
			enumerator = allConnectedChars.Values.GetEnumerator();
			try
			{
				Players players;
				players = null;
				Players players2;
				players2 = null;
				while (enumerator.MoveNext())
				{
					players = enumerator.Current;
					if (players.UserName == string_0)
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

		public static void 发送公告(string string_0)
		{
			IEnumerator<Players> enumerator;
			enumerator = allConnectedChars.Values.GetEnumerator();
			try
			{
				Players players;
				players = null;
				while (enumerator.MoveNext())
				{
					players = enumerator.Current;
					if (!players.Client.挂机)
					{
						players.THONG_BA0_HE_THONG_Gg(string_0);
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

		public static void THONG_BA0_CHUYEN_KHAI_HE_THONG(string string_0)
		{
			IEnumerator<Players> enumerator;
			enumerator = allConnectedChars.Values.GetEnumerator();
			try
			{
				Players players;
				players = null;
				while (enumerator.MoveNext())
				{
					players = enumerator.Current;
					if (!players.Client.挂机)
					{
						players.THONG_BA0_CHUYEN_KHAI_HE_THONG(string_0);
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

		public static void Process狮子吼Queue()
		{
			int num;
			num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					狮子吼Class 狮子吼Class;
					狮子吼Class = (狮子吼Class)狮子吼List.Dequeue();
					发送狮子吼消息广播数据(狮子吼Class.FLD_INDEX, 狮子吼Class.UserName, 狮子吼Class.TxtId, 狮子吼Class.Txt);
					num = 0;
					continue;
				}
				}
				if (狮子吼List.Count > 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private int method_0(int int_0, int int_1)
		{
			int result;
			result = 0;
			using (Dictionary<int, 气功加成属性>.ValueCollection.Enumerator enumerator = 气功加成.Values.GetEnumerator())
			{
				气功加成属性 气功加成属性;
				气功加成属性 = null;
				while (enumerator.MoveNext())
				{
					气功加成属性 = enumerator.Current;
					if (气功加成属性.FLD_JOB == int_1 && 气功加成属性.FLD_INDEX == int_0)
					{
						result = 气功加成属性.FLD_PID;
					}
				}
				return result;
			}
		}

		public static void 发送狮子吼消息广播数据(int int_0, string string_0, int int_1, string string_1)
		{
			int num;
			num = 11;
			try
			{
				int num2;
				num2 = 0;
				byte[] array;
				array = Converter.hexStringToByte("AA55B6002D016600A800CC00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
				array[10] = 35;
				byte[] bytes;
				bytes = Encoding.Default.GetBytes(string_0);
				byte[] bytes2;
				bytes2 = Encoding.Default.GetBytes(string_1);
				System.Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				System.Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_0), 0, array, 4, 2);
				array[34] = (byte)int_1;
				IEnumerator<Players> enumerator;
				enumerator = allConnectedChars.Values.GetEnumerator();
				try
				{
					num2 = 3;
					Players players;
					players = null;
					while (true)
					{
						num2 = 0;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players = enumerator.Current;
						num2 = 8;
						if (players.Client != null)
						{
							num2 = 1;
							num2 = 6;
							if (!players.Client.挂机)
							{
								num2 = 5;
								players.Client.Send(array, array.Length);
								num2 = 4;
							}
						}
					}
					num2 = 7;
					num2 = 2;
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
			catch (Exception ex)
			{
				Form1.WriteLine(1, "World发送狮子吼消息广播数据出错![" + int_0 + "]-[" + string_0 + "]-[" + string_1 + "]" + ex.Message);
			}
		}

		public static void 发送全服狮子吼消息广播数据(int int_0, string string_0, int int_1, string string_1, int int_2, int int_3, int int_4)
		{
			int num;
			num = 3;
			try
			{
				int num2;
				num2 = 0;
				byte[] array;
				array = Converter.hexStringToByte("AA55B600E5026600A800260000000000000000000000000000000000000000000000560000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000065000000000000000000000055AA");
				array[10] = (byte)int_4;
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_2), 0, array, 169, 2);
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_3), 0, array, 174, 4);
				byte[] bytes;
				bytes = Encoding.Default.GetBytes(string_0);
				byte[] bytes2;
				bytes2 = Encoding.Default.GetBytes(string_1);
				System.Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
				System.Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
				System.Buffer.BlockCopy(BitConverter.GetBytes(int_0), 0, array, 4, 2);
				array[34] = (byte)int_1;
				IEnumerator<Players> enumerator;
				enumerator = allConnectedChars.Values.GetEnumerator();
				try
				{
					num2 = 3;
					Players players;
					players = null;
					while (true)
					{
						num2 = 0;
						if (!enumerator.MoveNext())
						{
							break;
						}
						players = enumerator.Current;
						num2 = 8;
						if (players.Client != null)
						{
							num2 = 1;
							num2 = 6;
							if (!players.Client.挂机)
							{
								num2 = 5;
								players.Client.Send(array, array.Length);
								num2 = 4;
							}
						}
					}
					num2 = 7;
					num2 = 2;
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
			catch (Exception ex)
			{
				Form1.WriteLine(1, "World发送狮子吼消息广播数据出错![" + int_0 + "]-[" + string_0 + "]-[" + string_1 + "]" + ex.Message);
			}
		}

		public static void 发送传音消息(int int_0, string string_0, string string_1, string string_2, int int_1, string string_3)
		{
			int num;
			num = 4;
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					do
					{
						if (enumerator.MoveNext())
						{
							players = enumerator.Current;
							continue;
						}
						return;
					}
					while (!Buffer.IsEquals(players.UserName, string_1));
					if (players.Config.传音 == 0)
					{
						players.GameMessage("Bạn có thông báo TRANSSION, vui lòng bật nút TRANSSION。", 50, "GameMessage");
					}
					else
					{
						players.发送传音消息(string_0, int_0, players, string_2, int_1);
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
			catch
			{
			}
		}

		public static void 发送帮派消息(string string_0, byte[] byte_0, int int_0)
		{
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						players = enumerator.Current;
						if (Buffer.IsEquals(players.TEN_BANG_DANG, string_0) && players.Client != null)
						{
							players.Client.Send(byte_0, int_0);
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
						case 0:
							break;
						default:
							if (enumerator != null)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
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

		public static int Add组队(组队Class 组队Class_0)
		{
			W组队Id++;
			W组队.Add(W组队Id, 组队Class_0);
			return W组队Id;
		}

		static World()
		{
			int num;
			num = 15;
			Debug = 0;
			转生命令 = "!trungsinh";
			离婚命令 = "!lyhon";
			普通走 = 3.15f;
			轻功一 = 4.15f;
			轻功二 = 5.15f;
			轻功三 = 6.15f;
			实时Move时间 = 100;
			宠物普通走 = 3.15f;
			韩轻功一 = 3.15f;
			韩轻功二 = 3.15f;
			韩轻功三 = 3.15f;
			韩轻功四 = 3.15f;
			停止服务器 = false;
			上线属性提示开关 = 0;
			异口同声是否开启 = 0;
			异口同声开启小时 = 0;
			异口同声开启分 = 0;
			异口同声开启秒 = 0;
			异口同声结束时间 = 0;
			异口同声活动是否开启 = 0;
			合成属性一合成率 = 50.0;
			合成属性二合成率 = 45.0;
			合成属性三合成率 = 25.0;
			合成属性四合成率 = 20.0;
			属性阶段一合成率 = 100.0;
			属性阶段二合成率 = 95.0;
			属性阶段三合成率 = 90.0;
			属性阶段四合成率 = 60.0;
			属性阶段五合成率 = 40.0;
			属性阶段六合成率 = 25.0;
			属性阶段七合成率 = 15.0;
			属性阶段八合成率 = 5.0;
			属性阶段九合成率 = 5.0;
			属性阶段十合成率 = 5.0;
			八彩提示是否开启 = 0;
			ServerVer = 2.0;
			ServerVerD = 0.0;
			ServerRegTime = string.Empty;
			Move速度 = new string[5];
			MainServer = 1;
			Droplog = false;
			ServerIDStart = 0;
			离线数量 = 0;
			Key = "192.168.0.4";
			Key2 = "192.168.0.4";
			Keyk = new AtapiDevice();
			AllItmelog = 1;
			是否开启共用银币市场 = 0;
			当前是否是银币线路 = 0;
			允许开店 = 0;
			允许交易 = 0;
			允许挂机 = 0;
			PK开关 = 0;
			连续快速攻击次数 = 1;
			连续攻击有效时间 = 1000;
			非法攻击外挂操作 = 0;
			AlWorldlog = true;
			Process = false;
			装备检测list = new Dictionary<int, 装备检测类>();
			list = new ThreadSafeDictionary<int, NetState>();
			普通气功ID = new List<int>();
			EventTop = new Dictionary<string, EventTopClass>();
			allConnectedChars = new ThreadSafeDictionary<int, Players>();
			禁言列表 = new Dictionary<string, string>();
			升天气功List = new Dictionary<int, 升天气功总类>();
			任务list = new Dictionary<int, 任务类>();
			Db = new Dictionary<string, DbClass>();
			m_Disposed = Queue.Synchronized(new Queue());
			SqlPool = Queue.Synchronized(new Queue());
			Map = new Dictionary<int, MapClass>();
			帮战list = new Dictionary<int, 帮战Class>();
			帮战Namelist = new Dictionary<int, 帮战Class>();
			Maplist = new Dictionary<int, string>();
			NpcList = new Dictionary<int, NpcClass>();
			婚礼list = new Dictionary<int, Wedding>();
			门派成员list = new Dictionary<int, 门派成员>();
			百宝阁属性物品类list = new Dictionary<int, 百宝阁类>();
			PVP装备 = new Dictionary<int, PVP类>();
			新门战进程 = 0;
			攻击时间间隔 = 1000;
			AtPort = 55980;
			龙赡殿是否在使用中 = false;
			华婚殿是否在使用中 = false;
			圣礼殿是否在使用中 = false;
			最大速度超出次数操作 = 0;
			三十秒内允许超出次数 = 0;
			周末武勋量 = 100000;
			二转每日武勋上限 = 0;
			三转每日武勋上限 = 0;
			四转每日武勋上限 = 0;
			五转每日武勋上限 = 0;
			六转每日武勋上限 = 0;
			七转每日武勋上限 = 0;
			八转每日武勋上限 = 0;
			九转每日武勋上限 = 0;
			十转每日武勋上限 = 0;
			一转经验百分比 = 0.0;
			二转经验百分比 = 0.0;
			三转经验百分比 = 0.0;
			四转经验百分比 = 0.0;
			五转经验百分比 = 0.0;
			六转经验百分比 = 0.0;
			七转经验百分比 = 0.0;
			八转经验百分比 = 0.0;
			九转经验百分比 = 0.0;
			十转经验百分比 = 0.0;
			Drop_Jl = new List<DropClass>();
			势力战掉线玩家 = new Dictionary<string, string>();
			势力战排行数据 = new Dictionary<int, 荣誉Class>();
			武林血战排行数据 = new Dictionary<int, 荣誉Class>();
			帮派排行数据 = new Dictionary<int, 荣誉Class>();
			门派排名数据 = new List<门派排名>();
			武功防御力控制 = 100.0;
			武功攻击力倍数 = 1.0;
			开启卡技能 = 1;
			卡技能等级 = 120;
			坐标刷新时间 = 3000;
			攻击时间控制 = 600;
			贡献元宝数 = 0;
			贡献元宝荣誉点 = 0;
			Script = 0;
			双倍经验等级上限 = 59;
			双倍金钱等级上限 = 59;
			双倍历练等级上限 = 59;
			双倍暴率等级上限 = 59;
			双倍等级上限倍数 = 2.0;
			限制最高级别 = 180;
			发包单个物品大小 = 96;
			数据库单个物品大小 = 73;
			物品属性大小 = 56;
			升天技能等级加成 = 3;
			外挂PK时间 = 0;
			外挂打怪时间 = 1000;
			AutGC = 0;
			locklist = 0.0;
			locklist2 = 0.0;
			locklist3 = new List<object>();
			每次狮吼功消耗元宝 = 20;
			允许多开数量 = 2;
			是否开启门战系统 = 0;
			申请门战需要元宝 = 0;
			门战系统开启时 = 0;
			门战系统开启分 = 0;
			门战系统开启秒 = 0;
			胜利帮派ID = 0;
			每次分解消耗元宝数 = 10;
			游戏登陆端口最大连接数 = 20;
			游戏登陆端口最大连接时间数 = 1000;
			查非法物品 = 0;
			查非法物品操作 = 3;
			查绑定非法物品 = false;
			物品最高攻击值 = 0;
			物品最高防御值 = 0;
			物品最高生命值 = 0;
			物品最高内功值 = 0;
			物品最高命中值 = 0;
			物品最高回避值 = 0;
			物品最高武功值 = 0;
			物品最高气功值 = 0;
			物品最高合成值 = 0;
			物品最高附魂值 = 0;
			物品最高武防值 = 0;
			组队级别限制 = 15;
			心跳检测开关 = 0;
			心跳检测操作 = 0;
			心跳检测时间阀值 = 10000;
			心跳检测时长 = 0;
			安全模式消耗元宝 = 0;
			是否开启新手上线设置 = 0;
			上线等级 = 0;
			银票兑换元宝 = 0;
			是否开启银票兑换元宝 = 0;
			上线送礼包套装 = 0;
			获得经验等级差 = 15;
			Move间隔时间 = 600;
			是否开启装备加解锁功能 = 0;
			装备加锁消耗元宝 = 0;
			装备解锁消耗元宝 = 0;
			是否开启挂机奖励 = 0;
			挂机奖励时间周期 = 0;
			挂机奖励元宝 = 0;
			VIP挂机奖励元宝 = 0;
			挂机奖励金钱 = 0;
			挂机奖励武勋 = 50;
			挂机消除善恶 = 150;
			挂机消除宠物忠诚度 = 0;
			挂机奖励要求等级 = 0;
			挂机双倍区域BOSS = "";
			双倍区域BOSS是否开启 = false;
			挂机双倍时间段 = "20;22";
			购买武勋装备消耗武勋 = 1000;
			是否支持扩展物品属性位数 = 0;
			安全挂机时间 = 0;
			挂机奖励赠品元宝 = 0;
			灵宠进化率 = 0.0;
			灵宠强化率 = 0.0;
			道具强化概率 = 0.0;
			武器PK掉耐久度 = 0;
			防具PK掉耐久度 = 0;
			刀PK伤害参数 = 0.0;
			剑PK伤害参数 = 0.0;
			枪PK伤害参数 = 0.0;
			弓PK伤害参数 = 0.0;
			医PK伤害参数 = 0.0;
			刺PK伤害参数 = 0.0;
			乐PK伤害参数 = 0.0;
			韩PK伤害参数 = 0.0;
			谭PK伤害参数 = 0.0;
			拳PK伤害参数 = 0.0;
			梅PK伤害参数 = 0.0;
			卢PK伤害参数 = 0.0;
			单次交易元宝数量上限 = 0;
			帐号总元宝上限 = 0;
			元宝检测操作 = 0;
			是否开启武勋系统 = 0;
			PK等级差 = 20;
			武勋保护等级 = 80;
			死亡减少武勋数量 = "0;0;0;0;0;0";
			系统回收数量 = "0;0;0;0;0;0";
			武勋回收百分比 = 0.3;
			物品记录 = 0;
			登陆记录 = 0;
			掉落记录 = 0;
			商店记录 = 0;
			药品记录 = 0;
			合成记录 = 0;
			记录保存天数 = 30;
			封IP = true;
			BipList = new List<IPAddress>();
			自动连接时间 = 10;
			VersionVerification时间 = 10000;
			主Socket = false;
			SocketState = "Stoped";
			自动开启连接 = true;
			允许最大连接数 = 100;
			断开连接 = true;
			加入过滤列表 = true;
			关闭连接 = true;
			世界时间 = 0;
			W组队Id = 1;
			int_0 = 3;
			int_1 = 0;
			jlMsg = 0;
			week = (int)DateTime.Now.DayOfWeek;
			CHINH_PHAI_DANG_KY_TLC_TRUOC = 0;
			是否允许快速攻击 = 1;
			是否开启四神系统 = 0;
			外挂检测操作 = 0;
			势力战进程 = 0;
			势力战时间 = 0;
			势力战正分数 = 0;
			势力战邪分数 = 0;
			势力战正人数 = 0;
			势力战邪人数 = 0;
			势力战是否开启 = 0;
			势力战开启小时 = 0;
			势力战开启分 = 0;
			势力战开启秒 = 0;
			势力战时长 = 30;
			势力战预备时间 = 5;
			第一名奖励元宝 = 0;
			势力战奖励类型 = 0;
			势力战奖励数量 = 500;
			势力战奖励套装 = 0;
			势力战随机奖励盒子ID = 0;
			是否开启对练场赌元宝 = 0;
			允许玩家押注数量 = 100;
			场地有效范围 = 60f;
			进场最低费用 = 100;
			场地佣金百分比 = 0.2;
			允许逃跑次数 = 10;
			分数扣完扣除元宝 = 10;
			分数扣完扣除金钱 = 10000;
			Eve90进程 = 0;
			Eve90时间 = 0;
			evePlayers = new ThreadSafeDictionary<int, Players>();
			isvip = false;
			元宝合成 = 5;
			最大钱数 = 20000000000L;
			发送速度 = 0.0;
			广播发送速度 = 0.0;
			接收速度 = 0.0;
			经验倍数 = 100;
			吸魂机率 = 70;
			钱倍数 = 580;
			历练倍数 = 80;
			升天历练倍数 = 80.0;
			暴率 = 800;
			合成率 = 0.0;
			强化率 = 0.0;
			赋予属性率 = 0.0;
			附魂率 = 0.0;
			首饰加工率 = 0.0;
			披风强化率 = 0.0;
			装备升级率 = 0.0;
			首饰升级率 = 0.0;
			百宝阁地址 = "http://bbg.xwwl.net/login.aspx?server=1";
			百宝阁服务器IP = "127.0.0.1";
			百宝阁服务器端口 = 9001;
			帐号验证服务器IP = "127.0.0.1";
			帐号验证服务器端口 = 55970;
			游戏服务器端口 = 13001;
			游戏服务器端口1 = 13001;
			游戏服务器端口2 = 13001;
			游戏服务器端口3 = 13001;
			转发器网关服务端口 = 50020;
			vip线 = 0;
			最大在线 = 100;
			服务器组ID = 1;
			服务器ID = 0;
			服务器名 = "Ðâìu trýõÌng saìng taòo";
			进入公告 = "aaaaaaaaaaaaaaaaaaaaaaaa";
			KeykF = new AtapiDevice();
			狮子吼ID = 0;
			狮子吼List = Queue.Synchronized(new Queue());
			攻城战list = new Dictionary<int, 攻城战>();
			申请攻城人物列表 = new List<Players>();
			攻城数据list = new Dictionary<int, 攻城数据>();
			天魔神宫雕像是否死亡 = 0;
			天魔神宫大门是否死亡 = 0;
			攻城战进程 = 0;
			攻城时间 = 30;
			攻城战是否开启 = 0;
			攻城战开启小时 = 0;
			攻城战开启分 = 0;
			攻城战开启秒 = 0;
			狮子吼最大数 = 100;
			是否加密 = 1;
			加密密钥 = "CCDA2343677C3790";
			g_cur_key = new byte[8]
			{
				204,
				218,
				35,
				67,
				103,
				124,
				55,
				144
			};
			是否加密2 = 0;
			封包封号 = 0;
			组队等级限制 = 10;
			Vip上线公告 = 0;
			Vip上线公告内容 = "NgýõÌi chõi {0} VIP chaÌo moòi ngýõÌi！";
			普通上线公告 = 0;
			普通上线公告内容 = "NgýõÌi chõi {0} chaÌo moòi ngýõÌi！";
			VIP地图 = string.Empty;
			地图锁定 = string.Empty;
			SqlJl = string.Empty;
			元宝检测 = 0;
			装备最大数 = 36;
			自动存档 = 1;
			至尊强化率 = 0.0;
			灵宠强化总概率 = "20;180";
			灵宠强化一阶段概率 = 1.1;
			灵宠强化二阶段概率 = 1.1;
			灵宠强化三阶段概率 = 1.1;
			灵宠强化四阶段概率 = 1.1;
			灵宠强化五阶段概率 = 1.1;
			灵宠强化六阶段概率 = 1.1;
			灵宠强化七阶段概率 = 1.1;
			王龙的金币 = 0L;
			是否开放九泉地图 = 1.0;
			九泉金币比率 = 0.8;
			其他地图金币比率 = 0.8;
			王龙地图ID = 0;
			文件MD5 = string.Empty;
			再造金刚石攻击 = string.Empty;
			再造金刚石追伤 = string.Empty;
			再造金刚石武功 = string.Empty;
			再造金刚石命中 = string.Empty;
			再造金刚石生命 = string.Empty;
			再造寒玉石防御 = string.Empty;
			再造寒玉石回避 = string.Empty;
			再造寒玉石生命 = string.Empty;
			再造寒玉石内功 = string.Empty;
			再造寒玉石武防 = string.Empty;
			武功防降低百分比 = 0.925;
			武功攻击力百分比 = 0.01;
			攻减防加乘 = 1.5;
			武功减武防加乘 = 1.3;
			是否开启死亡掉经验 = 0;
			VIP经验增加百分比 = 0.0;
			VIP历练增加百分比 = 0.0;
			VIP金钱增加百分比 = 0.0;
			经验获得降低百分比 = 0.0;
			金钱获得降低百分比 = 0.0;
			历练获得降低百分比 = 0.0;
			VIP合成率增加百分比 = 0.0;
			医生PK距离 = 50.0;
			弓箭手PK距离 = 60.0;
			其他职业PK距离 = 40.0;
			医生打怪距离 = 50.0;
			弓箭手打怪距离 = 60.0;
			其他职业打怪距离 = 40.0;
			经验提高倍数 = 0.0;
			高倍经验开始时间 = 20;
			高倍经验结束时间 = 22;
			天关经验提高百分比基数 = 0.0;
			天关物品爆率提高基数 = 0;
			天关经验提高百分比递增 = 0.0;
			天关物品爆率提高递增 = 0;
			wg36 = 0;
			wg37 = 0;
			wg38 = 0;
			wg39 = 0;
			wg40 = 0;
			wg35 = 0;
			wg34 = 0;
			wg33 = 0;
			wg32 = 0;
			wg31 = 0;
			wg30 = 0;
			wg29 = 0;
			wg28 = 0;
			wg27 = 0;
			wg26 = 0;
			wg25 = 0;
			wf100 = 0;
			wf95 = 0;
			wf90 = 0;
			wf85 = 0;
			wf80 = 0;
			wf78 = 0;
			wf76 = 0;
			wf74 = 0;
			wf72 = 0;
			wf70 = 0;
			wf68 = 0;
			int_2 = 0;
			int_3 = 0;
			int_4 = 0;
			int_5 = 0;
			int_6 = 0;
			int_7 = 0;
			int_8 = 0;
			int_9 = 0;
			int_10 = 0;
			int_11 = 0;
			int_12 = 0;
			int_13 = 0;
			装备提真消耗 = 0;
			装备提真数量 = 0;
			门战奖励物品ID = 0;
			修炼之地是否开启 = 0;
			修炼之地开启ID = 0;
			队伍满人经验加成 = 0.2;
			随机BOSS出现时间表 = string.Empty;
			是否开启锁人攻击检测 = 0;
			锁人攻击次数上限 = 10;
			锁人攻击检测操作 = 0;
			占卜费用 = 1;
			ipaddress = Hasher.GetIP();
			制作物品列表 = new Dictionary<int, 制作物品类>();
			制药物品列表 = new Dictionary<int, 制药物品类>();
			进入传书内容 = "Chào mừng bạn đến với [{0}] Sáng tạo 19.0 Imitation Official, máy chủ này ổn định lâu dài, công bằng và công bằng, bạn là người đáng tin cậy !";
			进入传书发送人 = "Đấu trường sáng tạo 2";
			平砍间隔时间 = 1000;
			强化一合成率 = 100.0;
			强化二合成率 = 90.0;
			强化三合成率 = 80.0;
			强化四合成率 = 70.0;
			强化五合成率 = 60.0;
			强化六合成率 = 50.0;
			强化七合成率 = 40.0;
			强化八合成率 = 30.0;
			强化九合成率 = 20.0;
			强化十合成率 = 10.0;
			强化十一合成率 = 5.0;
			强化十二合成率 = 5.0;
			强化十三合成率 = 5.0;
			强化十四合成率 = 5.0;
			强化十五合成率 = 5.0;
			至尊取玉强11 = 0.0;
			至尊取玉强12 = 0.0;
			至尊取玉强13 = 0.0;
			至尊取玉强14 = 0.0;
			至尊取玉强15 = 0.0;
			武器8阶段添加攻击 = 0;
			武器9阶段添加攻击 = 0;
			武器10阶段添加攻击 = 0;
			武器11阶段添加攻击 = 0;
			武器12阶段添加攻击 = 0;
			武器13阶段添加攻击 = 0;
			武器14阶段添加攻击 = 0;
			武器15阶段添加攻击 = 0;
			衣服8阶段添加防御 = 0;
			衣服9阶段添加防御 = 0;
			衣服10阶段添加防御 = 0;
			衣服11阶段添加防御 = 0;
			衣服12阶段添加防御 = 0;
			衣服13阶段添加防御 = 0;
			衣服14阶段添加防御 = 0;
			衣服15阶段添加防御 = 0;
			护手8阶段添加防御 = 0;
			护手9阶段添加防御 = 0;
			护手10阶段添加防御 = 0;
			护手11阶段添加防御 = 0;
			护手12阶段添加防御 = 0;
			护手13阶段添加防御 = 0;
			护手14阶段添加防御 = 0;
			护手15阶段添加防御 = 0;
			鞋子8阶段添加防御 = 0;
			鞋子9阶段添加防御 = 0;
			鞋子10阶段添加防御 = 0;
			鞋子11阶段添加防御 = 0;
			鞋子12阶段添加防御 = 0;
			鞋子13阶段添加防御 = 0;
			鞋子14阶段添加防御 = 0;
			鞋子15阶段添加防御 = 0;
			内甲8阶段添加防御 = 0;
			内甲9阶段添加防御 = 0;
			内甲10阶段添加防御 = 0;
			内甲11阶段添加防御 = 0;
			内甲12阶段添加防御 = 0;
			内甲13阶段添加防御 = 0;
			内甲14阶段添加防御 = 0;
			内甲15阶段添加防御 = 0;
			文本兑换 = new Dictionary<string, 文本兑换类>();
			try
			{
				Kill = new List<KillClass>();
				帮战Namelist = new Dictionary<int, 帮战Class>();
				allPVPChars = new ThreadSafeDictionary<int, Players>();
				W组队 = new Dictionary<int, 组队Class>();
				公告 = new Dictionary<int, 公告类>();
				等级奖励 = new Dictionary<int, 等级奖励类>();
				气功加成 = new Dictionary<int, 气功加成属性>();
				物品兑换 = new Dictionary<int, 物品兑换类>();
				物品回收数据 = new Dictionary<int, 物品回收类>();
				lever = new Dictionary<int, double>();
				Wxlever = new Dictionary<int, double>();
				Itme = new Dictionary<int, ItmeClass>();
				百宝阁数据 = new Dictionary<int, BbgSellClass>();
				ItmeTeM = new ThreadSafeDictionary<long, 地面物品类>();
				TBL_KONGFU = new Dictionary<int, 武功类>();
				MonSter = new Dictionary<int, MonSterClss>();
				物品检查 = new List<检查物品类>();
				BossDrop = new List<DropClass>();
				Drop = new List<DropClass>();
				Drop_GS = new List<DropClass>();
				Open = new List<OpenClass>();
				套装数据 = new List<ItemSellClass>();
				Shop = new List<ShopClass>();
				Mover = new List<MoveClass>();
				Move = new List<坐标Class>();
				对练区 = new List<坐标Class>();
				BOSSListTime = new List<int>();
				势力战区域 = new List<坐标Class>();
				帮战区 = new List<坐标Class>();
				开箱Lock = new object();
				Keyk.CpuID = Hasher.GetCpuID();
				Keyk.DriveID = Hasher.GetDriveID("C");
				Keyk.IP = Hasher.GetIP();
				Keyk.Mac = Hasher.GetMac();
				isvip = false;
				地面物品Lock = new object();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "系统错误:World" + ex);
				Environment.Exit(0);
			}
		}

		private void method_1()
		{
			IEnumerator<Players> enumerator;
			enumerator = null;
			Players players;
			players = null;
			世界时间 = DateTime.Now.Hour * 3600 + DateTime.Now.Minute * 60 + DateTime.Now.Second;
			int num;
			num = 1;
			if (世界时间 >= 19200)
			{
				num = 3;
				世界时间 = 0;
				num = 2;
			}
			enumerator = allConnectedChars.Values.GetEnumerator();
			num = 0;
			try
			{
				num = 8;
				int num2;
				num2 = 8;
				while (true)
				{
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_0086:
						num = 2;
						num2 = 2;
						bool flag2;
						flag2 = true;
						bool flag5;
						flag5 = true;
						while (true)
						{
							IL_0095:
							if (enumerator.MoveNext())
							{
								players = enumerator.Current;
								num = 6;
								num2 = 6;
								while (players.神女异常状态.ContainsKey(46))
								{
									num = 1;
									num2 = 1;
									bool flag3;
									flag3 = true;
									bool flag6;
									flag6 = true;
									while (true)
									{
										IL_00c6:
										num = 0;
										num2 = 0;
										while (true)
										{
											switch ((players.人物_HP <= 0) ? 4 : 7)
											{
											case 9:
												return;
											case 2:
												goto IL_0095;
											case 1:
												goto IL_00c6;
											case 4:
												players.人物_HP = 0;
												num = 3;
												num2 = 3;
												break;
											case 7:
												if (players.人物_HP == players.人物最大_HP)
												{
													break;
												}
												num = 5;
												num2 = 5;
												goto case 5;
											case 5:
												num = 13;
												num2 = 13;
												goto case 13;
											case 13:
												if (players.人物_HP + 160 < players.人物最大_HP)
												{
													num = 12;
													num2 = 12;
													goto case 12;
												}
												players.人物_HP = players.人物最大_HP;
												num = 10;
												num2 = 10;
												goto case 10;
											case 12:
												players.人物_HP += 160;
												num = 11;
												num2 = 11;
												goto case 10;
											case 10:
											case 11:
												players.更新HP_MP_SP();
												num = 14;
												num2 = 14;
												break;
											case 0:
												continue;
											case 6:
												goto IL_01fe;
											case 15:
												goto IL_021f;
											}
											break;
										}
										break;
									}
									goto IL_0086;
									IL_01fe:;
								}
								break;
							}
							num = 15;
							num2 = 15;
							goto IL_021f;
							IL_021f:
							num = 9;
							num2 = 9;
							return;
						}
						break;
					}
				}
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
						if (enumerator != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						enumerator.Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
		}

		private void method_2()
		{
			int num;
			num = 16;
			int num6;
			num6 = 0;
			string[] array;
			array = null;
			Players players;
			players = null;
			IEnumerator<Players> enumerator;
			enumerator = null;
			DayOfWeek dayOfWeek;
			dayOfWeek = DayOfWeek.Sunday;
			IEnumerator<Players> enumerator2;
			enumerator2 = null;
			int num7;
			num7 = 0;
			IEnumerator<Players> enumerator3;
			enumerator3 = null;
			Players players2;
			players2 = null;
			IEnumerator<Players> enumerator4;
			enumerator4 = null;
			string[] array2;
			array2 = null;
			string[] array3;
			array3 = null;
			IEnumerator<Players> enumerator5;
			enumerator5 = null;
			IEnumerator<Players> enumerator6;
			enumerator6 = null;
			Players players3;
			players3 = null;
			int num8;
			num8 = 0;
			string[] array4;
			array4 = null;
			Players players4;
			players4 = null;
			Players players5;
			players5 = null;
			IEnumerator<Players> enumerator7;
			enumerator7 = null;
			Players players6;
			players6 = null;
			string[] array5;
			array5 = null;
			int num9;
			num9 = 0;
			int num10;
			num10 = DateTime.Now.Hour * 3600 + DateTime.Now.Minute * 60;
			世界时间 = num10 + DateTime.Now.Second;
			num6 = 109;
			if (世界时间 >= 19200)
			{
				num6 = 125;
				世界时间 = 0;
				num6 = 106;
			}
			enumerator5 = allConnectedChars.Values.GetEnumerator();
			num6 = 93;
			try
			{
				num6 = 0;
				while (true)
				{
					num6 = 3;
					if (!enumerator5.MoveNext())
					{
						break;
					}
					players4 = enumerator5.Current;
					num6 = 6;
					if (players4.人物Move中)
					{
						continue;
					}
					num6 = 14;
					num6 = 11;
					if (players4.神女异常状态.ContainsKey(48))
					{
						num6 = 7;
						players4.人物_HP -= (int)((double)players4.人物最大_HP * 0.03);
						num6 = 1;
						if (players4.人物_HP <= 0)
						{
							num6 = 4;
							players4.人物_HP = 1;
							num6 = 10;
						}
						players4.更新HP_MP_SP();
						num6 = 12;
					}
					num6 = 13;
					if (players4.神女异常状态.ContainsKey(49))
					{
						num6 = 8;
						players4.人物_HP -= (int)((double)players4.人物最大_HP * 0.05);
						num6 = 2;
						if (players4.人物_HP <= 0)
						{
							num6 = 17;
							players4.人物_HP = 1;
							num6 = 15;
						}
						players4.更新HP_MP_SP();
						num6 = 16;
					}
				}
				num6 = 5;
				num6 = 9;
			}
			finally
			{
				num6 = 1;
				while (true)
				{
					switch (num6)
					{
					case 0:
						break;
					default:
						if (enumerator5 != null)
						{
							num6 = 2;
							continue;
						}
						break;
					case 2:
						enumerator5.Dispose();
						num6 = 0;
						continue;
					}
					break;
				}
			}
			enumerator3 = allConnectedChars.Values.GetEnumerator();
			num6 = 168;
			try
			{
				num6 = 0;
				while (true)
				{
					num6 = 3;
					if (!enumerator3.MoveNext())
					{
						break;
					}
					Players current;
					current = enumerator3.Current;
					current.称号物品结束();
					num6 = 4;
				}
				num6 = 1;
				num6 = 2;
			}
			finally
			{
				num6 = 2;
				while (true)
				{
					switch (num6)
					{
					case 0:
						break;
					default:
						if (enumerator3 != null)
						{
							num6 = 1;
							continue;
						}
						break;
					case 1:
						enumerator3.Dispose();
						num6 = 0;
						continue;
					}
					break;
				}
			}
			num6 = 115;
			DateTime now;
			if (当前是否是银币线路 == 0)
			{
				num6 = 175;
				DateTime.Now.DayOfWeek.ToString();
				dayOfWeek = DateTime.Now.DayOfWeek;
				num6 = 141;
				if (!(dayOfWeek.ToString() == "Monday"))
				{
					num6 = 5;
					dayOfWeek = DateTime.Now.DayOfWeek;
					num6 = 85;
					if (!(dayOfWeek.ToString() == "Wednesday"))
					{
						num6 = 47;
						dayOfWeek = DateTime.Now.DayOfWeek;
						num6 = 183;
						if (!(dayOfWeek.ToString() == "Friday"))
						{
							goto IL_0655;
						}
						num6 = 18;
					}
				}
				now = DateTime.Now;
				num6 = 161;
				if (now.Hour == 10)
				{
					num6 = 87;
					now = DateTime.Now;
					num6 = 10;
					if (now.Minute == 55)
					{
						num6 = 36;
						now = DateTime.Now;
						num6 = 120;
						if (now.Second >= 1)
						{
							num6 = 15;
							num6 = 163;
							if (攻城 == null)
							{
								num6 = 26;
								攻城 = new Class_TLC();
								num6 = 8;
							}
						}
					}
				}
			}
			goto IL_0655;
			IL_043e:
			num6 = 33;
			if (当前是否是银币线路 == 0)
			{
				num6 = 48;
				num6 = 158;
				if (势力战是否开启 == 1)
				{
					num6 = 104;
					now = DateTime.Now;
					num6 = 166;
					if (now.Hour == 势力战开启小时)
					{
						num6 = 162;
						now = DateTime.Now;
						num6 = 152;
						if (now.Minute == 势力战开启分)
						{
							num6 = 81;
							now = DateTime.Now;
							num6 = 34;
							if (now.Second != 势力战开启秒)
							{
								num6 = 179;
								now = DateTime.Now;
								num6 = 178;
								if (now.Second != 势力战开启秒 + 1)
								{
									num6 = 180;
									now = DateTime.Now;
									num6 = 96;
									if (now.Second != 势力战开启秒 + 2)
									{
										goto IL_1403;
									}
									num6 = 78;
								}
							}
							eventClass_0 = new EventClass();
							仙魔战公告 = new 仙魔战循环公告();
							enumerator2 = allConnectedChars.Values.GetEnumerator();
							num6 = 66;
							try
							{
								num6 = 5;
								while (true)
								{
									num6 = 3;
									if (!enumerator2.MoveNext())
									{
										break;
									}
									players6 = enumerator2.Current;
									num6 = 0;
									if (players6.Player_Job_leve < 2)
									{
										continue;
									}
									num6 = 8;
									num6 = 7;
									if (!players6.Client.挂机)
									{
										num6 = 4;
										num6 = 9;
										if (players6.是否拒绝势力战 == 0)
										{
											num6 = 2;
											players6.滚动公告(637);
											players6.Packet_Start_Time_War_Class_All();
											num6 = 1;
										}
									}
								}
								num6 = 10;
								num6 = 6;
							}
							finally
							{
								num6 = 0;
								while (true)
								{
									switch (num6)
									{
									case 2:
										break;
									case 1:
										enumerator2.Dispose();
										num6 = 2;
										continue;
									default:
										if (enumerator2 != null)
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
					}
				}
			}
			goto IL_1403;
			IL_0655:
			num6 = 42;
			if (经验提高倍数 > 1.0)
			{
				num6 = 70;
				now = DateTime.Now;
				num6 = 27;
				if (now.Hour == 高倍经验开始时间)
				{
					num6 = 54;
					now = DateTime.Now;
					num6 = 176;
					if (now.Minute == 0)
					{
						num6 = 39;
						now = DateTime.Now;
						num6 = 116;
						if (now.Second == 0)
						{
							num6 = 97;
							经验倍数 = (int)(经验提高倍数 * (double)经验倍数);
							全局提示("GameMessage", 6, 经验提高倍数 + "Thời gian trải nghiệm mở 。");
							num6 = 24;
							goto IL_1646;
						}
					}
				}
				now = DateTime.Now;
				num6 = 12;
				if (now.Hour == 高倍经验结束时间)
				{
					num6 = 46;
					now = DateTime.Now;
					num6 = 139;
					if (now.Minute == 0)
					{
						num6 = 91;
						now = DateTime.Now;
						num6 = 52;
						if (now.Second != 0)
						{
							num6 = 28;
							now = DateTime.Now;
							num6 = 122;
							if (now.Second != 1)
							{
								num6 = 1;
								now = DateTime.Now;
								num6 = 14;
								if (now.Second != 2)
								{
									goto IL_1646;
								}
								num6 = 123;
							}
						}
						num6 = 170;
						int num11;
						if (Config.IniReadValue("GameServer", "HeventExperienceMultiple").Trim().Length != 0)
						{
							num6 = 94;
							num6 = 137;
							num11 = int.Parse(Config.IniReadValue("GameServer", "HeventExperienceMultiple").Trim());
						}
						else
						{
							num6 = 59;
							num11 = 经验倍数;
						}
						经验倍数 = num11;
						全局提示("GameMessage", 6, 经验提高倍数 + "Thời gian trải nghiệm mở 。");
						num6 = 171;
					}
				}
			}
			goto IL_1646;
			IL_0853:
			num6 = 174;
			try
			{
				num6 = 4;
				if (BOSSListTime.Count > 1)
				{
					num6 = 7;
					num7 = 0;
					num6 = 9;
					while (true)
					{
						num6 = 11;
						if (num7 < BOSSListTime.Count)
						{
							now = DateTime.Now;
							num6 = 5;
							if (now.Hour == BOSSListTime[num7])
							{
								num6 = 8;
								now = DateTime.Now;
								num6 = 13;
								if (now.Minute == 0)
								{
									num6 = 0;
									now = DateTime.Now;
									num6 = 3;
									if (now.Second == 0)
									{
										num6 = 2;
										随机BOSS系统();
										num6 = 6;
										break;
									}
								}
							}
							num7++;
							num6 = 10;
							continue;
						}
						num6 = 1;
						break;
					}
				}
				num6 = 12;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "随机BOSS错误  " + ex.Message);
			}
			num6 = 138;
			if (是否开放九泉地图 != 1.0)
			{
				num6 = 121;
				return;
			}
			num6 = 130;
			try
			{
				bool flag;
				flag = false;
				now = DateTime.Now;
				num6 = 35;
				if (now.Hour == 0)
				{
					num6 = 38;
					now = DateTime.Now;
					num6 = 27;
					if (now.Minute == 0)
					{
						num6 = 9;
						now = DateTime.Now;
						num6 = 45;
						if (now.Second == 0)
						{
							num6 = 6;
							DelNpc(王龙地图ID, 15261);
							int num12;
							num12 = new Random().Next(23002, 24000);
							AddNpc(15261, 0f, 0f, num12);
							王龙地图ID = num12;
							flag = true;
							num6 = 7;
						}
					}
				}
				now = DateTime.Now;
				num6 = 15;
				if (now.Hour == 4)
				{
					num6 = 25;
					now = DateTime.Now;
					num6 = 33;
					if (now.Minute == 0)
					{
						num6 = 22;
						now = DateTime.Now;
						num6 = 36;
						if (now.Second == 0)
						{
							num6 = 41;
							DelNpc(王龙地图ID, 15261);
							int num13;
							num13 = new Random().Next(23002, 24000);
							AddNpc(15261, 0f, 0f, num13);
							王龙地图ID = num13;
							flag = true;
							num6 = 16;
						}
					}
				}
				now = DateTime.Now;
				num6 = 21;
				if (now.Hour == 8)
				{
					num6 = 5;
					now = DateTime.Now;
					num6 = 0;
					if (now.Minute == 0)
					{
						num6 = 4;
						now = DateTime.Now;
						num6 = 37;
						if (now.Second == 0)
						{
							num6 = 24;
							DelNpc(王龙地图ID, 15261);
							int num2;
							num2 = new Random().Next(23002, 24000);
							AddNpc(15261, 0f, 0f, num2);
							王龙地图ID = num2;
							flag = true;
							num6 = 32;
						}
					}
				}
				now = DateTime.Now;
				num6 = 11;
				if (now.Hour == 12)
				{
					num6 = 26;
					now = DateTime.Now;
					num6 = 43;
					if (now.Minute == 0)
					{
						num6 = 30;
						now = DateTime.Now;
						num6 = 40;
						if (now.Second == 0)
						{
							num6 = 23;
							DelNpc(王龙地图ID, 15261);
							int num3;
							num3 = new Random().Next(23002, 24000);
							AddNpc(15261, 0f, 0f, num3);
							王龙地图ID = num3;
							flag = true;
							num6 = 8;
						}
					}
				}
				now = DateTime.Now;
				num6 = 18;
				if (now.Hour == 16)
				{
					num6 = 19;
					now = DateTime.Now;
					num6 = 29;
					if (now.Minute == 0)
					{
						num6 = 20;
						now = DateTime.Now;
						num6 = 1;
						if (now.Second == 0)
						{
							num6 = 28;
							DelNpc(王龙地图ID, 15261);
							int num4;
							num4 = new Random().Next(23002, 24000);
							AddNpc(15261, 0f, 0f, num4);
							王龙地图ID = num4;
							flag = true;
							num6 = 14;
						}
					}
				}
				now = DateTime.Now;
				num6 = 17;
				if (now.Hour == 20)
				{
					num6 = 42;
					now = DateTime.Now;
					num6 = 10;
					if (now.Minute == 0)
					{
						num6 = 12;
						now = DateTime.Now;
						num6 = 39;
						if (now.Second == 0)
						{
							num6 = 31;
							DelNpc(王龙地图ID, 15261);
							int num5;
							num5 = new Random().Next(23002, 24000);
							AddNpc(15261, 0f, 0f, num5);
							王龙地图ID = num5;
							flag = true;
							num6 = 44;
						}
					}
				}
				num6 = 34;
				if (!flag)
				{
					num6 = 3;
					num6 = 2;
					return;
				}
				THONG_BA0_CHUYEN_KHAI_HE_THONG("'BOSS王龙'现身九泉某一层,当前九泉累积金币数为" + 王龙的金币 / 10000 + "万");
				num6 = 13;
			}
			catch
			{
				Form1.WriteLine(1, "BOSS王龙错误  ");
			}
			num6 = 60;
			if (修炼之地是否开启 == 1)
			{
				num6 = 173;
				now = DateTime.Now;
				num6 = 61;
				if (now.Hour == 10)
				{
					num6 = 177;
					now = DateTime.Now;
					num6 = 90;
					if (now.Minute == 0)
					{
						num6 = 167;
						num6 = 75;
						if (修炼之地开启ID != 1)
						{
							num6 = 181;
							修炼之地开启ID = 1;
							发送公告("Khu výòc huâìn luyêòn mõÒ ra [10:00-10:20],thõÌi gian huâìn luyêòn 2 giõÌ");
							num6 = 83;
						}
						goto IL_185c;
					}
				}
				now = DateTime.Now;
				num6 = 102;
				if (now.Hour == 10)
				{
					num6 = 92;
					now = DateTime.Now;
					num6 = 143;
					if (now.Minute == 20)
					{
						num6 = 19;
						num6 = 17;
						if (修炼之地开启ID != 0)
						{
							num6 = 4;
							修炼之地开启ID = 0;
							enumerator6 = allConnectedChars.Values.GetEnumerator();
							num6 = 108;
							try
							{
								num6 = 9;
								while (true)
								{
									num6 = 12;
									if (!enumerator6.MoveNext())
									{
										break;
									}
									players3 = enumerator6.Current;
									num6 = 2;
									if (players3.Player_FLD_Map != 30000)
									{
										num6 = 7;
										num6 = 8;
										if (players3.Player_FLD_Map != 30100)
										{
											num6 = 11;
											num6 = 1;
											if (players3.Player_FLD_Map != 30200)
											{
												num6 = 4;
												num6 = 0;
												if (players3.Player_FLD_Map != 30300)
												{
													continue;
												}
												num6 = 6;
											}
										}
									}
									players3.Move(560f, 1550f, 15f, 101);
									num6 = 10;
								}
								num6 = 5;
								num6 = 3;
							}
							finally
							{
								num6 = 1;
								while (true)
								{
									switch (num6)
									{
									case 2:
										break;
									case 0:
										enumerator6.Dispose();
										num6 = 2;
										continue;
									default:
										if (enumerator6 != null)
										{
											num6 = 0;
											continue;
										}
										break;
									}
									break;
								}
							}
						}
						goto IL_185c;
					}
				}
				now = DateTime.Now;
				num6 = 132;
				if (now.Hour == 18)
				{
					num6 = 156;
					now = DateTime.Now;
					num6 = 118;
					if (now.Minute == 0)
					{
						num6 = 6;
						num6 = 86;
						if (修炼之地开启ID != 3)
						{
							num6 = 164;
							修炼之地开启ID = 3;
							发送公告("Khu výòc huâìn luyêòn mõÒ ra [18:00-18:20],thõÌi gian huâìn luyêòn 2 giõÌ");
							num6 = 185;
						}
						goto IL_185c;
					}
				}
				now = DateTime.Now;
				num6 = 133;
				if (now.Hour == 18)
				{
					num6 = 188;
					now = DateTime.Now;
					num6 = 45;
					if (now.Minute == 20)
					{
						num6 = 31;
						num6 = 50;
						if (修炼之地开启ID != 0)
						{
							num6 = 32;
							修炼之地开启ID = 0;
							enumerator7 = allConnectedChars.Values.GetEnumerator();
							num6 = 69;
							try
							{
								num6 = 4;
								while (true)
								{
									num6 = 5;
									if (!enumerator7.MoveNext())
									{
										break;
									}
									players5 = enumerator7.Current;
									num6 = 3;
									if (players5.Player_FLD_Map != 30000)
									{
										num6 = 9;
										num6 = 8;
										if (players5.Player_FLD_Map != 30100)
										{
											num6 = 6;
											num6 = 7;
											if (players5.Player_FLD_Map != 30200)
											{
												num6 = 10;
												num6 = 12;
												if (players5.Player_FLD_Map != 30300)
												{
													continue;
												}
												num6 = 0;
											}
										}
									}
									players5.Move(560f, 1550f, 15f, 101);
									num6 = 1;
								}
								num6 = 2;
								num6 = 11;
							}
							finally
							{
								num6 = 2;
								while (true)
								{
									switch (num6)
									{
									case 1:
										break;
									case 0:
										enumerator7.Dispose();
										num6 = 1;
										continue;
									default:
										if (enumerator7 != null)
										{
											num6 = 0;
											continue;
										}
										break;
									}
									break;
								}
							}
						}
						goto IL_185c;
					}
				}
				now = DateTime.Now;
				num6 = 99;
				if (now.Hour == 22)
				{
					num6 = 149;
					now = DateTime.Now;
					num6 = 40;
					if (now.Minute == 0)
					{
						num6 = 2;
						num6 = 76;
						if (修炼之地开启ID != 4)
						{
							num6 = 169;
							修炼之地开启ID = 4;
							发送公告("Khu výòc huâìn luyêòn mõÒ ra [22:00-22:20],thõÌi gian huâìn luyêòn 2 giõÌ");
							num6 = 68;
						}
						goto IL_185c;
					}
				}
				now = DateTime.Now;
				num6 = 151;
				if (now.Hour == 22)
				{
					num6 = 144;
					now = DateTime.Now;
					num6 = 38;
					if (now.Minute == 20)
					{
						num6 = 124;
						num6 = 182;
						if (修炼之地开启ID != 0)
						{
							num6 = 77;
							修炼之地开启ID = 0;
							enumerator = allConnectedChars.Values.GetEnumerator();
							num6 = 184;
							try
							{
								num6 = 3;
								while (true)
								{
									num6 = 7;
									if (!enumerator.MoveNext())
									{
										break;
									}
									players = enumerator.Current;
									num6 = 12;
									if (players.Player_FLD_Map != 30000)
									{
										num6 = 11;
										num6 = 10;
										if (players.Player_FLD_Map != 30100)
										{
											num6 = 2;
											num6 = 9;
											if (players.Player_FLD_Map != 30200)
											{
												num6 = 5;
												num6 = 6;
												if (players.Player_FLD_Map != 30300)
												{
													continue;
												}
												num6 = 0;
											}
										}
									}
									players.Move(560f, 1550f, 15f, 101);
									num6 = 8;
								}
								num6 = 4;
								num6 = 1;
							}
							finally
							{
								num6 = 2;
								while (true)
								{
									switch (num6)
									{
									case 1:
										break;
									case 0:
										enumerator.Dispose();
										num6 = 1;
										continue;
									default:
										if (enumerator != null)
										{
											num6 = 0;
											continue;
										}
										break;
									}
									break;
								}
							}
						}
					}
				}
			}
			goto IL_185c;
			IL_1403:
			num6 = 11;
			if (异口同声是否开启 == 1)
			{
				num6 = 41;
				now = DateTime.Now;
				num6 = 51;
				if (now.Hour == 异口同声开启小时)
				{
					num6 = 154;
					now = DateTime.Now;
					num6 = 35;
					if (now.Minute == 异口同声开启分)
					{
						num6 = 53;
						now = DateTime.Now;
						num6 = 159;
						if (now.Second >= 异口同声开启秒)
						{
							num6 = 44;
							num6 = 58;
							if (ykts == null)
							{
								num6 = 22;
								ykts = new 异口同声();
								Form1.WriteLine(2, "异口同声开启成功");
								num6 = 0;
							}
						}
					}
				}
			}
			num6 = 55;
			if (是否开启对练场赌元宝 == 1)
			{
				num6 = 43;
				num6 = 128;
				if (EVEPVP == null)
				{
					num6 = 101;
					num6 = 74;
					if (evePlayers != null)
					{
						num6 = 157;
						num6 = 150;
						if (evePlayers.Count >= 2)
						{
							num6 = 64;
							EVEPVP = new EvePVPClass(evePlayers);
							num6 = 135;
						}
					}
				}
			}
			now = DateTime.Now;
			num6 = 100;
			if (now.Hour == 门战系统开启时)
			{
				num6 = 148;
				now = DateTime.Now;
				num6 = 113;
				if (now.Minute == 门战系统开启分)
				{
					num6 = 7;
					now = DateTime.Now;
					num6 = 147;
					if (now.Second != 门战系统开启秒)
					{
						num6 = 146;
						now = DateTime.Now;
						num6 = 136;
						if (now.Second != 门战系统开启秒 + 1)
						{
							num6 = 110;
							now = DateTime.Now;
							num6 = 62;
							if (now.Second != 门战系统开启秒 + 2)
							{
								goto IL_0853;
							}
							num6 = 84;
						}
					}
					num6 = 23;
					if (帮战 == null)
					{
						num6 = 103;
						是否开启门战系统 = 1;
						胜利帮派ID = 0;
						帮战 = new 帮派战_门战();
						num6 = 145;
					}
				}
			}
			goto IL_0853;
			IL_1646:
			num6 = 98;
			if (势力战是否开启 == 1)
			{
				num6 = 72;
				now = DateTime.Now;
				num6 = 16;
				if (now.Hour == 势力战开启小时)
				{
					num6 = 30;
					now = DateTime.Now;
					num6 = 89;
					if (now.Minute == 势力战开启分)
					{
						num6 = 140;
						now = DateTime.Now;
						num6 = 49;
						if (now.Second != 势力战开启秒)
						{
							num6 = 127;
							now = DateTime.Now;
							num6 = 29;
							if (now.Second != 势力战开启秒 + 1)
							{
								num6 = 71;
								now = DateTime.Now;
								num6 = 79;
								if (now.Second != 势力战开启秒 + 2)
								{
									goto IL_043e;
								}
								num6 = 153;
							}
						}
						num6 = 73;
						if (eventClass_0 == null)
						{
							num6 = 80;
							势力战进程 = 0;
							势力战时间 = 0;
							势力战正分数 = 0;
							势力战邪分数 = 0;
							势力战正人数 = 0;
							势力战邪人数 = 0;
							CHINH_PHAI_DANG_KY_TLC_TRUOC = 0;
							eventClass_0 = new EventClass();
							enumerator4 = allConnectedChars.Values.GetEnumerator();
							num6 = 155;
							try
							{
								num6 = 0;
								while (true)
								{
									num6 = 6;
									if (!enumerator4.MoveNext())
									{
										break;
									}
									players2 = enumerator4.Current;
									num6 = 4;
									if (players2.Player_Job_leve < 2)
									{
										continue;
									}
									num6 = 7;
									num6 = 1;
									if (!players2.Client.挂机)
									{
										num6 = 3;
										num6 = 10;
										if (players2.是否拒绝势力战 == 0)
										{
											num6 = 9;
											players2.Packet_Start_Time_War_Class_All();
											num6 = 8;
										}
									}
								}
								num6 = 2;
								num6 = 5;
							}
							finally
							{
								num6 = 0;
								while (true)
								{
									switch (num6)
									{
									case 2:
										break;
									case 1:
										enumerator4.Dispose();
										num6 = 2;
										continue;
									default:
										if (enumerator4 != null)
										{
											num6 = 1;
											continue;
										}
										break;
									}
									break;
								}
							}
							goto IL_1403;
						}
					}
				}
			}
			goto IL_043e;
			IL_185c:
			num6 = 134;
			if (挂机双倍时间段.Length <= 0)
			{
				return;
			}
			num6 = 82;
			num6 = 114;
			if (Buffer.IsEquals(挂机双倍时间段, "0"))
			{
				num6 = 160;
				return;
			}
			array3 = 挂机双倍时间段.Split(';');
			now = DateTime.Now;
			num6 = 105;
			if (now.Hour == int.Parse(array3[0]))
			{
				num6 = 37;
				now = DateTime.Now;
				num6 = 119;
				if (now.Minute == 0)
				{
					num6 = 21;
					num6 = 117;
					if (!双倍区域BOSS是否开启)
					{
						num6 = 63;
						num6 = 172;
						if (!Buffer.IsEquals(挂机双倍区域BOSS, "0"))
						{
							num6 = 88;
							array = 挂机双倍区域BOSS.Split(';');
							num6 = 187;
							if (array.Length > 1)
							{
								num6 = 65;
								发送公告("khu výòc ðýõòc chiÒ ðiònh gaìc maìy keìp vaÌ thõÌi gian HAPPY BOSS bãìt ðâÌu。");
								双倍区域BOSS是否开启 = true;
								array4 = array;
								num8 = 0;
								num6 = 20;
								while (true)
								{
									num6 = 107;
									if (num8 >= array4.Length)
									{
										break;
									}
									AddNpc(int.Parse(array4[num8]), RNG.Next(-40, 720), RNG.Next(970, 1360), 101);
									num8++;
									num6 = 142;
								}
								num6 = 131;
							}
						}
					}
				}
			}
			now = DateTime.Now;
			num6 = 95;
			if (now.Hour != int.Parse(array3[1]))
			{
				return;
			}
			num6 = 129;
			now = DateTime.Now;
			num6 = 57;
			if (now.Minute != 0)
			{
				return;
			}
			num6 = 3;
			num6 = 9;
			if (!双倍区域BOSS是否开启)
			{
				return;
			}
			num6 = 111;
			num6 = 112;
			if (Buffer.IsEquals(挂机双倍区域BOSS, "0"))
			{
				num6 = 67;
				return;
			}
			array2 = 挂机双倍区域BOSS.Split(';');
			num6 = 126;
			if (array2.Length <= 1)
			{
				return;
			}
			num6 = 56;
			发送公告("khu výòc ðýõòc chiÒ ðiònh gaìc maìy keìp vaÌ thõÌi gian HAPPY BOSS kêìt thuìc。");
			双倍区域BOSS是否开启 = false;
			string[] array6;
			array6 = array2;
			string[] array7;
			array7 = array6;
			array5 = array7;
			num9 = 0;
			num6 = 25;
			while (true)
			{
				num6 = 13;
				if (num9 >= array5.Length)
				{
					break;
				}
				string s;
				s = array5[num9];
				DelNpc(101, int.Parse(s));
				num9++;
				num6 = 186;
			}
			num6 = 165;
		}

		public static void 端口更换通知()
		{
			int num;
			num = 5;
			foreach (WGSockClient client in WGServer.clients)
			{
				client.Sendd("更新服务器端口|" + 游戏服务器端口1);
			}
		}

		public static void 端口更换通知(string string_0)
		{
			int num;
			num = 2;
			IEnumerator enumerator;
			enumerator = WGServer.clients.GetEnumerator();
			try
			{
				WGHandler wGHandler;
				wGHandler = null;
				while (enumerator.MoveNext())
				{
					wGHandler = (WGHandler)enumerator.Current;
					if (wGHandler.ServerId == string_0)
					{
						wGHandler.Sendd("更新服务器端口|" + 游戏服务器端口1);
					}
				}
			}
			finally
			{
				IDisposable disposable;
				disposable = (enumerator as IDisposable);
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		public World()
		{
			Timer.DelayCall(TimeSpan.FromMilliseconds(1000.0), TimeSpan.FromMilliseconds(1000.0), method_2);
			Timer.DelayCall(TimeSpan.FromMilliseconds(3000.0), TimeSpan.FromMilliseconds(3000.0), method_1);
		}

		public static void 随机BOSS系统()
		{
			int num;
			num = 6;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				NpcClass value;
				value = null;
				Players players;
				players = null;
				IEnumerator<Players> enumerator;
				enumerator = null;
				int num4;
				num4 = 0;
				Dictionary<int, MonSterClss>.ValueCollection.Enumerator enumerator2;
				enumerator2 = default(Dictionary<int, MonSterClss>.ValueCollection.Enumerator);
				MonSterClss monSterClss;
				monSterClss = null;
				NpcClass npcClass;
				npcClass = null;
				string text;
				text = string.Empty;
				int num5;
				num5 = 0;
				int num6;
				num6 = 0;
				Dictionary<int, NpcClass> dictionary;
				dictionary = new Dictionary<int, NpcClass>();
				int num7;
				num7 = 1;
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator3;
				enumerator3 = MapClass.GetnpcTemplate(101).Values.GetEnumerator();
				num2 = 0;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 2;
						if (!enumerator3.MoveNext())
						{
							break;
						}
						npcClass = enumerator3.Current;
						num2 = 0;
						if (npcClass.IsNpc != 1)
						{
							num2 = 4;
							dictionary.Add(num7, npcClass);
							num7++;
							num2 = 6;
						}
					}
					num2 = 5;
					num2 = 3;
				}
				finally
				{
					((IDisposable)enumerator3).Dispose();
				}
				num3 = RNG.Next(1, dictionary.Count - 1);
				num2 = 5;
				if (dictionary.TryGetValue(num3, out value))
				{
					num2 = 3;
					num4 = 0;
					enumerator2 = MonSter.Values.GetEnumerator();
					num2 = 2;
					try
					{
						num2 = 1;
						while (true)
						{
							num2 = 3;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							monSterClss = enumerator2.Current;
							num2 = 8;
							if (monSterClss.FLD_BOSS == 1)
							{
								num2 = 5;
								num2 = 4;
								if (monSterClss.FLD_PID != 15584)
								{
									num2 = 0;
									float float_;
									float_ = value.Rxjh_X + (float)num4;
									float float_2;
									float_2 = value.Rxjh_Y - (float)num4;
									AddNpc(monSterClss.FLD_PID, float_, float_2, 101);
									num5 = (int)value.Rxjh_X;
									num6 = (int)value.Rxjh_Y;
									text = monSterClss.Name;
									num4 += 10;
									num2 = 7;
								}
							}
						}
						num2 = 6;
						num2 = 2;
					}
					finally
					{
						((IDisposable)enumerator2).Dispose();
					}
					enumerator = allConnectedChars.Values.GetEnumerator();
					num2 = 4;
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
							players = enumerator.Current;
							num2 = 2;
							if (!players.Client.挂机)
							{
								num2 = 5;
								players.发送传音消息(players, text.Replace("\r", string.Empty) + "  携带大量宝物出现在泫勃派" + num5 + "," + num6 + "。", 4);
								num2 = 6;
							}
						}
						num2 = 4;
						num2 = 3;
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
				num2 = 1;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "随机BOSS系统加载NPC数据  出错：" + ex);
			}
		}

		public void SetScript()
		{
			脚本 = new ScriptClass();
		}

		public static void 全局提示(string string_0, int int_0, string string_1)
		{
			IEnumerator<Players> enumerator;
			enumerator = allConnectedChars.Values.GetEnumerator();
			try
			{
				Players players;
				players = null;
				while (enumerator.MoveNext())
				{
					players = enumerator.Current;
					if (!players.Client.挂机)
					{
						players.GameMessage(string_1, int_0, string_0);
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
					case 0:
						break;
					default:
						if (enumerator != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						enumerator.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void SetConfig()
		{
			int num;
			num = 7;
			int num112;
			num112 = 0;
			string str;
			str = "获取配置文件路径";
			try
			{
				double num217;
				num217 = 0.0;
				int num228;
				num228 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				int num239;
				num239 = 0;
				string[] array;
				array = null;
				Config.Path = Application.StartupPath + "\\GSConfig.ini";
				num112 = 178;
				int mainServer;
				if (Config.IniReadValue("GameServer", "主服务器").Trim().Length != 0)
				{
					num112 = 320;
					num112 = 598;
					mainServer = int.Parse(Config.IniReadValue("GameServer", "主服务器").Trim());
				}
				else
				{
					num112 = 143;
					mainServer = MainServer;
				}
				MainServer = mainServer;
				str = "主服务器 ";
				num112 = 1;
				int num250;
				if (Config.IniReadValue("GameServer", "MaximumNumberOfConnectionsToTheGameLoginPort").Length != 0)
				{
					num112 = 590;
					num112 = 251;
					num250 = int.Parse(Config.IniReadValue("GameServer", "MaximumNumberOfConnectionsToTheGameLoginPort"));
				}
				else
				{
					num112 = 599;
					num250 = 游戏登陆端口最大连接数;
				}
				游戏登陆端口最大连接数 = num250;
				str = "游戏登陆端口最大连接数 ";
				num112 = 835;
				int num261;
				if (Config.IniReadValue("GameServer", "MaximumConnectionTimeOfGameLoginPort").Length != 0)
				{
					num112 = 640;
					num112 = 741;
					num261 = int.Parse(Config.IniReadValue("GameServer", "MaximumConnectionTimeOfGameLoginPort"));
				}
				else
				{
					num112 = 909;
					num261 = 游戏登陆端口最大连接时间数;
				}
				游戏登陆端口最大连接时间数 = num261;
				str = "游戏登陆端口最大连接时间数 ";
				num112 = 30;
				int num272;
				if (Config.IniReadValue("GameServer", "AutomaticConnectionTime").Length != 0)
				{
					num112 = 791;
					num112 = 1095;
					num272 = int.Parse(Config.IniReadValue("GameServer", "AutomaticConnectionTime"));
				}
				else
				{
					num112 = 860;
					num272 = 自动连接时间;
				}
				自动连接时间 = num272;
				str = "自动连接时间 ";
				封IP = (Config.IniReadValue("GameServer", "BlockIp").Trim().ToLower() == "true");
				str = "封IP ";
				自动开启连接 = (Config.IniReadValue("GameServer", "AutomaticallyOpenConnection").Trim().ToLower() == "true");
				str = "自动开启连接 ";
				num112 = 538;
				int num283;
				if (Config.IniReadValue("GameServer", "MaximumNumberOfConnectionsAllowed").Length != 0)
				{
					num112 = 704;
					num112 = 473;
					num283 = int.Parse(Config.IniReadValue("GameServer", "MaximumNumberOfConnectionsAllowed"));
				}
				else
				{
					num112 = 241;
					num283 = 允许最大连接数;
				}
				允许最大连接数 = num283;
				str = "允许最大连接数 ";
				num112 = 1156;
				int num2;
				if (Config.IniReadValue("GameServer", "ForwarderGatewayServicePort").Trim().Length != 0)
				{
					num112 = 798;
					num112 = 39;
					num2 = int.Parse(Config.IniReadValue("GameServer", "ForwarderGatewayServicePort").Trim());
				}
				else
				{
					num112 = 350;
					num2 = 转发器网关服务端口;
				}
				转发器网关服务端口 = num2;
				str = "转发器网关服务端口 ";
				断开连接 = (Config.IniReadValue("GameServer", "Disconnect").Trim().ToLower() == "true");
				str = "断开连接 ";
				加入过滤列表 = (Config.IniReadValue("GameServer", "AddToFilterList").Trim().ToLower() == "true");
				str = "加入过滤列表 ";
				关闭连接 = (Config.IniReadValue("GameServer", "CloseConnection").Trim().ToLower() == "true");
				str = "关闭连接 ";
				Key = Config.IniReadValue("GameServer", "Key").Trim();
				str = "Key ";
				num112 = 10;
				int num13;
				if (Config.IniReadValue("GameServer", "HeventExperienceMultiple").Trim().Length != 0)
				{
					num112 = 739;
					num112 = 1094;
					num13 = int.Parse(Config.IniReadValue("GameServer", "HeventExperienceMultiple").Trim());
				}
				else
				{
					num112 = 503;
					num13 = 经验倍数;
				}
				经验倍数 = num13;
				str = "经验倍数 ";
				num112 = 641;
				int num24;
				if (Config.IniReadValue("GameServer", "MoneyMultiple").Trim().Length != 0)
				{
					num112 = 126;
					num112 = 1110;
					num24 = int.Parse(Config.IniReadValue("GameServer", "MoneyMultiple").Trim());
				}
				else
				{
					num112 = 583;
					num24 = 钱倍数;
				}
				钱倍数 = num24;
				str = "钱倍数 ";
				num112 = 435;
				int num35;
				if (Config.IniReadValue("GameServer", "吸魂几率").Trim().Length != 0)
				{
					num112 = 128;
					num112 = 216;
					num35 = int.Parse(Config.IniReadValue("GameServer", "吸魂几率").Trim());
				}
				else
				{
					num112 = 685;
					num35 = 吸魂机率;
				}
				吸魂机率 = num35;
				str = "吸魂机率 ";
				num112 = 785;
				int num46;
				if (Config.IniReadValue("GameServer", "ExperienceMultiple").Trim().Length != 0)
				{
					num112 = 12;
					num112 = 1037;
					num46 = int.Parse(Config.IniReadValue("GameServer", "ExperienceMultiple").Trim());
				}
				else
				{
					num112 = 764;
					num46 = 历练倍数;
				}
				历练倍数 = num46;
				str = "历练倍数 ";
				num112 = 220;
				double num57;
				if (Config.IniReadValue("GameServer", "AscensionExperienceMultiple").Trim().Length != 0)
				{
					num112 = 279;
					num112 = 1098;
					num57 = double.Parse(Config.IniReadValue("GameServer", "AscensionExperienceMultiple").Trim());
				}
				else
				{
					num112 = 934;
					num57 = 升天历练倍数;
				}
				升天历练倍数 = num57;
				str = "升天历练倍数 ";
				num112 = 171;
				int num68;
				if (Config.IniReadValue("GameServer", "ViolenceRate").Trim().Length != 0)
				{
					num112 = 119;
					num112 = 249;
					num68 = int.Parse(Config.IniReadValue("GameServer", "ViolenceRate").Trim());
				}
				else
				{
					num112 = 829;
					num68 = 暴率;
				}
				暴率 = num68;
				str = "暴率 ";
				num112 = 327;
				int num79;
				if (Config.IniReadValue("GameServer", "MaximumOnline").Trim().Length != 0)
				{
					num112 = 833;
					num112 = 1065;
					num79 = int.Parse(Config.IniReadValue("GameServer", "MaximumOnline").Trim());
				}
				else
				{
					num112 = 9;
					num79 = 最大在线;
				}
				最大在线 = num79;
				str = "最大在线 ";
				num112 = 464;
				int num90;
				if (Config.IniReadValue("GameServer", "ServerGroupId").Trim().Length != 0)
				{
					num112 = 771;
					num112 = 238;
					num90 = int.Parse(Config.IniReadValue("GameServer", "ServerGroupId").Trim());
				}
				else
				{
					num112 = 78;
					num90 = 服务器组ID;
				}
				服务器组ID = num90;
				str = "服务器组ID ";
				num112 = 395;
				int num101;
				if (Config.IniReadValue("GameServer", "ServerId").Trim().Length != 0)
				{
					num112 = 818;
					num112 = 885;
					num101 = int.Parse(Config.IniReadValue("GameServer", "ServerId").Trim());
				}
				else
				{
					num112 = 845;
					num101 = 服务器ID;
				}
				服务器ID = num101;
				str = "服务器ID ";
				num112 = 32;
				int num113;
				if (Config.IniReadValue("GameServer", "GameServerPort").Trim().Length != 0)
				{
					num112 = 929;
					num112 = 1217;
					num113 = int.Parse(Config.IniReadValue("GameServer", "GameServerPort").Trim());
				}
				else
				{
					num112 = 242;
					num113 = 游戏服务器端口;
				}
				游戏服务器端口 = num113;
				str = "游戏服务器端口 ";
				num112 = 819;
				int num124;
				if (Config.IniReadValue("GameServer", "BaibaogeServerPort").Trim().Length != 0)
				{
					num112 = 1114;
					num112 = 111;
					num124 = int.Parse(Config.IniReadValue("GameServer", "BaibaogeServerPort").Trim());
				}
				else
				{
					num112 = 993;
					num124 = 百宝阁服务器端口;
				}
				百宝阁服务器端口 = num124;
				str = "百宝阁服务器端口 ";
				num112 = 240;
				int num135;
				if (Config.IniReadValue("GameServer", "AccountVerificationServerPort").Trim().Length != 0)
				{
					num112 = 647;
					num112 = 1232;
					num135 = int.Parse(Config.IniReadValue("GameServer", "AccountVerificationServerPort").Trim());
				}
				else
				{
					num112 = 554;
					num135 = 帐号验证服务器端口;
				}
				帐号验证服务器端口 = num135;
				str = "帐号验证服务器端口 ";
				帐号验证服务器IP = Config.IniReadValue("GameServer", "AccountVerificationServerIp").Trim();
				str = "帐号验证服务器IP ";
				进入公告 = Config.IniReadValue("GameServer", "EntryAnnouncement").Trim();
				str = "进入公告 ";
				百宝阁地址 = Config.IniReadValue("GameServer", "BaibaogeAddress").Trim();
				str = "百宝阁地址 ";
				服务器名 = Config.IniReadValue("GameServer", "服务器名").Trim();
				str = "服务器名 ";
				num112 = 1072;
				int num146;
				if (Config.IniReadValue("GameServer", "VipLine").Trim().Length == 0)
				{
					num112 = 581;
					num112 = 42;
					num146 = 0;
				}
				else
				{
					num112 = 990;
					num146 = int.Parse(Config.IniReadValue("GameServer", "VipLine").Trim());
				}
				vip线 = num146;
				str = "vip线 ";
				势力战是否开启 = int.Parse(Config.IniReadValue("GameServer", "WhetherThePowerWarIsOn").Trim());
				str = "势力战是否开启 ";
				势力战开启小时 = int.Parse(Config.IniReadValue("GameServer", "ForceWarOpenHours").Trim());
				str = "势力战开启小时 ";
				势力战开启分 = int.Parse(Config.IniReadValue("GameServer", "PowerWarOpenPoints").Trim());
				str = "势力战开启分 ";
				势力战开启秒 = int.Parse(Config.IniReadValue("GameServer", "PowerWarOnSecond").Trim());
				str = "势力战开启秒 ";
				势力战时长 = int.Parse(Config.IniReadValue("GameServer", "ForceBattleDuration").Trim());
				str = "势力战时长 ";
				势力战预备时间 = int.Parse(Config.IniReadValue("GameServer", "FactionBattlePreparationTime").Trim());
				str = "势力战预备时间 ";
				num112 = 514;
				double num157;
				if (!(Config.IniReadValue("GameServer", "属性阶段一合成率") == ""))
				{
					num112 = 133;
					num112 = 1236;
					num157 = double.Parse(Config.IniReadValue("GameServer", "属性阶段一合成率"));
				}
				else
				{
					num112 = 72;
					num157 = 属性阶段一合成率;
				}
				属性阶段一合成率 = num157;
				num112 = 48;
				double num168;
				if (!(Config.IniReadValue("GameServer", "属性阶段二合成率") == ""))
				{
					num112 = 110;
					num112 = 311;
					num168 = double.Parse(Config.IniReadValue("GameServer", "属性阶段二合成率"));
				}
				else
				{
					num112 = 334;
					num168 = 属性阶段二合成率;
				}
				属性阶段二合成率 = num168;
				num112 = 938;
				double num179;
				if (!(Config.IniReadValue("GameServer", "属性阶段三合成率") == ""))
				{
					num112 = 348;
					num112 = 646;
					num179 = double.Parse(Config.IniReadValue("GameServer", "属性阶段三合成率"));
				}
				else
				{
					num112 = 858;
					num179 = 属性阶段三合成率;
				}
				属性阶段三合成率 = num179;
				num112 = 1201;
				double num190;
				if (!(Config.IniReadValue("GameServer", "属性阶段四合成率") == ""))
				{
					num112 = 187;
					num112 = 644;
					num190 = double.Parse(Config.IniReadValue("GameServer", "属性阶段四合成率"));
				}
				else
				{
					num112 = 409;
					num190 = 属性阶段四合成率;
				}
				属性阶段四合成率 = num190;
				num112 = 4;
				double num201;
				if (!(Config.IniReadValue("GameServer", "属性阶段五合成率") == ""))
				{
					num112 = 722;
					num112 = 816;
					num201 = double.Parse(Config.IniReadValue("GameServer", "属性阶段五合成率"));
				}
				else
				{
					num112 = 176;
					num201 = 属性阶段五合成率;
				}
				属性阶段五合成率 = num201;
				num112 = 250;
				double num212;
				if (!(Config.IniReadValue("GameServer", "属性阶段六合成率") == ""))
				{
					num112 = 735;
					num112 = 978;
					num212 = double.Parse(Config.IniReadValue("GameServer", "属性阶段六合成率"));
				}
				else
				{
					num112 = 852;
					num212 = 属性阶段六合成率;
				}
				属性阶段六合成率 = num212;
				num112 = 901;
				double num218;
				if (!(Config.IniReadValue("GameServer", "属性阶段七合成率") == ""))
				{
					num112 = 284;
					num112 = 1148;
					num218 = double.Parse(Config.IniReadValue("GameServer", "属性阶段七合成率"));
				}
				else
				{
					num112 = 928;
					num218 = 属性阶段七合成率;
				}
				属性阶段七合成率 = num218;
				num112 = 144;
				double num219;
				if (!(Config.IniReadValue("GameServer", "属性阶段八合成率") == ""))
				{
					num112 = 840;
					num112 = 659;
					num219 = double.Parse(Config.IniReadValue("GameServer", "属性阶段八合成率"));
				}
				else
				{
					num112 = 225;
					num219 = 属性阶段八合成率;
				}
				属性阶段八合成率 = num219;
				num112 = 115;
				double num220;
				if (!(Config.IniReadValue("GameServer", "属性阶段九合成率") == ""))
				{
					num112 = 779;
					num112 = 973;
					num220 = double.Parse(Config.IniReadValue("GameServer", "属性阶段九合成率"));
				}
				else
				{
					num112 = 648;
					num220 = 属性阶段九合成率;
				}
				属性阶段九合成率 = num220;
				num112 = 434;
				double num221;
				if (!(Config.IniReadValue("GameServer", "属性阶段十合成率") == ""))
				{
					num112 = 1010;
					num112 = 1128;
					num221 = double.Parse(Config.IniReadValue("GameServer", "属性阶段十合成率"));
				}
				else
				{
					num112 = 508;
					num221 = 属性阶段十合成率;
				}
				属性阶段十合成率 = num221;
				num112 = 1175;
				double num222;
				if (!(Config.IniReadValue("GameServer", "合成属性一合成率") == ""))
				{
					num112 = 470;
					num112 = 184;
					num222 = double.Parse(Config.IniReadValue("GameServer", "合成属性一合成率"));
				}
				else
				{
					num112 = 385;
					num222 = 合成属性一合成率;
				}
				合成属性一合成率 = num222;
				num112 = 953;
				double num223;
				if (!(Config.IniReadValue("GameServer", "合成属性二合成率") == ""))
				{
					num112 = 484;
					num112 = 215;
					num223 = double.Parse(Config.IniReadValue("GameServer", "合成属性二合成率"));
				}
				else
				{
					num112 = 361;
					num223 = 合成属性二合成率;
				}
				合成属性二合成率 = num223;
				num112 = 1140;
				double num224;
				if (!(Config.IniReadValue("GameServer", "合成属性三合成率") == ""))
				{
					num112 = 1220;
					num112 = 540;
					num224 = double.Parse(Config.IniReadValue("GameServer", "合成属性三合成率"));
				}
				else
				{
					num112 = 1136;
					num224 = 合成属性三合成率;
				}
				合成属性三合成率 = num224;
				num112 = 660;
				double num225;
				if (!(Config.IniReadValue("GameServer", "合成属性四合成率") == ""))
				{
					num112 = 910;
					num112 = 559;
					num225 = double.Parse(Config.IniReadValue("GameServer", "合成属性四合成率"));
				}
				else
				{
					num112 = 572;
					num225 = 合成属性四合成率;
				}
				合成属性四合成率 = num225;
				红色提示内容 = Config.IniReadValue("GameServer", "红色提示内容").Trim();
				赤色提示内容 = Config.IniReadValue("GameServer", "赤色提示内容").Trim();
				橙色提示内容 = Config.IniReadValue("GameServer", "橙色提示内容").Trim();
				绿色提示内容 = Config.IniReadValue("GameServer", "绿色提示内容").Trim();
				蓝色提示内容 = Config.IniReadValue("GameServer", "蓝色提示内容").Trim();
				深蓝提示内容 = Config.IniReadValue("GameServer", "深蓝提示内容").Trim();
				紫色提示内容 = Config.IniReadValue("GameServer", "紫色提示内容").Trim();
				num112 = 136;
				int autGC;
				if (Config.IniReadValue("GameServer", "AutGC").Trim().Length != 0)
				{
					num112 = 1076;
					num112 = 267;
					autGC = int.Parse(Config.IniReadValue("GameServer", "AutGC").Trim());
				}
				else
				{
					num112 = 383;
					autGC = AutGC;
				}
				AutGC = autGC;
				str = "AutGC ";
				num112 = 991;
				int num226;
				if (Config.IniReadValue("GameServer", "封包封号").Trim().Length == 0)
				{
					num112 = 754;
					num112 = 1083;
					num226 = 0;
				}
				else
				{
					num112 = 172;
					num226 = int.Parse(Config.IniReadValue("GameServer", "封包封号").Trim());
				}
				封包封号 = num226;
				str = "封包封号 ";
				num112 = 1167;
				int script;
				if (Config.IniReadValue("GameServer", "Script").Trim().Length != 0)
				{
					num112 = 744;
					num112 = 853;
					script = int.Parse(Config.IniReadValue("GameServer", "Script").Trim());
				}
				else
				{
					num112 = 436;
					script = Script;
				}
				Script = script;
				str = "Script ";
				num112 = 1149;
				int num227;
				if (Config.IniReadValue("GameServer", "狮子吼最大数").Length != 0)
				{
					num112 = 817;
					num112 = 1099;
					num227 = int.Parse(Config.IniReadValue("GameServer", "狮子吼最大数"));
				}
				else
				{
					num112 = 80;
					num227 = 50;
				}
				狮子吼最大数 = num227;
				str = "狮子吼最大数 ";
				num112 = 713;
				double num229;
				if (Config.IniReadValue("GameServer", "合成率").Length != 0)
				{
					num112 = 517;
					num112 = 307;
					num229 = double.Parse(Config.IniReadValue("GameServer", "合成率"));
				}
				else
				{
					num112 = 1177;
					num229 = 合成率;
				}
				合成率 = num229;
				str = "合成率 ";
				num112 = 91;
				double num230;
				if (Config.IniReadValue("GameServer", "强化率").Length != 0)
				{
					num112 = 804;
					num112 = 755;
					num230 = double.Parse(Config.IniReadValue("GameServer", "强化率"));
				}
				else
				{
					num112 = 26;
					num230 = 强化率;
				}
				强化率 = num230;
				str = "强化率 ";
				num112 = 1139;
				double num231;
				if (Config.IniReadValue("GameServer", "赋予属性率").Length != 0)
				{
					num112 = 1026;
					num112 = 957;
					num231 = double.Parse(Config.IniReadValue("GameServer", "赋予属性率"));
				}
				else
				{
					num112 = 824;
					num231 = 赋予属性率;
				}
				赋予属性率 = num231;
				str = "赋予属性率 ";
				num112 = 73;
				double num232;
				if (Config.IniReadValue("GameServer", "附魂率").Length != 0)
				{
					num112 = 296;
					num112 = 767;
					num232 = double.Parse(Config.IniReadValue("GameServer", "附魂率"));
				}
				else
				{
					num112 = 419;
					num232 = 附魂率;
				}
				附魂率 = num232;
				str = "附魂率 ";
				num112 = 1027;
				double num233;
				if (Config.IniReadValue("GameServer", "首饰加工率").Length != 0)
				{
					num112 = 497;
					num112 = 290;
					num233 = double.Parse(Config.IniReadValue("GameServer", "首饰加工率"));
				}
				else
				{
					num112 = 1168;
					num233 = 首饰加工率;
				}
				首饰加工率 = num233;
				str = "首饰加工率 ";
				num112 = 619;
				double num234;
				if (Config.IniReadValue("GameServer", "披风强化率").Length != 0)
				{
					num112 = 107;
					num112 = 1131;
					num234 = double.Parse(Config.IniReadValue("GameServer", "披风强化率"));
				}
				else
				{
					num112 = 106;
					num234 = 披风强化率;
				}
				披风强化率 = num234;
				str = "披风强化率 ";
				num112 = 827;
				double num235;
				if (Config.IniReadValue("GameServer", "装备升级率").Length != 0)
				{
					num112 = 1169;
					num112 = 541;
					num235 = double.Parse(Config.IniReadValue("GameServer", "装备升级率"));
				}
				else
				{
					num112 = 413;
					num235 = 装备升级率;
				}
				装备升级率 = num235;
				str = "装备升级率 ";
				num112 = 444;
				double num236;
				if (Config.IniReadValue("GameServer", "首饰升级率").Length != 0)
				{
					num112 = 727;
					num112 = 919;
					num236 = double.Parse(Config.IniReadValue("GameServer", "首饰升级率"));
				}
				else
				{
					num112 = 634;
					num236 = 首饰升级率;
				}
				首饰升级率 = num236;
				str = "首饰升级率 ";
				num112 = 1032;
				int num237;
				if (Config.IniReadValue("GameServer", "元宝合成").Trim().Length != 0)
				{
					num112 = 672;
					num112 = 979;
					num237 = int.Parse(Config.IniReadValue("GameServer", "元宝合成").Trim());
				}
				else
				{
					num112 = 1006;
					num237 = 元宝合成;
				}
				元宝合成 = num237;
				str = "元宝合成 ";
				num112 = 867;
				int num238;
				if (Config.IniReadValue("GameServer", "Encrypt").Trim().Length != 0)
				{
					num112 = 675;
					num112 = 707;
					num238 = int.Parse(Config.IniReadValue("GameServer", "Encrypt").Trim());
				}
				else
				{
					num112 = 1018;
					num238 = 是否加密;
				}
				是否加密 = num238;
				str = "是否加密 ";
				加密密钥 = Config.IniReadValue("GameServer", "EncryptionKey").Trim();
				str = "加密密钥 ";
				num112 = 194;
				int num240;
				if (Config.IniReadValue("GameServer", "VersionVerification时间").Trim().Length != 0)
				{
					num112 = 108;
					num112 = 185;
					num240 = int.Parse(Config.IniReadValue("GameServer", "VersionVerification时间").Trim());
				}
				else
				{
					num112 = 719;
					num240 = VersionVerification时间;
				}
				VersionVerification时间 = num240;
				str = "VersionVerification时间 ";
				num112 = 218;
				int vip上线公告;
				if (Config.IniReadValue("GameServer", "Vip上线公告").Trim().Length != 0)
				{
					num112 = 645;
					num112 = 65;
					vip上线公告 = int.Parse(Config.IniReadValue("GameServer", "Vip上线公告").Trim());
				}
				else
				{
					num112 = 985;
					vip上线公告 = Vip上线公告;
				}
				Vip上线公告 = vip上线公告;
				str = "Vip上线公告 ";
				num112 = 159;
				string vip上线公告内容;
				if (Config.IniReadValue("GameServer", "Vip上线公告内容").Trim().Length != 0)
				{
					num112 = 369;
					num112 = 632;
					vip上线公告内容 = Config.IniReadValue("GameServer", "Vip上线公告内容").Trim();
				}
				else
				{
					num112 = 1225;
					vip上线公告内容 = Vip上线公告内容;
				}
				Vip上线公告内容 = vip上线公告内容;
				str = "Vip上线公告内容 ";
				VIP地图 = Config.IniReadValue("GameServer", "VIP地图").Trim();
				str = "VIP地图 ";
				num112 = 468;
				int num241;
				if (Config.IniReadValue("GameServer", "普通上线公告").Trim().Length != 0)
				{
					num112 = 563;
					num112 = 1120;
					num241 = int.Parse(Config.IniReadValue("GameServer", "普通上线公告").Trim());
				}
				else
				{
					num112 = 1103;
					num241 = 普通上线公告;
				}
				普通上线公告 = num241;
				str = "普通上线公告 ";
				num112 = 312;
				string text;
				if (Config.IniReadValue("GameServer", "普通上线公告内容").Trim().Length != 0)
				{
					num112 = 849;
					num112 = 977;
					text = Config.IniReadValue("GameServer", "普通上线公告内容").Trim();
				}
				else
				{
					num112 = 653;
					text = 普通上线公告内容;
				}
				普通上线公告内容 = text;
				str = "普通上线公告内容 ";
				num112 = 125;
				int num242;
				if (Config.IniReadValue("GameServer", "查非法物品").Trim().Length != 0)
				{
					num112 = 631;
					num112 = 855;
					num242 = int.Parse(Config.IniReadValue("GameServer", "查非法物品").Trim());
				}
				else
				{
					num112 = 99;
					num242 = 查非法物品;
				}
				查非法物品 = num242;
				str = "查非法物品 ";
				num112 = 762;
				bool flag;
				if (Config.IniReadValue("GameServer", "查绑定非法物品").Trim().Length != 0)
				{
					num112 = 1078;
					num112 = 874;
					flag = (Config.IniReadValue("GameServer", "查绑定非法物品").Trim() == "1");
				}
				else
				{
					num112 = 716;
					flag = 查绑定非法物品;
				}
				查绑定非法物品 = flag;
				str = "查绑定非法物品 ";
				num112 = 391;
				int num243;
				if (Config.IniReadValue("GameServer", "查非法物品操作").Trim().Length != 0)
				{
					num112 = 1147;
					num112 = 869;
					num243 = int.Parse(Config.IniReadValue("GameServer", "查非法物品操作").Trim());
				}
				else
				{
					num112 = 205;
					num243 = 查非法物品操作;
				}
				查非法物品操作 = num243;
				str = "查非法物品操作 ";
				num112 = 155;
				int num244;
				if (Config.IniReadValue("GameServer", "物品最高攻击值").Trim().Length != 0)
				{
					num112 = 802;
					num112 = 761;
					num244 = int.Parse(Config.IniReadValue("GameServer", "物品最高攻击值").Trim());
				}
				else
				{
					num112 = 160;
					num244 = 物品最高攻击值;
				}
				物品最高攻击值 = num244;
				str = "物品最高攻击值 ";
				num112 = 315;
				int num245;
				if (Config.IniReadValue("GameServer", "物品最高防御值").Trim().Length != 0)
				{
					num112 = 1173;
					num112 = 1231;
					num245 = int.Parse(Config.IniReadValue("GameServer", "物品最高防御值").Trim());
				}
				else
				{
					num112 = 305;
					num245 = 物品最高防御值;
				}
				物品最高防御值 = num245;
				str = "物品最高防御值 ";
				num112 = 50;
				int num246;
				if (Config.IniReadValue("GameServer", "物品最高生命值").Trim().Length != 0)
				{
					num112 = 793;
					num112 = 8;
					num246 = int.Parse(Config.IniReadValue("GameServer", "物品最高生命值").Trim());
				}
				else
				{
					num112 = 295;
					num246 = 物品最高生命值;
				}
				物品最高生命值 = num246;
				str = "物品最高生命值 ";
				num112 = 1123;
				int num247;
				if (Config.IniReadValue("GameServer", "物品最高内功值").Trim().Length != 0)
				{
					num112 = 1171;
					num112 = 740;
					num247 = int.Parse(Config.IniReadValue("GameServer", "物品最高内功值").Trim());
				}
				else
				{
					num112 = 926;
					num247 = 物品最高内功值;
				}
				物品最高内功值 = num247;
				str = "物品最高内功值 ";
				num112 = 1222;
				int num248;
				if (Config.IniReadValue("GameServer", "物品最高命中值").Trim().Length != 0)
				{
					num112 = 679;
					num112 = 1048;
					num248 = int.Parse(Config.IniReadValue("GameServer", "物品最高命中值").Trim());
				}
				else
				{
					num112 = 213;
					num248 = 物品最高命中值;
				}
				物品最高命中值 = num248;
				str = "物品最高命中值 ";
				num112 = 1023;
				int num249;
				if (Config.IniReadValue("GameServer", "物品最高回避值").Trim().Length != 0)
				{
					num112 = 346;
					num112 = 888;
					num249 = int.Parse(Config.IniReadValue("GameServer", "物品最高回避值").Trim());
				}
				else
				{
					num112 = 787;
					num249 = 物品最高回避值;
				}
				物品最高回避值 = num249;
				str = "物品最高回避值 ";
				num112 = 1052;
				int num251;
				if (Config.IniReadValue("GameServer", "物品最高武功值").Trim().Length != 0)
				{
					num112 = 1063;
					num112 = 120;
					num251 = int.Parse(Config.IniReadValue("GameServer", "物品最高武功值").Trim());
				}
				else
				{
					num112 = 746;
					num251 = 物品最高武功值;
				}
				物品最高武功值 = num251;
				str = "物品最高武功值 ";
				num112 = 206;
				int num252;
				if (Config.IniReadValue("GameServer", "物品最高气功值").Trim().Length != 0)
				{
					num112 = 264;
					num112 = 594;
					num252 = int.Parse(Config.IniReadValue("GameServer", "物品最高气功值").Trim());
				}
				else
				{
					num112 = 530;
					num252 = 物品最高气功值;
				}
				物品最高气功值 = num252;
				str = "物品最高气功值 ";
				num112 = 208;
				int num253;
				if (Config.IniReadValue("GameServer", "物品最高合成值").Trim().Length != 0)
				{
					num112 = 154;
					num112 = 282;
					num253 = int.Parse(Config.IniReadValue("GameServer", "物品最高合成值").Trim());
				}
				else
				{
					num112 = 638;
					num253 = 物品最高合成值;
				}
				物品最高合成值 = num253;
				str = "物品最高合成值 ";
				num112 = 105;
				int num254;
				if (Config.IniReadValue("GameServer", "物品最高附魂值").Trim().Length != 0)
				{
					num112 = 475;
					num112 = 298;
					num254 = int.Parse(Config.IniReadValue("GameServer", "物品最高附魂值").Trim());
				}
				else
				{
					num112 = 1070;
					num254 = 物品最高附魂值;
				}
				物品最高附魂值 = num254;
				str = "物品最高附魂值 ";
				num112 = 1075;
				int num255;
				if (Config.IniReadValue("GameServer", "物品最高武防值").Trim().Length != 0)
				{
					num112 = 600;
					num112 = 41;
					num255 = int.Parse(Config.IniReadValue("GameServer", "物品最高武防值").Trim());
				}
				else
				{
					num112 = 182;
					num255 = 物品最高武防值;
				}
				物品最高武防值 = num255;
				str = "物品最高武防值 ";
				num112 = 1028;
				int num256;
				if (Config.IniReadValue("GameServer", "PowerWarRewardType").Trim().Length != 0)
				{
					num112 = 492;
					num112 = 471;
					num256 = int.Parse(Config.IniReadValue("GameServer", "PowerWarRewardType").Trim());
				}
				else
				{
					num112 = 643;
					num256 = 势力战奖励类型;
				}
				势力战奖励类型 = num256;
				str = "势力战奖励类型 ";
				num112 = 1035;
				int num257;
				if (Config.IniReadValue("GameServer", "TheNumberOfPowerWarRewards").Trim().Length != 0)
				{
					num112 = 134;
					num112 = 69;
					num257 = int.Parse(Config.IniReadValue("GameServer", "TheNumberOfPowerWarRewards").Trim());
				}
				else
				{
					num112 = 11;
					num257 = 势力战奖励数量;
				}
				势力战奖励数量 = num257;
				str = "势力战奖励数量 ";
				势力战奖励属性 = Config.IniReadValue("GameServer", "势力战奖励属性").Trim();
				str = "势力战奖励属性 ";
				num112 = 109;
				int num258;
				if (Config.IniReadValue("GameServer", "势力战奖励套装").Trim().Length == 0)
				{
					num112 = 836;
					num112 = 863;
					num258 = 0;
				}
				else
				{
					num112 = 417;
					num258 = int.Parse(Config.IniReadValue("GameServer", "势力战奖励套装").Trim());
				}
				势力战奖励套装 = num258;
				str = "势力战奖励套装 ";
				势力战奖励物品 = Config.IniReadValue("GameServer", "势力战奖励物品").Trim();
				str = "势力战奖励物品 ";
				num112 = 97;
				int num259;
				if (Config.IniReadValue("GameServer", "势力战随机奖励盒子ID").Trim().Length == 0)
				{
					num112 = 147;
					num112 = 1085;
					num259 = 0;
				}
				else
				{
					num112 = 1106;
					num259 = int.Parse(Config.IniReadValue("GameServer", "势力战随机奖励盒子ID").Trim());
				}
				势力战随机奖励盒子ID = num259;
				str = "势力战随机奖励盒子ID ";
				num112 = 6;
				string sqlJl;
				if (Config.IniReadValue("GameServer", "SqlJl").Trim().Length != 0)
				{
					num112 = 1101;
					num112 = 1088;
					sqlJl = Config.IniReadValue("GameServer", "SqlJl").Trim();
				}
				else
				{
					num112 = 491;
					sqlJl = SqlJl;
				}
				SqlJl = sqlJl;
				str = "SqlJl ";
				num112 = 54;
				int num260;
				if (Config.IniReadValue("GameServer", "自动存档").Trim().Length != 0)
				{
					num112 = 1134;
					num112 = 239;
					num260 = int.Parse(Config.IniReadValue("GameServer", "自动存档").Trim());
				}
				else
				{
					num112 = 1181;
					num260 = 自动存档;
				}
				自动存档 = num260;
				str = "自动存档 ";
				num112 = 805;
				int num262;
				if (Config.IniReadValue("GameServer", "ItemRecord").Trim().Length != 0)
				{
					num112 = 486;
					num112 = 891;
					num262 = int.Parse(Config.IniReadValue("GameServer", "ItemRecord").Trim());
				}
				else
				{
					num112 = 969;
					num262 = 物品记录;
				}
				物品记录 = num262;
				str = "物品记录 ";
				num112 = 936;
				int num263;
				if (Config.IniReadValue("GameServer", "LoginRecord").Trim().Length != 0)
				{
					num112 = 1042;
					num112 = 79;
					num263 = int.Parse(Config.IniReadValue("GameServer", "LoginRecord").Trim());
				}
				else
				{
					num112 = 603;
					num263 = 登陆记录;
				}
				登陆记录 = num263;
				str = "登陆记录 ";
				num112 = 403;
				int num264;
				if (Config.IniReadValue("GameServer", "掉落记录").Trim().Length != 0)
				{
					num112 = 1214;
					num112 = 922;
					num264 = int.Parse(Config.IniReadValue("GameServer", "掉落记录").Trim());
				}
				else
				{
					num112 = 289;
					num264 = 掉落记录;
				}
				掉落记录 = num264;
				str = "掉落记录 ";
				num112 = 254;
				int num265;
				if (Config.IniReadValue("GameServer", "药品记录").Trim().Length != 0)
				{
					num112 = 573;
					num112 = 149;
					num265 = int.Parse(Config.IniReadValue("GameServer", "药品记录").Trim());
				}
				else
				{
					num112 = 614;
					num265 = 药品记录;
				}
				药品记录 = num265;
				str = "药品记录 ";
				num112 = 456;
				int num266;
				if (Config.IniReadValue("GameServer", "合成记录").Trim().Length != 0)
				{
					num112 = 904;
					num112 = 952;
					num266 = int.Parse(Config.IniReadValue("GameServer", "合成记录").Trim());
				}
				else
				{
					num112 = 1059;
					num266 = 合成记录;
				}
				合成记录 = num266;
				str = "合成记录 ";
				num112 = 440;
				int num267;
				if (Config.IniReadValue("GameServer", "商店记录").Trim().Length != 0)
				{
					num112 = 352;
					num112 = 237;
					num267 = int.Parse(Config.IniReadValue("GameServer", "商店记录").Trim());
				}
				else
				{
					num112 = 47;
					num267 = 商店记录;
				}
				商店记录 = num267;
				str = "商店记录 ";
				num112 = 974;
				int num268;
				if (Config.IniReadValue("GameServer", "记录保存天数").Trim().Length != 0)
				{
					num112 = 138;
					num112 = 1227;
					num268 = int.Parse(Config.IniReadValue("GameServer", "记录保存天数").Trim());
				}
				else
				{
					num112 = 71;
					num268 = 记录保存天数;
				}
				记录保存天数 = num268;
				str = "记录保存天数 ";
				num112 = 1174;
				int num269;
				if (Config.IniReadValue("GameServer", "元宝检测").Trim().Length != 0)
				{
					num112 = 379;
					num112 = 84;
					num269 = int.Parse(Config.IniReadValue("GameServer", "元宝检测").Trim());
				}
				else
				{
					num112 = 519;
					num269 = 元宝检测;
				}
				元宝检测 = num269;
				str = "元宝检测";
				num112 = 85;
				int num270;
				if (Config.IniReadValue("GameServer", "PlugInKillingTime").Trim().Length != 0)
				{
					num112 = 1079;
					num112 = 211;
					num270 = int.Parse(Config.IniReadValue("GameServer", "PlugInKillingTime").Trim());
				}
				else
				{
					num112 = 223;
					num270 = 外挂打怪时间;
				}
				外挂打怪时间 = num270;
				str = "外挂打怪时间 ";
				num112 = 763;
				int num271;
				if (Config.IniReadValue("GameServer", "外挂PK时间").Trim().Length != 0)
				{
					num112 = 336;
					num112 = 738;
					num271 = int.Parse(Config.IniReadValue("GameServer", "外挂PK时间").Trim());
				}
				else
				{
					num112 = 393;
					num271 = 外挂PK时间;
				}
				外挂PK时间 = num271;
				str = "外挂PK时间 ";
				num112 = 415;
				int num273;
				if (Config.IniReadValue("GameServer", "升天技能等级加成").Trim().Length != 0)
				{
					num112 = 900;
					num112 = 536;
					num273 = int.Parse(Config.IniReadValue("GameServer", "升天技能等级加成").Trim());
				}
				else
				{
					num112 = 895;
					num273 = 1;
				}
				升天技能等级加成 = num273;
				str = "升天技能等级加成 ";
				num112 = 328;
				int num274;
				if (Config.IniReadValue("GameServer", "组队级别限制").Trim().Length == 0)
				{
					num112 = 245;
					num112 = 518;
					num274 = 0;
				}
				else
				{
					num112 = 221;
					num274 = int.Parse(Config.IniReadValue("GameServer", "组队级别限制").Trim());
				}
				组队级别限制 = num274;
				str = "组队级别限制 ";
				num112 = 770;
				int num275;
				if (Config.IniReadValue("GameServer", "WhetherToEnableTheNoviceOnlineSetting").Trim().Length == 0)
				{
					num112 = 137;
					num112 = 733;
					num275 = 0;
				}
				else
				{
					num112 = 602;
					num275 = int.Parse(Config.IniReadValue("GameServer", "WhetherToEnableTheNoviceOnlineSetting").Trim());
				}
				是否开启新手上线设置 = num275;
				str = "是否开启新手上线设置 ";
				num112 = 654;
				int num276;
				if (Config.IniReadValue("GameServer", "OnlineLevel").Trim().Length == 0)
				{
					num112 = 380;
					num112 = 140;
					num276 = 0;
				}
				else
				{
					num112 = 963;
					num276 = int.Parse(Config.IniReadValue("GameServer", "OnlineLevel").Trim());
				}
				上线等级 = num276;
				str = "上线等级 ";
				num112 = 510;
				int num277;
				if (Config.IniReadValue("GameServer", "OnlineGiftPackageSet").Trim().Length == 0)
				{
					num112 = 1043;
					num112 = 847;
					num277 = 0;
				}
				else
				{
					num112 = 227;
					num277 = int.Parse(Config.IniReadValue("GameServer", "OnlineGiftPackageSet").Trim());
				}
				上线送礼包套装 = num277;
				str = "上线送礼包套装 ";
				num112 = 877;
				int num278;
				if (Config.IniReadValue("GameServer", "是否开启银票兑换元宝").Trim().Length == 0)
				{
					num112 = 408;
					num112 = 511;
					num278 = 0;
				}
				else
				{
					num112 = 114;
					num278 = int.Parse(Config.IniReadValue("GameServer", "是否开启银票兑换元宝").Trim());
				}
				是否开启银票兑换元宝 = num278;
				str = "是否开启银票兑换元宝 ";
				num112 = 262;
				int num279;
				if (Config.IniReadValue("GameServer", "银票兑换元宝").Trim().Length == 0)
				{
					num112 = 896;
					num112 = 759;
					num279 = 0;
				}
				else
				{
					num112 = 1054;
					num279 = int.Parse(Config.IniReadValue("GameServer", "银票兑换元宝").Trim());
				}
				银票兑换元宝 = num279;
				str = "银票兑换元宝 ";
				num112 = 299;
				int num280;
				if (Config.IniReadValue("GameServer", "是否开启挂机奖励").Trim().Length == 0)
				{
					num112 = 217;
					num112 = 548;
					num280 = 0;
				}
				else
				{
					num112 = 584;
					num280 = int.Parse(Config.IniReadValue("GameServer", "是否开启挂机奖励").Trim());
				}
				是否开启挂机奖励 = num280;
				str = "是否开启挂机奖励 ";
				num112 = 811;
				int num281;
				if (Config.IniReadValue("GameServer", "挂机奖励时间周期").Trim().Length == 0)
				{
					num112 = 1127;
					num112 = 637;
					num281 = 0;
				}
				else
				{
					num112 = 694;
					num281 = int.Parse(Config.IniReadValue("GameServer", "挂机奖励时间周期").Trim());
				}
				挂机奖励时间周期 = num281;
				str = "挂机奖励时间周期 ";
				num112 = 605;
				int num282;
				if (Config.IniReadValue("GameServer", "挂机奖励要求等级").Trim().Length == 0)
				{
					num112 = 1207;
					num112 = 68;
					num282 = 0;
				}
				else
				{
					num112 = 388;
					num282 = int.Parse(Config.IniReadValue("GameServer", "挂机奖励要求等级").Trim());
				}
				挂机奖励要求等级 = num282;
				str = "挂机奖励要求等级 ";
				num112 = 148;
				int num284;
				if (Config.IniReadValue("GameServer", "挂机奖励元宝").Trim().Length == 0)
				{
					num112 = 1218;
					num112 = 1162;
					num284 = 0;
				}
				else
				{
					num112 = 789;
					num284 = int.Parse(Config.IniReadValue("GameServer", "挂机奖励元宝").Trim());
				}
				挂机奖励元宝 = num284;
				num112 = 96;
				long num285;
				if (!(Config.IniReadValue("GameServer", "人物最大元宝数").Trim() == ""))
				{
					num112 = 421;
					num112 = 1221;
					num285 = long.Parse(Config.IniReadValue("GameServer", "人物最大元宝数").Trim());
				}
				else
				{
					num112 = 399;
					num285 = 2000000000L;
				}
				人物最大元宝数 = num285;
				升级会员需要属性 = Config.IniReadValue("GameServer", "升级会员需要属性").Trim();
				num112 = 142;
				int vIP挂机奖励元宝;
				if (Config.IniReadValue("GameServer", "VIP挂机奖励元宝").Trim().Length == 0)
				{
					num112 = 821;
					num112 = 520;
					vIP挂机奖励元宝 = 0;
				}
				else
				{
					num112 = 639;
					vIP挂机奖励元宝 = int.Parse(Config.IniReadValue("GameServer", "VIP挂机奖励元宝").Trim());
				}
				VIP挂机奖励元宝 = vIP挂机奖励元宝;
				num112 = 462;
				int num286;
				if (Config.IniReadValue("GameServer", "挂机奖励金钱").Trim().Length == 0)
				{
					num112 = 420;
					num112 = 778;
					num286 = 0;
				}
				else
				{
					num112 = 384;
					num286 = int.Parse(Config.IniReadValue("GameServer", "挂机奖励金钱").Trim());
				}
				挂机奖励金钱 = num286;
				str = "挂机奖励金钱 ";
				num112 = 595;
				int num287;
				if (Config.IniReadValue("GameServer", "挂机奖励武勋").Trim().Length == 0)
				{
					num112 = 49;
					num112 = 1184;
					num287 = 0;
				}
				else
				{
					num112 = 577;
					num287 = int.Parse(Config.IniReadValue("GameServer", "挂机奖励武勋").Trim());
				}
				挂机奖励武勋 = num287;
				str = "挂机奖励武勋 ";
				num112 = 233;
				int num288;
				if (Config.IniReadValue("GameServer", "挂机奖励武勋").Trim().Length == 0)
				{
					num112 = 549;
					num112 = 1105;
					num288 = 0;
				}
				else
				{
					num112 = 121;
					num288 = int.Parse(Config.IniReadValue("GameServer", "挂机奖励武勋").Trim());
				}
				挂机奖励武勋 = num288;
				str = "挂机奖励武勋 ";
				num112 = 831;
				int num289;
				if (Config.IniReadValue("GameServer", "挂机消除善恶").Trim().Length == 0)
				{
					num112 = 1194;
					num112 = 678;
					num289 = 0;
				}
				else
				{
					num112 = 428;
					num289 = int.Parse(Config.IniReadValue("GameServer", "挂机消除善恶").Trim());
				}
				挂机消除善恶 = num289;
				str = "挂机消除善恶 ";
				挂机双倍时间段 = Config.IniReadValue("GameServer", "挂机双倍时间段").Trim();
				离婚命令 = Config.IniReadValue("GameServer", "离婚命令").Trim();
				str = "挂机双倍时间段 ";
				挂机双倍区域BOSS = Config.IniReadValue("GameServer", "挂机双倍区域BOSS").Trim();
				str = "挂机双倍区域BOSS ";
				num112 = 1036;
				int num290;
				if (Config.IniReadValue("GameServer", "挂机消除宠物忠诚度").Trim().Length == 0)
				{
					num112 = 843;
					num112 = 263;
					num290 = 0;
				}
				else
				{
					num112 = 422;
					num290 = int.Parse(Config.IniReadValue("GameServer", "挂机消除宠物忠诚度").Trim());
				}
				挂机消除宠物忠诚度 = num290;
				str = "挂机消除宠物忠诚度 ";
				num112 = 615;
				int num291;
				if (Config.IniReadValue("GameServer", "获得经验等级差").Trim().Length != 0)
				{
					num112 = 258;
					num112 = 81;
					num291 = int.Parse(Config.IniReadValue("GameServer", "获得经验等级差").Trim());
				}
				else
				{
					num112 = 429;
					num291 = 15;
				}
				获得经验等级差 = num291;
				str = "获得经验等级差 ";
				num112 = 329;
				int num292;
				if (Config.IniReadValue("GameServer", "是否开启装备加解锁功能").Trim().Length == 0)
				{
					num112 = 726;
					num112 = 266;
					num292 = 0;
				}
				else
				{
					num112 = 960;
					num292 = int.Parse(Config.IniReadValue("GameServer", "是否开启装备加解锁功能").Trim());
				}
				是否开启装备加解锁功能 = num292;
				str = "是否开启装备加解锁功能 ";
				num112 = 734;
				int num293;
				if (Config.IniReadValue("GameServer", "装备加锁消耗元宝").Trim().Length == 0)
				{
					num112 = 924;
					num112 = 959;
					num293 = 0;
				}
				else
				{
					num112 = 880;
					num293 = int.Parse(Config.IniReadValue("GameServer", "装备加锁消耗元宝").Trim());
				}
				装备加锁消耗元宝 = num293;
				str = "装备加锁消耗元宝 ";
				num112 = 60;
				int num3;
				if (Config.IniReadValue("GameServer", "装备解锁消耗元宝").Trim().Length == 0)
				{
					num112 = 67;
					num112 = 606;
					num3 = 0;
				}
				else
				{
					num112 = 950;
					num3 = int.Parse(Config.IniReadValue("GameServer", "装备解锁消耗元宝").Trim());
				}
				装备解锁消耗元宝 = num3;
				str = "装备解锁消耗元宝 ";
				num112 = 984;
				int num4;
				if (Config.IniReadValue("GameServer", "单次交易元宝数量上限").Trim().Length != 0)
				{
					num112 = 1031;
					num112 = 1033;
					num4 = int.Parse(Config.IniReadValue("GameServer", "单次交易元宝数量上限").Trim());
				}
				else
				{
					num112 = 861;
					num4 = 单次交易元宝数量上限;
				}
				单次交易元宝数量上限 = num4;
				str = "单次交易元宝数量上限 ";
				num112 = 1161;
				int num5;
				if (Config.IniReadValue("GameServer", "帐号总元宝上限").Trim().Length != 0)
				{
					num112 = 848;
					num112 = 472;
					num5 = int.Parse(Config.IniReadValue("GameServer", "帐号总元宝上限").Trim());
				}
				else
				{
					num112 = 1197;
					num5 = 帐号总元宝上限;
				}
				帐号总元宝上限 = num5;
				str = "帐号总元宝上限 ";
				num112 = 1019;
				int num6;
				if (Config.IniReadValue("GameServer", "元宝检测操作").Trim().Length != 0)
				{
					num112 = 1129;
					num112 = 437;
					num6 = int.Parse(Config.IniReadValue("GameServer", "元宝检测操作").Trim());
				}
				else
				{
					num112 = 1208;
					num6 = 元宝检测操作;
				}
				元宝检测操作 = num6;
				str = "元宝检测操作 ";
				num112 = 1132;
				int num7;
				if (Config.IniReadValue("GameServer", "是否开启武勋系统").Trim().Length != 0)
				{
					num112 = 1001;
					num112 = 153;
					num7 = int.Parse(Config.IniReadValue("GameServer", "是否开启武勋系统").Trim());
				}
				else
				{
					num112 = 165;
					num7 = 是否开启武勋系统;
				}
				是否开启武勋系统 = num7;
				str = "是否开启武勋系统 ";
				num112 = 21;
				int pK等级差;
				if (Config.IniReadValue("GameServer", "PK等级差").Trim().Length != 0)
				{
					num112 = 506;
					num112 = 585;
					pK等级差 = int.Parse(Config.IniReadValue("GameServer", "PK等级差").Trim());
				}
				else
				{
					num112 = 313;
					pK等级差 = PK等级差;
				}
				PK等级差 = pK等级差;
				str = "PK等级差 ";
				num112 = 628;
				int num8;
				if (Config.IniReadValue("GameServer", "武勋保护等级").Trim().Length == 0)
				{
					num112 = 291;
					num112 = 533;
					num8 = 0;
				}
				else
				{
					num112 = 98;
					num8 = int.Parse(Config.IniReadValue("GameServer", "武勋保护等级").Trim());
				}
				武勋保护等级 = num8;
				str = "武勋保护等级 ";
				死亡减少武勋数量 = Config.IniReadValue("GameServer", "死亡减少武勋数量").Trim();
				str = "死亡减少武勋数量 ";
				系统回收数量 = Config.IniReadValue("GameServer", "系统回收数量").Trim();
				str = "系统回收数量 ";
				再造金刚石攻击 = Config.IniReadValue("GameServer", "再造金刚石攻击").Trim();
				str = "再造金刚石攻击 ";
				再造金刚石追伤 = Config.IniReadValue("GameServer", "再造金刚石追伤").Trim();
				str = "再造金刚石追伤 ";
				再造金刚石武功 = Config.IniReadValue("GameServer", "再造金刚石武功").Trim();
				str = "再造金刚石武功 ";
				再造金刚石命中 = Config.IniReadValue("GameServer", "再造金刚石命中").Trim();
				str = "再造金刚石命中 ";
				再造金刚石生命 = Config.IniReadValue("GameServer", "再造金刚石生命").Trim();
				str = "再造金刚石生命 ";
				再造寒玉石防御 = Config.IniReadValue("GameServer", "再造寒玉石防御").Trim();
				str = "再造寒玉石防御 ";
				再造寒玉石回避 = Config.IniReadValue("GameServer", "再造寒玉石回避").Trim();
				str = "再造寒玉石回避 ";
				再造寒玉石生命 = Config.IniReadValue("GameServer", "再造寒玉石生命").Trim();
				str = "再造寒玉石生命 ";
				再造寒玉石内功 = Config.IniReadValue("GameServer", "再造寒玉石内功").Trim();
				str = "再造寒玉石内功 ";
				再造寒玉石武防 = Config.IniReadValue("GameServer", "再造寒玉石武防").Trim();
				str = "再造寒玉石武防 ";
				num112 = 345;
				double num9;
				if (!(Config.IniReadValue("GameServer", "StrengthenFirstSynthesisRate") == ""))
				{
					num112 = 553;
					num112 = 131;
					num9 = double.Parse(Config.IniReadValue("GameServer", "StrengthenFirstSynthesisRate"));
				}
				else
				{
					num112 = 469;
					num9 = 强化一合成率;
				}
				强化一合成率 = num9;
				str = "强化一合成率 ";
				num112 = 1097;
				double num10;
				if (!(Config.IniReadValue("GameServer", "StrengthenSecondSynthesisRate") == ""))
				{
					num112 = 669;
					num112 = 866;
					num10 = double.Parse(Config.IniReadValue("GameServer", "StrengthenSecondSynthesisRate"));
				}
				else
				{
					num112 = 1073;
					num10 = 强化二合成率;
				}
				强化二合成率 = num10;
				str = "强化二合成率 ";
				num112 = 1150;
				double num11;
				if (!(Config.IniReadValue("GameServer", "StrengthenThirdSynthesisRate") == ""))
				{
					num112 = 1176;
					num112 = 455;
					num11 = double.Parse(Config.IniReadValue("GameServer", "StrengthenThirdSynthesisRate"));
				}
				else
				{
					num112 = 372;
					num11 = 强化三合成率;
				}
				强化三合成率 = num11;
				str = "强化三合成率 ";
				num112 = 616;
				double num12;
				if (!(Config.IniReadValue("GameServer", "StrengthenFourSynthesisRate") == ""))
				{
					num112 = 1195;
					num112 = 700;
					num12 = double.Parse(Config.IniReadValue("GameServer", "StrengthenFourSynthesisRate"));
				}
				else
				{
					num112 = 15;
					num12 = 强化四合成率;
				}
				强化四合成率 = num12;
				str = "强化四合成率 ";
				num112 = 1030;
				double num14;
				if (!(Config.IniReadValue("GameServer", "StrengthenFiveSynthesisRate") == ""))
				{
					num112 = 234;
					num112 = 309;
					num14 = double.Parse(Config.IniReadValue("GameServer", "StrengthenFiveSynthesisRate"));
				}
				else
				{
					num112 = 75;
					num14 = 强化五合成率;
				}
				强化五合成率 = num14;
				str = "强化五合成率 ";
				num112 = 604;
				double num15;
				if (!(Config.IniReadValue("GameServer", "StrengthenSixSynthesisRate") == ""))
				{
					num112 = 661;
					num112 = 812;
					num15 = double.Parse(Config.IniReadValue("GameServer", "StrengthenSixSynthesisRate"));
				}
				else
				{
					num112 = 667;
					num15 = 强化六合成率;
				}
				强化六合成率 = num15;
				str = "强化六合成率 ";
				num112 = 693;
				double num16;
				if (!(Config.IniReadValue("GameServer", "StrengthenSevenSynthesisRate") == ""))
				{
					num112 = 14;
					num112 = 479;
					num16 = double.Parse(Config.IniReadValue("GameServer", "StrengthenSevenSynthesisRate"));
				}
				else
				{
					num112 = 1021;
					num16 = 强化七合成率;
				}
				强化七合成率 = num16;
				str = "强化七合成率 ";
				num112 = 620;
				double num17;
				if (!(Config.IniReadValue("GameServer", "StrengthenEightSynthesisRate") == ""))
				{
					num112 = 1189;
					num112 = 1155;
					num17 = double.Parse(Config.IniReadValue("GameServer", "StrengthenEightSynthesisRate"));
				}
				else
				{
					num112 = 801;
					num17 = 强化八合成率;
				}
				强化八合成率 = num17;
				str = "强化八合成率 ";
				num112 = 86;
				double num18;
				if (!(Config.IniReadValue("GameServer", "StrengthenNineSynthesisRate") == ""))
				{
					num112 = 526;
					num112 = 268;
					num18 = double.Parse(Config.IniReadValue("GameServer", "StrengthenNineSynthesisRate"));
				}
				else
				{
					num112 = 319;
					num18 = 强化九合成率;
				}
				强化九合成率 = num18;
				str = "强化九合成率 ";
				num112 = 1092;
				double num19;
				if (!(Config.IniReadValue("GameServer", "StrengthenTenSynthesisRate") == ""))
				{
					num112 = 400;
					num112 = 502;
					num19 = double.Parse(Config.IniReadValue("GameServer", "StrengthenTenSynthesisRate"));
				}
				else
				{
					num112 = 301;
					num19 = 强化十合成率;
				}
				强化十合成率 = num19;
				str = "强化十合成率 ";
				num112 = 293;
				double num20;
				if (!(Config.IniReadValue("GameServer", "StrengthenElevenSynthesisRate") == ""))
				{
					num112 = 1153;
					num112 = 1003;
					num20 = double.Parse(Config.IniReadValue("GameServer", "StrengthenElevenSynthesisRate"));
				}
				else
				{
					num112 = 539;
					num20 = 强化十一合成率;
				}
				强化十一合成率 = num20;
				str = "强化十一合成率 ";
				num112 = 210;
				double num21;
				if (!(Config.IniReadValue("GameServer", "StrengthenTwelveSynthesisRate") == ""))
				{
					num112 = 927;
					num112 = 552;
					num21 = double.Parse(Config.IniReadValue("GameServer", "StrengthenTwelveSynthesisRate"));
				}
				else
				{
					num112 = 1009;
					num21 = 强化十二合成率;
				}
				强化十二合成率 = num21;
				str = "强化十二合成率 ";
				num112 = 59;
				double num22;
				if (!(Config.IniReadValue("GameServer", "StrengthenThirteenSynthesisRate") == ""))
				{
					num112 = 445;
					num112 = 139;
					num22 = double.Parse(Config.IniReadValue("GameServer", "StrengthenThirteenSynthesisRate"));
				}
				else
				{
					num112 = 1086;
					num22 = 强化十三合成率;
				}
				强化十三合成率 = num22;
				str = "强化十三合成率 ";
				num112 = 575;
				double num23;
				if (!(Config.IniReadValue("GameServer", "StrengthenFourteenSynthesisRate") == ""))
				{
					num112 = 1233;
					num112 = 636;
					num23 = double.Parse(Config.IniReadValue("GameServer", "StrengthenFourteenSynthesisRate"));
				}
				else
				{
					num112 = 1060;
					num23 = 强化十四合成率;
				}
				强化十四合成率 = num23;
				str = "强化十四合成率 ";
				num112 = 2;
				double num25;
				if (!(Config.IniReadValue("GameServer", "StrengthenFifteenSynthesisRate") == ""))
				{
					num112 = 1183;
					num112 = 962;
					num25 = double.Parse(Config.IniReadValue("GameServer", "StrengthenFifteenSynthesisRate"));
				}
				else
				{
					num112 = 457;
					num25 = 强化十五合成率;
				}
				强化十五合成率 = num25;
				str = "强化十五合成率 ";
				num112 = 407;
				double num26;
				if (Config.IniReadValue("GameServer", "至尊强化率").Length != 0)
				{
					num112 = 53;
					num112 = 1014;
					num26 = double.Parse(Config.IniReadValue("GameServer", "至尊强化率"));
				}
				else
				{
					num112 = 0;
					num26 = 至尊强化率;
				}
				至尊强化率 = num26;
				str = "至尊强化率 ";
				num112 = 942;
				double num27;
				if (!(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong11") == ""))
				{
					num112 = 875;
					num112 = 720;
					num27 = double.Parse(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong11"));
				}
				else
				{
					num112 = 103;
					num27 = 至尊取玉强11;
				}
				至尊取玉强11 = num27;
				str = "至尊取玉强11 ";
				num112 = 247;
				double num28;
				if (!(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong12") == ""))
				{
					num112 = 77;
					num112 = 448;
					num28 = double.Parse(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong12"));
				}
				else
				{
					num112 = 709;
					num28 = 至尊取玉强12;
				}
				至尊取玉强12 = num28;
				str = "至尊取玉强12 ";
				num112 = 856;
				double num29;
				if (!(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong13") == ""))
				{
					num112 = 670;
					num112 = 715;
					num29 = double.Parse(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong13"));
				}
				else
				{
					num112 = 797;
					num29 = 至尊取玉强13;
				}
				至尊取玉强13 = num29;
				str = "至尊取玉强13 ";
				num112 = 857;
				double num30;
				if (!(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong14") == ""))
				{
					num112 = 937;
					num112 = 35;
					num30 = double.Parse(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong14"));
				}
				else
				{
					num112 = 551;
					num30 = 至尊取玉强14;
				}
				至尊取玉强14 = num30;
				str = "至尊取玉强14 ";
				num112 = 1202;
				double num31;
				if (!(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong15") == ""))
				{
					num112 = 487;
					num112 = 22;
					num31 = double.Parse(Config.IniReadValue("GameServer", "SupremeTakeJadeStrong15"));
				}
				else
				{
					num112 = 1237;
					num31 = 至尊取玉强15;
				}
				至尊取玉强15 = num31;
				str = "至尊取玉强15 ";
				至高无上称号奖励 = Config.IniReadValue("GameServer", "SupremeTitleReward").Trim().Split(';');
				str = "至高无上称号奖励 ";
				举世无双称号奖励 = Config.IniReadValue("GameServer", "UnparalleledTitleReward").Trim().Split(';');
				str = "举世无双称号奖励 ";
				雄霸天下称号奖励 = Config.IniReadValue("GameServer", "DominationOfTheWorldTitleReward").Trim().Split(';');
				str = "雄霸天下称号奖励 ";
				孤胆英雄称号奖励 = Config.IniReadValue("GameServer", "LonelyHeroTitleReward").Trim().Split(';');
				str = "孤胆英雄称号奖励 ";
				英雄豪杰称号奖励 = Config.IniReadValue("GameServer", "HeroesAwardTitle").Trim().Split(';');
				str = "英雄豪杰称号奖励 ";
				num112 = 555;
				int num32;
				if (Config.IniReadValue("GameServer", "武器8阶段添加攻击").Trim() == "")
				{
					num112 = 758;
					num112 = 158;
					num32 = 0;
				}
				else
				{
					num112 = 443;
					num32 = int.Parse(Config.IniReadValue("GameServer", "武器8阶段添加攻击").Trim());
				}
				武器8阶段添加攻击 = num32;
				str = "武器8阶段添加攻击 ";
				num112 = 747;
				int num33;
				if (Config.IniReadValue("GameServer", "武器9阶段添加攻击").Trim() == "")
				{
					num112 = 589;
					num112 = 788;
					num33 = 0;
				}
				else
				{
					num112 = 453;
					num33 = int.Parse(Config.IniReadValue("GameServer", "武器9阶段添加攻击").Trim());
				}
				武器9阶段添加攻击 = num33;
				str = "武器9阶段添加攻击 ";
				num112 = 173;
				int num34;
				if (Config.IniReadValue("GameServer", "武器10阶段添加攻击").Trim() == "")
				{
					num112 = 567;
					num112 = 212;
					num34 = 0;
				}
				else
				{
					num112 = 459;
					num34 = int.Parse(Config.IniReadValue("GameServer", "武器10阶段添加攻击").Trim());
				}
				武器10阶段添加攻击 = num34;
				str = "武器10阶段添加攻击 ";
				num112 = 418;
				int num36;
				if (Config.IniReadValue("GameServer", "武器11阶段添加攻击").Trim() == "")
				{
					num112 = 523;
					num112 = 749;
					num36 = 0;
				}
				else
				{
					num112 = 117;
					num36 = int.Parse(Config.IniReadValue("GameServer", "武器11阶段添加攻击").Trim());
				}
				武器11阶段添加攻击 = num36;
				str = "武器11阶段添加攻击 ";
				num112 = 94;
				int num37;
				if (Config.IniReadValue("GameServer", "武器12阶段添加攻击").Trim() == "")
				{
					num112 = 777;
					num112 = 281;
					num37 = 0;
				}
				else
				{
					num112 = 609;
					num37 = int.Parse(Config.IniReadValue("GameServer", "武器12阶段添加攻击").Trim());
				}
				武器12阶段添加攻击 = num37;
				str = "武器12阶段添加攻击 ";
				num112 = 1084;
				int num38;
				if (Config.IniReadValue("GameServer", "武器13阶段添加攻击").Trim() == "")
				{
					num112 = 846;
					num112 = 837;
					num38 = 0;
				}
				else
				{
					num112 = 966;
					num38 = int.Parse(Config.IniReadValue("GameServer", "武器13阶段添加攻击").Trim());
				}
				武器13阶段添加攻击 = num38;
				str = "武器13阶段添加攻击 ";
				num112 = 1115;
				int num39;
				if (Config.IniReadValue("GameServer", "武器14阶段添加攻击").Trim() == "")
				{
					num112 = 930;
					num112 = 703;
					num39 = 0;
				}
				else
				{
					num112 = 773;
					num39 = int.Parse(Config.IniReadValue("GameServer", "武器14阶段添加攻击").Trim());
				}
				武器14阶段添加攻击 = num39;
				str = "武器14阶段添加攻击 ";
				num112 = 996;
				int num40;
				if (Config.IniReadValue("GameServer", "武器15阶段添加攻击").Trim() == "")
				{
					num112 = 191;
					num112 = 839;
					num40 = 0;
				}
				else
				{
					num112 = 333;
					num40 = int.Parse(Config.IniReadValue("GameServer", "武器15阶段添加攻击").Trim());
				}
				武器15阶段添加攻击 = num40;
				str = "武器15阶段添加攻击 ";
				num112 = 1016;
				int num41;
				if (Config.IniReadValue("GameServer", "衣服8阶段添加防御").Trim() == "")
				{
					num112 = 181;
					num112 = 844;
					num41 = 0;
				}
				else
				{
					num112 = 1212;
					num41 = int.Parse(Config.IniReadValue("GameServer", "衣服8阶段添加防御").Trim());
				}
				衣服8阶段添加防御 = num41;
				str = "衣服8阶段添加防御 ";
				num112 = 63;
				int num42;
				if (Config.IniReadValue("GameServer", "衣服9阶段添加防御").Trim() == "")
				{
					num112 = 261;
					num112 = 943;
					num42 = 0;
				}
				else
				{
					num112 = 416;
					num42 = int.Parse(Config.IniReadValue("GameServer", "衣服9阶段添加防御").Trim());
				}
				衣服9阶段添加防御 = num42;
				str = "衣服9阶段添加防御 ";
				num112 = 341;
				int num43;
				if (Config.IniReadValue("GameServer", "衣服10阶段添加防御").Trim() == "")
				{
					num112 = 1219;
					num112 = 175;
					num43 = 0;
				}
				else
				{
					num112 = 92;
					num43 = int.Parse(Config.IniReadValue("GameServer", "衣服10阶段添加防御").Trim());
				}
				衣服10阶段添加防御 = num43;
				str = "衣服10阶段添加防御 ";
				num112 = 90;
				int num44;
				if (Config.IniReadValue("GameServer", "衣服11阶段添加防御").Trim() == "")
				{
					num112 = 1160;
					num112 = 501;
					num44 = 0;
				}
				else
				{
					num112 = 322;
					num44 = int.Parse(Config.IniReadValue("GameServer", "衣服11阶段添加防御").Trim());
				}
				衣服11阶段添加防御 = num44;
				str = "衣服11阶段添加防御 ";
				num112 = 967;
				int num45;
				if (Config.IniReadValue("GameServer", "衣服12阶段添加防御").Trim() == "")
				{
					num112 = 769;
					num112 = 558;
					num45 = 0;
				}
				else
				{
					num112 = 406;
					num45 = int.Parse(Config.IniReadValue("GameServer", "衣服12阶段添加防御").Trim());
				}
				衣服12阶段添加防御 = num45;
				str = "衣服12阶段添加防御 ";
				num112 = 183;
				int num47;
				if (Config.IniReadValue("GameServer", "衣服13阶段添加防御").Trim() == "")
				{
					num112 = 1046;
					num112 = 995;
					num47 = 0;
				}
				else
				{
					num112 = 892;
					num47 = int.Parse(Config.IniReadValue("GameServer", "衣服13阶段添加防御").Trim());
				}
				衣服13阶段添加防御 = num47;
				str = "衣服13阶段添加防御 ";
				num112 = 23;
				int num48;
				if (Config.IniReadValue("GameServer", "衣服14阶段添加防御").Trim() == "")
				{
					num112 = 887;
					num112 = 1002;
					num48 = 0;
				}
				else
				{
					num112 = 690;
					num48 = int.Parse(Config.IniReadValue("GameServer", "衣服14阶段添加防御").Trim());
				}
				衣服14阶段添加防御 = num48;
				str = "衣服14阶段添加防御 ";
				num112 = 483;
				int num49;
				if (Config.IniReadValue("GameServer", "衣服15阶段添加防御").Trim() == "")
				{
					num112 = 656;
					num112 = 135;
					num49 = 0;
				}
				else
				{
					num112 = 964;
					num49 = int.Parse(Config.IniReadValue("GameServer", "衣服15阶段添加防御").Trim());
				}
				衣服15阶段添加防御 = num49;
				str = "衣服15阶段添加防御 ";
				num112 = 681;
				int num50;
				if (Config.IniReadValue("GameServer", "鞋子8阶段添加防御").Trim() == "")
				{
					num112 = 274;
					num112 = 438;
					num50 = 0;
				}
				else
				{
					num112 = 1004;
					num50 = int.Parse(Config.IniReadValue("GameServer", "鞋子8阶段添加防御").Trim());
				}
				鞋子8阶段添加防御 = num50;
				str = "鞋子8阶段添加防御 ";
				num112 = 363;
				int num51;
				if (Config.IniReadValue("GameServer", "鞋子9阶段添加防御").Trim() == "")
				{
					num112 = 794;
					num112 = 714;
					num51 = 0;
				}
				else
				{
					num112 = 57;
					num51 = int.Parse(Config.IniReadValue("GameServer", "鞋子9阶段添加防御").Trim());
				}
				鞋子9阶段添加防御 = num51;
				str = "鞋子9阶段添加防御 ";
				num112 = 1013;
				int num52;
				if (Config.IniReadValue("GameServer", "鞋子10阶段添加防御").Trim() == "")
				{
					num112 = 1198;
					num112 = 447;
					num52 = 0;
				}
				else
				{
					num112 = 386;
					num52 = int.Parse(Config.IniReadValue("GameServer", "鞋子10阶段添加防御").Trim());
				}
				鞋子10阶段添加防御 = num52;
				str = "鞋子10阶段添加防御 ";
				num112 = 278;
				int num53;
				if (Config.IniReadValue("GameServer", "鞋子11阶段添加防御").Trim() == "")
				{
					num112 = 731;
					num112 = 651;
					num53 = 0;
				}
				else
				{
					num112 = 100;
					num53 = int.Parse(Config.IniReadValue("GameServer", "鞋子11阶段添加防御").Trim());
				}
				鞋子11阶段添加防御 = num53;
				str = "鞋子11阶段添加防御 ";
				num112 = 34;
				int num54;
				if (Config.IniReadValue("GameServer", "鞋子12阶段添加防御").Trim() == "")
				{
					num112 = 752;
					num112 = 88;
					num54 = 0;
				}
				else
				{
					num112 = 1228;
					num54 = int.Parse(Config.IniReadValue("GameServer", "鞋子12阶段添加防御").Trim());
				}
				鞋子12阶段添加防御 = num54;
				str = "鞋子12阶段添加防御 ";
				num112 = 1199;
				int num55;
				if (Config.IniReadValue("GameServer", "鞋子13阶段添加防御").Trim() == "")
				{
					num112 = 550;
					num112 = 286;
					num55 = 0;
				}
				else
				{
					num112 = 1146;
					num55 = int.Parse(Config.IniReadValue("GameServer", "鞋子13阶段添加防御").Trim());
				}
				鞋子13阶段添加防御 = num55;
				str = "鞋子13阶段添加防御 ";
				num112 = 83;
				int num56;
				if (Config.IniReadValue("GameServer", "鞋子14阶段添加防御").Trim() == "")
				{
					num112 = 882;
					num112 = 830;
					num56 = 0;
				}
				else
				{
					num112 = 814;
					num56 = int.Parse(Config.IniReadValue("GameServer", "鞋子14阶段添加防御").Trim());
				}
				鞋子14阶段添加防御 = num56;
				str = "鞋子14阶段添加防御 ";
				num112 = 167;
				int num58;
				if (Config.IniReadValue("GameServer", "鞋子15阶段添加防御").Trim() == "")
				{
					num112 = 235;
					num112 = 815;
					num58 = 0;
				}
				else
				{
					num112 = 983;
					num58 = int.Parse(Config.IniReadValue("GameServer", "鞋子15阶段添加防御").Trim());
				}
				鞋子15阶段添加防御 = num58;
				str = "鞋子15阶段添加防御 ";
				num112 = 528;
				int num59;
				if (Config.IniReadValue("GameServer", "护手8阶段添加防御").Trim() == "")
				{
					num112 = 683;
					num112 = 494;
					num59 = 0;
				}
				else
				{
					num112 = 564;
					num59 = int.Parse(Config.IniReadValue("GameServer", "护手8阶段添加防御").Trim());
				}
				护手8阶段添加防御 = num59;
				str = "护手8阶段添加防御 ";
				num112 = 543;
				int num60;
				if (Config.IniReadValue("GameServer", "护手9阶段添加防御").Trim() == "")
				{
					num112 = 170;
					num112 = 565;
					num60 = 0;
				}
				else
				{
					num112 = 1068;
					num60 = int.Parse(Config.IniReadValue("GameServer", "护手9阶段添加防御").Trim());
				}
				护手9阶段添加防御 = num60;
				str = "护手9阶段添加防御 ";
				num112 = 946;
				int num61;
				if (Config.IniReadValue("GameServer", "护手10阶段添加防御").Trim() == "")
				{
					num112 = 666;
					num112 = 146;
					num61 = 0;
				}
				else
				{
					num112 = 1039;
					num61 = int.Parse(Config.IniReadValue("GameServer", "护手10阶段添加防御").Trim());
				}
				护手10阶段添加防御 = num61;
				str = "护手10阶段添加防御 ";
				num112 = 854;
				int num62;
				if (Config.IniReadValue("GameServer", "护手11阶段添加防御").Trim() == "")
				{
					num112 = 968;
					num112 = 325;
					num62 = 0;
				}
				else
				{
					num112 = 452;
					num62 = int.Parse(Config.IniReadValue("GameServer", "护手11阶段添加防御").Trim());
				}
				护手11阶段添加防御 = num62;
				str = "护手11阶段添加防御 ";
				num112 = 338;
				int num63;
				if (Config.IniReadValue("GameServer", "护手12阶段添加防御").Trim() == "")
				{
					num112 = 248;
					num112 = 1180;
					num63 = 0;
				}
				else
				{
					num112 = 1040;
					num63 = int.Parse(Config.IniReadValue("GameServer", "护手12阶段添加防御").Trim());
				}
				护手12阶段添加防御 = num63;
				str = "护手12阶段添加防御 ";
				num112 = 1152;
				int num64;
				if (Config.IniReadValue("GameServer", "护手13阶段添加防御").Trim() == "")
				{
					num112 = 480;
					num112 = 621;
					num64 = 0;
				}
				else
				{
					num112 = 24;
					num64 = int.Parse(Config.IniReadValue("GameServer", "护手13阶段添加防御").Trim());
				}
				护手13阶段添加防御 = num64;
				str = "护手13阶段添加防御 ";
				num112 = 360;
				int num65;
				if (Config.IniReadValue("GameServer", "护手14阶段添加防御").Trim() == "")
				{
					num112 = 27;
					num112 = 306;
					num65 = 0;
				}
				else
				{
					num112 = 842;
					num65 = int.Parse(Config.IniReadValue("GameServer", "护手14阶段添加防御").Trim());
				}
				护手14阶段添加防御 = num65;
				str = "护手14阶段添加防御 ";
				num112 = 535;
				int num66;
				if (Config.IniReadValue("GameServer", "护手15阶段添加防御").Trim() == "")
				{
					num112 = 431;
					num112 = 1144;
					num66 = 0;
				}
				else
				{
					num112 = 283;
					num66 = int.Parse(Config.IniReadValue("GameServer", "护手15阶段添加防御").Trim());
				}
				护手15阶段添加防御 = num66;
				str = "护手15阶段添加防御 ";
				num112 = 1166;
				int num67;
				if (Config.IniReadValue("GameServer", "内甲8阶段添加防御").Trim() == "")
				{
					num112 = 1112;
					num112 = 772;
					num67 = 0;
				}
				else
				{
					num112 = 630;
					num67 = int.Parse(Config.IniReadValue("GameServer", "内甲8阶段添加防御").Trim());
				}
				内甲8阶段添加防御 = num67;
				str = "内甲8阶段添加防御 ";
				num112 = 795;
				int num69;
				if (Config.IniReadValue("GameServer", "内甲9阶段添加防御").Trim() == "")
				{
					num112 = 1204;
					num112 = 95;
					num69 = 0;
				}
				else
				{
					num112 = 596;
					num69 = int.Parse(Config.IniReadValue("GameServer", "内甲9阶段添加防御").Trim());
				}
				内甲9阶段添加防御 = num69;
				str = "内甲9阶段添加防御 ";
				num112 = 629;
				int num70;
				if (Config.IniReadValue("GameServer", "内甲10阶段添加防御").Trim() == "")
				{
					num112 = 1109;
					num112 = 13;
					num70 = 0;
				}
				else
				{
					num112 = 31;
					num70 = int.Parse(Config.IniReadValue("GameServer", "内甲10阶段添加防御").Trim());
				}
				内甲10阶段添加防御 = num70;
				str = "内甲10阶段添加防御 ";
				num112 = 442;
				int num71;
				if (Config.IniReadValue("GameServer", "内甲11阶段添加防御").Trim() == "")
				{
					num112 = 981;
					num112 = 560;
					num71 = 0;
				}
				else
				{
					num112 = 945;
					num71 = int.Parse(Config.IniReadValue("GameServer", "内甲11阶段添加防御").Trim());
				}
				内甲11阶段添加防御 = num71;
				str = "内甲11阶段添加防御 ";
				num112 = 195;
				int num72;
				if (Config.IniReadValue("GameServer", "内甲12阶段添加防御").Trim() == "")
				{
					num112 = 74;
					num112 = 610;
					num72 = 0;
				}
				else
				{
					num112 = 1081;
					num72 = int.Parse(Config.IniReadValue("GameServer", "内甲12阶段添加防御").Trim());
				}
				内甲12阶段添加防御 = num72;
				str = "内甲12阶段添加防御 ";
				num112 = 933;
				int num73;
				if (Config.IniReadValue("GameServer", "内甲13阶段添加防御").Trim() == "")
				{
					num112 = 257;
					num112 = 580;
					num73 = 0;
				}
				else
				{
					num112 = 358;
					num73 = int.Parse(Config.IniReadValue("GameServer", "内甲13阶段添加防御").Trim());
				}
				内甲13阶段添加防御 = num73;
				str = "内甲13阶段添加防御 ";
				num112 = 568;
				int num74;
				if (Config.IniReadValue("GameServer", "内甲14阶段添加防御").Trim() == "")
				{
					num112 = 303;
					num112 = 611;
					num74 = 0;
				}
				else
				{
					num112 = 834;
					num74 = int.Parse(Config.IniReadValue("GameServer", "内甲14阶段添加防御").Trim());
				}
				内甲14阶段添加防御 = num74;
				str = "内甲14阶段添加防御 ";
				num112 = 381;
				int num75;
				if (Config.IniReadValue("GameServer", "内甲15阶段添加防御").Trim() == "")
				{
					num112 = 1091;
					num112 = 702;
					num75 = 0;
				}
				else
				{
					num112 = 1102;
					num75 = int.Parse(Config.IniReadValue("GameServer", "内甲15阶段添加防御").Trim());
				}
				内甲15阶段添加防御 = num75;
				str = "内甲15阶段添加防御 ";
				灵宠强化总概率 = Config.IniReadValue("GameServer", "灵宠强化总概率").Trim();
				str = "灵宠强化总概率 ";
				转生命令 = Config.IniReadValue("GameServer", "RebirthOrder").Trim();
				str = "转生命令 ";
				限制转生次数 = int.Parse(Config.IniReadValue("GameServer", "LimitTheNumberOfRebirths").Trim());
				str = "限制转生次数 ";
				转生属性上限 = Config.IniReadValue("GameServer", "ReincarnationAttributeUpperLimit").Trim();
				str = "转生属性上限 ";
				转生需要几转 = int.Parse(Config.IniReadValue("GameServer", "HowManyRevolutionsAreNeededForRebirth").Trim());
				str = "转生需要几转 ";
				转生降落几转 = int.Parse(Config.IniReadValue("GameServer", "RebirthAndLandingAFewRevolutions").Trim());
				str = "转生降落几转 ";
				转生需要等级 = int.Parse(Config.IniReadValue("GameServer", "ReincarnationRequirementLevel").Trim());
				str = "转生需要等级 ";
				转生回落等级 = int.Parse(Config.IniReadValue("GameServer", "RebirthFallLevel").Trim());
				str = "转生回落等级 ";
				转生奖励类型 = int.Parse(Config.IniReadValue("GameServer", "RebirthRewardType").Trim());
				str = "转生奖励类型 ";
				转生奖励数量 = int.Parse(Config.IniReadValue("GameServer", "RebirthRewardNumber").Trim());
				str = "转生奖励数量 ";
				转生次数领奖控制 = int.Parse(Config.IniReadValue("GameServer", "RebirthTimesToReceivePrizeControl").Trim());
				str = "转生次数领奖控制 ";
				是否开启等级奖励 = int.Parse(Config.IniReadValue("GameServer", "WhetherToTurnOnTheLevelReward").Trim());
				str = "是否开启等级奖励 ";
				转生获得属性 = Config.IniReadValue("GameServer", "ReincarnatedAttributes").Trim();
				str = "转生获得属性 ";
				转生奖励物品 = Config.IniReadValue("GameServer", "RebirthRewardItems").Trim();
				str = "转生奖励物品 ";
				转生奖励套装 = int.Parse(Config.IniReadValue("GameServer", "RebirthBonusSet").Trim());
				str = "转生奖励套装 ";
				转生公告 = int.Parse(Config.IniReadValue("GameServer", "RebirthAnnouncement").Trim());
				str = "转生公告 ";
				转生公告内容 = Config.IniReadValue("GameServer", "TheContentOfTheReincarnationAnnouncement").Trim();
				str = "转生公告内容 ";
				num112 = 748;
				double num76;
				if (!(Config.IniReadValue("GameServer", "灵宠强化一阶段概率") == ""))
				{
					num112 = 38;
					num112 = 913;
					num76 = double.Parse(Config.IniReadValue("GameServer", "灵宠强化一阶段概率"));
				}
				else
				{
					num112 = 841;
					num76 = 灵宠强化一阶段概率;
				}
				灵宠强化一阶段概率 = num76;
				str = "灵宠强化一阶段概率 ";
				num112 = 710;
				double num77;
				if (!(Config.IniReadValue("GameServer", "灵宠强化二阶段概率") == ""))
				{
					num112 = 706;
					num112 = 374;
					num77 = double.Parse(Config.IniReadValue("GameServer", "灵宠强化二阶段概率"));
				}
				else
				{
					num112 = 44;
					num77 = 灵宠强化二阶段概率;
				}
				灵宠强化二阶段概率 = num77;
				str = "灵宠强化二阶段概率 ";
				num112 = 809;
				double num78;
				if (!(Config.IniReadValue("GameServer", "灵宠强化三阶段概率") == ""))
				{
					num112 = 989;
					num112 = 1165;
					num78 = double.Parse(Config.IniReadValue("GameServer", "灵宠强化三阶段概率"));
				}
				else
				{
					num112 = 878;
					num78 = 灵宠强化三阶段概率;
				}
				灵宠强化三阶段概率 = num78;
				str = "灵宠强化三阶段概率 ";
				num112 = 657;
				double num80;
				if (!(Config.IniReadValue("GameServer", "灵宠强化四阶段概率") == ""))
				{
					num112 = 204;
					num112 = 460;
					num80 = double.Parse(Config.IniReadValue("GameServer", "灵宠强化四阶段概率"));
				}
				else
				{
					num112 = 174;
					num80 = 灵宠强化四阶段概率;
				}
				灵宠强化四阶段概率 = num80;
				str = "灵宠强化四阶段概率 ";
				num112 = 396;
				double num81;
				if (!(Config.IniReadValue("GameServer", "灵宠强化五阶段概率") == ""))
				{
					num112 = 46;
					num112 = 476;
					num81 = double.Parse(Config.IniReadValue("GameServer", "灵宠强化五阶段概率"));
				}
				else
				{
					num112 = 1055;
					num81 = 灵宠强化一阶段概率;
				}
				灵宠强化五阶段概率 = num81;
				str = "灵宠强化五阶段概率 ";
				num112 = 1223;
				double num82;
				if (!(Config.IniReadValue("GameServer", "灵宠强化六阶段概率") == ""))
				{
					num112 = 36;
					num112 = 705;
					num82 = double.Parse(Config.IniReadValue("GameServer", "灵宠强化六阶段概率"));
				}
				else
				{
					num112 = 364;
					num82 = 灵宠强化一阶段概率;
				}
				灵宠强化六阶段概率 = num82;
				str = "灵宠强化六阶段概率 ";
				num112 = 622;
				double num83;
				if (!(Config.IniReadValue("GameServer", "灵宠强化一阶段概率") == ""))
				{
					num112 = 202;
					num112 = 482;
					num83 = double.Parse(Config.IniReadValue("GameServer", "灵宠强化七阶段概率"));
				}
				else
				{
					num112 = 1118;
					num83 = 灵宠强化七阶段概率;
				}
				灵宠强化七阶段概率 = num83;
				str = "灵宠强化七阶段概率 ";
				num112 = 958;
				int num84;
				if (Config.IniReadValue("GameServer", "每次再造消耗设置").Trim().Length == 0)//1
				{
					num112 = 872;
					num112 = 498;
					num84 = 0;
				}
				else
				{
					num112 = 1015;
					num84 = int.Parse(Config.IniReadValue("GameServer", "每次再造消耗设置").Trim());//1
				}
				每次再造消耗设置 = num84;//1
				str = "灵宠强化三阶段概率 ";
				num112 = 796;
				int num85;
				if (Config.IniReadValue("GameServer", "每次消耗的数量").Trim().Length == 0)
				{
					num112 = 466;
					num112 = 3;
					num85 = 0;
				}
				else
				{
					num112 = 390;
					num85 = int.Parse(Config.IniReadValue("GameServer", "每次消耗的数量").Trim());
				}
				每次消耗的数量 = num85;
				str = "每次再造消耗设置 ";//1
				num112 = 280;
				double num86;
				if (Config.IniReadValue("GameServer", "武功防降低百分比").Trim().Length != 0)
				{
					num112 = 52;
					num112 = 1170;
					num86 = double.Parse(Config.IniReadValue("GameServer", "武功防降低百分比").Trim());
				}
				else
				{
					num112 = 1141;
					num86 = 武功防降低百分比;
				}
				num217 = num86;
				str = "num ";
				num112 = 458;
				double num87;
				if (Config.IniReadValue("GameServer", "武功攻击力百分比").Trim().Length != 0)
				{
					num112 = 920;
					num112 = 935;
					num87 = double.Parse(Config.IniReadValue("GameServer", "武功攻击力百分比").Trim());
				}
				else
				{
					num112 = 1056;
					num87 = 武功攻击力百分比;
				}
				武功攻击力百分比 = num87;
				str = "武功攻击力百分比 ";
				num112 = 1038;
				double num88;
				if (Config.IniReadValue("GameServer", "攻减防加乘").Trim().Length != 0)
				{
					num112 = 351;
					num112 = 687;
					num88 = double.Parse(Config.IniReadValue("GameServer", "攻减防加乘").Trim());
				}
				else
				{
					num112 = 1193;
					num88 = 攻减防加乘;
				}
				攻减防加乘 = num88;
				str = "攻减防加乘 ";
				num112 = 449;
				double num89;
				if (Config.IniReadValue("GameServer", "武功减武防加乘").Trim().Length != 0)
				{
					num112 = 1159;
					num112 = 398;
					num89 = double.Parse(Config.IniReadValue("GameServer", "武功减武防加乘").Trim());
				}
				else
				{
					num112 = 1104;
					num89 = 武功减武防加乘;
				}
				武功减武防加乘 = num89;
				str = "武功减武防加乘 ";
				num112 = 1206;
				if (武功防降低百分比 != num217)
				{
					num112 = 624;
					武功防降低百分比 = num217;
					enumerator = allConnectedChars.Values.GetEnumerator();
					num112 = 236;
					try
					{
						num112 = 1;
						while (true)
						{
							num112 = 3;
							if (!enumerator.MoveNext())
							{
								break;
							}
							Players current;
							current = enumerator.Current;
							current.计算人物装备数据();
							num112 = 4;
						}
						num112 = 2;
						num112 = 0;
					}
					finally
					{
						num112 = 1;
						while (true)
						{
							switch (num112)
							{
							case 0:
								break;
							default:
								if (enumerator != null)
								{
									num112 = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num112 = 0;
								continue;
							}
							break;
						}
					}
				}
				num112 = 405;
				int num91;
				if (Config.IniReadValue("GameServer", "心跳检测开关").Trim().Length == 0)
				{
					num112 = 129;
					num112 = 373;
					num91 = 0;
				}
				else
				{
					num112 = 188;
					num91 = int.Parse(Config.IniReadValue("GameServer", "心跳检测开关").Trim());
				}
				心跳检测开关 = num91;
				////
				int Debug_num;
				if (Config.IniReadValue("GameServer", "Debug").Trim().Length == 0)
				{
					Debug_num = 0;
				}
				else
				{
					num112 = 188;
					Debug_num = int.Parse(Config.IniReadValue("GameServer", "Debug").Trim());
				}
				World.Debug = Debug_num;

				num112 = 297;
				int num92;
				if (Config.IniReadValue("GameServer", "心跳检测操作").Trim().Length == 0)
				{
					num112 = 1111;
					num112 = 370;
					num92 = 0;
				}
				else
				{
					num112 = 908;
					num92 = int.Parse(Config.IniReadValue("GameServer", "心跳检测操作").Trim());
				}
				心跳检测操作 = num92;
				num112 = 613;
				int num93;
				if (Config.IniReadValue("GameServer", "心跳检测时间阀值").Trim().Length == 0)
				{
					num112 = 625;
					num112 = 331;
					num93 = 0;
				}
				else
				{
					num112 = 980;
					num93 = int.Parse(Config.IniReadValue("GameServer", "心跳检测时间阀值").Trim());
				}
				心跳检测时间阀值 = num93;
				num112 = 574;
				int num94;
				if (Config.IniReadValue("GameServer", "心跳检测时长").Trim().Length == 0)
				{
					num112 = 618;
					num112 = 244;
					num94 = 0;
				}
				else
				{
					num112 = 16;
					num94 = int.Parse(Config.IniReadValue("GameServer", "心跳检测时长").Trim());
				}
				心跳检测时长 = num94;
				num112 = 593;
				int num95;
				if (Config.IniReadValue("GameServer", "安全模式消耗元宝").Trim().Length == 0)
				{
					num112 = 601;
					num112 = 1172;
					num95 = 0;
				}
				else
				{
					num112 = 894;
					num95 = int.Parse(Config.IniReadValue("GameServer", "安全模式消耗元宝").Trim());
				}
				安全模式消耗元宝 = num95;
				num112 = 1107;
				int num96;
				if (Config.IniReadValue("GameServer", "每次狮吼功消耗元宝").Trim().Length != 0)
				{
					num112 = 1080;
					num112 = 696;
					num96 = int.Parse(Config.IniReadValue("GameServer", "每次狮吼功消耗元宝").Trim());
				}
				else
				{
					num112 = 394;
					num96 = 每次狮吼功消耗元宝;
				}
				每次狮吼功消耗元宝 = num96;
				num112 = 1077;
				int num97;
				if (Config.IniReadValue("GameServer", "允许多开数量").Trim().Length != 0)
				{
					num112 = 571;
					num112 = 729;
					num97 = int.Parse(Config.IniReadValue("GameServer", "允许多开数量").Trim());
				}
				else
				{
					num112 = 1229;
					num97 = 允许多开数量;
				}
				允许多开数量 = num97;
				num112 = 461;
				int num98;
				if (Config.IniReadValue("GameServer", "每次分解消耗元宝数").Trim().Length != 0)
				{
					num112 = 93;
					num112 = 725;
					num98 = int.Parse(Config.IniReadValue("GameServer", "每次分解消耗元宝数").Trim());
				}
				else
				{
					num112 = 902;
					num98 = 每次分解消耗元宝数;
				}
				每次分解消耗元宝数 = num98;
				str = "是否开启对练场赌元宝";
				num112 = 168;
				int num99;
				if (Config.IniReadValue("GameServer", "是否开启对练场赌元宝").Trim().Length != 0)
				{
					num112 = 1069;
					num112 = 389;
					num99 = int.Parse(Config.IniReadValue("GameServer", "是否开启对练场赌元宝").Trim());
				}
				else
				{
					num112 = 318;
					num99 = 是否开启对练场赌元宝;
				}
				是否开启对练场赌元宝 = num99;
				str = "进场最低费用";
				num112 = 697;
				int num100;
				if (Config.IniReadValue("GameServer", "进场最低费用").Trim().Length != 0)
				{
					num112 = 500;
					num112 = 792;
					num100 = int.Parse(Config.IniReadValue("GameServer", "进场最低费用").Trim());
				}
				else
				{
					num112 = 717;
					num100 = 进场最低费用;
				}
				进场最低费用 = num100;
				str = "场地佣金百分比";
				num112 = 166;
				double num102;
				if (Config.IniReadValue("GameServer", "场地佣金百分比").Trim().Length != 0)
				{
					num112 = 898;
					num112 = 156;
					num102 = double.Parse(Config.IniReadValue("GameServer", "场地佣金百分比").Trim());
				}
				else
				{
					num112 = 626;
					num102 = 场地佣金百分比;
				}
				场地佣金百分比 = num102;
				str = "场地有效范围";
				num112 = 302;
				float num103;
				if (Config.IniReadValue("GameServer", "场地有效范围").Trim().Length != 0)
				{
					num112 = 911;
					num112 = 944;
					num103 = float.Parse(Config.IniReadValue("GameServer", "场地有效范围").Trim());
				}
				else
				{
					num112 = 489;
					num103 = 场地有效范围;
				}
				场地有效范围 = num103;
				str = "分数扣完扣除元宝";
				num112 = 304;
				int num104;
				if (Config.IniReadValue("GameServer", "分数扣完扣除元宝").Trim().Length != 0)
				{
					num112 = 229;
					num112 = 597;
					num104 = int.Parse(Config.IniReadValue("GameServer", "分数扣完扣除元宝").Trim());
				}
				else
				{
					num112 = 931;
					num104 = 分数扣完扣除元宝;
				}
				分数扣完扣除元宝 = num104;
				str = "分数扣完扣除金钱";
				num112 = 371;
				int num105;
				if (Config.IniReadValue("GameServer", "分数扣完扣除金钱").Trim().Length != 0)
				{
					num112 = 55;
					num112 = 915;
					num105 = int.Parse(Config.IniReadValue("GameServer", "分数扣完扣除金钱").Trim());
				}
				else
				{
					num112 = 163;
					num105 = 分数扣完扣除金钱;
				}
				分数扣完扣除金钱 = num105;
				str = "允许玩家押注数量";
				num112 = 587;
				int num106;
				if (Config.IniReadValue("GameServer", "允许玩家押注数量").Trim().Length != 0)
				{
					num112 = 570;
					num112 = 889;
					num106 = int.Parse(Config.IniReadValue("GameServer", "允许玩家押注数量").Trim());
				}
				else
				{
					num112 = 51;
					num106 = 允许玩家押注数量;
				}
				允许玩家押注数量 = num106;
				str = "地图锁定";
				地图锁定 = Config.IniReadValue("GameServer", "地图锁定").Trim();
				str = "组队等级限制";
				num112 = 1024;
				int num107;
				if (Config.IniReadValue("GameServer", "组队等级限制").Trim().Length != 0)
				{
					num112 = 116;
					num112 = 1034;
					num107 = int.Parse(Config.IniReadValue("GameServer", "组队等级限制").Trim());
				}
				else
				{
					num112 = 102;
					num107 = 组队等级限制;
				}
				组队等级限制 = num107;
				str = "WhetherToTurnOnDeathDropExperience";
				num112 = 495;
				int num108;
				if (Config.IniReadValue("GameServer", "WhetherToTurnOnDeathDropExperience").Trim().Length != 0)
				{
					num112 = 499;
					num112 = 454;
					num108 = int.Parse(Config.IniReadValue("GameServer", "WhetherToTurnOnDeathDropExperience").Trim());
				}
				else
				{
					num112 = 998;
					num108 = 是否开启死亡掉经验;
				}
				是否开启死亡掉经验 = num108;
				str = "VipExperienceIncreasePercentage";
				num112 = 1182;
				double vIP经验增加百分比;
				if (Config.IniReadValue("GameServer", "VipExperienceIncreasePercentage").Trim().Length != 0)
				{
					num112 = 781;
					num112 = 607;
					vIP经验增加百分比 = double.Parse(Config.IniReadValue("GameServer", "VipExperienceIncreasePercentage").Trim());
				}
				else
				{
					num112 = 986;
					vIP经验增加百分比 = VIP经验增加百分比;
				}
				VIP经验增加百分比 = vIP经验增加百分比;
				str = "VipSuckExperienceIncreasePercentage";
				num112 = 921;
				double vIP历练增加百分比;
				if (Config.IniReadValue("GameServer", "VipSuckExperienceIncreasePercentage").Trim().Length != 0)
				{
					num112 = 784;
					num112 = 987;
					vIP历练增加百分比 = double.Parse(Config.IniReadValue("GameServer", "VipSuckExperienceIncreasePercentage").Trim());
				}
				else
				{
					num112 = 427;
					vIP历练增加百分比 = VIP历练增加百分比;
				}
				VIP历练增加百分比 = vIP历练增加百分比;
				str = "VipMoneyIncreasePercentage";
				num112 = 776;
				double vIP金钱增加百分比;
				if (Config.IniReadValue("GameServer", "VipMoneyIncreasePercentage").Trim().Length != 0)
				{
					num112 = 562;
					num112 = 463;
					vIP金钱增加百分比 = double.Parse(Config.IniReadValue("GameServer", "VipMoneyIncreasePercentage").Trim());
				}
				else
				{
					num112 = 366;
					vIP金钱增加百分比 = VIP金钱增加百分比;
				}
				VIP金钱增加百分比 = vIP金钱增加百分比;
				str = "TeamFullExperienceBonus";
				num112 = 207;
				double num109;
				if (Config.IniReadValue("GameServer", "TeamFullExperienceBonus").Trim().Length != 0)
				{
					num112 = 256;
					num112 = 330;
					num109 = double.Parse(Config.IniReadValue("GameServer", "TeamFullExperienceBonus").Trim());
				}
				else
				{
					num112 = 387;
					num109 = 队伍满人经验加成;
				}
				队伍满人经验加成 = num109;
				str = "医生PK距离";
				num112 = 276;
				double num110;
				if (Config.IniReadValue("GameServer", "医生PK距离").Trim().Length != 0)
				{
					num112 = 169;
					num112 = 997;
					num110 = double.Parse(Config.IniReadValue("GameServer", "医生PK距离").Trim());
				}
				else
				{
					num112 = 556;
					num110 = 医生PK距离;
				}
				医生PK距离 = num110;
				str = "弓箭手PK距离";
				num112 = 689;
				double num111;
				if (Config.IniReadValue("GameServer", "弓箭手PK距离").Trim().Length != 0)
				{
					num112 = 145;
					num112 = 209;
					num111 = double.Parse(Config.IniReadValue("GameServer", "弓箭手PK距离").Trim());
				}
				else
				{
					num112 = 214;
					num111 = 弓箭手PK距离;
				}
				弓箭手PK距离 = num111;
				str = "其他职业攻击距离";
				num112 = 285;
				double num114;
				if (Config.IniReadValue("GameServer", "其他职业PK距离").Trim().Length != 0)
				{
					num112 = 534;
					num112 = 561;
					num114 = double.Parse(Config.IniReadValue("GameServer", "其他职业PK距离").Trim());
				}
				else
				{
					num112 = 723;
					num114 = 其他职业PK距离;
				}
				其他职业PK距离 = num114;
				str = "医生打怪距离";
				num112 = 760;
				double num115;
				if (Config.IniReadValue("GameServer", "医生打怪距离").Trim().Length != 0)
				{
					num112 = 5;
					num112 = 288;
					num115 = double.Parse(Config.IniReadValue("GameServer", "医生打怪距离").Trim());
				}
				else
				{
					num112 = 907;
					num115 = 医生打怪距离;
				}
				医生打怪距离 = num115;
				str = "弓箭手PK距离";
				num112 = 992;
				double num116;
				if (Config.IniReadValue("GameServer", "弓箭手打怪距离").Trim().Length != 0)
				{
					num112 = 451;
					num112 = 1093;
					num116 = double.Parse(Config.IniReadValue("GameServer", "弓箭手打怪距离").Trim());
				}
				else
				{
					num112 = 668;
					num116 = 弓箭手打怪距离;
				}
				弓箭手打怪距离 = num116;
				str = "其他职业攻击距离";
				num112 = 674;
				double num117;
				if (Config.IniReadValue("GameServer", "其他职业打怪距离").Trim().Length != 0)
				{
					num112 = 272;
					num112 = 189;
					num117 = double.Parse(Config.IniReadValue("GameServer", "其他职业打怪距离").Trim());
				}
				else
				{
					num112 = 1061;
					num117 = 其他职业打怪距离;
				}
				其他职业打怪距离 = num117;
				str = "ExperienceGainReductionPercentage";
				num112 = 1157;
				double num118;
				if (Config.IniReadValue("GameServer", "ExperienceGainReductionPercentage").Trim().Length != 0)
				{
					num112 = 1126;
					num112 = 956;
					num118 = double.Parse(Config.IniReadValue("GameServer", "ExperienceGainReductionPercentage").Trim());
				}
				else
				{
					num112 = 676;
					num118 = 经验获得降低百分比;
				}
				经验获得降低百分比 = num118;
				str = "SuckExperienceGainReductionPercentage";
				num112 = 799;
				double num119;
				if (Config.IniReadValue("GameServer", "SuckExperienceGainReductionPercentage").Trim().Length != 0)
				{
					num112 = 353;
					num112 = 177;
					num119 = double.Parse(Config.IniReadValue("GameServer", "SuckExperienceGainReductionPercentage").Trim());
				}
				else
				{
					num112 = 537;
					num119 = 历练获得降低百分比;
				}
				历练获得降低百分比 = num119;
				str = "MoneyGainReductionPercentage";
				num112 = 368;
				double num120;
				if (Config.IniReadValue("GameServer", "MoneyGainReductionPercentage").Trim().Length != 0)
				{
					num112 = 947;
					num112 = 426;
					num120 = double.Parse(Config.IniReadValue("GameServer", "MoneyGainReductionPercentage").Trim());
				}
				else
				{
					num112 = 684;
					num120 = 金钱获得降低百分比;
				}
				金钱获得降低百分比 = num120;
				num112 = 525;
				int num121;
				if (Config.IniReadValue("GameServer", "FirstPlaceRewardIngot").Trim().Length != 0)
				{
					num112 = 546;
					num112 = 782;
					num121 = int.Parse(Config.IniReadValue("GameServer", "FirstPlaceRewardIngot").Trim());
				}
				else
				{
					num112 = 825;
					num121 = 500;
				}
				第一名奖励元宝 = num121;
				str = "HighPowerExperienceStartTime";
				num112 = 1205;
				int num122;
				if (Config.IniReadValue("GameServer", "HighPowerExperienceStartTime").Trim().Length != 0)
				{
					num112 = 923;
					num112 = 1005;
					num122 = int.Parse(Config.IniReadValue("GameServer", "HighPowerExperienceStartTime").Trim());
				}
				else
				{
					num112 = 1135;
					num122 = 高倍经验开始时间;
				}
				高倍经验开始时间 = num122;
				str = "HighPowerExperienceEndTime";
				num112 = 124;
				int num123;
				if (Config.IniReadValue("GameServer", "HighPowerExperienceEndTime").Trim().Length != 0)
				{
					num112 = 89;
					num112 = 1191;
					num123 = int.Parse(Config.IniReadValue("GameServer", "HighPowerExperienceEndTime").Trim());
				}
				else
				{
					num112 = 870;
					num123 = 高倍经验结束时间;
				}
				高倍经验结束时间 = num123;
				str = "ExperienceIncreaseMultiple";
				num112 = 430;
				double num125;
				if (Config.IniReadValue("GameServer", "ExperienceIncreaseMultiple").Trim().Length != 0)
				{
					num112 = 1137;
					num112 = 113;
					num125 = double.Parse(Config.IniReadValue("GameServer", "ExperienceIncreaseMultiple").Trim());
				}
				else
				{
					num112 = 686;
					num125 = 经验提高倍数;
				}
				经验提高倍数 = num125;
				str = "MoveIntervalTime";
				num112 = 1066;
				int num126;
				if (Config.IniReadValue("GameServer", "MoveIntervalTime").Trim().Length != 0)
				{
					num112 = 1196;
					num112 = 425;
					num126 = int.Parse(Config.IniReadValue("GameServer", "MoveIntervalTime").Trim());
				}
				else
				{
					num112 = 356;
					num126 = Move间隔时间;
				}
				Move间隔时间 = num126;
				num112 = 592;
				int num127;
				if (Config.IniReadValue("GameServer", "WhetherToOpenTheDoorWarSystem").Trim().Length != 0)
				{
					num112 = 231;
					num112 = 774;
					num127 = int.Parse(Config.IniReadValue("GameServer", "WhetherToOpenTheDoorWarSystem").Trim());
				}
				else
				{
					num112 = 663;
					num127 = 是否开启门战系统;
				}
				是否开启门战系统 = num127;
				num112 = 642;
				int num128;
				if (Config.IniReadValue("GameServer", "WhenTheDoorWarfareSystemIsOn").Trim().Length != 0)
				{
					num112 = 432;
					num112 = 203;
					num128 = int.Parse(Config.IniReadValue("GameServer", "WhenTheDoorWarfareSystemIsOn").Trim());
				}
				else
				{
					num112 = 1186;
					num128 = 门战系统开启时;
				}
				门战系统开启时 = num128;
				num112 = 414;
				int num129;
				if (Config.IniReadValue("GameServer", "DoorWarfareSystemOpenPoints").Trim().Length != 0)
				{
					num112 = 308;
					num112 = 152;
					num129 = int.Parse(Config.IniReadValue("GameServer", "DoorWarfareSystemOpenPoints").Trim());
				}
				else
				{
					num112 = 1133;
					num129 = 门战系统开启分;
				}
				门战系统开启分 = num129;
				num112 = 865;
				int num130;
				if (Config.IniReadValue("GameServer", "DoorWarfareSystemOpenSecond").Trim().Length != 0)
				{
					num112 = 1000;
					num112 = 757;
					num130 = int.Parse(Config.IniReadValue("GameServer", "DoorWarfareSystemOpenSecond").Trim());
				}
				else
				{
					num112 = 219;
					num130 = 门战系统开启秒;
				}
				门战系统开启秒 = num130;
				num112 = 1050;
				int num131;
				if (Config.IniReadValue("GameServer", "ApplyingForDoorBattleRequiresIngot").Trim().Length != 0)
				{
					num112 = 1045;
					num112 = 1200;
					num131 = int.Parse(Config.IniReadValue("GameServer", "ApplyingForDoorBattleRequiresIngot").Trim());
				}
				else
				{
					num112 = 255;
					num131 = 申请门战需要元宝;
				}
				申请门战需要元宝 = num131;
				num112 = 708;
				int num132;
				if (Config.IniReadValue("GameServer", "DoubleExperienceLevelUpperLimit").Trim().Length != 0)
				{
					num112 = 326;
					num112 = 1216;
					num132 = int.Parse(Config.IniReadValue("GameServer", "DoubleExperienceLevelUpperLimit").Trim());
				}
				else
				{
					num112 = 786;
					num132 = 双倍经验等级上限;
				}
				双倍经验等级上限 = num132;
				num112 = 378;
				int num133;
				if (Config.IniReadValue("GameServer", "DoubleGoldLevelCap").Trim().Length != 0)
				{
					num112 = 1116;
					num112 = 496;
					num133 = int.Parse(Config.IniReadValue("GameServer", "DoubleGoldLevelCap").Trim());
				}
				else
				{
					num112 = 410;
					num133 = 双倍金钱等级上限;
				}
				双倍金钱等级上限 = num133;
				num112 = 490;
				int num134;
				if (Config.IniReadValue("GameServer", "DoubleSuckExperienceLevelUpperLimit").Trim().Length != 0)
				{
					num112 = 40;
					num112 = 179;
					num134 = int.Parse(Config.IniReadValue("GameServer", "DoubleSuckExperienceLevelUpperLimit").Trim());
				}
				else
				{
					num112 = 367;
					num134 = 双倍历练等级上限;
				}
				双倍历练等级上限 = num134;
				num112 = 949;
				int num136;
				if (Config.IniReadValue("GameServer", "DoubleExposureRateUpperLimit").Trim().Length != 0)
				{
					num112 = 917;
					num112 = 1067;
					num136 = int.Parse(Config.IniReadValue("GameServer", "DoubleExposureRateUpperLimit").Trim());
				}
				else
				{
					num112 = 864;
					num136 = 双倍暴率等级上限;
				}
				双倍暴率等级上限 = num136;
				num112 = 232;
				double num137;
				if (Config.IniReadValue("GameServer", "DoubleLevelUpperLimitMultiple").Trim().Length != 0)
				{
					num112 = 544;
					num112 = 800;
					num137 = double.Parse(Config.IniReadValue("GameServer", "DoubleLevelUpperLimitMultiple").Trim());
				}
				else
				{
					num112 = 730;
					num137 = 双倍等级上限倍数;
				}
				双倍等级上限倍数 = num137;
				异口同声是否开启 = int.Parse(Config.IniReadValue("GameServer", "WhetherToSpeakInUnisonIsTurnedOn").Trim());
				异口同声开启小时 = int.Parse(Config.IniReadValue("GameServer", "OpenHoursInUnison").Trim());
				异口同声开启分 = int.Parse(Config.IniReadValue("GameServer", "UnanimouslyOpenPoints").Trim());
				异口同声开启秒 = int.Parse(Config.IniReadValue("GameServer", "UnanimouslyOpenSeconds").Trim());
				异口同声结束时间 = int.Parse(Config.IniReadValue("GameServer", "UnanimousEndTime").Trim());
				num112 = 180;
				string text2;
				if (!(Config.IniReadValue("GameServer", "UnanimousContent").Trim() == ""))
				{
					num112 = 485;
					num112 = 314;
					text2 = Config.IniReadValue("GameServer", "UnanimousContent").Trim();
				}
				else
				{
					num112 = 317;
					text2 = 异口同声内容;
				}
				异口同声内容 = text2;
				num112 = 576;
				int num138;
				if (Config.IniReadValue("GameServer", "限制最高级别").Trim().Length != 0)
				{
					num112 = 1020;
					num112 = 1062;
					num138 = int.Parse(Config.IniReadValue("GameServer", "限制最高级别").Trim());
				}
				else
				{
					num112 = 246;
					num138 = 限制最高级别;
				}
				限制最高级别 = num138;
				str = "天关经验提高百分比基数";
				num112 = 433;
				double num139;
				if (Config.IniReadValue("GameServer", "天关经验提高百分比基数").Trim().Length != 0)
				{
					num112 = 692;
					num112 = 1203;
					num139 = double.Parse(Config.IniReadValue("GameServer", "天关经验提高百分比基数").Trim());
				}
				else
				{
					num112 = 118;
					num139 = 天关经验提高百分比基数;
				}
				天关经验提高百分比基数 = num139;
				str = "天关物品爆率提高基数";
				num112 = 292;
				int num140;
				if (Config.IniReadValue("GameServer", "天关物品爆率提高基数").Trim().Length != 0)
				{
					num112 = 999;
					num112 = 737;
					num140 = int.Parse(Config.IniReadValue("GameServer", "天关物品爆率提高基数").Trim());
				}
				else
				{
					num112 = 28;
					num140 = 天关物品爆率提高基数;
				}
				天关物品爆率提高基数 = num140;
				str = "天关经验提高百分比递增";
				num112 = 200;
				double num141;
				if (Config.IniReadValue("GameServer", "天关经验提高百分比递增").Trim().Length != 0)
				{
					num112 = 975;
					num112 = 862;
					num141 = double.Parse(Config.IniReadValue("GameServer", "天关经验提高百分比递增").Trim());
				}
				else
				{
					num112 = 1117;
					num141 = 天关经验提高百分比递增;
				}
				天关经验提高百分比递增 = num141;
				str = "天关物品爆率提高递增";
				num112 = 823;
				int num142;
				if (Config.IniReadValue("GameServer", "天关物品爆率提高递增").Trim().Length != 0)
				{
					num112 = 965;
					num112 = 161;
					num142 = int.Parse(Config.IniReadValue("GameServer", "天关物品爆率提高递增").Trim());
				}
				else
				{
					num112 = 222;
					num142 = 天关物品爆率提高递增;
				}
				天关物品爆率提高递增 = num142;
				str = "EquipmentUpgradeConsumption";
				num112 = 130;
				int num143;
				if (Config.IniReadValue("GameServer", "EquipmentUpgradeConsumption").Trim().Length != 0)
				{
					num112 = 916;
					num112 = 199;
					num143 = int.Parse(Config.IniReadValue("GameServer", "EquipmentUpgradeConsumption").Trim());
				}
				else
				{
					num112 = 478;
					num143 = 装备提真消耗;
				}
				装备提真消耗 = num143;
				str = "TheNumberOfEquipmentMentions";
				num112 = 1130;
				int num144;
				if (Config.IniReadValue("GameServer", "TheNumberOfEquipmentMentions").Trim().Length != 0)
				{
					num112 = 743;
					num112 = 310;
					num144 = int.Parse(Config.IniReadValue("GameServer", "TheNumberOfEquipmentMentions").Trim());
				}
				else
				{
					num112 = 70;
					num144 = 装备提真数量;
				}
				装备提真数量 = num144;
				str = "CultivationOfTheLandIsTurned";
				num112 = 972;
				int num145;
				if (Config.IniReadValue("GameServer", "CultivationOfTheLandIsTurned").Trim().Length != 0)
				{
					num112 = 1185;
					num112 = 765;
					num145 = int.Parse(Config.IniReadValue("GameServer", "CultivationOfTheLandIsTurned").Trim());
				}
				else
				{
					num112 = 873;
					num145 = 修炼之地是否开启;
				}
				修炼之地是否开启 = num145;
				str = "DoorBattleRewardItemId";
				num112 = 1119;
				int num147;
				if (Config.IniReadValue("GameServer", "DoorBattleRewardItemId").Trim().Length != 0)
				{
					num112 = 680;
					num112 = 201;
					num147 = int.Parse(Config.IniReadValue("GameServer", "DoorBattleRewardItemId").Trim());
				}
				else
				{
					num112 = 1234;
					num147 = 门战奖励物品ID;
				}
				门战奖励物品ID = num147;
				num112 = 828;
				int num148;
				if (Config.IniReadValue("GameServer", "是否开启锁人攻击检测").Trim().Length != 0)
				{
					num112 = 899;
					num112 = 343;
					num148 = int.Parse(Config.IniReadValue("GameServer", "是否开启锁人攻击检测").Trim());
				}
				else
				{
					num112 = 323;
					num148 = 是否开启锁人攻击检测;
				}
				是否开启锁人攻击检测 = num148;
				num112 = 612;
				int num149;
				if (Config.IniReadValue("GameServer", "锁人攻击次数上限").Trim().Length != 0)
				{
					num112 = 424;
					num112 = 948;
					num149 = int.Parse(Config.IniReadValue("GameServer", "锁人攻击次数上限").Trim());
				}
				else
				{
					num112 = 810;
					num149 = 锁人攻击次数上限;
				}
				锁人攻击次数上限 = num149;
				num112 = 627;
				int num150;
				if (Config.IniReadValue("GameServer", "锁人攻击检测操作").Trim().Length != 0)
				{
					num112 = 807;
					num112 = 806;
					num150 = int.Parse(Config.IniReadValue("GameServer", "锁人攻击检测操作").Trim());
				}
				else
				{
					num112 = 1210;
					num150 = 锁人攻击检测操作;
				}
				锁人攻击检测操作 = num150;
				随机BOSS出现时间表 = Config.IniReadValue("GameServer", "RandomBossAppearanceTimetable").Trim();
				门派第一称号奖励 = Config.IniReadValue("GameServer", "MartialArtFirstTitleReward").Trim().Split(';');
				门派第二称号奖励 = Config.IniReadValue("GameServer", "MartialArtSecondTitleReward").Trim().Split(';');
				门派第三称号奖励 = Config.IniReadValue("GameServer", "MartialArtThirdTitleReward").Trim().Split(';');
				num112 = 1235;
				int num151;
				if (Config.IniReadValue("GameServer", "是否开启监控说话").Trim() == "")
				{
					num112 = 477;
					num112 = 190;
					num151 = 0;
				}
				else
				{
					num112 = 925;
					num151 = int.Parse(Config.IniReadValue("GameServer", "是否开启监控说话").Trim());
				}
				是否开启监控说话 = num151;
				num112 = 1011;
				int num152;
				if (Config.IniReadValue("GameServer", "IsItCurrentlyASilverCoinLine").Trim().Length != 0)
				{
					num112 = 971;
					num112 = 1044;
					num152 = int.Parse(Config.IniReadValue("GameServer", "IsItCurrentlyASilverCoinLine").Trim());
				}
				else
				{
					num112 = 354;
					num152 = 当前是否是银币线路;
				}
				当前是否是银币线路 = num152;
				num112 = 753;
				int num153;
				if (Config.IniReadValue("GameServer", "WhetherToOpenTheSharedCoinMarket").Trim().Length != 0)
				{
					num112 = 850;
					num112 = 20;
					num153 = int.Parse(Config.IniReadValue("GameServer", "WhetherToOpenTheSharedCoinMarket").Trim());
				}
				else
				{
					num112 = 321;
					num153 = 是否开启共用银币市场;
				}
				是否开启共用银币市场 = num153;
				str = " error 1";
				贡献元宝命令 = Config.IniReadValue("GameServer", "ContributeIngotCommand").Trim();
				str = " error 2";
				贡献元宝数 = int.Parse(Config.IniReadValue("GameServer", "ContributionIngots").Trim());
				str = " error 3";
				贡献元宝荣誉点 = int.Parse(Config.IniReadValue("GameServer", "ContributeIngotHonorPoint").Trim());
				str = " error 4";
				玫瑰第一名奖励 = Config.IniReadValue("GameServer", "RoseFirstPlaceReward").Trim().Split(';');
				str = " error 5";
				玫瑰第二名奖励 = Config.IniReadValue("GameServer", "RoseSecondPlaceReward").Trim().Split(';');
				str = " error 6";
				玫瑰第三名奖励 = Config.IniReadValue("GameServer", "RoseThirdPlaceReward").Trim().Split(';');
				str = " error 7";
				玫瑰第四名奖励 = Config.IniReadValue("GameServer", "RoseFourthPlaceReward").Trim().Split(';');
				str = " error 8";
				玫瑰第五名奖励 = Config.IniReadValue("GameServer", "RoseFifthPlaceReward").Trim().Split(';');
				str = " error 9";
				开箱提示内容 = Config.IniReadValue("GameServer", "UnboxingPromptContent").Trim();
				str = " error 10";
				是否开启实时坐标Display = int.Parse(Config.IniReadValue("GameServer", "WhetherToEnableRealTimeCoordinateDisplay").Trim());
				str = " error 11";
				实时检测距离 = int.Parse(Config.IniReadValue("GameServer", "RealTimeDetectionDistance").Trim());
				str = " error 12";
				num112 = 876;
				float num154;
				if (!(Config.IniReadValue("GameServer", "LightWorkThree") == ""))
				{
					num112 = 682;
					num112 = 465;
					num154 = float.Parse(Config.IniReadValue("GameServer", "LightWorkThree"));
				}
				else
				{
					num112 = 578;
					num154 = 轻功三;
				}
				轻功三 = num154;
				num112 = 197;
				int num155;
				if (!(Config.IniReadValue("GameServer", "RealTimeDetectionDistance") == ""))
				{
					num112 = 316;
					num112 = 790;
					num155 = int.Parse(Config.IniReadValue("GameServer", "RealTimeDetectionDistance"));
				}
				else
				{
					num112 = 649;
					num155 = 实时Move时间;
				}
				实时Move时间 = num155;
				num112 = 529;
				float num156;
				if (!(Config.IniReadValue("GameServer", "NormalWalking") == ""))
				{
					num112 = 542;
					num112 = 260;
					num156 = float.Parse(Config.IniReadValue("GameServer", "NormalWalking"));
				}
				else
				{
					num112 = 7;
					num156 = 普通走;
				}
				普通走 = num156;
				num112 = 401;
				float num158;
				if (!(Config.IniReadValue("GameServer", "LightWorkOne") == ""))
				{
					num112 = 1209;
					num112 = 1215;
					num158 = float.Parse(Config.IniReadValue("GameServer", "LightWorkOne"));
				}
				else
				{
					num112 = 531;
					num158 = 轻功一;
				}
				轻功一 = num158;
				num112 = 62;
				float num159;
				if (!(Config.IniReadValue("GameServer", "LightWorkTwo") == ""))
				{
					num112 = 423;
					num112 = 756;
					num159 = float.Parse(Config.IniReadValue("GameServer", "LightWorkTwo"));
				}
				else
				{
					num112 = 230;
					num159 = 轻功二;
				}
				轻功二 = num159;
				num112 = 608;
				float num160;
				if (!(Config.IniReadValue("GameServer", "PetsWalkNormally") == ""))
				{
					num112 = 439;
					num112 = 132;
					num160 = float.Parse(Config.IniReadValue("GameServer", "PetsWalkNormally"));
				}
				else
				{
					num112 = 37;
					num160 = 宠物普通走;
				}
				宠物普通走 = num160;
				num112 = 17;
				float num161;
				if (!(Config.IniReadValue("GameServer", "HanQinggongOne") == ""))
				{
					num112 = 673;
					num112 = 582;
					num161 = float.Parse(Config.IniReadValue("GameServer", "HanQinggongOne"));
				}
				else
				{
					num112 = 635;
					num161 = 韩轻功一;
				}
				韩轻功一 = num161;
				num112 = 951;
				float num162;
				if (!(Config.IniReadValue("GameServer", "HanQinggongTwo") == ""))
				{
					num112 = 988;
					num112 = 1179;
					num162 = float.Parse(Config.IniReadValue("GameServer", "HanQinggongTwo"));
				}
				else
				{
					num112 = 164;
					num162 = 韩轻功二;
				}
				韩轻功二 = num162;
				num112 = 886;
				float num163;
				if (!(Config.IniReadValue("GameServer", "HanQinggongThree") == ""))
				{
					num112 = 64;
					num112 = 355;
					num163 = float.Parse(Config.IniReadValue("GameServer", "HanQinggongThree"));
				}
				else
				{
					num112 = 1145;
					num163 = 韩轻功三;
				}
				韩轻功三 = num163;
				num112 = 101;
				float num164;
				if (!(Config.IniReadValue("GameServer", "HanQinggongFour") == ""))
				{
					num112 = 1124;
					num112 = 512;
					num164 = float.Parse(Config.IniReadValue("GameServer", "HanQinggongFour"));
				}
				else
				{
					num112 = 1125;
					num164 = 韩轻功四;
				}
				韩轻功四 = num164;
				分区编号 = Config.IniReadValue("GameServer", "PartitionNumber").Trim();
				num112 = 932;
				string text3;
				if (!(Config.IniReadValue("GameServer", "EnterTheChuanshuSender").Trim() == ""))
				{
					num112 = 450;
					num112 = 897;
					text3 = Config.IniReadValue("GameServer", "EnterTheChuanshuSender").Trim();
				}
				else
				{
					num112 = 532;
					text3 = 进入传书发送人;
				}
				进入传书发送人 = text3;
				num112 = 954;
				string text4;
				if (!(Config.IniReadValue("GameServer", "EnterChuanshuContent").Trim() == ""))//
				{
					num112 = 377;
					num112 = 228;
					text4 = Config.IniReadValue("GameServer", "EnterChuanshuContent").Trim();
				}
				else
				{
					num112 = 569;
					text4 = 进入传书内容;
				}
				进入传书内容 = text4;
				num112 = 66;
				int atPort;
				if (!(Config.IniReadValue("GameServer", "AtPort").Trim() == ""))
				{
					num112 = 269;
					num112 = 893;
					atPort = int.Parse(Config.IniReadValue("GameServer", "AtPort").Trim());
				}
				else
				{
					num112 = 970;
					atPort = AtPort;
				}
				AtPort = atPort;
				num112 = 1053;
				int num165;
				if (Config.IniReadValue("GameServer", "MaximumSpeedExceedsTheNumberOfOperations").Trim().Length != 0)
				{
					num112 = 1082;
					num112 = 658;
					num165 = int.Parse(Config.IniReadValue("GameServer", "MaximumSpeedExceedsTheNumberOfOperations").Trim());
				}
				else
				{
					num112 = 662;
					num165 = 最大速度超出次数操作;
				}
				最大速度超出次数操作 = num165;
				num112 = 742;
				int num166;
				if (Config.IniReadValue("GameServer", "ThirtySecondsBeyondTheAllowedNumberOfTimes").Trim().Length != 0)
				{
					num112 = 342;
					num112 = 151;
					num166 = int.Parse(Config.IniReadValue("GameServer", "ThirtySecondsBeyondTheAllowedNumberOfTimes").Trim());
				}
				else
				{
					num112 = 337;
					num166 = 三十秒内允许超出次数;
				}
				三十秒内允许超出次数 = num166;
				num112 = 515;
				int num167;
				if (Config.IniReadValue("GameServer", "WeekendMartialArtsAmount").Trim().Length != 0)
				{
					num112 = 732;
					num112 = 826;
					num167 = int.Parse(Config.IniReadValue("GameServer", "WeekendMartialArtsAmount").Trim());
				}
				else
				{
					num112 = 1047;
					num167 = 周末武勋量;
				}
				周末武勋量 = num167;
				num112 = 750;
				int num169;
				if (Config.IniReadValue("GameServer", "SecondWuXunTurnDailyLimit").Trim().Length != 0)
				{
					num112 = 1051;
					num112 = 198;
					num169 = int.Parse(Config.IniReadValue("GameServer", "SecondWuXunTurnDailyLimit").Trim());
				}
				else
				{
					num112 = 884;
					num169 = 二转每日武勋上限;
				}
				二转每日武勋上限 = num169;
				num112 = 547;
				int num170;
				if (Config.IniReadValue("GameServer", "ThirdWuXunTurnDailyLimit").Trim().Length != 0)
				{
					num112 = 579;
					num112 = 150;
					num170 = int.Parse(Config.IniReadValue("GameServer", "ThirdWuXunTurnDailyLimit").Trim());
				}
				else
				{
					num112 = 392;
					num170 = 三转每日武勋上限;
				}
				三转每日武勋上限 = num170;
				num112 = 768;
				int num171;
				if (Config.IniReadValue("GameServer", "FourWuXunTurnDailyLimit").Trim().Length != 0)
				{
					num112 = 918;
					num112 = 382;
					num171 = int.Parse(Config.IniReadValue("GameServer", "FourWuXunTurnDailyLimit").Trim());
				}
				else
				{
					num112 = 813;
					num171 = 四转每日武勋上限;
				}
				四转每日武勋上限 = num171;
				num112 = 1012;
				int num172;
				if (Config.IniReadValue("GameServer", "FiveWuXunTurnDailyLimit").Trim().Length != 0)
				{
					num112 = 1154;
					num112 = 838;
					num172 = int.Parse(Config.IniReadValue("GameServer", "FiveWuXunTurnDailyLimit").Trim());
				}
				else
				{
					num112 = 1113;
					num172 = 五转每日武勋上限;
				}
				五转每日武勋上限 = num172;
				num112 = 940;
				int num173;
				if (Config.IniReadValue("GameServer", "六转每日武勋上限").Trim().Length != 0)
				{
					num112 = 344;
					num112 = 259;
					num173 = int.Parse(Config.IniReadValue("GameServer", "六转每日武勋上限").Trim());
				}
				else
				{
					num112 = 699;
					num173 = 六转每日武勋上限;
				}
				六转每日武勋上限 = num173;
				num112 = 775;
				int num174;
				if (Config.IniReadValue("GameServer", "七转每日武勋上限").Trim().Length != 0)
				{
					num112 = 712;
					num112 = 162;
					num174 = int.Parse(Config.IniReadValue("GameServer", "七转每日武勋上限").Trim());
				}
				else
				{
					num112 = 879;
					num174 = 七转每日武勋上限;
				}
				七转每日武勋上限 = num174;
				num112 = 1090;
				int num175;
				if (Config.IniReadValue("GameServer", "八转每日武勋上限").Trim().Length != 0)
				{
					num112 = 1017;
					num112 = 493;
					num175 = int.Parse(Config.IniReadValue("GameServer", "八转每日武勋上限").Trim());
				}
				else
				{
					num112 = 1071;
					num175 = 八转每日武勋上限;
				}
				八转每日武勋上限 = num175;
				num112 = 104;
				int num176;
				if (Config.IniReadValue("GameServer", "九转每日武勋上限").Trim().Length != 0)
				{
					num112 = 1188;
					num112 = 724;
					num176 = int.Parse(Config.IniReadValue("GameServer", "九转每日武勋上限").Trim());
				}
				else
				{
					num112 = 617;
					num176 = 九转每日武勋上限;
				}
				九转每日武勋上限 = num176;
				num112 = 633;
				int num177;
				if (Config.IniReadValue("GameServer", "十转每日武勋上限").Trim().Length != 0)
				{
					num112 = 545;
					num112 = 698;
					num177 = int.Parse(Config.IniReadValue("GameServer", "十转每日武勋上限").Trim());
				}
				else
				{
					num112 = 566;
					num177 = 十转每日武勋上限;
				}
				十转每日武勋上限 = num177;
				num112 = 1087;
				double num178;
				if (!(Config.IniReadValue("GameServer", "OneTransferExperiencePercentage") == string.Empty))
				{
					num112 = 1190;
					num112 = 1029;
					num178 = double.Parse(Config.IniReadValue("GameServer", "OneTransferExperiencePercentage"));
				}
				else
				{
					num112 = 467;
					num178 = 一转经验百分比;
				}
				一转经验百分比 = num178;
				num112 = 688;
				double num180;
				if (!(Config.IniReadValue("GameServer", "TwoTransferExperiencePercentage") == string.Empty))
				{
					num112 = 914;
					num112 = 955;
					num180 = double.Parse(Config.IniReadValue("GameServer", "TwoTransferExperiencePercentage"));
				}
				else
				{
					num112 = 736;
					num180 = 二转经验百分比;
				}
				二转经验百分比 = num180;
				num112 = 591;
				double num181;
				if (!(Config.IniReadValue("GameServer", "ThreeTransferExperiencePercentage") == string.Empty))
				{
					num112 = 509;
					num112 = 820;
					num181 = double.Parse(Config.IniReadValue("GameServer", "ThreeTransferExperiencePercentage"));
				}
				else
				{
					num112 = 1121;
					num181 = 三转经验百分比;
				}
				三转经验百分比 = num181;
				num112 = 474;
				double num182;
				if (!(Config.IniReadValue("GameServer", "FourTransferExperiencePercentage") == string.Empty))
				{
					num112 = 270;
					num112 = 808;
					num182 = double.Parse(Config.IniReadValue("GameServer", "FourTransferExperiencePercentage"));
				}
				else
				{
					num112 = 516;
					num182 = 四转经验百分比;
				}
				四转经验百分比 = num182;
				num112 = 488;
				double num183;
				if (!(Config.IniReadValue("GameServer", "FiveTransferExperiencePercentage") == string.Empty))
				{
					num112 = 586;
					num112 = 1138;
					num183 = double.Parse(Config.IniReadValue("GameServer", "FiveTransferExperiencePercentage"));
				}
				else
				{
					num112 = 1158;
					num183 = 五转经验百分比;
				}
				五转经验百分比 = num183;
				num112 = 664;
				double num184;
				if (!(Config.IniReadValue("GameServer", "SixTransferExperiencePercentage") == string.Empty))
				{
					num112 = 412;
					num112 = 1163;
					num184 = double.Parse(Config.IniReadValue("GameServer", "SixTransferExperiencePercentage"));
				}
				else
				{
					num112 = 1178;
					num184 = 六转经验百分比;
				}
				六转经验百分比 = num184;
				num112 = 365;
				double num185;
				if (!(Config.IniReadValue("GameServer", "SevenTransferExperiencePercentage") == string.Empty))
				{
					num112 = 851;
					num112 = 347;
					num185 = double.Parse(Config.IniReadValue("GameServer", "SevenTransferExperiencePercentage"));
				}
				else
				{
					num112 = 1142;
					num185 = 七转经验百分比;
				}
				七转经验百分比 = num185;
				num112 = 728;
				double num186;
				if (!(Config.IniReadValue("GameServer", "EightTransferExperiencePercentage") == string.Empty))
				{
					num112 = 665;
					num112 = 1213;
					num186 = double.Parse(Config.IniReadValue("GameServer", "EightTransferExperiencePercentage"));
				}
				else
				{
					num112 = 61;
					num186 = 八转经验百分比;
				}
				八转经验百分比 = num186;
				num112 = 1058;
				double num187;
				if (!(Config.IniReadValue("GameServer", "NineTransferExperiencePercentage") == string.Empty))
				{
					num112 = 701;
					num112 = 883;
					num187 = double.Parse(Config.IniReadValue("GameServer", "NineTransferExperiencePercentage"));
				}
				else
				{
					num112 = 524;
					num187 = 九转经验百分比;
				}
				九转经验百分比 = num187;
				num112 = 881;
				double num188;
				if (!(Config.IniReadValue("GameServer", "TenTransferExperiencePercentage") == string.Empty))
				{
					num112 = 122;
					num112 = 411;
					num188 = double.Parse(Config.IniReadValue("GameServer", "TenTransferExperiencePercentage"));
				}
				else
				{
					num112 = 359;
					num188 = 十转经验百分比;
				}
				十转经验百分比 = num188;
				Move速度 = Config.IniReadValue("GameServer", "MaximumMovingSpeed").Trim().Split(';');
				num112 = 1226;
				int num189;
				if (Config.IniReadValue("GameServer", "外挂检测操作").Trim().Length != 0)
				{
					num112 = 1164;
					num112 = 1211;
					num189 = int.Parse(Config.IniReadValue("GameServer", "外挂检测操作").Trim());
				}
				else
				{
					num112 = 1224;
					num189 = 外挂检测操作;
				}
				外挂检测操作 = num189;
				num112 = 803;
				int num191;
				if (Config.IniReadValue("GameServer", "WhetherToAllowFastAttack").Trim().Length != 0)
				{
					num112 = 45;
					num112 = 1025;
					num191 = int.Parse(Config.IniReadValue("GameServer", "WhetherToAllowFastAttack").Trim());
				}
				else
				{
					num112 = 243;
					num191 = 是否允许快速攻击;
				}
				是否允许快速攻击 = num191;
				num112 = 1100;
				int num192;
				if (Config.IniReadValue("GameServer", "WhetherToOpenTheFourGodsSystem").Trim().Length != 0)
				{
					num112 = 1074;
					num112 = 87;
					num192 = int.Parse(Config.IniReadValue("GameServer", "WhetherToOpenTheFourGodsSystem").Trim());
				}
				else
				{
					num112 = 976;
					num192 = 是否开启四神系统;
				}
				是否开启四神系统 = num192;
				num112 = 1230;
				int num193;
				if (Config.IniReadValue("GameServer", "是否支持扩展物品属性位数").Trim().Length != 0)
				{
					num112 = 275;
					num112 = 271;
					num193 = int.Parse(Config.IniReadValue("GameServer", "是否支持扩展物品属性位数").Trim());
				}
				else
				{
					num112 = 287;
					num193 = 是否开启四神系统;
				}
				是否支持扩展物品属性位数 = num193;
				num112 = 939;
				int num194;
				if (Config.IniReadValue("GameServer", "WeaponPkDropDurability").Trim().Length != 0)
				{
					num112 = 1122;
					num112 = 859;
					num194 = int.Parse(Config.IniReadValue("GameServer", "WeaponPkDropDurability").Trim());
				}
				else
				{
					num112 = 397;
					num194 = 武器PK掉耐久度;
				}
				武器PK掉耐久度 = num194;
				num112 = 357;
				int num195;
				if (Config.IniReadValue("GameServer", "ArmorPkDropDurability").Trim().Length != 0)
				{
					num112 = 253;
					num112 = 1057;
					num195 = int.Parse(Config.IniReadValue("GameServer", "ArmorPkDropDurability").Trim());
				}
				else
				{
					num112 = 527;
					num195 = 防具PK掉耐久度;
				}
				防具PK掉耐久度 = num195;
				num112 = 745;
				int num196;
				if (Config.IniReadValue("GameServer", "安全挂机时间").Trim().Length != 0)
				{
					num112 = 504;
					num112 = 1007;
					num196 = int.Parse(Config.IniReadValue("GameServer", "安全挂机时间").Trim());
				}
				else
				{
					num112 = 588;
					num196 = 安全挂机时间;
				}
				安全挂机时间 = num196;
				num112 = 961;
				double num197;
				if (Config.IniReadValue("GameServer", "灵宠进化率").Trim().Length != 0)
				{
					num112 = 1192;
					num112 = 982;
					num197 = double.Parse(Config.IniReadValue("GameServer", "灵宠进化率").Trim());
				}
				else
				{
					num112 = 18;
					num197 = 灵宠进化率;
				}
				灵宠进化率 = num197;
				num112 = 655;
				double num198;
				if (Config.IniReadValue("GameServer", "灵宠强化率").Trim().Length != 0)
				{
					num112 = 1022;
					num112 = 912;
					num198 = double.Parse(Config.IniReadValue("GameServer", "灵宠强化率").Trim());
				}
				else
				{
					num112 = 652;
					num198 = 灵宠强化率;
				}
				灵宠强化率 = num198;
				num112 = 362;
				double num199;
				if (Config.IniReadValue("GameServer", "灵宠进化率").Trim().Length != 0)
				{
					num112 = 481;
					num112 = 695;
					num199 = double.Parse(Config.IniReadValue("GameServer", "灵宠进化率").Trim());
				}
				else
				{
					num112 = 783;
					num199 = 灵宠进化率;
				}
				灵宠进化率 = num199;
				num112 = 671;
				double num200;
				if (Config.IniReadValue("GameServer", "道具强化概率").Trim().Length != 0)
				{
					num112 = 441;
					num112 = 224;
					num200 = double.Parse(Config.IniReadValue("GameServer", "道具强化概率").Trim());
				}
				else
				{
					num112 = 718;
					num200 = 道具强化概率;
				}
				道具强化概率 = num200;
				num112 = 196;
				int num202;
				if (Config.IniReadValue("GameServer", "挂机奖励赠品元宝").Trim().Length != 0)
				{
					num112 = 186;
					num112 = 903;
					num202 = int.Parse(Config.IniReadValue("GameServer", "挂机奖励赠品元宝").Trim());
				}
				else
				{
					num112 = 404;
					num202 = 挂机奖励赠品元宝;
				}
				挂机奖励赠品元宝 = num202;
				num112 = 890;
				int num203;
				if (Config.IniReadValue("GameServer", "BuyingWuxunEquipmentConsumesWuxun").Trim().Length != 0)
				{
					num112 = 1041;
					num112 = 76;
					num203 = int.Parse(Config.IniReadValue("GameServer", "BuyingWuxunEquipmentConsumesWuxun").Trim());
				}
				else
				{
					num112 = 557;
					num203 = 购买武勋装备消耗武勋;
				}
				购买武勋装备消耗武勋 = num203;
				num112 = 832;
				double num204;
				if (Config.IniReadValue("GameServer", "KnifePkDamageParameter").Trim().Length != 0)
				{
					num112 = 82;
					num112 = 623;
					num204 = double.Parse(Config.IniReadValue("GameServer", "KnifePkDamageParameter").Trim());
				}
				else
				{
					num112 = 994;
					num204 = 刀PK伤害参数;
				}
				刀PK伤害参数 = num204;
				num112 = 375;
				double num205;
				if (Config.IniReadValue("GameServer", "SwordPkDamageParameter").Trim().Length != 0)
				{
					num112 = 273;
					num112 = 300;
					num205 = double.Parse(Config.IniReadValue("GameServer", "SwordPkDamageParameter").Trim());
				}
				else
				{
					num112 = 335;
					num205 = 剑PK伤害参数;
				}
				剑PK伤害参数 = num205;
				num112 = 446;
				double num206;
				if (Config.IniReadValue("GameServer", "GunPkDamageParameter").Trim().Length != 0)
				{
					num112 = 193;
					num112 = 349;
					num206 = double.Parse(Config.IniReadValue("GameServer", "GunPkDamageParameter").Trim());
				}
				else
				{
					num112 = 29;
					num206 = 枪PK伤害参数;
				}
				枪PK伤害参数 = num206;
				num112 = 1096;
				double num207;
				if (Config.IniReadValue("GameServer", "BowPkDamageParameter").Trim().Length != 0)
				{
					num112 = 294;
					num112 = 123;
					num207 = double.Parse(Config.IniReadValue("GameServer", "BowPkDamageParameter").Trim());
				}
				else
				{
					num112 = 1108;
					num207 = 弓PK伤害参数;
				}
				弓PK伤害参数 = num207;
				num112 = 871;
				double num208;
				if (Config.IniReadValue("GameServer", "MedicalPkInjuryParameter").Trim().Length != 0)
				{
					num112 = 906;
					num112 = 507;
					num208 = double.Parse(Config.IniReadValue("GameServer", "MedicalPkInjuryParameter").Trim());
				}
				else
				{
					num112 = 1089;
					num208 = 医PK伤害参数;
				}
				医PK伤害参数 = num208;
				num112 = 277;
				double num209;
				if (Config.IniReadValue("GameServer", "StabbingPkDamageParameter").Trim().Length != 0)
				{
					num112 = 505;
					num112 = 1143;
					num209 = double.Parse(Config.IniReadValue("GameServer", "StabbingPkDamageParameter").Trim());
				}
				else
				{
					num112 = 252;
					num209 = 刺PK伤害参数;
				}
				刺PK伤害参数 = num209;
				num112 = 332;
				double num210;
				if (Config.IniReadValue("GameServer", "LePkDamageParameter").Trim().Length != 0)
				{
					num112 = 265;
					num112 = 141;
					num210 = double.Parse(Config.IniReadValue("GameServer", "LePkDamageParameter").Trim());
				}
				else
				{
					num112 = 339;
					num210 = 乐PK伤害参数;
				}
				乐PK伤害参数 = num210;
				num112 = 1151;
				double num211;
				if (Config.IniReadValue("GameServer", "KoreanPkInjuryParameter").Trim().Length != 0)
				{
					num112 = 822;
					num112 = 25;
					num211 = double.Parse(Config.IniReadValue("GameServer", "KoreanPkInjuryParameter").Trim());
				}
				else
				{
					num112 = 376;
					num211 = 韩PK伤害参数;
				}
				韩PK伤害参数 = num211;
				num112 = 112;
				double num213;
				if (Config.IniReadValue("GameServer", "TanPkDamageParameterr").Trim().Length != 0)
				{
					num112 = 721;
					num112 = 650;
					num213 = double.Parse(Config.IniReadValue("GameServer", "TanPkDamageParameterr").Trim());
				}
				else
				{
					num112 = 127;
					num213 = 谭PK伤害参数;
				}
				谭PK伤害参数 = num213;
				num112 = 766;
				double num214;
				if (Config.IniReadValue("GameServer", "PunchPkDamageParameter").Trim().Length != 0)
				{
					num112 = 941;
					num112 = 1187;
					num214 = double.Parse(Config.IniReadValue("GameServer", "PunchPkDamageParameter").Trim());
				}
				else
				{
					num112 = 33;
					num214 = 拳PK伤害参数;
				}
				拳PK伤害参数 = num214;
				num112 = 19;
				double num215;
				if (Config.IniReadValue("GameServer", "PlumPkDamageParameter").Trim().Length != 0)
				{
					num112 = 56;
					num112 = 58;
					num215 = double.Parse(Config.IniReadValue("GameServer", "PlumPkDamageParameter").Trim());
				}
				else
				{
					num112 = 677;
					num215 = 梅PK伤害参数;
				}
				梅PK伤害参数 = num215;
				num112 = 1049;
				double num216;
				if (Config.IniReadValue("GameServer", "LuPkInjuryParameter").Trim().Length != 0)
				{
					num112 = 513;
					num112 = 691;
					num216 = double.Parse(Config.IniReadValue("GameServer", "LuPkInjuryParameter").Trim());
				}
				else
				{
					num112 = 751;
					num216 = 卢PK伤害参数;
				}
				卢PK伤害参数 = num216;
				八彩提示是否开启 = int.Parse(Config.IniReadValue("GameServer", "八彩提示是否开启").Trim());
				八彩红色提示内容 = Config.IniReadValue("GameServer", "八彩红色提示内容").Trim();
				八彩赤色提示内容 = Config.IniReadValue("GameServer", "八彩赤色提示内容").Trim();
				八彩橙色提示内容 = Config.IniReadValue("GameServer", "八彩橙色提示内容").Trim();
				八彩绿色提示内容 = Config.IniReadValue("GameServer", "八彩绿色提示内容").Trim();
				八彩蓝色提示内容 = Config.IniReadValue("GameServer", "八彩蓝色提示内容").Trim();
				八彩深蓝提示内容 = Config.IniReadValue("GameServer", "八彩深蓝提示内容").Trim();
				八彩紫色提示内容 = Config.IniReadValue("GameServer", "八彩紫色提示内容").Trim();
				八彩浅紫色提示内容 = Config.IniReadValue("GameServer", "八彩浅紫色提示内容").Trim();
				上线属性提示开关 = int.Parse(Config.IniReadValue("GameServer", "OnlineAttributePromptSwitch").Trim());
				num112 = 522;
				if (随机BOSS出现时间表.Length != 0)
				{
					num112 = 157;
					BOSSListTime.Clear();
					string text5;
					text5 = 随机BOSS出现时间表;
					char[] separator;
					separator = new char[1]
					{
						';'
					};
					array = text5.Split(separator);
					num239 = 0;
					num112 = 780;
					while (true)
					{
						num112 = 192;
						if (num239 >= array.Length)
						{
							break;
						}
						int item;
						item = int.Parse(array[num239]);
						BOSSListTime.Add(item);
						num239++;
						num112 = 905;
					}
					num112 = 324;
					num112 = 340;
				}
				else
				{
					BOSSListTime.Clear();
					num112 = 1064;
				}
				num112 = 226;
				if (是否加密 == 1)
				{
					num112 = 868;
					num228 = 0;
					num112 = 402;
					while (true)
					{
						num112 = 521;
						if (num228 >= 8)
						{
							break;
						}
						g_cur_key[num228] = Convert.ToByte(加密密钥.Substring(num228 * 2, 2), 16);
						num228++;
						num112 = 1008;
					}
					num112 = 43;
				}
				num112 = 711;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(100, "配置文件  config.ini  配置错误:" + ex.Message);
				Form1.WriteLine(100, "在设置项:  " + str);
			}
		}

		private static void smethod_0()
		{
		}

		public static bool 检查数据库配置()
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			SqlConnection sqlConnection;
			sqlConnection = null;
			SqlConnection sqlConnection2;
			sqlConnection2 = null;
			SqlConnection sqlConnection3;
			sqlConnection3 = null;
			SqlConnection sqlConnection4;
			sqlConnection4 = null;
			SqlConnection sqlConnection5;
			sqlConnection5 = new SqlConnection(DBA.getstrConnection("rxjhaccount"));
			num2 = 3;
			try
			{
				try
				{
					sqlConnection5.Open();
				}
				catch
				{
					Form1.WriteLine(1, "数据库rxjhaccount配置错误，无法连接");
					return false;
				}
				finally
				{
					sqlConnection5.Close();
				}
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
						if (sqlConnection5 != null)
						{
							num2 = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)sqlConnection5).Dispose();
						num2 = 0;
						continue;
					}
					break;
				}
			}
			sqlConnection = new SqlConnection(DBA.getstrConnection("GameServer"));
			num2 = 0;
			try
			{
				try
				{
					sqlConnection.Open();
				}
				catch
				{
					Form1.WriteLine(1, "数据库rxjhgame配置错误，无法连接");
					return false;
				}
				finally
				{
					sqlConnection.Close();
				}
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
						if (sqlConnection != null)
						{
							num2 = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)sqlConnection).Dispose();
						num2 = 0;
						continue;
					}
					break;
				}
			}
			sqlConnection4 = new SqlConnection(DBA.getstrConnection("PublicDb"));
			num2 = 1;
			try
			{
				try
				{
					sqlConnection4.Open();
				}
				catch
				{
					Form1.WriteLine(1, "数据库PublicDb配置错误，无法连接");
					return false;
				}
				finally
				{
					sqlConnection4.Close();
				}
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
						if (sqlConnection4 != null)
						{
							num2 = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)sqlConnection4).Dispose();
						num2 = 0;
						continue;
					}
					break;
				}
			}
			sqlConnection2 = new SqlConnection(DBA.getstrConnection("WebDb"));
			num2 = 2;
			try
			{
				try
				{
					sqlConnection2.Open();
				}
				catch
				{
					Form1.WriteLine(1, "数据库WebDb配置错误，无法连接");
					return false;
				}
				finally
				{
					sqlConnection2.Close();
				}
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
						if (sqlConnection2 != null)
						{
							num2 = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)sqlConnection2).Dispose();
						num2 = 0;
						continue;
					}
					break;
				}
			}
			sqlConnection3 = new SqlConnection(DBA.getstrConnection("BBG"));
			num2 = 4;
			try
			{
				try
				{
					sqlConnection3.Open();
				}
				catch
				{
					Form1.WriteLine(1, "数据库BBG配置错误，无法连接");
					return false;
				}
				finally
				{
					sqlConnection3.Close();
				}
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
						if (sqlConnection3 != null)
						{
							num2 = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)sqlConnection3).Dispose();
						num2 = 0;
						continue;
					}
					break;
				}
			}
			return true;
		}

		public void Translation()
		{
			int num;
			num = 10;
			try
			{
				string[] array;
				array = null;
				string[] array2;
				array2 = File.ReadAllLines(Application.StartupPath + "\\translation.lua", Encoding.Default);
				文本兑换.Clear();
				string[] array3;
				array3 = array2;
				string[] array4;
				array4 = array3;
				string[] array5;
				array5 = array4;
				string[] array6;
				array6 = array5;
				string[] array7;
				array7 = array6;
				foreach (string text in array7)
				{
					array = text.Split('*');
					if (!文本兑换.ContainsKey(array[0]))
					{
						文本兑换类 文本兑换类;
						文本兑换类 = new 文本兑换类();
						文本兑换类.中文 = array[0];
						文本兑换类.英文 = array[1];
						文本兑换.Add(array[0], 文本兑换类);
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "加载文本替换出错---" + ex.Message);
			}
		}

		public void SetConfig3()
		{
		}

		public void SetConfig4()
		{
		}

		[SecureMethod]
		public void SetConfig2()
		{
			Dictionary<string, DbClass> db;
			db = Db;
			string key;
			key = "rxjhaccount";
			DbClass dbClass;
			dbClass = new DbClass();
			dbClass.ServerDb = "rxjhaccount";
			dbClass.SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("rxjhaccount", "Server").Trim(), Config.IniReadValue("rxjhaccount", "UserName").Trim(), Config.IniReadValue("rxjhaccount", "PassWord").Trim(), Config.IniReadValue("rxjhaccount", "DataName").Trim());
			db.Add(key, dbClass);
			Dictionary<string, DbClass> db2;
			db2 = Db;
			string key2;
			key2 = "GameServer";
			dbClass = new DbClass();
			dbClass.ServerDb = "GameServer";
			dbClass.SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("GameServer", "Server").Trim(), Config.IniReadValue("GameServer", "UserName").Trim(), Config.IniReadValue("GameServer", "PassWord").Trim(), Config.IniReadValue("GameServer", "DataName").Trim());
			db2.Add(key2, dbClass);
			Dictionary<string, DbClass> db3;
			db3 = Db;
			string key3;
			key3 = "PublicDb";
			dbClass = new DbClass();
			dbClass.ServerDb = "PublicDb";
			dbClass.SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("PublicDb", "Server").Trim(), Config.IniReadValue("PublicDb", "UserName").Trim(), Config.IniReadValue("PublicDb", "PassWord").Trim(), Config.IniReadValue("PublicDb", "DataName").Trim());
			db3.Add(key3, dbClass);
			Dictionary<string, DbClass> db4;
			db4 = Db;
			string key4;
			key4 = "WebDb";
			dbClass = new DbClass();
			dbClass.ServerDb = "WebDb";
			dbClass.SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("WebDb", "Server").Trim(), Config.IniReadValue("WebDb", "UserName").Trim(), Config.IniReadValue("WebDb", "PassWord").Trim(), Config.IniReadValue("WebDb", "DataName").Trim());
			db4.Add(key4, dbClass);
			Dictionary<string, DbClass> db5;
			db5 = Db;
			string key5;
			key5 = "BBG";
			dbClass = new DbClass();
			dbClass.ServerDb = "BBG";
			dbClass.SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("BBG", "Server").Trim(), Config.IniReadValue("BBG", "UserName").Trim(), Config.IniReadValue("BBG", "PassWord").Trim(), Config.IniReadValue("BBG", "DataName").Trim());
			db5.Add(key5, dbClass);
		}

		public void SetWxLever()
		{
			Wxlever.Clear();
			Wxlever.Add(0, 0.0);
			Wxlever.Add(1, 1000.0);
			Wxlever.Add(2, 15000.0);
			Wxlever.Add(3, 50000.0);
			Wxlever.Add(4, 100000.0);
			Wxlever.Add(5, 599999.0);
			Wxlever.Add(6, 1199999.0);
			Wxlever.Add(7, 1200000.0);
			Wxlever.Add(8, 1500000.0);
			Wxlever.Add(9, 5000000.0);
			Form1.WriteLine(2, "加载武勋阶段表完成");
		}

		[SecureMethod]
		public void Set安全区()
		{
			List<坐标Class> list;
			list = 对练区;
			坐标Class 坐标Class;
			坐标Class = new 坐标Class();
			坐标Class.Rxjh_name = "对练区";
			坐标Class.Rxjh_Map = 2301;
			坐标Class.Rxjh_X = 120f;
			坐标Class.Rxjh_Y = 0f;
			坐标Class.Rxjh_Z = 15f;
			list.Add(坐标Class);
			List<坐标Class> list2;
			list2 = 对练区;
			坐标Class 坐标Class2;
			坐标Class2 = new 坐标Class();
			坐标Class2.Rxjh_name = "对练区";
			坐标Class2.Rxjh_Map = 2341;
			坐标Class2.Rxjh_X = 120f;
			坐标Class2.Rxjh_Y = 0f;
			坐标Class2.Rxjh_Z = 15f;
			list2.Add(坐标Class2);
			List<坐标Class> list3;
			list3 = 势力战区域;
			坐标Class 坐标Class3;
			坐标Class3 = new 坐标Class();
			坐标Class3.Rxjh_name = "势力战区域";
			坐标Class3.Rxjh_Map = 801;
			坐标Class3.Rxjh_X = 0f;
			坐标Class3.Rxjh_Y = 0f;
			坐标Class3.Rxjh_Z = 15f;
			list3.Add(坐标Class3);
			List<坐标Class> list4;
			list4 = 帮战区;
			坐标Class 坐标Class4;
			坐标Class4 = new 坐标Class();
			坐标Class4.Rxjh_name = "帮战区";
			坐标Class4.Rxjh_Map = 7301;
			坐标Class4.Rxjh_X = 0f;
			坐标Class4.Rxjh_Y = 0f;
			坐标Class4.Rxjh_Z = 15f;
			list4.Add(坐标Class4);
		}

		[SecureMethod]
		public void SetJianc()
		{
			int num;
			num = 0;
			int num2;
			num2 = 6;
			DataTable dataTable;
			dataTable = null;
			int num3;
			num3 = 0;
			int num4;
			num4 = 6;
			while (查非法物品 == 2)
			{
				dataTable = DBA.GetDBToDataTable("SELECT  *  FROM  装备检测", "PublicDb");
				num2 = 5;
				num4 = 5;
				while (true)
				{
					switch ((dataTable == null) ? 7 : 10)
					{
					case 7:
					case 9:
						return;
					case 10:
						if (dataTable.Rows.Count != 0)
						{
							num2 = 8;
							num4 = 8;
							goto case 8;
						}
						goto case 1;
					case 8:
						装备检测list.Clear();
						num3 = 0;
						num2 = 3;
						num4 = 3;
						goto case 2;
					case 0:
						if (num3 < dataTable.Rows.Count)
						{
							Dictionary<int, 装备检测类> dictionary;
							dictionary = 装备检测list;
							int key;
							key = (int)dataTable.Rows[num3]["物品类型"];
							装备检测类 装备检测类;
							装备检测类 = new 装备检测类();
							装备检测类.物品最高攻击值 = (int)dataTable.Rows[num3]["物品最高攻击值"];
							装备检测类.物品最高防御值 = (int)dataTable.Rows[num3]["物品最高防御值"];
							装备检测类.物品最高生命值 = (int)dataTable.Rows[num3]["物品最高生命值"];
							装备检测类.物品最高内功值 = (int)dataTable.Rows[num3]["物品最高内功值"];
							装备检测类.物品最高命中值 = (int)dataTable.Rows[num3]["物品最高命中值"];
							装备检测类.物品最高回避值 = (int)dataTable.Rows[num3]["物品最高回避值"];
							装备检测类.物品最高武功值 = (int)dataTable.Rows[num3]["物品最高武功值"];
							装备检测类.物品最高气功值 = (int)dataTable.Rows[num3]["物品最高气功值"];
							装备检测类.物品最高附魂值 = (int)dataTable.Rows[num3]["物品最高附魂值"];
							dictionary.Add(key, 装备检测类);
							num3++;
							num2 = 2;
							num4 = 2;
							goto case 2;
						}
						num2 = 4;
						num4 = 4;
						goto case 4;
					case 2:
					case 3:
						num2 = 0;
						num4 = 0;
						goto case 0;
					case 4:
						Form1.WriteLine(2, "加载装备检测数据完成" + dataTable.Rows.Count);
						num2 = 1;
						num4 = 1;
						goto case 1;
					case 1:
						dataTable.Dispose();
						return;
					case 5:
						continue;
					}
					break;
				}
			}
			num2 = 9;
			num4 = 9;
		}

		[SecureMethod]
		public void SetQG()
		{
			int num;
			num = 7;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_SKILL", "PublicDb");
			if (dBToDataTable != null)
			{
				if (dBToDataTable.Rows.Count != 0)
				{
					气功加成.Clear();
					for (num3 = 0; num3 < dBToDataTable.Rows.Count; num3++)
					{
						Dictionary<int, 气功加成属性> dictionary;
						dictionary = 气功加成;
						int key;
						key = num3;
						气功加成属性 气功加成属性;
						气功加成属性 = new 气功加成属性();
						气功加成属性.FLD_PID = (int)dBToDataTable.Rows[num3]["FLD_PID"];
						气功加成属性.FLD_INDEX = (int)dBToDataTable.Rows[num3]["FLD_INDEX"];
						气功加成属性.FLD_JOB = (int)dBToDataTable.Rows[num3]["FLD_JOB"];
						气功加成属性.FLD_NAME = dBToDataTable.Rows[num3]["FLD_NAME"].ToString();
						气功加成属性.FLD_每点加成比率值1 = (double)dBToDataTable.Rows[num3]["FLD_每点加成比率值1"];
						气功加成属性.FLD_每点加成比率值2 = (double)dBToDataTable.Rows[num3]["FLD_每点加成比率值2"];
						dictionary.Add(key, 气功加成属性);
					}
					Form1.WriteLine(2, "加载气功加成比率数据完成" + dBToDataTable.Rows.Count);
				}
				dBToDataTable.Dispose();
			}
			普通气功ID.Clear();
			for (num2 = 0; num2 < 12; num2++)
			{
				for (num4 = 1; num4 < 14; num4++)
				{
					普通气功ID.Add(method_0(num2, num4));
				}
			}
			普通气功ID.Sort();
		}

		[SecureMethod]
		public void SetKill()
		{
			int num;
			num = 7;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  XWWL_kill", "PublicDb");
			int num3;
			num3 = 6;
			int num4;
			num4 = 6;
			while (true)
			{
				switch ((dBToDataTable != null) ? 1 : 9)
				{
				case 9:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  XWWL_kill", "PublicDb");
					num3 = 6;
					num4 = 6;
					continue;
				case 1:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 3;
						num4 = 3;
						goto case 3;
					}
					Kill.Clear();
					num2 = 0;
					num3 = 4;
					num4 = 4;
					goto case 4;
				case 3:
					Form1.WriteLine(2, "加载过滤出错----没有过滤数据");
					num3 = 5;
					num4 = 5;
					break;
				case 8:
					if (num2 < dBToDataTable.Rows.Count)
					{
						List<KillClass> kill;
						kill = Kill;
						KillClass killClass;
						killClass = new KillClass();
						killClass.Txt = dBToDataTable.Rows[num2]["txt"].ToString();
						killClass.Sffh = (int)dBToDataTable.Rows[num2]["sffh"];
						kill.Add(killClass);
						num2++;
						num3 = 7;
						num4 = 7;
						goto case 4;
					}
					num3 = 2;
					num4 = 2;
					goto case 2;
				case 4:
				case 7:
					num3 = 8;
					num4 = 8;
					goto case 8;
				case 2:
					Form1.WriteLine(2, "加载过滤数据完成" + dBToDataTable.Rows.Count);
					num3 = 0;
					num4 = 0;
					break;
				case 6:
					continue;
				case 0:
				case 5:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void Set等级奖励()
		{
			int num;
			num = 18;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  等级奖励", "PublicDb");
			int num3;
			num3 = 6;
			int num4;
			num4 = 6;
			while (true)
			{
				switch ((dBToDataTable != null) ? 1 : 9)
				{
				case 9:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  等级奖励", "PublicDb");
					num3 = 6;
					num4 = 6;
					continue;
				case 1:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 3;
						num4 = 3;
						goto case 3;
					}
					等级奖励.Clear();
					num2 = 0;
					num3 = 4;
					num4 = 4;
					goto case 4;
				case 3:
					Form1.WriteLine(2, "加载等级奖励出错----没有等级奖励数据");
					num3 = 5;
					num4 = 5;
					break;
				case 8:
					if (num2 < dBToDataTable.Rows.Count)
					{
						Dictionary<int, 等级奖励类> dictionary;
						dictionary = 等级奖励;
						int key;
						key = num2;
						等级奖励类 等级奖励类;
						等级奖励类 = new 等级奖励类();
						等级奖励类.等级 = (int)dBToDataTable.Rows[num2]["级别"];
						等级奖励类.武勋 = (int)dBToDataTable.Rows[num2]["武勋"];
						等级奖励类.元宝 = (int)dBToDataTable.Rows[num2]["元宝"];
						等级奖励类.生命 = (int)dBToDataTable.Rows[num2]["生命"];
						等级奖励类.攻击 = (int)dBToDataTable.Rows[num2]["攻击"];
						等级奖励类.防御 = (int)dBToDataTable.Rows[num2]["防御"];
						等级奖励类.回避 = (int)dBToDataTable.Rows[num2]["回避"];
						等级奖励类.命中 = (int)dBToDataTable.Rows[num2]["命中"];
						等级奖励类.内功 = (int)dBToDataTable.Rows[num2]["内功"];
						等级奖励类.套装 = (int)dBToDataTable.Rows[num2]["套装ID"];
						等级奖励类.金钱 = dBToDataTable.Rows[num2]["金钱"].ToString();
						等级奖励类.单件物品 = dBToDataTable.Rows[num2]["单件物品"].ToString();
						dictionary.Add(key, 等级奖励类);
						num2++;
						num3 = 7;
						num4 = 7;
						goto case 4;
					}
					num3 = 2;
					num4 = 2;
					goto case 2;
				case 4:
				case 7:
					num3 = 8;
					num4 = 8;
					goto case 8;
				case 2:
					Form1.WriteLine(2, "加载等级奖励数据完成" + dBToDataTable.Rows.Count);
					num3 = 0;
					num4 = 0;
					break;
				case 6:
					continue;
				case 0:
				case 5:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void Set石头属性()
		{
			int num;
			num = 14;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_STONE", "PublicDb");
			int num3;
			num3 = 6;
			int num4;
			num4 = 6;
			while (true)
			{
				switch ((dBToDataTable != null) ? 1 : 9)
				{
				case 9:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_STONE", "PublicDb");
					num3 = 6;
					num4 = 6;
					continue;
				case 1:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 3;
						num4 = 3;
						goto case 3;
					}
					clear();
					num2 = 0;
					num3 = 4;
					num4 = 4;
					goto case 4;
				case 3:
					Form1.WriteLine(2, "加载石头属性出错----没有石头数据");
					num3 = 5;
					num4 = 5;
					break;
				case 8:
					if (num2 < dBToDataTable.Rows.Count)
					{
						SetStone((int)dBToDataTable.Rows[num2]["FLD_TYPE"], (int)dBToDataTable.Rows[num2]["FLD_VALUE"], (int)dBToDataTable.Rows[num2]["FLD_增减"]);
						num2++;
						num3 = 7;
						num4 = 7;
						goto case 4;
					}
					num3 = 2;
					num4 = 2;
					goto case 2;
				case 4:
				case 7:
					num3 = 8;
					num4 = 8;
					goto case 8;
				case 2:
					Form1.WriteLine(2, "加载石头属性效果数据完成" + dBToDataTable.Rows.Count);
					num3 = 0;
					num4 = 0;
					break;
				case 6:
					continue;
				case 0:
				case 5:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		public void SetStone(int int_0, int int_1, int int_2)
		{
			int num;
			num = 11;
			try
			{
				int num2;
				num2 = 59;
				int num3;
				num3 = 59;
				while (true)
				{
					if (int_0 > 2)
					{
						num2 = 54;
						num3 = 54;
						goto IL_069a;
					}
					num2 = 63;
					num3 = 63;
					goto IL_01c3;
					IL_0030:
					num2 = 33;
					num3 = 33;
					break;
					IL_0693:
					num2 = 1;
					num3 = 1;
					break;
					IL_01c3:
					num2 = 46;
					num3 = 46;
					goto IL_01cc;
					IL_01cc:
					if (int_0 != 1)
					{
						num2 = 22;
						num3 = 22;
						goto IL_041c;
					}
					num2 = 36;
					num3 = 36;
					goto IL_0206;
					IL_01fa:
					num2 = 16;
					num3 = 16;
					goto IL_0442;
					IL_0442:
					if (int_0 != 11)
					{
						num2 = 7;
						num3 = 7;
						goto IL_0030;
					}
					num2 = 62;
					num3 = 62;
					goto IL_0502;
					IL_0206:
					switch (int_1)
					{
					default:
						num2 = 49;
						break;
					case 20:
						int_7 += int_2;
						num2 = 31;
						break;
					case 21:
						int_6 += int_2;
						num2 = 55;
						break;
					case 22:
						int_5 += int_2;
						num2 = 29;
						break;
					case 23:
						int_4 += int_2;
						num2 = 58;
						break;
					case 24:
						int_3 += int_2;
						num2 = 9;
						break;
					case 25:
						World.int_2 += int_2;
						num2 = 56;
						break;
					}
					goto IL_029f;
					IL_029f:
					switch (num2)
					{
					case 20:
						return;
					case 7:
						break;
					case 47:
						goto IL_003c;
					case 63:
						goto IL_01c3;
					case 46:
						goto IL_01cc;
					case 51:
						goto IL_01ee;
					case 18:
						goto IL_01fa;
					case 36:
						goto IL_0206;
					case 25:
						num2 = 50;
						num3 = 50;
						goto end_IL_06bf;
					case 30:
						num2 = 24;
						num3 = 24;
						goto end_IL_06bf;
					case 49:
						num2 = 23;
						num3 = 23;
						goto end_IL_06bf;
					case 22:
						goto IL_041c;
					case 26:
						goto IL_0425;
					case 16:
						goto IL_0442;
					case 4:
						goto IL_0466;
					case 62:
						goto IL_0502;
					case 41:
						goto IL_0693;
					case 54:
						goto IL_069a;
					default:
						continue;
					case 0:
					case 1:
					case 2:
					case 3:
					case 5:
					case 6:
					case 8:
					case 9:
					case 10:
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 17:
					case 19:
					case 21:
					case 23:
					case 24:
					case 27:
					case 28:
					case 29:
					case 31:
					case 32:
					case 33:
					case 34:
					case 35:
					case 37:
					case 38:
					case 39:
					case 40:
					case 42:
					case 43:
					case 44:
					case 45:
					case 48:
					case 50:
					case 52:
					case 53:
					case 55:
					case 56:
					case 57:
					case 58:
					case 60:
					case 61:
						goto end_IL_06bf;
					}
					goto IL_0030;
					IL_069a:
					if (int_0 == 7)
					{
						num2 = 47;
						num3 = 47;
						goto IL_003c;
					}
					num2 = 18;
					num3 = 18;
					goto IL_01fa;
					IL_01ee:
					num2 = 42;
					num3 = 42;
					break;
					IL_003c:
					switch (int_1)
					{
					case 40:
						wg40 += int_2;
						num2 = 10;
						break;
					case 39:
						wg39 += int_2;
						num2 = 2;
						break;
					case 38:
						wg38 += int_2;
						num2 = 14;
						break;
					case 37:
						wg37 += int_2;
						num2 = 3;
						break;
					case 36:
						wg36 += int_2;
						num2 = 17;
						break;
					case 35:
						wg35 += int_2;
						num2 = 38;
						break;
					case 34:
						wg34 += int_2;
						num2 = 52;
						break;
					case 33:
						wg33 += int_2;
						num2 = 61;
						break;
					case 32:
						wg32 += int_2;
						num2 = 11;
						break;
					case 31:
						wg31 += int_2;
						num2 = 53;
						break;
					case 30:
						wg30 += int_2;
						num2 = 21;
						break;
					case 29:
						wg29 += int_2;
						num2 = 37;
						break;
					case 28:
						wg28 += int_2;
						num2 = 48;
						break;
					case 27:
						wg27 += int_2;
						num2 = 39;
						break;
					case 26:
						wg26 += int_2;
						num2 = 13;
						break;
					case 25:
						wg25 += int_2;
						num2 = 19;
						break;
					default:
						num2 = 25;
						break;
					}
					goto IL_029f;
					IL_041c:
					num2 = 26;
					num3 = 26;
					goto IL_0425;
					IL_0425:
					if (int_0 == 2)
					{
						num2 = 4;
						num3 = 4;
						goto IL_0466;
					}
					num2 = 41;
					num3 = 41;
					goto IL_0693;
					IL_0502:
					switch (int_1)
					{
					case 68:
						wf68 += int_2;
						num2 = 35;
						num3 = 35;
						goto end_IL_06bf;
					case 70:
						wf70 += int_2;
						num2 = 6;
						num3 = 6;
						goto end_IL_06bf;
					case 72:
						wf72 += int_2;
						num2 = 27;
						num3 = 27;
						goto end_IL_06bf;
					case 74:
						wf74 += int_2;
						num2 = 34;
						num3 = 34;
						goto end_IL_06bf;
					case 76:
						wf76 += int_2;
						num2 = 0;
						num3 = 0;
						goto end_IL_06bf;
					case 78:
						wf78 += int_2;
						num2 = 28;
						num3 = 28;
						goto end_IL_06bf;
					case 80:
						wf80 += int_2;
						num2 = 8;
						num3 = 8;
						goto end_IL_06bf;
					case 85:
						wf85 += int_2;
						num2 = 44;
						num3 = 44;
						goto end_IL_06bf;
					case 90:
						wf90 += int_2;
						num2 = 45;
						num3 = 45;
						goto end_IL_06bf;
					case 95:
						wf95 += int_2;
						num2 = 15;
						num3 = 15;
						goto end_IL_06bf;
					case 100:
						wf100 += int_2;
						num2 = 5;
						num3 = 5;
						goto end_IL_06bf;
					case 69:
					case 71:
					case 73:
					case 75:
					case 77:
					case 79:
					case 81:
					case 82:
					case 83:
					case 84:
					case 86:
					case 87:
					case 88:
					case 89:
					case 91:
					case 92:
					case 93:
					case 94:
					case 96:
					case 97:
					case 98:
					case 99:
						goto end_IL_06bf;
					}
					num2 = 51;
					num3 = 51;
					goto IL_01ee;
					IL_0466:
					switch (int_1)
					{
					default:
						num2 = 30;
						break;
					case 10:
						int_13 += int_2;
						num2 = 60;
						break;
					case 11:
						int_12 += int_2;
						num2 = 40;
						break;
					case 12:
						int_11 += int_2;
						num2 = 12;
						break;
					case 13:
						int_10 += int_2;
						num2 = 43;
						break;
					case 14:
						int_9 += int_2;
						num2 = 57;
						break;
					case 15:
						int_8 += int_2;
						num2 = 32;
						break;
					}
					goto IL_029f;
					continue;
					end_IL_06bf:
					break;
				}
				num2 = 20;
				num3 = 20;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "设置石头出错|" + int_0 + "|" + int_1 + "|" + int_2 + "|" + ex.Message);
			}
		}

		[SecureMethod]
		public void Set物品兑换()
		{
			int num;
			num = 2;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  物品兑换", "PublicDb");
			int num3;
			num3 = 5;
			int num4;
			num4 = 5;
			while (true)
			{
				switch ((dBToDataTable != null) ? 7 : 0)
				{
				case 0:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  物品兑换", "PublicDb");
					num3 = 5;
					num4 = 5;
					continue;
				case 7:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 3;
						num4 = 3;
						goto case 3;
					}
					物品兑换.Clear();
					num2 = 0;
					num3 = 8;
					num4 = 8;
					goto case 8;
				case 3:
					Form1.WriteLine(2, "加载物品兑换出错----没有物品兑换数据");
					num3 = 1;
					num4 = 1;
					break;
				case 4:
					if (num2 < dBToDataTable.Rows.Count)
					{
						Dictionary<int, 物品兑换类> dictionary;
						dictionary = 物品兑换;
						int key;
						key = num2;
						物品兑换类 物品兑换类;
						物品兑换类 = new 物品兑换类();
						物品兑换类.需要物品 = dBToDataTable.Rows[num2]["需要物品"].ToString();
						物品兑换类.武勋 = (int)dBToDataTable.Rows[num2]["武勋"];
						物品兑换类.元宝 = (int)dBToDataTable.Rows[num2]["元宝"];
						物品兑换类.生命 = (int)dBToDataTable.Rows[num2]["生命"];
						物品兑换类.攻击 = (int)dBToDataTable.Rows[num2]["攻击"];
						物品兑换类.防御 = (int)dBToDataTable.Rows[num2]["防御"];
						物品兑换类.回避 = (int)dBToDataTable.Rows[num2]["回避"];
						物品兑换类.命中 = (int)dBToDataTable.Rows[num2]["命中"];
						物品兑换类.内功 = (int)dBToDataTable.Rows[num2]["内功"];
						物品兑换类.套装 = (int)dBToDataTable.Rows[num2]["套装ID"];
						物品兑换类.金钱 = dBToDataTable.Rows[num2]["金钱"].ToString();
						物品兑换类.单件物品 = dBToDataTable.Rows[num2]["单件物品"].ToString();
						dictionary.Add(key, 物品兑换类);
						num2++;
						num3 = 9;
						num4 = 9;
						goto case 8;
					}
					num3 = 2;
					num4 = 2;
					goto case 2;
				case 8:
				case 9:
					num3 = 4;
					num4 = 4;
					goto case 4;
				case 2:
					Form1.WriteLine(2, "加载物品兑换数据完成" + dBToDataTable.Rows.Count);
					num3 = 6;
					num4 = 6;
					break;
				case 5:
					continue;
				case 1:
				case 6:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void Set加载物品回收()
		{
			int num;
			num = 2;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			string string_;
			string_ = "SELECT * FROM 物品回收";
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
			num2 = 5;
			int num4;
			num4 = 5;
			while (true)
			{
				switch ((dBToDataTable != null) ? 7 : 0)
				{
				case 0:
					return;
				default:
					string_ = "SELECT * FROM 物品回收";
					dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
					num2 = 5;
					num4 = 5;
					continue;
				case 7:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 3;
						num4 = 3;
						goto case 3;
					}
					物品回收数据.Clear();
					num3 = 0;
					num2 = 8;
					num4 = 8;
					goto case 8;
				case 3:
					Form1.WriteLine(1, "加载物品回收出错----没有物品回收数据");
					num2 = 1;
					num4 = 1;
					break;
				case 4:
					if (num3 < dBToDataTable.Rows.Count)
					{
						物品回收类 物品回收类;
						物品回收类 = new 物品回收类();
						物品回收类.需要物品 = dBToDataTable.Rows[num3]["需要物品"].ToString();
						物品回收类.武勋 = (int)dBToDataTable.Rows[num3]["武勋"];
						物品回收类.元宝 = (int)dBToDataTable.Rows[num3]["元宝"];
						物品回收类.积分 = (int)dBToDataTable.Rows[num3]["积分"];
						物品回收类.生命 = (int)dBToDataTable.Rows[num3]["生命"];
						物品回收类.攻击 = (int)dBToDataTable.Rows[num3]["攻击"];
						物品回收类.防御 = (int)dBToDataTable.Rows[num3]["防御"];
						物品回收类.回避 = (int)dBToDataTable.Rows[num3]["回避"];
						物品回收类.命中 = (int)dBToDataTable.Rows[num3]["命中"];
						物品回收类.内功 = (int)dBToDataTable.Rows[num3]["内功"];
						物品回收类.套装ID = (int)dBToDataTable.Rows[num3]["套装ID"];
						物品回收类.金钱 = dBToDataTable.Rows[num3]["金钱"].ToString();
						物品回收类.单件物品 = dBToDataTable.Rows[num3]["单件物品"].ToString();
						物品回收类.说明 = dBToDataTable.Rows[num3]["说明"].ToString();
						物品回收数据.Add(num3, 物品回收类);
						num3++;
						num2 = 9;
						num4 = 9;
						goto case 8;
					}
					num2 = 2;
					num4 = 2;
					goto case 2;
				case 8:
				case 9:
					num2 = 4;
					num4 = 4;
					goto case 4;
				case 2:
					Form1.WriteLine(2, "加载物品回收数据完成" + dBToDataTable.Rows.Count);
					num2 = 6;
					num4 = 6;
					break;
				case 5:
					continue;
				case 1:
				case 6:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void Set公告()
		{
			int num;
			num = 3;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Gg", "PublicDb");
			int num3;
			num3 = 5;
			int num4;
			num4 = 5;
			while (true)
			{
				switch ((dBToDataTable != null) ? 7 : 0)
				{
				case 0:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Gg", "PublicDb");
					num3 = 5;
					num4 = 5;
					continue;
				case 7:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 3;
						num4 = 3;
						goto case 3;
					}
					公告.Clear();
					num2 = 0;
					num3 = 8;
					num4 = 8;
					goto case 8;
				case 3:
					Form1.WriteLine(2, "加载公告出错----没有公告数据");
					num3 = 1;
					num4 = 1;
					break;
				case 4:
					if (num2 < dBToDataTable.Rows.Count)
					{
						Dictionary<int, 公告类> dictionary;
						dictionary = 公告;
						int key;
						key = num2;
						公告类 公告类;
						公告类 = new 公告类();
						公告类.String_0 = dBToDataTable.Rows[num2]["txt"].ToString();
						公告类.type = (int)dBToDataTable.Rows[num2]["type"];
						dictionary.Add(key, 公告类);
						num2++;
						num3 = 9;
						num4 = 9;
						goto case 8;
					}
					num3 = 2;
					num4 = 2;
					goto case 2;
				case 8:
				case 9:
					num3 = 4;
					num4 = 4;
					goto case 4;
				case 2:
					Form1.WriteLine(2, "加载公告数据完成" + dBToDataTable.Rows.Count);
					num3 = 6;
					num4 = 6;
					break;
				case 5:
					continue;
				case 1:
				case 6:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void Set任务数据新()
		{
			int num;
			num = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT *  FROM  TBL_XWWL_MISSION", "PublicDb");
			int num3;
			num3 = 0;
			try
			{
				string text;
				text = null;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				byte[] array;
				array = null;
				byte[] array12;
				array12 = null;
				int num6;
				num6 = 0;
				int num7;
				num7 = 0;
				string[] array14;
				array14 = null;
				任务类 任务类;
				任务类 = null;
				int num8;
				num8 = 0;
				byte[] array15;
				array15 = null;
				byte[] array16;
				array16 = null;
				byte[] array17;
				array17 = null;
				任务阶段类 任务阶段类;
				任务阶段类 = null;
				string text2;
				text2 = null;
				byte[] array18;
				array18 = null;
				int num9;
				num9 = 0;
				int num10;
				num10 = 0;
				string[] array19;
				array19 = null;
				任务阶段类 任务阶段类2;
				任务阶段类2 = null;
				int num2;
				num2 = 0;
				if (dBToDataTable == null)
				{
					return;
				}
				if (dBToDataTable.Rows.Count == 0)
				{
					Form1.WriteLine(2, "加载任务数据新出错----没有任务传书数据");
				}
				else
				{
					任务list.Clear();
					for (num4 = 0; num4 < dBToDataTable.Rows.Count; num4++)
					{
						任务类 = new 任务类();
						任务类.RwID = (int)dBToDataTable.Rows[num4]["FLD_PID"];
						num3 = 任务类.RwID;
						任务类.任务名 = dBToDataTable.Rows[num4]["FLD_NAME"].ToString();
						任务类.任务等级 = (int)dBToDataTable.Rows[num4]["FLD_LEVEL"];
						任务类.任务正邪 = (int)dBToDataTable.Rows[num4]["FLD_ZX"];
						任务类.职业 = (int)dBToDataTable.Rows[num4]["FLD_JOB"];
						任务类.NpcID = (int)dBToDataTable.Rows[num4]["FLD_NPCID"];
						任务类.NPCNAME = dBToDataTable.Rows[num4]["FLD_NPCNAME"].ToString();
						任务类.Npc坐标.地图ID = (int)dBToDataTable.Rows[num4]["FLD_MAP"];
						任务类.Npc坐标.坐标X = (int)dBToDataTable.Rows[num4]["FLD_X"];
						任务类.Npc坐标.坐标Y = (int)dBToDataTable.Rows[num4]["FLD_Y"];
						任务类.任务传书 = dBToDataTable.Rows[num4]["FLD_MSG"].ToString();
						任务类.任务开关 = (int)dBToDataTable.Rows[num4]["FLD_ON"];
						任务类.任务类型 = (int)dBToDataTable.Rows[num4]["FLD_TYPE"];
						text2 = dBToDataTable.Rows[num4]["FLD_NEED_ITEM"].ToString();
						if (text2.Length > 0)
						{
							string text3;
							text3 = text2;
							char[] separator;
							separator = new char[1]
							{
								';'
							};
							string[] array20;
							array20 = text3.Split(separator);
							string[] array2;
							array2 = array20;
							array14 = array2;
							string[] array3;
							array3 = array14;
							string[] array21;
							array21 = array3;
							foreach (string text4 in array21)
							{
								任务需要物品类 任务需要物品类;
								任务需要物品类 = new 任务需要物品类();
								char[] separator2;
								separator2 = new char[1]
								{
									'|'
								};
								string[] array4;
								array4 = text4.Split(separator2);
								任务需要物品类.物品ID = int.Parse(array4[0]);
								任务需要物品类.物品数量 = int.Parse(array4[1]);
								任务类.任务需要物品.Add(任务需要物品类);
							}
						}
						text = dBToDataTable.Rows[num4]["FLD_GET_ITEM"].ToString();
						if (text.Length > 0)
						{
							string text5;
							text5 = text;
							char[] separator3;
							separator3 = new char[1]
							{
								';'
							};
							string[] array5;
							array5 = text5.Split(separator3);
							string[] array6;
							array6 = array5;
							array19 = array6;
							string[] array7;
							array7 = array19;
							string[] array22;
							array22 = array7;
							foreach (string text6 in array22)
							{
								任务获得物品类 任务获得物品类;
								任务获得物品类 = new 任务获得物品类();
								char[] separator4;
								separator4 = new char[1]
								{
									'|'
								};
								string[] array8;
								array8 = text6.Split(separator4);
								任务获得物品类.物品ID = int.Parse(array8[0]);
								任务获得物品类.物品数量 = int.Parse(array8[1]);
								任务类.任务获得物品.Add(任务获得物品类);
							}
						}
						任务类.执行阶段数据 = (byte[])dBToDataTable.Rows[num4]["FLD_DATA"];
						if (任务类.执行阶段数据.Length < 5)
						{
							continue;
						}
						任务类.NpcID = Buffer.ToInt16(任务类.执行阶段数据, 2);
						任务类.任务阶段数量 = Buffer.ToInt16(任务类.执行阶段数据, 4);
						if (任务类.任务阶段数量 == 0)
						{
							任务阶段类 = new 任务阶段类();
							array12 = new byte[530];
							System.Buffer.BlockCopy(任务类.执行阶段数据, 6, array12, 0, 530);
							任务阶段类.阶段ID = Buffer.ToInt16(array12, 0);
							任务阶段类.NpcID = Buffer.ToInt16(array12, 2);
							任务阶段类.难度系数 = Buffer.ToInt16(array12, 4);
							for (num5 = 0; num5 < 10; num5++)
							{
								array = new byte[12];
								System.Buffer.BlockCopy(array12, num5 * 12 + 6, array, 0, 12);
								if (BitConverter.ToInt64(array, 0) == 0)
								{
									break;
								}
								Dictionary<int, 阶段需要物品类> 阶段需要物品_;
								阶段需要物品_ = 任务阶段类.阶段需要物品_;
								int key;
								key = num5;
								阶段需要物品类 阶段需要物品类;
								阶段需要物品类 = new 阶段需要物品类();
								阶段需要物品类.怪物ID = BitConverter.ToInt32(array, 0);
								阶段需要物品类.物品ID = BitConverter.ToInt32(array, 4);
								阶段需要物品类.物品总数 = BitConverter.ToInt16(array, 8);
								阶段需要物品类.实际需要数量 = BitConverter.ToInt16(array, 10);
								阶段需要物品_.Add(key, 阶段需要物品类);
							}
							for (num6 = 0; num6 < 10; num6++)
							{
								array17 = new byte[8];
								System.Buffer.BlockCopy(array12, num6 * 8 + 126, array17, 0, 8);
								if (BitConverter.ToInt32(array17, 0) == 0)
								{
									break;
								}
								Dictionary<int, 阶段奖励物品类> 阶段奖励物品_;
								阶段奖励物品_ = 任务阶段类.阶段奖励物品_;
								int key2;
								key2 = num6;
								阶段奖励物品类 阶段奖励物品类;
								阶段奖励物品类 = new 阶段奖励物品类();
								阶段奖励物品类.物品ID = BitConverter.ToInt32(array17, 0);
								阶段奖励物品类.物品数量 = BitConverter.ToInt32(array17, 4);
								阶段奖励物品_.Add(key2, 阶段奖励物品类);
							}
							byte[] array9;
							array9 = new byte[14];
							System.Buffer.BlockCopy(array12, 206, array9, 0, 14);
							任务阶段类.NPCNAME = Encoding.Default.GetString(array9).Replace("\0", string.Empty).Trim();
							任务阶段类.Npc地图ID = Buffer.ToInt16(array12, 220);
							任务阶段类.Npc坐标X = Buffer.ToInt32(array12, 222);
							任务阶段类.Npc坐标Y = Buffer.ToInt32(array12, 226);
							byte[] array10;
							array10 = new byte[300];
							System.Buffer.BlockCopy(array12, 230, array10, 0, 300);
							任务阶段类.任务阶段内容 = Encoding.Default.GetString(array10).Replace("\0", string.Empty).Trim();
							任务类.任务阶段.Add(任务阶段类);
						}
						else
						{
							for (num9 = 0; num9 < 任务类.任务阶段数量; num9++)
							{
								任务阶段类2 = new 任务阶段类();
								array16 = new byte[530];
								System.Buffer.BlockCopy(任务类.执行阶段数据, num9 * 530 + 6, array16, 0, 530);
								任务阶段类2.阶段ID = Buffer.ToInt16(array16, 0);
								任务阶段类2.NpcID = Buffer.ToInt16(array16, 2);
								任务阶段类2.难度系数 = Buffer.ToInt16(array16, 4);
								for (num2 = 0; num2 < 10; num2++)
								{
									array18 = new byte[12];
									System.Buffer.BlockCopy(array16, num2 * 12 + 6, array18, 0, 12);
									if (BitConverter.ToInt64(array18, 0) == 0)
									{
										break;
									}
									Dictionary<int, 阶段需要物品类> 阶段需要物品_2;
									阶段需要物品_2 = 任务阶段类2.阶段需要物品_;
									int key3;
									key3 = num2;
									阶段需要物品类 阶段需要物品类2;
									阶段需要物品类2 = new 阶段需要物品类();
									阶段需要物品类2.怪物ID = BitConverter.ToInt32(array18, 0);
									阶段需要物品类2.物品ID = BitConverter.ToInt32(array18, 4);
									阶段需要物品类2.物品总数 = BitConverter.ToInt16(array18, 8);
									阶段需要物品类2.实际需要数量 = BitConverter.ToInt16(array18, 10);
									阶段需要物品_2.Add(key3, 阶段需要物品类2);
								}
								for (num8 = 0; num8 < 10; num8++)
								{
									array15 = new byte[8];
									System.Buffer.BlockCopy(array16, num8 * 8 + 126, array15, 0, 8);
									if (BitConverter.ToInt32(array15, 0) == 0)
									{
										break;
									}
									Dictionary<int, 阶段奖励物品类> 阶段奖励物品_2;
									阶段奖励物品_2 = 任务阶段类2.阶段奖励物品_;
									int key4;
									key4 = num8;
									阶段奖励物品类 阶段奖励物品类2;
									阶段奖励物品类2 = new 阶段奖励物品类();
									阶段奖励物品类2.物品ID = BitConverter.ToInt32(array15, 0);
									阶段奖励物品类2.物品数量 = BitConverter.ToInt32(array15, 4);
									阶段奖励物品_2.Add(key4, 阶段奖励物品类2);
								}
								byte[] array11;
								array11 = new byte[14];
								System.Buffer.BlockCopy(array16, 206, array11, 0, 14);
								任务阶段类2.NPCNAME = Encoding.Default.GetString(array11).Replace("\0", string.Empty).Trim();
								任务阶段类2.Npc地图ID = Buffer.ToInt16(array16, 220);
								任务阶段类2.Npc坐标X = Buffer.ToInt32(array16, 222);
								任务阶段类2.Npc坐标Y = Buffer.ToInt32(array16, 226);
								byte[] array13;
								array13 = new byte[300];
								System.Buffer.BlockCopy(array16, 230, array13, 0, 300);
								任务阶段类2.任务阶段内容 = Encoding.Default.GetString(array13).Replace("\0", string.Empty).Trim();
								任务类.任务阶段.Add(任务阶段类2);
							}
						}
						任务list.Add(任务类.RwID, 任务类);
					}
					Form1.WriteLine(2, "加载任务数据新完成" + dBToDataTable.Rows.Count);
				}
				dBToDataTable.Dispose();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "加载任务数据新出错,任务ID-" + num3 + "|" + ex.ToString());
			}
		}

		[SecureMethod]
		public void Set检查物品()
		{
			int num;
			num = 15;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  XWWL_JC", "PublicDb");
			int num3;
			num3 = 4;
			int num4;
			num4 = 4;
			while (true)
			{
				switch ((dBToDataTable == null) ? 8 : 3)
				{
				case 8:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  XWWL_JC", "PublicDb");
					num3 = 4;
					num4 = 4;
					continue;
				case 3:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 2;
						num4 = 2;
						goto case 2;
					}
					物品检查.Clear();
					num2 = 0;
					num3 = 7;
					num4 = 7;
					goto case 0;
				case 2:
					Form1.WriteLine(2, "加载检查物品出错----没有检查物品数据");
					num3 = 1;
					num4 = 1;
					break;
				case 9:
					if (num2 < dBToDataTable.Rows.Count)
					{
						List<检查物品类> list;
						list = 物品检查;
						检查物品类 检查物品类;
						检查物品类 = new 检查物品类();
						检查物品类.物品ID = (int)dBToDataTable.Rows[num2]["FLD_PID"];
						检查物品类.物品类型 = (int)dBToDataTable.Rows[num2]["FLD_TYPE"];
						检查物品类.FLD_MAGIC1 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC1"];
						检查物品类.FLD_MAGIC1_1 = dBToDataTable.Rows[num2]["FLD_MAGIC1_1"].ToString();
						检查物品类.FLD_MAGIC2 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC2"];
						检查物品类.FLD_MAGIC2_2 = dBToDataTable.Rows[num2]["FLD_MAGIC2_2"].ToString();
						检查物品类.FLD_MAGIC3 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC3"];
						检查物品类.FLD_MAGIC3_3 = dBToDataTable.Rows[num2]["FLD_MAGIC3_3"].ToString();
						检查物品类.FLD_MAGIC4 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC4"];
						检查物品类.FLD_MAGIC4_4 = dBToDataTable.Rows[num2]["FLD_MAGIC4_4"].ToString();
						检查物品类.FLD_MAGIC5 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC5"];
						检查物品类.FLD_MAGIC5_5 = dBToDataTable.Rows[num2]["FLD_MAGIC5_5"].ToString();
						list.Add(检查物品类);
						num2++;
						num3 = 0;
						num4 = 0;
						goto case 0;
					}
					num3 = 5;
					num4 = 5;
					goto case 5;
				case 0:
				case 7:
					num3 = 9;
					num4 = 9;
					goto case 9;
				case 5:
					Form1.WriteLine(2, "加载检查物品数据完成" + dBToDataTable.Rows.Count);
					num3 = 6;
					num4 = 6;
					break;
				case 4:
					continue;
				case 1:
				case 6:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		public void Set制药物品()
		{
			int num;
			num = 2;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			制药物品类 制药物品类;
			制药物品类 = null;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 制药物品列表 ORDER BY 物品ID", "PublicDb");
			num2 = 7;
			int num4;
			num4 = 7;
			while (true)
			{
				switch ((dBToDataTable == null) ? 4 : 2)
				{
				case 4:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 制药物品列表 ORDER BY 物品ID", "PublicDb");
					num2 = 7;
					num4 = 7;
					continue;
				case 2:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 1;
						num4 = 1;
						goto case 1;
					}
					制药物品列表.Clear();
					num3 = 0;
					num2 = 0;
					num4 = 0;
					goto case 0;
				case 1:
					Form1.WriteLine(1, "加载制作物品完成----没有制作物品数据");
					return;
				case 8:
					if (num3 < dBToDataTable.Rows.Count)
					{
						制药物品类 = new 制药物品类();
						num2 = 6;
						num4 = 6;
						goto case 6;
					}
					num2 = 3;
					num4 = 3;
					break;
				case 6:
					try
					{
						制药物品类.物品ID = (int)dBToDataTable.Rows[num3]["物品ID"];
						制药物品类.物品名 = dBToDataTable.Rows[num3]["物品名"].ToString();
						制药物品类.物品数量 = (int)dBToDataTable.Rows[num3]["物品数量"];
						string value;
						value = dBToDataTable.Rows[num3]["需要物品"].ToString();
						制药物品类.需要物品 = JsonConvert.DeserializeObject<List<制药需要物品类>>(value);
						num2 = 2;
						if (!制药物品列表.ContainsKey(制药物品类.物品ID))
						{
							num2 = 0;
							制药物品列表.Add(制药物品类.物品ID, 制药物品类);
							num2 = 1;
						}
						num2 = 3;
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "加载制药物品 错误" + 制药物品类.物品ID + "  " + ex.Message);
					}
					num3++;
					num2 = 5;
					num4 = 5;
					goto case 0;
				case 0:
				case 5:
					num2 = 8;
					num4 = 8;
					goto case 8;
				case 7:
					continue;
				case 3:
					break;
				}
				break;
			}
			Form1.WriteLine(2, "加载制药物品 " + dBToDataTable.Rows.Count);
		}

		[SecureMethod]
		public void SetMove()
		{
			int num;
			num = 17;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			DataTable dataTable;
			dataTable = null;
			int key;
			key = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_MAP  WHERE  (X  IS  NOT  NULL)", "PublicDb");
			num2 = 9;
			int num5;
			num5 = 9;
			bool flag;
			flag = true;
			while (true)
			{
				IL_03dc:
				if (dBToDataTable != null)
				{
					num2 = 8;
					num5 = 8;
					goto IL_0276;
				}
				goto IL_0269;
				IL_02e7:
				if (num3 < dBToDataTable.Rows.Count)
				{
					List<坐标Class> list;
					list = Move;
					坐标Class 坐标Class;
					坐标Class = new 坐标Class();
					//坐标Class.Rxjh_ID = dBToDataTable.Rows[num3]["FLD_ID"].ToString();
					坐标Class.Rxjh_name = dBToDataTable.Rows[num3]["FLD_NAME"].ToString();
					坐标Class.Rxjh_Map = (int)dBToDataTable.Rows[num3]["FLD_MID"];
					坐标Class.Rxjh_X = float.Parse(dBToDataTable.Rows[num3]["X"].ToString());
					坐标Class.Rxjh_Y = float.Parse(dBToDataTable.Rows[num3]["Y"].ToString());
					坐标Class.Rxjh_Z = 15f;
					list.Add(坐标Class);
					num3++;
					num2 = 22;
					num5 = 22;
					goto IL_02b4;
				}
				num2 = 13;
				num5 = 13;
				goto IL_0049;
				IL_0269:
				while (true)
				{
					//IL_0269:
					dataTable = DBA.GetDBToDataTable("SELECT  FLD_MID,FLD_NAME  FROM  TBL_XWWL_MAP", "PublicDb");
					num2 = 15;
					num5 = 15;
					while (true)
					{
						switch ((dataTable != null) ? 1 : 2)
						{
						case 2:
							return;
						case 13:
							break;
						default:
							dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_MAP  WHERE  (X  IS  NOT  NULL)", "PublicDb");
							num2 = 9;
							num5 = 9;
							goto IL_03dc;
						case 1:
							if (dataTable.Rows.Count == 0)
							{
								num2 = 7;
								num5 = 7;
								goto case 7;
							}
							Maplist.Clear();
							num4 = 0;
							num2 = 14;
							num5 = 14;
							goto case 6;
						case 7:
							Form1.WriteLine(2, "加载自定义Move出错----没有Move数据");
							num2 = 3;
							num5 = 3;
							goto case 3;
						case 19:
							if (num4 < dataTable.Rows.Count)
							{
								key = (int)dataTable.Rows[num4]["FLD_MID"];
								num2 = 11;
								num5 = 11;
								goto case 11;
							}
							num2 = 18;
							num5 = 18;
							goto case 3;
						case 11:
							if (!Maplist.ContainsKey(key))
							{
								num2 = 4;
								num5 = 4;
								goto case 4;
							}
							goto case 12;
						case 4:
							Maplist.Add(key, dataTable.Rows[num4]["FLD_NAME"].ToString());
							num2 = 12;
							num5 = 12;
							goto case 12;
						case 12:
							num4++;
							num2 = 6;
							num5 = 6;
							goto case 6;
						case 6:
						case 14:
							num2 = 19;
							num5 = 19;
							goto case 19;
						case 3:
						case 18:
							dataTable.Dispose();
							return;
						case 15:
							continue;
						case 5:
							goto IL_0269;
						case 8:
							goto IL_0276;
						case 0:
							goto IL_027e;
						case 20:
						case 22:
							goto IL_02b4;
						case 17:
							goto IL_02be;
						case 10:
						case 16:
							goto IL_02d4;
						case 21:
							goto IL_02e7;
						case 9:
							goto IL_03dc;
						}
						break;
					}
					break;
				}
				goto IL_0049;
				IL_0276:
				num2 = 0;
				num5 = 0;
				goto IL_027e;
				IL_027e:
				if (dBToDataTable.Rows.Count == 0)
				{
					num2 = 17;
					num5 = 17;
					goto IL_02be;
				}
				Move.Clear();
				num3 = 0;
				num2 = 20;
				num5 = 20;
				goto IL_02b4;
				IL_0049:
				Form1.WriteLine(2, "加载自定义Move数据完成" + dBToDataTable.Rows.Count);
				num2 = 10;
				num5 = 10;
				goto IL_02d4;
				IL_02be:
				Form1.WriteLine(2, "加载自定义Move出错----没有Move数据");
				num2 = 16;
				num5 = 16;
				goto IL_02d4;
				IL_02d4:
				dBToDataTable.Dispose();
				num2 = 5;
				num5 = 5;
				goto IL_0269;
				IL_02b4:
				num2 = 21;
				num5 = 21;
				goto IL_02e7;
			}
		}

		[SecureMethod]
		public void SetLever()
		{
			int num;
			num = 10;
			lever.Clear();
			for (int i = 0; i < 256; i++)
			{
				if (i == 0)
				{
					lever.Add(0, 100.0);
				}
				else if (i <= 20)
				{
					lever.Add(i, lever[i - 1] * 1.3);
				}
				else if (i > 20 && i <= 40)
				{
					lever.Add(i, lever[i - 1] * 1.2);
				}
				else if (i > 40 && i <= 80)
				{
					lever.Add(i, lever[i - 1] * 1.17);
				}
				else if (i > 80)
				{
					lever.Add(i, lever[i - 1] * 1.1);
				}
			}
			Form1.WriteLine(2, "加载经验表完成");
		}

		[SecureMethod]
		public void SetMover()
		{
			int num;
			num = 4;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_VOME", "PublicDb");
			int num3;
			num3 = 1;
			int num4;
			num4 = 1;
			while (true)
			{
				switch ((dBToDataTable == null) ? 9 : 7)
				{
				case 9:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_VOME", "PublicDb");
					num3 = 1;
					num4 = 1;
					continue;
				case 7:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 0;
						num4 = 0;
						goto case 0;
					}
					Mover.Clear();
					num2 = 0;
					num3 = 2;
					num4 = 2;
					goto case 2;
				case 0:
					Form1.WriteLine(2, "加载Move出错----没有Move数据");
					num3 = 3;
					num4 = 3;
					break;
				case 8:
					if (num2 < dBToDataTable.Rows.Count)
					{
						List<MoveClass> mover;
						mover = Mover;
						MoveClass moveClass;
						moveClass = new MoveClass();
						moveClass.MAP = (int)dBToDataTable.Rows[num2]["MAP"];
						moveClass.X = float.Parse(dBToDataTable.Rows[num2]["X"].ToString());
						moveClass.Y = float.Parse(dBToDataTable.Rows[num2]["Y"].ToString());
						moveClass.Z = float.Parse(dBToDataTable.Rows[num2]["Z"].ToString());
						moveClass.ToMAP = (int)dBToDataTable.Rows[num2]["ToMAP"];
						moveClass.ToX = float.Parse(dBToDataTable.Rows[num2]["ToX"].ToString());
						moveClass.ToY = float.Parse(dBToDataTable.Rows[num2]["ToY"].ToString());
						moveClass.ToZ = float.Parse(dBToDataTable.Rows[num2]["ToZ"].ToString());
						mover.Add(moveClass);
						num2++;
						num3 = 6;
						num4 = 6;
						goto case 2;
					}
					num3 = 4;
					num4 = 4;
					goto case 4;
				case 2:
				case 6:
					num3 = 8;
					num4 = 8;
					goto case 8;
				case 4:
					Form1.WriteLine(2, "加载Move数据完成" + dBToDataTable.Rows.Count);
					num3 = 5;
					num4 = 5;
					break;
				case 1:
					continue;
				case 3:
				case 5:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void SetKONGFU()
		{
			int num;
			num = 7;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_KONGFU", "PublicDb");
			num2 = 7;
			int num4;
			num4 = 7;
			while (true)
			{
				switch ((dBToDataTable == null) ? 8 : 6)
				{
				case 8:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_KONGFU", "PublicDb");
					num2 = 7;
					num4 = 7;
					continue;
				case 6:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 0;
						num4 = 0;
						goto case 0;
					}
					TBL_KONGFU.Clear();
					num3 = 0;
					num2 = 2;
					num4 = 2;
					goto case 1;
				case 0:
					Form1.WriteLine(2, "加载武功出错----没有武功数据");
					num2 = 9;
					num4 = 9;
					break;
				case 4:
					if (num3 < dBToDataTable.Rows.Count)
					{
						武功类 武功类;
						武功类 = new 武功类();
						武功类.FLD_NAME = dBToDataTable.Rows[num3]["FLD_NAME"].ToString();
						武功类.FLD_AT = (int)dBToDataTable.Rows[num3]["FLD_AT"];
						武功类.FLD_EFFERT = (int)dBToDataTable.Rows[num3]["FLD_EFFERT"];
						武功类.FLD_INDEX = (int)dBToDataTable.Rows[num3]["FLD_INDEX"];
						武功类.FLD_JOB = (int)dBToDataTable.Rows[num3]["FLD_JOB"];
						武功类.FLD_JOBLEVEL = (int)dBToDataTable.Rows[num3]["FLD_JOBLEVEL"];
						武功类.FLD_LEVEL = (int)dBToDataTable.Rows[num3]["FLD_LEVEL"];
						武功类.FLD_MP = (int)dBToDataTable.Rows[num3]["FLD_MP"];
						武功类.FLD_NEEDEXP = (int)dBToDataTable.Rows[num3]["FLD_NEEDEXP"];
						武功类.FLD_PID = (int)dBToDataTable.Rows[num3]["FLD_PID"];
						武功类.FLD_TYPE = (int)dBToDataTable.Rows[num3]["FLD_TYPE"];
						武功类.FLD_ZX = (int)dBToDataTable.Rows[num3]["FLD_ZX"];
						武功类.FLD_攻击数量 = (int)dBToDataTable.Rows[num3]["FLD_攻击数量"];
						武功类.FLD_武功类型 = (int)dBToDataTable.Rows[num3]["FLD_武功类型"];
						武功类.FLD_每级加MP = (int)dBToDataTable.Rows[num3]["FLD_每级加MP"];
						武功类.FLD_每级加历练 = (int)dBToDataTable.Rows[num3]["FLD_每级加历练"];
						武功类.FLD_每级危害 = dBToDataTable.Rows[num3]["FLD_每级危害"].ToString();
						武功类.FLD_每级加危害 = (int)dBToDataTable.Rows[num3]["FLD_每级加危害"];
						武功类.FLD_每级武功点数 = (int)dBToDataTable.Rows[num3]["FLD_每级武功点数"];
						武功类.FLD_TIME = (int)dBToDataTable.Rows[num3]["FLD_TIME"];
						武功类.FLD_DEATHTIME = (int)dBToDataTable.Rows[num3]["FLD_DEATHTIME"];
						武功类.FLD_CDTIME = (int)dBToDataTable.Rows[num3]["FLD_CDTIME"];
						武功类.FLD_武功最高级别 = (int)dBToDataTable.Rows[num3]["FLD_武功最高级别"];
						武功类.FLD_每级加修炼等级 = (int)dBToDataTable.Rows[num3]["FLD_每级加修炼等级"];
						TBL_KONGFU.Add(武功类.FLD_PID, 武功类);
						num3++;
						num2 = 1;
						num4 = 1;
						goto case 1;
					}
					num2 = 5;
					num4 = 5;
					goto case 5;
				case 1:
				case 2:
					num2 = 4;
					num4 = 4;
					goto case 4;
				case 5:
					Form1.WriteLine(2, "加载武功数据完成" + dBToDataTable.Rows.Count);
					num2 = 3;
					num4 = 3;
					break;
				case 7:
					continue;
				case 3:
				case 9:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public static BbgSellClass 查询百宝物品(int int_0)
		{
			using (Dictionary<int, BbgSellClass>.ValueCollection.Enumerator enumerator = 百宝阁数据.Values.GetEnumerator())
			{
				BbgSellClass bbgSellClass;
				bbgSellClass = null;
				BbgSellClass bbgSellClass2;
				bbgSellClass2 = null;
				while (enumerator.MoveNext())
				{
					bbgSellClass = enumerator.Current;
					if (bbgSellClass.PID == int_0)
					{
						return bbgSellClass;
					}
				}
			}
			return null;
		}

		[SecureMethod]
		public void SetBbgItem()
		{
			int num;
			num = 16;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM ITEMSELL", "BBG");
			num2 = 7;
			int num4;
			num4 = 7;
			while (true)
			{
				switch ((dBToDataTable == null) ? 8 : 6)
				{
				case 8:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM ITEMSELL", "BBG");
					num2 = 7;
					num4 = 7;
					continue;
				case 6:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 0;
						num4 = 0;
						goto case 0;
					}
					百宝阁属性物品类list.Clear();
					num3 = 0;
					num2 = 2;
					num4 = 2;
					goto case 1;
				case 0:
					Form1.WriteLine(1, "加载百宝阁物品----没有百宝阁数据");
					num2 = 9;
					num4 = 9;
					break;
				case 4:
					if (num3 < dBToDataTable.Rows.Count)
					{
						百宝阁类 百宝阁类;
						百宝阁类 = new 百宝阁类();
						百宝阁类.PID = (int)dBToDataTable.Rows[num3]["FLD_PID"];
						百宝阁类.NAME = dBToDataTable.Rows[num3]["FLD_NAME"].ToString();
						百宝阁类.PRICE = long.Parse(dBToDataTable.Rows[num3]["FLD_PRICE"].ToString());
						百宝阁类.DESC = dBToDataTable.Rows[num3]["FLD_DESC"].ToString();
						百宝阁类.TYPE = (int)dBToDataTable.Rows[num3]["FLD_TYPE"];
						百宝阁类.RETURN = (int)dBToDataTable.Rows[num3]["FLD_RETURN"];
						百宝阁类.NUMBER = (int)dBToDataTable.Rows[num3]["FLD_NUMBER"];
						百宝阁类.MAGIC0 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC1"];
						百宝阁类.MAGIC1 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC2"];
						百宝阁类.MAGIC2 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC3"];
						百宝阁类.MAGIC3 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC4"];
						百宝阁类.MAGIC4 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC5"];
						百宝阁类.觉醒 = (int)dBToDataTable.Rows[num3]["FLD_初级附魂"];
						百宝阁类.中级魂 = (int)dBToDataTable.Rows[num3]["FLD_中级附魂"];
						百宝阁类.进化 = (int)dBToDataTable.Rows[num3]["FLD_进化"];
						百宝阁类.绑定 = (int)dBToDataTable.Rows[num3]["FLD_是否绑定"];
						百宝阁类.使用天数 = (int)dBToDataTable.Rows[num3]["FLD_DAYS"];
						百宝阁属性物品类list.Add(百宝阁类.PID, 百宝阁类);
						num3++;
						num2 = 1;
						num4 = 1;
						goto case 1;
					}
					num2 = 5;
					num4 = 5;
					goto case 5;
				case 1:
				case 2:
					num2 = 4;
					num4 = 4;
					goto case 4;
				case 5:
					Form1.WriteLine(2, "加载百宝阁数据完成" + dBToDataTable.Rows.Count);
					num2 = 3;
					num4 = 3;
					break;
				case 7:
					continue;
				case 3:
				case 9:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void SetItme()
		{
			int num;
			num = 13;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			try
			{
				int num4;
				num4 = 0;
				bool flag5;
				flag5 = true;
				while (true)
				{
					DataTable dBToDataTable;
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_ITEM", "PublicDb");
					num2 = 10;
					int num5;
					num5 = 10;
					bool flag;
					flag = true;
					while (true)
					{
						IL_0721:
						if (dBToDataTable != null)
						{
							num2 = 8;
							num5 = 8;
							bool flag2;
							flag2 = true;
							bool flag6;
							flag6 = true;
							while (true)
							{
								IL_0050:
								num2 = 6;
								num5 = 6;
								bool flag3;
								flag3 = true;
								bool flag7;
								flag7 = true;
								while (true)
								{
									IL_005f:
									if (dBToDataTable.Rows.Count != 0)
									{
										PVP装备.Clear();
										Itme.Clear();
										num4 = 0;
										num2 = 11;
										num5 = 11;
										bool flag4;
										flag4 = true;
										bool flag8;
										flag8 = true;
										while (true)
										{
											IL_00a1:
											num2 = 4;
											num5 = 4;
											while (true)
											{
												switch ((num4 >= dBToDataTable.Rows.Count) ? 7 : 0)
												{
												case 12:
													return;
												case 8:
													goto IL_0050;
												case 6:
													goto IL_005f;
												case 9:
												case 11:
													goto IL_00a1;
												case 0:
													try
													{
														ItmeClass itmeClass;
														itmeClass = new ItmeClass();
														int num6;
														num6 = (int)dBToDataTable.Rows[num4]["FLD_NJ"];
														itmeClass.FLD_AT = (int)dBToDataTable.Rows[num4]["FLD_AT1"];
														itmeClass.FLD_AT_Max = (int)dBToDataTable.Rows[num4]["FLD_AT2"];
														itmeClass.FLD_DF = (int)dBToDataTable.Rows[num4]["FLD_DF"];
														itmeClass.FLD_RESIDE1 = (int)dBToDataTable.Rows[num4]["FLD_RESIDE1"];
														itmeClass.FLD_RESIDE2 = (int)dBToDataTable.Rows[num4]["FLD_RESIDE2"];
														itmeClass.FLD_JOB_LEVEL = (int)dBToDataTable.Rows[num4]["FLD_JOB_LEVEL"];
														itmeClass.FLD_LEVEL = (int)dBToDataTable.Rows[num4]["FLD_LEVEL"];
														itmeClass.FLD_RECYCLE_MONEY = (int)dBToDataTable.Rows[num4]["FLD_RECYCLE_MONEY"];
														itmeClass.FLD_SALE_MONEY = (int)dBToDataTable.Rows[num4]["FLD_SALE_MONEY"];
														itmeClass.FLD_PID = int.Parse(dBToDataTable.Rows[num4]["FLD_PID"].ToString());
														itmeClass.FLD_SEX = (int)dBToDataTable.Rows[num4]["FLD_SEX"];
														itmeClass.FLD_WEIGHT = (int)dBToDataTable.Rows[num4]["FLD_WEIGHT"];
														itmeClass.FLD_ZX = (int)dBToDataTable.Rows[num4]["FLD_ZX"];
														itmeClass.FLD_SIDE = (int)dBToDataTable.Rows[num4]["FLD_SIDE"];
														itmeClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[num4]["FLD_MAGIC1"];
														itmeClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[num4]["FLD_MAGIC2"];
														itmeClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[num4]["FLD_MAGIC3"];
														itmeClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[num4]["FLD_MAGIC4"];
														itmeClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[num4]["FLD_MAGIC5"];
														itmeClass.FLD_UP_LEVEL = (int)dBToDataTable.Rows[num4]["FLD_UP_LEVEL"];
														itmeClass.FLD_XW = (int)dBToDataTable.Rows[num4]["FLD_WX"];
														itmeClass.FLD_XWJD = (int)dBToDataTable.Rows[num4]["FLD_WXJD"];
														itmeClass.FLD_TYPE = (int)dBToDataTable.Rows[num4]["FLD_TYPE"];
														itmeClass.FLD_QUESTITEM = (int)dBToDataTable.Rows[num4]["FLD_QUESTITEM"];
														itmeClass.ItmeNAME = dBToDataTable.Rows[num4]["FLD_NAME"].ToString();
														itmeClass.FLD_NJ = num6;
														itmeClass.FLD_LOCK = (int)dBToDataTable.Rows[num4]["FLD_LOCK"];
														itmeClass.FLD_NEED_MONEY = (int)dBToDataTable.Rows[num4]["FLD_NEED_MONEY"];
														itmeClass.FLD_NEED_FIGHTEXP = (int)dBToDataTable.Rows[num4]["FLD_NEED_FIGHTEXP"];
														itmeClass.FLD_INTEGRATION = (int)dBToDataTable.Rows[num4]["FLD_INTEGRATION"];
														itmeClass.FLD_SERIES = (int)dBToDataTable.Rows[num4]["FLD_SERIES"];
														num3 = itmeClass.FLD_PID;
														Itme.Add(itmeClass.FLD_PID, itmeClass);
														num2 = 2;
														if (num6 == 1000)
														{
															num2 = 0;
															PVP类 pVP类;
															pVP类 = new PVP类();
															pVP类.物品ID = int.Parse(dBToDataTable.Rows[num4]["FLD_PID"].ToString());
															pVP类.物品类型 = (int)dBToDataTable.Rows[num4]["FLD_RESIDE2"];
															pVP类.物品等级 = (int)dBToDataTable.Rows[num4]["FLD_LEVEL"];
															PVP装备.Add(pVP类.物品ID, pVP类);
															num2 = 1;
														}
														num2 = 3;
													}
													catch (Exception ex)
													{
														Form1.WriteLine(1, num3 + "|" + ex.Message);
													}
													num4++;
													num2 = 9;
													num5 = 9;
													goto IL_00a1;
												case 7:
													Form1.WriteLine(2, "加载物品数据完成" + dBToDataTable.Rows.Count);
													num2 = 1;
													num5 = 1;
													goto IL_06f1;
												case 4:
													continue;
												case 2:
													goto IL_06dd;
												case 1:
												case 3:
													goto IL_06f1;
												case 5:
													goto IL_0717;
												case 10:
													goto IL_0721;
												}
												break;
											}
											break;
										}
										break;
									}
									num2 = 2;
									num5 = 2;
									goto IL_06dd;
									IL_06dd:
									Form1.WriteLine(2, "加载物品出错----没有物品数据");
									num2 = 3;
									num5 = 3;
									goto IL_06f1;
									IL_06f1:
									dBToDataTable.Dispose();
									num2 = 5;
									num5 = 5;
									goto IL_0717;
								}
								break;
							}
							break;
						}
						goto IL_0717;
						IL_0717:
						num2 = 12;
						num5 = 12;
						return;
					}
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, num3 + "|" + ex2.Message);
			}
		}

		[SecureMethod]
		public void SetShop()
		{
			int num;
			num = 6;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_SELL  ORDER  BY  FLD_INDEX", "PublicDb");
			int num3;
			num3 = 6;
			int num4;
			num4 = 6;
			while (true)
			{
				switch ((dBToDataTable == null) ? 7 : 3)
				{
				case 7:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_SELL  ORDER  BY  FLD_INDEX", "PublicDb");
					num3 = 6;
					num4 = 6;
					continue;
				case 3:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 1;
						num4 = 1;
						goto case 1;
					}
					Shop.Clear();
					num2 = 0;
					num3 = 9;
					num4 = 9;
					goto case 5;
				case 1:
					Form1.WriteLine(2, "加载物品商店----没有物品数据");
					num3 = 2;
					num4 = 2;
					break;
				case 0:
					if (num2 < dBToDataTable.Rows.Count)
					{
						List<ShopClass> shop;
						shop = Shop;
						ShopClass shopClass;
						shopClass = new ShopClass();
						shopClass.FLD_NID = int.Parse(dBToDataTable.Rows[num2]["FLD_NID"].ToString());
						shopClass.FLD_INDEX = (int)dBToDataTable.Rows[num2]["FLD_INDEX"];
						shopClass.FLD_PID = int.Parse(dBToDataTable.Rows[num2]["FLD_PID"].ToString());
						shopClass.FLD_MONEY = long.Parse(dBToDataTable.Rows[num2]["FLD_MONEY"].ToString());
						shopClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC0"];
						shopClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC1"];
						shopClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC2"];
						shopClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC3"];
						shopClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC4"];
						shopClass.需要武勋 = (int)dBToDataTable.Rows[num2]["FLD_需要武勋"];
						shop.Add(shopClass);
						num2++;
						num3 = 5;
						num4 = 5;
						goto case 5;
					}
					num3 = 8;
					num4 = 8;
					goto case 8;
				case 5:
				case 9:
					num3 = 0;
					num4 = 0;
					goto case 0;
				case 8:
					Form1.WriteLine(2, "加载物品商店完成" + dBToDataTable.Rows.Count);
					num3 = 4;
					num4 = 4;
					break;
				case 6:
					continue;
				case 2:
				case 4:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		public void Set制作物品()
		{
			int num;
			num = 9;
			int num2;
			num2 = 0;
			制作物品类 制作物品类;
			制作物品类 = null;
			int num3;
			num3 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  制作物品列表  ORDER  BY  物品ID", "PublicDb");
			num2 = 5;
			int num4;
			num4 = 5;
			while (true)
			{
				switch ((dBToDataTable == null) ? 6 : 2)
				{
				case 6:
				case 7:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  制作物品列表  ORDER  BY  物品ID", "PublicDb");
					num2 = 5;
					num4 = 5;
					break;
				case 2:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 1;
						num4 = 1;
						goto case 1;
					}
					制作物品列表.Clear();
					num3 = 0;
					num2 = 4;
					num4 = 4;
					goto case 3;
				case 1:
					Form1.WriteLine(2, "加载制作物品完成----没有制作物品数据");
					return;
				case 8:
					try
					{
						制作物品类.物品ID = (int)dBToDataTable.Rows[num3]["物品ID"];
						制作物品类.物品名 = dBToDataTable.Rows[num3]["物品名"].ToString();
						制作物品类.物品数量 = (int)dBToDataTable.Rows[num3]["物品数量"];
						制作物品类.制作类型 = (int)dBToDataTable.Rows[num3]["制作类型"];
						制作物品类.制作等级 = (int)dBToDataTable.Rows[num3]["制作等级"];
						string value;
						value = dBToDataTable.Rows[num3]["需要物品"].ToString();
						制作物品类.需要物品 = JsonConvert.DeserializeObject<List<制作需要物品类>>(value);
						num2 = 1;
						if (!制作物品列表.ContainsKey(制作物品类.物品ID))
						{
							num2 = 3;
							制作物品列表.Add(制作物品类.物品ID, 制作物品类);
							num2 = 2;
						}
						num2 = 0;
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "加载制作物品  错误" + 制作物品类.物品ID + "    " + ex.Message);
					}
					num3++;
					num2 = 3;
					num4 = 3;
					goto case 3;
				case 0:
					if (num3 < dBToDataTable.Rows.Count)
					{
						制作物品类 = new 制作物品类();
						num2 = 8;
						num4 = 8;
						goto case 8;
					}
					num2 = 7;
					num4 = 7;
					return;
				case 3:
				case 4:
					num2 = 0;
					num4 = 0;
					goto case 0;
				case 5:
					break;
				}
			}
		}

		[SecureMethod]
		public void SetDrop()
		{
			int num;
			num = 6;
			try
			{
				DropClass dropClass;
				dropClass = null;
				int num2;
				num2 = 0;
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_DROP  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", "PublicDb");
				if (dBToDataTable == null)
				{
					return;
				}
				if (dBToDataTable.Rows.Count == 0)
				{
					Form1.WriteLine(2, "加载掉落物品完成----没有物品数据");
				}
				else
				{
					Drop.Clear();
					for (num2 = 0; num2 < dBToDataTable.Rows.Count; num2++)
					{
						dropClass = new DropClass();
						try
						{
							dropClass.FLD_LEVEL1 = (int)dBToDataTable.Rows[num2]["FLD_LEVEL1"];
							dropClass.FLD_LEVEL2 = (int)dBToDataTable.Rows[num2]["FLD_LEVEL2"];
							dropClass.FLD_PID = (int)dBToDataTable.Rows[num2]["FLD_PID"];
							dropClass.FLD_PIDNew = (int)dBToDataTable.Rows[num2]["FLD_PID"];
							dropClass.FLD_PP = (int)dBToDataTable.Rows[num2]["FLD_PP"];
							dropClass.FLD_NAME = dBToDataTable.Rows[num2]["FLD_NAME"].ToString();
							dropClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC0"];
							dropClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC1"];
							dropClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC2"];
							dropClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC3"];
							dropClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC4"];
							dropClass.FLD_初级附魂 = (int)dBToDataTable.Rows[num2]["FLD_初级附魂"];
							dropClass.FLD_中级附魂 = (int)dBToDataTable.Rows[num2]["FLD_中级附魂"];
							dropClass.FLD_进化 = (int)dBToDataTable.Rows[num2]["FLD_进化"];
							dropClass.FLD_绑定 = (int)dBToDataTable.Rows[num2]["FLD_绑定"];
							dropClass.FLD_MAGICNew0 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC0"];
							dropClass.FLD_MAGICNew1 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC1"];
							dropClass.FLD_MAGICNew2 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC2"];
							dropClass.FLD_MAGICNew3 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC3"];
							dropClass.FLD_MAGICNew4 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC4"];
							dropClass.是否开启公告 = (int)dBToDataTable.Rows[num2]["是否开启公告"];
							try
							{
								if (dBToDataTable.Rows[0]["FLD_SUNX"] != DBNull.Value && dBToDataTable.Rows[num2]["FLD_SUNX"].ToString().Length != 0)
								{
									string value;
									value = dBToDataTable.Rows[num2]["FLD_SUNX"].ToString();
									dropClass.DropShuX = JsonConvert.DeserializeObject<List<DropShuXClass>>(value);
								}
							}
							catch
							{
							}
							Drop.Add(dropClass);
						}
						catch (Exception ex)
						{
							Form1.WriteLine(1, "加载掉落物品  错误" + dropClass.FLD_NAME + "    " + ex.Message);
						}
					}
					Form1.WriteLine(2, "加载掉落物品  " + dBToDataTable.Rows.Count);
				}
				dBToDataTable.Dispose();
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "加载掉落物品  错误" + ex2.Message);
			}
		}

		[SecureMethod]
		public void Set_GSDrop()
		{
			int num;
			num = 7;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			DropClass dropClass;
			dropClass = null;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_DROP_GS  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", "PublicDb");
			num2 = 5;
			int num4;
			num4 = 5;
			while (true)
			{
				switch ((dBToDataTable == null) ? 4 : 8)
				{
				case 4:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_DROP_GS  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", "PublicDb");
					num2 = 5;
					num4 = 5;
					continue;
				case 8:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 6;
						num4 = 6;
						goto case 6;
					}
					Drop_GS.Clear();
					num3 = 0;
					num2 = 7;
					num4 = 7;
					goto case 2;
				case 6:
					BossDrop.Clear();
					Form1.WriteLine(2, "加载高手怪掉落物品完成----没有物品数据");
					num2 = 1;
					num4 = 1;
					break;
				case 3:
					if (num3 < dBToDataTable.Rows.Count)
					{
						dropClass = new DropClass();
						num2 = 0;
						num4 = 0;
						goto case 0;
					}
					num2 = 9;
					num4 = 9;
					goto case 9;
				case 0:
					try
					{
						dropClass.FLD_LEVEL1 = (int)dBToDataTable.Rows[num3]["FLD_LEVEL1"];
						dropClass.FLD_LEVEL2 = (int)dBToDataTable.Rows[num3]["FLD_LEVEL2"];
						dropClass.FLD_PID = (int)dBToDataTable.Rows[num3]["FLD_PID"];
						dropClass.FLD_PP = (int)dBToDataTable.Rows[num3]["FLD_PP"];
						dropClass.FLD_PIDNew = (int)dBToDataTable.Rows[num3]["FLD_PID"];
						dropClass.FLD_NAME = dBToDataTable.Rows[num3]["FLD_NAME"].ToString();
						dropClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC0"];
						dropClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC1"];
						dropClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC2"];
						dropClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC3"];
						dropClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC4"];
						dropClass.FLD_初级附魂 = (int)dBToDataTable.Rows[num3]["FLD_初级附魂"];
						dropClass.FLD_中级附魂 = (int)dBToDataTable.Rows[num3]["FLD_中级附魂"];
						dropClass.FLD_进化 = (int)dBToDataTable.Rows[num3]["FLD_进化"];
						dropClass.FLD_绑定 = (int)dBToDataTable.Rows[num3]["FLD_绑定"];
						dropClass.FLD_MAGICNew0 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC0"];
						dropClass.FLD_MAGICNew1 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC1"];
						dropClass.FLD_MAGICNew2 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC2"];
						dropClass.FLD_MAGICNew3 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC3"];
						dropClass.FLD_MAGICNew4 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC4"];
						dropClass.是否开启公告 = (int)dBToDataTable.Rows[num3]["是否开启公告"];
						try
						{
							num2 = 0;
							if (dBToDataTable.Rows[0]["FLD_SUNX"] != DBNull.Value)
							{
								num2 = 3;
								num2 = 1;
								if (dBToDataTable.Rows[num3]["FLD_SUNX"].ToString().Length != 0)
								{
									num2 = 4;
									string value;
									value = dBToDataTable.Rows[num3]["FLD_SUNX"].ToString();
									dropClass.DropShuX = JsonConvert.DeserializeObject<List<DropShuXClass>>(value);
									num2 = 5;
								}
							}
							num2 = 2;
						}
						catch
						{
						}
						Drop_GS.Add(dropClass);
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "加载掉落物品  错误" + dropClass.FLD_NAME + "    " + ex.Message);
					}
					num3++;
					num2 = 2;
					num4 = 2;
					goto case 2;
				case 2:
				case 7:
					num2 = 3;
					num4 = 3;
					goto case 3;
				case 9:
					Form1.WriteLine(2, "加载高手怪落物品  " + dBToDataTable.Rows.Count);
					num2 = 10;
					num4 = 10;
					break;
				case 5:
					continue;
				case 1:
				case 10:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void SetBossDrop()
		{
			int num;
			num = 18;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			DropClass dropClass;
			dropClass = null;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_BossDROP  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", "PublicDb");
			num2 = 9;
			int num4;
			num4 = 9;
			while (true)
			{
				switch ((dBToDataTable == null) ? 5 : 6)
				{
				case 5:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_BossDROP  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", "PublicDb");
					num2 = 9;
					num4 = 9;
					continue;
				case 6:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 7;
						num4 = 7;
						goto case 7;
					}
					BossDrop.Clear();
					num3 = 0;
					num2 = 8;
					num4 = 8;
					goto case 3;
				case 7:
					BossDrop.Clear();
					Form1.WriteLine(2, "加载BOSS掉落物品完成----没有物品数据");
					num2 = 4;
					num4 = 4;
					break;
				case 10:
					if (num3 < dBToDataTable.Rows.Count)
					{
						dropClass = new DropClass();
						num2 = 0;
						num4 = 0;
						goto case 0;
					}
					num2 = 2;
					num4 = 2;
					goto case 2;
				case 0:
					try
					{
						dropClass.FLD_LEVEL1 = (int)dBToDataTable.Rows[num3]["FLD_LEVEL1"];
						dropClass.FLD_LEVEL2 = (int)dBToDataTable.Rows[num3]["FLD_LEVEL2"];
						dropClass.FLD_PID = (int)dBToDataTable.Rows[num3]["FLD_PID"];
						dropClass.FLD_PIDNew = (int)dBToDataTable.Rows[num3]["FLD_PID"];
						dropClass.FLD_PP = (int)dBToDataTable.Rows[num3]["FLD_PP"];
						dropClass.FLD_NAME = dBToDataTable.Rows[num3]["FLD_NAME"].ToString();
						dropClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC0"];
						dropClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC1"];
						dropClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC2"];
						dropClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC3"];
						dropClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC4"];
						dropClass.FLD_初级附魂 = (int)dBToDataTable.Rows[num3]["FLD_初级附魂"];
						dropClass.FLD_中级附魂 = (int)dBToDataTable.Rows[num3]["FLD_中级附魂"];
						dropClass.FLD_进化 = (int)dBToDataTable.Rows[num3]["FLD_进化"];
						dropClass.FLD_绑定 = (int)dBToDataTable.Rows[num3]["FLD_绑定"];
						dropClass.FLD_MAGICNew0 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC0"];
						dropClass.FLD_MAGICNew1 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC1"];
						dropClass.FLD_MAGICNew2 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC2"];
						dropClass.FLD_MAGICNew3 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC3"];
						dropClass.FLD_MAGICNew4 = (int)dBToDataTable.Rows[num3]["FLD_MAGIC4"];
						dropClass.是否开启公告 = (int)dBToDataTable.Rows[num3]["是否开启公告"];
						try
						{
							num2 = 4;
							if (dBToDataTable.Rows[0]["FLD_SUNX"] != DBNull.Value)
							{
								num2 = 2;
								num2 = 0;
								if (dBToDataTable.Rows[num3]["FLD_SUNX"].ToString().Length != 0)
								{
									num2 = 5;
									string value;
									value = dBToDataTable.Rows[num3]["FLD_SUNX"].ToString();
									dropClass.DropShuX = JsonConvert.DeserializeObject<List<DropShuXClass>>(value);
									num2 = 1;
								}
							}
							num2 = 3;
						}
						catch
						{
						}
						BossDrop.Add(dropClass);
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "加载掉落物品  错误" + dropClass.FLD_NAME + "    " + ex.Message);
					}
					num3++;
					num2 = 3;
					num4 = 3;
					goto case 3;
				case 3:
				case 8:
					num2 = 10;
					num4 = 10;
					goto case 10;
				case 2:
					Form1.WriteLine(2, "加载BOSS掉落物品  " + dBToDataTable.Rows.Count);
					num2 = 1;
					num4 = 1;
					break;
				case 9:
					continue;
				case 1:
				case 4:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void SetOpen()
		{
			int num;
			num = 1;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_OPEN", "PublicDb");
			int num3;
			num3 = 8;
			int num4;
			num4 = 8;
			while (true)
			{
				switch ((dBToDataTable == null) ? 1 : 6)
				{
				case 1:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_OPEN", "PublicDb");
					num3 = 8;
					num4 = 8;
					continue;
				case 6:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 9;
						num4 = 9;
						goto case 9;
					}
					Open.Clear();
					num2 = 0;
					num3 = 0;
					num4 = 0;
					goto case 0;
				case 7:
					if (num2 < dBToDataTable.Rows.Count)
					{
						List<OpenClass> open;
						open = Open;
						OpenClass openClass;
						openClass = new OpenClass();
						openClass.FLD_PID = (int)dBToDataTable.Rows[num2]["FLD_PID"];
						openClass.FLD_PIDX = (int)dBToDataTable.Rows[num2]["FLD_PIDX"];
						openClass.FLD_NUMBER = (int)dBToDataTable.Rows[num2]["FLD_NUMBER"];
						openClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC1"];
						openClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC2"];
						openClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC3"];
						openClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC4"];
						openClass.FLD_MAGIC5 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC5"];
						openClass.FLD_觉醒 = (int)dBToDataTable.Rows[num2]["FLD_FJ_觉醒"];
						openClass.FLD_进化 = (int)dBToDataTable.Rows[num2]["FLD_FJ_进化"];
						openClass.FLD_中级附魂 = (int)dBToDataTable.Rows[num2]["FLD_FJ_中级附魂"];
						openClass.FLD_BD = (int)dBToDataTable.Rows[num2]["FLD_BD"];
						openClass.FLD_DAYS = (int)dBToDataTable.Rows[num2]["FLD_DAYS"];
						openClass.FLD_PP = (int)dBToDataTable.Rows[num2]["FLD_PP"];
						openClass.FLD_NAME = dBToDataTable.Rows[num2]["FLD_NAME"].ToString();
						openClass.FLD_NAMEX = dBToDataTable.Rows[num2]["FLD_NAMEX"].ToString();
						openClass.是否开启公告 = (int)dBToDataTable.Rows[num2]["是否开启公告"];
						open.Add(openClass);
						num2++;
						num3 = 5;
						num4 = 5;
						goto case 0;
					}
					num3 = 4;
					num4 = 4;
					goto case 4;
				case 0:
				case 5:
					num3 = 7;
					num4 = 7;
					goto case 7;
				case 4:
					Form1.WriteLine(2, "加载开箱物品  " + dBToDataTable.Rows.Count);
					num3 = 3;
					num4 = 3;
					break;
				case 9:
					Form1.WriteLine(2, "加载开箱物品完成----没有开箱物品数据");
					num3 = 2;
					num4 = 2;
					break;
				case 8:
					continue;
				case 2:
				case 3:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		public void 荣誉门派排行()
		{
			int num;
			num = 4;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT TOP 10  * FROM 荣誉门派排行 where FLD_FQ='" + 分区编号 + "' Order By FLD_RY Desc"), "GameServer");
			int num3;
			num3 = 7;
			int num4;
			num4 = 7;
			while (true)
			{
				switch ((dBToDataTable == null) ? 1 : 6)
				{
				case 1:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT TOP 10  * FROM 荣誉门派排行 where FLD_FQ='" + 分区编号 + "' Order By FLD_RY Desc"), "GameServer");
					num3 = 7;
					num4 = 7;
					continue;
				case 6:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 3;
						num4 = 3;
						goto case 3;
					}
					门派排名数据.Clear();
					num2 = 0;
					num3 = 0;
					num4 = 0;
					goto case 0;
				case 3:
					门派排名数据.Clear();
					Form1.WriteLine(1, "加载荣誉武林排行----没有荣誉门派排行数据");
					num3 = 5;
					num4 = 5;
					break;
				case 8:
					if (num2 < dBToDataTable.Rows.Count)
					{
						门派排名 门派排名;
						门派排名 = new 门派排名();
						门派排名.门派帮派名 = dBToDataTable.Rows[num2]["FLD_BP"].ToString();
						门派排名.门派人物名 = dBToDataTable.Rows[num2]["FLD_NAME"].ToString();
						门派排名.门派正邪 = (int)dBToDataTable.Rows[num2]["FLD_ZX"];
						门派排名.门派职业 = (int)dBToDataTable.Rows[num2]["FLD_JOB"];
						门派排名.门派转职 = (int)dBToDataTable.Rows[num2]["FLD_JOB_LEVEL"];
						门派排名.门派人物等级 = (int)dBToDataTable.Rows[num2]["FLD_LEVEL"];
						门派排名.门派荣誉点 = (int)dBToDataTable.Rows[num2]["FLD_RY"];
						门派排名.门派分区ID = dBToDataTable.Rows[num2]["FLD_FQ"].ToString();
						门派排名 item;
						item = 门派排名;
						门派排名数据.Add(item);
						num2++;
						num3 = 4;
						num4 = 4;
						goto case 0;
					}
					num3 = 2;
					num4 = 2;
					break;
				case 0:
				case 4:
					num3 = 8;
					num4 = 8;
					goto case 8;
				case 7:
					continue;
				case 2:
				case 5:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void Set套装()
		{
			int num;
			num = 2;
			int num2;
			num2 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  ITMECLSS", "WebDb");
			int num3;
			num3 = 7;
			int num4;
			num4 = 7;
			while (true)
			{
				switch ((dBToDataTable == null) ? 3 : 0)
				{
				case 3:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  ITMECLSS", "WebDb");
					num3 = 7;
					num4 = 7;
					continue;
				case 0:
					if (dBToDataTable.Rows.Count == 0)
					{
						num3 = 1;
						num4 = 1;
						goto case 1;
					}
					套装数据.Clear();
					num2 = 0;
					num3 = 5;
					num4 = 5;
					goto case 2;
				case 1:
					Form1.WriteLine(2, "加载套装物品完成----没有套装物品数据");
					num3 = 4;
					num4 = 4;
					break;
				case 6:
					if (num2 < dBToDataTable.Rows.Count)
					{
						List<ItemSellClass> list;
						list = 套装数据;
						ItemSellClass itemSellClass;
						itemSellClass = new ItemSellClass();
						itemSellClass.ID = (int)dBToDataTable.Rows[num2]["ID"];
						itemSellClass.Type = (int)dBToDataTable.Rows[num2]["FLD_TYPE"];
						itemSellClass.Reside = (int)dBToDataTable.Rows[num2]["FLD_RESIDE"];
						itemSellClass.name = dBToDataTable.Rows[num2]["FLD_NAME"].ToString();
						itemSellClass.String_0 = dBToDataTable.Rows[num2]["FLD_SQL"].ToString();
						itemSellClass.Magic0 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC0"];
						itemSellClass.Magic1 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC1"];
						itemSellClass.Magic2 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC2"];
						itemSellClass.Magic3 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC3"];
						itemSellClass.Magic4 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC4"];
						itemSellClass.Magic5 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC5"];
						itemSellClass.NJ = (int)dBToDataTable.Rows[num2]["FLD_FJ_NJ"];
						itemSellClass.DAYS = (int)dBToDataTable.Rows[num2]["FLD_DAYS"];
						itemSellClass.进化 = (int)dBToDataTable.Rows[num2]["FLD_FJ_进化"];
						itemSellClass.觉醒 = (int)dBToDataTable.Rows[num2]["FLD_FJ_觉醒"];
						itemSellClass.中级附魂 = (int)dBToDataTable.Rows[num2]["FLD_FJ_中级附魂"];
						itemSellClass.BD = (int)dBToDataTable.Rows[num2]["FLD_BD"];
						list.Add(itemSellClass);
						num2++;
						num3 = 2;
						num4 = 2;
						goto case 2;
					}
					num3 = 9;
					num4 = 9;
					goto case 9;
				case 2:
				case 5:
					num3 = 6;
					num4 = 6;
					goto case 6;
				case 9:
					Form1.WriteLine(2, "加载套装物品  " + dBToDataTable.Rows.Count);
					num3 = 8;
					num4 = 8;
					break;
				case 7:
					continue;
				case 4:
				case 8:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void Set升天气功()
		{
			int num;
			num = 4;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  升天气功  ORDER  BY  气功ID", "PublicDb");
			num2 = 7;
			int num4;
			num4 = 7;
			while (true)
			{
				switch ((dBToDataTable == null) ? 3 : 0)
				{
				case 3:
					return;
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  升天气功  ORDER  BY  气功ID", "PublicDb");
					num2 = 7;
					num4 = 7;
					continue;
				case 0:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 1;
						num4 = 1;
						goto case 1;
					}
					升天气功List.Clear();
					num3 = 0;
					num2 = 5;
					num4 = 5;
					goto case 2;
				case 1:
					Form1.WriteLine(2, "加载升天气功完成----没有升天气功数据");
					num2 = 4;
					num4 = 4;
					break;
				case 6:
					if (num3 < dBToDataTable.Rows.Count)
					{
						升天气功总类 升天气功总类;
						升天气功总类 = new 升天气功总类();
						升天气功总类.气功ID = (int)dBToDataTable.Rows[num3]["气功ID"];
						升天气功总类.气功名 = dBToDataTable.Rows[num3]["气功名"].ToString();
						升天气功总类.物品ID = (int)dBToDataTable.Rows[num3]["物品ID"];
						升天气功总类.人物职业1 = (int)dBToDataTable.Rows[num3]["人物职业1"];
						升天气功总类.人物职业2 = (int)dBToDataTable.Rows[num3]["人物职业2"];
						升天气功总类.人物职业3 = (int)dBToDataTable.Rows[num3]["人物职业3"];
						升天气功总类.人物职业4 = (int)dBToDataTable.Rows[num3]["人物职业4"];
						升天气功总类.人物职业5 = (int)dBToDataTable.Rows[num3]["人物职业5"];
						升天气功总类.人物职业6 = (int)dBToDataTable.Rows[num3]["人物职业6"];
						升天气功总类.人物职业7 = (int)dBToDataTable.Rows[num3]["人物职业7"];
						升天气功总类.人物职业8 = (int)dBToDataTable.Rows[num3]["人物职业8"];
						升天气功总类.人物职业9 = (int)dBToDataTable.Rows[num3]["人物职业9"];
						升天气功总类.人物职业10 = (int)dBToDataTable.Rows[num3]["人物职业10"];
						升天气功总类.人物职业11 = (int)dBToDataTable.Rows[num3]["人物职业11"];
						升天气功总类.人物职业12 = (int)dBToDataTable.Rows[num3]["人物职业12"];
						升天气功总类.人物职业13 = (int)dBToDataTable.Rows[num3]["人物职业13"];
						升天气功总类.FLD_每点加成比率值 = (double)dBToDataTable.Rows[num3]["FLD_每点加成比率值"];
						升天气功List.Add(升天气功总类.气功ID, 升天气功总类);
						num3++;
						num2 = 2;
						num4 = 2;
						goto case 2;
					}
					num2 = 9;
					num4 = 9;
					goto case 9;
				case 2:
				case 5:
					num2 = 6;
					num4 = 6;
					goto case 6;
				case 9:
					Form1.WriteLine(2, "加载升天气功  " + dBToDataTable.Rows.Count);
					num2 = 8;
					num4 = 8;
					break;
				case 7:
					continue;
				case 4:
				case 8:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void SetMonSter()
		{
			int num;
			num = 9;
			int num2;
			num2 = 0;
			Dictionary<int, MapClass>.ValueCollection.Enumerator enumerator;
			enumerator = default(Dictionary<int, MapClass>.ValueCollection.Enumerator);
			NpcClass npcClass;
			npcClass = null;
			Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator2;
			enumerator2 = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_MONSTER", "PublicDb");
			if (dBToDataTable == null)
			{
				return;
			}
			if (dBToDataTable.Rows.Count == 0)
			{
				Form1.WriteLine(2, "加载怪物数据完成----没有怪物数据");
			}
			else
			{
				MonSter.Clear();
				for (num2 = 0; num2 < dBToDataTable.Rows.Count; num2++)
				{
					try
					{
						MonSterClss monSterClss;
						monSterClss = new MonSterClss();
						monSterClss.FLD_PID = (int)dBToDataTable.Rows[num2]["FLD_PID"];
						monSterClss.FLD_AT = (int)dBToDataTable.Rows[num2]["FLD_AT"];
						monSterClss.FLD_AUTO = (int)dBToDataTable.Rows[num2]["FLD_AUTO"];
						monSterClss.FLD_BOSS = (int)dBToDataTable.Rows[num2]["FLD_BOSS"];
						monSterClss.FLD_DF = (int)dBToDataTable.Rows[num2]["FLD_DF"];
						monSterClss.Level = (int)dBToDataTable.Rows[num2]["FLD_LEVEL"];
						monSterClss.Name = dBToDataTable.Rows[num2]["FLD_NAME"].ToString();
						monSterClss.Rxjh_Exp = (int)dBToDataTable.Rows[num2]["FLD_EXP"];
						monSterClss.Rxjh_HP = (int)dBToDataTable.Rows[num2]["FLD_HP"];
						monSterClss.FLD_NPC = (int)dBToDataTable.Rows[num2]["FLD_NPC"];
						monSterClss.FLD_QUEST = (int)dBToDataTable.Rows[num2]["FLD_QUEST"];
						monSterClss.FLD_QUESTID = (int)dBToDataTable.Rows[num2]["FLD_QUESTID"];
						monSterClss.FLD_STAGES = (int)dBToDataTable.Rows[num2]["FLD_STAGES"];
						monSterClss.FLD_QUESTITEM = (int)dBToDataTable.Rows[num2]["FLD_QUESTITEM"];
						monSterClss.FLD_PP = (int)dBToDataTable.Rows[num2]["FLD_PP"];
						MonSter.Add(monSterClss.FLD_PID, monSterClss);
						if (Map == null || Map.Count <= 0)
						{
							continue;
						}
						foreach (MapClass value in Map.Values)
						{
							foreach (NpcClass value2 in value.npcTemplate.Values)
							{
								if (value2.FLD_PID == monSterClss.FLD_PID)
								{
									value2.FLD_AT = monSterClss.FLD_AT;
									value2.FLD_DF = monSterClss.FLD_AT;
									value2.Rxjh_Exp = monSterClss.Rxjh_Exp;
									value2.FLD_AUTO = monSterClss.FLD_AUTO;
									value2.FLD_BOSS = monSterClss.FLD_BOSS;
									value2.Level = monSterClss.Level;
									value2.Rxjh_HP = monSterClss.Rxjh_HP;
								}
							}
						}
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "加载怪物数据  出错：" + ex);
					}
				}
				Form1.WriteLine(2, "加载怪物数据完成  " + dBToDataTable.Rows.Count);
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public void SetNpc()
		{
			int num;
			num = 2;
			int num2;
			num2 = 0;
			MapClass value;
			value = null;
			MonSterClss value2;
			value2 = null;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_NPC", "PublicDb");
			if (dBToDataTable == null)
			{
				return;
			}
			if (dBToDataTable.Rows.Count == 0)
			{
				Form1.WriteLine(2, "加载NPC数据出错----没有NPC数据");
			}
			else
			{
				Map.Clear();
				NpcList.Clear();
				for (num2 = 0; num2 < dBToDataTable.Rows.Count; num2++)
				{
					try
					{
						NpcClass npcClass;
						npcClass = new NpcClass();
						npcClass.FLD_PID = (int)dBToDataTable.Rows[num2]["FLD_PID"];
						if (MonSter.TryGetValue(npcClass.FLD_PID, out value2) && npcClass.FLD_PID >= 10000)
						{
							npcClass.Name = value2.Name;
							npcClass.Level = value2.Level;
							npcClass.Rxjh_Exp = value2.Rxjh_Exp;
							npcClass.IsNpc = value2.FLD_NPC;
							npcClass.Max_Rxjh_HP = value2.Rxjh_HP;
							npcClass.Rxjh_HP = value2.Rxjh_HP;
							npcClass.FLD_AT = value2.FLD_AT;
							npcClass.FLD_DF = value2.FLD_DF;
							npcClass.FLD_AUTO = value2.FLD_AUTO;
							npcClass.FLD_BOSS = value2.FLD_BOSS;
							npcClass.FLD_NEWTIME = (int)dBToDataTable.Rows[num2]["FLD_NEWTIME"];
						}
						else
						{
							npcClass.Name = dBToDataTable.Rows[num2]["FLD_NAME"].ToString();
							npcClass.Level = 0;
							npcClass.Rxjh_Exp = 0;
							npcClass.IsNpc = 1;
							npcClass.Max_Rxjh_HP = 32000;
							npcClass.Rxjh_HP = 32000;
							npcClass.FLD_AT = 0.0;
							npcClass.FLD_DF = 0.0;
							npcClass.FLD_AUTO = 0;
							npcClass.FLD_BOSS = 0;
							npcClass.FLD_NEWTIME = 0;
						}
						npcClass.Rxjh_Map = (int)dBToDataTable.Rows[num2]["FLD_MID"];
						npcClass.FLD_FACE1 = float.Parse(dBToDataTable.Rows[num2]["FLD_FACE0"].ToString());
						npcClass.FLD_FACE2 = float.Parse(dBToDataTable.Rows[num2]["FLD_FACE"].ToString());
						npcClass.Rxjh_X = float.Parse(dBToDataTable.Rows[num2]["FLD_X"].ToString());
						npcClass.Rxjh_Y = float.Parse(dBToDataTable.Rows[num2]["FLD_Y"].ToString());
						npcClass.Rxjh_Z = float.Parse(dBToDataTable.Rows[num2]["FLD_Z"].ToString());
						npcClass.Rxjh_cs_X = float.Parse(dBToDataTable.Rows[num2]["FLD_X"].ToString());
						npcClass.Rxjh_cs_Y = float.Parse(dBToDataTable.Rows[num2]["FLD_Y"].ToString());
						npcClass.Rxjh_cs_Z = float.Parse(dBToDataTable.Rows[num2]["FLD_Z"].ToString());
						if (Map.TryGetValue(npcClass.Rxjh_Map, out value))
						{
							value.method_1(npcClass);
						}
						else
						{
							value = new MapClass();
							value.MapID = npcClass.Rxjh_Map;
							value.method_1(npcClass);
							Map.Add(value.MapID, value);
						}
						if (npcClass.FLD_PID >= 10000)
						{
							try
							{
								if (!NpcList.ContainsKey(npcClass.FLD_PID))
								{
									NpcList.Add(npcClass.FLD_PID, npcClass);
								}
							}
							catch
							{
								continue;
							}
						}
						if (npcClass.IsNpc == 1 && npcClass.FLD_PID != 5)
						{
							npcClass.自动Move.Enabled = false;
							npcClass.自动Move.Close();
							npcClass.自动Move.Dispose();
							npcClass.自动Move = null;
							npcClass.自动攻击.Enabled = false;
							npcClass.自动攻击.Close();
							npcClass.自动攻击.Dispose();
							npcClass.自动攻击 = null;
							if (npcClass.自动复活 != null)
							{
								npcClass.自动复活.Enabled = false;
							}
						}
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "加载NPC数据  出错：" + ex);
					}
				}
				Form1.WriteLine(2, "加载NPC数据完成  " + dBToDataTable.Rows.Count);
			}
			dBToDataTable.Dispose();
		}

		[SecureMethod]
		public static void DelNpc(int int_0, int int_1)
		{
			int num;
			num = 5;
			try
			{
				NpcClass npcClass;
				npcClass = null;
				List<NpcClass>.Enumerator enumerator;
				enumerator = default(List<NpcClass>.Enumerator);
				List<NpcClass> list;
				list = new List<NpcClass>();
				foreach (NpcClass value in MapClass.GetnpcTemplate(int_0).Values)
				{
					if (value.FLD_PID == int_1)
					{
						list.Add(value);
					}
				}
				if (list == null)
				{
					return;
				}
				foreach (NpcClass item in list)
				{
					item.Dispose();
				}
				list.Clear();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "删除怪  [" + int_1 + "]出错：" + ex);
			}
		}

		[SecureMethod]
		public static void delBoss(int int_0, int int_1)
		{
			int num;
			num = 5;
			try
			{
				NpcClass npcClass;
				npcClass = null;
				List<NpcClass>.Enumerator enumerator;
				enumerator = default(List<NpcClass>.Enumerator);
				List<NpcClass> list;
				list = new List<NpcClass>();
				foreach (NpcClass value in MapClass.GetnpcTemplate(int_0).Values)
				{
					if (value.FLD_PID == int_1)
					{
						list.Add(value);
					}
				}
				if (list == null)
				{
					return;
				}
				foreach (NpcClass item in list)
				{
					item.发送怪物一次性死亡数据();
				}
				list.Clear();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "删除怪  [" + int_1 + "]出错：" + ex);
			}
		}

		[SecureMethod]
		public static void AddNpc(int int_0, float float_0, float float_1, int int_1)
		{
			int num;
			num = 16;
			try
			{
				NpcClass npcClass;
				npcClass = null;
				MonSterClss value;
				value = null;
				MapClass value2;
				value2 = null;
				if (MonSter.TryGetValue(int_0, out value))
				{
					npcClass = new NpcClass();
					npcClass.FLD_PID = value.FLD_PID;
					npcClass.Name = value.Name;
					npcClass.Level = value.Level;
					npcClass.Rxjh_Exp = value.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = 0f;
					npcClass.FLD_FACE2 = 0f;
					npcClass.Max_Rxjh_HP = value.Rxjh_HP;
					npcClass.Rxjh_HP = value.Rxjh_HP;
					npcClass.FLD_AT = value.FLD_AT;
					npcClass.FLD_DF = value.FLD_DF;
					npcClass.FLD_AUTO = value.FLD_AUTO;
					npcClass.FLD_BOSS = ((int_1 == 101 || int_1 == 801) ? 1 : value.FLD_BOSS);
					npcClass.FLD_NEWTIME = 10;
					npcClass.一次性怪 = true;
					if (Map.TryGetValue(npcClass.Rxjh_Map, out value2))
					{
						value2.method_1(npcClass);
					}
					else
					{
						MapClass mapClass;
						mapClass = new MapClass();
						mapClass.MapID = npcClass.Rxjh_Map;
						mapClass.method_1(npcClass);
						Map.Add(mapClass.MapID, mapClass);
					}
					npcClass.获取范围玩家发送增加数据包();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "增加怪  [" + int_0 + "]出错：" + ex);
			}
		}

		public static void 添加天魔怪物(int int_0, float float_0, float float_1, int int_1, int int_2)
		{
			int num;
			num = 8;
			try
			{
				NpcClass npcClass;
				npcClass = null;
				MapClass value;
				value = null;
				MonSterClss value2;
				value2 = null;
				if (MonSter.TryGetValue(int_0, out value2))
				{
					npcClass = new NpcClass();
					npcClass.FLD_PID = value2.FLD_PID;
					npcClass.Name = value2.Name;
					npcClass.Level = value2.Level;
					npcClass.Rxjh_Exp = value2.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					if (int_0 == 16431)
					{
						npcClass.FLD_FACE1 = -1f;
						npcClass.FLD_FACE2 = 0f;
					}
					else
					{
						npcClass.FLD_FACE1 = 0f;
						npcClass.FLD_FACE2 = 0f;
					}
					npcClass.Max_Rxjh_HP = value2.Rxjh_HP;
					npcClass.Rxjh_HP = value2.Rxjh_HP;
					npcClass.FLD_AT = value2.FLD_AT;
					npcClass.FLD_DF = value2.FLD_DF;
					npcClass.FLD_AUTO = int_2;
					npcClass.FLD_BOSS = value2.FLD_BOSS;
					npcClass.一次性怪 = true;
					if (Map.TryGetValue(npcClass.Rxjh_Map, out value))
					{
						value.method_1(npcClass);
					}
					else
					{
						MapClass mapClass;
						mapClass = new MapClass();
						mapClass.MapID = npcClass.Rxjh_Map;
						mapClass.method_1(npcClass);
						Map.Add(mapClass.MapID, mapClass);
					}
					npcClass.获取范围玩家发送增加数据包();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "增加怪 [" + int_0 + "]出错：" + ex);
			}
		}

		public static void 天魔神宫雕像击杀添加怪物()
		{
			天魔神宫大门是否死亡 = 0;
			DelNpc(42001, 16431);
			Thread.Sleep(500);
			DelNpc(42001, 16430);
			Thread.Sleep(1000);
			添加天魔怪物(16430, -430f, -393f, 42001, 0);
			Thread.Sleep(1000);
			添加天魔怪物(16431, 57f, 470f, 42001, 0);
			Thread.Sleep(1000);
			添加天魔怪物(16435, -435f, 523f, 42001, 0);
		}

		[SecureMethod]
		public static void AddNpc(int int_0, float float_0, float float_1, int int_1, int int_2, int int_3, bool bool_0, int int_4)
		{
			int num;
			num = 11;
			try
			{
				MapClass value;
				value = null;
				NpcClass npcClass;
				npcClass = null;
				MonSterClss value2;
				value2 = null;
				if (MonSter.TryGetValue(int_0, out value2))
				{
					npcClass = new NpcClass();
					npcClass.FLD_PID = value2.FLD_PID;
					npcClass.Name = value2.Name;
					npcClass.Level = value2.Level;
					npcClass.Rxjh_Exp = value2.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = int_2;
					npcClass.FLD_FACE2 = int_3;
					npcClass.Max_Rxjh_HP = value2.Rxjh_HP;
					npcClass.Rxjh_HP = value2.Rxjh_HP;
					npcClass.FLD_AT = value2.FLD_AT;
					npcClass.FLD_DF = value2.FLD_DF;
					npcClass.FLD_AUTO = value2.FLD_AUTO;
					npcClass.FLD_BOSS = value2.FLD_BOSS;
					npcClass.一次性怪 = bool_0;
					npcClass.FLD_NEWTIME = int_4;
					if (Map.TryGetValue(npcClass.Rxjh_Map, out value))
					{
						value.method_1(npcClass);
					}
					else
					{
						MapClass mapClass;
						mapClass = new MapClass();
						mapClass.MapID = npcClass.Rxjh_Map;
						mapClass.method_1(npcClass);
						Map.Add(mapClass.MapID, mapClass);
					}
					npcClass.获取范围玩家发送增加数据包();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "增加怪  [" + int_0 + "]出错：" + ex);
			}
		}

		[SecureMethod]
		public static void SerNpc(int int_0, float float_0, float float_1, int int_1)
		{
			int num;
			num = 18;
			try
			{
				MapClass value;
				value = null;
				NpcClass npcClass;
				npcClass = null;
				MonSterClss value2;
				value2 = null;
				if (MonSter.TryGetValue(int_0, out value2))
				{
					npcClass = new NpcClass();
					npcClass.FLD_PID = value2.FLD_PID;
					npcClass.Name = value2.Name;
					npcClass.Level = value2.Level;
					npcClass.Rxjh_Exp = value2.Rxjh_Exp;
					npcClass.Rxjh_X = float_0;
					npcClass.Rxjh_Y = float_1;
					npcClass.Rxjh_Z = 15f;
					npcClass.Rxjh_cs_X = float_0;
					npcClass.Rxjh_cs_Y = float_1;
					npcClass.Rxjh_cs_Z = 15f;
					npcClass.Rxjh_Map = int_1;
					npcClass.IsNpc = 0;
					npcClass.FLD_FACE1 = 0f;
					npcClass.FLD_FACE2 = 0f;
					npcClass.Max_Rxjh_HP = value2.Rxjh_HP;
					npcClass.Rxjh_HP = value2.Rxjh_HP;
					npcClass.FLD_AT = value2.FLD_AT;
					npcClass.FLD_DF = value2.FLD_DF;
					npcClass.FLD_AUTO = value2.FLD_AUTO;
					npcClass.FLD_BOSS = value2.FLD_BOSS;
					npcClass.FLD_NEWTIME = 10;
					if (Map.TryGetValue(npcClass.Rxjh_Map, out value))
					{
						value.method_1(npcClass);
					}
					else
					{
						MapClass mapClass;
						mapClass = new MapClass();
						mapClass.MapID = npcClass.Rxjh_Map;
						mapClass.method_1(npcClass);
						Map.Add(mapClass.MapID, mapClass);
					}
					npcClass.获取范围玩家发送增加数据包();
					DBA.ExeSqlCommand($"INSERT  INTO  TBL_XWWL_NPC(FLD_PID,FLD_X,FLD_Y,FLD_Z,FLD_FACE0,FLD_FACE,FLD_MID,FLD_NAME,FLD_HP,FLD_AT,FLD_DF,FLD_NPC,FLD_NEWTIME,FLD_LEVEL,FLD_EXP,FLD_AUTO,FLD_BOSS)VALUES  ({npcClass.FLD_PID},{float_0},{float_1},{15},{0},{0},{npcClass.Rxjh_Map},'{npcClass.Name}',{npcClass.Max_Rxjh_HP},{npcClass.FLD_AT},{npcClass.FLD_DF},{0},{10},{npcClass.Level},{npcClass.Rxjh_Exp},{npcClass.FLD_AUTO},{npcClass.FLD_BOSS})", "PublicDb");
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "增加怪  [" + int_0 + "]出错：" + ex);
			}
		}

		public static bool InConnectList(int int_0)
		{
			try
			{
				int num;
				num = 0;
				bool result;
				result = false;
				int num2;
				num2 = 0;
				while (true)
				{
					NetState value;
					switch ((!list.TryGetValue(int_0, out value)) ? 1 : 2)
					{
					case 1:
						goto end_IL_0001;
					case 2:
						result = true;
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
			return false;
		}

		public static void ProcessNpcMove()
		{
			int num;
			num = 17;
			try
			{
				int num2;
				num2 = 0;
				using (Dictionary<int, MapClass>.ValueCollection.Enumerator enumerator2 = Map.Values.GetEnumerator())
				{
					num2 = 2;
					Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator;
					enumerator = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
					NpcClass npcClass;
					npcClass = null;
					while (true)
					{
						num2 = 4;
						if (!enumerator2.MoveNext())
						{
							break;
						}
						MapClass current;
						current = enumerator2.Current;
						enumerator = current.npcTemplate.Values.GetEnumerator();
						num2 = 1;
						try
						{
							num2 = 9;
							int num3;
							num3 = 9;
							bool flag4;
							flag4 = true;
							while (true)
							{
								IL_006e:
								bool flag;
								flag = true;
								bool flag5;
								flag5 = true;
								while (true)
								{
									IL_0078:
									num2 = 17;
									num3 = 17;
									bool flag2;
									flag2 = true;
									bool flag6;
									flag6 = true;
									while (true)
									{
										IL_0089:
										if (enumerator.MoveNext())
										{
											npcClass = enumerator.Current;
											num2 = 22;
											num3 = 22;
											bool flag3;
											flag3 = true;
											bool flag7;
											flag7 = true;
											while (true)
											{
												IL_00b4:
												if (npcClass.IsNpc == 1)
												{
													num2 = 1;
													num3 = 1;
													goto IL_02c0;
												}
												goto IL_02b6;
												IL_00d2:
												if (npcClass.FLD_PID != 5)
												{
													goto IL_006e;
												}
												num2 = 8;
												num3 = 8;
												goto IL_02b6;
												IL_02b6:
												while (true)
												{
													//IL_02b6:
													num2 = 6;
													num3 = 6;
													while (true)
													{
														switch ((npcClass._PlayList.Count == 0) ? 14 : 11)
														{
														case 3:
															break;
														default:
															goto IL_0078;
														case 17:
															goto IL_0089;
														case 22:
															goto IL_00b4;
														case 18:
															goto IL_00d2;
														case 11:
															if (npcClass.NPC死亡)
															{
																goto IL_0078;
															}
															num2 = 21;
															num3 = 21;
															goto case 21;
														case 14:
															num2 = 12;
															num3 = 12;
															goto case 12;
														case 12:
															if (npcClass.自动Move.Enabled)
															{
																num2 = 16;
																num3 = 16;
																goto case 16;
															}
															goto case 4;
														case 16:
															npcClass.自动Move.Enabled = false;
															num2 = 4;
															num3 = 4;
															goto case 4;
														case 4:
															num2 = 5;
															num3 = 5;
															goto case 5;
														case 5:
															if (!npcClass.自动攻击.Enabled)
															{
																goto IL_0078;
															}
															num2 = 19;
															num3 = 19;
															goto case 19;
														case 19:
															npcClass.自动攻击.Enabled = false;
															num2 = 7;
															num3 = 7;
															goto IL_0078;
														case 21:
															num2 = 0;
															num3 = 0;
															goto case 0;
														case 0:
															if (npcClass.自动Move.Enabled)
															{
																goto IL_0078;
															}
															num2 = 2;
															num3 = 2;
															goto case 2;
														case 2:
															num2 = 10;
															num3 = 10;
															goto case 10;
														case 10:
															if (npcClass.自动攻击.Enabled)
															{
																goto IL_0078;
															}
															num2 = 15;
															num3 = 15;
															goto case 15;
														case 15:
															npcClass.自动Move.Enabled = true;
															num2 = 20;
															num3 = 20;
															goto IL_0078;
														case 6:
															continue;
														case 8:
															goto IL_02b6;
														case 1:
															goto IL_02c0;
														case 13:
															goto IL_02e0;
														}
														break;
													}
													break;
												}
												break;
												IL_02c0:
												num2 = 18;
												num3 = 18;
												goto IL_00d2;
											}
											break;
										}
										num2 = 13;
										num3 = 13;
										goto IL_02e0;
										IL_02e0:
										num2 = 3;
										num3 = 3;
										break;
									}
									break;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
					}
					num2 = 3;
					num2 = 0;
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "ProcessNpcMove()出错  " + ex);
			}
		}

		public static void ProcessSqlQueue()
		{
			int num;
			num = 12;
			try
			{
				int num2;
				num2 = 0;
				num2 = 7;
				DbPoolClass dbPoolClass;
				dbPoolClass = null;
				int num3;
				num3 = 7;
				bool flag;
				flag = true;
				while (true)
				{
					if (jlMsg == 1)
					{
						num2 = 2;
						num3 = 2;
						goto IL_002b;
					}
					goto IL_01a4;
					IL_002b:
					Form1.WriteLine(0, "ProcessSqlQueue111()");
					num2 = 1;
					num3 = 1;
					goto IL_01a4;
					IL_01a4:
					while (true)
					{
						//IL_01a4:
						num2 = 3;
						num3 = 3;
						while (true)
						{
							switch ((SqlPool.Count <= 0) ? 6 : 5)
							{
							case 0:
								return;
							case 2:
								goto IL_002b;
							case 5:
								if (jlMsg == 1)
								{
									num2 = 9;
									num3 = 9;
									goto case 9;
								}
								goto case 8;
							case 9:
								Form1.WriteLine(0, "ProcessSqlQueue");
								num2 = 8;
								num3 = 8;
								goto case 8;
							case 8:
								dbPoolClass = (DbPoolClass)SqlPool.Dequeue();
								num2 = 4;
								num3 = 4;
								goto case 4;
							case 4:
								try
								{
									num2 = 1;
									if (DbPoolClass.DbPoolClassRun(dbPoolClass.Conn, dbPoolClass.Sql, dbPoolClass.Prams, dbPoolClass.Type) == -1)
									{
										num2 = 3;
										SqlPool.Enqueue(dbPoolClass);
										Form1.WriteLine(1, "ProcessSqlQueue()2 数据库连接出错 " + SqlPool.Count);
										Thread.Sleep(500);
										num2 = 2;
									}
									num2 = 0;
								}
								catch (Exception ex)
								{
									Form1.WriteLine(1, "ProcessSqlQueue()1出错 " + ex);
									Thread.Sleep(1);
								}
								goto IL_01a4;
							case 6:
								num2 = 0;
								num3 = 0;
								return;
							case 3:
								continue;
							case 1:
								goto IL_01a4;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "ProcessSqlQueue()出错 " + ex2);
			}
		}

		public static string pWord(string string_0, int int_0)
		{
			int num;
			num = 0;
			num = 7;
			char c;
			c = '\0';
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			string text;
			text = null;
			int num6;
			num6 = 7;
			while (true)
			{
				string text2;
				string text3;
				string str;
				switch ((string_0 == null) ? 5 : 2)
				{
				case 2:
					if (string_0.Equals(string.Empty))
					{
						num = 4;
						num6 = 4;
						goto case 4;
					}
					text = string.Empty;
					num = 13;
					num6 = 13;
					goto case 13;
				case 4:
					return string.Empty;
				case 5:
					return null;
				case 13:
					if (int_0 != 2)
					{
						break;
					}
					num = 9;
					num6 = 9;
					goto case 9;
				case 9:
					num5 = string_0.Length;
					text = string.Empty;
					num4 = Convert.ToInt32(string_0.ToCharArray(0, 1)[0]) % 10;
					num2 = 2;
					num = 10;
					num6 = 10;
					goto case 3;
				case 1:
					if (num2 < num5)
					{
						num3 = Convert.ToInt32(string_0.ToCharArray(num2, 1)[0]);
						num = 11;
						num6 = 11;
						goto case 11;
					}
					num = 8;
					num6 = 8;
					break;
				case 11:
					if (Convert.ToInt32(string_0.ToCharArray(num2 - 1, 1)[0]) % 2 == 0)
					{
						num = 0;
						num6 = 0;
						goto case 0;
					}
					c = (char)(num3 - (num2 - 1) / 2 - num4);
					num = 6;
					num6 = 6;
					goto case 6;
				case 0:
					c = (char)(num3 + (num2 - 1) / 2 + num4);
					num = 12;
					num6 = 12;
					goto case 12;
				case 12:
					text2 = c.ToString();
					goto IL_0197;
				case 6:
					text2 = c.ToString();
					goto IL_0197;
				case 3:
				case 10:
					num = 1;
					num6 = 1;
					goto case 1;
				default:
					continue;
				case 8:
					break;
					IL_0197:
					text3 = text2;
					str = text3;
					text += str;
					num2 += 2;
					num = 3;
					num6 = 3;
					goto case 3;
				}
				break;
			}
			return text;
		}

		public static int GetRandomSeed()
		{
			byte[] array;
			array = new byte[4];
			new RNGCryptoServiceProvider().GetBytes(array);
			return BitConverter.ToInt32(array, 0);
		}

		public static int GetValue(int int_0, int int_1)
		{
			int num;
			num = 15;
			int num12;
			num12 = 0;
			int num23;
			num23 = 0;
			try
			{
				num12 = 186;
				int num29;
				num29 = 0;
				string text;
				text = null;
				int num30;
				num30 = 0;
				int num31;
				num31 = 0;
				int result;
				result = 0;
				string text8;
				text8 = null;
				int num32;
				num32 = 0;
				int num33;
				num33 = 0;
				int num34;
				num34 = 0;
				int num2;
				num2 = 0;
				string text9;
				text9 = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				string text10;
				text10 = null;
				string text11;
				text11 = null;
				int num5;
				num5 = 0;
				uint num6;
				num6 = 0u;
				uint num7;
				num7 = 0u;
				uint num8;
				num8 = 0u;
				int num9;
				num9 = 0;
				int num10;
				num10 = 0;
				string a;
				a = null;
				uint num11;
				num11 = 0u;
				string text12;
				text12 = null;
				int num13;
				num13 = 0;
				int num14;
				num14 = 0;
				int num15;
				num15 = 0;
				string str;
				str = null;
				uint num16;
				num16 = 0u;
				int num17;
				num17 = 0;
				int num18;
				num18 = 0;
				uint num19;
				num19 = 0u;
				int num20;
				num20 = 0;
				string a2;
				a2 = null;
				int num21;
				num21 = 0;
				string a3;
				a3 = null;
				int num22;
				num22 = 186;
				bool flag;
				flag = true;
				while (true)
				{
					IL_7bf6:
					if (int_0 > 800000002)
					{
						num12 = 7;
						num22 = 7;
						while (true)
						{
							switch (int_0)
							{
							case 800000062:
								break;
							case 800000061:
								goto IL_01f5;
							case 800000024:
								goto IL_0215;
							case 800000023:
								goto IL_0235;
							default:
								goto IL_0255;
							case 800000013:
								goto IL_0268;
							case 800000025:
								goto IL_028f;
							case 800000026:
								goto IL_02ad;
							case 800000028:
								goto IL_02d1;
							case 800000014:
							case 800000015:
							case 800000016:
							case 800000017:
							case 800000018:
							case 800000019:
							case 800000020:
							case 800000021:
							case 800000022:
							case 800000027:
							case 800000029:
								goto IL_030a;
							case 800000030:
							case 800000034:
								goto IL_0320;
							case 800000031:
							case 800000035:
								goto IL_0333;
							case 800000032:
							case 800000036:
								goto IL_0346;
							case 800000033:
							case 800000037:
								goto IL_0359;
							case 800000038:
							case 800000039:
							case 800000040:
							case 800000041:
							case 800000042:
							case 800000043:
							case 800000044:
							case 800000045:
							case 800000046:
							case 800000047:
							case 800000048:
							case 800000049:
							case 800000050:
							case 800000051:
							case 800000052:
							case 800000053:
							case 800000054:
							case 800000055:
							case 800000056:
							case 800000057:
							case 800000058:
							case 800000059:
							case 800000060:
								goto IL_5125;
							case 800000012:
								goto IL_6513;
							case 800000011:
								goto IL_734a;
							}
							num17 = RNG.Next(0, 110);
							num30 = 1;
							num12 = 523;
							num22 = 523;
							goto IL_037f;
							IL_0359:
							num12 = 235;
							num22 = 235;
							goto IL_4732;
							IL_0346:
							num12 = 793;
							num22 = 793;
							goto IL_513c;
							IL_0333:
							num12 = 831;
							num22 = 831;
							goto IL_5425;
							IL_0320:
							num12 = 457;
							num22 = 457;
							goto IL_48a2;
							IL_030a:
							result = num23;
							num12 = 346;
							num22 = 346;
							goto IL_4884;
							IL_02d1:
							result = int.Parse("200" + RNG.Next(1, 6) + "000");
							num12 = 350;
							num22 = 350;
							goto IL_488e;
							IL_02ad:
							result = 700000 + RNG.Next(15, 25);
							num12 = 406;
							num22 = 406;
							goto IL_4898;
							IL_028f:
							result = 1000000 + RNG.Next(15, 20);
							num12 = 78;
							num22 = 78;
							goto IL_4728;
							IL_0268:
							num15 = 0;
							str = "0000";
							num34 = RNG.Next(0, 125);
							num12 = 901;
							num22 = 901;
							goto IL_43fa;
							IL_0255:
							num12 = 721;
							num22 = 721;
							goto IL_5115;
							IL_0235:
							num10 = RNG.Next(0, 120);
							num32 = 1;
							num12 = 641;
							num22 = 641;
							goto IL_4334;
							IL_0215:
							num20 = RNG.Next(0, 100);
							num3 = 1;
							num12 = 191;
							num22 = 191;
							goto IL_44d1;
							IL_01f5:
							num5 = RNG.Next(0, 120);
							num31 = 1;
							num12 = 223;
							num22 = 223;
							goto IL_4461;
							IL_5a5f:
							num12 = 752;
							num22 = 752;
							goto IL_03af;
							IL_037f:
							if (int_1 != 2)
							{
								num12 = 322;
								num22 = 322;
								goto IL_46e4;
							}
							num12 = 561;
							num22 = 561;
							goto IL_03cf;
							IL_49e7:
							string text14;
							text14 = "6";
							goto IL_043f;
							IL_4a3f:
							num12 = 246;
							num22 = 246;
							goto IL_4a8d;
							IL_03cf:
							num12 = 109;
							num22 = 109;
							goto IL_03d9;
							IL_03d9:
							if (num17 >= 0)
							{
								num12 = 174;
								num22 = 174;
								goto IL_46b2;
							}
							goto IL_0425;
							IL_43b4:
							string text2;
							text8 = text2;
							num12 = 759;
							num22 = 759;
							goto IL_6335;
							IL_0425:
							num12 = 134;
							num22 = 134;
							goto IL_0435;
							IL_0435:
							text14 = "11";
							goto IL_043f;
							IL_043f:
							text = text14;
							num12 = 654;
							num22 = 654;
							goto IL_0453;
							IL_0453:
							switch (int_1)
							{
							case 3:
							case 4:
							case 5:
							case 6:
								num12 = 794;
								break;
							case 2:
							{
								string text15;
								text15 = text;
								a2 = text15;
								num12 = 255;
								break;
							}
							case 1:
								num12 = 371;
								break;
							default:
								num12 = 424;
								break;
							}
							goto IL_04a9;
							IL_04a9:
							switch (num12)
							{
							case 639:
								break;
							case 523:
								goto IL_037f;
							case 752:
								goto IL_03af;
							case 561:
								goto IL_03cf;
							case 109:
								goto IL_03d9;
							case 776:
								goto IL_03fd;
							case 134:
								goto IL_0435;
							case 654:
								goto IL_0453;
							case 107:
								if (text8 != null)
								{
									num12 = 365;
									num22 = 365;
									goto case 365;
								}
								goto case 16;
							case 184:
								num12 = 378;
								num22 = 378;
								goto case 20;
							case 211:
								num12 = 770;
								num22 = 770;
								goto case 53;
							case 253:
								if (!(text9 == "11"))
								{
									num12 = 659;
									num22 = 659;
									goto case 659;
								}
								num3 = RNG.Next(64, 80);
								num12 = 748;
								num22 = 748;
								goto case 748;
							case 255:
								if (!(a2 == "11"))
								{
									num12 = 75;
									num22 = 75;
									goto case 75;
								}
								num30 = RNG.Next(80, 100);
								num12 = 595;
								num22 = 595;
								goto case 595;
							case 75:
								num12 = 758;
								num22 = 758;
								goto case 758;
							case 278:
								if (!(text8 == "8"))
								{
									num12 = 274;
									num22 = 274;
									goto case 274;
								}
								num31 = 2;
								num12 = 324;
								num22 = 324;
								goto case 16;
							case 274:
								num12 = 691;
								num22 = 691;
								goto case 691;
							case 342:
								if (text11 != null)
								{
									num12 = 185;
									num22 = 185;
									goto case 185;
								}
								goto case 20;
							case 185:
								num16 = Class3.smethod_0(text11);
								num12 = 106;
								num22 = 106;
								goto case 106;
							case 106:
								if (num16 <= 822911587)
								{
									num12 = 163;
									num22 = 163;
									goto case 163;
								}
								num12 = 650;
								num22 = 650;
								goto case 650;
							case 163:
								num12 = 720;
								num22 = 720;
								goto case 720;
							case 365:
								num6 = Class3.smethod_0(text8);
								num12 = 143;
								num22 = 143;
								goto case 143;
							case 143:
								if (num6 <= 822911587)
								{
									num12 = 669;
									num22 = 669;
									goto case 669;
								}
								num12 = 873;
								num22 = 873;
								goto case 873;
							case 371:
								if (!(text == "11"))
								{
									num12 = 688;
									num22 = 688;
									goto case 688;
								}
								num30 = RNG.Next(23, 45);
								num12 = 821;
								num22 = 821;
								goto case 821;
							case 424:
								num12 = 638;
								num22 = 638;
								goto case 22;
							case 461:
								num12 = 135;
								num22 = 135;
								goto case 16;
							case 496:
								if (text8 != null)
								{
									num12 = 643;
									num22 = 643;
									goto case 643;
								}
								goto case 16;
							case 580:
								if (!(a == "7"))
								{
									num12 = 876;
									num22 = 876;
									goto case 876;
								}
								num32 = RNG.Next(27, 31);
								num12 = 834;
								num22 = 834;
								goto case 20;
							case 595:
								if (num30 >= 80)
								{
									num12 = 198;
									num22 = 198;
									goto case 198;
								}
								goto IL_426a;
							case 198:
								num12 = 303;
								num22 = 303;
								goto case 303;
							case 303:
								if (num30 >= 83)
								{
									goto IL_426a;
								}
								num12 = 636;
								num22 = 636;
								goto case 636;
							case 347:
								if (num30 >= 83)
								{
									num12 = 291;
									num22 = 291;
									goto case 291;
								}
								goto IL_42c9;
							case 291:
								num12 = 854;
								num22 = 854;
								goto case 854;
							case 636:
								num30 = 80;
								num12 = 735;
								num22 = 735;
								goto case 179;
							case 643:
								num8 = Class3.smethod_0(text8);
								num12 = 23;
								num22 = 23;
								goto case 23;
							case 23:
								if (num8 <= 822911587)
								{
									num12 = 6;
									num22 = 6;
									goto case 6;
								}
								num12 = 368;
								num22 = 368;
								goto case 368;
							case 6:
								num12 = 698;
								num22 = 698;
								goto case 698;
							case 368:
								if (num8 <= 873244444)
								{
									num12 = 443;
									num22 = 443;
									goto case 443;
								}
								num12 = 565;
								num22 = 565;
								goto case 565;
							case 443:
								num12 = 860;
								num22 = 860;
								goto case 860;
							case 565:
								if (num8 != 906799682)
								{
									num12 = 775;
									num22 = 775;
									goto case 775;
								}
								num12 = 879;
								num22 = 879;
								goto case 879;
							case 650:
								if (num16 <= 873244444)
								{
									num12 = 152;
									num22 = 152;
									goto case 152;
								}
								num12 = 797;
								num22 = 797;
								goto case 797;
							case 152:
								num12 = 397;
								num22 = 397;
								goto case 397;
							case 397:
								if (num16 != 839689206)
								{
									num12 = 35;
									num22 = 35;
									goto case 35;
								}
								num12 = 508;
								num22 = 508;
								goto case 508;
							case 35:
								num12 = 472;
								num22 = 472;
								goto case 472;
							case 472:
								if (num16 != 873244444)
								{
									num12 = 376;
									num22 = 376;
									goto case 376;
								}
								num12 = 39;
								num22 = 39;
								goto case 39;
							case 376:
								num12 = 205;
								num22 = 205;
								goto case 20;
							case 39:
								if (text11 == "1")
								{
									num12 = 120;
									num22 = 120;
									goto case 120;
								}
								goto case 20;
							case 120:
								num32 = RNG.Next(8, 15);
								num12 = 98;
								num22 = 98;
								goto case 20;
							case 508:
								if (text11 == "7")
								{
									num12 = 69;
									num22 = 69;
									goto case 69;
								}
								goto case 20;
							case 69:
								num32 = RNG.Next(15, 24);
								num12 = 606;
								num22 = 606;
								goto case 20;
							case 659:
								num12 = 136;
								num22 = 136;
								goto case 136;
							case 136:
								if (!(text9 == "6"))
								{
									num12 = 157;
									num22 = 157;
									goto case 157;
								}
								num3 = RNG.Next(3, 10);
								num12 = 612;
								num22 = 612;
								goto case 53;
							case 157:
								num12 = 549;
								num22 = 549;
								goto case 549;
							case 549:
								if (!(text9 == "4"))
								{
									num12 = 637;
									num22 = 637;
									goto case 637;
								}
								num3 = RNG.Next(15, 30);
								num12 = 875;
								num22 = 875;
								goto case 875;
							case 637:
								num12 = 713;
								num22 = 713;
								goto case 713;
							case 669:
								num12 = 118;
								num22 = 118;
								goto case 118;
							case 118:
								if (num6 != 468396612)
								{
									num12 = 804;
									num22 = 804;
									goto case 804;
								}
								num12 = 579;
								num22 = 579;
								goto case 579;
							case 579:
								if (text8 == "10")
								{
									num12 = 297;
									num22 = 297;
									goto case 297;
								}
								goto case 16;
							case 297:
								num31 = RNG.Next(10, 25);
								num12 = 488;
								num22 = 488;
								goto case 16;
							case 688:
								num12 = 620;
								num22 = 620;
								goto case 620;
							case 620:
								if (!(text == "6"))
								{
									num12 = 293;
									num22 = 293;
									goto case 293;
								}
								num30 = RNG.Next(1, 10);
								num12 = 336;
								num22 = 336;
								goto case 22;
							case 293:
								num12 = 907;
								num22 = 907;
								goto case 907;
							case 691:
								if (!(text8 == "7"))
								{
									num12 = 467;
									num22 = 467;
									goto case 467;
								}
								num31 = RNG.Next(30, 35);
								num12 = 501;
								num22 = 501;
								goto case 16;
							case 467:
								num12 = 825;
								num22 = 825;
								goto case 825;
							case 698:
								if (num8 != 468396612)
								{
									num12 = 395;
									num22 = 395;
									goto case 395;
								}
								num12 = 564;
								num22 = 564;
								goto case 564;
							case 395:
								num12 = 111;
								num22 = 111;
								goto case 111;
							case 111:
								if (num8 != 806133968)
								{
									num12 = 428;
									num22 = 428;
									goto case 428;
								}
								num12 = 741;
								num22 = 741;
								goto case 741;
							case 428:
								num12 = 734;
								num22 = 734;
								goto case 734;
							case 564:
								if (text8 == "10")
								{
									num12 = 113;
									num22 = 113;
									goto case 113;
								}
								goto case 16;
							case 113:
								num31 = RNG.Next(15, 25);
								num12 = 863;
								num22 = 863;
								goto case 16;
							case 708:
								if (!(a3 == "11"))
								{
									num12 = 857;
									num22 = 857;
									goto case 857;
								}
								num3 = RNG.Next(74, 80);
								num12 = 868;
								num22 = 868;
								goto case 868;
							case 713:
								if (!(text9 == "3"))
								{
									num12 = 757;
									num22 = 757;
									goto case 757;
								}
								num3 = RNG.Next(30, 50);
								num12 = 82;
								num22 = 82;
								goto case 82;
							case 82:
								if (num3 % 2 != 0)
								{
									num12 = 490;
									num22 = 490;
									goto case 490;
								}
								goto case 53;
							case 490:
								num3--;
								num12 = 747;
								num22 = 747;
								goto case 53;
							case 720:
								if (num16 != 468396612)
								{
									num12 = 348;
									num22 = 348;
									goto case 348;
								}
								num12 = 869;
								num22 = 869;
								goto case 869;
							case 348:
								num12 = 813;
								num22 = 813;
								goto case 813;
							case 734:
								if (num8 != 822911587)
								{
									num12 = 694;
									num22 = 694;
									goto case 694;
								}
								num12 = 897;
								num22 = 897;
								goto case 897;
							case 694:
								num12 = 828;
								num22 = 828;
								goto case 16;
							case 741:
								if (text8 == "5")
								{
									num12 = 519;
									num22 = 519;
									goto case 519;
								}
								goto case 16;
							case 519:
								num31 = RNG.Next(5, 10);
								num12 = 622;
								num22 = 622;
								goto case 16;
							case 748:
								if (num3 % 2 != 0)
								{
									num12 = 547;
									num22 = 547;
									goto case 547;
								}
								goto case 53;
							case 547:
								num3--;
								num12 = 819;
								num22 = 819;
								goto case 53;
							case 757:
								num12 = 774;
								num22 = 774;
								goto case 774;
							case 758:
								if (a2 == "2")
								{
									num12 = 241;
									num22 = 241;
									goto case 241;
								}
								goto case 22;
							case 241:
								num30 = RNG.Next(11, 15);
								num12 = 635;
								num22 = 635;
								goto case 22;
							case 774:
								if (!(text9 == "2"))
								{
									num12 = 294;
									num22 = 294;
									goto case 294;
								}
								num3 = RNG.Next(8, 11);
								num12 = 53;
								num22 = 53;
								goto case 53;
							case 294:
								num12 = 431;
								num22 = 431;
								goto case 53;
							case 775:
								num12 = 200;
								num22 = 200;
								goto case 200;
							case 200:
								if (num8 != 1024243015)
								{
									num12 = 569;
									num22 = 569;
									goto case 569;
								}
								num12 = 661;
								num22 = 661;
								goto case 661;
							case 569:
								num12 = 63;
								num22 = 63;
								goto case 16;
							case 661:
								if (text8 == "8")
								{
									num12 = 359;
									num22 = 359;
									goto case 359;
								}
								goto case 16;
							case 359:
								num31 = RNG.Next(1, 2);
								num12 = 409;
								num22 = 409;
								goto case 16;
							case 794:
								if (!(text == "11"))
								{
									num12 = 543;
									num22 = 543;
									goto case 543;
								}
								num30 = RNG.Next(76, 100);
								num12 = 512;
								num22 = 512;
								goto case 512;
							case 543:
								num12 = 541;
								num22 = 541;
								goto case 541;
							case 541:
								if (!(text == "6"))
								{
									num12 = 266;
									num22 = 266;
									goto case 266;
								}
								num30 = RNG.Next(3, 10);
								num12 = 886;
								num22 = 886;
								goto case 22;
							case 266:
								num12 = 66;
								num22 = 66;
								goto case 66;
							case 66:
								if (!(text == "4"))
								{
									num12 = 619;
									num22 = 619;
									goto case 619;
								}
								num30 = RNG.Next(35, 50);
								num12 = 140;
								num22 = 140;
								goto case 140;
							case 619:
								num12 = 608;
								num22 = 608;
								goto case 608;
							case 608:
								if (!(text == "3"))
								{
									num12 = 32;
									num22 = 32;
									goto case 32;
								}
								num30 = RNG.Next(50, 80);
								num12 = 900;
								num22 = 900;
								goto case 900;
							case 32:
								num12 = 626;
								num22 = 626;
								goto case 626;
							case 626:
								if (!(text == "2"))
								{
									num12 = 772;
									num22 = 772;
									goto case 772;
								}
								num30 = RNG.Next(10, 14);
								num12 = 899;
								num22 = 899;
								goto case 22;
							case 772:
								num12 = 22;
								num22 = 22;
								goto case 22;
							case 140:
								if (num30 % 2 != 0)
								{
									num12 = 24;
									num22 = 24;
									goto case 24;
								}
								goto case 22;
							case 24:
								num30--;
								num12 = 717;
								num22 = 717;
								goto case 22;
							case 512:
								if (num30 > 80)
								{
									num12 = 686;
									num22 = 686;
									goto case 686;
								}
								goto IL_4257;
							case 686:
								num12 = 482;
								num22 = 482;
								goto case 482;
							case 482:
								if (num30 <= 83)
								{
									num12 = 680;
									num22 = 680;
									goto case 680;
								}
								goto IL_4257;
							case 680:
								num30 = 80;
								num12 = 814;
								num22 = 814;
								goto case 257;
							case 187:
								if (num30 > 83)
								{
									num12 = 95;
									num22 = 95;
									goto case 95;
								}
								goto IL_427d;
							case 95:
								num12 = 207;
								num22 = 207;
								goto case 207;
							case 207:
								if (num30 > 86)
								{
									goto IL_427d;
								}
								num12 = 864;
								num22 = 864;
								goto case 864;
							case 640:
								if (num30 > 86)
								{
									num12 = 408;
									num22 = 408;
									goto case 408;
								}
								goto IL_4290;
							case 408:
								num12 = 91;
								num22 = 91;
								goto case 91;
							case 91:
								if (num30 <= 89)
								{
									num12 = 417;
									num22 = 417;
									goto case 417;
								}
								goto IL_4290;
							case 417:
								num30 = 85;
								num12 = 578;
								num22 = 578;
								goto case 257;
							case 282:
								if (num30 > 89)
								{
									num12 = 890;
									num22 = 890;
									goto case 890;
								}
								goto IL_42a3;
							case 797:
								if (num16 != 906799682)
								{
									num12 = 458;
									num22 = 458;
									goto case 458;
								}
								num12 = 360;
								num22 = 360;
								goto case 360;
							case 458:
								num12 = 97;
								num22 = 97;
								goto case 97;
							case 97:
								if (num16 != 1024243015)
								{
									num12 = 129;
									num22 = 129;
									goto case 129;
								}
								num12 = 275;
								num22 = 275;
								goto case 275;
							case 129:
								num12 = 236;
								num22 = 236;
								goto case 20;
							case 275:
								if (text11 == "8")
								{
									num12 = 229;
									num22 = 229;
									goto case 229;
								}
								goto case 20;
							case 229:
								num32 = 1;
								num12 = 218;
								num22 = 218;
								goto case 20;
							case 360:
								if (text11 == "3")
								{
									num12 = 268;
									num22 = 268;
									goto case 268;
								}
								goto case 20;
							case 268:
								num32 = RNG.Next(45, 70);
								num12 = 411;
								num22 = 411;
								goto case 411;
							case 411:
								if (num32 % 2 != 0)
								{
									num12 = 298;
									num22 = 298;
									goto case 298;
								}
								goto case 20;
							case 298:
								num32--;
								num12 = 20;
								num22 = 20;
								goto case 20;
							case 801:
								if (text11 != null)
								{
									num12 = 366;
									num22 = 366;
									goto case 366;
								}
								goto case 20;
							case 366:
								num19 = Class3.smethod_0(text11);
								num12 = 509;
								num22 = 509;
								goto case 509;
							case 509:
								if (num19 <= 822911587)
								{
									num12 = 84;
									num22 = 84;
									goto case 84;
								}
								num12 = 36;
								num22 = 36;
								goto case 36;
							case 84:
								num12 = 766;
								num22 = 766;
								goto case 766;
							case 766:
								if (num19 != 468396612)
								{
									num12 = 800;
									num22 = 800;
									goto case 800;
								}
								num12 = 753;
								num22 = 753;
								goto case 753;
							case 800:
								num12 = 44;
								num22 = 44;
								goto case 44;
							case 44:
								if (num19 != 806133968)
								{
									num12 = 430;
									num22 = 430;
									goto case 430;
								}
								num12 = 90;
								num22 = 90;
								goto case 90;
							case 430:
								num12 = 240;
								num22 = 240;
								goto case 240;
							case 240:
								if (num19 != 822911587)
								{
									num12 = 833;
									num22 = 833;
									goto case 833;
								}
								num12 = 615;
								num22 = 615;
								goto case 615;
							case 615:
								if (text11 == "4")
								{
									num12 = 88;
									num22 = 88;
									goto case 88;
								}
								goto case 20;
							case 88:
								num32 = RNG.Next(15, 50);
								num12 = 817;
								num22 = 817;
								goto case 817;
							case 90:
								if (text11 == "5")
								{
									num12 = 836;
									num22 = 836;
									goto case 836;
								}
								goto case 20;
							case 753:
								if (text11 == "10")
								{
									num12 = 632;
									num22 = 632;
									goto case 632;
								}
								goto case 20;
							case 632:
								num32 = RNG.Next(10, 25);
								num12 = 795;
								num22 = 795;
								goto case 20;
							case 36:
								if (num19 <= 873244444)
								{
									num12 = 603;
									num22 = 603;
									goto case 603;
								}
								num12 = 373;
								num22 = 373;
								goto case 373;
							case 603:
								num12 = 323;
								num22 = 323;
								goto case 323;
							case 323:
								if (num19 != 839689206)
								{
									num12 = 158;
									num22 = 158;
									goto case 158;
								}
								num12 = 199;
								num22 = 199;
								goto case 199;
							case 158:
								num12 = 34;
								num22 = 34;
								goto case 34;
							case 34:
								if (num19 != 873244444)
								{
									num12 = 577;
									num22 = 577;
									goto case 577;
								}
								num12 = 289;
								num22 = 289;
								goto case 289;
							case 577:
								num12 = 454;
								num22 = 454;
								goto case 20;
							case 289:
								if (text11 == "1")
								{
									num12 = 242;
									num22 = 242;
									goto case 242;
								}
								goto case 20;
							case 242:
								num32 = RNG.Next(13, 20);
								num12 = 856;
								num22 = 856;
								goto case 20;
							case 199:
								if (text11 == "7")
								{
									num12 = 807;
									num22 = 807;
									goto case 807;
								}
								goto case 20;
							case 373:
								if (num19 != 906799682)
								{
									num12 = 232;
									num22 = 232;
									goto case 232;
								}
								num12 = 693;
								num22 = 693;
								goto case 693;
							case 232:
								num12 = 54;
								num22 = 54;
								goto case 54;
							case 54:
								if (num19 != 1024243015)
								{
									num12 = 344;
									num22 = 344;
									goto case 344;
								}
								num12 = 484;
								num22 = 484;
								goto case 484;
							case 344:
								num12 = 678;
								num22 = 678;
								goto case 20;
							case 484:
								if (text11 == "8")
								{
									num12 = 215;
									num22 = 215;
									goto case 215;
								}
								goto case 20;
							case 215:
								num32 = RNG.Next(1, 2);
								num12 = 204;
								num22 = 204;
								goto case 20;
							case 693:
								if (text11 == "3")
								{
									num12 = 386;
									num22 = 386;
									goto case 386;
								}
								goto case 20;
							case 386:
								num32 = RNG.Next(25, 80);
								num12 = 18;
								num22 = 18;
								goto case 18;
							case 18:
								if (num32 % 2 != 0)
								{
									num12 = 905;
									num22 = 905;
									goto case 905;
								}
								goto case 20;
							case 804:
								num12 = 14;
								num22 = 14;
								goto case 14;
							case 14:
								if (num6 != 806133968)
								{
									num12 = 59;
									num22 = 59;
									goto case 59;
								}
								num12 = 585;
								num22 = 585;
								goto case 585;
							case 59:
								num12 = 79;
								num22 = 79;
								goto case 79;
							case 79:
								if (num6 != 822911587)
								{
									num12 = 646;
									num22 = 646;
									goto case 646;
								}
								num12 = 238;
								num22 = 238;
								goto case 238;
							case 646:
								num12 = 254;
								num22 = 254;
								goto case 16;
							case 238:
								if (text8 == "4")
								{
									num12 = 494;
									num22 = 494;
									goto case 494;
								}
								goto case 16;
							case 494:
								num31 = RNG.Next(20, 25);
								num12 = 345;
								num22 = 345;
								goto case 345;
							case 345:
								if (num31 % 2 != 0)
								{
									num12 = 600;
									num22 = 600;
									goto case 600;
								}
								goto case 16;
							case 600:
								num31--;
								num12 = 670;
								num22 = 670;
								goto case 16;
							case 585:
								if (text8 == "5")
								{
									num12 = 418;
									num22 = 418;
									goto case 418;
								}
								goto case 16;
							case 418:
								num31 = RNG.Next(1, 10);
								num12 = 485;
								num22 = 485;
								goto case 16;
							case 807:
								num32 = RNG.Next(24, 31);
								num12 = 175;
								num22 = 175;
								goto case 20;
							case 813:
								if (num16 != 806133968)
								{
									num12 = 442;
									num22 = 442;
									goto case 442;
								}
								num12 = 850;
								num22 = 850;
								goto case 850;
							case 442:
								num12 = 390;
								num22 = 390;
								goto case 390;
							case 390:
								if (num16 != 822911587)
								{
									num12 = 162;
									num22 = 162;
									goto case 162;
								}
								num12 = 514;
								num22 = 514;
								goto case 514;
							case 162:
								num12 = 888;
								num22 = 888;
								goto case 20;
							case 514:
								if (text11 == "4")
								{
									num12 = 823;
									num22 = 823;
									goto case 823;
								}
								goto case 20;
							case 817:
								if (num32 % 2 != 0)
								{
									num12 = 93;
									num22 = 93;
									goto case 93;
								}
								goto case 20;
							case 93:
								num32--;
								num12 = 245;
								num22 = 245;
								goto case 20;
							case 821:
								if (num30 % 2 != 0)
								{
									num12 = 722;
									num22 = 722;
									goto case 722;
								}
								goto case 22;
							case 722:
								num30--;
								num12 = 334;
								num22 = 334;
								goto case 22;
							case 823:
								num32 = RNG.Next(15, 25);
								num12 = 193;
								num22 = 193;
								goto case 193;
							case 193:
								if (num32 % 2 != 0)
								{
									num12 = 867;
									num22 = 867;
									goto case 867;
								}
								goto case 20;
							case 825:
								if (!(text8 == "1"))
								{
									num12 = 319;
									num22 = 319;
									goto case 319;
								}
								num31 = RNG.Next(20, 25);
								num12 = 583;
								num22 = 583;
								goto case 16;
							case 319:
								num12 = 859;
								num22 = 859;
								goto case 16;
							case 833:
								num12 = 672;
								num22 = 672;
								goto case 20;
							case 836:
								num32 = RNG.Next(5, 10);
								num12 = 286;
								num22 = 286;
								goto case 20;
							case 850:
								if (text11 == "5")
								{
									num12 = 332;
									num22 = 332;
									goto case 332;
								}
								goto case 20;
							case 332:
								num32 = RNG.Next(1, 10);
								num12 = 277;
								num22 = 277;
								goto case 20;
							case 854:
								if (num30 < 86)
								{
									num12 = 589;
									num22 = 589;
									goto case 589;
								}
								goto IL_42c9;
							case 589:
								num30 = 80;
								num12 = 422;
								num22 = 422;
								goto case 179;
							case 857:
								num12 = 321;
								num22 = 321;
								goto case 321;
							case 321:
								if (a3 == "2")
								{
									num12 = 89;
									num22 = 89;
									goto case 89;
								}
								goto case 53;
							case 89:
								num3 = RNG.Next(8, 11);
								num12 = 203;
								num22 = 203;
								goto case 53;
							case 860:
								if (num8 != 839689206)
								{
									num12 = 5;
									num22 = 5;
									goto case 5;
								}
								num12 = 243;
								num22 = 243;
								goto case 243;
							case 5:
								num12 = 271;
								num22 = 271;
								goto case 271;
							case 271:
								if (num8 != 873244444)
								{
									num12 = 729;
									num22 = 729;
									goto case 729;
								}
								num12 = 739;
								num22 = 739;
								goto case 739;
							case 729:
								num12 = 780;
								num22 = 780;
								goto case 16;
							case 739:
								if (text8 == "1")
								{
									num12 = 10;
									num22 = 10;
									goto case 10;
								}
								goto case 16;
							case 10:
								num31 = RNG.Next(15, 24);
								num12 = 450;
								num22 = 450;
								goto case 16;
							case 243:
								if (text8 == "7")
								{
									num12 = 400;
									num22 = 400;
									goto case 400;
								}
								goto case 16;
							case 400:
								num31 = RNG.Next(15, 34);
								num12 = 500;
								num22 = 500;
								goto case 16;
							case 864:
								num30 = 80;
								num12 = 272;
								num22 = 272;
								goto case 257;
							case 867:
								num32--;
								num12 = 446;
								num22 = 446;
								goto case 20;
							case 868:
								if (num3 % 2 != 0)
								{
									num12 = 552;
									num22 = 552;
									goto case 552;
								}
								goto case 53;
							case 552:
								num3--;
								num12 = 330;
								num22 = 330;
								goto case 53;
							case 869:
								if (text11 == "10")
								{
									num12 = 486;
									num22 = 486;
									goto case 486;
								}
								goto case 20;
							case 486:
								num32 = RNG.Next(10, 25);
								num12 = 681;
								num22 = 681;
								goto case 20;
							case 873:
								if (num6 <= 873244444)
								{
									num12 = 13;
									num22 = 13;
									goto case 13;
								}
								num12 = 114;
								num22 = 114;
								goto case 114;
							case 13:
								num12 = 475;
								num22 = 475;
								goto case 475;
							case 475:
								if (num6 != 839689206)
								{
									num12 = 528;
									num22 = 528;
									goto case 528;
								}
								num12 = 15;
								num22 = 15;
								goto case 15;
							case 528:
								num12 = 327;
								num22 = 327;
								goto case 327;
							case 327:
								if (num6 != 873244444)
								{
									num12 = 674;
									num22 = 674;
									goto case 674;
								}
								num12 = 536;
								num22 = 536;
								goto case 536;
							case 674:
								num12 = 16;
								num22 = 16;
								goto case 16;
							case 536:
								if (text8 == "1")
								{
									num12 = 510;
									num22 = 510;
									goto case 510;
								}
								goto case 16;
							case 510:
								num31 = RNG.Next(10, 20);
								num12 = 398;
								num22 = 398;
								goto case 16;
							case 15:
								if (text8 == "7")
								{
									num12 = 80;
									num22 = 80;
									goto case 80;
								}
								goto case 16;
							case 80:
								num31 = RNG.Next(15, 25);
								num12 = 883;
								num22 = 883;
								goto case 16;
							case 114:
								if (num6 != 906799682)
								{
									num12 = 165;
									num22 = 165;
									goto case 165;
								}
								num12 = 202;
								num22 = 202;
								goto case 202;
							case 165:
								num12 = 57;
								num22 = 57;
								goto case 57;
							case 57:
								if (num6 != 1024243015)
								{
									num12 = 304;
									num22 = 304;
									goto case 304;
								}
								num12 = 749;
								num22 = 749;
								goto case 749;
							case 304:
								num12 = 234;
								num22 = 234;
								goto case 16;
							case 749:
								if (text8 == "8")
								{
									num12 = 190;
									num22 = 190;
									goto case 190;
								}
								goto case 16;
							case 190:
								num31 = 1;
								num12 = 68;
								num22 = 68;
								goto case 16;
							case 202:
								if (text8 == "3")
								{
									num12 = 866;
									num22 = 866;
									goto case 866;
								}
								goto case 16;
							case 866:
								num31 = RNG.Next(50, 70);
								num12 = 295;
								num22 = 295;
								goto case 295;
							case 295:
								if (num31 % 2 != 0)
								{
									num12 = 777;
									num22 = 777;
									goto case 777;
								}
								goto case 16;
							case 777:
								num31--;
								num12 = 155;
								num22 = 155;
								goto case 16;
							case 875:
								if (num3 % 2 != 0)
								{
									num12 = 571;
									num22 = 571;
									goto case 571;
								}
								goto case 53;
							case 571:
								num3--;
								num12 = 262;
								num22 = 262;
								goto case 53;
							case 876:
								num12 = 802;
								num22 = 802;
								goto case 802;
							case 802:
								if (a == "1")
								{
									num12 = 715;
									num22 = 715;
									goto case 715;
								}
								goto case 20;
							case 715:
								num32 = RNG.Next(21, 24);
								num12 = 46;
								num22 = 46;
								goto case 20;
							case 879:
								if (text8 == "3")
								{
									num12 = 237;
									num22 = 237;
									goto case 237;
								}
								goto case 16;
							case 237:
								num31 = RNG.Next(50, 80);
								num12 = 906;
								num22 = 906;
								goto case 906;
							case 882:
								if (!(text9 == "11"))
								{
									num12 = 451;
									num22 = 451;
									goto case 451;
								}
								num3 = RNG.Next(45, 70);
								num12 = 133;
								num22 = 133;
								goto case 133;
							case 451:
								num12 = 487;
								num22 = 487;
								goto case 487;
							case 487:
								if (!(text9 == "6"))
								{
									num12 = 104;
									num22 = 104;
									goto case 104;
								}
								num3 = RNG.Next(1, 10);
								num12 = 209;
								num22 = 209;
								goto case 53;
							case 104:
								num12 = 517;
								num22 = 517;
								goto case 517;
							case 517:
								if (!(text9 == "4"))
								{
									num12 = 248;
									num22 = 248;
									goto case 248;
								}
								num3 = RNG.Next(20, 36);
								num12 = 377;
								num22 = 377;
								goto case 377;
							case 248:
								num12 = 893;
								num22 = 893;
								goto case 893;
							case 377:
								if (num3 % 2 != 0)
								{
									num12 = 410;
									num22 = 410;
									goto case 410;
								}
								goto case 53;
							case 410:
								num3--;
								num12 = 872;
								num22 = 872;
								goto case 53;
							case 133:
								if (num3 % 2 != 0)
								{
									num12 = 64;
									num22 = 64;
									goto case 64;
								}
								goto case 53;
							case 64:
								num3--;
								num12 = 453;
								num22 = 453;
								goto case 53;
							case 890:
								num12 = 370;
								num22 = 370;
								goto case 370;
							case 370:
								if (num30 <= 92)
								{
									num12 = 634;
									num22 = 634;
									goto case 634;
								}
								goto IL_42a3;
							case 634:
								num30 = 90;
								num12 = 257;
								num22 = 257;
								goto case 257;
							case 803:
								if (num30 > 92)
								{
									num12 = 778;
									num22 = 778;
									goto case 778;
								}
								goto IL_42b6;
							case 778:
								num12 = 305;
								num22 = 305;
								goto case 305;
							case 305:
								if (num30 <= 95)
								{
									num12 = 3;
									num22 = 3;
									goto case 3;
								}
								goto IL_42b6;
							case 3:
								num30 = 90;
								num12 = 847;
								num22 = 847;
								goto case 257;
							case 224:
								if (num30 > 95)
								{
									num12 = 261;
									num22 = 261;
									goto case 261;
								}
								goto IL_42dc;
							case 261:
								num12 = 414;
								num22 = 414;
								goto case 414;
							case 414:
								if (num30 <= 98)
								{
									num12 = 153;
									num22 = 153;
									goto case 153;
								}
								goto IL_42dc;
							case 153:
								num30 = 95;
								num12 = 331;
								num22 = 331;
								goto case 257;
							case 116:
								if (num30 > 98)
								{
									num12 = 167;
									num22 = 167;
									goto case 167;
								}
								goto case 257;
							case 167:
								num12 = 591;
								num22 = 591;
								goto case 591;
							case 591:
								if (num30 <= 100)
								{
									num12 = 469;
									num22 = 469;
									goto case 469;
								}
								goto case 257;
							case 469:
								num30 = 95;
								num12 = 354;
								num22 = 354;
								goto case 257;
							case 257:
							case 272:
							case 331:
							case 354:
							case 578:
							case 814:
							case 847:
								num12 = 212;
								num22 = 212;
								goto case 212;
							case 212:
								if (num30 != 85)
								{
									num12 = 329;
									num22 = 329;
									goto case 329;
								}
								goto case 22;
							case 329:
								num12 = 700;
								num22 = 700;
								goto case 700;
							case 700:
								if (num30 != 95)
								{
									num12 = 110;
									num22 = 110;
									goto case 110;
								}
								goto case 22;
							case 110:
								num12 = 138;
								num22 = 138;
								goto case 138;
							case 138:
								if (num30 % 2 != 0)
								{
									num12 = 572;
									num22 = 572;
									goto case 572;
								}
								goto case 22;
							case 572:
								num30--;
								num12 = 333;
								num22 = 333;
								goto case 22;
							case 893:
								if (!(text9 == "3"))
								{
									num12 = 11;
									num22 = 11;
									goto case 11;
								}
								num3 = RNG.Next(20, 36);
								num12 = 535;
								num22 = 535;
								goto case 535;
							case 11:
								num12 = 288;
								num22 = 288;
								goto case 288;
							case 288:
								if (!(text9 == "2"))
								{
									num12 = 189;
									num22 = 189;
									goto case 189;
								}
								num3 = RNG.Next(5, 9);
								num12 = 206;
								num22 = 206;
								goto case 53;
							case 189:
								num12 = 724;
								num22 = 724;
								goto case 53;
							case 535:
								if (num3 % 2 != 0)
								{
									num12 = 877;
									num22 = 877;
									goto case 877;
								}
								goto case 53;
							case 877:
								num3--;
								num12 = 320;
								num22 = 320;
								goto case 53;
							case 53:
							case 203:
							case 206:
							case 209:
							case 262:
							case 320:
							case 330:
							case 431:
							case 453:
							case 612:
							case 724:
							case 747:
							case 770:
							case 819:
							case 872:
								result = int.Parse(text9) * 100000 + num3;
								num12 = 423;
								num22 = 423;
								goto case 423;
							case 423:
								return result;
							case 897:
								if (text8 == "4")
								{
									num12 = 506;
									num22 = 506;
									goto case 506;
								}
								goto case 16;
							case 506:
								num31 = RNG.Next(25, 50);
								num12 = 355;
								num22 = 355;
								goto case 355;
							case 355:
								if (num31 % 2 != 0)
								{
									num12 = 830;
									num22 = 830;
									goto case 830;
								}
								goto case 16;
							case 830:
								num31--;
								num12 = 28;
								num22 = 28;
								goto case 16;
							case 900:
								if (num30 % 2 != 0)
								{
									num12 = 71;
									num22 = 71;
									goto case 71;
								}
								goto case 22;
							case 71:
								num30--;
								num12 = 48;
								num22 = 48;
								goto case 22;
							case 903:
								if (num30 >= 86)
								{
									num12 = 470;
									num22 = 470;
									goto case 470;
								}
								goto IL_42e9;
							case 470:
								num12 = 689;
								num22 = 689;
								goto case 689;
							case 689:
								if (num30 < 89)
								{
									num12 = 405;
									num22 = 405;
									goto case 405;
								}
								goto IL_42e9;
							case 405:
								num30 = 85;
								num12 = 179;
								num22 = 179;
								goto case 179;
							case 540:
								if (num30 >= 89)
								{
									num12 = 716;
									num22 = 716;
									goto case 716;
								}
								goto IL_42fc;
							case 716:
								num12 = 160;
								num22 = 160;
								goto case 160;
							case 160:
								if (num30 < 92)
								{
									num12 = 809;
									num22 = 809;
									goto case 809;
								}
								goto IL_42fc;
							case 809:
								num30 = 85;
								num12 = 763;
								num22 = 763;
								goto case 179;
							case 574:
								if (num30 >= 92)
								{
									num12 = 683;
									num22 = 683;
									goto case 683;
								}
								goto IL_430f;
							case 683:
								num12 = 401;
								num22 = 401;
								goto case 401;
							case 401:
								if (num30 < 95)
								{
									num12 = 566;
									num22 = 566;
									goto case 566;
								}
								goto IL_430f;
							case 566:
								num30 = 90;
								num12 = 865;
								num22 = 865;
								goto case 179;
							case 49:
								if (num30 >= 95)
								{
									num12 = 520;
									num22 = 520;
									goto case 520;
								}
								goto IL_431c;
							case 520:
								num12 = 384;
								num22 = 384;
								goto case 384;
							case 384:
								if (num30 < 98)
								{
									num12 = 367;
									num22 = 367;
									goto case 367;
								}
								goto IL_431c;
							case 367:
								num30 = 95;
								num12 = 827;
								num22 = 827;
								goto case 179;
							case 554:
								if (num30 >= 98)
								{
									num12 = 115;
									num22 = 115;
									goto case 115;
								}
								goto case 179;
							case 115:
								num12 = 682;
								num22 = 682;
								goto case 682;
							case 682:
								if (num30 <= 100)
								{
									num12 = 730;
									num22 = 730;
									goto case 730;
								}
								goto case 179;
							case 730:
								num30 = 100;
								num12 = 328;
								num22 = 328;
								goto case 179;
							case 179:
							case 328:
							case 422:
							case 735:
							case 763:
							case 827:
							case 865:
								num12 = 560;
								num22 = 560;
								goto case 560;
							case 560:
								if (num30 != 85)
								{
									num12 = 839;
									num22 = 839;
									goto case 839;
								}
								goto case 22;
							case 839:
								num12 = 130;
								num22 = 130;
								goto case 130;
							case 130:
								if (num30 != 95)
								{
									num12 = 300;
									num22 = 300;
									goto case 300;
								}
								goto case 22;
							case 300:
								num12 = 711;
								num22 = 711;
								goto case 711;
							case 711:
								if (num30 % 2 != 0)
								{
									num12 = 452;
									num22 = 452;
									goto case 452;
								}
								goto case 22;
							case 452:
								num30--;
								num12 = 862;
								num22 = 862;
								goto case 22;
							case 905:
								num32--;
								num12 = 760;
								num22 = 760;
								goto case 20;
							case 20:
							case 46:
							case 98:
							case 175:
							case 204:
							case 205:
							case 218:
							case 236:
							case 245:
							case 277:
							case 286:
							case 378:
							case 446:
							case 454:
							case 606:
							case 672:
							case 678:
							case 681:
							case 760:
							case 795:
							case 834:
							case 856:
							case 888:
								result = int.Parse(text11) * 100000 + num32;
								num12 = 123;
								num22 = 123;
								goto case 123;
							case 123:
								return result;
							case 906:
								if (num31 % 2 != 0)
								{
									num12 = 667;
									num22 = 667;
									goto case 667;
								}
								goto case 16;
							case 667:
								num31--;
								num12 = 260;
								num22 = 260;
								goto case 16;
							case 16:
							case 28:
							case 63:
							case 68:
							case 135:
							case 155:
							case 234:
							case 254:
							case 260:
							case 324:
							case 398:
							case 409:
							case 450:
							case 485:
							case 488:
							case 500:
							case 501:
							case 583:
							case 622:
							case 670:
							case 780:
							case 828:
							case 859:
							case 863:
							case 883:
								result = int.Parse(text8) * 100000 + num31;
								num12 = 372;
								num22 = 372;
								goto case 372;
							case 372:
								return result;
							case 907:
								if (!(text == "4"))
								{
									num12 = 388;
									num22 = 388;
									goto case 388;
								}
								num30 = RNG.Next(17, 36);
								num12 = 786;
								num22 = 786;
								goto case 786;
							case 388:
								num12 = 568;
								num22 = 568;
								goto case 568;
							case 568:
								if (!(text == "3"))
								{
									num12 = 145;
									num22 = 145;
									goto case 145;
								}
								num30 = RNG.Next(30, 60);
								num12 = 156;
								num22 = 156;
								goto case 156;
							case 145:
								num12 = 2;
								num22 = 2;
								goto case 2;
							case 2:
								if (!(text == "2"))
								{
									num12 = 1;
									num22 = 1;
									goto case 1;
								}
								num30 = RNG.Next(5, 9);
								num12 = 171;
								num22 = 171;
								goto case 22;
							case 1:
								num12 = 92;
								num22 = 92;
								goto case 22;
							case 156:
								if (num30 % 2 != 0)
								{
									num12 = 383;
									num22 = 383;
									goto case 383;
								}
								goto case 22;
							case 383:
								num30--;
								num12 = 380;
								num22 = 380;
								goto case 22;
							case 786:
								if (num30 % 2 != 0)
								{
									num12 = 858;
									num22 = 858;
									goto case 858;
								}
								goto case 22;
							case 858:
								num30--;
								num12 = 141;
								num22 = 141;
								goto case 22;
							case 22:
							case 48:
							case 92:
							case 141:
							case 171:
							case 333:
							case 334:
							case 336:
							case 380:
							case 635:
							case 638:
							case 717:
							case 862:
							case 886:
							case 899:
								result = int.Parse(text) * 100000 + num30;
								num12 = 159;
								num22 = 159;
								goto case 159;
							case 159:
								return result;
							case 641:
								goto IL_4334;
							case 449:
								goto IL_435b;
							case 387:
								goto IL_4380;
							case 425:
								goto IL_4390;
							case 599:
								goto IL_43cb;
							case 558:
								goto IL_43db;
							case 901:
								goto IL_43fa;
							case 497:
								goto IL_4421;
							case 483:
								goto IL_4431;
							case 884:
								goto IL_444e;
							case 223:
								goto IL_4461;
							case 507:
								goto IL_448e;
							case 217:
								goto IL_44a1;
							case 557:
								goto IL_44b4;
							case 902:
								goto IL_44c4;
							case 191:
								goto IL_44d1;
							case 498:
								goto IL_44fe;
							case 213:
								goto IL_4530;
							case 594:
								goto IL_4562;
							case 611:
								goto IL_4583;
							case 575:
								goto IL_4590;
							case 495:
								goto IL_45a0;
							case 343:
								goto IL_45cf;
							case 887:
								goto IL_45d8;
							case 415:
								goto IL_45e8;
							case 419:
								goto IL_45f5;
							case 99:
								goto IL_45ff;
							case 502:
								goto IL_4621;
							case 311:
								goto IL_4643;
							case 436:
								goto IL_4653;
							case 480:
								goto IL_4685;
							case 259:
								goto IL_4692;
							case 546:
								goto IL_46a5;
							case 174:
								goto IL_46b2;
							case 504:
								goto IL_46c2;
							case 322:
								goto IL_46e4;
							case 544:
								goto IL_470b;
							case 701:
								goto IL_471b;
							case 78:
								goto IL_4728;
							case 235:
								goto IL_4732;
							case 668:
								goto IL_4786;
							case 870:
								goto IL_4796;
							case 433:
								goto IL_47df;
							case 314:
								goto IL_4800;
							case 848:
								goto IL_480a;
							case 492:
								goto IL_4863;
							case 816:
								goto IL_486d;
							case 351:
								goto IL_487a;
							case 346:
								goto IL_4884;
							case 350:
								goto IL_488e;
							case 406:
								goto IL_4898;
							case 457:
								goto IL_48a2;
							case 41:
								goto IL_48dc;
							case 733:
								goto IL_4901;
							case 630:
								goto IL_4911;
							case 655:
								goto IL_4946;
							case 148:
								goto IL_4959;
							case 896:
								goto IL_4972;
							case 732:
								goto IL_498c;
							case 30:
								goto IL_499f;
							case 194:
								goto IL_49af;
							case 12:
								goto IL_49dd;
							case 50:
								goto IL_49e7;
							case 891:
								goto IL_49f4;
							case 707:
								goto IL_4a0b;
							case 220:
								goto IL_4a1b;
							case 725:
								goto IL_4a4f;
							case 908:
								goto IL_4a5f;
							case 246:
								goto IL_4a8d;
							case 60:
								goto IL_4a9a;
							case 798:
								goto IL_4ac1;
							case 756:
								goto IL_4ad8;
							case 874:
								goto IL_4ae8;
							case 538:
								goto IL_4b0c;
							case 633:
								goto IL_4b1f;
							case 128:
								goto IL_4b2f;
							case 429:
								goto IL_4b5d;
							case 337:
								goto IL_4b6d;
							case 562:
								goto IL_4ba2;
							case 151:
								goto IL_4bb9;
							case 326:
								goto IL_4bc9;
							case 244:
								goto IL_4bed;
							case 791:
								goto IL_4c1f;
							case 369:
								goto IL_4c2f;
							case 476:
								goto IL_4c4d;
							case 895:
								goto IL_4c60;
							case 493:
								goto IL_4c70;
							case 164:
								goto IL_4c94;
							case 844:
								goto IL_4cb2;
							case 339:
								goto IL_4cbc;
							case 249:
								goto IL_4cdb;
							case 465:
								goto IL_4ce5;
							case 652:
								goto IL_4d46;
							case 829:
								goto IL_4d72;
							case 871:
								goto IL_4d7f;
							case 119:
								goto IL_4d89;
							case 601:
								goto IL_4dc0;
							case 849:
								goto IL_4dd0;
							case 529:
								goto IL_4dfa;
							case 898:
								goto IL_4e11;
							case 762:
								goto IL_4e21;
							case 533:
								goto IL_4e4e;
							case 468:
								goto IL_4e5b;
							case 771:
								goto IL_4e6b;
							case 101:
								goto IL_4ea2;
							case 811:
								goto IL_4eb2;
							case 182:
								goto IL_4eef;
							case 587:
								goto IL_4f06;
							case 527:
								goto IL_4f16;
							case 731:
								goto IL_4f43;
							case 222:
								goto IL_4f70;
							case 352:
								goto IL_4f80;
							case 214:
								goto IL_4fb7;
							case 154:
								goto IL_4fe7;
							case 703:
								goto IL_4ff4;
							case 389:
								goto IL_500b;
							case 219:
								goto IL_501b;
							case 276:
								goto IL_5048;
							case 273:
								goto IL_5052;
							case 374:
								goto IL_5062;
							case 37:
								goto IL_5089;
							case 799:
								goto IL_50b9;
							case 815:
								goto IL_50c9;
							case 421:
								goto IL_50ed;
							case 892:
								goto IL_510b;
							case 721:
								goto IL_5115;
							case 789:
								goto IL_5125;
							case 42:
								goto IL_5132;
							case 793:
								goto IL_513c;
							case 438:
								goto IL_5185;
							case 391:
								goto IL_51af;
							case 820:
								goto IL_51bf;
							case 464:
								goto IL_51f9;
							case 131:
								goto IL_5203;
							case 264:
								goto IL_5224;
							case 76:
								goto IL_522e;
							case 613:
								goto IL_523b;
							case 477:
								goto IL_5245;
							case 356:
								goto IL_527f;
							case 714:
								goto IL_5289;
							case 290:
								goto IL_5299;
							case 335:
								goto IL_52c6;
							case 555:
								goto IL_52d6;
							case 604:
								goto IL_52e6;
							case 168:
								goto IL_5318;
							case 764:
								goto IL_5352;
							case 0:
								goto IL_538c;
							case 412:
								goto IL_5399;
							case 765:
								goto IL_53a9;
							case 687:
								goto IL_53d9;
							case 642:
								goto IL_53ec;
							case 227:
								goto IL_541b;
							case 831:
								goto IL_5425;
							case 551:
								goto IL_5474;
							case 444:
								goto IL_5484;
							case 65:
								goto IL_54c1;
							case 307:
								goto IL_54fe;
							case 146:
								goto IL_5518;
							case 710:
								goto IL_5544;
							case 663:
								goto IL_5557;
							case 81:
								goto IL_5561;
							case 666:
								goto IL_5598;
							case 441:
								goto IL_55a5;
							case 695:
								goto IL_55b5;
							case 524:
								goto IL_55cc;
							case 584:
								goto IL_55dc;
							case 699:
								goto IL_5609;
							case 649:
								goto IL_5636;
							case 563:
								goto IL_5646;
							case 285:
								goto IL_567d;
							case 473:
								goto IL_568a;
							case 284:
								goto IL_569a;
							case 491:
								goto IL_56b1;
							case 52:
								goto IL_56bb;
							case 228:
								goto IL_56e2;
							case 74:
								goto IL_571f;
							case 58:
								goto IL_5729;
							case 750:
								goto IL_5760;
							case 364:
								goto IL_5773;
							case 653:
								goto IL_5786;
							case 706:
								goto IL_579d;
							case 313:
								goto IL_57ad;
							case 787:
								goto IL_57d7;
							case 270:
								goto IL_57e4;
							case 740:
								goto IL_57f4;
							case 581:
								goto IL_5815;
							case 94:
								goto IL_5828;
							case 516:
								goto IL_5838;
							case 308:
								goto IL_585c;
							case 712:
								goto IL_5884;
							case 548:
								goto IL_588e;
							case 852:
								goto IL_5898;
							case 810:
								goto IL_58a2;
							case 67:
								goto IL_58af;
							case 210:
								goto IL_58db;
							case 727:
								goto IL_5908;
							case 181:
								goto IL_5918;
							case 45:
								goto IL_5949;
							case 851:
								goto IL_5953;
							case 73:
								goto IL_5963;
							case 231:
								goto IL_597a;
							case 621:
								goto IL_598a;
							case 479:
								goto IL_59b7;
							case 456:
								goto IL_59f4;
							case 567:
								goto IL_5a04;
							case 173:
								goto IL_5a35;
							case 602:
								goto IL_5a5f;
							case 673:
								goto IL_5a72;
							case 77:
								goto IL_5a89;
							case 723:
								goto IL_5a99;
							case 505:
								goto IL_5ac6;
							case 269:
								goto IL_5ad3;
							case 150:
								goto IL_5ae3;
							case 618:
								goto IL_5b1a;
							case 192:
								goto IL_5b2a;
							case 455:
								goto IL_5b5a;
							case 704:
								goto IL_5b71;
							case 144:
								goto IL_5b81;
							case 660:
								goto IL_5bab;
							case 306:
								goto IL_5bb8;
							case 301:
								goto IL_5bc8;
							case 296:
								goto IL_5bf2;
							case 840:
								goto IL_5c05;
							case 56:
								goto IL_5c0f;
							case 124:
								goto IL_5c2d;
							case 531:
								goto IL_5c4b;
							case 679:
								goto IL_5c55;
							case 744:
								goto IL_5c65;
							case 149:
								goto IL_5c8e;
							case 195:
								goto IL_5c9e;
							case 19:
								goto IL_5ca8;
							case 537:
								goto IL_5cc9;
							case 125:
								goto IL_5cf6;
							case 47:
								goto IL_5d00;
							case 31:
								goto IL_5d17;
							case 648:
								goto IL_5d24;
							case 697:
								goto IL_5d50;
							case 709:
								goto IL_5d7d;
							case 233:
								goto IL_5d8d;
							case 416:
								goto IL_5ddb;
							case 627:
								goto IL_5de5;
							case 137:
								goto IL_5df2;
							case 767:
								goto IL_5e02;
							case 85:
								goto IL_5e29;
							case 445:
								goto IL_5e33;
							case 878:
								goto IL_5e43;
							case 769:
								goto IL_5e90;
							case 426:
								goto IL_5ea0;
							case 664:
								goto IL_5ee1;
							case 609:
								goto IL_5ef1;
							case 824:
								goto IL_5f28;
							case 250:
								goto IL_5ff1;
							case 361:
								goto IL_5ffe;
							case 103:
								goto IL_600b;
							case 100:
								goto IL_6015;
							case 281:
								goto IL_6042;
							case 180:
								goto IL_6052;
							case 525:
								goto IL_6062;
							case 252:
							case 440:
							case 515:
							case 556:
							case 796:
							case 835:
								goto IL_609c;
							case 404:
								goto IL_60ac;
							case 593:
								goto IL_60e0;
							case 287:
								goto IL_60f0;
							case 471:
								goto IL_611d;
							case 312:
								goto IL_612a;
							case 317:
								goto IL_613a;
							case 658:
								goto IL_6165;
							case 692:
								goto IL_6175;
							case 27:
								goto IL_6195;
							case 51:
								goto IL_61a2;
							case 503:
								goto IL_61b2;
							case 407:
								goto IL_61dc;
							case 392:
								goto IL_61e9;
							case 25:
								goto IL_61f3;
							case 126:
								goto IL_621a;
							case 379:
								goto IL_6237;
							case 592:
								goto IL_6247;
							case 596:
								goto IL_6264;
							case 226:
								goto IL_6271;
							case 283:
								goto IL_627b;
							case 478:
								goto IL_6288;
							case 258:
								goto IL_6295;
							case 265:
								goto IL_62a5;
							case 625:
								goto IL_62f5;
							case 690:
								goto IL_6305;
							case 759:
								goto IL_6335;
							case 7:
								continue;
							case 96:
								goto IL_63b2;
							case 605:
								goto IL_63cd;
							case 40:
								goto IL_63fb;
							case 623:
								goto IL_640e;
							case 597:
								goto IL_641e;
							case 316:
								goto IL_644d;
							case 161:
								goto IL_647a;
							case 702:
								goto IL_648a;
							case 357:
								goto IL_64b6;
							case 178:
								goto IL_64f6;
							case 353:
								goto IL_6509;
							case 894:
								goto IL_6530;
							case 70:
								goto IL_655c;
							case 743:
								goto IL_6577;
							case 676:
								goto IL_6587;
							case 677:
								goto IL_65be;
							case 302:
								goto IL_65e9;
							case 559:
								goto IL_6606;
							case 434:
								goto IL_6613;
							case 628:
								goto IL_6623;
							case 790:
								goto IL_6650;
							case 842:
								goto IL_666d;
							case 782:
								goto IL_667d;
							case 785:
								goto IL_66b4;
							case 256:
								goto IL_66ca;
							case 239:
								goto IL_66fd;
							case 481:
								goto IL_670a;
							case 526:
								goto IL_671a;
							case 216:
								goto IL_6747;
							case 534:
								goto IL_6777;
							case 792:
								goto IL_6787;
							case 570:
								goto IL_67be;
							case 788:
								goto IL_67db;
							case 292:
								goto IL_67f9;
							case 142:
								goto IL_6806;
							case 590:
								goto IL_6816;
							case 586:
								goto IL_683b;
							case 8:
								goto IL_686e;
							case 460:
								goto IL_687e;
							case 172:
								goto IL_68a5;
							case 375:
								goto IL_68d8;
							case 656:
								goto IL_68e8;
							case 808:
								goto IL_6902;
							case 61:
								goto IL_691a;
							case 539:
								goto IL_694c;
							case 9:
								goto IL_696a;
							case 751:
								goto IL_697a;
							case 861:
								goto IL_69a7;
							case 362:
								goto IL_69e7;
							case 573:
								goto IL_69f7;
							case 394:
								goto IL_6a42;
							case 177:
								goto IL_6a75;
							case 399:
								goto IL_6a85;
							case 117:
								goto IL_6acf;
							case 598:
								goto IL_6b0c;
							case 393:
								goto IL_6b1c;
							case 315:
								goto IL_6b61;
							case 183:
								goto IL_6b74;
							case 768:
								goto IL_6b84;
							case 358:
								goto IL_6bcf;
							case 779:
								goto IL_6bdc;
							case 196:
								goto IL_6bec;
							case 251:
								goto IL_6c36;
							case 518:
								goto IL_6c54;
							case 127:
								goto IL_6c67;
							case 755:
								goto IL_6c9a;
							case 385:
								goto IL_6cad;
							case 513:
								goto IL_6cd8;
							case 855:
								goto IL_6d0b;
							case 542:
								goto IL_6d28;
							case 17:
								goto IL_6d62;
							case 742:
								goto IL_6d8d;
							case 511:
								goto IL_6daa;
							case 402:
								goto IL_6dc7;
							case 263:
								goto IL_6dde;
							case 208:
								goto IL_6deb;
							case 746:
								goto IL_6e16;
							case 665:
								goto IL_6e49;
							case 904:
								goto IL_6e66;
							case 349:
								goto IL_6e83;
							case 267:
								goto IL_6ec7;
							case 169:
								goto IL_6ef1;
							case 647:
								goto IL_6f01;
							case 87:
								goto IL_6f4b;
							case 671:
								goto IL_6f69;
							case 718:
								goto IL_6f79;
							case 805:
								goto IL_6fc4;
							case 499:
								goto IL_7001;
							case 112:
								goto IL_700b;
							case 166:
								goto IL_7056;
							case 521:
								goto IL_7069;
							case 427:
								goto IL_7079;
							case 72:
								goto IL_70bc;
							case 122:
								goto IL_70fc;
							case 466:
								goto IL_710f;
							case 381:
								goto IL_7122;
							case 435:
								goto IL_715f;
							case 614:
								goto IL_718a;
							case 576:
								goto IL_719d;
							case 121:
								goto IL_71ba;
							case 889:
								goto IL_71f7;
							case 197:
								goto IL_7222;
							case 880:
								goto IL_7255;
							case 846:
								goto IL_7272;
							case 86:
								goto IL_7289;
							case 43:
								goto IL_72c9;
							case 881:
								goto IL_72f1;
							case 783:
								goto IL_7304;
							case 280:
							case 299:
							case 489:
							case 522:
							case 545:
							case 582:
							case 588:
							case 631:
							case 781:
							case 806:
							case 838:
							case 841:
								goto IL_731e;
							case 685:
								goto IL_7340;
							case 853:
								goto IL_7367;
							case 736:
								goto IL_7393;
							case 644:
								goto IL_73af;
							case 610:
								goto IL_73bf;
							case 909:
								goto IL_73f6;
							case 459:
								goto IL_7403;
							case 413:
								goto IL_7430;
							case 657:
								goto IL_743d;
							case 532:
								goto IL_744d;
							case 363:
								goto IL_747a;
							case 645:
								goto IL_74ba;
							case 341:
								goto IL_74ca;
							case 55:
								goto IL_7501;
							case 550:
								goto IL_751c;
							case 662:
								goto IL_754a;
							case 396:
								goto IL_7557;
							case 318:
								goto IL_7567;
							case 530:
								goto IL_7594;
							case 651:
								goto IL_75c7;
							case 176:
								goto IL_75d7;
							case 188:
								goto IL_760e;
							case 201:
								goto IL_762b;
							case 726:
								goto IL_766b;
							case 403:
								goto IL_7678;
							case 462:
								goto IL_7688;
							case 837:
								goto IL_76b5;
							case 843:
								goto IL_76d8;
							case 221:
								goto IL_76e8;
							case 738:
								goto IL_771f;
							case 21:
								goto IL_7732;
							case 754:
								goto IL_774b;
							case 684:
								goto IL_7758;
							case 83:
								goto IL_7762;
							case 629:
								goto IL_778f;
							case 447:
								goto IL_77c6;
							case 696:
								goto IL_77d6;
							case 26:
							case 38:
							case 62:
							case 225:
							case 230:
							case 279:
							case 432:
							case 437:
							case 448:
							case 474:
							case 616:
							case 617:
							case 624:
							case 705:
							case 728:
							case 737:
							case 745:
							case 812:
							case 822:
							case 826:
								goto IL_780d;
							case 340:
								goto IL_782c;
							case 761:
								goto IL_783c;
							case 885:
								goto IL_7849;
							case 247:
								goto IL_7859;
							case 845:
								goto IL_7886;
							case 170:
								goto IL_78c6;
							case 784:
								goto IL_78d6;
							case 420:
								goto IL_78fd;
							case 147:
								goto IL_7913;
							case 553:
								goto IL_7923;
							case 607:
								goto IL_793d;
							case 310:
								goto IL_795b;
							case 818:
								goto IL_798d;
							case 33:
								goto IL_79a0;
							case 675:
								goto IL_79b0;
							case 4:
								goto IL_79dd;
							case 338:
								goto IL_7a0b;
							case 309:
								goto IL_7a1b;
							case 439:
								goto IL_7a3e;
							case 29:
								goto IL_7a4e;
							case 105:
								goto IL_7a61;
							case 382:
								goto IL_7a9e;
							case 139:
								goto IL_7adb;
							case 108:
								goto IL_7ae5;
							case 719:
								goto IL_7b22;
							case 832:
								goto IL_7b2f;
							case 463:
								goto IL_7b3f;
							case 773:
								goto IL_7b7c;
							case 132:
								goto IL_7ba9;
							case 325:
								goto IL_7bb9;
							default:
								goto IL_7bf6;
							case 102:
								goto end_IL_7bf6;
								IL_4257:
								num12 = 187;
								num22 = 187;
								goto case 187;
								IL_426a:
								num12 = 347;
								num22 = 347;
								goto case 347;
								IL_427d:
								num12 = 640;
								num22 = 640;
								goto case 640;
								IL_4290:
								num12 = 282;
								num22 = 282;
								goto case 282;
								IL_42a3:
								num12 = 803;
								num22 = 803;
								goto case 803;
								IL_42b6:
								num12 = 224;
								num22 = 224;
								goto case 224;
								IL_42c9:
								num12 = 903;
								num22 = 903;
								goto case 903;
								IL_42dc:
								num12 = 116;
								num22 = 116;
								goto case 116;
								IL_42e9:
								num12 = 540;
								num22 = 540;
								goto case 540;
								IL_42fc:
								num12 = 574;
								num22 = 574;
								goto case 574;
								IL_430f:
								num12 = 49;
								num22 = 49;
								goto case 49;
								IL_431c:
								num12 = 554;
								num22 = 554;
								goto case 554;
							}
							goto IL_036c;
							IL_5425:
							if (int_1 != 1)
							{
								num12 = 551;
								num22 = 551;
								goto IL_5474;
							}
							num13 = RNG.Next(0, 100);
							num12 = 67;
							num22 = 67;
							goto IL_58af;
							IL_5185:
							if (num10 < 115)
							{
								num12 = 464;
								num22 = 464;
								goto IL_51f9;
							}
							goto IL_4773;
							IL_5474:
							num12 = 444;
							num22 = 444;
							goto IL_5484;
							IL_5484:
							if ((uint)(int_1 - 2) <= 4u)
							{
								num12 = 307;
								num22 = 307;
								goto IL_54fe;
							}
							result = num23;
							num12 = 852;
							num22 = 852;
							goto IL_5898;
							IL_5318:
							if (num34 > 90)
							{
								num12 = 149;
								num22 = 149;
								goto IL_5c8e;
							}
							num12 = 227;
							num22 = 227;
							goto IL_541b;
							IL_54fe:
							num21 = RNG.Next(0, 100);
							num12 = 146;
							num22 = 146;
							goto IL_5518;
							IL_5518:
							if (num21 >= 0)
							{
								num12 = 663;
								num22 = 663;
								goto IL_5557;
							}
							goto IL_55cc;
							IL_51f9:
							num12 = 76;
							num22 = 76;
							goto IL_522e;
							IL_5557:
							num12 = 81;
							num22 = 81;
							goto IL_5561;
							IL_5561:
							if (num21 >= 20)
							{
								num12 = 524;
								num22 = 524;
								goto IL_55cc;
							}
							num12 = 695;
							num22 = 695;
							goto IL_55b5;
							IL_541b:
							int num24;
							num24 = 12;
							goto IL_5ecd;
							IL_5c8e:
							num12 = 537;
							num22 = 537;
							goto IL_5cc9;
							IL_55b5:
							int num27;
							num27 = RNG.Next(100005, 100025);
							goto IL_5870;
							IL_55cc:
							num12 = 584;
							num22 = 584;
							goto IL_55dc;
							IL_55dc:
							if (num21 >= 20)
							{
								num12 = 649;
								num22 = 649;
								goto IL_5636;
							}
							goto IL_56b1;
							IL_5cc9:
							if (num34 > 90)
							{
								num12 = 476;
								num22 = 476;
								goto IL_4c4d;
							}
							goto IL_5e7d;
							IL_5636:
							num12 = 563;
							num22 = 563;
							goto IL_5646;
							IL_5646:
							if (num21 >= 40)
							{
								num12 = 491;
								num22 = 491;
								goto IL_56b1;
							}
							num12 = 284;
							num22 = 284;
							goto IL_569a;
							IL_522e:
							string text3;
							text3 = "8";
							goto IL_47cb;
							IL_4c4d:
							num12 = 697;
							num22 = 697;
							goto IL_5d50;
							IL_569a:
							num27 = RNG.Next(700008, 700035);
							goto IL_5870;
							IL_56b1:
							num12 = 52;
							num22 = 52;
							goto IL_56bb;
							IL_56bb:
							if (num21 >= 40)
							{
								num12 = 74;
								num22 = 74;
								goto IL_571f;
							}
							goto IL_579d;
							IL_5d50:
							if (num34 <= 110)
							{
								num12 = 416;
								num22 = 416;
								goto IL_5ddb;
							}
							goto IL_5e7d;
							IL_571f:
							num12 = 58;
							num22 = 58;
							goto IL_5729;
							IL_5729:
							if (num21 >= 60)
							{
								num12 = 706;
								num22 = 706;
								goto IL_579d;
							}
							num12 = 653;
							num22 = 653;
							goto IL_5786;
							IL_4773:
							num12 = 816;
							num22 = 816;
							goto IL_486d;
							IL_5ddb:
							num12 = 85;
							num22 = 85;
							goto IL_5e29;
							IL_5786:
							num27 = RNG.Next(1000008, 1000025);
							goto IL_5870;
							IL_579d:
							num12 = 313;
							num22 = 313;
							goto IL_57ad;
							IL_57ad:
							if (num21 >= 60)
							{
								num12 = 270;
								num22 = 270;
								goto IL_57e4;
							}
							goto IL_584c;
							IL_5e29:
							num24 = 13;
							goto IL_5ecd;
							IL_57e4:
							num12 = 740;
							num22 = 740;
							goto IL_57f4;
							IL_57f4:
							if (num21 < 80)
							{
								num12 = 94;
								num22 = 94;
								goto IL_5828;
							}
							goto IL_584c;
							IL_5e7d:
							num12 = 226;
							num22 = 226;
							goto IL_6271;
							IL_5828:
							num12 = 516;
							num22 = 516;
							goto IL_5838;
							IL_5838:
							num27 = RNG.Next(200001, 200020);
							goto IL_5870;
							IL_584c:
							num12 = 308;
							num22 = 308;
							goto IL_585c;
							IL_585c:
							num27 = RNG.Next(1500001, 1500002);
							goto IL_5870;
							IL_5870:
							result = num27;
							num12 = 712;
							num22 = 712;
							goto IL_5884;
							IL_5884:
							return result;
							IL_49dd:
							num12 = 50;
							num22 = 50;
							goto IL_49e7;
							IL_5898:
							return result;
							IL_52c6:
							num12 = 168;
							num22 = 168;
							goto IL_5318;
							IL_58af:
							if (num13 >= 0)
							{
								num12 = 727;
								num22 = 727;
								goto IL_5908;
							}
							goto IL_597a;
							IL_6271:
							num24 = 15;
							goto IL_5ecd;
							IL_5908:
							num12 = 181;
							num22 = 181;
							goto IL_5918;
							IL_5918:
							if (num13 >= 20)
							{
								num12 = 231;
								num22 = 231;
								goto IL_597a;
							}
							num12 = 73;
							num22 = 73;
							goto IL_5963;
							IL_5ecd:
							num14 = num24;
							num12 = 824;
							num22 = 824;
							goto IL_5f28;
							IL_5f28:
							switch (num14)
							{
							case 8:
								num15 = 1;
								str = "0000";
								num12 = 440;
								num22 = 440;
								goto IL_609c;
							case 9:
								num15 = 1;
								num12 = 252;
								num22 = 252;
								goto IL_609c;
							case 12:
								num15 = 10;
								num12 = 515;
								num22 = 515;
								goto IL_609c;
							case 13:
								num15 = 5;
								num12 = 556;
								num22 = 556;
								goto IL_609c;
							case 15:
								num15 = 1;
								num12 = 835;
								num22 = 835;
								goto IL_609c;
							case 10:
							case 11:
							case 14:
								goto IL_609c;
							}
							num12 = 281;
							num22 = 281;
							goto IL_6042;
							IL_5963:
							int num28;
							num28 = RNG.Next(100005, 100015);
							goto IL_5c37;
							IL_597a:
							num12 = 621;
							num22 = 621;
							goto IL_598a;
							IL_598a:
							if (num13 >= 20)
							{
								num12 = 456;
								num22 = 456;
								goto IL_59f4;
							}
							goto IL_5a89;
							IL_486d:
							text3 = "10";
							goto IL_47cb;
							IL_59f4:
							num12 = 567;
							num22 = 567;
							goto IL_5a04;
							IL_5a04:
							if (num13 >= 40)
							{
								num12 = 77;
								num22 = 77;
								goto IL_5a89;
							}
							num12 = 673;
							num22 = 673;
							goto IL_5a72;
							IL_6042:
							num12 = 796;
							num22 = 796;
							goto IL_609c;
							IL_609c:
							num12 = 404;
							num22 = 404;
							goto IL_60ac;
							IL_5a72:
							num28 = RNG.Next(700008, 700020);
							goto IL_5c37;
							IL_5a89:
							num12 = 723;
							num22 = 723;
							goto IL_5a99;
							IL_5a99:
							if (num13 >= 40)
							{
								num12 = 269;
								num22 = 269;
								goto IL_5ad3;
							}
							goto IL_5b71;
							IL_60ac:
							if (num14 == 12)
							{
								num12 = 658;
								num22 = 658;
								goto IL_6165;
							}
							num12 = 126;
							num22 = 126;
							goto IL_621a;
							IL_5ad3:
							num12 = 150;
							num22 = 150;
							goto IL_5ae3;
							IL_5ae3:
							if (num13 >= 60)
							{
								num12 = 704;
								num22 = 704;
								goto IL_5b71;
							}
							num12 = 455;
							num22 = 455;
							goto IL_5b5a;
							IL_47cb:
							text11 = text3;
							num12 = 848;
							num22 = 848;
							goto IL_480a;
							IL_6165:
							num12 = 692;
							num22 = 692;
							goto IL_6175;
							IL_5b5a:
							num28 = RNG.Next(1000008, 1000020);
							goto IL_5c37;
							IL_5b71:
							num12 = 144;
							num22 = 144;
							goto IL_5b81;
							IL_5b81:
							if (num13 >= 60)
							{
								num12 = 306;
								num22 = 306;
								goto IL_5bb8;
							}
							goto IL_5c23;
							IL_6175:
							string s;
							s = num14 + "000" + num15;
							goto IL_62df;
							IL_5bb8:
							num12 = 301;
							num22 = 301;
							goto IL_5bc8;
							IL_5bc8:
							if (num13 >= 80)
							{
								goto IL_5c23;
							}
							num12 = 840;
							num22 = 840;
							goto IL_5c05;
							IL_480a:
							switch (int_1)
							{
							default:
								num12 = 184;
								break;
							case 1:
								num12 = 342;
								break;
							case 2:
							{
								string text4;
								text4 = text11;
								a = text4;
								num12 = 580;
								break;
							}
							case 3:
							case 4:
							case 5:
							case 6:
								num12 = 801;
								break;
							}
							goto IL_04a9;
							IL_5c05:
							num12 = 56;
							num22 = 56;
							goto IL_5c0f;
							IL_5c0f:
							num28 = RNG.Next(200001, 200010);
							goto IL_5c37;
							IL_5c23:
							num12 = 124;
							num22 = 124;
							goto IL_5c2d;
							IL_5c2d:
							num28 = 1500001;
							goto IL_5c37;
							IL_5c37:
							result = num28;
							num12 = 531;
							num22 = 531;
							goto IL_5c4b;
							IL_5c4b:
							return result;
							IL_513c:
							if (int_1 != 1)
							{
								num12 = 391;
								num22 = 391;
								goto IL_51af;
							}
							result = RNG.Next(200001, 200005);
							num12 = 356;
							num22 = 356;
							goto IL_527f;
							IL_621a:
							s = num14 + str + num15;
							goto IL_62df;
							IL_51af:
							num12 = 820;
							num22 = 820;
							goto IL_51bf;
							IL_51bf:
							if ((uint)(int_1 - 2) <= 4u)
							{
								num12 = 131;
								num22 = 131;
								goto IL_5203;
							}
							result = num23;
							num12 = 613;
							num22 = 613;
							goto IL_523b;
							IL_5949:
							return result;
							IL_5203:
							result = RNG.Next(200005, 200020);
							num12 = 264;
							num22 = 264;
							goto IL_5224;
							IL_5224:
							return result;
							IL_4334:
							if (int_1 == 2)
							{
								num12 = 387;
								num22 = 387;
								goto IL_4380;
							}
							num12 = 60;
							num22 = 60;
							goto IL_4a9a;
							IL_523b:
							return result;
							IL_62df:
							result = int.Parse(s);
							num12 = 45;
							num22 = 45;
							goto IL_5949;
							IL_527f:
							return result;
							IL_5115:
							num12 = 789;
							num22 = 789;
							goto IL_5125;
							IL_5125:
							result = num23;
							num12 = 42;
							num22 = 42;
							goto IL_5132;
							IL_5132:
							return result;
							IL_48a2:
							if (int_1 != 1)
							{
								num12 = 733;
								num22 = 733;
								goto IL_4901;
							}
							num18 = RNG.Next(0, 100);
							num12 = 652;
							num22 = 652;
							goto IL_4d46;
							IL_4ce5:
							switch (int_1)
							{
							default:
								num12 = 211;
								break;
							case 1:
								num12 = 882;
								break;
							case 2:
							{
								string text5;
								text5 = text9;
								a3 = text5;
								num12 = 708;
								break;
							}
							case 3:
							case 4:
							case 5:
							case 6:
								num12 = 253;
								break;
							}
							goto IL_04a9;
							IL_4901:
							num12 = 630;
							num22 = 630;
							goto IL_4911;
							IL_4911:
							if ((uint)(int_1 - 2) <= 4u)
							{
								num12 = 148;
								num22 = 148;
								goto IL_4959;
							}
							result = num23;
							num12 = 249;
							num22 = 249;
							goto IL_4cdb;
							IL_4390:
							if (num10 >= 0)
							{
								num12 = 599;
								num22 = 599;
								goto IL_43cb;
							}
							goto IL_443e;
							IL_4959:
							num29 = RNG.Next(0, 100);
							num12 = 896;
							num22 = 896;
							goto IL_4972;
							IL_4972:
							if (num29 >= 0)
							{
								num12 = 30;
								num22 = 30;
								goto IL_499f;
							}
							goto IL_4a0b;
							IL_43cb:
							num12 = 558;
							num22 = 558;
							goto IL_43db;
							IL_499f:
							num12 = 194;
							num22 = 194;
							goto IL_49af;
							IL_49af:
							if (num29 >= 20)
							{
								num12 = 707;
								num22 = 707;
								goto IL_4a0b;
							}
							num12 = 891;
							num22 = 891;
							goto IL_49f4;
							IL_43db:
							if (num10 < 30)
							{
								num12 = 497;
								num22 = 497;
								goto IL_4421;
							}
							goto IL_443e;
							IL_036c:
							num12 = 449;
							num22 = 449;
							goto IL_435b;
							IL_49f4:
							int num25;
							num25 = RNG.Next(100005, 100015);
							goto IL_4c9e;
							IL_4a0b:
							num12 = 220;
							num22 = 220;
							goto IL_4a1b;
							IL_4a1b:
							if (num29 >= 20)
							{
								num12 = 725;
								num22 = 725;
								goto IL_4a4f;
							}
							goto IL_4ad8;
							IL_4421:
							num12 = 483;
							num22 = 483;
							goto IL_4431;
							IL_4a4f:
							num12 = 908;
							num22 = 908;
							goto IL_4a5f;
							IL_4a5f:
							if (num29 >= 40)
							{
								num12 = 756;
								num22 = 756;
								goto IL_4ad8;
							}
							num12 = 798;
							num22 = 798;
							goto IL_4ac1;
							IL_4431:
							text3 = "1";
							goto IL_47cb;
							IL_443e:
							num12 = 902;
							num22 = 902;
							goto IL_44c4;
							IL_4ac1:
							num25 = RNG.Next(700008, 700025);
							goto IL_4c9e;
							IL_4ad8:
							num12 = 874;
							num22 = 874;
							goto IL_4ae8;
							IL_4ae8:
							if (num29 >= 40)
							{
								num12 = 633;
								num22 = 633;
								goto IL_4b1f;
							}
							goto IL_4bb9;
							IL_44c4:
							text3 = "7";
							goto IL_47cb;
							IL_4b1f:
							num12 = 128;
							num22 = 128;
							goto IL_4b2f;
							IL_4b2f:
							if (num29 >= 60)
							{
								num12 = 151;
								num22 = 151;
								goto IL_4bb9;
							}
							num12 = 562;
							num22 = 562;
							goto IL_4ba2;
							IL_448e:
							num12 = 213;
							num22 = 213;
							goto IL_4530;
							IL_4a9a:
							if (num10 >= 0)
							{
								num12 = 429;
								num22 = 429;
								goto IL_4b5d;
							}
							goto IL_4dc0;
							IL_4ba2:
							num25 = RNG.Next(1000008, 1000025);
							goto IL_4c9e;
							IL_4bb9:
							num12 = 326;
							num22 = 326;
							goto IL_4bc9;
							IL_4bc9:
							if (num29 >= 60)
							{
								num12 = 791;
								num22 = 791;
								goto IL_4c1f;
							}
							goto IL_4c84;
							IL_4685:
							text14 = "3";
							goto IL_043f;
							IL_4c1f:
							num12 = 369;
							num22 = 369;
							goto IL_4c2f;
							IL_4c2f:
							if (num29 < 80)
							{
								num12 = 895;
								num22 = 895;
								goto IL_4c60;
							}
							goto IL_4c84;
							IL_4b5d:
							num12 = 337;
							num22 = 337;
							goto IL_4b6d;
							IL_4c60:
							num12 = 493;
							num22 = 493;
							goto IL_4c70;
							IL_4c70:
							num25 = RNG.Next(200001, 200020);
							goto IL_4c9e;
							IL_4c84:
							num12 = 164;
							num22 = 164;
							goto IL_4c94;
							IL_4c94:
							num25 = 1500001;
							goto IL_4c9e;
							IL_4c9e:
							result = num25;
							num12 = 844;
							num22 = 844;
							goto IL_4cb2;
							IL_4cb2:
							return result;
							IL_4530:
							if (num17 < 50)
							{
								num12 = 480;
								num22 = 480;
								goto IL_4685;
							}
							num12 = 364;
							num22 = 364;
							goto IL_5773;
							IL_4cdb:
							return result;
							IL_4380:
							num12 = 425;
							num22 = 425;
							goto IL_4390;
							IL_4d46:
							if (num18 >= 0)
							{
								num12 = 871;
								num22 = 871;
								goto IL_4d7f;
							}
							goto IL_4e11;
							IL_4b6d:
							if (num10 >= 20)
							{
								num12 = 601;
								num22 = 601;
								goto IL_4dc0;
							}
							num12 = 829;
							num22 = 829;
							goto IL_4d72;
							IL_4d7f:
							num12 = 119;
							num22 = 119;
							goto IL_4d89;
							IL_4d89:
							if (num18 >= 20)
							{
								num12 = 898;
								num22 = 898;
								goto IL_4e11;
							}
							num12 = 529;
							num22 = 529;
							goto IL_4dfa;
							IL_435b:
							if (num5 < 110)
							{
								num12 = 538;
								num22 = 538;
								goto IL_4b0c;
							}
							goto IL_5461;
							IL_5773:
							num12 = 214;
							num22 = 214;
							goto IL_4fb7;
							IL_4dfa:
							int num26;
							num26 = RNG.Next(100005, 100010);
							goto IL_50f7;
							IL_4e11:
							num12 = 762;
							num22 = 762;
							goto IL_4e21;
							IL_4e21:
							if (num18 >= 20)
							{
								num12 = 468;
								num22 = 468;
								goto IL_4e5b;
							}
							goto IL_4f06;
							IL_4d72:
							text3 = "1";
							goto IL_47cb;
							IL_4e5b:
							num12 = 771;
							num22 = 771;
							goto IL_4e6b;
							IL_4e6b:
							if (num18 >= 40)
							{
								num12 = 587;
								num22 = 587;
								goto IL_4f06;
							}
							num12 = 182;
							num22 = 182;
							goto IL_4eef;
							IL_4dc0:
							num12 = 849;
							num22 = 849;
							goto IL_4dd0;
							IL_4dd0:
							if (num10 >= 20)
							{
								num12 = 101;
								num22 = 101;
								goto IL_4ea2;
							}
							goto IL_5048;
							IL_4eef:
							num26 = RNG.Next(700008, 700020);
							goto IL_50f7;
							IL_4f06:
							num12 = 527;
							num22 = 527;
							goto IL_4f16;
							IL_4f16:
							if (num18 >= 40)
							{
								num12 = 222;
								num22 = 222;
								goto IL_4f70;
							}
							goto IL_500b;
							IL_4fb7:
							if (num17 >= 50)
							{
								num12 = 687;
								num22 = 687;
								goto IL_53d9;
							}
							goto IL_61dc;
							IL_4f70:
							num12 = 352;
							num22 = 352;
							goto IL_4f80;
							IL_4f80:
							if (num18 >= 60)
							{
								num12 = 389;
								num22 = 389;
								goto IL_500b;
							}
							num12 = 703;
							num22 = 703;
							goto IL_4ff4;
							IL_4ea2:
							num12 = 811;
							num22 = 811;
							goto IL_4eb2;
							IL_4eb2:
							if (num10 >= 30)
							{
								num12 = 276;
								num22 = 276;
								goto IL_5048;
							}
							num12 = 154;
							num22 = 154;
							goto IL_4fe7;
							IL_4ff4:
							num26 = RNG.Next(1000008, 1000020);
							goto IL_50f7;
							IL_500b:
							num12 = 219;
							num22 = 219;
							goto IL_501b;
							IL_501b:
							if (num18 >= 60)
							{
								num12 = 273;
								num22 = 273;
								goto IL_5052;
							}
							goto IL_50dd;
							IL_03fd:
							if (num17 >= 40)
							{
								num12 = 507;
								num22 = 507;
								goto IL_448e;
							}
							goto IL_5773;
							IL_5052:
							num12 = 374;
							num22 = 374;
							goto IL_5062;
							IL_5062:
							if (num18 < 80)
							{
								num12 = 799;
								num22 = 799;
								goto IL_50b9;
							}
							goto IL_50dd;
							IL_53d9:
							num12 = 244;
							num22 = 244;
							goto IL_4bed;
							IL_50b9:
							num12 = 815;
							num22 = 815;
							goto IL_50c9;
							IL_50c9:
							num26 = RNG.Next(200001, 200010);
							goto IL_50f7;
							IL_50dd:
							num12 = 421;
							num22 = 421;
							goto IL_50ed;
							IL_50ed:
							num26 = 1500001;
							goto IL_50f7;
							IL_50f7:
							result = num26;
							num12 = 892;
							num22 = 892;
							goto IL_510b;
							IL_510b:
							return result;
							IL_4898:
							return result;
							IL_488e:
							return result;
							IL_4884:
							return result;
							IL_4732:
							if (int_1 != 1)
							{
								num12 = 668;
								num22 = 668;
								goto IL_4786;
							}
							result = RNG.Next(200001, 200005);
							num12 = 351;
							num22 = 351;
							goto IL_487a;
							IL_4fe7:
							text3 = "3";
							goto IL_47cb;
							IL_4786:
							num12 = 870;
							num22 = 870;
							goto IL_4796;
							IL_4796:
							if ((uint)(int_1 - 2) <= 4u)
							{
								num12 = 433;
								num22 = 433;
								goto IL_47df;
							}
							result = num23;
							num12 = 492;
							num22 = 492;
							goto IL_4863;
							IL_5089:
							if (num10 >= 30)
							{
								num12 = 810;
								num22 = 810;
								goto IL_58a2;
							}
							goto IL_55a5;
							IL_47df:
							result = RNG.Next(200005, 200025);
							num12 = 314;
							num22 = 314;
							goto IL_4800;
							IL_4800:
							return result;
							IL_4bed:
							if (num17 < 60)
							{
								num12 = 250;
								num22 = 250;
								goto IL_5ff1;
							}
							num12 = 407;
							num22 = 407;
							goto IL_61dc;
							IL_4863:
							return result;
							IL_5048:
							num12 = 37;
							num22 = 37;
							goto IL_5089;
							IL_487a:
							return result;
							IL_4728:
							return result;
							IL_46e4:
							if (num17 >= 0)
							{
								num12 = 750;
								num22 = 750;
								goto IL_5760;
							}
							goto IL_498c;
							IL_4a8d:
							text14 = "11";
							goto IL_043f;
							IL_5760:
							num12 = 764;
							num22 = 764;
							goto IL_5352;
							IL_5352:
							if (num17 < 40)
							{
								num12 = 471;
								num22 = 471;
								goto IL_611d;
							}
							num12 = 732;
							num22 = 732;
							goto IL_498c;
							IL_03af:
							string text13;
							text13 = "6";
							goto IL_5dc4;
							IL_611d:
							text14 = "2";
							goto IL_043f;
							IL_5dc4:
							text9 = text13;
							num12 = 465;
							num22 = 465;
							goto IL_4ce5;
							IL_498c:
							num12 = 776;
							num22 = 776;
							goto IL_03fd;
							IL_46b2:
							num12 = 504;
							num22 = 504;
							goto IL_46c2;
							IL_46c2:
							if (num17 < 40)
							{
								num12 = 544;
								num22 = 544;
								goto IL_470b;
							}
							goto IL_0425;
							IL_6335:
							switch (int_1)
							{
							default:
								num12 = 461;
								break;
							case 1:
								num12 = 107;
								break;
							case 2:
								num12 = 278;
								break;
							case 3:
							case 4:
							case 5:
							case 6:
								num12 = 496;
								break;
							}
							goto IL_04a9;
							IL_470b:
							num12 = 701;
							num22 = 701;
							goto IL_471b;
							IL_471b:
							text14 = "2";
							goto IL_043f;
							IL_44d1:
							if (int_1 == 2)
							{
								num12 = 679;
								num22 = 679;
								goto IL_5c55;
							}
							num12 = 594;
							num22 = 594;
							goto IL_4562;
							IL_58a2:
							num12 = 65;
							num22 = 65;
							goto IL_54c1;
							IL_5c55:
							num12 = 744;
							num22 = 744;
							goto IL_5c65;
							IL_5c65:
							if (num20 >= 0)
							{
								num12 = 195;
								num22 = 195;
								goto IL_5c9e;
							}
							goto IL_5d0d;
							IL_4b0c:
							num12 = 533;
							num22 = 533;
							goto IL_4e4e;
							IL_5c9e:
							num12 = 19;
							num22 = 19;
							goto IL_5ca8;
							IL_5ca8:
							if (num20 < 50)
							{
								num12 = 125;
								num22 = 125;
								goto IL_5cf6;
							}
							goto IL_5d0d;
							IL_5ff1:
							text14 = "4";
							goto IL_043f;
							IL_5cf6:
							num12 = 47;
							num22 = 47;
							goto IL_5d00;
							IL_5d00:
							text13 = "2";
							goto IL_5dc4;
							IL_5d0d:
							num12 = 31;
							num22 = 31;
							goto IL_5d17;
							IL_5d17:
							text13 = "11";
							goto IL_5dc4;
							IL_54c1:
							if (num10 >= 35)
							{
								num12 = 441;
								num22 = 441;
								goto IL_55a5;
							}
							num12 = 666;
							num22 = 666;
							goto IL_5598;
							IL_4562:
							if (num20 >= 0)
							{
								num12 = 575;
								num22 = 575;
								goto IL_4590;
							}
							goto IL_45f5;
							IL_5598:
							text3 = "4";
							goto IL_47cb;
							IL_4590:
							num12 = 495;
							num22 = 495;
							goto IL_45a0;
							IL_45a0:
							if (num20 >= 45)
							{
								num12 = 419;
								num22 = 419;
								goto IL_45f5;
							}
							num12 = 415;
							num22 = 415;
							goto IL_45e8;
							IL_55a5:
							num12 = 699;
							num22 = 699;
							goto IL_5609;
							IL_5609:
							if (num10 >= 35)
							{
								num12 = 473;
								num22 = 473;
								goto IL_568a;
							}
							goto IL_5815;
							IL_45e8:
							text13 = "2";
							goto IL_5dc4;
							IL_45f5:
							num12 = 99;
							num22 = 99;
							goto IL_45ff;
							IL_45ff:
							if (num20 < 45)
							{
								goto IL_5289;
							}
							num12 = 311;
							num22 = 311;
							goto IL_4643;
							IL_4e4e:
							text2 = "7";
							goto IL_43b4;
							IL_4643:
							num12 = 436;
							num22 = 436;
							goto IL_4653;
							IL_4653:
							if (num20 >= 50)
							{
								num12 = 714;
								num22 = 714;
								goto IL_5289;
							}
							num12 = 546;
							num22 = 546;
							goto IL_46a5;
							IL_568a:
							num12 = 228;
							num22 = 228;
							goto IL_56e2;
							IL_5289:
							num12 = 290;
							num22 = 290;
							goto IL_5299;
							IL_5299:
							if (num20 >= 50)
							{
								num12 = 555;
								num22 = 555;
								goto IL_52d6;
							}
							goto IL_5399;
							IL_61dc:
							num12 = 41;
							num22 = 41;
							goto IL_48dc;
							IL_52d6:
							num12 = 604;
							num22 = 604;
							goto IL_52e6;
							IL_52e6:
							if (num20 >= 55)
							{
								num12 = 412;
								num22 = 412;
								goto IL_5399;
							}
							num12 = 0;
							num22 = 0;
							goto IL_538c;
							IL_48dc:
							if (num17 >= 60)
							{
								num12 = 655;
								num22 = 655;
								goto IL_4946;
							}
							goto IL_4a3f;
							IL_57d7:
							text3 = "5";
							goto IL_47cb;
							IL_538c:
							text13 = "4";
							goto IL_5dc4;
							IL_5399:
							num12 = 765;
							num22 = 765;
							goto IL_53a9;
							IL_53a9:
							if (num20 >= 55)
							{
								num12 = 884;
								num22 = 884;
								goto IL_444e;
							}
							goto IL_03bc;
							IL_5815:
							num12 = 210;
							num22 = 210;
							goto IL_58db;
							IL_56e2:
							if (num10 >= 40)
							{
								num12 = 581;
								num22 = 581;
								goto IL_5815;
							}
							num12 = 787;
							num22 = 787;
							goto IL_57d7;
							IL_46a5:
							text13 = "3";
							goto IL_5dc4;
							IL_4461:
							if (int_1 == 2)
							{
								num12 = 217;
								num22 = 217;
								goto IL_44a1;
							}
							num12 = 648;
							num22 = 648;
							goto IL_5d24;
							IL_03bc:
							num12 = 611;
							num22 = 611;
							goto IL_4583;
							IL_44a1:
							num12 = 642;
							num22 = 642;
							goto IL_53ec;
							IL_53ec:
							if (num5 >= 0)
							{
								num12 = 258;
								num22 = 258;
								goto IL_6295;
							}
							goto IL_62f5;
							IL_58db:
							if (num10 >= 40)
							{
								num12 = 851;
								num22 = 851;
								goto IL_5953;
							}
							goto IL_5b1a;
							IL_6295:
							num12 = 265;
							num22 = 265;
							goto IL_62a5;
							IL_62a5:
							if (num5 >= 55)
							{
								num12 = 625;
								num22 = 625;
								goto IL_62f5;
							}
							num12 = 660;
							num22 = 660;
							goto IL_5bab;
							IL_5461:
							num12 = 285;
							num22 = 285;
							goto IL_567d;
							IL_5953:
							num12 = 479;
							num22 = 479;
							goto IL_59b7;
							IL_5bab:
							text2 = "1";
							goto IL_43b4;
							IL_62f5:
							num12 = 690;
							num22 = 690;
							goto IL_6305;
							IL_6305:
							if (num5 >= 55)
							{
								num12 = 639;
								num22 = 639;
								goto IL_036c;
							}
							goto IL_5461;
							IL_59b7:
							if (num10 >= 110)
							{
								num12 = 618;
								num22 = 618;
								goto IL_5b1a;
							}
							num12 = 505;
							num22 = 505;
							goto IL_5ac6;
							IL_4583:
							text13 = "11";
							goto IL_5dc4;
							IL_5d24:
							if (num5 >= 0)
							{
								num12 = 709;
								num22 = 709;
								goto IL_5d7d;
							}
							goto IL_5df2;
							IL_43fa:
							if (num34 >= 0)
							{
								num12 = 557;
								num22 = 557;
								goto IL_44b4;
							}
							goto IL_45d8;
							IL_5d7d:
							num12 = 233;
							num22 = 233;
							goto IL_5d8d;
							IL_5d8d:
							if (num5 >= 30)
							{
								num12 = 137;
								num22 = 137;
								goto IL_5df2;
							}
							num12 = 627;
							num22 = 627;
							goto IL_5de5;
							IL_5544:
							num12 = 731;
							num22 = 731;
							goto IL_4f43;
							IL_4f43:
							if (num34 > 70)
							{
								num12 = 335;
								num22 = 335;
								goto IL_52c6;
							}
							goto IL_5c8e;
							IL_5de5:
							text2 = "1";
							goto IL_43b4;
							IL_5df2:
							num12 = 767;
							num22 = 767;
							goto IL_5e02;
							IL_5e02:
							if (num5 < 30)
							{
								goto IL_5e90;
							}
							num12 = 445;
							num22 = 445;
							goto IL_5e33;
							IL_4cbc:
							if (num17 < 70)
							{
								num12 = 12;
								num22 = 12;
								goto IL_49dd;
							}
							goto IL_4a3f;
							IL_5e33:
							num12 = 878;
							num22 = 878;
							goto IL_5e43;
							IL_5e43:
							if (num5 >= 40)
							{
								num12 = 769;
								num22 = 769;
								goto IL_5e90;
							}
							num12 = 283;
							num22 = 283;
							goto IL_627b;
							IL_44b4:
							num12 = 498;
							num22 = 498;
							goto IL_44fe;
							IL_5e90:
							num12 = 426;
							num22 = 426;
							goto IL_5ea0;
							IL_5ea0:
							if (num5 >= 40)
							{
								num12 = 664;
								num22 = 664;
								goto IL_5ee1;
							}
							goto IL_600b;
							IL_5ac6:
							text3 = "7";
							goto IL_47cb;
							IL_5ee1:
							num12 = 609;
							num22 = 609;
							goto IL_5ef1;
							IL_5ef1:
							if (num5 >= 45)
							{
								num12 = 103;
								num22 = 103;
								goto IL_600b;
							}
							num12 = 361;
							num22 = 361;
							goto IL_5ffe;
							IL_5b1a:
							num12 = 192;
							num22 = 192;
							goto IL_5b2a;
							IL_45cf:
							num24 = 8;
							goto IL_5ecd;
							IL_5ffe:
							text2 = "4";
							goto IL_43b4;
							IL_600b:
							num12 = 100;
							num22 = 100;
							goto IL_6015;
							IL_6015:
							if (num5 >= 45)
							{
								num12 = 180;
								num22 = 180;
								goto IL_6052;
							}
							goto IL_60e0;
							IL_45d8:
							num12 = 502;
							num22 = 502;
							goto IL_4621;
							IL_6052:
							num12 = 525;
							num22 = 525;
							goto IL_6062;
							IL_6062:
							if (num5 >= 50)
							{
								num12 = 593;
								num22 = 593;
								goto IL_60e0;
							}
							num12 = 478;
							num22 = 478;
							goto IL_6288;
							IL_4621:
							if (num34 > 40)
							{
								num12 = 259;
								num22 = 259;
								goto IL_4692;
							}
							goto IL_5544;
							IL_5b2a:
							if (num10 >= 110)
							{
								num12 = 296;
								num22 = 296;
								goto IL_5bf2;
							}
							goto IL_4773;
							IL_6288:
							text2 = "5";
							goto IL_43b4;
							IL_60e0:
							num12 = 287;
							num22 = 287;
							goto IL_60f0;
							IL_60f0:
							if (num5 >= 50)
							{
								num12 = 312;
								num22 = 312;
								goto IL_612a;
							}
							goto IL_61a2;
							IL_4692:
							num12 = 477;
							num22 = 477;
							goto IL_5245;
							IL_612a:
							num12 = 317;
							num22 = 317;
							goto IL_613a;
							IL_613a:
							if (num5 >= 110)
							{
								num12 = 51;
								num22 = 51;
								goto IL_61a2;
							}
							num12 = 27;
							num22 = 27;
							goto IL_6195;
							IL_5245:
							if (num34 > 70)
							{
								num12 = 710;
								num22 = 710;
								goto IL_5544;
							}
							num12 = 548;
							num22 = 548;
							goto IL_588e;
							IL_567d:
							text2 = "8";
							goto IL_43b4;
							IL_6195:
							text2 = "7";
							goto IL_43b4;
							IL_61a2:
							num12 = 503;
							num22 = 503;
							goto IL_61b2;
							IL_61b2:
							if (num5 >= 110)
							{
								num12 = 392;
								num22 = 392;
								goto IL_61e9;
							}
							goto IL_6254;
							IL_5bf2:
							num12 = 438;
							num22 = 438;
							goto IL_5185;
							IL_61e9:
							num12 = 25;
							num22 = 25;
							goto IL_61f3;
							IL_61f3:
							if (num5 < 115)
							{
								num12 = 379;
								num22 = 379;
								goto IL_6237;
							}
							goto IL_6254;
							IL_588e:
							num24 = 9;
							goto IL_5ecd;
							IL_6237:
							num12 = 592;
							num22 = 592;
							goto IL_6247;
							IL_6247:
							text2 = "8";
							goto IL_43b4;
							IL_6254:
							num12 = 596;
							num22 = 596;
							goto IL_6264;
							IL_6264:
							text2 = "10";
							goto IL_43b4;
							IL_44fe:
							if (num34 > 40)
							{
								num12 = 887;
								num22 = 887;
								goto IL_45d8;
							}
							num12 = 343;
							num22 = 343;
							goto IL_45cf;
							IL_627b:
							text2 = "3";
							goto IL_43b4;
							IL_444e:
							num12 = 173;
							num22 = 173;
							goto IL_5a35;
							IL_5a35:
							if (num20 < 60)
							{
								num12 = 602;
								num22 = 602;
								goto IL_5a5f;
							}
							goto IL_03bc;
							IL_4946:
							num12 = 339;
							num22 = 339;
							goto IL_4cbc;
						}
					}
					num12 = 623;
					num22 = 623;
					goto IL_640e;
					IL_63b2:
					num33 = RNG.Next(15, 25);
					num12 = 605;
					num22 = 605;
					goto IL_63cd;
					IL_63cd:
					if (num33 % 2 != 0)
					{
						num12 = 302;
						num22 = 302;
						goto IL_65e9;
					}
					goto IL_780d;
					IL_63fb:
					num12 = 230;
					num22 = 230;
					goto IL_780d;
					IL_640e:
					num12 = 597;
					num22 = 597;
					goto IL_641e;
					IL_641e:
					if (int_0 != 800000001)
					{
						num12 = 161;
						num22 = 161;
						goto IL_647a;
					}
					goto IL_734a;
					IL_644d:
					if (text12 == "4")
					{
						num12 = 70;
						num22 = 70;
						goto IL_655c;
					}
					goto IL_780d;
					IL_647a:
					num12 = 702;
					num22 = 702;
					goto IL_648a;
					IL_648a:
					if (int_0 != 800000002)
					{
						num12 = 178;
						num22 = 178;
						goto IL_64f6;
					}
					goto IL_6513;
					IL_64b6:
					if (num11 != 906799682)
					{
						num12 = 358;
						num22 = 358;
						goto IL_6bcf;
					}
					num12 = 394;
					num22 = 394;
					goto IL_6a42;
					IL_64f6:
					result = num23;
					num12 = 353;
					num22 = 353;
					goto IL_6509;
					IL_6509:
					return result;
					IL_6513:
					num2 = RNG.Next(0, 100);
					num4 = 1;
					num12 = 894;
					num22 = 894;
					goto IL_6530;
					IL_6530:
					if (num2 >= 0)
					{
						num12 = 743;
						num22 = 743;
						goto IL_6577;
					}
					goto IL_6613;
					IL_655c:
					num33 = RNG.Next(25, 36);
					num12 = 677;
					num22 = 677;
					goto IL_65be;
					IL_6577:
					num12 = 676;
					num22 = 676;
					goto IL_6587;
					IL_6587:
					if (num2 >= 75)
					{
						num12 = 434;
						num22 = 434;
						goto IL_6613;
					}
					num12 = 559;
					num22 = 559;
					goto IL_6606;
					IL_65be:
					if (num33 % 2 != 0)
					{
						num12 = 790;
						num22 = 790;
						goto IL_6650;
					}
					goto IL_780d;
					IL_65e9:
					num33--;
					num12 = 616;
					num22 = 616;
					goto IL_780d;
					IL_6606:
					string text6;
					text6 = "2";
					goto IL_690c;
					IL_6613:
					num12 = 628;
					num22 = 628;
					goto IL_6623;
					IL_6623:
					if (num2 >= 75)
					{
						num12 = 842;
						num22 = 842;
						goto IL_666d;
					}
					goto IL_670a;
					IL_6650:
					num33--;
					num12 = 448;
					num22 = 448;
					goto IL_780d;
					IL_666d:
					num12 = 782;
					num22 = 782;
					goto IL_667d;
					IL_667d:
					if (num2 >= 80)
					{
						num12 = 481;
						num22 = 481;
						goto IL_670a;
					}
					num12 = 239;
					num22 = 239;
					goto IL_66fd;
					IL_66b4:
					num33 = RNG.Next(25, 30);
					num12 = 4;
					num22 = 4;
					goto IL_79dd;
					IL_66ca:
					if (text12 == "5")
					{
						num12 = 570;
						num22 = 570;
						goto IL_67be;
					}
					goto IL_780d;
					IL_66fd:
					text6 = "3";
					goto IL_690c;
					IL_670a:
					num12 = 526;
					num22 = 526;
					goto IL_671a;
					IL_671a:
					if (num2 >= 80)
					{
						num12 = 534;
						num22 = 534;
						goto IL_6777;
					}
					goto IL_6806;
					IL_6747:
					if (text12 == "7")
					{
						num12 = 788;
						num22 = 788;
						goto IL_67db;
					}
					goto IL_780d;
					IL_6777:
					num12 = 792;
					num22 = 792;
					goto IL_6787;
					IL_6787:
					if (num2 >= 85)
					{
						num12 = 142;
						num22 = 142;
						goto IL_6806;
					}
					num12 = 292;
					num22 = 292;
					goto IL_67f9;
					IL_67be:
					num33 = RNG.Next(5, 10);
					num12 = 617;
					num22 = 617;
					goto IL_780d;
					IL_67db:
					num33 = RNG.Next(15, 22);
					num12 = 624;
					num22 = 624;
					goto IL_780d;
					IL_67f9:
					text6 = "4";
					goto IL_690c;
					IL_6806:
					num12 = 590;
					num22 = 590;
					goto IL_6816;
					IL_6816:
					if (num2 >= 85)
					{
						num12 = 8;
						num22 = 8;
						goto IL_686e;
					}
					goto IL_68f2;
					IL_683b:
					if (text12 == "10")
					{
						num12 = 539;
						num22 = 539;
						goto IL_694c;
					}
					goto IL_780d;
					IL_686e:
					num12 = 460;
					num22 = 460;
					goto IL_687e;
					IL_687e:
					if (num2 < 90)
					{
						num12 = 375;
						num22 = 375;
						goto IL_68d8;
					}
					goto IL_68f2;
					IL_68a5:
					if (text12 == "5")
					{
						num12 = 846;
						num22 = 846;
						goto IL_7272;
					}
					goto IL_780d;
					IL_68d8:
					num12 = 656;
					num22 = 656;
					goto IL_68e8;
					IL_68e8:
					text6 = "6";
					goto IL_690c;
					IL_68f2:
					num12 = 808;
					num22 = 808;
					goto IL_6902;
					IL_6902:
					text6 = "11";
					goto IL_690c;
					IL_690c:
					text10 = text6;
					num12 = 61;
					num22 = 61;
					goto IL_691a;
					IL_691a:
					if (int_1 != 1)
					{
						num12 = 9;
						num22 = 9;
						goto IL_696a;
					}
					num12 = 349;
					num22 = 349;
					goto IL_6e83;
					IL_694c:
					num33 = RNG.Next(10, 25);
					num12 = 279;
					num22 = 279;
					goto IL_780d;
					IL_696a:
					num12 = 751;
					num22 = 751;
					goto IL_697a;
					IL_697a:
					if ((uint)(int_1 - 2) <= 4u)
					{
						num12 = 362;
						num22 = 362;
						goto IL_69e7;
					}
					goto IL_731e;
					IL_69a7:
					if (num7 <= 873244444)
					{
						num12 = 263;
						num22 = 263;
						goto IL_6dde;
					}
					num12 = 805;
					num22 = 805;
					goto IL_6fc4;
					IL_69e7:
					num12 = 573;
					num22 = 573;
					goto IL_69f7;
					IL_69f7:
					if (!(text10 == "11"))
					{
						num12 = 177;
						num22 = 177;
						goto IL_6a75;
					}
					num4 = RNG.Next(35, 45);
					num12 = 208;
					num22 = 208;
					goto IL_6deb;
					IL_6a42:
					if (text12 == "3")
					{
						num12 = 785;
						num22 = 785;
						goto IL_66b4;
					}
					goto IL_780d;
					IL_6a75:
					num12 = 399;
					num22 = 399;
					goto IL_6a85;
					IL_6a85:
					if (!(text10 == "6"))
					{
						num12 = 598;
						num22 = 598;
						goto IL_6b0c;
					}
					num4 = RNG.Next(5, 10);
					num12 = 806;
					num22 = 806;
					goto IL_731e;
					IL_6acf:
					if (num7 != 839689206)
					{
						num12 = 315;
						num22 = 315;
						goto IL_6b61;
					}
					num12 = 267;
					num22 = 267;
					goto IL_6ec7;
					IL_6b0c:
					num12 = 393;
					num22 = 393;
					goto IL_6b1c;
					IL_6b1c:
					if (!(text10 == "4"))
					{
						num12 = 183;
						num22 = 183;
						goto IL_6b74;
					}
					num4 = RNG.Next(25, 50);
					num12 = 17;
					num22 = 17;
					goto IL_6d62;
					IL_6b61:
					num12 = 542;
					num22 = 542;
					goto IL_6d28;
					IL_6b74:
					num12 = 768;
					num22 = 768;
					goto IL_6b84;
					IL_6b84:
					if (!(text10 == "3"))
					{
						num12 = 779;
						num22 = 779;
						goto IL_6bdc;
					}
					num4 = RNG.Next(25, 50);
					num12 = 385;
					num22 = 385;
					goto IL_6cad;
					IL_6bcf:
					num12 = 121;
					num22 = 121;
					goto IL_71ba;
					IL_6bdc:
					num12 = 196;
					num22 = 196;
					goto IL_6bec;
					IL_6bec:
					if (!(text10 == "2"))
					{
						num12 = 518;
						num22 = 518;
						goto IL_6c54;
					}
					num4 = RNG.Next(6, 10);
					num12 = 545;
					num22 = 545;
					goto IL_731e;
					IL_6c36:
					num33 = RNG.Next(20, 25);
					num12 = 225;
					num22 = 225;
					goto IL_780d;
					IL_6c54:
					num12 = 838;
					num22 = 838;
					goto IL_731e;
					IL_6c67:
					if (text12 == "1")
					{
						num12 = 742;
						num22 = 742;
						goto IL_6d8d;
					}
					goto IL_780d;
					IL_6c9a:
					num12 = 826;
					num22 = 826;
					goto IL_780d;
					IL_6cad:
					if (num4 % 2 != 0)
					{
						num12 = 855;
						num22 = 855;
						goto IL_6d0b;
					}
					goto IL_731e;
					IL_6cd8:
					if (text12 == "1")
					{
						num12 = 402;
						num22 = 402;
						goto IL_6dc7;
					}
					goto IL_780d;
					IL_6d0b:
					num4--;
					num12 = 489;
					num22 = 489;
					goto IL_731e;
					IL_6d28:
					if (num7 != 873244444)
					{
						num12 = 755;
						num22 = 755;
						goto IL_6c9a;
					}
					num12 = 127;
					num22 = 127;
					goto IL_6c67;
					IL_6d62:
					if (num4 % 2 != 0)
					{
						num12 = 511;
						num22 = 511;
						goto IL_6daa;
					}
					goto IL_731e;
					IL_6d8d:
					num33 = RNG.Next(8, 15);
					num12 = 432;
					num22 = 432;
					goto IL_780d;
					IL_6daa:
					num4--;
					num12 = 582;
					num22 = 582;
					goto IL_731e;
					IL_6dc7:
					num33 = RNG.Next(5, 10);
					num12 = 38;
					num22 = 38;
					goto IL_780d;
					IL_6dde:
					num12 = 117;
					num22 = 117;
					goto IL_6acf;
					IL_6deb:
					if (num4 % 2 != 0)
					{
						num12 = 665;
						num22 = 665;
						goto IL_6e49;
					}
					goto IL_731e;
					IL_6e16:
					if (text12 == "10")
					{
						num12 = 251;
						num22 = 251;
						goto IL_6c36;
					}
					goto IL_780d;
					IL_6e49:
					num4--;
					num12 = 631;
					num22 = 631;
					goto IL_731e;
					IL_6e66:
					num33--;
					num12 = 737;
					num22 = 737;
					goto IL_780d;
					IL_6e83:
					if (!(text10 == "11"))
					{
						num12 = 169;
						num22 = 169;
						goto IL_6ef1;
					}
					num4 = RNG.Next(2, 35);
					num12 = 43;
					num22 = 43;
					goto IL_72c9;
					IL_6ec7:
					if (text12 == "7")
					{
						num12 = 87;
						num22 = 87;
						goto IL_6f4b;
					}
					goto IL_780d;
					IL_6ef1:
					num12 = 647;
					num22 = 647;
					goto IL_6f01;
					IL_6f01:
					if (!(text10 == "6"))
					{
						num12 = 671;
						num22 = 671;
						goto IL_6f69;
					}
					num4 = RNG.Next(1, 10);
					num12 = 781;
					num22 = 781;
					goto IL_731e;
					IL_6f4b:
					num33 = RNG.Next(20, 25);
					num12 = 822;
					num22 = 822;
					goto IL_780d;
					IL_6f69:
					num12 = 718;
					num22 = 718;
					goto IL_6f79;
					IL_6f79:
					if (!(text10 == "4"))
					{
						num12 = 499;
						num22 = 499;
						goto IL_7001;
					}
					num4 = RNG.Next(20, 36);
					num12 = 889;
					num22 = 889;
					goto IL_71f7;
					IL_6fc4:
					if (num7 != 906799682)
					{
						num12 = 166;
						num22 = 166;
						goto IL_7056;
					}
					num12 = 459;
					num22 = 459;
					goto IL_7403;
					IL_7001:
					num12 = 112;
					num22 = 112;
					goto IL_700b;
					IL_700b:
					if (!(text10 == "3"))
					{
						num12 = 521;
						num22 = 521;
						goto IL_7069;
					}
					num4 = RNG.Next(20, 40);
					num12 = 435;
					num22 = 435;
					goto IL_715f;
					IL_7056:
					num12 = 381;
					num22 = 381;
					goto IL_7122;
					IL_7069:
					num12 = 427;
					num22 = 427;
					goto IL_7079;
					IL_7079:
					if (!(text10 == "2"))
					{
						num12 = 122;
						num22 = 122;
						goto IL_70fc;
					}
					num4 = RNG.Next(4, 8);
					num12 = 841;
					num22 = 841;
					goto IL_731e;
					IL_70bc:
					if (num11 != 839689206)
					{
						num12 = 881;
						num22 = 881;
						goto IL_72f1;
					}
					num12 = 216;
					num22 = 216;
					goto IL_6747;
					IL_70fc:
					num12 = 522;
					num22 = 522;
					goto IL_731e;
					IL_710f:
					num12 = 474;
					num22 = 474;
					goto IL_780d;
					IL_7122:
					if (num7 != 1024243015)
					{
						num12 = 466;
						num22 = 466;
						goto IL_710f;
					}
					num12 = 197;
					num22 = 197;
					goto IL_7222;
					IL_715f:
					if (num4 % 2 != 0)
					{
						num12 = 576;
						num22 = 576;
						goto IL_719d;
					}
					goto IL_731e;
					IL_718a:
					num12 = 812;
					num22 = 812;
					goto IL_780d;
					IL_719d:
					num4--;
					num12 = 588;
					num22 = 588;
					goto IL_731e;
					IL_71ba:
					if (num11 != 1024243015)
					{
						num12 = 614;
						num22 = 614;
						goto IL_718a;
					}
					num12 = 530;
					num22 = 530;
					goto IL_7594;
					IL_71f7:
					if (num4 % 2 != 0)
					{
						num12 = 880;
						num22 = 880;
						goto IL_7255;
					}
					goto IL_731e;
					IL_7222:
					if (text12 == "8")
					{
						num12 = 736;
						num22 = 736;
						goto IL_7393;
					}
					goto IL_780d;
					IL_7255:
					num4--;
					num12 = 280;
					num22 = 280;
					goto IL_731e;
					IL_7272:
					num33 = RNG.Next(1, 10);
					num12 = 62;
					num22 = 62;
					goto IL_780d;
					IL_7289:
					if (num11 <= 873244444)
					{
						num12 = 909;
						num22 = 909;
						goto IL_73f6;
					}
					num12 = 357;
					num22 = 357;
					goto IL_64b6;
					IL_72c9:
					if (num4 % 2 != 0)
					{
						num12 = 783;
						num22 = 783;
						goto IL_7304;
					}
					goto IL_731e;
					IL_72f1:
					num12 = 363;
					num22 = 363;
					goto IL_747a;
					IL_7304:
					num4--;
					num12 = 299;
					num22 = 299;
					goto IL_731e;
					IL_731e:
					result = int.Parse(text10) * 100000 + num4;
					num12 = 685;
					num22 = 685;
					goto IL_7340;
					IL_7340:
					return result;
					IL_734a:
					num9 = RNG.Next(0, 120);
					num33 = 1;
					num12 = 853;
					num22 = 853;
					goto IL_7367;
					IL_7367:
					if (num9 >= 0)
					{
						num12 = 644;
						num22 = 644;
						goto IL_73af;
					}
					goto IL_743d;
					IL_7393:
					num33 = RNG.Next(1, 2);
					num12 = 728;
					num22 = 728;
					goto IL_780d;
					IL_73af:
					num12 = 610;
					num22 = 610;
					goto IL_73bf;
					IL_73bf:
					if (num9 >= 50)
					{
						num12 = 657;
						num22 = 657;
						goto IL_743d;
					}
					num12 = 413;
					num22 = 413;
					goto IL_7430;
					IL_73f6:
					num12 = 72;
					num22 = 72;
					goto IL_70bc;
					IL_7403:
					if (text12 == "3")
					{
						num12 = 55;
						num22 = 55;
						goto IL_7501;
					}
					goto IL_780d;
					IL_7430:
					string text7;
					text7 = "1";
					goto IL_7947;
					IL_743d:
					num12 = 532;
					num22 = 532;
					goto IL_744d;
					IL_744d:
					if (num9 >= 50)
					{
						num12 = 645;
						num22 = 645;
						goto IL_74ba;
					}
					goto IL_7557;
					IL_747a:
					if (num11 != 873244444)
					{
						num12 = 738;
						num22 = 738;
						goto IL_771f;
					}
					num12 = 513;
					num22 = 513;
					goto IL_6cd8;
					IL_74ba:
					num12 = 341;
					num22 = 341;
					goto IL_74ca;
					IL_74ca:
					if (num9 >= 55)
					{
						num12 = 396;
						num22 = 396;
						goto IL_7557;
					}
					num12 = 662;
					num22 = 662;
					goto IL_754a;
					IL_7501:
					num33 = RNG.Next(20, 40);
					num12 = 550;
					num22 = 550;
					goto IL_751c;
					IL_751c:
					if (num33 % 2 != 0)
					{
						num12 = 188;
						num22 = 188;
						goto IL_760e;
					}
					goto IL_780d;
					IL_754a:
					text7 = "3";
					goto IL_7947;
					IL_7557:
					num12 = 318;
					num22 = 318;
					goto IL_7567;
					IL_7567:
					if (num9 >= 55)
					{
						num12 = 651;
						num22 = 651;
						goto IL_75c7;
					}
					goto IL_7678;
					IL_7594:
					if (text12 == "8")
					{
						num12 = 420;
						num22 = 420;
						goto IL_78fd;
					}
					goto IL_780d;
					IL_75c7:
					num12 = 176;
					num22 = 176;
					goto IL_75d7;
					IL_75d7:
					if (num9 >= 60)
					{
						num12 = 403;
						num22 = 403;
						goto IL_7678;
					}
					num12 = 726;
					num22 = 726;
					goto IL_766b;
					IL_760e:
					num33--;
					num12 = 745;
					num22 = 745;
					goto IL_780d;
					IL_762b:
					if (num11 != 806133968)
					{
						num12 = 439;
						num22 = 439;
						goto IL_7a3e;
					}
					num12 = 172;
					num22 = 172;
					goto IL_68a5;
					IL_766b:
					text7 = "4";
					goto IL_7947;
					IL_7678:
					num12 = 462;
					num22 = 462;
					goto IL_7688;
					IL_7688:
					if (num9 >= 60)
					{
						num12 = 843;
						num22 = 843;
						goto IL_76d8;
					}
					goto IL_7758;
					IL_76b5:
					if (text12 != null)
					{
						num12 = 21;
						num22 = 21;
						goto IL_7732;
					}
					goto IL_780d;
					IL_76d8:
					num12 = 221;
					num22 = 221;
					goto IL_76e8;
					IL_76e8:
					if (num9 >= 65)
					{
						num12 = 684;
						num22 = 684;
						goto IL_7758;
					}
					num12 = 754;
					num22 = 754;
					goto IL_774b;
					IL_771f:
					num12 = 705;
					num22 = 705;
					goto IL_780d;
					IL_7732:
					num11 = Class3.smethod_0(text12);
					num12 = 629;
					num22 = 629;
					goto IL_778f;
					IL_774b:
					text7 = "5";
					goto IL_7947;
					IL_7758:
					num12 = 83;
					num22 = 83;
					goto IL_7762;
					IL_7762:
					if (num9 >= 65)
					{
						num12 = 447;
						num22 = 447;
						goto IL_77c6;
					}
					goto IL_7849;
					IL_778f:
					if (num11 <= 822911587)
					{
						num12 = 340;
						num22 = 340;
						goto IL_782c;
					}
					num12 = 86;
					num22 = 86;
					goto IL_7289;
					IL_77c6:
					num12 = 696;
					num22 = 696;
					goto IL_77d6;
					IL_77d6:
					if (num9 >= 100)
					{
						num12 = 885;
						num22 = 885;
						goto IL_7849;
					}
					num12 = 761;
					num22 = 761;
					goto IL_783c;
					IL_780d:
					result = int.Parse(text12) * 100000 + num33;
					num12 = 102;
					num22 = 102;
					break;
					IL_782c:
					num12 = 845;
					num22 = 845;
					goto IL_7886;
					IL_783c:
					text7 = "7";
					goto IL_7947;
					IL_7849:
					num12 = 247;
					num22 = 247;
					goto IL_7859;
					IL_7859:
					if (num9 >= 100)
					{
						num12 = 170;
						num22 = 170;
						goto IL_78c6;
					}
					goto IL_792d;
					IL_7886:
					if (num11 != 468396612)
					{
						num12 = 818;
						num22 = 818;
						goto IL_798d;
					}
					num12 = 746;
					num22 = 746;
					goto IL_6e16;
					IL_78c6:
					num12 = 784;
					num22 = 784;
					goto IL_78d6;
					IL_78d6:
					if (num9 < 110)
					{
						num12 = 147;
						num22 = 147;
						goto IL_7913;
					}
					goto IL_792d;
					IL_78fd:
					num33 = 1;
					num12 = 437;
					num22 = 437;
					goto IL_780d;
					IL_7913:
					num12 = 553;
					num22 = 553;
					goto IL_7923;
					IL_7923:
					text7 = "8";
					goto IL_7947;
					IL_792d:
					num12 = 607;
					num22 = 607;
					goto IL_793d;
					IL_793d:
					text7 = "10";
					goto IL_7947;
					IL_7947:
					text12 = text7;
					num12 = 310;
					num22 = 310;
					goto IL_795b;
					IL_795b:
					if (int_1 != 1)
					{
						num12 = 33;
						num22 = 33;
						goto IL_79a0;
					}
					num12 = 837;
					num22 = 837;
					goto IL_76b5;
					IL_798d:
					num12 = 201;
					num22 = 201;
					goto IL_762b;
					IL_79a0:
					num12 = 675;
					num22 = 675;
					goto IL_79b0;
					IL_79b0:
					if ((uint)(int_1 - 2) <= 4u)
					{
						num12 = 338;
						num22 = 338;
						goto IL_7a0b;
					}
					goto IL_780d;
					IL_79dd:
					if (num33 % 2 != 0)
					{
						num12 = 904;
						num22 = 904;
						goto IL_6e66;
					}
					goto IL_780d;
					IL_7a0b:
					num12 = 309;
					num22 = 309;
					goto IL_7a1b;
					IL_7a1b:
					if (text12 != null)
					{
						num12 = 29;
						num22 = 29;
						goto IL_7a4e;
					}
					goto IL_780d;
					IL_7a3e:
					num12 = 382;
					num22 = 382;
					goto IL_7a9e;
					IL_7a4e:
					num7 = Class3.smethod_0(text12);
					num12 = 105;
					num22 = 105;
					goto IL_7a61;
					IL_7a61:
					if (num7 <= 822911587)
					{
						num12 = 139;
						num22 = 139;
						goto IL_7adb;
					}
					num12 = 861;
					num22 = 861;
					goto IL_69a7;
					IL_7a9e:
					if (num11 != 822911587)
					{
						num12 = 719;
						num22 = 719;
						goto IL_7b22;
					}
					num12 = 773;
					num22 = 773;
					goto IL_7b7c;
					IL_7adb:
					num12 = 108;
					num22 = 108;
					goto IL_7ae5;
					IL_7ae5:
					if (num7 != 468396612)
					{
						num12 = 832;
						num22 = 832;
						goto IL_7b2f;
					}
					num12 = 586;
					num22 = 586;
					goto IL_683b;
					IL_7b22:
					num12 = 26;
					num22 = 26;
					goto IL_780d;
					IL_7b2f:
					num12 = 463;
					num22 = 463;
					goto IL_7b3f;
					IL_7b3f:
					if (num7 != 806133968)
					{
						num12 = 132;
						num22 = 132;
						goto IL_7ba9;
					}
					num12 = 256;
					num22 = 256;
					goto IL_66ca;
					IL_7b7c:
					if (text12 == "4")
					{
						num12 = 96;
						num22 = 96;
						goto IL_63b2;
					}
					goto IL_780d;
					IL_7ba9:
					num12 = 325;
					num22 = 325;
					goto IL_7bb9;
					IL_7bb9:
					if (num7 != 822911587)
					{
						num12 = 40;
						num22 = 40;
						goto IL_63fb;
					}
					num12 = 316;
					num22 = 316;
					goto IL_644d;
					continue;
					end_IL_7bf6:
					break;
				}
				return result;
			}
			catch
			{
				return 1;
			}
		}
	}
}
