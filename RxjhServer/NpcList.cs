using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
	public class NpcList : Form
	{
		private static Dictionary<int, NpcClass> List = new Dictionary<int, NpcClass>();

		private static List<int> mapLis = new List<int>();

		private IContainer icontainer_0;

		private ComboBox comboBox1;

		private Label label1;

		private Button button1;

		private GroupBox groupBox1;

		private TextBox textBox18;

		private Label label19;

		private TextBox textBox17;

		private Label label18;

		private TextBox textBox16;

		private Label label17;

		private TextBox textBox15;

		private Label label16;

		private TextBox textBox14;

		private Label label15;

		private TextBox textBox13;

		private Label label14;

		private TextBox textBox12;

		private Label label13;

		private TextBox textBox11;

		private Label label12;

		private TextBox textBox10;

		private Label label11;

		private TextBox textBox9;

		private Label label10;

		private TextBox textBox8;

		private Label label9;

		private TextBox textBox7;

		private Label label8;

		private TextBox textBox6;

		private Label label7;

		private TextBox textBox5;

		private Label label6;

		private TextBox textBox4;

		private Label label5;

		private TextBox textBox3;

		private Label label4;

		private TextBox textBox2;

		private Label label3;

		private TextBox textBox1;

		private Label label2;

		private Label label20;

		private ComboBox comboBox2;

		public NpcList()
		{
			InitializeComponent();
		}

		private void NpcList_Load(object sender, EventArgs e)
		{
			int num;
			num = 3;
			try
			{
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
				NpcClass npcClass;
				npcClass = null;
				mapLis = new List<int>();
				List = new Dictionary<int, NpcClass>();
				comboBox1.Items.Clear();
				comboBox2.Items.Clear();
				comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
				comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
				foreach (string value in World.Maplist.Values)
				{
					comboBox2.Items.Add(value);
				}
				foreach (NpcClass value2 in World.NpcList.Values)
				{
					try
					{
						List.Add(value2.FLD_PID, value2);
						comboBox1.Items.Add(value2.Name);
					}
					catch
					{
						MessageBox.Show(value2.FLD_INDEX + "|" + value2.Name);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private NpcClass method_0(string string_0)
		{
			using (Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator = List.Values.GetEnumerator())
			{
				NpcClass npcClass;
				npcClass = null;
				NpcClass npcClass2;
				npcClass2 = null;
				while (enumerator.MoveNext())
				{
					npcClass = enumerator.Current;
					if (npcClass.Name == string_0)
					{
						return npcClass;
					}
				}
			}
			return null;
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num;
			num = 3;
			try
			{
				Dictionary<int, string>.Enumerator enumerator;
				enumerator = default(Dictionary<int, string>.Enumerator);
				KeyValuePair<int, string> keyValuePair;
				keyValuePair = default(KeyValuePair<int, string>);
				int num2;
				num2 = 0;
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator2;
				enumerator2 = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
				NpcClass npcClass;
				npcClass = null;
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator3;
				enumerator3 = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
				NpcClass npcClass2;
				npcClass2 = null;
				if (comboBox2.SelectedItem.ToString().Contains("九泉之下"))
				{
					comboBox1.Items.Clear();
					foreach (NpcClass value in World.NpcList.Values)
					{
						try
						{
							if (value.Rxjh_Map >= 23001 && value.Rxjh_Map <= 24000)
							{
								comboBox1.Items.Add(value.Name);
							}
						}
						catch
						{
							MessageBox.Show(value.FLD_INDEX + "|" + value.Name);
						}
					}
					if (comboBox1.Items.Count <= 0)
					{
						comboBox1.Text = string.Empty;
						comboBox1.Items.Clear();
						MessageBox.Show("此地图没有怪物");
					}
					else
					{
						comboBox1.SelectedItem = comboBox1.Items[0];
					}
					return;
				}
				num2 = 0;
				foreach (KeyValuePair<int, string> item in World.Maplist)
				{
					if (item.Value == comboBox2.SelectedItem.ToString())
					{
						num2 = item.Key;
					}
				}
				if (num2 != 0)
				{
					comboBox1.Items.Clear();
					foreach (NpcClass value2 in World.NpcList.Values)
					{
						try
						{
							if (value2.Rxjh_Map == num2)
							{
								comboBox1.Items.Add(value2.Name);
							}
						}
						catch
						{
							MessageBox.Show(value2.FLD_INDEX + "|" + value2.Name);
						}
					}
					if (comboBox1.Items.Count <= 0)
					{
						comboBox1.Text = string.Empty;
						comboBox1.Items.Clear();
						MessageBox.Show("此地图没有怪物");
					}
					else
					{
						comboBox1.SelectedItem = comboBox1.Items[0];
					}
				}
				else
				{
					MessageBox.Show("无此地图");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("错误:" + ex.Message);
			}
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				NpcClass npcClass;
				npcClass = method_0(comboBox1.SelectedItem.ToString());
				if (npcClass != null)
				{
					textBox1.Text = npcClass.FLD_INDEX.ToString();
					textBox2.Text = npcClass.FLD_PID.ToString();
					textBox3.Text = npcClass.Rxjh_X.ToString();
					textBox4.Text = npcClass.Rxjh_Z.ToString();
					textBox5.Text = npcClass.Rxjh_Y.ToString();
					textBox6.Text = npcClass.Name;
					textBox7.Text = npcClass.FLD_FACE1.ToString();
					textBox8.Text = npcClass.FLD_FACE2.ToString();
					textBox9.Text = npcClass.Rxjh_Map.ToString();
					textBox10.Text = npcClass.Level.ToString();
					MonSterClss value;
					textBox11.Text = ((!World.MonSter.TryGetValue(npcClass.FLD_PID, out value)) ? npcClass.Rxjh_HP.ToString() : value.Rxjh_HP.ToString());
					textBox12.Text = npcClass.FLD_AT.ToString();
					textBox13.Text = npcClass.FLD_DF.ToString();
					textBox14.Text = npcClass.IsNpc.ToString();
					textBox15.Text = npcClass.FLD_NEWTIME.ToString();
					textBox16.Text = npcClass.Rxjh_Exp.ToString();
					textBox17.Text = npcClass.FLD_AUTO.ToString();
					textBox18.Text = npcClass.FLD_BOSS.ToString();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				if (comboBox1.Text.Length != 0 && textBox1.Text.Length != 0 && textBox9.Text.Length != 0 && textBox2.Text.Length != 0 && textBox10.Text.Length != 0 && textBox11.Text.Length != 0 && textBox12.Text.Length != 0 && textBox13.Text.Length != 0 && textBox16.Text.Length != 0 && textBox17.Text.Length != 0 && textBox18.Text.Length != 0)
				{
					method_1(int.Parse(textBox9.Text), int.Parse(textBox2.Text), int.Parse(textBox10.Text), int.Parse(textBox11.Text), int.Parse(textBox12.Text), int.Parse(textBox13.Text), int.Parse(textBox16.Text), int.Parse(textBox17.Text), int.Parse(textBox18.Text));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void method_1(int int_0, int int_1, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7, int int_8)
		{
			int num;
			num = 19;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				NpcClass npcClass;
				npcClass = null;
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
				MapClass value;
				value = null;
				NpcClass npcClass2;
				npcClass2 = null;
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator2;
				enumerator2 = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
				MapClass value2;
				value2 = null;
				bool flag;
				flag = false;
				num2 = 16;
				int num4;
				num4 = 16;
				bool flag2;
				flag2 = true;
				bool flag6;
				flag6 = true;
				while (true)
				{
					IL_0037:
					if (int_0 >= 23000)
					{
						num2 = 20;
						num4 = 20;
						bool flag3;
						flag3 = true;
						bool flag7;
						flag7 = true;
						while (true)
						{
							IL_005d:
							num2 = 2;
							num4 = 2;
							while (int_0 <= 24000)
							{
								num2 = 19;
								num4 = 19;
								bool flag4;
								flag4 = true;
								bool flag8;
								flag8 = true;
								while (true)
								{
									IL_0079:
									num3 = 23000;
									num2 = 4;
									num4 = 4;
									bool flag5;
									flag5 = true;
									bool flag9;
									flag9 = true;
									while (true)
									{
										IL_008e:
										num2 = 21;
										num4 = 21;
										while (true)
										{
											switch ((num3 < 24001) ? 1 : 3)
											{
											case 11:
												return;
											case 16:
												break;
											case 20:
												goto IL_005d;
											case 19:
												goto IL_0079;
											case 4:
											case 13:
												goto IL_008e;
											case 1:
												if (World.Map.TryGetValue(num3, out value2))
												{
													num2 = 5;
													num4 = 5;
													goto case 5;
												}
												goto IL_0264;
											case 5:
												enumerator2 = value2.npcTemplate.Values.GetEnumerator();
												num2 = 15;
												num4 = 15;
												goto case 15;
											case 15:
												try
												{
													num2 = 5;
													while (true)
													{
														num2 = 2;
														if (!enumerator2.MoveNext())
														{
															break;
														}
														npcClass2 = enumerator2.Current;
														num2 = 6;
														if (npcClass2.FLD_PID == int_1)
														{
															num2 = 4;
															npcClass2.Level = int_2;
															npcClass2.Max_Rxjh_HP = int_3;
															npcClass2.Rxjh_HP = int_3;
															npcClass2.FLD_AT = int_4;
															npcClass2.FLD_DF = int_5;
															npcClass2.Rxjh_Exp = int_6;
															npcClass2.FLD_AUTO = int_7;
															npcClass2.FLD_BOSS = int_8;
															flag = true;
															num2 = 0;
														}
													}
													num2 = 3;
													num2 = 1;
												}
												finally
												{
													((IDisposable)enumerator2).Dispose();
												}
												goto IL_0264;
											default:
												flag = false;
												num2 = 16;
												num4 = 16;
												break;
											case 3:
												num2 = 8;
												num4 = 8;
												goto IL_047e;
											case 21:
												continue;
											case 2:
												goto IL_029b;
											case 7:
												goto IL_02c3;
											case 10:
												goto IL_02d9;
											case 0:
												goto IL_02e3;
											case 17:
												goto IL_030d;
											case 12:
												goto IL_0333;
											case 9:
												goto IL_03b5;
											case 18:
												goto IL_03d2;
											case 8:
												goto IL_047e;
											case 6:
											case 14:
												goto end_IL_0037;
												IL_0264:
												num3++;
												num2 = 13;
												num4 = 13;
												goto IL_008e;
											}
											break;
										}
										break;
									}
									break;
								}
								goto IL_0037;
								IL_029b:;
							}
							break;
						}
					}
					num2 = 17;
					num4 = 17;
					goto IL_030d;
					IL_02c3:
					MessageBox.Show("更新成功");
					num2 = 6;
					num4 = 6;
					break;
					IL_02d9:
					num2 = 12;
					num4 = 12;
					goto IL_0333;
					IL_02e3:
					if (flag)
					{
						num2 = 10;
						num4 = 10;
						goto IL_02d9;
					}
					MessageBox.Show("更新失败,请检查怪物是否存在");
					num2 = 14;
					num4 = 14;
					break;
					IL_030d:
					if (World.Map.TryGetValue(int_0, out value))
					{
						num2 = 9;
						num4 = 9;
						goto IL_03b5;
					}
					goto IL_047e;
					IL_0333:
					if (DBA.ExeSqlCommand(string.Format("UPDATE TBL_XWWL_MONSTER SET FLD_LEVEL={1},FLD_HP={2},FLD_AT={3},FLD_DF={4},FLD_EXP={5},FLD_AUTO={6},FLD_BOSS={7} WHERE FLD_PID={0}", int_1, int_2, int_3, int_4, int_5, int_6, int_7, int_8), "PublicDb") == -1)
					{
						break;
					}
					num2 = 7;
					num4 = 7;
					goto IL_02c3;
					IL_03b5:
					enumerator = value.npcTemplate.Values.GetEnumerator();
					num2 = 18;
					num4 = 18;
					goto IL_03d2;
					IL_03d2:
					try
					{
						num2 = 5;
						while (true)
						{
							num2 = 0;
							if (!enumerator.MoveNext())
							{
								break;
							}
							npcClass = enumerator.Current;
							num2 = 4;
							if (npcClass.FLD_PID == int_1)
							{
								num2 = 2;
								npcClass.Level = int_2;
								npcClass.Max_Rxjh_HP = int_3;
								npcClass.Rxjh_HP = int_3;
								npcClass.FLD_AT = int_4;
								npcClass.FLD_DF = int_5;
								npcClass.Rxjh_Exp = int_6;
								npcClass.FLD_AUTO = int_7;
								npcClass.FLD_BOSS = int_8;
								flag = true;
								num2 = 3;
							}
						}
						num2 = 6;
						num2 = 1;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_047e;
					IL_047e:
					num2 = 0;
					num4 = 0;
					goto IL_02e3;
					continue;
					end_IL_0037:
					break;
				}
				num2 = 11;
				num4 = 11;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void NpcList_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (mapLis != null)
			{
				mapLis.Clear();
				mapLis = null;
			}
			if (List != null)
			{
				List.Clear();
				List = null;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && icontainer_0 != null)
			{
				icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			comboBox1 = new System.Windows.Forms.ComboBox();
			label1 = new System.Windows.Forms.Label();
			button1 = new System.Windows.Forms.Button();
			groupBox1 = new System.Windows.Forms.GroupBox();
			textBox18 = new System.Windows.Forms.TextBox();
			label19 = new System.Windows.Forms.Label();
			textBox17 = new System.Windows.Forms.TextBox();
			label18 = new System.Windows.Forms.Label();
			textBox16 = new System.Windows.Forms.TextBox();
			label17 = new System.Windows.Forms.Label();
			textBox15 = new System.Windows.Forms.TextBox();
			label16 = new System.Windows.Forms.Label();
			textBox14 = new System.Windows.Forms.TextBox();
			label15 = new System.Windows.Forms.Label();
			textBox13 = new System.Windows.Forms.TextBox();
			label14 = new System.Windows.Forms.Label();
			textBox12 = new System.Windows.Forms.TextBox();
			label13 = new System.Windows.Forms.Label();
			textBox11 = new System.Windows.Forms.TextBox();
			label12 = new System.Windows.Forms.Label();
			textBox10 = new System.Windows.Forms.TextBox();
			label11 = new System.Windows.Forms.Label();
			textBox9 = new System.Windows.Forms.TextBox();
			label10 = new System.Windows.Forms.Label();
			textBox8 = new System.Windows.Forms.TextBox();
			label9 = new System.Windows.Forms.Label();
			textBox7 = new System.Windows.Forms.TextBox();
			label8 = new System.Windows.Forms.Label();
			textBox6 = new System.Windows.Forms.TextBox();
			label7 = new System.Windows.Forms.Label();
			textBox5 = new System.Windows.Forms.TextBox();
			label6 = new System.Windows.Forms.Label();
			textBox4 = new System.Windows.Forms.TextBox();
			label5 = new System.Windows.Forms.Label();
			textBox3 = new System.Windows.Forms.TextBox();
			label4 = new System.Windows.Forms.Label();
			textBox2 = new System.Windows.Forms.TextBox();
			label3 = new System.Windows.Forms.Label();
			textBox1 = new System.Windows.Forms.TextBox();
			label2 = new System.Windows.Forms.Label();
			label20 = new System.Windows.Forms.Label();
			comboBox2 = new System.Windows.Forms.ComboBox();
			groupBox1.SuspendLayout();
			SuspendLayout();
			comboBox1.FormattingEnabled = true;
			comboBox1.Location = new System.Drawing.Point(229, 15);
			comboBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new System.Drawing.Size(151, 24);
			comboBox1.TabIndex = 0;
			comboBox1.SelectedIndexChanged += new System.EventHandler(comboBox1_SelectedIndexChanged);
			label1.AutoSize = true;
			label1.Location = new System.Drawing.Point(180, 19);
			label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(47, 17);
			label1.TabIndex = 1;
			label1.Text = "name:";
			button1.Location = new System.Drawing.Point(389, 12);
			button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			button1.Name = "button1";
			button1.Size = new System.Drawing.Size(57, 31);
			button1.TabIndex = 2;
			button1.Text = "Update";
			button1.UseVisualStyleBackColor = true;
			button1.Click += new System.EventHandler(button1_Click);
			groupBox1.Controls.Add(textBox18);
			groupBox1.Controls.Add(label19);
			groupBox1.Controls.Add(textBox17);
			groupBox1.Controls.Add(label18);
			groupBox1.Controls.Add(textBox16);
			groupBox1.Controls.Add(label17);
			groupBox1.Controls.Add(textBox15);
			groupBox1.Controls.Add(label16);
			groupBox1.Controls.Add(textBox14);
			groupBox1.Controls.Add(label15);
			groupBox1.Controls.Add(textBox13);
			groupBox1.Controls.Add(label14);
			groupBox1.Controls.Add(textBox12);
			groupBox1.Controls.Add(label13);
			groupBox1.Controls.Add(textBox11);
			groupBox1.Controls.Add(label12);
			groupBox1.Controls.Add(textBox10);
			groupBox1.Controls.Add(label11);
			groupBox1.Controls.Add(textBox9);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(textBox8);
			groupBox1.Controls.Add(label9);
			groupBox1.Controls.Add(textBox7);
			groupBox1.Controls.Add(label8);
			groupBox1.Controls.Add(textBox6);
			groupBox1.Controls.Add(label7);
			groupBox1.Controls.Add(textBox5);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(textBox4);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(textBox3);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(textBox2);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(textBox1);
			groupBox1.Controls.Add(label2);
			groupBox1.Location = new System.Drawing.Point(9, 53);
			groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			groupBox1.Name = "groupBox1";
			groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
			groupBox1.Size = new System.Drawing.Size(437, 385);
			groupBox1.TabIndex = 4;
			groupBox1.TabStop = false;
			groupBox1.Text = "详细";
			textBox18.Location = new System.Drawing.Point(284, 327);
			textBox18.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox18.Name = "textBox18";
			textBox18.Size = new System.Drawing.Size(119, 22);
			textBox18.TabIndex = 35;
			label19.AutoSize = true;
			label19.Location = new System.Drawing.Point(237, 331);
			label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label19.Name = "label19";
			label19.Size = new System.Drawing.Size(50, 17);
			label19.TabIndex = 34;
			label19.Text = "BOSS:";
			textBox17.Location = new System.Drawing.Point(284, 291);
			textBox17.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox17.Name = "textBox17";
			textBox17.Size = new System.Drawing.Size(119, 22);
			textBox17.TabIndex = 33;
			label18.AutoSize = true;
			label18.Location = new System.Drawing.Point(237, 295);
			label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label18.Name = "label18";
			label18.Size = new System.Drawing.Size(51, 17);
			label18.TabIndex = 32;
			label18.Text = "AUTO:";
			textBox16.Location = new System.Drawing.Point(284, 255);
			textBox16.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox16.Name = "textBox16";
			textBox16.Size = new System.Drawing.Size(119, 22);
			textBox16.TabIndex = 31;
			label17.AutoSize = true;
			label17.Location = new System.Drawing.Point(245, 259);
			label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label17.Name = "label17";
			label17.Size = new System.Drawing.Size(39, 17);
			label17.TabIndex = 30;
			label17.Text = "EXP:";
			textBox15.Location = new System.Drawing.Point(284, 219);
			textBox15.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox15.Name = "textBox15";
			textBox15.Size = new System.Drawing.Size(119, 22);
			textBox15.TabIndex = 29;
			label16.AutoSize = true;
			label16.Location = new System.Drawing.Point(237, 223);
			label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label16.Name = "label16";
			label16.Size = new System.Drawing.Size(44, 17);
			label16.TabIndex = 28;
			label16.Text = "TIME:";
			textBox14.Location = new System.Drawing.Point(284, 183);
			textBox14.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox14.Name = "textBox14";
			textBox14.Size = new System.Drawing.Size(119, 22);
			textBox14.TabIndex = 27;
			label15.AutoSize = true;
			label15.Location = new System.Drawing.Point(245, 187);
			label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label15.Name = "label15";
			label15.Size = new System.Drawing.Size(40, 17);
			label15.TabIndex = 26;
			label15.Text = "NPC:";
			textBox13.Location = new System.Drawing.Point(284, 147);
			textBox13.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox13.Name = "textBox13";
			textBox13.Size = new System.Drawing.Size(119, 22);
			textBox13.TabIndex = 25;
			label14.AutoSize = true;
			label14.Location = new System.Drawing.Point(253, 151);
			label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label14.Name = "label14";
			label14.Size = new System.Drawing.Size(30, 17);
			label14.TabIndex = 24;
			label14.Text = "DF:";
			textBox12.Location = new System.Drawing.Point(284, 111);
			textBox12.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox12.Name = "textBox12";
			textBox12.Size = new System.Drawing.Size(119, 22);
			textBox12.TabIndex = 23;
			label13.AutoSize = true;
			label13.Location = new System.Drawing.Point(253, 115);
			label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label13.Name = "label13";
			label13.Size = new System.Drawing.Size(30, 17);
			label13.TabIndex = 22;
			label13.Text = "AT:";
			textBox11.Location = new System.Drawing.Point(284, 75);
			textBox11.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox11.Name = "textBox11";
			textBox11.Size = new System.Drawing.Size(119, 22);
			textBox11.TabIndex = 21;
			label12.AutoSize = true;
			label12.Location = new System.Drawing.Point(253, 79);
			label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label12.Name = "label12";
			label12.Size = new System.Drawing.Size(31, 17);
			label12.TabIndex = 20;
			label12.Text = "HP:";
			textBox10.Location = new System.Drawing.Point(284, 39);
			textBox10.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox10.Name = "textBox10";
			textBox10.Size = new System.Drawing.Size(119, 22);
			textBox10.TabIndex = 19;
			label11.AutoSize = true;
			label11.Location = new System.Drawing.Point(229, 43);
			label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label11.Name = "label11";
			label11.Size = new System.Drawing.Size(55, 17);
			label11.TabIndex = 18;
			label11.Text = "LEVEL:";
			textBox9.Location = new System.Drawing.Point(76, 327);
			textBox9.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox9.Name = "textBox9";
			textBox9.Size = new System.Drawing.Size(119, 22);
			textBox9.TabIndex = 17;
			label10.AutoSize = true;
			label10.Location = new System.Drawing.Point(29, 331);
			label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label10.Name = "label10";
			label10.Size = new System.Drawing.Size(36, 17);
			label10.TabIndex = 16;
			label10.Text = "MID:";
			textBox8.Location = new System.Drawing.Point(76, 291);
			textBox8.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox8.Name = "textBox8";
			textBox8.Size = new System.Drawing.Size(119, 22);
			textBox8.TabIndex = 15;
			label9.AutoSize = true;
			label9.Location = new System.Drawing.Point(13, 295);
			label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label9.Name = "label9";
			label9.Size = new System.Drawing.Size(55, 17);
			label9.TabIndex = 14;
			label9.Text = "FACE2:";
			textBox7.Location = new System.Drawing.Point(76, 255);
			textBox7.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox7.Name = "textBox7";
			textBox7.Size = new System.Drawing.Size(119, 22);
			textBox7.TabIndex = 13;
			label8.AutoSize = true;
			label8.Location = new System.Drawing.Point(13, 259);
			label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label8.Name = "label8";
			label8.Size = new System.Drawing.Size(55, 17);
			label8.TabIndex = 12;
			label8.Text = "FACE1:";
			textBox6.Location = new System.Drawing.Point(76, 219);
			textBox6.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox6.Name = "textBox6";
			textBox6.Size = new System.Drawing.Size(119, 22);
			textBox6.TabIndex = 11;
			label7.AutoSize = true;
			label7.Location = new System.Drawing.Point(21, 223);
			label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(51, 17);
			label7.TabIndex = 10;
			label7.Text = "NAME:";
			textBox5.Location = new System.Drawing.Point(76, 183);
			textBox5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox5.Name = "textBox5";
			textBox5.Size = new System.Drawing.Size(119, 22);
			textBox5.TabIndex = 9;
			label6.AutoSize = true;
			label6.Location = new System.Drawing.Point(45, 187);
			label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(21, 17);
			label6.TabIndex = 8;
			label6.Text = "Y:";
			textBox4.Location = new System.Drawing.Point(76, 147);
			textBox4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox4.Name = "textBox4";
			textBox4.Size = new System.Drawing.Size(119, 22);
			textBox4.TabIndex = 7;
			label5.AutoSize = true;
			label5.Location = new System.Drawing.Point(45, 151);
			label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(21, 17);
			label5.TabIndex = 6;
			label5.Text = "Z:";
			textBox3.Location = new System.Drawing.Point(76, 111);
			textBox3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox3.Name = "textBox3";
			textBox3.Size = new System.Drawing.Size(119, 22);
			textBox3.TabIndex = 5;
			label4.AutoSize = true;
			label4.Location = new System.Drawing.Point(45, 111);
			label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label4.Name = "label4";
			label4.Size = new System.Drawing.Size(21, 17);
			label4.TabIndex = 4;
			label4.Text = "X:";
			textBox2.Location = new System.Drawing.Point(76, 75);
			textBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox2.Name = "textBox2";
			textBox2.Size = new System.Drawing.Size(119, 22);
			textBox2.TabIndex = 3;
			label3.AutoSize = true;
			label3.Location = new System.Drawing.Point(29, 79);
			label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(34, 17);
			label3.TabIndex = 2;
			label3.Text = "PID:";
			textBox1.Location = new System.Drawing.Point(76, 39);
			textBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			textBox1.Name = "textBox1";
			textBox1.Size = new System.Drawing.Size(119, 22);
			textBox1.TabIndex = 1;
			label2.AutoSize = true;
			label2.Location = new System.Drawing.Point(13, 43);
			label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label2.Name = "label2";
			label2.Size = new System.Drawing.Size(53, 17);
			label2.TabIndex = 0;
			label2.Text = "INDEX:";
			label20.AutoSize = true;
			label20.Location = new System.Drawing.Point(7, 19);
			label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label20.Name = "label20";
			label20.Size = new System.Drawing.Size(39, 17);
			label20.TabIndex = 36;
			label20.Text = "map:";
			comboBox2.FormattingEnabled = true;
			comboBox2.Location = new System.Drawing.Point(47, 15);
			comboBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			comboBox2.Name = "comboBox2";
			comboBox2.Size = new System.Drawing.Size(133, 24);
			comboBox2.TabIndex = 36;
			comboBox2.SelectedIndexChanged += new System.EventHandler(comboBox2_SelectedIndexChanged);
			base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(484, 455);
			base.Controls.Add(comboBox2);
			base.Controls.Add(label20);
			base.Controls.Add(groupBox1);
			base.Controls.Add(button1);
			base.Controls.Add(label1);
			base.Controls.Add(comboBox1);
			base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			base.Name = "NpcList";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			Text = "NpcList";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(NpcList_FormClosing);
			base.Load += new System.EventHandler(NpcList_Load);
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}
	}
}
