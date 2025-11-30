using RxjhServer.DbClss;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace RxjhServer
{
	public class Form10 : Form
	{
		private IContainer components;

		private GroupBox groupBox1;

		private Button button3;

		private Label label28;

		private Label label27;

		private ListBox listBox1;

		private GroupBox groupBox3;

		private Button button2;

		private TextBox textBox15;

		private RadioButton radioButton2;

		private RadioButton radioButton1;

		private GroupBox groupBox2;

		private Label label20;

		private Button button1;

		private TextBox textBox14;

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

		private TextBox textBox1;

		private Label label25;

		private Label label13;

		private Label label12;

		private Label label11;

		private Label label10;

		private Label label8;

		private Label label7;

		private Label label6;

		private Label label5;

		private Label label4;

		private Label label2;

		private Label label1;

		private Button button4;

		private ComboBox comboBox12;

		private ComboBox comboBox11;

		private Label label40;

		private ListBox listBox3;

		private Button button5;

		private TextBox textBox18;

		private Label label16;

		private TextBox textBox17;

		private Label label15;

		private TextBox textBox16;

		private Label label14;

		private TextBox textBox13;

		private Label label9;

		private TextBox textBox2;

		private Label label3;

		public Form10()
		{
			InitializeComponent();
			label28.Text = "0";
		}

		private void 刷新()
		{
			int num;
			num = 8;
			listBox1.Items.Clear();
			string string_;
			string_ = "select FLD_NAME from ITEMSELL";
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string_, "BBG");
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
			num = 19;
			listBox1.Items.Clear();
			string string_;
			string_ = "select FLD_NAME from ITEMSELL";
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string_, "BBG");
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
			num = 15;
			try
			{
				string string_;
				string_ = "select * from ITEMSELL where FLD_NAME='" + listBox1.Text + "'";
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable(string_, "BBG");
				if (dBToDataTable != null)
				{
					textBox1.Text = dBToDataTable.Rows[0]["FLD_PID"].ToString();
					textBox3.Text = dBToDataTable.Rows[0]["FLD_Name"].ToString();
					textBox4.Text = dBToDataTable.Rows[0]["FLD_PRICE"].ToString();
					textBox5.Text = dBToDataTable.Rows[0]["FLD_TYPE"].ToString();
					textBox6.Text = dBToDataTable.Rows[0]["FLD_RETURN"].ToString();
					textBox7.Text = dBToDataTable.Rows[0]["FLD_NUMBER"].ToString();
					textBox8.Text = dBToDataTable.Rows[0]["FLD_MAGIC1"].ToString();
					textBox9.Text = dBToDataTable.Rows[0]["FLD_MAGIC2"].ToString();
					textBox10.Text = dBToDataTable.Rows[0]["FLD_MAGIC3"].ToString();
					textBox11.Text = dBToDataTable.Rows[0]["FLD_MAGIC4"].ToString();
					textBox12.Text = dBToDataTable.Rows[0]["FLD_MAGIC5"].ToString();
					textBox2.Text = dBToDataTable.Rows[0]["FLD_初级附魂"].ToString();
					textBox13.Text = dBToDataTable.Rows[0]["FLD_中级附魂"].ToString();
					textBox16.Text = dBToDataTable.Rows[0]["FLD_进化"].ToString();
					textBox17.Text = dBToDataTable.Rows[0]["FLD_是否绑定"].ToString();
					textBox18.Text = dBToDataTable.Rows[0]["FLD_DAYS"].ToString();
					textBox14.Text = dBToDataTable.Rows[0]["FLD_DESC"].ToString();
				}
				dBToDataTable.Dispose();
			}
			catch (Exception)
			{
				MessageBox.Show("未知错误!", "提示");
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
			num = 14;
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
			textBox1.Text = comboBox12.Text;
			textBox3.Text = listBox3.Text;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			int num;
			num = 3;
			int num2;
			num2 = 0;
			num2 = 2;
			DataTable dataTable;
			dataTable = null;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			if (listBox1.Items.Count == 0)
			{
				num2 = 3;
				MessageBox.Show("请先查询数据!", "提示");
				return;
			}
			num2 = 5;
			if (textBox15.Text == "")
			{
				num2 = 8;
				MessageBox.Show("请先输入要查询的内容!", "提示");
				return;
			}
			num2 = 4;
			if (radioButton1.Checked)
			{
				num2 = 1;
				try
				{
					num2 = 4;
					int result;
					if (!int.TryParse(textBox15.Text, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out result))
					{
						num2 = 6;
						MessageBox.Show("请输入正确的物品ID!", "提示");
						num2 = 8;
					}
					else
					{
						num2 = 16;
						try
						{
							num2 = 0;
							int num5;
							num5 = 0;
							while (true)
							{
								switch ((int.Parse(textBox15.Text) > 0) ? 1 : 3)
								{
								case 1:
									break;
								case 2:
									return;
								case 3:
									MessageBox.Show("必须是正整数");
									num2 = 2;
									num5 = 2;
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
						string_ = $"select * from ITEMSELL where FLD_PID={num6}";
						dataTable = DBA.GetDBToDataTable(string_, "BBG");
						num2 = 1;
						if (dataTable != null)
						{
							num2 = 2;
							textBox1.Text = dataTable.Rows[0]["FLD_PID"].ToString();
							textBox3.Text = dataTable.Rows[0]["FLD_Name"].ToString();
							textBox4.Text = dataTable.Rows[0]["FLD_PRICE"].ToString();
							textBox5.Text = dataTable.Rows[0]["FLD_TYPE"].ToString();
							textBox6.Text = dataTable.Rows[0]["FLD_RETURN"].ToString();
							textBox7.Text = dataTable.Rows[0]["FLD_NUMBER"].ToString();
							textBox8.Text = dataTable.Rows[0]["FLD_MAGIC1"].ToString();
							textBox9.Text = dataTable.Rows[0]["FLD_MAGIC2"].ToString();
							textBox10.Text = dataTable.Rows[0]["FLD_MAGIC3"].ToString();
							textBox11.Text = dataTable.Rows[0]["FLD_MAGIC4"].ToString();
							textBox12.Text = dataTable.Rows[0]["FLD_MAGIC5"].ToString();
							textBox2.Text = dataTable.Rows[0]["FLD_初级附魂"].ToString();
							textBox13.Text = dataTable.Rows[0]["FLD_中级附魂"].ToString();
							textBox16.Text = dataTable.Rows[0]["FLD_进化"].ToString();
							textBox17.Text = dataTable.Rows[0]["FLD_是否绑定"].ToString();
							textBox18.Text = dataTable.Rows[0]["FLD_DAYS"].ToString();
							textBox14.Text = dataTable.Rows[0]["FLD_DESC"].ToString();
							num3 = 0;
							num2 = 12;
							while (true)
							{
								num2 = 11;
								if (num3 >= listBox1.Items.Count)
								{
									break;
								}
								num2 = 3;
								if (!listBox1.Items[num3].Equals(textBox3.Text))
								{
									num3++;
									num2 = 13;
									continue;
								}
								num2 = 14;
								listBox1.SetSelected(num3, true);
								num2 = 0;
								return;
							}
							num2 = 15;
							num2 = 10;
						}
						else
						{
							MessageBox.Show("无此物品,请检查PID是否正确！", "提示");
							num2 = 5;
						}
						dataTable.Dispose();
						num2 = 7;
					}
					num2 = 9;
				}
				catch (Exception ex2)
				{
					MessageBox.Show(ex2.ToString(), "错误");
				}
				return;
			}
			num2 = 0;
			if (radioButton2.Checked)
			{
				num2 = 6;
				try
				{
					bool flag;
					flag = true;
					while (true)
					{
						IL_0949:
						string string_2;
						string_2 = "select * from ITEMSELL where FLD_NAME='" + textBox15.Text + "'";
						DataTable dBToDataTable;
						dBToDataTable = DBA.GetDBToDataTable(string_2, "BBG");
						num2 = 1;
						int num7;
						num7 = 1;
						bool flag4;
						flag4 = true;
						while (true)
						{
							if (dBToDataTable != null)
							{
								num2 = 5;
								num7 = 5;
								bool flag2;
								flag2 = true;
								bool flag5;
								flag5 = true;
								while (true)
								{
									IL_0562:
									textBox1.Text = dBToDataTable.Rows[0]["FLD_PID"].ToString();
									textBox3.Text = dBToDataTable.Rows[0]["FLD_Name"].ToString();
									textBox4.Text = dBToDataTable.Rows[0]["FLD_PRICE"].ToString();
									textBox5.Text = dBToDataTable.Rows[0]["FLD_TYPE"].ToString();
									textBox6.Text = dBToDataTable.Rows[0]["FLD_RETURN"].ToString();
									textBox7.Text = dBToDataTable.Rows[0]["FLD_NUMBER"].ToString();
									textBox8.Text = dBToDataTable.Rows[0]["FLD_MAGIC1"].ToString();
									textBox9.Text = dBToDataTable.Rows[0]["FLD_MAGIC2"].ToString();
									textBox10.Text = dBToDataTable.Rows[0]["FLD_MAGIC3"].ToString();
									textBox11.Text = dBToDataTable.Rows[0]["FLD_MAGIC4"].ToString();
									textBox12.Text = dBToDataTable.Rows[0]["FLD_MAGIC5"].ToString();
									textBox2.Text = dBToDataTable.Rows[0]["FLD_初级附魂"].ToString();
									textBox13.Text = dBToDataTable.Rows[0]["FLD_中级附魂"].ToString();
									textBox16.Text = dBToDataTable.Rows[0]["FLD_进化"].ToString();
									textBox17.Text = dBToDataTable.Rows[0]["FLD_是否绑定"].ToString();
									textBox18.Text = dBToDataTable.Rows[0]["FLD_DAYS"].ToString();
									textBox14.Text = dBToDataTable.Rows[0]["FLD_DESC"].ToString();
									num4 = 0;
									num2 = 11;
									num7 = 11;
									bool flag3;
									flag3 = true;
									bool flag6;
									flag6 = true;
									while (true)
									{
										IL_081e:
										num2 = 0;
										num7 = 0;
										while (true)
										{
											switch ((num4 >= listBox1.Items.Count) ? 4 : 9)
											{
											case 7:
												return;
											case 8:
												return;
											case 1:
												break;
											case 5:
												goto IL_0562;
											case 10:
											case 11:
												goto IL_081e;
											case 9:
												if (!listBox1.Items[num4].Equals(textBox3.Text))
												{
													num2 = 2;
													num7 = 2;
													goto case 2;
												}
												listBox1.SetSelected(num4, true);
												num2 = 6;
												num7 = 6;
												goto IL_0938;
											case 2:
												num4++;
												num2 = 10;
												num7 = 10;
												goto IL_081e;
											case 4:
												num2 = 7;
												num7 = 7;
												return;
											case 0:
												continue;
											case 3:
											case 6:
												goto IL_0938;
											default:
												goto IL_0949;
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
							num2 = 3;
							num7 = 3;
							goto IL_0938;
							IL_0938:
							num2 = 8;
							num7 = 8;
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
				num2 = 7;
			}
		}

		public void 加载百宝阁()
		{
			int num;
			num = 7;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			string string_;
			string_ = "SELECT * FROM ITEMSELL";
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string_, "BBG");
			num2 = 0;
			int num4;
			num4 = 0;
			while (true)
			{
				switch ((dBToDataTable == null) ? 3 : 8)
				{
				case 3:
					return;
				default:
					string_ = "SELECT * FROM ITEMSELL";
					dBToDataTable = DBA.GetDBToDataTable(string_, "BBG");
					num2 = 0;
					num4 = 0;
					continue;
				case 8:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 2;
						num4 = 2;
						goto case 2;
					}
					World.百宝阁属性物品类list.Clear();
					num3 = 0;
					num2 = 6;
					num4 = 6;
					goto case 1;
				case 2:
					Form1.WriteLine(1, "加载百宝阁物品----没有百宝阁数据");
					num2 = 4;
					num4 = 4;
					break;
				case 7:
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
						World.百宝阁属性物品类list.Add(百宝阁类.PID, 百宝阁类);
						num3++;
						num2 = 1;
						num4 = 1;
						goto case 1;
					}
					num2 = 5;
					num4 = 5;
					break;
				case 1:
				case 6:
					num2 = 7;
					num4 = 7;
					goto case 7;
				case 0:
					continue;
				case 4:
				case 5:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			int num;
			num = 3;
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
				string_ = string.Format("UPDATE ITEMSELL  SET FLD_Name='{1}',FLD_PRICE={2}, FLD_TYPE={3},FLD_RETURN={4},FLD_NUMBER={5},FLD_MAGIC1={6},FLD_MAGIC2={7},FLD_MAGIC3={8},FLD_MAGIC4={9},FLD_MAGIC5={10},FLD_DESC='{11}',FLD_初级附魂={12},FLD_中级附魂={13},FLD_进化={14},FLD_是否绑定={15},FLD_DAYS={16} WHERE FLD_PID={0}", int.Parse(textBox1.Text), textBox3.Text, int.Parse(textBox4.Text), int.Parse(textBox5.Text), int.Parse(textBox6.Text), int.Parse(textBox7.Text), int.Parse(textBox8.Text), int.Parse(textBox9.Text), int.Parse(textBox10.Text), int.Parse(textBox11.Text), int.Parse(textBox12.Text), textBox14.Text, int.Parse(textBox2.Text), int.Parse(textBox13.Text), int.Parse(textBox16.Text), int.Parse(textBox17.Text), int.Parse(textBox18.Text));
				DBA.ExeSqlCommand(string_, "BBG");
				MessageBox.Show("修改成功!");
				加载百宝阁();
			}
			catch (Exception)
			{
				MessageBox.Show("修改出错!");
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			int num;
			num = 12;
			int num2;
			num2 = 5;
			if (listBox1.Items.Count == 0)
			{
				num2 = 0;
				MessageBox.Show("请先查询数据库!", "提示");
				return;
			}
			num2 = 8;
			if (textBox1.Text == "")
			{
				num2 = 4;
				MessageBox.Show("请先选择要修改的物品!", "提示");
				return;
			}
			num2 = 7;
			if (textBox14.Text.Length > 120)
			{
				num2 = 2;
				MessageBox.Show("装备说明不能超过120个文字!");
				return;
			}
			num2 = 1;
			if (textBox3.Text.Length > 15)
			{
				num2 = 3;
				MessageBox.Show("装备名称不能超过15个文字!");
				return;
			}
			num2 = 6;
			try
			{
				bool flag;
				flag = true;
				while (true)
				{
					IL_0381:
					int num3;
					num3 = 0;
					num2 = 4;
					int num4;
					num4 = 4;
					bool flag2;
					flag2 = true;
					while (true)
					{
						num2 = 3;
						num4 = 3;
						while (true)
						{
							switch ((num3 >= listBox1.Items.Count) ? 5 : 7)
							{
							case 1:
								return;
							case 2:
								return;
							case 4:
							case 6:
								break;
							case 7:
								if (!listBox1.Items[num3].Equals(textBox3.Text))
								{
									num3++;
									num2 = 6;
									num4 = 6;
									break;
								}
								num2 = 0;
								num4 = 0;
								goto case 0;
							case 5:
							{
								string string_;
								string_ = $"insert INTO ITEMSELL ( FLD_PID,FLD_Name, FLD_PRICE,FLD_TYPE,FLD_RETURN,FLD_NUMBER,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_MAGIC5,FLD_DESC,FLD_初级附魂,FLD_中级附魂,FLD_进化,FLD_是否绑定,FLD_DAYS)VALUES({int.Parse(textBox1.Text)},'{textBox3.Text}',{int.Parse(textBox4.Text)},{int.Parse(textBox5.Text)},{int.Parse(textBox6.Text)},{int.Parse(textBox7.Text)},{int.Parse(textBox8.Text)},{int.Parse(textBox9.Text)},{int.Parse(textBox10.Text)},{int.Parse(textBox11.Text)},{int.Parse(textBox12.Text)},'{textBox14.Text}',{int.Parse(textBox2.Text)},{int.Parse(textBox13.Text)},{int.Parse(textBox16.Text)},{int.Parse(textBox17.Text)},{int.Parse(textBox18.Text)})";
								DBA.ExeSqlCommand(string_, "BBG");
								MessageBox.Show("添加成功!");
								加载百宝阁();
								刷新();
								num2 = 1;
								num4 = 1;
								return;
							}
							case 0:
								MessageBox.Show("物品重复请重新添加!");
								num2 = 2;
								num4 = 2;
								return;
							case 3:
								continue;
							default:
								goto IL_0381;
							}
							break;
						}
					}
				}
			}
			catch (Exception)
			{
				MessageBox.Show("添加出错!");
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			int num;
			num = 5;
			string text;
			text = null;
			if (!string.IsNullOrEmpty(listBox1.Text) && listBox1.Items.Count > 0)
			{
				text = "delete  from ITEMSELL where FLD_NAME='" + listBox1.Text + "'";
				if (DBA.ExeSqlCommand(text, "BBG") == -1)
				{
					MessageBox.Show("删除错误!");
					return;
				}
				加载百宝阁();
				刷新();
				MessageBox.Show("删除成功!");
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
			groupBox1 = new System.Windows.Forms.GroupBox();
			button3 = new System.Windows.Forms.Button();
			label28 = new System.Windows.Forms.Label();
			label27 = new System.Windows.Forms.Label();
			listBox1 = new System.Windows.Forms.ListBox();
			groupBox3 = new System.Windows.Forms.GroupBox();
			button2 = new System.Windows.Forms.Button();
			textBox15 = new System.Windows.Forms.TextBox();
			radioButton2 = new System.Windows.Forms.RadioButton();
			radioButton1 = new System.Windows.Forms.RadioButton();
			groupBox2 = new System.Windows.Forms.GroupBox();
			textBox18 = new System.Windows.Forms.TextBox();
			label16 = new System.Windows.Forms.Label();
			textBox17 = new System.Windows.Forms.TextBox();
			label15 = new System.Windows.Forms.Label();
			textBox16 = new System.Windows.Forms.TextBox();
			label14 = new System.Windows.Forms.Label();
			textBox13 = new System.Windows.Forms.TextBox();
			label9 = new System.Windows.Forms.Label();
			textBox2 = new System.Windows.Forms.TextBox();
			label3 = new System.Windows.Forms.Label();
			button5 = new System.Windows.Forms.Button();
			comboBox12 = new System.Windows.Forms.ComboBox();
			comboBox11 = new System.Windows.Forms.ComboBox();
			label40 = new System.Windows.Forms.Label();
			listBox3 = new System.Windows.Forms.ListBox();
			button4 = new System.Windows.Forms.Button();
			label20 = new System.Windows.Forms.Label();
			button1 = new System.Windows.Forms.Button();
			textBox14 = new System.Windows.Forms.TextBox();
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
			textBox1 = new System.Windows.Forms.TextBox();
			label25 = new System.Windows.Forms.Label();
			label13 = new System.Windows.Forms.Label();
			label12 = new System.Windows.Forms.Label();
			label11 = new System.Windows.Forms.Label();
			label10 = new System.Windows.Forms.Label();
			label8 = new System.Windows.Forms.Label();
			label7 = new System.Windows.Forms.Label();
			label6 = new System.Windows.Forms.Label();
			label5 = new System.Windows.Forms.Label();
			label4 = new System.Windows.Forms.Label();
			label2 = new System.Windows.Forms.Label();
			label1 = new System.Windows.Forms.Label();
			groupBox1.SuspendLayout();
			groupBox3.SuspendLayout();
			groupBox2.SuspendLayout();
			SuspendLayout();
			groupBox1.Controls.Add(button3);
			groupBox1.Controls.Add(label28);
			groupBox1.Controls.Add(label27);
			groupBox1.Controls.Add(listBox1);
			groupBox1.Location = new System.Drawing.Point(12, 78);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new System.Drawing.Size(229, 516);
			groupBox1.TabIndex = 19;
			groupBox1.TabStop = false;
			groupBox1.Text = "物品列表";
			button3.Location = new System.Drawing.Point(120, 476);
			button3.Name = "button3";
			button3.Size = new System.Drawing.Size(75, 23);
			button3.TabIndex = 53;
			button3.Text = "查询物品";
			button3.UseVisualStyleBackColor = true;
			button3.Click += new System.EventHandler(button3_Click);
			label28.AutoSize = true;
			label28.ForeColor = System.Drawing.Color.Red;
			label28.Location = new System.Drawing.Point(65, 483);
			label28.Name = "label28";
			label28.Size = new System.Drawing.Size(47, 12);
			label28.TabIndex = 14;
			label28.Text = "label28";
			label27.AutoSize = true;
			label27.Location = new System.Drawing.Point(0, 483);
			label27.Name = "label27";
			label27.Size = new System.Drawing.Size(59, 12);
			label27.TabIndex = 13;
			label27.Text = "物品总数:";
			listBox1.FormattingEnabled = true;
			listBox1.ItemHeight = 12;
			listBox1.Location = new System.Drawing.Point(17, 32);
			listBox1.Name = "listBox1";
			listBox1.Size = new System.Drawing.Size(192, 436);
			listBox1.TabIndex = 1;
			listBox1.Click += new System.EventHandler(listBox1_SelectedValueChanged);
			groupBox3.Controls.Add(button2);
			groupBox3.Controls.Add(textBox15);
			groupBox3.Controls.Add(radioButton2);
			groupBox3.Controls.Add(radioButton1);
			groupBox3.Location = new System.Drawing.Point(12, 12);
			groupBox3.Name = "groupBox3";
			groupBox3.Size = new System.Drawing.Size(760, 48);
			groupBox3.TabIndex = 21;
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
			groupBox2.Controls.Add(textBox18);
			groupBox2.Controls.Add(label16);
			groupBox2.Controls.Add(textBox17);
			groupBox2.Controls.Add(label15);
			groupBox2.Controls.Add(textBox16);
			groupBox2.Controls.Add(label14);
			groupBox2.Controls.Add(textBox13);
			groupBox2.Controls.Add(label9);
			groupBox2.Controls.Add(textBox2);
			groupBox2.Controls.Add(label3);
			groupBox2.Controls.Add(button5);
			groupBox2.Controls.Add(comboBox12);
			groupBox2.Controls.Add(comboBox11);
			groupBox2.Controls.Add(label40);
			groupBox2.Controls.Add(listBox3);
			groupBox2.Controls.Add(button4);
			groupBox2.Controls.Add(label20);
			groupBox2.Controls.Add(button1);
			groupBox2.Controls.Add(textBox14);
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
			groupBox2.Controls.Add(textBox1);
			groupBox2.Controls.Add(label25);
			groupBox2.Controls.Add(label13);
			groupBox2.Controls.Add(label12);
			groupBox2.Controls.Add(label11);
			groupBox2.Controls.Add(label10);
			groupBox2.Controls.Add(label8);
			groupBox2.Controls.Add(label7);
			groupBox2.Controls.Add(label6);
			groupBox2.Controls.Add(label5);
			groupBox2.Controls.Add(label4);
			groupBox2.Controls.Add(label2);
			groupBox2.Controls.Add(label1);
			groupBox2.Location = new System.Drawing.Point(269, 78);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new System.Drawing.Size(503, 516);
			groupBox2.TabIndex = 20;
			groupBox2.TabStop = false;
			groupBox2.Text = "物品属性";
			textBox18.Location = new System.Drawing.Point(109, 437);
			textBox18.Name = "textBox18";
			textBox18.Size = new System.Drawing.Size(136, 21);
			textBox18.TabIndex = 69;
			label16.AutoSize = true;
			label16.Location = new System.Drawing.Point(13, 440);
			label16.Name = "label16";
			label16.Size = new System.Drawing.Size(59, 12);
			label16.TabIndex = 68;
			label16.Text = "FLD_DAYS:";
			textBox17.Location = new System.Drawing.Point(109, 407);
			textBox17.Name = "textBox17";
			textBox17.Size = new System.Drawing.Size(136, 21);
			textBox17.TabIndex = 67;
			label15.AutoSize = true;
			label15.Location = new System.Drawing.Point(13, 410);
			label15.Name = "label15";
			label15.Size = new System.Drawing.Size(83, 12);
			label15.TabIndex = 66;
			label15.Text = "FLD_是否绑定:";
			textBox16.Location = new System.Drawing.Point(109, 379);
			textBox16.Name = "textBox16";
			textBox16.Size = new System.Drawing.Size(136, 21);
			textBox16.TabIndex = 65;
			label14.AutoSize = true;
			label14.Location = new System.Drawing.Point(13, 382);
			label14.Name = "label14";
			label14.Size = new System.Drawing.Size(59, 12);
			label14.TabIndex = 64;
			label14.Text = "FLD_进化:";
			textBox13.Location = new System.Drawing.Point(108, 350);
			textBox13.Name = "textBox13";
			textBox13.Size = new System.Drawing.Size(136, 21);
			textBox13.TabIndex = 63;
			label9.AutoSize = true;
			label9.Location = new System.Drawing.Point(12, 353);
			label9.Name = "label9";
			label9.Size = new System.Drawing.Size(83, 12);
			label9.TabIndex = 62;
			label9.Text = "FLD_中级附魂:";
			textBox2.Location = new System.Drawing.Point(108, 323);
			textBox2.Name = "textBox2";
			textBox2.Size = new System.Drawing.Size(136, 21);
			textBox2.TabIndex = 61;
			label3.AutoSize = true;
			label3.Location = new System.Drawing.Point(12, 326);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(83, 12);
			label3.TabIndex = 60;
			label3.Text = "FLD_初级附魂:";
			button5.Location = new System.Drawing.Point(108, 478);
			button5.Name = "button5";
			button5.Size = new System.Drawing.Size(75, 23);
			button5.TabIndex = 59;
			button5.Text = "删除";
			button5.UseVisualStyleBackColor = true;
			button5.Click += new System.EventHandler(button5_Click);
			comboBox12.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			comboBox12.FormattingEnabled = true;
			comboBox12.Location = new System.Drawing.Point(339, 337);
			comboBox12.Name = "comboBox12";
			comboBox12.Size = new System.Drawing.Size(129, 20);
			comboBox12.TabIndex = 58;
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
			comboBox11.Location = new System.Drawing.Point(339, 154);
			comboBox11.MaxDropDownItems = 20;
			comboBox11.Name = "comboBox11";
			comboBox11.Size = new System.Drawing.Size(129, 20);
			comboBox11.TabIndex = 57;
			comboBox11.SelectedIndexChanged += new System.EventHandler(comboBox11_SelectedIndexChanged);
			label40.AutoSize = true;
			label40.Location = new System.Drawing.Point(257, 157);
			label40.Name = "label40";
			label40.Size = new System.Drawing.Size(53, 12);
			label40.TabIndex = 56;
			label40.Text = "物品列表";
			listBox3.FormattingEnabled = true;
			listBox3.ItemHeight = 12;
			listBox3.Location = new System.Drawing.Point(339, 180);
			listBox3.Name = "listBox3";
			listBox3.Size = new System.Drawing.Size(129, 136);
			listBox3.TabIndex = 55;
			listBox3.SelectedIndexChanged += new System.EventHandler(listBox3_SelectedIndexChanged);
			button4.Location = new System.Drawing.Point(211, 476);
			button4.Name = "button4";
			button4.Size = new System.Drawing.Size(75, 23);
			button4.TabIndex = 54;
			button4.Text = "添加";
			button4.UseVisualStyleBackColor = true;
			button4.Click += new System.EventHandler(button4_Click);
			label20.AutoSize = true;
			label20.Location = new System.Drawing.Point(257, 53);
			label20.Name = "label20";
			label20.Size = new System.Drawing.Size(77, 12);
			label20.TabIndex = 53;
			label20.Text = "注:120字以内";
			button1.Location = new System.Drawing.Point(14, 476);
			button1.Name = "button1";
			button1.Size = new System.Drawing.Size(75, 23);
			button1.TabIndex = 52;
			button1.Text = "修改";
			button1.UseVisualStyleBackColor = true;
			button1.Click += new System.EventHandler(button1_Click);
			textBox14.Location = new System.Drawing.Point(339, 32);
			textBox14.Multiline = true;
			textBox14.Name = "textBox14";
			textBox14.Size = new System.Drawing.Size(136, 116);
			textBox14.TabIndex = 51;
			textBox12.Location = new System.Drawing.Point(108, 296);
			textBox12.Name = "textBox12";
			textBox12.Size = new System.Drawing.Size(136, 21);
			textBox12.TabIndex = 37;
			textBox11.Location = new System.Drawing.Point(108, 269);
			textBox11.Name = "textBox11";
			textBox11.Size = new System.Drawing.Size(136, 21);
			textBox11.TabIndex = 36;
			textBox10.Location = new System.Drawing.Point(108, 242);
			textBox10.Name = "textBox10";
			textBox10.Size = new System.Drawing.Size(136, 21);
			textBox10.TabIndex = 35;
			textBox9.Location = new System.Drawing.Point(108, 215);
			textBox9.Name = "textBox9";
			textBox9.Size = new System.Drawing.Size(136, 21);
			textBox9.TabIndex = 34;
			textBox8.Location = new System.Drawing.Point(108, 188);
			textBox8.Name = "textBox8";
			textBox8.Size = new System.Drawing.Size(136, 21);
			textBox8.TabIndex = 33;
			textBox7.Location = new System.Drawing.Point(108, 161);
			textBox7.Name = "textBox7";
			textBox7.Size = new System.Drawing.Size(136, 21);
			textBox7.TabIndex = 32;
			textBox6.Location = new System.Drawing.Point(108, 134);
			textBox6.Name = "textBox6";
			textBox6.Size = new System.Drawing.Size(136, 21);
			textBox6.TabIndex = 31;
			textBox5.Location = new System.Drawing.Point(108, 107);
			textBox5.Name = "textBox5";
			textBox5.Size = new System.Drawing.Size(136, 21);
			textBox5.TabIndex = 30;
			textBox4.Location = new System.Drawing.Point(108, 80);
			textBox4.Name = "textBox4";
			textBox4.Size = new System.Drawing.Size(136, 21);
			textBox4.TabIndex = 29;
			textBox3.Location = new System.Drawing.Point(108, 53);
			textBox3.Name = "textBox3";
			textBox3.Size = new System.Drawing.Size(136, 21);
			textBox3.TabIndex = 28;
			textBox1.Location = new System.Drawing.Point(108, 26);
			textBox1.Name = "textBox1";
			textBox1.Size = new System.Drawing.Size(136, 21);
			textBox1.TabIndex = 26;
			label25.AutoSize = true;
			label25.Location = new System.Drawing.Point(257, 26);
			label25.Name = "label25";
			label25.Size = new System.Drawing.Size(53, 12);
			label25.TabIndex = 24;
			label25.Text = "FLD_DES:";
			label13.AutoSize = true;
			label13.Location = new System.Drawing.Point(12, 83);
			label13.Name = "label13";
			label13.Size = new System.Drawing.Size(65, 12);
			label13.TabIndex = 12;
			label13.Text = "FLD_PRICE:";
			label12.AutoSize = true;
			label12.Location = new System.Drawing.Point(12, 191);
			label12.Name = "label12";
			label12.Size = new System.Drawing.Size(71, 12);
			label12.TabIndex = 11;
			label12.Text = "FLD_MAGIC1:";
			label11.AutoSize = true;
			label11.Location = new System.Drawing.Point(12, 245);
			label11.Name = "label11";
			label11.Size = new System.Drawing.Size(71, 12);
			label11.TabIndex = 10;
			label11.Text = "FLD_MAGIC3:";
			label10.AutoSize = true;
			label10.Location = new System.Drawing.Point(12, 218);
			label10.Name = "label10";
			label10.Size = new System.Drawing.Size(71, 12);
			label10.TabIndex = 9;
			label10.Text = "FLD_MAGIC2:";
			label8.AutoSize = true;
			label8.Location = new System.Drawing.Point(12, 137);
			label8.Name = "label8";
			label8.Size = new System.Drawing.Size(71, 12);
			label8.TabIndex = 7;
			label8.Text = "FLD_RETURN:";
			label7.AutoSize = true;
			label7.Location = new System.Drawing.Point(12, 164);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(71, 12);
			label7.TabIndex = 6;
			label7.Text = "FLD_NUMBER:";
			label6.AutoSize = true;
			label6.Location = new System.Drawing.Point(12, 299);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(71, 12);
			label6.TabIndex = 5;
			label6.Text = "FLD_MAGIC5:";
			label5.AutoSize = true;
			label5.Location = new System.Drawing.Point(12, 272);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(71, 12);
			label5.TabIndex = 4;
			label5.Text = "FLD_MAGIC4:";
			label4.AutoSize = true;
			label4.Location = new System.Drawing.Point(12, 110);
			label4.Name = "label4";
			label4.Size = new System.Drawing.Size(59, 12);
			label4.TabIndex = 3;
			label4.Text = "FLD_TYPE:";
			label2.AutoSize = true;
			label2.Location = new System.Drawing.Point(12, 56);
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
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(793, 606);
			base.Controls.Add(groupBox1);
			base.Controls.Add(groupBox3);
			base.Controls.Add(groupBox2);
			base.Name = "Form10";
			Text = "百宝阁修改";
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox3.ResumeLayout(false);
			groupBox3.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			ResumeLayout(false);
		}
	}
}
