using RxjhServer;
using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace RxjhTool
{
	public class YbQForm : Form
	{
		private byte[] byte_1A24628 = new byte[256];

		private Dictionary<int, 任务类> 任务 = new Dictionary<int, 任务类>();

		private string 文件地区 = string.Empty;

		private string 文件时间 = string.Empty;

		private string 增加内容 = "\r\n\r\n购买最新5.0服务端支持LUA游戏脚本\r\n自定义任务系统,功能齐全。\r\n请联系QQ：1146341013";

		private IContainer components;

		private MenuStrip menuStrip1;

		private ToolStripMenuItem 文件ToolStripMenuItem;

		private ToolStripMenuItem 打开YbqcfgToolStripMenuItem;

		private ToolStripMenuItem 保存YbqcfgToolStripMenuItem;

		private StatusStrip statusStrip1;

		private SplitContainer splitContainer1;

		private ListView listView;

		private ColumnHeader columnHeader1;

		private ColumnHeader columnHeader2;

		private PropertyGrid propertyGrid1;

		private ToolStripStatusLabel toolStripStatusLabel1;

		private ContextMenuStrip contextMenuStrip1;

		private ToolStripMenuItem 生成任务脚本ToolStripMenuItem;

		private ToolStripMenuItem 入库ToolStripMenuItem;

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
			menuStrip1 = new System.Windows.Forms.MenuStrip();
			文件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			打开YbqcfgToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			保存YbqcfgToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			入库ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			statusStrip1 = new System.Windows.Forms.StatusStrip();
			toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
			splitContainer1 = new System.Windows.Forms.SplitContainer();
			listView = new System.Windows.Forms.ListView();
			columnHeader1 = new System.Windows.Forms.ColumnHeader();
			columnHeader2 = new System.Windows.Forms.ColumnHeader();
			contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
			生成任务脚本ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			propertyGrid1 = new System.Windows.Forms.PropertyGrid();
			menuStrip1.SuspendLayout();
			statusStrip1.SuspendLayout();
			splitContainer1.Panel1.SuspendLayout();
			splitContainer1.Panel2.SuspendLayout();
			splitContainer1.SuspendLayout();
			contextMenuStrip1.SuspendLayout();
			SuspendLayout();
			menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1]
			{
				文件ToolStripMenuItem
			});
			menuStrip1.Location = new System.Drawing.Point(0, 0);
			menuStrip1.Name = "menuStrip1";
			menuStrip1.Size = new System.Drawing.Size(940, 30);
			menuStrip1.TabIndex = 0;
			menuStrip1.Text = "menuStrip1";
			文件ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3]
			{
				打开YbqcfgToolStripMenuItem,
				保存YbqcfgToolStripMenuItem,
				入库ToolStripMenuItem
			});
			文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
			文件ToolStripMenuItem.Size = new System.Drawing.Size(53, 26);
			文件ToolStripMenuItem.Text = "文件";
			打开YbqcfgToolStripMenuItem.Name = "打开YbqcfgToolStripMenuItem";
			打开YbqcfgToolStripMenuItem.Size = new System.Drawing.Size(122, 26);
			打开YbqcfgToolStripMenuItem.Text = "打开";
			打开YbqcfgToolStripMenuItem.Click += new System.EventHandler(打开YbqcfgToolStripMenuItem_Click);
			保存YbqcfgToolStripMenuItem.Name = "保存YbqcfgToolStripMenuItem";
			保存YbqcfgToolStripMenuItem.Size = new System.Drawing.Size(122, 26);
			保存YbqcfgToolStripMenuItem.Text = "保存";
			保存YbqcfgToolStripMenuItem.Click += new System.EventHandler(保存YbqcfgToolStripMenuItem_Click);
			入库ToolStripMenuItem.Name = "入库ToolStripMenuItem";
			入库ToolStripMenuItem.Size = new System.Drawing.Size(122, 26);
			入库ToolStripMenuItem.Text = "入库";
			入库ToolStripMenuItem.Click += new System.EventHandler(入库ToolStripMenuItem_Click);
			statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1]
			{
				toolStripStatusLabel1
			});
			statusStrip1.Location = new System.Drawing.Point(0, 592);
			statusStrip1.Name = "statusStrip1";
			statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
			statusStrip1.Size = new System.Drawing.Size(940, 26);
			statusStrip1.TabIndex = 1;
			statusStrip1.Text = "statusStrip1";
			toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			toolStripStatusLabel1.Size = new System.Drawing.Size(167, 20);
			toolStripStatusLabel1.Text = "toolStripStatusLabel1";
			splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
			splitContainer1.Location = new System.Drawing.Point(0, 30);
			splitContainer1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			splitContainer1.Name = "splitContainer1";
			splitContainer1.Panel1.Controls.Add(listView);
			splitContainer1.Panel2.Controls.Add(propertyGrid1);
			splitContainer1.Size = new System.Drawing.Size(940, 562);
			splitContainer1.SplitterDistance = 374;
			splitContainer1.SplitterWidth = 5;
			splitContainer1.TabIndex = 2;
			listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2]
			{
				columnHeader1,
				columnHeader2
			});
			listView.ContextMenuStrip = contextMenuStrip1;
			listView.Dock = System.Windows.Forms.DockStyle.Fill;
			listView.FullRowSelect = true;
			listView.GridLines = true;
			listView.HideSelection = false;
			listView.Location = new System.Drawing.Point(0, 0);
			listView.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			listView.Name = "listView";
			listView.Size = new System.Drawing.Size(374, 562);
			listView.TabIndex = 5;
			listView.UseCompatibleStateImageBehavior = false;
			listView.View = System.Windows.Forms.View.Details;
			listView.SelectedIndexChanged += new System.EventHandler(listView_SelectedIndexChanged);
			listView.DoubleClick += new System.EventHandler(listView_DoubleClick);
			columnHeader1.Text = "任务ID";
			columnHeader1.Width = 48;
			columnHeader2.Text = "任务名";
			columnHeader2.Width = 140;
			contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1]
			{
				生成任务脚本ToolStripMenuItem
			});
			contextMenuStrip1.Name = "contextMenuStrip1";
			contextMenuStrip1.Size = new System.Drawing.Size(139, 28);
			生成任务脚本ToolStripMenuItem.Name = "生成任务脚本ToolStripMenuItem";
			生成任务脚本ToolStripMenuItem.Size = new System.Drawing.Size(138, 24);
			生成任务脚本ToolStripMenuItem.Text = "编辑任务";
			生成任务脚本ToolStripMenuItem.Click += new System.EventHandler(编辑任务ToolStripMenuItem_Click);
			propertyGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
			propertyGrid1.Location = new System.Drawing.Point(0, 0);
			propertyGrid1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			propertyGrid1.Name = "propertyGrid1";
			propertyGrid1.Size = new System.Drawing.Size(561, 562);
			propertyGrid1.TabIndex = 0;
			base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(940, 618);
			base.Controls.Add(splitContainer1);
			base.Controls.Add(statusStrip1);
			base.Controls.Add(menuStrip1);
			base.MainMenuStrip = menuStrip1;
			base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			base.Name = "YbQForm";
			Text = "YBQ编辑器";
			base.Load += new System.EventHandler(Form1_Load);
			menuStrip1.ResumeLayout(false);
			menuStrip1.PerformLayout();
			statusStrip1.ResumeLayout(false);
			statusStrip1.PerformLayout();
			splitContainer1.Panel1.ResumeLayout(false);
			splitContainer1.Panel2.ResumeLayout(false);
			splitContainer1.ResumeLayout(false);
			contextMenuStrip1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		public YbQForm()
		{
			InitializeComponent();
			int num;
			num = 0;
			do
			{
				byte_1A24628[num] = (byte)(((num >> 4) & 1) | ((num >> 2) & 0x18) | ((num >> 1) & 0x40) | (2 * ((num & 3) | (4 * ((num & 4) | (2 * (num & 0xF8)))))));
				num++;
			}
			while (num < 256);
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			toolStripStatusLabel1.Text = "任务总数:" + 任务.Count;
		}

		private int getlen(byte[] byte_0, ref int 处理长度)
		{
			try
			{
				int num;
				num = 0;
				bool flag;
				flag = true;
				bool flag3;
				flag3 = true;
				while (true)
				{
					IL_000c:
					int num2;
					num2 = 处理长度++;
					int num3;
					num3 = num2;
					int num4;
					num4 = num3;
					num = 1;
					int num5;
					num5 = 1;
					bool flag2;
					flag2 = true;
					bool flag4;
					flag4 = true;
					while (true)
					{
						IL_002d:
						num = 5;
						num5 = 5;
						while (true)
						{
							switch ((num4 >= byte_0.Length) ? 4 : 0)
							{
							case 9:
								break;
							default:
								goto IL_000c;
							case 1:
							case 8:
								goto IL_002d;
							case 0:
								if (byte_0[num4] != 32)
								{
									num = 3;
									num5 = 3;
									goto case 3;
								}
								goto case 6;
							case 3:
								num = 2;
								num5 = 2;
								goto case 2;
							case 2:
								if (byte_0[num4] != 10)
								{
									num4++;
									num = 8;
									num5 = 8;
									goto IL_002d;
								}
								num = 6;
								num5 = 6;
								goto case 6;
							case 4:
								num = 9;
								num5 = 9;
								break;
							case 6:
							{
								byte[] array;
								array = new byte[num4 - num3];
								System.Buffer.BlockCopy(byte_0, num3, array, 0, array.Length);
								string @string;
								@string = Encoding.Default.GetString(array);
								处理长度 += array.Length;
								num2 = int.Parse(@string);
								num = 7;
								num5 = 7;
								goto case 7;
							}
							case 7:
								return num2;
							case 5:
								continue;
							}
							break;
						}
						break;
					}
					break;
				}
			}
			catch
			{
			}
			return 0;
		}

		private string getString(byte[] byte_0, ref int 处理长度)
		{
			int num;
			num = 处理长度++;
			for (int i = num; i < byte_0.Length; i++)
			{
				if (byte_0[i] == 32 || byte_0[i] == 10)
				{
					byte[] array;
					array = new byte[i - num];
					System.Buffer.BlockCopy(byte_0, num, array, 0, array.Length);
					string @string;
					@string = Encoding.Default.GetString(array);
					处理长度 += array.Length;
					byte[] array2;
					array2 = new byte[int.Parse(@string)];
					System.Buffer.BlockCopy(byte_0, 处理长度, array2, 0, array2.Length);
					string string2;
					string2 = Encoding.Default.GetString(array2);
					处理长度 += array2.Length + 1;
					return string2;
				}
			}
			return string.Empty;
		}

		private string getStringtou(byte[] byte_0, ref int 处理长度)
		{
			int num;
			num = 处理长度;
			for (int i = num; i < byte_0.Length; i++)
			{
				if (byte_0[i] == 32 || byte_0[i] == 10)
				{
					byte[] array;
					array = new byte[i - num];
					System.Buffer.BlockCopy(byte_0, 处理长度, array, 0, array.Length);
					string @string;
					@string = Encoding.Default.GetString(array);
					处理长度 += array.Length + 1;
					return @string;
				}
			}
			return string.Empty;
		}

		private byte[] Write(byte[] 数据)
		{
			int num;
			num = 0;
			bool flag;
			flag = true;
			while (true)
			{
				IL_0132:
				int num2;
				num2 = 0;
				int num3;
				num3 = 2;
				int num4;
				num4 = 2;
				bool flag4;
				flag4 = true;
				while (true)
				{
					num3 = 5;
					num4 = 5;
					bool flag2;
					flag2 = true;
					bool flag5;
					flag5 = true;
					while (true)
					{
						IL_002a:
						if ((long)num2 < (long)数据.Length)
						{
							num = 0;
							num3 = 1;
							num4 = 1;
							bool flag3;
							flag3 = true;
							bool flag6;
							flag6 = true;
							while (true)
							{
								IL_004d:
								num3 = 8;
								num4 = 8;
								while (true)
								{
									switch ((num >= byte_1A24628.Length) ? 3 : 9)
									{
									case 2:
									case 4:
										break;
									case 5:
										goto IL_002a;
									case 1:
									case 10:
										goto IL_004d;
									case 9:
										if (数据[num2] != byte_1A24628[num])
										{
											num++;
											num3 = 10;
											num4 = 10;
											goto IL_004d;
										}
										num3 = 7;
										num4 = 7;
										goto case 7;
									case 7:
										数据[num2] = (byte)num;
										num3 = 0;
										num4 = 0;
										goto case 0;
									case 0:
									case 3:
										num2++;
										num3 = 4;
										num4 = 4;
										break;
									case 8:
										continue;
									case 6:
										goto IL_0119;
									default:
										goto IL_0132;
									}
									break;
								}
								break;
							}
							break;
						}
						num3 = 6;
						num4 = 6;
						goto IL_0119;
						IL_0119:
						return 数据;
					}
				}
			}
		}

		private byte WriteByte(byte 数据)
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_00a4:
				int num;
				num = 0;
				int num2;
				num2 = 4;
				int num3;
				num3 = 4;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num2 = 3;
					num3 = 3;
					while (true)
					{
						switch ((num >= byte_1A24628.Length) ? 5 : 2)
						{
						case 1:
						case 4:
							break;
						case 2:
							if (数据 != byte_1A24628[num])
							{
								num++;
								num2 = 1;
								num3 = 1;
								break;
							}
							num2 = 0;
							num3 = 0;
							goto case 0;
						case 0:
							数据 = (byte)num;
							num2 = 6;
							num3 = 6;
							goto case 5;
						case 5:
						case 6:
							return 数据;
						case 3:
							continue;
						default:
							goto IL_00a4;
						}
						break;
					}
				}
			}
		}

		private void WriteInt(FileStream tdbtt, int 数据)
		{
			byte[] array;
			array = Write(Encoding.Default.GetBytes(数据.ToString()));
			tdbtt.Write(array, 0, array.Length);
			tdbtt.WriteByte(WriteByte(32));
		}

		private void WriteString(FileStream tdbtt, string 数据)
		{
			byte[] array;
			array = Write(Encoding.Default.GetBytes(数据));
			WriteInt(tdbtt, array.Length);
			tdbtt.Write(array, 0, array.Length);
			tdbtt.WriteByte(WriteByte(32));
		}

		private void 打开YbqcfgToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int num;
			num = 17;
			try
			{
				int num7;
				num7 = 0;
				FileStream fileStream;
				fileStream = null;
				int num8;
				num8 = 0;
				byte[] array;
				array = null;
				int num9;
				num9 = 0;
				int num10;
				num10 = 0;
				任务阶段类 任务阶段类;
				任务阶段类 = null;
				int num11;
				num11 = 0;
				int num12;
				num12 = 0;
				int num13;
				num13 = 0;
				int num14;
				num14 = 0;
				int num2;
				num2 = 0;
				RxjhServer.任务类 value;
				value = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				Dictionary<int, 任务类>.ValueCollection.Enumerator enumerator;
				enumerator = default(Dictionary<int, 任务类>.ValueCollection.Enumerator);
				OpenFileDialog openFileDialog;
				openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "Ybq.cfg file|Ybq.cfg";
				openFileDialog.FilterIndex = 1;
				openFileDialog.RestoreDirectory = true;
				num7 = 3;
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					num7 = 1;
					任务.Clear();
					listView.Items.Clear();
					fileStream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read);
					num7 = 2;
					try
					{
						BinaryReader binaryReader;
						binaryReader = new BinaryReader(fileStream);
						try
						{
							MemoryStream memoryStream;
							memoryStream = new MemoryStream();
							byte[] array2;
							array2 = new byte[binaryReader.BaseStream.Length];
							num7 = 16;
							while (true)
							{
								num7 = 13;
								if (binaryReader.Read(array2, 0, array2.Length) <= 0)
								{
									break;
								}
								int 处理长度;
								处理长度 = 0;
								文件地区 = getStringtou(array2, ref 处理长度);
								文件时间 = getStringtou(array2, ref 处理长度);
								getlen(array2, ref 处理长度);
								num9 = 处理长度;
								num7 = 11;
								while (true)
								{
									num7 = 4;
									if ((long)num9 >= (long)array2.Length)
									{
										break;
									}
									num7 = 3;
									if ((long)(num9 + 1) >= (long)array2.Length)
									{
										num7 = 15;
										byte value2;
										value2 = byte_1A24628[array2[num9]];
										memoryStream.WriteByte(value2);
										num7 = 5;
									}
									else
									{
										num7 = 12;
										if (array2[num9] == 13)
										{
											num7 = 21;
											num7 = 0;
											if (array2[num9 + 1] == 10)
											{
												num7 = 17;
												Console.WriteLine(num9);
												num7 = 10;
												goto IL_01df;
											}
										}
										byte value3;
										value3 = byte_1A24628[array2[num9]];
										memoryStream.WriteByte(value3);
										num7 = 8;
									}
									goto IL_01df;
									IL_01df:
									num9++;
									num7 = 1;
								}
								num7 = 18;
							}
							num7 = 14;
							array = memoryStream.ToArray();
							num8 = 0;
							num7 = 20;
							while (true)
							{
								num7 = 19;
								if (num8 >= array.Length)
								{
									break;
								}
								num7 = 9;
								try
								{
									bool flag;
									flag = true;
									bool flag13;
									flag13 = true;
									while (true)
									{
										IL_023a:
										任务类 任务类;
										任务类 = new 任务类();
										任务类.任务ID = getlen(array, ref num8);
										任务类.任务名 = getString(array, ref num8);
										任务类.任务等级 = getlen(array, ref num8);
										num7 = 15;
										int num6;
										num6 = 15;
										bool flag7;
										flag7 = true;
										bool flag14;
										flag14 = true;
										while (true)
										{
											IL_0288:
											if (World.任务list.TryGetValue(任务类.任务ID, out value))
											{
												num7 = 24;
												num6 = 24;
												goto IL_02ae;
											}
											goto IL_0bb3;
											IL_02ae:
											任务类.任务名 = value.任务名;
											任务类.任务等级 = value.任务等级;
											num7 = 22;
											num6 = 22;
											goto IL_0bb3;
											IL_0bb3:
											while (true)
											{
												//IL_0bb3:
												任务类.任务未知1 = getlen(array, ref num8);
												任务类.任务未知2 = getlen(array, ref num8);
												任务类.任务未知3 = getlen(array, ref num8);
												任务类.任务未知4 = getlen(array, ref num8);
												任务类.任务未知5 = getlen(array, ref num8);
												任务类.任务未知6 = getlen(array, ref num8);
												任务类.任务未知7 = getlen(array, ref num8);
												任务类.任务接受提示1 = getString(array, ref num8);
												任务类.任务拒绝提示1 = getString(array, ref num8);
												任务类.任务接受提示2 = getString(array, ref num8);
												任务类.任务拒绝提示2 = getString(array, ref num8);
												num14 = getlen(array, ref num8);
												num13 = 0;
												num7 = 32;
												num6 = 32;
												while (true)
												{
													bool flag15;
													flag15 = true;
													while (true)
													{
														IL_03c1:
														num7 = 28;
														num6 = 28;
														bool flag8;
														flag8 = true;
														while (num13 >= num14)
														{
															num7 = 19;
															num6 = 19;
															bool flag9;
															flag9 = true;
															bool flag16;
															flag16 = true;
															while (true)
															{
																IL_03e2:
																任务类.任务阶段数量 = getlen(array, ref num8);
																num7 = 18;
																num6 = 18;
																bool flag10;
																flag10 = true;
																bool flag17;
																flag17 = true;
																while (true)
																{
																	IL_0405:
																	if (任务类.任务阶段数量 > 0)
																	{
																		num7 = 16;
																		num6 = 16;
																		bool flag11;
																		flag11 = true;
																		bool flag18;
																		flag18 = true;
																		while (true)
																		{
																			IL_042a:
																			任务类.NpcID = getlen(array, ref num8);
																			任务类.Npc未知1 = getlen(array, ref num8);
																			任务类.Npc坐标.地图Id = getlen(array, ref num8);
																			任务类.Npc坐标.坐标X = getlen(array, ref num8);
																			任务类.Npc坐标.坐标Y = getlen(array, ref num8);
																			num4 = getlen(array, ref num8);
																			num5 = 0;
																			num7 = 25;
																			num6 = 25;
																			while (true)
																			{
																				bool flag19;
																				flag19 = true;
																				while (true)
																				{
																					IL_04b8:
																					num7 = 12;
																					num6 = 12;
																					bool flag12;
																					flag12 = true;
																					while (num5 >= num4)
																					{
																						num7 = 14;
																						num6 = 14;
																						bool flag2;
																						flag2 = true;
																						bool flag20;
																						flag20 = true;
																						while (true)
																						{
																							IL_04d9:
																							任务类.任务欢迎接受提示1 = getString(array, ref num8);
																							任务类.任务欢迎接受提示1 = 任务类.任务欢迎接受提示1.Replace(增加内容, string.Empty);
																							任务类.任务欢迎接受提示2 = getString(array, ref num8);
																							任务类.任务欢迎接受提示3 = getString(array, ref num8);
																							任务类.任务欢迎接受提示4 = getString(array, ref num8);
																							任务类.任务欢迎接受提示5 = getString(array, ref num8);
																							任务类.任务欢迎拒绝提示1 = getString(array, ref num8);
																							任务类.任务欢迎拒绝提示1 = 任务类.任务欢迎拒绝提示1.Replace(增加内容, string.Empty);
																							任务类.任务欢迎拒绝提示2 = getString(array, ref num8);
																							任务类.任务欢迎拒绝提示3 = getString(array, ref num8);
																							任务类.任务欢迎拒绝提示4 = getString(array, ref num8);
																							任务类.任务欢迎拒绝提示5 = getString(array, ref num8);
																							num10 = 0;
																							num7 = 17;
																							num6 = 17;
																							bool flag21;
																							flag21 = true;
																							while (true)
																							{
																								IL_05d4:
																								bool flag3;
																								flag3 = true;
																								bool flag22;
																								flag22 = true;
																								while (true)
																								{
																									IL_05de:
																									num7 = 30;
																									num6 = 30;
																									bool flag4;
																									flag4 = true;
																									bool flag23;
																									flag23 = true;
																									while (true)
																									{
																										IL_05ef:
																										if (num10 >= 任务类.任务阶段数量 - 1)
																										{
																											num7 = 13;
																											num6 = 13;
																											bool flag5;
																											flag5 = true;
																											bool flag24;
																											flag24 = true;
																											while (true)
																											{
																												IL_061a:
																												num2 = 任务类.任务阶段.Count - 1;
																												num7 = 4;
																												num6 = 4;
																												bool flag6;
																												flag6 = true;
																												bool flag25;
																												flag25 = true;
																												while (true)
																												{
																													IL_0639:
																													num7 = 3;
																													num6 = 3;
																													while (true)
																													{
																														switch ((num2 < 0) ? 23 : 27)
																														{
																														case 2:
																															break;
																														default:
																															goto IL_023a;
																														case 15:
																															goto IL_0288;
																														case 24:
																															goto IL_02ae;
																														case 6:
																														case 32:
																															goto IL_03c1;
																														case 19:
																															goto IL_03e2;
																														case 18:
																															goto IL_0405;
																														case 16:
																															goto IL_042a;
																														case 20:
																														case 25:
																															goto IL_04b8;
																														case 14:
																															goto IL_04d9;
																														case 10:
																														case 17:
																															goto IL_05de;
																														case 30:
																															goto IL_05ef;
																														case 13:
																															goto IL_061a;
																														case 4:
																														case 9:
																															goto IL_0639;
																														case 27:
																															if (num2 != 0)
																															{
																																任务类.任务阶段[num2].需要物品 = 任务类.任务阶段[num2 - 1].需要物品;
																																num2--;
																																num7 = 9;
																																num6 = 9;
																																goto IL_0639;
																															}
																															num7 = 21;
																															num6 = 21;
																															goto case 21;
																														case 21:
																															任务类.任务阶段[num2].需要物品 = 任务类.需要物品;
																															num7 = 0;
																															num6 = 0;
																															goto case 0;
																														case 0:
																														case 23:
																															num3 = getlen(array, ref num8);
																															num7 = 5;
																															num6 = 5;
																															goto case 5;
																														case 5:
																															if (num3 > 0)
																															{
																																num7 = 8;
																																num6 = 8;
																																goto case 8;
																															}
																															goto case 11;
																														case 8:
																															Console.WriteLine(num3);
																															num7 = 11;
																															num6 = 11;
																															goto case 11;
																														case 11:
																															num8++;
																															num7 = 31;
																															num6 = 31;
																															goto IL_0b0e;
																														case 3:
																															continue;
																														case 1:
																														case 26:
																															goto IL_08b4;
																														case 7:
																															goto IL_08c1;
																														case 29:
																															goto IL_098f;
																														case 12:
																															goto IL_0a5e;
																														case 31:
																															goto IL_0b0e;
																														case 28:
																															goto IL_0b45;
																														case 22:
																															goto IL_0bb3;
																														}
																														break;
																													}
																													break;
																												}
																												break;
																											}
																											break;
																										}
																										任务阶段类 = new 任务阶段类();
																										任务阶段类.任务阶段内容 = getString(array, ref num8);
																										任务阶段类.NpcID = getlen(array, ref num8);
																										任务阶段类.Npc未知1 = getlen(array, ref num8);
																										任务阶段类.Npc地图ID = getlen(array, ref num8);
																										任务阶段类.Npc坐标X = getlen(array, ref num8);
																										任务阶段类.Npc坐标Y = getlen(array, ref num8);
																										num11 = getlen(array, ref num8);
																										num12 = 0;
																										num7 = 1;
																										num6 = 1;
																										goto IL_08b4;
																										IL_08b4:
																										num7 = 29;
																										num6 = 29;
																										goto IL_098f;
																										IL_08c1:
																										任务阶段类.任务条件符合提示1 = getString(array, ref num8);
																										任务阶段类.任务条件符合提示2 = getString(array, ref num8);
																										任务阶段类.任务条件符合提示3 = getString(array, ref num8);
																										任务阶段类.任务条件符合提示4 = getString(array, ref num8);
																										任务阶段类.任务条件符合提示5 = getString(array, ref num8);
																										任务阶段类.任务条件不符合提示1 = getString(array, ref num8);
																										任务阶段类.任务条件不符合提示2 = getString(array, ref num8);
																										任务阶段类.任务条件不符合提示3 = getString(array, ref num8);
																										任务阶段类.任务条件不符合提示4 = getString(array, ref num8);
																										任务阶段类.任务条件不符合提示5 = getString(array, ref num8);
																										任务类.任务阶段.Add(任务阶段类);
																										num10++;
																										num7 = 10;
																										num6 = 10;
																										goto IL_05d4;
																										IL_098f:
																										if (num12 < num11)
																										{
																											List<任务需要物品类> 需要物品;
																											需要物品 = 任务阶段类.需要物品;
																											任务需要物品类 任务需要物品类;
																											任务需要物品类 = new 任务需要物品类();
																											任务需要物品类.物品ID = getlen(array, ref num8);
																											任务需要物品类.物品数量 = getlen(array, ref num8);
																											任务需要物品类.地图ID = getlen(array, ref num8);
																											任务需要物品类.坐标X = getlen(array, ref num8);
																											任务需要物品类.坐标Y = getlen(array, ref num8);
																											需要物品.Add(任务需要物品类);
																											num12++;
																											num7 = 26;
																											num6 = 26;
																											goto IL_08b4;
																										}
																										num7 = 7;
																										num6 = 7;
																										goto IL_08c1;
																									}
																									break;
																								}
																								break;
																							}
																							break;
																						}
																						goto end_IL_0230;
																						IL_0a5e:;
																					}
																					break;
																				}
																				List<任务需要物品类> 需要物品2;
																				需要物品2 = 任务类.需要物品;
																				任务需要物品类 任务需要物品类2;
																				任务需要物品类2 = new 任务需要物品类();
																				任务需要物品类2.物品ID = getlen(array, ref num8);
																				任务需要物品类2.物品数量 = getlen(array, ref num8);
																				任务需要物品类2.地图ID = getlen(array, ref num8);
																				任务需要物品类2.坐标X = getlen(array, ref num8);
																				任务需要物品类2.坐标Y = getlen(array, ref num8);
																				需要物品2.Add(任务需要物品类2);
																				num5++;
																				num7 = 20;
																				num6 = 20;
																			}
																		}
																	}
																	goto IL_0b0e;
																	IL_0b0e:
																	任务.Add(任务类.任务ID, 任务类);
																	num7 = 2;
																	num6 = 2;
																	break;
																}
																break;
															}
															goto end_IL_0230;
															IL_0b45:;
														}
														break;
													}
													List<任务奖励物品类> 奖励物品;
													奖励物品 = 任务类.奖励物品;
													任务奖励物品类 任务奖励物品类;
													任务奖励物品类 = new 任务奖励物品类();
													任务奖励物品类.物品ID = getlen(array, ref num8);
													任务奖励物品类.物品数量 = getlen(array, ref num8);
													奖励物品.Add(任务奖励物品类);
													num13++;
													num7 = 6;
													num6 = 6;
												}
											}
										}
									}
									end_IL_0230:;
								}
								catch
								{
								}
							}
							num7 = 7;
							enumerator = 任务.Values.GetEnumerator();
							num7 = 2;
							try
							{
								num7 = 1;
								while (true)
								{
									num7 = 0;
									if (!enumerator.MoveNext())
									{
										break;
									}
									任务类 current;
									current = enumerator.Current;
									listView.Items.Insert(listView.Items.Count, new ListViewItem(new string[2]
									{
										current.任务ID.ToString(),
										current.任务名
									}));
									num7 = 2;
								}
								num7 = 4;
								num7 = 3;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							toolStripStatusLabel1.Text = "任务总数:" + 任务.Count;
							num7 = 6;
						}
						finally
						{
							num7 = 0;
							while (true)
							{
								switch (num7)
								{
								case 1:
									break;
								default:
									if (binaryReader != null)
									{
										num7 = 2;
										continue;
									}
									break;
								case 2:
									((IDisposable)binaryReader).Dispose();
									num7 = 1;
									continue;
								}
								break;
							}
						}
					}
					finally
					{
						num7 = 0;
						while (true)
						{
							switch (num7)
							{
							case 1:
								break;
							default:
								if (fileStream != null)
								{
									num7 = 2;
									continue;
								}
								break;
							case 2:
								((IDisposable)fileStream).Dispose();
								num7 = 1;
								continue;
							}
							break;
						}
					}
				}
				num7 = 0;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "打开Ybq.cfg出错-" + ex.Message);
			}
		}

		private void 保存YbqcfgToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int num;
			num = 17;
			try
			{
				int num2;
				num2 = 0;
				FileStream fileStream;
				fileStream = null;
				List<任务需要物品类>.Enumerator enumerator;
				enumerator = default(List<任务需要物品类>.Enumerator);
				任务阶段类 任务阶段类;
				任务阶段类 = null;
				List<任务阶段类>.Enumerator enumerator2;
				enumerator2 = default(List<任务阶段类>.Enumerator);
				任务类 任务类;
				任务类 = null;
				List<任务奖励物品类>.Enumerator enumerator3;
				enumerator3 = default(List<任务奖励物品类>.Enumerator);
				List<任务需要物品类>.Enumerator enumerator4;
				enumerator4 = default(List<任务需要物品类>.Enumerator);
				SaveFileDialog saveFileDialog;
				saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "cfg files (*.cfg)|*.cfg|All files (*.*)|*.*";
				saveFileDialog.FilterIndex = 1;
				saveFileDialog.RestoreDirectory = true;
				num2 = 3;
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					num2 = 2;
					fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write, FileShare.Read);
					num2 = 1;
					try
					{
						byte[] bytes;
						bytes = Encoding.Default.GetBytes(文件地区);
						byte[] bytes2;
						bytes2 = Encoding.Default.GetBytes(文件时间);
						Encoding @default;
						@default = Encoding.Default;
						string s;
						s = 任务.Count.ToString();
						byte[] bytes3;
						bytes3 = @default.GetBytes(s);
						fileStream.Write(bytes, 0, bytes.Length);
						fileStream.WriteByte(32);
						fileStream.Write(bytes2, 0, bytes2.Length);
						fileStream.WriteByte(10);
						fileStream.Write(bytes3, 0, bytes3.Length);
						fileStream.WriteByte(32);
						using (Dictionary<int, 任务类>.ValueCollection.Enumerator enumerator5 = 任务.Values.GetEnumerator())
						{
							num2 = 11;
							while (true)
							{
								num2 = 14;
								if (!enumerator5.MoveNext())
								{
									break;
								}
								任务类 = enumerator5.Current;
								WriteInt(fileStream, 任务类.任务ID);
								WriteString(fileStream, 任务类.任务名);
								WriteInt(fileStream, 任务类.任务等级);
								WriteInt(fileStream, 任务类.任务未知1);
								WriteInt(fileStream, 任务类.任务未知2);
								WriteInt(fileStream, 任务类.任务未知3);
								WriteInt(fileStream, 任务类.任务未知4);
								WriteInt(fileStream, 任务类.任务未知5);
								WriteInt(fileStream, 任务类.任务未知6);
								WriteInt(fileStream, 任务类.任务未知7);
								WriteString(fileStream, 任务类.任务接受提示1);
								WriteString(fileStream, 任务类.任务拒绝提示1);
								WriteString(fileStream, 任务类.任务接受提示2);
								WriteString(fileStream, 任务类.任务拒绝提示2);
								WriteInt(fileStream, 任务类.奖励物品.Count);
								num2 = 9;
								if (任务类.奖励物品.Count > 0)
								{
									num2 = 13;
									enumerator3 = 任务类.奖励物品.GetEnumerator();
									num2 = 1;
									try
									{
										num2 = 4;
										while (true)
										{
											num2 = 3;
											if (!enumerator3.MoveNext())
											{
												break;
											}
											任务奖励物品类 current;
											current = enumerator3.Current;
											WriteInt(fileStream, current.物品ID);
											WriteInt(fileStream, current.物品数量);
											num2 = 0;
										}
										num2 = 2;
										num2 = 1;
									}
									finally
									{
										((IDisposable)enumerator3).Dispose();
									}
								}
								num2 = 5;
								if (任务类.任务阶段数量 > 0)
								{
									num2 = 10;
									WriteInt(fileStream, 任务类.任务阶段.Count + 1);
									WriteInt(fileStream, 任务类.NpcID);
									WriteInt(fileStream, 任务类.Npc未知1);
									WriteInt(fileStream, 任务类.Npc坐标.地图Id);
									WriteInt(fileStream, 任务类.Npc坐标.坐标X);
									WriteInt(fileStream, 任务类.Npc坐标.坐标Y);
									WriteInt(fileStream, 任务类.需要物品.Count);
									num2 = 4;
									if (任务类.需要物品.Count > 0)
									{
										num2 = 7;
										enumerator4 = 任务类.需要物品.GetEnumerator();
										num2 = 0;
										try
										{
											num2 = 2;
											while (true)
											{
												num2 = 0;
												if (!enumerator4.MoveNext())
												{
													break;
												}
												任务需要物品类 current2;
												current2 = enumerator4.Current;
												WriteInt(fileStream, current2.物品ID);
												WriteInt(fileStream, current2.物品数量);
												WriteInt(fileStream, current2.地图ID);
												WriteInt(fileStream, current2.坐标X);
												WriteInt(fileStream, current2.坐标Y);
												num2 = 1;
											}
											num2 = 3;
											num2 = 4;
										}
										finally
										{
											((IDisposable)enumerator4).Dispose();
										}
									}
									num2 = 6;
									try
									{
										num2 = 3;
										if (任务类.任务欢迎接受提示1.Length > 10)
										{
											num2 = 10;
											num2 = 6;
											while (true)
											{
												num2 = 2;
												if (任务类.任务欢迎接受提示1.LastIndexOf("\r\n") < 任务类.任务欢迎接受提示1.Length - 2)
												{
													break;
												}
												任务类.任务欢迎接受提示1 = 任务类.任务欢迎接受提示1.Remove(任务类.任务欢迎接受提示1.Length - 2, 2);
												num2 = 7;
											}
											num2 = 8;
										}
										num2 = 0;
										if (任务类.任务欢迎拒绝提示1.Length > 10)
										{
											num2 = 4;
											num2 = 9;
											while (true)
											{
												num2 = 5;
												if (任务类.任务欢迎拒绝提示1.LastIndexOf("\r\n") < 任务类.任务欢迎拒绝提示1.Length - 2)
												{
													break;
												}
												任务类.任务欢迎拒绝提示1 = 任务类.任务欢迎拒绝提示1.Remove(任务类.任务欢迎拒绝提示1.Length - 2, 2);
												num2 = 1;
											}
											num2 = 11;
										}
										num2 = 12;
									}
									catch (Exception ex)
									{
										Form1.WriteLine(2, "保存Ybq.cfg出错-" + ex.Message);
									}
									WriteString(fileStream, 任务类.任务欢迎接受提示1 + 增加内容);
									WriteString(fileStream, 任务类.任务欢迎接受提示2);
									WriteString(fileStream, 任务类.任务欢迎接受提示3);
									WriteString(fileStream, 任务类.任务欢迎接受提示4);
									WriteString(fileStream, 任务类.任务欢迎接受提示5);
									WriteString(fileStream, 任务类.任务欢迎拒绝提示1 + 增加内容);
									WriteString(fileStream, 任务类.任务欢迎拒绝提示2);
									WriteString(fileStream, 任务类.任务欢迎拒绝提示3);
									WriteString(fileStream, 任务类.任务欢迎拒绝提示4);
									WriteString(fileStream, 任务类.任务欢迎拒绝提示5);
									enumerator2 = 任务类.任务阶段.GetEnumerator();
									num2 = 15;
									try
									{
										num2 = 2;
										while (true)
										{
											num2 = 0;
											if (!enumerator2.MoveNext())
											{
												break;
											}
											任务阶段类 = enumerator2.Current;
											WriteString(fileStream, 任务阶段类.任务阶段内容);
											WriteInt(fileStream, 任务阶段类.NpcID);
											WriteInt(fileStream, 任务阶段类.Npc未知1);
											WriteInt(fileStream, 任务阶段类.Npc地图ID);
											WriteInt(fileStream, 任务阶段类.Npc坐标X);
											WriteInt(fileStream, 任务阶段类.Npc坐标Y);
											WriteInt(fileStream, 任务阶段类.需要物品.Count);
											num2 = 4;
											if (任务阶段类.需要物品.Count > 0)
											{
												num2 = 3;
												enumerator = 任务阶段类.需要物品.GetEnumerator();
												num2 = 5;
												try
												{
													num2 = 2;
													while (true)
													{
														num2 = 0;
														if (!enumerator.MoveNext())
														{
															break;
														}
														任务需要物品类 current3;
														current3 = enumerator.Current;
														WriteInt(fileStream, current3.物品ID);
														WriteInt(fileStream, current3.物品数量);
														WriteInt(fileStream, current3.地图ID);
														WriteInt(fileStream, current3.坐标X);
														WriteInt(fileStream, current3.坐标Y);
														num2 = 1;
													}
													num2 = 3;
													num2 = 4;
												}
												finally
												{
													((IDisposable)enumerator).Dispose();
												}
											}
											WriteString(fileStream, 任务阶段类.任务条件符合提示1);
											WriteString(fileStream, 任务阶段类.任务条件符合提示2);
											WriteString(fileStream, 任务阶段类.任务条件符合提示3);
											WriteString(fileStream, 任务阶段类.任务条件符合提示4);
											WriteString(fileStream, 任务阶段类.任务条件符合提示5);
											WriteString(fileStream, 任务阶段类.任务条件不符合提示1);
											WriteString(fileStream, 任务阶段类.任务条件不符合提示2);
											WriteString(fileStream, 任务阶段类.任务条件不符合提示3);
											WriteString(fileStream, 任务阶段类.任务条件不符合提示4);
											WriteString(fileStream, 任务阶段类.任务条件不符合提示5);
											num2 = 1;
										}
										num2 = 6;
										num2 = 7;
									}
									finally
									{
										((IDisposable)enumerator2).Dispose();
									}
									WriteInt(fileStream, 0);
									fileStream.WriteByte(WriteByte(10));
									num2 = 12;
								}
								else
								{
									Encoding default2;
									default2 = Encoding.Default;
									string s2;
									s2 = 任务类.任务阶段.Count.ToString();
									byte[] array;
									array = Write(default2.GetBytes(s2));
									fileStream.Write(array, 0, array.Length);
									fileStream.WriteByte(WriteByte(10));
									num2 = 3;
								}
							}
							num2 = 8;
							num2 = 2;
						}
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
								((IDisposable)fileStream).Dispose();
								num2 = 2;
								continue;
							default:
								if (fileStream != null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				num2 = 0;
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(2, "保存Ybq.cfg出错-" + ex2.Message);
			}
		}

		private void listView_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num;
			num = 15;
			任务类 value;
			value = null;
			if (listView.SelectedItems.Count > 0 && 任务.TryGetValue(int.Parse(listView.SelectedItems[0].SubItems[0].Text), out value))
			{
				CustomPropertyCollection customPropertyCollection;
				customPropertyCollection = new CustomPropertyCollection();
				customPropertyCollection.Add(new CustomProperty("任务ID", "任务ID", true, "基本", "任务ID", value));
				customPropertyCollection.Add(new CustomProperty("任务名", "任务名", false, "基本", "任务名", value));
				customPropertyCollection.Add(new CustomProperty("任务等级", "任务等级", false, "基本", "任务等级", value));
				customPropertyCollection.Add(new CustomProperty("任务拒绝提示1", "任务拒绝提示1", false, "基本", "拒绝接受任务后的提示", value, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("任务拒绝提示2", "任务拒绝提示2", false, "基本", "拒绝接受任务后的提示", value, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("任务接受提示1", "任务接受提示1", false, "基本", "接受任务后的提示", value, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("任务接受提示2", "任务接受提示2", false, "基本", "接受任务后的提示", value, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("NpcID", "NpcID", false, "Npc", "NpcID", value));
				customPropertyCollection.Add(new CustomProperty("Npc坐标", "Npc坐标", false, "Npc", "Npc坐标", value, true));
				customPropertyCollection.Add(new CustomProperty("奖励物品列表", "奖励物品", false, "奖励物品", "奖励物品", value, typeof(My奖励物品CollectionEditor)));
				customPropertyCollection.Add(new CustomProperty("需要物品列表", "需要物品", false, "需要物品", "需要物品", value, typeof(My需要物品CollectionEditor)));
				customPropertyCollection.Add(new CustomProperty("不符合内容", "任务欢迎拒绝提示1", false, "任务内容", "打开任务后条件不符合的提示内容", value, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("符合内容", "任务欢迎接受提示1", false, "任务内容", "打开任务后条件符合的提示内容", value, typeof(MultilineStringEditor)));
				customPropertyCollection.Add(new CustomProperty("阶段数量", "任务阶段数量", false, "任务阶段", "任务阶段总数量=阶段列表的数量+1", value));
				customPropertyCollection.Add(new CustomProperty("阶段列表", "任务阶段", false, "任务阶段", "任务阶段列表", value, typeof(My任务阶段CollectionEditor)));
				propertyGrid1.SelectedObject = customPropertyCollection;
			}
		}

		private string getnpcname(int NpcWordId)
		{
			int num;
			num = 6;
			string empty;
			empty = string.Empty;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable($"select FLD_PID, FLD_NAME from [TBL_XWWL_NPC] where FLD_PID={NpcWordId}", "PublicDb");
			if (dBToDataTable.Rows.Count > 0 && int.Parse(dBToDataTable.Rows[0]["FLD_PID"].ToString()) == NpcWordId)
			{
				return (string)dBToDataTable.Rows[0]["FLD_NAME"];
			}
			dBToDataTable.Dispose();
			return empty;
		}

		private void 编辑任务ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int num;
			num = 11;
			int num2;
			num2 = 0;
			if (listView.SelectedItems.Count != 0)
			{
				num2 = int.Parse(listView.FocusedItem.SubItems[0].Text);
				RxjhServer.任务类 value;
				if (!World.任务list.TryGetValue(num2, out value))
				{
					MessageBox.Show("数据库中不存在此任务数据,请先入库!");
				}
			}
		}

		private void listView_DoubleClick(object sender, EventArgs e)
		{
			int num;
			num = 2;
			int num2;
			num2 = 0;
			if (listView.SelectedItems.Count != 0)
			{
				num2 = int.Parse(listView.FocusedItem.SubItems[0].Text);
				RxjhServer.任务类 value;
				if (!World.任务list.TryGetValue(num2, out value))
				{
					MessageBox.Show("数据库中不存在此任务数据,请先入库!");
				}
			}
		}

		private void 入库ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int num;
			num = 13;
			using (Dictionary<int, 任务类>.ValueCollection.Enumerator enumerator9 = 任务.Values.GetEnumerator())
			{
				byte[] array;
				array = null;
				byte[] array2;
				array2 = null;
				任务类 任务类;
				任务类 = null;
				int num2;
				num2 = 0;
				List<任务奖励物品类>.Enumerator enumerator;
				enumerator = default(List<任务奖励物品类>.Enumerator);
				int num3;
				num3 = 0;
				byte[] array3;
				array3 = null;
				List<任务需要物品类>.Enumerator enumerator2;
				enumerator2 = default(List<任务需要物品类>.Enumerator);
				int num4;
				num4 = 0;
				List<任务需要物品类>.Enumerator enumerator3;
				enumerator3 = default(List<任务需要物品类>.Enumerator);
				int num5;
				num5 = 0;
				List<任务需要物品类>.Enumerator enumerator4;
				enumerator4 = default(List<任务需要物品类>.Enumerator);
				int num6;
				num6 = 0;
				List<任务需要物品类>.Enumerator enumerator5;
				enumerator5 = default(List<任务需要物品类>.Enumerator);
				int num7;
				num7 = 0;
				List<任务奖励物品类>.Enumerator enumerator6;
				enumerator6 = default(List<任务奖励物品类>.Enumerator);
				int num8;
				num8 = 0;
				string text;
				text = null;
				List<任务奖励物品类>.Enumerator enumerator7;
				enumerator7 = default(List<任务奖励物品类>.Enumerator);
				string text2;
				text2 = null;
				string text3;
				text3 = null;
				List<任务需要物品类>.Enumerator enumerator8;
				enumerator8 = default(List<任务需要物品类>.Enumerator);
				int num9;
				num9 = 0;
				string[] array4;
				array4 = null;
				while (enumerator9.MoveNext())
				{
					任务类 = enumerator9.Current;
					if (任务类.任务ID == 9751)
					{
						continue;
					}
					array3 = new byte[6];
					array2 = new byte[任务类.任务阶段.Count * 530];
					System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务ID), 0, array3, 0, 2);
					System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.NpcID), 0, array3, 2, 2);
					System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段.Count), 0, array3, 4, 2);
					text2 = getnpcname(任务类.NpcID);
					if (text2 == string.Empty)
					{
						text2 = "热血江湖";
					}
					array4 = new string[13];
					for (num9 = 0; num9 < 13; num9++)
					{
						array4[num9] = "NULL";
					}
					text = "NULL";
					text3 = "NULL";
					if (任务类.奖励物品.Count > 0)
					{
						text = string.Empty;
						foreach (任务奖励物品类 item in 任务类.奖励物品)
						{
							text = text + item.物品ID + ";" + item.物品数量 + ";0|";
						}
					}
					if (text != "NULL")
					{
						text.Remove(text.LastIndexOf("|"), 1);
					}
					if (任务类.需要物品.Count > 0)
					{
						text3 = string.Empty;
						foreach (任务需要物品类 item2 in 任务类.需要物品)
						{
							text3 = text3 + item2.物品ID + "," + item2.物品数量 + ",0;";
						}
					}
					if (text3 != "NULL")
					{
						text3.Remove(text3.LastIndexOf(";"), 1);
					}
					if (任务类.任务ID != 311)
					{
						int 任务ID;
						任务ID = 任务类.任务ID;
					}
					if (任务类.任务阶段.Count > 1)
					{
						for (num2 = 1; num2 < 任务类.任务阶段.Count + 1; num2++)
						{
							System.Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, array2, (num2 - 1) * 530, 2);
							System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段[num2 - 1].NpcID), 0, array2, (num2 - 1) * 530 + 2, 2);
							System.Buffer.BlockCopy(BitConverter.GetBytes(20), 0, array2, (num2 - 1) * 530 + 4, 2);
							if (num2 == 1)
							{
								if (任务类.需要物品.Count > 0)
								{
									num5 = 0;
									foreach (任务需要物品类 item3 in 任务类.需要物品)
									{
										System.Buffer.BlockCopy(BitConverter.GetBytes(item3.物品ID), 0, array2, 10 + num5 * 12, 4);
										System.Buffer.BlockCopy(BitConverter.GetBytes(item3.物品数量), 0, array2, 14 + num5 * 12, 2);
										System.Buffer.BlockCopy(BitConverter.GetBytes(item3.物品数量), 0, array2, 16 + num5 * 12, 2);
										num5++;
									}
								}
								else if (任务类.任务阶段[num2 - 1].需要物品.Count > 0)
								{
									num4 = 0;
									foreach (任务需要物品类 item4 in 任务类.任务阶段[num2 - 1].需要物品)
									{
										System.Buffer.BlockCopy(BitConverter.GetBytes(item4.物品ID), 0, array2, 10 + num4 * 12, 4);
										System.Buffer.BlockCopy(BitConverter.GetBytes(item4.物品数量), 0, array2, 14 + num4 * 12, 2);
										System.Buffer.BlockCopy(BitConverter.GetBytes(item4.物品数量), 0, array2, 16 + num4 * 12, 2);
										num4++;
									}
								}
							}
							else if (任务类.任务阶段[num2 - 1].需要物品.Count > 0)
							{
								num6 = 0;
								foreach (任务需要物品类 item5 in 任务类.任务阶段[num2 - 1].需要物品)
								{
									System.Buffer.BlockCopy(BitConverter.GetBytes(item5.物品ID), 0, array2, (num2 - 1) * 530 + 6 + 4 + num6 * 12, 4);
									System.Buffer.BlockCopy(BitConverter.GetBytes(item5.物品数量), 0, array2, (num2 - 1) * 530 + 6 + 4 + 4 + num6 * 12, 2);
									System.Buffer.BlockCopy(BitConverter.GetBytes(item5.物品数量), 0, array2, (num2 - 1) * 530 + 6 + 4 + 4 + 2 + num6 * 12, 2);
									num6++;
								}
							}
							if (num2 == 任务类.任务阶段.Count && 任务类.奖励物品.Count > 0)
							{
								num3 = 0;
								foreach (任务奖励物品类 item6 in 任务类.奖励物品)
								{
									System.Buffer.BlockCopy(BitConverter.GetBytes(item6.物品ID), 0, array2, 126 + num3 * 8 + (num2 - 1) * 530, 4);
									System.Buffer.BlockCopy(BitConverter.GetBytes(item6.物品数量), 0, array2, 126 + (num3 * 8 + 4) + (num2 - 1) * 530, 4);
									num3++;
								}
							}
							byte[] bytes;
							bytes = Encoding.Default.GetBytes(getnpcname(任务类.任务阶段[num2 - 1].NpcID));
							System.Buffer.BlockCopy(bytes, 0, array2, (num2 - 1) * 530 + 206, bytes.Length);
							System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段[num2 - 1].Npc地图ID), 0, array2, (num2 - 1) * 530 + 220, 2);
							System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段[num2 - 1].Npc坐标X), 0, array2, (num2 - 1) * 530 + 222, 4);
							System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段[num2 - 1].Npc坐标Y), 0, array2, (num2 - 1) * 530 + 226, 4);
							byte[] bytes2;
							bytes2 = Encoding.Default.GetBytes(任务类.任务阶段[num2 - 1].任务阶段内容);
							System.Buffer.BlockCopy(bytes2, 0, array2, (num2 - 1) * 530 + 230, bytes2.Length);
						}
					}
					else if (任务类.任务阶段.Count == 0)
					{
						array2 = new byte[530];
						array3 = new byte[6];
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务ID), 0, array3, 0, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.NpcID), 0, array3, 2, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array3, 4, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 0, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.NpcID), 0, array2, 2, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array2, 4, 2);
						byte[] bytes3;
						bytes3 = Encoding.Default.GetBytes(text2);
						System.Buffer.BlockCopy(bytes3, 0, array2, 206, bytes3.Length);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.Npc坐标.地图Id), 0, array2, 220, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.Npc坐标.坐标X), 0, array2, 222, 4);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.Npc坐标.坐标Y), 0, array2, 226, 4);
						byte[] bytes4;
						bytes4 = Encoding.Default.GetBytes(任务类.任务名);
						System.Buffer.BlockCopy(bytes4, 0, array2, 230, bytes4.Length);
					}
					else
					{
						System.Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array2, 0, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段[0].NpcID), 0, array2, 2, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(20), 0, array2, 4, 2);
						if (任务类.需要物品.Count > 0)
						{
							num7 = 0;
							foreach (任务需要物品类 item7 in 任务类.需要物品)
							{
								System.Buffer.BlockCopy(BitConverter.GetBytes(item7.物品ID), 0, array2, 10 + num7 * 12, 4);
								System.Buffer.BlockCopy(BitConverter.GetBytes(item7.物品数量), 0, array2, 14 + num7 * 12, 2);
								System.Buffer.BlockCopy(BitConverter.GetBytes(item7.物品数量), 0, array2, 16 + num7 * 12, 2);
								num7++;
							}
						}
						if (任务类.奖励物品.Count > 0)
						{
							num8 = 0;
							foreach (任务奖励物品类 item8 in 任务类.奖励物品)
							{
								System.Buffer.BlockCopy(BitConverter.GetBytes(item8.物品ID), 0, array2, 126 + num8 * 8, 4);
								System.Buffer.BlockCopy(BitConverter.GetBytes(item8.物品数量), 0, array2, 126 + (num8 * 8 + 4), 4);
								num8++;
							}
						}
						getnpcname(任务类.任务阶段[0].NpcID);
						byte[] bytes5;
						bytes5 = Encoding.Default.GetBytes(getnpcname(任务类.任务阶段[0].NpcID));
						System.Buffer.BlockCopy(bytes5, 0, array2, 206, bytes5.Length);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段[0].Npc地图ID), 0, array2, 220, 2);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段[0].Npc坐标X), 0, array2, 222, 4);
						System.Buffer.BlockCopy(BitConverter.GetBytes(任务类.任务阶段[0].Npc坐标Y), 0, array2, 226, 4);
						array = Encoding.Default.GetBytes(任务类.任务阶段[0].任务阶段内容);
						if (array.Length > 200)
						{
							System.Buffer.BlockCopy(array, 0, array2, 230, 200);
						}
						else
						{
							System.Buffer.BlockCopy(array, 0, array2, 230, array.Length);
						}
					}
					byte[] dst;
					dst = new byte[array3.Length + array2.Length];
					System.Buffer.BlockCopy(array3, 0, dst, 0, array3.Length);
					System.Buffer.BlockCopy(array2, 0, dst, 6, array2.Length);
				}
			}
		}
	}
}
