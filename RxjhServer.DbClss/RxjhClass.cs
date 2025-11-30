using RxjhServer.HelperTools;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace RxjhServer.DbClss
{
	public class RxjhClass
	{
		private static readonly ItmesIDClass itmesIDClass_0 = new ItmesIDClass();

		public static string Smethod_0(string string_0)
		{
			return BitConverter.ToString(new MD5CryptoServiceProvider().ComputeHash(Encoding.ASCII.GetBytes(string_0))).Replace("-", string.Empty).ToLower();
		}

		public static long GetDBItmeId()
		{
			return itmesIDClass_0.AcquireBuffer();
		}

		public static void 变更门服(int int_0, int int_1, int int_2)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  门服字={1},门服颜色={2}  WHERE  ID='{0}'", int_0, int_1, int_2));
		}

		public static void Msglog(string string_0, string string_1, string string_2, string string_3, int int_0)
		{
			DBA.ExeSqlCommand($"INSERT  INTO  MsgLog  (userid,username,ToUserName,msg,msgType)  VALUES      ('{string_0}','{string_1}','{string_2}','{string_3}',{int_0})");
		}

		public static void 掉落记录(string string_0, string string_1, long long_0, int int_0, string string_2, int int_1, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7, int int_8, string string_3)
		{
			int num;
			num = 4;
			int num2;
			num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				default:
					if (World.掉落记录 == 1)
					{
						num2 = 1;
						break;
					}
					return;
				case 1:
				{
					string sql;
					sql = "INSERT  INTO  掉落记录  (FLD_ID,FLD_NAME,FLD_QJID,FLD_PID,FLD_INAME,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_MAP,FLD_X,FLD_Y,FLD_TYPE)      VALUES      (@UserId,@UserName,@qjid,@pid,@iname,@magic0,@magic1,@magic2,@magic3,@magic4,@map,@x,@y,@type)";
					SqlParameter[] prams;
					prams = new SqlParameter[14]
					{
						SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, long_0),
						SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, int_0),
						SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, string_2),
						SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, int_1),
						SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, int_2),
						SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, int_3),
						SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, int_4),
						SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, int_5),
						SqlDBA.MakeInParam("@map", SqlDbType.Int, 4, int_6),
						SqlDBA.MakeInParam("@x", SqlDbType.Int, 4, int_7),
						SqlDBA.MakeInParam("@y", SqlDbType.Int, 4, int_8),
						SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, string_3)
					};
					Queue sqlPool;
					sqlPool = World.SqlPool;
					DbPoolClass dbPoolClass;
					dbPoolClass = new DbPoolClass();
					dbPoolClass.Conn = DBA.getstrConnection(null);
					dbPoolClass.Prams = prams;
					dbPoolClass.Sql = sql;
					dbPoolClass.Type = 1;
					sqlPool.Enqueue(dbPoolClass);
					num2 = 0;
					break;
				}
				}
			}
		}

		public static void 商店记录(string string_0, string string_1, int int_0, string string_2, string string_3, int int_1, long long_0, int int_2, int int_3, int int_4, int int_5, int int_6)
		{
			int num;
			num = 19;
			int num2;
			num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				default:
					if (World.商店记录 == 1)
					{
						num2 = 1;
						break;
					}
					return;
				case 1:
				{
					string sql;
					sql = "INSERT  INTO  商店记录  (FLD_ID,FLD_NAME,FLD_PID,FLD_INAME,FLD_TYPE,FLD_NUM,FLD_PRICE,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4)      VALUES      (@UserId,@UserName,@pid,@iname,@type,@number,@price,@magic0,@magic1,@magic2,@magic3,@magic4)";
					SqlParameter[] prams;
					prams = new SqlParameter[12]
					{
						SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, int_0),
						SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, string_2),
						SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, string_3),
						SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, int_1),
						SqlDBA.MakeInParam("@price", SqlDbType.VarChar, 50, long_0.ToString()),
						SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, int_2),
						SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, int_3),
						SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, int_4),
						SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, int_5),
						SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, int_6)
					};
					Queue sqlPool;
					sqlPool = World.SqlPool;
					DbPoolClass dbPoolClass;
					dbPoolClass = new DbPoolClass();
					dbPoolClass.Conn = DBA.getstrConnection(null);
					dbPoolClass.Prams = prams;
					dbPoolClass.Sql = sql;
					dbPoolClass.Type = 1;
					sqlPool.Enqueue(dbPoolClass);
					num2 = 0;
					break;
				}
				}
			}
		}

		public static void 药品记录(string string_0, string string_1, int int_0, string string_2, int int_1)
		{
			int num;
			num = 13;
			int num2;
			num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				default:
					if (World.药品记录 == 1)
					{
						num2 = 2;
						break;
					}
					return;
				case 2:
				{
					string sql;
					sql = "INSERT  INTO  药品记录  (FLD_ID,FLD_NAME,FLD_PID,FLD_INAME,FLD_NUM)  VALUES  (@UserId,@UserName,@pid,@iname,@number)";
					SqlParameter[] prams;
					prams = new SqlParameter[5]
					{
						SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, int_0),
						SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, string_2),
						SqlDBA.MakeInParam("@number", SqlDbType.Int, 4, int_1)
					};
					Queue sqlPool;
					sqlPool = World.SqlPool;
					DbPoolClass dbPoolClass;
					dbPoolClass = new DbPoolClass();
					dbPoolClass.Conn = DBA.getstrConnection(null);
					dbPoolClass.Prams = prams;
					dbPoolClass.Sql = sql;
					dbPoolClass.Type = 1;
					sqlPool.Enqueue(dbPoolClass);
					num2 = 0;
					break;
				}
				}
			}
		}

		public static void 合成记录(string string_0, string string_1, string string_2, int int_0, string string_3, string string_4, 物品类 物品类_0)
		{
			int num;
			num = 11;
			int num2;
			num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				default:
					if (World.合成记录 == 1)
					{
						num2 = 2;
						break;
					}
					return;
				case 2:
				{
					string sql;
					sql = "INSERT  INTO  合成记录  (FLD_ID,FLD_NAME,FLD_QJID,FLD_PID,FLD_INAME,FLD_MAGIC0,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_TYPE,FLD_CZID,FLD_SUCCESS,FLD_QHJD)      VALUES      (@UserId,@UserName,@qjid,@pid,@iname,@magic0,@magic1,@magic2,@magic3,@magic4,@type,@czid,@success,@qhjd)";
					SqlParameter[] prams;
					prams = new SqlParameter[14]
					{
						SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@qjid", SqlDbType.Int, 4, (int)物品类_0.Get物品全局ID),
						SqlDBA.MakeInParam("@pid", SqlDbType.Int, 4, (int)物品类_0.Get物品ID),
						SqlDBA.MakeInParam("@iname", SqlDbType.VarChar, 30, 物品类_0.得到物品名称()),
						SqlDBA.MakeInParam("@magic0", SqlDbType.Int, 4, 物品类_0.FLD_MAGIC0),
						SqlDBA.MakeInParam("@magic1", SqlDbType.Int, 4, 物品类_0.FLD_MAGIC1),
						SqlDBA.MakeInParam("@magic2", SqlDbType.Int, 4, 物品类_0.FLD_MAGIC2),
						SqlDBA.MakeInParam("@magic3", SqlDbType.Int, 4, 物品类_0.FLD_MAGIC3),
						SqlDBA.MakeInParam("@magic4", SqlDbType.Int, 4, 物品类_0.FLD_MAGIC4),
						SqlDBA.MakeInParam("@type", SqlDbType.VarChar, 30, string_3),
						SqlDBA.MakeInParam("@czid", SqlDbType.Int, 4, int_0),
						SqlDBA.MakeInParam("@success", SqlDbType.VarChar, 30, string_4),
						SqlDBA.MakeInParam("@qhjd", SqlDbType.Int, 4, 物品类_0.FLD_强化数量)
					};
					Queue sqlPool;
					sqlPool = World.SqlPool;
					DbPoolClass dbPoolClass;
					dbPoolClass = new DbPoolClass();
					dbPoolClass.Conn = DBA.getstrConnection(null);
					dbPoolClass.Prams = prams;
					dbPoolClass.Sql = sql;
					dbPoolClass.Type = 1;
					sqlPool.Enqueue(dbPoolClass);
					num2 = 0;
					break;
				}
				}
			}
		}

		public static void 百宝记录(string string_0, string string_1, double double_0, string string_2, int int_0, int int_1)
		{
			DBA.ExeSqlCommand($"INSERT  INTO  百宝记录  (UserId,UserName,物品ID,物品名,物品数量,元宝数)  VALUES  ('{string_0}','{string_1}','{double_0}','{string_2}',{int_0},{int_1})");
		}

		public static void 登陆记录(string string_0, string string_1, string string_2, string string_3)
		{
			int num;
			num = 14;
			int num2;
			num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				default:
					if (World.登陆记录 == 1)
					{
						num2 = 2;
						break;
					}
					return;
				case 2:
				{
					string sql;
					sql = "INSERT  INTO  登陆记录  (UserId,UserName,UserIp,类型)  VALUES  (@UserId,@UserName,@UserIp,@类型)";
					SqlParameter[] prams;
					prams = new SqlParameter[4]
					{
						SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@UserIp", SqlDbType.VarChar, 30, string_2),
						SqlDBA.MakeInParam("@类型", SqlDbType.VarChar, 30, string_3)
					};
					Queue sqlPool;
					sqlPool = World.SqlPool;
					DbPoolClass dbPoolClass;
					dbPoolClass = new DbPoolClass();
					dbPoolClass.Conn = DBA.getstrConnection(null);
					dbPoolClass.Prams = prams;
					dbPoolClass.Sql = sql;
					dbPoolClass.Type = 1;
					sqlPool.Enqueue(dbPoolClass);
					num2 = 0;
					break;
				}
				}
			}
		}

		public static void 物品记录(string string_0, string string_1, string string_2, string string_3, double double_0, int int_0, string string_4, int int_1, string string_5, int int_2, string string_6)
		{
			int num;
			num = 1;
			int num2;
			num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				default:
					if (World.物品记录 == 1)
					{
						num2 = 1;
						break;
					}
					return;
				case 1:
				{
					string sql;
					sql = "INSERT  INTO  物品记录  (UserId,UserName,ToUserId,ToUserName,全局ID,物品ID,物品名,物品数量,物品属性,钱数,类型)      VALUES      (@UserId,@UserName,@ToUserId,@ToUserName,@全局ID,@物品ID,@物品名,@物品数量,@物品属性,@钱数,@类型)";
					SqlParameter[] prams;
					prams = new SqlParameter[11]
					{
						SqlDBA.MakeInParam("@UserId", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@UserName", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@ToUserId", SqlDbType.VarChar, 30, string_2),
						SqlDBA.MakeInParam("@ToUserName", SqlDbType.VarChar, 30, string_3),
						SqlDBA.MakeInParam("@全局ID", SqlDbType.VarChar, 30, double_0),
						SqlDBA.MakeInParam("@物品ID", SqlDbType.VarChar, 30, int_0),
						SqlDBA.MakeInParam("@物品名", SqlDbType.VarChar, 30, string_4),
						SqlDBA.MakeInParam("@物品数量", SqlDbType.Int, 4, int_1),
						SqlDBA.MakeInParam("@物品属性", SqlDbType.VarChar, 100, string_5),
						SqlDBA.MakeInParam("@钱数", SqlDbType.Int, 4, int_2),
						SqlDBA.MakeInParam("@类型", SqlDbType.VarChar, 10, string_6)
					};
					Queue sqlPool;
					sqlPool = World.SqlPool;
					DbPoolClass dbPoolClass;
					dbPoolClass = new DbPoolClass();
					dbPoolClass.Conn = DBA.getstrConnection(null);
					dbPoolClass.Prams = prams;
					dbPoolClass.Sql = sql;
					dbPoolClass.Type = 1;
					sqlPool.Enqueue(dbPoolClass);
					num2 = 0;
					break;
				}
				}
			}
		}

		public static void 帮战赌注(string string_0, string string_1, int int_0, int int_1)
		{
			DBA.ExeSqlCommand($"INSERT  INTO  帮战赌注  (UserId,UserName,帮派ID,元宝数)  VALUES  ('{string_0}','{string_1}',{int_0},{int_1})");
		}

		public static void 帮战赌注删除(string string_0, string string_1, int int_0, int int_1)
		{
			int num;
			num = 6;
			DBA.ExeSqlCommand($"DELETE  FROM  帮战赌注  WHERE  UserId  =  '{string_0}'  and  UserName='{string_1}'  and  UserName='{int_0}'");
			switch (int_1)
			{
			case -1:
				DBA.ExeSqlCommand($"UPDATE  TBL_XWWL_Guild  SET  败=败+1  WHERE  ID='{int_0}'");
				百宝记录(string_0, string_1, 0.0, "帮战失败输掉", 1, 50);
				break;
			case 0:
				DBA.ExeSqlCommand($"UPDATE  TBL_XWWL_Guild  SET  平=平+1  WHERE  ID='{int_0}'");
				break;
			case 1:
				DBA.ExeSqlCommand($"UPDATE  TBL_XWWL_Guild  SET  胜=胜+1  WHERE  ID='{int_0}'");
				百宝记录(string_0, string_1, 0.0, "帮战胜利得到", 1, 50);
				break;
			}
		}

		public static void 申请门徽(int int_0, byte[] byte_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  门徽={1}  WHERE  ID='{0}'", int_0, Converter.ToString1(byte_0)));
		}

		public static byte[] 得到门徽(int int_0)
		{
			int num;
			num = 4;
			try
			{
				byte[] array;
				array = null;
				byte[] array2;
				array2 = null;
				DataTable dBToDataTable;
				dBToDataTable = DBA.GetDBToDataTable($"SELECT  *  FROM  TBL_XWWL_Guild  WHERE  ID  =  {int_0}");
				if (dBToDataTable == null)
				{
					return null;
				}
				if (dBToDataTable.Rows.Count == 0)
				{
					dBToDataTable.Dispose();
					return null;
				}
				if (Buffer.IsEquals(dBToDataTable.Rows[0]["门徽"].GetType().ToString(), "System.DBNull"))
				{
					dBToDataTable.Dispose();
					return null;
				}
				array = (byte[])dBToDataTable.Rows[0]["门徽"];
				if (array != null)
				{
					dBToDataTable.Dispose();
					return array;
				}
				dBToDataTable.Dispose();
				return null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "得到门徽出错      " + ex.Message);
				return null;
			}
		}

		public static void 帮派赋予职位(int int_0, string string_0)
		{
			DBA.ExeSqlCommand("UPDATE  TBL_XWWL_GuildMember  SET  Leve=@zw  WHERE  FLD_NAME=@Username", new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_0)
			});
		}

		public static void 赋予帮主职位(string string_0, string string_1, string string_2)
		{
			string string_3;
			string_3 = "UPDATE  TBL_XWWL_GuildMember  SET  Leve=@zw  WHERE  FLD_NAME=@Username";
			SqlParameter[] sqlParameter_;
			sqlParameter_ = new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, 5),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1)
			};
			string string_4;
			string_4 = "UPDATE  TBL_XWWL_Guild  SET  G_Master=@Uname  WHERE  G_Name=@Gname";
			SqlParameter[] sqlParameter_2;
			sqlParameter_2 = new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@Uname", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@Gname", SqlDbType.VarChar, 30, string_2)
			};
			DBA.ExeSqlCommand(string_3, sqlParameter_);
			DBA.ExeSqlCommand(string_4, sqlParameter_2);
		}

		public static int 创建帮派确认(string string_0)
		{
			return (int)DBA.GetDBValue_3("EXEC  XWWL_SELECT_Guild_DATA  @bpnamea", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@bpnamea", SqlDbType.VarChar, 30, string_0)
			});
		}

		public static int 创建帮派(string string_0, string string_1, int int_0)
		{
			return (int)DBA.GetDBValue_3("EXEC  XWWL_INT_Guild_DATA_New  @name,  @bpname,@leve", new SqlParameter[3]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_0)
			});
		}

		public static int 加入帮派(string string_0, string string_1, int int_0)
		{
			return (int)DBA.GetDBValue_3(string.Format("EXEC  XWWL_JR_Guild_DATA_New  @name,  @bpname,@leve", string_0, string_1, int_0), new SqlParameter[3]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_0)
			});
		}

		public static int 退出门派(string string_0)
		{
			return (int)DBA.GetDBValue_3("EXEC  XWWL_Out_Guild_DATA  @name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
		}

		public static int 逐出门派(string string_0, string string_1)
		{
			return (int)DBA.GetDBValue_3("EXEC  XWWL_OutBz_Guild_DATA  @name,  @bpname", new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1)
			});
		}

		public static int GetUserName(string string_0)
		{
			int num;
			num = 8;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  FLD_NAME  FROM  TBL_XWWL_Char  WHERE  FLD_NAME=@name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 1;
			int num3;
			num3 = 1;
			while (true)
			{
				switch ((dBToDataTable == null) ? 2 : 3)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  FLD_NAME  FROM  TBL_XWWL_Char  WHERE  FLD_NAME=@name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 1;
					num3 = 1;
					continue;
				case 2:
					return -1;
				case 3:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 0;
						num3 = 0;
						break;
					}
					dBToDataTable.Dispose();
					return -1;
				case 1:
					continue;
				case 0:
					break;
				}
				break;
			}
			dBToDataTable.Dispose();
			return 1;
		}

		public static DataTable 得到帮派人数(string string_0)
		{
			int num;
			num = 1;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_GuildMember  WHERE  G_Name  =@name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 1;
			int num3;
			num3 = 1;
			while (true)
			{
				switch ((dBToDataTable == null) ? 2 : 3)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_GuildMember  WHERE  G_Name  =@name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 1;
					num3 = 1;
					continue;
				case 2:
					return null;
				case 3:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 0;
						num3 = 0;
						break;
					}
					return dBToDataTable;
				case 1:
					continue;
				case 0:
					break;
				}
				break;
			}
			return null;
		}

		public static DataTable DU_LIEU_BANG_DANG(string string_0)
		{
			int num;
			num = 4;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Guild  WHERE  G_Name  =  @name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			while (true)
			{
				switch ((dBToDataTable == null) ? 3 : 2)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Guild  WHERE  G_Name  =  @name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 0;
					num3 = 0;
					break;
				case 2:
					if (dBToDataTable.Rows.Count != 0)
					{
						num2 = 1;
						num3 = 1;
						goto case 1;
					}
					return null;
				case 1:
					return dBToDataTable;
				case 3:
					return null;
				case 0:
					break;
				}
			}
		}

		public static DataTable 得到门战帮派数据(string string_0)
		{
			int num;
			num = 1;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_GuildPVP  WHERE  帮派  =  @name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			while (true)
			{
				switch ((dBToDataTable == null) ? 3 : 2)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_GuildPVP  WHERE  帮派  =  @name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 0;
					num3 = 0;
					break;
				case 2:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 1;
						num3 = 1;
						goto case 1;
					}
					return dBToDataTable;
				case 1:
					return null;
				case 3:
					return null;
				case 0:
					break;
				}
			}
		}

		public static DataTable GetUserNameBp(string string_0)
		{
			int num;
			num = 8;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("EXEC  XWWL_LOAD_Guild  @name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			while (true)
			{
				switch ((dBToDataTable == null) ? 3 : 2)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("EXEC  XWWL_LOAD_Guild  @name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 0;
					num3 = 0;
					break;
				case 2:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 1;
						num3 = 1;
						goto case 1;
					}
					return dBToDataTable;
				case 1:
					return null;
				case 3:
					return null;
				case 0:
					break;
				}
			}
		}

		public static DataTable GetUserWarehouse(string string_0, string string_1)
		{
			int num;
			num = 6;
			DataTable dataTable;
			dataTable = null;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("select  *  from    [TBL_XWWL_Warehouse]    where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1)
			});
			if (dBToDataTable == null)
			{
				return null;
			}
			if (dBToDataTable.Rows.Count != 0)
			{
				return dBToDataTable;
			}
			DBA.ExeSqlCommand("EXEC  XWWL_CREATE_USER_BANK  @Userid,@Username,@aa,@zb", new SqlParameter[4]
			{
				SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1),
				SqlDBA.MakeInParam("@aa", SqlDbType.Int, 0, 0),
				SqlDBA.MakeInParam("@zb", SqlDbType.VarBinary, World.数据库单个物品大小 * 60, new byte[World.数据库单个物品大小 * 60])
			});
			dataTable = DBA.GetDBToDataTable("select  *  from  [TBL_XWWL_Warehouse]  where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, string_1)
			});
			if (dataTable == null)
			{
				return null;
			}
			if (dataTable.Rows.Count == 0)
			{
				return null;
			}
			return dataTable;
		}

		public static DataTable GetUserPublicWarehouse(string string_0)
		{
			int num;
			num = 15;
			DataTable dataTable;
			dataTable = null;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("select  *  from  [TBL_XWWL_PublicWarehouse]  where  FLD_ID=@Userid", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0)
			});
			if (dBToDataTable == null)
			{
				return null;
			}
			if (dBToDataTable.Rows.Count != 0)
			{
				return dBToDataTable;
			}
			Converter.ToString1(new byte[World.数据库单个物品大小 * 60]);
			Converter.ToString1(new byte[60]);
			DBA.ExeSqlCommand("EXEC  XWWL_CREATE_ID_BANK      @Userid,@aaa,@ck,@ck1", new SqlParameter[4]
			{
				SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@aaa", SqlDbType.Int, 0, 0),
				SqlDBA.MakeInParam("@ck", SqlDbType.VarBinary, World.数据库单个物品大小 * 60, new byte[World.数据库单个物品大小 * 60]),
				SqlDBA.MakeInParam("@ck1", SqlDbType.VarBinary, 50, new byte[50])
			});
			dataTable = DBA.GetDBToDataTable("select  *  from  [TBL_XWWL_PublicWarehouse]  where  FLD_ID='" + string_0 + "'", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, string_0)
			});
			if (dataTable == null)
			{
				return null;
			}
			if (dataTable.Rows.Count == 0)
			{
				return null;
			}
			return dataTable;
		}

		public static int SetUserName(string string_0, string string_1, int int_0, byte[] byte_0)
		{
			int num;
			num = 4;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			DataTable dataTable;
			dataTable = null;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			int num6;
			num6 = 0;
			List<int> list;
			list = null;
			int num7;
			num7 = 0;
			byte[] array;
			array = new byte[73];
			byte[] array2;
			array2 = new byte[1095];
			byte[] array3;
			array3 = new byte[2628];
			byte[] bytes;
			bytes = Buffer.GetBytes(GetDBItmeId());
			byte[] array4;
			array4 = new byte[4];
			byte[] bytes2;
			bytes2 = Buffer.GetBytes(1);
			num2 = 13;
			int num8;
			num8 = 13;
			while (true)
			{
				switch (int_0)
				{
				case 13:
					array4 = Buffer.GetBytes(500204001);
					num2 = 0;
					break;
				case 12:
					array4 = Buffer.GetBytes(300204001);
					num2 = 17;
					break;
				case 11:
					array4 = Buffer.GetBytes(400204001);
					num2 = 21;
					break;
				case 10:
					array4 = Buffer.GetBytes(900200001);
					num2 = 10;
					break;
				case 9:
					array4 = Buffer.GetBytes(200204001);
					num2 = 12;
					break;
				case 8:
					array4 = Buffer.GetBytes(100204001);
					num2 = 36;
					break;
				case 7:
					array4 = Buffer.GetBytes(800200001);
					num2 = 1;
					break;
				case 6:
					array4 = Buffer.GetBytes(700200002);
					num2 = 38;
					break;
				case 5:
					array4 = Buffer.GetBytes(500200002);
					num2 = 31;
					break;
				case 4:
					array4 = Buffer.GetBytes(400200002);
					num2 = 15;
					break;
				case 3:
					array4 = Buffer.GetBytes(300200002);
					num2 = 24;
					break;
				case 2:
					array4 = Buffer.GetBytes(200200002);
					num2 = 5;
					break;
				case 1:
					array4 = Buffer.GetBytes(100200002);
					num2 = 44;
					break;
				default:
					num2 = 26;
					break;
				}
				while (true)
				{
					switch (num2)
					{
					case 0:
					case 1:
					case 5:
					case 10:
					case 12:
					case 15:
					case 17:
					case 19:
					case 21:
					case 24:
					case 31:
					case 36:
					case 38:
					case 44:
						array4 = Buffer.GetBytes(1008000527);
						System.Buffer.BlockCopy(bytes, 0, array, 0, 4);
						System.Buffer.BlockCopy(array4, 0, array, 8, 4);
						System.Buffer.BlockCopy(bytes2, 0, array, 12, 4);
						System.Buffer.BlockCopy(array, 0, array3, 0, 73);
						num3 = 0;
						dataTable = DBA.GetDBToDataTable("Select FLD_INDEX FROM TBL_XWWL_Char Where FLD_ID=@FLD_ID", new SqlParameter[1]
						{
							SqlDBA.MakeInParam("@FLD_ID", SqlDbType.VarChar, 30, string_0)
						});
						num2 = 43;
						num8 = 43;
						goto case 43;
					case 43:
						if (dataTable.Rows.Count < 4)
						{
							num2 = 32;
							num8 = 32;
							goto case 32;
						}
						num2 = 20;
						num8 = 20;
						goto case 20;
					case 32:
						if (dataTable.Rows.Count == 0)
						{
							num2 = 3;
							num8 = 3;
							goto case 3;
						}
						list = new List<int>();
						num7 = 0;
						num2 = 29;
						num8 = 29;
						goto case 28;
					case 3:
						num3 = 0;
						num2 = 11;
						num8 = 11;
						goto case 2;
					case 9:
						if (num7 < dataTable.Rows.Count)
						{
							int item;
							item = (int)dataTable.Rows[num7]["FLD_INDEX"];
							list.Add(item);
							num7++;
							num2 = 28;
							num8 = 28;
							goto case 28;
						}
						num2 = 40;
						num8 = 40;
						goto case 40;
					case 28:
					case 29:
						num2 = 9;
						num8 = 9;
						goto case 9;
					case 40:
						num6 = 0;
						num2 = 16;
						num8 = 16;
						goto case 16;
					case 14:
						if (num6 < 4)
						{
							num2 = 39;
							num8 = 39;
							goto case 39;
						}
						num2 = 2;
						num8 = 2;
						goto case 2;
					case 39:
						if (list.Contains(num6))
						{
							num6++;
							num2 = 37;
							num8 = 37;
							goto case 16;
						}
						num2 = 25;
						num8 = 25;
						goto case 25;
					case 16:
					case 37:
						num2 = 14;
						num8 = 14;
						goto case 14;
					case 25:
						num3 = num6;
						num2 = 23;
						num8 = 23;
						goto case 2;
					case 2:
					case 11:
					case 23:
						dataTable.Dispose();
						num4 = 0;
						num5 = 0;
						num2 = 4;
						num8 = 4;
						goto case 4;
					case 4:
						switch (int_0)
						{
						default:
							num2 = 35;
							break;
						case 4:
							num4 = 124;
							num5 = 116;
							num2 = 30;
							break;
						case 6:
							num4 = 130;
							num5 = 114;
							num2 = 6;
							break;
						case 7:
							num4 = 124;
							num5 = 136;
							num2 = 34;
							break;
						case 1:
						case 8:
							num4 = 145;
							num5 = 116;
							num2 = 8;
							break;
						case 10:
							num4 = 145;
							num5 = 116;
							num2 = 18;
							break;
						case 11:
							num4 = 124;
							num5 = 116;
							num2 = 41;
							break;
						case 2:
						case 3:
						case 5:
						case 9:
						case 12:
							num4 = 133;
							num5 = 118;
							num2 = 33;
							break;
						case 13:
							num4 = 118;
							num5 = 136;
							num2 = 7;
							break;
						}
						continue;
					case 26:
						num2 = 19;
						num8 = 19;
						goto case 0;
					default:
						array = new byte[73];
						array2 = new byte[1095];
						array3 = new byte[2628];
						bytes = Buffer.GetBytes(GetDBItmeId());
						array4 = new byte[4];
						bytes2 = Buffer.GetBytes(1);
						num2 = 13;
						num8 = 13;
						break;
					case 35:
						num2 = 22;
						num8 = 22;
						goto case 6;
					case 6:
					case 7:
					case 8:
					case 18:
					case 22:
					case 30:
					case 33:
					case 34:
					case 41:
						num2 = 42;
						num8 = 42;
						goto case 42;
					case 42:
						if (DBA.ExeSqlCommand("EXEC XWWL_INT_USER_DATA @FLD_ID,@name,@rwid,@zy,@hp,@mp,@coue,@xrwhex,@xrwhex2", new SqlParameter[9]
						{
							SqlDBA.MakeInParam("@FLD_ID", SqlDbType.VarChar, 30, string_0),
							SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_1),
							SqlDBA.MakeInParam("@rwid", SqlDbType.Int, 0, num3),
							SqlDBA.MakeInParam("@zy", SqlDbType.Int, 0, int_0),
							SqlDBA.MakeInParam("@hp", SqlDbType.Int, 0, num4),
							SqlDBA.MakeInParam("@mp", SqlDbType.Int, 0, num5),
							SqlDBA.MakeInParam("@coue", SqlDbType.VarBinary, 10, byte_0),
							SqlDBA.MakeInParam("@xrwhex", SqlDbType.VarBinary, array2.Length, array2),
							SqlDBA.MakeInParam("@xrwhex2", SqlDbType.VarBinary, array3.Length, array3)
						}) == -1)
						{
							num2 = 27;
							num8 = 27;
							goto case 27;
						}
						return 1;
					case 27:
						return -1;
					case 20:
						dataTable.Dispose();
						return -1;
					case 13:
						break;
					}
					break;
				}
			}
		}

		public static int GetCwUserName(string string_0, string string_1, int int_0, long long_0)
		{
			int num;
			num = 12;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  Name  FROM  TBL_XWWL_Cw  WHERE  Name=@name", string_0), new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 5;
			int num3;
			num3 = 5;
			while (true)
			{
				switch ((dBToDataTable == null) ? 1 : 3)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  Name  FROM  TBL_XWWL_Cw  WHERE  Name=@name", string_0), new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 5;
					num3 = 5;
					continue;
				case 1:
					return -1;
				case 3:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 4;
						num3 = 4;
						goto case 4;
					}
					dBToDataTable.Dispose();
					return -1;
				case 4:
					dBToDataTable.Dispose();
					num2 = 2;
					num3 = 2;
					goto case 2;
				case 2:
					if (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_Cw_DATA  @zrname,@name,@id,@type,@zb1,@zb2", string_1, string_0, long_0, int_0, Converter.ToString(new byte[292]), Converter.ToString(new byte[1168])), new SqlParameter[6]
					{
						SqlDBA.MakeInParam("@zrname", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@id", SqlDbType.Int, 0, long_0),
						SqlDBA.MakeInParam("@type", SqlDbType.Int, 0, int_0),
						SqlDBA.MakeInParam("@zb1", SqlDbType.VarBinary, 5 * World.数据库单个物品大小, new byte[5 * World.数据库单个物品大小]),
						SqlDBA.MakeInParam("@zb2", SqlDbType.VarBinary, 16 * World.数据库单个物品大小, new byte[16 * World.数据库单个物品大小])
					}) != -1)
					{
						num2 = 0;
						num3 = 0;
						break;
					}
					return -1;
				case 5:
					continue;
				case 0:
					break;
				}
				break;
			}
			return 1;
		}

		public static void 更新门派荣誉(string string_0, string string_1, int int_0, int int_1, int int_2, int int_3, int int_4, string string_2)
		{
			int num;
			num = 5;
			try
			{
				SqlParameter[] prams;
				prams = new SqlParameter[8]
				{
					SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
					SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
					SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
					SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
					SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
					SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
					SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
					SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
				};
				DbPoolClass dbPoolClass;
				dbPoolClass = new DbPoolClass();
				dbPoolClass.Conn = DBA.getstrConnection(null);
				dbPoolClass.Prams = prams;
				dbPoolClass.Sql = "UPDATE_menpai_DATA_New";
				DbPoolClass obj;
				obj = dbPoolClass;
				World.SqlPool.Enqueue(obj);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "保存门派排行数据出错" + ex.Message);
			}
		}

		public static int Set个人元宝荣誉数据(int int_0, string string_0, int int_1, int int_2, int int_3, string string_1, string string_2, int int_4)
		{
			int num;
			num = 17;
			int num2;
			num2 = 0;
			DataTable dataTable;
			dataTable = null;
			int num3;
			num3 = 0;
			bool flag;
			flag = true;
			while (true)
			{
				IL_02f3:
				if (string_1 != null)
				{
					num2 = 2;
					num3 = 2;
					goto IL_02e7;
				}
				goto IL_0049;
				IL_002a:
				if (!(string_1 == ""))
				{
					goto IL_02dd;
				}
				num2 = 6;
				num3 = 6;
				goto IL_0049;
				IL_0049:
				string_1 = "";
				Form1.WriteLine(1, "string_1  " + string_1);
				num2 = 3;
				num3 = 3;
				goto IL_02dd;
				IL_02dd:
				while (true)
				{
					//IL_02dd:
					dataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_人物名  FROM  TBL_荣誉系统  WHERE  FLD_人物名=@name  and  FLD_类型=@lx", string_0, int_0), new SqlParameter[2]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, int_0)
					});
					num2 = 9;
					num3 = 9;
					while (true)
					{
						switch ((dataTable == null) ? 5 : 7)
						{
						case 11:
							break;
						case 6:
							goto IL_0049;
						case 5:
							return -1;
						case 7:
							if (dataTable.Rows.Count == 0)
							{
								num2 = 12;
								num3 = 12;
								goto case 12;
							}
							dataTable.Dispose();
							num2 = 4;
							num3 = 4;
							goto case 4;
						case 4:
							if (DBA.ExeSqlCommand(string.Format("UPDATE  TBL_荣誉系统  SET  FLD_分数  =FLD_分数+{0},FLD_帮派='{3}'  WHERE  FLD_人物名='{1}'  and    FLD_类型={2}", int_4, string_0, int_0, string_1), "GameServer") != -1)
							{
								num2 = 10;
								num3 = 10;
								goto case 10;
							}
							return -1;
						case 10:
							return 1;
						case 12:
							dataTable.Dispose();
							num2 = 8;
							num3 = 8;
							goto case 8;
						case 8:
							if (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_RY_DATA  @lx,@name,@job,@level,@zx,@bpname,@mzname,@jf", int_0, string_0, int_1, int_2, int_3, string_1, string_2, int_4), new SqlParameter[8]
							{
								SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, int_0),
								SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
								SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_1),
								SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, int_2),
								SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_3),
								SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1),
								SqlDBA.MakeInParam("@mzname", SqlDbType.VarChar, 30, string_2),
								SqlDBA.MakeInParam("@jf", SqlDbType.Int, 0, int_4)
							}) != -1)
							{
								num2 = 1;
								num3 = 1;
								goto case 1;
							}
							return -1;
						case 1:
							return 1;
						case 9:
							continue;
						case 3:
							goto IL_02dd;
						case 2:
							goto IL_02e7;
						default:
							goto IL_02f3;
						}
						break;
					}
					break;
				}
				goto IL_002a;
				IL_02e7:
				num2 = 11;
				num3 = 11;
				goto IL_002a;
			}
		}

		public static int DU_LIEU_DANH_DU_CA_NHAN(int int_0, string string_0, int int_1, int int_2, int int_3, string string_1, string string_2, int int_4)
		{
			int num;
			num = 3;
			DataTable dataTable;
			dataTable = null;
			bool flag;
			flag = true;
			while (true)
			{
				IL_0330:
				DataTable dataTable2;
				dataTable2 = DU_LIEU_BANG_DANG(string_1);
				int num2;
				num2 = 2;
				int num3;
				num3 = 2;
				bool flag2;
				flag2 = true;
				while (true)
				{
					if (dataTable2 != null)
					{
						num2 = 3;
						num3 = 3;
						goto IL_02e6;
					}
					goto IL_02dc;
					IL_003d:
					string_2 = dataTable2.Rows[0]["G_Master"].ToString();
					num2 = 13;
					num3 = 13;
					goto IL_0312;
					IL_02dc:
					while (true)
					{
						//IL_02dc:
						dataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_人物名  FROM  TBL_荣誉系统  WHERE  FLD_人物名=@name  and  FLD_类型=@lx", string_0, int_0), new SqlParameter[2]
						{
							SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
							SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, int_0)
						});
						num2 = 7;
						num3 = 7;
						while (true)
						{
							switch ((dataTable == null) ? 10 : 4)
							{
							case 2:
								break;
							case 8:
								goto IL_003d;
							case 4:
								if (dataTable.Rows.Count == 0)
								{
									num2 = 12;
									num3 = 12;
									goto case 12;
								}
								dataTable.Dispose();
								num2 = 9;
								num3 = 9;
								goto case 9;
							case 9:
								if (DBA.ExeSqlCommand($"UPDATE  TBL_荣誉系统  SET  FLD_分数  =FLD_分数+{int_4}  WHERE  FLD_人物名='{string_0}'  and    FLD_类型={int_0}", "GameServer") != -1)
								{
									num2 = 5;
									num3 = 5;
									goto case 5;
								}
								return -1;
							case 5:
								return 1;
							case 10:
								return -1;
							case 12:
								dataTable.Dispose();
								num2 = 1;
								num3 = 1;
								goto case 1;
							case 1:
								if (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_RY_DATA  @lx,@name,@job,@level,@zx,@bpname,@mzname,@jf", int_0, string_0, int_1, int_2, int_3, string_1, string_2, int_4), new SqlParameter[8]
								{
									SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, int_0),
									SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
									SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_1),
									SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, int_2),
									SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_3),
									SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_1),
									SqlDBA.MakeInParam("@mzname", SqlDbType.VarChar, 30, string_2),
									SqlDBA.MakeInParam("@jf", SqlDbType.Int, 0, int_4)
								}) != -1)
								{
									num2 = 0;
									num3 = 0;
									goto case 0;
								}
								return -1;
							case 0:
								return 1;
							case 7:
								continue;
							case 11:
								goto IL_02dc;
							case 3:
								goto IL_02e6;
							case 6:
								goto IL_02ef;
							case 13:
								goto IL_0312;
							default:
								goto IL_0330;
							}
							break;
						}
						break;
					}
					continue;
					IL_02e6:
					num2 = 6;
					num3 = 6;
					goto IL_02ef;
					IL_02ef:
					if (dataTable2.Rows.Count > 0)
					{
						num2 = 8;
						num3 = 8;
						goto IL_003d;
					}
					goto IL_0312;
					IL_0312:
					dataTable2.Dispose();
					num2 = 11;
					num3 = 11;
					goto IL_02dc;
				}
			}
		}

		public static int Set帮派荣誉数据(string string_0, string string_1, int int_0, int int_1, int int_2, int int_3)
		{
			int num;
			num = 16;
			string text;
			text = null;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_荣誉系统  WHERE  FLD_类型  =  3  and  FLD_帮派=@mpname", string_0), new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@mpname", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 1;
			int num3;
			num3 = 1;
			while (true)
			{
				switch ((dBToDataTable == null) ? 6 : 7)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  *  FROM  TBL_荣誉系统  WHERE  FLD_类型  =  3  and  FLD_帮派=@mpname", string_0), new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@mpname", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 1;
					num3 = 1;
					continue;
				case 6:
					return -1;
				case 7:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 2;
						num3 = 2;
						goto case 2;
					}
					dBToDataTable.Dispose();
					num2 = 5;
					num3 = 5;
					goto case 5;
				case 2:
					dBToDataTable.Dispose();
					text = string.Empty;
					num2 = 4;
					num3 = 4;
					goto case 4;
				case 4:
					if (DBA.ExeSqlCommand(string.Format("EXEC  XWWL_INT_RY_DATA  @lx,@name,@job,@level,@zx,@bpname,@mzname,@jf", 3, text, int_1, int_0, int_2, string_0, string_1, int_3), new SqlParameter[8]
					{
						SqlDBA.MakeInParam("@lx", SqlDbType.Int, 0, 3),
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, text),
						SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_1),
						SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, int_0),
						SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_2),
						SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@mzname", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@jf", SqlDbType.Int, 0, int_3)
					}) != -1)
					{
						num2 = 3;
						num3 = 3;
						goto case 3;
					}
					return -1;
				case 3:
					return 1;
				case 5:
					if (DBA.ExeSqlCommand("UPDATE  TBL_荣誉系统  SET  FLD_分数  =FLD_分数+1  WHERE  FLD_帮派='" + string_0 + "'  and  FLD_类型=      3", "GameServer") != -1)
					{
						num2 = 0;
						num3 = 0;
						break;
					}
					return -1;
				case 1:
					continue;
				case 0:
					break;
				}
				break;
			}
			return 1;
		}

		public static DataTable 得到传书列表(string string_0)
		{
			int num;
			num = 18;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_传书系统  WHERE  接收人物名  =@name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 2;
			int num3;
			num3 = 2;
			while (true)
			{
				switch ((dBToDataTable == null) ? 3 : 0)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_传书系统  WHERE  接收人物名  =@name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 2;
					num3 = 2;
					break;
				case 0:
					if (dBToDataTable.Rows.Count != 0)
					{
						num2 = 1;
						num3 = 1;
						goto case 1;
					}
					dBToDataTable.Dispose();
					return null;
				case 1:
					return dBToDataTable;
				case 3:
					return null;
				case 2:
					break;
				}
			}
		}

		public static void 设置传书已读(int int_0, int int_1)
		{
			DBA.ExeSqlCommand("UPDATE  TBL_传书系统  SET  阅读标识=@rd  WHERE  ID=@id", new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@rd", SqlDbType.Int, 0, int_1),
				SqlDBA.MakeInParam("@id", SqlDbType.Int, 30, int_0)
			});
		}

		public static void 变更婚姻状态(string string_0, int int_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Char  SET  FLD_MARITAL_STATUS={1}  WHERE  FLD_NAME='{0}'", string_0, int_0));
		}

		public static void 解除情侣关系(string string_0)
		{
			DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Char  SET  FLD_QlNAME='{1}',FLD_QlDu={2},FLD_LOVE_WORD='{3}',FLD_MARITAL_STATUS={4},FLD_MARRIED={5}  WHERE  FLD_NAME='{0}'", string_0, string.Empty, 0, string.Empty, 0, 0));
		}

		public static void 创建传书(string string_0, string string_1, int int_0, string string_2, int int_1)
		{
			DBA.GetDBValue_3("EXEC  INT_CS_DATA_New  @fname,  @sname,  @msg,  @npcid,@type", new SqlParameter[5]
			{
				SqlDBA.MakeInParam("@fname", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@sname", SqlDbType.VarChar, 30, string_1),
				SqlDBA.MakeInParam("@msg", SqlDbType.VarChar, 2000, string_2),
				SqlDBA.MakeInParam("@npcid", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@type", SqlDbType.Int, 0, int_1)
			});
		}

		public static DataTable 得到人物名字(string string_0)
		{
			int num;
			num = 4;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Char  WHERE  FLD_NAME  =  @name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 2;
			int num3;
			num3 = 2;
			while (true)
			{
				switch ((dBToDataTable == null) ? 3 : 0)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Char  WHERE  FLD_NAME  =  @name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 2;
					num3 = 2;
					break;
				case 0:
					if (dBToDataTable.Rows.Count != 0)
					{
						num2 = 1;
						num3 = 1;
						goto case 1;
					}
					return null;
				case 1:
					return dBToDataTable;
				case 3:
					return null;
				case 2:
					break;
				}
			}
		}

		public static void 创建门派荣誉(string string_0, string string_1, int int_0, int int_1, int int_2, int int_3, int int_4, string string_2)
		{
			DBA.ExeSqlCommand("EXEC  INT_menpai_DATA_New  @rwname,  @bpname,@zx,  @leve,@job,@jobleve,@rongyu,@fq", new SqlParameter[8]
			{
				SqlDBA.MakeInParam("@rwname", SqlDbType.VarChar, 50, string_0),
				SqlDBA.MakeInParam("@bpname", SqlDbType.VarChar, 50, string_1),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, int_0),
				SqlDBA.MakeInParam("@leve", SqlDbType.Int, 0, int_1),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, int_2),
				SqlDBA.MakeInParam("@jobleve", SqlDbType.Int, 0, int_3),
				SqlDBA.MakeInParam("@rongyu", SqlDbType.Int, 0, int_4),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 50, string_2)
			});
		}

		public static DataTable 得到门派荣誉数据(string string_0, string string_1)
		{
			int num;
			num = 0;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  荣誉门派排行  WHERE  FLD_BP  =  @name  and  FLD_FQ=@fq", new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
				SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, string_1)
			});
			int num2;
			num2 = 3;
			int num3;
			num3 = 3;
			while (true)
			{
				switch ((dBToDataTable != null) ? 2 : 0)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  荣誉门派排行  WHERE  FLD_BP  =  @name  and  FLD_FQ=@fq", new SqlParameter[2]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@fq", SqlDbType.VarChar, 30, string_1)
					});
					num2 = 3;
					num3 = 3;
					continue;
				case 0:
					return null;
				case 2:
					if (dBToDataTable.Rows.Count != 0)
					{
						num2 = 1;
						num3 = 1;
						break;
					}
					return null;
				case 3:
					continue;
				case 1:
					break;
				}
				break;
			}
			return dBToDataTable;
		}

		public static DataTable 得到师傅数据(string string_0)
		{
			int num;
			num = 3;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_师徒数据  WHERE  FLD_TNAME  =@name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 3;
			int num3;
			num3 = 3;
			while (true)
			{
				switch ((dBToDataTable != null) ? 2 : 0)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_师徒数据  WHERE  FLD_TNAME  =@name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 3;
					num3 = 3;
					continue;
				case 0:
					return null;
				case 2:
					if (dBToDataTable.Rows.Count != 0)
					{
						num2 = 1;
						num3 = 1;
						break;
					}
					return null;
				case 3:
					continue;
				case 1:
					break;
				}
				break;
			}
			return dBToDataTable;
		}

		public static DataTable 得到徒弟数据(string string_0)
		{
			int num;
			num = 17;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_师徒数据  WHERE  FLD_SNAME  =@name", new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 3;
			int num3;
			num3 = 3;
			while (true)
			{
				switch ((dBToDataTable != null) ? 2 : 0)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_师徒数据  WHERE  FLD_SNAME  =@name", new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 3;
					num3 = 3;
					continue;
				case 0:
					return null;
				case 2:
					if (dBToDataTable.Rows.Count != 0)
					{
						num2 = 1;
						num3 = 1;
						break;
					}
					return null;
				case 3:
					continue;
				case 1:
					break;
				}
				break;
			}
			return dBToDataTable;
		}

		public static int 创建师徒关系(string string_0, string string_1, int int_0, int int_1)
		{
			int num;
			num = 1;
			DataTable dBToDataTable;
			dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_TNAME  FROM  TBL_师徒数据  WHERE  FLD_TNAME=@name", string_0), new SqlParameter[1]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
			});
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			while (true)
			{
				switch ((dBToDataTable == null) ? 4 : 3)
				{
				default:
					dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  FLD_TNAME  FROM  TBL_师徒数据  WHERE  FLD_TNAME=@name", string_0), new SqlParameter[1]
					{
						SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, string_0)
					});
					num2 = 0;
					num3 = 0;
					continue;
				case 3:
					if (dBToDataTable.Rows.Count == 0)
					{
						num2 = 1;
						num3 = 1;
						goto case 1;
					}
					dBToDataTable.Dispose();
					return -1;
				case 1:
					dBToDataTable.Dispose();
					num2 = 2;
					num3 = 2;
					goto case 2;
				case 2:
					if (DBA.ExeSqlCommand(string.Format("EXEC  INT_St_DATA  @sname,@tname,@tlevel,@index", string_1, string_0, int_0, int_1), new SqlParameter[4]
					{
						SqlDBA.MakeInParam("@sname", SqlDbType.VarChar, 30, string_1),
						SqlDBA.MakeInParam("@tname", SqlDbType.VarChar, 30, string_0),
						SqlDBA.MakeInParam("@tlevel", SqlDbType.Int, 0, int_0),
						SqlDBA.MakeInParam("@index", SqlDbType.Int, 0, int_1)
					}) != -1)
					{
						num2 = 5;
						num3 = 5;
						break;
					}
					return -1;
				case 4:
					return -1;
				case 0:
					continue;
				case 5:
					break;
				}
				break;
			}
			return 1;
		}

		public static int 解除师徒关系(string string_0, string string_1)
		{
			if (DBA.ExeSqlCommand("delete  [TBL_师徒数据]  WHERE  FLD_TNAME  ='" + string_0 + "'  and  FLD_SNAME='" + string_1 + "'", "GameServer") != -1)
			{
				return 1;
			}
			return -1;
		}

		public static int 取得贡献经验(string string_0, string string_1)
		{
			int num;
			num = 12;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			try
			{
				int result;
				result = 0;
				int num4;
				num4 = 0;
				byte[] array;
				array = null;
				byte[] array2;
				array2 = null;
				while (true)
				{
					DataTable dBToDataTable;
					dBToDataTable = DBA.GetDBToDataTable("SELECT  FLD_师傅  from  [TBL_XWWL_Char]  where  FLD_NAME  ='" + string_1 + "'");
					num2 = 4;
					int num5;
					num5 = 4;
					while (true)
					{
						switch ((dBToDataTable == null) ? 3 : 5)
						{
						case 3:
							result = num3;
							num2 = 2;
							num5 = 2;
							goto case 2;
						case 2:
							return result;
						case 5:
							if (dBToDataTable.Rows.Count > 0)
							{
								num2 = 0;
								num5 = 0;
								goto case 0;
							}
							goto case 10;
						case 0:
						{
							array = new byte[28];
							byte[] array3;
							array3 = (byte[])dBToDataTable.Rows[0]["FLD_师傅"];
							System.Buffer.BlockCopy(array3, 0, array, 0, array3.Length);
							array2 = new byte[16];
							System.Buffer.BlockCopy(array, 0, array2, 0, 16);
							num2 = 7;
							num5 = 7;
							goto case 7;
						}
						case 7:
							if (Encoding.Default.GetString(array2).Replace("\0", string.Empty).Trim() == string_0)
							{
								num2 = 9;
								num5 = 9;
								goto case 9;
							}
							goto case 10;
						case 9:
							num4 = Buffer.ToInt32(array, 18);
							num2 = 1;
							num5 = 1;
							goto case 1;
						case 1:
							if (num4 <= 0)
							{
								num2 = 8;
								num5 = 8;
								goto case 8;
							}
							num3 += num4;
							array[18] = 0;
							array[19] = 0;
							array[20] = 0;
							array[21] = 0;
							DBA.ExeSqlCommand("UPDATE  [TBL_XWWL_Char]  set  FLD_师傅=@sf  where  FLD_NAME  =@name", new SqlParameter[2]
							{
								SqlDBA.MakeInParam("@sf", SqlDbType.VarBinary, 28, array),
								SqlDBA.MakeInParam("@name", SqlDbType.VarChar, string_1.Length, string_1)
							});
							num2 = 10;
							num5 = 10;
							goto case 10;
						case 8:
							dBToDataTable.Dispose();
							result = 0;
							num2 = 11;
							num5 = 11;
							goto case 11;
						case 10:
							dBToDataTable.Dispose();
							result = num3;
							num2 = 6;
							num5 = 6;
							goto case 6;
						case 6:
							return result;
						case 11:
							return result;
						case 4:
							continue;
						}
						break;
					}
				}
			}
			catch
			{
				return 0;
			}
		}
	}
}
