using RxjhServer.DbClss;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
	public class GMGJ : Form
	{
		private string _username;

		private string _Player_Level;

		private string _Player_Job;

		private string _Player_Zx;

		private string _Player_Job_leve;

		private string _转生次数;

		private string _Player_Sex;

		private string _人物经验;

		private IContainer components;

		private GroupBox groupBox1;

		private Button button1;

		private TextBox textBox1;

		private Label label4;

		private Label label3;

		private Label label2;

		private Label label1;

		private ComboBox comboBox12;

		private ComboBox comboBox11;

		private ListBox listBox3;

		private StatusStrip statusStrip1;

		private ToolStripStatusLabel toolStripStatusLabel1;

		private ToolStripStatusLabel tishi;

		private Label label5;

		private ComboBox comboBox19;

		private TextBox textBox68;

		private TextBox textBox67;

		private TextBox textBox66;

		private TextBox textBox65;

		private TextBox textBox64;

		private TextBox textBox63;

		private ComboBox comboBox18;

		private ComboBox comboBox17;

		private ComboBox comboBox16;

		private ComboBox comboBox15;

		private ComboBox comboBox14;

		private ComboBox comboBox13;

		private Label label46;

		private Label label45;

		private Label label44;

		private Label label43;

		private Label label42;

		private Label label41;

		private Label label7;

		private GroupBox groupBox2;

		private Button button2;

		private Label label9;

		private TextBox textBox2;

		private Button button5;

		private Button button4;

		private Button button3;

		private Button button6;

		private Label label13;

		private Label label12;

		private Label label11;

		private Label label10;

		private Label label8;

		private Button button11;

		private Button button10;

		private Button button9;

		private Button button8;

		private Button button7;

		private TextBox textBox7;

		private TextBox textBox6;

		private TextBox textBox5;

		private TextBox textBox4;

		private Button button13;

		private Button button12;

		private Label label14;

		private Button button18;

		private Button button17;

		private Button button16;

		private Button button15;

		private Button button14;

		private TextBox textBox3;

		private Button button19;

		private TextBox textBox8;

		private Label label6;

		private Button button20;

		private Button button32;

		private Button button31;

		private Button button30;

		private Button button29;

		private Button button28;

		private Button button27;

		private Button button26;

		private Button button25;

		private Button button24;

		private Button button23;

		private Button button22;

		private Button button21;

		private Button button34;

		private Button button33;

		private Button button35;

		private TextBox textBox9;

		private Label label15;

		private TextBox textBox10;

		private Label label16;

		private ComboBox comboBox1;

		private Button button37;

		private Button button36;

		private Button button40;

		private Button button39;

		private Button button38;

		private TextBox textBox14;

		private Label label20;

		private TextBox textBox12;

		private Label label18;

		private TextBox textBox11;

		private Label label17;

		private Button button41;

		private TextBox textBox13;

		private Label label21;

		private Label label19;

		public string username
		{
			get
			{
				return _username;
			}
			set
			{
				_username = value;
			}
		}

		public string Player_Level
		{
			get
			{
				return _Player_Level;
			}
			set
			{
				_Player_Level = value;
			}
		}

		public string Player_Job
		{
			get
			{
				return _Player_Job;
			}
			set
			{
				_Player_Job = value;
			}
		}

		public string Player_Zx
		{
			get
			{
				return _Player_Zx;
			}
			set
			{
				_Player_Zx = value;
			}
		}

		public string Player_Job_leve
		{
			get
			{
				return _Player_Job_leve;
			}
			set
			{
				_Player_Job_leve = value;
			}
		}

		public string 转生次数
		{
			get
			{
				return _转生次数;
			}
			set
			{
				_转生次数 = value;
			}
		}

		public string Player_Sex
		{
			get
			{
				return _Player_Sex;
			}
			set
			{
				_Player_Sex = value;
			}
		}

		public string 人物经验
		{
			get
			{
				return _人物经验;
			}
			set
			{
				_人物经验 = value;
			}
		}

		public GMGJ()
		{
			InitializeComponent();
			textBox1.Text = username;
			textBox6.Text = Player_Level;
			textBox8.Text = Player_Job;
			textBox4.Text = Player_Zx;
			textBox5.Text = Player_Job_leve;
			textBox7.Text = 转生次数;
			textBox3.Text = Player_Sex;
			textBox9.Text = 人物经验;
			tishi.Text = "请认真仔细填写，确认后即可生效！";
			comboBox13.Text = "无";
			comboBox14.Text = "无";
			comboBox15.Text = "无";
			comboBox16.Text = "无";
			comboBox17.Text = "无";
			comboBox18.Text = "无";
			comboBox1.Text = "无";
			comboBox19.Text = "不绑";
		}

		internal static uint ComputeStringHash(string string_0)
		{
			int num;
			num = 0;
			uint num2;
			num2 = 0u;
			if (string_0 != null)
			{
				num2 = 2166136261u;
				for (num = 0; num < string_0.Length; num++)
				{
					num2 = (string_0[num] ^ num2) * 16777619;
				}
			}
			return num2;
		}

		private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num;
			num = 18;
			DataTable dataTable;
			dataTable = null;
			int num2;
			num2 = 0;
			string str;
			str = "";
			string text;
			text = comboBox11.Text;
			switch (ComputeStringHash(text))
			{
			case 564567473u:
				if (text == "召唤书/碎片")
				{
					str = "13";
				}
				break;
			case 161830017u:
				if (text == "门派战甲")
				{
					str = "14";
				}
				break;
			case 806828493u:
				if (text == "其他")
				{
					str = "0";
				}
				break;
			case 785820539u:
				if (text == "灵兽召唤符")
				{
					str = "15";
				}
				break;
			case 963180387u:
				if (text == "武器")
				{
					str = "4";
				}
				break;
			case 867671693u:
				if (text == "衣服")
				{
					str = "1";
				}
				break;
			case 1502406078u:
				if (text == "项链")
				{
					str = "7";
				}
				break;
			case 1136302971u:
				if (text == "石头类")
				{
					str = "16";
				}
				break;
			case 2814081065u:
				if (text == "幸运符")
				{
					str = "18";
				}
				break;
			case 1895148392u:
				if (text == "护手")
				{
					str = "2";
				}
				break;
			case 3322318871u:
				if (text == "耳环")
				{
					str = "8";
				}
				break;
			case 2913798006u:
				if (text == "戒指")
				{
					str = "10";
				}
				break;
			case 3751783993u:
				if (text == "盒子/箱子")
				{
					str = "17";
				}
				break;
			case 3393768302u:
				if (text == "鞋子")
				{
					str = "5";
				}
				break;
			case 4234044133u:
				if (text == "男/女披风")
				{
					str = "12";
				}
				break;
			case 4183737334u:
				if (text == "内甲")
				{
					str = "6";
				}
				break;
			case 3830943581u:
				if (text == "礼包传书卷")
				{
					str = "20";
				}
				break;
			}
			listBox3.Items.Clear();
			comboBox12.Items.Clear();
			string string_;
			string_ = "select * from TBL_XWWL_ITEM where FLD_RESIDE2='" + str + "'";
			dataTable = DBA.GetDBToDataTable(string_, "PublicDb");
			for (num2 = 0; num2 < dataTable.Rows.Count; num2++)
			{
				listBox3.Items.Add(dataTable.Rows[num2]["FLD_NAME"].ToString());
				comboBox12.Items.Add(dataTable.Rows[num2]["FLD_PID"].ToString());
			}
		}

		private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			comboBox12.SelectedIndex = listBox3.SelectedIndex;
		}

		private int 属性选择(string string_0, int int_0)
		{
			int num;
			num = 12;
			try
			{
				int num2;
				num2 = 0;
				switch (ComputeStringHash(string_0))
				{
				case 102301472u:
					if (string_0 == "升级成功率%增加")
					{
						return 90000000 + int_0;
					}
					break;
				case 24680085u:
					if (string_0 == "攻击增加")
					{
						return 10000000 + int_0;
					}
					break;
				case 305418805u:
					if (string_0 == "死亡损失经验减少%")
					{
						return 130000000 + int_0;
					}
					break;
				case 153832798u:
					if (string_0 == "获得金钱%增加")
					{
						return 120000000 + int_0;
					}
					break;
				case 534576806u:
					if (string_0 == "命中率增加")
					{
						return 50000000 + int_0;
					}
					break;
				case 471359986u:
					if (string_0 == "防御增加")
					{
						return 20000000 + int_0;
					}
					break;
				case 930516662u:
					if (string_0 == "武功防御力增加")
					{
						return 110000000 + int_0;
					}
					break;
				case 716775960u:
					if (string_0 == "药品数量")
					{
						return 2000000000 + int_0;
					}
					break;
				case 1059129796u:
					if (string_0 == "精炼蓝红")
					{
						return 2010000000 + int_0;
					}
					break;
				case 1028482369u:
					if (string_0 == "回避率增加")
					{
						return 60000000 + int_0;
					}
					break;
				case 2470182779u:
					if (string_0 == "追加伤害值")
					{
						return 100000000 + int_0;
					}
					break;
				case 1219638054u:
					if (string_0 == "全部气功等级增加")
					{
						return 80000000 + int_0;
					}
					break;
				case 3022657259u:
					if (string_0 == "内功增加")
					{
						return 40000000 + int_0;
					}
					break;
				case 2516347282u:
					if (string_0 == "武功攻击力%增加")
					{
						return 70000000 + int_0;
					}
					break;
				case 3999331455u:
					if (string_0 == "经验值增加%")
					{
						return 150000000 + int_0;
					}
					break;
				case 3321039478u:
					if (string_0 == "精炼追加生命")
					{
						return 1020000000 + int_0;
					}
					break;
				case 3112612463u:
					if (string_0 == "生命增加")
					{
						return 30000000 + int_0;
					}
					break;
				}
				num2 = 0;
				return 0;
			}
			catch
			{
				return 0;
			}
		}

		private void textBox1_MouseClick(object sender, MouseEventArgs e)
		{
			textBox1.Text = username;
		}

		private void textBox3_MouseClick(object sender, MouseEventArgs e)
		{
			textBox3.Text = Player_Sex;
		}

		private void textBox4_MouseClick(object sender, MouseEventArgs e)
		{
			textBox4.Text = Player_Zx;
		}

		private void textBox5_MouseClick(object sender, MouseEventArgs e)
		{
			textBox5.Text = Player_Job_leve;
		}

		private void textBox6_MouseClick(object sender, MouseEventArgs e)
		{
			textBox6.Text = Player_Level;
		}

		private void textBox7_MouseClick(object sender, MouseEventArgs e)
		{
			textBox7.Text = 转生次数;
		}

		private void textBox8_MouseClick(object sender, MouseEventArgs e)
		{
			textBox8.Text = Player_Job;
		}

		private void textBox9_MouseClick(object sender, MouseEventArgs e)
		{
			textBox9.Text = 人物经验;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			int num;
			num = 15;
			string text;
			text = null;
			int num3;
			num3 = 0;
			Players players;
			players = null;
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
			int 绑定;
			绑定 = 0;
			int 进化;
			进化 = 0;
			int 中级附魂;
			中级附魂 = 0;
			int num2;
			num2 = 0;
			switch (comboBox13.Text)
			{
			default:
				num6 = 0;
				break;
			case "药品个数":
				num6 = 2000000000 + int.Parse(textBox63.Text);
				break;
			case "首饰加工":
				num6 = 30000000 + int.Parse(textBox63.Text);
				break;
			case "防具强化":
				num6 = 20000000 + int.Parse(textBox63.Text);
				break;
			case "武器强化":
				num6 = 10000000 + int.Parse(textBox63.Text);
				break;
			}
			num4 = 0;
			num4 = int.Parse(textBox64.Text) * 100;
			switch (comboBox14.Text)
			{
			case "毒":
				num6 += 1000006000 + num4;
				break;
			case "外":
				num6 += 1000005000 + num4;
				break;
			case "内":
				num6 += 1000004000 + num4;
				break;
			case "风":
				num6 += 1000003000 + num4;
				break;
			case "水":
				num6 += 1000002000 + num4;
				break;
			case "火":
				num6 += 1000001000 + num4;
				break;
			}
			num7 = 属性选择(comboBox15.Text, int.Parse(textBox65.Text));
			num8 = 属性选择(comboBox16.Text, int.Parse(textBox66.Text));
			num9 = 属性选择(comboBox17.Text, int.Parse(textBox67.Text));
			num10 = 属性选择(comboBox18.Text, int.Parse(textBox68.Text));
			num2 = 属性选择(comboBox1.Text, int.Parse(textBox10.Text));
			if (comboBox19.Text == "不绑")
			{
				num5 = 0;
			}
			else if (comboBox19.Text == "绑定")
			{
				num5 = 1;
			}
			else if (comboBox19.Text == "进化1")
			{
				进化 = 1;
				num5 = 0;
			}
			else if (comboBox19.Text == "进化2")
			{
				进化 = 2;
				num5 = 0;
			}
			else
			{
				num5 = 0;
			}
			if (comboBox12.Text == string.Empty)
			{
				tishi.Text = "请选择物品ID";
				return;
			}
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				num3 = players.得到包裹空位(players);
				if (num3 == -1)
				{
					tishi.Text = "该玩家没有空位了,请通知玩家清理背包后再尝试";
					return;
				}
				players.AddItemOptions(int.Parse(comboBox12.Text), num3, 1, num6, num7, num8, num9, num10, num2, 中级附魂, 进化, 绑定, num5);
				players.GameMessage("đạt được  " + ItmeClass.得到物品名称(int.Parse(comboBox12.Text)), 10, "Mẹo GM ");
				tishi.Text = "Người chơi đã vuốt thành công vật phẩm vào trình phát ở chế độ nền [" + players.UserName + "]Trong ba lô ";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			int num;
			num = 7;
			int int_;
			int_ = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.检察元宝数据(int_, 1);
				players.保存元宝数据();
				players.GameMessage("đạt được " + int_ + "Thỏi ", 50, "");
				tishi.Text = "玩家后台刷取增加元宝成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.保存元宝数据();
		}

		private void button3_Click(object sender, EventArgs e)
		{
		}

		private void button3_Click_1(object sender, EventArgs e)
		{
			int num;
			num = 12;
			long num2;
			num2 = long.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.Player_Money += num2;
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Nhận tiền tệ trong trò chơi" + num2 + "A", 50, "");
				tishi.Text = "玩家后台刷取增加金币成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			int num;
			num = 16;
			long num2;
			num2 = long.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.人物经验 += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				tishi.Text = "玩家后台刷取增加经验成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
		}

		private void button5_Click(object sender, EventArgs e)
		{
			int num;
			num = 12;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.Player_ExpErience += num2;
				players.更新经验和历练();
				players.保存人物的数据();
				tishi.Text = "Player background brushing increases experience success ";
			}
			else
			{
				tishi.Text = "The player must be online when retrieving item attributes, please check whether the player is online";
			}
			players.更新武功和状态();
			players.更新经验和历练();
			players.保存人物的数据();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			int num;
			num = 9;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.Player_WuXun += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.保存人物的数据();
				players.GameMessage("Nhận Wuxun " + num2, 50, "");
				tishi.Text = "玩家后台刷取增加武勋成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.保存人物的数据();
		}

		private void label12_Click(object sender, EventArgs e)
		{
		}

		private void button12_Click(object sender, EventArgs e)
		{
			int num;
			num = 16;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_攻击 += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.保存人物的数据();
				players.GameMessage("Nhận một cuộc tấn công " + num2, 50, "");
				tishi.Text = "玩家后台刷取增加攻击成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.保存人物的数据();
		}

		private void button13_Click(object sender, EventArgs e)
		{
			int num;
			num = 1;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_防御 += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Đạt được phòng thủ " + num2, 50, "");
				tishi.Text = "玩家后台刷取增加防御成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
		}

		private void button14_Click(object sender, EventArgs e)
		{
			int num;
			num = 10;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_武功防御力 += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Có được võ công phòng thủ " + num2, 50, "");
				tishi.Text = "玩家后台刷取增加武功防御成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
		}

		private void button15_Click(object sender, EventArgs e)
		{
			int num;
			num = 7;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.人物追加最大_HP += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Nhận cuộc sống " + num2, 50, "");
				tishi.Text = "玩家后台刷取增加生命成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button16_Click(object sender, EventArgs e)
		{
			int num;
			num = 18;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.人物追加最大_MP += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Tăng sức mạnh nội tại " + num2, 50, "");
				tishi.Text = "玩家后台刷取增加内功成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button17_Click(object sender, EventArgs e)
		{
			int num;
			num = 13;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_命中 += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Nhận một cú đánh " + num2, 50, "");
				tishi.Text = "玩家后台刷取增加命中成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button18_Click(object sender, EventArgs e)
		{
			int num;
			num = 17;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_回避 += num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Trốn tránh " + num2, 50, "");
				tishi.Text = "玩家后台刷取增加回避成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button19_Click(object sender, EventArgs e)
		{
			int num;
			num = 2;
			int num2;
			num2 = int.Parse(textBox8.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				switch (num2)
				{
				case 1:
					players.Player_Job = 1;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [Kiếm sĩ], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM");
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 2:
					players.Player_Job = 2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [Kiếm sĩ], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 3:
					players.Player_Job = 3;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [xạ thủ], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 4:
					players.Player_Job = 4;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [Cung thủ], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 5:
					players.Player_Job = 5;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công nghề nghiệp thành [Bác sĩ], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 6:
					players.Player_Job = 6;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [Sát thủ], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 7:
					players.Player_Job = 7;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công nghề nghiệp thành [Nhạc sĩ], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 8:
					players.Player_Job = 8;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [Han Feiguan], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 9:
					players.Player_Job = 9;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành Tan Hualing], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 10:
					players.Player_Job = 10;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [Máy ​​bay chiến đấu], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 11:
					players.Player_Job = 11;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [梅 柳 真], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 12:
					players.Player_Job = 12;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã thay đổi thành công lớp học thành [Lu Fenglang], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				case 13:
					players.Player_Job = 13;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Đã đổi thành công lớp học thành [Dung Mộ Nữ Thần], vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取职业修改成功";
					break;
				}
			}
			else
			{
				tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.保存人物的数据();
			players.保存人物数据存储过程();
		}

		private void button7_Click(object sender, EventArgs e)
		{
			int num;
			num = 13;
			int num2;
			num2 = int.Parse(textBox3.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				switch (num2)
				{
				case 2:
					players.Player_Sex = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã thay đổi thành công giới tính thành ：" + num2 + ",Vui lòng lùi lại và bắt đầu lại !", 50, "");
					tishi.Text = "玩家后台刷取性别修改成功";
					break;
				case 1:
					players.Player_Sex = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã thay đổi thành công giới tính thành ：" + num2 + ",Vui lòng lùi lại và bắt đầu lại !", 50, "");
					tishi.Text = "玩家后台刷取性别修改成功";
					break;
				}
			}
			else
			{
				tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
			players.保存人物数据存储过程();
		}

		private void button8_Click(object sender, EventArgs e)
		{
			int num;
			num = 10;
			int num2;
			num2 = 0;
			int num3;
			num3 = int.Parse(textBox4.Text);
			int num4;
			num4 = 1;
			int num5;
			num5 = 2;
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			num2 = 4;
			int num6;
			num6 = 4;
			bool flag;
			flag = true;
			while (true)
			{
				IL_0206:
				if (players != null)
				{
					num2 = 3;
					num6 = 3;
					bool flag2;
					flag2 = true;
					bool flag3;
					flag3 = true;
					while (true)
					{
						num2 = 7;
						num6 = 7;
						while (true)
						{
							switch ((num3 == num4) ? 6 : 0)
							{
							case 3:
								break;
							default:
								num3 = int.Parse(textBox4.Text);
								num4 = 1;
								num5 = 2;
								players = World.FindPlayerByName(textBox1.Text);
								num2 = 4;
								num6 = 4;
								goto IL_0206;
							case 0:
								if (num3 != num5)
								{
									goto end_IL_0206;
								}
								num2 = 5;
								num6 = 5;
								goto case 5;
							case 5:
								players.Player_Zx = num3;
								players.计算人物基本数据3();
								players.更新HP_MP_SP();
								players.更新武功和状态();
								players.更新经验和历练();
								players.Update_Money_Weight();
								players.保存人物的数据();
								players.保存人物数据存储过程();
								players.GameMessage("Đã thay đổi thành công lớp thành [evil / pie ],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
								tishi.Text = "玩家后台刷取正邪修改成功";
								num2 = 1;
								num6 = 1;
								goto end_IL_0206;
							case 6:
								players.Player_Zx = num3;
								players.计算人物基本数据3();
								players.更新HP_MP_SP();
								players.更新武功和状态();
								players.更新经验和历练();
								players.Update_Money_Weight();
								players.保存人物的数据();
								players.保存人物数据存储过程();
								players.GameMessage("Đã sửa đổi thành công nghề thành [zheng / pai ],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
								tishi.Text = "玩家后台刷取正邪修改成功";
								num2 = 2;
								num6 = 2;
								goto end_IL_0206;
							case 7:
								continue;
							case 4:
								goto IL_0206;
							case 1:
							case 2:
							case 8:
								goto end_IL_0206;
							}
							break;
						}
					}
				}
				tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
				num2 = 8;
				num6 = 8;
				break;
				continue;
				end_IL_0206:
				break;
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
			players.保存人物数据存储过程();
		}

		private void button9_Click(object sender, EventArgs e)
		{
			int num;
			num = 13;
			int num2;
			num2 = int.Parse(textBox5.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				switch (num2)
				{
				case 1:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.保存人物的数据();
					players.更新气功();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay ],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 2:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.更新气功();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 3:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.保存人物的数据();
					players.更新气功();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 4:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.更新气功();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 5:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.更新气功();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 6:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.更新气功();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 7:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.更新气功();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 8:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.更新气功();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 9:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.更新气功();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				case 10:
					players.Player_Job_leve = num2;
					players.计算人物基本数据3();
					players.更新HP_MP_SP();
					players.更新武功和状态();
					players.更新经验和历练();
					players.Update_Money_Weight();
					players.更新气功();
					players.保存人物的数据();
					players.保存人物数据存储过程();
					players.GameMessage("Bạn đã sửa đổi thành công thành [" + num2 + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
					tishi.Text = "玩家后台刷取转职修改成功";
					break;
				}
			}
			else
			{
				tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
			players.更新气功();
			players.保存人物数据存储过程();
		}

		private void button10_Click_1(object sender, EventArgs e)
		{
			int num;
			num = 9;
			int player_Level;
			player_Level = int.Parse(textBox6.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.Player_Level = player_Level;
				players.计算人物基本数据3();
				players.人物经验 = 0L;
				players.升级后的提示(1);
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.保存人物数据存储过程();
				players.GameMessage("Bạn đã sửa đổi thành công thành [" + player_Level + "xoay],Vui lòng lùi lại và bắt đầu lại !", 9, "Mẹo GM" );
				tishi.Text = "玩家后台刷取等级修改成功";
			}
			else
			{
				tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.人物经验 = 0L;
			players.升级后的提示(1);
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
			players.保存人物数据存储过程();
			players.更新广播人物数据();
			players.更新气功();
		}

		private void button21_Click(object sender, EventArgs e)
		{
			int num;
			num = 8;
			long num2;
			num2 = long.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.Player_Money -= num2;
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Khấu trừ bởi hệ thốn" + num2 + "Tiền tệ trò chơi ", 50, "");
				tishi.Text = "玩家后台刷取减少金币成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button22_Click(object sender, EventArgs e)
		{
			int num;
			num = 10;
			long num2;
			num2 = long.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.人物经验 -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				tishi.Text = "玩家后台刷取减少经验成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
		}

		private void button23_Click(object sender, EventArgs e)
		{
			int num;
			num = 7;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.Player_ExpErience -= num2;
				players.更新经验和历练();
				players.保存人物的数据();
				players.GameMessage("Khấu trừ bởi hệ thống " + num2 + "Kinh nghiệm ", 50, "");
				tishi.Text = "玩家后台刷取减少历练成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.更新武功和状态();
			players.更新经验和历练();
			players.保存人物的数据();
		}

		private void button24_Click(object sender, EventArgs e)
		{
			int num;
			num = 8;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.Player_WuXun -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.保存人物的数据();
				players.GameMessage("Khấu trừ bởi hệ thống " + num2 + "Wuxun ", 50, "");
				tishi.Text = "玩家后台刷取减少武勋成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.保存人物的数据();
		}

		private void button25_Click(object sender, EventArgs e)
		{
			int num;
			num = 5;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.查百宝阁元宝数();
				players.FLD_RXPIONT -= num2;
				players.保存元宝数据();
				players.GameMessage("Khấu trừ bởi hệ thống " + num2 + "Thỏi ", 50, "");
				tishi.Text = "玩家后台刷取减少元宝成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.保存元宝数据();
		}

		private void button26_Click(object sender, EventArgs e)
		{
			int num;
			num = 15;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_攻击 -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Giảm các cuộc tấn công của hệ thống " + num2, 50, "");
				tishi.Text = "玩家后台刷取减少攻击成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
		}

		private void button27_Click(object sender, EventArgs e)
		{
			int num;
			num = 6;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_防御 -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Giảm khả năng phòng thủ của hệ thống " + num2, 50, "");
				tishi.Text = "玩家后台刷取减少防御成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
		}

		private void button28_Click(object sender, EventArgs e)
		{
			int num;
			num = 9;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_武功防御力 -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Võ công phòng ngự bị hệ thống giảm bớt " + num2, 50, "");
				tishi.Text = "玩家后台刷取减少武功防御成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
		}

		private void button29_Click(object sender, EventArgs e)
		{
			int num;
			num = 3;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.人物追加最大_HP -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Tuổi thọ giảm bởi hệ thống " + num2, 50, "");
				tishi.Text = "玩家后台刷取减少生命成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button30_Click(object sender, EventArgs e)
		{
			int num;
			num = 13;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.人物追加最大_MP -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Hệ thống giảm sức mạnh bên trong " + num2, 50, "");
				tishi.Text = "玩家后台刷取减少内功成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button31_Click(object sender, EventArgs e)
		{
			int num;
			num = 2;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_命中 -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Giảm số lần truy cập của hệ thống " + num2, 50, "");
				tishi.Text = "玩家后台刷取减少命中成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button32_Click(object sender, EventArgs e)
		{
			int num;
			num = 16;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_人物_追加_回避 -= num2;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.GameMessage("Được hệ thống tránh " + num2, 50, "");
				tishi.Text = "玩家后台刷取减少回避成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
		}

		private void button33_Click(object sender, EventArgs e)
		{
			int num;
			num = 8;
			int int_;
			int_ = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.检察元宝积分数据(int_, 1);
				players.保存元宝数据();
				players.GameMessage("đạt được " + int_ + "tích phân ", 50, "");
				tishi.Text = "玩家后台刷取增加元宝成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.保存元宝数据();
		}

		private void button34_Click(object sender, EventArgs e)
		{
			int num;
			num = 14;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_RXPIONTX -= num2;
				players.保存元宝数据();
				players.GameMessage("Khấu trừ bởi hệ thống " + num2 + "tích phân ", 50, "");
				tishi.Text = "玩家后台刷取减少元宝成功";
			}
			else
			{
				tishi.Text = "刷取物品属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.保存元宝数据();
		}

		private void button35_Click(object sender, EventArgs e)
		{
			int num;
			num = 13;
			long 人物经验;
			人物经验 = long.Parse(textBox9.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.人物经验 = 人物经验;
				players.计算人物基本数据3();
				players.更新HP_MP_SP();
				players.更新武功和状态();
				players.更新经验和历练();
				players.Update_Money_Weight();
				players.保存人物的数据();
				players.保存人物数据存储过程();
				players.GameMessage("Tích lũy kinh nghiệm ：" + 人物经验 + ",Vui lòng lùi lại và bắt đầu lại !", 50, "");
				tishi.Text = "玩家后台刷取等级修改成功";
			}
			else
			{
				tishi.Text = "变更职业的时候玩家必须在线,请检查该玩家是否在线状态";
			}
			players.计算人物基本数据3();
			players.更新HP_MP_SP();
			players.更新武功和状态();
			players.更新经验和历练();
			players.Update_Money_Weight();
			players.保存人物的数据();
			players.保存人物数据存储过程();
			players.更新广播人物数据();
			players.更新气功();
		}

		private void button36_Click(object sender, EventArgs e)
		{
			int num;
			num = 15;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_情侣_爱情度 += num2;
				players.保存人物的数据();
				players.GameMessage("Chúc mừng bạn đã đạt được ：" + num2 + "Tình yêu độ ", 50, "");
				tishi.Text = "玩家后台添加爱情度成功";
			}
			else
			{
				tishi.Text = "刷取属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.保存人物的数据();
		}

		private void button37_Click(object sender, EventArgs e)
		{
			int num;
			num = 17;
			int num2;
			num2 = int.Parse(textBox2.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				players.FLD_情侣_爱情度 -= num2;
				players.保存人物的数据();
				players.GameMessage("Bạn được giảm bởi hệ thống ：" + num2 + "Tình yêu độ ", 50, "");
				tishi.Text = "玩家后台减少爱情度成功";
			}
			else
			{
				tishi.Text = "刷取属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.保存人物的数据();
		}

		private void button38_Click(object sender, EventArgs e)
		{
			int num;
			num = 7;
			int num2;
			num2 = int.Parse(textBox11.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				Players value;
				if (World.allConnectedChars.TryGetValue(players.UserSessionID, out value))
				{
					DateTime now;
					now = DateTime.Now;
					now = DateTime.Now.AddDays(num2);
					players.FLD_VIP = 1;
					players.FLD_VIPTIM = now;
					players.GameMessage("Chúc mừng bạn đã nhận được " + num2 + "VIP trong ngày ！", 9, "GameMessage");
					players.GameMessage("Thời gian kết thúc VIP của bạn là :" + players.FLD_VIPTIM.ToString("yyyy年MM月dd日 hh时mm分"), 9, "GameMessage");
					players.GameMessage("Nếu gia hạn thành công, thời gian kết thúc VIP của bạn là: " + players.FLD_VIPTIM.ToString("yyyy年MM月dd日 hh时mm分"), 9, "GameMessage");
					players.保存人物的数据();
					players.保存会员数据();
				}
				tishi.Text = "玩家后台刷会员成功";
			}
			else
			{
				tishi.Text = "刷取属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.保存会员数据();
			players.保存人物的数据();
		}

		private void button39_Click(object sender, EventArgs e)
		{
			int num;
			num = 16;
			int num2;
			num2 = int.Parse(textBox12.Text);
			Players players;
			players = World.FindPlayerByName(textBox1.Text);
			if (players != null)
			{
				Players value;
				if (World.allConnectedChars.TryGetValue(players.UserSessionID, out value))
				{
					DateTime now;
					now = DateTime.Now;
					now = DateTime.Now.AddDays(num2);
					players.FLD_QCVIP = 1;
					players.FLD_QCVIPTIM = now;
					players.GameMessage("Bạn được thiết lập bởi hệ thống ：" + num2 + "Thành viên Tianbacai !", 50, "");
					players.GameMessage("Thời gian kết thúc VIP tám màu của bạn là :" + players.FLD_QCVIPTIM.ToString("yyyy年MM月dd日 hh时mm分"), 9, "GameMessage");
					players.GameMessage("Nếu gia hạn thành công, thời gian kết thúc VIP tám màu của bạn là :" + players.FLD_QCVIPTIM.ToString("yyyy年MM月dd日 hh时mm分"), 9, "GameMessage");
					players.保存人物的数据();
					players.保存八彩会员数据();
				}
				tishi.Text = "玩家后台刷会员成功";
			}
			else
			{
				tishi.Text = "刷取属性时玩家必须在线,请检查该玩家是否在线状态";
			}
			players.保存八彩会员数据();
			players.保存人物的数据();
		}

		private void button40_Click(object sender, EventArgs e)
		{
		}

		private void button41_Click(object sender, EventArgs e)
		{
		}

		private void button43_Click(object sender, EventArgs e)
		{
		}

		private void button42_Click(object sender, EventArgs e)
		{
		}

		private void GMGJ_Load(object sender, EventArgs e)
		{
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			groupBox1 = new System.Windows.Forms.GroupBox();
			label21 = new System.Windows.Forms.Label();
			groupBox2 = new System.Windows.Forms.GroupBox();
			button37 = new System.Windows.Forms.Button();
			button36 = new System.Windows.Forms.Button();
			button34 = new System.Windows.Forms.Button();
			button33 = new System.Windows.Forms.Button();
			button32 = new System.Windows.Forms.Button();
			button31 = new System.Windows.Forms.Button();
			button30 = new System.Windows.Forms.Button();
			button29 = new System.Windows.Forms.Button();
			button28 = new System.Windows.Forms.Button();
			button27 = new System.Windows.Forms.Button();
			button26 = new System.Windows.Forms.Button();
			button25 = new System.Windows.Forms.Button();
			button24 = new System.Windows.Forms.Button();
			button23 = new System.Windows.Forms.Button();
			button22 = new System.Windows.Forms.Button();
			button21 = new System.Windows.Forms.Button();
			button18 = new System.Windows.Forms.Button();
			button17 = new System.Windows.Forms.Button();
			button16 = new System.Windows.Forms.Button();
			button15 = new System.Windows.Forms.Button();
			button14 = new System.Windows.Forms.Button();
			button13 = new System.Windows.Forms.Button();
			button12 = new System.Windows.Forms.Button();
			button6 = new System.Windows.Forms.Button();
			button5 = new System.Windows.Forms.Button();
			button4 = new System.Windows.Forms.Button();
			button3 = new System.Windows.Forms.Button();
			label9 = new System.Windows.Forms.Label();
			textBox2 = new System.Windows.Forms.TextBox();
			button2 = new System.Windows.Forms.Button();
			button41 = new System.Windows.Forms.Button();
			textBox13 = new System.Windows.Forms.TextBox();
			label19 = new System.Windows.Forms.Label();
			button40 = new System.Windows.Forms.Button();
			button39 = new System.Windows.Forms.Button();
			button38 = new System.Windows.Forms.Button();
			textBox14 = new System.Windows.Forms.TextBox();
			label20 = new System.Windows.Forms.Label();
			textBox12 = new System.Windows.Forms.TextBox();
			label18 = new System.Windows.Forms.Label();
			textBox11 = new System.Windows.Forms.TextBox();
			label17 = new System.Windows.Forms.Label();
			textBox10 = new System.Windows.Forms.TextBox();
			label16 = new System.Windows.Forms.Label();
			comboBox1 = new System.Windows.Forms.ComboBox();
			textBox9 = new System.Windows.Forms.TextBox();
			label15 = new System.Windows.Forms.Label();
			button35 = new System.Windows.Forms.Button();
			button20 = new System.Windows.Forms.Button();
			button19 = new System.Windows.Forms.Button();
			textBox8 = new System.Windows.Forms.TextBox();
			label6 = new System.Windows.Forms.Label();
			textBox3 = new System.Windows.Forms.TextBox();
			label14 = new System.Windows.Forms.Label();
			button11 = new System.Windows.Forms.Button();
			button10 = new System.Windows.Forms.Button();
			button9 = new System.Windows.Forms.Button();
			button8 = new System.Windows.Forms.Button();
			button7 = new System.Windows.Forms.Button();
			textBox7 = new System.Windows.Forms.TextBox();
			textBox6 = new System.Windows.Forms.TextBox();
			textBox5 = new System.Windows.Forms.TextBox();
			textBox4 = new System.Windows.Forms.TextBox();
			label13 = new System.Windows.Forms.Label();
			label12 = new System.Windows.Forms.Label();
			label11 = new System.Windows.Forms.Label();
			label10 = new System.Windows.Forms.Label();
			label8 = new System.Windows.Forms.Label();
			label7 = new System.Windows.Forms.Label();
			label5 = new System.Windows.Forms.Label();
			comboBox19 = new System.Windows.Forms.ComboBox();
			textBox68 = new System.Windows.Forms.TextBox();
			textBox67 = new System.Windows.Forms.TextBox();
			textBox66 = new System.Windows.Forms.TextBox();
			textBox65 = new System.Windows.Forms.TextBox();
			textBox64 = new System.Windows.Forms.TextBox();
			textBox63 = new System.Windows.Forms.TextBox();
			comboBox18 = new System.Windows.Forms.ComboBox();
			comboBox17 = new System.Windows.Forms.ComboBox();
			comboBox16 = new System.Windows.Forms.ComboBox();
			comboBox15 = new System.Windows.Forms.ComboBox();
			comboBox14 = new System.Windows.Forms.ComboBox();
			comboBox13 = new System.Windows.Forms.ComboBox();
			label46 = new System.Windows.Forms.Label();
			label45 = new System.Windows.Forms.Label();
			label44 = new System.Windows.Forms.Label();
			label43 = new System.Windows.Forms.Label();
			label42 = new System.Windows.Forms.Label();
			label41 = new System.Windows.Forms.Label();
			button1 = new System.Windows.Forms.Button();
			textBox1 = new System.Windows.Forms.TextBox();
			label4 = new System.Windows.Forms.Label();
			label3 = new System.Windows.Forms.Label();
			label2 = new System.Windows.Forms.Label();
			label1 = new System.Windows.Forms.Label();
			comboBox12 = new System.Windows.Forms.ComboBox();
			comboBox11 = new System.Windows.Forms.ComboBox();
			listBox3 = new System.Windows.Forms.ListBox();
			statusStrip1 = new System.Windows.Forms.StatusStrip();
			toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
			tishi = new System.Windows.Forms.ToolStripStatusLabel();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			statusStrip1.SuspendLayout();
			SuspendLayout();
			groupBox1.BackColor = System.Drawing.Color.Silver;
			groupBox1.Controls.Add(label21);
			groupBox1.Controls.Add(groupBox2);
			groupBox1.Controls.Add(button41);
			groupBox1.Controls.Add(textBox13);
			groupBox1.Controls.Add(label19);
			groupBox1.Controls.Add(button40);
			groupBox1.Controls.Add(button39);
			groupBox1.Controls.Add(button38);
			groupBox1.Controls.Add(textBox14);
			groupBox1.Controls.Add(label20);
			groupBox1.Controls.Add(textBox12);
			groupBox1.Controls.Add(label18);
			groupBox1.Controls.Add(textBox11);
			groupBox1.Controls.Add(label17);
			groupBox1.Controls.Add(textBox10);
			groupBox1.Controls.Add(label16);
			groupBox1.Controls.Add(comboBox1);
			groupBox1.Controls.Add(textBox9);
			groupBox1.Controls.Add(label15);
			groupBox1.Controls.Add(button35);
			groupBox1.Controls.Add(button20);
			groupBox1.Controls.Add(button19);
			groupBox1.Controls.Add(textBox8);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(textBox3);
			groupBox1.Controls.Add(label14);
			groupBox1.Controls.Add(button11);
			groupBox1.Controls.Add(button10);
			groupBox1.Controls.Add(button9);
			groupBox1.Controls.Add(button8);
			groupBox1.Controls.Add(button7);
			groupBox1.Controls.Add(textBox7);
			groupBox1.Controls.Add(textBox6);
			groupBox1.Controls.Add(textBox5);
			groupBox1.Controls.Add(textBox4);
			groupBox1.Controls.Add(label13);
			groupBox1.Controls.Add(label12);
			groupBox1.Controls.Add(label11);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(label8);
			groupBox1.Controls.Add(label7);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(comboBox19);
			groupBox1.Controls.Add(textBox68);
			groupBox1.Controls.Add(textBox67);
			groupBox1.Controls.Add(textBox66);
			groupBox1.Controls.Add(textBox65);
			groupBox1.Controls.Add(textBox64);
			groupBox1.Controls.Add(textBox63);
			groupBox1.Controls.Add(comboBox18);
			groupBox1.Controls.Add(comboBox17);
			groupBox1.Controls.Add(comboBox16);
			groupBox1.Controls.Add(comboBox15);
			groupBox1.Controls.Add(comboBox14);
			groupBox1.Controls.Add(comboBox13);
			groupBox1.Controls.Add(label46);
			groupBox1.Controls.Add(label45);
			groupBox1.Controls.Add(label44);
			groupBox1.Controls.Add(label43);
			groupBox1.Controls.Add(label42);
			groupBox1.Controls.Add(label41);
			groupBox1.Controls.Add(button1);
			groupBox1.Controls.Add(textBox1);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(comboBox12);
			groupBox1.Controls.Add(comboBox11);
			groupBox1.Controls.Add(listBox3);
			groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			groupBox1.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			groupBox1.Location = new System.Drawing.Point(24, 12);
			groupBox1.Margin = new System.Windows.Forms.Padding(4);
			groupBox1.Name = "groupBox1";
			groupBox1.Padding = new System.Windows.Forms.Padding(4);
			groupBox1.Size = new System.Drawing.Size(1493, 1065);
			groupBox1.TabIndex = 63;
			groupBox1.TabStop = false;
			groupBox1.Text = "Vật phẩm sửa chữa / Tăng thêm:";
			label21.AutoSize = true;
			label21.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label21.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
			label21.Location = new System.Drawing.Point(51, 449);
			label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label21.Name = "label21";
			label21.Size = new System.Drawing.Size(230, 18);
			label21.TabIndex = 173;
			label21.Text = "角色正邪: 1为正 / 2为邪";
			groupBox2.BackColor = System.Drawing.Color.Silver;
			groupBox2.Controls.Add(button37);
			groupBox2.Controls.Add(button36);
			groupBox2.Controls.Add(button34);
			groupBox2.Controls.Add(button33);
			groupBox2.Controls.Add(button32);
			groupBox2.Controls.Add(button31);
			groupBox2.Controls.Add(button30);
			groupBox2.Controls.Add(button29);
			groupBox2.Controls.Add(button28);
			groupBox2.Controls.Add(button27);
			groupBox2.Controls.Add(button26);
			groupBox2.Controls.Add(button25);
			groupBox2.Controls.Add(button24);
			groupBox2.Controls.Add(button23);
			groupBox2.Controls.Add(button22);
			groupBox2.Controls.Add(button21);
			groupBox2.Controls.Add(button18);
			groupBox2.Controls.Add(button17);
			groupBox2.Controls.Add(button16);
			groupBox2.Controls.Add(button15);
			groupBox2.Controls.Add(button14);
			groupBox2.Controls.Add(button13);
			groupBox2.Controls.Add(button12);
			groupBox2.Controls.Add(button6);
			groupBox2.Controls.Add(button5);
			groupBox2.Controls.Add(button4);
			groupBox2.Controls.Add(button3);
			groupBox2.Controls.Add(label9);
			groupBox2.Controls.Add(textBox2);
			groupBox2.Controls.Add(button2);
			groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			groupBox2.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			groupBox2.ForeColor = System.Drawing.Color.DarkMagenta;
			groupBox2.Location = new System.Drawing.Point(932, 604);
			groupBox2.Margin = new System.Windows.Forms.Padding(4);
			groupBox2.Name = "groupBox2";
			groupBox2.Padding = new System.Windows.Forms.Padding(4);
			groupBox2.Size = new System.Drawing.Size(537, 445);
			groupBox2.TabIndex = 65;
			groupBox2.TabStop = false;
			groupBox2.Text = "属性修改";
			button37.BackColor = System.Drawing.SystemColors.Window;
			button37.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button37.Font = new System.Drawing.Font("SimSun", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button37.ForeColor = System.Drawing.Color.FromArgb(0, 64, 0);
			button37.Location = new System.Drawing.Point(399, 141);
			button37.Margin = new System.Windows.Forms.Padding(4);
			button37.Name = "button37";
			button37.Size = new System.Drawing.Size(119, 40);
			button37.TabIndex = 157;
			button37.Text = "减爱情度";
			button37.UseVisualStyleBackColor = false;
			button37.Click += new System.EventHandler(button37_Click);
			button36.BackColor = System.Drawing.SystemColors.Window;
			button36.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button36.Font = new System.Drawing.Font("SimSun", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button36.ForeColor = System.Drawing.Color.FromArgb(0, 64, 0);
			button36.Location = new System.Drawing.Point(272, 141);
			button36.Margin = new System.Windows.Forms.Padding(4);
			button36.Name = "button36";
			button36.Size = new System.Drawing.Size(119, 40);
			button36.TabIndex = 156;
			button36.Text = "加爱情度";
			button36.UseVisualStyleBackColor = false;
			button36.Click += new System.EventHandler(button36_Click);
			button34.BackColor = System.Drawing.SystemColors.Window;
			button34.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button34.Location = new System.Drawing.Point(399, 93);
			button34.Margin = new System.Windows.Forms.Padding(4);
			button34.Name = "button34";
			button34.Size = new System.Drawing.Size(119, 40);
			button34.TabIndex = 155;
			button34.Text = "减少积分";
			button34.UseVisualStyleBackColor = false;
			button34.Click += new System.EventHandler(button34_Click);
			button33.BackColor = System.Drawing.SystemColors.Window;
			button33.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button33.Location = new System.Drawing.Point(272, 93);
			button33.Margin = new System.Windows.Forms.Padding(4);
			button33.Name = "button33";
			button33.Size = new System.Drawing.Size(119, 40);
			button33.TabIndex = 154;
			button33.Text = "增加积分";
			button33.UseVisualStyleBackColor = false;
			button33.Click += new System.EventHandler(button33_Click);
			button32.BackColor = System.Drawing.SystemColors.Window;
			button32.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button32.ForeColor = System.Drawing.Color.Teal;
			button32.Location = new System.Drawing.Point(399, 331);
			button32.Margin = new System.Windows.Forms.Padding(4);
			button32.Name = "button32";
			button32.Size = new System.Drawing.Size(119, 40);
			button32.TabIndex = 153;
			button32.Text = "减少回避";
			button32.UseVisualStyleBackColor = false;
			button32.Click += new System.EventHandler(button32_Click);
			button31.BackColor = System.Drawing.SystemColors.Window;
			button31.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button31.ForeColor = System.Drawing.Color.FromArgb(64, 64, 0);
			button31.Location = new System.Drawing.Point(145, 331);
			button31.Margin = new System.Windows.Forms.Padding(4);
			button31.Name = "button31";
			button31.Size = new System.Drawing.Size(119, 40);
			button31.TabIndex = 152;
			button31.Text = "减少命中";
			button31.UseVisualStyleBackColor = false;
			button31.Click += new System.EventHandler(button31_Click);
			button30.BackColor = System.Drawing.SystemColors.Window;
			button30.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button30.ForeColor = System.Drawing.Color.MediumSlateBlue;
			button30.Location = new System.Drawing.Point(399, 283);
			button30.Margin = new System.Windows.Forms.Padding(4);
			button30.Name = "button30";
			button30.Size = new System.Drawing.Size(119, 40);
			button30.TabIndex = 151;
			button30.Text = "减少内功";
			button30.UseVisualStyleBackColor = false;
			button30.Click += new System.EventHandler(button30_Click);
			button29.BackColor = System.Drawing.SystemColors.Window;
			button29.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button29.ForeColor = System.Drawing.Color.Red;
			button29.Location = new System.Drawing.Point(145, 283);
			button29.Margin = new System.Windows.Forms.Padding(4);
			button29.Name = "button29";
			button29.Size = new System.Drawing.Size(119, 40);
			button29.TabIndex = 150;
			button29.Text = "减少生命";
			button29.UseVisualStyleBackColor = false;
			button29.Click += new System.EventHandler(button29_Click);
			button28.BackColor = System.Drawing.SystemColors.Window;
			button28.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button28.ForeColor = System.Drawing.Color.FromArgb(0, 192, 0);
			button28.Location = new System.Drawing.Point(399, 379);
			button28.Margin = new System.Windows.Forms.Padding(4);
			button28.Name = "button28";
			button28.Size = new System.Drawing.Size(119, 40);
			button28.TabIndex = 149;
			button28.Text = "减少武防";
			button28.UseVisualStyleBackColor = false;
			button28.Click += new System.EventHandler(button28_Click);
			button27.BackColor = System.Drawing.SystemColors.Window;
			button27.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button27.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			button27.Location = new System.Drawing.Point(399, 189);
			button27.Margin = new System.Windows.Forms.Padding(4);
			button27.Name = "button27";
			button27.Size = new System.Drawing.Size(119, 40);
			button27.TabIndex = 148;
			button27.Text = "减少防御";
			button27.UseVisualStyleBackColor = false;
			button27.Click += new System.EventHandler(button27_Click);
			button26.BackColor = System.Drawing.SystemColors.Window;
			button26.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button26.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			button26.Location = new System.Drawing.Point(145, 189);
			button26.Margin = new System.Windows.Forms.Padding(4);
			button26.Name = "button26";
			button26.Size = new System.Drawing.Size(119, 40);
			button26.TabIndex = 147;
			button26.Text = "减少攻击";
			button26.UseVisualStyleBackColor = false;
			button26.Click += new System.EventHandler(button26_Click);
			button25.BackColor = System.Drawing.SystemColors.Window;
			button25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button25.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button25.ForeColor = System.Drawing.Color.Fuchsia;
			button25.Location = new System.Drawing.Point(145, 93);
			button25.Margin = new System.Windows.Forms.Padding(4);
			button25.Name = "button25";
			button25.Size = new System.Drawing.Size(119, 40);
			button25.TabIndex = 146;
			button25.Text = "减少元宝";
			button25.UseVisualStyleBackColor = false;
			button25.Click += new System.EventHandler(button25_Click);
			button24.BackColor = System.Drawing.SystemColors.Window;
			button24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button24.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
			button24.Location = new System.Drawing.Point(399, 236);
			button24.Margin = new System.Windows.Forms.Padding(4);
			button24.Name = "button24";
			button24.Size = new System.Drawing.Size(119, 40);
			button24.TabIndex = 145;
			button24.Text = "减少武勋";
			button24.UseVisualStyleBackColor = false;
			button24.Click += new System.EventHandler(button24_Click);
			button23.BackColor = System.Drawing.SystemColors.Window;
			button23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button23.ForeColor = System.Drawing.Color.FromArgb(128, 64, 0);
			button23.Location = new System.Drawing.Point(145, 235);
			button23.Margin = new System.Windows.Forms.Padding(4);
			button23.Name = "button23";
			button23.Size = new System.Drawing.Size(119, 40);
			button23.TabIndex = 144;
			button23.Text = "减少历练";
			button23.UseVisualStyleBackColor = false;
			button23.Click += new System.EventHandler(button23_Click);
			button22.BackColor = System.Drawing.SystemColors.Window;
			button22.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button22.ForeColor = System.Drawing.Color.FromArgb(0, 0, 64);
			button22.Location = new System.Drawing.Point(145, 379);
			button22.Margin = new System.Windows.Forms.Padding(4);
			button22.Name = "button22";
			button22.Size = new System.Drawing.Size(119, 40);
			button22.TabIndex = 143;
			button22.Text = "减少经验";
			button22.UseVisualStyleBackColor = false;
			button22.Click += new System.EventHandler(button22_Click);
			button21.BackColor = System.Drawing.SystemColors.Window;
			button21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button21.ForeColor = System.Drawing.Color.FromArgb(128, 64, 0);
			button21.Location = new System.Drawing.Point(145, 141);
			button21.Margin = new System.Windows.Forms.Padding(4);
			button21.Name = "button21";
			button21.Size = new System.Drawing.Size(119, 40);
			button21.TabIndex = 142;
			button21.Text = "减少金币";
			button21.UseVisualStyleBackColor = false;
			button21.Click += new System.EventHandler(button21_Click);
			button18.BackColor = System.Drawing.SystemColors.Window;
			button18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button18.ForeColor = System.Drawing.Color.Teal;
			button18.Location = new System.Drawing.Point(272, 331);
			button18.Margin = new System.Windows.Forms.Padding(4);
			button18.Name = "button18";
			button18.Size = new System.Drawing.Size(119, 40);
			button18.TabIndex = 141;
			button18.Text = "增加回避";
			button18.UseVisualStyleBackColor = false;
			button18.Click += new System.EventHandler(button18_Click);
			button17.BackColor = System.Drawing.SystemColors.Window;
			button17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button17.ForeColor = System.Drawing.Color.FromArgb(64, 64, 0);
			button17.Location = new System.Drawing.Point(19, 331);
			button17.Margin = new System.Windows.Forms.Padding(4);
			button17.Name = "button17";
			button17.Size = new System.Drawing.Size(119, 40);
			button17.TabIndex = 140;
			button17.Text = "增加命中";
			button17.UseVisualStyleBackColor = false;
			button17.Click += new System.EventHandler(button17_Click);
			button16.BackColor = System.Drawing.SystemColors.Window;
			button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button16.ForeColor = System.Drawing.Color.MediumSlateBlue;
			button16.Location = new System.Drawing.Point(272, 283);
			button16.Margin = new System.Windows.Forms.Padding(4);
			button16.Name = "button16";
			button16.Size = new System.Drawing.Size(119, 40);
			button16.TabIndex = 139;
			button16.Text = "增加内功";
			button16.UseVisualStyleBackColor = false;
			button16.Click += new System.EventHandler(button16_Click);
			button15.BackColor = System.Drawing.SystemColors.Window;
			button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button15.ForeColor = System.Drawing.Color.Red;
			button15.Location = new System.Drawing.Point(19, 283);
			button15.Margin = new System.Windows.Forms.Padding(4);
			button15.Name = "button15";
			button15.Size = new System.Drawing.Size(119, 40);
			button15.TabIndex = 138;
			button15.Text = "增加生命";
			button15.UseVisualStyleBackColor = false;
			button15.Click += new System.EventHandler(button15_Click);
			button14.BackColor = System.Drawing.SystemColors.Window;
			button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button14.ForeColor = System.Drawing.Color.FromArgb(0, 192, 0);
			button14.Location = new System.Drawing.Point(272, 379);
			button14.Margin = new System.Windows.Forms.Padding(4);
			button14.Name = "button14";
			button14.Size = new System.Drawing.Size(119, 40);
			button14.TabIndex = 137;
			button14.Text = "增加武防";
			button14.UseVisualStyleBackColor = false;
			button14.Click += new System.EventHandler(button14_Click);
			button13.BackColor = System.Drawing.SystemColors.Window;
			button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button13.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			button13.Location = new System.Drawing.Point(272, 189);
			button13.Margin = new System.Windows.Forms.Padding(4);
			button13.Name = "button13";
			button13.Size = new System.Drawing.Size(119, 40);
			button13.TabIndex = 136;
			button13.Text = "增加防御";
			button13.UseVisualStyleBackColor = false;
			button13.Click += new System.EventHandler(button13_Click);
			button12.BackColor = System.Drawing.SystemColors.Window;
			button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button12.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			button12.Location = new System.Drawing.Point(19, 189);
			button12.Margin = new System.Windows.Forms.Padding(4);
			button12.Name = "button12";
			button12.Size = new System.Drawing.Size(119, 40);
			button12.TabIndex = 135;
			button12.Text = "增加攻击";
			button12.UseVisualStyleBackColor = false;
			button12.Click += new System.EventHandler(button12_Click);
			button6.BackColor = System.Drawing.SystemColors.Window;
			button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button6.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
			button6.Location = new System.Drawing.Point(272, 235);
			button6.Margin = new System.Windows.Forms.Padding(4);
			button6.Name = "button6";
			button6.Size = new System.Drawing.Size(119, 40);
			button6.TabIndex = 134;
			button6.Text = "增加武勋";
			button6.UseVisualStyleBackColor = false;
			button6.Click += new System.EventHandler(button6_Click);
			button5.BackColor = System.Drawing.SystemColors.Window;
			button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button5.ForeColor = System.Drawing.Color.FromArgb(128, 64, 0);
			button5.Location = new System.Drawing.Point(19, 235);
			button5.Margin = new System.Windows.Forms.Padding(4);
			button5.Name = "button5";
			button5.Size = new System.Drawing.Size(119, 40);
			button5.TabIndex = 133;
			button5.Text = "增加历练";
			button5.UseVisualStyleBackColor = false;
			button5.Click += new System.EventHandler(button5_Click);
			button4.BackColor = System.Drawing.SystemColors.Window;
			button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button4.ForeColor = System.Drawing.Color.FromArgb(0, 0, 64);
			button4.Location = new System.Drawing.Point(19, 379);
			button4.Margin = new System.Windows.Forms.Padding(4);
			button4.Name = "button4";
			button4.Size = new System.Drawing.Size(119, 40);
			button4.TabIndex = 132;
			button4.Text = "增加经验";
			button4.UseVisualStyleBackColor = false;
			button4.Click += new System.EventHandler(button4_Click);
			button3.BackColor = System.Drawing.SystemColors.Window;
			button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button3.ForeColor = System.Drawing.Color.FromArgb(128, 64, 0);
			button3.Location = new System.Drawing.Point(19, 141);
			button3.Margin = new System.Windows.Forms.Padding(4);
			button3.Name = "button3";
			button3.Size = new System.Drawing.Size(119, 40);
			button3.TabIndex = 131;
			button3.Text = "增加金币";
			button3.UseVisualStyleBackColor = false;
			button3.Click += new System.EventHandler(button3_Click_1);
			label9.AutoSize = true;
			label9.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			label9.Location = new System.Drawing.Point(73, 40);
			label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label9.Name = "label9";
			label9.Size = new System.Drawing.Size(49, 20);
			label9.TabIndex = 130;
			label9.Text = "Qty:";
			textBox2.BackColor = System.Drawing.SystemColors.Info;
			textBox2.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			textBox2.Location = new System.Drawing.Point(145, 36);
			textBox2.Margin = new System.Windows.Forms.Padding(4);
			textBox2.MaxLength = 68888;
			textBox2.Name = "textBox2";
			textBox2.Size = new System.Drawing.Size(371, 30);
			textBox2.TabIndex = 127;
			button2.BackColor = System.Drawing.SystemColors.Window;
			button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button2.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button2.ForeColor = System.Drawing.Color.Fuchsia;
			button2.Location = new System.Drawing.Point(19, 93);
			button2.Margin = new System.Windows.Forms.Padding(4);
			button2.Name = "button2";
			button2.Size = new System.Drawing.Size(119, 40);
			button2.TabIndex = 126;
			button2.Text = "+ ingot";
			button2.UseVisualStyleBackColor = false;
			button2.Click += new System.EventHandler(button2_Click);
			button41.BackColor = System.Drawing.SystemColors.Window;
			button41.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button41.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button41.ForeColor = System.Drawing.Color.FromArgb(192, 0, 192);
			button41.Location = new System.Drawing.Point(356, 881);
			button41.Margin = new System.Windows.Forms.Padding(4);
			button41.Name = "button41";
			button41.Size = new System.Drawing.Size(168, 40);
			button41.TabIndex = 172;
			button41.Text = "增加五彩";
			button41.UseVisualStyleBackColor = false;
			textBox13.BackColor = System.Drawing.Color.White;
			textBox13.Location = new System.Drawing.Point(167, 885);
			textBox13.Margin = new System.Windows.Forms.Padding(4);
			textBox13.Name = "textBox13";
			textBox13.Size = new System.Drawing.Size(163, 30);
			textBox13.TabIndex = 171;
			label19.AutoSize = true;
			label19.Font = new System.Drawing.Font("SimSun", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label19.ForeColor = System.Drawing.Color.FromArgb(192, 0, 192);
			label19.Location = new System.Drawing.Point(25, 887);
			label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label19.Name = "label19";
			label19.Size = new System.Drawing.Size(123, 24);
			label19.TabIndex = 170;
			label19.Text = "五彩提示:";
			button40.BackColor = System.Drawing.SystemColors.Window;
			button40.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button40.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button40.ForeColor = System.Drawing.Color.Blue;
			button40.Location = new System.Drawing.Point(356, 980);
			button40.Margin = new System.Windows.Forms.Padding(4);
			button40.Name = "button40";
			button40.Size = new System.Drawing.Size(168, 43);
			button40.TabIndex = 163;
			button40.Text = "修改PK等级";
			button40.UseVisualStyleBackColor = false;
			button40.Click += new System.EventHandler(button40_Click);
			button39.BackColor = System.Drawing.SystemColors.Window;
			button39.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button39.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button39.ForeColor = System.Drawing.Color.Lime;
			button39.Location = new System.Drawing.Point(356, 932);
			button39.Margin = new System.Windows.Forms.Padding(4);
			button39.Name = "button39";
			button39.Size = new System.Drawing.Size(168, 40);
			button39.TabIndex = 162;
			button39.Text = "增加八彩";
			button39.UseVisualStyleBackColor = false;
			button38.BackColor = System.Drawing.SystemColors.Window;
			button38.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button38.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button38.ForeColor = System.Drawing.Color.Red;
			button38.Location = new System.Drawing.Point(356, 827);
			button38.Margin = new System.Windows.Forms.Padding(4);
			button38.Name = "button38";
			button38.Size = new System.Drawing.Size(168, 41);
			button38.TabIndex = 161;
			button38.Text = "增加VIP会员";
			button38.UseVisualStyleBackColor = false;
			button38.Click += new System.EventHandler(button38_Click);
			textBox14.BackColor = System.Drawing.Color.White;
			textBox14.Location = new System.Drawing.Point(167, 985);
			textBox14.Margin = new System.Windows.Forms.Padding(4);
			textBox14.Name = "textBox14";
			textBox14.Size = new System.Drawing.Size(163, 30);
			textBox14.TabIndex = 158;
			label20.AutoSize = true;
			label20.Font = new System.Drawing.Font("SimSun", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label20.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			label20.Location = new System.Drawing.Point(49, 987);
			label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label20.Name = "label20";
			label20.Size = new System.Drawing.Size(99, 24);
			label20.TabIndex = 157;
			label20.Text = "PK等级:";
			textBox12.BackColor = System.Drawing.Color.White;
			textBox12.Location = new System.Drawing.Point(167, 933);
			textBox12.Margin = new System.Windows.Forms.Padding(4);
			textBox12.Name = "textBox12";
			textBox12.Size = new System.Drawing.Size(163, 30);
			textBox12.TabIndex = 156;
			label18.AutoSize = true;
			label18.Font = new System.Drawing.Font("SimSun", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label18.ForeColor = System.Drawing.Color.Lime;
			label18.Location = new System.Drawing.Point(25, 935);
			label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label18.Name = "label18";
			label18.Size = new System.Drawing.Size(123, 24);
			label18.TabIndex = 155;
			label18.Text = "八彩提示:";
			label18.Click += new System.EventHandler(label18_Click);
			textBox11.BackColor = System.Drawing.Color.White;
			textBox11.Location = new System.Drawing.Point(167, 831);
			textBox11.Margin = new System.Windows.Forms.Padding(4);
			textBox11.Name = "textBox11";
			textBox11.Size = new System.Drawing.Size(163, 30);
			textBox11.TabIndex = 154;
			label17.AutoSize = true;
			label17.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label17.ForeColor = System.Drawing.Color.Red;
			label17.Location = new System.Drawing.Point(55, 835);
			label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label17.Name = "label17";
			label17.Size = new System.Drawing.Size(95, 20);
			label17.TabIndex = 153;
			label17.Text = "VIP会员:";
			textBox10.BackColor = System.Drawing.SystemColors.Window;
			textBox10.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			textBox10.ForeColor = System.Drawing.Color.Orange;
			textBox10.Location = new System.Drawing.Point(1311, 364);
			textBox10.Margin = new System.Windows.Forms.Padding(4);
			textBox10.MaxLength = 7;
			textBox10.Name = "textBox10";
			textBox10.Size = new System.Drawing.Size(99, 30);
			textBox10.TabIndex = 152;
			textBox10.Text = "0";
			label16.AutoSize = true;
			label16.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label16.ForeColor = System.Drawing.Color.FromArgb(255, 128, 255);
			label16.Location = new System.Drawing.Point(928, 373);
			label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label16.Name = "label16";
			label16.Size = new System.Drawing.Size(94, 18);
			label16.TabIndex = 151;
			label16.Text = "第五属性:";
			comboBox1.BackColor = System.Drawing.SystemColors.Window;
			comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox1.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox1.ForeColor = System.Drawing.Color.Green;
			comboBox1.FormattingEnabled = true;
			comboBox1.Items.AddRange(new object[2]
			{
				"Không",
				"Thức tỉnh"
			});
			comboBox1.Location = new System.Drawing.Point(1036, 367);
			comboBox1.Margin = new System.Windows.Forms.Padding(4);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new System.Drawing.Size(265, 28);
			comboBox1.TabIndex = 150;
			comboBox1.SelectedIndexChanged += new System.EventHandler(comboBox1_SelectedIndexChanged);
			textBox9.BackColor = System.Drawing.Color.White;
			textBox9.Location = new System.Drawing.Point(167, 719);
			textBox9.Margin = new System.Windows.Forms.Padding(4);
			textBox9.Name = "textBox9";
			textBox9.Size = new System.Drawing.Size(163, 30);
			textBox9.TabIndex = 149;
			label15.AutoSize = true;
			label15.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label15.ForeColor = System.Drawing.SystemColors.Desktop;
			label15.Location = new System.Drawing.Point(45, 723);
			label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label15.Name = "label15";
			label15.Size = new System.Drawing.Size(104, 20);
			label15.TabIndex = 148;
			label15.Text = "玩家经验:";
			button35.BackColor = System.Drawing.SystemColors.Window;
			button35.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button35.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button35.ForeColor = System.Drawing.SystemColors.Desktop;
			button35.Location = new System.Drawing.Point(356, 719);
			button35.Margin = new System.Windows.Forms.Padding(4);
			button35.Name = "button35";
			button35.Size = new System.Drawing.Size(168, 35);
			button35.TabIndex = 147;
			button35.Text = "修改经验";
			button35.UseVisualStyleBackColor = false;
			button35.Click += new System.EventHandler(button35_Click);
			button20.BackColor = System.Drawing.SystemColors.Window;
			button20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button20.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button20.ForeColor = System.Drawing.Color.Olive;
			button20.Location = new System.Drawing.Point(453, 663);
			button20.Margin = new System.Windows.Forms.Padding(4);
			button20.Name = "button20";
			button20.Size = new System.Drawing.Size(71, 35);
			button20.TabIndex = 146;
			button20.Text = "减少";
			button20.UseVisualStyleBackColor = false;
			button19.BackColor = System.Drawing.SystemColors.Window;
			button19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button19.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button19.ForeColor = System.Drawing.Color.Olive;
			button19.Location = new System.Drawing.Point(356, 393);
			button19.Margin = new System.Windows.Forms.Padding(4);
			button19.Name = "button19";
			button19.Size = new System.Drawing.Size(168, 35);
			button19.TabIndex = 145;
			button19.Text = "修改职业";
			button19.UseVisualStyleBackColor = false;
			button19.Click += new System.EventHandler(button19_Click);
			textBox8.BackColor = System.Drawing.Color.White;
			textBox8.Location = new System.Drawing.Point(167, 393);
			textBox8.Margin = new System.Windows.Forms.Padding(4);
			textBox8.Name = "textBox8";
			textBox8.Size = new System.Drawing.Size(163, 30);
			textBox8.TabIndex = 144;
			textBox8.MouseClick += new System.Windows.Forms.MouseEventHandler(textBox8_MouseClick);
			label6.AutoSize = true;
			label6.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label6.ForeColor = System.Drawing.Color.Olive;
			label6.Location = new System.Drawing.Point(45, 399);
			label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(130, 20);
			label6.TabIndex = 143;
			label6.Text = "occupation:";
			textBox3.BackColor = System.Drawing.Color.White;
			textBox3.Location = new System.Drawing.Point(167, 775);
			textBox3.Margin = new System.Windows.Forms.Padding(4);
			textBox3.Name = "textBox3";
			textBox3.Size = new System.Drawing.Size(163, 30);
			textBox3.TabIndex = 142;
			textBox3.MouseClick += new System.Windows.Forms.MouseEventHandler(textBox3_MouseClick);
			label14.AutoSize = true;
			label14.BackColor = System.Drawing.Color.Silver;
			label14.Font = new System.Drawing.Font("Tahoma", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label14.ForeColor = System.Drawing.Color.Red;
			label14.Location = new System.Drawing.Point(21, 149);
			label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label14.Name = "label14";
			label14.Size = new System.Drawing.Size(407, 21);
			label14.TabIndex = 141;
			label14.Text = "Nhắc nhở: Người chơi nhất định phải là online ";
			button11.BackColor = System.Drawing.SystemColors.Window;
			button11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button11.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button11.ForeColor = System.Drawing.Color.Olive;
			button11.Location = new System.Drawing.Point(360, 663);
			button11.Margin = new System.Windows.Forms.Padding(4);
			button11.Name = "button11";
			button11.Size = new System.Drawing.Size(71, 35);
			button11.TabIndex = 140;
			button11.Text = "增加";
			button11.UseVisualStyleBackColor = false;
			button10.BackColor = System.Drawing.SystemColors.Window;
			button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button10.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button10.ForeColor = System.Drawing.Color.FromArgb(255, 128, 0);
			button10.Location = new System.Drawing.Point(356, 604);
			button10.Margin = new System.Windows.Forms.Padding(4);
			button10.Name = "button10";
			button10.Size = new System.Drawing.Size(168, 35);
			button10.TabIndex = 139;
			button10.Text = "修改等级";
			button10.UseVisualStyleBackColor = false;
			button10.Click += new System.EventHandler(button10_Click_1);
			button9.BackColor = System.Drawing.SystemColors.Window;
			button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button9.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button9.ForeColor = System.Drawing.Color.Teal;
			button9.Location = new System.Drawing.Point(356, 548);
			button9.Margin = new System.Windows.Forms.Padding(4);
			button9.Name = "button9";
			button9.Size = new System.Drawing.Size(168, 35);
			button9.TabIndex = 138;
			button9.Text = "修改转职";
			button9.UseVisualStyleBackColor = false;
			button9.Click += new System.EventHandler(button9_Click);
			button8.BackColor = System.Drawing.SystemColors.Window;
			button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button8.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button8.ForeColor = System.Drawing.Color.Gray;
			button8.Location = new System.Drawing.Point(356, 491);
			button8.Margin = new System.Windows.Forms.Padding(4);
			button8.Name = "button8";
			button8.Size = new System.Drawing.Size(168, 35);
			button8.TabIndex = 137;
			button8.Text = "修改正邪";
			button8.UseVisualStyleBackColor = false;
			button8.Click += new System.EventHandler(button8_Click);
			button7.BackColor = System.Drawing.SystemColors.Window;
			button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button7.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			button7.ForeColor = System.Drawing.Color.FromArgb(255, 128, 128);
			button7.Location = new System.Drawing.Point(356, 771);
			button7.Margin = new System.Windows.Forms.Padding(4);
			button7.Name = "button7";
			button7.Size = new System.Drawing.Size(168, 39);
			button7.TabIndex = 136;
			button7.Text = "修改性别";
			button7.UseVisualStyleBackColor = false;
			button7.Click += new System.EventHandler(button7_Click);
			textBox7.BackColor = System.Drawing.Color.White;
			textBox7.Location = new System.Drawing.Point(167, 663);
			textBox7.Margin = new System.Windows.Forms.Padding(4);
			textBox7.Name = "textBox7";
			textBox7.Size = new System.Drawing.Size(163, 30);
			textBox7.TabIndex = 135;
			textBox7.MouseClick += new System.Windows.Forms.MouseEventHandler(textBox7_MouseClick);
			textBox6.BackColor = System.Drawing.Color.White;
			textBox6.Location = new System.Drawing.Point(167, 604);
			textBox6.Margin = new System.Windows.Forms.Padding(4);
			textBox6.Name = "textBox6";
			textBox6.Size = new System.Drawing.Size(163, 30);
			textBox6.TabIndex = 134;
			textBox6.MouseClick += new System.Windows.Forms.MouseEventHandler(textBox6_MouseClick);
			textBox5.BackColor = System.Drawing.Color.White;
			textBox5.Location = new System.Drawing.Point(167, 548);
			textBox5.Margin = new System.Windows.Forms.Padding(4);
			textBox5.Name = "textBox5";
			textBox5.Size = new System.Drawing.Size(163, 30);
			textBox5.TabIndex = 133;
			textBox5.MouseClick += new System.Windows.Forms.MouseEventHandler(textBox5_MouseClick);
			textBox4.BackColor = System.Drawing.Color.White;
			textBox4.Location = new System.Drawing.Point(167, 491);
			textBox4.Margin = new System.Windows.Forms.Padding(4);
			textBox4.Name = "textBox4";
			textBox4.Size = new System.Drawing.Size(163, 30);
			textBox4.TabIndex = 132;
			textBox4.MouseClick += new System.Windows.Forms.MouseEventHandler(textBox4_MouseClick);
			label13.AutoSize = true;
			label13.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label13.ForeColor = System.Drawing.Color.Olive;
			label13.Location = new System.Drawing.Point(45, 667);
			label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label13.Name = "label13";
			label13.Size = new System.Drawing.Size(104, 20);
			label13.TabIndex = 130;
			label13.Text = "转生次数:";
			label12.AutoSize = true;
			label12.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label12.ForeColor = System.Drawing.Color.FromArgb(255, 128, 0);
			label12.Location = new System.Drawing.Point(45, 608);
			label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label12.Name = "label12";
			label12.Size = new System.Drawing.Size(104, 20);
			label12.TabIndex = 129;
			label12.Text = "玩家等级:";
			label12.Click += new System.EventHandler(label12_Click);
			label11.AutoSize = true;
			label11.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label11.ForeColor = System.Drawing.Color.Teal;
			label11.Location = new System.Drawing.Point(45, 552);
			label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label11.Name = "label11";
			label11.Size = new System.Drawing.Size(104, 20);
			label11.TabIndex = 128;
			label11.Text = "玩家转职:";
			label10.AutoSize = true;
			label10.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label10.ForeColor = System.Drawing.Color.Gray;
			label10.Location = new System.Drawing.Point(45, 496);
			label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label10.Name = "label10";
			label10.Size = new System.Drawing.Size(104, 20);
			label10.TabIndex = 127;
			label10.Text = "玩家正邪:";
			label8.AutoSize = true;
			label8.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label8.ForeColor = System.Drawing.Color.FromArgb(255, 128, 128);
			label8.Location = new System.Drawing.Point(45, 779);
			label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label8.Name = "label8";
			label8.Size = new System.Drawing.Size(104, 20);
			label8.TabIndex = 126;
			label8.Text = "玩家性别:";
			label7.AutoSize = true;
			label7.BackColor = System.Drawing.Color.Silver;
			label7.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label7.ForeColor = System.Drawing.Color.Red;
			label7.Location = new System.Drawing.Point(965, 40);
			label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(570, 18);
			label7.TabIndex = 125;
			label7.Text = "Nhắc nhở: Cường hóa tối cao 99999, thuộc tính tối cao 10,";
			label7.Click += new System.EventHandler(label7_Click);
			label5.AutoSize = true;
			label5.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label5.ForeColor = System.Drawing.Color.FromArgb(255, 128, 128);
			label5.Location = new System.Drawing.Point(928, 413);
			label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(94, 18);
			label5.TabIndex = 124;
			label5.Text = "是否绑定:";
			comboBox19.BackColor = System.Drawing.SystemColors.Window;
			comboBox19.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox19.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox19.ForeColor = System.Drawing.Color.DarkRed;
			comboBox19.FormattingEnabled = true;
			comboBox19.Items.AddRange(new object[4]
			{
				"Không buộc",
				"Khóa lại",
				"Tiến hóa 1",
				"Tiến hóa 2"
			});
			comboBox19.Location = new System.Drawing.Point(1036, 407);
			comboBox19.Margin = new System.Windows.Forms.Padding(4);
			comboBox19.Name = "comboBox19";
			comboBox19.Size = new System.Drawing.Size(99, 28);
			comboBox19.TabIndex = 123;
			comboBox19.SelectedIndexChanged += new System.EventHandler(comboBox19_SelectedIndexChanged);
			textBox68.BackColor = System.Drawing.SystemColors.Window;
			textBox68.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			textBox68.ForeColor = System.Drawing.Color.DarkOliveGreen;
			textBox68.Location = new System.Drawing.Point(1311, 324);
			textBox68.Margin = new System.Windows.Forms.Padding(4);
			textBox68.MaxLength = 7;
			textBox68.Name = "textBox68";
			textBox68.Size = new System.Drawing.Size(99, 30);
			textBox68.TabIndex = 122;
			textBox68.Text = "0";
			textBox67.BackColor = System.Drawing.SystemColors.Window;
			textBox67.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			textBox67.ForeColor = System.Drawing.Color.DarkOliveGreen;
			textBox67.Location = new System.Drawing.Point(1311, 284);
			textBox67.Margin = new System.Windows.Forms.Padding(4);
			textBox67.MaxLength = 7;
			textBox67.Name = "textBox67";
			textBox67.Size = new System.Drawing.Size(99, 30);
			textBox67.TabIndex = 121;
			textBox67.Text = "0";
			textBox66.BackColor = System.Drawing.SystemColors.Window;
			textBox66.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			textBox66.ForeColor = System.Drawing.Color.DarkOliveGreen;
			textBox66.Location = new System.Drawing.Point(1311, 244);
			textBox66.Margin = new System.Windows.Forms.Padding(4);
			textBox66.MaxLength = 7;
			textBox66.Name = "textBox66";
			textBox66.Size = new System.Drawing.Size(99, 30);
			textBox66.TabIndex = 120;
			textBox66.Text = "0";
			textBox65.BackColor = System.Drawing.SystemColors.Window;
			textBox65.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			textBox65.ForeColor = System.Drawing.Color.DarkOliveGreen;
			textBox65.Location = new System.Drawing.Point(1311, 201);
			textBox65.Margin = new System.Windows.Forms.Padding(4);
			textBox65.MaxLength = 7;
			textBox65.Name = "textBox65";
			textBox65.Size = new System.Drawing.Size(99, 30);
			textBox65.TabIndex = 119;
			textBox65.Text = "0";
			textBox64.BackColor = System.Drawing.SystemColors.Window;
			textBox64.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			textBox64.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
			textBox64.Location = new System.Drawing.Point(1311, 160);
			textBox64.Margin = new System.Windows.Forms.Padding(4);
			textBox64.MaxLength = 7;
			textBox64.Name = "textBox64";
			textBox64.Size = new System.Drawing.Size(99, 30);
			textBox64.TabIndex = 118;
			textBox64.Text = "0";
			textBox63.BackColor = System.Drawing.SystemColors.Window;
			textBox63.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			textBox63.ForeColor = System.Drawing.Color.FromArgb(64, 0, 0);
			textBox63.Location = new System.Drawing.Point(1311, 120);
			textBox63.Margin = new System.Windows.Forms.Padding(4);
			textBox63.MaxLength = 7;
			textBox63.Name = "textBox63";
			textBox63.Size = new System.Drawing.Size(99, 30);
			textBox63.TabIndex = 117;
			textBox63.Text = "0";
			comboBox18.BackColor = System.Drawing.SystemColors.Info;
			comboBox18.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox18.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox18.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			comboBox18.FormattingEnabled = true;
			comboBox18.Items.AddRange(new object[18]
			{
				"Không",
				"Công kích gia tăng",
				"Phòng ngự gia tăng",
				"Sinh mệnh gia tăng",
				"Nội công gia tăng",
				"Tỉ lệ chính xác gia tăng",
				"Né tránh suất gia tăng",
				"Võ công lực công kích % Gia tăng",
				"Toàn bộ khí công đẳng cấp gia tăng",
				"Thăng cấp xác suất thành công % Gia tăng",
				"Thêm vào mức thương tổn",
				"Võ công lực phòng ngự gia tăng",
				"Thu hoạch được tiền tài % Gia tăng",
				"Tử vong tổn thất kinh nghiệm giảm bớt %",
				"Điểm kinh nghiệm gia tăng %",
				"Tinh luyện thêm vào sinh mệnh",
				"Tinh luyện lam đỏ",
				"Dược phẩm số lượng"
			});
			comboBox18.Location = new System.Drawing.Point(1036, 327);
			comboBox18.Margin = new System.Windows.Forms.Padding(4);
			comboBox18.MaxDropDownItems = 18;
			comboBox18.Name = "comboBox18";
			comboBox18.Size = new System.Drawing.Size(265, 28);
			comboBox18.TabIndex = 116;
			comboBox17.BackColor = System.Drawing.SystemColors.Info;
			comboBox17.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox17.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox17.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			comboBox17.FormattingEnabled = true;
			comboBox17.Items.AddRange(new object[18]
			{
				"Không",
				"Công kích gia tăng",
				"Phòng ngự gia tăng",
				"Sinh mệnh gia tăng",
				"Nội công gia tăng",
				"Tỉ lệ chính xác gia tăng",
				"Né tránh suất gia tăng",
				"Võ công lực công kích % Gia tăng",
				"Toàn bộ khí công đẳng cấp gia tăng",
				"Thăng cấp xác suất thành công % Gia tăng",
				"Thêm vào mức thương tổn",
				"Võ công lực phòng ngự gia tăng",
				"Thu hoạch được tiền tài % Gia tăng",
				"Tử vong tổn thất kinh nghiệm giảm bớt %",
				"Điểm kinh nghiệm gia tăng %",
				"Tinh luyện thêm vào sinh mệnh",
				"Tinh luyện lam đỏ",
				"Dược phẩm số lượng"
			});
			comboBox17.Location = new System.Drawing.Point(1036, 287);
			comboBox17.Margin = new System.Windows.Forms.Padding(4);
			comboBox17.MaxDropDownItems = 18;
			comboBox17.Name = "comboBox17";
			comboBox17.Size = new System.Drawing.Size(265, 28);
			comboBox17.TabIndex = 115;
			comboBox16.BackColor = System.Drawing.SystemColors.Info;
			comboBox16.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox16.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox16.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			comboBox16.FormattingEnabled = true;
			comboBox16.Items.AddRange(new object[18]
			{
				"Không",
				"Công kích gia tăng",
				"Phòng ngự gia tăng",
				"Sinh mệnh gia tăng",
				"Nội công gia tăng",
				"Tỉ lệ chính xác gia tăng",
				"Né tránh suất gia tăng",
				"Võ công lực công kích % Gia tăng",
				"Toàn bộ khí công đẳng cấp gia tăng",
				"Thăng cấp xác suất thành công % Gia tăng",
				"Thêm vào mức thương tổn",
				"Võ công lực phòng ngự gia tăng",
				"Thu hoạch được tiền tài % Gia tăng",
				"Tử vong tổn thất kinh nghiệm giảm bớt %",
				"Điểm kinh nghiệm gia tăng %",
				"Tinh luyện thêm vào sinh mệnh",
				"Tinh luyện lam đỏ",
				"Dược phẩm số lượng"
			});
			comboBox16.Location = new System.Drawing.Point(1036, 247);
			comboBox16.Margin = new System.Windows.Forms.Padding(4);
			comboBox16.MaxDropDownItems = 18;
			comboBox16.Name = "comboBox16";
			comboBox16.Size = new System.Drawing.Size(265, 28);
			comboBox16.TabIndex = 114;
			comboBox15.BackColor = System.Drawing.SystemColors.Info;
			comboBox15.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox15.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox15.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			comboBox15.FormattingEnabled = true;
			comboBox15.Items.AddRange(new object[18]
			{
				"Không",
				"Công kích gia tăng",
				"Phòng ngự gia tăng",
				"Sinh mệnh gia tăng",
				"Nội công gia tăng",
				"Tỉ lệ chính xác gia tăng",
				"Né tránh suất gia tăng",
				"Võ công lực công kích % Gia tăng",
				"Toàn bộ khí công đẳng cấp gia tăng",
				"Thăng cấp xác suất thành công % Gia tăng",
				"Thêm vào mức thương tổn",
				"Võ công lực phòng ngự gia tăng",
				"Thu hoạch được tiền tài % Gia tăng",
				"Tử vong tổn thất kinh nghiệm giảm bớt %",
				"Điểm kinh nghiệm gia tăng %",
				"Tinh luyện thêm vào sinh mệnh",
				"Tinh luyện lam đỏ",
				"Dược phẩm số lượng"
			});
			comboBox15.Location = new System.Drawing.Point(1036, 204);
			comboBox15.Margin = new System.Windows.Forms.Padding(4);
			comboBox15.MaxDropDownItems = 18;
			comboBox15.Name = "comboBox15";
			comboBox15.Size = new System.Drawing.Size(265, 28);
			comboBox15.TabIndex = 113;
			comboBox14.BackColor = System.Drawing.SystemColors.Info;
			comboBox14.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox14.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox14.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			comboBox14.FormattingEnabled = true;
			comboBox14.Items.AddRange(new object[7]
			{
				"Không",
				"Lửa",
				"Nước",
				"Gió",
				"Bên trong",
				"Bên ngoài",
				"Độc"
			});
			comboBox14.Location = new System.Drawing.Point(1036, 163);
			comboBox14.Margin = new System.Windows.Forms.Padding(4);
			comboBox14.MaxDropDownItems = 18;
			comboBox14.Name = "comboBox14";
			comboBox14.Size = new System.Drawing.Size(265, 28);
			comboBox14.TabIndex = 112;
			comboBox13.BackColor = System.Drawing.SystemColors.Info;
			comboBox13.DisplayMember = "1";
			comboBox13.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox13.Font = new System.Drawing.Font("SimSun", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox13.ForeColor = System.Drawing.Color.FromArgb(64, 0, 64);
			comboBox13.FormattingEnabled = true;
			comboBox13.Items.AddRange(new object[4]
			{
				"Không",
				"Vũ khí cường hóa",
				"Đồ phòng ngự cường hóa",
				"Dược phẩm số lượng"
			});
			comboBox13.Location = new System.Drawing.Point(1036, 123);
			comboBox13.Margin = new System.Windows.Forms.Padding(4);
			comboBox13.Name = "comboBox13";
			comboBox13.Size = new System.Drawing.Size(265, 28);
			comboBox13.TabIndex = 111;
			comboBox13.SelectedIndexChanged += new System.EventHandler(comboBox13_SelectedIndexChanged);
			label46.AutoSize = true;
			label46.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label46.ForeColor = System.Drawing.Color.Purple;
			label46.Location = new System.Drawing.Point(928, 333);
			label46.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label46.Name = "label46";
			label46.Size = new System.Drawing.Size(94, 18);
			label46.TabIndex = 110;
			label46.Text = "第四属性:";
			label45.AutoSize = true;
			label45.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label45.ForeColor = System.Drawing.Color.Navy;
			label45.Location = new System.Drawing.Point(928, 293);
			label45.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label45.Name = "label45";
			label45.Size = new System.Drawing.Size(94, 18);
			label45.TabIndex = 109;
			label45.Text = "第三属性:";
			label44.AutoSize = true;
			label44.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label44.ForeColor = System.Drawing.Color.Teal;
			label44.Location = new System.Drawing.Point(928, 253);
			label44.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label44.Name = "label44";
			label44.Size = new System.Drawing.Size(94, 18);
			label44.TabIndex = 108;
			label44.Text = "第二属性:";
			label43.AutoSize = true;
			label43.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label43.ForeColor = System.Drawing.Color.Green;
			label43.Location = new System.Drawing.Point(928, 211);
			label43.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label43.Name = "label43";
			label43.Size = new System.Drawing.Size(94, 18);
			label43.TabIndex = 107;
			label43.Text = "第一属性:";
			label42.AutoSize = true;
			label42.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label42.ForeColor = System.Drawing.Color.Olive;
			label42.Location = new System.Drawing.Point(928, 169);
			label42.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label42.Name = "label42";
			label42.Size = new System.Drawing.Size(94, 18);
			label42.TabIndex = 106;
			label42.Text = "附生属性:";
			label41.AutoSize = true;
			label41.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label41.ForeColor = System.Drawing.Color.FromArgb(255, 128, 0);
			label41.Location = new System.Drawing.Point(928, 129);
			label41.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label41.Name = "label41";
			label41.Size = new System.Drawing.Size(94, 18);
			label41.TabIndex = 105;
			label41.Text = "属性类型:";
			button1.BackColor = System.Drawing.Color.FromArgb(255, 128, 0);
			button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			button1.Font = new System.Drawing.Font("Tahoma", 13.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			button1.ForeColor = System.Drawing.Color.Honeydew;
			button1.Location = new System.Drawing.Point(1077, 491);
			button1.Margin = new System.Windows.Forms.Padding(4);
			button1.Name = "button1";
			button1.Size = new System.Drawing.Size(267, 51);
			button1.TabIndex = 71;
			button1.Text = "Thêm vật phẩm";
			button1.UseVisualStyleBackColor = false;
			button1.Click += new System.EventHandler(button1_Click);
			textBox1.BackColor = System.Drawing.Color.White;
			textBox1.Font = new System.Drawing.Font("SimSun", 21.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			textBox1.Location = new System.Drawing.Point(197, 181);
			textBox1.Margin = new System.Windows.Forms.Padding(4);
			textBox1.Name = "textBox1";
			textBox1.Size = new System.Drawing.Size(336, 49);
			textBox1.TabIndex = 70;
			textBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(textBox1_MouseClick);
			label4.AutoSize = true;
			label4.Font = new System.Drawing.Font("Tahoma", 13.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label4.ForeColor = System.Drawing.Color.DarkRed;
			label4.Location = new System.Drawing.Point(4, 191);
			label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label4.Name = "label4";
			label4.Size = new System.Drawing.Size(196, 29);
			label4.TabIndex = 69;
			label4.Text = "Nhân vật nhận:";
			label3.AutoSize = true;
			label3.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label3.ForeColor = System.Drawing.Color.Green;
			label3.Location = new System.Drawing.Point(377, 80);
			label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(206, 18);
			label3.TabIndex = 68;
			label3.Text = "tra tìm vật phẩm ID:";
			label2.AutoSize = true;
			label2.BackColor = System.Drawing.Color.Silver;
			label2.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label2.ForeColor = System.Drawing.Color.FromArgb(64, 0, 0);
			label2.Location = new System.Drawing.Point(8, 303);
			label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label2.Name = "label2";
			label2.Size = new System.Drawing.Size(545, 54);
			label2.TabIndex = 67;
			label2.Text = "角色职业:\r\n\r\n1刀.2剑.3枪.4弓.5医.6刺.7乐.8韩.9谭.10格.11梅.12卢.13东";
			label1.AutoSize = true;
			label1.Font = new System.Drawing.Font("SimSun", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
			label1.ForeColor = System.Drawing.Color.Purple;
			label1.Location = new System.Drawing.Point(388, 40);
			label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(195, 18);
			label1.TabIndex = 66;
			label1.Text = "Vật phẩm phân loại:";
			comboBox12.BackColor = System.Drawing.Color.White;
			comboBox12.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox12.Font = new System.Drawing.Font("NSimSun", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox12.ForeColor = System.Drawing.Color.FromArgb(64, 0, 0);
			comboBox12.FormattingEnabled = true;
			comboBox12.Location = new System.Drawing.Point(599, 73);
			comboBox12.Margin = new System.Windows.Forms.Padding(4);
			comboBox12.MaxDropDownItems = 37;
			comboBox12.Name = "comboBox12";
			comboBox12.Size = new System.Drawing.Size(311, 32);
			comboBox12.TabIndex = 65;
			comboBox11.BackColor = System.Drawing.Color.White;
			comboBox11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox11.Font = new System.Drawing.Font("NSimSun", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			comboBox11.ForeColor = System.Drawing.Color.FromArgb(0, 0, 64);
			comboBox11.FormattingEnabled = true;
			comboBox11.Items.AddRange(new object[17]
			{
				"Vũ khí",
				"Quần áo",
				"Hộ thủ",
				"Giày",
				"Nội giáp",
				"Vòng tai",
				"Dây chuyền",
				"Chiê\u0301c nhâ\u0303n",
				"Nam / Nữ áo choàng",
				"Môn phái chiến giáp",
				"Linh thú triệu hoán phù",
				"Triệu hoán sách / Mảnh vỡ",
				"Tảng đá loại",
				"Bùa may mắn",
				"Hộp / Cái rương",
				"Gói quà truyền thư quyển",
				"Cái khác"
			});
			comboBox11.Location = new System.Drawing.Point(599, 33);
			comboBox11.Margin = new System.Windows.Forms.Padding(4);
			comboBox11.MaxDropDownItems = 20;
			comboBox11.Name = "comboBox11";
			comboBox11.Size = new System.Drawing.Size(311, 32);
			comboBox11.TabIndex = 64;
			comboBox11.SelectedIndexChanged += new System.EventHandler(comboBox11_SelectedIndexChanged);
			listBox3.BackColor = System.Drawing.Color.White;
			listBox3.Font = new System.Drawing.Font("SimSun", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
			listBox3.FormattingEnabled = true;
			listBox3.ItemHeight = 25;
			listBox3.Location = new System.Drawing.Point(599, 111);
			listBox3.Margin = new System.Windows.Forms.Padding(4);
			listBox3.Name = "listBox3";
			listBox3.Size = new System.Drawing.Size(311, 929);
			listBox3.TabIndex = 63;
			listBox3.SelectedIndexChanged += new System.EventHandler(listBox3_SelectedIndexChanged);
			statusStrip1.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
			statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2]
			{
				toolStripStatusLabel1,
				tishi
			});
			statusStrip1.Location = new System.Drawing.Point(0, 1029);
			statusStrip1.Name = "statusStrip1";
			statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
			statusStrip1.Size = new System.Drawing.Size(1533, 26);
			statusStrip1.TabIndex = 64;
			statusStrip1.Text = "statusStrip1";
			toolStripStatusLabel1.BackColor = System.Drawing.Color.White;
			toolStripStatusLabel1.ForeColor = System.Drawing.Color.Blue;
			toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			toolStripStatusLabel1.Size = new System.Drawing.Size(185, 20);
			toolStripStatusLabel1.Text = "属性信息修改成功提示：";
			tishi.ForeColor = System.Drawing.Color.Red;
			tishi.Name = "tishi";
			tishi.Size = new System.Drawing.Size(0, 20);
			base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			BackColor = System.Drawing.Color.Silver;
			base.ClientSize = new System.Drawing.Size(1533, 1055);
			base.Controls.Add(statusStrip1);
			base.Controls.Add(groupBox1);
			base.Margin = new System.Windows.Forms.Padding(4);
			base.Name = "GMGJ";
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
			Text = "在线GM工具";
			base.Load += new System.EventHandler(GMGJ_Load);
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			statusStrip1.ResumeLayout(false);
			statusStrip1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		private void label18_Click(object sender, EventArgs e)
		{
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void comboBox13_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void textBox15_TextChanged(object sender, EventArgs e)
		{
		}

		private void label22_Click(object sender, EventArgs e)
		{
		}

		private void comboBox19_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void label7_Click(object sender, EventArgs e)
		{
		}
	}
}
