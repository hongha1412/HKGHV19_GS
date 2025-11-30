using System;
using System.IO;

namespace RxjhServer
{
	public class logo
	{
		public static void shopTxtLog(string string_0)
		{
			int num;
			num = 9;
			try
			{
				int num2;
				num2 = 4;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 2;
					Directory.CreateDirectory("logs");
					num2 = 3;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\NPC商店日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 0;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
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
							if (streamWriter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)streamWriter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public static void kickid(string string_0)
		{
			int num;
			num = 11;
			try
			{
				int num2;
				num2 = 4;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 2;
					Directory.CreateDirectory("logs");
					num2 = 3;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\踢号日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 0;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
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
							if (streamWriter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)streamWriter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public static void UseItemLog(string string_0)
		{
			int num;
			num = 11;
			try
			{
				int num2;
				num2 = 3;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 2;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\物品使用日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 0;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 0:
							((IDisposable)streamWriter).Dispose();
							num2 = 2;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 4;
			}
			catch
			{
			}
		}

		public static void HCItemLog(string string_0)
		{
			int num;
			num = 11;
			try
			{
				int num2;
				num2 = 3;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 2;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\合成强化日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 0;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 0:
							((IDisposable)streamWriter).Dispose();
							num2 = 2;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 4;
			}
			catch
			{
			}
		}

		public static void WGTxtLog(string string_0)
		{
			int num;
			num = 19;
			try
			{
				int num2;
				num2 = 3;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 2;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\外挂检测_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 0;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 0:
							((IDisposable)streamWriter).Dispose();
							num2 = 2;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 4;
			}
			catch
			{
			}
		}

		public static void FileTxtLog(string string_0)
		{
			int num;
			num = 0;
			try
			{
				int num2;
				num2 = 2;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 4;
					Directory.CreateDirectory("logs");
					num2 = 3;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\错误日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 0;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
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
							if (streamWriter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)streamWriter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public static void RegLog(string string_0)
		{
			int num;
			num = 8;
			try
			{
				int num2;
				num2 = 2;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 4;
					Directory.CreateDirectory("logs");
					num2 = 3;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\硬件ID.txt", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 0;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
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
							if (streamWriter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)streamWriter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public static void pzTxtLog(string string_0)
		{
			int num;
			num = 4;
			try
			{
				int num2;
				num2 = 2;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 4;
					Directory.CreateDirectory("logs");
					num2 = 3;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\帮战日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 0;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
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
							if (streamWriter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((IDisposable)streamWriter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public static void cfzTxtLog(string string_0)
		{
			int num;
			num = 7;
			try
			{
				int num2;
				num2 = 4;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 3;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\非法物品日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 2;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						case 0:
							((IDisposable)streamWriter).Dispose();
							num2 = 1;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public static void zhtfTxtLog(string string_0)
		{
			int num;
			num = 2;
			try
			{
				int num2;
				num2 = 4;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 3;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\帐号停封日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 2;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						case 0:
							((IDisposable)streamWriter).Dispose();
							num2 = 1;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public static void FileCQTxtLog(string string_0)
		{
			int num;
			num = 17;
			try
			{
				int num2;
				num2 = 4;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 3;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\CQLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 2;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						case 0:
							((IDisposable)streamWriter).Dispose();
							num2 = 1;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 1;
			}
			catch
			{
			}
		}

		public static void FileLoninTxtLog(string string_0)
		{
			int num;
			num = 9;
			try
			{
				int num2;
				num2 = 3;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\登陆日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 4;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (streamWriter != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							((IDisposable)streamWriter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 2;
			}
			catch
			{
			}
		}

		public static void FileDropItmeTxtLog(string string_0)
		{
			int num;
			num = 3;
			try
			{
				int num2;
				num2 = 3;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\DropItme_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 4;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (streamWriter != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							((IDisposable)streamWriter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 2;
			}
			catch
			{
			}
		}

		public static void FileItmeTxtLog(string string_0)
		{
			int num;
			num = 5;
			try
			{
				int num2;
				num2 = 3;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\ItmeLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 4;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (streamWriter != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							((IDisposable)streamWriter).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				num2 = 2;
			}
			catch
			{
			}
		}

		public static void FileBugTxtLog(string string_0)
		{
			int num;
			num = 2;
			try
			{
				int num2;
				num2 = 2;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\BugLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 3;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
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
							((IDisposable)streamWriter).Dispose();
							num2 = 2;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 4;
			}
			catch
			{
			}
		}

		public static void FilePakTxtLog(string string_0)
		{
			int num;
			num = 18;
			try
			{
				int num2;
				num2 = 2;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\封包_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 3;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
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
							((IDisposable)streamWriter).Dispose();
							num2 = 2;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 4;
			}
			catch
			{
			}
		}

		public static void SeveTxtLog(string string_0)
		{
			int num;
			num = 13;
			try
			{
				int num2;
				num2 = 2;
				StreamWriter streamWriter;
				streamWriter = null;
				if (!Directory.Exists("logs"))
				{
					num2 = 1;
					Directory.CreateDirectory("logs");
					num2 = 0;
				}
				streamWriter = new StreamWriter(new FileStream("logs\\存档_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read));
				num2 = 3;
				try
				{
					streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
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
							((IDisposable)streamWriter).Dispose();
							num2 = 2;
							continue;
						default:
							if (streamWriter != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 4;
			}
			catch
			{
			}
		}

		public static void MsGLog(string string_0)
		{
		}
	}
}
