using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
	public class UserIdList : Form
	{
		private int _worldid;

		private IContainer components;

		private PropertyGrid propertyGridNPC;

		private ListView listView1;

		private ColumnHeader columnHeader5;

		private ColumnHeader columnHeader1;

		public int worldid
		{
			get
			{
				return _worldid;
			}
			set
			{
				_worldid = value;
			}
		}

		public UserIdList()
		{
			InitializeComponent();
		}

		private void UserIdList_Load(object sender, EventArgs e)
		{
			int num;
			num = 18;
			try
			{
				int num2;
				num2 = 0;
				num2 = 3;
				追加状态类 追加状态类;
				追加状态类 = null;
				string text;
				text = null;
				int num3;
				num3 = 0;
				ItmeClass value;
				value = null;
				武功类 value2;
				value2 = null;
				IEnumerator<追加状态类> enumerator;
				enumerator = null;
				IEnumerator<追加状态New类> enumerator2;
				enumerator2 = null;
				Players value3;
				value3 = null;
				追加状态New类 追加状态New类;
				追加状态New类 = null;
				string text2;
				text2 = null;
				string text3;
				text3 = null;
				int num4;
				num4 = 0;
				if (World.allConnectedChars.TryGetValue(worldid, out value3))
				{
					num2 = 0;
					additmes("帐号", value3.Userid);
					additmes("角色名", value3.UserName);
					additmes("元宝", value3.FLD_RXPIONT);
					additmes("泡点/赠品元宝", value3.FLD_Coin);
					additmes("人物职业", value3.Player_Job);
					additmes("人物职业等级", value3.Player_Job_leve);
					additmes("人物PK模式", value3.人物PK模式);
					additmes("人物武勋", value3.Player_WuXun);
					additmes("人物善恶", value3.人物善恶);
					additmes("人物等级", value3.Player_Level);
					additmes("人物经验", value3.人物经验);
					additmes("人物最大经验", value3.人物最大经验);
					additmes("人物钱数", value3.Player_Money);
					additmes("人物历练", value3.Player_ExpErience);
					additmes("升天历练", value3.升天历练数);
					additmes("每日获得武勋", value3.每日获得武勋);
					additmes("丢失武勋", value3.丢失武勋);
					additmes("修炼地图剩余时间", value3.修炼地图剩余时间);
					additmes("活动地图剩余时间", value3.活动地图剩余时间);
					additmes("PVP_Piont", value3.FLD_PVP_Piont);
					additmes("防御--------------------------------", "-------------------");
					additmes("FLD_人物基本_防御", value3.FLD_人物基本_防御New);
					additmes("FLD_防御", value3.FLD_防御);
					additmes("FLD_装备_追加_防御", value3.FLD_装备_追加_防御);
					additmes("FLD_装备_追加_防御New", value3.FLD_装备_追加_防御New);
					additmes("FLD_人物_追加_防御", value3.FLD_人物_追加_防御);
					additmes("FLD_人物_气功_防御", value3.FLD_人物_气功_防御);
					additmes("FLD_追加百分比_防御", value3.FLD_追加百分比_防御);
					additmes("FLD_人物_武功防御力增加百分比", value3.FLD_人物_武功防御力增加百分比);
					additmes("FLD_装备_武功防御力增加百分比", value3.FLD_装备_武功防御力增加百分比);
					additmes("FLD_人物_气功_武功防御力增加百分比", value3.FLD_人物_气功_武功防御力增加百分比);
					additmes("FLD_装备_追加_降低百分比防御", value3.FLD_装备_追加_降低百分比防御);
					additmes("攻击--------------------------------", "-------------------");
					additmes("FLD_人物基本_攻击", value3.FLD_人物基本_攻击);
					additmes("FLD_攻击", value3.FLD_攻击);
					additmes("FLD_装备_追加_攻击", value3.FLD_装备_追加_攻击);
					additmes("FLD_装备_追加_攻击New", value3.FLD_装备_追加_攻击);
					additmes("FLD_人物_追加_攻击", value3.FLD_人物_追加_攻击);
					additmes("FLD_人物_气功_攻击", value3.FLD_人物_气功_攻击);
					additmes("FLD_追加百分比_攻击", value3.FLD_追加百分比_攻击);
					additmes("FLD_人物_武功攻击力增加百分比", value3.FLD_人物_武功攻击力增加百分比);
					additmes("FLD_装备_武功攻击力增加百分比", value3.FLD_装备_武功攻击力增加百分比);
					additmes("FLD_人物_气功_武功攻击力增加百分比", value3.FLD_人物_气功_武功攻击力增加百分比);
					additmes("FLD_装备_追加_降低百分比攻击", value3.FLD_装备_追加_降低百分比攻击);
					additmes("其他--------------------------------", "-------------------");
					additmes("FLD_人物_气功_命中", value3.FLD_人物_气功_命中);
					additmes("FLD_人物_气功_回避", value3.FLD_人物_气功_回避);
					additmes("FLD_人物_追加_命中", value3.FLD_人物_追加_命中);
					additmes("FLD_人物_追加_回避", value3.FLD_人物_追加_回避);
					additmes("FLD_人物基本_命中", value3.FLD_人物基本_命中);
					additmes("FLD_人物基本_回避", value3.FLD_人物基本_回避);
					additmes("FLD_体", value3.FLD_体);
					additmes("FLD_力", value3.FLD_力);
					additmes("FLD_命中", value3.FLD_命中);
					additmes("FLD_回避", value3.FLD_回避);
					additmes("FLD_心", value3.FLD_心);
					additmes("FLD_身", value3.FLD_身);
					additmes("FLD_装备_追加_HP", value3.FLD_装备_追加_HP);
					additmes("FLD_装备_追加_MP", value3.FLD_装备_追加_MP);
					additmes("FLD_装备_追加_命中", value3.FLD_装备_追加_命中);
					additmes("FLD_装备_追加_回避", value3.FLD_装备_追加_回避);
					additmes("FLD_装备_追加_武器_强化", value3.FLD_装备_追加_武器_强化);
					additmes("FLD_装备_追加_气功", value3.FLD_装备_追加_气功);
					additmes("FLD_装备_追加_防具_强化", value3.FLD_装备_追加_防具_强化);
					additmes("FLD_装备_追加_命中百分比", value3.FLD_装备_追加_命中百分比);
					additmes("FLD_装备_追加_回避百分比", value3.FLD_装备_追加_回避百分比);
					additmes("FLD_装备_追加_愤怒", value3.FLD_装备_追加_愤怒);
					additmes("FLD_装备_追加_觉醒", value3.FLD_装备_追加_觉醒);
					additmes("FLD_装备_追加_初始化愤怒概率百分比", value3.FLD_装备_追加_初始化愤怒概率百分比);
					additmes("FLD_装备_追加_中毒概率百分比", value3.FLD_装备_追加_中毒概率百分比);
					additmes("FLD_装备_降低_伤害值", value3.FLD_装备_降低_伤害值);
					additmes("FLD_装备_追加_伤害值", value3.FLD_装备_追加_伤害值);
					additmes("FLD_装备_追加_死亡损失经验减少", value3.FLD_装备_追加_死亡损失经验减少);
					additmes("FLD_追加百分比_HP上限", value3.FLD_追加百分比_HP上限);
					additmes("FLD_追加百分比_MP上限", value3.FLD_追加百分比_MP上限);
					additmes("FLD_追加百分比_命中", value3.FLD_追加百分比_命中);
					additmes("FLD_追加百分比_回避", value3.FLD_人物_追加百分比_回避);
					additmes("人物_HP", value3.人物_HP);
					additmes("人物_MP", value3.人物_MP);
					additmes("人物_SP", value3.人物_SP);
					additmes("人物_气功_追加_HP", value3.人物_气功_追加_HP);
					additmes("人物_气功_追加_MP", value3.人物_气功_追加_MP);
					additmes("人物_追加_贩卖价格百分比", value3.FLD_人物_追加_贩卖价格百分比);
					additmes("人物_追加_武勋获得量百分比", value3.FLD_人物_追加_武勋获得量百分比);
					additmes("人物_追加_吸魂几率百分比", value3.FLD_人物_追加_吸魂几率百分比);
					additmes("人物_追加_合成成功率百分比", value3.FLD_人物_追加_合成成功率百分比);
					additmes("人物_追加_获得游戏币百分比", value3.FLD_人物_追加_获得游戏币百分比);
					additmes("人物_追加_经验百分比", value3.FLD_人物_追加_经验百分比);
					additmes("宠物_追加_经验百分比", value3.FLD_宠物_追加_经验百分比);
					additmes("人物_追加_物品掉落概率百分比", value3.FLD_人物_追加_物品掉落概率百分比);
					additmes("人物_追加_历练百分比", value3.FLD_人物_追加_历练百分比);
					additmes("所在位置----------------------------", "-------------------");
					additmes("地图ID", value3.Player_FLD_Map);
					additmes("X坐标", value3.人物坐标_X);
					additmes("Y坐标", value3.人物坐标_Y);
					additmes("帮派信息----------------------------", "-------------------");
					additmes("TEN_BANG_DANG", value3.TEN_BANG_DANG);
					additmes("帮派Id", value3.帮派Id);
					additmes("帮派等级", value3.帮派等级);
					additmes("帮派人物等级", value3.帮派人物等级);
					additmes("情侣信息----------------------------", "-------------------");
					additmes("情侣名字", value3.FLD_情侣);
					additmes("爱情度", value3.FLD_情侣_爱情度);
					additmes("爱情度等级", value3.FLD_爱情度等级);
					additmes("夫妻辅助追加防具属性", value3.FLD_夫妻辅助_追加_防具_属性);
					additmes("夫妻辅助追加武器属性", value3.FLD_夫妻辅助_追加_武器_属性);
					additmes("夫妻武功攻击力", value3.夫妻武功攻击力);
					additmes("夫妻武功攻击力MP", value3.夫妻武功攻击力MP);
					additmes("追加状态----------------------------", "-------------------");
					enumerator = value3.追加状态列表.Values.GetEnumerator();
					num2 = 4;
					try
					{
						num2 = 18;
						while (true)
						{
							num2 = 5;
							if (!enumerator.MoveNext())
							{
								break;
							}
							追加状态类 = enumerator.Current;
							text = string.Empty;
							num2 = 19;
							if (World.Itme.TryGetValue(追加状态类.FLD_PID, out value))
							{
								num2 = 0;
								text = value.ItmeNAME;
								num2 = 12;
							}
							num2 = 9;
							if (text.Length == 0)
							{
								num2 = 22;
								num2 = 17;
								if (World.TBL_KONGFU.TryGetValue(追加状态类.FLD_PID, out value2))
								{
									num2 = 1;
									text = value2.FLD_NAME;
									num2 = 6;
								}
							}
							num2 = 23;
							if (追加状态类.FLD_PID == 700014)
							{
								num2 = 15;
								text = "狂风万破";
								num2 = 14;
							}
							num2 = 10;
							if (text.Length == 0)
							{
								num2 = 11;
								num3 = 追加状态类.FLD_PID;
								num2 = 16;
								if (num3 != 310)
								{
									num2 = 13;
									num2 = 20;
									if (num3 == 350)
									{
										num2 = 7;
										text = "狂意护体";
										num2 = 8;
									}
								}
								else
								{
									text = "遁出逆境";
									num2 = 21;
								}
							}
							additmes(追加状态类.FLD_PID + "[" + text + "]", 追加状态类.npcyd.Interval / 1000.0);
							num2 = 3;
						}
						num2 = 2;
						num2 = 4;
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
					additmes("追加状态new-------------------------", "-------------------");
					enumerator2 = value3.追加状态New列表.Values.GetEnumerator();
					num2 = 1;
					try
					{
						num2 = 20;
						while (true)
						{
							num2 = 16;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							追加状态New类 = enumerator2.Current;
							text2 = string.Empty;
							text3 = string.Empty;
							num4 = 追加状态New类.FLD_PID;
							num2 = 10;
							switch (num4)
							{
							default:
								num2 = 17;
								num2 = 7;
								break;
							case 1:
								text2 = "攻击力增加";
								num2 = 0;
								break;
							case 2:
								text2 = "防御力增加";
								num2 = 4;
								break;
							case 3:
								text2 = "生命值上限";
								num2 = 11;
								break;
							case 4:
								text2 = "内功值上限";
								num2 = 3;
								break;
							case 5:
								text2 = "命中率增加";
								num2 = 5;
								break;
							case 6:
								text2 = "回避率增加";
								num2 = 18;
								break;
							case 7:
								text2 = "武功攻击力增加";
								num2 = 25;
								break;
							case 8:
								text2 = "武功防御力增加";
								num2 = 2;
								break;
							case 9:
								text2 = "经验值获得增加";
								num2 = 6;
								break;
							case 10:
								text2 = "强化合成成功率增加";
								num2 = 13;
								break;
							case 11:
								text2 = "属性增加";
								num2 = 8;
								break;
							case 12:
								text2 = "游戏币获得增加";
								num2 = 19;
								break;
							case 13:
								text2 = "物品掉率增加";
								num2 = 9;
								break;
							case 14:
								text2 = "所有气功增加";
								num2 = 14;
								break;
							case 15:
								text2 = "历练值获得增加";
								num2 = 24;
								break;
							}
							num2 = 21;
							if (追加状态New类.数量类型 == 2)
							{
								num2 = 1;
								text3 = "%";
								num2 = 12;
							}
							additmes(追加状态New类.FLD_PID + "[" + text2 + "]", 追加状态New类.数量 + text3 + "|" + 追加状态New类.npcyd.Interval / 1000.0);
							num2 = 15;
						}
						num2 = 23;
						num2 = 22;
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
				}
				num2 = 2;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "人物列表出错" + ex);
			}
		}

		public void additmes(string string_0, object object_0)
		{
			string[] array;
			array = new string[2];
			try
			{
				array[0] = string_0;
				array[1] = object_0.ToString();
				listView1.Items.Insert(listView1.Items.Count, new ListViewItem(array));
			}
			catch
			{
			}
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
			propertyGridNPC = new System.Windows.Forms.PropertyGrid();
			listView1 = new System.Windows.Forms.ListView();
			columnHeader5 = new System.Windows.Forms.ColumnHeader();
			columnHeader1 = new System.Windows.Forms.ColumnHeader();
			SuspendLayout();
			propertyGridNPC.Location = new System.Drawing.Point(313, 127);
			propertyGridNPC.Margin = new System.Windows.Forms.Padding(2);
			propertyGridNPC.Name = "propertyGridNPC";
			propertyGridNPC.PropertySort = System.Windows.Forms.PropertySort.Categorized;
			propertyGridNPC.Size = new System.Drawing.Size(174, 59);
			propertyGridNPC.TabIndex = 7;
			listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2]
			{
				columnHeader5,
				columnHeader1
			});
			listView1.Dock = System.Windows.Forms.DockStyle.Fill;
			listView1.ForeColor = System.Drawing.SystemColors.WindowText;
			listView1.FullRowSelect = true;
			listView1.GridLines = true;
			listView1.Location = new System.Drawing.Point(0, 0);
			listView1.Name = "listView1";
			listView1.Size = new System.Drawing.Size(378, 627);
			listView1.TabIndex = 8;
			listView1.UseCompatibleStateImageBehavior = false;
			listView1.View = System.Windows.Forms.View.Details;
			columnHeader5.Text = "名称";
			columnHeader5.Width = 228;
			columnHeader1.Text = "数据";
			columnHeader1.Width = 127;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(378, 627);
			base.Controls.Add(listView1);
			base.Controls.Add(propertyGridNPC);
			base.Name = "UserIdList";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			Text = "UserIdList";
			base.Load += new System.EventHandler(UserIdList_Load);
			ResumeLayout(false);
		}
	}
}
