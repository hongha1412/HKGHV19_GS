using RxjhServer.DbClss;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace RxjhServer
{
	public class SELL : Form
	{
		private IContainer components;

		private ListView listView2;

		private ColumnHeader columnHeader11;

		private ColumnHeader columnHeader12;

		private ColumnHeader columnHeader13;

		private ColumnHeader columnHeader14;

		private ColumnHeader columnHeader15;

		private ColumnHeader columnHeader16;

		private ColumnHeader columnHeader17;

		private Button button43;

		private Panel panel1;

		private Button button1;

		private TextBox textBox6;

		private Label label6;

		private TextBox textBox5;

		private Label label2;

		private TextBox textBox4;

		private Label label5;

		private TextBox textBox3;

		private Label label4;

		private TextBox textBox2;

		private Label label3;

		private TextBox textBox1;

		private Label label1;

		private ContextMenuStrip contextMenuStrip1;

		private ToolStripMenuItem 编辑ToolStripMenuItem;

		private ToolStripMenuItem 删除ToolStripMenuItem;

		private Label label14;

		private ComboBox comboBox12;

		private ComboBox comboBox11;

		private Label label40;

		private ListBox listBox3;

		private Button button2;

		private ColumnHeader columnHeader1;

		private ColumnHeader columnHeader2;

		private ColumnHeader columnHeader3;

		private ColumnHeader columnHeader4;

		private Label label11;

		private Label label10;

		private Label label9;

		private Label label8;

		private TextBox textBox10;

		private TextBox textBox9;

		private TextBox textBox8;

		private TextBox textBox7;

		private StatusStrip statusStrip1;

		private ToolStripStatusLabel toolStripStatusLabel1;

		private ToolStripStatusLabel toolStripStatusLabel2;

		private Label label7;

		private TextBox textBox11;

		private ColumnHeader columnHeader5;

		private Button button3;

		[CompilerGenerated]
		private string _003Cs_id_003Ek__BackingField;

		public string s_id
		{
			get;
			set;
		}

		public SELL()
		{
			InitializeComponent();
			listView2.ContextMenuStrip = contextMenuStrip1;
			contextMenuStrip1.Closed += contextMenuStrip1_Closed;
			toolStripStatusLabel2.Text = "修改后请重新读取数据库即可。";
			button1.Enabled = false;
		}

		private void contextMenuStrip1_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			listView2.ContextMenuStrip = contextMenuStrip1;
		}

		private void button43_Click(object sender, EventArgs e)
		{
			刷新();
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{
			ControlPaint.DrawBorder(e.Graphics, panel1.ClientRectangle, Color.Black, 1, ButtonBorderStyle.Solid, Color.Black, 1, ButtonBorderStyle.Solid, Color.Black, 1, ButtonBorderStyle.Solid, Color.Black, 1, ButtonBorderStyle.Solid);
		}

		private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
		{
		}

		private void toolStripMenuItem1_Click(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			int num;
			num = 12;
			try
			{
				if (listView2.Items.Count == 0)
				{
					toolStripStatusLabel1.Text = "请选择数据后在修改。";
				}
				string text;
				text = textBox1.Text;
				int num4;
				num4 = int.Parse(textBox2.Text);
				int num5;
				num5 = int.Parse(textBox3.Text);
				int num6;
				num6 = int.Parse(textBox4.Text);
				int num7;
				num7 = int.Parse(textBox5.Text);
				int num8;
				num8 = int.Parse(textBox6.Text);
				int num9;
				num9 = int.Parse(textBox7.Text);
				int num10;
				num10 = int.Parse(textBox8.Text);
				int num11;
				num11 = int.Parse(textBox9.Text);
				int num2;
				num2 = int.Parse(textBox10.Text);
				int num3;
				num3 = int.Parse(textBox11.Text);
				string text2;
				text2 = "";
				text2 = string.Format("UPDATE TBL_XWWL_SELL  SET FLD_NPCNAME='{1}',FLD_NID={2}, FLD_INDEX={3},FLD_PID={4},FLD_MAGIC0={5},FLD_MAGIC1={6},FLD_MAGIC2={7},FLD_MAGIC3={8},FLD_MAGIC4={9},FLD_需要武勋={10},FLD_MONEY={11} WHERE ID={0}", s_id, text, num4, num5, num6, num8, num9, num10, num11, num2, num3, num7);
				DBA.ExeSqlCommand(text2, "PublicDb");
				SetShot();
				ListView.SelectedIndexCollection selectedIndices;
				selectedIndices = listView2.SelectedIndices;
				listView2.Items[selectedIndices[0]].SubItems[1].Text = textBox1.Text;
				listView2.Items[selectedIndices[0]].SubItems[2].Text = textBox2.Text;
				listView2.Items[selectedIndices[0]].SubItems[3].Text = textBox3.Text;
				listView2.Items[selectedIndices[0]].SubItems[4].Text = textBox4.Text;
				listView2.Items[selectedIndices[0]].SubItems[5].Text = textBox5.Text;
				listView2.Items[selectedIndices[0]].SubItems[6].Text = textBox6.Text;
				listView2.Items[selectedIndices[0]].SubItems[7].Text = textBox7.Text;
				listView2.Items[selectedIndices[0]].SubItems[8].Text = textBox8.Text;
				listView2.Items[selectedIndices[0]].SubItems[9].Text = textBox9.Text;
				listView2.Items[selectedIndices[0]].SubItems[10].Text = textBox10.Text;
				listView2.Items[selectedIndices[0]].SubItems[11].Text = textBox11.Text;
			}
			catch (Exception)
			{
			}
		}

		private void listView2_MouseClick(object sender, MouseEventArgs e)
		{
			if (listView2.SelectedIndices != null && listView2.SelectedIndices.Count > 0)
			{
				ListView.SelectedIndexCollection selectedIndices;
				selectedIndices = listView2.SelectedIndices;
				s_id = listView2.Items[selectedIndices[0]].SubItems[0].Text;
				textBox1.Text = listView2.Items[selectedIndices[0]].SubItems[1].Text;
				textBox2.Text = listView2.Items[selectedIndices[0]].SubItems[2].Text;
				textBox3.Text = listView2.Items[selectedIndices[0]].SubItems[3].Text;
				textBox4.Text = listView2.Items[selectedIndices[0]].SubItems[4].Text;
				textBox5.Text = listView2.Items[selectedIndices[0]].SubItems[5].Text;
				textBox6.Text = listView2.Items[selectedIndices[0]].SubItems[6].Text;
				textBox7.Text = listView2.Items[selectedIndices[0]].SubItems[7].Text;
				textBox8.Text = listView2.Items[selectedIndices[0]].SubItems[8].Text;
				textBox9.Text = listView2.Items[selectedIndices[0]].SubItems[9].Text;
				textBox10.Text = listView2.Items[selectedIndices[0]].SubItems[10].Text;
				textBox11.Text = listView2.Items[selectedIndices[0]].SubItems[11].Text;
				if (!button1.Enabled)
				{
					button1.Enabled = true;
				}
			}
		}

		private void 编辑ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (listView2.SelectedIndices != null && listView2.SelectedIndices.Count > 0)
			{
				ListView.SelectedIndexCollection selectedIndices;
				selectedIndices = listView2.SelectedIndices;
				s_id = listView2.Items[selectedIndices[0]].SubItems[0].Text;
				textBox1.Text = listView2.Items[selectedIndices[0]].SubItems[1].Text;
				textBox2.Text = listView2.Items[selectedIndices[0]].SubItems[2].Text;
				textBox3.Text = listView2.Items[selectedIndices[0]].SubItems[3].Text;
				textBox4.Text = listView2.Items[selectedIndices[0]].SubItems[4].Text;
				textBox5.Text = listView2.Items[selectedIndices[0]].SubItems[5].Text;
				textBox6.Text = listView2.Items[selectedIndices[0]].SubItems[6].Text;
				textBox7.Text = listView2.Items[selectedIndices[0]].SubItems[7].Text;
				textBox8.Text = listView2.Items[selectedIndices[0]].SubItems[8].Text;
				textBox9.Text = listView2.Items[selectedIndices[0]].SubItems[9].Text;
				textBox10.Text = listView2.Items[selectedIndices[0]].SubItems[10].Text;
				textBox11.Text = listView2.Items[selectedIndices[0]].SubItems[11].Text;
			}
		}

		private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int num;
			num = 5;
			if (listView2.SelectedIndices != null && listView2.SelectedIndices.Count > 0)
			{
				ListView.SelectedIndexCollection selectedIndices;
				selectedIndices = listView2.SelectedIndices;
				string text;
				text = listView2.Items[selectedIndices[0]].Text;
				string string_;
				string_ = "delete from tbl_xwwl_sell where id =" + text;
				DBA.ExeSqlCommand(string_, "PublicDb");
				刷新();
			}
		}

		public void 刷新()
		{
			int num;
			num = 11;
			try
			{
				listView2.Items.Clear();
				string string_;
				string_ = "select * from tbl_xwwl_sell";
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					ListViewItem listViewItem;
					listViewItem = new ListViewItem();
					listViewItem.SubItems.Clear();
					listViewItem.SubItems[0].Text = dBToDataTable.Rows[i]["id"].ToString();
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_NPCNAME"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_NID"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_INDEX"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_PID"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_MONEY"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_MAGIC0"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_MAGIC1"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_MAGIC2"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_MAGIC3"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_MAGIC4"].ToString());
					listViewItem.SubItems.Add(dBToDataTable.Rows[i]["FLD_需要武勋"].ToString());
					listView2.Items.Add(listViewItem);
				}
			}
			catch (Exception)
			{
				throw;
			}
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
			num = 9;
			DataTable dataTable;
			dataTable = null;
			int num2;
			num2 = 0;
			string arg;
			arg = "";
			string text;
			text = comboBox11.Text;
			switch (ComputeStringHash(text))
			{
			case 963180387u:
				if (text == "武器")
				{
					arg = "4";
				}
				break;
			case 867671693u:
				if (text == "衣服")
				{
					arg = "1";
				}
				break;
			case 477010303u:
				if (text == "门甲")
				{
					arg = "14";
				}
				break;
			case 1895148392u:
				if (text == "护手")
				{
					arg = "2";
				}
				break;
			case 1618293597u:
				if (text == "弓箭")
				{
					arg = "13";
				}
				break;
			case 1502406078u:
				if (text == "项链")
				{
					arg = "7";
				}
				break;
			case 3393768302u:
				if (text == "鞋子")
				{
					arg = "5";
				}
				break;
			case 3322318871u:
				if (text == "耳环")
				{
					arg = "8";
				}
				break;
			case 2913798006u:
				if (text == "戒指")
				{
					arg = "10";
				}
				break;
			case 4183737334u:
				if (text == "内甲")
				{
					arg = "6";
				}
				break;
			case 3578152463u:
				if (text == "宝宝")
				{
					arg = "15";
				}
				break;
			case 3558870252u:
				if (text == "披风")
				{
					arg = "12";
				}
				break;
			}
			listBox3.Items.Clear();
			comboBox12.Items.Clear();
			string string_;
			string_ = "select * from TBL_XWWL_ITEM where FLD_RESIDE2='" + arg + "'";
			dataTable = DBA.GetDBToDataTable(string_, "PublicDb");
			for (num2 = 0; num2 < dataTable.Rows.Count; num2++)
			{
				listBox3.Items.Add(dataTable.Rows[num2]["FLD_NAME"].ToString());
				comboBox12.Items.Add(dataTable.Rows[num2]["FLD_PID"].ToString());
			}
			dataTable.Dispose();
		}

		private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			comboBox12.SelectedIndex = listBox3.SelectedIndex;
			textBox4.Text = comboBox12.Text;
		}

		public void SetShot()
		{
			int num;
			num = 4;
			try
			{
				int num2;
				num2 = 0;
				string string_;
				string_ = "SELECT * FROM TBL_XWWL_SELL ORDER BY FLD_INDEX";
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
				if (dBToDataTable == null)
				{
					return;
				}
				if (dBToDataTable.Rows.Count == 0)
				{
					Form1.WriteLine(1, "加载物品商店----没有物品数据");
				}
				else
				{
					World.Shop.Clear();
					for (num2 = 0; num2 < dBToDataTable.Rows.Count; num2++)
					{
						ShopClass shopClass;
						shopClass = new ShopClass();
						shopClass.FLD_NID = int.Parse(dBToDataTable.Rows[num2]["FLD_NID"].ToString());
						shopClass.FLD_INDEX = (int)dBToDataTable.Rows[num2]["FLD_INDEX"];
						shopClass.FLD_PID = int.Parse(dBToDataTable.Rows[num2]["FLD_PID"].ToString());
						shopClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC0"];
						shopClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC1"];
						shopClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC2"];
						shopClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC3"];
						shopClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[num2]["FLD_MAGIC4"];
						shopClass.FLD_MONEY = long.Parse(dBToDataTable.Rows[num2]["FLD_MONEY"].ToString());
						shopClass.需要武勋 = (int)dBToDataTable.Rows[num2]["FLD_需要武勋"];
						World.Shop.Add(shopClass);
					}
				}
				dBToDataTable.Dispose();
			}
			catch (Exception)
			{
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			string text;
			text = textBox1.Text;
			string text2;
			text2 = textBox2.Text;
			string text3;
			text3 = textBox3.Text;
			string text4;
			text4 = textBox4.Text;
			string text5;
			text5 = textBox5.Text;
			string text6;
			text6 = textBox6.Text;
			string text7;
			text7 = "";
			text7 = $"INSERT INTO tbl_xwwl_sell  (FLD_NPCNAME,FLD_NID, FLD_INDEX,FLD_PID,FLD_MONEY,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_需要武勋)VALUES('{textBox1.Text}',{int.Parse(textBox2.Text)},{int.Parse(textBox3.Text)},{int.Parse(textBox4.Text)},{int.Parse(textBox5.Text)},{int.Parse(textBox6.Text)},{int.Parse(textBox7.Text)},{int.Parse(textBox8.Text)},{int.Parse(textBox9.Text)},{int.Parse(textBox10.Text)},{int.Parse(textBox11.Text)})";
			DBA.ExeSqlCommand(text7, "PublicDb");
			SetShot();
			刷新();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			int num;
			num = 2;
			if (listView2.SelectedIndices != null && listView2.SelectedIndices.Count > 0)
			{
				ListView.SelectedIndexCollection selectedIndices;
				selectedIndices = listView2.SelectedIndices;
				string text;
				text = listView2.Items[selectedIndices[0]].Text;
				string string_;
				string_ = "delete from tbl_xwwl_sell where id =" + text;
				DBA.ExeSqlCommand(string_, "PublicDb");
				SetShot();
				刷新();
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
			components = new System.ComponentModel.Container();
			listView2 = new System.Windows.Forms.ListView();
			columnHeader11 = new System.Windows.Forms.ColumnHeader();
			columnHeader12 = new System.Windows.Forms.ColumnHeader();
			columnHeader13 = new System.Windows.Forms.ColumnHeader();
			columnHeader14 = new System.Windows.Forms.ColumnHeader();
			columnHeader15 = new System.Windows.Forms.ColumnHeader();
			columnHeader16 = new System.Windows.Forms.ColumnHeader();
			columnHeader17 = new System.Windows.Forms.ColumnHeader();
			columnHeader1 = new System.Windows.Forms.ColumnHeader();
			columnHeader2 = new System.Windows.Forms.ColumnHeader();
			columnHeader3 = new System.Windows.Forms.ColumnHeader();
			columnHeader4 = new System.Windows.Forms.ColumnHeader();
			columnHeader5 = new System.Windows.Forms.ColumnHeader();
			button43 = new System.Windows.Forms.Button();
			panel1 = new System.Windows.Forms.Panel();
			label7 = new System.Windows.Forms.Label();
			textBox11 = new System.Windows.Forms.TextBox();
			label11 = new System.Windows.Forms.Label();
			label10 = new System.Windows.Forms.Label();
			label9 = new System.Windows.Forms.Label();
			label8 = new System.Windows.Forms.Label();
			textBox10 = new System.Windows.Forms.TextBox();
			textBox9 = new System.Windows.Forms.TextBox();
			textBox8 = new System.Windows.Forms.TextBox();
			textBox7 = new System.Windows.Forms.TextBox();
			textBox6 = new System.Windows.Forms.TextBox();
			label6 = new System.Windows.Forms.Label();
			textBox5 = new System.Windows.Forms.TextBox();
			label2 = new System.Windows.Forms.Label();
			textBox4 = new System.Windows.Forms.TextBox();
			label5 = new System.Windows.Forms.Label();
			textBox3 = new System.Windows.Forms.TextBox();
			label4 = new System.Windows.Forms.Label();
			textBox2 = new System.Windows.Forms.TextBox();
			label3 = new System.Windows.Forms.Label();
			textBox1 = new System.Windows.Forms.TextBox();
			label1 = new System.Windows.Forms.Label();
			button2 = new System.Windows.Forms.Button();
			button1 = new System.Windows.Forms.Button();
			contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
			编辑ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			删除ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			label14 = new System.Windows.Forms.Label();
			comboBox12 = new System.Windows.Forms.ComboBox();
			comboBox11 = new System.Windows.Forms.ComboBox();
			label40 = new System.Windows.Forms.Label();
			listBox3 = new System.Windows.Forms.ListBox();
			statusStrip1 = new System.Windows.Forms.StatusStrip();
			toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
			toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
			button3 = new System.Windows.Forms.Button();
			panel1.SuspendLayout();
			contextMenuStrip1.SuspendLayout();
			statusStrip1.SuspendLayout();
			SuspendLayout();
			listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[12]
			{
				columnHeader11,
				columnHeader12,
				columnHeader13,
				columnHeader14,
				columnHeader15,
				columnHeader16,
				columnHeader17,
				columnHeader1,
				columnHeader2,
				columnHeader3,
				columnHeader4,
				columnHeader5
			});
			listView2.FullRowSelect = true;
			listView2.GridLines = true;
			listView2.HideSelection = false;
			listView2.Location = new System.Drawing.Point(29, 37);
			listView2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			listView2.Name = "listView2";
			listView2.Size = new System.Drawing.Size(532, 445);
			listView2.TabIndex = 1;
			listView2.UseCompatibleStateImageBehavior = false;
			listView2.View = System.Windows.Forms.View.Details;
			listView2.MouseClick += new System.Windows.Forms.MouseEventHandler(listView2_MouseClick);
			columnHeader11.Text = "id";
			columnHeader11.Width = 40;
			columnHeader12.Text = "NPCname";
			columnHeader12.Width = 84;
			columnHeader13.Text = "NPCID";
			columnHeader13.Width = 68;
			columnHeader14.Text = "location";
			columnHeader14.Width = 76;
			columnHeader15.Text = "Item ID";
			columnHeader15.Width = 73;
			columnHeader16.Text = "price";
			columnHeader16.Width = 73;
			columnHeader17.Text = "属性1";
			columnHeader17.Width = 71;
			columnHeader1.Text = "属性2";
			columnHeader2.Text = "属性3";
			columnHeader3.Text = "属性4";
			columnHeader4.Text = "属性5";
			columnHeader5.Text = "需要武勋";
			button43.Location = new System.Drawing.Point(21, 495);
			button43.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			button43.Name = "button43";
			button43.Size = new System.Drawing.Size(100, 31);
			button43.TabIndex = 3;
			button43.Text = "View";
			button43.UseVisualStyleBackColor = true;
			button43.Click += new System.EventHandler(button43_Click);
			panel1.Controls.Add(label7);
			panel1.Controls.Add(textBox11);
			panel1.Controls.Add(label11);
			panel1.Controls.Add(label10);
			panel1.Controls.Add(label9);
			panel1.Controls.Add(label8);
			panel1.Controls.Add(textBox10);
			panel1.Controls.Add(textBox9);
			panel1.Controls.Add(textBox8);
			panel1.Controls.Add(textBox7);
			panel1.Controls.Add(textBox6);
			panel1.Controls.Add(label6);
			panel1.Controls.Add(textBox5);
			panel1.Controls.Add(label2);
			panel1.Controls.Add(textBox4);
			panel1.Controls.Add(label5);
			panel1.Controls.Add(textBox3);
			panel1.Controls.Add(label4);
			panel1.Controls.Add(textBox2);
			panel1.Controls.Add(label3);
			panel1.Controls.Add(textBox1);
			panel1.Controls.Add(label1);
			panel1.Location = new System.Drawing.Point(592, 16);
			panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			panel1.Name = "panel1";
			panel1.Size = new System.Drawing.Size(336, 496);
			panel1.TabIndex = 4;
			panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
			label7.AutoSize = true;
			label7.Location = new System.Drawing.Point(32, 397);
			label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(51, 17);
			label7.TabIndex = 24;
			label7.Text = "Wuxun";
			textBox11.Location = new System.Drawing.Point(151, 388);
			textBox11.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox11.Name = "textBox11";
			textBox11.Size = new System.Drawing.Size(171, 22);
			textBox11.TabIndex = 23;
			label11.AutoSize = true;
			label11.Location = new System.Drawing.Point(32, 363);
			label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label11.Name = "label11";
			label11.Size = new System.Drawing.Size(44, 17);
			label11.TabIndex = 22;
			label11.Text = "属性5";
			label10.AutoSize = true;
			label10.Location = new System.Drawing.Point(32, 327);
			label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label10.Name = "label10";
			label10.Size = new System.Drawing.Size(44, 17);
			label10.TabIndex = 21;
			label10.Text = "属性4";
			label9.AutoSize = true;
			label9.Location = new System.Drawing.Point(32, 291);
			label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label9.Name = "label9";
			label9.Size = new System.Drawing.Size(44, 17);
			label9.TabIndex = 20;
			label9.Text = "属性3";
			label8.AutoSize = true;
			label8.Location = new System.Drawing.Point(32, 255);
			label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label8.Name = "label8";
			label8.Size = new System.Drawing.Size(44, 17);
			label8.TabIndex = 19;
			label8.Text = "属性2";
			textBox10.Location = new System.Drawing.Point(151, 351);
			textBox10.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox10.Name = "textBox10";
			textBox10.Size = new System.Drawing.Size(171, 22);
			textBox10.TabIndex = 18;
			textBox9.Location = new System.Drawing.Point(151, 315);
			textBox9.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox9.Name = "textBox9";
			textBox9.Size = new System.Drawing.Size(171, 22);
			textBox9.TabIndex = 17;
			textBox8.Location = new System.Drawing.Point(151, 279);
			textBox8.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox8.Name = "textBox8";
			textBox8.Size = new System.Drawing.Size(171, 22);
			textBox8.TabIndex = 16;
			textBox7.Location = new System.Drawing.Point(151, 243);
			textBox7.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox7.Name = "textBox7";
			textBox7.Size = new System.Drawing.Size(171, 22);
			textBox7.TabIndex = 15;
			textBox6.Location = new System.Drawing.Point(151, 207);
			textBox6.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox6.Name = "textBox6";
			textBox6.Size = new System.Drawing.Size(171, 22);
			textBox6.TabIndex = 12;
			label6.AutoSize = true;
			label6.Location = new System.Drawing.Point(32, 219);
			label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(44, 17);
			label6.TabIndex = 11;
			label6.Text = "属性1";
			textBox5.Location = new System.Drawing.Point(151, 171);
			textBox5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox5.Name = "textBox5";
			textBox5.Size = new System.Drawing.Size(171, 22);
			textBox5.TabIndex = 10;
			label2.AutoSize = true;
			label2.Location = new System.Drawing.Point(32, 183);
			label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label2.Name = "label2";
			label2.Size = new System.Drawing.Size(39, 17);
			label2.TabIndex = 9;
			label2.Text = "price";
			textBox4.Location = new System.Drawing.Point(151, 135);
			textBox4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox4.Name = "textBox4";
			textBox4.Size = new System.Drawing.Size(171, 22);
			textBox4.TabIndex = 8;
			label5.AutoSize = true;
			label5.Location = new System.Drawing.Point(32, 147);
			label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(54, 17);
			label5.TabIndex = 7;
			label5.Text = "ItemsID";
			textBox3.Location = new System.Drawing.Point(151, 99);
			textBox3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox3.Name = "textBox3";
			textBox3.Size = new System.Drawing.Size(171, 22);
			textBox3.TabIndex = 6;
			label4.AutoSize = true;
			label4.Location = new System.Drawing.Point(32, 111);
			label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label4.Name = "label4";
			label4.Size = new System.Drawing.Size(57, 17);
			label4.TabIndex = 5;
			label4.Text = "location";
			textBox2.Location = new System.Drawing.Point(151, 63);
			textBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox2.Name = "textBox2";
			textBox2.Size = new System.Drawing.Size(171, 22);
			textBox2.TabIndex = 4;
			label3.AutoSize = true;
			label3.Location = new System.Drawing.Point(32, 75);
			label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(47, 17);
			label3.TabIndex = 3;
			label3.Text = "NPCid";
			textBox1.Location = new System.Drawing.Point(151, 27);
			textBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox1.Name = "textBox1";
			textBox1.Size = new System.Drawing.Size(171, 22);
			textBox1.TabIndex = 1;
			label1.AutoSize = true;
			label1.Location = new System.Drawing.Point(32, 39);
			label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(79, 17);
			label1.TabIndex = 0;
			label1.Text = "NPC name ";
			button2.Location = new System.Drawing.Point(951, 437);
			button2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			button2.Name = "button2";
			button2.Size = new System.Drawing.Size(157, 31);
			button2.TabIndex = 14;
			button2.Text = "Increase";
			button2.UseVisualStyleBackColor = true;
			button2.Click += new System.EventHandler(button2_Click);
			button1.Location = new System.Drawing.Point(951, 399);
			button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			button1.Name = "button1";
			button1.Size = new System.Drawing.Size(161, 31);
			button1.TabIndex = 13;
			button1.Text = "Save changes";
			button1.UseVisualStyleBackColor = true;
			button1.Click += new System.EventHandler(button1_Click);
			contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2]
			{
				编辑ToolStripMenuItem,
				删除ToolStripMenuItem
			});
			contextMenuStrip1.Name = "contextMenuStrip1";
			contextMenuStrip1.Size = new System.Drawing.Size(111, 52);
			编辑ToolStripMenuItem.Name = "编辑ToolStripMenuItem";
			编辑ToolStripMenuItem.Size = new System.Drawing.Size(110, 24);
			编辑ToolStripMenuItem.Text = "编辑";
			编辑ToolStripMenuItem.Click += new System.EventHandler(编辑ToolStripMenuItem_Click);
			删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
			删除ToolStripMenuItem.Size = new System.Drawing.Size(110, 24);
			删除ToolStripMenuItem.Text = "删除";
			删除ToolStripMenuItem.Click += new System.EventHandler(删除ToolStripMenuItem_Click);
			label14.AutoSize = true;
			label14.Location = new System.Drawing.Point(935, 280);
			label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label14.Name = "label14";
			label14.Size = new System.Drawing.Size(51, 17);
			label14.TabIndex = 42;
			label14.Text = "Item ID";
			comboBox12.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox12.FormattingEnabled = true;
			comboBox12.Location = new System.Drawing.Point(936, 316);
			comboBox12.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			comboBox12.Name = "comboBox12";
			comboBox12.Size = new System.Drawing.Size(171, 24);
			comboBox12.TabIndex = 41;
			comboBox11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox11.FormattingEnabled = true;
			comboBox11.Items.AddRange(new object[13]
			{
				"衣服",
				"护手",
				"鞋子",
				"武器",
				"内甲",
				"耳环",
				"项链",
				"戒指",
				"披风",
				"门甲",
				"宝宝",
				"弓箭",
				"其他"
			});
			comboBox11.Location = new System.Drawing.Point(936, 39);
			comboBox11.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			comboBox11.MaxDropDownItems = 20;
			comboBox11.Name = "comboBox11";
			comboBox11.Size = new System.Drawing.Size(171, 24);
			comboBox11.TabIndex = 40;
			comboBox11.SelectedIndexChanged += new System.EventHandler(comboBox11_SelectedIndexChanged);
			label40.AutoSize = true;
			label40.Location = new System.Drawing.Point(933, 16);
			label40.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label40.Name = "label40";
			label40.Size = new System.Drawing.Size(55, 17);
			label40.TabIndex = 39;
			label40.Text = "Item list";
			listBox3.FormattingEnabled = true;
			listBox3.ItemHeight = 16;
			listBox3.Location = new System.Drawing.Point(936, 73);
			listBox3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			listBox3.Name = "listBox3";
			listBox3.Size = new System.Drawing.Size(171, 180);
			listBox3.TabIndex = 38;
			listBox3.SelectedIndexChanged += new System.EventHandler(listBox3_SelectedIndexChanged);
			statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2]
			{
				toolStripStatusLabel1,
				toolStripStatusLabel2
			});
			statusStrip1.Location = new System.Drawing.Point(0, 546);
			statusStrip1.Name = "statusStrip1";
			statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
			statusStrip1.Size = new System.Drawing.Size(1128, 26);
			statusStrip1.TabIndex = 43;
			statusStrip1.Text = "statusStrip1";
			toolStripStatusLabel1.ForeColor = System.Drawing.Color.Black;
			toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			toolStripStatusLabel1.Size = new System.Drawing.Size(89, 20);
			toolStripStatusLabel1.Text = "信息提示：";
			toolStripStatusLabel2.ForeColor = System.Drawing.Color.Red;
			toolStripStatusLabel2.Name = "toolStripStatusLabel2";
			toolStripStatusLabel2.Size = new System.Drawing.Size(151, 20);
			toolStripStatusLabel2.Text = "toolStripStatusLabel2";
			button3.Location = new System.Drawing.Point(951, 481);
			button3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			button3.Name = "button3";
			button3.Size = new System.Drawing.Size(157, 31);
			button3.TabIndex = 44;
			button3.Text = "Deletion";
			button3.UseVisualStyleBackColor = true;
			button3.Click += new System.EventHandler(button3_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(1128, 572);
			base.Controls.Add(button3);
			base.Controls.Add(statusStrip1);
			base.Controls.Add(label14);
			base.Controls.Add(comboBox12);
			base.Controls.Add(comboBox11);
			base.Controls.Add(label40);
			base.Controls.Add(listBox3);
			base.Controls.Add(panel1);
			base.Controls.Add(button1);
			base.Controls.Add(button2);
			base.Controls.Add(listView2);
			base.Controls.Add(button43);
			base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			base.Name = "SELL";
			Text = "商店数据修改";
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			contextMenuStrip1.ResumeLayout(false);
			statusStrip1.ResumeLayout(false);
			statusStrip1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}
	}
}
