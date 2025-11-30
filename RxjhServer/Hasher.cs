using System;
using System.Diagnostics;
using System.Management;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace RxjhServer
{
	public class Hasher
	{
		public struct CPU_INFO
		{
			public uint dwOemId;

			public uint dwPageSize;

			public uint lpMinimumApplicationAddress;

			public uint lpMaximumApplicationAddress;

			public uint dwActiveProcessorMask;

			public uint dwNumberOfProcessors;

			public uint dwProcessorType;

			public uint dwAllocationGranularity;

			public uint dwProcessorLevel;

			public uint dwProcessorRevision;
		}

		[DllImport("kernel32")]
		public static extern void GetSystemInfo(ref CPU_INFO cpu_INFO_0);

		public static string GetCpuID()
		{
			int num;
			num = 12;
			try
			{
				int num2;
				num2 = 0;
				ManagementObjectCollection instances;
				instances = new ManagementClass("Win32_Processor").GetInstances();
				string result;
				result = null;
				ManagementObjectCollection.ManagementObjectEnumerator enumerator;
				enumerator = instances.GetEnumerator();
				try
				{
					num2 = 0;
					if (enumerator.MoveNext())
					{
						num2 = 3;
						result = ((ManagementObject)enumerator.Current).Properties["ProcessorId"].Value.ToString();
						num2 = 1;
					}
					num2 = 2;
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
							((IDisposable)enumerator).Dispose();
							num2 = 1;
							continue;
						default:
							if (enumerator != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				return "CpUIDerror" + ex.Message;
			}
		}

		public static string GetIP()
		{
			bool flag;
			flag = true;
			while (true)
			{
				IL_00b8:
				IPAddress[] addressList;
				addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
				int num;
				num = 0;
				int num2;
				num2 = 2;
				int num3;
				num3 = 2;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num2 = 0;
					num3 = 0;
					while (true)
					{
						switch ((num >= addressList.Length) ? 1 : 4)
						{
						case 2:
						case 5:
							break;
						case 4:
							if (addressList[num].AddressFamily != AddressFamily.InterNetwork)
							{
								num++;
								num2 = 5;
								num3 = 5;
								break;
							}
							num2 = 3;
							num3 = 3;
							goto case 3;
						case 1:
							return addressList[0].ToString();
						case 3:
							return addressList[num].ToString();
						case 0:
							continue;
						default:
							goto IL_00b8;
						}
						break;
					}
				}
			}
		}

		public static string GetMac()
		{
			int num;
			num = 6;
			int num2;
			num2 = 0;
			string result;
			result = string.Empty;
			try
			{
				ManagementObjectCollection.ManagementObjectEnumerator enumerator;
				enumerator = new ManagementClass("Win32_NetworkAdapterConfiguration").GetInstances().GetEnumerator();
				try
				{
					num2 = 3;
					ManagementObject managementObject;
					managementObject = null;
					while (true)
					{
						num2 = 0;
						if (!enumerator.MoveNext())
						{
							break;
						}
						managementObject = (ManagementObject)enumerator.Current;
						num2 = 2;
						if (managementObject["IPEnabled"].ToString() == "True")
						{
							num2 = 6;
							result = managementObject["MacAddress"].ToString();
							num2 = 1;
						}
					}
					num2 = 4;
					num2 = 5;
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
							((IDisposable)enumerator).Dispose();
							num2 = 1;
							continue;
						default:
							if (enumerator != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				return result;
			}
			catch
			{
				return string.Empty;
			}
		}

		[DllImport("kernel32.dll")]
		private static extern int GetVolumeInformation(string string_0, string string_1, int int_0, ref int int_1, int int_2, int int_3, string string_2, int int_4);

		public static string GetDriveID(string string_0)
		{
			int num;
			num = 0;
			try
			{
				return AtapiDevicea.getHad();
			}
			catch (Exception)
			{
				return "0";
			}
		}

		public static string smethod_0(string string_0)
		{
			int num;
			num = 14;
			string empty;
			empty = string.Empty;
			try
			{
				Process process;
				process = new Process();
				process.StartInfo.FileName = "cmd.exe";
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardInput = true;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.CreateNoWindow = true;
				process.Start();
				process.StandardInput.WriteLine(string_0);
				process.StandardInput.WriteLine("exit");
				empty = process.StandardOutput.ReadToEnd();
				process.Close();
				return empty;
			}
			catch (Exception ex)
			{
				return "执行DOS命令错误" + ex.Message.ToString();
			}
		}
	}
}
