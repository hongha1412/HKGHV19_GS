using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer
{
	public class Form2 : Form
	{
		private IContainer components;

		private ListView listView2;

		private ColumnHeader columnHeader2;

		private ColumnHeader columnHeader3;

		private ColumnHeader columnHeader4;

		private ColumnHeader columnHeader8;

		private ColumnHeader columnHeader10;

		private ColumnHeader columnHeader11;

		private ColumnHeader columnHeader12;

		private ColumnHeader columnHeader14;

		private ColumnHeader columnHeader13;

		private ColumnHeader columnHeader15;

		private ColumnHeader columnHeader16;

		private ColumnHeader columnHeader17;

		public Form2()
		{
			InitializeComponent();
		}

		public static void FlushAll1()
		{
			int num;
			num = 1;
			int num2;
			num2 = 0;
			DataTable dataTable;
			dataTable = null;
			int num3;
			num3 = 0;
			string[] array;
			array = null;
			int num4;
			num4 = 0;
			Form1.WriteLine(100, "Delete_Char数据开始");
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_Char");
			num2 = 10;
			int num5;
			num5 = 10;
			while (dBToDataTable != null)
			{
				num2 = 6;
				num5 = 6;
				bool flag;
				flag = true;
				while (true)
				{
					IL_0428:
					Form1.WriteLine(100, "共有人物数据" + dBToDataTable.Rows.Count);
					num3 = 0;
					num2 = 7;
					num5 = 7;
					bool flag2;
					flag2 = true;
					while (true)
					{
						num2 = 15;
						num5 = 15;
						while (true)
						{
							switch ((num3 < dBToDataTable.Rows.Count) ? 1 : 13)
							{
							case 7:
							case 9:
								break;
							case 1:
								if ((int)DBA.GetDBValue_3(string.Format("select count(*) from TBL_ACCOUNT where FLD_ID='{0}'", dBToDataTable.Rows[num3]["FLD_ID"]), "rxjhaccount") < 1)
								{
									num2 = 12;
									num5 = 12;
									goto case 12;
								}
								goto case 16;
							case 12:
								num4++;
								array = new string[5]
								{
									"Delete_Char[",
									dBToDataTable.Rows[num3]["FLD_ID"].ToString(),
									"] [",
									null,
									null
								};
								num2 = 11;
								num5 = 11;
								goto case 11;
							case 11:
							{
								string[] array2;
								array2 = array;
								array2[3] = dBToDataTable.Rows[num3]["FLD_NAME"]?.ToString();
								array[4] = "]";
								Form1.WriteLine(100, string.Concat(array));
								DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_Char WHERE FLD_NAME  ='{0}'", dBToDataTable.Rows[num3]["FLD_NAME"].ToString()));
								DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_warehouse WHERE FLD_NAME  ='{0}'", dBToDataTable.Rows[num3]["FLD_NAME"].ToString()));
								dataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_GuildMember WHERE FLD_NAME ='{0}'", dBToDataTable.Rows[num3]["FLD_NAME"].ToString()));
								num2 = 19;
								num5 = 19;
								goto case 19;
							}
							case 19:
								if (dataTable != null)
								{
									num2 = 14;
									num5 = 14;
									goto case 14;
								}
								goto case 16;
							case 14:
								num2 = 0;
								num5 = 0;
								goto case 0;
							case 0:
								if (dataTable.Rows.Count > 0)
								{
									num2 = 4;
									num5 = 4;
									goto case 4;
								}
								goto case 5;
							case 4:
								num2 = 8;
								num5 = 8;
								goto case 8;
							case 8:
								if (Buffer.IsEquals(dataTable.Rows[0]["leve"].ToString(), "6"))
								{
									num2 = 2;
									num5 = 2;
									goto case 2;
								}
								DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE FLD_NAME  ='{0}'", dBToDataTable.Rows[num3]["FLD_NAME"].ToString()));
								num2 = 5;
								num5 = 5;
								goto case 5;
							case 2:
								num2 = 3;
								num5 = 3;
								goto case 3;
							case 3:
							{
								string str;
								str = "删除帮派";
								Form1.WriteLine(100, str + dataTable.Rows[0]["G_Name"]);
								DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_Guild WHERE G_Name  ='{0}'", dataTable.Rows[0]["G_Name"].ToString()));
								DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE G_Name  ='{0}'", dataTable.Rows[0]["G_Name"].ToString()));
								num2 = 17;
								num5 = 17;
								goto case 5;
							}
							case 5:
							case 17:
								dataTable.Dispose();
								num2 = 16;
								num5 = 16;
								goto case 16;
							case 16:
								num3++;
								num2 = 9;
								num5 = 9;
								break;
							default:
								num4 = 0;
								Form1.WriteLine(100, "Delete_Char数据开始");
								dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_Char");
								num2 = 10;
								num5 = 10;
								goto IL_0436;
							case 13:
								dBToDataTable.Dispose();
								num2 = 18;
								num5 = 18;
								goto end_IL_0436;
							case 15:
								continue;
							case 6:
								goto IL_0428;
							case 10:
								goto IL_0436;
							case 18:
								goto end_IL_0436;
							}
							break;
						}
					}
				}
				continue;
				end_IL_0436:
				break;
				IL_0436:;
			}
			Form1.WriteLine(100, "Delete_Char数据完成" + num4);
		}

		public static void FlushAll2()
		{
			int num;
			num = 16;
			int num2;
			num2 = 0;
			DataTable dataTable;
			dataTable = null;
			int num3;
			num3 = 0;
			string[] array;
			array = null;
			string[] array2;
			array2 = null;
			int num4;
			num4 = 0;
			Form1.WriteLine(100, "Delete_Char仓库数据开始");
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_warehouse");
			num2 = 0;
			int num5;
			num5 = 0;
			while (dBToDataTable != null)
			{
				num2 = 11;
				num5 = 11;
				bool flag;
				flag = true;
				while (true)
				{
					IL_03c7:
					Form1.WriteLine(100, "共有人物数据" + dBToDataTable.Rows.Count);
					num3 = 0;
					num2 = 14;
					num5 = 14;
					bool flag3;
					flag3 = true;
					while (true)
					{
						num2 = 5;
						num5 = 5;
						bool flag2;
						flag2 = true;
						bool flag4;
						flag4 = true;
						while (true)
						{
							IL_008f:
							if (num3 < dBToDataTable.Rows.Count)
							{
								dataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_Char where FLD_NAME='{0}'", dBToDataTable.Rows[num3]["FLD_NAME"]));
								num2 = 12;
								num5 = 12;
								while (true)
								{
									switch ((dataTable.Rows.Count < 1) ? 1 : 10)
									{
									case 8:
									case 14:
										break;
									case 5:
										goto IL_008f;
									case 1:
										num4++;
										array2 = new string[5]
										{
											"Delete_Char仓库[",
											dBToDataTable.Rows[num3]["FLD_ID"].ToString(),
											"] [",
											null,
											null
										};
										num2 = 4;
										num5 = 4;
										goto case 4;
									case 4:
									{
										string[] array4;
										array4 = array2;
										array4[3] = dBToDataTable.Rows[num3]["FLD_NAME"]?.ToString();
										array2[4] = "]";
										Form1.WriteLine(100, string.Concat(array2));
										DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_warehouse WHERE FLD_ID='{0}'and FLD_NAME  ='{1}'", dBToDataTable.Rows[num3]["FLD_ID"].ToString(), dBToDataTable.Rows[num3]["FLD_NAME"].ToString()));
										num2 = 9;
										num5 = 9;
										goto case 9;
									}
									case 10:
										if (dataTable.Rows[0]["FLD_ID"].ToString() != dBToDataTable.Rows[num3]["FLD_ID"].ToString())
										{
											num2 = 6;
											num5 = 6;
											goto case 6;
										}
										goto case 9;
									case 6:
										num4++;
										array = new string[5]
										{
											"Delete_Char仓库[",
											dBToDataTable.Rows[num3]["FLD_ID"].ToString(),
											"] [",
											null,
											null
										};
										num2 = 7;
										num5 = 7;
										goto case 7;
									case 7:
									{
										string[] array3;
										array3 = array;
										array3[3] = dBToDataTable.Rows[num3]["FLD_NAME"]?.ToString();
										array[4] = "]";
										Form1.WriteLine(100, string.Concat(array));
										DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_warehouse WHERE FLD_ID='{0}'and FLD_NAME  ='{1}'", dBToDataTable.Rows[num3]["FLD_ID"].ToString(), dBToDataTable.Rows[num3]["FLD_NAME"].ToString()));
										num2 = 13;
										num5 = 13;
										goto case 9;
									}
									case 9:
									case 13:
										dataTable.Dispose();
										num3++;
										num2 = 8;
										num5 = 8;
										break;
									default:
										num4 = 0;
										Form1.WriteLine(100, "Delete_Char仓库数据开始");
										dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_warehouse");
										num2 = 0;
										num5 = 0;
										goto IL_03d5;
									case 12:
										continue;
									case 2:
										goto IL_03a4;
									case 11:
										goto IL_03c7;
									case 0:
										goto IL_03d5;
									case 3:
										goto end_IL_03d5;
									}
									break;
								}
								break;
							}
							num2 = 2;
							num5 = 2;
							goto IL_03a4;
							IL_03a4:
							dBToDataTable.Dispose();
							num2 = 3;
							num5 = 3;
							goto end_IL_03d5;
						}
					}
				}
				continue;
				end_IL_03d5:
				break;
				IL_03d5:;
			}
			Form1.WriteLine(100, "Delete_Char仓库数据完成" + num4);
		}

		public static void FlushAll3()
		{
			int num;
			num = 2;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			Form1.WriteLine(100, "删除宗合仓库开始");
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_PublicWarehouse");
			num2 = 6;
			int num5;
			num5 = 6;
			while (dBToDataTable != null)
			{
				num2 = 9;
				num5 = 9;
				bool flag;
				flag = true;
				while (true)
				{
					IL_01db:
					Form1.WriteLine(100, "共有宗合仓库数据" + dBToDataTable.Rows.Count);
					num3 = 0;
					num2 = 4;
					num5 = 4;
					bool flag2;
					flag2 = true;
					while (true)
					{
						num2 = 2;
						num5 = 2;
						while (true)
						{
							switch ((num3 >= dBToDataTable.Rows.Count) ? 5 : 0)
							{
							case 4:
							case 7:
								break;
							case 0:
								if ((int)DBA.GetDBValue_3(string.Format("select count(*) from TBL_ACCOUNT where FLD_ID='{0}'", dBToDataTable.Rows[num3]["FLD_ID"]), "rxjhaccount") < 1)
								{
									num2 = 3;
									num5 = 3;
									goto case 3;
								}
								goto case 1;
							case 3:
								num4++;
								Form1.WriteLine(100, "删除宗合仓库[" + dBToDataTable.Rows[num3]["FLD_ID"].ToString() + "]");
								DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_PublicWarehouse WHERE FLD_ID  ='{0}'", dBToDataTable.Rows[num3]["FLD_ID"].ToString()));
								num2 = 1;
								num5 = 1;
								goto case 1;
							case 1:
								num3++;
								num2 = 7;
								num5 = 7;
								break;
							default:
								num4 = 0;
								Form1.WriteLine(100, "删除宗合仓库开始");
								dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_PublicWarehouse");
								num2 = 6;
								num5 = 6;
								goto IL_01e9;
							case 5:
								dBToDataTable.Dispose();
								num2 = 8;
								num5 = 8;
								goto end_IL_01e9;
							case 2:
								continue;
							case 9:
								goto IL_01db;
							case 6:
								goto IL_01e9;
							case 8:
								goto end_IL_01e9;
							}
							break;
						}
					}
				}
				continue;
				end_IL_01e9:
				break;
				IL_01e9:;
			}
			Form1.WriteLine(100, "删除宗合仓库完成" + num4);
		}

		public static void FlushAll4()
		{
			int num;
			num = 12;
			int num2;
			num2 = 0;
			string[] array;
			array = null;
			DataTable dataTable;
			dataTable = null;
			int num3;
			num3 = 0;
			Form1.WriteLine(100, "删除帮派数据开始");
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_Guild");
			if (dBToDataTable != null)
			{
				Form1.WriteLine(100, "共有人物数据" + dBToDataTable.Rows.Count);
				for (num2 = 0; num2 < dBToDataTable.Rows.Count; num2++)
				{
					dataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_Char where FLD_NAME='{0}'", dBToDataTable.Rows[num2]["G_Master"]));
					if (dataTable.Rows.Count < 1)
					{
						num3++;
						array = new string[5]
						{
							"删除帮派[",
							dBToDataTable.Rows[num2]["G_Name"].ToString(),
							"] [",
							null,
							null
						};
						string[] array2;
						array2 = array;
						array2[3] = dBToDataTable.Rows[num2]["G_Master"]?.ToString();
						array[4] = "]";
						Form1.WriteLine(100, string.Concat(array));
						DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_Guild WHERE G_Name  ='{0}'", dBToDataTable.Rows[num2]["G_Name"].ToString()));
						DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE G_Name  ='{0}'", dBToDataTable.Rows[num2]["G_Name"].ToString()));
					}
					dataTable.Dispose();
				}
				dBToDataTable.Dispose();
			}
			Form1.WriteLine(100, "删除帮派数据完成" + num3);
			FlushAll5();
		}

		public static void FlushAll5()
		{
			int num;
			num = 7;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			DataTable dataTable;
			dataTable = null;
			int num4;
			num4 = 0;
			Form1.WriteLine(100, "删除帮派数据开始");
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_GuildMember");
			num2 = 3;
			int num5;
			num5 = 3;
			while (dBToDataTable != null)
			{
				num2 = 6;
				num5 = 6;
				bool flag;
				flag = true;
				bool flag5;
				flag5 = true;
				while (true)
				{
					IL_003e:
					Form1.WriteLine(100, "共有帮派数据" + dBToDataTable.Rows.Count);
					num3 = 0;
					num2 = 5;
					num5 = 5;
					while (true)
					{
						bool flag6;
						flag6 = true;
						while (true)
						{
							IL_007c:
							num2 = 9;
							num5 = 9;
							bool flag2;
							flag2 = true;
							bool flag7;
							flag7 = true;
							while (true)
							{
								IL_008d:
								if (num3 < dBToDataTable.Rows.Count)
								{
									dataTable = DBA.GetDBToDataTable(string.Format("select * from TBL_XWWL_Char where FLD_NAME='{0}'", dBToDataTable.Rows[num3]["FLD_NAME"]));
									num2 = 8;
									num5 = 8;
									bool flag3;
									flag3 = true;
									while (dataTable.Rows.Count < 1)
									{
										num2 = 0;
										num5 = 0;
										bool flag4;
										flag4 = true;
										bool flag8;
										flag8 = true;
										while (true)
										{
											IL_00ea:
											num4++;
											num2 = 13;
											num5 = 13;
											while (true)
											{
												switch ((dBToDataTable.Rows[0]["leve"].ToString() == "6") ? 11 : 10)
												{
												case 6:
													break;
												case 5:
												case 7:
													goto IL_007c;
												case 9:
													goto IL_008d;
												case 0:
													goto IL_00ea;
												case 10:
												{
													string str2;
													str2 = "删除帮派";
													Form1.WriteLine(100, str2 + dBToDataTable.Rows[num3]["G_Name"]?.ToString() + "    " + dBToDataTable.Rows[num3]["FLD_NAME"].ToString());
													DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE FLD_NAME  ='{0}'", dBToDataTable.Rows[num3]["FLD_NAME"].ToString()));
													num2 = 4;
													num5 = 4;
													goto IL_0361;
												}
												case 11:
													num2 = 14;
													num5 = 14;
													goto case 14;
												case 14:
												{
													string str;
													str = "删除帮派";
													Form1.WriteLine(100, str + dBToDataTable.Rows[num3]["G_Name"]);
													DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_Guild WHERE G_Name  ='{0}'", dBToDataTable.Rows[0]["G_Name"].ToString()));
													DBA.ExeSqlCommand(string.Format("DELETE FROM TBL_XWWL_GuildMember WHERE G_Name  ='{0}'", dBToDataTable.Rows[0]["G_Name"].ToString()));
													num2 = 1;
													num5 = 1;
													goto IL_0361;
												}
												default:
													num4 = 0;
													Form1.WriteLine(100, "删除帮派数据开始");
													dBToDataTable = DBA.GetDBToDataTable("select * from TBL_XWWL_GuildMember");
													num2 = 3;
													num5 = 3;
													goto IL_0389;
												case 13:
													continue;
												case 8:
													goto IL_031b;
												case 12:
													goto IL_033d;
												case 1:
												case 4:
													goto IL_0361;
												case 3:
													goto IL_0389;
												case 2:
													goto end_IL_0389;
												}
												break;
											}
											break;
										}
										goto IL_003e;
										IL_031b:;
									}
									break;
								}
								num2 = 12;
								num5 = 12;
								goto IL_033d;
								IL_033d:
								dBToDataTable.Dispose();
								num2 = 2;
								num5 = 2;
								goto end_IL_0389;
							}
							break;
						}
						goto IL_0361;
						IL_0361:
						dataTable.Dispose();
						num3++;
						num2 = 7;
						num5 = 7;
					}
				}
				continue;
				end_IL_0389:
				break;
				IL_0389:;
			}
			Form1.WriteLine(100, "删除帮派数据完成" + num4);
		}

		private void Form2_Load(object sender, EventArgs e)
		{
			int num;
			num = 0;
			listView2.ListViewItemSorter = new ListViewColumnSorter();
			listView2.ColumnClick += ListViewHelper.ListView_ColumnClick;
			IEnumerator<地面物品类> enumerator;
			enumerator = World.ItmeTeM.Values.GetEnumerator();
			try
			{
				num = 0;
				地面物品类 地面物品类;
				地面物品类 = null;
				while (true)
				{
					num = 2;
					if (!enumerator.MoveNext())
					{
						break;
					}
					地面物品类 = enumerator.Current;
					num = 4;
					try
					{
						string[] array;
						array = new string[17];
						try
						{
							array[0] = BitConverter.ToInt64(地面物品类.物品.物品全局ID, 0).ToString();
							array[1] = Buffer.ToInt32(地面物品类.物品.物品ID, 0).ToString();
							array[2] = 地面物品类.物品.得到物品名称();
							array[3] = 地面物品类.Rxjh_Map.ToString();
							array[4] = 地面物品类.Rxjh_X.ToString();
							array[5] = 地面物品类.Rxjh_Y.ToString();
							array[6] = 地面物品类.物品.FLD_MAGIC0.ToString();
							array[7] = 地面物品类.物品.FLD_MAGIC1.ToString();
							array[8] = 地面物品类.物品.FLD_MAGIC2.ToString();
							array[9] = 地面物品类.物品.FLD_MAGIC3.ToString();
							array[10] = 地面物品类.物品.FLD_MAGIC4.ToString();
							array[11] = 地面物品类.物品优先权.UserName;
						}
						catch
						{
							array[0] = BitConverter.ToInt64(地面物品类.物品.物品全局ID, 0).ToString();
							array[1] = Buffer.ToInt32(地面物品类.物品.物品ID, 0).ToString();
							array[2] = 地面物品类.物品.得到物品名称();
							array[3] = 地面物品类.Rxjh_Map.ToString();
							array[4] = 地面物品类.Rxjh_X.ToString();
							array[5] = 地面物品类.Rxjh_Y.ToString();
							array[6] = 地面物品类.物品.FLD_MAGIC0.ToString();
							array[7] = 地面物品类.物品.FLD_MAGIC1.ToString();
							array[8] = 地面物品类.物品.FLD_MAGIC2.ToString();
							array[9] = 地面物品类.物品.FLD_MAGIC3.ToString();
							array[10] = 地面物品类.物品.FLD_MAGIC4.ToString();
						}
						listView2.Items.Insert(listView2.Items.Count, new ListViewItem(array));
					}
					catch
					{
					}
				}
				num = 3;
				num = 1;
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
			listView2 = new System.Windows.Forms.ListView();
			columnHeader2 = new System.Windows.Forms.ColumnHeader();
			columnHeader3 = new System.Windows.Forms.ColumnHeader();
			columnHeader4 = new System.Windows.Forms.ColumnHeader();
			columnHeader8 = new System.Windows.Forms.ColumnHeader();
			columnHeader10 = new System.Windows.Forms.ColumnHeader();
			columnHeader11 = new System.Windows.Forms.ColumnHeader();
			columnHeader12 = new System.Windows.Forms.ColumnHeader();
			columnHeader14 = new System.Windows.Forms.ColumnHeader();
			columnHeader13 = new System.Windows.Forms.ColumnHeader();
			columnHeader15 = new System.Windows.Forms.ColumnHeader();
			columnHeader16 = new System.Windows.Forms.ColumnHeader();
			columnHeader17 = new System.Windows.Forms.ColumnHeader();
			SuspendLayout();
			listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[12]
			{
				columnHeader2,
				columnHeader3,
				columnHeader4,
				columnHeader8,
				columnHeader10,
				columnHeader11,
				columnHeader12,
				columnHeader14,
				columnHeader13,
				columnHeader15,
				columnHeader16,
				columnHeader17
			});
			listView2.Dock = System.Windows.Forms.DockStyle.Fill;
			listView2.ForeColor = System.Drawing.SystemColors.WindowText;
			listView2.FullRowSelect = true;
			listView2.GridLines = true;
			listView2.Location = new System.Drawing.Point(0, 0);
			listView2.Name = "listView2";
			listView2.Size = new System.Drawing.Size(769, 384);
			listView2.TabIndex = 3;
			listView2.UseCompatibleStateImageBehavior = false;
			listView2.View = System.Windows.Forms.View.Details;
			columnHeader2.Text = "全局ID";
			columnHeader2.Width = 65;
			columnHeader3.Text = "物品ID";
			columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			columnHeader3.Width = 79;
			columnHeader4.Text = "物品名";
			columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			columnHeader4.Width = 98;
			columnHeader8.Text = "地图";
			columnHeader8.Width = 42;
			columnHeader10.Text = "X";
			columnHeader10.Width = 61;
			columnHeader11.Text = "Y";
			columnHeader11.Width = 61;
			columnHeader12.Text = "属性0";
			columnHeader12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			columnHeader14.Text = "属性1";
			columnHeader14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			columnHeader13.Text = "属性2";
			columnHeader13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			columnHeader15.Text = "属性3";
			columnHeader15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			columnHeader16.Text = "属性4";
			columnHeader16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			columnHeader17.Text = "优先";
			columnHeader17.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			columnHeader17.Width = 56;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(769, 384);
			base.Controls.Add(listView2);
			base.Name = "Form2";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			Text = "地面物品";
			base.Load += new System.EventHandler(Form2_Load);
			ResumeLayout(false);
		}
	}
}
