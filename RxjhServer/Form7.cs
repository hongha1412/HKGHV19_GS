using RxjhServer.DbClss;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace RxjhServer
{
	public class Form7 : Form
	{
		private IContainer components;

		private GroupBox groupBox3;

		private Button button2;

		private TextBox textBox15;

		private RadioButton radioButton2;

		private RadioButton radioButton1;

		private Label label28;

		private Label label27;

		private GroupBox groupBox2;

		private Label label20;

		private Button button1;

		private TextBox textBox14;

		private TextBox textBox21;

		private TextBox textBox22;

		private TextBox textBox23;

		private TextBox textBox24;

		private TextBox textBox25;

		private TextBox textBox26;

		private TextBox textBox13;

		private TextBox textBox12;

		private TextBox textBox11;

		private TextBox textBox10;

		private TextBox textBox9;

		private TextBox textBox8;

		private TextBox textBox7;

		private TextBox textBox6;

		private TextBox textBox5;

		private TextBox textBox4;

		private TextBox textBox3;

		private TextBox textBox2;

		private TextBox textBox1;

		private Label label25;

		private Label label19;

		private Label label18;

		private Label label17;

		private Label label16;

		private Label label15;

		private Label label14;

		private Label label13;

		private Label label12;

		private Label label11;

		private Label label10;

		private Label label9;

		private Label label8;

		private Label label7;

		private Label label6;

		private Label label5;

		private Label label4;

		private Label label3;

		private Label label2;

		private Label label1;

		private GroupBox groupBox1;

		private ListBox listBox1;

		private Button button3;

		private TextBox textBox16;

		private Label label21;

		public Form7()
		{
			InitializeComponent();
			label28.Text = "0";
		}

		private void 刷新()
		{
			int num;
			num = 6;
			listBox1.Items.Clear();
			string string_;
			string_ = "select FLD_NAME from TBL_XWWL_ITEM";
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
			for (int i = 0; i < dBToDataTable.Rows.Count; i++)
			{
				listBox1.Items.Add(dBToDataTable.Rows[i]["FLD_NAME"].ToString());
			}
			label28.Text = dBToDataTable.Rows.Count.ToString();
			dBToDataTable.Dispose();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			int num;
			num = 5;
			listBox1.Items.Clear();
			string string_;
			string_ = "select FLD_NAME from TBL_XWWL_ITEM";
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
			for (int i = 0; i < dBToDataTable.Rows.Count; i++)
			{
				listBox1.Items.Add(dBToDataTable.Rows[i]["FLD_NAME"].ToString());
			}
			label28.Text = dBToDataTable.Rows.Count.ToString();
			dBToDataTable.Dispose();
		}

		private void listBox1_SelectedValueChanged(object sender, EventArgs e)
		{
			int num;
			num = 12;
			string string_;
			string_ = "select * from TBL_XWWL_ITEM where FLD_NAME='" + listBox1.Text + "'";
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string_, "PublicDb");
			if (dBToDataTable.Rows.Count > 0)
			{
				textBox1.Text = dBToDataTable.Rows[0]["FLD_PID"].ToString();
				textBox2.Text = dBToDataTable.Rows[0]["FLD_QUESTITEM"].ToString();
				textBox3.Text = dBToDataTable.Rows[0]["FLD_Name"].ToString();
				textBox4.Text = dBToDataTable.Rows[0]["FLD_NJ"].ToString();
				textBox5.Text = dBToDataTable.Rows[0]["FLD_RESIDE1"].ToString();
				textBox6.Text = dBToDataTable.Rows[0]["FLD_RESIDE2"].ToString();
				textBox7.Text = dBToDataTable.Rows[0]["FLD_SEX"].ToString();
				textBox8.Text = dBToDataTable.Rows[0]["FLD_DF"].ToString();
				textBox9.Text = dBToDataTable.Rows[0]["FLD_AT1"].ToString();
				textBox10.Text = dBToDataTable.Rows[0]["FLD_AT2"].ToString();
				textBox11.Text = dBToDataTable.Rows[0]["FLD_LEVEL"].ToString();
				textBox12.Text = dBToDataTable.Rows[0]["FLD_JOB_LEVEL"].ToString();
				textBox13.Text = dBToDataTable.Rows[0]["FLD_ZX"].ToString();
				textBox14.Text = dBToDataTable.Rows[0]["FLD_DES"].ToString();
				textBox21.Text = dBToDataTable.Rows[0]["FLD_TYPE"].ToString();
				textBox22.Text = dBToDataTable.Rows[0]["FLD_WEIGHT"].ToString();
				textBox23.Text = dBToDataTable.Rows[0]["FLD_MONEY"].ToString();
				textBox24.Text = dBToDataTable.Rows[0]["FLD_EL"].ToString();
				textBox25.Text = dBToDataTable.Rows[0]["FLD_WXJD"].ToString();
				textBox26.Text = dBToDataTable.Rows[0]["FLD_WX"].ToString();
			}
			dBToDataTable.Dispose();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			int num;
			num = 4;
			int num2;
			num2 = 0;
			num2 = 7;
			DataTable dataTable;
			dataTable = null;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			if (listBox1.Items.Count == 0)
			{
				num2 = 5;
				MessageBox.Show("请先查询数据!", "提示");
				return;
			}
			num2 = 1;
			if (textBox15.Text == "")
			{
				num2 = 3;
				MessageBox.Show("请先输入要查询的内容!", "提示");
				return;
			}
			num2 = 8;
			if (radioButton1.Checked)
			{
				num2 = 0;
				try
				{
					num2 = 12;
					int result;
					if (!int.TryParse(textBox15.Text, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result))
					{
						num2 = 0;
						MessageBox.Show("请输入正确的物品ID!", "提示");
						num2 = 16;
					}
					else
					{
						num2 = 15;
						try
						{
							num2 = 1;
							int num5;
							num5 = 1;
							while (true)
							{
								switch ((int.Parse(textBox15.Text) <= 0) ? 2 : 0)
								{
								case 0:
									break;
								case 3:
									return;
								case 2:
									MessageBox.Show("必须是正整数");
									num2 = 3;
									num5 = 3;
									return;
								default:
									continue;
								}
								break;
							}
						}
						catch (FormatException)
						{
							MessageBox.Show("必须是正整数");
							return;
						}
						int num6;
						num6 = Convert.ToInt32(textBox15.Text);
						string string_;
						string_ = $"select * from TBL_XWWL_ITEM where FLD_PID={num6}";
						dataTable = DBA.GetDBToDataTable(string_, "PublicDb");
						num2 = 5;
						if (dataTable.Rows.Count > 0)
						{
							num2 = 14;
							textBox1.Text = dataTable.Rows[0]["FLD_PID"].ToString();
							textBox2.Text = dataTable.Rows[0]["FLD_QUESTITEM"].ToString();
							textBox3.Text = dataTable.Rows[0]["FLD_Name"].ToString();
							textBox4.Text = dataTable.Rows[0]["FLD_NJ"].ToString();
							textBox5.Text = dataTable.Rows[0]["FLD_RESIDE1"].ToString();
							textBox6.Text = dataTable.Rows[0]["FLD_RESIDE2"].ToString();
							textBox7.Text = dataTable.Rows[0]["FLD_SEX"].ToString();
							textBox8.Text = dataTable.Rows[0]["FLD_DF"].ToString();
							textBox9.Text = dataTable.Rows[0]["FLD_AT1"].ToString();
							textBox10.Text = dataTable.Rows[0]["FLD_AT2"].ToString();
							textBox11.Text = dataTable.Rows[0]["FLD_LEVEL"].ToString();
							textBox12.Text = dataTable.Rows[0]["FLD_JOB_LEVEL"].ToString();
							textBox13.Text = dataTable.Rows[0]["FLD_ZX"].ToString();
							textBox14.Text = dataTable.Rows[0]["FLD_DES"].ToString();
							textBox21.Text = dataTable.Rows[0]["FLD_TYPE"].ToString();
							textBox22.Text = dataTable.Rows[0]["FLD_WEIGHT"].ToString();
							textBox23.Text = dataTable.Rows[0]["FLD_MONEY"].ToString();
							textBox24.Text = dataTable.Rows[0]["FLD_EL"].ToString();
							textBox25.Text = dataTable.Rows[0]["FLD_WXJD"].ToString();
							textBox26.Text = dataTable.Rows[0]["FLD_WX"].ToString();
							textBox16.Text = dataTable.Rows[0]["FLD_HEAD_WEAR"].ToString();
							num3 = 0;
							num2 = 13;
							while (true)
							{
								num2 = 10;
								if (num3 >= listBox1.Items.Count)
								{
									break;
								}
								num2 = 7;
								if (!listBox1.Items[num3].Equals(textBox3.Text))
								{
									num3++;
									num2 = 4;
									continue;
								}
								num2 = 9;
								listBox1.SetSelected(num3, true);
								num2 = 6;
								return;
							}
							num2 = 8;
							num2 = 1;
						}
						else
						{
							MessageBox.Show("无此物品,请检查PID是否正确！", "提示");
							num2 = 2;
						}
						dataTable.Dispose();
						num2 = 3;
					}
					num2 = 11;
				}
				catch (Exception ex2)
				{
					MessageBox.Show(ex2.ToString(), "错误");
				}
				return;
			}
			num2 = 2;
			if (radioButton2.Checked)
			{
				num2 = 6;
				try
				{
					bool flag;
					flag = true;
					while (true)
					{
						IL_0aa3:
						string string_2;
						string_2 = "select * from TBL_XWWL_ITEM where FLD_NAME like '%" + textBox15.Text + "%'";
						DataTable dBToDataTable;
						dBToDataTable = DBA.GetDBToDataTable(string_2, "PublicDb");
						num2 = 0;
						int num7;
						num7 = 0;
						bool flag4;
						flag4 = true;
						while (true)
						{
							if (dBToDataTable.Rows.Count > 0)
							{
								num2 = 10;
								num7 = 10;
								bool flag2;
								flag2 = true;
								bool flag5;
								flag5 = true;
								while (true)
								{
									IL_0616:
									textBox1.Text = dBToDataTable.Rows[0]["FLD_PID"].ToString();
									textBox2.Text = dBToDataTable.Rows[0]["FLD_QUESTITEM"].ToString();
									textBox3.Text = dBToDataTable.Rows[0]["FLD_Name"].ToString();
									textBox4.Text = dBToDataTable.Rows[0]["FLD_NJ"].ToString();
									textBox5.Text = dBToDataTable.Rows[0]["FLD_RESIDE1"].ToString();
									textBox6.Text = dBToDataTable.Rows[0]["FLD_RESIDE2"].ToString();
									textBox7.Text = dBToDataTable.Rows[0]["FLD_SEX"].ToString();
									textBox8.Text = dBToDataTable.Rows[0]["FLD_DF"].ToString();
									textBox9.Text = dBToDataTable.Rows[0]["FLD_AT1"].ToString();
									textBox10.Text = dBToDataTable.Rows[0]["FLD_AT2"].ToString();
									textBox11.Text = dBToDataTable.Rows[0]["FLD_LEVEL"].ToString();
									textBox12.Text = dBToDataTable.Rows[0]["FLD_JOB_LEVEL"].ToString();
									textBox13.Text = dBToDataTable.Rows[0]["FLD_ZX"].ToString();
									textBox14.Text = dBToDataTable.Rows[0]["FLD_DES"].ToString();
									textBox21.Text = dBToDataTable.Rows[0]["FLD_TYPE"].ToString();
									textBox22.Text = dBToDataTable.Rows[0]["FLD_WEIGHT"].ToString();
									textBox23.Text = dBToDataTable.Rows[0]["FLD_MONEY"].ToString();
									textBox24.Text = dBToDataTable.Rows[0]["FLD_EL"].ToString();
									textBox25.Text = dBToDataTable.Rows[0]["FLD_WXJD"].ToString();
									textBox26.Text = dBToDataTable.Rows[0]["FLD_WX"].ToString();
									textBox16.Text = dBToDataTable.Rows[0]["FLD_HEAD_WEAR"].ToString();
									num4 = 0;
									num2 = 3;
									num7 = 3;
									bool flag3;
									flag3 = true;
									bool flag6;
									flag6 = true;
									while (true)
									{
										IL_0970:
										num2 = 2;
										num7 = 2;
										while (true)
										{
											switch ((num4 >= listBox1.Items.Count) ? 11 : 6)
											{
											case 1:
												return;
											case 5:
												return;
											case 0:
												break;
											case 10:
												goto IL_0616;
											case 3:
											case 9:
												goto IL_0970;
											case 6:
												if (!listBox1.Items[num4].Equals(textBox3.Text))
												{
													num4++;
													num2 = 9;
													num7 = 9;
													goto IL_0970;
												}
												num2 = 4;
												num7 = 4;
												goto case 4;
											case 4:
												listBox1.SetSelected(num4, true);
												num2 = 1;
												num7 = 1;
												return;
											case 11:
												num2 = 8;
												num7 = 8;
												goto IL_0a8a;
											case 2:
												continue;
											case 7:
											case 8:
												goto IL_0a8a;
											default:
												goto IL_0aa3;
											}
											break;
										}
										break;
									}
									break;
								}
								continue;
							}
							MessageBox.Show("无此物品,请检查物品名是否正确！", "提示");
							num2 = 7;
							num7 = 7;
							goto IL_0a8a;
							IL_0a8a:
							dBToDataTable.Dispose();
							num2 = 5;
							num7 = 5;
							break;
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					MessageBox.Show(ex3.ToString(), "错误");
				}
			}
			else
			{
				MessageBox.Show("请选择查询的类型", "提示");
				num2 = 4;
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			int num;
			num = 1;
			if (listBox1.Items.Count == 0)
			{
				MessageBox.Show("请先查询数据库!", "提示");
				return;
			}
			if (textBox1.Text == "")
			{
				MessageBox.Show("请先选择要修改的物品!", "提示");
				return;
			}
			if (textBox14.Text.Length > 120)
			{
				MessageBox.Show("装备说明不能超过120个文字!");
				return;
			}
			if (textBox3.Text.Length > 15)
			{
				MessageBox.Show("装备名称不能超过15个文字!");
				return;
			}
			try
			{
				string string_;
				string_ = string.Format("UPDATE TBL_XWWL_ITEM  SET FLD_Name='{1}',FLD_RESIDE1={2}, FLD_RESIDE2={3},FLD_SEX={4},FLD_DF={5},FLD_AT1={6},FLD_AT2={7},FLD_LEVEL={8},FLD_JOB_LEVEL={9},FLD_ZX={10},FLD_WEIGHT={11},FLD_MONEY={12},FLD_WXJD={13},FLD_WX={14},FLD_HEAD_WEAR={15} WHERE FLD_PID={0}", int.Parse(textBox1.Text), textBox3.Text, int.Parse(textBox5.Text), int.Parse(textBox6.Text), int.Parse(textBox7.Text), int.Parse(textBox8.Text), int.Parse(textBox9.Text), int.Parse(textBox10.Text), int.Parse(textBox11.Text), int.Parse(textBox12.Text), int.Parse(textBox13.Text), int.Parse(textBox22.Text), int.Parse(textBox23.Text), int.Parse(textBox25.Text), int.Parse(textBox26.Text), int.Parse(textBox16.Text));
				DBA.ExeSqlCommand(string_, "PublicDb");
				MessageBox.Show("修改成功!");
			}
			catch (Exception)
			{
				MessageBox.Show("修改出错!");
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
			groupBox3 = new System.Windows.Forms.GroupBox();
			button2 = new System.Windows.Forms.Button();
			textBox15 = new System.Windows.Forms.TextBox();
			radioButton2 = new System.Windows.Forms.RadioButton();
			radioButton1 = new System.Windows.Forms.RadioButton();
			label28 = new System.Windows.Forms.Label();
			label27 = new System.Windows.Forms.Label();
			groupBox2 = new System.Windows.Forms.GroupBox();
			textBox16 = new System.Windows.Forms.TextBox();
			label21 = new System.Windows.Forms.Label();
			label20 = new System.Windows.Forms.Label();
			button1 = new System.Windows.Forms.Button();
			textBox14 = new System.Windows.Forms.TextBox();
			textBox21 = new System.Windows.Forms.TextBox();
			textBox22 = new System.Windows.Forms.TextBox();
			textBox23 = new System.Windows.Forms.TextBox();
			textBox24 = new System.Windows.Forms.TextBox();
			textBox25 = new System.Windows.Forms.TextBox();
			textBox26 = new System.Windows.Forms.TextBox();
			textBox13 = new System.Windows.Forms.TextBox();
			textBox12 = new System.Windows.Forms.TextBox();
			textBox11 = new System.Windows.Forms.TextBox();
			textBox10 = new System.Windows.Forms.TextBox();
			textBox9 = new System.Windows.Forms.TextBox();
			textBox8 = new System.Windows.Forms.TextBox();
			textBox7 = new System.Windows.Forms.TextBox();
			textBox6 = new System.Windows.Forms.TextBox();
			textBox5 = new System.Windows.Forms.TextBox();
			textBox4 = new System.Windows.Forms.TextBox();
			textBox3 = new System.Windows.Forms.TextBox();
			textBox2 = new System.Windows.Forms.TextBox();
			textBox1 = new System.Windows.Forms.TextBox();
			label25 = new System.Windows.Forms.Label();
			label19 = new System.Windows.Forms.Label();
			label18 = new System.Windows.Forms.Label();
			label17 = new System.Windows.Forms.Label();
			label16 = new System.Windows.Forms.Label();
			label15 = new System.Windows.Forms.Label();
			label14 = new System.Windows.Forms.Label();
			label13 = new System.Windows.Forms.Label();
			label12 = new System.Windows.Forms.Label();
			label11 = new System.Windows.Forms.Label();
			label10 = new System.Windows.Forms.Label();
			label9 = new System.Windows.Forms.Label();
			label8 = new System.Windows.Forms.Label();
			label7 = new System.Windows.Forms.Label();
			label6 = new System.Windows.Forms.Label();
			label5 = new System.Windows.Forms.Label();
			label4 = new System.Windows.Forms.Label();
			label3 = new System.Windows.Forms.Label();
			label2 = new System.Windows.Forms.Label();
			label1 = new System.Windows.Forms.Label();
			groupBox1 = new System.Windows.Forms.GroupBox();
			button3 = new System.Windows.Forms.Button();
			listBox1 = new System.Windows.Forms.ListBox();
			groupBox3.SuspendLayout();
			groupBox2.SuspendLayout();
			groupBox1.SuspendLayout();
			SuspendLayout();
			groupBox3.Controls.Add(button2);
			groupBox3.Controls.Add(textBox15);
			groupBox3.Controls.Add(radioButton2);
			groupBox3.Controls.Add(radioButton1);
			groupBox3.Location = new System.Drawing.Point(12, 9);
			groupBox3.Name = "groupBox3";
			groupBox3.Size = new System.Drawing.Size(785, 48);
			groupBox3.TabIndex = 15;
			groupBox3.TabStop = false;
			groupBox3.Text = "查找";
			button2.Location = new System.Drawing.Point(286, 19);
			button2.Name = "button2";
			button2.Size = new System.Drawing.Size(67, 23);
			button2.TabIndex = 9;
			button2.Text = "确定";
			button2.UseVisualStyleBackColor = true;
			button2.Click += new System.EventHandler(button2_Click);
			textBox15.Location = new System.Drawing.Point(16, 21);
			textBox15.Name = "textBox15";
			textBox15.Size = new System.Drawing.Size(132, 21);
			textBox15.TabIndex = 6;
			radioButton2.AutoSize = true;
			radioButton2.Location = new System.Drawing.Point(216, 22);
			radioButton2.Name = "radioButton2";
			radioButton2.Size = new System.Drawing.Size(59, 16);
			radioButton2.TabIndex = 8;
			radioButton2.TabStop = true;
			radioButton2.Text = "物品名";
			radioButton2.UseVisualStyleBackColor = true;
			radioButton1.AutoSize = true;
			radioButton1.Location = new System.Drawing.Point(169, 22);
			radioButton1.Name = "radioButton1";
			radioButton1.Size = new System.Drawing.Size(41, 16);
			radioButton1.TabIndex = 7;
			radioButton1.TabStop = true;
			radioButton1.Text = "PID";
			radioButton1.UseVisualStyleBackColor = true;
			label28.AutoSize = true;
			label28.ForeColor = System.Drawing.Color.Red;
			label28.Location = new System.Drawing.Point(79, 397);
			label28.Name = "label28";
			label28.Size = new System.Drawing.Size(47, 12);
			label28.TabIndex = 14;
			label28.Text = "label28";
			label27.AutoSize = true;
			label27.Location = new System.Drawing.Point(14, 397);
			label27.Name = "label27";
			label27.Size = new System.Drawing.Size(59, 12);
			label27.TabIndex = 13;
			label27.Text = "物品总数:";
			groupBox2.Controls.Add(textBox16);
			groupBox2.Controls.Add(label21);
			groupBox2.Controls.Add(label20);
			groupBox2.Controls.Add(button1);
			groupBox2.Controls.Add(textBox14);
			groupBox2.Controls.Add(textBox21);
			groupBox2.Controls.Add(textBox22);
			groupBox2.Controls.Add(textBox23);
			groupBox2.Controls.Add(textBox24);
			groupBox2.Controls.Add(textBox25);
			groupBox2.Controls.Add(textBox26);
			groupBox2.Controls.Add(textBox13);
			groupBox2.Controls.Add(textBox12);
			groupBox2.Controls.Add(textBox11);
			groupBox2.Controls.Add(textBox10);
			groupBox2.Controls.Add(textBox9);
			groupBox2.Controls.Add(textBox8);
			groupBox2.Controls.Add(textBox7);
			groupBox2.Controls.Add(textBox6);
			groupBox2.Controls.Add(textBox5);
			groupBox2.Controls.Add(textBox4);
			groupBox2.Controls.Add(textBox3);
			groupBox2.Controls.Add(textBox2);
			groupBox2.Controls.Add(textBox1);
			groupBox2.Controls.Add(label25);
			groupBox2.Controls.Add(label19);
			groupBox2.Controls.Add(label18);
			groupBox2.Controls.Add(label17);
			groupBox2.Controls.Add(label16);
			groupBox2.Controls.Add(label15);
			groupBox2.Controls.Add(label14);
			groupBox2.Controls.Add(label13);
			groupBox2.Controls.Add(label12);
			groupBox2.Controls.Add(label11);
			groupBox2.Controls.Add(label10);
			groupBox2.Controls.Add(label9);
			groupBox2.Controls.Add(label8);
			groupBox2.Controls.Add(label7);
			groupBox2.Controls.Add(label6);
			groupBox2.Controls.Add(label5);
			groupBox2.Controls.Add(label4);
			groupBox2.Controls.Add(label3);
			groupBox2.Controls.Add(label2);
			groupBox2.Controls.Add(label1);
			groupBox2.Location = new System.Drawing.Point(269, 75);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new System.Drawing.Size(528, 421);
			groupBox2.TabIndex = 12;
			groupBox2.TabStop = false;
			groupBox2.Text = "物品属性";
			textBox16.Location = new System.Drawing.Point(356, 193);
			textBox16.Name = "textBox16";
			textBox16.Size = new System.Drawing.Size(136, 21);
			textBox16.TabIndex = 55;
			label21.AutoSize = true;
			label21.Location = new System.Drawing.Point(274, 195);
			label21.Name = "label21";
			label21.Size = new System.Drawing.Size(59, 12);
			label21.TabIndex = 54;
			label21.Text = "头发代码:";
			label20.AutoSize = true;
			label20.Location = new System.Drawing.Point(268, 323);
			label20.Name = "label20";
			label20.Size = new System.Drawing.Size(77, 12);
			label20.TabIndex = 53;
			label20.Text = "注:120字以内";
			button1.Location = new System.Drawing.Point(356, 376);
			button1.Name = "button1";
			button1.Size = new System.Drawing.Size(136, 23);
			button1.TabIndex = 52;
			button1.Text = "修改(重读物品)";
			button1.UseVisualStyleBackColor = true;
			button1.Click += new System.EventHandler(button1_Click);
			textBox14.Location = new System.Drawing.Point(356, 224);
			textBox14.Multiline = true;
			textBox14.Name = "textBox14";
			textBox14.Size = new System.Drawing.Size(136, 136);
			textBox14.TabIndex = 51;
			textBox21.Location = new System.Drawing.Point(356, 163);
			textBox21.Name = "textBox21";
			textBox21.Size = new System.Drawing.Size(136, 21);
			textBox21.TabIndex = 44;
			textBox22.Location = new System.Drawing.Point(356, 135);
			textBox22.Name = "textBox22";
			textBox22.Size = new System.Drawing.Size(136, 21);
			textBox22.TabIndex = 43;
			textBox23.Location = new System.Drawing.Point(356, 107);
			textBox23.Name = "textBox23";
			textBox23.Size = new System.Drawing.Size(136, 21);
			textBox23.TabIndex = 42;
			textBox24.Location = new System.Drawing.Point(356, 79);
			textBox24.Name = "textBox24";
			textBox24.Size = new System.Drawing.Size(136, 21);
			textBox24.TabIndex = 41;
			textBox25.Location = new System.Drawing.Point(356, 51);
			textBox25.Name = "textBox25";
			textBox25.Size = new System.Drawing.Size(136, 21);
			textBox25.TabIndex = 40;
			textBox26.Location = new System.Drawing.Point(356, 23);
			textBox26.Name = "textBox26";
			textBox26.Size = new System.Drawing.Size(136, 21);
			textBox26.TabIndex = 39;
			textBox13.Location = new System.Drawing.Point(108, 350);
			textBox13.Name = "textBox13";
			textBox13.Size = new System.Drawing.Size(136, 21);
			textBox13.TabIndex = 38;
			textBox12.Location = new System.Drawing.Point(108, 323);
			textBox12.Name = "textBox12";
			textBox12.Size = new System.Drawing.Size(136, 21);
			textBox12.TabIndex = 37;
			textBox11.Location = new System.Drawing.Point(108, 296);
			textBox11.Name = "textBox11";
			textBox11.Size = new System.Drawing.Size(136, 21);
			textBox11.TabIndex = 36;
			textBox10.Location = new System.Drawing.Point(108, 269);
			textBox10.Name = "textBox10";
			textBox10.Size = new System.Drawing.Size(136, 21);
			textBox10.TabIndex = 35;
			textBox9.Location = new System.Drawing.Point(108, 242);
			textBox9.Name = "textBox9";
			textBox9.Size = new System.Drawing.Size(136, 21);
			textBox9.TabIndex = 34;
			textBox8.Location = new System.Drawing.Point(108, 215);
			textBox8.Name = "textBox8";
			textBox8.Size = new System.Drawing.Size(136, 21);
			textBox8.TabIndex = 33;
			textBox7.Location = new System.Drawing.Point(108, 188);
			textBox7.Name = "textBox7";
			textBox7.Size = new System.Drawing.Size(136, 21);
			textBox7.TabIndex = 32;
			textBox6.Location = new System.Drawing.Point(108, 161);
			textBox6.Name = "textBox6";
			textBox6.Size = new System.Drawing.Size(136, 21);
			textBox6.TabIndex = 31;
			textBox5.Location = new System.Drawing.Point(108, 134);
			textBox5.Name = "textBox5";
			textBox5.Size = new System.Drawing.Size(136, 21);
			textBox5.TabIndex = 30;
			textBox4.Location = new System.Drawing.Point(108, 107);
			textBox4.Name = "textBox4";
			textBox4.Size = new System.Drawing.Size(136, 21);
			textBox4.TabIndex = 29;
			textBox3.Location = new System.Drawing.Point(108, 80);
			textBox3.Name = "textBox3";
			textBox3.Size = new System.Drawing.Size(136, 21);
			textBox3.TabIndex = 28;
			textBox2.Location = new System.Drawing.Point(108, 53);
			textBox2.Name = "textBox2";
			textBox2.Size = new System.Drawing.Size(136, 21);
			textBox2.TabIndex = 27;
			textBox1.Enabled = false;
			textBox1.Location = new System.Drawing.Point(108, 26);
			textBox1.Name = "textBox1";
			textBox1.Size = new System.Drawing.Size(136, 21);
			textBox1.TabIndex = 26;
			label25.AutoSize = true;
			label25.Location = new System.Drawing.Point(274, 257);
			label25.Name = "label25";
			label25.Size = new System.Drawing.Size(53, 12);
			label25.TabIndex = 24;
			label25.Text = "FLD_DES:";
			label19.AutoSize = true;
			label19.Location = new System.Drawing.Point(274, 161);
			label19.Name = "label19";
			label19.Size = new System.Drawing.Size(59, 12);
			label19.TabIndex = 18;
			label19.Text = "FLD_TYPE:";
			label18.AutoSize = true;
			label18.Location = new System.Drawing.Point(12, 56);
			label18.Name = "label18";
			label18.Size = new System.Drawing.Size(89, 12);
			label18.TabIndex = 17;
			label18.Text = "FLD_QUESTITEM:";
			label17.AutoSize = true;
			label17.Location = new System.Drawing.Point(274, 53);
			label17.Name = "label17";
			label17.Size = new System.Drawing.Size(59, 12);
			label17.TabIndex = 16;
			label17.Text = "FLD_WXJD:";
			label16.AutoSize = true;
			label16.Location = new System.Drawing.Point(274, 26);
			label16.Name = "label16";
			label16.Size = new System.Drawing.Size(47, 12);
			label16.TabIndex = 15;
			label16.Text = "FLD_WX:";
			label15.AutoSize = true;
			label15.Location = new System.Drawing.Point(274, 80);
			label15.Name = "label15";
			label15.Size = new System.Drawing.Size(47, 12);
			label15.TabIndex = 14;
			label15.Text = "FLD_EL:";
			label14.AutoSize = true;
			label14.Location = new System.Drawing.Point(274, 107);
			label14.Name = "label14";
			label14.Size = new System.Drawing.Size(65, 12);
			label14.TabIndex = 13;
			label14.Text = "FLD_MONEY:";
			label13.AutoSize = true;
			label13.Location = new System.Drawing.Point(12, 110);
			label13.Name = "label13";
			label13.Size = new System.Drawing.Size(47, 12);
			label13.TabIndex = 12;
			label13.Text = "FLD_NJ:";
			label12.AutoSize = true;
			label12.Location = new System.Drawing.Point(12, 218);
			label12.Name = "label12";
			label12.Size = new System.Drawing.Size(47, 12);
			label12.TabIndex = 11;
			label12.Text = "FLD_DF:";
			label11.AutoSize = true;
			label11.Location = new System.Drawing.Point(12, 272);
			label11.Name = "label11";
			label11.Size = new System.Drawing.Size(53, 12);
			label11.TabIndex = 10;
			label11.Text = "FLD_AT2:";
			label10.AutoSize = true;
			label10.Location = new System.Drawing.Point(12, 245);
			label10.Name = "label10";
			label10.Size = new System.Drawing.Size(53, 12);
			label10.TabIndex = 9;
			label10.Text = "FLD_AT1:";
			label9.AutoSize = true;
			label9.Location = new System.Drawing.Point(274, 134);
			label9.Name = "label9";
			label9.Size = new System.Drawing.Size(71, 12);
			label9.TabIndex = 8;
			label9.Text = "FLD_WEIGHT:";
			label8.AutoSize = true;
			label8.Location = new System.Drawing.Point(12, 164);
			label8.Name = "label8";
			label8.Size = new System.Drawing.Size(77, 12);
			label8.TabIndex = 7;
			label8.Text = "FLD_RESIDE2:";
			label7.AutoSize = true;
			label7.Location = new System.Drawing.Point(12, 191);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(53, 12);
			label7.TabIndex = 6;
			label7.Text = "FLD_SEX:";
			label6.AutoSize = true;
			label6.Location = new System.Drawing.Point(12, 326);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(89, 12);
			label6.TabIndex = 5;
			label6.Text = "FLD_JOB_LEVEL:";
			label5.AutoSize = true;
			label5.Location = new System.Drawing.Point(12, 299);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(65, 12);
			label5.TabIndex = 4;
			label5.Text = "FLD_LEVEL:";
			label4.AutoSize = true;
			label4.Location = new System.Drawing.Point(12, 137);
			label4.Name = "label4";
			label4.Size = new System.Drawing.Size(77, 12);
			label4.TabIndex = 3;
			label4.Text = "FLD_RESIDE1:";
			label3.AutoSize = true;
			label3.Location = new System.Drawing.Point(12, 353);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(47, 12);
			label3.TabIndex = 2;
			label3.Text = "FLD_ZX:";
			label2.AutoSize = true;
			label2.Location = new System.Drawing.Point(12, 83);
			label2.Name = "label2";
			label2.Size = new System.Drawing.Size(59, 12);
			label2.TabIndex = 1;
			label2.Text = "FLD_NAME:";
			label1.AutoSize = true;
			label1.Location = new System.Drawing.Point(12, 29);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(53, 12);
			label1.TabIndex = 0;
			label1.Text = "FLD_PID:";
			groupBox1.Controls.Add(button3);
			groupBox1.Controls.Add(label28);
			groupBox1.Controls.Add(label27);
			groupBox1.Controls.Add(listBox1);
			groupBox1.Location = new System.Drawing.Point(12, 75);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new System.Drawing.Size(233, 421);
			groupBox1.TabIndex = 11;
			groupBox1.TabStop = false;
			groupBox1.Text = "物品列表";
			button3.Location = new System.Drawing.Point(134, 390);
			button3.Name = "button3";
			button3.Size = new System.Drawing.Size(75, 23);
			button3.TabIndex = 53;
			button3.Text = "查询物品";
			button3.UseVisualStyleBackColor = true;
			button3.Click += new System.EventHandler(button3_Click);
			listBox1.FormattingEnabled = true;
			listBox1.ItemHeight = 12;
			listBox1.Location = new System.Drawing.Point(17, 32);
			listBox1.Name = "listBox1";
			listBox1.Size = new System.Drawing.Size(192, 352);
			listBox1.TabIndex = 1;
			listBox1.SelectedIndexChanged += new System.EventHandler(listBox1_SelectedValueChanged);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(817, 506);
			base.Controls.Add(groupBox3);
			base.Controls.Add(groupBox2);
			base.Controls.Add(groupBox1);
			base.Name = "Form7";
			Text = "物品数据库修改";
			groupBox3.ResumeLayout(false);
			groupBox3.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
		}
	}
}
