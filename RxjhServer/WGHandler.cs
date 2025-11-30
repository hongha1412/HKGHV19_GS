using System;
using System.Net.Sockets;
using System.Text;

namespace RxjhServer
{
	public class WGHandler : WGSockClient
	{
		private string string_0;

		public string ServerId
		{
			get
			{
				return string_0;
			}
			set
			{
				string_0 = value;
			}
		}

		public void Logout()
		{
			Form1.WriteLine(3, "服务器以断开 ID：" + ServerId);
		}

		public WGHandler(Socket socket_0, RemoveWGClientDelegate removeWGClientDelegate_0)
			: base(socket_0, removeWGClientDelegate_0)
		{
		}

		public override byte[] ProcessDataReceived(byte[] data, int length)
		{
			int num;
			num = 17;
			try
			{
				byte[] array;
				array = null;
				byte[] array2;
				array2 = null;
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				if (170 == data[0] && 102 == data[1])
				{
					array2 = new byte[4];
					System.Buffer.BlockCopy(data, 2, array2, 0, 4);
					num2 = Buffer.ToInt32(array2, 0);
					if (length < num2 + 6)
					{
						return null;
					}
					while (true)
					{
						byte[] array3;
						array3 = new byte[num2];
						System.Buffer.BlockCopy(data, num3 + 6, array3, 0, num2);
						num3 += num2 + 6;
						DataReceived(array3, num2);
						if (num3 >= length || data[num3] != 170 || data[num3 + 1] != 102)
						{
							break;
						}
						System.Buffer.BlockCopy(data, num3 + 2, array2, 0, 4);
						num2 = Buffer.ToInt16(array2, 0);
					}
				}
				else
				{
					Form1.WriteLine(1, "错包：" + data[0] + " " + data[1]);
				}
				return null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "出错：" + ex.Message);
				Console.WriteLine(ex.Message);
				Console.WriteLine(ex.Source);
				Console.WriteLine(ex.StackTrace);
				return null;
			}
		}

		public byte[] DataReceived(byte[] byte_0, int int_0)
		{
			int num;
			num = 18;
			try
			{
				byte[] array;
				array = null;
				string @string;
				@string = Encoding.Default.GetString(byte_0);
				Form1.WriteLine(3, "帐号验证收到：" + @string);
				string[] array2;
				array2 = @string.Split('|');
				string text;
				text = array2[0];
				if (text != null && text == "服务器连接登陆")
				{
					ServerId = array2[1];
					World.端口更换通知(ServerId);
					Form1.WriteLine(3, "服务器连接成功 ID：" + array2[1]);
				}
				return null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "出错：" + ex.Message);
				Console.WriteLine(ex.Message);
				Console.WriteLine(ex.Source);
				Console.WriteLine(ex.StackTrace);
				return null;
			}
		}
	}
}
