using LuaInterface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace RxjhServer
{
	public class ScriptClass
	{
		public Dictionary<int, LuaFunction> 任务事件列表 = new Dictionary<int, LuaFunction>();

		public Dictionary<int, LuaFunction> 物品兑换事件列表 = new Dictionary<int, LuaFunction>();

		public Dictionary<int, LuaFunction> 打开物品事件列表 = new Dictionary<int, LuaFunction>();

		public Dictionary<int, LuaFunction> 怪物死亡事件列表 = new Dictionary<int, LuaFunction>();

		public string 脚本目录 = "script";

		public LuaFunction 怪物死亡事件;

		public LuaFunction 打开物品事件;

		public LuaFunction 物品兑换事件;

		public Lua pLuaVM;

		private string string_0;

		private string string_1;

		private string string_2;

		private string string_3;

		private string string_4;

		private string string_5;

		private string string_6;

		private string string_7;

		private string string_8;

		private string string_9;

		private string string_10;

		private string string_11;

		private string string_12;

		private string string_13;

		private string string_14;

		private string string_15;

		private string string_16;

		private string string_17;

		private string string_18;

		private string string_19;

		private string string_20;

		private string string_21;

		private string string_22;

		private string string_23;

		private string string_24;

		private string string_25;

		private string string_26;

		private string string_27;

		private string string_28;

		private string string_29;

		private string string_30;

		private string string_31;

		private string string_32;

		private string string_33;

		private string string_34;

		private string string_35;

		private string string_36;

		private string string_37;

		private string string_38;

		private string string_39;

		private string string_40;

		private string string_41;

		private string string_42;

		private string string_43;

		private string string_44;

		private string string_45;

		private string string_46;

		private string string_47;

		private string string_48;

		private string string_49;

		private string string_50;

		private string string_51;

		private string string_52;

		private string string_53;

		public ScriptClass()
		{
			注册脚本API();
			脚本目录 = Application.StartupPath + "\\Script";
			GetUrlDirectory(脚本目录);
			Form1.WriteLine(2, "加载脚本完成");
			注册事件();
		}

		public void 注册事件()
		{
			打开物品事件 = pLuaVM.GetFunction("OpenItmeTrigGer");
			怪物死亡事件 = pLuaVM.GetFunction("DestroyMonster");
			物品兑换事件 = pLuaVM.GetFunction("ExchangeItem");
		}

		public void SetUrlFile(string string_54)
		{
			int num;
			num = 12;
			if (Buffer.IsEquals(Path.GetExtension(string_54), ".lua"))
			{
				try
				{
					pLuaVM.DoFile(string_54);
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.Message);
					Form1.WriteLine(2, "加载Lua脚本出错" + ex.Message);
				}
			}
		}

		public void GetUrlDirectory(string string_54)
		{
			string[] array;
			array = null;
			int num;
			num = 0;
			string text;
			text = null;
			if (!Directory.Exists(string_54))
			{
				return;
			}
			string[] files;
			files = Directory.GetFiles(string_54);
			string[] array2;
			array2 = files;
			array = array2;
			for (num = 0; num < array.Length; num++)
			{
				text = array[num];
				try
				{
					SetUrlFile(text);
				}
				catch (Exception value)
				{
					Console.Write(value);
				}
			}
			GetUrlDirectoryS(string_54);
		}

		public void GetUrlDirectoryS(string string_54)
		{
			string[] directories;
			directories = Directory.GetDirectories(string_54);
			string[] array;
			array = directories;
			string[] array2;
			array2 = array;
			string[] array3;
			array3 = array2;
			string[] array4;
			array4 = array3;
			foreach (string string_55 in array4)
			{
				GetUrlDirectory(string_55);
			}
		}

		public void 初始化函数名()
		{
			发送六转技能书(1, 1);
			发送七转技能书(1, 1);
			发送八转技能书(1, 1);
			发送九转技能书(1, 1);
			更新HP_MP_SP(1);
			删除任务物品(1, 1, 1);
			检查任务物品数量(1, 1, 1);
			计算人物基本数据(1);
			学习技能提示(1);
			设置人物元宝(1, 1, 1);
			设置人物会员(1, 1);
			设置人物七彩会员(1, 1);
			设置玩家等级(1, 1);
			物品使用(1, 1, 1);
			删除物品(1, 1, 1);
			得到包裹物品(1, 1);
			学习升天武功书(1, 1, 1);
			初始话已装备物品(1);
			更新经验和历练(1);
			Update_Money_Weight(1);
			更新武功和状态(1);
			新学气功(1, 1);
			人物转职业(1, 1, 1);
			得到包裹空位位置(1);
			得到包裹空位位置组(1, 1);
			Get任务阶段(1, 1);
			GetWorldItme(0);
			GetPlayerThis(1);
			增加物品Script(1, 1, 1, 1);
			得到任务物品(1, 1, 1);
			增加任务物品(1, 1, 1);
			AddItemOptions(1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1);
			任务提示数据发送(1, 1, 1, 1);
			GameMessage(1, "1", 1, "1");
			设置任务数据(1, 1, 1);
			学习技能(1, 1, 1);
			追加状态物品(1, 1, 1, 1, 1, 1);
			发送公告("1", 1);
			得到包裹空位数(1);
			GetPlayer_Name(1);
			GetPlayer_Level(1);
			GetPlayer_Job(1);
			GetPlayer_Zx(1);
			GetPlayer_Job_leve(1);
			GetPlayer_Qigong_Point(1);
			SetPlayer_Money(1, 1);
			GetPlayer_Sex(1);
			GetPlayer_Wx(1);
			SetPlayer_Wx(1, 0);
			GetWorldItme_Level(0);
			GetWorldItme_Zx(0);
			GetWorldItme_Reside1(0);
			GetWorldItme_Job_Level(0);
			SetPlayer_ExpErience(1, 0);
			GetPlayer_ExpErience(1);
		}

		public void 注册脚本API()
		{
			int num;
			num = 14;
			int num2;
			num2 = 0;
			try
			{
				num2 = 1;
				初始化函数名();
				pLuaVM = new Lua();
				num2 = 2;
				pLuaVM.RegisterFunction("SendMissionMsg", this, GetType().GetMethod(string_27));
				num2 = 3;
				pLuaVM.RegisterFunction("SendSysMsg", this, GetType().GetMethod(string_28));
				pLuaVM.RegisterFunction("SendKongfuMsg", this, GetType().GetMethod(string_4));
				pLuaVM.RegisterFunction("SendNoticeMsg", this, GetType().GetMethod(string_35));
				pLuaVM.RegisterFunction("AddQuest", this, GetType().GetMethod(string_29));
				pLuaVM.RegisterFunction("AddMission", this, GetType().GetMethod(string_29));
				pLuaVM.RegisterFunction("AddStKongfu", this, GetType().GetMethod(string_11));
				pLuaVM.RegisterFunction("AddQigong", this, GetType().GetMethod(string_16));
				pLuaVM.RegisterFunction("AddSkill", this, GetType().GetMethod(string_30));
				pLuaVM.RegisterFunction("AddSkillBook6", this, GetType().GetMethod(string_31));
				pLuaVM.RegisterFunction("AddSkillBook7", this, GetType().GetMethod(string_32));
				pLuaVM.RegisterFunction("AddSkillBook8", this, GetType().GetMethod(string_33));
				pLuaVM.RegisterFunction("AddSkillBook9", this, GetType().GetMethod(string_34));
				pLuaVM.RegisterFunction("AddItme", this, GetType().GetMethod(string_23));
				pLuaVM.RegisterFunction("AddItmeProp", this, GetType().GetMethod(string_26));
				pLuaVM.RegisterFunction("DelItme", this, GetType().GetMethod(string_9));
				pLuaVM.RegisterFunction("AddQuestItme", this, GetType().GetMethod(string_25));
				pLuaVM.RegisterFunction("DelQuestItme", this, GetType().GetMethod(string_1));
				pLuaVM.RegisterFunction("GetWorldItme", this, GetType().GetMethod(string_21));
				pLuaVM.RegisterFunction("GetPlayer", this, GetType().GetMethod(string_22));
				pLuaVM.RegisterFunction("GetQuestLevel", this, GetType().GetMethod(string_20));
				pLuaVM.RegisterFunction("GetPackage", this, GetType().GetMethod(string_18));
				pLuaVM.RegisterFunction("GetPackagenum", this, GetType().GetMethod(string_37));
				pLuaVM.RegisterFunction("GetPackages", this, GetType().GetMethod(string_19));
				pLuaVM.RegisterFunction("GetPakItme", this, GetType().GetMethod(string_10));
				pLuaVM.RegisterFunction("GetQuestItme", this, GetType().GetMethod(string_24));
				pLuaVM.RegisterFunction("SetPlayerTransfer", this, GetType().GetMethod(string_17));
				pLuaVM.RegisterFunction("SetQigong", this, GetType().GetMethod(string_16));
				pLuaVM.RegisterFunction("SetPlayerLevel", this, GetType().GetMethod(string_7));
				pLuaVM.RegisterFunction("SetPlayerVIP", this, GetType().GetMethod(string_6));
				pLuaVM.RegisterFunction("SetPlayerRxpiont", this, GetType().GetMethod(string_5));
				pLuaVM.RegisterFunction("UpGongFu", this, GetType().GetMethod(string_15));
				pLuaVM.RegisterFunction("UpMoney", this, GetType().GetMethod(string_14));
				pLuaVM.RegisterFunction("UpExp", this, GetType().GetMethod(string_13));
				pLuaVM.RegisterFunction("UpYzbItme", this, GetType().GetMethod(string_12));
				pLuaVM.RegisterFunction("UpUseItme", this, GetType().GetMethod(string_8));
				pLuaVM.RegisterFunction("CheckQitemNum", this, GetType().GetMethod(string_2));
				pLuaVM.RegisterFunction("UpHpMpSp", this, GetType().GetMethod(string_0));
				pLuaVM.RegisterFunction("UpPlayerBase", this, GetType().GetMethod(string_3));
				pLuaVM.RegisterFunction("AddStateItems", this, GetType().GetMethod(string_36));
				num2 = 3;
				pLuaVM.RegisterFunction("GetPlayer_Name", this, GetType().GetMethod(string_38));
				pLuaVM.RegisterFunction("GetPlayer_Level", this, GetType().GetMethod(string_39));
				pLuaVM.RegisterFunction("GetPlayer_Job", this, GetType().GetMethod(string_40));
				pLuaVM.RegisterFunction("GetPlayer_Zx", this, GetType().GetMethod(string_41));
				pLuaVM.RegisterFunction("GetPlayer_Job_leve", this, GetType().GetMethod(string_42));
				pLuaVM.RegisterFunction("GetPlayer_Qigong_Point", this, GetType().GetMethod(string_43));
				pLuaVM.RegisterFunction("GetPlayer_Sex", this, GetType().GetMethod(string_45));
				pLuaVM.RegisterFunction("SetPlayer_Money", this, GetType().GetMethod(string_44));
				pLuaVM.RegisterFunction("GetPlayer_Wx", this, GetType().GetMethod(string_46));
				pLuaVM.RegisterFunction("SetPlayer_Wx", this, GetType().GetMethod(string_47));
				num2 = 4;
				pLuaVM.RegisterFunction("GetWorldItme_Level", this, GetType().GetMethod(string_48));
				pLuaVM.RegisterFunction("GetWorldItme_Zx", this, GetType().GetMethod(string_49));
				pLuaVM.RegisterFunction("GetWorldItme_Reside1", this, GetType().GetMethod(string_50));
				pLuaVM.RegisterFunction("GetWorldItme_Job_Level", this, GetType().GetMethod(string_51));
				pLuaVM.RegisterFunction("SetPlayer_ExpErience", this, GetType().GetMethod(string_52));
				pLuaVM.RegisterFunction("GetPlayer_ExpErience", this, GetType().GetMethod(string_53));
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, num2 + "|注册脚本API出错-" + ex.Message);
			}
		}

		public int GetWorldItme_Level(int int_0)
		{
			int num;
			num = 3;
			ItmeClass value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 0) ? 2 : 0)
				{
				case 0:
					string_48 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				case 2:
					if (World.Itme.TryGetValue(int_0, out value))
					{
						num = 1;
						num2 = 1;
						break;
					}
					return 0;
				default:
					continue;
				case 1:
					break;
				}
				break;
			}
			return value.FLD_LEVEL;
		}

		public int GetWorldItme_Zx(int int_0)
		{
			int num;
			num = 3;
			ItmeClass value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 0) ? 2 : 0)
				{
				case 0:
					string_49 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				case 2:
					if (World.Itme.TryGetValue(int_0, out value))
					{
						num = 1;
						num2 = 1;
						break;
					}
					return 0;
				default:
					continue;
				case 1:
					break;
				}
				break;
			}
			return value.FLD_ZX;
		}

		public int GetWorldItme_Reside1(int int_0)
		{
			int num;
			num = 3;
			ItmeClass value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 0) ? 2 : 0)
				{
				case 0:
					string_50 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				case 2:
					if (World.Itme.TryGetValue(int_0, out value))
					{
						num = 1;
						num2 = 1;
						break;
					}
					return 0;
				default:
					continue;
				case 1:
					break;
				}
				break;
			}
			return value.FLD_RESIDE1;
		}

		public int GetWorldItme_Job_Level(int int_0)
		{
			int num;
			num = 3;
			ItmeClass value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 0) ? 2 : 0)
				{
				case 0:
					string_51 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				case 2:
					if (World.Itme.TryGetValue(int_0, out value))
					{
						num = 1;
						num2 = 1;
						break;
					}
					return 0;
				default:
					continue;
				case 1:
					break;
				}
				break;
			}
			return value.FLD_JOB_LEVEL;
		}

		public void SetPlayer_ExpErience(int int_0, int int_1)
		{
			int num;
			num = 1;
			Players value;
			value = null;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((int_0 == 1) ? 4 : 3)
				{
				case 0:
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						goto case 2;
					}
					return;
				case 2:
					value.Player_ExpErience += int_1;
					num = 0;
					num2 = 0;
					return;
				case 4:
					string_52 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				}
			}
		}

		public int GetPlayer_ExpErience(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 1) ? 2 : 0)
				{
				case 0:
					string_53 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				case 2:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 1;
						num2 = 1;
						break;
					}
					return 0;
				default:
					continue;
				case 1:
					break;
				}
				break;
			}
			return value.Player_ExpErience;
		}

		public void SetPlayer_Wx(int int_0, int int_1)
		{
			int num;
			num = 1;
			Players value;
			value = null;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((int_0 == 1) ? 4 : 3)
				{
				case 0:
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						goto case 2;
					}
					return;
				case 2:
					value.Player_WuXun += int_1;
					num = 0;
					num2 = 0;
					return;
				case 4:
					string_47 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				}
			}
		}

		public int GetPlayer_Wx(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 0)
				{
				case 0:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						break;
					}
					return 0;
				case 1:
					string_46 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				default:
					continue;
				case 2:
					break;
				}
				break;
			}
			return value.Player_WuXun;
		}

		public int GetPlayer_Sex(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 0)
				{
				case 0:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						break;
					}
					return 0;
				case 1:
					string_45 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				default:
					continue;
				case 2:
					break;
				}
				break;
			}
			return value.Player_Sex;
		}

		public string GetPlayer_Name(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 0)
				{
				case 0:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						break;
					}
					return string.Empty;
				case 1:
					string_38 = new StackTrace().GetFrame(0).GetMethod().Name;
					return string.Empty;
				default:
					continue;
				case 2:
					break;
				}
				break;
			}
			return value.UserName;
		}

		public int GetPlayer_Qigong_Point(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 0)
				{
				case 0:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						break;
					}
					return 0;
				case 1:
					string_43 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				default:
					continue;
				case 2:
					break;
				}
				break;
			}
			return value.Player_Qigong_point;
		}

		public void SetPlayer_Money(int int_0, int int_1)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 3)
				{
				case 2:
					return;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						goto case 0;
					}
					return;
				case 0:
					value.Player_Money += int_1;
					num = 2;
					num2 = 2;
					return;
				case 3:
					string_44 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				}
			}
		}

		public int GetPlayer_Level(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 0)
				{
				case 0:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						break;
					}
					return 0;
				case 1:
					string_39 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				default:
					continue;
				case 2:
					break;
				}
				break;
			}
			return value.Player_Level;
		}

		public int GetPlayer_Job(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 0)
				{
				case 0:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						break;
					}
					return 0;
				case 1:
					string_40 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				default:
					continue;
				case 2:
					break;
				}
				break;
			}
			return value.Player_Job;
		}

		public int GetPlayer_Zx(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 0)
				{
				case 0:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						break;
					}
					return 0;
				case 1:
					string_41 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				default:
					continue;
				case 2:
					break;
				}
				break;
			}
			return value.Player_Zx;
		}

		public int GetPlayer_Job_leve(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 0)
				{
				case 0:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 2;
						num2 = 2;
						break;
					}
					return 0;
				case 1:
					string_42 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				default:
					continue;
				case 2:
					break;
				}
				break;
			}
			return value.Player_Job_leve;
		}

		public void 删除任务物品(int int_0, int int_1, int int_2)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 3)
				{
				case 2:
					return;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						goto case 0;
					}
					return;
				case 0:
					value.del任务物品(int_1, int_2);
					num = 2;
					num2 = 2;
					return;
				case 3:
					string_1 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				}
			}
		}

		public void 计算人物基本数据(int int_0)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 3)
				{
				case 2:
					return;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						goto case 0;
					}
					return;
				case 0:
					value.计算人物基本数据();
					num = 2;
					num2 = 2;
					return;
				case 3:
					string_3 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				}
			}
		}

		public void 更新HP_MP_SP(int int_0)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 3)
				{
				case 2:
					return;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						goto case 0;
					}
					return;
				case 0:
					value.更新HP_MP_SP();
					num = 2;
					num2 = 2;
					return;
				case 3:
					string_0 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				}
			}
		}

		public bool 检查任务物品数量(int int_0, int int_1, int int_2)
		{
			int num;
			num = 2;
			Players value;
			value = null;
			int num2;
			num2 = 2;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 3)
				{
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						goto case 0;
					}
					return false;
				case 0:
					return value.检查任务物品数量(int_1, int_2);
				case 3:
					string_2 = new StackTrace().GetFrame(0).GetMethod().Name;
					return false;
				}
			}
		}

		public void 追加状态物品(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5)
		{
			int num;
			num = 5;
			Players value;
			value = null;
			int num2;
			num2 = 5;
			while (true)
			{
				switch ((int_0 == 1) ? 2 : 4)
				{
				case 0:
					return;
				case 2:
					string_36 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 4:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 3;
						num2 = 3;
						goto case 3;
					}
					return;
				case 3:
					num = 1;
					num2 = 1;
					goto case 1;
				case 1:
					if (value.追加状态New列表.Count > 0)
					{
						num = 6;
						num2 = 6;
						break;
					}
					value.Set追加状态物品(int_1, int_2, int_3, int_4);
					value.计算人物装备数据();
					value.更新武功和状态();
					value.物品减去属性数量(int_5, 1);
					num = 0;
					num2 = 0;
					return;
				default:
					continue;
				case 6:
					break;
				}
				break;
			}
			value.新吃药提示();
		}

		public void 学习技能提示(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 2)
				{
				case 4:
					return;
				case 1:
					string_4 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 2:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.学习技能提示();
			num = 4;
			num2 = 4;
		}

		public void 设置人物元宝(int int_0, int int_1, int int_2)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 2)
				{
				case 4:
					return;
				case 1:
					string_5 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 2:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.检察元宝数据(int_1, int_2);
			value.保存元宝数据();
			num = 4;
			num2 = 4;
		}

		public void 设置人物七彩会员(int int_0, int int_1)
		{
			int num;
			num = 11;
			Players value;
			value = null;
			if (World.allConnectedChars.TryGetValue(int_0, out value))
			{
				if (value.FLD_QCVIP == 0)
				{
					DateTime now;
					now = DateTime.Now;
					now = DateTime.Now.AddDays(int_1);
					value.FLD_QCVIP = 1;
					value.FLD_QCVIPTIM = now;
					value.GameMessage("Chúc mừng bạn đã nhận được " + int_1 + "CAO CẤP VIP！", 9, "GameMessage");
					value.GameMessage("Thời gian hết hạn của tất cả tám xổ số của bạn là :" + value.FLD_QCVIPTIM.ToString("yyyy年MM月dd日 hh时mm分"), 9, "GameMessage");
				}
				else
				{
					DateTime now2;
					now2 = DateTime.Now;
					DateTime now3;
					now3 = DateTime.Now;
					DateTime dateTime5;
					dateTime5 = (value.FLD_QCVIPTIM = now3.AddDays(int_1));
					DateTime dateTime2;
					dateTime2 = dateTime5;
					DateTime dateTime3;
					dateTime3 = dateTime2;
					value.GameMessage("Thời gian hết hạn VIP tám màu của bạn là:" + value.FLD_QCVIPTIM.ToString("yyyy年MM月dd日 hh时mm分"), 9, "GameMessage");
				}
				value.保存八彩会员数据();
			}
		}

		public void 设置人物会员(int int_0, int int_1)
		{
			DateTime dateTime;
			dateTime = default(DateTime);
			Players value;
			value = null;
			DateTime dateTime2;
			dateTime2 = default(DateTime);
			if (int_0 == 1)
			{
				string_6 = new StackTrace().GetFrame(0).GetMethod().Name;
			}
			else if (World.allConnectedChars.TryGetValue(int_0, out value))
			{
				dateTime = value.FLD_VIPTIM;
				DateTime dateTime3;
				dateTime3 = ((!(dateTime < DateTime.Now)) ? dateTime.AddMonths(int_1) : DateTime.Now.AddMonths(int_1));
				DateTime fLD_VIPTIM;
				fLD_VIPTIM = dateTime3;
				value.FLD_VIP = 1;
				value.FLD_VIPTIM = fLD_VIPTIM;
				value.保存会员数据();
			}
		}

		public void 设置玩家等级(int int_0, int int_1)
		{
			int num;
			num = 2;
			Players value;
			value = null;
			int num2;
			num2 = 2;
			while (true)
			{
				switch ((int_0 != 1) ? 4 : 0)
				{
				case 3:
					return;
				case 0:
					string_7 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 4:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 1;
						num2 = 1;
						break;
					}
					return;
				default:
					continue;
				case 1:
					break;
				}
				break;
			}
			value.Player_Level = int_1;
			value.计算人物基本数据3();
			value.更新经验和历练();
			value.Update_Money_Weight();
			value.保存人物数据存储过程();
			value.保存WareHouse存储过程();
			value.保存综合仓库存储过程();
			value.保存帮派数据();
			num = 3;
			num2 = 3;
		}

		public void 物品使用(int int_0, int int_1, int int_2)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 4)
				{
				case 2:
					return;
				case 1:
					string_8 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 4:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.物品使用(1, int_1, int_2);
			num = 2;
			num2 = 2;
		}

		public void 删除物品(int int_0, int int_1, int int_2)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 4)
				{
				case 2:
					return;
				case 1:
					string_9 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 4:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.减去物品(int_1, int_2);
			num = 2;
			num2 = 2;
		}

		public int 得到包裹物品(int int_0, int int_1)
		{
			int num;
			num = 0;
			Players value;
			value = null;
			if (int_0 == 1)
			{
				string_10 = new StackTrace().GetFrame(0).GetMethod().Name;
				return 0;
			}
			if (World.allConnectedChars.TryGetValue(int_0, out value))
			{
				for (num = 0; num < 36; num++)
				{
					if (Buffer.ToInt32(value.Item_In_Bag[num].物品ID, 0) == int_1)
					{
						return num;
					}
				}
			}
			return -1;
		}

		public void 学习升天武功书(int int_0, int int_1, int int_2)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 4)
				{
				case 2:
					return;
				case 1:
					string_11 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 4:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			武功类.学习武功书(value, int_1, int_2);
			num = 2;
			num2 = 2;
		}

		public void 初始话已装备物品(int int_0)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 4)
				{
				case 2:
					return;
				case 1:
					string_12 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 4:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.Initialize_Equip_Item();
			num = 2;
			num2 = 2;
		}

		public void 更新经验和历练(int int_0)
		{
			int num;
			num = 1;
			Players value;
			value = null;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((int_0 != 1) ? 3 : 0)
				{
				case 2:
					return;
				case 0:
					string_13 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.更新经验和历练();
			num = 2;
			num2 = 2;
		}

		public void Update_Money_Weight(int int_0)
		{
			int num;
			num = 1;
			Players value;
			value = null;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((int_0 != 1) ? 3 : 0)
				{
				case 2:
					return;
				case 0:
					string_14 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.Update_Money_Weight();
			num = 2;
			num2 = 2;
		}

		public void 更新武功和状态(int int_0)
		{
			int num;
			num = 1;
			Players value;
			value = null;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((int_0 != 1) ? 3 : 0)
				{
				case 2:
					return;
				case 0:
					string_15 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.更新武功和状态();
			num = 2;
			num2 = 2;
		}

		public void 新学气功(int int_0, int int_1)
		{
			int num;
			num = 1;
			Players value;
			value = null;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((int_0 != 1) ? 3 : 0)
				{
				case 2:
					return;
				case 0:
					string_16 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.新学气功(int_1, 0);
			num = 2;
			num2 = 2;
		}

		public void 人物转职业(int int_0, int int_1, int int_2)
		{
			int num;
			num = 1;
			Players value;
			value = null;
			int num2;
			num2 = 1;
			while (true)
			{
				switch ((int_0 != 1) ? 3 : 0)
				{
				case 2:
					return;
				case 0:
					string_17 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.人物转职业(int_1, int_2);
			num = 2;
			num2 = 2;
		}

		public int 得到包裹空位位置(int int_0)
		{
			int num;
			num = 0;
			Players value;
			value = null;
			int num2;
			num2 = 0;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 2)
				{
				case 1:
					string_18 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				case 2:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 3;
						num2 = 3;
						break;
					}
					return -1;
				default:
					continue;
				case 3:
					break;
				}
				break;
			}
			return value.得到包裹空位位置();
		}

		public int 得到包裹空位数(int int_0)
		{
			int num;
			num = 0;
			Players value;
			value = null;
			int num2;
			num2 = 0;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 2)
				{
				case 1:
					string_37 = new StackTrace().GetFrame(0).GetMethod().Name;
					return -1;
				case 2:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 3;
						num2 = 3;
						break;
					}
					return -1;
				default:
					continue;
				case 3:
					break;
				}
				break;
			}
			return value.得到包裹空位数();
		}

		public List<int> 得到包裹空位位置组(int int_0, int int_1)
		{
			int num;
			num = 0;
			Players value;
			value = null;
			int num2;
			num2 = 0;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 2)
				{
				case 1:
					string_19 = new StackTrace().GetFrame(0).GetMethod().Name;
					return null;
				case 2:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 3;
						num2 = 3;
						break;
					}
					return new List<int>();
				default:
					continue;
				case 3:
					break;
				}
				break;
			}
			return value.得到包裹空位位置组(int_1);
		}

		public int Get任务阶段(int int_0, int int_1)
		{
			int num;
			num = 0;
			Players value;
			value = null;
			int num2;
			num2 = 0;
			while (true)
			{
				switch ((int_0 == 1) ? 1 : 2)
				{
				case 1:
					string_20 = new StackTrace().GetFrame(0).GetMethod().Name;
					return 0;
				case 2:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 3;
						num2 = 3;
						break;
					}
					return 0;
				default:
					continue;
				case 3:
					break;
				}
				break;
			}
			return value.Get任务阶段(int_1);
		}

		public ItmeClass GetWorldItme(int int_0)
		{
			int num;
			num = 0;
			ItmeClass value;
			value = null;
			int num2;
			num2 = 0;
			while (true)
			{
				switch ((int_0 == 0) ? 1 : 2)
				{
				case 1:
					string_21 = new StackTrace().GetFrame(0).GetMethod().Name;
					return null;
				case 2:
					if (World.Itme.TryGetValue(int_0, out value))
					{
						num = 3;
						num2 = 3;
						break;
					}
					return null;
				default:
					continue;
				case 3:
					break;
				}
				break;
			}
			return value;
		}

		public Players GetPlayerThis(int int_0)
		{
			int num;
			num = 2;
			Players value;
			value = null;
			int num2;
			num2 = 2;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 0)
				{
				case 0:
					string_22 = new StackTrace().GetFrame(0).GetMethod().Name;
					return null;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 3;
						num2 = 3;
						break;
					}
					return null;
				default:
					continue;
				case 3:
					break;
				}
				break;
			}
			return value;
		}

		public void 增加物品Script(int int_0, int int_1, int int_2, int int_3)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 2)
				{
				case 0:
					return;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				case 2:
					string_23 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.增加物品Script(int_1, int_2, int_3);
			num = 0;
			num2 = 0;
		}

		public bool 得到任务物品(int int_0, int int_1, int int_2)
		{
			int num;
			num = 2;
			Players value;
			value = null;
			int num2;
			num2 = 2;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 0)
				{
				case 0:
					string_24 = new StackTrace().GetFrame(0).GetMethod().Name;
					return false;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 3;
						num2 = 3;
						break;
					}
					return false;
				default:
					continue;
				case 3:
					break;
				}
				break;
			}
			return value.得到任务物品(int_1, int_2);
		}

		public void 增加任务物品(int int_0, int int_1, int int_2)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 2)
				{
				case 0:
					return;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				case 2:
					string_25 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.设置任务物品(int_1, int_2);
			num = 0;
			num2 = 0;
		}

		public void AddItemOptions(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7, int int_8, int int_9, int int_10, int int_11, int int_12, int int_13)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 2)
				{
				case 0:
					return;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				case 2:
					string_26 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.AddItemOptions(int_1, int_2, int_3, int_4, int_5, int_6, int_7, int_8, int_9, int_10, int_11, int_12, int_13);
			num = 0;
			num2 = 0;
		}

		public void 任务提示数据发送(int int_0, int int_1, int int_2, int int_3)
		{
			int num;
			num = 3;
			Players value;
			value = null;
			int num2;
			num2 = 3;
			while (true)
			{
				switch ((int_0 != 1) ? 1 : 2)
				{
				case 0:
					return;
				case 1:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 4;
						num2 = 4;
						break;
					}
					return;
				case 2:
					string_27 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				default:
					continue;
				case 4:
					break;
				}
				break;
			}
			value.任务提示数据发送(int_1, int_2, int_3);
			num = 0;
			num2 = 0;
		}

		public void GameMessage(int int_0, string string_54, int int_1, string string_55)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 == 1) ? 2 : 3)
				{
				case 1:
					return;
				case 2:
					string_28 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.GameMessage(string_54, int_1, string_55);
			num = 1;
			num2 = 1;
		}

		public void 设置任务数据(int int_0, int int_1, int int_2)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 == 1) ? 2 : 3)
				{
				case 1:
					return;
				case 2:
					string_29 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.设置任务数据(int_1, int_2);
			num = 1;
			num2 = 1;
		}

		public void 学习技能(int int_0, int int_1, int int_2)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 == 1) ? 2 : 3)
				{
				case 1:
					return;
				case 2:
					string_30 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.学习技能(int_1, int_2);
			num = 1;
			num2 = 1;
		}

		public void 发送六转技能书(int int_0, int int_1)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 == 1) ? 2 : 3)
				{
				case 1:
					return;
				case 2:
					string_31 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.发送六转技能书(int_1);
			num = 1;
			num2 = 1;
		}

		public void 发送七转技能书(int int_0, int int_1)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 == 1) ? 2 : 3)
				{
				case 1:
					return;
				case 2:
					string_32 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.发送七转技能书(int_1);
			num = 1;
			num2 = 1;
		}

		public void 发送八转技能书(int int_0, int int_1)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 == 1) ? 2 : 3)
				{
				case 1:
					return;
				case 2:
					string_33 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.发送八转技能书(int_1);
			num = 1;
			num2 = 1;
		}

		public void 发送九转技能书(int int_0, int int_1)
		{
			int num;
			num = 4;
			Players value;
			value = null;
			int num2;
			num2 = 4;
			while (true)
			{
				switch ((int_0 == 1) ? 2 : 3)
				{
				case 1:
					return;
				case 2:
					string_34 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 3:
					if (World.allConnectedChars.TryGetValue(int_0, out value))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			value.发送九转技能书(int_1);
			num = 1;
			num2 = 1;
		}

		public void 发送公告(string string_54, int int_0)
		{
			int num;
			num = 17;
			int num2;
			num2 = 0;
			Players players;
			players = null;
			while (true)
			{
				int num5;
				switch (num2)
				{
				default:
					num5 = ((!(string_54 == "1")) ? 1 : 2);
					break;
				case 2:
					string_35 = new StackTrace().GetFrame(0).GetMethod().Name;
					return;
				case 1:
					try
					{
						IEnumerator<Players> enumerator;
						enumerator = World.allConnectedChars.Values.GetEnumerator();
						try
						{
							num2 = 8;
							while (true)
							{
								num2 = 4;
								if (!enumerator.MoveNext())
								{
									break;
								}
								players = enumerator.Current;
								num2 = 9;
								if (players != null)
								{
									num2 = 7;
									num2 = 5;
									switch (int_0)
									{
									default:
										num2 = 1;
										num2 = 2;
										break;
									case 0:
										players.THONG_BA0_HE_THONG_Gg(string_54);
										num2 = 0;
										break;
									case 1:
										players.THONG_BA0_CHUYEN_KHAI_HE_THONG(string_54);
										num2 = 6;
										break;
									case 2:
										players.GameMessage(string_54, 10, "tin nhăn hệ thông ");
										num2 = 11;
										break;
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
						Form1.WriteLine(1, "发送公告出错：" + ex.Message);
					}
					return;
				}
				int num3;
				num3 = num5;
				int num4;
				num4 = num3;
				num2 = num4;
			}
		}
	}
}
