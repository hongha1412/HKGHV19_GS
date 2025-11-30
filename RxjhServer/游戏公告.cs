using RxjhServer.DbClss;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
	public class 游戏公告 : Form
	{
		private IContainer components;

		private Label label118;

		private TextBox textBox60;

		private Label label117;

		private TextBox textBox59;

		private Button button42;

		private Button button41;

		private Button button40;

		private Button button39;

		private ListBox listBox17;

		private Label label116;

		private DateTimePicker dateTimePicker1;

		public 游戏公告()
		{
			InitializeComponent();
		}

		private void button39_Click(object sender, EventArgs e)
		{
			selectgg();
		}

		private void selectgg()
		{
			int num;
			num = 0;
			try
			{
				string string_;
				string_ = "select * from tbl_xwwl_gg";
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
				listBox17.Items.Clear();
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					listBox17.Items.Add(dBToDataTable.Rows[i]["txt"].ToString());
				}
				dBToDataTable.Dispose();
			}
			catch
			{
			}
		}

		private void button40_Click(object sender, EventArgs e)
		{
			int num;
			num = 14;
			if (textBox59.Text.Length == 0)
			{
				MessageBox.Show("公告内容不可以为空");
				return;
			}
			string string_;
			string_ = "INSERT into TBL_XWWL_Gg(txt,type)values('" + textBox59.Text + "'," + textBox60.Text + ")";
			DBA.ExeSqlCommand(string_, "PublicDb");
			selectgg();
		}

		private void button41_Click(object sender, EventArgs e)
		{
			int num;
			num = 5;
			if (listBox17.SelectedIndex < 0)
			{
				MessageBox.Show("请选择要删除的公告");
				return;
			}
			string string_;
			string_ = "DELETE TBL_XWWL_GG WHERE TXT='" + textBox59.Text + "'";
			DBA.ExeSqlCommand(string_, "PublicDb");
			selectgg();
		}

		private void button42_Click(object sender, EventArgs e)
		{
			string string_;
			string_ = "update TBL_XWWL_GG SET txt='" + textBox59.Text + "',type='" + textBox60.Text + "' where txt='" + listBox17.Text + "' AND TYPE='" + textBox60.Text + "'";
			DBA.ExeSqlCommand(string_, "PublicDb");
			selectgg();
		}

		private void textBox59_TextChanged(object sender, EventArgs e)
		{
		}

		private void listBox17_SelectedIndexChanged(object sender, EventArgs e)
		{
			string string_;
			string_ = "select * from tbl_xwwl_gg where txt='" + listBox17.Text + "'";
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
			textBox60.Text = dBToDataTable.Rows[0]["type"].ToString();
			textBox59.Text = listBox17.Text;
			dBToDataTable.Dispose();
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
			label118 = new System.Windows.Forms.Label();
			textBox60 = new System.Windows.Forms.TextBox();
			label117 = new System.Windows.Forms.Label();
			textBox59 = new System.Windows.Forms.TextBox();
			button42 = new System.Windows.Forms.Button();
			button41 = new System.Windows.Forms.Button();
			button40 = new System.Windows.Forms.Button();
			button39 = new System.Windows.Forms.Button();
			listBox17 = new System.Windows.Forms.ListBox();
			label116 = new System.Windows.Forms.Label();
			dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			SuspendLayout();
			label118.AutoSize = true;
			label118.Location = new System.Drawing.Point(229, 14);
			label118.Name = "label118";
			label118.Size = new System.Drawing.Size(53, 12);
			label118.TabIndex = 19;
			label118.Text = "公告内容";
			textBox60.Location = new System.Drawing.Point(173, 149);
			textBox60.Name = "textBox60";
			textBox60.Size = new System.Drawing.Size(44, 21);
			textBox60.TabIndex = 18;
			textBox60.Text = "0";
			label117.AutoSize = true;
			label117.Location = new System.Drawing.Point(138, 154);
			label117.Name = "label117";
			label117.Size = new System.Drawing.Size(29, 12);
			label117.TabIndex = 17;
			label117.Text = "类型";
			textBox59.Location = new System.Drawing.Point(219, 33);
			textBox59.Multiline = true;
			textBox59.Name = "textBox59";
			textBox59.Size = new System.Drawing.Size(373, 168);
			textBox59.TabIndex = 16;
			textBox59.TextChanged += new System.EventHandler(textBox59_TextChanged);
			button42.Location = new System.Drawing.Point(138, 116);
			button42.Name = "button42";
			button42.Size = new System.Drawing.Size(75, 23);
			button42.TabIndex = 15;
			button42.Text = "修改";
			button42.UseVisualStyleBackColor = true;
			button42.Click += new System.EventHandler(button42_Click);
			button41.Location = new System.Drawing.Point(138, 87);
			button41.Name = "button41";
			button41.Size = new System.Drawing.Size(75, 23);
			button41.TabIndex = 14;
			button41.Text = "删除";
			button41.UseVisualStyleBackColor = true;
			button41.Click += new System.EventHandler(button41_Click);
			button40.Location = new System.Drawing.Point(138, 58);
			button40.Name = "button40";
			button40.Size = new System.Drawing.Size(75, 23);
			button40.TabIndex = 13;
			button40.Text = "添加";
			button40.UseVisualStyleBackColor = true;
			button40.Click += new System.EventHandler(button40_Click);
			button39.Location = new System.Drawing.Point(138, 29);
			button39.Name = "button39";
			button39.Size = new System.Drawing.Size(75, 23);
			button39.TabIndex = 12;
			button39.Text = "查看";
			button39.UseVisualStyleBackColor = true;
			button39.Click += new System.EventHandler(button39_Click);
			listBox17.FormattingEnabled = true;
			listBox17.ItemHeight = 12;
			listBox17.Location = new System.Drawing.Point(12, 31);
			listBox17.Name = "listBox17";
			listBox17.Size = new System.Drawing.Size(120, 172);
			listBox17.TabIndex = 11;
			listBox17.SelectedIndexChanged += new System.EventHandler(listBox17_SelectedIndexChanged);
			label116.AutoSize = true;
			label116.Location = new System.Drawing.Point(14, 14);
			label116.Name = "label116";
			label116.Size = new System.Drawing.Size(53, 12);
			label116.TabIndex = 10;
			label116.Text = "公告列表";
			dateTimePicker1.Location = new System.Drawing.Point(288, 7);
			dateTimePicker1.Name = "dateTimePicker1";
			dateTimePicker1.Size = new System.Drawing.Size(200, 21);
			dateTimePicker1.TabIndex = 20;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(613, 233);
			base.Controls.Add(dateTimePicker1);
			base.Controls.Add(label118);
			base.Controls.Add(textBox60);
			base.Controls.Add(label117);
			base.Controls.Add(textBox59);
			base.Controls.Add(button42);
			base.Controls.Add(button41);
			base.Controls.Add(button40);
			base.Controls.Add(button39);
			base.Controls.Add(listBox17);
			base.Controls.Add(label116);
			base.Name = "游戏公告";
			Text = "游戏公告";
			ResumeLayout(false);
			PerformLayout();
		}
	}
}
