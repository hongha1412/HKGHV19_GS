using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace RxjhServer.DbClss
{
	public class DBA
	{
		public static void serlog(string string_0)
		{
			string text;
			text = null;
			int num;
			num = 0;
			string[] array;
			array = null;
			string sqlJl;
			sqlJl = World.SqlJl;
			if (sqlJl.Length == 0)
			{
				return;
			}
			string text2;
			text2 = sqlJl;
			char[] separator;
			separator = new char[1]
			{
				'|'
			};
			string[] array2;
			array2 = text2.Split(separator);
			string[] array3;
			array3 = array2;
			array = array3;
			for (num = 0; num < array.Length; num++)
			{
				text = array[num];
				if (string_0.ToLower().IndexOf(text.ToLower()) != -1)
				{
					Form1.WriteLine(99, string_0);
				}
			}
		}

		public static void serlog(string string_0, SqlParameter[] sqlParameter_0)
		{
			int num;
			num = 18;
			int num2;
			num2 = 0;
			string[] array;
			array = null;
			int num3;
			num3 = 0;
			int num4;
			num4 = 0;
			SqlParameter[] array2;
			array2 = null;
			int num5;
			num5 = 0;
			SqlParameter sqlParameter;
			sqlParameter = null;
			string sqlJl;
			sqlJl = World.SqlJl;
			num2 = 17;
			int num6;
			num6 = 17;
			while (sqlJl.Length != 0)
			{
				array = sqlJl.Split('|');
				num3 = 0;
				num2 = 2;
				num6 = 2;
				bool flag;
				flag = true;
				while (true)
				{
					IL_0227:
					num2 = 16;
					num6 = 16;
					while (true)
					{
						switch ((num3 >= array.Length) ? 13 : 3)
						{
						case 8:
						case 12:
							return;
						case 3:
							if (string_0.ToLower().IndexOf(array[num3].ToLower()) != -1)
							{
								num2 = 0;
								num6 = 0;
								goto case 0;
							}
							goto case 6;
						case 0:
							Form1.WriteLine(99, string_0);
							num2 = 6;
							num6 = 6;
							goto case 6;
						case 6:
							num3++;
							num2 = 18;
							num6 = 18;
							goto IL_0227;
						default:
							sqlJl = World.SqlJl;
							num2 = 17;
							num6 = 17;
							goto IL_0232;
						case 13:
							num4 = 0;
							num2 = 7;
							num6 = 7;
							goto case 7;
						case 15:
							if (num4 < array.Length)
							{
								array2 = sqlParameter_0;
								num5 = 0;
								num2 = 5;
								num6 = 5;
								goto case 1;
							}
							num2 = 8;
							num6 = 8;
							return;
						case 14:
							if (num5 < array2.Length)
							{
								sqlParameter = array2[num5];
								num2 = 9;
								num6 = 9;
								goto case 9;
							}
							num2 = 11;
							num6 = 11;
							goto case 11;
						case 9:
							if (sqlParameter.SqlValue.ToString().ToLower().IndexOf(array[num4].ToLower()) != -1)
							{
								num2 = 4;
								num6 = 4;
								goto case 4;
							}
							goto case 10;
						case 4:
							Form1.WriteLine(99, string_0 + " " + sqlParameter.SqlValue.ToString());
							num2 = 10;
							num6 = 10;
							goto case 10;
						case 10:
							num5++;
							num2 = 1;
							num6 = 1;
							goto case 1;
						case 1:
						case 5:
							num2 = 14;
							num6 = 14;
							goto case 14;
						case 11:
							num4++;
							num2 = 19;
							num6 = 19;
							goto case 7;
						case 7:
						case 19:
							num2 = 15;
							num6 = 15;
							goto case 15;
						case 16:
							break;
						case 2:
						case 18:
							goto IL_0227;
						case 17:
							goto IL_0232;
						}
					}
				}
				IL_0232:;
			}
			num2 = 12;
			num6 = 12;
		}

		public static void Setlog(string string_0, SqlParameter[] sqlParameter_0, Exception exception_0)
		{
			SqlParameter[] array;
			array = null;
			int num;
			num = 0;
			Form1.WriteLine(100, "-----------DBA数据层_错误-----------");
			Form1.WriteLine(100, string_0);
			if (sqlParameter_0 != null)
			{
				array = sqlParameter_0;
				SqlParameter[] array2;
				array2 = array;
				SqlParameter[] array3;
				array3 = array2;
				foreach (SqlParameter sqlParameter in array3)
				{
					Form1.WriteLine(100, sqlParameter.SqlValue.ToString());
				}
			}
			Form1.WriteLine(100, exception_0.Message);
		}

		public static string getstrConnection(string string_0)
		{
			int num;
			num = 1;
			try
			{
				int num2;
				num2 = 5;
				DbClass value;
				value = null;
				string result;
				result = null;
				int num3;
				num3 = 5;
				bool flag;
				flag = true;
				while (flag)
				{
					if (string_0 == null)
					{
						num2 = 2;
						num3 = 2;
						goto IL_002a;
					}
					goto IL_00c4;
					IL_00c4:
					while (true)
					{
						//IL_00c4:
						num2 = 0;
						num3 = 0;
						while (true)
						{
							object obj;
							switch ((!World.Db.TryGetValue(string_0, out value)) ? 1 : 6)
							{
							case 2:
								break;
							case 1:
								num2 = 3;
								num3 = 3;
								goto case 3;
							case 3:
								obj = null;
								goto IL_00ab;
							case 6:
								obj = value.SqlConnect;
								goto IL_00ab;
							case 4:
								return result;
							case 0:
								continue;
							case 7:
								goto IL_00c4;
							default:
								goto IL_00cd;
								IL_00ab:
								result = (string)obj;
								num2 = 4;
								num3 = 4;
								goto case 4;
							}
							break;
						}
						break;
					}
					goto IL_002a;
					IL_002a:
					string_0 = "GameServer";
					num2 = 7;
					num3 = 7;
					goto IL_00c4;
					IL_00cd:;
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		public static int ExeSqlCommand(string string_0, SqlParameter[] sqlParameter_0)
		{
			int num;
			num = 0;
			serlog(string_0, sqlParameter_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0);
				try
				{
					int num2;
					num2 = 0;
					int num3;
					num3 = -1;
					num = 0;
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return -1;
					}
					num = 1;
					try
					{
						num3 = sqlCommand.ExecuteNonQuery();
					}
					catch (Exception exception_)
					{
						Setlog(string_0, sqlParameter_0, exception_);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num3;
					num = 2;
					return num2;
				}
				finally
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						case 1:
							((IDisposable)sqlCommand).Dispose();
							num = 2;
							continue;
						default:
							if (sqlCommand != null)
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			finally
			{
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						break;
					case 1:
						((IDisposable)sqlConnection).Dispose();
						num = 2;
						continue;
					default:
						if (sqlConnection != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public static int ExeSqlCommand(string string_0, SqlParameter[] sqlParameter_0, string string_1)
		{
			int num;
			num = 0;
			serlog(string_0, sqlParameter_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(string_1));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0);
				try
				{
					int num2;
					num2 = 0;
					int num3;
					num3 = -1;
					num = 2;
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return -1;
					}
					num = 1;
					try
					{
						num3 = sqlCommand.ExecuteNonQuery();
					}
					catch (Exception exception_)
					{
						Setlog(string_0, sqlParameter_0, exception_);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num3;
					num = 0;
					return num2;
				}
				finally
				{
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						default:
							if (sqlCommand != null)
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)sqlCommand).Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
			}
			finally
			{
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (sqlConnection != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)sqlConnection).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public static int ExeSqlCommand(string string_0)
		{
			int num;
			num = 0;
			serlog(string_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = new SqlCommand(string_0, sqlConnection);
				try
				{
					int num2;
					num2 = 0;
					int num3;
					num3 = -1;
					num = 2;
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return -1;
					}
					num = 1;
					try
					{
						num3 = sqlCommand.ExecuteNonQuery();
					}
					catch (Exception exception_)
					{
						Setlog(string_0, null, exception_);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num3;
					num = 0;
					return num2;
				}
				finally
				{
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						default:
							if (sqlCommand != null)
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)sqlCommand).Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
			}
			finally
			{
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (sqlConnection != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)sqlConnection).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public static int ExeSqlCommand(string string_0, string string_1)
		{
			int num;
			num = 0;
			serlog(string_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(string_1));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = new SqlCommand(string_0, sqlConnection);
				try
				{
					int num2;
					num2 = 0;
					int num3;
					num3 = -1;
					num = 1;
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return -1;
					}
					num = 0;
					try
					{
						num3 = sqlCommand.ExecuteNonQuery();
					}
					catch (Exception exception_)
					{
						Setlog(string_0, null, exception_);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					num2 = num3;
					num = 2;
					return num2;
				}
				finally
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						case 0:
							((IDisposable)sqlCommand).Dispose();
							num = 2;
							continue;
						default:
							if (sqlCommand != null)
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			finally
			{
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						break;
					case 0:
						((IDisposable)sqlConnection).Dispose();
						num = 2;
						continue;
					default:
						if (sqlConnection != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public static int ExeSqlCommand(string string_0, ref Exception exception_0, string string_1)
		{
			int num;
			num = 0;
			serlog(string_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = new SqlCommand(string_0, sqlConnection);
				try
				{
					try
					{
						sqlConnection.Open();
					}
					catch (Exception ex)
					{
						Exception ex2;
						ex2 = (exception_0 = ex);
						return -1;
					}
					int result;
					result = sqlCommand.ExecuteNonQuery();
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					return result;
				}
				finally
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						case 0:
							((IDisposable)sqlCommand).Dispose();
							num = 2;
							continue;
						default:
							if (sqlCommand != null)
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			finally
			{
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						break;
					case 0:
						((IDisposable)sqlConnection).Dispose();
						num = 2;
						continue;
					default:
						if (sqlConnection != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public static DataTable GetDBToDataTable(string string_0, SqlParameter[] sqlParameter_0)
		{
			int num;
			num = 10;
			int num2;
			num2 = 0;
			serlog(string_0, sqlParameter_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlDataAdapter sqlDataAdapter;
				sqlDataAdapter = new SqlDataAdapter();
				try
				{
					SqlCommand sqlCommand9;
					sqlCommand9 = (sqlDataAdapter.SelectCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0));
					SqlCommand sqlCommand2;
					sqlCommand2 = sqlCommand9;
					SqlCommand sqlCommand3;
					sqlCommand3 = sqlCommand2;
					SqlCommand sqlCommand4;
					sqlCommand4 = sqlCommand3;
					SqlCommand sqlCommand5;
					sqlCommand5 = sqlCommand4;
					SqlCommand sqlCommand6;
					sqlCommand6 = sqlCommand5;
					SqlCommand sqlCommand7;
					sqlCommand7 = sqlCommand6;
					try
					{
						try
						{
							sqlConnection.Open();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(100, "DBA数据层_错误" + ex.Message + " " + string_0);
							return null;
						}
						DataTable dataTable;
						dataTable = new DataTable();
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (Exception exception_)
						{
							Setlog(string_0, sqlParameter_0, exception_);
						}
						sqlDataAdapter.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						return dataTable;
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							default:
								if (sqlCommand7 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								((IDisposable)sqlCommand7).Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (sqlDataAdapter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)sqlDataAdapter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
			}
			finally
			{
				num2 = 2;
				while (true)
				{
					switch (num2)
					{
					case 0:
						break;
					default:
						if (sqlConnection != null)
						{
							num2 = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)sqlConnection).Dispose();
						num2 = 0;
						continue;
					}
					break;
				}
			}
		}

		public static DataTable GetDBToDataTable(string string_0, SqlParameter[] sqlParameter_0, string string_1)
		{
			int num;
			num = 5;
			int num2;
			num2 = 0;
			serlog(string_0, sqlParameter_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(string_1));
			try
			{
				SqlDataAdapter sqlDataAdapter;
				sqlDataAdapter = new SqlDataAdapter();
				try
				{
					SqlCommand sqlCommand9;
					sqlCommand9 = (sqlDataAdapter.SelectCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0));
					SqlCommand sqlCommand2;
					sqlCommand2 = sqlCommand9;
					SqlCommand sqlCommand3;
					sqlCommand3 = sqlCommand2;
					SqlCommand sqlCommand4;
					sqlCommand4 = sqlCommand3;
					SqlCommand sqlCommand5;
					sqlCommand5 = sqlCommand4;
					SqlCommand sqlCommand6;
					sqlCommand6 = sqlCommand5;
					SqlCommand sqlCommand7;
					sqlCommand7 = sqlCommand6;
					try
					{
						try
						{
							sqlConnection.Open();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(100, "DBA数据层_错误" + ex.Message + " " + string_0);
							return null;
						}
						DataTable dataTable;
						dataTable = new DataTable();
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (Exception exception_)
						{
							Setlog(string_0, sqlParameter_0, exception_);
						}
						sqlDataAdapter.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						return dataTable;
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							default:
								if (sqlCommand7 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								((IDisposable)sqlCommand7).Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (sqlDataAdapter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)sqlDataAdapter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
			}
			finally
			{
				num2 = 2;
				while (true)
				{
					switch (num2)
					{
					case 0:
						break;
					default:
						if (sqlConnection != null)
						{
							num2 = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)sqlConnection).Dispose();
						num2 = 0;
						continue;
					}
					break;
				}
			}
		}

		public static DataTable GetDBToDataTable(string string_0)
		{
			int num;
			num = 3;
			int num2;
			num2 = 0;
			serlog(string_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlDataAdapter sqlDataAdapter;
				sqlDataAdapter = new SqlDataAdapter();
				try
				{
					SqlCommand sqlCommand9;
					sqlCommand9 = (sqlDataAdapter.SelectCommand = new SqlCommand(string_0, sqlConnection));
					SqlCommand sqlCommand2;
					sqlCommand2 = sqlCommand9;
					SqlCommand sqlCommand3;
					sqlCommand3 = sqlCommand2;
					SqlCommand sqlCommand4;
					sqlCommand4 = sqlCommand3;
					SqlCommand sqlCommand5;
					sqlCommand5 = sqlCommand4;
					SqlCommand sqlCommand6;
					sqlCommand6 = sqlCommand5;
					SqlCommand sqlCommand7;
					sqlCommand7 = sqlCommand6;
					try
					{
						try
						{
							sqlConnection.Open();
						}
						catch (Exception ex)
						{
							Form1.WriteLine(100, "DBA数据层_错误" + ex.Message + " " + string_0);
							return null;
						}
						DataTable dataTable;
						dataTable = new DataTable();
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (Exception exception_)
						{
							Setlog(string_0, null, exception_);
						}
						sqlDataAdapter.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						return dataTable;
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							default:
								if (sqlCommand7 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								((IDisposable)sqlCommand7).Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (sqlDataAdapter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)sqlDataAdapter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
			}
			finally
			{
				num2 = 2;
				while (true)
				{
					switch (num2)
					{
					case 0:
						break;
					default:
						if (sqlConnection != null)
						{
							num2 = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)sqlConnection).Dispose();
						num2 = 0;
						continue;
					}
					break;
				}
			}
		}

		public static DataTable GetDBToDataTable(string string_0, string string_1)
		{
			int num;
			num = 0;
			serlog(string_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(string_1));
			try
			{
				SqlDataAdapter sqlDataAdapter;
				sqlDataAdapter = new SqlDataAdapter();
				try
				{
					SqlCommand sqlCommand9;
					sqlCommand9 = (sqlDataAdapter.SelectCommand = new SqlCommand(string_0, sqlConnection));
					SqlCommand sqlCommand2;
					sqlCommand2 = sqlCommand9;
					SqlCommand sqlCommand3;
					sqlCommand3 = sqlCommand2;
					SqlCommand sqlCommand4;
					sqlCommand4 = sqlCommand3;
					SqlCommand sqlCommand5;
					sqlCommand5 = sqlCommand4;
					SqlCommand sqlCommand6;
					sqlCommand6 = sqlCommand5;
					SqlCommand sqlCommand7;
					sqlCommand7 = sqlCommand6;
					try
					{
						try
						{
							sqlConnection.Open();
						}
						catch
						{
							return null;
						}
						DataTable dataTable;
						dataTable = new DataTable();
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (Exception exception_)
						{
							Setlog(string_0, null, exception_);
						}
						sqlDataAdapter.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						return dataTable;
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							default:
								if (sqlCommand7 != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								((IDisposable)sqlCommand7).Dispose();
								num = 0;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						default:
							if (sqlDataAdapter != null)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							((IDisposable)sqlDataAdapter).Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
			}
			finally
			{
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (sqlConnection != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)sqlConnection).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public static DataRowCollection GetDBValue(string string_0, string string_1)
		{
			return GetDBToDataTable(string_0).Rows;
		}

		public static ArrayList GetDBValue_1(string string_0, string string_1)
		{
			int num;
			num = 0;
			serlog(string_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = new SqlCommand(string_0, sqlConnection);
				try
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					ArrayList arrayList;
					arrayList = null;
					ArrayList arrayList2;
					arrayList2 = null;
					int num2;
					num2 = 0;
					SqlDataReader sqlDataReader;
					sqlDataReader = sqlCommand.ExecuteReader();
					num = 7;
					if (!sqlDataReader.HasRows)
					{
						num = 0;
						sqlDataReader.Close();
						sqlDataReader.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						arrayList = null;
						num = 6;
						return arrayList;
					}
					arrayList2 = new ArrayList();
					num = 9;
					if (sqlDataReader.Read())
					{
						num = 5;
						num2 = 0;
						num = 8;
						while (true)
						{
							num = 3;
							if (num2 >= sqlDataReader.FieldCount)
							{
								break;
							}
							arrayList2.Add(sqlDataReader[num2]);
							num2++;
							num = 4;
						}
						num = 1;
					}
					sqlDataReader.Close();
					sqlDataReader.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					sqlCommand.Dispose();
					arrayList = arrayList2;
					num = 2;
					return arrayList;
				}
				finally
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						default:
							if (sqlCommand != null)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							((IDisposable)sqlCommand).Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
			}
			finally
			{
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (sqlConnection != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)sqlConnection).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public static ArrayList GetDBValue_2(string string_0, string string_1)
		{
			int num;
			num = 0;
			serlog(string_0);
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = new SqlCommand(string_0, sqlConnection);
				try
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					ArrayList arrayList;
					arrayList = null;
					ArrayList arrayList2;
					arrayList2 = null;
					SqlDataReader sqlDataReader;
					sqlDataReader = sqlCommand.ExecuteReader();
					num = 1;
					if (!sqlDataReader.HasRows)
					{
						num = 2;
						sqlDataReader.Close();
						sqlDataReader.Dispose();
						sqlConnection.Close();
						sqlConnection.Dispose();
						arrayList = null;
						num = 4;
						return arrayList;
					}
					arrayList2 = new ArrayList();
					num = 6;
					while (true)
					{
						num = 0;
						if (!sqlDataReader.Read())
						{
							break;
						}
						arrayList2.Add(sqlDataReader[0]);
						num = 3;
					}
					num = 7;
					sqlDataReader.Close();
					sqlDataReader.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					sqlCommand.Dispose();
					arrayList = arrayList2;
					num = 5;
					return arrayList;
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
							if (sqlCommand != null)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							((IDisposable)sqlCommand).Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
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
						if (sqlConnection != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)sqlConnection).Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
		}

		public static object GetDBValue_3(string string_0)
		{
			int num;
			num = 10;
			int num2;
			num2 = 0;
			serlog(string_0);
			object result;
			result = null;
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = new SqlCommand(string_0, sqlConnection);
				try
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					try
					{
						result = sqlCommand.ExecuteScalar();
					}
					catch (Exception ex)
					{
						Form1.WriteLine(100, "DBA数据层_错误" + ex.Message + " " + string_0);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					return result;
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
							((IDisposable)sqlCommand).Dispose();
							num2 = 2;
							continue;
						default:
							if (sqlCommand != null)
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
						((IDisposable)sqlConnection).Dispose();
						num2 = 2;
						continue;
					default:
						if (sqlConnection != null)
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

		public static object GetDBValue_3(string string_0, SqlParameter[] sqlParameter_0)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			serlog(string_0, sqlParameter_0);
			object result;
			result = null;
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(null));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = SqlDBA.CreateCommandSql(sqlConnection, string_0, sqlParameter_0);
				try
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					try
					{
						result = sqlCommand.ExecuteScalar();
					}
					catch (Exception ex)
					{
						Form1.WriteLine(100, "DBA数据层_错误" + ex.Message + " " + string_0);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					return result;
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
							((IDisposable)sqlCommand).Dispose();
							num2 = 2;
							continue;
						default:
							if (sqlCommand != null)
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
						((IDisposable)sqlConnection).Dispose();
						num2 = 2;
						continue;
					default:
						if (sqlConnection != null)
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

		public static object GetDBValue_3(string string_0, string string_1)
		{
			int num;
			num = 18;
			int num2;
			num2 = 0;
			serlog(string_0);
			object result;
			result = null;
			SqlConnection sqlConnection;
			sqlConnection = new SqlConnection(getstrConnection(string_1));
			try
			{
				SqlCommand sqlCommand;
				sqlCommand = new SqlCommand(string_0, sqlConnection);
				try
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
						return null;
					}
					try
					{
						result = sqlCommand.ExecuteScalar();
					}
					catch (Exception ex)
					{
						Form1.WriteLine(100, "DBA数据层_错误" + ex.Message + " " + string_0);
					}
					sqlCommand.Dispose();
					sqlConnection.Close();
					sqlConnection.Dispose();
					return result;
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
							((IDisposable)sqlCommand).Dispose();
							num2 = 2;
							continue;
						default:
							if (sqlCommand != null)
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
						((IDisposable)sqlConnection).Dispose();
						num2 = 2;
						continue;
					default:
						if (sqlConnection != null)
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
	}
}
